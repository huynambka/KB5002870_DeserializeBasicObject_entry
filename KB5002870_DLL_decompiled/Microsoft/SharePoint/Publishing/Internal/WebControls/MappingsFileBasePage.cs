using System;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Internal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class MappingsFileBasePage : Page
{
	protected override void OnPreInit(EventArgs e)
	{
		base.OnPreInit(e);
		SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
	}
}
