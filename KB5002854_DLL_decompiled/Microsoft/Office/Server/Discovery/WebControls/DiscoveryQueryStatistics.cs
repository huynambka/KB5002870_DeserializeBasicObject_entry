using System.ComponentModel;
using System.Web.UI;

namespace Microsoft.Office.Server.Discovery.WebControls;

[DefaultProperty("Text")]
[ToolboxData("<{0}:DiscoveryQueryStatistics runat=server></{0}:DiscoveryQueryStatistics>")]
public class DiscoveryQueryStatistics : UserControl
{
	[Bindable(true)]
	[Category("Appearance")]
	[DefaultValue("")]
	[Localizable(true)]
	public string Text
	{
		get
		{
			string text = (string)ViewState["Text"];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
		set
		{
			ViewState["Text"] = value;
		}
	}
}
