using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VistaStartup
{
    public partial class VistaMenuForm : Form
    {
        private readonly Func<VistaMenuGroup, Task<VistaMenuPage>> openGroup;
        private readonly Func<string, Task<VistaMenuPage>> submit;
        private readonly Func<VistaMenuChoice, Task<VistaMenuPage>> select;
        private readonly Func<int, Task<VistaMenuPage>> breadcrumb;
        private readonly Func<Task<VistaMenuPage>> back;
        private readonly Func<bool, Task<VistaMenuPage>> turnMatchPage;
        private readonly Func<string, Form> createWorkflow;
        private readonly Func<string, string, Task<FileManFileSearch>> searchFiles;
        private readonly Func<string, string, Task<FileManFileDescription>> readFile;
        private readonly Func<string, string, Task<KernelInformationPage>> readKernelInformation;
        private readonly Func<string, string, string, Task<NativeReportPage>> readInlineReport;
        private UserControl activeOption;
        private VistaMenuPage currentPage;
        private bool requestInProgress;
        private bool sessionEnded;

        public VistaMenuForm()
        {
            InitializeComponent();
        }

        internal VistaMenuForm(VistaMenuPage firstPage, Func<VistaMenuGroup, Task<VistaMenuPage>> openGroup,
            Func<string, Task<VistaMenuPage>> submit, Func<VistaMenuChoice, Task<VistaMenuPage>> select,
            Func<int, Task<VistaMenuPage>> breadcrumb, Func<Task<VistaMenuPage>> back,
            Func<bool, Task<VistaMenuPage>> turnMatchPage,
            Func<string, Form> createWorkflow, Func<string, string, Task<FileManFileSearch>> searchFiles,
            Func<string, string, Task<FileManFileDescription>> readFile,
            Func<string, string, Task<KernelInformationPage>> readKernelInformation,
            Func<string, string, string, Task<NativeReportPage>> readInlineReport) : this()
        {
            this.openGroup = openGroup ?? throw new ArgumentNullException(nameof(openGroup));
            this.submit = submit ?? throw new ArgumentNullException(nameof(submit));
            this.select = select ?? throw new ArgumentNullException(nameof(select));
            this.breadcrumb = breadcrumb ?? throw new ArgumentNullException(nameof(breadcrumb));
            this.back = back ?? throw new ArgumentNullException(nameof(back));
            this.turnMatchPage = turnMatchPage;
            this.createWorkflow = createWorkflow;
            this.searchFiles = searchFiles ?? throw new ArgumentNullException(nameof(searchFiles));
            this.readFile = readFile ?? throw new ArgumentNullException(nameof(readFile));
            this.readKernelInformation = readKernelInformation ?? throw new ArgumentNullException(nameof(readKernelInformation));
            this.readInlineReport = readInlineReport ?? throw new ArgumentNullException(nameof(readInlineReport));
            DisplayPage(firstPage ?? throw new ArgumentNullException(nameof(firstPage)));
            SetNavigationEnabled(true);
        }

        private void VistaMenuForm_Shown(object sender, EventArgs e)
        {
            FocusPrompt();
        }

        private void SignOutButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void PrimaryButton_Click(object sender, EventArgs e)
        {
            await NavigateAsync(() => openGroup(VistaMenuGroup.Primary));
        }

        private async void SecondaryButton_Click(object sender, EventArgs e)
        {
            await NavigateAsync(() => openGroup(VistaMenuGroup.Secondary));
        }

        private async void CommonButton_Click(object sender, EventArgs e)
        {
            await NavigateAsync(() => openGroup(VistaMenuGroup.Common));
        }

        private async void BreadcrumbLinks_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (e.Link.LinkData is int index)
                await NavigateAsync(() => breadcrumb(index));
        }

        private async void EnterButton_Click(object sender, EventArgs e)
        {
            string command = optionTextBox.Text;
            await NavigateAsync(() => submit(command));
        }

        private async void ClearMatchesLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            await NavigateAsync(() => submit(string.Empty));
        }

        private async void MatchPageLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            bool next = ReferenceEquals(sender, nextMatchesLink);
            if (turnMatchPage != null && currentPage != null && currentPage.ShowsMatches
                && (next ? currentPage.HasMoreMatches : currentPage.HasPreviousMatches))
                await NavigateAsync(() => turnMatchPage(next));
        }

        private void OptionTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Modifiers != Keys.None || (e.KeyCode != Keys.Up && e.KeyCode != Keys.Down))
                return;

            e.SuppressKeyPress = true;
            int direction = e.KeyCode == Keys.Down ? 1 : -1;
            FocusChoice(direction == 1 ? -1 : 0, direction);
        }

        private async void OptionGrid_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                await ChooseAsync(e.RowIndex, e.ColumnIndex);
        }

        private async void OptionGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Modifiers != Keys.None || currentPage == null)
                return;
            var cell = optionGrid.CurrentCell;
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (cell != null)
                    await ChooseAsync(cell.RowIndex, cell.ColumnIndex);
            }
            else if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true;
                int direction = e.KeyCode == Keys.Down ? 1 : -1;
                int index = cell == null ? (direction == 1 ? -1 : 0)
                    : cell.RowIndex * optionGrid.ColumnCount + cell.ColumnIndex;
                FocusChoice(index, direction);
            }
        }

        protected override bool ProcessCmdKey(ref Message message, Keys keyData)
        {
            if (activeOption != null)
            {
                if (keyData == Keys.Escape)
                {
                    NativeOption_CloseRequested(activeOption, EventArgs.Empty);
                    return true;
                }
                return base.ProcessCmdKey(ref message, keyData);
            }
            if (keyData == Keys.Enter && optionGrid.ContainsFocus)
            {
                OptionGrid_KeyDown(optionGrid, new KeyEventArgs(Keys.Enter));
                return true;
            }
            if (keyData == Keys.Escape && !sessionEnded)
            {
                EscapePressed();
                return true;
            }
            return base.ProcessCmdKey(ref message, keyData);
        }

        private async void EscapePressed()
        {
            if (requestInProgress || currentPage == null)
                return;
            if (currentPage.ShowsMatches)
                await NavigateAsync(() => submit(string.Empty));
            else if (optionTextBox.TextLength != 0)
            {
                optionTextBox.Clear();
                FocusPrompt();
            }
            else if (currentPage.CanGoBack)
                await NavigateAsync(back);
            else
                FocusPrompt();
        }

        private Task ChooseAsync(int row, int column)
        {
            var choice = ChoiceAt(row, column);
            if (requestInProgress || sessionEnded || choice == null)
                return Task.CompletedTask;
            if (!string.IsNullOrEmpty(choice.Restriction))
            {
                statusLabel.Text = choice.Restriction;
                FocusPrompt();
                return Task.CompletedTask;
            }
            return NavigateAsync(() => select(choice));
        }

        private VistaMenuChoice ChoiceAt(int row, int column)
        {
            if (currentPage == null || row < 0 || column < 0 || column >= optionGrid.ColumnCount)
                return null;
            int index = row * optionGrid.ColumnCount + column;
            return index < currentPage.Choices.Count ? currentPage.Choices[index] : null;
        }

        private void FocusChoice(int startIndex, int direction)
        {
            if (requestInProgress || sessionEnded || currentPage == null)
                return;
            int count = currentPage.Choices.Count;
            for (int step = 1; step <= count; step++)
            {
                int index = (startIndex + direction * step + count) % count;
                if (!string.IsNullOrEmpty(currentPage.Choices[index].Restriction))
                    continue;
                int columns = optionGrid.ColumnCount;
                optionGrid.CurrentCell = optionGrid[index % columns, index / columns];
                optionGrid.Focus();
                return;
            }
        }

        private async Task NavigateAsync(Func<Task<VistaMenuPage>> request)
        {
            if (requestInProgress || sessionEnded || activeOption != null || IsDisposed || Disposing || currentPage == null)
                return;

            requestInProgress = true;
            SetNavigationEnabled(false);
            try
            {
                VistaMenuPage nextPage = await request();
                if (IsDisposed || Disposing)
                    return;
                if (nextPage == null)
                    throw new InvalidOperationException("The menu service returned no page.");
                if (nextPage.EndsSession)
                {
                    Close();
                    return;
                }
                DisplayPage(nextPage);
                optionTextBox.Clear();
                if (nextPage.WorkflowOption == "DILIST")
                {
                    ShowNativeOption(fileAttributes);
                    fileAttributes.BeginView(searchFiles, readFile);
                }
                else if (VistaMenuNavigation.KernelInformationTitle(nextPage.WorkflowOption) is string informationTitle)
                {
                    ShowNativeOption(kernelInformation);
                    kernelInformation.BeginView(nextPage.WorkflowOption, informationTitle, readKernelInformation);
                }
                else if (VistaMenuNavigation.InlineReportTitle(nextPage.WorkflowOption) is string reportTitle)
                {
                    string option = nextPage.WorkflowOption;
                    string prompt = "";
                    switch (option)
                    {
                        case "XQTLIST": prompt = "Menu template"; break;
                        case "ENPM1": prompt = "Equipment ID"; break;
                        case "ENPM2": prompt = "Equipment category"; break;
                        case "ENPM3": prompt = "PM reference, prefix, ALL, or first|last reference"; break;
                        case "XTPM PATCH INQUIRY": prompt = "Patch name"; break;
                        case "FHING5": prompt = "Sort by A (name), F (food group), or V (vendor)"; break;
                        case "FHING51": prompt = "Sort by A (name), F (food group), or V (vendor)"; break;
                        case "FHING52": prompt = "Sort by A (name), F (food group), or V (vendor)"; break;
                        case "FHPRC3": prompt = "Menu date"; break;
                        case "PSNONDF": prompt = "Include all drugs? Y/N"; break;
                        case "ENPLM20": prompt = "Project number or name"; break;
                        case "ENSPUTL4": prompt = "Enter for all buildings, or enter a name or first name|last name"; break;
                        case "ENY2KNULL": prompt = "Yes to continue when prompted, No to cancel, or ? for help"; break;
                        case "DENTTYPE": prompt = "Press Enter to run the report, or enter ? for help."; break;
                        case "DENTEXM RPT": prompt = "Dental site or station number, or ? for help"; break;
                        case "ENINVINV": prompt = "Equipment lookup or add |1, |2, |3, |DETAILS or |COMPONENTS"; break;
                        case "ENFS-2162-DISPLAY": prompt = "Local Engineering accident report number or prefix"; break;
                        case "ENEQ-FAILURE": prompt = "Enter ? for scope, dates, threshold, and vendor"; break;
                        case "ENEQ-SYSTEM": prompt = "ALL or equipment lookup. Enter ALL|? for field and width choices."; break;
                        case "ENEQHID": prompt = "Equipment entry number or lookup value"; break;
                        case "ENDSY": prompt = "Work order number, or add |AC for accounting"; break;
                        case "ENPROJSTAT": prompt = "Project number or prefix (? for pages)"; break;
                        case "FHADMR2": prompt = "Start date|end date|ALL or communication office"; break;
                        case "FHADMR3": prompt = "Start date|end date|ALL or communication office"; break;
                        case "FHADMR5": prompt = "Start date|end date|ALL or communication office"; break;
                        case "FHCMRR2": prompt = "Start month|end month (YYYY-MM)"; break;
                        case "FHING11": prompt = "Ingredient name, #number, or ??"; break;
                        case "FHING13": prompt = "W for worksheet, R for report, or ?"; break;
                        case "FHMTKT": prompt = "ALL or N|diet name"; break;
                        case "FHPRC11": prompt = "Date|production facility (YYYY-MM-DD)"; break;
                        case "FHPRO6": prompt = "Nutrition location name or #ID, ALL, or ? for help"; break;
                        case "FHMTKTR": prompt = "Date|meal|scope, or ? for the available choices"; break;
                        case "SDCLINIC": prompt = "Clinic name, ALL, or division,clinic"; break;
                        case "SDCLINLIST": prompt = "Division name, #ID, or ALL"; break;
                        case "SD CLN STOP CODE REP": prompt = "A for active, I for inactive, B for both"; break;
                        case "SD DISPLAY AVAIL REPORT": prompt = "Clinic, ALL, or DIV:#ID, then dates. Enter ? for syntax."; break;
                        case "SD NOSHOW REPORT": prompt = "Clinic, ALL, or DIV:#ID, then dates. Enter ? for syntax."; break;
                        case "SDLIST": prompt = "Clinic, ALL, or DIV:#ID, then date. Enter ? for syntax."; break;
                        case "SDAM CANCELLED CLINIC RPT": prompt = "Clinic, ALL, or DIV:#ID, then dates. Enter ? for syntax."; break;
                        case "SDAM RPT WAITING TIME": prompt = "Clinic, ALL, or DIV:#ID, then dates. Enter ? for syntax."; break;
                        case "SDCLINIC ASSIGNMENT": prompt = "Clinic, ALL, or DIV:#ID. Enter ? for date and detail choices."; break;
                        case "DIINQUIRE": prompt = "File number or name|record, #number, or [saved selection]. Enter ? for details."; break;
                        case "DIPRINT": prompt = "File number or name|fields or [print template]. Enter ? for sorting."; break;
                        case "DISEARCH": prompt = "File number or name|criteria or [saved search]. Enter ? for syntax."; break;
                        case "DDXP FORMAT DOCUMENTATION": prompt = "Format name, ALL, or ??"; break;
                        case "DIFG DISPLAY": prompt = "Filegram template name or ??"; break;
                        case "DIFG VIEW": prompt = "Filegram date, #record number, or ??"; break;
                        case "XQHELP-LIST": prompt = "Help Frame name|format (T, R, or C)"; break;
                        case "XQHELP-XREF": prompt = "Package name, namespace prefix, or ALL"; break;
                        case "XQHELP-UPDATE": prompt = "Start date|end date (YYYY-MM-DD), or blank for all"; break;
                        case "XUPRINT": prompt = "Option prefix|sort|from|to. Enter ? for syntax."; break;
                        case "XUXREF": prompt = "Package or option name, or ?"; break;
                        case "XQ LIST UNREFERENCED OPTIONS": prompt = "Package name, option name, or ALL"; break;
                        case "XTPM PATCH STATISTICS": prompt = "Reporting group(s)|start date|end date, or ?"; break;
                        case "XU CHECKSUM REPORT": prompt = "Routine name, prefix, ALL, or ?"; break;
                        case "DG ABSENCE OUTPUT": prompt = "Date of absence, optionally with time. Blank uses today."; break;
                        case "DG ASIH LIST": prompt = "Date of ASIH, optionally with time. Blank uses today."; break;
                        case "DG DISPOSITION SUMMARY": prompt = "Start date|end date, or a month (YYYY-MM)"; break;
                        case "DG INPATIENT HISTORICAL": prompt = "Date and optional time|ward|division"; break;
                        case "DG INPATIENT LIST": prompt = "WARD or NAME, with optional |start|end|division|BREAKOUT"; break;
                        case "DG INPATIENT INQUIRY EXTENDED": prompt = "Patient name or #record, with optional |#admission"; break;
                        case "DG PTF COMPREHENSIVE INQUIRY": prompt = "Patient name or #record, with optional |#PTF and |section"; break;
                        case "DG REGISTRATION VIEW": prompt = "Patient name or #record|section, or ? for sections"; break;
                        case "DG TREATING PRINT": prompt = "First name|last name, or press Enter for all specialties"; break;
                        case "DG SCHED ADMIT STATS": prompt = "Start date|end date (YYYY-MM-DD), or press Enter for defaults"; break;
                        case "DG BED AVAILABILITY": prompt = "Enter A, W, S, or B with selection filters. Enter ? for syntax."; break;
                        case "ENEQ-REPLACE": prompt = "ALL or start date|end date (YYYY-MM-DD)"; break;
                        case "ENEQ-WARRANTY": prompt = "ALL or start date|end date (YYYY-MM-DD)"; break;
                        case "ENPMHOURS": prompt = "ALL, shop, or shop|start month|end month"; break;
                        case "ENFS-2162-ACC. NATURE SUMMARY": prompt = "Enter ? for interval and filter instructions"; break;
                        case "ENFS-2162-INJURY SUMMARY": prompt = "Enter ? for interval and filter instructions"; break;
                        case "ENFS-2162-LOCATION SUMMARY": prompt = "Enter ? for interval and filter instructions"; break;
                        case "ENFS-2162-SERVICE SUMMARY": prompt = "Enter ? for interval and filter instructions"; break;
                        case "PSNCLPR": prompt = "P for primary, S for secondary, B for both"; break;
                        case "XMQACTIVE":
                        case "XMQDISP": prompt = "Press Enter to refresh, or enter ?"; break;
                        case "PSNNFL": prompt = "C for drug class, N for name"; break;
                        case "PSN MED GUIDE": prompt = "VA product name, #record number, or ??"; break;
                        case "PSO MGMT REPORT RX COUNTS": prompt = "Division|start date|end date (YYYY-MM-DD), or ?"; break;
                        case "PSO MGMT MONTHLY RX COUNTS": prompt = "Division|start month|end month (YYYY-MM), or ?"; break;
                        case "PSO SYNONYM": prompt = "Synonym prefix, or press Enter for all"; break;
                        case "PSO ALPHA":
                        case "PSO INACTIVE":
                        case "PSO NONFORM": prompt = "Drug name prefix, or press Enter for all"; break;
                        case "HL EDIT APPL PARAM": prompt = "Application name, #record number, or ??"; break;
                        case "HL EDIT LOGICAL LINKS": prompt = "Link name, #record number, or ??"; break;
                        case "PSNVIEW": prompt = "G|drug name or C|class code"; break;
                        case "PSNLOOK": prompt = "Local drug name or synonym"; break;
                        case "PSNACT": prompt = "P|product, C|CMOP ID, N|NDC, or U|UPN"; break;
                        case "PSJI DRUG FORM": prompt = "A or S. Enter ROOMS to list IV rooms, or ? for report fields and sort."; break;
                        case "XMMGR-BKFILER-ACT": prompt = "Run date (YYYY-MM-DD), blank for yesterday"; break;
                        case "XMMGR-BKFILER-STAT": prompt = "Run date (YYYY-MM-DD), blank for yesterday"; break;
                        case "XMQHIST": prompt = "Month or year, optionally start,end"; break;
                        case "XMMGR-LARGE-MESSAGE-REPORT": prompt = "Start date and minimum body lines (YYYY-MM-DD,lines)"; break;
                        case "XMLIST": prompt = "Transcript number (#ID, or blank to list)"; break;
                        case "LBRY RECIPIENTS": prompt = "Library site and order (e.g. #1,TITLE or ?)"; break;
                        case "LBRY TITLES ALPHABETICAL": prompt = "Site, DETAILED or BRIEF. Enter ? to list sites."; break;
                        case "LBRY TITLES LOCATION": prompt = "Site, DETAILED or BRIEF, and optional first and last location."; break;
                        case "LBRY GAPS LIST":
                        case "LBRY FOR-YOUR-INFORMATION": prompt = "Library site name or #ID. Enter ? to list sites."; break;
                        case "LBRY MEDICAL TITLES": prompt = "Site, TITLE or SUBJECT, DETAILED or BRIEF. Enter ? for details."; break;
                        case "LBRY PATIENT TITLES": prompt = "Site, ALL or PHE, DETAILED or BRIEF. Enter ? for details."; break;
                        case "LBRY UNION LISTS": prompt = "Site, DETAILED or BRIEF. Enter ? to list sites."; break;
                        case "LBRY NEW LOCAL TITLES": prompt = "Library site name or #ID. Enter ? to list sites."; break;
                    }
                    ShowNativeOption(inlineReport);
                    inlineReport.BeginView(reportTitle, prompt, (value, after) => readInlineReport(option, value, after),
                        option == "PSN MED GUIDE", option == "XMQACTIVE" || option == "XMQDISP" || option == "ENY2KNULL"
                            || option == "DENTEXM RPT");
                }
                else if (nextPage.WorkflowOption != null)
                {
                    using (Form workflow = createWorkflow?.Invoke(nextPage.WorkflowOption))
                    {
                        if (workflow == null)
                            throw new InvalidOperationException("The VistA workflow is unavailable.");
                        if (workflow.ShowDialog(this) == DialogResult.Abort)
                            throw new VistaMenuSessionEndedException();
                    }
                }
            }
            catch (VistaMenuSessionEndedException)
            {
                if (IsDisposed || Disposing)
                    return;
                DisplaySessionEnded();
            }
            catch (Exception)
            {
                if (!IsDisposed && !Disposing)
                {
                    if (activeOption != null)
                        NativeOption_CloseRequested(activeOption, EventArgs.Empty);
                    statusLabel.Text = "VistA could not complete that request. Please try again.";
                }
            }
            finally
            {
                requestInProgress = false;
                if (!IsDisposed && !Disposing && !sessionEnded && activeOption == null)
                {
                    SetNavigationEnabled(true);
                    FocusPrompt();
                }
            }
        }

        private void ShowNativeOption(UserControl option)
        {
            activeOption = option;
            AcceptButton = null;
            bodyLayout.Hide();
            option.Show();
            option.BringToFront();
        }

        private void NativeOption_CloseRequested(object sender, EventArgs e)
        {
            if (activeOption == null || IsDisposed || Disposing)
                return;

            bool connectionEnded;
            if (activeOption == fileAttributes)
            {
                connectionEnded = fileAttributes.SessionEnded;
                fileAttributes.ResetView();
            }
            else if (activeOption == kernelInformation)
            {
                connectionEnded = kernelInformation.SessionEnded;
                kernelInformation.ResetView();
            }
            else
            {
                connectionEnded = inlineReport.SessionEnded;
                inlineReport.ResetView();
            }
            activeOption.Hide();
            activeOption = null;
            bodyLayout.Show();
            AcceptButton = enterButton;
            if (connectionEnded)
                DisplaySessionEnded();
            else
            {
                SetNavigationEnabled(true);
                FocusPrompt();
            }
        }

        private void DisplaySessionEnded()
        {
            sessionEnded = true;
            currentPage = null;
            SetNavigationEnabled(false);
            optionGrid.Rows.Clear();
            optionGrid.Visible = false;
            optionTextBox.Clear();
            promptLayout.Visible = false;
            breadcrumbViewport.Visible = false;
            matchesLayout.Visible = false;
            breadcrumbLinks.Text = string.Empty;
            menuTitleLabel.Text = "Sign in again";
            promptLabel.Text = "Your VistA connection ended. Select Sign out to return to the cover.";
            statusLabel.Text = string.Empty;
            signOutButton.Focus();
        }

        private void SetNavigationEnabled(bool enabled)
        {
            primaryButton.Enabled = enabled;
            secondaryButton.Enabled = enabled;
            commonButton.Enabled = enabled;
            breadcrumbLinks.Enabled = enabled;
            optionTextBox.ReadOnly = !enabled;
            enterButton.Enabled = enabled;
            clearMatchesLink.Enabled = enabled;
            previousMatchesLink.Enabled = enabled;
            nextMatchesLink.Enabled = enabled;
            optionGrid.Enabled = enabled;
        }

        private void FocusPrompt()
        {
            if (!sessionEnded && optionTextBox.CanFocus)
                optionTextBox.Focus();
        }

        private void DisplayPage(VistaMenuPage page)
        {
            currentPage = page;
            menuTitleLabel.Text = page.Title;
            statusLabel.Text = page.Status;
            matchesLayout.Visible = page.ShowsMatches;
            previousMatchesLink.Visible = page.ShowsMatches && turnMatchPage != null && page.HasPreviousMatches;
            nextMatchesLink.Visible = page.ShowsMatches && turnMatchPage != null && page.HasMoreMatches;
            breadcrumbViewport.Visible = page.Breadcrumbs.Count > 1;
            DisplayBreadcrumbs(page);
            MarkMenuGroup(primaryButton, page.Group == VistaMenuGroup.Primary);
            MarkMenuGroup(secondaryButton, page.Group == VistaMenuGroup.Secondary);
            MarkMenuGroup(commonButton, page.Group == VistaMenuGroup.Common);

            optionGrid.SuspendLayout();
            try
            {
                optionGrid.Rows.Clear();
                int columns = optionGrid.ColumnCount;
                int rowCount = (page.Choices.Count + columns - 1) / columns;
                if (rowCount > 0)
                    optionGrid.Rows.Add(rowCount);
                for (int index = 0; index < page.Choices.Count; index++)
                {
                    var choice = page.Choices[index];
                    var cell = optionGrid[index % columns, index / columns];
                    string title = string.IsNullOrEmpty(choice.Synonym) ? choice.Text
                        : choice.Synonym + "  " + choice.Text;
                    if (page.ShowsMatches && !string.IsNullOrEmpty(choice.OptionName))
                        title += " [" + choice.OptionName + "]";
                    string details = page.ShowsMatches || choice.Group != page.Group ? choice.Description : string.Empty;
                    if (!string.IsNullOrEmpty(choice.Restriction))
                        details = string.IsNullOrEmpty(details) ? choice.Restriction : choice.Restriction + ". " + details;
                    cell.Value = title + (choice.IsMenu ? " submenu" : string.Empty)
                        + (string.IsNullOrEmpty(details) ? string.Empty : ". " + details);
                    cell.ToolTipText = cell.Value as string;
                }
                optionGrid.CurrentCell = null;
                optionGrid.ClearSelection();
            }
            finally
            {
                optionGrid.ResumeLayout();
            }
            if (page.Choices.Count == 0 && string.IsNullOrWhiteSpace(statusLabel.Text))
                statusLabel.Text = "No menu choices are available.";
        }

        private void DisplayBreadcrumbs(VistaMenuPage page)
        {
            const string separator = "  \u203a  ";
            breadcrumbViewport.AutoScrollPosition = Point.Empty;
            breadcrumbLinks.Text = string.Join(separator, page.Breadcrumbs);
            breadcrumbLinks.Links.Clear();
            int start = 0;
            for (int index = 0; index + 1 < page.Breadcrumbs.Count; index++)
            {
                string label = page.Breadcrumbs[index];
                if (label.Length != 0)
                    breadcrumbLinks.Links.Add(start, label.Length, index);
                start += label.Length + separator.Length;
            }
        }

        private void MarkMenuGroup(Button button, bool selected)
        {
            button.BackColor = selected ? button.FlatAppearance.MouseOverBackColor : menuRail.BackColor;
            button.ForeColor = selected ? breadcrumbLinks.LinkColor : ForeColor;
            button.FlatAppearance.BorderSize = selected ? 1 : 0;
            button.AccessibleDescription = selected ? "Current menu group" : string.Empty;
        }

        private void OptionGrid_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            e.Handled = true;
            e.PaintBackground(e.ClipBounds, false);
            var choice = ChoiceAt(e.RowIndex, e.ColumnIndex);
            if (choice == null)
                return;

            int inset = Math.Max(3, optionGrid.Font.Height / 5);
            var card = Rectangle.Inflate(e.CellBounds, -inset, -inset);
            if (card.Width < 36 || card.Height < 22)
                return;

            bool restricted = !string.IsNullOrEmpty(choice.Restriction);
            bool focused = optionGrid.Focused && (e.State & DataGridViewElementStates.Selected) != 0;
            bool highContrast = SystemInformation.HighContrast;
            Color fill = highContrast ? (focused ? SystemColors.Highlight : SystemColors.Window)
                : (focused ? primaryButton.FlatAppearance.MouseOverBackColor : restricted ? menuRail.BackColor : BackColor);
            Color text = highContrast ? (focused ? SystemColors.HighlightText : SystemColors.WindowText)
                : (restricted ? statusLabel.ForeColor : ForeColor);
            Color detailColor = highContrast ? text : statusLabel.ForeColor;
            using (var cardBrush = new SolidBrush(fill))
                e.Graphics.FillRectangle(cardBrush, card);
            using (var borderPen = new Pen(highContrast ? text : focused ? breadcrumbLinks.LinkColor : optionGrid.GridColor))
                e.Graphics.DrawRectangle(borderPen, card.X, card.Y, card.Width - 1, card.Height - 1);

            var label = Rectangle.Inflate(card, -3 * inset, -inset);
            if (choice.IsMenu && label.Width > 22)
            {
                TextRenderer.DrawText(e.Graphics, "\u203a", menuTitleLabel.Font,
                    new Rectangle(label.Right - 21, label.Top, 21, label.Height), highContrast ? text : breadcrumbLinks.LinkColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
                label.Width -= 23;
            }
            if (!string.IsNullOrWhiteSpace(choice.Synonym) && label.Width > 45)
            {
                int badgeWidth = Math.Min(label.Width / 3,
                    Math.Max(32, TextRenderer.MeasureText(choice.Synonym, menuRailLabel.Font).Width + 6));
                int badgeHeight = Math.Min(label.Height, menuRailLabel.Font.Height + 7);
                var badge = new Rectangle(label.Left, label.Top + (label.Height - badgeHeight) / 2, badgeWidth, badgeHeight);
                using (var badgeBrush = new SolidBrush(highContrast ? fill : menuRail.BackColor))
                    e.Graphics.FillRectangle(badgeBrush, badge);
                TextRenderer.DrawText(e.Graphics, choice.Synonym, menuRailLabel.Font, badge,
                    highContrast ? text : breadcrumbLinks.LinkColor, TextFormatFlags.VerticalCenter |
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);
                label.X += badgeWidth + 2 * inset;
                label.Width -= badgeWidth + 2 * inset;
            }
            const TextFormatFlags rowText = TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis |
                TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
            bool showPath = currentPage.ShowsMatches || choice.Group != currentPage.Group;
            string details = restricted ? choice.Restriction : showPath ? choice.Description : string.Empty;
            if (label.Width > 0 && label.Height > 0)
            {
                if (!string.IsNullOrWhiteSpace(details) && label.Height >= optionGrid.Font.Height + statusLabel.Font.Height)
                {
                    int half = label.Height / 2;
                    TextRenderer.DrawText(e.Graphics, choice.Text, optionGrid.Font,
                        new Rectangle(label.X, label.Y, label.Width, half), text, rowText);
                    TextRenderer.DrawText(e.Graphics, details, statusLabel.Font,
                        new Rectangle(label.X, label.Y + half, label.Width, label.Height - half), detailColor, rowText);
                }
                else if (TextRenderer.MeasureText(e.Graphics, choice.Text, optionGrid.Font).Width > label.Width)
                {
                    const TextFormatFlags wrapped = TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.WordBreak;
                    int textHeight = Math.Min(label.Height,
                        TextRenderer.MeasureText(e.Graphics, choice.Text, optionGrid.Font, label.Size, wrapped).Height);
                    label.Y += (label.Height - textHeight) / 2;
                    label.Height = textHeight;
                    TextRenderer.DrawText(e.Graphics, choice.Text, optionGrid.Font, label, text, wrapped);
                }
                else
                    TextRenderer.DrawText(e.Graphics, choice.Text, optionGrid.Font, label, text, rowText);
            }
            if (focused && ShowFocusCues)
                ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(card, -3, -3), text, fill);
        }
    }
}
