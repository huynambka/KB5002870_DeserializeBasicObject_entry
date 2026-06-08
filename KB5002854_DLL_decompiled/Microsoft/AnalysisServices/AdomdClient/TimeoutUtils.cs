using System;
using System.Diagnostics;

namespace Microsoft.AnalysisServices.AdomdClient;

internal class TimeoutUtils
{
	internal delegate bool OnTimoutAction();

	internal class TimeLeft
	{
		private int timeMs;

		internal bool Infinite { get; set; }

		internal int TimeMs
		{
			get
			{
				return timeMs;
			}
			set
			{
				if (!Infinite)
				{
					timeMs = value;
				}
			}
		}

		internal int TimeSec => timeMs / 1000;

		private TimeLeft(int timeMs)
		{
			if (timeMs == 0)
			{
				Infinite = true;
			}
			TimeMs = timeMs;
		}

		internal static TimeLeft FromMs(int timeMs)
		{
			return new TimeLeft(timeMs);
		}

		internal static TimeLeft FromSeconds(int timeSec)
		{
			return new TimeLeft(timeSec * 1000);
		}
	}

	internal class TimeRestrictedMonitor : IDisposable
	{
		private TimeLeft timeLeft;

		private Stopwatch watch;

		private OnTimoutAction timoutAction;

		internal TimeRestrictedMonitor(TimeLeft timeLeft, OnTimoutAction timoutAction)
		{
			this.timeLeft = timeLeft;
			this.timoutAction = timoutAction;
			if (!timeLeft.Infinite && timeLeft.TimeMs < 0)
			{
				timoutAction();
			}
			watch = Stopwatch.StartNew();
		}

		public void Dispose()
		{
			watch.Stop();
			timeLeft.TimeMs -= (int)watch.ElapsedMilliseconds;
			if (!timeLeft.Infinite && timeLeft.TimeMs < 0)
			{
				timoutAction();
			}
		}
	}
}
