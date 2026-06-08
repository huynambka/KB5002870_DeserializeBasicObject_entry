using System;
using System.Workflow.ComponentModel;

namespace Microsoft.SharePoint.Workflow;

internal abstract class ActivityDetailsSerializationProvider
{
	internal abstract string SerializeActivityDetails(Activity activity);

	internal abstract SPWorkflowActivityDetails[] DeserializeActivityDetails(string details);

	internal string GetAttributeValueFromActivityDescription(Activity activity, string attributeName)
	{
		string empty = string.Empty;
		string description = activity.Description;
		char[] separator = new char[1] { ';' };
		string[] array = description.Split(separator);
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].StartsWith(attributeName, StringComparison.InvariantCultureIgnoreCase))
			{
				continue;
			}
			empty = array[i].Substring(attributeName.Length);
			empty = empty.Trim();
			if (!string.IsNullOrEmpty(empty) && empty.StartsWith("=", StringComparison.InvariantCultureIgnoreCase))
			{
				empty = empty.Substring(1).Trim();
				if (!string.IsNullOrEmpty(empty))
				{
					return empty;
				}
				empty = string.Empty;
			}
		}
		return string.Empty;
	}
}
