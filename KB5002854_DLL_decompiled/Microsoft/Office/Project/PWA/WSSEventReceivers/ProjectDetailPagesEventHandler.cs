using System;
using System.Collections.Generic;
using System.Data;
using System.Security.Permissions;
using System.Text;
using Microsoft.Office.Project.PWA.ProjectDetailPagesCore;
using Microsoft.Office.Project.PWA.WebParts;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WSSEventReceivers;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProjectDetailPagesEventHandler : SPItemEventReceiver
{
	internal class ItemDeletingHandler
	{
		private const string ListItemPrefix = "   ";

		private SPItemEventProperties properties;

		private WorkflowDependencyOnPDP usage;

		protected SPItemEventProperties WSSProperties => properties;

		private WorkflowDependencyOnPDP WorkflowUsage => usage;

		public static ItemDeletingHandler GetInstance(SPItemEventProperties properties, WorkflowDependencyOnPDP usage)
		{
			if (properties == null)
			{
				throw new ArgumentException("properties");
			}
			if (usage == null)
			{
				throw new ArgumentException("usage");
			}
			return new ItemDeletingHandler(properties, usage);
		}

		protected ItemDeletingHandler(SPItemEventProperties properties, WorkflowDependencyOnPDP usage)
		{
			this.properties = properties;
			this.usage = usage;
		}

		public bool ProcessItemDeletingEvent()
		{
			if (WorkflowUsage.ExceptionRequestingDependencies)
			{
				PreventPDPDeletion("PDP_ERROR_FAILED_TO_GET_DEPENDENCY_INFO", WorkflowUsage.ExceptionMessage);
				return false;
			}
			PreventPDPDeletionIfDependencyExists(WorkflowUsage.NewProjectDependency, "PDP_ERROR_USED_FOR_NEW_PROJECT");
			PreventPDPDeletionIfDependencyExists(WorkflowUsage.WorkflowStageStatusDependency, "PDP_ERROR_USED_FOR_WORKFLOW_STAGE");
			PreventPDPDeletionIfDependencyExists(WorkflowUsage.OnlyVisiblePDPInStageDependency, "PDP_ERROR_ONLY_VISIBLE_PDP");
			PreventPDPDeletionIfDependencyExists(WorkflowUsage.OnlyVisiblePDPInEPTDependency, "PDP_ERROR_ONLY_VISIBLE_EPT_PDP");
			if (!EventHasBeenCanceled() && WorkflowUsage.WorkflowDisplaysPDPDependency.Exists)
			{
				ConfirmPDPDeletion();
			}
			return !EventHasBeenCanceled();
		}

		public void PreventPDPDeletionIfDependencyExists(PDPDependencyInformation dependency, string resourceID)
		{
			if (!EventHasBeenCanceled() && dependency.Exists)
			{
				PreventPDPDeletion(resourceID, ConvertArrayToListItems(dependency.DependentItems));
			}
		}

		protected virtual string GetLocalizedString(string resourceID)
		{
			return PJUtility.GetLocalizedString(resourceID);
		}

		protected virtual void PreventPDPDeletion(string resourceID, string listItems)
		{
			string text = GetLocalizedString(resourceID);
			if (string.IsNullOrEmpty(text))
			{
				text = resourceID + listItems;
			}
			((SPEventPropertiesBase)WSSProperties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)WSSProperties).ErrorMessage = text;
		}

		protected virtual bool EventHasBeenCanceled()
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)((SPEventPropertiesBase)WSSProperties).Status != 0;
		}

		protected virtual void ConfirmPDPDeletion()
		{
			if (!ConfirmPDPDeletionPart.IsPDPTaggedForDeletion(WSSProperties.ListItem))
			{
				((SPEventPropertiesBase)WSSProperties).Status = (SPEventReceiverStatus)3;
				((SPEventPropertiesBase)WSSProperties).RedirectUrl = string.Concat(properties.WebUrl, "/ConfirmPDPDeletion.aspx?ConfirmPdpDelete=true&PDPUid=", properties.ListItem.UniqueId, "&PDPName=", PDPSharePointItem.GetDisplayName(properties.ListItem));
			}
		}

		protected static string ConvertArrayToListItems(List<string> itemList)
		{
			if (itemList == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string item in itemList)
			{
				stringBuilder.Append(Environment.NewLine);
				stringBuilder.Append("   ");
				stringBuilder.Append(item);
			}
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}
	}

	private static PJContext EnablePSIWebMethods(SPItemEventProperties properties)
	{
		PJContext result = null;
		try
		{
			PJContext.Reset();
			SPWeb val = properties.OpenWeb();
			try
			{
				result = PJContext.GetContextWithSecurityBypass(val, properties.WebUrl, isProjectDetailPagesCall: false);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (ProjectServerDownException)
		{
		}
		return result;
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			Guid uniqueId = properties.ListItem.UniqueId;
			using PJContext pJContext = EnablePSIWebMethods(properties);
			WorkflowDependencyOnPDP workflowUsage = GetWorkflowUsage(uniqueId, pJContext);
			if (ItemDeletingHandler.GetInstance(properties, workflowUsage).ProcessItemDeletingEvent())
			{
				pJContext.PSI.PWAWebService.WorkflowCleanUpDeletedPDPUsage(uniqueId);
			}
		}
		catch (Exception)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			((SPEventPropertiesBase)properties).ErrorMessage = PJUtility.GetLocalizedString("PDP_ERROR_FAILED_TO_GET_DEPENDENCY_INFO");
		}
	}

	private static WorkflowDependencyOnPDP GetWorkflowUsage(Guid pdpUid, PJContext context)
	{
		try
		{
			DataSet dependencyDataSet = context.PSI.PWAWebService.WorkflowReadDependenciesOnPDP(pdpUid);
			return WorkflowDependencyOnPDP.GetInstance(pdpUid, dependencyDataSet);
		}
		catch (Exception ex)
		{
			PJUtility.SendTraceTag(963262822u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "{0}", ex);
			return WorkflowDependencyOnPDP.GetInstance(pdpUid, ex);
		}
	}

	public override void ItemAdded(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		bool eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
		((SPEventReceiverBase)this).EventFiringEnabled = false;
		try
		{
			PDPListItem.GetInstance(properties.ListItem);
			UpdatePDPUrl(properties);
		}
		finally
		{
			((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
		}
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		bool eventFiringEnabled = ((SPEventReceiverBase)this).EventFiringEnabled;
		((SPEventReceiverBase)this).EventFiringEnabled = false;
		try
		{
			UpdatePDPUrl(properties);
		}
		finally
		{
			((SPEventReceiverBase)this).EventFiringEnabled = eventFiringEnabled;
		}
	}

	private static void UpdatePDPUrl(SPItemEventProperties properties)
	{
		using PJContext pJContext = EnablePSIWebMethods(properties);
		pJContext.PSI.PWAWebService.UpdatePDPInfo(properties.ListItem.UniqueId, properties.AfterUrl, PDPSharePointItem.GetDisplayName(properties.ListItem));
	}
}
