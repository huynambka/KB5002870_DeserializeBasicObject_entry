using System;
using System.Collections.Generic;

namespace Cobalt;

public class SimpleDiagnosticDumpWriter : DiagnosticDumpWriter
{
	private readonly List<Tuple<object, object>> _objects;

	public SimpleDiagnosticDumpWriter()
	{
		_objects = new List<Tuple<object, object>>();
	}

	public override void WriteObject(object name, object obj)
	{
		_objects.Add(new Tuple<object, object>(name, obj));
	}
}
