using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.5.0")]
internal sealed class RemoveAllMyWorkInOncePlace : SPFarmAction
{
	public override string Description => "Farm upgrade action to remove the All My Work In Once Place feature. Removes SPFeatures, then removes the WorkManagementService.";

	public override void Upgrade()
	{
		if (base.Farm == null)
		{
			throw new SPUpgradeException("Farm is null.");
		}
		base.Log.DebugTag(17102220u, "Starting RemoveAllMyWorkInOncePlace upgrade action. [FarmId={0}]", base.Farm.Id);
		RemoveSPFeatures();
		RemoveWorkManagementService();
		base.Log.DebugTag(17102221u, "Finished RemoveAllMyWorkInOncePlace Upgrade. [FarmId={0}]", base.Farm.Id);
	}

	private void RemoveSPFeatures()
	{
		try
		{
			base.Log.DebugTag(17102222u, "Start removing AWIOP farm-level features.");
			Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
			dictionary.Add(Guid.Parse("04A98AC6-82D5-4E01-80EA-C0B7D9699D94"), "MyTasksDashboardCustomRedirectFeatureId");
			dictionary.Add(Guid.Parse("4CC8AAB8-5AF0-45D7-A170-169EA583866E"), "MyTasksDashboardFeatureStaplingId");
			dictionary.Add(Guid.Parse("5F68444A-0131-4BB0-B013-454D925681A2"), "ExchangeSyncFeatureId");
			int num = 0;
			int count = base.Farm.FeatureDefinitions.Count;
			foreach (Guid key in dictionary.Keys)
			{
				base.Log.InfoTag(17102223u, "Attempting to get feature. [FeatureId={0}][Feature={1}]", key, dictionary[key]);
				SPFeatureDefinition sPFeatureDefinition = base.Farm.FeatureDefinitions[key];
				if (sPFeatureDefinition != null)
				{
					base.Log.InfoTag(17102224u, "Feature found, removing. [FeatureId={0}][Feature={1}]", key, dictionary[key]);
					base.Farm.FeatureDefinitions.Remove(key, force: true);
					num++;
				}
			}
			int count2 = base.Farm.FeatureDefinitions.Count;
			base.Log.DebugTag(17102225u, "Finished removing AWIOP farm-level features. [RemovedCount={0}][BeforeCount={1}][AfterCount={2}]", num, count, count2);
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(17102226u, "Failed removing AWIOP farm-level features. [Exception={0}]", ex.ToString());
		}
	}

	private void RemoveWorkManagementService()
	{
		try
		{
			base.Log.DebugTag(17102227u, "Start removing AWIOP Work Management Service.");
			int num = 0;
			foreach (SPServiceProxy serviceProxy in base.Farm.ServiceProxies)
			{
				if (serviceProxy.GetType().FullName == "Microsoft.Office.Server.WorkManagement.WorkManagementServiceProxy")
				{
					base.Log.InfoTag(17102228u, "ServiceProxy found, removing. [FullName={0}][Id={1}]", serviceProxy.GetType().FullName, serviceProxy.Id);
					num++;
					serviceProxy.Unprovision();
					serviceProxy.Delete();
				}
			}
			base.Log.InfoTag(17102229u, "RemoveWorkManagementService - done unprovisioning ServiceProxies. [serviceProxyMatchCount={0}]", num);
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			foreach (SPService service in base.Farm.Services)
			{
				if (!(service.GetType().FullName == "Microsoft.Office.Server.WorkManagement.WorkManagementService"))
				{
					continue;
				}
				base.Log.InfoTag(17102230u, "Service found, removing. [FullName={0}][Id={1}]", service.GetType().FullName, service.Id);
				num2++;
				List<SPServiceInstanceJobDefinition> list = new List<SPServiceInstanceJobDefinition>();
				List<WaitHandle> list2 = new List<WaitHandle>();
				foreach (SPServiceInstance instance in service.Instances)
				{
					base.Log.InfoTag(17102231u, "Service Instance found, kicking off unprovision timer job.  [FullName={0}][Id={1}]", instance.GetType().FullName, instance.Id);
					num4++;
					SPServiceInstanceJobDefinition sPServiceInstanceJobDefinition = new SPServiceInstanceJobDefinition(instance, provision: false);
					SPTimerJobAsyncResult sPTimerJobAsyncResult = SPTimerJobUtility.RunOneTimeJob(sPServiceInstanceJobDefinition, TimeSpan.FromMinutes(5.0), null, null);
					list2.Add(sPTimerJobAsyncResult.AsyncWaitHandle);
					list.Add(sPServiceInstanceJobDefinition);
				}
				foreach (WaitHandle item in list2)
				{
					item.WaitOne();
				}
				base.Log.InfoTag(17102232u, "Finished waiting for service instances to unprovision.  [WaitHandle.Count={0}]", list2.Count);
				foreach (SPServiceInstanceJobDefinition item2 in list)
				{
					try
					{
						item2.Delete();
					}
					catch
					{
						base.Log.InfoTag(17102233u, "Delete of the SPServiceInstanceJobDefinition failed, but it is probably benign. [JobName={0}]", item2.Name);
					}
				}
				base.Log.InfoTag(17102234u, "Finished explicitly deleting SPServiceInstanceJobDefinition timer jobs.");
				foreach (SPServiceInstance instance2 in service.Instances)
				{
					base.Log.InfoTag(17102235u, "Service Instance found, deleting.  [FullName={0}][Id={1}]", instance2.GetType().FullName, instance2.Id);
					instance2.Delete();
				}
				foreach (SPServiceApplication application in service.Applications)
				{
					base.Log.InfoTag(17102236u, "Service Application found, removing. [FullName={0}][Id={1}]", application.GetType().FullName, application.Id);
					num3++;
					application.Unprovision();
					application.Delete();
				}
				service.Unprovision();
				service.Delete();
			}
			base.Log.InfoTag(17102237u, "RemoveWorkManagementService - done unprovisioning Services, Service Applications and Service Instances. [webServiceMatchCount={0}][serviceAppMatchCount={1}][serviceInstanceMatchCount={2}]", num2, num3, num4);
			base.Log.DebugTag(17102238u, "Finished removing AWIOP Work Management Service.");
		}
		catch (Exception ex)
		{
			base.Log.ErrorTag(17102239u, "Failed removing AWIOP farm-level features. [Exception={0}]", ex.ToString());
		}
	}
}
