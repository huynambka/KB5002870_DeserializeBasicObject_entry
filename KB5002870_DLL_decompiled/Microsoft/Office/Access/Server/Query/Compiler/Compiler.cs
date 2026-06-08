using System;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Server.Query.Compiler;

internal sealed class Compiler
{
	private static QueryAstIndexer s_astIndexer = new QueryAstIndexer();

	private static QueryObjectAssembler s_queryObjectAssembler = new QueryObjectAssembler();

	internal static QueryObject Compile(ISchemaProvider schema, MetaDataCache metaDataCache, string markup)
	{
		if (schema == null)
		{
			throw new ArgumentNullException("schema");
		}
		if (metaDataCache == null)
		{
			throw new ArgumentNullException("metaDataCache");
		}
		if (string.IsNullOrEmpty(markup))
		{
			throw new ArgumentNullException("markup");
		}
		ULS.PerfmonEvent(PCID.As14QpCompilationsPerSecond);
		long ticks = DateTime.Now.Ticks;
		QueryObject result = s_queryObjectAssembler.Compile(schema, metaDataCache, s_astIndexer, markup);
		PerfmonUtilities.SetDurationMilliseconds(PCID.As14QpCompilationAverageDuration, PCID.As14QpCompilationAverageDurationBase, ticks);
		return result;
	}
}
