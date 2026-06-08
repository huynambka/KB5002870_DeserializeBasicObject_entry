using System;
using System.Globalization;
using System.IO;
using Cobalt.AllMetrics;

namespace Cobalt;

public class ConciseLogEntry
{
	public enum FileOperationType
	{
		FullFileDownload,
		PartialFileDownload,
		FullFileUpload,
		PartialFileUpload,
		NoChanges,
		Unknown
	}

	internal const string LastPartialRoundtrip = "**LAST PARTIAL MULTI-ROUNDTRIP**";

	internal const string PartialRoundtrip = "**PARTIAL MULTI-ROUNDTRIP**";

	internal const string PutChanges = "PutChanges";

	internal const string QueryChanges = "QueryChanges";

	internal const string SingleRoundtrip = "**SINGLE ROUNDTRIP**";

	public int? AnalyzeInflectionPointTime { get; private set; }

	public int? BlobReadTime { get; private set; }

	public int? BlobWriteTime { get; private set; }

	public ulong? ChainDataRewritten { get; private set; }

	public ulong? ChainDataOptimized { get; private set; }

	public string ClientAgentId { get; private set; }

	public BuildNumber? ClientBuild { get; private set; }

	public string ClientDescription { get; private set; }

	public string ClientPlatformId { get; private set; }

	public uint? ClientScenario { get; private set; }

	public UserAgentClient.ClientInfo? ClientType { get; private set; }

	public int? DataElementHashesOnly { get; private set; }

	public int? DataElementNodeIterations { get; private set; }

	public int? DataElementsReturned { get; private set; }

	public int? DeletedBlobs { get; private set; }

	public ulong? EffectiveReadBlobBytes { get; private set; }

	public ulong? EffectiveWrittenBlobBytes { get; private set; }

	public Exception Error { get; private set; }

	public int? FileHashingBlobs { get; private set; }

	public ulong? FileHashingBlobBytes { get; private set; }

	public int? FileHashesComputed { get; private set; }

	public int? FileHashTime { get; private set; }

	public ulong? InflectionDataRewritten { get; private set; }

	public ulong? InflectionDataOptimized { get; private set; }

	public bool? InflectionPointRefactor { get; private set; }

	public int? InflectionPointTime { get; private set; }

	public string LoggingTag { get; private set; }

	public uint? LogicalSqlReads { get; private set; }

	public string OfficeBuild { get; private set; }

	public ulong? MrtId { get; private set; }

	public bool? MultiSessionSupported { get; private set; }

	public long? NewFileSize { get; private set; }

	public long? OldFileSize { get; private set; }

	public FileOperationType OperationType { get; private set; }

	public string PartitionId { get; private set; }

	public ulong? ProcessorTime { get; private set; }

	public int? QueriedBlobs { get; private set; }

	public ulong? QueriedBlobBytes { get; private set; }

	public string QueryChangesFilter { get; private set; }

	public int? ReadBlobs { get; private set; }

	public ulong? ReadBlobBytes { get; private set; }

	public ulong? RefactoredDataDownloaded { get; private set; }

	public ulong? RepeatInterval { get; private set; }

	public string RequestResult { get; private set; }

	public ulong? RequestPriority { get; private set; }

	public long? RequestSize { get; private set; }

	public string RequestType { get; private set; }

	public long? ResponseSize { get; private set; }

	public string RoundtripType { get; private set; }

	public string ThrottlingReason { get; private set; }

	public long? TotalRequestTime { get; private set; }

	public bool? UpgradeSucceeded { get; private set; }

	public int? UpgradeTime { get; private set; }

	public string Url { get; private set; }

	public string Username { get; private set; }

	public int? WrittenBlobs { get; private set; }

	public ulong? WrittenBlobBytes { get; private set; }

	public string FileExtension
	{
		get
		{
			try
			{
				Uri uri = new Uri(Url);
				return Path.GetExtension(uri.AbsolutePath);
			}
			catch (UriFormatException)
			{
				return string.Empty;
			}
		}
	}

	private ConciseLogEntry(string url, string userName, string requestType, string roundtripType, FileOperationType operationType, string requestError, FilePartitionId partitionId, ulong requestPriority, string queryChangesFilter, CellRequestConciseLoggingMetrics conciseMetrics, ResourceConsumptionMetrics resourceConsumptionMetrics, HostBlobStoreMetrics storeMetrics, UserAgent agent, BuildNumber? buildNumber, string loggingTag = null)
	{
		RequestSize = 0L;
		ResponseSize = 0L;
		TotalRequestTime = 0L;
		bool flag = string.Equals(requestType, "QueryChanges", StringComparison.OrdinalIgnoreCase);
		bool flag2 = string.Equals(roundtripType, "**SINGLE ROUNDTRIP**", StringComparison.OrdinalIgnoreCase);
		bool flag3 = !flag && string.Equals(requestType, "PutChanges", StringComparison.OrdinalIgnoreCase);
		PartitionId = GetPartitionId(partitionId);
		Username = userName;
		Url = url;
		if (agent != null)
		{
			ClientAgentId = ((agent.Client != null) ? agent.Client.Id : null);
			ClientDescription = agent.Description;
			ClientType = ((agent.Client != null) ? agent.Client.TheClientInfo : UserAgentClient.ClientInfo.None);
			ClientPlatformId = ((agent.Platform != null) ? agent.Platform.Id : null);
			ClientBuild = agent.ClientBuildNumber;
		}
		OfficeBuild = (buildNumber.HasValue ? buildNumber.Value.ToString() : null);
		RequestType = requestType;
		RoundtripType = roundtripType;
		OperationType = operationType;
		RequestPriority = requestPriority;
		RequestResult = (string.IsNullOrEmpty(requestError) ? "Success" : requestError);
		QueryChangesFilter = GetQueryChangesFilter(queryChangesFilter);
		checked
		{
			if (conciseMetrics != null)
			{
				RequestSize = conciseMetrics.RequestStreamSize;
				ResponseSize = conciseMetrics.ResponseStreamSize;
				ThrottlingReason = ((conciseMetrics.ThrottlingReason != ThrottleReason.None) ? conciseMetrics.ThrottlingReason.ToString() : null);
				ClientScenario = conciseMetrics.RoundtripClientScenario.GetUInt32Value();
				RepeatInterval = ((conciseMetrics.RepeatIntervalInSeconds != 0) ? new ulong?(conciseMetrics.RepeatIntervalInSeconds) : ((ulong?)null));
				MrtId = ((conciseMetrics.MrtId != 0) ? new ulong?(conciseMetrics.MrtId) : ((ulong?)null));
				MultiSessionSupported = ((flag3 && !flag2) ? new bool?(conciseMetrics.WasMultiSessionTransactionSupported) : ((bool?)null));
				LoggingTag = ((!string.IsNullOrEmpty(loggingTag)) ? loggingTag : null);
				if (partitionId == FilePartitionId.Content)
				{
					OldFileSize = (conciseMetrics.OldFileSize.HasValue ? conciseMetrics.OldFileSize : ((long?)null));
					NewFileSize = ((!flag && conciseMetrics.NewFileSize.HasValue) ? conciseMetrics.NewFileSize : ((long?)null));
				}
				if (resourceConsumptionMetrics != null)
				{
					TotalRequestTime = (long)resourceConsumptionMetrics.WallClockTimeInMsec();
					LogicalSqlReads = 0u;
					ProcessorTime = resourceConsumptionMetrics.CpuTimeInMsec();
				}
				InflectionPointRefactor = conciseMetrics.RefactoredDataContainsInflectionPoint;
				RefactoredDataDownloaded = (flag ? new ulong?(conciseMetrics.RefactoredDataDownloaded) : ((ulong?)null));
				UpgradeSucceeded = conciseMetrics.UpgradeSucceeded.HasValue && conciseMetrics.UpgradeSucceeded.Value;
				AnalyzeInflectionPointTime = (int)conciseMetrics.AnalyzeInflectionPointInMilliseconds;
				if (conciseMetrics.ChainOptimizeDataRewritten != 0)
				{
					ChainDataRewritten = conciseMetrics.ChainOptimizeDataRewritten;
					ChainDataOptimized = conciseMetrics.ChainOptimizeDataOptimized;
				}
				if (conciseMetrics.InflectionPointDataRewritten != 0)
				{
					InflectionDataRewritten = conciseMetrics.InflectionPointDataRewritten;
					InflectionDataOptimized = conciseMetrics.InflectionPointDataOptimized;
					InflectionPointTime = (int)conciseMetrics.InflectionPointDurationInMilliseconds;
				}
				DataElementNodeIterations = ((conciseMetrics.DataElementGraphNodeIterationCount != 0) ? new int?(conciseMetrics.DataElementGraphNodeIterationCount) : ((int?)null));
				DataElementsReturned = ((conciseMetrics.DataElementsReturned != 0) ? new int?(conciseMetrics.DataElementsReturned) : ((int?)null));
				DataElementHashesOnly = ((conciseMetrics.DataElementsWithOnlyHashesReturned != 0) ? new int?(conciseMetrics.DataElementsWithOnlyHashesReturned) : ((int?)null));
				if (conciseMetrics.TimeSpentHashingFileInMilliseconds > 0 || conciseMetrics.FileDataHashesComputed > 0)
				{
					FileHashingBlobs = conciseMetrics.FileHashingBlobsRead;
					FileHashingBlobBytes = conciseMetrics.FileHashingBlobBytesRead;
					FileHashesComputed = conciseMetrics.FileDataHashesComputed;
					FileHashTime = (int)conciseMetrics.TimeSpentHashingFileInMilliseconds;
				}
			}
			if (storeMetrics != null)
			{
				QueriedBlobs = storeMetrics.ChangeQueriedBlobs;
				QueriedBlobBytes = storeMetrics.ChangeQueriedBlobBytes;
				ReadBlobs = storeMetrics.ReadBlobsFound;
				ReadBlobBytes = storeMetrics.ReadBlobBytes;
				EffectiveReadBlobBytes = storeMetrics.EffectiveReadBlobBytes;
				BlobReadTime = (int)storeMetrics.TimeToReadBlobsInMilliseconds;
				if (flag3)
				{
					WrittenBlobs = storeMetrics.WrittenBlobs;
					WrittenBlobBytes = storeMetrics.WrittenBlobBytes;
					EffectiveWrittenBlobBytes = storeMetrics.EffectiveWrittenBlobBytes;
					DeletedBlobs = storeMetrics.DeletedBlobs;
					BlobWriteTime = (int)storeMetrics.TimeToWriteBlobsInMilliseconds;
				}
			}
		}
	}

	private ConciseLogEntry(Exception e)
	{
		Error = e;
	}

	public static ConciseLogEntry Create(Request request, string userName, string loggingTag = null)
	{
		try
		{
			if (request == null)
			{
				return new ConciseLogEntry(new ArgumentNullException("request"));
			}
			GetRequestProperties(request, out var roundtripType, out var operationType, out var queryFilter);
			string docUrl = request.GenericRequestBatchOption.Input.DocUrl;
			string requestType = GetRequestType(request);
			string requestError = (request.CompletedSuccessfully ? null : request.Error.ToString());
			FilePartitionId partitionId = request.PartitionId;
			ulong requestPriority = request.WssCellRequestOption.Input.RequestPriority;
			CellRequestConciseLoggingMetrics metrics = request.GetMetrics<CellRequestConciseLoggingMetrics>();
			HostBlobStoreMetrics metrics2 = request.GetMetrics<HostBlobStoreMetrics>();
			ResourceConsumptionMetrics metrics3 = request.GetMetrics<ResourceConsumptionMetrics>();
			UserAgent userAgent = request.CoreRequestBatchOption.Input.UserAgent;
			BuildNumber value = ((userAgent != null) ? userAgent.ClientBuildNumber : default(BuildNumber));
			return new ConciseLogEntry(docUrl, userName, requestType, roundtripType, operationType, requestError, partitionId, requestPriority, queryFilter, metrics, metrics3, metrics2, userAgent, value, loggingTag);
		}
		catch (Exception e)
		{
			if (HostServices.Current.IsInternalHostException(e))
			{
				throw;
			}
			return new ConciseLogEntry(e);
		}
	}

	public static ConciseLogEntry Create(string url, string userName, string requestType, string roundtripType, FileOperationType operationType, string requestError, FilePartitionId partitionId, ulong requestPriority, string queryChangesFilter, CellRequestConciseLoggingMetrics conciseMetrics, ResourceConsumptionMetrics resourceConsumptionMetrics, HostBlobStoreMetrics storeMetrics, UserAgent agent, BuildNumber? buildNumber, string loggingTag = null)
	{
		try
		{
			return new ConciseLogEntry(url, userName, requestType, roundtripType, operationType, requestError, partitionId, requestPriority, queryChangesFilter, conciseMetrics, resourceConsumptionMetrics, storeMetrics, agent, buildNumber, loggingTag);
		}
		catch (Exception e)
		{
			if (HostServices.Current.IsInternalHostException(e))
			{
				throw;
			}
			return new ConciseLogEntry(e);
		}
	}

	private static string GetRequestType(Request request)
	{
		if (request != null)
		{
			Type type = request.GetType();
			if (type == typeof(QueryChangesRequest))
			{
				return "QueryChanges";
			}
			if (type == typeof(PutChangesRequest))
			{
				return "PutChanges";
			}
			if (type == typeof(QueryExpectedAccessRequest))
			{
				return "QueryExpectedAccess";
			}
			if (type == typeof(QueryDiagnosticStorageDumpRequest))
			{
				return "QueryRawStorageDump";
			}
			if (type == typeof(QueryDiagnosticInfoRequest))
			{
				return "QueryDiagnosticStorageInfo";
			}
			if (type == typeof(PutDiagnosticStorageDumpRequest))
			{
				return "PutRawStorageDump";
			}
			if (type == typeof(GetCollabVectorClockRequest))
			{
				return "GetCollabVectorClock";
			}
			return type.ToString().Replace("Request", string.Empty);
		}
		throw new ArgumentNullException("request");
	}

	private static string GetPartitionId(FilePartitionId filePartitionId)
	{
		if (filePartitionId == FilePartitionId.Content)
		{
			return "Default";
		}
		if (filePartitionId == FilePartitionId.CoauthMetadata)
		{
			return "Metadata";
		}
		if (filePartitionId == FilePartitionId.O14EditorsTable)
		{
			return "Editors";
		}
		return filePartitionId.GuidId.ToString("B");
	}

	private static string GetQueryChangesFilter(string rawFilter)
	{
		if (rawFilter != null && rawFilter.Length > 200)
		{
			return rawFilter.Remove(197) + "...";
		}
		return rawFilter;
	}

	private static void GetRequestProperties(Request request, out string roundtripType, out FileOperationType operationType, out string queryFilter)
	{
		queryFilter = null;
		QueryChangesRequest queryChangesRequest = request as QueryChangesRequest;
		PutChangesRequest putChangesRequest = request as PutChangesRequest;
		if (queryChangesRequest != null)
		{
			GetQueryRequestProperties(queryChangesRequest, out roundtripType, out operationType);
			queryFilter = ((queryChangesRequest.Input != null && queryChangesRequest.Input.TheFilter != null) ? queryChangesRequest.Input.TheFilter.ToString() : null);
		}
		else if (putChangesRequest != null)
		{
			GetPutRequestProperties(putChangesRequest, out roundtripType, out operationType);
		}
		else
		{
			roundtripType = "**SINGLE ROUNDTRIP**";
			operationType = FileOperationType.Unknown;
		}
	}

	private static void GetQueryRequestProperties(QueryChangesRequest request, out string roundtripType, out FileOperationType operationType)
	{
		roundtripType = ((request.Output != null && request.Output.IsPartialResult) ? "**PARTIAL MULTI-ROUNDTRIP**" : "**SINGLE ROUNDTRIP**");
		CellRequestConciseLoggingMetrics metrics = request.GetMetrics<CellRequestConciseLoggingMetrics>();
		if (metrics == null)
		{
			operationType = FileOperationType.Unknown;
		}
		else if (metrics.NoChanges)
		{
			operationType = FileOperationType.NoChanges;
		}
		else
		{
			operationType = (metrics.WasPartialRequest ? FileOperationType.PartialFileDownload : FileOperationType.FullFileDownload);
		}
	}

	private static void GetPutRequestProperties(PutChangesRequest request, out string roundtripType, out FileOperationType operationType)
	{
		if (request.Input.PutChangesType == PutChangesRequest.Type.Single)
		{
			roundtripType = "**SINGLE ROUNDTRIP**";
		}
		else
		{
			roundtripType = ((request.Input.PutChangesType == PutChangesRequest.Type.Partial) ? "**PARTIAL MULTI-ROUNDTRIP**" : "**LAST PARTIAL MULTI-ROUNDTRIP**");
		}
		CellRequestConciseLoggingMetrics metrics = request.GetMetrics<CellRequestConciseLoggingMetrics>();
		if (metrics == null)
		{
			operationType = FileOperationType.Unknown;
		}
		else
		{
			operationType = (metrics.WasPartialRequest ? FileOperationType.PartialFileUpload : FileOperationType.FullFileUpload);
		}
	}

	internal static string GetErrorString(Exception e)
	{
		if (e != null && e.Message != null)
		{
			return string.Format(CultureInfo.InvariantCulture, "Writing concise log threw error: {0}. ERROR HANDLED and IGNORED. Stack: {1}", new object[2]
			{
				e.Message.ToString(),
				e.StackTrace
			});
		}
		return "Writing concise log threw error: Unknown Error";
	}
}
