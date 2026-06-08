using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.SharePoint.Administration;

internal class SPCacheSLAAnalyzer
{
	internal enum SLAType
	{
		Read,
		Write
	}

	private const uint DefaultReadSLAms = 30u;

	private const uint DefaultWriteSLAms = 50u;

	private SLAType slaType;

	private SPExecutionTimeCounter timer;

	private static uint readSLAms;

	private static uint writeSLAms;

	private static uint ReadSLA
	{
		get
		{
			if (readSLAms == 0)
			{
				readSLAms = getSLAFromRegistry(SLAType.Read);
			}
			return readSLAms;
		}
	}

	private static uint WriteSLA
	{
		get
		{
			if (writeSLAms == 0)
			{
				writeSLAms = getSLAFromRegistry(SLAType.Write);
			}
			return writeSLAms;
		}
	}

	public SPCacheSLAAnalyzer(SLAType sla)
	{
		slaType = sla;
	}

	private static uint getSLAFromRegistry(SLAType slaType)
	{
		uint num = 0u;
		uint num2 = 0u;
		string empty = string.Empty;
		if (slaType == SLAType.Read)
		{
			num2 = 30u;
			empty = SPConstants.ConfigCacheReadSLAValueName;
		}
		else
		{
			num2 = 50u;
			empty = SPConstants.ConfigCacheWriteSLAValueName;
		}
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				using RegistryKey registryKey = Registry.LocalMachine;
				using RegistryKey registryKey2 = registryKey.OpenSubKey(SPUtilityInternal.VKEY_FPSEConfigDb, writable: true);
				if (registryKey2 != null)
				{
					object value = registryKey2.GetValue(empty);
					if (value != null)
					{
						num = Convert.ToUInt32(value);
					}
					else
					{
						num = num2;
						registryKey2.SetValue(empty, num);
					}
				}
				else
				{
					num = num2;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(TaggingUtilities.ReserveTag(18740689u), ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.High, "An error occurred while manipulating registry for SLA value: {0}", ex.ToString());
			num = num2;
		}
		ULS.SendTraceTag(TaggingUtilities.ReserveTag(18740690u), ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Medium, "Config cache. Operation: {0}. SLA: {1}", slaType.ToString(), num);
		return num;
	}

	public void Enter(SPCachePerformanceProvider perfCounterProvider)
	{
		if (slaType == SLAType.Read)
		{
			timer = new SPExecutionTimeCounter(ReadSLA);
		}
		else
		{
			timer = new SPExecutionTimeCounter(WriteSLA);
		}
		perfCounterProvider.IncrementTotalReadOperationCounter();
	}

	public void Exit(SPCachePerformanceProvider perfCounterProvider)
	{
		if (!timer.ValueIsExcessive)
		{
			perfCounterProvider.IncrementTotalSLAReadOperationCounter();
		}
	}
}
