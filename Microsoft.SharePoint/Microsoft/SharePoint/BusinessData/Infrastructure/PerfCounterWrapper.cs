using System;
using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.Infrastructure
{
	// Token: 0x02003615 RID: 13845
	internal static class PerfCounterWrapper
	{
		// Token: 0x06020331 RID: 131889 RVA: 0x00B286A0 File Offset: 0x00B268A0
		private static int GetCounterInstanceHandle(POIDBase poid, string instanceName)
		{
			int num2;
			lock (PerfCounterWrapper.lockObject)
			{
				if (!PerfCounterWrapper.instances.ContainsKey(poid))
				{
					int num = ULS.PerfmonInstanceCreate(poid, instanceName);
					if (num >= 0)
					{
						Dictionary<string, int> dictionary = new Dictionary<string, int>(5);
						dictionary.Add(instanceName, num);
						PerfCounterWrapper.instances.Add(poid, dictionary);
					}
					num2 = num;
				}
				else if (!PerfCounterWrapper.instances[poid].ContainsKey(instanceName))
				{
					int num3 = ULS.PerfmonInstanceCreate(poid, instanceName);
					if (num3 >= 0)
					{
						PerfCounterWrapper.instances[poid].Add(instanceName, num3);
					}
					num2 = num3;
				}
				else
				{
					num2 = PerfCounterWrapper.instances[poid][instanceName];
				}
			}
			return num2;
		}

		// Token: 0x06020332 RID: 131890 RVA: 0x00B28760 File Offset: 0x00B26960
		internal static void IncrementCounterInstance(POIDBase poid, PCIDBase pcid, string instanceName)
		{
			PerfCounterWrapper.IncrementCounterInstance(poid, pcid, instanceName, 1L);
		}

		// Token: 0x06020333 RID: 131891 RVA: 0x00B2876C File Offset: 0x00B2696C
		internal static void IncrementCounterInstance(POIDBase poid, PCIDBase pcid, string instanceName, long value)
		{
			if (string.IsNullOrEmpty(instanceName))
			{
				return;
			}
			int counterInstanceHandle = PerfCounterWrapper.GetCounterInstanceHandle(poid, instanceName);
			if (value == 1L)
			{
				ULS.PerfmonInstanceEvent(counterInstanceHandle, pcid);
				return;
			}
			ULS.PerfmonInstanceIncrement(counterInstanceHandle, pcid, value);
		}

		// Token: 0x06020334 RID: 131892 RVA: 0x00B287A0 File Offset: 0x00B269A0
		internal static void SetCounterInstance(POIDBase poid, PCIDBase pcid, string instanceName, long value)
		{
			if (string.IsNullOrEmpty(instanceName))
			{
				return;
			}
			int counterInstanceHandle = PerfCounterWrapper.GetCounterInstanceHandle(poid, instanceName);
			ULS.PerfmonInstanceSet(counterInstanceHandle, pcid, value);
		}

		// Token: 0x06020335 RID: 131893 RVA: 0x00B287C6 File Offset: 0x00B269C6
		internal static void IncrementCounter(PCIDBase pcid)
		{
			ULS.PerfmonEvent(pcid);
		}

		// Token: 0x06020336 RID: 131894 RVA: 0x00B287CE File Offset: 0x00B269CE
		internal static void IncrementCounter(PCIDBase pcid, long value)
		{
			ULS.PerfmonIncrement(pcid, value);
		}

		// Token: 0x06020337 RID: 131895 RVA: 0x00B287D7 File Offset: 0x00B269D7
		internal static void SetCounter(PCIDBase pcid, long value)
		{
			ULS.PerfmonSet(pcid, value);
		}

		// Token: 0x06020338 RID: 131896 RVA: 0x00B287E0 File Offset: 0x00B269E0
		private static PCIDBase GetOnlinePcidFromMethodInstanceType(MethodInstanceType methodInstanceType)
		{
			switch (methodInstanceType)
			{
			case MethodInstanceType.Finder:
				return PCID.FindersPerSecond;
			case MethodInstanceType.SpecificFinder:
				return PCID.SpecificFindersPerSecond;
			case MethodInstanceType.GenericInvoker:
				return PCID.GenericInvokersPerSecond;
			case MethodInstanceType.IdEnumerator:
				return PCID.IdEnumeratorsPerSecond;
			case MethodInstanceType.Scalar:
				return PCID.ScalarsPerSecond;
			case MethodInstanceType.AccessChecker:
				return PCID.AccessCheckersPerSecond;
			case MethodInstanceType.Creator:
				return PCID.CreatorsPerSecond;
			case MethodInstanceType.Updater:
				return PCID.UpdatersPerSecond;
			case MethodInstanceType.Deleter:
				return PCID.DeletersPerSecond;
			case MethodInstanceType.ChangedIdEnumerator:
				return PCID.ChangedIdEnumeratorsPerSecond;
			case MethodInstanceType.DeletedIdEnumerator:
				return PCID.DeletedIdEnumeratorsPerSecond;
			case MethodInstanceType.AssociationNavigator:
				return PCID.AssociationNavigatorsPerSecond;
			case MethodInstanceType.Associator:
				return PCID.AssociatorsPerSecond;
			case MethodInstanceType.Disassociator:
				return PCID.DisassociatorsPerSecond;
			case MethodInstanceType.StreamAccessor:
				return PCID.StreamAccessorsPerSecond;
			case MethodInstanceType.BinarySecurityDescriptorAccessor:
				return PCID.BinarySecurityDescriptorAccessorsPerSecond;
			case MethodInstanceType.BulkSpecificFinder:
				return PCID.BulkSpecificFindersPerSecond;
			case MethodInstanceType.BulkAssociatedIdEnumerator:
				return PCID.BulkAssociatedIdEnumeratorsPerSecond;
			case MethodInstanceType.BulkAssociationNavigator:
				return PCID.BulkAssociationNavigatorsPerSecond;
			case MethodInstanceType.BulkIdEnumerator:
				return PCID.BulkIdEnumeratorsPerSecond;
			}
			return null;
		}

		// Token: 0x06020339 RID: 131897 RVA: 0x00B288D4 File Offset: 0x00B26AD4
		internal static void IncrementBdcOnlineStereotypeCounterInstance(MethodInstanceType methodInstanceType, string instanceName)
		{
			if (string.IsNullOrEmpty(instanceName))
			{
				return;
			}
			PCIDBase onlinePcidFromMethodInstanceType = PerfCounterWrapper.GetOnlinePcidFromMethodInstanceType(methodInstanceType);
			if (onlinePcidFromMethodInstanceType != null)
			{
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, onlinePcidFromMethodInstanceType, instanceName, 1L);
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.TotalCallsPerSecond, instanceName, 1L);
			}
		}

		// Token: 0x0602033A RID: 131898 RVA: 0x00B28914 File Offset: 0x00B26B14
		internal static void IncrementBdcOnlineCounterInstance(BdcOnlinePerfCounter counter, string instanceName)
		{
			if (string.IsNullOrEmpty(instanceName))
			{
				return;
			}
			switch (counter)
			{
			case BdcOnlinePerfCounter.FindersPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.FindersPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.SpecificFindersPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.SpecificFindersPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.GenericInvokersPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.GenericInvokersPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.IdEnumeratorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.IdEnumeratorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.ScalarsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.ScalarsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.AccessCheckersPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.AccessCheckersPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.CreatorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.CreatorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.UpdatersPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.UpdatersPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.DeletersPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.DeletersPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.ChangedIdEnumeratorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.ChangedIdEnumeratorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.DeletedIdEnumeratorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.DeletedIdEnumeratorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.AssociationNavigatorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.AssociationNavigatorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.AssociatorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.AssociatorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.DisassociatorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.DisassociatorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.StreamAccessorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.StreamAccessorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.BinarySecurityDesciptorAcessorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.BinarySecurityDescriptorAccessorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.BulkSpecificFindersPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.BulkSpecificFindersPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.BulkAssociatedIdEnumeratorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.BulkAssociatedIdEnumeratorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.BulkAssociationNavigatorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.BulkAssociationNavigatorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.BulkIdEnumeratorsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.BulkIdEnumeratorsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.TotalCallsPerSecond:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.TotalCallsPerSecond, instanceName);
				return;
			case BdcOnlinePerfCounter.TotalFailures:
				PerfCounterWrapper.IncrementCounterInstance(POID.BdcOnline_Obj, PCID.OnlineFailures, instanceName);
				return;
			default:
				return;
			}
		}

		// Token: 0x0602033B RID: 131899 RVA: 0x00B28B00 File Offset: 0x00B26D00
		internal static void IncrementBdcMetadataCounter(BdcMetadataPerfCounter counter)
		{
			PerfCounterWrapper.IncrementBdcMetadataCounter(counter, 1L);
		}

		// Token: 0x0602033C RID: 131900 RVA: 0x00B28B0C File Offset: 0x00B26D0C
		internal static void IncrementBdcMetadataCounter(BdcMetadataPerfCounter counter, long value)
		{
			switch (counter)
			{
			case BdcMetadataPerfCounter.CacheHitsPerSecond:
				PerfCounterWrapper.IncrementCounter(PCID.CacheHitsPerSecond, value);
				return;
			case BdcMetadataPerfCounter.CacheMissesPerSecond:
				PerfCounterWrapper.IncrementCounter(PCID.CacheMissesPerSecond, value);
				return;
			default:
				return;
			}
		}

		// Token: 0x0401A506 RID: 107782
		private static object lockObject = new object();

		// Token: 0x0401A507 RID: 107783
		private static Dictionary<POIDBase, Dictionary<string, int>> instances = new Dictionary<POIDBase, Dictionary<string, int>>(5);
	}
}
