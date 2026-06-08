using System;
using System.Data;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WSSEventReceivers;

[CLSCompliant(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PWAWorkflowFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ULS.SendTraceTag(894356u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWA WorkflowApprovalTask Feature Activated.");
		CreateWorkflowLists(properties);
		ULS.SendTraceTag(894357u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWA WorkflowApprovalTask Feature Activated Receiver Exit.");
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		ULS.SendTraceTag(894358u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWA WorkflowApprovalTask Feature Deactivating.");
	}

	private void CreateWorkflowLists(SPFeatureReceiverProperties properties)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPWeb val = (SPWeb)properties.Feature.Parent;
		if (val == null)
		{
			ULS.SendTraceTag(894359u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "PWAWorkflowFeatureReceiver-CreateWorkflowLists: Cannot obtain web object.");
			return;
		}
		try
		{
			string text = PSResourceManager.PSI.GetString("WORKFLOW_HISTORY_LIST_NAME");
			try
			{
				if (val.Lists[text] != null)
				{
					ULS.SendTraceTag(1108062u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWAWorkflowFeatureReceiver : Project Server Workflow History List already exists.");
				}
			}
			catch (ArgumentException)
			{
				try
				{
					Guid guid = val.Lists.Add(text, PSResourceManager.PSI.GetString("WORKFLOW_HISTORY_LIST_DESCRIPTION"), "Project Server Workflow History", (string)null, 140, (string)null);
					try
					{
						SPList val2 = val.Lists[guid];
						if (!val2.NoCrawl)
						{
							val2.NoCrawl = true;
							val2.Update();
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(8743042u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "PWAWorkflowFeatureReceiver: Failed to update the NoCrawl option of the workflow history list ({0}:{1}), exception was {2}.", text, guid, ex2);
					}
				}
				catch (DuplicateNameException)
				{
					ULS.SendTraceTag(1913943u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWAWorkflowFeatureReceiver : Project Server Workflow History List with Name {0} already exists.", text);
				}
				ULS.SendTraceTag(894360u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWAWorkflowFeatureReceiver : Project Server Workflow History List is created.");
			}
			string text2 = PSResourceManager.PSI.GetString("WORKFLOW_TASK_LIST_NAME");
			using (IPlatformContext platformContext = ContextFactory.CreatePlatformContextAsSystemAccount(val.Url))
			{
				try
				{
					if (val.Lists[text2] != null)
					{
						ULS.SendTraceTag(1108063u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWAWorkflowFeatureReceiver : Project Server Workflow Approval Tasks List already exist.");
					}
				}
				catch (ArgumentException)
				{
					WorkflowApprovalTask.CreateAndConfigureApprovalTaskList(platformContext, val, text2);
					ULS.SendTraceTag(894361u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "PWAWorkflowFeatureReceiver : Project Server Workflow Approval Tasks List is created.");
				}
				Workflow workflow = new Workflow(platformContext);
				WorkflowDataSet workflowData = platformContext.Dal.Operational.Workflow.ReadWorkflowStages();
				WorkflowConfigMetaData instance = WorkflowConfigMetaData.GetInstance(null);
				WorkflowConfiguration.AddOutOfTheBoxWorkflowPhases(workflowData, instance, workflow, platformContext);
			}
			val.Update();
		}
		catch (Exception ex5)
		{
			ULS.SendTraceTag(894362u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "PWAWorkflowFeatureReceiver: CreateWorkflowLists failed with {0}.", ex5);
			throw;
		}
	}
}
