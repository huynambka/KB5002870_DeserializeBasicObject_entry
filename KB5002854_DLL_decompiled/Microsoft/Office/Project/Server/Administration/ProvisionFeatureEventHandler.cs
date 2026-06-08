using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.Server.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ProvisionFeatureEventHandler : SPFeatureReceiver
{
	private Guid[] dependentSiteFeatures = new Guid[6]
	{
		new Guid("00BFEA71-1C5E-4A24-B310-BA51C3EB7A57"),
		new Guid("FDE5D850-671E-4143-950A-87B473922DC7"),
		new Guid("1D253548-C70D-40fd-9930-9D313BEDC359"),
		new Guid("10EB8DAD-31AA-4461-9843-27305D0C7C93"),
		new Guid("CE0143DE-6894-428b-9F6B-37BD6848EC26"),
		new Guid("AD739F9E-1525-4DEC-A25E-10821CA70C95")
	};

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		ULS.SendTraceTag(143436u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "ProvisionFeatureEventHandler: Entering FeatureActivated");
		if (!ProjectServerLicenseManager.IsLicenseValid)
		{
			throw new SPException(PrjAdminResourceManager.GetLocalizedString("error_missing_ProjectServerLicense"));
		}
		SPSite val = LookupSPSite(properties);
		if (val == null)
		{
			throw new SPException(PrjAdminResourceManager.GetLocalizedString("error_missing_ActivateSite"));
		}
		Guid[] array = dependentSiteFeatures;
		foreach (Guid guid in array)
		{
			if (val.Features[guid] == null)
			{
				SPFeatureDefinition val2 = SPFarm.Local.FeatureDefinitions[guid];
				if ((SPPersistedObject)(object)val2 != (SPPersistedObject)null)
				{
					ULS.SendTraceTag(143437u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Enabling feature {0}, ID={1}", ((SPPersistedObject)val2).DisplayName, guid);
				}
				else
				{
					ULS.SendTraceTag(143438u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Enabling feature with ID={0}", guid);
				}
				GrantAdditionalPermissionsInScope val3 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
				try
				{
					val.Features.Add(guid);
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
		}
		PsiServiceApplication serviceAppByWebApp = PsiServiceApplication.GetServiceAppByWebApp(val.WebApplication);
		if ((SPPersistedObject)(object)serviceAppByWebApp == (SPPersistedObject)null)
		{
			throw new SPException(PrjAdminResourceManager.GetLocalizedString("error_missing_ServiceApp"));
		}
		ULS.SendTraceTag(4297024u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWA_IN_CONTENT is not FALSE. We will provision into content database.");
		if (!((IEnumerable<SPContentDatabaseExtension>)val.ContentDatabase.DatabaseExtensions).Any((SPContentDatabaseExtension ex) => ((object)ex).GetType().FullName == "Microsoft.Office.Project.Server.Database.Extension.ProjectDatabaseExtension"))
		{
			throw new SPException(PrjAdminResourceManager.GetLocalizedString("error_missing_ProjectContentDatabaseExtension"));
		}
		int pwaWebLanguage = (int)val.RootWeb.Language;
		SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb pwaweb)
		{
			pwaWebLanguage = (int)pwaweb.Language;
		});
		IProjectDataStorage instance = ProjectContentDatabase.GetInstance(val.ContentDatabase);
		if (!PsiServiceApplication.IsProjectInstanceDataInContentDatabase(val))
		{
			ProjectDatabaseConfiguration.Populate(instance, pwaWebLanguage, val.ID);
		}
		ProjectInstance projectInstance = new ProjectInstance(val);
		projectInstance.ProvisioningResult = ProjectProvisionResultsType.Failed;
		projectInstance.IsUpdating = true;
		projectInstance.Update();
		GrantAdditionalPermissionsInScope val4 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			serviceAppByWebApp.ProjectSitePostProvisionSetup(projectInstance);
		}
		finally
		{
			((IDisposable)val4)?.Dispose();
		}
		ULS.SendTraceTag(143442u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "ProvisionFeatureEventHandler: Leaving FeatureActivated");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(143443u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "ProvisionFeatureEventHandler: Entering FeatureDeactivating");
		SPSite val = LookupSPSite(properties);
		if (val == null)
		{
			throw new SPException(PrjAdminResourceManager.GetLocalizedString("error_missing_DeactivateSite"));
		}
		PsiServiceApplication serviceAppByWebApp = PsiServiceApplication.GetServiceAppByWebApp(val.WebApplication);
		if ((SPPersistedObject)(object)serviceAppByWebApp == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(143444u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Unable to find PSI Service Application. Nothing else to do.");
			return;
		}
		try
		{
			ULS.SendTraceTag(6381722u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Updating project instance as deprovisioned for site:{0}", val.ID);
			using IDisposable context = PsiServiceApplication.GetPlatformContext(val.ID);
			ProjectInstance projectInstance = new ProjectInstance(val, context);
			projectInstance.ProvisioningResult = ProjectProvisionResultsType.Deprovisioned;
			projectInstance.Update();
		}
		catch (Exception innerException)
		{
			if (innerException is TargetInvocationException && innerException.InnerException != null)
			{
				innerException = innerException.InnerException;
			}
			if (!(innerException is ProjectInstanceNotFoundException))
			{
				GeneralExceptionHandler.SendTraceTag(6381723u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Monitorable, innerException, "Got exception while updating the project instance as deprovisioned for site:{0}.", val.ID);
				throw;
			}
			ULS.SendTraceTag(6944909u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Instance data is already removed from the database.");
		}
		ULS.SendTraceTag(143447u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "ProvisionFeatureEventHandler: Leaving FeatureDeactivating");
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		SPSite val = LookupSPSite(properties);
		if (string.Equals(upgradeActionName, "Remove ProjectSiteStapling", StringComparison.Ordinal))
		{
			Guid guid = new Guid("1B27EB80-F539-4A1E-87CC-0ECCB15AAB0B");
			val.Features.Remove(guid, true);
		}
		if (!string.Equals(upgradeActionName, "Remove BICenter", StringComparison.Ordinal))
		{
			return;
		}
		SPSiteUtility.DoActionForPwaWeb(val, delegate(SPWeb pwaweb)
		{
			if (!Utils.TryActivateNewBIFeatures(pwaweb))
			{
				ULS.SendTraceTag(5843167u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Flighting turned off for feature PWABIDocLibsFeature with ID={0}", ReportingConstants.PWABIDocLibsFeatureId);
			}
		});
	}

	private SPSite LookupSPSite(SPFeatureReceiverProperties properties)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)properties.Definition.Scope != 2)
		{
			ULS.SendTraceTag(143448u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ProvisionFeatureEventHandler: Feature definition scope was unexpected: {0}", ((object)properties.Definition.Scope).ToString());
			return null;
		}
		SPSite val = (SPSite)properties.Feature.Parent;
		if (val == null)
		{
			ULS.SendTraceTag(143449u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "ProvisionFeatureEventHandler: Cannot obtain web object.");
			return null;
		}
		return val;
	}
}
