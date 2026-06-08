using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPResourceTally
{
	private SpinLock m_spinlock;

	private int m_value;

	private int m_nonLocalValue;

	private int m_sumOldValues;

	private int[] m_oldValues;

	private long m_timerValueAtLastRoll;

	private SPResourceTallySettings m_settings;

	internal int Value => Charge(0);

	private int NonLocalValue => m_nonLocalValue;

	internal int Remaining => Limit - (Value + NonLocalValue);

	internal SPLongTickTimer Timer => m_settings.Timer;

	internal SPResourceKind ResourceKind => m_settings.ResourceKind;

	internal int LogLimit => m_settings.LogLimit;

	internal int Limit => m_settings.Limit;

	internal SPResourceTallyType ResourceTallyType => m_settings.ResourceTallyType;

	internal Dictionary<string, SPResourceThrottlingThresholds> CustomThrottlingLimits => m_settings.CustomThrottlingLimits;

	internal SPResourceTally(SPResourceTallySettings settings, int slots)
	{
		m_settings = settings;
		m_spinlock = new SpinLock(enableThreadOwnerTracking: false);
		m_value = 0;
		m_nonLocalValue = 0;
		m_sumOldValues = 0;
		m_oldValues = new int[slots];
		m_timerValueAtLastRoll = Timer.Value;
		if (m_settings.DistributedCache != null)
		{
			m_timerValueAtLastRoll--;
		}
	}

	internal int Charge(int delta)
	{
		int num = Interlocked.Add(ref m_value, delta);
		if (delta > 0)
		{
			int num2 = num - delta;
			ULS.SendTraceTag(1394694u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) value is {3} + {4} = {5}, non-local value is {6}", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode(), delta, num2, num, NonLocalValue);
			LogThresholdViolations(num, num2);
		}
		return num;
	}

	private void LogThresholdViolations(int newValue, int oldValue)
	{
		if (CustomThrottlingLimits != null)
		{
			foreach (string key in CustomThrottlingLimits.Keys)
			{
				SPResourceThrottlingThresholds sPResourceThrottlingThresholds = CustomThrottlingLimits[key];
				int warningThreshold = sPResourceThrottlingThresholds.WarningThreshold;
				int throttlingThreshold = sPResourceThrottlingThresholds.ThrottlingThreshold;
				LogOnExceedingValue(newValue, oldValue, warningThreshold, throttlingThreshold, key);
			}
		}
		LogOnExceedingValue(newValue, oldValue, LogLimit, Limit);
	}

	private void LogOnExceedingValue(int newValue, int oldValue, int warningLevel, int throttlingLevel, string customThrottleCategory = null)
	{
		int nonLocalValue = NonLocalValue;
		if (newValue + nonLocalValue >= warningLevel && warningLevel > oldValue + nonLocalValue)
		{
			SPResourceTallyLog sPResourceTallyLog = new SPResourceTallyLog(ResourceTallyType.ToString(), ResourceTallyType.GetCurrentIdentity(), ResourceKind.ToString(), warningLevel, throttlingLevel, newValue, nonLocalValue, newValue + nonLocalValue, "Exceed Log Limit");
			sPResourceTallyLog.WriteLog();
			string text = ((customThrottleCategory == null) ? string.Empty : $" for custom throttling category {customThrottleCategory}");
			ULS.SendTraceTag(1394695u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTally({0}|{1}|{2}) value of ({3} + {4}) exceeded {5}{6}", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode(), newValue, nonLocalValue, warningLevel, text);
		}
	}

	internal void Check(int value, string customThrottleCategory = null)
	{
		Roll();
		GetThresholds(customThrottleCategory, out var throttleThreshold, out var loggingThreshold);
		int num = throttleThreshold - (Value + NonLocalValue);
		if (value > num)
		{
			SPResourceTallyLog sPResourceTallyLog = new SPResourceTallyLog(ResourceTallyType.ToString(), ResourceTallyType.GetCurrentIdentity(), ResourceKind.ToString(), loggingThreshold, throttleThreshold, Value, NonLocalValue, value + (Value + NonLocalValue), "Request Throttled");
			sPResourceTallyLog.WriteLog();
			ULS.SendTraceTag(1394696u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTally({0}|{1}|{2}) value {3} + ({4} + {5}) > {6}", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode(), value, Value, NonLocalValue, throttleThreshold);
			throw new SPResourceBudgetExceededException(ResourceTallyType, ResourceKind, throttleThreshold, Value + NonLocalValue, m_settings.DistributedCache != null);
		}
	}

	internal SPResourceTallySnapshot CheckButDoNotThrow(int value, string customThrottleCategory = null)
	{
		Roll();
		GetThresholds(customThrottleCategory, out var throttleThreshold, out var loggingThreshold);
		int num = throttleThreshold - (Value + NonLocalValue);
		if (value > num)
		{
			SPResourceTallyLog sPResourceTallyLog = new SPResourceTallyLog(ResourceTallyType.ToString(), ResourceTallyType.GetCurrentIdentity(), ResourceKind.ToString(), loggingThreshold, throttleThreshold, Value, NonLocalValue, value + (Value + NonLocalValue), "Request Throttled");
			sPResourceTallyLog.WriteLog();
			ULS.SendTraceTag(34939616u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTally({0}|{1}|{2}) value {3} + ({4} + {5}) > {6}", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode(), value, Value, NonLocalValue, throttleThreshold);
			return new SPResourceTallySnapshot(ResourceTallyType, ResourceKind, throttleThreshold, Value + NonLocalValue, m_settings.DistributedCache != null);
		}
		return null;
	}

	private void GetThresholds(string customThrottleCategory, out int throttleThreshold, out int loggingThreshold)
	{
		throttleThreshold = Limit;
		loggingThreshold = LogLimit;
		if (CustomThrottlingLimits != null && customThrottleCategory != null && CustomThrottlingLimits.ContainsKey(customThrottleCategory))
		{
			throttleThreshold = CustomThrottlingLimits[customThrottleCategory].WarningThreshold;
			loggingThreshold = CustomThrottlingLimits[customThrottleCategory].ThrottlingThreshold;
		}
	}

	internal float AverageValue(long ticks)
	{
		return (float)Value * (float)ticks / (float)Timer.TicksSinceValue(m_timerValueAtLastRoll - m_oldValues.Length);
	}

	internal void Roll()
	{
		if (Timer.Value <= m_timerValueAtLastRoll)
		{
			return;
		}
		bool lockTaken = false;
		try
		{
			m_spinlock.TryEnter(TimeSpan.Zero, ref lockTaken);
			if (lockTaken)
			{
				ULS.SendTraceTag(1394697u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) Thread entered spinlock", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode());
				long value = Timer.Value;
				int value2 = Value;
				int num = value2 - m_sumOldValues;
				int num2 = (int)(m_timerValueAtLastRoll % m_oldValues.Length);
				int num3 = 0;
				long num4 = m_timerValueAtLastRoll + 1;
				while (m_timerValueAtLastRoll < value)
				{
					m_timerValueAtLastRoll++;
					ULS.SendTraceTag(1394699u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) Zeroing slot {3}; adding back {4}", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode(), m_timerValueAtLastRoll - m_oldValues.Length, m_oldValues[num2]);
					Interlocked.Add(ref m_value, -m_oldValues[num2]);
					m_sumOldValues -= m_oldValues[num2];
					num3 += m_oldValues[num2];
					if (m_timerValueAtLastRoll == num4)
					{
						m_oldValues[num2] = num;
						m_sumOldValues += num;
						ULS.SendTraceTag(1394700u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) Recording slot {3} with value {4}", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode(), m_timerValueAtLastRoll - m_oldValues.Length, num);
					}
					else
					{
						m_oldValues[num2] = 0;
					}
					num2 = ((num2 < m_oldValues.Length - 1) ? (num2 + 1) : 0);
				}
				if (m_settings.DistributedCache != null)
				{
					m_settings.DistributedCache.PostLocalTally(m_value);
					ULS.SendTraceTag(5904073u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) posted local value {3}", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode(), m_value);
					m_nonLocalValue = m_settings.DistributedCache.FetchNonLocalTally();
					ULS.SendTraceTag(5904074u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) fetched non-local value {3}", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode(), m_nonLocalValue);
				}
				if (value2 + m_nonLocalValue - num3 >= LogLimit)
				{
					SPResourceTallyLog sPResourceTallyLog = new SPResourceTallyLog(ResourceTallyType.ToString(), ResourceTallyType.GetCurrentIdentity(), ResourceKind.ToString(), LogLimit, Limit, value2 - num3, m_nonLocalValue, value2 + m_nonLocalValue - num3, "Still Above Log Limit");
					sPResourceTallyLog.WriteLog();
					ULS.SendTraceTag(2155205u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "SPResourceTally({0}|{1}|{2}) recrediting {3} to original value of ({4} + {5}) still exceeds {6}", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode(), num3, value2, m_nonLocalValue, LogLimit);
				}
			}
			else
			{
				ULS.SendTraceTag(1394701u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) Thread failed to enter spinlock", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode());
			}
		}
		finally
		{
			if (lockTaken)
			{
				m_spinlock.Exit();
				ULS.SendTraceTag(1394702u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.VerboseEx, "SPResourceTally({0}|{1}|{2}) Thread exited spinlock", ResourceTallyType.ToString(), ResourceKind.ToString(), GetHashCode());
			}
		}
	}
}
