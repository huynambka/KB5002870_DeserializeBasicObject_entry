using System;

namespace AzureJobs.Backoff;

public class ExponentialBackoff : IBackoff
{
	private const double m_multiplier = 2.0;

	private readonly TimeSpan m_maximumCooldown;

	private readonly TimeSpan m_minimumCooldown;

	public TimeSpan Cooldown { get; private set; }

	public ExponentialBackoff(TimeSpan max, TimeSpan min)
	{
		m_maximumCooldown = max;
		m_minimumCooldown = min;
		Cooldown = min;
	}

	public void RecordWork(bool status)
	{
		checked
		{
			if (Cooldown.TotalMilliseconds == 0.0)
			{
				Cooldown = new TimeSpan(0, 0, 0, 0, 2);
			}
			else if (status)
			{
				Cooldown = new TimeSpan(0, 0, 0, 0, (int)Math.Max(m_minimumCooldown.TotalMilliseconds, Cooldown.TotalMilliseconds / 2.0));
			}
			else
			{
				Cooldown = new TimeSpan(0, 0, 0, 0, (int)Math.Min(m_maximumCooldown.TotalMilliseconds, Cooldown.TotalMilliseconds * 2.0));
			}
		}
	}
}
