using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Xml;

namespace Microsoft.SharePoint.Client;

public sealed class JsonWriter : IDisposable
{
	private enum ScopeType
	{
		Array,
		Object
	}

	private sealed class Scope
	{
		private int _objectCount;

		private ScopeType _type;

		public int ObjectCount
		{
			get
			{
				return _objectCount;
			}
			set
			{
				_objectCount = value;
			}
		}

		public ScopeType Type => _type;

		public Scope(ScopeType type)
		{
			_type = type;
		}
	}

	private sealed class Snapshot
	{
		private Stack<Scope> _scopes;

		public Stack<Scope> Scopes => _scopes;

		public Snapshot(Stack<Scope> scopes)
		{
			_scopes = scopes;
		}
	}

	internal static readonly long MinDateTimeTicks = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Ticks;

	internal static readonly DateTime MinDate = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	private IndentedTextWriter _writer;

	private Stack<Scope> _scopes;

	public JsonWriter(TextWriter writer)
		: this(writer, minimizeWhitespace: true)
	{
	}

	public JsonWriter(TextWriter writer, bool minimizeWhitespace)
	{
		_writer = new IndentedTextWriter(writer, minimizeWhitespace);
		_scopes = new Stack<Scope>();
	}

	public void EndScope()
	{
		if (_scopes.Count == 0)
		{
			throw new InvalidOperationException();
		}
		_writer.WriteLine();
		_writer.Indent--;
		Scope scope = _scopes.Pop();
		if (scope.Type == ScopeType.Array)
		{
			_writer.Write("]");
		}
		else
		{
			_writer.Write("}");
		}
	}

	internal static string EscapeJScriptString(string s)
	{
		if (string.IsNullOrEmpty(s))
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = null;
		int startIndex = 0;
		int num = 0;
		for (int i = 0; i < s.Length; i++)
		{
			char c = s[i];
			if (c == '\r' || c == '\t' || c == '"' || c == '/' || c == '\\' || c < ' ' || c > '\u007f')
			{
				if (stringBuilder == null)
				{
					stringBuilder = new StringBuilder(s.Length + 6);
				}
				if (num > 0)
				{
					stringBuilder.Append(s, startIndex, num);
				}
				startIndex = i + 1;
				num = 0;
			}
			switch (c)
			{
			case '\r':
				stringBuilder.Append("\\r");
				continue;
			case '\t':
				stringBuilder.Append("\\t");
				continue;
			case '"':
				stringBuilder.Append("\\\"");
				continue;
			case '\\':
				stringBuilder.Append("\\\\");
				continue;
			case '\n':
				stringBuilder.Append("\\n");
				continue;
			case '/':
				stringBuilder.Append("\\u002f");
				continue;
			}
			if (c < ' ' || c > '\u007f')
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "\\u{0:x4}", new object[1] { (int)c });
			}
			else
			{
				num++;
			}
		}
		string result = s;
		if (stringBuilder != null)
		{
			if (num > 0)
			{
				stringBuilder.Append(s, startIndex, num);
			}
			result = stringBuilder.ToString();
		}
		return result;
	}

	public void StartArrayScope()
	{
		StartScope(ScopeType.Array);
	}

	public void StartObjectScope()
	{
		StartScope(ScopeType.Object);
	}

	private void StartScope(ScopeType type)
	{
		if (_scopes.Count != 0)
		{
			Scope scope = _scopes.Peek();
			if (scope.Type == ScopeType.Array && scope.ObjectCount != 0)
			{
				_writer.Write(",");
			}
			scope.ObjectCount++;
		}
		Scope item = new Scope(type);
		_scopes.Push(item);
		if (type == ScopeType.Array)
		{
			_writer.Write("[");
		}
		else
		{
			_writer.Write("{");
		}
		_writer.Indent++;
		_writer.WriteLine();
	}

	public void WriteName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			throw new ArgumentNullException("name");
		}
		if (_scopes.Count == 0)
		{
			throw new InvalidOperationException();
		}
		if (_scopes.Peek().Type != ScopeType.Object)
		{
			throw new InvalidOperationException();
		}
		Scope scope = _scopes.Peek();
		if (scope.Type == ScopeType.Object)
		{
			if (scope.ObjectCount != 0)
			{
				_writer.Write(",");
			}
			scope.ObjectCount++;
		}
		_writer.Write('"');
		_writer.Write(EscapeJScriptString(name));
		_writer.Write("\":");
	}

	private void WriteCore(string text, bool quotes)
	{
		if (_scopes.Count != 0)
		{
			Scope scope = _scopes.Peek();
			if (scope.Type == ScopeType.Array)
			{
				if (scope.ObjectCount != 0)
				{
					_writer.Write(",");
				}
				scope.ObjectCount++;
			}
		}
		if (quotes)
		{
			_writer.Write('"');
		}
		_writer.Write(text);
		if (quotes)
		{
			_writer.Write('"');
		}
	}

	public void WriteRawValue(string text)
	{
		WriteCore(text, quotes: false);
	}

	public void WriteNullValue()
	{
		WriteCore("null", quotes: false);
	}

	public void WriteValue(bool value)
	{
		WriteCore(value ? "true" : "false", quotes: false);
	}

	public void WriteValue(byte value)
	{
		WriteCore(value.ToString(CultureInfo.InvariantCulture), quotes: false);
	}

	public void WriteValue(char value)
	{
		WriteValue(value.ToString());
	}

	public void WriteValue(int value)
	{
		WriteCore(value.ToString(CultureInfo.InvariantCulture), quotes: false);
	}

	public void WriteValue(uint value)
	{
		WriteCore(value.ToString(CultureInfo.InvariantCulture), quotes: false);
	}

	public void WriteValue(long value)
	{
		WriteCore(value.ToString(CultureInfo.InvariantCulture), quotes: false);
	}

	public void WriteValue(ulong value)
	{
		WriteCore(value.ToString(CultureInfo.InvariantCulture), quotes: false);
	}

	public void WriteValue(float value)
	{
		WriteCore(value.ToString(CultureInfo.InvariantCulture), quotes: false);
	}

	public void WriteValue(double value)
	{
		WriteCore(value.ToString(CultureInfo.InvariantCulture), quotes: false);
	}

	public void WriteValue(decimal value)
	{
		WriteCore(value.ToString(CultureInfo.InvariantCulture), quotes: true);
	}

	public void WriteValue(TimeSpan value)
	{
		WriteCore(XmlConvert.ToString(value), quotes: true);
	}

	public void WriteValue(Enum value)
	{
		Type underlyingType = Enum.GetUnderlyingType(value.GetType());
		object obj = Convert.ChangeType(value, underlyingType);
		WriteCore(Convert.ToString(obj, CultureInfo.InvariantCulture), quotes: false);
	}

	public void WriteValue(DateTime dateTime)
	{
		if (dateTime.Kind == DateTimeKind.Utc)
		{
			WriteCore("\"\\/Date(" + ((dateTime.Ticks - MinDateTimeTicks) / 10000).ToString(CultureInfo.InvariantCulture) + ")\\/\"", quotes: false);
		}
		else if (dateTime.Kind == DateTimeKind.Local)
		{
			TimeSpan utcOffset = TimeZone.CurrentTimeZone.GetUtcOffset(dateTime);
			long num = (dateTime.ToUniversalTime().Ticks - MinDateTimeTicks) / 10000;
			string text = string.Format(CultureInfo.InvariantCulture, "\"\\/Date({0}{1}{2:00}{3:00})\\/\"", num, (utcOffset.Ticks > 0) ? "+" : "-", Math.Abs(utcOffset.Hours), Math.Abs(utcOffset.Minutes));
			WriteCore(text, quotes: false);
		}
		else
		{
			string text2 = string.Format(CultureInfo.InvariantCulture, "\"\\/Date({0},{1},{2},{3},{4},{5},{6})\\/\"", dateTime.Year, dateTime.Month - 1, dateTime.Day, dateTime.Hour, dateTime.Minute, dateTime.Second, dateTime.Millisecond);
			WriteCore(text2, quotes: false);
		}
	}

	public void WriteValue(string s)
	{
		if (s == null)
		{
			WriteCore("null", quotes: false);
		}
		else
		{
			WriteCore(EscapeJScriptString(s), quotes: true);
		}
	}

	public void WriteValue(Guid guid)
	{
		WriteCore("\"\\/Guid(" + guid.ToString("D") + ")\\/\"", quotes: false);
	}

	public void WriteValue(byte[] bytes)
	{
		if (bytes == null)
		{
			WriteCore("null", quotes: false);
			return;
		}
		string text = Convert.ToBase64String(bytes);
		text = text.Replace("/", "\\u002f");
		WriteCore("\"\\/Base64Binary(" + text + ")\\/\"", quotes: false);
	}

	public void WriteValue(string[] items)
	{
		if (items == null || items.Length == 0)
		{
			WriteCore("[]", quotes: false);
			return;
		}
		StartArrayScope();
		foreach (string s in items)
		{
			WriteValue(s);
		}
		EndScope();
	}

	public void WriteValue(StringCollection items)
	{
		if (items == null || items.Count == 0)
		{
			WriteCore("[]", quotes: false);
			return;
		}
		StartArrayScope();
		StringEnumerator enumerator = items.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				WriteValue(current);
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		EndScope();
	}

	public void WriteAttachmentStreamLink(string streamId)
	{
		if (string.IsNullOrEmpty(streamId))
		{
			throw new ArgumentNullException("streamId");
		}
		WriteCore("\"\\/Binary(" + HttpUtility.UrlEncode(streamId) + ")\\/\"", quotes: false);
	}

	public void Flush()
	{
		_writer.Flush();
	}

	public void Dispose()
	{
		if (_writer != null)
		{
			_writer.Dispose();
		}
	}

	internal object TakeSnapshot()
	{
		Stack<Scope> stack = new Stack<Scope>();
		Scope[] array = _scopes.ToArray();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			Scope scope = new Scope(array[num].Type);
			scope.ObjectCount = array[num].ObjectCount;
			stack.Push(scope);
		}
		return new Snapshot(stack);
	}

	internal void RestoreToSnapshot(object snapshot)
	{
		_scopes = ((Snapshot)snapshot).Scopes;
	}
}
