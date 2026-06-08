using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration;

internal struct LastUpdateInfo
{
	public string User;

	public string Process;

	public string Machine;

	public DateTime Time;

	public string StackTrace;

	public int ThreadId;

	public Guid CorrelationId;

	public void InitializeAsInvalid()
	{
		User = "Unknown";
		Process = "Unknown";
		Machine = "Unknown";
		Time = DateTime.MinValue;
		StackTrace = "Unknown";
		ThreadId = 0;
		CorrelationId = Guid.Empty;
	}

	public void Initialize()
	{
		User = Environment.UserDomainName + "\\" + Environment.UserName;
		Process = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2]
		{
			SPSecurity.ProcessName,
			SPSecurity.ProcessId
		});
		Machine = Environment.MachineName;
		Time = DateTime.Now;
		ThreadId = Thread.CurrentThread.ManagedThreadId;
		if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Verbose))
		{
			StackTrace = new StackTrace(fNeedFileInfo: true).ToString();
		}
		CorrelationId = ULS.CorrelationGetVisibleID();
	}

	public override string ToString()
	{
		return SPResource.GetString("LastUpdateFormatString", User, Process, Machine, Time.ToString("MMMM dd, yyyy HH:mm:ss.ffff", CultureInfo.InvariantCulture), "\n") + string.Format(CultureInfo.InvariantCulture, "Stack trace (Thread [{0}] CorrelationId [{1}]): {2}", new object[3] { ThreadId, CorrelationId, StackTrace });
	}
}
