using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Xml.Serialization;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal static class DataMacrosHelper
{
	private static UpdateDataDelegate s_updateDataDelegate;

	private static OpenResultSetDelegate s_openResultSetDelegate;

	private static DeleteDataDelegate s_deleteDataDelegate;

	private static RunDataMacroDelegate s_runDataMacroDelegate;

	private static UpdateMacroStateDelegate s_updateMacroStateDelegate;

	private static ResyncRowDelegate s_resyncRowDelegate;

	private static GetMacroStateDelegate s_getMacroStateDelegate;

	public static UpdateDataDelegate UpdateDataDelegate
	{
		get
		{
			return s_updateDataDelegate;
		}
		set
		{
			s_updateDataDelegate = value;
		}
	}

	public static OpenResultSetDelegate OpenResultSetDelegate
	{
		get
		{
			return s_openResultSetDelegate;
		}
		set
		{
			s_openResultSetDelegate = value;
		}
	}

	public static DeleteDataDelegate DeleteDataDelegate
	{
		get
		{
			return s_deleteDataDelegate;
		}
		set
		{
			s_deleteDataDelegate = value;
		}
	}

	public static ResyncRowDelegate ResyncRowDelegate
	{
		get
		{
			return s_resyncRowDelegate;
		}
		set
		{
			s_resyncRowDelegate = value;
		}
	}

	internal static RunDataMacroDelegate RunDataMacroDelegate
	{
		get
		{
			return s_runDataMacroDelegate;
		}
		set
		{
			s_runDataMacroDelegate = value;
		}
	}

	internal static UpdateMacroStateDelegate UpdateMacroStateDelegate
	{
		get
		{
			return s_updateMacroStateDelegate;
		}
		set
		{
			s_updateMacroStateDelegate = value;
		}
	}

	internal static GetMacroStateDelegate GetMacroStateDelegate
	{
		get
		{
			return s_getMacroStateDelegate;
		}
		set
		{
			s_getMacroStateDelegate = value;
		}
	}

	internal static string GetWorkflowNamePrefix(SPList list)
	{
		return GetWorkflowName(list, null);
	}

	internal static string GetWorkflowName(SPList list, string macroName)
	{
		return "AS_" + list.ID.ToString("N") + macroName;
	}

	internal static AfterEvents GetAfterEventsForList(SPList list)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected I4, but got Unknown
		AfterEvents afterEvents = AfterEvents.None;
		if (list == null)
		{
			ULS.SendTraceTag(1702193976u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "DataMacrosHelper.GetAfterEventsForList: No list provided/found.");
		}
		else
		{
			foreach (SPEventReceiverDefinition item in (SPBaseCollection)list.EventReceivers)
			{
				SPEventReceiverDefinition val = item;
				if (val.Class == "Microsoft.Office.Access.Server.AccessServicesListEventReceiver")
				{
					SPEventReceiverType type = val.Type;
					switch (type - 10001)
					{
					case 0:
						afterEvents |= AfterEvents.AfterInsert;
						break;
					case 1:
						afterEvents |= AfterEvents.AfterUpdate;
						break;
					case 2:
						afterEvents |= AfterEvents.AfterDelete;
						break;
					}
				}
			}
		}
		return afterEvents;
	}

	internal static string EncodeMacroName(string macroName)
	{
		StringBuilder stringBuilder = new StringBuilder(macroName.Length * 2);
		ULS.SendTraceTag(1731228259u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Encoding macro name '{0}'.", macroName);
		if (!DataUtilities.IsObjectNameValid(macroName, isSystemQuery: false))
		{
			ULS.SendTraceTag(1684944949u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Unexpected, "Macro name '{0}' could not be validated.", macroName);
			throw new DataException(AccessServerMessageId.DataException_DataOperationFailed, StringManager.GetString(StringManager.StringId.MacroExecutionException_InvalidObject));
		}
		foreach (char c in macroName)
		{
			int num = c;
			if (num > 127 || (!char.IsLetter(c) && !char.IsNumber(c)))
			{
				stringBuilder.AppendFormat("{0}", num.ToString("X", CultureInfo.InvariantCulture));
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		string text = stringBuilder.ToString();
		ULS.SendTraceTag(1731228260u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Macro name '{0}' encoded as '{1}'.", macroName, text);
		return text;
	}

	internal static DataMacroState GetWorkflowStatus(Guid workflowInstanceId, SPWeb web)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return GetWorkflowStatus(new SPWorkflow(web, workflowInstanceId));
	}

	internal static string SerializeWorkflowInitiationData(WorkflowInitiationData initData)
	{
		ULS.SendTraceTag(1731228261u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Serializing workflow initiation data: MacroName '{0}', MacroInstanceId '{1}'.", initData.MacroName, initData.MacroInstanceId);
		string text;
		using (StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture))
		{
			XmlSerializer xmlSerializer = new XmlSerializer(initData.GetType());
			xmlSerializer.Serialize(stringWriter, initData);
			text = stringWriter.ToString();
		}
		string result = string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"utf-16\"?>\r\n<Data><AccsrvMacroInitData><![CDATA[{0}]]></AccsrvMacroInitData></Data>", new object[1] { text });
		ULS.SendTraceTag(1731228262u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Serialized workflow initiation data: SerializedInitData '{0}'. MacroName '{1}', MacroInstanceId  '{2}'.", text, initData.MacroName, initData.MacroInstanceId);
		return result;
	}

	internal static void ThrowExceptionFromContextIfPresent(string listName, string methodName)
	{
		AccessServerMessageIdException exception = null;
		if (TryGetExceptionFromCurrentContext(out exception))
		{
			ULS.SendTraceTag(1681093237u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Macro execution error was raised when trying to {0} an item from list '{1}'.", methodName, listName);
			throw exception;
		}
	}

	internal static bool TryGetExceptionFromCurrentContext(out AccessServerMessageIdException exception)
	{
		exception = null;
		bool flag = false;
		if (HttpContext.Current != null)
		{
			exception = HttpContext.Current.Items["__AccessServicesValidationException__"] as AccessServerMessageIdException;
			if (exception != null)
			{
				HttpContext.Current.Items.Remove("__AccessServicesValidationException__");
				flag = true;
			}
		}
		if (flag)
		{
			return exception != null;
		}
		return false;
	}

	internal static bool IsAfterEventMacro(string macroName)
	{
		if (!macroName.Equals("AfterUpdate", StringComparison.Ordinal) && !macroName.Equals("AfterInsert", StringComparison.Ordinal))
		{
			return macroName.Equals("AfterDelete", StringComparison.Ordinal);
		}
		return true;
	}

	internal static bool IsBeforeEventMacro(string macroName)
	{
		if (!macroName.Equals("BeforeChange", StringComparison.Ordinal))
		{
			return macroName.Equals("BeforeDelete", StringComparison.Ordinal);
		}
		return true;
	}

	internal static DataMacroState GetWorkflowStatus(SPWorkflow workflow)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		DataMacroState result;
		if ((workflow.InternalState & 4) != 0)
		{
			result = DataMacroState.Complete;
		}
		else if ((workflow.InternalState & 8) != 0 || (workflow.InternalState & 0x80) != 0)
		{
			result = DataMacroState.Error;
			if ((workflow.InternalState & 0x80) != 0)
			{
				ULS.SendTraceTag(1664250483u, ULSCat.msoulscat_ACCSRV14_Administration, ULSTraceLevel.Unexpected, "Fatal error during workflow execution.");
			}
		}
		else
		{
			result = DataMacroState.Running;
		}
		return result;
	}

	internal static string GenerateMacroInstanceId()
	{
		return Guid.NewGuid().ToString("N");
	}

	internal static string PrepareForAfterEvent(AfterEvents registeredEvents, AfterEvents eventToPrepareFor, string listTitle, int itemId)
	{
		if ((registeredEvents & eventToPrepareFor) != AfterEvents.None)
		{
			WorkflowInitiationData workflowInitiationData = new WorkflowInitiationData();
			workflowInitiationData.MacroInstanceId = GenerateMacroInstanceId();
			MacroStartSettings.SetWorkflowInitiationData(HttpContext.Current, listTitle, itemId, workflowInitiationData);
			string text = eventToPrepareFor switch
			{
				AfterEvents.AfterInsert => "Inserting", 
				AfterEvents.AfterDelete => "Deleting", 
				_ => "Updating", 
			};
			ULS.SendTraceTag(1702194224u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Data Macro Pre Event: {0} a row in row source '{1}'.  About to start data macro with instance ID='{2}'", text, listTitle, workflowInitiationData.MacroInstanceId);
			return workflowInitiationData.MacroInstanceId;
		}
		return null;
	}

	internal static void OnAfterEventStarted(string macroInstanceId)
	{
		if (!string.IsNullOrEmpty(macroInstanceId))
		{
			ULS.SendTraceTag(1702194225u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Data Macro Post Event: Executing data macro with instance ID='{0}'", macroInstanceId);
		}
	}

	internal static void OnAfterEventFailure(string macroInstanceId)
	{
		if (macroInstanceId != null)
		{
			ULS.SendTraceTag(1702194226u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Verbose, "Data Macro Post Event: Failed to update the item so macro was not started.  Instance ID = '{0}'", macroInstanceId);
		}
	}
}
