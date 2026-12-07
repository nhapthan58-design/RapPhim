using System.Windows.Forms;
using RapPhim.UI;

namespace RapPhim.Tests
{
    [Collection("Serial")]
    public class ExitConfirmationTests : IDisposable
    {
        private readonly bool _originalEnabled;
        private readonly bool _originalRequireLoop;
        private readonly Func<IWin32Window, string, string, DialogResult> _originalPrompt;

        public ExitConfirmationTests()
        {
            _originalEnabled = ExitConfirmation.Enabled;
            _originalRequireLoop = ExitConfirmation.RequireMessageLoop;
            _originalPrompt = ExitConfirmation.Prompt;

            ExitConfirmation.Enabled = true;
            ExitConfirmation.RequireMessageLoop = false;
        }

        public void Dispose()
        {
            ExitConfirmation.Enabled = _originalEnabled;
            ExitConfirmation.RequireMessageLoop = _originalRequireLoop;
            ExitConfirmation.Prompt = _originalPrompt;
        }

        private static void RunSta(Action action)
        {
            Exception? failure = null;
            var thread = new Thread(() =>
            {
                try { action(); }
                catch (Exception ex) { failure = ex; }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (failure != null) throw new Exception("STA test failed.", failure);
        }

        [Fact]
        public void UserClosing_ClickNo_CancelsCloseAndShowsEnglishPrompt() => RunSta(() =>
        {
            string? capturedMessage = null;
            string? capturedTitle = null;
            ExitConfirmation.Prompt = (_, msg, title) =>
            {
                capturedMessage = msg;
                capturedTitle = title;
                return DialogResult.No;
            };

            using var form = new Form { ControlBox = true };
            var args = new FormClosingEventArgs(CloseReason.UserClosing, false);

            ExitConfirmation.OnFormClosing(form, args);

            Assert.Equal("Are you sure you want to exit?", capturedMessage);
            Assert.Equal("Confirm Exit", capturedTitle);
            Assert.True(args.Cancel);
        });

        [Fact]
        public void UserClosing_ClickYes_AllowsClose() => RunSta(() =>
        {
            int promptCalls = 0;
            ExitConfirmation.Prompt = (_, _, _) =>
            {
                promptCalls++;
                return DialogResult.Yes;
            };

            using var form = new Form { ControlBox = true };
            var args = new FormClosingEventArgs(CloseReason.UserClosing, false);

            ExitConfirmation.OnFormClosing(form, args);

            Assert.Equal(1, promptCalls);
            Assert.False(args.Cancel);
        });

        [Fact]
        public void CancelButtonClose_ClickNo_CancelsAndResetsDialogResult() => RunSta(() =>
        {
            ExitConfirmation.Prompt = (_, _, _) => DialogResult.No;

            using var form = new Form { ControlBox = true, DialogResult = DialogResult.Cancel };
            var args = new FormClosingEventArgs(CloseReason.None, false);

            ExitConfirmation.OnFormClosing(form, args);

            Assert.True(args.Cancel);
            Assert.Equal(DialogResult.None, form.DialogResult);
        });

        [Fact]
        public void DialogResultOk_SkipsConfirmation() => RunSta(() =>
        {
            int promptCalls = 0;
            ExitConfirmation.Prompt = (_, _, _) => { promptCalls++; return DialogResult.No; };

            using var form = new Form { ControlBox = true, DialogResult = DialogResult.OK };
            var args = new FormClosingEventArgs(CloseReason.UserClosing, false);

            ExitConfirmation.OnFormClosing(form, args);

            Assert.Equal(0, promptCalls);
            Assert.False(args.Cancel);
        });

        [Fact]
        public void CloseWithoutConfirm_SkipsConfirmation() => RunSta(() =>
        {
            int promptCalls = 0;
            ExitConfirmation.Prompt = (_, _, _) => { promptCalls++; return DialogResult.No; };

            using var form = new Form { ControlBox = true };
            ExitConfirmation.Attach(form);
            form.Show();

            ExitConfirmation.CloseWithoutConfirm(form);

            Assert.Equal(0, promptCalls);
        });

        [Fact]
        public void NonUserCloseReason_SkipsConfirmation() => RunSta(() =>
        {
            int promptCalls = 0;
            ExitConfirmation.Prompt = (_, _, _) => { promptCalls++; return DialogResult.No; };

            using var form = new Form { ControlBox = true };
            var args = new FormClosingEventArgs(CloseReason.FormOwnerClosing, false);

            ExitConfirmation.OnFormClosing(form, args);

            Assert.Equal(0, promptCalls);
            Assert.False(args.Cancel);
        });
    }
}
