using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Utilities;

internal static class CpuFrequency
{
	private static readonly long CyclesPerMillisecond;

	private static readonly long CyclesPerNanosecond;

	public static long CyclesFromMilliseconds(long msec)
	{
		return msec * CyclesPerMillisecond;
	}

	public static long MillisecondsFromCycles(long cycles)
	{
		return cycles / CyclesPerMillisecond;
	}

	public static long NanosecondsFromCycles(long cycles)
	{
		return cycles / CyclesPerNanosecond;
	}

	static CpuFrequency()
	{
		CyclesPerMillisecond = 3000000L;
		CyclesPerNanosecond = 3L;
		try
		{
			using RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0");
			if (registryKey == null)
			{
				return;
			}
			long num = 0L;
			object value = registryKey.GetValue("~MHz");
			if (value != null)
			{
				num = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			}
			else
			{
				value = registryKey.GetValue("ProcessorNameString");
				if (value != null)
				{
					string text = (string)value;
					string[] array = text.Split(' ');
					ULS.SendTraceTag(2397410u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Processor speed reg key: {0}", text);
					if (array != null)
					{
						for (int i = 0; i < array.Length - 1; i++)
						{
							if (array[i] == "@")
							{
								string text2 = array[i + 1];
								ULS.SendTraceTag(2397411u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Processor speed string with GHz: {0}", text2);
								int length;
								if ((length = text2.IndexOf("GHz", StringComparison.OrdinalIgnoreCase)) > 0)
								{
									ULS.SendTraceTag(2397440u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Verbose, "Processor speed string before cast: {0}", text2.Substring(0, length));
									decimal num2 = Convert.ToDecimal(text2.Substring(0, length), CultureInfo.InvariantCulture);
									num = Convert.ToInt64(num2 * 1000m);
								}
							}
						}
					}
				}
			}
			if (num > 1000 && num < 5000)
			{
				ULS.SendTraceTag(2397441u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Medium, "Processor speed: {0}", num);
				CyclesPerMillisecond = num * 1000;
				CyclesPerNanosecond = CyclesPerMillisecond / 1000000;
			}
			else
			{
				ULS.SendTraceTag(1869655u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "Ignoring weird value for processor speed: {0}", num);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1869656u, ULSCat.msoulscat_WSS_Monitoring, ULSTraceLevel.Unexpected, "SPCPUCycleCounter static constructor exception ({0}); probably no processor speed value", ex.Message);
		}
	}
}
