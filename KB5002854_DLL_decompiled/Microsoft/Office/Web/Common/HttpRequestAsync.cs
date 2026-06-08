using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class HttpRequestAsync : IAsyncResult, IHttpRequestAsync, IDisposable
{
	public static readonly int NoResponseStreamLimit = -1;

	private List<HttpStatusCode> _ignorableHttpStatusCodes;

	private string _url;

	private string _httpMethod;

	private HttpRequestAsyncLogPrefix _logPrefix;

	private HttpRequestPerfTrackers _trackers;

	private AsyncEndFilter _filter;

	private AsyncBeginEndFilter _beginEndFilter;

	private List<string> _allowedDomains;

	private NameValueCollection _requestHeaders;

	private string _userAgent;

	private Stream _requestStream;

	private Stream _responseStream;

	private int _timeout;

	private AsyncCallback _callerCallback;

	private object _asyncState;

	private string _urlTail;

	private HttpRequestAsyncResult _result;

	private object _lock;

	private HttpWebRequest _req;

	private Stream _getStream;

	private Stream _putStream;

	private byte[] _stagingBuffer;

	private const int _maxStagingBufferSize = 75000;

	private const int _minStagingBufferSize = 512;

	private HttpWebResponse _response;

	private int _maxBytesToRead;

	private int _cbThisRead;

	private int _totalBytesRead;

	private int _bytesToWrite;

	private int _totalBytesToWrite;

	private int _cbThisWrite;

	private Exception _delayToEndException;

	private PerfCounterAverageTimer _timer;

	private DateTime _startedUtc;

	private Stopwatch _stopwatch;

	private Guid _correlationId;

	private long _startedStopwatchTick;

	private string _clientIPForLogging = "";

	private long _lastChunkReadTime;

	private long _lastChunkWriteTime;

	private const double TicksPerMillisecond = 10000.0;

	private volatile ManualResetEvent _asyncWaitHandle;

	private bool _completedSynchronously;

	private bool _isCompleted;

	private RegisteredWaitHandle _registeredWaitHandle;

	private StringBuilder _sbTracker;

	private Guid _requestLoggerToken = Guid.Empty;

	private bool _isDisposed;

	private int? _connectionLeaseTimeout;

	private int? _connectionMaxIdleTime;

	public bool AllowAutoRedirect { get; set; }

	public bool AllowWriteStreamBuffering { get; set; }

	public IWebProxy Proxy { get; set; }

	public NetworkCredential Credentials { get; set; }

	public X509Certificate2 ClientCertificate { get; set; }

	public string Accept { get; set; }

	public string ContentType { get; set; }

	public ShouldReadResponse ShouldReadResponse { get; set; }

	public HttpRequestCacheLevel CacheLevel { get; set; }

	public CookieContainer CookieContainer { get; set; }

	public string Url => _url;

	public List<HttpStatusCode> IgnorableHttpStatusCodes
	{
		get
		{
			if (_ignorableHttpStatusCodes == null)
			{
				_ignorableHttpStatusCodes = new List<HttpStatusCode>();
			}
			return _ignorableHttpStatusCodes;
		}
	}

	public bool ReadWebExceptionResponse { get; set; }

	public IEnumerable<string> ResponseHeadersToLog { get; set; }

	public object AsyncState => _asyncState;

	public WaitHandle AsyncWaitHandle
	{
		get
		{
			if (_isDisposed)
			{
				throw new InvalidOperationException();
			}
			if (_asyncWaitHandle == null)
			{
				lock (_lock)
				{
					if (_asyncWaitHandle == null)
					{
						_asyncWaitHandle = new ManualResetEvent(initialState: false);
					}
					if (_isCompleted)
					{
						_asyncWaitHandle.Set();
					}
				}
			}
			return _asyncWaitHandle;
		}
	}

	public bool CompletedSynchronously => _completedSynchronously;

	public bool IsCompleted => _isCompleted;

	internal static bool LogTimeSplits => Config.GetClusterSpecificValueWithFallback("HttpRequestAsyncLogTimeSplits", defaultValue: false);

	public static IHttpRequestAsync BuildHttpRequestAsync(string url, string httpMethod, HttpRequestAsyncLogPrefix logPrefix, HttpRequestPerfTrackers trackers, AsyncBeginEndFilter beginEndFilter, AsyncEndFilter filter, List<string> allowedDomains, NameValueCollection requestHeaders, string userAgent, Stream requestStream, int requestStreamLength, Stream responseStream, int responseStreamLength, int timeoutMilliseconds)
	{
		return new HttpRequestAsync(url, httpMethod, logPrefix, trackers, beginEndFilter, filter, allowedDomains, requestHeaders, userAgent, requestStream, requestStreamLength, responseStream, responseStreamLength, timeoutMilliseconds, null, null);
	}

	public HttpRequestAsync(string url, string httpMethod, HttpRequestAsyncLogPrefix logPrefix, HttpRequestPerfTrackers trackers, AsyncBeginEndFilter beginEndFilter, AsyncEndFilter filter, List<string> allowedDomains, NameValueCollection requestHeaders, string userAgent, Stream requestStream, int requestStreamLength, Stream responseStream, int responseStreamLength, int timeoutMilliseconds)
		: this(url, httpMethod, logPrefix, trackers, beginEndFilter, filter, allowedDomains, requestHeaders, userAgent, requestStream, requestStreamLength, responseStream, responseStreamLength, timeoutMilliseconds, null, null)
	{
	}

	public HttpRequestAsync(string url, string httpMethod, HttpRequestAsyncLogPrefix logPrefix, HttpRequestPerfTrackers trackers, AsyncBeginEndFilter beginEndFilter, AsyncEndFilter filter, List<string> allowedDomains, NameValueCollection requestHeaders, string userAgent, Stream requestStream, int requestStreamLength, Stream responseStream, int responseStreamLength, int timeoutMilliseconds, int? connectionLeaseTimeout, int? connectionMaxIdleTime)
	{
		_url = url;
		_httpMethod = httpMethod;
		_logPrefix = logPrefix;
		_trackers = trackers;
		_filter = filter;
		_beginEndFilter = beginEndFilter;
		_allowedDomains = allowedDomains;
		_requestHeaders = requestHeaders;
		_userAgent = userAgent;
		_requestStream = requestStream;
		_bytesToWrite = requestStreamLength;
		_totalBytesToWrite = requestStreamLength;
		_responseStream = responseStream;
		_timeout = timeoutMilliseconds;
		_sbTracker = new StringBuilder();
		_startedStopwatchTick = 0L;
		_connectionLeaseTimeout = connectionLeaseTimeout;
		_connectionMaxIdleTime = connectionMaxIdleTime;
		if (_beginEndFilter != null)
		{
			throw new ArgumentException("BeginEndFilter has been deprecated");
		}
		if (url.Length > 8)
		{
			_urlTail = url.Substring(checked(url.Length - 8));
		}
		else
		{
			_urlTail = url;
		}
		if (responseStreamLength >= 0)
		{
			_maxBytesToRead = responseStreamLength;
		}
		else
		{
			_maxBytesToRead = int.MaxValue;
		}
		if (_logPrefix == null)
		{
			Log.TraceTag(4297417u, (LogCategory)670, Log.Level.Info, "HttpRequestAsync::Constructor - _logPrefix is null");
			_logPrefix = new HttpRequestAsyncLogPrefix(HttpRequestCaller.Unknown);
		}
		_result = new HttpRequestAsyncResult(url, _logPrefix);
		_lock = new object();
		AllowAutoRedirect = true;
		AllowWriteStreamBuffering = true;
	}

	~HttpRequestAsync()
	{
		DoDispose();
	}

	private void RecordSplit(string splitName)
	{
		if (LogTimeSplits)
		{
			Log.TraceTag(20461446u, (LogCategory)670, Log.Level.Info, $"HttpRequestAsync ({_logPrefix}) - Split:{splitName} Elapsed:{_stopwatch.ElapsedMilliseconds}");
			_stopwatch.Restart();
		}
	}

	private void TrackAndRecordSplit(string s)
	{
		Track(s);
		RecordSplit(s);
	}

	private void Track(string s)
	{
		lock (_sbTracker)
		{
			_sbTracker.Append(s);
			_sbTracker.Append(" | ");
		}
	}

	private string GetTrack()
	{
		lock (_sbTracker)
		{
			return _sbTracker.ToString();
		}
	}

	private void Track(string format, params object[] args)
	{
		Track(string.Format(format, args));
	}

	public IAsyncResult Start(Exception delayedException, AsyncCallback callback, object state)
	{
		return Start(delayedException, callback, state, errorHandledByCaller: false);
	}

	public IAsyncResult Start(Exception delayedException, AsyncCallback callback, object state, bool errorHandledByCaller)
	{
		_callerCallback = callback;
		_asyncState = state;
		Track("start");
		if (_isDisposed)
		{
			throw new InvalidOperationException("call to Start after Dispose");
		}
		if (delayedException != null)
		{
			_delayToEndException = delayedException;
		}
		_correlationId = Log.CorrelationGet();
		if (_delayToEndException != null)
		{
			Track("Start _delayToEndException != null");
			SetCompletion(completedSynchronously: true);
			return this;
		}
		if (_trackers != null)
		{
			Track("setting trackers");
			if (_trackers.BaseDoc != null)
			{
				PerfCounter.SetCorrelationId(_trackers.BaseDoc);
			}
			_timer = PerfCounterAverageTimer.CreateAndStart(_trackers.Timer, _trackers.TimerBase);
			PerfCounter.Increment(_trackers.InitiationCounter);
		}
		_startedUtc = DateTime.UtcNow;
		_stopwatch = Stopwatch.StartNew();
		_result.StartedUtc = _startedUtc;
		_startedStopwatchTick = Stopwatch.GetTimestamp();
		_result.StartedStopwatchTick = _startedStopwatchTick;
		Log.TraceTag(3727703u, (LogCategory)670, Log.Level.Info, "HttpRequestAsync ({0}) Starting [mode: {1}]", _logPrefix, _httpMethod);
		try
		{
			Track("WebRequest.Create()");
			_req = (HttpWebRequest)WebRequest.Create(_url);
			Track("Create() returned");
			if (_allowedDomains != null)
			{
				Track("Checking allowed domains");
				bool flag = false;
				foreach (string allowedDomain in _allowedDomains)
				{
					if (_req.RequestUri.Host.Equals(allowedDomain, StringComparison.OrdinalIgnoreCase) || _req.RequestUri.Host.EndsWith("." + allowedDomain, StringComparison.OrdinalIgnoreCase))
					{
						Track("found good domain");
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					Log.TraceTag(3727704u, (LogCategory)670, Log.Level.Error, "HttpRequestAsync ({0}) Non approved host [url: {1}]", _logPrefix, _req.RequestUri);
					throw new HttpRequestAsyncException("Non approved host")
					{
						DomainDisallowed = true
					};
				}
			}
			_req.Method = _httpMethod;
			_req.AllowAutoRedirect = AllowAutoRedirect;
			_req.AllowWriteStreamBuffering = AllowWriteStreamBuffering;
			if (Proxy != null)
			{
				Track("_req.Proxy {0}", Proxy);
				_req.Proxy = Proxy;
			}
			if (CacheLevel != HttpRequestCacheLevel.Default)
			{
				_req.CachePolicy = new HttpRequestCachePolicy(CacheLevel);
			}
			if (CookieContainer != null)
			{
				_req.CookieContainer = CookieContainer;
			}
			if (Credentials != null)
			{
				Track("setting credentials");
				_req.Credentials = Credentials;
			}
			if (ClientCertificate != null)
			{
				Track("adding client certificate");
				_req.ClientCertificates.Add(ClientCertificate);
			}
			if (!string.IsNullOrEmpty(Accept))
			{
				Track("_req.Accept {0}", Accept);
				_req.Accept = Accept;
			}
			if (!string.IsNullOrEmpty(ContentType))
			{
				Track("_req.ContentType {0}", ContentType);
				_req.ContentType = ContentType;
			}
			Track("_req.ContentLength {0}", _bytesToWrite);
			_req.ContentLength = _bytesToWrite;
			bool flag2 = true;
			if (_requestHeaders != null)
			{
				Track("setting request headers");
				foreach (string key in _requestHeaders.Keys)
				{
					if (key == "X-Request-ID")
					{
						flag2 = false;
					}
					_req.Headers.Add(key, _requestHeaders[key]);
				}
			}
			if (flag2)
			{
				Track("{0}: {1}", "X-Request-ID", _result.RequestId);
				_req.Headers["X-Request-ID"] = _result.RequestId;
			}
			if (!string.IsNullOrEmpty(_userAgent))
			{
				Track("setting user agent");
				_req.UserAgent = _userAgent;
			}
			SetConnectionSettings(_req, _connectionLeaseTimeout, _connectionMaxIdleTime);
			_req.ServicePoint.BindIPEndPointDelegate = delegate(ServicePoint sp, IPEndPoint remoteEndPoint, int retryCount)
			{
				_result.RemoteAddress = remoteEndPoint.Address;
				return (IPEndPoint)null;
			};
			if (_timeout > 0)
			{
				Track("setting timeout callback");
				_registeredWaitHandle = ThreadPool.RegisterWaitForSingleObject(AsyncWaitHandle, TimeoutCallback, this, _timeout, executeOnlyOnce: true);
			}
			if (_trackers != null && _trackers.SessionIdForHostRequestLogging != null)
			{
				HttpRequestLogger.Instance.LogRequestIfNeeded(_logPrefix.ToString(), _requestStream, _req.Headers, _startedUtc, _url, _httpMethod, _trackers.SessionIdForHostRequestLogging, ref _requestLoggerToken);
			}
			if (_requestStream != null)
			{
				Track("Start calling StartRequestProcessing");
				StartRequestProcessing(isSynchronous: true);
			}
			else
			{
				Track("Start calling StartResponseProcessing");
				StartResponseProcessing(isSynchronous: true, errorHandledByCaller);
			}
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				Track("Start Exception.isFatal");
				throw;
			}
			Track("Start Exception nonFatal");
			_delayToEndException = new HttpRequestAsyncException(ex);
			SetCompletion(completedSynchronously: true);
			return this;
		}
		Track("Start RETURNS");
		return this;
	}

	private void SetConnectionSettings(HttpWebRequest httpWebRequest)
	{
		SetConnectionSettings(httpWebRequest, null, null);
	}

	private void SetConnectionSettings(HttpWebRequest httpWebRequest, int? connectionLeaseTimeout, int? connectionMaxIdleTime)
	{
		ServicePoint servicePoint = httpWebRequest.ServicePoint;
		MsoSpHttpUtility.SetConnectionSettings(httpWebRequest.Address, connectionLeaseTimeout, connectionMaxIdleTime);
		httpWebRequest.KeepAlive = true;
		Track("set connection properties: connectionLeaseTimeout={0}, maxIdleTime={1}, ConnectionLimit={2}, UseNagleAlgorithm={3}, Expect100Continue={4}, KeepAliveEnabled={5}", servicePoint.ConnectionLeaseTimeout, servicePoint.MaxIdleTime, servicePoint.ConnectionLimit, servicePoint.UseNagleAlgorithm, servicePoint.Expect100Continue, httpWebRequest.KeepAlive);
	}

	public Task<HttpRequestAsyncResult> StartAsTask(Exception delayedException, object state = null)
	{
		return StartAsTask(errorHandledByCaller: false, delayedException, state);
	}

	public Task<HttpRequestAsyncResult> StartAsTask(bool errorHandledByCaller, Exception delayedException, object state = null)
	{
		return Task<HttpRequestAsyncResult>.Factory.FromAsync((AsyncCallback callback, object stateObject) => Start(delayedException, callback, stateObject, errorHandledByCaller), (IAsyncResult unused) => End(), state);
	}

	private bool DoWriteLoopFinished()
	{
		if (DoWriteLoopInternal())
		{
			Track("_putStream.Close()");
			_putStream.Close();
			return true;
		}
		return false;
	}

	private bool DoWriteLoopInternal()
	{
		Track("in DoWriteLoopFinished");
		if (_isCompleted)
		{
			Track("_isCompleted");
			return true;
		}
		if (_delayToEndException != null)
		{
			Track("_delayToEndException != null");
			return true;
		}
		bool flag = false;
		checked
		{
			while (_bytesToWrite > 0 && !flag)
			{
				Track("in DoWriteLoop WHILE");
				if (_bytesToWrite > _stagingBuffer.Length)
				{
					_cbThisWrite = _stagingBuffer.Length;
				}
				else
				{
					_cbThisWrite = _bytesToWrite;
				}
				Track("_cbThisWrite: {0}", _cbThisWrite);
				Log.TraceTag(3727705u, (LogCategory)670, Log.Level.Verbose, "HttpRequestAsync ({0}) Writing [o:{1}, cb:{2}, rem:{3}]", _logPrefix, _totalBytesToWrite - _bytesToWrite, _cbThisWrite, _bytesToWrite);
				Track("_requestStream.Read()");
				int num = _requestStream.Read(_stagingBuffer, 0, _cbThisWrite);
				Track("Read() -> {0}", num);
				if (num == 0)
				{
					Dictionary<string, object> fields = new Dictionary<string, object>
					{
						{ "Url", _url },
						{
							"BytesWritten",
							_totalBytesToWrite - _bytesToWrite
						},
						{ "RequestContentLength", _totalBytesToWrite }
					};
					string traceMessage = DataMiningLoggingUtils.FormatValues($"HttpRequestAsync ({_logPrefix}) failed to write all advertised bytes.", fields);
					Log.TraceTag(22553050u, (LogCategory)670, Log.Level.Error, traceMessage);
					Track("FAIL cbRead == 0");
					_delayToEndException = new ArgumentException("input stream length incorrect");
					return true;
				}
				_cbThisWrite = num;
				long timestamp = Stopwatch.GetTimestamp();
				if (_lastChunkWriteTime == 0L)
				{
					_lastChunkWriteTime = timestamp;
				}
				Track("BeginWrite(), {0}ms", ((double)(timestamp - _lastChunkWriteTime) / 10000.0).ToString("F2", CultureInfo.InvariantCulture));
				_lastChunkWriteTime = timestamp;
				IAsyncResult asyncResult = _putStream.BeginWrite(_stagingBuffer, 0, _cbThisWrite, WriteCallback, this);
				Track("BeginWrite() -> sync: {0}", asyncResult.CompletedSynchronously);
				if (!asyncResult.CompletedSynchronously)
				{
					flag = true;
					continue;
				}
				Track("FProcessWriteReturn()");
				if (!FProcessWriteReturn(asyncResult))
				{
					Track("FProcessWriteReturn() -> FALSE");
					Track("FDoWriteLoopFinished RETURNS true");
					return true;
				}
				Track("FProcessWriteReturn() -> TRUE");
			}
			Track("DoWriteLoopFinished: {0}", !flag);
			return !flag;
		}
	}

	public void WriteCallback(IAsyncResult asyncResult)
	{
		if (asyncResult.CompletedSynchronously)
		{
			Track("WriteCallback asyncResult.CompletedSynchronously");
			return;
		}
		using (new CorrelationStarter(_correlationId))
		{
			try
			{
				if (!FProcessWriteReturn(asyncResult))
				{
					Track("FProcessWriteReturn() -> FALSE");
					SetCompletion(completedSynchronously: false);
				}
				if (DoWriteLoopFinished())
				{
					TrackAndRecordSplit("DoWriteLoopFinished() -> TRUE");
					Track("WriteCallback.StartResponseProcessing()");
					StartResponseProcessing(isSynchronous: false, errorHandledByCaller: false);
					Track("StartResponseProcessing() returned");
				}
			}
			catch (Exception ex)
			{
				Log.TraceTag(3727706u, (LogCategory)670, Log.Level.Warning, "HttpRequestAsync ({0} WriteCallback encountered exception [e:{1}]", _logPrefix, ex);
				if (ExceptionUtils.IsFatalException(ex))
				{
					Track("WriteCallback Exception.isFatal");
					throw;
				}
				Track("WriteCallback Exception nonFatal");
				_delayToEndException = new HttpRequestAsyncException(ex);
				SetCompletion(completedSynchronously: false);
			}
		}
	}

	private bool FProcessWriteReturn(IAsyncResult asyncResult)
	{
		try
		{
			_putStream.EndWrite(asyncResult);
			Track("EndWrite() returned");
		}
		catch (Exception ex)
		{
			Log.TraceTag(3727707u, (LogCategory)670, Log.Level.Warning, "HttpRequestAsync ({0}) Write failure in FProcessWriteReturn [e:{1}]", _logPrefix, ex);
			if (ex is WebException we)
			{
				RecordWebException(we, errorHandledByCaller: false);
			}
			if (ExceptionUtils.IsFatalException(ex))
			{
				Track("FProcessWriteReturn Exception.isFatal");
				throw;
			}
			Track("FProcessWriteReturn Exception nonFatal");
			_delayToEndException = new HttpRequestAsyncException(ex);
		}
		if (_delayToEndException != null)
		{
			Track("FProcessWriteReturn RETURNS false (delayedException)");
			return false;
		}
		checked
		{
			_bytesToWrite -= _cbThisWrite;
			Track("FProcessWriteReturn RETURNS true (_bytesToWrite: {0} _cbThisWrite:{1})", _bytesToWrite, _cbThisWrite);
			return true;
		}
	}

	private static int ClipInclusive(int min, int max, int value)
	{
		if (min > max)
		{
			throw new ArgumentException("min must be <= max");
		}
		value = Math.Max(value, min);
		value = Math.Min(value, max);
		return value;
	}

	private static void EnsureBuffer(int requiredSize, ref byte[] buffer)
	{
		if (requiredSize <= 0)
		{
			throw new ArgumentOutOfRangeException("requiredSize", requiredSize, "Must be > 0");
		}
		if (buffer == null || buffer.Length < requiredSize)
		{
			Log.TraceTag(3727708u, (LogCategory)670, Log.Level.Verbose, "HttpRequestAsync::EnsureBuffer - allocated:{0} resize:{1}", requiredSize, buffer != null);
			buffer = new byte[requiredSize];
		}
	}

	private void GetRequestStreamCallback(IAsyncResult asyncResult)
	{
		bool flag = (bool)asyncResult.AsyncState;
		if (!asyncResult.CompletedSynchronously)
		{
			flag = false;
		}
		Track("GetRequestStreamCallback sync:{0}", flag);
		using (new CorrelationStarter(_correlationId))
		{
			bool flag2 = true;
			try
			{
				try
				{
					Track("_req.EndGetRequestStream()");
					_putStream = _req.EndGetRequestStream(asyncResult);
					TrackAndRecordSplit("EndGetRequestStream() returned");
				}
				catch (WebException we)
				{
					Track("GetRequestStreamCallback - WebException");
					RecordWebException(we, errorHandledByCaller: false);
					throw;
				}
				if (_bytesToWrite > 0)
				{
					EnsureBuffer(ClipInclusive(512, 75000, _bytesToWrite), ref _stagingBuffer);
				}
				Track("GetRequestStreamCallback - DoWriteLoopFinished");
				if (DoWriteLoopFinished())
				{
					TrackAndRecordSplit("GetRequestStreamCallback - DoWriteLoopFinished -> TRUE, StartResponseProcessing");
					StartResponseProcessing(flag, errorHandledByCaller: false);
				}
				else
				{
					Track("GetRequestStreamCallback - DoWriteLoopFinished -> FALSE");
				}
				flag2 = false;
			}
			catch (Exception ex)
			{
				Track("GetRequestStreamCallback - Exception");
				Log.TraceTag(3727709u, (LogCategory)670, Log.Level.Warning, "HttpRequestAsync ({0}) GetRequestStreamCallback failed [e:{1}]", _logPrefix, ex);
				if (ExceptionUtils.IsFatalException(ex))
				{
					Track("GetRequestStreamCallback Exception.isFatal");
					throw;
				}
				Track("GetRequestStreamCallback Exception nonFatal");
				_delayToEndException = new HttpRequestAsyncException(ex);
			}
			if (flag2)
			{
				SetCompletion(flag);
			}
			Track("GetRequestStreamCallback RETURNS");
		}
	}

	private void StartRequestProcessing(bool isSynchronous)
	{
		try
		{
			Track("StartRequestProcessing._req.BeginGetRequestStream()");
			_req.BeginGetRequestStream(GetRequestStreamCallback, isSynchronous);
			Track("BeginGetRequestStream() returned");
		}
		catch (WebException we)
		{
			Track("StartRequestProcessing WebException");
			RecordWebException(we, errorHandledByCaller: true);
			Log.TraceTag(3727710u, (LogCategory)670, Log.Level.Error, "HttpRequestAsync ({0}), Request aborted prior to writing request body [url:{1}]", _logPrefix, _url);
			SetCompletion(isSynchronous);
		}
		catch (ProtocolViolationException ex)
		{
			Track("StartRequestProcessing PVE");
			Log.TraceTag(3727711u, (LogCategory)670, Log.Level.Error, "HttpRequestAsync ({0}), Request failed due to Protocol error [e:{1}, url:{2}]", _logPrefix, ex, _url);
			_delayToEndException = new HttpRequestAsyncException(ex);
			SetCompletion(isSynchronous);
		}
		catch (Exception ex2)
		{
			Log.TraceTag(3727712u, (LogCategory)670, Log.Level.Error, "HttpRequestAsync ({0}), Request failed [e:{1}, url:{2}]", _logPrefix, ex2, _url);
			if (ExceptionUtils.IsFatalException(ex2))
			{
				Track("StartRequestProcessing Exception.isFatal;");
				throw;
			}
			Track("StartRequestProcessing Exception.NonFatal");
			_delayToEndException = new HttpRequestAsyncException(ex2);
			SetCompletion(isSynchronous);
		}
		Track("StartRequestProcessing RETURNS");
	}

	private void GetResponseCallback(IAsyncResult asyncResult)
	{
		bool flag = (bool)asyncResult.AsyncState;
		if (!asyncResult.CompletedSynchronously)
		{
			flag = false;
		}
		using (new CorrelationStarter(_correlationId))
		{
			TrackAndRecordSplit($"GetResponseCallback isSync:{flag}");
			bool flag2 = true;
			try
			{
				Track("_req.EndGetResponse()");
				try
				{
					_response = (HttpWebResponse)_req.EndGetResponse(asyncResult);
				}
				catch (WebException ex)
				{
					if (!(ex.Response is HttpWebResponse httpWebResponse) || !ReadWebExceptionResponse)
					{
						throw;
					}
					_response = httpWebResponse;
					Track("Read the response of web exception with status code {0}", httpWebResponse.StatusCode);
				}
				TrackAndRecordSplit("EndGetResponse() returned");
				RecordResponse(_response, errorHandledByCaller: false);
				_clientIPForLogging = GetClientIPForLogging();
				if (ShouldReadResponse == null || ShouldReadResponse(_response, _asyncState))
				{
					Track("_response.GetResponseStream()");
					_getStream = _response.GetResponseStream();
					TrackAndRecordSplit("_response.GetResponseStream() RETURNED");
					Log.TraceTag(3727713u, (LogCategory)670, (_response.ContentLength >= 0) ? Log.Level.Verbose : Log.Level.Info, "HttpRequestAsync::GetResponseCallback - ContentLength:{0}", _response.ContentLength);
					int num = _maxBytesToRead;
					if (_response.ContentLength >= 0)
					{
						num = Math.Min(num, Convert.ToInt32(_response.ContentLength));
					}
					num = ClipInclusive(512, 75000, num);
					EnsureBuffer(num, ref _stagingBuffer);
					if (!DoReadLoopFinished())
					{
						Track("GetResponseCallback DoReadLoopFinished -> FALSE");
						flag2 = false;
					}
					else
					{
						TrackAndRecordSplit("GetResponseCallback DoReadLoopFinished -> TRUE");
					}
				}
				else
				{
					Track("didn't read response");
				}
			}
			catch (WebException we)
			{
				Track("GetResponseCallback WebException");
				RecordWebException(we, errorHandledByCaller: false);
			}
			catch (Exception ex2)
			{
				Log.TraceTag(3727714u, (LogCategory)670, Log.Level.Warning, "HttpRequestAsync ({0}) GetResponseCallback encountered exception [e:{1}]", _logPrefix, ex2);
				if (ExceptionUtils.IsFatalException(ex2))
				{
					Track("GetResponseCallback Exception.isFatal");
					throw;
				}
				Track("GetResponseCallback Exception nonFatal");
				_delayToEndException = new HttpRequestAsyncException(ex2);
			}
			if (flag2)
			{
				SetCompletion(flag);
			}
			Track("GetResponseCallback RETURNS");
		}
	}

	private void StartResponseProcessing(bool isSynchronous, bool errorHandledByCaller)
	{
		try
		{
			Track("StartResponseProcessing._req.BeginGetResponse()");
			_req.BeginGetResponse(GetResponseCallback, isSynchronous);
			Track("BeginGetResponse() returned");
		}
		catch (WebException we)
		{
			Track("StartResponseProcessing WebException");
			RecordWebException(we, errorHandledByCaller);
			SetCompletion(isSynchronous);
		}
		catch (ProtocolViolationException ex)
		{
			Track("StartResponseProcessing PVE");
			Log.TraceTag(3727715u, (LogCategory)670, Log.Level.Error, "HttpRequestAsync ({0}), Request failed due to Protocol error [e:{1}, url:{2}]", _logPrefix, ex, _url);
			_delayToEndException = new HttpRequestAsyncException(ex);
			SetCompletion(isSynchronous);
		}
		catch (Exception ex2)
		{
			Log.TraceTag(3727744u, (LogCategory)670, Log.Level.Error, "HttpRequestAsync ({0}), Request failed [e:{1}, url:{2}]", _logPrefix, ex2, _url);
			if (ExceptionUtils.IsFatalException(ex2))
			{
				Track("StartResponseProcessing Exception.isFatal");
				throw;
			}
			Track("StartResponseProcessing Exception nonFatal");
			_delayToEndException = new HttpRequestAsyncException(ex2);
			SetCompletion(isSynchronous);
		}
		Track("StartResponseProcessing RETURNS");
	}

	private void RecordResponse(HttpWebResponse response, bool errorHandledByCaller)
	{
		Track("RecordResponse {0}", (response != null) ? response.StatusCode.ToString() : "null");
		_result.StatusCode = response.StatusCode;
		if (response.Headers != null)
		{
			string[] allKeys = response.Headers.AllKeys;
			foreach (string name in allKeys)
			{
				_result.ResponseHeaders.Add(name, response.Headers[name]);
			}
		}
		if (response.StatusCode != HttpStatusCode.OK && !IgnorableHttpStatusCodes.Contains(_result.StatusCode) && !errorHandledByCaller)
		{
			Log.TraceTag(3727745u, (LogCategory)670, Log.Level.Warning, "HttpRequestAsync ({0}), request failure [HttpResponseCode:{1}, HttpResponseCodeDescription:{2}, url:{3}]", _logPrefix, response.StatusCode, response.StatusDescription, _url);
		}
	}

	private void RecordWebException(WebException we, bool errorHandledByCaller)
	{
		Track("RecordWebException");
		HttpWebResponse httpWebResponse = (HttpWebResponse)we.Response;
		if (httpWebResponse == null)
		{
			Track("RecordWebException response == null");
			Log.TraceTag(3727746u, (LogCategory)670, Log.Level.Error, "HttpRequestAsync, ({0}) no response [WebExceptionStatus:{1}, url:{2}]", _logPrefix, we.Status.ToString(), _url);
			_delayToEndException = new HttpRequestAsyncException("No Response in WebException", we);
		}
		else
		{
			RecordResponse(httpWebResponse, errorHandledByCaller);
		}
	}

	public void ReadCallback(IAsyncResult asyncResult)
	{
		if (asyncResult.CompletedSynchronously)
		{
			Track("ReadCallback.sync returning");
			return;
		}
		using (new CorrelationStarter(_correlationId))
		{
			try
			{
				if (!FProcessReadReturn(asyncResult))
				{
					Track("FProcessReadReturn() -> FALSE");
					SetCompletion(completedSynchronously: false);
				}
				else if (DoReadLoopFinished())
				{
					TrackAndRecordSplit("DoReadLoopFinished() -> TRUE");
					SetCompletion(completedSynchronously: false);
				}
			}
			catch (Exception ex)
			{
				if (ExceptionUtils.IsFatalException(ex))
				{
					Track("ReadCallback Exception.isFatal");
					throw;
				}
				Track("ReadCallback Exception nonFatal");
				_delayToEndException = new HttpRequestAsyncException(ex);
				SetCompletion(completedSynchronously: false);
			}
		}
	}

	private bool DoReadLoopFinished()
	{
		if (_isCompleted)
		{
			Track("DoReadLoopFinished _isCompleted, returning TRUE");
			return true;
		}
		if (_delayToEndException != null)
		{
			Track("DoReadLoopFinished _delayToEndException, returning TRUE");
			return true;
		}
		bool flag = false;
		checked
		{
			while (_maxBytesToRead > 0 && !flag)
			{
				if (_maxBytesToRead > _stagingBuffer.Length)
				{
					_cbThisRead = _stagingBuffer.Length;
				}
				else
				{
					_cbThisRead = _maxBytesToRead;
				}
				long num = ((_response.ContentLength >= 0) ? (_response.ContentLength - _totalBytesRead) : long.MaxValue);
				Log.TraceTag(3727747u, (LogCategory)670, Log.Level.Verbose, "HttpRequestAsync ({0}), reading [o:{1}, cb:{2}, max:{3}, t:{4}, rem:{5}]", _logPrefix, _totalBytesRead, _cbThisRead, _maxBytesToRead, _urlTail, num);
				long timestamp = Stopwatch.GetTimestamp();
				if (_lastChunkReadTime == 0L)
				{
					_lastChunkReadTime = timestamp;
				}
				Track("BeginRead(), {0}ms", ((double)(timestamp - _lastChunkReadTime) / 10000.0).ToString("F2", CultureInfo.InvariantCulture));
				_lastChunkReadTime = timestamp;
				IAsyncResult asyncResult = _getStream.BeginRead(_stagingBuffer, 0, _cbThisRead, ReadCallback, null);
				Track("BeginRead() -> sync:{0}", asyncResult.CompletedSynchronously);
				if (!asyncResult.CompletedSynchronously)
				{
					flag = true;
					continue;
				}
				Track("DoReadLoopFinished.FProcessReadReturn()");
				if (!FProcessReadReturn(asyncResult))
				{
					Track("FProcessReadReturn() -> false");
					Track("DoReadLoopFinished RETURNS true");
					return true;
				}
				Track("FProcessReadReturn() ->  true");
			}
			Track("DoReadLoopFinished: {0}", !flag);
			return !flag;
		}
	}

	private bool FProcessReadReturn(IAsyncResult asyncResult)
	{
		int num = 0;
		try
		{
			num = _getStream.EndRead(asyncResult);
			Track("EndRead() -> {0}", num);
			Log.TraceTag(3727748u, (LogCategory)670, Log.Level.Verbose, "HttpRequestAsync::FProcessReadReturn - cbRead:{0}", num);
		}
		catch (Exception ex)
		{
			Log.TraceTag(3727749u, (LogCategory)670, Log.Level.Error, "HttpRequestAsync ({0}) response stream read failure [e:{1}]", _logPrefix, ex);
			if (ex is WebException we)
			{
				RecordWebException(we, errorHandledByCaller: false);
			}
			if (ExceptionUtils.IsFatalException(ex))
			{
				Track("FProcessReadReturn Exception.isFatal");
				throw;
			}
			Track("FProcessReadReturn Exception nonFatal");
			_delayToEndException = new HttpRequestAsyncException(ex);
		}
		if (_delayToEndException != null)
		{
			return false;
		}
		_responseStream.Write(_stagingBuffer, 0, num);
		checked
		{
			_totalBytesRead += num;
			_maxBytesToRead -= num;
			if (num <= 0)
			{
				Track("FProcessReadReturn RETURNS false");
			}
			return num > 0;
		}
	}

	public HttpRequestAsyncResult End()
	{
		Log.TraceTag(3727750u, (LogCategory)670, Log.Level.Verbose, "HttpRequestAsync ({0}) End Called", _logPrefix);
		if (!_isCompleted)
		{
			Track("End.AsyncWaitHandle.WaitOne()");
			AsyncWaitHandle.WaitOne();
			Track("WaitOne() returned");
		}
		_result.BytesRead = _totalBytesRead;
		_result.BytesWritten = checked(_totalBytesToWrite - _bytesToWrite);
		if (_trackers != null && _result.StatusCode != HttpStatusCode.OK && _result.StatusCode != HttpStatusCode.PartialContent && !IgnorableHttpStatusCodes.Contains(_result.StatusCode))
		{
			if (_trackers.BaseDoc != null)
			{
				PerfCounter.SetCorrelationId(_trackers.BaseDoc);
			}
			PerfCounter.Increment(_trackers.FailureCounter);
		}
		if (_filter != null)
		{
			HttpRequestAsyncException delayedException = null;
			if (_delayToEndException != null)
			{
				delayedException = _delayToEndException as HttpRequestAsyncException;
			}
			_filter(_result, delayedException);
		}
		if (_delayToEndException != null)
		{
			throw _delayToEndException;
		}
		return _result;
	}

	private void TimeoutCallback(object state, bool timedOut)
	{
		if (!timedOut)
		{
			return;
		}
		_result.TimedOut = true;
		using (new CorrelationStarter(_correlationId))
		{
			Log.TraceTag(3727751u, (LogCategory)670, Log.Level.Warning, "HttpRequestAsync ({0}) aborted due to timeout [timeout in MS:{1}, cbWrote:{2}, cbRead:{3}, url:{4}]", _logPrefix, _timeout, checked(_totalBytesToWrite - _bytesToWrite), _totalBytesRead, _url);
			Log.TraceTag(3727752u, (LogCategory)670, Log.Level.Warning, "HttpRequestAsync ({0}) timeout trace: {1} ", _logPrefix, GetTrack());
		}
		try
		{
			Track("*** ABORT ***");
			_req.Abort();
		}
		catch (Exception ex)
		{
			Log.TraceTag(3727753u, (LogCategory)670, Log.Level.Warning, "HttpRequestAsync ({0}) operation abort failed [e: {0}]", _logPrefix, ex);
			if (ExceptionUtils.IsFatalException(ex))
			{
				Track("TimeoutCallback Exception.isFatal");
				throw;
			}
			Track("TimeoutCallback Exception nonFatal");
		}
	}

	private void CleanUp()
	{
		try
		{
			lock (_lock)
			{
				if (_req != null)
				{
					_req = null;
				}
				if (_putStream != null)
				{
					_putStream.Close();
					_putStream = null;
				}
				if (_getStream != null)
				{
					_getStream.Close();
					_getStream = null;
				}
				if (_response != null)
				{
					_response.Close();
					_response = null;
				}
				if (_registeredWaitHandle != null)
				{
					_registeredWaitHandle.Unregister(null);
					_registeredWaitHandle = null;
				}
			}
		}
		catch (Exception ex)
		{
			if (ExceptionUtils.IsFatalException(ex))
			{
				throw;
			}
			Log.TraceTag(3727754u, (LogCategory)670, Log.Level.Error, "HttpRequestAsync.CleanUp threw an unexpected exception (A known live site case of this was when there was a flaky top of rack switch causing significant packet loss.) [e: {0}]", ex);
		}
	}

	private void SetCompletion(bool completedSynchronously)
	{
		Track("SetCompletion {0}", completedSynchronously);
		lock (_lock)
		{
			if (_isCompleted)
			{
				return;
			}
			long num = -1L;
			if (_timer != null)
			{
				if (_trackers != null && _trackers.BaseDoc != null)
				{
					PerfCounter.SetCorrelationId(_trackers.BaseDoc);
				}
				num = _timer.End();
			}
			else if (_startedUtc != default(DateTime))
			{
				num = Convert.ToInt64((DateTime.UtcNow - _startedUtc).TotalMilliseconds);
			}
			_result.RequestDurationMs = num;
			if (_response != null && _response.ContentLength > 0 && _response.ContentLength != _totalBytesRead)
			{
				Log.TraceTag(3727755u, (LogCategory)670, Log.Level.Warning, "HttpRequestAsync ({0}) Failed to read all advertised bytes [Url:{1} Bytes Read: {2} ContentLength: {3}]", _logPrefix, _url, _totalBytesRead, _response.ContentLength);
			}
			string text = string.Empty;
			if (_response != null)
			{
				text = GetResponseHeadersToLog(_response.Headers, ResponseHeadersToLog);
			}
			Log.TraceTag(3727756u, (LogCategory)670, Log.Level.Info, "HttpRequestAsync ({0}) Setting Completion [Time in ms: {1}, Bytes Read: {2}, StartTime: {3}, ClientIP: {4}, Url: {5}]{6}", _logPrefix, num, _totalBytesRead, _startedUtc.ToString("MM/dd/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture), _clientIPForLogging, Pii.Scrub("{0}", Pii.UrlAddressTag(_url)), text);
			_isCompleted = true;
			_completedSynchronously = completedSynchronously;
			if (_trackers != null && _trackers.SessionIdForHostRequestLogging != null)
			{
				HttpRequestLogger.Instance.LogResponseIfNeeded(_logPrefix.ToString(), _responseStream, (_response == null) ? null : _response.Headers, _startedUtc, (_response == null) ? HttpStatusCode.Unused : _response.StatusCode, _trackers.SessionIdForHostRequestLogging, _requestLoggerToken);
			}
			if (_asyncWaitHandle != null)
			{
				_asyncWaitHandle.Set();
			}
			try
			{
				if (_callerCallback != null)
				{
					_callerCallback(this);
				}
			}
			catch (Exception ex)
			{
				Log.TraceTag(3727757u, (LogCategory)670, Log.Level.Error, "HttpRequestAsync::SetCompletion - caller callback threw exception {0}", ex);
				throw;
			}
			finally
			{
				Log.Level level = ((!Config.GetValue("HttpRequestAsyncLogSwitchToInfoLevel", defaultValue: false)) ? Log.Level.Verbose : Log.Level.Info);
				if (Log.ShouldTrace((LogCategory)670, level))
				{
					Log.TraceTag(3727758u, (LogCategory)670, level, "HttpRequestAsync ({0}) SetCompletion Track {1}", _logPrefix, GetTrack());
				}
				CleanUp();
			}
		}
	}

	internal static string GetResponseHeadersToLog(WebHeaderCollection receivedHeaders, IEnumerable<string> headersToLog)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (headersToLog != null && receivedHeaders != null)
		{
			foreach (string item in headersToLog)
			{
				string text = receivedHeaders.Get(item);
				if (text != null)
				{
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " [{0}: {1}]", new object[2] { item, text });
				}
			}
		}
		return stringBuilder.ToString();
	}

	private string GetClientIPForLogging()
	{
		if (!Config.GetValue("GetClientIPForLoggingIsEnabled", defaultValue: false))
		{
			return "";
		}
		string text = "";
		try
		{
			if (_response != null)
			{
				Stream responseStream = _response.GetResponseStream();
				if (responseStream != null)
				{
					PropertyInfo property = responseStream.GetType().GetProperty("InternalSocket", BindingFlags.Instance | BindingFlags.NonPublic);
					if (property != null && property.GetValue(responseStream) is Socket { LocalEndPoint: IPEndPoint localEndPoint })
					{
						text = localEndPoint.ToString();
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(5841475u, (LogCategory)670, Log.Level.Info, "HttpRequestAsync::GetClientIPForLogging - failed to get client IP address with exception {0}", ex);
		}
		if (string.IsNullOrEmpty(text))
		{
			Log.TraceTag(5886359u, (LogCategory)670, Log.Level.Verbose, "HttpRequestAsync::GetClientIPForLogging - unable to obtain client IP address");
		}
		return text;
	}

	private void DoDispose()
	{
		if (!_isDisposed)
		{
			_isDisposed = true;
			_isCompleted = true;
			_stagingBuffer = null;
			_asyncWaitHandle = null;
			CleanUp();
		}
	}

	public void Dispose()
	{
		DoDispose();
		GC.SuppressFinalize(this);
	}
}
