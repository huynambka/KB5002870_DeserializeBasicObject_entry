using System;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class NullMonitor : AbstractReliabilityMonitor
{
	internal NullMonitor(ScenarioContext context)
		: base(context)
	{
		ULS.SendTraceTag(25041091u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SubstrateSearchReliabilityMonitor > Null-monitor initialized.");
	}

	internal override void Success(LogEvent diagnostics)
	{
	}

	internal override void Failure(LogEvent diagnostics, ErrorClassification errorClassification)
	{
	}

	internal override void Failure(LogEvent diagnostics, Exception e)
	{
	}

	internal override void LogEvent()
	{
	}

	internal override void LogTrace(SPLogLevel level, string message, params object[] args)
	{
	}
}
