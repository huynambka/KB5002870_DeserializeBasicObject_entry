using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Design;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ConversionErrorPageLayout : PublishingLayoutPage
{
	public ConversionErrorPageLayout()
	{
		if (HttpContext.Current != null && SPContext.Current != null && SPContext.Current.Web != null)
		{
			string webRelativeUrlForFile = CommonUtilities.GetWebRelativeUrlForFile(CommonUtilities.CurrentUri.AbsolutePath, SPContext.Current.Web);
			DesignUtilities.ShowPreviewWithStatus(webRelativeUrlForFile);
		}
	}
}
