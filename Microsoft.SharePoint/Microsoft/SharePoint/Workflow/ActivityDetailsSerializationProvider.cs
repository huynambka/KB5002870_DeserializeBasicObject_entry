using System;
using System.Workflow.ComponentModel;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024AA RID: 9386
	internal abstract class ActivityDetailsSerializationProvider
	{
		// Token: 0x06016F02 RID: 93954
		internal abstract string SerializeActivityDetails(Activity activity);

		// Token: 0x06016F03 RID: 93955
		internal abstract SPWorkflowActivityDetails[] DeserializeActivityDetails(string details);

		// Token: 0x06016F04 RID: 93956 RVA: 0x008BF6D8 File Offset: 0x008BD8D8
		internal string GetAttributeValueFromActivityDescription(Activity activity, string attributeName)
		{
			string text = string.Empty;
			string description = activity.Description;
			char[] array = new char[] { ';' };
			string[] array2 = description.Split(array);
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i].StartsWith(attributeName, StringComparison.InvariantCultureIgnoreCase))
				{
					text = array2[i].Substring(attributeName.Length);
					text = text.Trim();
					if (!string.IsNullOrEmpty(text) && text.StartsWith("=", StringComparison.InvariantCultureIgnoreCase))
					{
						text = text.Substring(1).Trim();
						if (!string.IsNullOrEmpty(text))
						{
							return text;
						}
						text = string.Empty;
					}
				}
			}
			return string.Empty;
		}
	}
}
