using System;
using System.Data;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WorkflowApprovalTask
{
	internal static SPList CreateAndConfigureApprovalTaskList(IPlatformContext context, SPWeb web, string taskListTitle)
	{
		try
		{
			ULS.ShipAssertTag(2171169u, ULSCat.msoulscat_PS_PWAWorkflow, web != null);
			int num = 107;
			if (web.Features[WSS.HierarchyTasksListFeatureUid] != null)
			{
				num = 171;
			}
			else
			{
				context.Error.SendTraceTag(2171170u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "CreateAndConfigureApprovalTaskList: HierarchyTasksList is not activated on web {0}", web.ID);
			}
			web.Lists.Add(taskListTitle, PSResourceManager.PSI.GetString("WORKFLOW_TASK_LIST_DESCRIPTION"), "Project Server Workflow Tasks", (string)null, num, (string)null);
		}
		catch (DuplicateNameException)
		{
			context.Error.SendTraceTag(1913942u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Verbose, "CreateAndConfigureApprovalTaskList: Project Server Workflow Approval Tasks List with Name {0} already exists.", taskListTitle);
		}
		SPList val = web.Lists[taskListTitle];
		SetDefaultViewForWorkflowApprovalTask(context, val);
		AddCustomColumnsForWorkflowApprovalTask(context, val);
		ModifyDefaultView(context, val);
		return val;
	}

	private static void SetDefaultViewForWorkflowApprovalTask(IPlatformContext context, SPList taskList)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		context.Error.SendTraceTag(1701393263u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Starting to set a My Tasks-based view as the default view for the Project Server Workflow Approval Tasks List");
		if (taskList != null)
		{
			foreach (SPView item in (SPBaseCollection)taskList.Views)
			{
				SPView val = item;
				if (string.Compare(val.BaseViewID, "2", StringComparison.Ordinal) == 0)
				{
					val.DefaultView = true;
					val.Update();
					taskList.Update();
					context.Error.SendTraceTag(1701393264u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Successfully set a My Tasks-basd view as a defalt view in the Project Server Workflow Approval Tasks List");
					return;
				}
			}
		}
		context.Error.SendTraceTag(1701393265u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.High, "Could not find a proper view to make a default in the Project Server Workflow Approval Tasks List");
	}

	private static void AddCustomColumnsForWorkflowApprovalTask(IPlatformContext context, SPList taskList)
	{
		context.Error.SendTraceTag(1701393266u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Adding ProjectName, ProjectOwnerName and ProjectUid as columns to the default view");
		SPFieldCollection fields = taskList.Fields;
		if (!fields.ContainsField("ProjectName"))
		{
			fields.Add("ProjectName", (SPFieldType)2, false);
			SPField field = fields.GetField("ProjectName");
			field.Title = PSResourceManager.PSI.GetString("WORKFLOW_TASK_LIST_PROJECT_NAME_COLUMN");
			field.Update();
		}
		if (!fields.ContainsField("ProjectUid"))
		{
			fields.Add("ProjectUid", (SPFieldType)14, false);
		}
		if (!fields.ContainsField("ProjectOwnerName"))
		{
			fields.Add("ProjectOwnerName", (SPFieldType)20, false);
			SPField field2 = fields.GetField("ProjectOwnerName");
			field2.Title = PSResourceManager.PSI.GetString("WORKFLOW_TASK_LIST_PROJECT_OWNER_COLUMN");
			field2.Update();
		}
		context.Error.SendTraceTag(1701393267u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Done adding ProjectName, ProjectOwnerName and ProjectUid as columns to the default view");
	}

	private static void ModifyDefaultView(IPlatformContext context, SPList list)
	{
		context.Error.SendTraceTag(1701393268u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Modifying the default view of the approval task");
		SPView defaultView = list.DefaultView;
		SPViewFieldCollection viewFields = defaultView.ViewFields;
		bool flag = false;
		viewFields.DeleteAll();
		if (list.Fields.ContainsField("LinkTitle"))
		{
			viewFields.Add("LinkTitle");
			flag = true;
		}
		if (list.Fields.ContainsField("ProjectName"))
		{
			viewFields.Add("ProjectName");
			flag = true;
		}
		if (list.Fields.ContainsField("ProjectOwnerName"))
		{
			viewFields.Add("ProjectOwnerName");
			flag = true;
		}
		if (list.Fields.ContainsField("Status"))
		{
			viewFields.Add("Status");
			flag = true;
		}
		if (list.Fields.ContainsField("WorkflowOutcome"))
		{
			viewFields.Add("WorkflowOutcome");
			flag = true;
		}
		if (flag)
		{
			defaultView.Update();
		}
		context.Error.SendTraceTag(1701393269u, ULSCat.msoulscat_PS_PWAWorkflow, ULSTraceLevel.Medium, "Done modifying the default view of the approval task");
	}
}
