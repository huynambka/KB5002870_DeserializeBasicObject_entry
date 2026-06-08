using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

public sealed class FoldersSharedWithMeNode : Control, IFormDelegateControlSource
{
	void IFormDelegateControlSource.OnFormInit(object objOfInterest)
	{
	}

	void IFormDelegateControlSource.OnFormSave(object objOfInterest)
	{
		if (objOfInterest != null)
		{
			SiteMapNode siteMapNode = objOfInterest as SiteMapNode;
			UserProfile pageProfile = ProfilePropertyLoader.GetPageProfile(HttpContext.Current.Handler as Page);
			if (pageProfile != null && !pageProfile.IsSelf)
			{
				pageProfile = ProfileLoader.GetProfileLoader().GetUserProfile();
				siteMapNode.Title = SPUtility.GetLocalizedString("$Resources:spscore,PeopleFeatures_FoldersSharedWithMeView_Text;", (string)null, checked((uint)CultureInfo.CurrentUICulture.LCID));
				siteMapNode.Description = siteMapNode.Title;
				siteMapNode.Url = MySiteDocumentLibraryUtil.GetMySiteDocumentLibraryByWebUrlOnly(pageProfile.PersonalUrl.AbsoluteUri);
			}
		}
	}
}
