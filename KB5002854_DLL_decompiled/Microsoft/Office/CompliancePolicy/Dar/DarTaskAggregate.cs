using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Microsoft.Office.CompliancePolicy.Dar;

public class DarTaskAggregate
{
	private ConcurrentDictionary<string, ResourceUsage> resourceUsages = new ConcurrentDictionary<string, ResourceUsage>();

	public string Id { get; set; }

	public string TaskType { get; set; }

	public bool Enabled { get; set; }

	public string ScopeId { get; set; }

	public int RetentionPeriod { get; set; }

	public int ExpirationInDays { get; set; }

	[EditorBrowsable(EditorBrowsableState.Never)]
	public virtual object WorkloadContext { get; set; }

	public int MaxRunningTasks
	{
		get
		{
			return (int)GetResourceUsageMaxBalance<RunningTasksResourceUsage>();
		}
		set
		{
			SetResourceUsage<RunningTasksResourceUsage>(value, 0.0);
		}
	}

	public int RunningTaskBalance => (int)GetResourceUsageBalance<RunningTasksResourceUsage>();

	public TimeSpan MaxRunningTime
	{
		get
		{
			return TimeSpan.FromMilliseconds(GetResourceUsageMaxBalance<TimeResourceUsage>());
		}
		set
		{
			SetResourceUsage<TimeResourceUsage>(value.TotalMilliseconds, ResourceUsage.RealTimeRechargeRate);
		}
	}

	public TimeSpan RunningTimeBalance => TimeSpan.FromMilliseconds(GetResourceUsageBalance<TimeResourceUsage>());

	public RecurrenceType RecurrenceType { get; set; }

	public RecurrenceFrequency RecurrenceFrequency { get; set; }

	public int RecurrenceInterval { get; set; }

	public string ResourceUsageData
	{
		get
		{
			return new List<ResourceUsage>(resourceUsages.Values).ToJson();
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				resourceUsages = new ConcurrentDictionary<string, ResourceUsage>(from res in JsonUtils.Deserialize<List<ResourceUsage>>(value)
					select new KeyValuePair<string, ResourceUsage>(res.GetType().Name, res));
			}
			else
			{
				resourceUsages = new ConcurrentDictionary<string, ResourceUsage>();
			}
		}
	}

	public DarTaskAggregate()
	{
		Id = Guid.NewGuid().ToString();
	}

	public List<ResourceUsage> GetThrottledResourcesForExecution()
	{
		return resourceUsages.Values.Where((ResourceUsage r) => !r.IsAvailableForExecution).ToList();
	}

	public List<ResourceUsage> GetThrottledResourcesForEnqueuing()
	{
		return resourceUsages.Values.Where((ResourceUsage r) => !r.IsAvailableForEnqueue).ToList();
	}

	public void RecordResourceUsage(DarTask task)
	{
		foreach (ResourceUsage value in resourceUsages.Values)
		{
			value.RecordResourceUsage(task);
		}
	}

	private double GetResourceUsageMaxBalance<T>() where T : ResourceUsage, new()
	{
		if (resourceUsages.TryGetValue(typeof(T).Name, out var value))
		{
			return value.MaximumBalance;
		}
		T val = new T();
		return val.MaximumBalance;
	}

	private double GetResourceUsageBalance<T>() where T : ResourceUsage, new()
	{
		if (resourceUsages.TryGetValue(typeof(T).Name, out var value))
		{
			return value.CurrentBalance;
		}
		T val = new T();
		return val.CurrentBalance;
	}

	private void SetResourceUsage<T>(double balance, double rechargeRate) where T : ResourceUsage, new()
	{
		if (balance == 0.0)
		{
			resourceUsages.TryRemove(typeof(T).Name, out var _);
			return;
		}
		resourceUsages.AddOrUpdate(typeof(T).Name, delegate
		{
			T result = new T();
			double maximumBalance = balance;
			result.MaximumBalance = maximumBalance;
			double currentBalance = balance;
			result.CurrentBalance = currentBalance;
			double rechargeRate2 = rechargeRate;
			result.RechargeRate = rechargeRate2;
			return result;
		}, delegate(string key, ResourceUsage val)
		{
			val.MaximumBalance = balance;
			val.RechargeRate = rechargeRate;
			return val;
		});
	}
}
