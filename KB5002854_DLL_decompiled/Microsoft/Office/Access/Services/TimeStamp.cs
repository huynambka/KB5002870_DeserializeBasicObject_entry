using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services;

[Serializable]
internal sealed class TimeStamp : ISerializable
{
	private const string AbsoluteTimeStampSerializationFieldName = "AbsoluteTimeStamp";

	private uint m_tickCount;

	private bool m_stamped;

	internal bool Stamped => m_stamped;

	public TimeStamp()
		: this(stamp: false)
	{
	}

	public TimeStamp(bool stamp)
	{
		if (stamp)
		{
			Stamp();
		}
	}

	internal TimeStamp(SerializationInfo info, StreamingContext context)
	{
		try
		{
			DateTime value = (DateTime)info.GetValue("AbsoluteTimeStamp", typeof(DateTime));
			double totalMilliseconds = DateTime.UtcNow.Subtract(value).TotalMilliseconds;
			long num = (long)totalMilliseconds;
			if (num < 0)
			{
				num = 0L;
			}
			else if (num > int.MaxValue)
			{
				num = 2147483647L;
			}
			m_tickCount = SafeGetTickCount() - (uint)(int)num;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(77908u, UlsInformation.CalculationServer, ULSTraceLevel.Medium, "TimeStamp.TimeStamp: Failed to deserialize. Exception={0}", ex);
			throw;
		}
	}

	public override string ToString()
	{
		uint num = SafeGetTimeDiff();
		return DateTime.UtcNow.Subtract(TimeSpan.FromMilliseconds(num)).ToLocalTime().ToString("MM/dd/yyyy HH:mm:ss.ffffff", CultureInfo.InvariantCulture);
	}

	public void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		ExceptionHelper.VerifyArgumentNonNull(info, "info");
		DateTime value = GetBootDateTime().Add(TimeSpan.FromMilliseconds(m_tickCount));
		info.AddValue("AbsoluteTimeStamp", value);
	}

	internal static TimeSpan GetSpanFromTicks(uint startMS, uint endMS)
	{
		uint num = endMS - startMS;
		return TimeSpan.FromTicks(num * 10000);
	}

	internal void Stamp()
	{
		m_tickCount = SafeGetTickCount();
		m_stamped = true;
	}

	internal bool HasExpired(int timeoutInSeconds)
	{
		if (timeoutInSeconds < 0)
		{
			return true;
		}
		if ((long)timeoutInSeconds > 4294967L)
		{
			return false;
		}
		uint num = (uint)(timeoutInSeconds * 1000);
		return SafeGetTimeDiff() > num;
	}

	internal bool HasExpiredMs(int timeoutInMilliseconds)
	{
		if (timeoutInMilliseconds < 0)
		{
			return true;
		}
		return SafeGetTimeDiff() > (uint)timeoutInMilliseconds;
	}

	internal TimeSpan GetAge()
	{
		uint num = SafeGetTimeDiff();
		return TimeSpan.FromMilliseconds(num);
	}

	internal TimeStamp Clone()
	{
		TimeStamp timeStamp = new TimeStamp();
		timeStamp.m_tickCount = m_tickCount;
		return timeStamp;
	}

	private static uint SafeGetTickCount()
	{
		return (uint)Environment.TickCount;
	}

	private static DateTime GetBootDateTime()
	{
		return DateTime.UtcNow.Subtract(TimeSpan.FromMilliseconds(SafeGetTickCount()));
	}

	private uint SafeGetTimeDiff(uint now)
	{
		return now - m_tickCount;
	}

	private uint SafeGetTimeDiff()
	{
		uint now = SafeGetTickCount();
		return SafeGetTimeDiff(now);
	}
}
