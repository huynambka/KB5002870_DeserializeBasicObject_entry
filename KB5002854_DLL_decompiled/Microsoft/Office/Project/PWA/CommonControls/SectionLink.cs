using System.Web.UI.WebControls;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class SectionLink
{
	private bool _isDisplayed;

	public bool IsDisplayed
	{
		get
		{
			if (_isDisplayed)
			{
				if (CentralAdminDisplay.HasValue)
				{
					if (CentralAdminDisplay.HasValue)
					{
						return CentralAdminDisplay.Value == PJContext.Current.IsCentralAdmin;
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public bool? CentralAdminDisplay { get; private set; }

	public string ControlID { get; private set; }

	public string LinkUrl { get; private set; }

	public string LinkTitle { get; private set; }

	public bool IsWebPartPage { get; private set; }

	public SectionLink(string controlID, string linkUrl, string linkTitle, bool isDisplayed, bool? isForCentralAdmin = false, bool isWebPartPage = false)
	{
		_isDisplayed = isDisplayed;
		CentralAdminDisplay = isForCentralAdmin;
		ControlID = controlID;
		LinkUrl = linkUrl;
		LinkTitle = linkTitle;
		IsWebPartPage = isWebPartPage;
	}

	public void CreateSectionLink(SectionDefinition parentSection)
	{
		if (IsDisplayed)
		{
			PJContext current = PJContext.Current;
			HyperLink hyperLink = new HyperLink();
			hyperLink.ID = ControlID;
			if (!IsWebPartPage)
			{
				hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncode(current.GetPWAPageUrl(LinkUrl), true);
			}
			else
			{
				hyperLink.NavigateUrl = SPHttpUtility.UrlPathEncode(current.GetWebPartPageUrl(LinkUrl), true);
			}
			hyperLink.Text = SPHttpUtility.HtmlEncode(PJUtility.GetLocalizedString(LinkTitle));
			parentSection.SectionControl.Links.Controls.Add(hyperLink);
		}
	}
}
