using System;
using System.Diagnostics;

namespace AngleSharp;

[DebuggerStepThrough]
public class TextView
{
	private readonly TextRange _range;

	private readonly TextSource _source;

	public TextRange Range => _range;

	public string Text
	{
		get
		{
			int num = Math.Max(_range.Start.Position - 1, 0);
			int num2 = _range.End.Position + 1 - _range.Start.Position;
			string text = _source.Text;
			if (num + num2 > text.Length)
			{
				num2 = text.Length - num;
			}
			return text.Substring(num, num2);
		}
	}

	internal TextView(TextRange range, TextSource source)
	{
		_range = range;
		_source = source;
	}
}
