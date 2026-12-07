using System.Runtime.CompilerServices;

namespace RapPhim.UI
{
    /// <summary>
    /// Shared confirmation dialog when closing any Form via the X button or a Close/Cancel/Exit button.
    /// Shows "Are you sure you want to exit?" with Yes/No (Yes closes, No cancels closing).
    /// Automatically skips confirmation for programmatic completions (DialogResult.OK, Sign out, Access denied)
    /// and non-interactive test runs without a WinForms message loop.
    /// </summary>
    public static class ExitConfirmation
    {
        public const string PromptMessage = "Are you sure you want to exit?";
        public const string PromptTitle = "Confirm Exit";

        private static readonly ConditionalWeakTable<Form, StrongBox<bool>> SkipFlags = new();

        /// <summary>Global switch to enable or disable exit confirmation (true by default).</summary>
        public static bool Enabled { get; set; } = true;

        /// <summary>
        /// When true (default), confirmation is only shown when a WinForms message loop is active
        /// (Application.Run / ShowDialog), preventing headless smoke tests from blocking.
        /// </summary>
        public static bool RequireMessageLoop { get; set; } = true;

        /// <summary>Prompt delegate (overridable in unit tests).</summary>
        public static Func<IWin32Window, string, string, DialogResult> Prompt { get; set; } = DefaultPrompt;

        private static DialogResult DefaultPrompt(IWin32Window owner, string message, string title) =>
            MessageBox.Show(
                owner,
                message,
                title,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

        /// <summary>Attaches exit confirmation to a form's FormClosing event.</summary>
        public static void Attach(Form form)
        {
            ArgumentNullException.ThrowIfNull(form);
            form.FormClosing += OnFormClosing;
        }

        /// <summary>Closes the form immediately without showing the exit confirmation prompt.</summary>
        public static void CloseWithoutConfirm(Form form)
        {
            ArgumentNullException.ThrowIfNull(form);
            SkipFlags.GetOrCreateValue(form).Value = true;
            form.Close();
        }

        /// <summary>Evaluates whether a FormClosing event should show the confirmation dialog and handles Yes/No.</summary>
        public static void OnFormClosing(object? sender, FormClosingEventArgs e)
        {
            if (sender is not Form form || e.Cancel) return;
            if (!Enabled) return;
            if (RequireMessageLoop && (!SystemInformation.UserInteractive || !Application.MessageLoop)) return;

            if (SkipFlags.TryGetValue(form, out var skipFlag) && skipFlag.Value)
            {
                skipFlag.Value = false;
                return;
            }

            if (form.DialogResult == DialogResult.OK) return;

            bool isUserClose = e.CloseReason == CloseReason.UserClosing
                || (e.CloseReason == CloseReason.None && form.DialogResult == DialogResult.Cancel);
            if (!isUserClose) return;

            if (!form.ControlBox && form.CancelButton == null) return;

            var answer = Prompt(form, PromptMessage, PromptTitle);
            if (answer != DialogResult.Yes)
            {
                e.Cancel = true;
                if (form.DialogResult == DialogResult.Cancel)
                {
                    form.DialogResult = DialogResult.None;
                }
            }
        }
    }
}
