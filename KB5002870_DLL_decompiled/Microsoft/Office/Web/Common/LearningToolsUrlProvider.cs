namespace Microsoft.Office.Web.Common;

public class LearningToolsUrlProvider
{
	private static bool IsEnabledDatacenter()
	{
		string clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("EnabledDatacentersForLearningTools", "");
		string machineCluster = ServiceInstanceFinder.MachineCluster;
		return IsEnabledDatacenterInternal(clusterSpecificValueWithFallback, machineCluster);
	}

	public static string GetLearningToolsURLString()
	{
		if (IsEnabledDatacenter())
		{
			string clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("LearningToolsBaseUrl", "");
			string clusterSpecificValueWithFallback2 = Config.GetClusterSpecificValueWithFallback("LearningToolsUrlDatacenterPrefix", "");
			if (!string.IsNullOrEmpty(clusterSpecificValueWithFallback) && clusterSpecificValueWithFallback2 != null)
			{
				return string.Format(clusterSpecificValueWithFallback, clusterSpecificValueWithFallback2);
			}
		}
		return null;
	}

	public static string GetLearningToolsStaticURLString()
	{
		string clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("LearningToolsStaticUrl", "");
		if (!string.IsNullOrEmpty(clusterSpecificValueWithFallback))
		{
			return clusterSpecificValueWithFallback;
		}
		return null;
	}

	public static bool IsEnabledDatacenterInternal(string enabledDatacentersForLearningTools, string currentMachineDatacenter)
	{
		if (enabledDatacentersForLearningTools.Equals("All"))
		{
			return true;
		}
		string[] array = enabledDatacentersForLearningTools.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Equals(currentMachineDatacenter))
			{
				return true;
			}
		}
		return false;
	}
}
