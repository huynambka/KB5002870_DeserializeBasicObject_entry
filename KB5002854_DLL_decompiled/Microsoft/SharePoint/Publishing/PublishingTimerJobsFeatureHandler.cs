using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class PublishingTimerJobsFeatureHandler : SPFeatureReceiver
{
	private const string VariationsInfrastructure = "VariationsInfrastructure";

	private const string SitemapTimerJob = "SitemapTimerJob";

	private const string SearchChangeLogGeneratorTimerJob = "SearchChangeLogGeneratorJob";

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(1651193449u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingTimerJobs Feature activation started.");
		try
		{
			CommonUtilities.ConfirmNotNull(properties, "properties");
			CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
			object parent = properties.Feature.Parent;
			SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
			CommonUtilities.ConfirmNotNull(val, "webApplication");
			if (val is SPAdministrationWebApplication)
			{
				ULS.SendTraceTag(1651193450u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Omitting registration of Publishing timer jobs because this is an administration web application.");
			}
			else
			{
				AddSchedulingJobDefinitions(val);
				AddNotificationJobDefinition(val);
				AddSitemapJobDefinitions(val);
				AddPropagateItemsJobDefinition(val);
				AddSearchChangeLogGeneratorJobDefinition(val);
				AddVariationSpawningJobDefinitions(val, updateExisting: false);
				AddPersistedNavTermSetSyncJobDefinition(val);
			}
			ULS.SendTraceTag(1651193451u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PublishingTimerJobs Feature activation completed successfully.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1651193452u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "PublishingTimerJobs Feature activation failed. Exception: %s.", ex.ToString());
			throw;
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureInstalled(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUninstalling(SPFeatureReceiverProperties properties)
	{
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		CommonUtilities.ConfirmNotNull(upgradeActionName, "upgradeActionName");
		CommonUtilities.ConfirmNotNull(properties, "properties");
		CommonUtilities.ConfirmNotNull(properties.Feature, "properties.Feature");
		CommonUtilities.ConfirmNotNull(properties.Feature.Parent, "properties.Feature.Parent");
		object parent = properties.Feature.Parent;
		SPWebApplication val = (SPWebApplication)((parent is SPWebApplication) ? parent : null);
		if (!((SPPersistedObject)(object)val == (SPPersistedObject)null))
		{
			SPLog instance = SPLog.GetInstance(typeof(PublishingFeatureHandler));
			switch (upgradeActionName)
			{
			case "VariationsInfrastructure":
				RemoveVariationJobs(val, instance);
				AddVariationSpawningJobDefinitions(val, updateExisting: true);
				break;
			case "SitemapTimerJob":
				AddSitemapJobDefinitions(val);
				break;
			case "PersistedNavTermSetSyncJob":
				AddPersistedNavTermSetSyncJobDefinition(val);
				break;
			case "SearchChangeLogGeneratorJob":
				RemoveSearchChangeLogGeneratorJobDefinition(val);
				AddSearchChangeLogGeneratorJobDefinition(val);
				break;
			}
		}
	}

	private static void AddPropagateItemsJobDefinition(SPWebApplication webApp)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_001f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0025: Expected O, but got Unknown
					PropagateListItemJob value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<PropagateListItemJob>(PropagateListItemJob.DefaultTimerJobName);
					if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
					{
						SPMinuteSchedule val2 = new SPMinuteSchedule();
						val2.BeginSecond = 0;
						val2.EndSecond = 59;
						val2.Interval = 15;
						PropagateListItemJob propagateListItemJob = new PropagateListItemJob(webApp);
						((SPJobDefinition)propagateListItemJob).Schedule = (SPSchedule)(object)val2;
						((SPPersistedObject)propagateListItemJob).Update();
						ULS.SendTraceTag(1406735u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Propagate items timer job created.");
					}
					else
					{
						ULS.SendTraceTag(1406736u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Skipped creating Propagate items timer job since it already exists.");
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1406737u, ULSCat.msoulscat_CMS_Provisioning, ex, "AddPropagateItemsJobDefinition failed.");
			throw ProvisioningHelper.HandleProvisioningError("Propagate items timer job creation failure", ex);
		}
	}

	private static void AddNotificationJobDefinition(SPWebApplication webApp)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_004c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0052: Expected O, but got Unknown
					NotificationJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<NotificationJobDefinition>(NotificationJobDefinition.DefaultTimerJobName);
					if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
					{
						value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<NotificationJobDefinition>(NotificationJobDefinition.NotificationJobGuid.ToString());
					}
					if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
					{
						SPSchedule schedule = (SPSchedule)new SPDailySchedule();
						NotificationJobDefinition notificationJobDefinition = new NotificationJobDefinition(webApp);
						((SPJobDefinition)notificationJobDefinition).Schedule = schedule;
						((SPPersistedObject)notificationJobDefinition).Update();
						ULS.SendTraceTag(1651193453u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Notification timer job created.");
					}
					else
					{
						ULS.SendTraceTag(1651193454u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Skipped creating Notification timer job since it already exists.");
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1651193455u, ULSCat.msoulscat_CMS_Provisioning, ex, "AddNotificationJobDefinition failed.");
			throw ProvisioningHelper.HandleProvisioningError("Notification timer job creation failure", ex);
		}
	}

	private static void AddSitemapJobDefinitions(SPWebApplication webApp)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(812258u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Creating sitemap timer job for Web Application:'{0}'.", ((SPPersistedObject)webApp).DisplayName);
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_002b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Expected O, but got Unknown
					SPJobDefinition val2 = (SPJobDefinition)(object)((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<SPSitemapJobDefinition>("SPSitemapJobDefinition");
					if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
					{
						val2 = (SPJobDefinition)(object)new SPSitemapJobDefinition(webApp);
						SPDailySchedule val3 = new SPDailySchedule();
						val3.BeginHour = 2;
						val3.EndHour = 23;
						val3.EndMinute = 59;
						val2.Schedule = (SPSchedule)(object)val3;
						ULS.SendTraceTag(812259u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Sitemap timer job created: '{0}'", ((SPPersistedObject)webApp).Id);
					}
					else
					{
						ULS.SendTraceTag(812288u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Sitemap timer job existed: '{0}'", ((SPPersistedObject)webApp).Id);
					}
					val2.IsDisabled = false;
					((SPPersistedObject)val2).Update();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(812289u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Sitemap timer job creation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	private static void RemoveSearchChangeLogGeneratorJobDefinition(SPWebApplication webApp)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(2478162u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Verbose, "Remove Search ChangeLog Generator job for Web Application:'{0}'.", ((SPPersistedObject)webApp).DisplayName);
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					SPJobDefinition value = (SPJobDefinition)(object)((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<SearchChangeLogGeneratorJobDefinition>("SearchChangeLogGeneratorJobDefinition");
					if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
					{
						((SPPersistedObject)value).Delete();
						ULS.SendTraceTag(2478163u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "RemoveSearchChangeLogGeneratorJobDefinition: Search ChangeLog Generator job deleted: '{0}'", ((SPPersistedObject)webApp).DisplayName);
					}
					else
					{
						ULS.SendTraceTag(2478164u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "RemoveSearchChangeLogGeneratorJobDefinition: Search ChangeLog Generator timer job does not exist: '{0}'", ((SPPersistedObject)webApp).DisplayName);
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2478165u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "RemoveSearchChangeLogGeneratorJobDefinition: failed with exception: {0}.", ex.ToString());
			throw;
		}
	}

	private static void AddSearchChangeLogGeneratorJobDefinition(SPWebApplication webApp)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(1585732u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Creating Search ChangeLog Generator job for Web Application:'{0}'.", ((SPPersistedObject)webApp).DisplayName);
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0037: Unknown result type (might be due to invalid IL or missing references)
					//IL_003d: Expected O, but got Unknown
					SPJobDefinition val2 = (SPJobDefinition)(object)((SPPersistedObjectCollection<SPJobDefinition>)(object)((SPService)webApp.WebService).JobDefinitions).GetValue<SearchChangeLogGeneratorJobDefinition>("SearchChangeLogGeneratorJobDefinition");
					if ((SPPersistedObject)(object)val2 == (SPPersistedObject)null)
					{
						val2 = (SPJobDefinition)(object)new SearchChangeLogGeneratorJobDefinition((SPService)(object)webApp.WebService, null, (SPJobLockType)2);
						SPMinuteSchedule val3 = new SPMinuteSchedule();
						val3.BeginSecond = 0;
						val3.Interval = 5;
						val2.Schedule = (SPSchedule)(object)val3;
						ULS.SendTraceTag(1585733u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Search ChangeLog Generator job created: '{0}'", ((SPPersistedObject)webApp).DisplayName);
					}
					else
					{
						ULS.SendTraceTag(1585734u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Search ChangeLog Generator timer job existed: '{0}'", ((SPPersistedObject)webApp).DisplayName);
					}
					val2.IsDisabled = false;
					((SPPersistedObject)val2).Update();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1585735u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "Search ChangeLog Generator timer job creation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}

	private static void AddSchedulingJobDefinitions(SPWebApplication webApp)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					SPSchedule schedule = SPSchedule.FromString("every 1 minutes between 0 and 59");
					ApprovalJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<ApprovalJobDefinition>(ApprovalJobDefinition.DefaultTimerJobName);
					if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
					{
						value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<ApprovalJobDefinition>(ApprovalJobDefinition.ApprovalWorkItemGuid.ToString());
					}
					if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
					{
						ApprovalJobDefinition approvalJobDefinition = new ApprovalJobDefinition(webApp);
						((SPJobDefinition)approvalJobDefinition).Schedule = schedule;
						((SPPersistedObject)approvalJobDefinition).Update();
						ULS.SendTraceTag(1651193456u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created approval job definition.");
					}
					else
					{
						ULS.SendTraceTag(1651193457u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Skipped creating approval job definition since it already exists.");
					}
					UnpublishJobDefinition value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<UnpublishJobDefinition>(UnpublishJobDefinition.DefaultTimerJobName);
					if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
					{
						value2 = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<UnpublishJobDefinition>(UnpublishJobDefinition.UnpublishWorkItemGuid.ToString());
					}
					if ((SPPersistedObject)(object)value2 == (SPPersistedObject)null)
					{
						UnpublishJobDefinition unpublishJobDefinition = new UnpublishJobDefinition(webApp);
						((SPJobDefinition)unpublishJobDefinition).Schedule = schedule;
						((SPPersistedObject)unpublishJobDefinition).Update();
						ULS.SendTraceTag(1651193458u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created unpublish job definition.");
					}
					else
					{
						ULS.SendTraceTag(1651193459u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Skipped creating unpublish job definitions since it already exists.");
					}
					ULS.SendTraceTag(1651193460u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created scheduling job definitions.");
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1651193461u, ULSCat.msoulscat_CMS_Provisioning, ex, "AddSchedulingJobDefinitions failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetString("ErrorProvisioningSchedulingJobDefinitions"), ex);
		}
	}

	internal static void AddVariationSpawningJobDefinitions(SPWebApplication webApp, bool updateExisting)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0006: Expected O, but got Unknown
					//IL_001d: Unknown result type (might be due to invalid IL or missing references)
					//IL_0023: Expected O, but got Unknown
					//IL_003a: Unknown result type (might be due to invalid IL or missing references)
					//IL_0040: Expected O, but got Unknown
					SPMinuteSchedule val2 = new SPMinuteSchedule();
					val2.BeginSecond = 0;
					val2.EndSecond = 59;
					val2.Interval = 15;
					SPMinuteSchedule val3 = new SPMinuteSchedule();
					val3.BeginSecond = 0;
					val3.EndSecond = 59;
					val3.Interval = 30;
					SPHourlySchedule val4 = new SPHourlySchedule();
					val4.BeginMinute = 0;
					val4.EndMinute = 59;
					bool flag = false;
					PropogateVariationPageJobDefinition propogateVariationPageJobDefinition = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<PropogateVariationPageJobDefinition>(PropogateVariationPageJobDefinition.DefaultTimerJobName);
					if ((SPPersistedObject)(object)propogateVariationPageJobDefinition == (SPPersistedObject)null)
					{
						propogateVariationPageJobDefinition = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<PropogateVariationPageJobDefinition>(PropogateVariationPageJobDefinition.PropogateVariationPageWorkItemGuid.ToString());
					}
					if ((SPPersistedObject)(object)propogateVariationPageJobDefinition == (SPPersistedObject)null)
					{
						propogateVariationPageJobDefinition = new PropogateVariationPageJobDefinition(webApp);
						flag = true;
						ULS.SendTraceTag(1651193462u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created propagate variations page job definition.");
					}
					if ((SPPersistedObject)(object)propogateVariationPageJobDefinition != (SPPersistedObject)null && (updateExisting || flag))
					{
						((SPJobDefinition)propogateVariationPageJobDefinition).Schedule = (SPSchedule)(object)val2;
						((SPPersistedObject)propogateVariationPageJobDefinition).Update();
						ULS.SendTraceTag(75676u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Propagate variations page definitions schedule updated to 15 minutes.");
					}
					else
					{
						ULS.SendTraceTag(1651193463u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Skipped creating/updating propagate variations page definitions since it already exists.");
					}
					flag = false;
					SpawnSitesJobDefinition spawnSitesJobDefinition = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<SpawnSitesJobDefinition>(SpawnSitesJobDefinition.DefaultTimerJobName);
					if ((SPPersistedObject)(object)spawnSitesJobDefinition == (SPPersistedObject)null)
					{
						spawnSitesJobDefinition = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<SpawnSitesJobDefinition>(SpawnSitesJobDefinition.SpawnSitesWorkItemGuid.ToString());
					}
					if ((SPPersistedObject)(object)spawnSitesJobDefinition == (SPPersistedObject)null)
					{
						spawnSitesJobDefinition = new SpawnSitesJobDefinition(webApp);
						flag = true;
						ULS.SendTraceTag(1651193464u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created spawn variations site job definition.");
					}
					if ((SPPersistedObject)(object)spawnSitesJobDefinition != (SPPersistedObject)null && (flag || updateExisting))
					{
						((SPJobDefinition)spawnSitesJobDefinition).Schedule = (SPSchedule)(object)val3;
						((SPPersistedObject)spawnSitesJobDefinition).Update();
						ULS.SendTraceTag(75677u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Spawn variations site definitions schedule updated to every 30 minutes.");
					}
					else
					{
						ULS.SendTraceTag(1651193465u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Skipped creating spawn variations site definitions since it already exists.");
					}
					flag = false;
					CreateVariationHierarchiesJobDefinition createVariationHierarchiesJobDefinition = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<CreateVariationHierarchiesJobDefinition>(CreateVariationHierarchiesJobDefinition.DefaultTimerJobName);
					if ((SPPersistedObject)(object)createVariationHierarchiesJobDefinition == (SPPersistedObject)null)
					{
						createVariationHierarchiesJobDefinition = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<CreateVariationHierarchiesJobDefinition>(CreateVariationHierarchiesJobDefinition.CreateVariationHierarchiesWorkItemGuid.ToString());
					}
					if ((SPPersistedObject)(object)createVariationHierarchiesJobDefinition == (SPPersistedObject)null)
					{
						createVariationHierarchiesJobDefinition = new CreateVariationHierarchiesJobDefinition(webApp);
						flag = true;
						ULS.SendTraceTag(1651914090u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created create variations hierarchies job definition.");
					}
					if ((SPPersistedObject)(object)createVariationHierarchiesJobDefinition != (SPPersistedObject)null && (flag || updateExisting))
					{
						((SPJobDefinition)createVariationHierarchiesJobDefinition).Schedule = (SPSchedule)(object)val4;
						((SPPersistedObject)createVariationHierarchiesJobDefinition).Update();
						ULS.SendTraceTag(75678u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Create Hierarchies job definition schedule updated to every hour.");
					}
					else
					{
						ULS.SendTraceTag(1651914091u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Skipped creating create variations hierarchies definitions since it already exists.");
					}
					ULS.SendTraceTag(1651193466u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "Created variation page and site spawn job definition.");
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1651193648u, ULSCat.msoulscat_CMS_Provisioning, ex, "AddVariationSpawningJobDefinitions failed.");
			throw ProvisioningHelper.HandleProvisioningError(Resources.GetString("ErrorProvisioningVariationSpawningJobDefinitions"), ex);
		}
	}

	internal static void RemoveVariationJobs(SPWebApplication webApp, SPLog log)
	{
		CommonUtilities.ConfirmNotNull(webApp, "webApp");
		if (log != null)
		{
			log.Info($"Enter: Removing obsolete V4 Variation Jobs for {((SPPersistedObject)webApp).Name}");
		}
		CreateVariationSiteJobDefinition value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<CreateVariationSiteJobDefinition>(CreateVariationSiteJobDefinition.DefaultTimerJobName);
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			value = ((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<CreateVariationSiteJobDefinition>(CreateVariationSiteJobDefinition.CreateVariationSiteWorkItemGuid.ToString());
		}
		if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(75682u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Unexpected, "Create Variation Site job definition could not be found. Unable to delete job definition. ");
			if (log != null)
			{
				log.Info("Create Variation Site job definition could not be found. Unable to delete job definition.");
			}
		}
		else
		{
			((SPPersistedObject)value).Delete();
			ULS.SendTraceTag(75683u, ULSCat.msoulscat_CMS_SiteManagement, ULSTraceLevel.Medium, "Create Variation Site job is obsolete. The scheduled job was deleted.");
			if (log != null)
			{
				log.Info("Create Variation Site job definition was found and deleted.");
			}
		}
		if (log != null)
		{
			log.Info($"Leave: Removing obsolete V4 Variation Jobs for {((SPPersistedObject)webApp).Name}");
		}
	}

	private static void AddPersistedNavTermSetSyncJobDefinition(SPWebApplication webApp)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.SendTraceTag(1417885u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "Creating PersistedNavTermSetSyncJob for Web Application:'{0}'.", ((SPPersistedObject)webApp).DisplayName);
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_002b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Expected O, but got Unknown
					SPJobDefinition value = (SPJobDefinition)(object)((SPPersistedObjectCollection<SPJobDefinition>)(object)webApp.JobDefinitions).GetValue<PersistedNavigationTermSetSyncJobDefinition>("PersistedNavTermSetSyncJob");
					if ((SPPersistedObject)(object)value == (SPPersistedObject)null)
					{
						value = (SPJobDefinition)(object)new PersistedNavigationTermSetSyncJobDefinition(webApp);
						SPHourlySchedule val2 = new SPHourlySchedule();
						val2.BeginMinute = 0;
						val2.EndMinute = 59;
						value.Schedule = (SPSchedule)(object)val2;
						((SPPersistedObject)value).Update();
						ULS.SendTraceTag(1417886u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.High, "PersistedNavTermSetSyncJob for Web Application created: '{0}'", ((SPPersistedObject)webApp).DisplayName);
					}
					else
					{
						ULS.SendTraceTag(1417887u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Medium, "PersistedNavTermSetSyncJob existed: '{0}'", ((SPPersistedObject)webApp).DisplayName);
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1417888u, ULSCat.msoulscat_CMS_Provisioning, ULSTraceLevel.Unexpected, "PersistedNavTermSetSyncJob creation failed. Exception: {0}.", ex.ToString());
			throw;
		}
	}
}
