using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SystemSpecific;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x0200374E RID: 14158
	[Guid("728B1B20-55D4-486A-AB33-8AF2A1328ADE")]
	internal sealed class PersistedLoadControllerThrottleData : SPPersistedObject, IThrottlingRulesProvider
	{
		// Token: 0x06020C02 RID: 134146 RVA: 0x00B5B31A File Offset: 0x00B5951A
		public PersistedLoadControllerThrottleData()
		{
		}

		// Token: 0x06020C03 RID: 134147 RVA: 0x00B5B32D File Offset: 0x00B5952D
		private PersistedLoadControllerThrottleData(string name)
			: base(name, SPFarm.Local)
		{
		}

		// Token: 0x1700A6E3 RID: 42723
		// (get) Token: 0x06020C04 RID: 134148 RVA: 0x00B5B348 File Offset: 0x00B59548
		private PersistedSafetyNetStructCollection SafetNetStructCollection
		{
			get
			{
				PersistedSafetyNetStructCollection persistedSafetyNetStructCollection = this.safetyNetStructCollection;
				if (persistedSafetyNetStructCollection == null)
				{
					persistedSafetyNetStructCollection = new PersistedSafetyNetStructCollection(this);
					this.safetyNetStructCollection = persistedSafetyNetStructCollection;
				}
				return persistedSafetyNetStructCollection;
			}
		}

		// Token: 0x1700A6E4 RID: 42724
		// (get) Token: 0x06020C05 RID: 134149 RVA: 0x00B5B370 File Offset: 0x00B59570
		public static PersistedLoadControllerThrottleData Instance
		{
			get
			{
				if (SPFarm.Local == null)
				{
					throw new InvalidOperationException();
				}
				if (PersistedLoadControllerThrottleData.instance == null)
				{
					PersistedLoadControllerThrottleData.instance = SPFarm.Local.GetObject(string.Empty, SPFarm.Local.Id, typeof(PersistedLoadControllerThrottleData)) as PersistedLoadControllerThrottleData;
					if (PersistedLoadControllerThrottleData.instance == null)
					{
						PersistedLoadControllerThrottleData.instance = new PersistedLoadControllerThrottleData(string.Empty);
						PersistedLoadControllerThrottleData.instance.Update(true);
						PersistedLoadControllerThrottleData.instance.Initialize();
					}
				}
				return PersistedLoadControllerThrottleData.instance;
			}
		}

		// Token: 0x06020C06 RID: 134150 RVA: 0x00B5B400 File Offset: 0x00B59600
		SafetyNetStruct[] IThrottlingRulesProvider.GetThrottlingRules()
		{
			List<SafetyNetStruct> list = new List<SafetyNetStruct>(this.SafetNetStructCollection.Count);
			foreach (PersistedSafetyNetStruct persistedSafetyNetStruct in this.SafetNetStructCollection)
			{
				list.Add(persistedSafetyNetStruct.GetSafetyNetStruct());
			}
			return list.ToArray();
		}

		// Token: 0x06020C07 RID: 134151 RVA: 0x00B5B46C File Offset: 0x00B5966C
		void IThrottlingRulesProvider.AddThrottlingRule(SafetyNetStruct safetyNetStruct)
		{
			if (safetyNetStruct == null)
			{
				throw new ArgumentNullException("safetyNetStruct");
			}
			string text = safetyNetStruct.ThrottleScope.ToString() + "_" + safetyNetStruct.ThrottleType.ToString();
			PersistedSafetyNetStruct persistedSafetyNetStruct = null;
			lock (this.syncRoot)
			{
				foreach (PersistedSafetyNetStruct persistedSafetyNetStruct2 in this.SafetNetStructCollection)
				{
					if (persistedSafetyNetStruct2.Name == text)
					{
						persistedSafetyNetStruct = persistedSafetyNetStruct2;
						break;
					}
				}
				if (persistedSafetyNetStruct == null)
				{
					persistedSafetyNetStruct = new PersistedSafetyNetStruct(text, this, safetyNetStruct);
					this.SafetNetStructCollection.Add(persistedSafetyNetStruct);
				}
				else
				{
					persistedSafetyNetStruct.Update(safetyNetStruct);
				}
			}
			persistedSafetyNetStruct.Update();
		}

		// Token: 0x06020C08 RID: 134152 RVA: 0x00B5B560 File Offset: 0x00B59760
		void IThrottlingRulesProvider.RemoveThrottlingRule(SafetyNetStruct safetyNetStruct)
		{
			if (safetyNetStruct == null)
			{
				throw new ArgumentNullException("safetyNetStruct");
			}
			string text = safetyNetStruct.ThrottleScope.ToString() + "_" + safetyNetStruct.ThrottleType.ToString();
			PersistedSafetyNetStruct persistedSafetyNetStruct = null;
			lock (this.syncRoot)
			{
				foreach (PersistedSafetyNetStruct persistedSafetyNetStruct2 in this.SafetNetStructCollection)
				{
					if (persistedSafetyNetStruct2.Name == text)
					{
						persistedSafetyNetStruct = persistedSafetyNetStruct2;
						break;
					}
				}
				if (persistedSafetyNetStruct != null)
				{
					persistedSafetyNetStruct.Delete();
					this.SafetNetStructCollection.Remove(persistedSafetyNetStruct.Id);
				}
			}
		}

		// Token: 0x06020C09 RID: 134153 RVA: 0x00B5B644 File Offset: 0x00B59844
		internal static void EnsureDefaultThrottleData(SPFarm farm)
		{
			PersistedLoadControllerThrottleData persistedLoadControllerThrottleData = farm.GetObject(string.Empty, farm.Id, typeof(PersistedLoadControllerThrottleData)) as PersistedLoadControllerThrottleData;
			if (persistedLoadControllerThrottleData == null)
			{
				persistedLoadControllerThrottleData = new PersistedLoadControllerThrottleData(string.Empty);
				persistedLoadControllerThrottleData.Update(true);
				persistedLoadControllerThrottleData.Initialize();
			}
		}

		// Token: 0x06020C0A RID: 134154 RVA: 0x00B5B694 File Offset: 0x00B59894
		private void Initialize()
		{
			foreach (PersistedSafetyNetStruct persistedSafetyNetStruct in new PersistedSafetyNetStruct[]
			{
				new PersistedSafetyNetStruct("Global_Connections", this, new SafetyNetStruct(ThrottleScope.Global, ThrottleType.Connections, 500, 200, true, base.Id)),
				new PersistedSafetyNetStruct("Database_Items", this, new SafetyNetStruct(ThrottleScope.Database, ThrottleType.Items, 1000000, 2000, true, base.Id)),
				new PersistedSafetyNetStruct("WebService_Size", this, new SafetyNetStruct(ThrottleScope.WebService, ThrottleType.Size, 150000000, 3000000, true, base.Id)),
				new PersistedSafetyNetStruct("Wcf_Size", this, new SafetyNetStruct(ThrottleScope.Wcf, ThrottleType.Size, 150000000, 3000000, true, base.Id)),
				new PersistedSafetyNetStruct("OData_Size", this, new SafetyNetStruct(ThrottleScope.OData, ThrottleType.Size, 150000000, 3000000, true, base.Id)),
				new PersistedSafetyNetStruct("Database_Timeout", this, new SafetyNetStruct(ThrottleScope.Database, ThrottleType.Timeout, 600000, 180000, true, base.Id)),
				new PersistedSafetyNetStruct("Wcf_Timeout", this, new SafetyNetStruct(ThrottleScope.Wcf, ThrottleType.Timeout, 600000, 180000, true, base.Id)),
				new PersistedSafetyNetStruct("OData_Timeout", this, new SafetyNetStruct(ThrottleScope.OData, ThrottleType.Timeout, 600000, 180000, true, base.Id)),
				new PersistedSafetyNetStruct("OData_MetadataSize", this, new SafetyNetStruct(ThrottleScope.OData, ThrottleType.MetadataSize, 150000000, 3000000, false, base.Id)),
				new PersistedSafetyNetStruct("Wcf_MetadataSize", this, new SafetyNetStruct(ThrottleScope.Wcf, ThrottleType.MetadataSize, 150000000, 3000000, false, base.Id)),
				new PersistedSafetyNetStruct("Global_MaxModelSize", this, new SafetyNetStruct(ThrottleScope.Global, ThrottleType.ModelSize, 10000000, 5000000, false, base.Id)),
				new PersistedSafetyNetStruct("Global_MaxNumberOfModels", this, new SafetyNetStruct(ThrottleScope.Global, ThrottleType.MaxNumberOfModels, 2000, 1000, false, base.Id))
			})
			{
				persistedSafetyNetStruct.Update();
				this.SafetNetStructCollection.Add(persistedSafetyNetStruct);
			}
		}

		// Token: 0x0401AA9F RID: 109215
		private static PersistedLoadControllerThrottleData instance;

		// Token: 0x0401AAA0 RID: 109216
		private PersistedSafetyNetStructCollection safetyNetStructCollection;

		// Token: 0x0401AAA1 RID: 109217
		private object syncRoot = new object();
	}
}
