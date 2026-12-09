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
        private readonly Func<string, string, Task<string>> readMenuTemplate;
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
            Func<string, string, Task<string>> readMenuTemplate) : this()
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
            this.readMenuTemplate = readMenuTemplate ?? throw new ArgumentNullException(nameof(readMenuTemplate));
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
                else if (nextPage.WorkflowOption == "XUTIME" || nextPage.WorkflowOption == "XUUSERHELP"
                    || nextPage.WorkflowOption == "XUVERSIONEW-HELP" || nextPage.WorkflowOption == "XUSERWHERE"
                    || nextPage.WorkflowOption == "XM-NEW-FEATURES" || nextPage.WorkflowOption == "XMHELPALL"
                    || nextPage.WorkflowOption == "XMHELPQUEST" || nextPage.WorkflowOption == "XMMGR-HELP")
                {
                    ShowNativeOption(kernelInformation);
                    kernelInformation.BeginView(nextPage.WorkflowOption, readKernelInformation);
                }
                else if (nextPage.WorkflowOption == "XQTSHO" || nextPage.WorkflowOption == "XQTLIST")
                {
                    string option = nextPage.WorkflowOption;
                    bool listOptions = option == "XQTLIST";
                    ShowNativeOption(inlineReport);
                    inlineReport.BeginView(listOptions ? "Show all options in a Menu Template" : "List all Menu Templates",
                        listOptions ? "Menu template" : "", value => readMenuTemplate(option, value));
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
