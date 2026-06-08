using System;
using System.Diagnostics;
using System.Globalization;

namespace Microsoft.SharePoint
{
	// Token: 0x02000C83 RID: 3203
	internal class Tracer
	{
		// Token: 0x06008984 RID: 35204 RVA: 0x003CF135 File Offset: 0x003CD335
		private Tracer()
		{
		}

		// Token: 0x17002911 RID: 10513
		// (get) Token: 0x06008985 RID: 35205 RVA: 0x003CF13D File Offset: 0x003CD33D
		// (set) Token: 0x06008986 RID: 35206 RVA: 0x003CF144 File Offset: 0x003CD344
		internal static TraceListener Listener
		{
			get
			{
				return Tracer.listener;
			}
			set
			{
				Tracer.listener = value;
			}
		}

		// Token: 0x06008987 RID: 35207 RVA: 0x003CF14C File Offset: 0x003CD34C
		internal static void TraceLogInfo(string toTrace, params object[] args)
		{
			Tracer.SendTrace(toTrace, "INF", args);
		}

		// Token: 0x06008988 RID: 35208 RVA: 0x003CF15A File Offset: 0x003CD35A
		internal static void TraceLogWarn(string toTrace, params object[] args)
		{
			Tracer.SendTrace(toTrace, "WRN", args);
		}

		// Token: 0x06008989 RID: 35209 RVA: 0x003CF168 File Offset: 0x003CD368
		internal static void TraceLogError(string toTrace, params object[] args)
		{
			Tracer.SendTrace(toTrace, "ERR", args);
		}

		// Token: 0x0600898A RID: 35210 RVA: 0x003CF176 File Offset: 0x003CD376
		internal static void Leave(string function)
		{
			Tracer.SendTrace(function, "LEAVE");
		}

		// Token: 0x0600898B RID: 35211 RVA: 0x003CF183 File Offset: 0x003CD383
		internal static void Enter(string function)
		{
			Tracer.SendTrace(function, "ENTER");
		}

		// Token: 0x0600898C RID: 35212 RVA: 0x003CF190 File Offset: 0x003CD390
		internal static void SendTrace(string ToTrace, string category, params object[] args)
		{
			string text;
			if (args != null)
			{
				text = string.Format(CultureInfo.InvariantCulture, ToTrace, args);
			}
			else
			{
				text = ToTrace;
			}
			Tracer.SendTrace(text, category);
		}

		// Token: 0x0600898D RID: 35213 RVA: 0x003CF1BA File Offset: 0x003CD3BA
		internal static void SendTrace(string ToTrace, string category)
		{
			if (Tracer.listener != null)
			{
				Tracer.listener.WriteLine(ToTrace, category);
			}
		}

		// Token: 0x04004D76 RID: 19830
		private const string InformationalTrace = "INF";

		// Token: 0x04004D77 RID: 19831
		private const string ErrorTrace = "ERR";

		// Token: 0x04004D78 RID: 19832
		private const string WarningTrace = "WRN";

		// Token: 0x04004D79 RID: 19833
		private const string EnterFunctionTrace = "ENTER";

		// Token: 0x04004D7A RID: 19834
		private const string LeaveFunctionTrace = "LEAVE";

		// Token: 0x04004D7B RID: 19835
		private static TraceListener listener;
	}
}
