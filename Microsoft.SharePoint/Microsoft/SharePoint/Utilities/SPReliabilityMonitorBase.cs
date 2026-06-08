using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using Cil;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020B2 RID: 8370
	[SubsetCallableType]
	internal abstract class SPReliabilityMonitorBase : IDisposable
	{
		// Token: 0x17006272 RID: 25202
		// (get) Token: 0x060148C3 RID: 84163 RVA: 0x007F4675 File Offset: 0x007F2875
		// (set) Token: 0x060148C4 RID: 84164 RVA: 0x007F467D File Offset: 0x007F287D
		public string UserLogin { get; set; }

		// Token: 0x17006273 RID: 25203
		// (get) Token: 0x060148C5 RID: 84165 RVA: 0x007F4686 File Offset: 0x007F2886
		// (set) Token: 0x060148C6 RID: 84166 RVA: 0x007F468E File Offset: 0x007F288E
		public Guid SiteSubscriptionId { get; set; }

		// Token: 0x17006274 RID: 25204
		// (get) Token: 0x060148C7 RID: 84167 RVA: 0x007F4697 File Offset: 0x007F2897
		public string ScenarioName
		{
			get
			{
				return this.scenarioName;
			}
		}

		// Token: 0x060148C8 RID: 84168 RVA: 0x007F46A0 File Offset: 0x007F28A0
		[SubsetCallableIncludeInternalMember]
		protected internal SPReliabilityMonitorBase(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
			: this(scenarioName, startTag, successTag, unexpectedFailureTag, null, null, logType, properties, null, default(Guid))
		{
		}

		// Token: 0x060148C9 RID: 84169 RVA: 0x007F46C8 File Offset: 0x007F28C8
		protected internal SPReliabilityMonitorBase(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, Enum component, Enum feature, Enum operation, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
			: this(scenarioName, startTag, successTag, unexpectedFailureTag, component, feature, operation, null, null, logType, properties, null, default(Guid))
		{
		}

		// Token: 0x060148CA RID: 84170 RVA: 0x007F46F8 File Offset: 0x007F28F8
		protected internal SPReliabilityMonitorBase(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, Enum component, Enum feature, Enum operation, PCIDBase startCounter, PCIDBase successCounter, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null, string userLogin = null, Guid siteSubscriptionID = default(Guid))
		{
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
			this.startProperties = properties;
			this.UserLogin = userLogin;
			this.SiteSubscriptionId = siteSubscriptionID;
			this.LogStart();
			this.watch = Stopwatch.StartNew();
			this.userAgent = SPUserEngagement.GetUserAgent();
		}

		// Token: 0x060148CB RID: 84171 RVA: 0x007F47A4 File Offset: 0x007F29A4
		protected internal SPReliabilityMonitorBase(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, PCIDBase startCounter, PCIDBase successCounter, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null, string userLogin = null, Guid siteSubscriptionID = default(Guid))
			: this(scenarioName, startTag, successTag, unexpectedFailureTag, null, null, null, startCounter, successCounter, logType, properties, userLogin, siteSubscriptionID)
		{
		}

		// Token: 0x060148CC RID: 84172 RVA: 0x007F47CC File Offset: 0x007F29CC
		protected internal SPReliabilityMonitorBase(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, string userLogin, Guid siteSubscriptionID, PCIDBase startCounter = null, PCIDBase successCounter = null, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
			: this(scenarioName, startTag, successTag, unexpectedFailureTag, startCounter, successCounter, logType, properties, userLogin, siteSubscriptionID)
		{
		}

		// Token: 0x060148CD RID: 84173 RVA: 0x007F47F0 File Offset: 0x007F29F0
		[SubsetCallableIncludeInternalMember]
		internal void Success(Dictionary<string, object> properties = null)
		{
			if (this.hadSuccess)
			{
				this.LogDuplicateSuccessCallsMessage(properties);
				return;
			}
			this.successProperties = properties;
			this.hadSuccess = true;
		}

		// Token: 0x060148CE RID: 84174 RVA: 0x007F4810 File Offset: 0x007F2A10
		internal void ExpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null)
		{
			string text = ((ex != null) ? ex.ToString() : "Null exception was logged");
			this.ExpectedFailure(tag, text, properties);
		}

		// Token: 0x060148CF RID: 84175 RVA: 0x007F4837 File Offset: 0x007F2A37
		[SubsetCallableIncludeInternalMember]
		internal void ExpectedFailure(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null)
		{
			if (this.hadExpectedFailure)
			{
				this.LogDuplicateExpectedFailureCallsMessage(tag, message, properties);
				return;
			}
			this.hadExpectedFailure = true;
			this.expectedFailureTag = tag;
			this.expectedFailureMessage = message;
			this.expectedFailureProperties = properties;
		}

		// Token: 0x060148D0 RID: 84176 RVA: 0x007F4867 File Offset: 0x007F2A67
		internal void UnexpectedFailure(Exception ex, Dictionary<string, object> properties = null)
		{
			this.UnexpectedFailure(this.unexpectedFailureTag, ex, properties);
		}

		// Token: 0x060148D1 RID: 84177 RVA: 0x007F4878 File Offset: 0x007F2A78
		internal void UnexpectedFailure(uint tag, Exception ex, Dictionary<string, object> properties = null)
		{
			string text = ((ex != null) ? ex.ToString() : "Null exception was logged");
			this.UnexpectedFailure(tag, text, properties);
		}

		// Token: 0x060148D2 RID: 84178 RVA: 0x007F489F File Offset: 0x007F2A9F
		[SubsetCallableIncludeInternalMember]
		internal void UnexpectedFailure([Localizable(false)] string message, Dictionary<string, object> properties = null)
		{
			this.UnexpectedFailure(this.unexpectedFailureTag, message, properties);
		}

		// Token: 0x060148D3 RID: 84179 RVA: 0x007F48AF File Offset: 0x007F2AAF
		[SubsetCallableIncludeInternalMember]
		internal void UnexpectedFailure(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null)
		{
			if (this.hadUnexpectedFailure)
			{
				this.LogDuplicateUnexpectedFailureCallsMessage(tag, message, properties);
				return;
			}
			this.hadUnexpectedFailure = true;
			this.unexpectedFailureMessage = message;
			this.unexpectedFailureTag = tag;
			this.unexpectedFailureProperties = properties;
		}

		// Token: 0x060148D4 RID: 84180 RVA: 0x007F48E0 File Offset: 0x007F2AE0
		public virtual void Dispose()
		{
			this.watch.Stop();
			if (this.disposed)
			{
				return;
			}
			this.disposed = true;
			bool flag = this.hadExpectedFailure || this.hadUnexpectedFailure;
			if (flag && this.hadSuccess)
			{
				this.LogSuccessAndFailureMessage();
			}
			if (flag)
			{
				if (this.hadExpectedFailure)
				{
					this.LogExpectedFailure();
					return;
				}
				this.LogUnexpectedFailure();
				return;
			}
			else
			{
				if (this.hadSuccess)
				{
					this.LogSuccess();
					return;
				}
				this.LogUnknownFailure();
				return;
			}
		}

		// Token: 0x060148D5 RID: 84181 RVA: 0x007F495C File Offset: 0x007F2B5C
		private void LogStart()
		{
			this.LogStartMessage();
			SPReliabilityMonitorBase.WriteCore(this.startTag, this.UserLogin, this.SiteSubscriptionId, this.startProperties, this.logType, null, this.userAgent);
			if (this.startCounter != null)
			{
				ULS.PerfmonIncrement(this.startCounter, 1L);
			}
		}

		// Token: 0x060148D6 RID: 84182 RVA: 0x007F49B8 File Offset: 0x007F2BB8
		private void LogSuccess()
		{
			this.LogSuccessMessage();
			SPReliabilityMonitorBase.WriteCore(this.successTag, this.UserLogin, this.SiteSubscriptionId, this.successProperties, this.logType, new long?(this.watch.ElapsedMilliseconds), this.userAgent);
			if (this.successCounter != null)
			{
				ULS.PerfmonIncrement(this.successCounter, 1L);
			}
			string text = string.Format("{0} Success", this.scenarioName);
			SPReliabilityMonitorBase.WriteCil(this.successTag, QosErrorType.Success, this.SiteSubscriptionId, text, this.successProperties, new long?(this.watch.ElapsedMilliseconds), this.component, this.feature, this.operation, this.ScenarioName);
		}

		// Token: 0x060148D7 RID: 84183 RVA: 0x007F4A6C File Offset: 0x007F2C6C
		private void LogExpectedFailure()
		{
			this.LogExpectedFailureMessage();
			SPReliabilityMonitorBase.WriteCore(this.expectedFailureTag, this.UserLogin, this.SiteSubscriptionId, this.expectedFailureProperties, this.logType, new long?(this.watch.ElapsedMilliseconds), this.userAgent);
			if (this.successCounter != null)
			{
				ULS.PerfmonIncrement(this.successCounter, 1L);
			}
			string text = string.Format("{0} Expected Failure: {1}", this.scenarioName, this.expectedFailureMessage);
			SPReliabilityMonitorBase.WriteCil(this.expectedFailureTag, QosErrorType.ExpectedFailure, this.SiteSubscriptionId, text, this.expectedFailureProperties, new long?(this.watch.ElapsedMilliseconds), this.component, this.feature, this.operation, this.ScenarioName);
		}

		// Token: 0x060148D8 RID: 84184 RVA: 0x007F4B28 File Offset: 0x007F2D28
		private void LogUnexpectedFailure()
		{
			SPReliabilityMonitorBase.WriteCore(this.unexpectedFailureTag, this.UserLogin, this.SiteSubscriptionId, this.unexpectedFailureProperties, this.logType, new long?(this.watch.ElapsedMilliseconds), this.userAgent);
			this.LogUnexpectedExpectedFailureMessage();
			string text = string.Format("{0} Unexpected Failure: {1}", this.scenarioName, this.unexpectedFailureMessage);
			SPReliabilityMonitorBase.WriteCil(this.unexpectedFailureTag, QosErrorType.UnexpectedFailure, this.SiteSubscriptionId, text, this.unexpectedFailureProperties, new long?(this.watch.ElapsedMilliseconds), this.component, this.feature, this.operation, this.ScenarioName);
		}

		// Token: 0x060148D9 RID: 84185 RVA: 0x007F4BCC File Offset: 0x007F2DCC
		private void LogUnknownFailure()
		{
			SPReliabilityMonitorBase.WriteCore(this.unexpectedFailureTag, this.UserLogin, this.SiteSubscriptionId, this.startProperties, this.logType, new long?(this.watch.ElapsedMilliseconds), this.userAgent);
			this.LogUnknownFailureMessage();
			string text = string.Format("{0} Unknown Failure: {1}", this.scenarioName, this.unexpectedFailureMessage);
			SPReliabilityMonitorBase.WriteCil(this.unexpectedFailureTag, QosErrorType.UnexpectedFailure, this.SiteSubscriptionId, text, this.startProperties, new long?(this.watch.ElapsedMilliseconds), this.component, this.feature, this.operation, this.ScenarioName);
		}

		// Token: 0x060148DA RID: 84186
		protected abstract void LogStartMessage();

		// Token: 0x060148DB RID: 84187
		protected abstract void LogSuccessMessage();

		// Token: 0x060148DC RID: 84188
		protected abstract void LogExpectedFailureMessage();

		// Token: 0x060148DD RID: 84189
		protected abstract void LogUnexpectedExpectedFailureMessage();

		// Token: 0x060148DE RID: 84190
		protected abstract void LogUnknownFailureMessage();

		// Token: 0x060148DF RID: 84191
		protected abstract void LogSuccessAndFailureMessage();

		// Token: 0x060148E0 RID: 84192
		protected abstract void LogDuplicateSuccessCallsMessage(Dictionary<string, object> properties = null);

		// Token: 0x060148E1 RID: 84193
		protected abstract void LogDuplicateExpectedFailureCallsMessage(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null);

		// Token: 0x060148E2 RID: 84194
		protected abstract void LogDuplicateUnexpectedFailureCallsMessage(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null);

		// Token: 0x060148E3 RID: 84195 RVA: 0x007F4C70 File Offset: 0x007F2E70
		internal static void WriteStartTag(uint tag, string devCommentIgnored, string userLogin = null, Guid siteSubscriptionId = default(Guid), SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null, string userAgent = null)
		{
			SPReliabilityMonitorBase.WriteCore(tag, userLogin, siteSubscriptionId, properties, logType, null, userAgent);
		}

		// Token: 0x060148E4 RID: 84196 RVA: 0x007F4C94 File Offset: 0x007F2E94
		internal static void WriteSuccessTag(uint tag, string devCommentIgnored, string userLogin = null, Guid siteSubscriptionId = default(Guid), SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null, string userAgent = null, Enum component = null, Enum feature = null, Enum operation = null)
		{
			SPReliabilityMonitorBase.WriteCore(tag, userLogin, siteSubscriptionId, properties, logType, null, userAgent);
			SPReliabilityMonitorBase.WriteCil(tag, QosErrorType.Success, siteSubscriptionId, null, properties, null, component, feature, operation, null);
		}

		// Token: 0x060148E5 RID: 84197 RVA: 0x007F4CD4 File Offset: 0x007F2ED4
		internal static void WriteFailureTag(uint tag, string devCommentIgnored, string userLogin = null, Guid siteSubscriptionId = default(Guid), SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null, string userAgent = null, Enum component = null, Enum feature = null, Enum operation = null)
		{
			SPReliabilityMonitorBase.WriteCore(tag, userLogin, siteSubscriptionId, properties, logType, null, userAgent);
			SPReliabilityMonitorBase.WriteCil(tag, QosErrorType.UnexpectedFailure, siteSubscriptionId, null, properties, null, component, feature, operation, null);
		}

		// Token: 0x060148E6 RID: 84198 RVA: 0x007F4D14 File Offset: 0x007F2F14
		internal static void WriteUsageTag(uint tag, string devCommentIgnored, string userLogin = null, Guid siteSubscriptionId = default(Guid), Dictionary<string, object> properties = null, string userAgent = null)
		{
			SPReliabilityMonitorBase.WriteCore(tag, userLogin, siteSubscriptionId, properties, SPLogType.Engagement, null, userAgent);
		}

		// Token: 0x060148E7 RID: 84199 RVA: 0x007F4D38 File Offset: 0x007F2F38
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
			SPReliabilityMonitorBase.WriteUsageTag(tag, devCommentIgnored, userLogin, siteSubscriptionId, properties, userAgent);
		}

		// Token: 0x060148E8 RID: 84200 RVA: 0x007F4D86 File Offset: 0x007F2F86
		private static void WriteCore(uint tag, string userLogin = null, Guid siteSubscriptionId = default(Guid), Dictionary<string, object> properties = null, SPLogType logType = SPLogType.Engagement, long? duration = null, string userAgent = null)
		{
			SPUserEngagement.WriteLogInternal(TaggingUtilities.GetTagFromiTag(tag), userLogin, siteSubscriptionId, properties, logType, duration, "Reliability", userAgent);
		}

		// Token: 0x060148E9 RID: 84201 RVA: 0x007F4DA4 File Offset: 0x007F2FA4
		internal static void WriteRawTag(uint tag)
		{
			SPReliabilityMonitorBase.WriteCore(tag, null, default(Guid), null, SPLogType.Engagement, null, null);
		}

		// Token: 0x060148EA RID: 84202 RVA: 0x007F4DCD File Offset: 0x007F2FCD
		private static void WriteCilVerboseExMessage(uint tag, string message, params object[] args)
		{
			ULS.SendTraceTag(tag, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.VerboseEx, message, args);
		}

		// Token: 0x060148EB RID: 84203 RVA: 0x007F4DE1 File Offset: 0x007F2FE1
		private static void WriteCilErrorMessage(uint tag, string message)
		{
			ULS.SendTraceTag(tag, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.Unexpected, message);
		}

		// Token: 0x060148EC RID: 84204 RVA: 0x007F4DF1 File Offset: 0x007F2FF1
		private static void WriteCil(uint tag, QosErrorType errorType, Guid siteSubscriptionId, string info = null, Dictionary<string, object> properties = null, long? duration = null, Enum component = null, Enum feature = null, Enum operation = null, string scenarioName = null)
		{
		}

		// Token: 0x0400D6BF RID: 54975
		protected readonly string scenarioName;

		// Token: 0x0400D6C0 RID: 54976
		protected readonly uint startTag;

		// Token: 0x0400D6C1 RID: 54977
		protected readonly uint successTag;

		// Token: 0x0400D6C2 RID: 54978
		protected readonly Enum component;

		// Token: 0x0400D6C3 RID: 54979
		protected readonly Enum feature;

		// Token: 0x0400D6C4 RID: 54980
		protected readonly Enum operation;

		// Token: 0x0400D6C5 RID: 54981
		private readonly PCIDBase startCounter;

		// Token: 0x0400D6C6 RID: 54982
		private readonly PCIDBase successCounter;

		// Token: 0x0400D6C7 RID: 54983
		protected uint expectedFailureTag;

		// Token: 0x0400D6C8 RID: 54984
		protected uint unexpectedFailureTag;

		// Token: 0x0400D6C9 RID: 54985
		protected string expectedFailureMessage = "Expected failure occured";

		// Token: 0x0400D6CA RID: 54986
		protected string unexpectedFailureMessage = "Unexpected failure occured";

		// Token: 0x0400D6CB RID: 54987
		private bool hadSuccess;

		// Token: 0x0400D6CC RID: 54988
		private bool hadExpectedFailure;

		// Token: 0x0400D6CD RID: 54989
		private bool hadUnexpectedFailure;

		// Token: 0x0400D6CE RID: 54990
		private bool disposed;

		// Token: 0x0400D6CF RID: 54991
		private readonly SPLogType logType;

		// Token: 0x0400D6D0 RID: 54992
		private Dictionary<string, object> startProperties;

		// Token: 0x0400D6D1 RID: 54993
		private Dictionary<string, object> successProperties;

		// Token: 0x0400D6D2 RID: 54994
		private Dictionary<string, object> expectedFailureProperties;

		// Token: 0x0400D6D3 RID: 54995
		private Dictionary<string, object> unexpectedFailureProperties;

		// Token: 0x0400D6D4 RID: 54996
		private Stopwatch watch;

		// Token: 0x0400D6D5 RID: 54997
		private readonly string userAgent;
	}
}
