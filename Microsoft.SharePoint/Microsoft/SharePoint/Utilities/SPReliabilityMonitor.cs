using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020B3 RID: 8371
	[SubsetCallableType]
	internal class SPReliabilityMonitor : SPReliabilityMonitorBase
	{
		// Token: 0x060148ED RID: 84205 RVA: 0x007F4DF3 File Offset: 0x007F2FF3
		[SubsetCallableIncludeInternalMember]
		internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
			: base(scenarioName, startTag, successTag, unexpectedFailureTag, logType, properties)
		{
		}

		// Token: 0x060148EE RID: 84206 RVA: 0x007F4E04 File Offset: 0x007F3004
		internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, Enum component, Enum feature, Enum operation, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
			: base(scenarioName, startTag, successTag, unexpectedFailureTag, component, feature, operation, logType, properties)
		{
		}

		// Token: 0x060148EF RID: 84207 RVA: 0x007F4E28 File Offset: 0x007F3028
		internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, PCIDBase startCounter, PCIDBase successCounter, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
			: base(scenarioName, startTag, successTag, unexpectedFailureTag, startCounter, successCounter, logType, properties, null, default(Guid))
		{
		}

		// Token: 0x060148F0 RID: 84208 RVA: 0x007F4E54 File Offset: 0x007F3054
		internal SPReliabilityMonitor(string scenarioName, uint startTag, uint successTag, uint unexpectedFailureTag, string userLogin, Guid siteSubscriptionID, PCIDBase startCounter = null, PCIDBase successCounter = null, SPLogType logType = SPLogType.Engagement, Dictionary<string, object> properties = null)
			: base(scenarioName, startTag, successTag, unexpectedFailureTag, userLogin, siteSubscriptionID, startCounter, successCounter, logType, properties)
		{
		}

		// Token: 0x060148F1 RID: 84209 RVA: 0x007F4E78 File Offset: 0x007F3078
		public override void Dispose()
		{
			try
			{
				Stopwatch stopwatch = null;
				if (ULS.ShouldTrace(SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.VerboseEx))
				{
					stopwatch = Stopwatch.StartNew();
				}
				base.Dispose();
				if (stopwatch != null)
				{
					stopwatch.Stop();
					ULS.SendTraceTag(21377570U, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.High, "SPReliabilityMonitor's Dispose took {0} ms", new object[] { stopwatch.ElapsedMilliseconds });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(21377571U, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.Unexpected, "{0}'s disposal threw: {1}", new object[] { this.scenarioName, ex });
			}
		}

		// Token: 0x060148F2 RID: 84210 RVA: 0x007F4F1C File Offset: 0x007F311C
		internal static ULSCat GetULSCat()
		{
			return ULSCat.msoulscat_WSS_General;
		}

		// Token: 0x060148F3 RID: 84211 RVA: 0x007F4F24 File Offset: 0x007F3124
		protected override void LogStartMessage()
		{
			ULS.SendTraceTag(this.startTag, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.Medium, "{0} Start: {1}", new object[] { this.scenarioName, "My Scenario Start" });
		}

		// Token: 0x060148F4 RID: 84212 RVA: 0x007F4F64 File Offset: 0x007F3164
		protected override void LogSuccessMessage()
		{
			ULS.SendTraceTag(this.successTag, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.Medium, "{0} Success: {1}", new object[] { this.scenarioName, "My Scenario Success" });
		}

		// Token: 0x060148F5 RID: 84213 RVA: 0x007F4FA4 File Offset: 0x007F31A4
		protected override void LogExpectedFailureMessage()
		{
			ULS.SendTraceTag(this.expectedFailureTag, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.High, "{0} ExpectedFailure: {1}", new object[] { this.scenarioName, this.expectedFailureMessage });
		}

		// Token: 0x060148F6 RID: 84214 RVA: 0x007F4FE4 File Offset: 0x007F31E4
		protected override void LogUnexpectedExpectedFailureMessage()
		{
			ULS.SendTraceTag(this.unexpectedFailureTag, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.High, "{0} Failure: {1}", new object[] { this.scenarioName, this.unexpectedFailureMessage });
		}

		// Token: 0x060148F7 RID: 84215 RVA: 0x007F5022 File Offset: 0x007F3222
		protected override void LogUnknownFailureMessage()
		{
			this.LogUnexpectedExpectedFailureMessage();
		}

		// Token: 0x060148F8 RID: 84216 RVA: 0x007F502C File Offset: 0x007F322C
		protected override void LogSuccessAndFailureMessage()
		{
			ULS.SendTraceTag(5018441U, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.Medium, "SPReliabilityMonitor Warning: Both Success and Failure were called for scenario '{0}'. Only Failure will be logged.", new object[] { this.scenarioName });
		}

		// Token: 0x060148F9 RID: 84217 RVA: 0x007F5060 File Offset: 0x007F3260
		protected override void LogDuplicateSuccessCallsMessage(Dictionary<string, object> properties = null)
		{
			ULS.SendTraceTag(5592991U, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.Medium, "SPReliabilityMonitor Warning: Success was called more than once for scenario '{0}'. Only first Success will be logged.", new object[] { this.scenarioName });
		}

		// Token: 0x060148FA RID: 84218 RVA: 0x007F5094 File Offset: 0x007F3294
		protected override void LogDuplicateExpectedFailureCallsMessage(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null)
		{
			ULS.SendTraceTag(5018439U, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.Medium, "SPReliabilityMonitor Warning: ExpectedFailure was called more than once for scenario '{0}'. Only first Failure will be logged.", new object[] { this.scenarioName });
		}

		// Token: 0x060148FB RID: 84219 RVA: 0x007F50C8 File Offset: 0x007F32C8
		protected override void LogDuplicateUnexpectedFailureCallsMessage(uint tag, [Localizable(false)] string message, Dictionary<string, object> properties = null)
		{
			ULS.SendTraceTag(5018440U, SPReliabilityMonitor.GetULSCat(), ULSTraceLevel.Medium, "SPReliabilityMonitor Warning: UnexpectedFailure was called more than once for scenario '{0}'. Only first Failure will be logged.", new object[] { this.scenarioName });
		}
	}
}
