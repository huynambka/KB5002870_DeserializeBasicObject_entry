using System.Web.UI;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public sealed class MySiteCssRegistration : SPControl
{
	private string m_strName;

	public string Name
	{
		get
		{
			return m_strName;
		}
		set
		{
			m_strName = value;
		}
	}

	protected override void Render(HtmlTextWriter writer)
	{
		((Control)this).Render(writer);
		string text = SPUtility.MakeBrowserCacheSafeLayoutsUrl("styles/" + Name, true);
		writer.Write("<link rel=\"stylesheet\" type=\"text/css\" href=\"" + text + "\" />\n");
	}
}
