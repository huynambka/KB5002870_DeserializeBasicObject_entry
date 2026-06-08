using System.Security.Permissions;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class PjoWebPartPage : LayoutsPageBase
{
	protected override bool AllowNullWeb
	{
		get
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ProjectServer_NewProjectOnlineExperience))
			{
				return true;
			}
			return ((UnsecuredLayoutsPageBase)this).AllowNullWeb;
		}
	}
}
