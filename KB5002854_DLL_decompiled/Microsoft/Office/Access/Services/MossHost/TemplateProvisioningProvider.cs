using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Services.MossHost;

[CLSCompliant(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TemplateProvisioningProvider : SPWebProvisioningProvider
{
	public override void Provision(SPWebProvisioningProperties properties)
	{
		if (properties == null)
		{
			ULS.SendTraceTag(405761u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Unexpected, "TemplateProvisioningProvider.Provision: properties must not be null.");
			throw new ArgumentNullException("properties");
		}
		if (properties.Web == null)
		{
			ULS.SendTraceTag(405762u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Unexpected, "TemplateProvisioningProvider.Provision: properties.Web must not be null.");
			throw new ArgumentNullException("properties", "properties.Web must not be null.");
		}
		SafeSPWeb safeSPWeb = new SafeSPWeb(properties);
		try
		{
			SPWebTemplateCollection availableWebTemplates = safeSPWeb.GetAvailableWebTemplates(safeSPWeb.Language);
			SPWebTemplate webTemplate = availableWebTemplates["ACCSVC#0"];
			safeSPWeb.ApplyWebTemplate(webTemplate);
			EnsureApplicationFolders(safeSPWeb);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(405763u, ULSCat.msoulscat_ACCSRV_Publish, ex, "TemplateProvisioningProvider.Provision: Failed to apply content template with local id: '{0}'", safeSPWeb.RegionalSettings.LocaleId);
			throw;
		}
	}

	private static void EnsureApplicationFolders(SafeSPWeb web)
	{
		ULS.SendTraceTag(405764u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Verbose, "TemplateProvisioningProvider.EnsureApplicationFolders called");
		SPFolderCollection folders = web.Folders;
		folders.Add("Forms");
		folders.Add("Reports");
		folders.Add("Macros");
		ULS.SendTraceTag(405765u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Verbose, "TemplateProvisioningProvider.EnsureApplicationFolders completed");
	}
}
