namespace ESP8266_CmA
{
    public partial class FormM
    {
        private void InitializeButtonColors()
        {
            foreach (Button button in EnumerateButtons(this))
            {
                button.BackColor = SystemColors.Control;
                button.ForeColor = SystemColors.ControlText;
            }
        }

        private void InitializeButtonHoverEvents()
        {
            foreach (Button button in EnumerateButtons(this))
            {
                button.MouseEnter -= eventOnMouseEnterButton;
                button.MouseEnter += eventOnMouseEnterButton;
                button.MouseLeave -= eventOnMouseLeaveButton;
                button.MouseLeave += eventOnMouseLeaveButton;
            }
        }

        private static IEnumerable<Button> EnumerateButtons(Control root)
        {
            foreach (Control control in root.Controls)
            {
                if (control is Button button)
                {
                    yield return button;
                }

                foreach (Button childButton in EnumerateButtons(control))
                {
                    yield return childButton;
                }
            }
        }

        private void eventOnMouseEnterButton(object? sender, EventArgs e)
        {
            if (sender is not Button button)
            {
                return;
            }

            button.BackColor = Color.LightSeaGreen;
            button.ForeColor = Color.White;
        }

        private void eventOnMouseLeaveButton(object? sender, EventArgs e)
        {
            if (sender is not Button button)
            {
                return;
            }

            button.BackColor = SystemColors.Control;
            button.ForeColor = SystemColors.ControlText;
        }
    }
}
