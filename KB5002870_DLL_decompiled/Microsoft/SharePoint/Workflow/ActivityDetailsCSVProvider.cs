using System;
using System.Globalization;
using System.Text;
using System.Workflow.ComponentModel;

namespace Microsoft.SharePoint.Workflow;

internal class ActivityDetailsCSVProvider : ActivityDetailsSerializationProvider
{
	internal static string ATTRIBUTE_SEPERATOR = ",";

	internal static string ACTIVITYTYPE = "A";

	internal override string SerializeActivityDetails(Activity activity)
	{
		char value = ACTIVITYTYPE[0];
		int value2 = 0;
		string attributeValueFromActivityDescription = GetAttributeValueFromActivityDescription(activity, ActivityDetailsSerializationManager.VISIO_SHAPEGUID);
		if (activity.ExecutionStatus == ActivityExecutionStatus.Executing)
		{
			value2 = 1;
		}
		else if (activity.ExecutionStatus == ActivityExecutionStatus.Closed)
		{
			value2 = 2;
			if (activity.ExecutionResult == ActivityExecutionResult.Succeeded)
			{
				value2 = 2;
			}
			else if (activity.ExecutionResult == ActivityExecutionResult.Canceled)
			{
				value2 = 3;
			}
			else if (activity.ExecutionResult == ActivityExecutionResult.Faulted)
			{
				value2 = 4;
			}
		}
		else if (activity.ExecutionStatus == ActivityExecutionStatus.Faulting)
		{
			value2 = 4;
		}
		else if (activity.ExecutionStatus == ActivityExecutionStatus.Canceling)
		{
			value2 = 3;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(value);
		stringBuilder.Append(ATTRIBUTE_SEPERATOR);
		stringBuilder.Append(activity.Name);
		stringBuilder.Append(ATTRIBUTE_SEPERATOR);
		stringBuilder.Append(value2);
		stringBuilder.Append(ATTRIBUTE_SEPERATOR);
		stringBuilder.Append(attributeValueFromActivityDescription);
		stringBuilder.Append(ATTRIBUTE_SEPERATOR);
		if (activity is ISPActivityDetailsSerializable iSPActivityDetailsSerializable)
		{
			stringBuilder.Append(iSPActivityDetailsSerializable.GetActivityDetails());
			stringBuilder.Append(ATTRIBUTE_SEPERATOR);
		}
		return stringBuilder.ToString();
	}

	internal override SPWorkflowActivityDetails[] DeserializeActivityDetails(string workflowActivityDetails)
	{
		if (string.IsNullOrEmpty(workflowActivityDetails))
		{
			return new SPWorkflowActivityDetails[0];
		}
		string[] separator = new string[1] { ActivityDetailsSerializationManager.ACTIVITY_DETAILS_DELIMITER };
		string[] separator2 = new string[1] { ATTRIBUTE_SEPERATOR };
		string[] array = workflowActivityDetails.Split(separator, StringSplitOptions.None);
		int num = array.Length;
		SPWorkflowActivityDetails[] array2 = new SPWorkflowActivityDetails[num];
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			SPWorkflowActivityDetails sPWorkflowActivityDetails = new SPWorkflowActivityDetails();
			string[] array3 = text.Split(separator2, StringSplitOptions.None);
			try
			{
				sPWorkflowActivityDetails.Type = array3[0];
				sPWorkflowActivityDetails.Name = array3[1];
				sPWorkflowActivityDetails.Status = (SPWorkflowActivityStatus)int.Parse(array3[2], CultureInfo.InvariantCulture);
				sPWorkflowActivityDetails.ShapeId = array3[3];
				if (array3.Length >= 5)
				{
					sPWorkflowActivityDetails.ExtendedActivityDetails = array3[4];
				}
				else
				{
					sPWorkflowActivityDetails.ExtendedActivityDetails = null;
				}
			}
			catch (Exception)
			{
			}
			array2[i] = sPWorkflowActivityDetails;
		}
		return array2;
	}
}
