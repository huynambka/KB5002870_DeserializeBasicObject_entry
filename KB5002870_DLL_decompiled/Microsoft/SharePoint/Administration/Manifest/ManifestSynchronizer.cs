using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Manifest;

public class ManifestSynchronizer
{
	public static void RetrieveAndUpdate(IManifestStore currentManifestStore, IManifestStore latestManifestStore)
	{
		if (currentManifestStore == null || latestManifestStore == null)
		{
			return;
		}
		IDictionary<string, ProjectManifestInfo> projectManifests = currentManifestStore.GetProjectManifests();
		IDictionary<string, ProjectManifestInfo> projectManifests2 = latestManifestStore.GetProjectManifests();
		if (HasChanged(projectManifests, projectManifests2))
		{
			if (currentManifestStore.SaveProjectManifestRollouts(projectManifests, projectManifests2, out var newProjectRollouts) && currentManifestStore.SaveProjectManifests(projectManifests2))
			{
				currentManifestStore.AckSaveProjectManifests(newProjectRollouts);
			}
		}
		else
		{
			ULS.SendTraceTag(20754755u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "RetrieveAndUpdate: No manifest changes detected.");
		}
	}

	public static bool HasChanged(IDictionary<string, ProjectManifestInfo> currentProjectManifests, IDictionary<string, ProjectManifestInfo> latestProjectManifests)
	{
		bool result = false;
		string text = string.Empty;
		if (currentProjectManifests == null || currentProjectManifests.Count == 0)
		{
			result = true;
			text = string.Format(CultureInfo.InvariantCulture, "currentProjectManifests Count=[{0}]", new object[1] { (currentProjectManifests == null) ? "NULL" : currentProjectManifests.Count.ToString(CultureInfo.InvariantCulture) });
		}
		else
		{
			foreach (KeyValuePair<string, ProjectManifestInfo> latestProjectManifest in latestProjectManifests)
			{
				string key = latestProjectManifest.Key;
				if (!currentProjectManifests.ContainsKey(key))
				{
					result = true;
					text = string.Format(CultureInfo.InvariantCulture, "Project [{0}] not in currentProjectManifests", new object[1] { key });
					break;
				}
				ProjectManifestInfo value = latestProjectManifest.Value;
				ProjectManifestInfo projectManifestInfo = currentProjectManifests[key];
				if (projectManifestInfo == null)
				{
					result = true;
					text = "NULL oldManifests";
					break;
				}
				if (value.HasChangedFrom(projectManifestInfo))
				{
					result = true;
					text = "newManifests HasChangedFrom oldManifests";
					break;
				}
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(20558158u, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "HasChanged: reason=[{0}].", text);
		}
		return result;
	}

	public static string GetDataForProject(string projectName, IManifestStore manifestStore, bool allowDogfood, int siteHashValue)
	{
		string result = null;
		ManifestInfo manifestInfoForProject = GetManifestInfoForProject(projectName, manifestStore, allowDogfood, siteHashValue);
		if (manifestInfoForProject != null)
		{
			result = manifestInfoForProject.Data;
		}
		return result;
	}

	internal static string GetRowKeyForProject(string projectName, IManifestStore manifestStore, bool allowDogfood, int siteHashValue)
	{
		string result = null;
		ManifestInfo manifestInfoForProject = GetManifestInfoForProject(projectName, manifestStore, allowDogfood, siteHashValue);
		if (manifestInfoForProject != null)
		{
			result = manifestInfoForProject.RowKey;
		}
		return result;
	}

	private static ManifestInfo GetManifestInfoForProject(string projectName, IManifestStore manifestStore, bool allowDogfood, int siteHashValue)
	{
		ManifestInfo result = null;
		ProjectManifestInfo projectManifestInfo = GetProjectManifestInfo(projectName, manifestStore, allowDogfood, siteHashValue);
		if (projectManifestInfo != null)
		{
			result = projectManifestInfo.DetermineManifest(allowDogfood, siteHashValue);
		}
		return result;
	}

	internal static T GetManifestInfoAndDeserializedObjectForProject<T>(string projectName, IManifestStore manifestStore, bool allowDogfood, int siteHashValue, out ManifestInfo manifestInfo) where T : class
	{
		manifestInfo = null;
		T result = null;
		ProjectManifestInfo projectManifestInfo = GetProjectManifestInfo(projectName, manifestStore, allowDogfood, siteHashValue);
		if (projectManifestInfo != null)
		{
			return projectManifestInfo.DetermineManifestAndGetDeserializedObject<T>(allowDogfood, siteHashValue, out manifestInfo);
		}
		return result;
	}

	private static ProjectManifestInfo GetProjectManifestInfo(string projectName, IManifestStore manifestStore, bool allowDogfood, int siteHashValue)
	{
		ProjectManifestInfo result = null;
		if (!string.IsNullOrEmpty(projectName) && manifestStore != null)
		{
			IDictionary<string, ProjectManifestInfo> projectManifests = manifestStore.GetProjectManifests();
			string key = ManifestInfo.NormalizeProjectName(projectName);
			if (projectManifests != null && projectManifests.ContainsKey(key))
			{
				result = projectManifests[key];
			}
		}
		return result;
	}
}
