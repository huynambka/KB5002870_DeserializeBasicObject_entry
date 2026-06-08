namespace Cobalt.ProgressReporting;

public abstract class ProgressWriter
{
	private class LineWriterImpl : LineWriter
	{
		private readonly ProgressWriter _progressWriter;

		private readonly int _level;

		public LineWriterImpl(ProgressWriter progressWriter, int level)
		{
			_progressWriter = progressWriter;
			_level = level;
		}

		public override void WriteLine(string line)
		{
			_progressWriter.WriteLine(line, _level);
		}
	}

	public abstract void OnNameSet(string name);

	public abstract void OnActivityChange(string activity);

	public abstract void OnWorkDoneChange(IWorkValue value);

	public virtual void OnDone()
	{
	}

	public virtual void WriteLine(string line, int level)
	{
		WriteLine(LineWriter.Tabs.GetTabString(level) + line);
	}

	public abstract void WriteLine(string line);

	public abstract void SetStatus(uint percent, int level);

	public abstract void Tickle(int level);

	public LineWriter GetTextWriter(int level)
	{
		return new LineWriterImpl(this, level);
	}
}
