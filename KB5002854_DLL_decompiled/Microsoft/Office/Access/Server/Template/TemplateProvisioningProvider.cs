using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server.Template;

[CLSCompliant(false)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TemplateProvisioningProvider : SPWebProvisioningProvider
{
	private const string TemplateDirectory = "\\template\\sitetemplates\\accsrv\\";

	public override void Provision(SPWebProvisioningProperties properties)
	{
		if (properties == null)
		{
			ULS.SendTraceTag(1630548845u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "TemplateProvisioningProvider.Provision: properties must not be null.");
			throw new ArgumentNullException("properties");
		}
		SPWeb web = properties.Web;
		if (web == null)
		{
			ULS.SendTraceTag(1630548846u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "TemplateProvisioningProvider.Provision: properties.Web must not be null.");
			throw new ArgumentNullException("properties.Web");
		}
		string data = properties.Data;
		if (string.IsNullOrEmpty(data))
		{
			ULS.SendTraceTag(1630548847u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "TemplateProvisioningProvider.Provision: properties.Data must not be null or empty.");
			throw new ArgumentOutOfRangeException("properties.Data");
		}
		string text = Path.Combine("\\template\\sitetemplates\\accsrv\\", web.Language.ToString(CultureInfo.InvariantCulture));
		string versionedGenericSetupPath = SPUtility.GetVersionedGenericSetupPath(text, web.Site.CompatibilityLevel);
		string path = Path.Combine(versionedGenericSetupPath, data);
		try
		{
			using Stream stream = File.OpenRead(path);
			ApplicationCreator.Create(web, stream, data, isUploadedTemplate: false);
		}
		catch (FileNotFoundException ex)
		{
			ULSEvent.eventAccSrv14TemplateFileMissing_ss.Send(BrandStrings.AccessServices, ex.Message);
			throw;
		}
		catch (DirectoryNotFoundException ex2)
		{
			ULSEvent.eventAccSrv14TemplateFileMissing_ss.Send(BrandStrings.AccessServices, ex2.Message);
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(1635072121u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "TemplateProvisioningProvider.Provision: Exception: {0}.", ex3);
			throw;
		}
	}
}
