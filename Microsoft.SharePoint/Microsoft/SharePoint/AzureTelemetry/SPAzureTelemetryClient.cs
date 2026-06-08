using System;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.AzureTelemetry
{
	// Token: 0x0200102E RID: 4142
	internal class SPAzureTelemetryClient
	{
		// Token: 0x0600A744 RID: 42820 RVA: 0x0043C04C File Offset: 0x0043A24C
		protected SPAzureTelemetryClient()
		{
		}

		// Token: 0x170032D9 RID: 13017
		// (get) Token: 0x0600A745 RID: 42821 RVA: 0x0043C054 File Offset: 0x0043A254
		public static SPAzureTelemetryClient SharedInstance
		{
			get
			{
				SPAzureTelemetryClient.EnsureState();
				return SPAzureTelemetryClient.s_azureTelemetryClient;
			}
		}

		// Token: 0x0600A746 RID: 42822 RVA: 0x0043C061 File Offset: 0x0043A261
		public virtual void LogHealth1Point(string tenant, string workload, string stage, int latency)
		{
		}

		// Token: 0x170032DA RID: 13018
		// (get) Token: 0x0600A747 RID: 42823 RVA: 0x0043C063 File Offset: 0x0043A263
		public static int CurrentTimestamp
		{
			get
			{
				return Environment.TickCount;
			}
		}

		// Token: 0x0600A748 RID: 42824 RVA: 0x0043C06A File Offset: 0x0043A26A
		public static int GetLatency(int startTimestamp)
		{
			return Environment.TickCount - startTimestamp;
		}

		// Token: 0x0600A749 RID: 42825 RVA: 0x0043C074 File Offset: 0x0043A274
		private static bool EnsureState()
		{
			if (!SPAzureTelemetryClient.s_isHopeless && !SPAzureTelemetryClient.s_isInitialized)
			{
				lock (SPAzureTelemetryClient.s_lock)
				{
					if (!SPAzureTelemetryClient.s_isInitialized)
					{
						SPAzureTelemetryClient.ResetState();
					}
				}
			}
			return SPAzureTelemetryClient.s_isInitialized;
		}

		// Token: 0x0600A74A RID: 42826 RVA: 0x0043C0CC File Offset: 0x0043A2CC
		private static void ResetState()
		{
			SPAzureTelemetryClient.ClearState();
			try
			{
				Assembly assembly = Assembly.Load("Microsoft.SharePoint.AzureTelemetry.Online");
				Type type = assembly.GetType("Microsoft.SharePoint.AzureTelemetry.SPOnlineAzureTelemetryClient");
				SPAzureTelemetryClient.s_azureTelemetryClient = Activator.CreateInstance(type) as SPAzureTelemetryClient;
				SPAzureTelemetryClient.s_isHopeless = false;
				SPAzureTelemetryClient.s_isInitialized = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6902090U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.High, "[Azure Telemetry Factory] Exception caught while loading the Microsoft.SharePoint.AzureTelemetry assembly. Will be using the dummy implementation. \n'{0}'", new object[] { ex.ToString() });
				SPAzureTelemetryClient.ClearState();
			}
		}

		// Token: 0x0600A74B RID: 42827 RVA: 0x0043C154 File Offset: 0x0043A354
		private static void ClearState()
		{
			SPAzureTelemetryClient.s_isHopeless = true;
			SPAzureTelemetryClient.s_isInitialized = false;
			SPAzureTelemetryClient.s_azureTelemetryClient = new SPAzureTelemetryClient();
		}

		// Token: 0x040060AF RID: 24751
		private static readonly object s_lock = new object();

		// Token: 0x040060B0 RID: 24752
		private static bool s_isHopeless;

		// Token: 0x040060B1 RID: 24753
		private static bool s_isInitialized;

		// Token: 0x040060B2 RID: 24754
		private static SPAzureTelemetryClient s_azureTelemetryClient;
	}
}
