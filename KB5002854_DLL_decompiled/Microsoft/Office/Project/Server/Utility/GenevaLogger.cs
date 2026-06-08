using System;
using System.Diagnostics;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.GlobalEnums;
using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.Utility;

internal static class GenevaLogger
{
	internal static void LogGenevaEvent(IPlatformContext context, SPFeatureId featureId, string operationIdSuffix, int latencyMs, QosErrorType errorType, string errorCode, Guid? correlationId = null, string errorInfo = null)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (context != null && context.Site != null && context.Site.Url != null)
		{
			try
			{
				string host = new Uri(context.Site.Url).Host;
				if (host.StartsWith("a830edad9050849xamhb"))
				{
					return;
				}
			}
			catch (Exception exception)
			{
				context.Error.SendExceptionTag(23950859u, ULSCat.msoulscat_PS_ProjectOperations, exception, "Exception while checking url hostname");
			}
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		try
		{
			IncomingRequestQosEvent e = InitEvent(context, featureId, operationIdSuffix, latencyMs, errorType, errorCode, correlationId, errorInfo);
			SPLogger.LogEvent(e, SPLogLevel.Information, "LogGenevaEvent", "d:\\dbs\\el\\zlt\\dev\\projectserver\\platform\\pltcore\\Utility\\GenevaLogger.cs", 47);
		}
		catch (Exception exception2)
		{
			context.Error.SendExceptionTag(22602896u, ULSCat.msoulscat_PS_ProjectOperations, exception2, "Exception while logging {0}, {1} to Geneva", featureId, operationIdSuffix);
		}
		stopwatch.Stop();
		if (stopwatch.ElapsedMilliseconds > 1000)
		{
			context.Error.SendTraceTag(22602897u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Geneva logging for {0}, {1} took > 1 sec. Total time: {2} ms", featureId, operationIdSuffix, stopwatch.ElapsedMilliseconds);
		}
		else
		{
			context.Error.SendTraceTag(22602898u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Geneva logging for {0}, {1} took {2} ms", featureId, operationIdSuffix, stopwatch.ElapsedMilliseconds);
		}
	}

	private static IncomingRequestQosEvent InitEvent(IPlatformContext context, SPFeatureId featureId, string operationIdSuffix, int latencyMs, QosErrorType errorType, string errorCode, Guid? correlationId, string errorInfo)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		Guid guid = ((context.Site == null || context.Site.SiteSubscription == null) ? Guid.Empty : SPSiteSubscriptionIdentifier.op_Implicit(context.Site.SiteSubscription.Id));
		string text = ((context.Site == null) ? null : context.Site.ID.ToString());
		SPOperationId operationId = GetOperationId(featureId, operationIdSuffix);
		IncomingRequestQosEvent val = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)operationId), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.Project), NullableEnum.op_Implicit((Enum)featureId), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), NullableEnum.op_Implicit((Enum)null), false, text, guid, correlationId.HasValue ? correlationId.Value : context.CorrelationId);
		((QosEventBase)val).LatencyMs = latencyMs;
		int num = 0;
		string text2 = ((operationId == SPOperationId.Unknown) ? operationIdSuffix : errorInfo);
		((QosEventBase)val).SetResult(errorType, errorCode, num, text2);
		return val;
	}

	private static SPOperationId GetOperationId(SPFeatureId featureId, string operationIdSuffix)
	{
		string value = string.Join("_", featureId, operationIdSuffix);
		if (!Enum.TryParse<SPOperationId>(value, out var result))
		{
			return SPOperationId.Unknown;
		}
		return result;
	}
}
