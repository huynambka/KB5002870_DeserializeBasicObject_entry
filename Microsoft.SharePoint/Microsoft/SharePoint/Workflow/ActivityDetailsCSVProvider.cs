using System;
using System.Globalization;
using System.Text;
using System.Workflow.ComponentModel;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024AB RID: 9387
	internal class ActivityDetailsCSVProvider : ActivityDetailsSerializationProvider
	{
		// Token: 0x06016F06 RID: 93958 RVA: 0x008BF784 File Offset: 0x008BD984
		internal override string SerializeActivityDetails(Activity activity)
		{
			char c = ActivityDetailsCSVProvider.ACTIVITYTYPE[0];
			int num = 0;
			string attributeValueFromActivityDescription = base.GetAttributeValueFromActivityDescription(activity, ActivityDetailsSerializationManager.VISIO_SHAPEGUID);
			if (activity.ExecutionStatus == ActivityExecutionStatus.Executing)
			{
				num = 1;
			}
			else if (activity.ExecutionStatus == ActivityExecutionStatus.Closed)
			{
				num = 2;
				if (activity.ExecutionResult == ActivityExecutionResult.Succeeded)
				{
					num = 2;
				}
				else if (activity.ExecutionResult == ActivityExecutionResult.Canceled)
				{
					num = 3;
				}
				else if (activity.ExecutionResult == ActivityExecutionResult.Faulted)
				{
					num = 4;
				}
			}
			else if (activity.ExecutionStatus == ActivityExecutionStatus.Faulting)
			{
				num = 4;
			}
			else if (activity.ExecutionStatus == ActivityExecutionStatus.Canceling)
			{
				num = 3;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(c);
			stringBuilder.Append(ActivityDetailsCSVProvider.ATTRIBUTE_SEPERATOR);
			stringBuilder.Append(activity.Name);
			stringBuilder.Append(ActivityDetailsCSVProvider.ATTRIBUTE_SEPERATOR);
			stringBuilder.Append(num);
			stringBuilder.Append(ActivityDetailsCSVProvider.ATTRIBUTE_SEPERATOR);
			stringBuilder.Append(attributeValueFromActivityDescription);
			stringBuilder.Append(ActivityDetailsCSVProvider.ATTRIBUTE_SEPERATOR);
			ISPActivityDetailsSerializable ispactivityDetailsSerializable = activity as ISPActivityDetailsSerializable;
			if (ispactivityDetailsSerializable != null)
			{
				stringBuilder.Append(ispactivityDetailsSerializable.GetActivityDetails());
				stringBuilder.Append(ActivityDetailsCSVProvider.ATTRIBUTE_SEPERATOR);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06016F07 RID: 93959 RVA: 0x008BF88C File Offset: 0x008BDA8C
		internal override SPWorkflowActivityDetails[] DeserializeActivityDetails(string workflowActivityDetails)
		{
			if (string.IsNullOrEmpty(workflowActivityDetails))
			{
				return new SPWorkflowActivityDetails[0];
			}
			string[] array = new string[] { ActivityDetailsSerializationManager.ACTIVITY_DETAILS_DELIMITER };
			string[] array2 = new string[] { ActivityDetailsCSVProvider.ATTRIBUTE_SEPERATOR };
			string[] array3 = workflowActivityDetails.Split(array, StringSplitOptions.None);
			int num = array3.Length;
			SPWorkflowActivityDetails[] array4 = new SPWorkflowActivityDetails[num];
			for (int i = 0; i < array3.Length; i++)
			{
				string text = array3[i];
				if (!string.IsNullOrEmpty(text))
				{
					SPWorkflowActivityDetails spworkflowActivityDetails = new SPWorkflowActivityDetails();
					string[] array5 = text.Split(array2, StringSplitOptions.None);
					try
					{
						spworkflowActivityDetails.Type = array5[0];
						spworkflowActivityDetails.Name = array5[1];
						spworkflowActivityDetails.Status = (SPWorkflowActivityStatus)int.Parse(array5[2], CultureInfo.InvariantCulture);
						spworkflowActivityDetails.ShapeId = array5[3];
						if (array5.Length >= 5)
						{
							spworkflowActivityDetails.ExtendedActivityDetails = array5[4];
						}
						else
						{
							spworkflowActivityDetails.ExtendedActivityDetails = null;
						}
					}
					catch (Exception)
					{
					}
					array4[i] = spworkflowActivityDetails;
				}
			}
			return array4;
		}

		// Token: 0x0400EEC5 RID: 61125
		internal static string ATTRIBUTE_SEPERATOR = ",";

		// Token: 0x0400EEC6 RID: 61126
		internal static string ACTIVITYTYPE = "A";
	}
}
