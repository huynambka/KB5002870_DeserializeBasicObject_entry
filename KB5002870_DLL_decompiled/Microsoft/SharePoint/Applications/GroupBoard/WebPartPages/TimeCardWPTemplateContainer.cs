using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;

internal class TimeCardWPTemplateContainer : RenderingTemplateContainer
{
	private string m_defaultViewUrl;

	public string DefaultViewUrl
	{
		get
		{
			return m_defaultViewUrl;
		}
		set
		{
			m_defaultViewUrl = value;
		}
	}

	public TimeCardWPTemplateContainer(string defaultViewUrl)
	{
		DefaultViewUrl = SPEncode.UrlEncodeAsUrl(defaultViewUrl);
	}
}
