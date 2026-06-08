using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000695 RID: 1685
	internal abstract class SPAppTaskTree
	{
		// Token: 0x060042AC RID: 17068 RVA: 0x00210070 File Offset: 0x0020E270
		internal IList<SPAppTask> GetTasks()
		{
			return this.tasks.AsReadOnly();
		}

		// Token: 0x060042AD RID: 17069 RVA: 0x0021007D File Offset: 0x0020E27D
		internal IList<Tuple<SPAppTask, SPAppTask>> GetDependencies()
		{
			return this.dependencies.AsReadOnly();
		}

		// Token: 0x060042AE RID: 17070 RVA: 0x00210098 File Offset: 0x0020E298
		protected static List<Tuple<SPAppTask, SPAppTask>> GenerateDependenciesBetween(params ICollection<SPAppTask>[] dependerCollections)
		{
			List<ICollection<SPAppTask>> list = new List<ICollection<SPAppTask>>(dependerCollections);
			list.RemoveAll((ICollection<SPAppTask> collection) => collection.Count == 0);
			List<Tuple<SPAppTask, SPAppTask>> list2 = new List<Tuple<SPAppTask, SPAppTask>>();
			for (int i = 0; i <= list.Count - 2; i++)
			{
				list2.AddRange(SPAppTaskTree.GenerateDependenciesBetween(list[i], list[i + 1]));
			}
			return list2;
		}

		// Token: 0x060042AF RID: 17071 RVA: 0x00210108 File Offset: 0x0020E308
		protected static List<Tuple<SPAppTask, SPAppTask>> GetTaskDepsFromDGDeps(IEnumerable<SPAppTask> tasksAndOperations, IEnumerable<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>> taskDependencies, bool isRollback)
		{
			List<Tuple<SPAppTask, SPAppTask>> list = new List<Tuple<SPAppTask, SPAppTask>>();
			foreach (Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup> tuple in taskDependencies)
			{
				foreach (SPAppTask spappTask in tasksAndOperations)
				{
					SPAppDeploymentGroup spappDeploymentGroup = spappTask.Task as SPAppDeploymentGroup;
					if (spappDeploymentGroup.DeploymentId == tuple.Item1.DeploymentId)
					{
						foreach (SPAppTask spappTask2 in tasksAndOperations)
						{
							SPAppDeploymentGroup spappDeploymentGroup2 = spappTask2.Task as SPAppDeploymentGroup;
							if (spappDeploymentGroup2.DeploymentId == tuple.Item2.DeploymentId)
							{
								list.Add(new Tuple<SPAppTask, SPAppTask>(spappTask, spappTask2));
							}
						}
					}
				}
			}
			if (isRollback)
			{
				list = SPAppTaskTree.GetReverseDependencies(list);
			}
			return list;
		}

		// Token: 0x060042B0 RID: 17072 RVA: 0x00210230 File Offset: 0x0020E430
		private static List<Tuple<SPAppTask, SPAppTask>> GenerateDependenciesBetween(ICollection<SPAppTask> dependers, ICollection<SPAppTask> dependees)
		{
			List<Tuple<SPAppTask, SPAppTask>> list = new List<Tuple<SPAppTask, SPAppTask>>();
			foreach (SPAppTask spappTask in dependers)
			{
				foreach (SPAppTask spappTask2 in dependees)
				{
					list.Add(new Tuple<SPAppTask, SPAppTask>(spappTask, spappTask2));
				}
			}
			return list;
		}

		// Token: 0x060042B1 RID: 17073 RVA: 0x002102BC File Offset: 0x0020E4BC
		private static List<Tuple<SPAppTask, SPAppTask>> GetReverseDependencies(List<Tuple<SPAppTask, SPAppTask>> deps)
		{
			List<Tuple<SPAppTask, SPAppTask>> list = new List<Tuple<SPAppTask, SPAppTask>>();
			foreach (Tuple<SPAppTask, SPAppTask> tuple in deps)
			{
				list.Add(new Tuple<SPAppTask, SPAppTask>(tuple.Item2, tuple.Item1));
			}
			return list;
		}

		// Token: 0x060042B2 RID: 17074 RVA: 0x00210324 File Offset: 0x0020E524
		protected static Dictionary<K, V> SetSubtract<K, V>(Dictionary<K, V> left, Dictionary<K, V> right)
		{
			Dictionary<K, V> dictionary = new Dictionary<K, V>(left);
			foreach (K k in right.Keys)
			{
				dictionary.Remove(k);
			}
			return dictionary;
		}

		// Token: 0x060042B3 RID: 17075 RVA: 0x00210380 File Offset: 0x0020E580
		protected static Dictionary<Guid, SPAppDeploymentGroup> FingerprintIntersection(Dictionary<Guid, SPAppDeploymentGroup> partsToRemoveFrom, Dictionary<Guid, SPAppDeploymentGroup> partsToRemove)
		{
			Dictionary<Guid, SPAppDeploymentGroup> dictionary = new Dictionary<Guid, SPAppDeploymentGroup>();
			foreach (KeyValuePair<Guid, SPAppDeploymentGroup> keyValuePair in partsToRemoveFrom)
			{
				SPAppDeploymentGroup value = keyValuePair.Value;
				SPAppDeploymentGroup spappDeploymentGroup = partsToRemove[keyValuePair.Key];
				byte[] fingerprint = value.Fingerprint;
				byte[] fingerprint2 = spappDeploymentGroup.Fingerprint;
				bool flag = SPAppTaskTree.ArraysEqual(fingerprint, fingerprint2);
				if (flag)
				{
					if (value.RunUpgradeWhenBytesIdentical)
					{
						ULS.SendTraceTag(2373579U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Part of type {0} would not be upgraded because it is bytewise identical to the new version, but it will anyways because RunUpgradeWhenBytesIdentical is true.", new object[] { value.GetType().FullName });
					}
					else
					{
						dictionary.Add(keyValuePair.Key, keyValuePair.Value);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x060042B4 RID: 17076 RVA: 0x00210458 File Offset: 0x0020E658
		private static bool ArraysEqual(byte[] a, byte[] b)
		{
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060042B5 RID: 17077 RVA: 0x00210488 File Offset: 0x0020E688
		protected void LogParts(string message, Dictionary<Guid, SPAppDeploymentGroup> partsToLog)
		{
			if (partsToLog.Count == 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<Guid, SPAppDeploymentGroup> keyValuePair in partsToLog)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Type='{0}' Id='{1}',", new object[]
				{
					keyValuePair.Value.GetType(),
					keyValuePair.Key
				}));
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			string text = stringBuilder.ToString();
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0} : {1}", new object[] { message, text });
			ULS.SendTraceTag(2173068U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppTaskTree: {0}", new object[] { text2 });
		}

		// Token: 0x060042B6 RID: 17078 RVA: 0x00210580 File Offset: 0x0020E780
		protected void LogTasks(string message, Dictionary<Guid, SPAppDeploymentGroup> tasksToLog)
		{
			if (tasksToLog.Count == 0)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<Guid, SPAppDeploymentGroup> keyValuePair in tasksToLog)
			{
				stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Type='{0}' Id='{1}',", new object[]
				{
					keyValuePair.Value.GetType().ToString(),
					keyValuePair.Key.ToString()
				}));
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			string text = stringBuilder.ToString();
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0} : {1}", new object[] { message, text });
			ULS.SendTraceTag(2173071U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppTaskTree: {0}", new object[] { text2 });
		}

		// Token: 0x04002A9A RID: 10906
		protected List<SPAppTask> tasks;

		// Token: 0x04002A9B RID: 10907
		protected List<Tuple<SPAppTask, SPAppTask>> dependencies;
	}
}
