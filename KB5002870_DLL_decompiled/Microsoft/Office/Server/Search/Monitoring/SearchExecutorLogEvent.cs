using System;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Monitoring;

public class SearchExecutorLogEvent
{
	public string ClientFunction { get; set; }

	public string ClientFunctionDetails { get; set; }

	public string ClientType { get; set; }

	public Guid CorrelationId { get; set; }

	public string ExecutionFlags { get; set; }

	public string Exception { get; set; }

	public string ExceptionMessage { get; set; }

	public bool IsSuccessful { get; set; }

	public long LatencyTotal { get; set; }

	public long LatencyExecute { get; set; }

	public long LatencyPostExecute { get; set; }

	public long LatencyPreExecute { get; set; }

	public long LatencyPreExecuteBindTokens { get; set; }

	public long LatencyPreExecuteFetchParameters { get; set; }

	public long LatencyPreExecuteSecureStoreCredential { get; set; }

	public SearchExecutorOperation OperationType { get; set; }

	public Guid SiteSubscriptionId { get; set; }

	public int TotalQueries { get; set; }

	public SearchExecutorLogEvent(SearchExecutorOperation operation)
	{
		ClientFunction = string.Empty;
		ClientFunctionDetails = string.Empty;
		ClientType = string.Empty;
		CorrelationId = Guid.Empty;
		Exception = string.Empty;
		ExceptionMessage = string.Empty;
		ExecutionFlags = string.Empty;
		IsSuccessful = false;
		LatencyTotal = 0L;
		LatencyExecute = 0L;
		LatencyPostExecute = 0L;
		LatencyPreExecute = 0L;
		LatencyPreExecuteBindTokens = 0L;
		LatencyPreExecuteFetchParameters = 0L;
		LatencyPreExecuteSecureStoreCredential = 0L;
		OperationType = operation;
		SiteSubscriptionId = Guid.Empty;
		TotalQueries = 0;
	}

	public override string ToString()
	{
		return $"CF:{Sanitize(ClientFunction)},CFD:{Sanitize(ClientFunctionDetails)},CT:{Sanitize(ClientType)},CID:{CorrelationId},EX:{Exception},EM:{ExceptionMessage},EF:{ExecutionFlags},IS:{IsSuccessful},LT:{LatencyTotal},LE:{LatencyExecute}LPOE:{LatencyPostExecute},LPRE:{LatencyPreExecute},LPREB:{LatencyPreExecuteBindTokens},LPREF:{LatencyPreExecuteFetchParameters},LPRES:{LatencyPreExecuteSecureStoreCredential},O:{OperationType.ToString()},SS:{SiteSubscriptionId}";
	}

	public void WriteLog()
	{
		SearchCilLogger.LogEvent(this);
		ULS.SendTraceTag(36454547u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.Medium, "SearchExecutorLogEvent : [{0}]", ToString());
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
