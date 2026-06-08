using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.Turtle;

public class XmlaException : Exception
{
	public IEnumerable<XmlaResult> Results { get; private set; }

	public XmlaException(IEnumerable<XmlaResult> results)
		: base(GetErrorMessage(results))
	{
		Results = new List<XmlaResult>(results);
	}

	private static string GetErrorMessage(IEnumerable<XmlaResult> results)
	{
		IEnumerable<string> source = results.SelectMany((XmlaResult r) => from msg in Util.ToEnumerable(r.Messages)
			where msg is XmlaError
			select msg.Description);
		return string.Join("\n", source.ToArray());
	}
}
