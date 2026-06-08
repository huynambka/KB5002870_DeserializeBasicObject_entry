using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Security.Principal;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Router;
using Microsoft.Office.Project.Server.Wcf.Implementation;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server;

internal class InProcessServiceHost : ServiceHost
{
	private abstract class InProcessAsyncResult : IAsyncResult
	{
		private readonly AsyncCallback _callback;

		private readonly object _state;

		private bool _isCompletedSynchronously;

		private bool _isEnded;

		private bool _isCompleted;

		private Lazy<ManualResetEvent> _completionEvent;

		public object AsyncState => _state;

		public WaitHandle AsyncWaitHandle => _completionEvent.Value;

		public bool CompletedSynchronously => _isCompletedSynchronously;

		public bool IsCompleted => _isCompleted;

		protected InProcessAsyncResult(AsyncCallback callback, object state)
		{
			_callback = callback;
			_state = state;
			Func<ManualResetEvent> valueFactory = () => new ManualResetEvent(IsCompleted);
			_completionEvent = new Lazy<ManualResetEvent>(valueFactory);
		}

		protected virtual void Complete(bool completedSynchronously)
		{
			if (_isCompleted)
			{
				throw new InvalidOperationException("Cannot call Complete twice");
			}
			_isCompletedSynchronously = completedSynchronously;
			_isCompleted = true;
			if (_completionEvent.IsValueCreated)
			{
				_completionEvent.Value.Set();
			}
			if (_callback != null)
			{
				try
				{
					_callback(this);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(1385931u, ULSCat.msoulscat_PS_InProcessServiceHost, ex, "Asynchronous callbacks are not supposed to throw exceptions. Unexpected exception: {0}", ex);
					throw;
				}
			}
		}

		protected static TAsyncResult End<TAsyncResult>(IAsyncResult result) where TAsyncResult : InProcessAsyncResult
		{
			if (result == null)
			{
				throw new ArgumentNullException("result");
			}
			TAsyncResult val = result as TAsyncResult;
			if (val == null)
			{
				throw new ArgumentException("Invalid async result.", "result");
			}
			if (val._isEnded)
			{
				throw new InvalidOperationException("Async object already ended.");
			}
			val._isEnded = true;
			if (!val._isCompleted)
			{
				val.AsyncWaitHandle.WaitOne();
			}
			if (val._completionEvent.IsValueCreated)
			{
				val._completionEvent.Value.Dispose();
			}
			return val;
		}
	}

	private class InProcessCompletedAsyncResult : InProcessAsyncResult
	{
		public static IAsyncResult GetInstance(AsyncCallback callback, object state)
		{
			InProcessCompletedAsyncResult inProcessCompletedAsyncResult = new InProcessCompletedAsyncResult(callback, state);
			inProcessCompletedAsyncResult.Complete(completedSynchronously: true);
			return inProcessCompletedAsyncResult;
		}

		private InProcessCompletedAsyncResult(AsyncCallback callback, object state)
			: base(callback, state)
		{
		}

		public static InProcessCompletedAsyncResult End(IAsyncResult result)
		{
			return InProcessAsyncResult.End<InProcessCompletedAsyncResult>(result);
		}
	}

	private abstract class InProcessAsyncResultWithTimeout : InProcessAsyncResult
	{
		private Timer _timeoutTimer;

		private readonly object _instanceLock = new object();

		private bool _isReserverd;

		public bool IsTimedOut { get; private set; }

		public event Action<InProcessAsyncResultWithTimeout> OnTimeOut;

		private static void TimeoutCallback(object state)
		{
			if (state is InProcessAsyncResultWithTimeout inProcessAsyncResultWithTimeout)
			{
				inProcessAsyncResultWithTimeout.NotifyTimeout();
			}
		}

		protected InProcessAsyncResultWithTimeout(AsyncCallback callback, object state)
			: base(callback, state)
		{
		}

		private void NotifyTimeout()
		{
			StopAndDisposeOfTimer();
			Action<InProcessAsyncResultWithTimeout> action = null;
			lock (_instanceLock)
			{
				if (!base.IsCompleted && !_isReserverd)
				{
					ULS.SendTraceTag(1385932u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "Asynchronous operation has timed out.");
					IsTimedOut = true;
					action = this.OnTimeOut;
				}
			}
			if (action != null)
			{
				this.OnTimeOut(this);
			}
		}

		private void StopAndDisposeOfTimer()
		{
			if (_timeoutTimer != null)
			{
				_timeoutTimer.Change(-1, -1);
				_timeoutTimer.Dispose();
				_timeoutTimer = null;
			}
		}

		protected void StartTimeout(int timeout)
		{
			lock (_instanceLock)
			{
				_timeoutTimer = new Timer(TimeoutCallback, this, timeout, -1);
			}
		}

		protected sealed override void Complete(bool completedSynchronously)
		{
			lock (_instanceLock)
			{
				StopAndDisposeOfTimer();
				base.Complete(completedSynchronously);
			}
		}

		public bool TryReserveForUse()
		{
			lock (_instanceLock)
			{
				if (IsTimedOut)
				{
					return false;
				}
				_isReserverd = true;
				if (_timeoutTimer != null)
				{
					StopAndDisposeOfTimer();
				}
				return true;
			}
		}
	}

	internal class InProcessChannelFactory : ChannelFactoryBase<IDuplexChannel>
	{
		private MessageEncoderFactory _messageEncoderFactory;

		public MessageEncoderFactory MessageEncoderFactory => _messageEncoderFactory;

		internal InProcessChannelFactory(InProcessTransportBindingElement bindingElement, BindingContext context)
			: base((IDefaultCommunicationTimeouts)context.Binding)
		{
			Collection<MessageEncodingBindingElement> collection = context.BindingParameters.FindAll<MessageEncodingBindingElement>();
			_messageEncoderFactory = collection[0].CreateMessageEncoderFactory();
		}

		public override T GetProperty<T>()
		{
			T property = MessageEncoderFactory.Encoder.GetProperty<T>();
			if (property != null)
			{
				return property;
			}
			if (typeof(T) == typeof(MessageVersion))
			{
				return (T)(object)MessageEncoderFactory.Encoder.MessageVersion;
			}
			return base.GetProperty<T>();
		}

		protected override void OnOpen(TimeSpan timeout)
		{
		}

		protected override IAsyncResult OnBeginOpen(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return InProcessCompletedAsyncResult.GetInstance(callback, state);
		}

		protected override void OnEndOpen(IAsyncResult result)
		{
			InProcessCompletedAsyncResult.End(result);
		}

		protected override IDuplexChannel OnCreateChannel(EndpointAddress remoteAddress, Uri via)
		{
			ULS.SendTraceTag(1385933u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "InProcess channel factory is creating an InProcessDuplexChannel.");
			return new InProcessDuplexChannel(this, remoteAddress, via);
		}
	}

	internal class InProcessChannelListener : ChannelListenerBase<IDuplexChannel>
	{
		private EndpointAddress _localAddress;

		public override Uri Uri => _localAddress.Uri;

		public InProcessChannelListener(InProcessTransportBindingElement binding, BindingContext context)
			: base((IDefaultCommunicationTimeouts)context.Binding)
		{
			Uri uri = new Uri(context.ListenUriBaseAddress, context.ListenUriRelativeAddress);
			_localAddress = new EndpointAddress(uri);
		}

		protected override IDuplexChannel OnAcceptChannel(TimeSpan timeout)
		{
			IAsyncResult asyncResult = OnBeginAcceptChannel(timeout, delegate
			{
			}, null);
			if (!asyncResult.IsCompleted)
			{
				asyncResult.AsyncWaitHandle.WaitOne(timeout);
			}
			return OnEndAcceptChannel(asyncResult);
		}

		protected override IAsyncResult OnBeginAcceptChannel(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return InProcessWaiterAsyncResult.GetInstance(timeout, callback, state, _localAddress);
		}

		protected override IDuplexChannel OnEndAcceptChannel(IAsyncResult result)
		{
			if (InProcessWaiterAsyncResult.End(result))
			{
				InProcessDuplexChannel inProcessDuplexChannel = new InProcessDuplexChannel(this, _localAddress, null);
				ULS.SendTraceTag(1385934u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "InProcessChannelListener has created channel {0}.", inProcessDuplexChannel.ChannelUid);
				return inProcessDuplexChannel;
			}
			ULS.SendTraceTag(1385935u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "InProcessChannelListener has timed out wait to accept a channel.");
			throw new TimeoutException();
		}

		protected override IAsyncResult OnBeginWaitForChannel(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return InProcessCompletedAsyncResult.GetInstance(callback, state);
		}

		protected override bool OnEndWaitForChannel(IAsyncResult result)
		{
			InProcessCompletedAsyncResult.End(result);
			return true;
		}

		protected override bool OnWaitForChannel(TimeSpan timeout)
		{
			return true;
		}

		protected override void OnAbort()
		{
		}

		protected override IAsyncResult OnBeginClose(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return InProcessCompletedAsyncResult.GetInstance(callback, state);
		}

		protected override void OnEndClose(IAsyncResult result)
		{
			InProcessCompletedAsyncResult.End(result);
		}

		protected override void OnClose(TimeSpan timeout)
		{
		}

		protected override IAsyncResult OnBeginOpen(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return InProcessCompletedAsyncResult.GetInstance(callback, state);
		}

		protected override void OnEndOpen(IAsyncResult result)
		{
			InProcessCompletedAsyncResult.End(result);
		}

		protected override void OnOpen(TimeSpan timeout)
		{
		}
	}

	private class InProcessDuplexChannel : ChannelBase, IDuplexChannel, IInputChannel, IOutputChannel, IChannel, ICommunicationObject
	{
		private static int _openInProcessChannels;

		public Guid ChannelUid { get; private set; }

		public EndpointAddress LocalAddress { get; private set; }

		public EndpointAddress RemoteAddress { get; private set; }

		public Uri Via { get; private set; }

		public InProcessDuplexChannel(ChannelManagerBase manager, EndpointAddress endpointAddress, Uri via)
			: base(manager)
		{
			RemoteAddress = endpointAddress;
			LocalAddress = endpointAddress;
			Via = via;
			ChannelUid = PSUtility.NewSequentialUid();
		}

		public IAsyncResult BeginTryReceive(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return InProcessReaderAsyncResult.GetInstance(timeout, callback, state, LocalAddress);
		}

		public bool EndTryReceive(IAsyncResult result, out Message message)
		{
			if (!InProcessReaderAsyncResult.End(result, out message))
			{
				ULS.SendTraceTag(1385936u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "Channel {0}: Time out while attempting to receive a message.", ChannelUid);
				return false;
			}
			ULS.SendTraceTag(1385937u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "Channel {0}: Received message for action {1}.", ChannelUid, message.Headers.Action);
			return true;
		}

		public IAsyncResult BeginWaitForMessage(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return InProcessWaiterAsyncResult.GetInstance(timeout, callback, state, LocalAddress);
		}

		public bool EndWaitForMessage(IAsyncResult result)
		{
			return InProcessWaiterAsyncResult.End(result);
		}

		public IAsyncResult BeginReceive(TimeSpan timeout, AsyncCallback callback, object state)
		{
			return BeginTryReceive(timeout, callback, state);
		}

		public IAsyncResult BeginReceive(AsyncCallback callback, object state)
		{
			return BeginTryReceive(TimeSpan.MaxValue, callback, state);
		}

		public Message EndReceive(IAsyncResult result)
		{
			if (!EndTryReceive(result, out var message))
			{
				throw new TimeoutException();
			}
			return message;
		}

		public Message Receive(TimeSpan timeout)
		{
			if (!TryReceive(timeout, out var message))
			{
				throw new TimeoutException();
			}
			return message;
		}

		public Message Receive()
		{
			return Receive(TimeSpan.MaxValue);
		}

		public bool TryReceive(TimeSpan timeout, out Message message)
		{
			IAsyncResult asyncResult = BeginTryReceive(timeout, delegate
			{
			}, null);
			asyncResult.AsyncWaitHandle.WaitOne(timeout);
			return EndTryReceive(asyncResult, out message);
		}

		public bool WaitForMessage(TimeSpan timeout)
		{
			IAsyncResult asyncResult = BeginWaitForMessage(timeout, delegate
			{
			}, null);
			asyncResult.AsyncWaitHandle.WaitOne(timeout);
			return EndWaitForMessage(asyncResult);
		}

		public override T GetProperty<T>()
		{
			if (typeof(T).IsAssignableFrom(GetType()))
			{
				return this as T;
			}
			return base.GetProperty<T>();
		}

		protected override void OnAbort()
		{
		}

		protected override IAsyncResult OnBeginClose(TimeSpan timeout, AsyncCallback callback, object state)
		{
			Close();
			return InProcessCompletedAsyncResult.GetInstance(callback, state);
		}

		protected override IAsyncResult OnBeginOpen(TimeSpan timeout, AsyncCallback callback, object state)
		{
			Open();
			return InProcessCompletedAsyncResult.GetInstance(callback, state);
		}

		protected override void OnClose(TimeSpan timeout)
		{
			int num = Interlocked.Decrement(ref _openInProcessChannels);
			ULS.SendTraceTag(1385938u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "InProcess channel closed, {0} channels remain open.", num);
		}

		protected override void OnEndClose(IAsyncResult result)
		{
			InProcessCompletedAsyncResult.End(result);
		}

		protected override void OnEndOpen(IAsyncResult result)
		{
			InProcessCompletedAsyncResult.End(result);
		}

		protected override void OnOpen(TimeSpan timeout)
		{
			int num = Interlocked.Increment(ref _openInProcessChannels);
			ULS.SendTraceTag(1385939u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "InProcess channel closed, {0} channels remain open.", num);
		}

		protected override void OnFaulted()
		{
			base.OnFaulted();
		}

		public IAsyncResult BeginSend(Message message, TimeSpan timeout, AsyncCallback callback, object state)
		{
			return BeginSend(message, callback, state);
		}

		public IAsyncResult BeginSend(Message message, AsyncCallback callback, object state)
		{
			Send(message);
			return InProcessCompletedAsyncResult.GetInstance(callback, state);
		}

		public void EndSend(IAsyncResult result)
		{
			InProcessCompletedAsyncResult.End(result);
		}

		public void Send(Message message, TimeSpan timeout)
		{
			Send(message);
		}

		public void Send(Message message)
		{
			Guid relatesToFromMessageHeaders = MessageUtilities.GetRelatesToFromMessageHeaders(message.Headers);
			ULS.SendTraceTag(1385940u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "Channel {0}: Sending response to message {1}.", ChannelUid, relatesToFromMessageHeaders);
			SendReponse(message, relatesToFromMessageHeaders);
		}
	}

	private class InProcessMessages
	{
		private class InProcessMessageData
		{
			public string Action { get; set; }

			public Message Response { get; set; }

			public ManualResetEvent Event { get; set; }

			public IPrincipal Principal { get; private set; }

			public HttpContext RequestContext { get; private set; }

			public InProcessMessageData()
			{
				Principal = Thread.CurrentPrincipal;
				RequestContext = HttpContext.Current;
			}
		}

		private class PurgableQueue<T> where T : InProcessAsyncResultWithTimeout
		{
			private readonly object _queueLock = new object();

			private Queue<T> _innerQueue = new Queue<T>();

			public bool IsEmpty
			{
				get
				{
					lock (_queueLock)
					{
						return _innerQueue.Count == 0;
					}
				}
			}

			private void PurgeFromQueue(InProcessAsyncResultWithTimeout item)
			{
				T itemToRemove = item as T;
				if (itemToRemove == null)
				{
					return;
				}
				lock (_queueLock)
				{
					_innerQueue = new Queue<T>(_innerQueue.Where((T current) => current != itemToRemove).ToArray());
				}
			}

			public int Enqueue(T item)
			{
				lock (_queueLock)
				{
					_innerQueue.Enqueue(item);
					item.OnTimeOut += PurgeFromQueue;
					return _innerQueue.Count;
				}
			}

			public bool TryDequeue(out T item)
			{
				lock (_queueLock)
				{
					if (_innerQueue.Count > 0)
					{
						item = _innerQueue.Dequeue();
						return true;
					}
					item = null;
					return false;
				}
			}
		}

		public enum ReaderWaiterRequestResult
		{
			Completed,
			Enqueued
		}

		private static readonly TimeSpan maxResponseWaitTime = new TimeSpan(0, 15, 0);

		private static ConcurrentDictionary<Guid, InProcessMessageData> s_inProcessMessages = new ConcurrentDictionary<Guid, InProcessMessageData>();

		private PurgableQueue<InProcessReaderAsyncResult> _pendingReaders = new PurgableQueue<InProcessReaderAsyncResult>();

		private PurgableQueue<InProcessWaiterAsyncResult> _pendingWaiters = new PurgableQueue<InProcessWaiterAsyncResult>();

		private ConcurrentQueue<Message> _waitableMessages = new ConcurrentQueue<Message>();

		private ConcurrentQueue<Message> _readableMessage = new ConcurrentQueue<Message>();

		private readonly object _enqueueMessageLock = new object();

		private Uri _uri;

		public InProcessMessages(Uri uri)
		{
			_uri = uri;
		}

		private void EnqueueMessage(Message message, Guid trackingUid)
		{
			message.Headers.To = _uri;
			message.Headers.From = new EndpointAddress(_uri);
			message.Headers.MessageId = new UniqueId(trackingUid);
			ULS.SendTraceTag(1385941u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "Preparing to enqueue message {0}.", trackingUid);
			Action postLockAction = null;
			lock (_enqueueMessageLock)
			{
				if (TrySendingMessageToReader(message, out postLockAction))
				{
					ULS.SendTraceTag(1385942u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "Message {0} will be sent to a waiting reader.", trackingUid);
				}
				else if (TrySendingMessageToWaiter(message, out postLockAction))
				{
					_readableMessage.Enqueue(message);
					ULS.SendTraceTag(1385943u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "Message {0} placed into the queue of readable messages.", trackingUid);
				}
				else
				{
					_waitableMessages.Enqueue(message);
					ULS.SendTraceTag(1385944u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "Message {0} is queued and pending ready to be waited for.", trackingUid);
				}
			}
			postLockAction?.Invoke();
			ULS.SendTraceTag(6099868u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "EnqueueMessage is complete for message {0}.", trackingUid);
		}

		private bool TrySendingMessageToReader(Message message, out Action postLockAction)
		{
			InProcessReaderAsyncResult reader;
			while (_pendingReaders.TryDequeue(out reader))
			{
				if (reader.TryReserveForUse())
				{
					postLockAction = delegate
					{
						reader.DispatchMessage(message);
					};
					return true;
				}
			}
			postLockAction = null;
			return false;
		}

		private bool TrySendingMessageToWaiter(Message message, out Action postLockAction)
		{
			InProcessWaiterAsyncResult waiter;
			while (_pendingWaiters.TryDequeue(out waiter))
			{
				if (waiter.TryReserveForUse())
				{
					postLockAction = delegate
					{
						waiter.NotifyMessageAvailable();
					};
					return true;
				}
			}
			postLockAction = null;
			return false;
		}

		public bool TryDequeueMessage(out Message message)
		{
			if (_readableMessage.TryDequeue(out message) || _waitableMessages.TryDequeue(out message))
			{
				return true;
			}
			message = null;
			return false;
		}

		public void SendResponse(Message response, Guid trackingUid)
		{
			ULS.SendTraceTag(1385945u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "SendResponse called for message {0}.", trackingUid);
			if (TryGetMessageDataForTrackingUid(trackingUid, out var messageData))
			{
				MessageBuffer messageBuffer = response.CreateBufferedCopy(int.MaxValue);
				messageData.Response = messageBuffer.CreateMessage();
				messageData.Event.Set();
			}
		}

		public Message ProcessMessage(Message request, PJContext context)
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Expected O, but got Unknown
			Guid guid = PSUtility.NewSequentialUid();
			string action = request.Headers.Action;
			string text = string.Format(CultureInfo.InvariantCulture, "InProcess message {0} for action {1}.", new object[2] { guid, action });
			SPMonitoredScope val = new SPMonitoredScope(text, (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				InProcessMessageData inProcessMessageData = new InProcessMessageData();
				inProcessMessageData.Action = action;
				inProcessMessageData.Event = new ManualResetEvent(initialState: false);
				InProcessMessageData inProcessMessageData2 = inProcessMessageData;
				if (s_inProcessMessages.TryAdd(guid, inProcessMessageData2))
				{
					EnqueueMessage(request, guid);
					if (inProcessMessageData2.Event.WaitOne(maxResponseWaitTime))
					{
						ULS.SendTraceTag(1385948u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "Received response for message {0}.", guid);
						s_inProcessMessages.TryRemove(guid, out var _);
						return inProcessMessageData2.Response;
					}
				}
				throw new TimeoutException("InProcess message did not complete, timed out.");
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		public ReaderWaiterRequestResult CompleteOrEnqueueReader(InProcessReaderAsyncResult reader, out Message message)
		{
			lock (_enqueueMessageLock)
			{
				if (TryDequeueMessage(out message))
				{
					ULS.SendTraceTag(1385949u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "There is a readable message, notifiying reader that message is available.");
					return ReaderWaiterRequestResult.Completed;
				}
				message = null;
				int num = _pendingReaders.Enqueue(reader);
				ULS.SendTraceTag(1385950u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "No messages are currently availalbe for reader, notifying reader it will need to wait. {0} total pending reader.", num);
				return ReaderWaiterRequestResult.Enqueued;
			}
		}

		public ReaderWaiterRequestResult CompleteOrEnqueueWaiter(InProcessWaiterAsyncResult waiter)
		{
			lock (_enqueueMessageLock)
			{
				if (_waitableMessages.TryDequeue(out var result))
				{
					_readableMessage.Enqueue(result);
					ULS.SendTraceTag(1385951u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "There was a waitable message, it has been moved the to readable queue. Notifiying reader that a message was waiting.");
					return ReaderWaiterRequestResult.Completed;
				}
				int num = _pendingWaiters.Enqueue(waiter);
				ULS.SendTraceTag(1385952u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Medium, "No messages are currently waiting, notifying waiter it will need to wait. {0} total pending waiters.", num);
				return ReaderWaiterRequestResult.Enqueued;
			}
		}

		internal static void ImpersonateCaller(OperationContext operationContext)
		{
			if (operationContext == null)
			{
				throw new ArgumentNullException("operationContext");
			}
			Guid trackingUid = MessageUtilities.GetMessageIdFromMessageHeaders(operationContext.IncomingMessageHeaders);
			if (!TryGetMessageDataForTrackingUid(trackingUid, out var data))
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Failed to find the identity for in-process message {0}.", new object[1] { trackingUid }), "trackingUid");
			}
			ULS.SendTraceTag(1930390u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Verbose, "Impersonating user {0} for in-process message {1}.", PIIUtility.FormatForPIIScrub(data.Principal.Identity.Name), trackingUid);
			IPrincipal original = Thread.CurrentPrincipal;
			HttpContext originalHttpContext = HttpContext.Current;
			Thread.CurrentPrincipal = data.Principal;
			HttpContext.Current = data.RequestContext;
			operationContext.OperationCompleted += delegate
			{
				Thread.CurrentPrincipal = original;
				HttpContext.Current = originalHttpContext;
				ULS.SendTraceTag(1930391u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.Verbose, "Ending impersonation of user {0} for in-process message {1}.", PIIUtility.FormatForPIIScrub(data.Principal.Identity.Name), trackingUid);
			};
		}

		public static bool TryGetActionForTrackingUid(Guid trackingUid, out string action)
		{
			if (TryGetMessageDataForTrackingUid(trackingUid, out var messageData))
			{
				action = messageData.Action;
				return true;
			}
			action = "";
			return false;
		}

		private static bool TryGetMessageDataForTrackingUid(Guid trackingUid, out InProcessMessageData messageData)
		{
			if (s_inProcessMessages.TryGetValue(trackingUid, out messageData))
			{
				return true;
			}
			ULS.SendTraceTag(6099869u, ULSCat.msoulscat_PS_InProcessServiceHost, ULSTraceLevel.High, "Failed to find Message data for the message {0}.  Sender timed out?", trackingUid);
			return false;
		}
	}

	private class InProcessReaderAsyncResult : InProcessAsyncResultWithTimeout
	{
		private Message _message;

		internal static IAsyncResult GetInstance(TimeSpan timeout, AsyncCallback callback, object state, EndpointAddress endpointAddress)
		{
			InProcessReaderAsyncResult inProcessReaderAsyncResult = new InProcessReaderAsyncResult(callback, state);
			if (GetProcessorForEndpoint(endpointAddress).CompleteOrEnqueueReader(inProcessReaderAsyncResult, out var message) == InProcessMessages.ReaderWaiterRequestResult.Completed)
			{
				inProcessReaderAsyncResult.DispatchMessage(message, completedSynchronously: true);
			}
			else if (timeout != TimeSpan.MaxValue)
			{
				inProcessReaderAsyncResult.StartTimeout(Convert.ToInt32(timeout.TotalMilliseconds));
			}
			return inProcessReaderAsyncResult;
		}

		private InProcessReaderAsyncResult(AsyncCallback callback, object state)
			: base(callback, state)
		{
		}

		private void DispatchMessage(Message message, bool completedSynchronously)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("InProcessReaderAsyncResult.DispatchMessage", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				_message = message;
				Complete(completedSynchronously);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		public void DispatchMessage(Message message)
		{
			DispatchMessage(message, completedSynchronously: false);
		}

		public static bool End(IAsyncResult result, out Message message)
		{
			InProcessReaderAsyncResult inProcessReaderAsyncResult = InProcessAsyncResult.End<InProcessReaderAsyncResult>(result);
			if (inProcessReaderAsyncResult != null && inProcessReaderAsyncResult.IsCompleted)
			{
				message = inProcessReaderAsyncResult._message;
				return true;
			}
			message = null;
			return false;
		}
	}

	private class HostInformation
	{
		public string Name;

		public Type ServiceInterface;

		public Type ServiceImplementation;
	}

	private class InProcessWaiterAsyncResult : InProcessAsyncResultWithTimeout
	{
		private bool _isMessageAvailable;

		internal static IAsyncResult GetInstance(TimeSpan timeout, AsyncCallback callback, object state, EndpointAddress endpointAddress)
		{
			InProcessWaiterAsyncResult inProcessWaiterAsyncResult = new InProcessWaiterAsyncResult(callback, state);
			if (GetProcessorForEndpoint(endpointAddress).CompleteOrEnqueueWaiter(inProcessWaiterAsyncResult) == InProcessMessages.ReaderWaiterRequestResult.Completed)
			{
				inProcessWaiterAsyncResult.NotifyMessageAvailable(completedSynchronously: true);
			}
			else if (timeout != TimeSpan.MaxValue)
			{
				inProcessWaiterAsyncResult.StartTimeout(Convert.ToInt32(timeout.TotalMilliseconds));
			}
			return inProcessWaiterAsyncResult;
		}

		private InProcessWaiterAsyncResult(AsyncCallback callback, object state)
			: base(callback, state)
		{
		}

		private void NotifyMessageAvailable(bool completedSynchronously)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			SPMonitoredScope val = new SPMonitoredScope("InProcessWaiterAsyncResult.NotifyMessageAvailable", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				_isMessageAvailable = true;
				Complete(completedSynchronously);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		public void NotifyMessageAvailable()
		{
			NotifyMessageAvailable(completedSynchronously: false);
		}

		internal static bool End(IAsyncResult result)
		{
			return InProcessAsyncResult.End<InProcessWaiterAsyncResult>(result)?._isMessageAvailable ?? false;
		}
	}

	internal const string InProcessScheme = "inproc";

	private const string WcfNamespace = "http://schemas.microsoft.com/office/project/server/webservices/";

	private static HostInformation[] s_inProcHostCreationInfo = new HostInformation[25]
	{
		new HostInformation
		{
			Name = "Admin",
			ServiceInterface = typeof(IAdmin),
			ServiceImplementation = typeof(NullChannelAdminImpl)
		},
		new HostInformation
		{
			Name = "Archive",
			ServiceInterface = typeof(IArchive),
			ServiceImplementation = typeof(NullChannelArchiveImpl)
		},
		new HostInformation
		{
			Name = "Calendar",
			ServiceInterface = typeof(ICalendar),
			ServiceImplementation = typeof(NullChannelCalendarImpl)
		},
		new HostInformation
		{
			Name = "CubeAdmin",
			ServiceInterface = typeof(ICubeAdmin),
			ServiceImplementation = typeof(NullChannelCubeAdminImpl)
		},
		new HostInformation
		{
			Name = "CustomFields",
			ServiceInterface = typeof(ICustomFields),
			ServiceImplementation = typeof(NullChannelCustomFieldsImpl)
		},
		new HostInformation
		{
			Name = "Driver",
			ServiceInterface = typeof(IDriver),
			ServiceImplementation = typeof(NullChannelDriverImpl)
		},
		new HostInformation
		{
			Name = "Engagement",
			ServiceInterface = typeof(IEngagement),
			ServiceImplementation = typeof(NullChannelEngagementImpl)
		},
		new HostInformation
		{
			Name = "Events",
			ServiceInterface = typeof(IEvents),
			ServiceImplementation = typeof(NullChannelEventsImpl)
		},
		new HostInformation
		{
			Name = "LookupTable",
			ServiceInterface = typeof(ILookupTable),
			ServiceImplementation = typeof(NullChannelLookupTableImpl)
		},
		new HostInformation
		{
			Name = "Notifications",
			ServiceInterface = typeof(INotifications),
			ServiceImplementation = typeof(NullChannelNotificationsImpl)
		},
		new HostInformation
		{
			Name = "ObjectLinkProvider",
			ServiceInterface = typeof(IObjectLinkProvider),
			ServiceImplementation = typeof(NullChannelObjectLinkProviderImpl)
		},
		new HostInformation
		{
			Name = "PortfolioAnalyses",
			ServiceInterface = typeof(IPortfolioAnalyses),
			ServiceImplementation = typeof(NullChannelPortfolioAnalysesImpl)
		},
		new HostInformation
		{
			Name = "PSAutomation",
			ServiceInterface = typeof(IPSAutomation),
			ServiceImplementation = typeof(NullChannelPSAutomationImpl)
		},
		new HostInformation
		{
			Name = "PWA",
			ServiceInterface = typeof(IPWA),
			ServiceImplementation = typeof(NullChannelPWAImpl)
		},
		new HostInformation
		{
			Name = "QueueSystem",
			ServiceInterface = typeof(IQueueSystem),
			ServiceImplementation = typeof(NullChannelQueueSystemImpl)
		},
		new HostInformation
		{
			Name = "Resource",
			ServiceInterface = typeof(IResource),
			ServiceImplementation = typeof(NullChannelResourceImpl)
		},
		new HostInformation
		{
			Name = "ResourcePlan",
			ServiceInterface = typeof(IResourcePlan),
			ServiceImplementation = typeof(NullChannelResourcePlanImpl)
		},
		new HostInformation
		{
			Name = "Security",
			ServiceInterface = typeof(ISecurity),
			ServiceImplementation = typeof(NullChannelSecurityImpl)
		},
		new HostInformation
		{
			Name = "Statusing",
			ServiceInterface = typeof(IStatusing),
			ServiceImplementation = typeof(NullChannelStatusingImpl)
		},
		new HostInformation
		{
			Name = "TimeSheet",
			ServiceInterface = typeof(ITimeSheet),
			ServiceImplementation = typeof(NullChannelTimeSheetImpl)
		},
		new HostInformation
		{
			Name = "UserData",
			ServiceInterface = typeof(IUserData),
			ServiceImplementation = typeof(NullChannelUserDataImpl)
		},
		new HostInformation
		{
			Name = "View",
			ServiceInterface = typeof(IView),
			ServiceImplementation = typeof(NullChannelViewImpl)
		},
		new HostInformation
		{
			Name = "WinProj",
			ServiceInterface = typeof(IWinProj),
			ServiceImplementation = typeof(NullChannelWinProjImpl)
		},
		new HostInformation
		{
			Name = "Workflow",
			ServiceInterface = typeof(IWorkflow),
			ServiceImplementation = typeof(NullChannelWorkflowImpl)
		},
		new HostInformation
		{
			Name = "WssInterop",
			ServiceInterface = typeof(IWssInterop),
			ServiceImplementation = typeof(NullChannelWssInteropImpl)
		}
	};

	private static IDictionary<string, Lazy<InProcessServiceHost>> s_inProcHosts = CreateServiceHosts();

	private static Regex s_actionRegex = new Regex(Regex.Escape("http://schemas.microsoft.com/office/project/server/webservices/") + "(?<businessObject>.+?)/.+?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

	private InProcessMessages MessageProcessor { get; set; }

	internal static void OnServiceImplCreated()
	{
		InProcessMessages.ImpersonateCaller(OperationContext.Current);
	}

	private static IDictionary<string, Lazy<InProcessServiceHost>> CreateServiceHosts()
	{
		return s_inProcHostCreationInfo.ToDictionary((HostInformation hostInfo) => hostInfo.Name, (HostInformation hostInfo) => new Lazy<InProcessServiceHost>(delegate
		{
			Uri uri = new Uri("inproc://localhost/" + hostInfo.Name);
			InProcessServiceHost inProcessServiceHost = new InProcessServiceHost(hostInfo.ServiceImplementation, uri);
			inProcessServiceHost.Authorization.PrincipalPermissionMode = PrincipalPermissionMode.UseWindowsGroups;
			inProcessServiceHost.AddServiceEndpoint(hostInfo.ServiceInterface, new CustomBinding(new InProcessTransportBindingElement()), uri);
			ServiceDebugBehavior serviceDebugBehavior = inProcessServiceHost.Description.Behaviors.Find<ServiceDebugBehavior>();
			if (serviceDebugBehavior == null)
			{
				inProcessServiceHost.Description.Behaviors.Add(new ServiceDebugBehavior
				{
					IncludeExceptionDetailInFaults = true
				});
			}
			else if (!serviceDebugBehavior.IncludeExceptionDetailInFaults)
			{
				serviceDebugBehavior.IncludeExceptionDetailInFaults = true;
			}
			foreach (ChannelDispatcher channelDispatcher in inProcessServiceHost.ChannelDispatchers)
			{
				channelDispatcher.MaxPendingReceives = int.MaxValue;
			}
			inProcessServiceHost.Open();
			Thread.MemoryBarrier();
			return inProcessServiceHost;
		}));
	}

	private InProcessServiceHost(Type serviceType, params Uri[] baseAddresses)
		: base(serviceType, baseAddresses)
	{
		MessageProcessor = new InProcessMessages(baseAddresses.First());
	}

	internal static Message ProcessMessage(Message message, WCFContext context)
	{
		return GetProcessorForMessageAction(message.Headers.Action).ProcessMessage(message, context);
	}

	internal static void SendReponse(Message message, Guid trackingUid)
	{
		GetProcessorForTrackingUid(trackingUid).SendResponse(message, trackingUid);
	}

	private static InProcessMessages GetProcessorForTrackingUid(Guid trackingUid)
	{
		InProcessMessages.TryGetActionForTrackingUid(trackingUid, out var action);
		return GetProcessorForMessageAction(action);
	}

	private static InProcessMessages GetProcessorForMessageAction(string action)
	{
		return GetProcessorForHost(s_actionRegex.Match(action).Groups["businessObject"].Value);
	}

	private static InProcessMessages GetProcessorForEndpoint(EndpointAddress endpointAddress)
	{
		return GetProcessorForHost(endpointAddress.Uri.Segments.Last().Split('/').Last());
	}

	private static InProcessMessages GetProcessorForHost(string hostName)
	{
		if (s_inProcHosts.TryGetValue(hostName, out var value))
		{
			return value.Value.MessageProcessor;
		}
		throw new InvalidOperationException("Incorrect inproc routing.  No inproc host is available for " + hostName + ".");
	}
}
