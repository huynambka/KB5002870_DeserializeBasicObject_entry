using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200201F RID: 8223
	internal static class CpuFrequency
	{
		// Token: 0x06014446 RID: 83014 RVA: 0x007D5CA3 File Offset: 0x007D3EA3
		public static long CyclesFromMilliseconds(long msec)
		{
			return msec * CpuFrequency.CyclesPerMillisecond;
		}

		// Token: 0x06014447 RID: 83015 RVA: 0x007D5CAC File Offset: 0x007D3EAC
		public static long MillisecondsFromCycles(long cycles)
		{
			return cycles / CpuFrequency.CyclesPerMillisecond;
		}

		// Token: 0x06014448 RID: 83016 RVA: 0x007D5CB5 File Offset: 0x007D3EB5
		public static long NanosecondsFromCycles(long cycles)
		{
			return cycles / CpuFrequency.CyclesPerNanosecond;
		}

		// Token: 0x06014449 RID: 83017 RVA: 0x007D5CC0 File Offset: 0x007D3EC0
		static CpuFrequency()
		{
			try
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0"))
				{
					if (registryKey != null)
					{
						long num = 0L;
						object obj = registryKey.GetValue("~MHz");
						if (obj != null)
						{
							num = Convert.ToInt64(obj, CultureInfo.InvariantCulture);
						}
						else
						{
							obj = registryKey.GetValue("ProcessorNameString");
							if (obj != null)
							{
								string text = (string)obj;
								string[] array = text.Split(new char[] { ' ' });
								ULS.SendTraceTag(2397410U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Processor speed reg key: {0}", new object[] { text });
								if (array != null)
								{
									for (int i = 0; i < array.Length - 1; i++)
									{
										if (array[i] == "@")
										{
											string text2 = array[i + 1];
											ULS.SendTraceTag(2397411U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Processor speed string with GHz: {0}", new object[] { text2 });
											int num2;
											if ((num2 = text2.IndexOf("GHz", StringComparison.OrdinalIgnoreCase)) > 0)
											{
												ULS.SendTraceTag(2397440U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Processor speed string before cast: {0}", new object[] { text2.Substring(0, num2) });
												decimal num3 = Convert.ToDecimal(text2.Substring(0, num2), CultureInfo.InvariantCulture);
												num = Convert.ToInt64(num3 * 1000m);
											}
										}
									}
								}
							}
						}
						if (num > 1000L && num < 5000L)
						{
							ULS.SendTraceTag(2397441U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Processor speed: {0}", new object[] { num });
							CpuFrequency.CyclesPerMillisecond = num * 1000L;
							CpuFrequency.CyclesPerNanosecond = CpuFrequency.CyclesPerMillisecond / 1000000L;
						}
						else
						{
							ULS.SendTraceTag(1869655U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Ignoring weird value for processor speed: {0}", new object[] { num });
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1869656U, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "SPCPUCycleCounter static constructor exception ({0}); probably no processor speed value", new object[] { ex.Message });
			}
		}

		// Token: 0x0400D424 RID: 54308
		private static readonly long CyclesPerMillisecond = 3000000L;

		// Token: 0x0400D425 RID: 54309
		private static readonly long CyclesPerNanosecond = 3L;
	}
}
