using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A95 RID: 2709
	[Guid("64ADCD14-3FDC-49a2-A99F-6670510A5E45")]
	[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
	internal class SPWorkflowJobDefinition : SPWorkItemJobDefinition
	{
		// Token: 0x06007363 RID: 29539 RVA: 0x00352D3F File Offset: 0x00350F3F
		public SPWorkflowJobDefinition()
		{
		}

		// Token: 0x06007364 RID: 29540 RVA: 0x00352D47 File Offset: 0x00350F47
		public SPWorkflowJobDefinition(string name, SPWorkflowTimerService service)
			: base(name, service)
		{
			base.IsDisabled = service.Farm.InitializationSettings.GetValueOrDefault<bool>(SPFarmInitializationSettings.Network_LegacyWorkflowNotEnabled, false);
		}

		// Token: 0x17002162 RID: 8546
		// (get) Token: 0x06007365 RID: 29541 RVA: 0x00352D6D File Offset: 0x00350F6D
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("TimerJobTitleWorkflow", new object[0]);
			}
		}

		// Token: 0x17002163 RID: 8547
		// (get) Token: 0x06007366 RID: 29542 RVA: 0x00352D7F File Offset: 0x00350F7F
		public override string Description
		{
			get
			{
				return SPResource.GetString("WorkflowJobDescription", new object[0]);
			}
		}

		// Token: 0x17002164 RID: 8548
		// (get) Token: 0x06007367 RID: 29543 RVA: 0x00352D91 File Offset: 0x00350F91
		private static SPWorkflowTimerServiceInstance WorkflowTimerServiceInstance
		{
			get
			{
				return SPServer.Local.ServiceInstances.GetValue<SPWorkflowTimerServiceInstance>(SPWorkflowTimerServiceInstance.DefaultName);
			}
		}

		// Token: 0x06007368 RID: 29544 RVA: 0x00352DA7 File Offset: 0x00350FA7
		public override Guid WorkItemType()
		{
			return SPWorkflowGUIDs.WorkItemHostType;
		}

		// Token: 0x17002165 RID: 8549
		// (get) Token: 0x06007369 RID: 29545 RVA: 0x00352DAE File Offset: 0x00350FAE
		public override bool AutoDeleteWorkItemWhenException
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002166 RID: 8550
		// (get) Token: 0x0600736A RID: 29546 RVA: 0x00352DB1 File Offset: 0x00350FB1
		public override int BatchFetchLimit
		{
			get
			{
				return SPWorkflowJobDefinition.WorkflowTimerServiceInstance.BatchSize;
			}
		}

		// Token: 0x17002167 RID: 8551
		// (get) Token: 0x0600736B RID: 29547 RVA: 0x00352DC0 File Offset: 0x00350FC0
		private int SingleWorkflowEpisodeTimeout
		{
			get
			{
				SPWorkflowTimerService value = SPFarm.Local.Services.GetValue<SPWorkflowTimerService>(SPWorkflowTimerService.DefaultName);
				if (value == null)
				{
					return 900000;
				}
				return value.SingleWorkflowEpisodeTimeout;
			}
		}

		// Token: 0x0600736C RID: 29548 RVA: 0x00352EE8 File Offset: 0x003510E8
		protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
		{
			SPSite site = null;
			SPWeb web = null;
			try
			{
				int count = workItems.Count;
				ULS.SendTraceTag(3540878U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Processing {0} work items on content database {1}", new object[]
				{
					count,
					workItems.ContentDatabase.Id
				});
				for (int i = 0; i < count; i++)
				{
					if (jobState.ShouldStop)
					{
						break;
					}
					bool flag = true;
					Guid batchId = workItems[i].BatchId;
					SPWorkItem currentItem = workItems[i];
					int num = i + 1;
					while (num < count && !(batchId != workItems[num].BatchId))
					{
						num++;
					}
					if (web != null && web.ID != currentItem.WebId)
					{
						if (web != null)
						{
							web.Dispose();
						}
						web = null;
					}
					if (site != null && site.ID != currentItem.SiteId)
					{
						if (site != null)
						{
							site.Dispose();
						}
						site = null;
					}
					if (web == null)
					{
						try
						{
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								if (site == null)
								{
									site = new SPSite(currentItem.SiteId);
									site.AllowUnsafeUpdates = true;
								}
								SPWeb spweb = site.OpenWeb(currentItem.WebId);
								if (spweb != null && spweb.Exists)
								{
									web = spweb;
									web.AllowUnsafeUpdates = true;
									return;
								}
								throw new FileNotFoundException();
							});
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(943220847U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", new object[] { ex });
							FileNotFoundException ex2 = ex as FileNotFoundException;
							if (ex2 != null)
							{
								ULS.SendTraceTag(3540879U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: The site {0} for the current work item batch has been deleted. Deleting the work items in the batch for instance {1}.", new object[] { currentItem.SiteId, batchId });
								try
								{
									for (int j = i; j < num; j++)
									{
										workItems.DeleteWorkItem(currentItem.SiteId, workItems[j].Id);
									}
									goto IL_0286;
								}
								catch (Exception ex3)
								{
									ULS.SendTraceTag(3540880U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPWorkflowJobDefinition.ProcessWorkItems: Failed to delete work items for instance {0} with exception {1}", new object[] { batchId, ex3 });
									goto IL_0286;
								}
							}
							ULS.SendTraceTag(3540881U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPWorkflowJobDefinition.ProcessWorkItems: Not delivering events for instance {0} due to exception {1}", new object[] { batchId, ex });
							IL_0286:
							flag = false;
						}
					}
					if (flag)
					{
						SPWorkItemCollection wfWorkItems = workItems.SubCollection(site, web, (uint)i, (uint)num);
						ULS.SendTraceTag(3540882U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Delivering {0} work items to workflow instance {1}", new object[] { wfWorkItems.Count, batchId });
						try
						{
							if (web != null)
							{
								SPWorkflow workflow = new SPWorkflow(web, batchId, true);
								try
								{
									if (!SPTimeoutThreadExecution.Run(this.SingleWorkflowEpisodeTimeout, delegate
									{
										workflow.PendingEvents = new SPWorkflowPendingEventCollection(workflow, wfWorkItems);
										site.WorkflowManager.RunWorkflowElev(workflow, null, SPWorkflowRunOptionsInternal.Synchronous);
									}))
									{
										ULS.SendTraceTag(5247325U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPWorkflowJobDefinition.ProcessWorkItems: Timeout delivering events to workflow instance {0}, reverting work items.", new object[] { batchId });
										wfWorkItems.RevertInProgressWorkItems(Guid.Empty, wfWorkItems.ParentId, this.WorkItemType(), batchId, false);
									}
									goto IL_0503;
								}
								catch (Exception ex4)
								{
									ULS.SendTraceTag(3540883U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPWorkflowJobDefinition.ProcessWorkItems: Exception delivering events to workflow instance {0}, exception: {1}", new object[] { batchId, ex4 });
									bool flag2 = !this.ValidateWorkflowData(workflow);
									if (flag2)
									{
										try
										{
											ULS.SendTraceTag(3540884U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Backlinks are missing for the work items for instance {0}. Delete the work items.", new object[] { batchId });
											wfWorkItems.DeleteInProgressWorkItems(currentItem.ParentId, currentItem.Type, batchId);
											goto IL_04B9;
										}
										catch (Exception ex5)
										{
											ULS.SendTraceTag(3540885U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPWorkflowJobDefinition.ProcessWorkItems: Failed to delete in progress work items for instance {0} with exception {1}", new object[] { batchId, ex5 });
											goto IL_04B9;
										}
										goto IL_048C;
										IL_04B9:
										goto IL_0503;
									}
									IL_048C:
									ULS.SendTraceTag(3540886U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Failed to deliver work items. Need to revert unprocessed work items for instance {0}", new object[] { batchId });
									throw;
								}
							}
							ULS.SendTraceTag(3540887U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: The web is null. End processing events for instance {0}", new object[] { batchId });
							SPWorkflow spworkflow = new SPWorkflow(batchId, wfWorkItems);
							spworkflow.PendingEvents.EndProcessing();
							IL_0503:
							ULS.SendTraceTag(5247326U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Successfully delivered {0} work items to workflow instance {1}", new object[] { wfWorkItems.Count, batchId });
						}
						catch (Exception ex6)
						{
							ULS.SendTraceTag(3540888U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Exception while delivering events for instance {0}, exception {1}", new object[] { batchId, ex6 });
							SPWorkflow spworkflow2 = new SPWorkflow(batchId, wfWorkItems);
							spworkflow2.PendingEvents.EndProcessing();
						}
					}
					i = num - 1;
				}
			}
			finally
			{
				try
				{
					if (web != null)
					{
						web.Dispose();
					}
				}
				catch
				{
				}
				try
				{
					if (site != null)
					{
						site.Dispose();
					}
				}
				catch
				{
				}
			}
			return false;
		}

		// Token: 0x0600736D RID: 29549 RVA: 0x00353598 File Offset: 0x00351798
		private bool ValidateWorkflowData(SPWorkflow workflow)
		{
			try
			{
				if (workflow == null || workflow.InstanceId == Guid.Empty)
				{
					return false;
				}
				if (workflow.ParentAssociation == null)
				{
					return false;
				}
				if (workflow.ParentAssociation.BaseTemplate == null)
				{
					return false;
				}
				if (workflow.ListId != Guid.Empty && workflow.ParentList == null)
				{
					return false;
				}
				if (workflow.ItemId != -1 && workflow.ParentItem == null)
				{
					return false;
				}
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2130575322)
				{
					return false;
				}
				throw;
			}
			catch (ArgumentException)
			{
				return false;
			}
			catch (NullReferenceException)
			{
				return false;
			}
			return true;
		}

		// Token: 0x17002168 RID: 8552
		// (get) Token: 0x0600736E RID: 29550 RVA: 0x0035365C File Offset: 0x0035185C
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x040042D6 RID: 17110
		internal const string DefaultName = "job-workflow";
	}
}
