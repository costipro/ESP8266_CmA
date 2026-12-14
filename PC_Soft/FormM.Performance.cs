namespace ESP8266_CmA
{
    public partial class FormM
    {
        private void InitializePerformanceTuning()
        {
            EnableDoubleBufferingRecursive(this);
            ResizeBegin += (_, _) => SuspendLayoutTree();
            ResizeEnd += (_, _) => ResumeLayoutTree();
        }

        private void SuspendLayoutTree()
        {
            if (_isBulkResizeLayoutSuspended)
            {
                return;
            }

            _isBulkResizeLayoutSuspended = true;
            SuspendLayoutRecursive(this);
        }

        private void ResumeLayoutTree()
        {
            if (!_isBulkResizeLayoutSuspended)
            {
                return;
            }

            _isBulkResizeLayoutSuspended = false;
            ResumeLayoutRecursive(this);
            PerformLayout();
            Invalidate(true);
        }

        private static void SuspendLayoutRecursive(Control root)
        {
            root.SuspendLayout();
            foreach (Control child in root.Controls)
            {
                SuspendLayoutRecursive(child);
            }
        }

        private static void ResumeLayoutRecursive(Control root)
        {
            foreach (Control child in root.Controls)
            {
                ResumeLayoutRecursive(child);
            }

            root.ResumeLayout(false);
        }

        private static void EnableDoubleBufferingRecursive(Control root)
        {
            SetDoubleBuffered(root);
            foreach (Control child in root.Controls)
            {
                EnableDoubleBufferingRecursive(child);
            }
        }

        private static void SetDoubleBuffered(Control control)
        {
            var property = typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

            property?.SetValue(control, true, null);
        }
    }
}
