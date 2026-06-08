using System;

namespace Microsoft.SharePoint.Upgrade;

internal class SPChronoMeter
{
	internal enum Resolution
	{
		Max = int.MaxValue,
		Milliseconds = 0,
		Seconds = 1,
		Minutes = 2,
		Hours = 3
	}

	private Resolution m_resolution;

	private DateTime m_dtStart;

	private DateTime m_dtStop;

	private bool m_bStopped;

	internal TimeSpan Elapsed
	{
		get
		{
			TimeSpan timeSpan = (m_bStopped ? m_dtStop : DateTime.Now).Subtract(m_dtStart);
			return m_resolution switch
			{
				Resolution.Max => timeSpan, 
				Resolution.Milliseconds => TimeSpan.FromMilliseconds((long)timeSpan.TotalMilliseconds), 
				Resolution.Seconds => TimeSpan.FromSeconds((long)timeSpan.TotalSeconds), 
				Resolution.Minutes => TimeSpan.FromMinutes((long)timeSpan.TotalMinutes), 
				Resolution.Hours => TimeSpan.FromHours((long)timeSpan.TotalHours), 
				_ => throw new InvalidOperationException(), 
			};
		}
	}

	internal SPChronoMeter()
		: this(Resolution.Max)
	{
	}

	internal SPChronoMeter(Resolution res)
	{
		m_resolution = res;
		Start();
	}

	internal void Start()
	{
		m_bStopped = false;
		m_dtStart = DateTime.Now;
	}

	internal void Stop()
	{
		m_bStopped = true;
		m_dtStop = DateTime.Now;
	}
}
