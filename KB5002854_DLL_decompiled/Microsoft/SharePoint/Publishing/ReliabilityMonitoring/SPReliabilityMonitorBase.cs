using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using Cil;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Publishing.ReliabilityMonitoring;

internal abstract class SPReliabilityMonitorBase : IDisposable
{
	protected readonly string scenarioName;

	protected readonly uint startTag;

	protected readonly uint successTag;

	protected readonly Enum component;

	protected readonly Enum feature;

	protected readonly Enum operation;

	private readonly PCIDBase startCounter;

	private readonly PCIDBase successCounter;

	protected uint expectedFailureTag;

	protected uint unexpectedFailureTag;

	protected string expectedFailureMessage = "Expected failure occured";

	protected string unexpectedFailureMessage = "Unexpected failure occured";

	private bool hadSuccess;

	private bool hadExpectedFailure;

	private bool hadUnexpectedFailure;

	private bool disposed;

	private readonly SPLogType logType;

	private Dictionary<string, object> startProperties;

	private Dictionary<string, object> successProperties;

	private Dictionary<string, object> expectedFailureProperties;

	private Dictionary<string, object> unexpectedFailureProperties;

	private Stopwatch watch;

	private readonly string userAgent;

	public string UserLogin { get; set; }

	public Guid SiteSubscriptionId { get; set; }

	public string ScenarioName => scenarioName;

	protected internal SPReliabilityMonitorBase(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null)
		: this(scenarioName, startTag, successTag, unexpectedFailureTag, null, null, logType, properties)
	{
	}//IL_0008: Unknown result type (might be due to invalid IL or missing references)


	protected internal SPReliabilityMonitorBase(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, Enum component, Enum feature, Enum operation, SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null)
		: this(scenarioName, startTag, successTag, unexpectedFailureTag, component, feature, operation, null, null, logType, properties)
	{
	}//IL_000e: Unknown result type (might be due to invalid IL or missing references)


	protected internal SPReliabilityMonitorBase(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, Enum component, Enum feature, Enum operation, PCIDBase startCounter, PCIDBase successCounter, SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null, string userLogin = null, Guid siteSubscriptionID = default(Guid))
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		this.scenarioName = scenarioName;
		this.startTag = startTag;
		this.successTag = successTag;
		this.unexpectedFailureTag = unexpectedFailureTag;
		this.component = component;
		this.feature = feature;
		this.operation = operation;
		this.startCounter = startCounter;
		this.successCounter = successCounter;
		this.logType = logType;
		startProperties = properties;
		UserLogin = userLogin;
		SiteSubscriptionId = siteSubscriptionID;
		LogStart();
		watch = Stopwatch.StartNew();
		userAgent = SPUserEngagement.GetUserAgent();
	}

	protected internal SPReliabilityMonitorBase(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, PCIDBase startCounter, PCIDBase successCounter, SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null, string userLogin = null, Guid siteSubscriptionID = default(Guid))
		: this(scenarioName, startTag, successTag, unexpectedFailureTag, null, null, null, startCounter, successCounter, logType, properties, userLogin, siteSubscriptionID)
	{
	}//IL_000d: Unknown result type (might be due to invalid IL or missing references)


	protected internal SPReliabilityMonitorBase(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, string userLogin, Guid siteSubscriptionID, PCIDBase startCounter = null, PCIDBase successCounter = null, SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null)
		: this(scenarioName, startTag, successTag, unexpectedFailureTag, startCounter, successCounter, logType, properties, userLogin, siteSubscriptionID)
	{
	}//IL_000a: Unknown result type (might be due to invalid IL or missing references)


	internal void Success(Dictionary<string, object> properties = null)
	{
		if (hadSuccess)
		{
			LogDuplicateSuccessCallsMessage(properties);
			return;
		}
		successProperties = properties;
		hadSuccess = true;
	}

	internal void ExpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null)
	{
		string message = ((ex != null) ? ex.ToString() : "Null exception was logged");
		ExpectedFailure(tag, message, properties);
	}

	internal void ExpectedFailure(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null)
	{
		if (hadExpectedFailure)
		{
			LogDuplicateExpectedFailureCallsMessage(tag, message, properties);
			return;
		}
		hadExpectedFailure = true;
		expectedFailureTag = tag;
		expectedFailureMessage = message;
		expectedFailureProperties = properties;
	}

	internal void UnexpectedFailure(Exception ex, Dictionary<string, object> properties = null)
	{
		UnexpectedFailure(unexpectedFailureTag, ex, properties);
	}

	internal void UnexpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null)
	{
		string message = ((ex != null) ? ex.ToString() : "Null exception was logged");
		UnexpectedFailure(tag, message, properties);
	}

	internal void UnexpectedFailure([Localizable(false)] string message, Dictionary<string, object> properties = null)
	{
		UnexpectedFailure(unexpectedFailureTag, message, properties);
	}

	internal void UnexpectedFailure(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null)
	{
		if (hadUnexpectedFailure)
		{
			LogDuplicateUnexpectedFailureCallsMessage(tag, message, properties);
			return;
		}
		hadUnexpectedFailure = true;
		unexpectedFailureMessage = message;
		unexpectedFailureTag = tag;
		unexpectedFailureProperties = properties;
	}

	public virtual void Dispose()
	{
		watch.Stop();
		if (disposed)
		{
			return;
		}
		disposed = true;
		bool flag = hadExpectedFailure || hadUnexpectedFailure;
		if (flag && hadSuccess)
		{
			LogSuccessAndFailureMessage();
		}
		if (flag)
		{
			if (hadExpectedFailure)
			{
				LogExpectedFailure();
			}
			else
			{
				LogUnexpectedFailure();
			}
		}
		else if (hadSuccess)
		{
			LogSuccess();
		}
		else
		{
			LogUnknownFailure();
		}
	}

	private void LogStart()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		LogStartMessage();
		WriteCore(startTag, UserLogin, SiteSubscriptionId, startProperties, logType, null, userAgent);
		if (startCounter != null)
		{
			ULS.PerfmonIncrement(startCounter, 1L);
		}
	}

	private void LogSuccess()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		LogSuccessMessage();
		WriteCore(successTag, UserLogin, SiteSubscriptionId, successProperties, logType, watch.ElapsedMilliseconds, userAgent);
		if (successCounter != null)
		{
			ULS.PerfmonIncrement(successCounter, 1L);
		}
		string info = $"{scenarioName} Success";
		WriteCil(successTag, (QosErrorType)0, SiteSubscriptionId, info, successProperties, watch.ElapsedMilliseconds, component, feature, operation, ScenarioName);
	}

	private void LogExpectedFailure()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		LogExpectedFailureMessage();
		WriteCore(expectedFailureTag, UserLogin, SiteSubscriptionId, expectedFailureProperties, logType, watch.ElapsedMilliseconds, userAgent);
		if (successCounter != null)
		{
			ULS.PerfmonIncrement(successCounter, 1L);
		}
		string info = $"{scenarioName} Expected Failure: {expectedFailureMessage}";
		WriteCil(expectedFailureTag, (QosErrorType)1, SiteSubscriptionId, info, expectedFailureProperties, watch.ElapsedMilliseconds, component, feature, operation, ScenarioName);
	}

	private void LogUnexpectedFailure()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		WriteCore(unexpectedFailureTag, UserLogin, SiteSubscriptionId, unexpectedFailureProperties, logType, watch.ElapsedMilliseconds, userAgent);
		LogUnexpectedExpectedFailureMessage();
		string info = $"{scenarioName} Unexpected Failure: {unexpectedFailureMessage}";
		WriteCil(unexpectedFailureTag, (QosErrorType)2, SiteSubscriptionId, info, unexpectedFailureProperties, watch.ElapsedMilliseconds, component, feature, operation, ScenarioName);
	}

	private void LogUnknownFailure()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		WriteCore(unexpectedFailureTag, UserLogin, SiteSubscriptionId, startProperties, logType, watch.ElapsedMilliseconds, userAgent);
		LogUnknownFailureMessage();
		string info = $"{scenarioName} Unknown Failure: {unexpectedFailureMessage}";
		WriteCil(unexpectedFailureTag, (QosErrorType)2, SiteSubscriptionId, info, startProperties, watch.ElapsedMilliseconds, component, feature, operation, ScenarioName);
	}

	protected abstract void LogStartMessage();

	protected abstract void LogSuccessMessage();

	protected abstract void LogExpectedFailureMessage();

	protected abstract void LogUnexpectedExpectedFailureMessage();

	protected abstract void LogUnknownFailureMessage();

	protected abstract void LogSuccessAndFailureMessage();

	protected abstract void LogDuplicateSuccessCallsMessage(Dictionary<string, object> properties = null);

	protected abstract void LogDuplicateExpectedFailureCallsMessage(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null);

	protected abstract void LogDuplicateUnexpectedFailureCallsMessage(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null);

	internal static void WriteStartTag(uint tag, string devCommentIgnored, string userLogin = null, Guid siteSubscriptionId = default(Guid), SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null, string userAgent = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		WriteCore(tag, userLogin, siteSubscriptionId, properties, logType, null, userAgent);
	}

	internal static void WriteSuccessTag(uint tag, string devCommentIgnored, string userLogin = null, Guid siteSubscriptionId = default(Guid), SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null, string userAgent = null, Enum component = null, Enum feature = null, Enum operation = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		WriteCore(tag, userLogin, siteSubscriptionId, properties, logType, null, userAgent);
		WriteCil(tag, (QosErrorType)0, siteSubscriptionId, null, properties, null, component, feature, operation);
	}

	internal static void WriteFailureTag(uint tag, string devCommentIgnored, string userLogin = null, Guid siteSubscriptionId = default(Guid), SPLogType logType = (SPLogType)0, Dictionary<string, object> properties = null, string userAgent = null, Enum component = null, Enum feature = null, Enum operation = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		WriteCore(tag, userLogin, siteSubscriptionId, properties, logType, null, userAgent);
		WriteCil(tag, (QosErrorType)2, siteSubscriptionId, null, properties, null, component, feature, operation);
	}

	internal static void WriteUsageTag(uint tag, string devCommentIgnored, string userLogin = null, Guid siteSubscriptionId = default(Guid), Dictionary<string, object> properties = null, string userAgent = null)
	{
		WriteCore(tag, userLogin, siteSubscriptionId, properties, (SPLogType)0, null, userAgent);
	}

	internal static void WriteHybridUsageTag(uint tag, string devCommentIgnored, string spSourceVersion = null, string userLogin = null, Guid siteSubscriptionId = default(Guid), Dictionary<string, object> properties = null, string userAgent = null)
	{
		if (properties == null)
		{
			properties = new Dictionary<string, object>(2);
		}
		properties.Add("IsHybrid", true);
		if (!string.IsNullOrEmpty(spSourceVersion))
		{
			properties.Add("HybridSPOnPremVersion", spSourceVersion);
		}
		WriteUsageTag(tag, devCommentIgnored, userLogin, siteSubscriptionId, properties, userAgent);
	}

	private static void WriteCore(uint tag, string userLogin = null, Guid siteSubscriptionId = default(Guid), Dictionary<string, object> properties = null, SPLogType logType = (SPLogType)0, long? duration = null, string userAgent = null)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPUserEngagement.WriteLogInternal(TaggingUtilities.GetTagFromiTag(tag), userLogin, siteSubscriptionId, properties, logType, duration, "Reliability", userAgent);
	}

	internal static void WriteRawTag(uint tag)
	{
		WriteCore(tag, null, default(Guid), null, (SPLogType)0);
	}

	private static void WriteCilVerboseExMessage(uint tag, string message, params object[] args)
	{
		ULS.SendTraceTag(tag, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.VerboseEx, message, args);
	}

	private static void WriteCilErrorMessage(uint tag, string message)
	{
		ULS.SendTraceTag(tag, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.Unexpected, message);
	}

	private static void WriteCil(uint tag, QosErrorType errorType, Guid siteSubscriptionId, string info = null, Dictionary<string, object> properties = null, long? duration = null, Enum component = null, Enum feature = null, Enum operation = null, string scenarioName = null)
	{
	}
}
