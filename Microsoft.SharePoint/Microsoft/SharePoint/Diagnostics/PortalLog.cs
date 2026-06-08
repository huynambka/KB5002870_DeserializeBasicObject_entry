using System;
using System.Diagnostics;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x020037C9 RID: 14281
	internal sealed class PortalLog
	{
		// Token: 0x060210E4 RID: 135396 RVA: 0x00B7B402 File Offset: 0x00B79602
		private PortalLog()
		{
		}

		// Token: 0x060210E5 RID: 135397 RVA: 0x00B7B40A File Offset: 0x00B7960A
		[Conditional("DEBUG")]
		public static void LaunchWatson(Exception ex)
		{
		}

		// Token: 0x060210E6 RID: 135398 RVA: 0x00B7B40C File Offset: 0x00B7960C
		[Conditional("DEBUG")]
		public static void LaunchWatsonTag(int tagID, ULSCat categoryID, Exception ex)
		{
		}

		// Token: 0x060210E7 RID: 135399 RVA: 0x00B7B40E File Offset: 0x00B7960E
		public static void ShipLaunchWatson(Exception ex)
		{
		}

		// Token: 0x060210E8 RID: 135400 RVA: 0x00B7B410 File Offset: 0x00B79610
		public static void ShipLaunchWatsonTag(int tagID, ULSCat categoryID, Exception ex)
		{
		}

		// Token: 0x060210E9 RID: 135401 RVA: 0x00B7B412 File Offset: 0x00B79612
		public static void ShipLaunchWatson(Exception ex, string strExceptionContextInformationToLog)
		{
		}

		// Token: 0x060210EA RID: 135402 RVA: 0x00B7B414 File Offset: 0x00B79614
		public static void ShipLaunchWatsonTag(int tagID, ULSCat categoryID, Exception ex, string strExceptionContextInformationToLog)
		{
		}

		// Token: 0x060210EB RID: 135403 RVA: 0x00B7B416 File Offset: 0x00B79616
		[Conditional("DEBUG")]
		public static void DebugLogString(PortalLogLevel Level, string format, params object[] Data)
		{
		}

		// Token: 0x060210EC RID: 135404 RVA: 0x00B7B418 File Offset: 0x00B79618
		[Conditional("DEBUG")]
		public static void DebugLogStringTag(int tagID, ULSCat categoryID, PortalLogLevel level, string format, params object[] args)
		{
		}

		// Token: 0x060210ED RID: 135405 RVA: 0x00B7B41A File Offset: 0x00B7961A
		public static bool ShouldLog(PortalLogLevel Level)
		{
			return false;
		}

		// Token: 0x060210EE RID: 135406 RVA: 0x00B7B41D File Offset: 0x00B7961D
		public static bool ShouldLog(PortalLogLevel level, ULSCat categoryID)
		{
			return false;
		}

		// Token: 0x060210EF RID: 135407 RVA: 0x00B7B420 File Offset: 0x00B79620
		public static void LogString(string format, params object[] args)
		{
		}

		// Token: 0x060210F0 RID: 135408 RVA: 0x00B7B422 File Offset: 0x00B79622
		public static void LogStringTag(int tag, ULSCat categoryID, string format, params object[] args)
		{
		}

		// Token: 0x060210F1 RID: 135409 RVA: 0x00B7B424 File Offset: 0x00B79624
		public static void EnterFunction(string s)
		{
		}

		// Token: 0x060210F2 RID: 135410 RVA: 0x00B7B426 File Offset: 0x00B79626
		public static void EnterFunctionTag(int tag, ULSCat categoryID, string s)
		{
		}

		// Token: 0x060210F3 RID: 135411 RVA: 0x00B7B428 File Offset: 0x00B79628
		public static void LeaveFunction(string s)
		{
		}

		// Token: 0x060210F4 RID: 135412 RVA: 0x00B7B42A File Offset: 0x00B7962A
		public static void LeaveFunctionTag(int tag, ULSCat categoryID, string s)
		{
		}
	}
}
