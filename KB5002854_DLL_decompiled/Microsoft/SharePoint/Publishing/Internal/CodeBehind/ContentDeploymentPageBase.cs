using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Internal.UI;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ContentDeploymentPageBase : GlobalAdminPageBase
{
	public override void ProcessRequest(HttpContext context)
	{
		try
		{
			((Page)this).ProcessRequest(context);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1714779186u, ULSCat.msoulscat_CMS_ContentPropagation, ULSTraceLevel.High, "ContentDeploymentPageBase.ProcessRequest() : caught exception '{0}'", ex.ToString());
			throw;
		}
	}
}
