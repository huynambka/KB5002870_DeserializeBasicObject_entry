namespace Cobalt;

public abstract class LogConfig
{
	public abstract bool IsEnabled(ComponentId tag, Log.Level level);
}
