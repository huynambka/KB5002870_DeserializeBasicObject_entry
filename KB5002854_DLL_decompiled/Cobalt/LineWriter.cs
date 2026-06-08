using System;
using System.Collections.Generic;
using Cobalt.Base.Diagnostics;

namespace Cobalt;

public abstract class LineWriter
{
	public static class Tabs
	{
		private const int MaxTabs = 50;

		private static readonly string[] TabStrings = new string[50];

		public static string GetTabString(int tabCount)
		{
			if (tabCount <= 0)
			{
				return "";
			}
			tabCount = Math.Min(tabCount, 49);
			if (TabStrings[tabCount] == null)
			{
				TabStrings[tabCount] = new string(' ', checked(tabCount * 4));
			}
			return TabStrings[tabCount];
		}
	}

	private class NullImpl : LineWriter
	{
		public override void WriteLine(string line)
		{
		}
	}

	private class ToDelegateImpl : LineWriter
	{
		private readonly Action<string> _outputFunc;

		public ToDelegateImpl(Action<string> outputFunc)
		{
			if (outputFunc == null)
			{
				throw new ArgumentNullException();
			}
			_outputFunc = outputFunc;
		}

		public override void WriteLine(string line)
		{
			_outputFunc(line);
		}
	}

	public static readonly LineWriter Null = new NullImpl();

	private static readonly ObjectTextFormatter.Settings FormatterSettings = new ObjectTextFormatter.Settings();

	public abstract void WriteLine(string line);

	public void WriteLine()
	{
		WriteLine(string.Empty);
	}

	public void WriteTabbedLine(int tabs, string line)
	{
		WriteLineFormat("{0}{1}", Tabs.GetTabString(tabs), line);
	}

	public void WriteLineFormat(string format, params object[] args)
	{
		WriteLine(string.Format(format, args));
	}

	public void WriteObject(string summaryMessage, object obj)
	{
		ObjectTextFormatter objectTextFormatter = ObjectTextFormatter.Get(obj, FormatterSettings);
		int i = 0;
		string text = null;
		using (IEnumerator<string> enumerator = objectTextFormatter.GetEnumerator())
		{
			for (; enumerator.MoveNext(); i = checked(i + 1))
			{
				string current = enumerator.Current;
				switch (i)
				{
				case 0:
					text = current;
					continue;
				case 1:
					WriteLine(summaryMessage);
					WriteTabbedLine(1, text);
					text = null;
					break;
				}
				WriteTabbedLine(1, current);
			}
		}
		switch (i)
		{
		case 0:
			WriteLineFormat("{0} : Empty", summaryMessage);
			break;
		case 1:
			WriteLineFormat("{0} : {1}", summaryMessage, text);
			break;
		}
	}

	public static LineWriter Create(Action<string> outputFunc)
	{
		return new ToDelegateImpl(outputFunc);
	}
}
