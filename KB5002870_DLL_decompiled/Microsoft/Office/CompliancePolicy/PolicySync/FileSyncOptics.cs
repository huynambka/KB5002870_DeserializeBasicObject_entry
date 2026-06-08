using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using System.Text;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;

namespace Microsoft.Office.CompliancePolicy.PolicySync;

public class FileSyncOptics : IDisposable
{
	public const string FileSyncOpticsDataTag = "FileSyncOpticsData";

	private readonly ExecutionLog logger;

	public string TenantIdString { get; set; }

	public bool IsSyncSuccessful { get; set; }

	public TimeSpan? WebServiceLatency { get; set; }

	public TimeSpan? DataPersistenceLatency { get; set; }

	public Exception ErrorType { get; set; }

	public string SyncSvcUrl { get; set; }

	public ConfigurationObjectType SyncType { get; set; }

	private Stopwatch Stopwatch { get; set; }

	public FileSyncOptics(ExecutionLog logger)
	{
		Stopwatch = Stopwatch.StartNew();
		this.logger = logger;
	}

	public void Dispose()
	{
		Stopwatch.Stop();
		logger.LogInformation("UnifiedPolicyFileSyncAgent", TenantIdString, null, "FileSyncOpticsData", GetCustomData());
	}

	private KeyValuePair<string, object>[] GetCustomData()
	{
		return new KeyValuePair<string, object>[8]
		{
			new KeyValuePair<string, object>("TenantId", TenantIdString ?? string.Empty),
			new KeyValuePair<string, object>("IsSyncSuccessful", IsSyncSuccessful ? "1" : "0"),
			new KeyValuePair<string, object>("SyncType", SyncType.ToString()),
			new KeyValuePair<string, object>("TotalSyncLatencyMs", Stopwatch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture)),
			new KeyValuePair<string, object>("WebServiceLatencyMs", (!WebServiceLatency.HasValue) ? "-1" : WebServiceLatency.Value.TotalMilliseconds.ToString(CultureInfo.InvariantCulture)),
			new KeyValuePair<string, object>("DataPersistenceLatencyMs", (!DataPersistenceLatency.HasValue) ? "-1" : DataPersistenceLatency.Value.TotalMilliseconds.ToString(CultureInfo.InvariantCulture)),
			new KeyValuePair<string, object>("SyncSvcUrl", SyncSvcUrl ?? string.Empty),
			new KeyValuePair<string, object>("ErrorDetails", FormatFileSyncException(ErrorType))
		};
	}

	private string FormatFileSyncException(Exception exception)
	{
		StringBuilder stringBuilder = new StringBuilder();
		while (exception != null)
		{
			if (stringBuilder.Length != 0)
			{
				stringBuilder.Append("+");
			}
			stringBuilder.Append(InternalFormatException(exception));
			exception = exception.InnerException;
		}
		return stringBuilder.ToString();
	}

	private string InternalFormatException(Exception exception)
	{
		if (exception is AuthenticationException || exception is WebException || exception is HttpRequestException || exception is ArgumentException || exception is SyncAgentTransientException || exception is SyncAgentPermanentException)
		{
			return $"{DefaultFormatException(exception)}[{exception.Message}]";
		}
		if (exception is AggregateException ex)
		{
			return DefaultFormatException(ex.Flatten());
		}
		return DefaultFormatException(exception);
	}

	private string DefaultFormatException(Exception exception)
	{
		if (exception == null)
		{
			return string.Empty;
		}
		return exception.GetType().ToString();
	}
}
