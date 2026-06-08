using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.CompliancePolicy.Dar;

[DataContract]
[KnownType(typeof(RunningTasksResourceUsage))]
[KnownType(typeof(TimeResourceUsage))]
public abstract class ResourceUsage
{
	public static readonly double RealTimeRechargeRate = TimeSpan.FromMinutes(1.0).TotalMilliseconds;

	private static double msecPerMin = TimeSpan.FromMinutes(1.0).TotalMilliseconds;

	private static double rechargeResolution = TimeSpan.FromSeconds(0.5).TotalMilliseconds;

	private double currentBalance;

	private object sync = new object();

	[DataMember]
	public virtual double CurrentBalance
	{
		get
		{
			return GetBalance();
		}
		set
		{
			currentBalance = value;
		}
	}

	[DataMember]
	public virtual double RechargeRate { get; set; }

	[DataMember]
	public virtual double MaximumBalance { get; set; }

	[DataMember(IsRequired = false, EmitDefaultValue = false)]
	public virtual DateTime LastUpdateTimeUtc { get; set; }

	public virtual bool IsAvailableForEnqueue
	{
		get
		{
			if (MaximumBalance != 0.0)
			{
				return CurrentBalance > 0.0;
			}
			return true;
		}
	}

	public virtual bool IsAvailableForExecution
	{
		get
		{
			if (MaximumBalance != 0.0)
			{
				return CurrentBalance > 0.0;
			}
			return true;
		}
	}

	protected virtual double RechargeResolution => rechargeResolution;

	public virtual bool RecordResourceUsage(DarTask task)
	{
		double taskMeteringLevelChange = GetTaskMeteringLevelChange(task);
		if (taskMeteringLevelChange != 0.0)
		{
			Charge(taskMeteringLevelChange);
			return true;
		}
		return false;
	}

	protected virtual double GetBalance()
	{
		if ((DateTime.UtcNow - LastUpdateTimeUtc).TotalMilliseconds > RechargeResolution && RechargeRate > 0.0)
		{
			lock (sync)
			{
				DateTime utcNow = DateTime.UtcNow;
				double num = currentBalance;
				double totalMilliseconds = (utcNow - LastUpdateTimeUtc).TotalMilliseconds;
				double num2 = totalMilliseconds * (RechargeRate / msecPerMin);
				double num3 = Math.Min(MaximumBalance, num + num2);
				currentBalance = num3;
				LastUpdateTimeUtc = utcNow;
			}
		}
		return currentBalance;
	}

	protected virtual void Charge(double charge)
	{
		lock (sync)
		{
			currentBalance = CurrentBalance - charge;
		}
	}

	protected abstract double GetTaskMeteringLevelChange(DarTask task);
}
