using System;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Compiler;

internal sealed class Compiler
{
	private static QueryObjectAssembler s_queryObjectAssembler = new QueryObjectAssembler();

	internal static Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject Compile(string name, string caption, string markup)
	{
		if (string.IsNullOrEmpty(markup))
		{
			throw new ArgumentNullException("markup");
		}
		ULS.PerfmonEvent(PCID.AsQpCompilationsPerSecond);
		long ticks = DateTime.Now.Ticks;
		Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject result = s_queryObjectAssembler.Compile(name, caption, markup);
		PerfmonUtilities.SetDurationTicks(PCID.AsQpCompilationAverageDuration, PCID.AsQpCompilationAverageDurationBase, ticks);
		return result;
	}
}
