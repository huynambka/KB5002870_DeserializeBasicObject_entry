using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.PWA;

public class ManagedModeEventHandler : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = VisibilityModeHelper.GetWeb(properties);
		if (web.Features[WSS.PWSVisibilityFeatureUid] != null)
		{
			throw new SPException("Cannot enable Managed mode while Visibility mode is enabled");
		}
		((SPFeatureReceiver)this).FeatureActivated(properties);
		PSQuickLaunchHelper.AddQuickLaunchLink(properties);
		AddOverrideEditLinkInformation(web);
		SetTaskListReadOnly(web, isReadOnly: true);
		VisibilityModeHelper.UpdateProjectMode(web, isVisibility: false);
	}

	private static void AddOverrideEditLinkInformation(SPWeb web)
	{
		SPList taskList = AdminProjectSiteAllocator.GetTaskList(web);
		if (taskList != null && taskList.RootFolder != null && taskList.RootFolder.Exists)
		{
			taskList.RootFolder.Properties["OVERRIDE_EDITLINK"] = PSQuickLaunchHelper.GetQuickLinkUrl(web);
			taskList.RootFolder.Update();
		}
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		//IL_00a7: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SPWeb web = VisibilityModeHelper.GetWeb(properties);
		if (!VisibilityModeHelper.ValidateSwitchingAllowed(web, newModeIsManaged: false, out var message))
		{
			throw new SPException(message);
		}
		((SPFeatureReceiver)this).FeatureDeactivating(properties);
		PSQuickLaunchHelper.RemoveQuickLaunchLink(properties);
		SetTaskListReadOnly(web, isReadOnly: false);
		try
		{
			SPList taskList = AdminProjectSiteAllocator.GetTaskList(web);
			if (taskList != null && taskList.RootFolder != null && taskList.RootFolder.Exists)
			{
				taskList.RootFolder.Properties.Remove("OVERRIDE_EDITLINK");
				taskList.RootFolder.Update();
			}
			VisibilityModeHelper.RemoveProjectServerWebPropertiesIfServiceIsGone(web);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(3470872u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "ManagedMode-FeatureDeActivating: The Tasks list is no longer available to be updated on the Web [Url={0}].", web.Url);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			if (ex3.ErrorCode == -2130575312)
			{
				ULS.SendTraceTag(3470873u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "ManagedMode-FeatureDeActivating: The Tasks list is no longer available to be updated on the Web [Url={0}].", web.Url);
				return;
			}
			ULS.SendTraceTag(3470874u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "ManagedMode-FeatureDeActivating: Unexpected error is being bubbled up to caller on the Web [Url={0}], {1}", web.Url, ex3);
			throw;
		}
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		((SPFeatureReceiver)this).FeatureUpgrading(properties, upgradeActionName, parameters);
		if (string.Equals(upgradeActionName, "Update Project Details Link"))
		{
			PSQuickLaunchHelper.UpdateLinks(properties);
		}
		else
		{
			if (!string.Equals(upgradeActionName, "Add Edit Link Information"))
			{
				return;
			}
			SPWeb web = VisibilityModeHelper.GetWeb(properties);
			try
			{
				ULS.SendTraceTag(2487438u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Temporary set read-only = false for web '{0}'.", PIIUtility.FormatForPIIScrub(web.ServerRelativeUrl));
				SetTaskListReadOnly(web, isReadOnly: false);
				AddOverrideEditLinkInformation(web);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2487439u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.High, "An error occured during the upgrade of web '{0}'. {1}", PIIUtility.FormatForPIIScrub(web.ServerRelativeUrl), ex);
				throw;
			}
			finally
			{
				ULS.SendTraceTag(2487440u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "Restoring read-only = mode for web '{0}'.", PIIUtility.FormatForPIIScrub(web.ServerRelativeUrl));
				SetTaskListReadOnly(web, isReadOnly: true);
			}
		}
	}

	private void SetTaskListReadOnly(SPWeb web, bool isReadOnly)
	{
		SPList taskList = AdminProjectSiteAllocator.GetTaskList(web, ensureListIsOverwritable: true);
		if (taskList == null)
		{
			ULS.SendTraceTag(1590683u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Verbose, "There was no task list to set read-only in the web at {0}.", PIIUtility.FormatForPIIScrub(web.ServerRelativeUrl));
			return;
		}
		HashSet<SPEventReceiverType> eventTypes = new HashSet<SPEventReceiverType>
		{
			(SPEventReceiverType)1,
			(SPEventReceiverType)4,
			(SPEventReceiverType)3,
			(SPEventReceiverType)6,
			(SPEventReceiverType)2,
			(SPEventReceiverType)11
		};
		string eventAssemblyName = Assembly.GetExecutingAssembly().FullName;
		string eventClassName = typeof(ManagedModeListItemEventHandler).FullName;
		if (isReadOnly)
		{
			eventTypes.Apply(delegate(SPEventReceiverType eventType)
			{
				//IL_0010: Unknown result type (might be due to invalid IL or missing references)
				taskList.EventReceivers.Add(eventType, eventAssemblyName, eventClassName);
			});
		}
		else
		{
			(from eventReceiver in ((IEnumerable)taskList.EventReceivers).OfType<SPEventReceiverDefinition>()
				where string.Equals(eventReceiver.Assembly, eventAssemblyName, StringComparison.OrdinalIgnoreCase) && string.Equals(eventReceiver.Class, eventClassName, StringComparison.OrdinalIgnoreCase) && eventTypes.Contains(eventReceiver.Type)
				select eventReceiver).ToList().Apply(delegate(SPEventReceiverDefinition eventReceiver)
			{
				eventReceiver.Delete();
			});
		}
		taskList.DisableGridEditing = isReadOnly;
		taskList.ReadOnlyUI = isReadOnly;
		taskList.Update();
	}
}
