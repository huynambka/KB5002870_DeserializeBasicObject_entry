using System;
using System.Data;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

public static class SPFeatureActivationManager
{
	private const string provisionedPropertyName = "AsyncProvisioned";

	private const string provisionedPropertyValue = "True";

	public static bool IsAsyncFeatureActivationStageComplete(SPSite site)
	{
		return !site.AsyncFeatureActivationPending;
	}

	public static bool IsAsyncFeatureActivationStageComplete(SPWeb web)
	{
		return !web.Site.AsyncFeatureActivationPending;
	}

	public static SPAsyncFeatureActivationStatus EnsureFeatureActivated(SPSite site, Guid featureId, Guid lockerId)
	{
		return EnsureFeatureActivatedGeneric(site, featureId, lockerId);
	}

	public static SPAsyncFeatureActivationStatus EnsureFeatureActivated(SPWeb web, Guid featureId, Guid lockerId)
	{
		return EnsureFeatureActivatedGeneric(web, featureId, lockerId);
	}

	public static bool TryUpdateAsyncFeatureActivationWorkItemSchedule(SPSite site, DateTime processingDate)
	{
		bool result = false;
		string text = null;
		if (!string.IsNullOrEmpty(SPFeatureActivationContext.Current.FeaturesToActivateAsync.ToString()))
		{
			text = SPFeatureActivationContext.Current.FeaturesToActivateAsync.ToString();
			ULS.SendTraceTag(18467041u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPFeatureActivationManager.UpdateAsyncFeatureActivationWorkItemSchedule: Obtained payload from Context for site {0}: {1}", site.SiteId, text);
		}
		else
		{
			if (!site.SiteMasterId.HasValue)
			{
				ULS.SendTraceTag(18467043u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPFeatureActivationManager.UpdateAsyncFeatureActivationWorkItemSchedule: Could not obtain Payload for site {0}", site.SiteId);
				return false;
			}
			SPSiteMasterManager sPSiteMasterManager = new SPSiteMasterManager(site.ContentDatabase);
			SPSiteMaster siteMaster = sPSiteMasterManager.GetSiteMaster(site.SiteMasterId.Value);
			text = siteMaster.FeaturesToActivateAsyncString;
			ULS.SendTraceTag(18467042u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPFeatureActivationManager.UpdateAsyncFeatureActivationWorkItemSchedule: Obtained payload from SiteMaster for site {0}: {1}", site.SiteId, text);
		}
		SPWorkItemCollection sPWorkItemCollection = new SPWorkItemCollection(site, SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationWorkType, site.RootWeb.CurrentUser.ID, Guid.Empty, text, getFutureWorkItems: true);
		foreach (SPWorkItem item in sPWorkItemCollection)
		{
			sPWorkItemCollection.UpdateWorkItem(item.Id, processingDate, item.BinaryPayload, item.TextPayload);
			result = true;
		}
		return result;
	}

	public static bool TryAcquireFeatureLock(SPSite site, Guid callerId)
	{
		FeatureLockStatus lockStatus = FeatureLockStatus.Unknown;
		SPFeatureLock sPFeatureLock = new SPFeatureLock(site, callerId);
		bool flag = sPFeatureLock.AcquireLock(callerId, out lockStatus);
		ULS.SendTraceTag(18468864u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPFeatureActivationManager.TryAcquireFeatureLock: SPFeatureLock.AcquireLock Result for Site {0} and Locker {1} : {2}", site.SiteId, callerId, flag);
		return flag;
	}

	public static bool TryReleaseFeatureLock(SPSite site, Guid callerId)
	{
		SPFeatureLock sPFeatureLock = new SPFeatureLock(site, callerId);
		bool flag = sPFeatureLock.ReleaseLock();
		ULS.SendTraceTag(18468865u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPFeatureActivationManager.TryReleaseFeatureLock: SPFeatureLock.AcquireLock Result for Site {0} and Locker {1} : {2}", site.SiteId, callerId, flag);
		return flag;
	}

	private static bool IsAsyncActivationComplete(SPFeature feature)
	{
		if (feature.Properties == null)
		{
			return false;
		}
		foreach (SPFeatureProperty property in feature.Properties)
		{
			if (property.Name.Equals("AsyncProvisioned", StringComparison.CurrentCulture))
			{
				return true;
			}
		}
		return false;
	}

	private static SPAsyncFeatureActivationStatus EnsureFeatureActivatedGeneric(object parent, Guid featureId, Guid lockerId)
	{
		SPAsyncFeatureActivationStatus result = SPAsyncFeatureActivationStatus.Unknown;
		SPSite site = null;
		SPWeb web = null;
		if (parent.GetType() == typeof(SPSite))
		{
			site = (SPSite)parent;
			site.Features.EnsureFeaturesData(force: true);
			SPFeature feature = site.Features.GetFeature(featureId);
			if (feature != null && IsAsyncActivationComplete(feature))
			{
				return SPAsyncFeatureActivationStatus.Active;
			}
		}
		else
		{
			if (!(parent.GetType() == typeof(SPWeb)))
			{
				throw new NotSupportedException("Object Type passed is not a Site or Web");
			}
			web = (SPWeb)parent;
			site = web.Site;
			web.Features.EnsureFeaturesData(force: true);
			SPFeature feature2 = web.Features.GetFeature(featureId);
			if (feature2 != null && IsAsyncActivationComplete(feature2))
			{
				return SPAsyncFeatureActivationStatus.Active;
			}
		}
		SPFeatureLock sPFeatureLock = new SPFeatureLock(site, lockerId);
		bool flag = false;
		try
		{
			flag = sPFeatureLock.AcquireLock(featureId, out var _);
			if (flag)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					if (web == null)
					{
						AddFeature(site, featureId);
					}
					else
					{
						AddFeature(web, featureId);
					}
				});
				result = SPAsyncFeatureActivationStatus.Active;
			}
			else if (!site.ContentDatabase.SupportsOnDemandFeatureActivation)
			{
				result = SPAsyncFeatureActivationStatus.LockingFailure;
			}
			else
			{
				EnqueueFeatureActivationRequest(site, featureId);
				result = SPAsyncFeatureActivationStatus.Enqueued;
			}
		}
		finally
		{
			if (flag)
			{
				sPFeatureLock.ReleaseLock();
			}
		}
		return result;
	}

	private static void EnqueueFeatureActivationRequest(SPSite site, Guid featureId)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_EnqueueFeatureActivation(site.SiteId, featureId);
		site.ContentDatabase.SqlSession.ExecuteNonQuery(sPSqlCommand);
	}

	internal static void AddFeature(SPSite site, Guid featureId)
	{
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
		{
			SPFeature feature = site.Features.GetFeature(featureId);
			if (feature == null)
			{
				try
				{
					feature = site.Features.Add(featureId);
					SetProvisionedProperty(feature);
					return;
				}
				catch (DuplicateNameException)
				{
					ULS.SendTraceTag(17908828u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFeatureActivationManager.AddFeature: Feature {0} was already found active on Site {1}", featureId, site.SiteId);
					return;
				}
			}
			ULS.SendTraceTag(17367696u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFeatureActivationManager.AddFeature: Feature {0} was already found active on Site {1}", featureId, site.SiteId);
		}
	}

	internal static void AddFeature(SPWeb web, Guid featureId)
	{
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
		{
			SPFeature feature = web.Features.GetFeature(featureId);
			if (feature == null)
			{
				try
				{
					feature = web.Features.Add(featureId);
					SetProvisionedProperty(feature);
					return;
				}
				catch (DuplicateNameException)
				{
					ULS.SendTraceTag(17908829u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFeatureActivationManager.AddFeature: Feature {0} was already found active on Web {1}", featureId, web.ID);
					return;
				}
			}
			ULS.SendTraceTag(17367697u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFeatureActivationManager.AddFeature: Feature {0} was already found active on Web {1}", featureId, web.ID);
		}
	}

	internal static void ProvisionFieldsAndContentTypes(SPSite site)
	{
		Guid contentTypes = FeatureIds.ContentTypes;
		Guid fields = FeatureIds.Fields;
		if (!site.ContentTypesAndFieldActivationPending)
		{
			return;
		}
		SPFeatureActivationContext.Current.DelayActivateCTypesFeature = false;
		SPFeatureDefinition featureDefinition = SPFarm.Local.FeatureDefinitions.GetFeatureDefinition(contentTypes, site.CompatibilityLevel);
		SPFeatureDefinition featureDefinition2 = SPFarm.Local.FeatureDefinitions.GetFeatureDefinition(fields, site.CompatibilityLevel);
		SPWeb rootWeb = site.RootWeb;
		bool allowUnsafeUpdates = rootWeb.AllowUnsafeUpdates;
		bool allowUnsafeUpdates2 = site.AllowUnsafeUpdates;
		rootWeb.AllowUnsafeUpdates = true;
		site.AllowUnsafeUpdates = true;
		try
		{
			SPElementDefinitionCollection elementDefinitions = featureDefinition2.GetElementDefinitions(rootWeb.UICulture);
			elementDefinitions.ProvisionElements(featureDefinition2.Properties, null, site, null, SPFeatureActivateFlags.Activate, fForce: false);
			SPElementDefinitionCollection elementDefinitions2 = featureDefinition.GetElementDefinitions(rootWeb.UICulture);
			elementDefinitions2.ProvisionElements(featureDefinition.Properties, null, site, null, SPFeatureActivateFlags.Activate, fForce: false);
			site.ContentTypesAndFieldActivationPending = false;
		}
		finally
		{
			rootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			site.AllowUnsafeUpdates = allowUnsafeUpdates2;
		}
	}

	internal static void ProvisionFieldsAndContentTypes(HttpContext context)
	{
		Guid id = new Guid("7c5d1cc5-c513-4b47-a699-762144a1cd57");
		if (SPKillSwitch.IsActivated(id, "9/12/2016", "DisableUIProvisionFieldsAndContentTypesKillSwitchID"))
		{
			return;
		}
		if (context == null)
		{
			ULS.SendTraceTag(20255894u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "SPFeatureActivationManager.ProvisionFieldsAndContentTypes: HttpContext was NULL");
			return;
		}
		SPSite contextSite = SPControl.GetContextSite(context);
		SPWeb contextWeb = SPControl.GetContextWeb(context);
		if (contextSite == null || contextWeb == null)
		{
			ULS.SendTraceTag(20255895u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "SPFeatureActivationManager.ProvisionFieldsAndContentTypes: Unable to get the web/site from HttpCpntext");
			return;
		}
		bool allowUnsafeUpdates = contextWeb.AllowUnsafeUpdates;
		contextWeb.AllowUnsafeUpdates = true;
		try
		{
			if (contextSite.ContentTypesAndFieldActivationPending)
			{
				ProvisionFieldsAndContentTypes(contextSite);
			}
		}
		finally
		{
			contextWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	private static void SetProvisionedProperty(SPFeature feature)
	{
		if (feature.Properties == null)
		{
			feature.Properties = new SPFeaturePropertyCollection(feature);
		}
		feature.Properties.Add(new SPFeatureProperty("AsyncProvisioned", "True"));
		feature.Properties.Update();
	}
}
