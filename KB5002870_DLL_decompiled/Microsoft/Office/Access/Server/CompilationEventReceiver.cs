using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Access.Server.Macro.Execution;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Access.Server;

[CLSCompliant(false)]
public class CompilationEventReceiver : SPItemEventReceiver
{
	private HttpContext m_currentContext;

	public CompilationEventReceiver()
	{
		m_currentContext = HttpContext.Current;
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemAdding(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			CancelEvent(properties, "Insert");
		}
		catch (Exception ex)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275721u, ULSCat.msoulscat_ACCSRV14_Publish, ex, "CompilationEventReceiver.ItemAdding failed due to exception");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemUpdating(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			CancelEvent(properties, "Update");
		}
		catch (Exception ex)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275723u, ULSCat.msoulscat_ACCSRV14_Publish, ex, "CompilationEventReceiver.ItemUpdating failed due to exception");
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public override void ItemDeleting(SPItemEventProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		try
		{
			CancelEvent(properties, "Delete");
		}
		catch (Exception ex)
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			ULS.SendExceptionTag(5275725u, ULSCat.msoulscat_ACCSRV14_Publish, ex, "CompilationEventReceiver.ItemDeleting failed due to exception");
		}
	}

	private void CancelEvent(SPItemEventProperties properties, string operation)
	{
		using (new AutoThreadCulture(properties.Web))
		{
			((SPEventPropertiesBase)properties).Status = (SPEventReceiverStatus)2;
			MacroStartSettings macroStartSettings = MacroStartSettings.TryGetMacroSettingsFromContext(m_currentContext);
			if (macroStartSettings != null && macroStartSettings.MacroLimit != -1)
			{
				string text = "<could not determine>";
				WorkflowInitiationData workflowInitiationData = MacroStartSettings.GetWorkflowInitiationData(m_currentContext, properties.ListTitle, AccessServicesListEventReceiver.GetEventListItemId(properties));
				if (workflowInitiationData != null)
				{
					text = workflowInitiationData.MacroInstanceId;
				}
				ULS.SendTraceTag(1731557683u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Canceling a data operation performed by a data macro: Operation '{0}', MacroInstanceId '{1}'.", operation, text);
			}
			switch (ObjectCompilationEngine.ParseCompilationProperty(properties.Web))
			{
			case AccessServerObjectStatus.Compiling:
				((SPEventPropertiesBase)properties).ErrorMessage = StringManager.GetString(StringManager.StringId.CompilationInProgress);
				break;
			case AccessServerObjectStatus.CompileFailed:
				((SPEventPropertiesBase)properties).ErrorMessage = StringManager.GetString(StringManager.StringId.CompilationFailed);
				break;
			case AccessServerObjectStatus.Compiled:
				break;
			}
		}
	}
}
