using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Services.MossHost;

internal class MossPackageManager : IPackageManager
{
	private const double appCreationTimeout = 1.5;

	public RequestContext InstallPackage(Stream package, Guid packageId, Uri installationUrl, int installationLocaleLCID, bool isAlchemy = false)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Invalid comparison between Unknown and I4
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(2757396u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackage: Installing App ID: {0}", packageId);
		SPUserEngagement.WriteLog("AccessAppInstall", new Dictionary<string, object> { { "ProductId", packageId } });
		try
		{
			long ticks = DateTime.Now.Ticks;
			SPAppInstance val = InstallPackageCore(package, installationUrl, installationLocaleLCID, isAlchemy);
			Guid id = val.Id;
			RequestContext result;
			while (true)
			{
				val = SafeSPContext.CurrentWeb.GetAppInstance(id);
				ULS.SendTraceTag(1410252u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Verbose, "MossPackageManager.InstallPackage: SPApp status: {0}.", val.Status);
				if ((int)val.Status == 5)
				{
					PerfmonUtilities.SetDurationTicks(PCID.AsTemplateManagerSPAppInstallationDuration, PCID.AsTemplateManagerSPAppInstallationDurationBase, ticks);
					ULS.SendTraceTag(1410254u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackage: SPApp {0} installed. Url: {1}", id, val.AppWebFullUrl);
					result = null;
					using (SafeSPSite safeSPSite = new SafeSPSite(val.AppWebFullUrl.AbsoluteUri, SafeSPContext.CurrentWeb.CurrentUser.UserToken))
					{
						using SafeSPWeb web = safeSPSite.OpenWeb();
						result = MossApplicationHost.GetRequestContext(web);
					}
					break;
				}
				if ((int)val.Status != 1)
				{
					ULS.SendTraceTag(1410253u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossPackageManager.InstallPackage: Access SPApp provisioning failed. SPAppInstance:", id);
					throw new ProvisioningException("Access SPApp provisioning failed.");
				}
				TimeSpan timeSpan = new TimeSpan(DateTime.Now.Ticks - ticks);
				if (timeSpan.TotalMinutes > 1.5)
				{
					ULS.SendTraceTag(2380566u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackage: Timeout before installation completed for the SPApp '{0}'. Elapsed time: '{1}' minutes.", id, timeSpan.Minutes);
					throw new ProvisioningException(AccessServerMessageId.ProvisioningException_InstallationTimeout, SafeSPContext.CurrentWeb.Url);
				}
				Thread.Sleep(500);
			}
			ULS.SendTraceTag(1410255u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackage: SPApp {0} installed and registered in Access Services.", id);
			return result;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1889953u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackage: Exception thrown while installing SPApp: {{{0}}}", ex);
			throw;
		}
	}

	public void InstallPackageAndDoNotWaitForCreation(Stream package, Uri installationUrl, int installationLocaleLCID, bool isAlchemy = false)
	{
		SPAppInstance val = InstallPackageCore(package, installationUrl, installationLocaleLCID, isAlchemy);
		ULS.SendTraceTag(2397591u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "InstallPackageAndDoNotWaitForCreation.InstallPackage: SPApp {0} is still installing. Exiting early.", val.Id);
	}

	private static SPAppInstance InstallPackageCore(Stream package, Uri installationUrl, int installationLocaleLCID, bool isAlchemy = false)
	{
		try
		{
			ULS.SendTraceTag(1410249u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackageCore: Installing App. URL: {0}", installationUrl);
			package.Seek(0L, SeekOrigin.Begin);
			SPAppInstance val;
			Guid id;
			using (SafeSPSite safeSPSite = new SafeSPSite(installationUrl.ToString()))
			{
				if (safeSPSite.CompatibilityLevel < 15)
				{
					ULS.SendTraceTag(1877209u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackageCore: Site collection does not meet minimum compatibility level.");
					throw new ApplicationDesignException(AccessServerMessageId.ProvisioningAccessServicesNotSupportedBySite, safeSPSite.Url);
				}
				using SafeSPWeb web = safeSPSite.OpenWeb();
				val = LoadAndInstallAppInSpecifiedLocale(web, package, installationLocaleLCID);
				id = val.Id;
				if (isAlchemy)
				{
					using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.CustomerAction, "CreateAlchemyAppStart");
					monitoredScopeToLogResponseData.AppendNote("AppID", id.ToString());
				}
				ULS.SendTraceTag(1410250u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackageCore: Installing SPApp instance {0}.", id);
			}
			ULS.SendTraceTag(1410251u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackageCore: SPApp instance {0} installing.", id);
			return val;
		}
		catch (UnauthorizedAccessException ex)
		{
			ULS.SendTraceTag(2478491u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackageCore: UnAuthorizedException thrown while installing SPApp: {0}", ex.Message);
			throw new AccessException(AccessServerMessageId.AccessSqlException_PermissionDenied);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(2397592u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackageCore: Exception thrown while installing SPApp: {{{0}}}", ex2);
			throw;
		}
	}

	public Stream GetWebDefinition()
	{
		try
		{
			string text = Path.Combine(SPUtility.GetCurrentGenericSetupPath("template\\sitetemplates"), "accsvc", "accspapp.wsp");
			ULS.SendTraceTag(2409762u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.GetWebDefinition: attemping to load the Access blank SharePoint solution '{0}'.", text);
			return new FileStream(text, FileMode.Open, FileAccess.Read);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2409763u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Unexpected, "MossPackageManager.GetWebDefinition: Exception while loading default SharePoint solution file 'accspapp.wsp'. {{{0}}}", ex);
			throw;
		}
	}

	private static SPAppInstance LoadAndInstallAppInSpecifiedLocale(SafeSPWeb web, Stream package, int installationLocaleLCID)
	{
		//IL_000f: Expected O, but got Unknown
		try
		{
			return web.LoadAndInstallAppInSpecifiedLocale(package, installationLocaleLCID);
		}
		catch (AppPackageValidationException ex)
		{
			AppPackageValidationException ex2 = ex;
			string text = string.Join(" ", new string[1] { ((Exception)(object)ex2).Message }.Concat(ex2.ErrorContext.ErrorMessages));
			ULS.SendTraceTag(3151075u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.InstallPackageCore: AppPackageValidationException thrown while installing SPApp: {0}", text);
			throw new AccessException(AccessServerMessageId.AccessSqlException_ErrorMessage, text);
		}
		catch (Exception ex3)
		{
			if (ex3 is InvalidOperationException || ex3 is NotSupportedException || ex3 is SPException)
			{
				throw new AccessException(AccessServerMessageId.AccessSqlException_ErrorMessage, ex3.Message);
			}
			throw;
		}
	}

	private static void UpdateRoleDefinition(SPRoleDefinition roleDefinitionToUpdate, string roleName, string roleDescription)
	{
		try
		{
			roleDefinitionToUpdate.Name = roleName;
			roleDefinitionToUpdate.Description = roleDescription;
			roleDefinitionToUpdate.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7434898u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.UpdateRoleDefinition: Exception thrown while updating the role definition: {{{0}}}", ex);
			throw;
		}
	}

	private static void RemoveRoleDefinition(SPRoleDefinitionCollection roleDefinitionCollection, SPRoleType roleType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPRoleDefinition byType = roleDefinitionCollection.GetByType(roleType);
			if (byType != null)
			{
				roleDefinitionCollection.DeleteById(byType.Id);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7434900u, ULSCat.msoulscat_ACCSRV_Host, ULSTraceLevel.Medium, "MossPackageManager.RemoveRoleDefinition: Exception thrown while removing the role from the collection: {{{0}}}", ex);
		}
	}
}
