using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

internal static class Utility
{
	public static void DoWorkAndLogIfFail(Action doWork, ExecutionLog logger, string tenantId, string correlationId, ExecutionLog.EventType eventType, string tag, string contextData, bool reThrowKnownException, bool reThrowGrayException = false)
	{
		try
		{
			ExecutionWrapper.DoRetriableWorkAndLogIfFail(doWork, 0u, (Exception ex) => ex is SyncAgentTransientException, logger, "UnifiedPolicySyncAgent", tenantId, correlationId, eventType, tag, contextData);
		}
		catch (GrayException exception)
		{
			logger.LogError("UnifiedPolicySyncAgent", tenantId, correlationId, exception, contextData);
			if (reThrowGrayException)
			{
				throw;
			}
		}
		catch (SyncAgentExceptionBase exception2)
		{
			logger.LogError("UnifiedPolicySyncAgent", tenantId, correlationId, exception2, contextData);
			if (reThrowKnownException)
			{
				throw;
			}
		}
	}

	public static IDictionary<string, string> Merge(this IDictionary<string, string> currentDict, IDictionary<string, string> newDict)
	{
		ArgumentValidator.ThrowIfNull("newDict", newDict);
		foreach (KeyValuePair<string, string> item in newDict)
		{
			if (!currentDict.ContainsKey(item.Key))
			{
				currentDict.Add(item);
			}
		}
		return currentDict;
	}

	public static Dictionary<K, V> CreateDictionaryFromList<K, V>(List<KeyValuePair<K, V>> list)
	{
		ArgumentValidator.ThrowIfNull("list", list);
		Dictionary<K, V> dictionary = new Dictionary<K, V>();
		foreach (KeyValuePair<K, V> item in list)
		{
			if (!dictionary.ContainsKey(item.Key))
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		return dictionary;
	}

	public static string GetThreadPoolStatus()
	{
		ThreadPool.GetMaxThreads(out var workerThreads, out var completionPortThreads);
		ThreadPool.GetAvailableThreads(out var workerThreads2, out var completionPortThreads2);
		return $"ThreadPool Status: max worker thread: {workerThreads}; available worker thread: {workerThreads2}; max IO thread: {completionPortThreads}; available IO thread: {completionPortThreads2}.";
	}

	public static object GetWholeProperty(object obj, string propertyName)
	{
		object result = null;
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public;
		PropertyInfo property = obj.GetType().GetProperty(propertyName, bindingAttr);
		if (property != null)
		{
			result = property.GetValue(obj);
		}
		return result;
	}

	public static bool GetIncrementalProperty(object obj, string propertyName, out object result)
	{
		bool result2 = false;
		result = null;
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public;
		PropertyInfo property = obj.GetType().GetProperty(propertyName, bindingAttr);
		if (property != null)
		{
			object value = property.GetValue(obj);
			if (value != null)
			{
				PropertyInfo property2 = value.GetType().GetProperty("Changed", bindingAttr);
				if (property2 != null && (bool)property2.GetValue(value))
				{
					result2 = true;
					result = value.GetType().GetProperty("Value", bindingAttr).GetValue(value);
				}
			}
		}
		return result2;
	}

	public static void AddItemToFixedSizeQueue<T>(Queue<T> queue, int queueSize, T item)
	{
		while (queue.Count >= queueSize)
		{
			queue.Dequeue();
		}
		queue.Enqueue(item);
	}

	public static IEnumerable<T> Subset<T>(this T[] collection, int startIdx, int maxCount)
	{
		if (startIdx < 0 || startIdx > collection.Length - 1 || maxCount <= 0)
		{
			throw new ArgumentOutOfRangeException($"startIdx: {startIdx}; collectionCount: {collection.Length}; maxCount: {maxCount}");
		}
		int count = ((startIdx + 1 + maxCount > collection.Length) ? (collection.Length - startIdx) : maxCount);
		for (int i = startIdx; i < startIdx + count; i++)
		{
			yield return collection[i];
		}
	}

	public static void CalculateWorkloadDelta(PolicyConfigBase updatedObject, PolicyConfigBase originalObject, out Workload? addedWorkloads, out Workload? removedWorkloads)
	{
		ArgumentValidator.ThrowIfNull("updatedObject", updatedObject);
		addedWorkloads = null;
		removedWorkloads = null;
		if (!updatedObject.IsModified(PolicyConfigBaseSchema.Workload))
		{
			return;
		}
		if (originalObject == null)
		{
			addedWorkloads = updatedObject.Workload;
			removedWorkloads = null;
			return;
		}
		addedWorkloads = updatedObject.Workload & ~originalObject.Workload;
		Workload? workload = addedWorkloads;
		if (workload.GetValueOrDefault() == Workload.None && workload.HasValue)
		{
			addedWorkloads = null;
		}
		removedWorkloads = originalObject.Workload & ~updatedObject.Workload;
		Workload? workload2 = removedWorkloads;
		if (workload2.GetValueOrDefault() == Workload.None && workload2.HasValue)
		{
			removedWorkloads = null;
		}
	}

	internal static bool IsWorkloadChanged(PolicyConfigBase updatedObject, PolicyConfigBase originalObject)
	{
		CalculateWorkloadDelta(updatedObject, originalObject, out var addedWorkloads, out var removedWorkloads);
		if (!addedWorkloads.HasValue)
		{
			return removedWorkloads.HasValue;
		}
		return true;
	}

	internal static bool AnyWorkloadRemoved(PolicyConfigBase updatedObject, PolicyConfigBase originalObject)
	{
		CalculateWorkloadDelta(updatedObject, originalObject, out var _, out var removedWorkloads);
		return removedWorkloads.HasValue;
	}
}
