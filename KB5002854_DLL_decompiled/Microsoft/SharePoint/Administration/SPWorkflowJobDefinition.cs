using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.SharePoint.Administration;

[Guid("64ADCD14-3FDC-49a2-A99F-6670510A5E45")]
[Obfuscation(Exclude = true, Feature = "renaming", StripAfterObfuscation = true)]
internal class SPWorkflowJobDefinition : SPWorkItemJobDefinition
{
	internal const string DefaultName = "job-workflow";

	public override string DisplayName => SPResource.GetString("TimerJobTitleWorkflow");

	public override string Description => SPResource.GetString("WorkflowJobDescription");

	private static SPWorkflowTimerServiceInstance WorkflowTimerServiceInstance => SPServer.Local.ServiceInstances.GetValue<SPWorkflowTimerServiceInstance>(SPWorkflowTimerServiceInstance.DefaultName);

	public override bool AutoDeleteWorkItemWhenException => false;

	public override int BatchFetchLimit => WorkflowTimerServiceInstance.BatchSize;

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

	public override bool EnableBackup => true;

	public SPWorkflowJobDefinition()
	{
	}

	public SPWorkflowJobDefinition(string name, SPWorkflowTimerService service)
		: base(name, service)
	{
		base.IsDisabled = service.Farm.InitializationSettings.GetValueOrDefault(SPFarmInitializationSettings.Network_LegacyWorkflowNotEnabled, defaultValue: false);
	}

	public override Guid WorkItemType()
	{
		return SPWorkflowGUIDs.WorkItemHostType;
	}

	protected override bool ProcessWorkItems(SPContentDatabase contentDatabase, SPWorkItemCollection workItems, SPJobState jobState)
	{
		SPSite site = null;
		SPWeb web = null;
		try
		{
			int count = workItems.Count;
			ULS.SendTraceTag(3540878u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Processing {0} work items on content database {1}", count, workItems.ContentDatabase.Id);
			int num;
			for (num = 0; num < count; num++)
			{
				if (jobState.ShouldStop)
				{
					break;
				}
				bool flag = true;
				Guid batchId = workItems[num].BatchId;
				SPWorkItem currentItem = workItems[num];
				int i;
				for (i = num + 1; i < count && !(batchId != workItems[i].BatchId); i++)
				{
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
							SPWeb sPWeb = site.OpenWeb(currentItem.WebId);
							if (sPWeb != null && sPWeb.Exists)
							{
								web = sPWeb;
								web.AllowUnsafeUpdates = true;
								return;
							}
							throw new FileNotFoundException();
						});
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(943220847u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "{0}", ex);
						if (ex is FileNotFoundException)
						{
							ULS.SendTraceTag(3540879u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: The site {0} for the current work item batch has been deleted. Deleting the work items in the batch for instance {1}.", currentItem.SiteId, batchId);
							try
							{
								for (int num2 = num; num2 < i; num2++)
								{
									workItems.DeleteWorkItem(currentItem.SiteId, workItems[num2].Id);
								}
							}
							catch (Exception ex3)
							{
								ULS.SendTraceTag(3540880u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPWorkflowJobDefinition.ProcessWorkItems: Failed to delete work items for instance {0} with exception {1}", batchId, ex3);
							}
						}
						else
						{
							ULS.SendTraceTag(3540881u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPWorkflowJobDefinition.ProcessWorkItems: Not delivering events for instance {0} due to exception {1}", batchId, ex);
						}
						flag = false;
					}
				}
				if (flag)
				{
					SPWorkItemCollection wfWorkItems = workItems.SubCollection(site, web, (uint)num, (uint)i);
					ULS.SendTraceTag(3540882u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Delivering {0} work items to workflow instance {1}", wfWorkItems.Count, batchId);
					try
					{
						if (web != null)
						{
							SPWorkflow workflow = new SPWorkflow(web, batchId, fetchInstanceData: true);
							try
							{
								if (!SPTimeoutThreadExecution.Run(SingleWorkflowEpisodeTimeout, delegate
								{
									workflow.PendingEvents = new SPWorkflowPendingEventCollection(workflow, wfWorkItems);
									site.WorkflowManager.RunWorkflowElev(workflow, null, SPWorkflowRunOptionsInternal.Synchronous);
								}))
								{
									ULS.SendTraceTag(5247325u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPWorkflowJobDefinition.ProcessWorkItems: Timeout delivering events to workflow instance {0}, reverting work items.", batchId);
									wfWorkItems.RevertInProgressWorkItems(Guid.Empty, wfWorkItems.ParentId, WorkItemType(), batchId, bRevertAll: false);
								}
							}
							catch (Exception ex4)
							{
								ULS.SendTraceTag(3540883u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPWorkflowJobDefinition.ProcessWorkItems: Exception delivering events to workflow instance {0}, exception: {1}", batchId, ex4);
								if (ValidateWorkflowData(workflow))
								{
									ULS.SendTraceTag(3540886u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Failed to deliver work items. Need to revert unprocessed work items for instance {0}", batchId);
									throw;
								}
								try
								{
									ULS.SendTraceTag(3540884u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Backlinks are missing for the work items for instance {0}. Delete the work items.", batchId);
									wfWorkItems.DeleteInProgressWorkItems(currentItem.ParentId, currentItem.Type, batchId);
								}
								catch (Exception ex5)
								{
									ULS.SendTraceTag(3540885u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "SPWorkflowJobDefinition.ProcessWorkItems: Failed to delete in progress work items for instance {0} with exception {1}", batchId, ex5);
								}
							}
						}
						else
						{
							ULS.SendTraceTag(3540887u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: The web is null. End processing events for instance {0}", batchId);
							SPWorkflow sPWorkflow = new SPWorkflow(batchId, wfWorkItems);
							sPWorkflow.PendingEvents.EndProcessing();
						}
						ULS.SendTraceTag(5247326u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Successfully delivered {0} work items to workflow instance {1}", wfWorkItems.Count, batchId);
					}
					catch (Exception ex6)
					{
						ULS.SendTraceTag(3540888u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "SPWorkflowJobDefinition.ProcessWorkItems: Exception while delivering events for instance {0}, exception {1}", batchId, ex6);
						SPWorkflow sPWorkflow2 = new SPWorkflow(batchId, wfWorkItems);
						sPWorkflow2.PendingEvents.EndProcessing();
					}
				}
				num = i - 1;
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
}
