using System;
using System.IO;
using Cobalt.Base.Diagnostics;

namespace Cobalt;

public static class DiagnosticDumpable
{
	public static string ToDiagnosticDumpString(this IDiagnosticDumpable diagnosticDumpable)
	{
		StringWriter stringWriter = new StringWriter();
		diagnosticDumpable.WriteDiagnosticDump(stringWriter);
		return stringWriter.ToString();
	}

	public static void WriteDiagnosticDump(this IDiagnosticDumpable diagnosticDumpable, TextWriter textWriter)
	{
		ObjectTextFormatter.Settings settings = new ObjectTextFormatter.Settings();
		settings.ObjectMapper = ObjectMapper;
		ObjectTextFormatter objectTextFormatter = ObjectTextFormatter.Get(diagnosticDumpable, settings);
		foreach (string item in objectTextFormatter)
		{
			textWriter.WriteLine(item.TrimEnd());
		}
	}

	private static Tuple<object, string> ObjectMapper(object obj)
	{
		string item = null;
		if (obj is IDiagnosticDumpable)
		{
			IDiagnosticDumpable diagnosticDumpable = (IDiagnosticDumpable)obj;
			item = diagnosticDumpable.DiagnosticDumpName.ToString();
			obj = diagnosticDumpable.ToDiagnosticDump();
		}
		return new Tuple<object, string>(obj, item);
	}
}
