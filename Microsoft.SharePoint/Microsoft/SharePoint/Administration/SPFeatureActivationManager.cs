using System;
using System.Data;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008C0 RID: 2240
	public static class SPFeatureActivationManager
	{
		// Token: 0x06005C74 RID: 23668 RVA: 0x002C289F File Offset: 0x002C0A9F
		public static bool IsAsyncFeatureActivationStageComplete(SPSite site)
		{
			return !site.AsyncFeatureActivationPending;
		}

		// Token: 0x06005C75 RID: 23669 RVA: 0x002C28AA File Offset: 0x002C0AAA
		public static bool IsAsyncFeatureActivationStageComplete(SPWeb web)
		{
			return !web.Site.AsyncFeatureActivationPending;
		}

		// Token: 0x06005C76 RID: 23670 RVA: 0x002C28BA File Offset: 0x002C0ABA
		public static SPAsyncFeatureActivationStatus EnsureFeatureActivated(SPSite site, Guid featureId, Guid lockerId)
		{
			return SPFeatureActivationManager.EnsureFeatureActivatedGeneric(site, featureId, lockerId);
		}

		// Token: 0x06005C77 RID: 23671 RVA: 0x002C28C4 File Offset: 0x002C0AC4
		public static SPAsyncFeatureActivationStatus EnsureFeatureActivated(SPWeb web, Guid featureId, Guid lockerId)
		{
			return SPFeatureActivationManager.EnsureFeatureActivatedGeneric(web, featureId, lockerId);
		}

		// Token: 0x06005C78 RID: 23672 RVA: 0x002C28D0 File Offset: 0x002C0AD0
		public static bool TryUpdateAsyncFeatureActivationWorkItemSchedule(SPSite site, DateTime processingDate)
		{
			bool flag = false;
			string text;
			if (!string.IsNullOrEmpty(SPFeatureActivationContext.Current.FeaturesToActivateAsync.ToString()))
			{
				text = SPFeatureActivationContext.Current.FeaturesToActivateAsync.ToString();
				ULS.SendTraceTag(18467041U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPFeatureActivationManager.UpdateAsyncFeatureActivationWorkItemSchedule: Obtained payload from Context for site {0}: {1}", new object[] { site.SiteId, text });
			}
			else
			{
				if (site.SiteMasterId == null)
				{
					ULS.SendTraceTag(18467043U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "SPFeatureActivationManager.UpdateAsyncFeatureActivationWorkItemSchedule: Could not obtain Payload for site {0}", new object[] { site.SiteId });
					return false;
				}
				SPSiteMasterManager spsiteMasterManager = new SPSiteMasterManager(site.ContentDatabase);
				SPSiteMaster siteMaster = spsiteMasterManager.GetSiteMaster(site.SiteMasterId.Value);
				text = siteMaster.FeaturesToActivateAsyncString;
				ULS.SendTraceTag(18467042U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPFeatureActivationManager.UpdateAsyncFeatureActivationWorkItemSchedule: Obtained payload from SiteMaster for site {0}: {1}", new object[] { site.SiteId, text });
			}
			SPWorkItemCollection spworkItemCollection = new SPWorkItemCollection(site, SPAsyncFeatureActivationJobDefinition.AsyncFeatureActivationWorkType, site.RootWeb.CurrentUser.ID, Guid.Empty, text, true);
			foreach (object obj in spworkItemCollection)
			{
				SPWorkItem spworkItem = (SPWorkItem)obj;
				spworkItemCollection.UpdateWorkItem(spworkItem.Id, processingDate, spworkItem.BinaryPayload, spworkItem.TextPayload);
				flag = true;
			}
			return flag;
		}

		// Token: 0x06005C79 RID: 23673 RVA: 0x002C2A70 File Offset: 0x002C0C70
		public static bool TryAcquireFeatureLock(SPSite site, Guid callerId)
		{
			FeatureLockStatus featureLockStatus = FeatureLockStatus.Unknown;
			SPFeatureLock spfeatureLock = new SPFeatureLock(site, callerId);
			bool flag = spfeatureLock.AcquireLock(callerId, out featureLockStatus);
			ULS.SendTraceTag(18468864U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPFeatureActivationManager.TryAcquireFeatureLock: SPFeatureLock.AcquireLock Result for Site {0} and Locker {1} : {2}", new object[] { site.SiteId, callerId, flag });
			return flag;
		}

		// Token: 0x06005C7A RID: 23674 RVA: 0x002C2AD0 File Offset: 0x002C0CD0
		public static bool TryReleaseFeatureLock(SPSite site, Guid callerId)
		{
			SPFeatureLock spfeatureLock = new SPFeatureLock(site, callerId);
			bool flag = spfeatureLock.ReleaseLock();
			ULS.SendTraceTag(18468865U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "SPFeatureActivationManager.TryReleaseFeatureLock: SPFeatureLock.AcquireLock Result for Site {0} and Locker {1} : {2}", new object[] { site.SiteId, callerId, flag });
			return flag;
		}

		// Token: 0x06005C7B RID: 23675 RVA: 0x002C2B2C File Offset: 0x002C0D2C
		private static bool IsAsyncActivationComplete(SPFeature feature)
		{
			if (feature.Properties == null)
			{
				return false;
			}
			foreach (object obj in feature.Properties)
			{
				SPFeatureProperty spfeatureProperty = (SPFeatureProperty)obj;
				if (spfeatureProperty.Name.Equals("AsyncProvisioned", StringComparison.CurrentCulture))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005C7C RID: 23676 RVA: 0x002C2BDC File Offset: 0x002C0DDC
		private static SPAsyncFeatureActivationStatus EnsureFeatureActivatedGeneric(object parent, Guid featureId, Guid lockerId)
		{
			SPAsyncFeatureActivationStatus spasyncFeatureActivationStatus = SPAsyncFeatureActivationStatus.Unknown;
			SPSite site = null;
			SPWeb web = null;
			if (parent.GetType() == typeof(SPSite))
			{
				site = (SPSite)parent;
				site.Features.EnsureFeaturesData(true);
				SPFeature feature = site.Features.GetFeature(featureId);
				if (feature != null && SPFeatureActivationManager.IsAsyncActivationComplete(feature))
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
				web.Features.EnsureFeaturesData(true);
				SPFeature feature2 = web.Features.GetFeature(featureId);
				if (feature2 != null && SPFeatureActivationManager.IsAsyncActivationComplete(feature2))
				{
					return SPAsyncFeatureActivationStatus.Active;
				}
			}
			SPFeatureLock spfeatureLock = new SPFeatureLock(site, lockerId);
			bool flag = false;
			try
			{
				FeatureLockStatus featureLockStatus;
				flag = spfeatureLock.AcquireLock(featureId, out featureLockStatus);
				if (flag)
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						if (web == null)
						{
							SPFeatureActivationManager.AddFeature(site, featureId);
							return;
						}
						SPFeatureActivationManager.AddFeature(web, featureId);
					});
					spasyncFeatureActivationStatus = SPAsyncFeatureActivationStatus.Active;
				}
				else if (!site.ContentDatabase.SupportsOnDemandFeatureActivation)
				{
					spasyncFeatureActivationStatus = SPAsyncFeatureActivationStatus.LockingFailure;
				}
				else
				{
					SPFeatureActivationManager.EnqueueFeatureActivationRequest(site, featureId);
					spasyncFeatureActivationStatus = SPAsyncFeatureActivationStatus.Enqueued;
				}
			}
			finally
			{
				if (flag)
				{
					spfeatureLock.ReleaseLock();
				}
			}
			return spasyncFeatureActivationStatus;
		}

		// Token: 0x06005C7D RID: 23677 RVA: 0x002C2D78 File Offset: 0x002C0F78
		private static void EnqueueFeatureActivationRequest(SPSite site, Guid featureId)
		{
			using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_EnqueueFeatureActivation(new Guid?(site.SiteId), new Guid?(featureId)))
			{
				site.ContentDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
			}
		}

		// Token: 0x06005C7E RID: 23678 RVA: 0x002C2DD0 File Offset: 0x002C0FD0
		internal static void AddFeature(SPSite site, Guid featureId)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				if (site.Features.GetFeature(featureId) == null)
				{
					try
					{
						SPFeature spfeature = site.Features.Add(featureId);
						SPFeatureActivationManager.SetProvisionedProperty(spfeature);
						goto IL_009E;
					}
					catch (DuplicateNameException)
					{
						ULS.SendTraceTag(17908828U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFeatureActivationManager.AddFeature: Feature {0} was already found active on Site {1}", new object[] { featureId, site.SiteId });
						goto IL_009E;
					}
				}
				ULS.SendTraceTag(17367696U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFeatureActivationManager.AddFeature: Feature {0} was already found active on Site {1}", new object[] { featureId, site.SiteId });
				IL_009E:;
			}
		}

		// Token: 0x06005C7F RID: 23679 RVA: 0x002C2EA4 File Offset: 0x002C10A4
		internal static void AddFeature(SPWeb web, Guid featureId)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				if (web.Features.GetFeature(featureId) == null)
				{
					try
					{
						SPFeature spfeature = web.Features.Add(featureId);
						SPFeatureActivationManager.SetProvisionedProperty(spfeature);
						goto IL_009E;
					}
					catch (DuplicateNameException)
					{
						ULS.SendTraceTag(17908829U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFeatureActivationManager.AddFeature: Feature {0} was already found active on Web {1}", new object[] { featureId, web.ID });
						goto IL_009E;
					}
				}
				ULS.SendTraceTag(17367697U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPFeatureActivationManager.AddFeature: Feature {0} was already found active on Web {1}", new object[] { featureId, web.ID });
				IL_009E:;
			}
		}

		// Token: 0x06005C80 RID: 23680 RVA: 0x002C2F78 File Offset: 0x002C1178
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
				elementDefinitions.ProvisionElements(featureDefinition2.Properties, null, site, null, SPFeatureActivateFlags.Activate, false);
				SPElementDefinitionCollection elementDefinitions2 = featureDefinition.GetElementDefinitions(rootWeb.UICulture);
				elementDefinitions2.ProvisionElements(featureDefinition.Properties, null, site, null, SPFeatureActivateFlags.Activate, false);
				site.ContentTypesAndFieldActivationPending = false;
			}
			finally
			{
				rootWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				site.AllowUnsafeUpdates = allowUnsafeUpdates2;
			}
		}

		// Token: 0x06005C81 RID: 23681 RVA: 0x002C3068 File Offset: 0x002C1268
		internal static void ProvisionFieldsAndContentTypes(HttpContext context)
		{
			Guid guid = new Guid("7c5d1cc5-c513-4b47-a699-762144a1cd57");
			if (SPKillSwitch.IsActivated(guid, "9/12/2016", "DisableUIProvisionFieldsAndContentTypesKillSwitchID"))
			{
				return;
			}
			if (context == null)
			{
				ULS.SendTraceTag(20255894U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "SPFeatureActivationManager.ProvisionFieldsAndContentTypes: HttpContext was NULL");
				return;
			}
			SPSite contextSite = SPControl.GetContextSite(context);
			SPWeb contextWeb = SPControl.GetContextWeb(context);
			if (contextSite == null || contextWeb == null)
			{
				ULS.SendTraceTag(20255895U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "SPFeatureActivationManager.ProvisionFieldsAndContentTypes: Unable to get the web/site from HttpCpntext");
				return;
			}
			bool allowUnsafeUpdates = contextWeb.AllowUnsafeUpdates;
			contextWeb.AllowUnsafeUpdates = true;
			try
			{
				if (contextSite.ContentTypesAndFieldActivationPending)
				{
					SPFeatureActivationManager.ProvisionFieldsAndContentTypes(contextSite);
				}
			}
			finally
			{
				contextWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}

		// Token: 0x06005C82 RID: 23682 RVA: 0x002C3110 File Offset: 0x002C1310
		private static void SetProvisionedProperty(SPFeature feature)
		{
			if (feature.Properties == null)
			{
				feature.Properties = new SPFeaturePropertyCollection(feature);
			}
			feature.Properties.Add(new SPFeatureProperty("AsyncProvisioned", "True"));
			feature.Properties.Update();
		}

		// Token: 0x040037C5 RID: 14277
		private const string provisionedPropertyName = "AsyncProvisioned";

		// Token: 0x040037C6 RID: 14278
		private const string provisionedPropertyValue = "True";
	}
}
