namespace Microsoft.PerformancePoint.Scorecards;

public abstract class TimeIntelligenceSettings
{
	private bool _enabled;

	public bool Enabled
	{
		get
		{
			return _enabled;
		}
		set
		{
			_enabled = value;
		}
	}

	public virtual void Validate()
	{
	}
}
