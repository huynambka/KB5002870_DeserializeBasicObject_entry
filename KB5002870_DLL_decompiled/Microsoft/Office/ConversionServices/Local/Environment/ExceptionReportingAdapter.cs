using System;
using System.Collections.Generic;
using System.Diagnostics;
using Common;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Environment.Sharepoint;

namespace Microsoft.Office.ConversionServices.Local.Environment;

internal sealed class ExceptionReportingAdapter : IWacExceptionReportingAdapter, IExceptionReportingAdapter
{
	internal ExceptionReportingAdapter()
	{
	}

	void IWacExceptionReportingAdapter.ReportClientException(string productName, string message, string filename, int lineNumber, int columnNumber, string client, string stack, string clientAppVersion, OfficeAppType appType, OfficeAppMode appMode, bool obfuscateWithSourceMaps, Dictionary<string, object> sessionData)
	{
		Log.ShipAssertTag(1832021090u, Log.Category.Generic, false, "Unimplemented method called");
		throw new NotImplementedException();
	}

	void IExceptionReportingAdapter.ReportExceptionTag(uint tag, LogCategory category, Exception exception, string message, params object[] data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendExceptionTag(tag, UlsMapping.LogCategoryToUlsCategory(category), exception, message, data);
	}

	void IExceptionReportingAdapter.ReportExceptionTag(uint tag, LogCategory category, Exception exception, string message)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendExceptionTag(tag, UlsMapping.LogCategoryToUlsCategory(category), exception, message);
	}

	void IExceptionReportingAdapter.ReportOnExceptionTag(uint tag, LogCategory category, string message, bool rethrowException, Microsoft.Office.Web.Common.TryBlock tryBlock, Microsoft.Office.Web.Common.CatchBlock catchBlock, Microsoft.Office.Web.Common.FinallyBlock finallyBlock)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendWatsonOnExceptionTag(tag, UlsMapping.LogCategoryToUlsCategory(category), message, rethrowException, delegate
		{
			tryBlock();
		}, (catchBlock == null) ? null : ((Microsoft.Office.Server.Diagnostics.CatchBlock)delegate(Exception e)
		{
			catchBlock(e);
		}), (finallyBlock == null) ? null : ((Microsoft.Office.Server.Diagnostics.FinallyBlock)delegate
		{
			finallyBlock();
		}));
	}

	void IWacExceptionReportingAdapter.ReportUnhandledExceptionTagRemoteProcess(Process process, uint nativeThreadId, uint tag, LogCategory category, ref WacBucketParameters wacBucket)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		ULS.BucketParameters bucketParameters = new ULS.BucketParameters
		{
			fInited = wacBucket.fInited,
			eventTypeName = wacBucket.eventTypeName,
			dw1 = wacBucket.dw1,
			dw2 = wacBucket.dw2,
			dw3 = wacBucket.dw3,
			dw4 = wacBucket.dw4,
			dw5 = wacBucket.dw5,
			dw6 = wacBucket.dw6,
			dw7 = wacBucket.dw7,
			dw8 = wacBucket.dw8,
			dw9 = wacBucket.dw9,
			p1 = wacBucket.p1,
			p2 = wacBucket.p2,
			p3 = wacBucket.p3,
			p4 = wacBucket.p4,
			p5 = wacBucket.p5,
			p6 = wacBucket.p6,
			p7 = wacBucket.p7,
			p8 = wacBucket.p8,
			p9 = wacBucket.p9
		};
		Log.TraceTag(1832021091u, Log.Category.Generic, Log.Level.Error, "{0}: Unhandled exception", process.ToModulePidTraceString());
		ULS.SendExceptionTagRemoteProcess(process, nativeThreadId, tag, UlsMapping.LogCategoryToUlsCategory(category), ref bucketParameters);
	}
}
