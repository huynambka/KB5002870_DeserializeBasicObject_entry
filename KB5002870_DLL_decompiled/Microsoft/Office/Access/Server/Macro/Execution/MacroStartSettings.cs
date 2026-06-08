using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Macro.Execution;

internal class MacroStartSettings
{
	[ThreadStatic]
	private static IDictionary<string, WorkflowInitiationData> s_macroInitData;

	private int m_macroLimit;

	private string m_adsSessionId;

	private UpdateMacroStateDelegate m_updateStateDelegate;

	internal static MacroStartSettings CurrentSettings
	{
		get
		{
			return TryGetMacroSettingsFromContext(HttpContext.Current);
		}
		set
		{
			HttpContext.Current.Items["__AccessServicesMacroStartSettings__"] = value;
		}
	}

	internal int MacroLimit
	{
		get
		{
			return m_macroLimit;
		}
		set
		{
			m_macroLimit = value;
		}
	}

	internal string AdsSessionId
	{
		get
		{
			return m_adsSessionId;
		}
		set
		{
			m_adsSessionId = value;
		}
	}

	internal UpdateMacroStateDelegate UpdateStateDelegate
	{
		get
		{
			return m_updateStateDelegate;
		}
		set
		{
			m_updateStateDelegate = value;
		}
	}

	internal bool IsStartSynchronous => MacroLimit != -1;

	internal MacroStartSettings()
	{
		m_macroLimit = -1;
	}

	internal static WorkflowInitiationData GetWorkflowInitiationData(HttpContext httpContext, string listName, int itemId)
	{
		IDictionary<string, WorkflowInitiationData> dictionary = ((httpContext != null) ? ((IDictionary<string, WorkflowInitiationData>)httpContext.Items["__AccessServicesMacroInitData__"]) : s_macroInitData);
		if (dictionary == null || !dictionary.TryGetValue(GetWorkflowInitDataKey(listName, itemId), out var value))
		{
			return null;
		}
		return value;
	}

	internal static void SetWorkflowInitiationData(HttpContext httpContext, string listName, int itemId, WorkflowInitiationData initData)
	{
		IDictionary<string, WorkflowInitiationData> dictionary;
		if (httpContext == null)
		{
			if (s_macroInitData == null)
			{
				s_macroInitData = new Dictionary<string, WorkflowInitiationData>(StringComparer.Ordinal);
			}
			dictionary = s_macroInitData;
		}
		else
		{
			dictionary = (Dictionary<string, WorkflowInitiationData>)httpContext.Items["__AccessServicesMacroInitData__"];
			if (dictionary == null)
			{
				dictionary = new Dictionary<string, WorkflowInitiationData>();
				httpContext.Items["__AccessServicesMacroInitData__"] = dictionary;
			}
		}
		string workflowInitDataKey = GetWorkflowInitDataKey(listName, itemId);
		if (dictionary.ContainsKey(workflowInitDataKey))
		{
			ULS.SendTraceTag(1735209264u, ULSCat.msoulscat_ACCSRV14_Data, ULSTraceLevel.Medium, "Key already found on macro init data. List '{0}', ItemId '{1}', MacroInstanceId '{2}'.", listName, itemId, initData.MacroInstanceId);
		}
		dictionary[workflowInitDataKey] = initData;
	}

	internal static void RemoveWorkflowInitiationData(HttpContext httpContext, string listName, int itemId)
	{
		((httpContext != null) ? ((Dictionary<string, WorkflowInitiationData>)httpContext.Items["__AccessServicesMacroInitData__"]) : s_macroInitData)?.Remove(GetWorkflowInitDataKey(listName, itemId));
	}

	internal static MacroStartSettings TryGetMacroSettingsFromContext(HttpContext context)
	{
		MacroStartSettings result = null;
		if (context != null && context.Items.Contains("__AccessServicesMacroStartSettings__"))
		{
			result = context.Items["__AccessServicesMacroStartSettings__"] as MacroStartSettings;
		}
		return result;
	}

	internal void SetStartSettingsIntoContext(HttpContext context)
	{
		context.Items["__AccessServicesMacroStartSettings__"] = this;
	}

	private static string GetWorkflowInitDataKey(string listName, int itemId)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { listName, itemId });
	}
}
