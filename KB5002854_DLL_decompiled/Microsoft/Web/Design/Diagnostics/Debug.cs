using System.Diagnostics;

namespace Microsoft.Web.Design.Diagnostics;

internal sealed class Debug
{
	internal static bool AutoFlush
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	internal static int IndentLevel
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal static int IndentSize
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal static TraceListenerCollection Listeners => null;

	private Debug()
	{
	}

	[Conditional("DEBUG")]
	internal static void Assert(bool condition)
	{
	}

	[Conditional("DEBUG")]
	internal static void Assert(bool condition, string message)
	{
	}

	[Conditional("DEBUG")]
	internal static void Assert(bool condition, string message, string detailMessage)
	{
	}

	[Conditional("DEBUG")]
	internal static void Close()
	{
	}

	[Conditional("DEBUG")]
	internal static void Fail(string message)
	{
	}

	[Conditional("DEBUG")]
	internal static void Fail(string message, string detailMessage)
	{
	}

	[Conditional("DEBUG")]
	internal static void Flush()
	{
	}

	[Conditional("DEBUG")]
	internal static void Indent()
	{
	}

	[Conditional("DEBUG")]
	internal static void Print(string format, object[] args)
	{
	}

	[Conditional("DEBUG")]
	internal static void Print(string message)
	{
	}

	[Conditional("DEBUG")]
	internal static void Unindent()
	{
	}

	[Conditional("DEBUG")]
	internal static void Write(string message)
	{
	}

	[Conditional("DEBUG")]
	internal static void Write(string message, string category)
	{
	}

	[Conditional("DEBUG")]
	internal static void Write(object value)
	{
	}

	[Conditional("DEBUG")]
	internal static void Write(object value, string category)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteIf(bool condition, string message)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteIf(bool condition, string message, string category)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteIf(bool condition, object value)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteIf(bool condition, object value, string category)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteLine(string message)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteLine(string message, string category)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteLine(object value)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteLine(object value, string category)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteLineIf(bool condition, string message)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteLineIf(bool condition, string message, string category)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteLineIf(bool condition, object value)
	{
	}

	[Conditional("DEBUG")]
	internal static void WriteLineIf(bool condition, object value, string category)
	{
	}
}
