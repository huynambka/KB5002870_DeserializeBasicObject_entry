using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.Diagnostics;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class WinProjTraceContext : IQueueMessageTraceLogger
{
	private IPlatformContext _context;

	private ULSCat _traceCategory;

	private Guid _sessionGuid;

	private string _sessionDescr;

	private Guid _jobGuid;

	private bool _traceVerboseEx;

	private bool _traceVerbose;

	private bool _traceMedium;

	private bool _traceHigh;

	private bool _traceUnexpected;

	private bool _traceMonitorable;

	private int _messageId = 1;

	private Guid _projectGuid;

	internal IPlatformContext Context => _context;

	internal ISet<string> EncodedClaims => _context.EncodedClaims;

	internal Guid ResId => _context.ResId;

	internal Guid TrackingId => _context.TrackingId;

	internal IPSError Error => _context.Error;

	internal ULSCat TraceCategory => _traceCategory;

	internal Guid SessionGuid
	{
		get
		{
			return _sessionGuid;
		}
		set
		{
			_sessionGuid = value;
		}
	}

	internal string SessionDescription
	{
		get
		{
			return _sessionDescr;
		}
		set
		{
			_sessionDescr = value;
		}
	}

	internal Guid JobGuid
	{
		get
		{
			return _jobGuid;
		}
		set
		{
			_jobGuid = value;
		}
	}

	public bool ShouldTraceVerboseEx => _traceVerboseEx;

	public bool ShouldTraceVerbose => _traceVerbose;

	public bool ShouldTraceMedium => _traceMedium;

	public bool ShouldTraceHigh => _traceHigh;

	public bool ShouldTraceUnexpected => _traceUnexpected;

	public bool ShouldTraceMonitorable => _traceMonitorable;

	public bool ShouldTracePerf => _traceMedium;

	public ULSTraceLevel PerfTraceLevel
	{
		get
		{
			if (!_traceVerbose)
			{
				return ULSTraceLevel.Medium;
			}
			return ULSTraceLevel.Verbose;
		}
	}

	public Guid ProjectGuid
	{
		get
		{
			return _projectGuid;
		}
		set
		{
			_projectGuid = value;
		}
	}

	internal WinProjTraceContext(IPlatformContext context, ULSCat traceCategory, Guid sessionGuid, string sessionDescr, Guid jobGuid, Guid projectGuid)
	{
		_context = context;
		_traceCategory = traceCategory;
		_sessionGuid = sessionGuid;
		_sessionDescr = sessionDescr;
		_jobGuid = jobGuid;
		_projectGuid = projectGuid;
		_traceVerboseEx = ULS.ShouldTrace(_traceCategory, ULSTraceLevel.VerboseEx);
		_traceVerbose = ULS.ShouldTrace(_traceCategory, ULSTraceLevel.Verbose);
		_traceMedium = ULS.ShouldTrace(_traceCategory, ULSTraceLevel.Medium);
		_traceHigh = ULS.ShouldTrace(_traceCategory, ULSTraceLevel.High);
		_traceMonitorable = ULS.ShouldTrace(_traceCategory, ULSTraceLevel.Monitorable);
		_traceUnexpected = ULS.ShouldTrace(_traceCategory, ULSTraceLevel.Unexpected);
	}

	internal bool ShouldTrace(ULSTraceLevel traceLevel)
	{
		return traceLevel switch
		{
			ULSTraceLevel.High => _traceHigh, 
			ULSTraceLevel.Medium => _traceMedium, 
			ULSTraceLevel.Monitorable => _traceMonitorable, 
			ULSTraceLevel.Unexpected => _traceUnexpected, 
			ULSTraceLevel.Verbose => _traceVerbose, 
			ULSTraceLevel.VerboseEx => _traceVerboseEx, 
			_ => ULS.ShouldTrace(_traceCategory, traceLevel), 
		};
	}

	public string GetTraceMessage(string message)
	{
		return string.Concat("[TrackingId:", _context.TrackingId, "][SessionGuid:", _sessionGuid, "][SessionDescr:", _sessionDescr, "][JobGuid:", _jobGuid, "][ProjectGuid:", _projectGuid, "][PS_AC][", _messageId++, "] ", message);
	}

	public void SendTrace(int traceLevel, string traceMessage)
	{
		_context.Error.SendTraceTag(1635087722u, _traceCategory, (ULSTraceLevel)traceLevel, GetTraceMessage(traceMessage));
	}
}
