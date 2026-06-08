using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031CB RID: 12747
	[TargetSchemaVersion("16.0.5.0")]
	internal sealed class RemoveAllMyWorkInOncePlace : SPFarmAction
	{
		// Token: 0x17009D3B RID: 40251
		// (get) Token: 0x0601E715 RID: 124693 RVA: 0x00A7C289 File Offset: 0x00A7A489
		public override string Description
		{
			get
			{
				return "Farm upgrade action to remove the All My Work In Once Place feature. Removes SPFeatures, then removes the WorkManagementService.";
			}
		}

		// Token: 0x0601E716 RID: 124694 RVA: 0x00A7C290 File Offset: 0x00A7A490
		public override void Upgrade()
		{
			if (base.Farm == null)
			{
				throw new SPUpgradeException("Farm is null.");
			}
			base.Log.DebugTag(17102220U, "Starting RemoveAllMyWorkInOncePlace upgrade action. [FarmId={0}]", new object[] { base.Farm.Id });
			this.RemoveSPFeatures();
			this.RemoveWorkManagementService();
			base.Log.DebugTag(17102221U, "Finished RemoveAllMyWorkInOncePlace Upgrade. [FarmId={0}]", new object[] { base.Farm.Id });
		}

		// Token: 0x0601E717 RID: 124695 RVA: 0x00A7C324 File Offset: 0x00A7A524
		private void RemoveSPFeatures()
		{
			try
			{
				base.Log.DebugTag(17102222U, "Start removing AWIOP farm-level features.");
				Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
				dictionary.Add(Guid.Parse("04A98AC6-82D5-4E01-80EA-C0B7D9699D94"), "MyTasksDashboardCustomRedirectFeatureId");
				dictionary.Add(Guid.Parse("4CC8AAB8-5AF0-45D7-A170-169EA583866E"), "MyTasksDashboardFeatureStaplingId");
				dictionary.Add(Guid.Parse("5F68444A-0131-4BB0-B013-454D925681A2"), "ExchangeSyncFeatureId");
				int num = 0;
				int count = base.Farm.FeatureDefinitions.Count;
				foreach (Guid guid in dictionary.Keys)
				{
					base.Log.InfoTag(17102223U, "Attempting to get feature. [FeatureId={0}][Feature={1}]", new object[]
					{
						guid,
						dictionary[guid]
					});
					SPFeatureDefinition spfeatureDefinition = base.Farm.FeatureDefinitions[guid];
					if (spfeatureDefinition != null)
					{
						base.Log.InfoTag(17102224U, "Feature found, removing. [FeatureId={0}][Feature={1}]", new object[]
						{
							guid,
							dictionary[guid]
						});
						base.Farm.FeatureDefinitions.Remove(guid, true);
						num++;
					}
				}
				int count2 = base.Farm.FeatureDefinitions.Count;
				base.Log.DebugTag(17102225U, "Finished removing AWIOP farm-level features. [RemovedCount={0}][BeforeCount={1}][AfterCount={2}]", new object[] { num, count, count2 });
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(17102226U, "Failed removing AWIOP farm-level features. [Exception={0}]", new object[] { ex.ToString() });
			}
		}

		// Token: 0x0601E718 RID: 124696 RVA: 0x00A7C528 File Offset: 0x00A7A728
		private void RemoveWorkManagementService()
		{
			try
			{
				base.Log.DebugTag(17102227U, "Start removing AWIOP Work Management Service.");
				int num = 0;
				foreach (SPServiceProxy spserviceProxy in base.Farm.ServiceProxies)
				{
					if (spserviceProxy.GetType().FullName == "Microsoft.Office.Server.WorkManagement.WorkManagementServiceProxy")
					{
						base.Log.InfoTag(17102228U, "ServiceProxy found, removing. [FullName={0}][Id={1}]", new object[]
						{
							spserviceProxy.GetType().FullName,
							spserviceProxy.Id
						});
						num++;
						spserviceProxy.Unprovision();
						spserviceProxy.Delete();
					}
				}
				base.Log.InfoTag(17102229U, "RemoveWorkManagementService - done unprovisioning ServiceProxies. [serviceProxyMatchCount={0}]", new object[] { num });
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				foreach (SPService spservice in base.Farm.Services)
				{
					if (spservice.GetType().FullName == "Microsoft.Office.Server.WorkManagement.WorkManagementService")
					{
						base.Log.InfoTag(17102230U, "Service found, removing. [FullName={0}][Id={1}]", new object[]
						{
							spservice.GetType().FullName,
							spservice.Id
						});
						num2++;
						List<SPServiceInstanceJobDefinition> list = new List<SPServiceInstanceJobDefinition>();
						List<WaitHandle> list2 = new List<WaitHandle>();
						foreach (SPServiceInstance spserviceInstance in spservice.Instances)
						{
							base.Log.InfoTag(17102231U, "Service Instance found, kicking off unprovision timer job.  [FullName={0}][Id={1}]", new object[]
							{
								spserviceInstance.GetType().FullName,
								spserviceInstance.Id
							});
							num4++;
							SPServiceInstanceJobDefinition spserviceInstanceJobDefinition = new SPServiceInstanceJobDefinition(spserviceInstance, false);
							SPTimerJobAsyncResult sptimerJobAsyncResult = SPTimerJobUtility.RunOneTimeJob(spserviceInstanceJobDefinition, TimeSpan.FromMinutes(5.0), null, null);
							list2.Add(sptimerJobAsyncResult.AsyncWaitHandle);
							list.Add(spserviceInstanceJobDefinition);
						}
						foreach (WaitHandle waitHandle in list2)
						{
							waitHandle.WaitOne();
						}
						base.Log.InfoTag(17102232U, "Finished waiting for service instances to unprovision.  [WaitHandle.Count={0}]", new object[] { list2.Count });
						foreach (SPServiceInstanceJobDefinition spserviceInstanceJobDefinition2 in list)
						{
							try
							{
								spserviceInstanceJobDefinition2.Delete();
							}
							catch
							{
								base.Log.InfoTag(17102233U, "Delete of the SPServiceInstanceJobDefinition failed, but it is probably benign. [JobName={0}]", new object[] { spserviceInstanceJobDefinition2.Name });
							}
						}
						base.Log.InfoTag(17102234U, "Finished explicitly deleting SPServiceInstanceJobDefinition timer jobs.");
						foreach (SPServiceInstance spserviceInstance2 in spservice.Instances)
						{
							base.Log.InfoTag(17102235U, "Service Instance found, deleting.  [FullName={0}][Id={1}]", new object[]
							{
								spserviceInstance2.GetType().FullName,
								spserviceInstance2.Id
							});
							spserviceInstance2.Delete();
						}
						foreach (SPServiceApplication spserviceApplication in spservice.Applications)
						{
							base.Log.InfoTag(17102236U, "Service Application found, removing. [FullName={0}][Id={1}]", new object[]
							{
								spserviceApplication.GetType().FullName,
								spserviceApplication.Id
							});
							num3++;
							spserviceApplication.Unprovision();
							spserviceApplication.Delete();
						}
						spservice.Unprovision();
						spservice.Delete();
					}
				}
				base.Log.InfoTag(17102237U, "RemoveWorkManagementService - done unprovisioning Services, Service Applications and Service Instances. [webServiceMatchCount={0}][serviceAppMatchCount={1}][serviceInstanceMatchCount={2}]", new object[] { num2, num3, num4 });
				base.Log.DebugTag(17102238U, "Finished removing AWIOP Work Management Service.");
			}
			catch (Exception ex)
			{
				base.Log.ErrorTag(17102239U, "Failed removing AWIOP farm-level features. [Exception={0}]", new object[] { ex.ToString() });
			}
		}
	}
}
