using System;
using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class WorkflowTypeHelper
{
	private static readonly Dictionary<string, WorkflowType> WorkFlowTypeMap = new Dictionary<string, WorkflowType>(StringComparer.InvariantCultureIgnoreCase)
	{
		{
			"assign",
			WorkflowType.Assign
		},
		{
			"submit",
			WorkflowType.Submit
		}
	};

	public static WorkflowType ConvertStringArrayToType(string[] workflowTypes)
	{
		WorkflowType workflowType = WorkflowType.None;
		if (workflowTypes == null || workflowTypes.Length == 0)
		{
			return workflowType;
		}
		string text = workflowTypes[0];
		if (WorkFlowTypeMap.TryGetValue(text, out var value))
		{
			workflowType = value;
		}
		else
		{
			Log.TraceTag(21550419u, (LogCategory)670, Log.Level.Warning, "Unsupported workflow type: {0}", text);
		}
		Log.TraceTag(21550420u, (LogCategory)670, Log.Level.Info, "Workflow Type: {0}", workflowType);
		return workflowType;
	}
}
