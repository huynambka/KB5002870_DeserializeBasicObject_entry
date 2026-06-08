using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Caching;
using System.Threading.Tasks;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

public class DLPExpressLaneClient : IDLPExpressLaneClient, IDisposable
{
	private const string LogCategory = "DLPExpressLaneClient";

	private const int DefaultApiVersion = 1;

	private const int LongRunTaskLifeTimeInMsec = 5000;

	private object _lastClientContext;

	private DLPExpressLaneTaskManager _taskManager;

	private bool _disposed;

	private string applicationId;

	private bool sendDataInBatch;

	private FrontEndUriCachingProvider FrontEndUriCache;

	private DocRecordsCachingProvider DocRecordsCache;

	public IClientConfigurationService Configuration { get; private set; }

	public IClientLoggingService ULS { get; private set; }

	public IFrontEndService FrontEndService { get; private set; }

	public IDiscoveryService DiscoveryService { get; private set; }

	public DLPExpressLaneClient(IClientConfigurationService configuration, IClientLoggingService logging, IFrontEndService frontEndService, IDiscoveryService discoveryService, bool sendDataInBatch)
	{
		Configuration = configuration;
		ULS = logging;
		FrontEndService = frontEndService;
		DiscoveryService = discoveryService;
		FrontEndUriCache = new FrontEndUriCachingProvider(FrontEndCacheEntryUpdate, logging);
		DocRecordsCache = new DocRecordsCachingProvider(SendDocRecordsInBatch, logging);
		_taskManager = new DLPExpressLaneTaskManager(logging, cancelLongRunTasks: true, 5000);
		applicationId = Configuration.GetApplicationId();
		this.sendDataInBatch = sendDataInBatch;
	}

	public PullResults Pull(object context, Guid databaseId)
	{
		return PullInternal(context, databaseId, Guid.Empty);
	}

	public Task<PullResults> PullAsync(object context, Guid databaseId)
	{
		throw new NotImplementedException("PullAsync is not implemented yet.");
	}

	public PullResults Pull(object context, Guid databaseId, Guid transactionId)
	{
		if (transactionId == Guid.Empty)
		{
			throw new DLPExpressLaneInvalidArgumentException("transactionId should not be Empty Guid");
		}
		ULS.SendTraceTag(17949707u, "DLPExpressLaneClient", TraceEventType.Information, "Transaction:{0} Status:Continue Location:Pull", transactionId);
		return PullInternal(context, databaseId, transactionId);
	}

	public Task<PullResults> PullAsync(object context, Guid databaseId, Guid transactionId)
	{
		throw new NotImplementedException("PullAsync is not implemented yet.");
	}

	internal PullResults PullInternal(object context, Guid databaseId, Guid transactionId)
	{
		_lastClientContext = context;
		bool isNewTransaction = false;
		if (transactionId == Guid.Empty)
		{
			transactionId = Guid.NewGuid();
			isNewTransaction = true;
			ULS.SendTraceTag(17949708u, "DLPExpressLaneClient", TraceEventType.Information, "Transaction:{0} Status:StartNew Localtion:PullInternal", transactionId);
		}
		Uri item = FrontEndUriCache.GetItem();
		if (item == null)
		{
			ULS.SendTraceTag(17949709u, "DLPExpressLaneClient", TraceEventType.Verbose, "Not find Front End service endpoint in cache, asking discovery service");
			item = DiscoveryService.GetServiceInstance(context, transactionId, applicationId, 1);
			FrontEndService.ServiceEndpoint = item;
		}
		GetDocRecordsResult docRecords = FrontEndService.GetDocRecords(context, transactionId, isNewTransaction, databaseId, 1);
		PullResults pullResults = new PullResults();
		pullResults.DocRecords = docRecords.DocRecords;
		pullResults.TransactionId = transactionId;
		pullResults.HasMoreRecords = docRecords.HasMoreRecords;
		return pullResults;
	}

	public void Push(object context, SPComplianceDocRecord docRecord)
	{
		PreparePush(context, out var transactionId, out var frontEndSvcEndpoint);
		if (frontEndSvcEndpoint == null)
		{
			ULS.SendTraceTag(17949710u, "DLPExpressLaneClient", TraceEventType.Verbose, "Not find Front End service endpoint in cache, asking discovery service");
			frontEndSvcEndpoint = DiscoveryService.GetServiceInstance(context, transactionId, applicationId, 1);
			FrontEndService.ServiceEndpoint = frontEndSvcEndpoint;
		}
		if (sendDataInBatch)
		{
			DocRecordsCache.AddItem(docRecord, Configuration.DocRecordsCacheTimeout, Configuration.DocRecordsCacheLimitInBufferSize);
			return;
		}
		FrontEndService.PostDocRecords(context, transactionId, new List<SPComplianceDocRecord> { docRecord }, 1);
	}

	public async Task PushAsync(object context, SPComplianceDocRecord docRecord)
	{
		PreparePush(context, out var transactionId, out var frontEndSvcEndpoint);
		if (frontEndSvcEndpoint == null)
		{
			ULS.SendTraceTag(17949711u, "DLPExpressLaneClient", TraceEventType.Verbose, "Not find Front End service endpoint in cache, asking discovery service");
			frontEndSvcEndpoint = await DiscoveryService.GetServiceInstanceAsync(context, transactionId, applicationId, 1);
			FrontEndService.ServiceEndpoint = frontEndSvcEndpoint;
		}
		if (sendDataInBatch)
		{
			await DocRecordsCache.AddItemAsync(docRecord, Configuration.DocRecordsCacheTimeout, Configuration.DocRecordsCacheLimitInBufferSize);
			return;
		}
		await FrontEndService.PostDocRecordsAsync(context, transactionId, new List<SPComplianceDocRecord> { docRecord }, 1);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && !_disposed)
		{
			ULS.SendTraceTag(17642011u, "DLPExpressLaneClient", TraceEventType.Verbose, "Disposing...");
			DocRecordsCache.Dispose();
			FrontEndUriCache.Dispose();
			_taskManager.Dispose();
			_disposed = true;
		}
	}

	private void SendDocRecordsInBatch(DocRecordsCacheCallbackReason reason, IEnumerable<SPComplianceDocRecord> docRecords, Guid transactionId)
	{
		ULS.SendTraceTag(17642012u, "DLPExpressLaneClient", TraceEventType.Information, "Transaction:{0} NumberOfRecords:{1} Reason:{2} Location:SendDocRecordsInBatch", transactionId, docRecords.Count(), reason);
		object lastClientContext = _lastClientContext;
		try
		{
			FrontEndService.PostDocRecords(lastClientContext, transactionId, docRecords, 1);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17642013u, "DLPExpressLaneClient", TraceEventType.Critical, "TransactionId:{0} Status:Faulted Exception:{1}]", transactionId, ex);
		}
	}

	internal void FrontEndCacheEntryUpdate(CacheEntryUpdateArguments args)
	{
		object lastClientContext = _lastClientContext;
		string value = applicationId;
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(17949712u, "DLPExpressLaneClient", TraceEventType.Warning, "Cannot update front end uri because there has no application id");
			return;
		}
		Guid guid = Guid.NewGuid();
		try
		{
			ULS.SendTraceTag(17949713u, "DLPExpressLaneClient", TraceEventType.Information, "Transaction:{0} Status:StartNew Location:FrontEndCacheEntryUpdate", guid);
			Uri serviceInstance = DiscoveryService.GetServiceInstance(lastClientContext, guid, value, 1);
			FrontEndUriCache.SetItem(serviceInstance, Configuration.FrontEndUriCacheTimeout);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17642015u, "DLPExpressLaneClient", TraceEventType.Warning, "Transaction:{0} Status:Faulted Exception:{1}", guid, ex);
		}
	}

	private void PreparePush(object context, out Guid transactionId, out Uri frontEndSvcEndpoint)
	{
		_lastClientContext = context;
		transactionId = Guid.NewGuid();
		ULS.SendTraceTag(17949714u, "DLPExpressLaneClient", TraceEventType.Information, "Transaction:{0} Status:StartNew Location:PreparePush", transactionId);
		frontEndSvcEndpoint = FrontEndUriCache.GetItem();
	}
}
