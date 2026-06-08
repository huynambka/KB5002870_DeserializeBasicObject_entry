using System;
using System.Collections;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class Problem
{
	[Flags]
	internal enum MessageLevels
	{
		None = 0,
		CriticalError = 1,
		Error = 2,
		CriticalWarning = 4,
		Warning = 8,
		Information = 0x10
	}

	internal sealed class ProblemResolution
	{
		private string _ruleName;

		private string[] _items;

		internal string RuleName => _ruleName;

		internal IList Items => _items;

		internal ProblemResolution(string ruleName, params string[] items)
		{
			_ruleName = ruleName;
			_items = items;
		}
	}

	private MessageLevels _messageLevel;

	private string _sourceFile;

	private ProblemResolution _resolution;

	internal MessageLevels MessageLevel
	{
		get
		{
			return _messageLevel;
		}
		set
		{
			_messageLevel = value;
		}
	}

	internal string SourceFile
	{
		get
		{
			return _sourceFile;
		}
		set
		{
			_sourceFile = value;
		}
	}

	internal ProblemResolution Resolution => _resolution;

	internal Problem(string ruleName, params string[] items)
	{
		_resolution = new ProblemResolution(ruleName, items);
	}
}
