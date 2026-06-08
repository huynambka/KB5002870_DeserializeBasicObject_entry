using System;
using System.IO;
using System.Linq;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "377F41E2-2956-409E-A261-08E6826AC4BF")]
internal class ProjectServerData : IRESTfulRequestHandler
{
	internal const string UrlPath = "ProjectData";

	[ClientCallableMethod]
	public ProjectServerData()
	{
		ULS.SendTraceTag(2127136u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "Instantiated ProjectServerData object.");
	}

	internal static void CheckReportingAppPermission()
	{
		if (!IsWellKnownApp())
		{
			if (!AppPermission.Check(AppPermissions.Scope.Reporting, AppPermissions.Right.Read))
			{
				ULS.SendTraceTag(1950627u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.High, "Unable to process OData request. Access is denied.");
				throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
			}
		}
		else
		{
			ULS.SendTraceTag(16863236u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Verbose, "Skipping perm test for well known apps");
		}
	}

	public Stream ProcessRequest(string path, Stream inputStream)
	{
		ULS.SendTraceTag(1950656u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "Checking for AppPermission to projectserver odata service.");
		CheckReportingAppPermission();
		ULS.SendTraceTag(1950657u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "Successfully checked for AppPermission.");
		OdataRequestRouter odataRequestRouter = new OdataRequestRouter();
		ULS.SendTraceTag(4847248u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "Processing the OData Request on the WFE");
		return odataRequestRouter.ProcessAnyOdataRequest2(inputStream);
	}

	private static bool IsWellKnownApp()
	{
		if (SPAppRequestContext.Current != null)
		{
			try
			{
				SPAppPrincipal appPrincipal = SPAppRequestContext.Current.GetAppPrincipal(SPServiceContext.Current);
				if (appPrincipal != null)
				{
					string appPrincipalFromAppId = GetAppPrincipalFromAppId(appPrincipal.NameIdentifier);
					if (!string.IsNullOrEmpty(appPrincipalFromAppId))
					{
						ULS.SendTraceTag(16921737u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "Checking permission for AppId:{0}.", appPrincipalFromAppId);
						if (ReportingConstants.ProjectODataWellKnownAppList.Contains(appPrincipalFromAppId, StringComparer.OrdinalIgnoreCase))
						{
							return true;
						}
						if ((string.Compare(appPrincipalFromAppId, "b6970cf2-8091-4b21-b7a0-c018de791f37", StringComparison.InvariantCultureIgnoreCase) == 0 || string.Compare(appPrincipalFromAppId, "c2c0d3d0-983b-4ee4-8bfa-f468d8559cf2", StringComparison.InvariantCultureIgnoreCase) == 0 || string.Compare(appPrincipalFromAppId, "b47d5eea-9eab-4cab-b6cd-29a9570a6ed1", StringComparison.InvariantCultureIgnoreCase) == 0) && DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ProjectServer_PortfolioWhitelistExperiment))
						{
							ULS.SendTraceTag(23941580u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "Allowing access from oneproject app {0}", appPrincipalFromAppId);
							return true;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(16921738u, ULSCat.msoulscat_PS_OData, ULSTraceLevel.Medium, "Exception while checking for well know AppId {0}", ex);
				return false;
			}
		}
		return false;
	}

	private static string GetAppPrincipalFromAppId(string appIdentifier)
	{
		if (string.IsNullOrEmpty(appIdentifier))
		{
			return string.Empty;
		}
		string[] array = appIdentifier.Split(new char[1] { '@' }, StringSplitOptions.None);
		if (array.Length > 0)
		{
			return array[0].Trim();
		}
		return string.Empty;
	}
}
