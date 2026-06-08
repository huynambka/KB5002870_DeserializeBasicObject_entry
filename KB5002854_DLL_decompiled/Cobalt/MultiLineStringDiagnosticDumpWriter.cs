using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cobalt.Base.Diagnostics;

namespace Cobalt;

public class MultiLineStringDiagnosticDumpWriter : DiagnosticDumpWriter
{
	private readonly List<object> _output;

	private readonly ObjectTextFormatter.Settings _formatterSettings;

	public MultiLineStringDiagnosticDumpWriter(ObjectTextFormatter.Settings formatterSettings = null)
	{
		_output = new List<object>();
		_formatterSettings = formatterSettings ?? new ObjectTextFormatter.Settings();
		_formatterSettings.ObjectMapper = ObjectMapper;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		ObjectTextFormatter objectTextFormatter = ObjectTextFormatter.Get(_output, _formatterSettings);
		foreach (string item in objectTextFormatter)
		{
			stringBuilder.AppendLine(item.TrimEnd());
		}
		return stringBuilder.ToString();
	}

	public void WriteString(TextWriter writer)
	{
		ObjectTextFormatter objectTextFormatter = ObjectTextFormatter.Get(_output, _formatterSettings);
		foreach (string item in objectTextFormatter)
		{
			writer.WriteLine(item.TrimEnd());
		}
		writer.Flush();
	}

	public override void WriteObject(object name, object obj)
	{
		string text = ((name == null) ? "null" : name.ToString());
		if (!string.IsNullOrEmpty(text))
		{
			_output.Add(new LabeledObject(obj, text));
		}
		else
		{
			_output.Add(obj);
		}
	}

	private Tuple<object, string> ObjectMapper(object obj)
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
