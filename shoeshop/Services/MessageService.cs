namespace shoeshop.Services
{
    public static class MessageService
    {
        public static void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool ShowWarningConfirm(string message)
        {
            DialogResult result =
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);

            return result == DialogResult.OK;
        }
    }
}
