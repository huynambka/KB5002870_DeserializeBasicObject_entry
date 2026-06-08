using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000789 RID: 1929
	internal class SPCacheSLAAnalyzer
	{
		// Token: 0x06004B39 RID: 19257 RVA: 0x0024B036 File Offset: 0x00249236
		public SPCacheSLAAnalyzer(SPCacheSLAAnalyzer.SLAType sla)
		{
			this.slaType = sla;
		}

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x06004B3A RID: 19258 RVA: 0x0024B045 File Offset: 0x00249245
		private static uint ReadSLA
		{
			get
			{
				if (SPCacheSLAAnalyzer.readSLAms == 0U)
				{
					SPCacheSLAAnalyzer.readSLAms = SPCacheSLAAnalyzer.getSLAFromRegistry(SPCacheSLAAnalyzer.SLAType.Read);
				}
				return SPCacheSLAAnalyzer.readSLAms;
			}
		}

		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x06004B3B RID: 19259 RVA: 0x0024B05E File Offset: 0x0024925E
		private static uint WriteSLA
		{
			get
			{
				if (SPCacheSLAAnalyzer.writeSLAms == 0U)
				{
					SPCacheSLAAnalyzer.writeSLAms = SPCacheSLAAnalyzer.getSLAFromRegistry(SPCacheSLAAnalyzer.SLAType.Write);
				}
				return SPCacheSLAAnalyzer.writeSLAms;
			}
		}

		// Token: 0x06004B3C RID: 19260 RVA: 0x0024B078 File Offset: 0x00249278
		private static uint getSLAFromRegistry(SPCacheSLAAnalyzer.SLAType slaType)
		{
			uint num = 0U;
			uint num2 = 0U;
			string text = string.Empty;
			if (slaType == SPCacheSLAAnalyzer.SLAType.Read)
			{
				num2 = 30U;
				text = SPConstants.ConfigCacheReadSLAValueName;
			}
			else
			{
				num2 = 50U;
				text = SPConstants.ConfigCacheWriteSLAValueName;
			}
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					using (RegistryKey localMachine = Registry.LocalMachine)
					{
						using (RegistryKey registryKey = localMachine.OpenSubKey(SPUtilityInternal.VKEY_FPSEConfigDb, true))
						{
							if (registryKey != null)
							{
								object value = registryKey.GetValue(text);
								if (value != null)
								{
									num = Convert.ToUInt32(value);
								}
								else
								{
									num = num2;
									registryKey.SetValue(text, num);
								}
							}
							else
							{
								num = num2;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(18740689U), ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.High, "An error occurred while manipulating registry for SLA value: {0}", new object[] { ex.ToString() });
				num = num2;
			}
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(18740690U), ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Config cache. Operation: {0}. SLA: {1}", new object[]
			{
				slaType.ToString(),
				num
			});
			return num;
		}

		// Token: 0x06004B3D RID: 19261 RVA: 0x0024B1C8 File Offset: 0x002493C8
		public void Enter(SPCachePerformanceProvider perfCounterProvider)
		{
			if (this.slaType == SPCacheSLAAnalyzer.SLAType.Read)
			{
				this.timer = new SPExecutionTimeCounter(SPCacheSLAAnalyzer.ReadSLA);
			}
			else
			{
				this.timer = new SPExecutionTimeCounter(SPCacheSLAAnalyzer.WriteSLA);
			}
			perfCounterProvider.IncrementTotalReadOperationCounter();
		}

		// Token: 0x06004B3E RID: 19262 RVA: 0x0024B1FA File Offset: 0x002493FA
		public void Exit(SPCachePerformanceProvider perfCounterProvider)
		{
			if (!this.timer.ValueIsExcessive)
			{
				perfCounterProvider.IncrementTotalSLAReadOperationCounter();
			}
		}

		// Token: 0x04002E89 RID: 11913
		private const uint DefaultReadSLAms = 30U;

		// Token: 0x04002E8A RID: 11914
		private const uint DefaultWriteSLAms = 50U;

		// Token: 0x04002E8B RID: 11915
		private SPCacheSLAAnalyzer.SLAType slaType;

		// Token: 0x04002E8C RID: 11916
		private SPExecutionTimeCounter timer;

		// Token: 0x04002E8D RID: 11917
		private static uint readSLAms;

		// Token: 0x04002E8E RID: 11918
		private static uint writeSLAms;

		// Token: 0x0200078A RID: 1930
		internal enum SLAType
		{
			// Token: 0x04002E90 RID: 11920
			Read,
			// Token: 0x04002E91 RID: 11921
			Write
		}
	}
}
