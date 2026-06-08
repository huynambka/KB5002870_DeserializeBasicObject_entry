using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Packaging;

namespace Microsoft.SharePoint.Administration;

internal abstract class SPAppTaskTree
{
	protected List<SPAppTask> tasks;

	protected List<Tuple<SPAppTask, SPAppTask>> dependencies;

	internal IList<SPAppTask> GetTasks()
	{
		return tasks.AsReadOnly();
	}

	internal IList<Tuple<SPAppTask, SPAppTask>> GetDependencies()
	{
		return dependencies.AsReadOnly();
	}

	protected static List<Tuple<SPAppTask, SPAppTask>> GenerateDependenciesBetween(params ICollection<SPAppTask>[] dependerCollections)
	{
		List<ICollection<SPAppTask>> list = new List<ICollection<SPAppTask>>(dependerCollections);
		list.RemoveAll((ICollection<SPAppTask> collection) => collection.Count == 0);
		List<Tuple<SPAppTask, SPAppTask>> list2 = new List<Tuple<SPAppTask, SPAppTask>>();
		for (int num = 0; num <= list.Count - 2; num++)
		{
			list2.AddRange(GenerateDependenciesBetween(list[num], list[num + 1]));
		}
		return list2;
	}

	protected static List<Tuple<SPAppTask, SPAppTask>> GetTaskDepsFromDGDeps(IEnumerable<SPAppTask> tasksAndOperations, IEnumerable<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>> taskDependencies, bool isRollback)
	{
		List<Tuple<SPAppTask, SPAppTask>> list = new List<Tuple<SPAppTask, SPAppTask>>();
		foreach (Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup> taskDependency in taskDependencies)
		{
			foreach (SPAppTask tasksAndOperation in tasksAndOperations)
			{
				SPAppDeploymentGroup sPAppDeploymentGroup = tasksAndOperation.Task as SPAppDeploymentGroup;
				if (!(sPAppDeploymentGroup.DeploymentId == taskDependency.Item1.DeploymentId))
				{
					continue;
				}
				foreach (SPAppTask tasksAndOperation2 in tasksAndOperations)
				{
					SPAppDeploymentGroup sPAppDeploymentGroup2 = tasksAndOperation2.Task as SPAppDeploymentGroup;
					if (sPAppDeploymentGroup2.DeploymentId == taskDependency.Item2.DeploymentId)
					{
						list.Add(new Tuple<SPAppTask, SPAppTask>(tasksAndOperation, tasksAndOperation2));
					}
				}
			}
		}
		if (isRollback)
		{
			list = GetReverseDependencies(list);
		}
		return list;
	}

	private static List<Tuple<SPAppTask, SPAppTask>> GenerateDependenciesBetween(ICollection<SPAppTask> dependers, ICollection<SPAppTask> dependees)
	{
		List<Tuple<SPAppTask, SPAppTask>> list = new List<Tuple<SPAppTask, SPAppTask>>();
		foreach (SPAppTask depender in dependers)
		{
			foreach (SPAppTask dependee in dependees)
			{
				list.Add(new Tuple<SPAppTask, SPAppTask>(depender, dependee));
			}
		}
		return list;
	}

	private static List<Tuple<SPAppTask, SPAppTask>> GetReverseDependencies(List<Tuple<SPAppTask, SPAppTask>> deps)
	{
		List<Tuple<SPAppTask, SPAppTask>> list = new List<Tuple<SPAppTask, SPAppTask>>();
		foreach (Tuple<SPAppTask, SPAppTask> dep in deps)
		{
			list.Add(new Tuple<SPAppTask, SPAppTask>(dep.Item2, dep.Item1));
		}
		return list;
	}

	protected static Dictionary<K, V> SetSubtract<K, V>(Dictionary<K, V> left, Dictionary<K, V> right)
	{
		Dictionary<K, V> dictionary = new Dictionary<K, V>(left);
		foreach (K key in right.Keys)
		{
			dictionary.Remove(key);
		}
		return dictionary;
	}

	protected static Dictionary<Guid, SPAppDeploymentGroup> FingerprintIntersection(Dictionary<Guid, SPAppDeploymentGroup> partsToRemoveFrom, Dictionary<Guid, SPAppDeploymentGroup> partsToRemove)
	{
		Dictionary<Guid, SPAppDeploymentGroup> dictionary = new Dictionary<Guid, SPAppDeploymentGroup>();
		foreach (KeyValuePair<Guid, SPAppDeploymentGroup> item in partsToRemoveFrom)
		{
			SPAppDeploymentGroup value = item.Value;
			SPAppDeploymentGroup sPAppDeploymentGroup = partsToRemove[item.Key];
			byte[] fingerprint = value.Fingerprint;
			byte[] fingerprint2 = sPAppDeploymentGroup.Fingerprint;
			if (ArraysEqual(fingerprint, fingerprint2))
			{
				if (value.RunUpgradeWhenBytesIdentical)
				{
					ULS.SendTraceTag(2373579u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Part of type {0} would not be upgraded because it is bytewise identical to the new version, but it will anyways because RunUpgradeWhenBytesIdentical is true.", value.GetType().FullName);
				}
				else
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
		}
		return dictionary;
	}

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

	protected void LogParts(string message, Dictionary<Guid, SPAppDeploymentGroup> partsToLog)
	{
		if (partsToLog.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<Guid, SPAppDeploymentGroup> item in partsToLog)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Type='{0}' Id='{1}',", new object[2]
			{
				item.Value.GetType(),
				item.Key
			}));
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		string text = stringBuilder.ToString();
		string text2 = string.Format(CultureInfo.InvariantCulture, "{0} : {1}", new object[2] { message, text });
		ULS.SendTraceTag(2173068u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppTaskTree: {0}", text2);
	}

	protected void LogTasks(string message, Dictionary<Guid, SPAppDeploymentGroup> tasksToLog)
	{
		if (tasksToLog.Count == 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<Guid, SPAppDeploymentGroup> item in tasksToLog)
		{
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "Type='{0}' Id='{1}',", new object[2]
			{
				item.Value.GetType().ToString(),
				item.Key.ToString()
			}));
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		string text = stringBuilder.ToString();
		string text2 = string.Format(CultureInfo.InvariantCulture, "{0} : {1}", new object[2] { message, text });
		ULS.SendTraceTag(2173071u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppTaskTree: {0}", text2);
	}
}
