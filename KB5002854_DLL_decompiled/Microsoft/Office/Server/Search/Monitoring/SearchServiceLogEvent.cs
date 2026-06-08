using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Monitoring;

public class SearchServiceLogEvent
{
	public string ApplicationId { get; set; }

	public string CallStackPath { get; set; }

	public string ClientFunction { get; set; }

	public string ClientFunctionDetails { get; set; }

	public string ClientType { get; set; }

	public Guid CorrelationId { get; set; }

	public string Exception { get; set; }

	public string ExceptionMessage { get; set; }

	public string ExecutionFlags { get; set; }

	public bool IsFallbackQuery { get; set; }

	public bool IsPartial { get; set; }

	public bool IsSubstrateRouted { get; set; }

	public bool IsSuccessful { get; set; }

	public Guid SiteSubscriptionId { get; set; }

	public long SSAProxyLatency { get; set; }

	public SearchServiceProxyOperation OperationType { get; set; }

	public string UserAgent { get; set; }

	public string WorkflowPrincipalName { get; set; }

	public SearchServiceLogEvent()
	{
		ApplicationId = string.Empty;
		CallStackPath = string.Empty;
		ClientFunction = string.Empty;
		ClientFunctionDetails = string.Empty;
		ClientType = string.Empty;
		CorrelationId = Guid.Empty;
		Exception = string.Empty;
		ExceptionMessage = string.Empty;
		ExecutionFlags = string.Empty;
		IsFallbackQuery = false;
		IsPartial = false;
		IsSubstrateRouted = false;
		IsSuccessful = false;
		SiteSubscriptionId = Guid.Empty;
		SSAProxyLatency = 0L;
		OperationType = SearchServiceProxyOperation.Local;
		UserAgent = string.Empty;
		WorkflowPrincipalName = string.Empty;
	}

	public override string ToString()
	{
		return $"CF:{Sanitize(ClientFunction)},CFD:{Sanitize(ClientFunctionDetails)},CT:{Sanitize(ClientType)},CI:{CorrelationId},EX:{Exception},IF:{IsFallbackQuery},IP:{IsPartial},IS:{IsSuccessful},SSID:{SiteSubscriptionId},L:{SSAProxyLatency},OT:{OperationType},EM:{Sanitize(ExceptionMessage)},AI:{ApplicationId},CS:{CallStackPath},EF:{Sanitize(ExecutionFlags)},SR:{IsSubstrateRouted},UA:{Sanitize(UserAgent)},WPN:{WorkflowPrincipalName}";
	}

	public void WriteLog()
	{
		SearchCilLogger.LogEvent(this);
		ULS.SendTraceTag(35190173u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchServiceLogEvent : [{0}]", ToString());
	}

	private string Sanitize(string input)
	{
		if (!string.IsNullOrWhiteSpace(input))
		{
			return input.Replace(",", "#").Replace(":", "%");
		}
		return string.Empty;
	}
}
