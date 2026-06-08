using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

[SubsetCallableType]
internal class SPReliabilityMonitor : SPReliabilityMonitorBase
{
	[SubsetCallableIncludeInternalMember]
	internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
		: base(scenarioName, startTag, successTag, unexpectedFailureTag, logType, properties)
	{
	}

	internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, Enum component, Enum feature, Enum operation, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
		: base(scenarioName, startTag, successTag, unexpectedFailureTag, component, feature, operation, logType, properties)
	{
	}

	internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, PCIDBase startCounter, PCIDBase successCounter, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
		: base(scenarioName, startTag, successTag, unexpectedFailureTag, startCounter, successCounter, logType, properties)
	{
	}

	internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, string userLogin, Guid siteSubscriptionID, PCIDBase startCounter = null, PCIDBase successCounter = null, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
		: base(scenarioName, startTag, successTag, unexpectedFailureTag, userLogin, siteSubscriptionID, startCounter, successCounter, logType, properties)
	{
	}

	public override void Dispose()
	{
		try
		{
			Stopwatch stopwatch = null;
			if (ULS.ShouldTrace(GetULSCat(), ULSTraceLevel.VerboseEx))
			{
				stopwatch = Stopwatch.StartNew();
			}
			base.Dispose();
			if (stopwatch != null)
			{
				stopwatch.Stop();
				ULS.SendTraceTag(21377570u, GetULSCat(), ULSTraceLevel.High, "SPReliabilityMonitor's Dispose took {0} ms", stopwatch.ElapsedMilliseconds);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21377571u, GetULSCat(), ULSTraceLevel.Unexpected, "{0}'s disposal threw: {1}", scenarioName, ex);
		}
	}

	internal static ULSCat GetULSCat()
	{
		return ULSCat.msoulscat_WSS_General;
	}

	protected override void LogStartMessage()
	{
		ULS.SendTraceTag(startTag, GetULSCat(), ULSTraceLevel.Medium, "{0} Start: {1}", scenarioName, "My Scenario Start");
	}

	protected override void LogSuccessMessage()
	{
		ULS.SendTraceTag(successTag, GetULSCat(), ULSTraceLevel.Medium, "{0} Success: {1}", scenarioName, "My Scenario Success");
	}

	protected override void LogExpectedFailureMessage()
	{
		ULS.SendTraceTag(expectedFailureTag, GetULSCat(), ULSTraceLevel.High, "{0} ExpectedFailure: {1}", scenarioName, expectedFailureMessage);
	}

	protected override void LogUnexpectedExpectedFailureMessage()
	{
		ULS.SendTraceTag(unexpectedFailureTag, GetULSCat(), ULSTraceLevel.High, "{0} Failure: {1}", scenarioName, unexpectedFailureMessage);
	}

	protected override void LogUnknownFailureMessage()
	{
		LogUnexpectedExpectedFailureMessage();
	}

	protected override void LogSuccessAndFailureMessage()
	{
		ULS.SendTraceTag(5018441u, GetULSCat(), ULSTraceLevel.Medium, "SPReliabilityMonitor Warning: Both Success and Failure were called for scenario '{0}'. Only Failure will be logged.", scenarioName);
	}

	protected override void LogDuplicateSuccessCallsMessage(Dictionary<string, object> properties = null)
	{
		ULS.SendTraceTag(5592991u, GetULSCat(), ULSTraceLevel.Medium, "SPReliabilityMonitor Warning: Success was called more than once for scenario '{0}'. Only first Success will be logged.", scenarioName);
	}

	protected override void LogDuplicateExpectedFailureCallsMessage(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null)
	{
		ULS.SendTraceTag(5018439u, GetULSCat(), ULSTraceLevel.Medium, "SPReliabilityMonitor Warning: ExpectedFailure was called more than once for scenario '{0}'. Only first Failure will be logged.", scenarioName);
	}

	protected override void LogDuplicateUnexpectedFailureCallsMessage(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null)
	{
		ULS.SendTraceTag(5018440u, GetULSCat(), ULSTraceLevel.Medium, "SPReliabilityMonitor Warning: UnexpectedFailure was called more than once for scenario '{0}'. Only first Failure will be logged.", scenarioName);
	}
}
