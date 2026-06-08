using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Threading;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer.Queue;

internal class ProcessMessageThread : IProcessMessage, IDisposable
{
	private enum OpCode
	{
		BeginMessageGroup,
		EndMessageGroup,
		HandleMessage
	}

	private Message _msg;

	private Group _messageGroup;

	private JobTicket _jobTicket;

	private MessageContext _mContext;

	private bool _complete;

	private OpCode _opCode;

	private IProcessMessage _processMessage;

	private IPlatformContext _context;

	private MessageProcessorContext _mpContext;

	private bool _disposed;

	private string _disposedMessage;

	public MessageProcessorContext Context
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "ProcessMessageThread", _disposedMessage);
			return _mpContext;
		}
	}

	public IPlatformContext PlatformContext
	{
		get
		{
			ThrowHelper.ThrowIfDisposed(_disposed, "ProcessMessageThread", _disposedMessage);
			return _context;
		}
	}

	public ProcessMessageThread(MessageProcessorContext context)
	{
		_mpContext = context;
		_processMessage = ProjectProcessMessageMultiplexer.GetProjectProcessMessageMultiplexer(_mpContext, out _context);
	}

	public IPSError GetPSError()
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProcessMessageThread", _disposedMessage);
		return _context.Error;
	}

	public void HandleMessage(Message msg, Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProcessMessageThread", _disposedMessage);
		_msg = msg;
		_messageGroup = messageGroup;
		_jobTicket = jobTicket;
		_mContext = mContext;
		_opCode = OpCode.HandleMessage;
		ThreadEntry();
	}

	public void BeginMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProcessMessageThread", _disposedMessage);
		_messageGroup = messageGroup;
		_jobTicket = jobTicket;
		_mContext = mContext;
		_opCode = OpCode.BeginMessageGroup;
		ThreadEntry();
	}

	public void EndMessageGroup(Group messageGroup, JobTicket jobTicket, MessageContext mContext, bool complete)
	{
		ThrowHelper.ThrowIfDisposed(_disposed, "ProcessMessageThread", _disposedMessage);
		_messageGroup = messageGroup;
		_jobTicket = jobTicket;
		_mContext = mContext;
		_complete = complete;
		_opCode = OpCode.EndMessageGroup;
		ThreadEntry();
	}

	private void ThreadEntry()
	{
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		ULS.SendTraceTag(1713417u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "BeginRequest Queue: {0}", (_messageGroup != null) ? _messageGroup.MessageType.ToString() : "Null Queue MessageGroup");
		try
		{
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo(_context.LCID);
			if (!Thread.CurrentThread.CurrentUICulture.Equals(cultureInfo))
			{
				Thread.CurrentThread.CurrentUICulture = cultureInfo;
			}
			if (!Thread.CurrentThread.CurrentCulture.Equals(CultureInfo.InvariantCulture))
			{
				Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "processing {0} for", new object[1] { _opCode });
			if (_msg != null)
			{
				object messageBody = _msg.MessageBody;
				string arg = ((messageBody == null) ? _msg.GetType().Name : messageBody.GetType().Name);
				stringBuilder.AppendFormat(" message {0}, message id {1}", arg, _msg.MessageId);
			}
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", message group {0}, uid {1}", new object[2] { _messageGroup.MessageType, _messageGroup.GroupId });
			SPMonitoredScope val = new SPMonitoredScope(stringBuilder.ToString());
			try
			{
				switch (_opCode)
				{
				case OpCode.BeginMessageGroup:
					_processMessage.BeginMessageGroup(_messageGroup, _jobTicket, _mContext);
					break;
				case OpCode.EndMessageGroup:
					_processMessage.EndMessageGroup(_messageGroup, _jobTicket, _mContext, _complete);
					break;
				case OpCode.HandleMessage:
					_processMessage.HandleMessage(_msg, _messageGroup, _jobTicket, _mContext);
					break;
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (ThreadAbortException)
		{
			_context.Error.SendTraceTag(947140144u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] Message handler for group {0}, group id {1} with opcode {2} was aborted via thread abort exception", _messageGroup.MessageType, _messageGroup.GroupId, _opCode);
		}
		catch (Exception ex2)
		{
			_context.Error.SendEventTag(959788144u, ULSCat.msoulscat_PS_QueueJobHandler, PSUlsEventID.QueueUnexpectedException, "ProjectQ", ex2);
			_context.Error.SendTraceTag(947140145u, ULSCat.msoulscat_PS_QueueJobHandler, ULSTraceLevel.Medium, "[QUEUE] Message handler for group {0}, group id {1} threw an exception: {2}", _messageGroup.MessageType, _messageGroup.GroupId, ex2);
		}
		finally
		{
			ULS.SendTraceTag(1713418u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Verbose, "EndRequest Queue");
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _context != null)
			{
				_context.Dispose();
				_context = null;
			}
			_disposed = true;
			_disposedMessage = string.Format(CultureInfo.InvariantCulture, "dispose stacktrace = {0}, managed thread id = {1}", new object[2]
			{
				new StackTrace(),
				Thread.CurrentThread.ManagedThreadId
			});
		}
	}
}
