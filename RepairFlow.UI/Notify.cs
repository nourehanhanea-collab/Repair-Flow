using System.Windows.Forms;

namespace RepairFlow.UI
{
    internal static class Notify
    {
        public static void Success(string message, string title = "تم بنجاح")
            => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Info(string message, string title = "معلومة")
            => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Warn(string message, string title = "تنبيه")
            => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Error(string message, string title = "خطأ")
            => MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirm(string message, string title = "تأكيد")
            => MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
               == DialogResult.Yes;
    }
}
