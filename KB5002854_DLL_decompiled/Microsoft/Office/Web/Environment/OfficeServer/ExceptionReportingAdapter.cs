using System;
using System.Collections.Generic;
using System.Diagnostics;
using Common;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common;
using Microsoft.Office.Web.Common.EnvironmentAdapters;

namespace Microsoft.Office.Web.Environment.OfficeServer;

public class ExceptionReportingAdapter : ExceptionReportingAdapterBase, IWacExceptionReportingAdapter, IExceptionReportingAdapter
{
	public virtual void ReportClientException(string productName, string message, string filename, int lineNumber, int columnNumber, string client, string stack, string clientAppVersion, OfficeAppType appType, OfficeAppMode appMode, bool deobfuscateWithSourceMaps, Dictionary<string, object> sessionData)
	{
		throw new NotImplementedException("This environment has alternate methods of client error handling");
	}

	public override void ReportOnExceptionTag(uint tag, LogCategory category, string message, bool rethrowException, Microsoft.Office.Web.Common.TryBlock tryBlock, Microsoft.Office.Web.Common.CatchBlock catchBlock, Microsoft.Office.Web.Common.FinallyBlock finallyBlock)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (tryBlock == null)
		{
			Log.ShipAssertTag(tag, category, condition: false, "ReportOnException was not given a try block for this tag!");
			Log.ShipAssertTag(885148u, category, condition: false, "ReportOnException was not given a try block!");
			return;
		}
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

	public override void ReportExceptionTag(uint tag, LogCategory category, Exception exception, string message)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendExceptionTag(tag, UlsMapping.LogCategoryToUlsCategory(category), exception, message);
	}

	public override void ReportExceptionTag(uint tag, LogCategory category, Exception exception, string formatString, params object[] data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendExceptionTag(tag, UlsMapping.LogCategoryToUlsCategory(category), exception, formatString, data);
	}

	public virtual void ReportUnhandledExceptionTagRemoteProcess(Process process, uint nativeThreadId, uint tag, LogCategory category, ref WacBucketParameters bucketParameters)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		GetUlsBucketParameters(ref bucketParameters, out var ulsBucketParameters);
		ULS.SendExceptionTagRemoteProcess(process, nativeThreadId, tag, UlsMapping.LogCategoryToUlsCategory(category), ref ulsBucketParameters);
	}

	private static void GetUlsBucketParameters(ref WacBucketParameters bucketParameters, out ULS.BucketParameters ulsBucketParameters)
	{
		ulsBucketParameters = default(ULS.BucketParameters);
		ulsBucketParameters.fInited = bucketParameters.fInited;
		ulsBucketParameters.eventTypeName = bucketParameters.eventTypeName;
		ulsBucketParameters.p1 = bucketParameters.p1;
		ulsBucketParameters.p2 = bucketParameters.p2;
		ulsBucketParameters.p3 = bucketParameters.p3;
		ulsBucketParameters.p4 = bucketParameters.p4;
		ulsBucketParameters.p5 = bucketParameters.p5;
		ulsBucketParameters.p6 = bucketParameters.p6;
		ulsBucketParameters.p7 = bucketParameters.p7;
		ulsBucketParameters.p8 = bucketParameters.p8;
		ulsBucketParameters.p9 = bucketParameters.p9;
		ulsBucketParameters.dw1 = bucketParameters.dw1;
		ulsBucketParameters.dw2 = bucketParameters.dw2;
		ulsBucketParameters.dw3 = bucketParameters.dw3;
		ulsBucketParameters.dw4 = bucketParameters.dw4;
		ulsBucketParameters.dw5 = bucketParameters.dw5;
		ulsBucketParameters.dw6 = bucketParameters.dw6;
		ulsBucketParameters.dw7 = bucketParameters.dw7;
		ulsBucketParameters.dw8 = bucketParameters.dw8;
		ulsBucketParameters.dw9 = bucketParameters.dw9;
	}
}
