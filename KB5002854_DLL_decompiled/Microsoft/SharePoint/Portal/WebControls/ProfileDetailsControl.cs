using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProfileDetailsControl : WebControl
{
	private UserProfile m_profile;

	public UserProfile Profile
	{
		get
		{
			return m_profile;
		}
		set
		{
			m_profile = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (Profile != null)
		{
			string strPrefName = Profile["PreferredName"].Value.ToString();
			string absoluteUri = Profile.PublicUrl.AbsoluteUri;
			string strEmail = (string)Profile["WorkEmail"].Value;
			string strTitle = (string)Profile["Title"].Value;
			string strDept = (string)Profile["Department"].Value;
			string text = (string)Profile["PictureURL"].Value;
			text = (string.IsNullOrEmpty(text) ? ResourceFilePath.GetResourceFileUrl(ResourceFileContext.SharedImage, UserProfileGlobal.PROFILEIMAGE_DEFAULT_SMALL) : UserProfileGlobal.GetSmallThumbnailUrl(text));
			string value = ContactLinksMacroView.GenerateUserDisplayString(strPrefName, absoluteUri, text, strEmail, strTitle, strDept);
			writer.Write(value);
		}
	}
}
