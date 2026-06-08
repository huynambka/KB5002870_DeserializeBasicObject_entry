using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;

namespace Cobalt.ProgressReporting;

public class ConsoleProgressWriter : ProgressWriter
{
	private const string Rotator = "|/-\\";

	private int _percent;

	private bool _consoleDoesNotSupportStatus;

	private int _lastWrittenStatusLength;

	private int _rotatorIndex;

	private readonly Stopwatch _lastTickle = new Stopwatch();

	private int _lastTick;

	public override void OnNameSet(string name)
	{
	}

	public override void OnActivityChange(string activity)
	{
	}

	public override void OnWorkDoneChange(IWorkValue value)
	{
	}

	public override void OnDone()
	{
		base.OnDone();
		ClearStatus();
	}

	public override void WriteLine(string line, int level)
	{
		ClearStatus();
		Console.Write(LineWriter.Tabs.GetTabString(level));
		Console.WriteLine(line);
		UpdateStatus(level);
	}

	public override void WriteLine(string line)
	{
		WriteLine(line, 0);
	}

	public override void SetStatus(uint percent, int level)
	{
		_percent = checked((int)percent);
		UpdateStatus(level);
	}

	public override void Tickle(int level)
	{
		if (_lastTick == 0 || Environment.TickCount > checked(_lastTick + 200))
		{
			UpdateStatus(level);
			_lastTick = Environment.TickCount;
		}
	}

	private void UpdateStatus(int level)
	{
		bool flag;
		checked
		{
			if (!_lastTickle.IsRunning || _lastTickle.ElapsedMilliseconds > 100)
			{
				_rotatorIndex++;
				_lastTickle.Restart();
			}
			flag = _percent > 0;
		}
		string line = string.Format(CultureInfo.InvariantCulture, "[{0}{1}]", new object[2]
		{
			flag ? $"{_percent}% " : "",
			"|/-\\"[_rotatorIndex % "|/-\\".Length]
		});
		WriteStatusString(line, level);
	}

	private void WriteStatusString(string line, int level)
	{
		if (_consoleDoesNotSupportStatus)
		{
			return;
		}
		checked
		{
			try
			{
				string text = LineWriter.Tabs.GetTabString(level) + line;
				text = text.Substring(0, Math.Min(text.Length, Console.WindowWidth - 1));
				Console.CursorLeft = 0;
				Console.Write(text);
				if (text.Length < _lastWrittenStatusLength)
				{
					Console.Write(new string(' ', _lastWrittenStatusLength - text.Length));
				}
				_lastWrittenStatusLength = text.Length;
			}
			catch (IOException)
			{
				_consoleDoesNotSupportStatus = true;
				_lastWrittenStatusLength = 0;
			}
		}
	}

	private void ClearStatus()
	{
		if (_lastWrittenStatusLength > 0)
		{
			Console.CursorLeft = 0;
			Console.Write(new string(' ', _lastWrittenStatusLength));
			Console.CursorLeft = 0;
			_lastWrittenStatusLength = 0;
		}
	}
}
