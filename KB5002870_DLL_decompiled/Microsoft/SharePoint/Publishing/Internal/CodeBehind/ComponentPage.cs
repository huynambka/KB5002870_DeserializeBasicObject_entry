using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Publishing.Design;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class ComponentPage : BasePublishingPage
{
	protected override SPBasePermissions RightsRequired => CommonUtilities.DesignerRequiredRightsMask;

	internal Component Component
	{
		get
		{
			if (((Page)(object)this).Master is SnippetMasterPage snippetMasterPage)
			{
				return snippetMasterPage.ComponentObject;
			}
			return null;
		}
	}
}
