using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024C6 RID: 9414
	internal class SPWinOeEngine : SPWorkflowEngineBase
	{
		// Token: 0x06017035 RID: 94261 RVA: 0x008C7970 File Offset: 0x008C5B70
		public SPWinOeEngine()
			: base("SPWinOeEngine")
		{
		}

		// Token: 0x17006E33 RID: 28211
		// (get) Token: 0x06017036 RID: 94262 RVA: 0x008C797D File Offset: 0x008C5B7D
		public override bool IsReentrant
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17006E34 RID: 28212
		// (get) Token: 0x06017037 RID: 94263 RVA: 0x008C7980 File Offset: 0x008C5B80
		public override bool IsGlobal
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06017038 RID: 94264 RVA: 0x008C7984 File Offset: 0x008C5B84
		internal override SPWorkflow CreateWorkflow(object context, SPWorkflowAssociation association, SPWorkflowEvent startEvent, bool bCreateOnly)
		{
			SPList parentList = association.ParentList;
			SPWeb parentWeb = association.ParentWeb;
			SPWorkflow spworkflow2;
			try
			{
				Guid empty = Guid.Empty;
				if (parentList != null)
				{
					int num = -1;
					int num2 = 0;
					int num3 = 0;
					if (context != null && context is SPListItem)
					{
						num = ((SPListItem)context).ID;
						num2 = (int)((SPListItem)context).Level;
						num3 = Convert.ToInt32(((SPListItem)context).GetValue("owshiddenversion"), CultureInfo.InvariantCulture);
						if (startEvent.IsAutostart && num3 < 3)
						{
							num3 = 0;
						}
					}
					SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
					parentWeb.Request.AddWorkflowToListItem(parentWeb.Url, parentList.InternalName, Convert.ToInt32(num, CultureInfo.InvariantCulture), num2, num3, association.Id, ref empty, association.TaskListId, association.InternalNameStatusField, startEvent.RunAsUserId, null, startEvent.Id);
					if (context != null && context is SPListItem)
					{
						((SPListItem)context).DirtyWorkflowsCache();
					}
				}
				else
				{
					parentWeb.Request.AddWorkflowToSite(parentWeb.Url, association.Id, ref empty, association.TaskListId, startEvent.RunAsUserId, null, startEvent.Id);
				}
				SPWorkflow spworkflow = new SPWorkflow(association.ParentWeb, empty, !bCreateOnly);
				spworkflow.InitForNewWorkflow(association);
				spworkflow.Context = context;
				spworkflow2 = spworkflow;
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == 183)
				{
					throw new SPException(SPResource.GetString("WorkflowCantStartAlreadyExists", new object[0]), ex.ErrorCode);
				}
				if (ex.ErrorCode == -2147016369)
				{
					throw new SPException(SPResource.GetString("WorkflowCannotStartDuplicateCorrelationId", new object[0]), ex.ErrorCode);
				}
				throw ex;
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
				if (!bCreateOnly && parentList != null)
				{
					parentList.ShowWorkflowStatusFieldElev(association);
				}
			}
			return spworkflow2;
		}

		// Token: 0x06017039 RID: 94265 RVA: 0x008C7B88 File Offset: 0x008C5D88
		internal override bool RunWorkflow(SPWorkflowHostService host, SPWorkflow workflow, Collection<SPWorkflowEvent> events, TimeSpan timeOut)
		{
			if (workflow == null)
			{
				throw new ArgumentNullException();
			}
			SPWinOeHostServices spwinOeHostServices = (SPWinOeHostServices)host;
			SPWorkflowTemplate baseTemplate = workflow.ParentAssociation.BaseTemplate;
			using (SPWorkflowInstance spworkflowInstance = host.CreateInstance(workflow))
			{
				int num = 0;
				SPWinOeWorkflow spwinOeWorkflow = spworkflowInstance as SPWinOeWorkflow;
				while (events.Count > 0 && num++ < 5)
				{
					bool flag = false;
					if (!spwinOeWorkflow.BeginProcessing())
					{
						return false;
					}
					ULS.SendTraceTag(1878152U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Processing {0} events for workflow instance: {1}, processing id: {2}", new object[] { events.Count, workflow.InstanceId, workflow.ProcessingId });
					foreach (SPWorkflowEvent spworkflowEvent in events)
					{
						if (!spwinOeWorkflow.IsLocked)
						{
							ULS.SendTraceTag(1878153U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Stopped processing events for workflow instance: {0} because the instance is unlocked.", new object[] { workflow.InstanceId });
							break;
						}
						ULS.SendTraceTag(1878154U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Processing event {0} with id {1} for workflow instance: {2}, processing id: {3}", new object[] { spworkflowEvent.EventName, spworkflowEvent.Id, workflow.InstanceId, workflow.ProcessingId });
						try
						{
							if (spworkflowEvent.Id == Guid.Empty || spworkflowEvent.IsActivation || spworkflowEvent.EventType == SPWorkflowGUIDs.WorkflowTimerType || workflow.EventReceivers.EventReceiverDefinitionExist(spworkflowEvent.Id))
							{
								ULS.SendTraceTag(3540890U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Sending event {0} of type {1} to instance {2}", new object[] { spworkflowEvent.Id, spworkflowEvent.EventType, workflow.InstanceId });
								spwinOeHostServices.Send(workflow, spwinOeWorkflow, spworkflowEvent);
								ULS.SendTraceTag(3540891U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Event {0} successfully sent to instance {1}", new object[] { spworkflowEvent.Id, workflow.InstanceId });
								flag = true;
							}
							else if (spworkflowEvent.WorkItem != null)
							{
								ULS.SendTraceTag(3540892U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Event {0} for work item {1} was not delivered to instance {2}. IsActivation: {3}, event type: {4}, event receiver def exists: {5}", new object[]
								{
									spworkflowEvent.Id,
									spworkflowEvent.WorkItem.Id,
									workflow.InstanceId,
									spworkflowEvent.IsActivation,
									spworkflowEvent.EventType,
									workflow.EventReceivers.EventReceiverDefinitionExist(spworkflowEvent.Id).ToString()
								});
								spworkflowEvent.WorkItem.Delete();
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(959657580U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Engine RunWorkflow: {0}", new object[] { ex.ToString() });
							workflow.LastRuntimeError = ex;
							if (spworkflowEvent.WorkItem != null)
							{
								ULS.SendTraceTag(3540893U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Deleting work item {0} of type {1} for event {2}, event type {3} that could not be delivered to instance {4}", new object[]
								{
									spworkflowEvent.WorkItem.Id,
									spworkflowEvent.WorkItem.Type,
									spworkflowEvent.Id,
									spworkflowEvent.EventType,
									spworkflowInstance.InstanceId
								});
								spworkflowEvent.WorkItem.Delete();
							}
							host.DehydrateInstance(spworkflowInstance);
						}
					}
					events.Clear();
					spwinOeWorkflow.DoneProcessingEvents();
					if (flag)
					{
						try
						{
							ULS.SendTraceTag(959657581U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "RunWorkflow: Events successfully delivered to Instance: {0}, Association: {1}, BaseTemplate: {2}, processing id: {3}", new object[]
							{
								workflow.InstanceId.ToString(),
								workflow.AssociationId.ToString(),
								baseTemplate.Id.ToString(),
								workflow.ProcessingId
							});
						}
						catch
						{
						}
						bool flag2 = host.WaitUntilInstanceIdle(spworkflowInstance, timeOut);
						if (flag2 && num + 1 < 5)
						{
							spwinOeHostServices.ProcessMoreEvents(spwinOeWorkflow, events);
						}
					}
					spwinOeWorkflow.EndProcessing();
				}
			}
			return true;
		}
	}
}
