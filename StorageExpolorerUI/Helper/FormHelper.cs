using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StorageExplorer.Helper
{
    public class FormHelper
    {
        private static Regex _TooltipTitleRegex = new Regex(@"(?<key>([a-zA-Z0-9]+))=""(?<value>([^""]*))""");
        private static void SetControlTooltip(Control control, string title, string tip)
        {
            ToolTip buttonToolTip = new ToolTip();
            buttonToolTip.ToolTipTitle = title;
            buttonToolTip.UseFading = true;
            buttonToolTip.UseAnimation = true;
            buttonToolTip.IsBalloon = true;
            buttonToolTip.ShowAlways = true;
            buttonToolTip.AutoPopDelay = 5000;
            buttonToolTip.InitialDelay = 1000;
            buttonToolTip.ReshowDelay = 500;
            buttonToolTip.SetToolTip(control, tip);
        }

        private class TooltipInformation
        {
            public  TooltipInformation(string controlName,string title,string tooltip)
            {
                ControlName = controlName;
                Title = title;
                Tooltip = tooltip;
            }
            public string Title { get; set; }
            public string Tooltip { get; set; }
            public string ControlName { get; set; }
        }

        private static void SetControlToolTipForForm (Control form, TooltipInformation[] tooltips)
        {
            
            foreach(Control c in form.Controls)
            {
                if (c.Tag.ToString()!="")
                {
                    var title = "";
                    var tooltip = "";
                    foreach (Match m in _TooltipTitleRegex.Matches(c.Tag.ToString()))
                    {
                        switch(m.Groups["key"].Value.ToLower())
                        {
                            case "tooltiptitle":
                                title = m.Groups["value"].Value;
                                break;
                            case "tooltiptext":
                                tooltip = m.Groups["value"].Value;
                                break;
                        }
                        
                    }
                    if (title != "" || tooltip != "")
                    {
                        SetControlTooltip(c, title, tooltip);
                        continue;
                    }
                }
                var tt = tooltips.FirstOrDefault(x => string.Compare(x.ControlName, c.Name, false) == 0);
                if (tt!=null)
                {
                    SetControlTooltip(c, tt.Title, tt.Tooltip);
                }
                SetControlToolTipForForm(c, tooltips);
                

            }
        }
    }
}
