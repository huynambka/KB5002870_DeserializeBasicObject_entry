using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration.Manifest
{
	// Token: 0x02000AE9 RID: 2793
	public class ManifestSynchronizer
	{
		// Token: 0x0600783E RID: 30782 RVA: 0x0037C4FC File Offset: 0x0037A6FC
		public static void RetrieveAndUpdate(IManifestStore currentManifestStore, IManifestStore latestManifestStore)
		{
			if (currentManifestStore != null && latestManifestStore != null)
			{
				IDictionary<string, ProjectManifestInfo> projectManifests = currentManifestStore.GetProjectManifests();
				IDictionary<string, ProjectManifestInfo> projectManifests2 = latestManifestStore.GetProjectManifests();
				if (ManifestSynchronizer.HasChanged(projectManifests, projectManifests2))
				{
					List<ProjectManifestRolloutInput> list;
					bool flag = currentManifestStore.SaveProjectManifestRollouts(projectManifests, projectManifests2, out list);
					if (flag)
					{
						bool flag2 = currentManifestStore.SaveProjectManifests(projectManifests2);
						if (flag2)
						{
							currentManifestStore.AckSaveProjectManifests(list);
							return;
						}
					}
				}
				else
				{
					ULS.SendTraceTag(20754755U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "RetrieveAndUpdate: No manifest changes detected.");
				}
			}
		}

		// Token: 0x0600783F RID: 30783 RVA: 0x0037C560 File Offset: 0x0037A760
		public static bool HasChanged(IDictionary<string, ProjectManifestInfo> currentProjectManifests, IDictionary<string, ProjectManifestInfo> latestProjectManifests)
		{
			bool flag = false;
			string text = string.Empty;
			if (currentProjectManifests == null || currentProjectManifests.Count == 0)
			{
				flag = true;
				text = string.Format(CultureInfo.InvariantCulture, "currentProjectManifests Count=[{0}]", new object[] { (currentProjectManifests == null) ? "NULL" : currentProjectManifests.Count.ToString(CultureInfo.InvariantCulture) });
			}
			else
			{
				foreach (KeyValuePair<string, ProjectManifestInfo> keyValuePair in latestProjectManifests)
				{
					string key = keyValuePair.Key;
					if (!currentProjectManifests.ContainsKey(key))
					{
						flag = true;
						text = string.Format(CultureInfo.InvariantCulture, "Project [{0}] not in currentProjectManifests", new object[] { key });
						break;
					}
					ProjectManifestInfo value = keyValuePair.Value;
					ProjectManifestInfo projectManifestInfo = currentProjectManifests[key];
					if (projectManifestInfo == null)
					{
						flag = true;
						text = "NULL oldManifests";
						break;
					}
					if (value.HasChangedFrom(projectManifestInfo))
					{
						flag = true;
						text = "newManifests HasChangedFrom oldManifests";
						break;
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(20558158U, ULSCat.msoulscat_WSS_Timer, ULSTraceLevel.Medium, "HasChanged: reason=[{0}].", new object[] { text });
			}
			return flag;
		}

		// Token: 0x06007840 RID: 30784 RVA: 0x0037C694 File Offset: 0x0037A894
		public static string GetDataForProject(string projectName, IManifestStore manifestStore, bool allowDogfood, int siteHashValue)
		{
			string text = null;
			ManifestInfo manifestInfoForProject = ManifestSynchronizer.GetManifestInfoForProject(projectName, manifestStore, allowDogfood, siteHashValue);
			if (manifestInfoForProject != null)
			{
				text = manifestInfoForProject.Data;
			}
			return text;
		}

		// Token: 0x06007841 RID: 30785 RVA: 0x0037C6B8 File Offset: 0x0037A8B8
		internal static string GetRowKeyForProject(string projectName, IManifestStore manifestStore, bool allowDogfood, int siteHashValue)
		{
			string text = null;
			ManifestInfo manifestInfoForProject = ManifestSynchronizer.GetManifestInfoForProject(projectName, manifestStore, allowDogfood, siteHashValue);
			if (manifestInfoForProject != null)
			{
				text = manifestInfoForProject.RowKey;
			}
			return text;
		}

		// Token: 0x06007842 RID: 30786 RVA: 0x0037C6DC File Offset: 0x0037A8DC
		private static ManifestInfo GetManifestInfoForProject(string projectName, IManifestStore manifestStore, bool allowDogfood, int siteHashValue)
		{
			ManifestInfo manifestInfo = null;
			ProjectManifestInfo projectManifestInfo = ManifestSynchronizer.GetProjectManifestInfo(projectName, manifestStore, allowDogfood, siteHashValue);
			if (projectManifestInfo != null)
			{
				manifestInfo = projectManifestInfo.DetermineManifest(allowDogfood, siteHashValue);
			}
			return manifestInfo;
		}

		// Token: 0x06007843 RID: 30787 RVA: 0x0037C704 File Offset: 0x0037A904
		internal static T GetManifestInfoAndDeserializedObjectForProject<T>(string projectName, IManifestStore manifestStore, bool allowDogfood, int siteHashValue, out ManifestInfo manifestInfo) where T : class
		{
			manifestInfo = null;
			T t = default(T);
			ProjectManifestInfo projectManifestInfo = ManifestSynchronizer.GetProjectManifestInfo(projectName, manifestStore, allowDogfood, siteHashValue);
			if (projectManifestInfo != null)
			{
				t = projectManifestInfo.DetermineManifestAndGetDeserializedObject<T>(allowDogfood, siteHashValue, out manifestInfo);
			}
			return t;
		}

		// Token: 0x06007844 RID: 30788 RVA: 0x0037C738 File Offset: 0x0037A938
		private static ProjectManifestInfo GetProjectManifestInfo(string projectName, IManifestStore manifestStore, bool allowDogfood, int siteHashValue)
		{
			ProjectManifestInfo projectManifestInfo = null;
			if (!string.IsNullOrEmpty(projectName) && manifestStore != null)
			{
				IDictionary<string, ProjectManifestInfo> projectManifests = manifestStore.GetProjectManifests();
				string text = ManifestInfo.NormalizeProjectName(projectName);
				if (projectManifests != null && projectManifests.ContainsKey(text))
				{
					projectManifestInfo = projectManifests[text];
				}
			}
			return projectManifestInfo;
		}
	}
}
