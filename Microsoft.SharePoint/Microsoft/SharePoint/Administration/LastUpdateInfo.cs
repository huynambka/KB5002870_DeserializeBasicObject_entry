using System;
using System.Diagnostics;
using System.Globalization;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020007CE RID: 1998
	internal struct LastUpdateInfo
	{
		// Token: 0x06004E90 RID: 20112 RVA: 0x00261A48 File Offset: 0x0025FC48
		public void InitializeAsInvalid()
		{
			this.User = "Unknown";
			this.Process = "Unknown";
			this.Machine = "Unknown";
			this.Time = DateTime.MinValue;
			this.StackTrace = "Unknown";
			this.ThreadId = 0;
			this.CorrelationId = Guid.Empty;
		}

		// Token: 0x06004E91 RID: 20113 RVA: 0x00261AA0 File Offset: 0x0025FCA0
		public void Initialize()
		{
			this.User = Environment.UserDomainName + "\\" + Environment.UserName;
			this.Process = string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[]
			{
				SPSecurity.ProcessName,
				SPSecurity.ProcessId
			});
			this.Machine = Environment.MachineName;
			this.Time = DateTime.Now;
			this.ThreadId = Thread.CurrentThread.ManagedThreadId;
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Verbose))
			{
				this.StackTrace = new StackTrace(true).ToString();
			}
			this.CorrelationId = ULS.CorrelationGetVisibleID();
		}

		// Token: 0x06004E92 RID: 20114 RVA: 0x00261B4C File Offset: 0x0025FD4C
		public override string ToString()
		{
			return SPResource.GetString("LastUpdateFormatString", new object[]
			{
				this.User,
				this.Process,
				this.Machine,
				this.Time.ToString("MMMM dd, yyyy HH:mm:ss.ffff", CultureInfo.InvariantCulture),
				"\n"
			}) + string.Format(CultureInfo.InvariantCulture, "Stack trace (Thread [{0}] CorrelationId [{1}]): {2}", new object[] { this.ThreadId, this.CorrelationId, this.StackTrace });
		}

		// Token: 0x04002FED RID: 12269
		public string User;

		// Token: 0x04002FEE RID: 12270
		public string Process;

		// Token: 0x04002FEF RID: 12271
		public string Machine;

		// Token: 0x04002FF0 RID: 12272
		public DateTime Time;

		// Token: 0x04002FF1 RID: 12273
		public string StackTrace;

		// Token: 0x04002FF2 RID: 12274
		public int ThreadId;

		// Token: 0x04002FF3 RID: 12275
		public Guid CorrelationId;
	}
}
