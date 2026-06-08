using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Office.Compliance.Policy.DLP.XPL.Client;

internal class DocRecordsCachingProvider : IDisposable
{
	private const int DefaultTimeoutMsec = 5000;

	private const string LogCategory = "DocRecordsCachingProvider";

	private readonly IClientLoggingService ULS;

	private readonly DocRecordsCachingCallback _processCallback;

	private readonly Dictionary<string, Tuple<SPComplianceDocRecord, int>> _cache = new Dictionary<string, Tuple<SPComplianceDocRecord, int>>(StringComparer.OrdinalIgnoreCase);

	private int _cacheSize;

	private readonly ReaderWriterLock _rwLock = new ReaderWriterLock();

	private int RwLockTimeoutMsec = 500;

	private Guid _tranactionId = Guid.NewGuid();

	private Timer _timer;

	private DocRecordsCacheTimerStatus _timerStatus;

	private int _timeoutMsec = 5000;

	private bool _disposed;

	public DocRecordsCachingProvider(DocRecordsCachingCallback processCallback, IClientLoggingService logging)
	{
		_processCallback = processCallback;
		_timer = new Timer(OnExpiration, null, -1, -1);
		_timerStatus = DocRecordsCacheTimerStatus.Stopped;
		ULS = logging;
	}

	public async Task AddItemAsync(SPComplianceDocRecord newRecord, int timeoutMsec, int maxCacheSize)
	{
		if (newRecord == null)
		{
			throw new ArgumentNullException("newRecord");
		}
		Task task = Task.Run(delegate
		{
			AddItem(newRecord, timeoutMsec, maxCacheSize);
		});
		await task.ConfigureAwait(continueOnCapturedContext: false);
	}

	public void AddItem(SPComplianceDocRecord newRecord, int timeoutMsec, int maxCacheSize)
	{
		string text = newRecord.ItemUniqueId.Value.ToString("D");
		List<SPComplianceDocRecord> recordsToSend = null;
		Guid transactionIdToSend = Guid.Empty;
		SetTimeoutValueIfNecessary(timeoutMsec);
		try
		{
			_rwLock.AcquireWriterLock(RwLockTimeoutMsec);
			try
			{
				ULS.SendTraceTag(17642001u, "DocRecordsCachingProvider", TraceEventType.Information, "AddItem [ItemId:{0}, TransactionId:{1}]", text, _tranactionId);
				int sizeEstimation = newRecord.SizeEstimation;
				Tuple<SPComplianceDocRecord, int> value = new Tuple<SPComplianceDocRecord, int>(newRecord, sizeEstimation);
				if (_cache.ContainsKey(text))
				{
					Tuple<SPComplianceDocRecord, int> tuple = _cache[text];
					SPComplianceDocRecord item = tuple.Item1;
					int item2 = tuple.Item2;
					_cacheSize -= item2;
					ULS.SendTraceTag(17642002u, "DocRecordsCachingProvider", TraceEventType.Warning, "Found old document record with same id in cache. [OldRecord: {0}, NewRecord:{1}]", item.LogValue, newRecord.LogValue);
				}
				_cache[text] = value;
				_cacheSize += sizeEstimation;
				if (IsCacheFull(maxCacheSize))
				{
					TakeCachedItems(out recordsToSend, out transactionIdToSend);
				}
				EnsureProperTimerStatus();
			}
			finally
			{
				_rwLock.ReleaseWriterLock();
			}
		}
		catch (ApplicationException innerException)
		{
			throw new DLPExpressLaneException(string.Format(CultureInfo.InvariantCulture, "DocRecordsCachingProvider::AddItem writer locking failed [Record: {0}]", new object[1] { newRecord.LogValue }), innerException);
		}
		if (recordsToSend != null && recordsToSend.Any())
		{
			ULS.SendTraceTag(17949704u, "DocRecordsCachingProvider", TraceEventType.Information, "Transaction:{0} Status:PrepareToSend Location:AddItem", transactionIdToSend);
			_processCallback(DocRecordsCacheCallbackReason.Full, recordsToSend, transactionIdToSend);
		}
	}

	public virtual void Dispose()
	{
		if (!_disposed)
		{
			ULS.SendTraceTag(17642003u, "DocRecordsCachingProvider", TraceEventType.Verbose, "Disposing...");
			_timer.Dispose();
			_disposed = true;
		}
	}

	private void OnExpiration(object data)
	{
		List<SPComplianceDocRecord> recordsToSend = null;
		Guid transactionIdToSend = Guid.Empty;
		try
		{
			_rwLock.AcquireWriterLock(RwLockTimeoutMsec);
			try
			{
				TakeCachedItems(out recordsToSend, out transactionIdToSend);
				EnsureProperTimerStatus();
			}
			finally
			{
				_rwLock.ReleaseWriterLock();
			}
		}
		catch (ApplicationException innerException)
		{
			throw new DLPExpressLaneException("DocRecordsCachingProvider::OnExpiration writer locking failed", innerException);
		}
		if (recordsToSend != null && recordsToSend.Any())
		{
			ULS.SendTraceTag(17949705u, "DocRecordsCachingProvider", TraceEventType.Information, "Transaction:{0} Status:PrepareToSend Location:OnExpiration", transactionIdToSend);
			_processCallback(DocRecordsCacheCallbackReason.Expired, recordsToSend, transactionIdToSend);
		}
	}

	private void SetTimeoutValueIfNecessary(int timeoutMsec)
	{
		if (timeoutMsec != _timeoutMsec)
		{
			if (timeoutMsec > 0)
			{
				ULS.SendTraceTag(17642004u, "DocRecordsCachingProvider", TraceEventType.Information, "Remember DocRecordsCache expiration interval change: from {0} to {1}. It will be applied later.", _timeoutMsec, timeoutMsec);
				_timeoutMsec = timeoutMsec;
				_timerStatus |= DocRecordsCacheTimerStatus.NeedChange;
			}
			else
			{
				ULS.SendTraceTag(17642005u, "DocRecordsCachingProvider", TraceEventType.Warning, "DocRecordsCache expiration interval new vlaue {0} is invalid and will not be applied", timeoutMsec);
			}
		}
	}

	private bool IsCacheFull(int maxCacheSize)
	{
		if (!_rwLock.IsWriterLockHeld)
		{
			throw new DLPExpressLaneException("DocRecordsCachingProvider::IsCacheFull upper stream should hold writer lock");
		}
		if (_cacheSize < 0)
		{
			ULS.SendTraceTag(17642006u, "DocRecordsCachingProvider", TraceEventType.Critical, "Cache size went wrong: {0}", _cacheSize);
		}
		if (maxCacheSize == 0)
		{
			ULS.SendTraceTag(17642007u, "DocRecordsCachingProvider", TraceEventType.Information, "No limit on maximum buffer size that docrecords cache can use");
			return false;
		}
		if (_cacheSize >= maxCacheSize)
		{
			ULS.SendTraceTag(17642008u, "DocRecordsCachingProvider", TraceEventType.Information, "Docrecords cache is full [MaxCacheSize:{0}, CurrentCacheSize:{1}]", maxCacheSize, _cacheSize);
			return true;
		}
		return false;
	}

	private void TakeCachedItems(out List<SPComplianceDocRecord> recordsToSend, out Guid transactionIdToSend)
	{
		recordsToSend = new List<SPComplianceDocRecord>();
		transactionIdToSend = Guid.Empty;
		if (!_rwLock.IsWriterLockHeld)
		{
			throw new DLPExpressLaneException("DocRecordsCachingProvider::TakeCachedItems upper stream should hold writer lock");
		}
		recordsToSend = _cache.Values.Select((Tuple<SPComplianceDocRecord, int> x) => x.Item1).ToList();
		transactionIdToSend = _tranactionId;
		_cache.Clear();
		_cacheSize = 0;
		_tranactionId = Guid.NewGuid();
		ULS.SendTraceTag(17949706u, "DocRecordsCachingProvider", TraceEventType.Information, "Transaction:{0} Status:Started Location:TakeCachedItems", _tranactionId);
	}

	private void EnsureProperTimerStatus()
	{
		if (!_rwLock.IsWriterLockHeld)
		{
			throw new DLPExpressLaneException("DocRecordsCachingProvider::EnsureProperTimerStatus upper stream should hold writer lock");
		}
		if (_cache.Count == 0)
		{
			ULS.SendTraceTag(17642009u, "DocRecordsCachingProvider", TraceEventType.Information, "Stop DocRecordsCache timer");
			_timer.Change(-1, -1);
			_timerStatus = DocRecordsCacheTimerStatus.Stopped;
		}
		else if ((_timerStatus & DocRecordsCacheTimerStatus.Stopped) > (DocRecordsCacheTimerStatus)0 || (_timerStatus & DocRecordsCacheTimerStatus.NeedChange) > (DocRecordsCacheTimerStatus)0)
		{
			ULS.SendTraceTag(17642010u, "DocRecordsCachingProvider", TraceEventType.Information, "Restart DocRecordsCache timer [Interval:{0}]", _timeoutMsec);
			_timer.Change(0, _timeoutMsec);
			_timerStatus = DocRecordsCacheTimerStatus.Running;
		}
	}
}
