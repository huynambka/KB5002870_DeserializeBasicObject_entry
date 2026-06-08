using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

internal static class PerfCounterWrapper
{
	private static object lockObject = new object();

	private static Dictionary<POIDBase, Dictionary<string, int>> instances = new Dictionary<POIDBase, Dictionary<string, int>>(5);

	private static int GetCounterInstanceHandle(POIDBase poid, string instanceName)
	{
		lock (lockObject)
		{
			if (!instances.ContainsKey(poid))
			{
				int num = ULS.PerfmonInstanceCreate(poid, instanceName);
				if (num >= 0)
				{
					Dictionary<string, int> dictionary = new Dictionary<string, int>(5);
					dictionary.Add(instanceName, num);
					instances.Add(poid, dictionary);
				}
				return num;
			}
			if (!instances[poid].ContainsKey(instanceName))
			{
				int num2 = ULS.PerfmonInstanceCreate(poid, instanceName);
				if (num2 >= 0)
				{
					instances[poid].Add(instanceName, num2);
				}
				return num2;
			}
			return instances[poid][instanceName];
		}
	}

	internal static void IncrementCounterInstance(POIDBase poid, PCIDBase pcid, string instanceName)
	{
		IncrementCounterInstance(poid, pcid, instanceName, 1L);
	}

	internal static void IncrementCounterInstance(POIDBase poid, PCIDBase pcid, string instanceName, long value)
	{
		if (!string.IsNullOrEmpty(instanceName))
		{
			int counterInstanceHandle = GetCounterInstanceHandle(poid, instanceName);
			if (value == 1)
			{
				ULS.PerfmonInstanceEvent(counterInstanceHandle, pcid);
			}
			else
			{
				ULS.PerfmonInstanceIncrement(counterInstanceHandle, pcid, value);
			}
		}
	}

	internal static void SetCounterInstance(POIDBase poid, PCIDBase pcid, string instanceName, long value)
	{
		if (!string.IsNullOrEmpty(instanceName))
		{
			int counterInstanceHandle = GetCounterInstanceHandle(poid, instanceName);
			ULS.PerfmonInstanceSet(counterInstanceHandle, pcid, value);
		}
	}

	internal static void IncrementCounter(PCIDBase pcid)
	{
		ULS.PerfmonEvent(pcid);
	}

	internal static void IncrementCounter(PCIDBase pcid, long value)
	{
		ULS.PerfmonIncrement(pcid, value);
	}

	internal static void SetCounter(PCIDBase pcid, long value)
	{
		ULS.PerfmonSet(pcid, value);
	}

	private static PCIDBase GetOnlinePcidFromMethodInstanceType(MethodInstanceType methodInstanceType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected I4, but got Unknown
		return (methodInstanceType - 1) switch
		{
			0 => PCID.FindersPerSecond, 
			1 => PCID.SpecificFindersPerSecond, 
			3 => PCID.GenericInvokersPerSecond, 
			4 => PCID.IdEnumeratorsPerSecond, 
			5 => PCID.ScalarsPerSecond, 
			6 => PCID.AccessCheckersPerSecond, 
			7 => PCID.CreatorsPerSecond, 
			8 => PCID.UpdatersPerSecond, 
			9 => PCID.DeletersPerSecond, 
			10 => PCID.ChangedIdEnumeratorsPerSecond, 
			11 => PCID.DeletedIdEnumeratorsPerSecond, 
			12 => PCID.AssociationNavigatorsPerSecond, 
			13 => PCID.AssociatorsPerSecond, 
			14 => PCID.DisassociatorsPerSecond, 
			15 => PCID.StreamAccessorsPerSecond, 
			16 => PCID.BinarySecurityDescriptorAccessorsPerSecond, 
			19 => PCID.BulkSpecificFindersPerSecond, 
			21 => PCID.BulkAssociatedIdEnumeratorsPerSecond, 
			22 => PCID.BulkAssociationNavigatorsPerSecond, 
			23 => PCID.BulkIdEnumeratorsPerSecond, 
			_ => null, 
		};
	}

	internal static void IncrementBdcOnlineStereotypeCounterInstance(MethodInstanceType methodInstanceType, string instanceName)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(instanceName))
		{
			PCIDBase onlinePcidFromMethodInstanceType = GetOnlinePcidFromMethodInstanceType(methodInstanceType);
			if (onlinePcidFromMethodInstanceType != null)
			{
				IncrementCounterInstance(POID.BdcOnline_Obj, onlinePcidFromMethodInstanceType, instanceName, 1L);
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.TotalCallsPerSecond, instanceName, 1L);
			}
		}
	}

	internal static void IncrementBdcOnlineCounterInstance(BdcOnlinePerfCounter counter, string instanceName)
	{
		if (!string.IsNullOrEmpty(instanceName))
		{
			switch (counter)
			{
			case BdcOnlinePerfCounter.FindersPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.FindersPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.SpecificFindersPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.SpecificFindersPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.GenericInvokersPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.GenericInvokersPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.IdEnumeratorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.IdEnumeratorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.ScalarsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.ScalarsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.AccessCheckersPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.AccessCheckersPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.CreatorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.CreatorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.UpdatersPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.UpdatersPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.DeletersPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.DeletersPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.ChangedIdEnumeratorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.ChangedIdEnumeratorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.DeletedIdEnumeratorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.DeletedIdEnumeratorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.AssociationNavigatorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.AssociationNavigatorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.AssociatorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.AssociatorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.DisassociatorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.DisassociatorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.StreamAccessorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.StreamAccessorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.BinarySecurityDesciptorAcessorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.BinarySecurityDescriptorAccessorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.BulkSpecificFindersPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.BulkSpecificFindersPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.BulkAssociatedIdEnumeratorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.BulkAssociatedIdEnumeratorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.BulkAssociationNavigatorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.BulkAssociationNavigatorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.BulkIdEnumeratorsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.BulkIdEnumeratorsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.TotalCallsPerSecond:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.TotalCallsPerSecond, instanceName);
				break;
			case BdcOnlinePerfCounter.TotalFailures:
				IncrementCounterInstance(POID.BdcOnline_Obj, PCID.OnlineFailures, instanceName);
				break;
			}
		}
	}

	internal static void IncrementBdcMetadataCounter(BdcMetadataPerfCounter counter)
	{
		IncrementBdcMetadataCounter(counter, 1L);
	}

	internal static void IncrementBdcMetadataCounter(BdcMetadataPerfCounter counter, long value)
	{
		switch (counter)
		{
		case BdcMetadataPerfCounter.CacheHitsPerSecond:
			IncrementCounter(PCID.CacheHitsPerSecond, value);
			break;
		case BdcMetadataPerfCounter.CacheMissesPerSecond:
			IncrementCounter(PCID.CacheMissesPerSecond, value);
			break;
		}
	}
}
