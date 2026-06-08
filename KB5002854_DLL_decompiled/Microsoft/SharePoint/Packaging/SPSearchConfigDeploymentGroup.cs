using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Lifecycle;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal class SPSearchConfigDeploymentGroup : SPBackupUpgradeAppDeploymentGroup, ISearchConfigDestination, IFinalDeploy
{
	internal const string AppWebIdPropertyName = "appWebIdName";

	internal const string OldAppWebIdPropertyName = "oldAppWebIdName";

	internal const string NavNodeIdPropertyName = "navNodeIdName";

	internal const string UpgradeStatusPropertyName = "upgradeStatus";

	internal const string PackageInstallStatusPropertyName = "packageInstallStatus";

	internal const string UpgradingValue = "upgrading";

	internal const string PackageUpgradedValue = "packageUpgraded";

	internal const string OldPackageRevertedValue = "oldPackageReverted";

	internal const string PackageInstalledValue = "packageInstalled";

	internal override bool RunUpgradeWhenBytesIdentical => true;

	public SPSearchConfigDeploymentGroup()
	{
	}

	public SPSearchConfigDeploymentGroup(IEnumerable<SPAppPart> appParts)
		: base(appParts, new SPSearchConfigDeploymentGroupTaskData())
	{
		if (appParts.Count() != 1)
		{
			throw new ArgumentOutOfRangeException("appParts");
		}
	}

	public override int GetEstimatedDurationMinutes()
	{
		return 5;
	}

	public override TaskSuccess Deploy()
	{
		return EnsureRootWebInstall();
	}

	private string GetEncodedOAuthAppId()
	{
		SPAppInstance byId = SPAppInstance.GetById(base.SiteId, base.WebId, base.AppInstanceId);
		return byId.AppPrincipalId;
	}

	private void ImportSearchSettings(Guid webId, SPAppPackage appPackage)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		PushContentDBErrorToContext();
		AddNavigationNode(webId, appPackage);
		PopErrorFromContext();
		PushSearchErrorToContext();
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			using SPWeb sPWeb = sPSite.OpenWeb(webId);
			ULS.SendTraceTag(2466636u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: ImportSearchSettings.");
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("appWebUrl", sPWeb.NonHostHeaderUrl);
			Stream searchConfigStreamFromPartCollection = GetSearchConfigStreamFromPartCollection(appPackage);
			string encodedOAuthAppId = GetEncodedOAuthAppId();
			SPAppRequestContext sPAppRequestContext = SPAppRequestContext.InitCurrent(encodedOAuthAppId);
			SPAppPrincipal appPrincipal = sPAppRequestContext.GetAppPrincipal(SPServiceContext.Current);
			SearchConfigDeployment val = new SearchConfigDeployment();
			val.ImportSearchConfiguration(searchConfigStreamFromPartCollection, sPWeb, appPrincipal, dictionary);
			string appInstallationProperty = GetAppInstallationProperty("upgradeStatus");
			if (!string.IsNullOrEmpty(appInstallationProperty))
			{
				SetAppInstallationProperty("upgradeStatus", "packageUpgraded");
			}
			else
			{
				SetAppInstallationProperty("packageInstallStatus", "packageInstalled");
			}
		}
		PopErrorFromContext();
	}

	private void AddNavigationNode(Guid webId, SPAppPackage appPackage)
	{
		using SPSite sPSite = new SPSite(base.SiteId);
		using SPWeb sPWeb = sPSite.RootWeb;
		string title = null;
		using (new ThreadCultureScope(sPWeb))
		{
			SPAppInstance appInstance = SPAppCatalog.GetAppInstance(sPWeb, base.AppInstanceId);
			title = appInstance.Title;
		}
		using SPWeb sPWeb2 = sPSite.OpenWeb(webId);
		ULS.SendTraceTag(2466637u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPSearchConfigDeploymentGroup: AddNavigationNode");
		string searchNodeUrl = GetSearchNodeUrl(appPackage, sPWeb2.NonHostHeaderUrl);
		SPNavigationNode sPNavigationNode = new SPNavigationNode(title, searchNodeUrl);
		sPWeb.Navigation.AddToSearchNav(sPNavigationNode);
		SetAppInstallationProperty("navNodeIdName", sPNavigationNode.Id.ToString(CultureInfo.InvariantCulture));
	}

	private static Stream GetSearchConfigStreamFromPartCollection(SPAppPackage appPackage)
	{
		IEnumerable<SPAppPart> source = appPackage.GetAppParts("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-searchconfig");
		ULS.SendTraceTag(2466638u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPSearchConfigDeploymentGroup: GetSearchConfigStreamFromPartCollection: Looking for part in collection");
		SPSearchConfigAppPart sPSearchConfigAppPart = source.First() as SPSearchConfigAppPart;
		return sPSearchConfigAppPart.GetStream();
	}

	public override TaskSuccess Rollback()
	{
		return new BooleanTaskSuccess(s: true);
	}

	private void DeleteNavigationNode()
	{
		using SPSite sPSite = new SPSite(base.SiteId);
		using SPWeb sPWeb = sPSite.RootWeb;
		ULS.SendTraceTag(2466639u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPSearchConfigDeploymentGroup: DeleteNavigationNode");
		string appInstallationProperty = GetAppInstallationProperty("navNodeIdName");
		if (!string.IsNullOrEmpty(appInstallationProperty))
		{
			int num = Convert.ToInt32(appInstallationProperty, CultureInfo.InvariantCulture);
			sPWeb.Navigation.GetNodeById(num)?.Delete();
			SetAppInstallationProperty("navNodeIdName", string.Empty);
		}
	}

	private bool RevertSearchSettings(Guid webId, SPAppPackage appPackage)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		PushSearchErrorToContext();
		bool result = false;
		using (SPSite sPSite = new SPSite(base.SiteId))
		{
			using SPWeb sPWeb = sPSite.OpenWeb(webId);
			if (!sPWeb.Exists)
			{
				ULS.SendTraceTag(2466640u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPSearchConfigDeploymentGroup: RevertSearchSettings: Nothing to roll back in task {0} in job {1} for instance {3}; no web exists with web Id {2}. ", base.DatabaseTaskId, base.JobId, webId, base.AppInstanceId);
				PopErrorFromContext();
				return true;
			}
			ULS.SendTraceTag(2466641u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: RevertSearchSettings.");
			Stream searchConfigStreamFromPartCollection = GetSearchConfigStreamFromPartCollection(appPackage);
			SearchConfigDeployment val = new SearchConfigDeployment();
			result = val.RevertSearchConfiguration(searchConfigStreamFromPartCollection, sPWeb);
		}
		PopErrorFromContext();
		PushContentDBErrorToContext();
		DeleteNavigationNode();
		PopErrorFromContext();
		return result;
	}

	public override TaskSuccess SetReadOnly()
	{
		string appInstallationProperty = GetAppInstallationProperty("appWebIdName");
		SetAppInstallationProperty("oldAppWebIdName", appInstallationProperty);
		SetAppInstallationProperty("upgradeStatus", "upgrading");
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UnSetReadOnly()
	{
		SetAppInstallationProperty("oldAppWebIdName", string.Empty);
		SetAppInstallationProperty("upgradeStatus", string.Empty);
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess CreateBackup()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UpgradeOriginalRollback()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess CreateBackupRollback()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess UpgradeOriginal()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RestoreFromBackupAndUpgradeAndRemove()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess RestoreFromBackupAndUpgradeAndRemoveRollback()
	{
		return new BooleanTaskSuccess(s: true);
	}

	public override TaskSuccess Restore()
	{
		ULS.SendTraceTag(2466642u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Restore Started {0}", TaskContext.Current.ToString());
		throw new NotImplementedException();
	}

	public override TaskSuccess RollbackRestore()
	{
		using (SPSite sPSite = SPSite.TryGetSiteById(base.SiteId))
		{
			if (sPSite != null)
			{
				SetRollbackRestoreSkippedFlag(skipped: false);
				string appInstallationProperty = GetAppInstallationProperty("appWebIdName");
				Guid guid = new Guid(appInstallationProperty);
				using SPAppPackage appPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
				RevertSearchSettings(guid, appPackage);
			}
			else if (base.IsSiteRecycled)
			{
				SetRollbackRestoreSkippedFlag(skipped: true);
				ULS.SendTraceTag(2762252u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is in recycle bin. InstanceId: {0}, SiteId : {1}", base.AppInstanceId, base.SiteId);
			}
			else
			{
				SetRollbackRestoreSkippedFlag(skipped: false);
				ULS.SendTraceTag(2762253u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Skip RollbackRestore since the parent site is deleted. InstanceId: {0}, SiteId : {1}", base.AppInstanceId, base.SiteId);
			}
		}
		return new BooleanTaskSuccess(s: true);
	}

	public void FinalDeploy()
	{
		string appInstallationProperty = GetAppInstallationProperty("appWebIdName");
		string appInstallationProperty2 = GetAppInstallationProperty("upgradeStatus");
		Guid guid = new Guid(appInstallationProperty);
		if (!string.IsNullOrEmpty(appInstallationProperty2))
		{
			string appInstallationProperty3 = GetAppInstallationProperty("oldAppWebIdName");
			Guid guid2 = new Guid(appInstallationProperty3);
			using SPAppPackage appPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetPreviousVersionAppPackageStream());
			ULS.SendTraceTag(2466643u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: Upgrade - reverting the old package.");
			RevertSearchSettings(guid2, appPackage);
			SetAppInstallationProperty("upgradeStatus", "oldPackageReverted");
		}
		ULS.SendTraceTag(2466644u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPSearchConfigDeploymentGroup: Deploy: Deploying search config deployment group under web id {0}", guid);
		using SPAppPackage appPackage2 = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
		ImportSearchSettings(guid, appPackage2);
	}

	private TaskSuccess EnsureRootWebInstall()
	{
		using SPSite sPSite = new SPSite(base.SiteId);
		using SPWeb sPWeb = sPSite.OpenWeb(base.WebId);
		return new BooleanTaskSuccess(sPWeb.IsRootWeb);
	}

	public void FinalRollback()
	{
		string appInstallationProperty = GetAppInstallationProperty("oldAppWebIdName");
		string appInstallationProperty2 = GetAppInstallationProperty("appWebIdName");
		string appInstallationProperty3 = GetAppInstallationProperty("upgradeStatus");
		string appInstallationProperty4 = GetAppInstallationProperty("packageInstallStatus");
		if (string.IsNullOrEmpty(appInstallationProperty2))
		{
			return;
		}
		if (!string.IsNullOrEmpty(appInstallationProperty3))
		{
			if (string.Equals(appInstallationProperty3, "packageUpgraded"))
			{
				Guid guid = new Guid(appInstallationProperty);
				Guid guid2 = new Guid(appInstallationProperty2);
				ULS.SendTraceTag(2466645u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: Reverting upgrade changes and restoring old package.");
				using (SPAppPackage appPackage = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream()))
				{
					RevertSearchSettings(guid2, appPackage);
				}
				using (SPAppPackage appPackage2 = (SPAppPackage)SPPackageFactory.CreatePackage(GetPreviousVersionAppPackageStream()))
				{
					ImportSearchSettings(guid, appPackage2);
				}
				SetAppInstallationProperty("appWebIdName", appInstallationProperty);
			}
			else if (string.Equals(appInstallationProperty3, "oldPackageReverted"))
			{
				if (string.IsNullOrEmpty(appInstallationProperty))
				{
					return;
				}
				ULS.SendTraceTag(2466646u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: Upgrade rollback - re-installing the old package.");
				Guid guid3 = new Guid(appInstallationProperty);
				using (SPAppPackage appPackage3 = (SPAppPackage)SPPackageFactory.CreatePackage(GetPreviousVersionAppPackageStream()))
				{
					try
					{
						ImportSearchSettings(guid3, appPackage3);
					}
					catch (UnauthorizedAccessException)
					{
						ULS.SendTraceTag(2495304u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPSearchConfigDeploymentGroup: Upgrade rollback - Upgrade failed to install new app package and rollback has failed because of deprecated permissions.");
					}
				}
				SetAppInstallationProperty("appWebIdName", appInstallationProperty);
			}
			else
			{
				ULS.SendTraceTag(2466647u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: Upgrade rollback in finalfixup but this deployment group wasn't deployed. Ignoring.");
			}
			return;
		}
		ULS.SendTraceTag(2466648u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: Install rollback in finalfixup, reverting search settings.");
		Guid guid4 = new Guid(appInstallationProperty2);
		using SPAppPackage appPackage4 = (SPAppPackage)SPPackageFactory.CreatePackage(GetAppPackageStream());
		if (!string.IsNullOrEmpty(appInstallationProperty4))
		{
			RevertSearchSettings(guid4, appPackage4);
			return;
		}
		ULS.SendTraceTag(2495305u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPSearchConfigDeploymentGroup: Install rollback in finalfixup - There was an error during deployment of search settings, not attempting search rollback. Deleting navigation entry.");
		PushContentDBErrorToContext();
		DeleteNavigationNode();
		PopErrorFromContext();
	}

	public void SetSearchConfigWebId(Guid appWebId)
	{
		ULS.SendTraceTag(2466649u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPSearchConfigDeploymentGroup: SetSearchConfigWebId - Setting appWebId to {0} ", appWebId);
		SetAppInstallationProperty("appWebIdName", appWebId.ToString());
	}

	private string GetSearchNodeUrl(SPAppPackage appPackage, string appWebUrl)
	{
		SPAppManifest appManifest = appPackage.AppManifest;
		string text = appManifest.StartPageUrl.ToString();
		return text.Replace("~appWebUrl", appWebUrl);
	}
}
