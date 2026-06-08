using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class DarkDeployment_FeatureRequest : SPSimpleUsageEvent
{
	internal string FeatureName;

	internal string ReturnedValue;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("FeatureName", FeatureName);
			dictionary.Add("ReturnedValue", ReturnedValue);
			return dictionary;
		}
	}

	public DarkDeployment_FeatureRequest(string pFeatureName, string pReturnedValue)
	{
		FeatureName = pFeatureName;
		ReturnedValue = pReturnedValue;
	}

	internal DarkDeployment_FeatureRequest()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("DarkDeployment_FeatureRequest", PropertyDictionary);
	}

	public static void WriteLog(string pFeatureName, string pReturnedValue)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("FeatureName", pFeatureName);
		dictionary.Add("ReturnedValue", pReturnedValue);
		SPSimpleUsageEventLog.WriteLog("DarkDeployment_FeatureRequest", dictionary);
	}
}
