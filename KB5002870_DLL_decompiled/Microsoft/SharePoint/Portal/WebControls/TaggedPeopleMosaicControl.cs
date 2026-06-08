using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.SocialData;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class TaggedPeopleMosaicControl : PeopleMosaicBase
{
	private Uri targetUrl;

	internal TaggedPeopleMosaicControl(Uri targetUrl, Guid termID)
		: base(termID)
	{
		if (null == targetUrl)
		{
			throw new ArgumentException("targetUrl");
		}
		base.NoDataMessage = SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)7566));
		this.targetUrl = targetUrl;
	}

	internal override UserProfile[] GetUsers()
	{
		return new SocialTagManager(SPServiceContext.Current)?.GetAllUsers(base.TermID, targetUrl);
	}
}
