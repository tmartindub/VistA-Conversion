using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using VistaStartup;

internal static class MailManReaderTests
{
    private static readonly MailManInboxEntry Selected =
        new MailManInboxEntry(14, 999999999999999L, true, "Subject", "Sender", "Sent");

    private static int Main()
    {
        Action[] tests =
        {
            ParsesInboxEntriesAndPagingCursor,
            DistinguishesEmptyAndUnavailableInbox,
            RejectsMalformedInboxRows,
            RejectsInvalidInboxContinuation,
            PreservesPlainTextAndBlankLinesAcrossPages,
            RejectsMalformedEncodingAndRowSeparators,
            RejectsMismatchedMessageAndLineSequences,
            DropsPartialBodyOnLaterServerFailure,
            EnforcesResponseAndRowLimits,
            EnforcesMessagePageLimit,
            EnforcesTotalMessageLength,
            ReadsPagedNativeReports
        };
        int failures = 0;
        foreach (Action test in tests)
        {
            try
            {
                test();
                Console.WriteLine("PASS " + test.Method.Name);
            }
            catch (Exception error)
            {
                failures++;
                Console.Error.WriteLine("FAIL " + test.Method.Name + ": " + error.Message);
            }
        }

        return failures == 0 ? 0 : 1;
    }

    private static void ParsesInboxEntriesAndPagingCursor()
    {
        var first = MailManReader.ReadInbox(
            Inbox("12", MessageRow("14", "999999999999999", "1", "A | café", "Émile", "08 Dec"), MessageRow("12", "73", "0", "", "", "")),
            0);
        Require(first.Entries.Count == 2 && first.NextBefore == 12, "The inbox lost rows or its continuation.");
        Require(string.IsNullOrEmpty(first.Status), "A valid inbox reported an error.");
        var selected = first.Entries[0];
        Require(selected.Sequence == 14 && selected.Id == 999999999999999L && selected.IsNew &&
            selected.Subject == "A | café" && selected.Sender == "Émile" && selected.Sent == "08 Dec",
            "The inbox entry lost its identity, unread flag, or display fields.");
        Require(!first.Entries[1].IsNew && first.Entries[1].Subject.Length == 0,
            "The parser lost the read flag or replaced a blank subject.");

        var last = MailManReader.ReadInbox(Inbox("", MessageRow("8", "74", "0", "Older", "", "")), first.NextBefore);
        Require(last.Entries.Count == 1 && last.Entries[0].Sequence == 8 && last.NextBefore == 0,
            "The inbox did not finish at the last page.");
    }

    private static void DistinguishesEmptyAndUnavailableInbox()
    {
        var empty = MailManReader.ReadInbox(Inbox(""), 0);
        Require(empty.Entries.Count == 0 && empty.NextBefore == 0, "An empty inbox contained rows or a continuation.");

        Require(string.IsNullOrEmpty(empty.Status), "An empty inbox reported an error.");
        foreach (string token in new[] { "NO_ACCESS", "NO_BASKET", "INVALID", "ERROR", "TOO_LARGE" })
        {
            var unavailable = MailManReader.ReadInbox("INBOX|1|" + token + "|", 0);
            Require(unavailable.Entries.Count == 0 && unavailable.NextBefore == 0,
                "An unavailable inbox contained rows or a continuation.");
            Require(!string.IsNullOrEmpty(unavailable.Status),
                "The inbox did not report " + token + " as an error.");
        }
    }

    private static void RejectsMalformedInboxRows()
    {
        foreach (string row in new[]
        {
            MessageRow("0", "72", "1", "", "", ""),
            MessageRow("14", "0", "1", "", "", ""),
            MessageRow("14", "1000000000000000", "1", "", "", ""),
            MessageRow("2147483648", "72", "1", "", "", ""),
            MessageRow("14", "72", "2", "", "", ""),
            "MSG|14|72|1||",
            "ITEM|14|72|1|||",
            "MSG|14|72|1||||"
        })
        {
            Rejects(() => MailManReader.ReadInbox(Inbox("", row), 0));
        }

        Rejects(() => MailManReader.ReadInbox("INBOX|2|OK|", 0));
        Rejects(() => MailManReader.ReadInbox("INBOX|1|MESSAGE|", 0));
        Rejects(() => MailManReader.ReadInbox("INBOX|1|NO_ACCESS|14", 0));
        Rejects(() => MailManReader.ReadInbox(
            Lines("INBOX|1|NO_ACCESS|", MessageRow("14", "72", "1", "", "", "")), 0));
    }

    private static void RejectsInvalidInboxContinuation()
    {
        string older = MessageRow("12", "73", "0", "", "", "");
        string newer = MessageRow("14", "72", "1", "", "", "");
        Rejects(() => MailManReader.ReadInbox(Inbox("12"), 0));
        Rejects(() => MailManReader.ReadInbox(Inbox("13", newer, older), 0));
        Rejects(() => MailManReader.ReadInbox(Inbox("-12", older), 0));
        Rejects(() => MailManReader.ReadInbox(Inbox("2147483648", older), 0));
        Rejects(() => MailManReader.ReadInbox(Inbox("", older, newer), 0));
        Rejects(() => MailManReader.ReadInbox(Inbox("", newer, newer), 0));
        Rejects(() => MailManReader.ReadInbox(Inbox("14", newer), 14));
    }

    private static void PreservesPlainTextAndBlankLinesAcrossPages()
    {
        var cursors = new List<int>();
        var message = MailManReader.ReadMessage(Selected, after =>
        {
            cursors.Add(after);
            switch (after)
            {
                case 0:
                    return Body("4", "14", "999999999999999", BodyRow("1", "<b>café | &</b>"), BodyRow("4", ""));
                case 4:
                    return Body("", "14", "999999999999999", BodyRow("7", "  line after a blank line  "), BodyRow("9", ""));
                default:
                    throw new InvalidOperationException("Unexpected message continuation " + after + ".");
            }
        });

        Require(cursors.SequenceEqual(new[] { 0, 4 }), "Message paging did not follow the last line number.");
        Require(string.IsNullOrEmpty(message.Status), "A valid message reported an error.");
        Require(message.Subject == "Subject" && message.Sender == "Sender" && message.Sent == "Sent",
            "Message header metadata differs.");
        Require(message.Text == "<b>café | &</b>\r\n\r\n  line after a blank line  \r\n",
            "The message did not preserve literal markup, whitespace, and CRLF line boundaries.");

        var empty = MailManReader.ReadMessage(Selected, _ => Body("", "14", "999999999999999"));
        Require(string.IsNullOrEmpty(empty.Status) && empty.Text.Length == 0, "The empty message gained text.");
    }

    private static void RejectsMalformedEncodingAndRowSeparators()
    {
        foreach (string invalid in new[] { "YQ", "YQ=+", "Y Q==", "wyg=", "/w==" })
        {
            Rejects(() => MailManReader.ReadInbox(Inbox("", "MSG|14|72|1|" + invalid + "||"), 0));
            Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("", "14", "999999999999999", "LINE|1|" + invalid)));
        }

        string inbox = Inbox("", MessageRow("14", "72", "1", "", "", ""));
        Rejects(() => MailManReader.ReadInbox(inbox.Replace("\r\n", "\n"), 0));
        string body = Body("", "14", "999999999999999", BodyRow("1", "text"));
        Rejects(() => MailManReader.ReadMessage(Selected, _ => body.Replace("\r\n", "\n")));
    }

    private static void RejectsMismatchedMessageAndLineSequences()
    {
        Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("", "15", "999999999999999")));
        Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("", "14", "73")));
        Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("", "14", "1000000000000000")));
        Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("4", "14", "999999999999999")));
        Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("4", "14", "999999999999999", BodyRow("1", "text"))));
        Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("2147483648", "14", "999999999999999", BodyRow("1", "text"))));
        Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("", "14", "999999999999999", BodyRow("0", ""))));
        Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("", "14", "999999999999999", BodyRow("2147483648", ""))));
        Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("", "14", "999999999999999", BodyRow("2", ""), BodyRow("1", ""))));
        Rejects(() => MailManReader.ReadMessage(Selected, after =>
            after == 0 ? Body("4", "14", "999999999999999", BodyRow("4", "text")) : Body("", "14", "999999999999999", BodyRow("4", ""))));
        Rejects(() => MailManReader.ReadMessage(Selected, after =>
            after == 0 ? Body("4", "14", "999999999999999", BodyRow("4", "text")) : Body("", "14", "73", BodyRow("5", ""))));
    }

    private static void DropsPartialBodyOnLaterServerFailure()
    {
        string first = Body("4", "14", "999999999999999", BodyRow("4", "first-page text"));
        foreach (string token in new[] { "NO_ACCESS", "NO_BASKET", "NOT_FOUND", "INVALID", "ERROR", "TOO_LARGE" })
        {
            string failure = "BODY|1|" + token + "||||||";
            var direct = MailManReader.ReadMessage(Selected, _ => failure);
            var later = MailManReader.ReadMessage(Selected, after => after == 0 ? first : failure);
            Require(!string.IsNullOrEmpty(later.Status) && direct.Status == later.Status &&
                string.IsNullOrEmpty(direct.Text) && string.IsNullOrEmpty(later.Text),
                "A later " + token + " response lost its status or exposed a partial message.");
        }

        Rejects(() => MailManReader.ReadMessage(Selected, _ => Lines("BODY|1|NOT_FOUND||||||", BodyRow("1", ""))));
        Rejects(() => MailManReader.ReadMessage(Selected, _ => "BODY|1|NOT_FOUND||14||||"));
    }

    private static void EnforcesResponseAndRowLimits()
    {
        string[] inboxRows = Enumerable.Range(1, 25).Reverse()
            .Select(sequence => MessageRow(sequence.ToString(), "72", "1", "", "", ""))
            .ToArray();
        var inbox = MailManReader.ReadInbox(Inbox("", inboxRows.Take(24).ToArray()), 0);
        Require(inbox.Entries.Count == 24, "An inbox page rejected its last allowed row.");
        Rejects(() => MailManReader.ReadInbox(Inbox("", inboxRows), 0));
        Rejects(() => MailManReader.ReadInbox(Inbox("", MessageRow("14", "72", "1", new string('s', 6200), "", "")), 0));

        string[] bodyRows = Enumerable.Range(1, 65)
            .Select(line => BodyRow(line.ToString(), "x"))
            .ToArray();
        var message = MailManReader.ReadMessage(Selected, _ => Body("", "14", "999999999999999", bodyRows.Take(64).ToArray()));
        Require(message.Text.Split(new[] { "\r\n" }, StringSplitOptions.None).Length == 64,
            "A message page rejected its last allowed line.");
        Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("", "14", "999999999999999", bodyRows)));
        Rejects(() => MailManReader.ReadMessage(Selected, _ => Body("", "14", "999999999999999", BodyRow("1", new string('x', 6200)))));
    }

    private static void EnforcesMessagePageLimit()
    {
        int calls = 0;
        var message = MailManReader.ReadMessage(Selected, after =>
        {
            calls++;
            Require(calls <= 128, "An oversized message did not stop at the page limit.");
            string next = (after + 1).ToString();
            return Body(next, "14", "999999999999999", BodyRow(next, "more"));
        });

        Require(calls == 128 && !string.IsNullOrEmpty(message.Status) && string.IsNullOrEmpty(message.Text),
            "An oversized message did not report the limit or exposed a partial body.");
    }

    private static void EnforcesTotalMessageLength()
    {
        int calls = 0;
        string longLine = new string('x', 6000);
        var message = MailManReader.ReadMessage(Selected, after =>
        {
            calls++;
            string line = (after + 1).ToString();
            return Body(after < 99 ? line : "", "14", "999999999999999", BodyRow(line, longLine));
        });

        Require(calls == 88 && !string.IsNullOrEmpty(message.Status) && string.IsNullOrEmpty(message.Text),
            "A message over the assembled character limit did not report the limit or exposed partial text.");
    }

    private static string Inbox(string nextBefore, params string[] rows)
    {
        return Lines("INBOX|1|OK|" + nextBefore, rows);
    }

    private static string MessageRow(string sequence, string id, string isNew, string subject, string sender, string sent)
    {
        return string.Join("|", "MSG", sequence, id, isNew, Encode(subject), Encode(sender), Encode(sent));
    }

    private static string Body(string nextAfter, string sequence, string id, params string[] rows)
    {
        return Lines(string.Join("|", "BODY", "1", "OK", nextAfter, sequence, id,
            Encode("Subject"), Encode("Sender"), Encode("Sent")), rows);
    }

    private static string BodyRow(string line, string text)
    {
        return "LINE|" + line + "|" + Encode(text);
    }

    private static string Lines(string header, params string[] rows)
    {
        return string.Join("\r\n", new[] { header }.Concat(rows));
    }

    private static string Encode(string text)
    {
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(text));
    }

    private static void Rejects(Action read)
    {
        try
        {
            read();
        }
        catch (InvalidDataException)
        {
            return;
        }

        throw new InvalidOperationException("The parser accepted an invalid MailMan response.");
    }

    private static void ReadsPagedNativeReports()
    {
        string content = Convert.ToBase64String(Encoding.UTF8.GetBytes("Report café"));
        var page = MailManReader.ReadNativeReport("REPORT|2|OK|16|" + content);
        Require(page.After == "16" && page.Body == "Report café" && page.Error == "",
            "The report lost its continuation or Unicode text.");
        Require(MailManReader.ReadNativeReport("REPORT|1|OK|" + content).After == "",
            "The legacy report unexpectedly gained a cursor.");
        var denied = MailManReader.ReadNativeReport("REPORT|2|NO_ACCESS||");
        Require(denied.Body == "" && denied.After == "" && denied.Error.Length != 0,
            "A denial returned data or paging state.");
        Rejects(() => MailManReader.ReadNativeReport("REPORT|2|NO_ACCESS|16|"));
        Rejects(() => MailManReader.ReadNativeReport("REPORT|2|OK|bad cursor|" + content));
        Rejects(() => MailManReader.ReadNativeReport("REPORT|2|OK|16|"));
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
