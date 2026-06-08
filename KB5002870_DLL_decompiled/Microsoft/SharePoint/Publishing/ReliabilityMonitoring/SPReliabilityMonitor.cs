using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.ReliabilityMonitoring;

internal class SPReliabilityMonitor : SPReliabilityMonitorBase
{
	internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null)
		: base(scenarioName, startTag, successTag, unexpectedFailureTag, logType, properties)
	{
	}//IL_0006: Unknown result type (might be due to invalid IL or missing references)


	internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, Enum component, Enum feature, Enum operation, SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null)
		: base(scenarioName, startTag, successTag, unexpectedFailureTag, component, feature, operation, logType, properties)
	{
	}//IL_000c: Unknown result type (might be due to invalid IL or missing references)


	internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, PCIDBase startCounter, PCIDBase successCounter, SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null)
		: base(scenarioName, startTag, successTag, unexpectedFailureTag, startCounter, successCounter, logType, properties)
	{
	}//IL_000a: Unknown result type (might be due to invalid IL or missing references)


	internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, string userLogin, Guid siteSubscriptionID, PCIDBase startCounter = null, PCIDBase successCounter = null, SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null)
		: base(scenarioName, startTag, successTag, unexpectedFailureTag, userLogin, siteSubscriptionID, startCounter, successCounter, logType, properties)
	{
	}//IL_000e: Unknown result type (might be due to invalid IL or missing references)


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
		return ULSCat.msoulscat_DLC_Reporting;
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
