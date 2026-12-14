namespace ESP8266_CmA
{
    public partial class FormM
    {
        private void InitializeMonitorKeywordColorPanel()
        {
            panelColorSet.AutoScroll = false;
            EnsureMonitorKeywordColorsControl();
        }

        private List<MonitorKeywordColorRuleModel> CaptureMonitorKeywordColorRules()
        {
            return EnsureMonitorKeywordColorsControl().CaptureRules();
        }

        private void ApplyMonitorKeywordColorRules(IEnumerable<MonitorKeywordColorRuleModel>? rules)
        {
            EnsureMonitorKeywordColorsControl().ApplyRules(rules);
        }

        private Color ResolveRxMonitorEntryColor(string payload)
        {
            return EnsureMonitorKeywordColorsControl().ResolveEntryColor(payload);
        }

        private MonitorKeywordColorsControl EnsureMonitorKeywordColorsControl()
        {
            if (monitorKeywordColorsControl is null || monitorKeywordColorsControl.IsDisposed)
            {
                monitorKeywordColorsControl = new MonitorKeywordColorsControl
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0),
                    Name = nameof(monitorKeywordColorsControl)
                };
            }

            if (!panelColorSet.Controls.Contains(monitorKeywordColorsControl))
            {
                panelColorSet.Controls.Clear();
                panelColorSet.Controls.Add(monitorKeywordColorsControl);
            }

            return monitorKeywordColorsControl;
        }
    }
}
