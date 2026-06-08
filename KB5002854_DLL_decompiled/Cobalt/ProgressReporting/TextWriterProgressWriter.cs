using System.IO;

namespace Cobalt.ProgressReporting;

public class TextWriterProgressWriter : ProgressWriter
{
	private readonly TextWriter _textWriter;

	public TextWriterProgressWriter(TextWriter textWriter)
	{
		_textWriter = textWriter;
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
		if (_textWriter != null)
		{
			_textWriter.Write(LineWriter.Tabs.GetTabString(level));
			_textWriter.WriteLine(line);
		}
	}

	public override void WriteLine(string line)
	{
		if (_textWriter != null)
		{
			_textWriter.WriteLine(line);
		}
	}

	public override void SetStatus(uint percent, int level)
	{
	}

	public override void Tickle(int level)
	{
	}
}
