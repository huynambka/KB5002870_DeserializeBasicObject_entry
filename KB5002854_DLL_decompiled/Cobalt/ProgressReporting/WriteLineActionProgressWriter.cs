using System;

namespace Cobalt.ProgressReporting;

public class WriteLineActionProgressWriter : ProgressWriter
{
	private readonly Action<string> _writeLine;

	public WriteLineActionProgressWriter(Action<string> writeLine)
	{
		if (writeLine == null)
		{
			throw new ArgumentNullException();
		}
		_writeLine = writeLine;
	}

	public override void OnNameSet(string name)
	{
	}

	public override void OnActivityChange(string activity)
	{
	}

	public override void OnWorkDoneChange(IWorkValue value)
	{
	}

	public override void WriteLine(string line, int level)
	{
		if (_writeLine != null)
		{
			_writeLine(LineWriter.Tabs.GetTabString(level) + line);
		}
	}

	public override void WriteLine(string line)
	{
		if (_writeLine != null)
		{
			_writeLine(line);
		}
	}

	public override void SetStatus(uint percent, int level)
	{
	}

	public override void Tickle(int level)
	{
	}
}
