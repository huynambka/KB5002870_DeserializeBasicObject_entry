using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F78 RID: 8056
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public static class SPResourceMeasureConstants
	{
		// Token: 0x17005FED RID: 24557
		// (get) Token: 0x06013E26 RID: 81446 RVA: 0x007B2C55 File Offset: 0x007B0E55
		public static string CpuExecutionTime
		{
			get
			{
				return "CPUExecutionTime";
			}
		}

		// Token: 0x17005FEE RID: 24558
		// (get) Token: 0x06013E27 RID: 81447 RVA: 0x007B2C5C File Offset: 0x007B0E5C
		public static string PercentProcessorTime
		{
			get
			{
				return "PercentProcessorTime";
			}
		}

		// Token: 0x17005FEF RID: 24559
		// (get) Token: 0x06013E28 RID: 81448 RVA: 0x007B2C63 File Offset: 0x007B0E63
		public static string IdlePercentProcessorTime
		{
			get
			{
				return "IdlePercentProcessorTime";
			}
		}

		// Token: 0x17005FF0 RID: 24560
		// (get) Token: 0x06013E29 RID: 81449 RVA: 0x007B2C6A File Offset: 0x007B0E6A
		public static string ProcessVirtualBytes
		{
			get
			{
				return "ProcessVirtualBytes";
			}
		}

		// Token: 0x17005FF1 RID: 24561
		// (get) Token: 0x06013E2A RID: 81450 RVA: 0x007B2C71 File Offset: 0x007B0E71
		public static string ProcessHandleCount
		{
			get
			{
				return "ProcessHandleCount";
			}
		}

		// Token: 0x17005FF2 RID: 24562
		// (get) Token: 0x06013E2B RID: 81451 RVA: 0x007B2C78 File Offset: 0x007B0E78
		public static string ProcessThreadCount
		{
			get
			{
				return "ProcessThreadCount";
			}
		}

		// Token: 0x17005FF3 RID: 24563
		// (get) Token: 0x06013E2C RID: 81452 RVA: 0x007B2C7F File Offset: 0x007B0E7F
		public static string ProcessIOBytes
		{
			get
			{
				return "ProcessIOBytes";
			}
		}

		// Token: 0x17005FF4 RID: 24564
		// (get) Token: 0x06013E2D RID: 81453 RVA: 0x007B2C86 File Offset: 0x007B0E86
		public static string ProcessCPUCycles
		{
			get
			{
				return "ProcessCPUCycles";
			}
		}

		// Token: 0x17005FF5 RID: 24565
		// (get) Token: 0x06013E2E RID: 81454 RVA: 0x007B2C8D File Offset: 0x007B0E8D
		public static string AbnormalTerminationCount
		{
			get
			{
				return "AbnormalProcessTerminationCount";
			}
		}

		// Token: 0x17005FF6 RID: 24566
		// (get) Token: 0x06013E2F RID: 81455 RVA: 0x007B2C94 File Offset: 0x007B0E94
		public static string CriticalExceptionsCount
		{
			get
			{
				return "CriticalExceptionCount";
			}
		}

		// Token: 0x17005FF7 RID: 24567
		// (get) Token: 0x06013E30 RID: 81456 RVA: 0x007B2C9B File Offset: 0x007B0E9B
		public static string UnhandledExceptionsCount
		{
			get
			{
				return "UnhandledExceptionCount";
			}
		}

		// Token: 0x17005FF8 RID: 24568
		// (get) Token: 0x06013E31 RID: 81457 RVA: 0x007B2CA2 File Offset: 0x007B0EA2
		public static string UnresponsiveProcessCount
		{
			get
			{
				return "UnresponsiveprocessCount";
			}
		}

		// Token: 0x17005FF9 RID: 24569
		// (get) Token: 0x06013E32 RID: 81458 RVA: 0x007B2CA9 File Offset: 0x007B0EA9
		public static string ProcessingTime
		{
			get
			{
				return "ProcessingTime";
			}
		}

		// Token: 0x17005FFA RID: 24570
		// (get) Token: 0x06013E33 RID: 81459 RVA: 0x007B2CB0 File Offset: 0x007B0EB0
		public static string InvocationCount
		{
			get
			{
				return "InvocationCount";
			}
		}

		// Token: 0x17005FFB RID: 24571
		// (get) Token: 0x06013E34 RID: 81460 RVA: 0x007B2CB7 File Offset: 0x007B0EB7
		public static string SharePointDatabaseQueryTime
		{
			get
			{
				return "SharePointDatabaseQueryTime";
			}
		}

		// Token: 0x17005FFC RID: 24572
		// (get) Token: 0x06013E35 RID: 81461 RVA: 0x007B2CBE File Offset: 0x007B0EBE
		public static string SharePointDatabaseQueryCount
		{
			get
			{
				return "SharePointDatabaseQueryCount";
			}
		}

		// Token: 0x0400D03E RID: 53310
		internal const string cpuExecutionTime = "CPUExecutionTime";

		// Token: 0x0400D03F RID: 53311
		internal const string percentProcessorTime = "PercentProcessorTime";

		// Token: 0x0400D040 RID: 53312
		internal const string idlePercentProcessorTime = "IdlePercentProcessorTime";

		// Token: 0x0400D041 RID: 53313
		internal const string processVirtualBytes = "ProcessVirtualBytes";

		// Token: 0x0400D042 RID: 53314
		internal const string processHandleCount = "ProcessHandleCount";

		// Token: 0x0400D043 RID: 53315
		internal const string processThreadCount = "ProcessThreadCount";

		// Token: 0x0400D044 RID: 53316
		internal const string processIOBytes = "ProcessIOBytes";

		// Token: 0x0400D045 RID: 53317
		internal const string processCPUCycles = "ProcessCPUCycles";

		// Token: 0x0400D046 RID: 53318
		internal const string abnormalTerminationCount = "AbnormalProcessTerminationCount";

		// Token: 0x0400D047 RID: 53319
		internal const string criticalExceptionsCount = "CriticalExceptionCount";

		// Token: 0x0400D048 RID: 53320
		internal const string unhandledExceptionsCount = "UnhandledExceptionCount";

		// Token: 0x0400D049 RID: 53321
		internal const string unresponsiveProcessCount = "UnresponsiveprocessCount";

		// Token: 0x0400D04A RID: 53322
		internal const string processingTime = "ProcessingTime";

		// Token: 0x0400D04B RID: 53323
		internal const string invocationCount = "InvocationCount";

		// Token: 0x0400D04C RID: 53324
		internal const string sharePointDatabaseQueryTime = "SharePointDatabaseQueryTime";

		// Token: 0x0400D04D RID: 53325
		internal const string sharePointDatabaseQueryCount = "SharePointDatabaseQueryCount";
	}
}
