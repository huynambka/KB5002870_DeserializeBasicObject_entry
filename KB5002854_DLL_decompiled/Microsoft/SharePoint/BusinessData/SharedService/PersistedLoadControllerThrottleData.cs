using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.SystemSpecific;

namespace Microsoft.SharePoint.BusinessData.SharedService;

[Guid("728B1B20-55D4-486A-AB33-8AF2A1328ADE")]
internal sealed class PersistedLoadControllerThrottleData : SPPersistedObject, IThrottlingRulesProvider
{
	private static PersistedLoadControllerThrottleData instance;

	private PersistedSafetyNetStructCollection safetyNetStructCollection;

	private object syncRoot = new object();

	private PersistedSafetyNetStructCollection SafetNetStructCollection
	{
		get
		{
			PersistedSafetyNetStructCollection persistedSafetyNetStructCollection = safetyNetStructCollection;
			if (persistedSafetyNetStructCollection == null)
			{
				persistedSafetyNetStructCollection = (safetyNetStructCollection = new PersistedSafetyNetStructCollection(this));
			}
			return persistedSafetyNetStructCollection;
		}
	}

	public static PersistedLoadControllerThrottleData Instance
	{
		get
		{
			if (SPFarm.Local == null)
			{
				throw new InvalidOperationException();
			}
			if (instance == null)
			{
				instance = SPFarm.Local.GetObject(string.Empty, SPFarm.Local.Id, typeof(PersistedLoadControllerThrottleData)) as PersistedLoadControllerThrottleData;
				if (instance == null)
				{
					instance = new PersistedLoadControllerThrottleData(string.Empty);
					instance.Update(ensure: true);
					instance.Initialize();
				}
			}
			return instance;
		}
	}

	public PersistedLoadControllerThrottleData()
	{
	}

	private PersistedLoadControllerThrottleData(string name)
		: base(name, SPFarm.Local)
	{
	}

	SafetyNetStruct[] IThrottlingRulesProvider.GetThrottlingRules()
	{
		List<SafetyNetStruct> list = new List<SafetyNetStruct>(SafetNetStructCollection.Count);
		foreach (PersistedSafetyNetStruct item in SafetNetStructCollection)
		{
			list.Add(item.GetSafetyNetStruct());
		}
		return list.ToArray();
	}

	void IThrottlingRulesProvider.AddThrottlingRule(SafetyNetStruct safetyNetStruct)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (safetyNetStruct == null)
		{
			throw new ArgumentNullException("safetyNetStruct");
		}
		string text = ((object)safetyNetStruct.ThrottleScope).ToString() + "_" + ((object)safetyNetStruct.ThrottleType).ToString();
		PersistedSafetyNetStruct persistedSafetyNetStruct = null;
		lock (syncRoot)
		{
			foreach (PersistedSafetyNetStruct item in SafetNetStructCollection)
			{
				if (item.Name == text)
				{
					persistedSafetyNetStruct = item;
					break;
				}
			}
			if (persistedSafetyNetStruct == null)
			{
				persistedSafetyNetStruct = new PersistedSafetyNetStruct(text, this, safetyNetStruct);
				SafetNetStructCollection.Add(persistedSafetyNetStruct);
			}
			else
			{
				persistedSafetyNetStruct.Update(safetyNetStruct);
			}
		}
		persistedSafetyNetStruct.Update();
	}

	void IThrottlingRulesProvider.RemoveThrottlingRule(SafetyNetStruct safetyNetStruct)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (safetyNetStruct == null)
		{
			throw new ArgumentNullException("safetyNetStruct");
		}
		string text = ((object)safetyNetStruct.ThrottleScope).ToString() + "_" + ((object)safetyNetStruct.ThrottleType).ToString();
		PersistedSafetyNetStruct persistedSafetyNetStruct = null;
		lock (syncRoot)
		{
			foreach (PersistedSafetyNetStruct item in SafetNetStructCollection)
			{
				if (item.Name == text)
				{
					persistedSafetyNetStruct = item;
					break;
				}
			}
			if (persistedSafetyNetStruct != null)
			{
				persistedSafetyNetStruct.Delete();
				SafetNetStructCollection.Remove(persistedSafetyNetStruct.Id);
			}
		}
	}

	internal static void EnsureDefaultThrottleData(SPFarm farm)
	{
		PersistedLoadControllerThrottleData persistedLoadControllerThrottleData = farm.GetObject(string.Empty, farm.Id, typeof(PersistedLoadControllerThrottleData)) as PersistedLoadControllerThrottleData;
		if (persistedLoadControllerThrottleData == null)
		{
			persistedLoadControllerThrottleData = new PersistedLoadControllerThrottleData(string.Empty);
			persistedLoadControllerThrottleData.Update(ensure: true);
			persistedLoadControllerThrottleData.Initialize();
		}
	}

	private void Initialize()
	{
		PersistedSafetyNetStruct[] array = new PersistedSafetyNetStruct[12]
		{
			new PersistedSafetyNetStruct("Global_Connections", this, new SafetyNetStruct((ThrottleScope)0, (ThrottleType)3, 500, 200, enabled: true, base.Id)),
			new PersistedSafetyNetStruct("Database_Items", this, new SafetyNetStruct((ThrottleScope)1, (ThrottleType)1, 1000000, 2000, enabled: true, base.Id)),
			new PersistedSafetyNetStruct("WebService_Size", this, new SafetyNetStruct((ThrottleScope)2, (ThrottleType)2, 150000000, 3000000, enabled: true, base.Id)),
			new PersistedSafetyNetStruct("Wcf_Size", this, new SafetyNetStruct((ThrottleScope)3, (ThrottleType)2, 150000000, 3000000, enabled: true, base.Id)),
			new PersistedSafetyNetStruct("OData_Size", this, new SafetyNetStruct((ThrottleScope)5, (ThrottleType)2, 150000000, 3000000, enabled: true, base.Id)),
			new PersistedSafetyNetStruct("Database_Timeout", this, new SafetyNetStruct((ThrottleScope)1, (ThrottleType)4, 600000, 180000, enabled: true, base.Id)),
			new PersistedSafetyNetStruct("Wcf_Timeout", this, new SafetyNetStruct((ThrottleScope)3, (ThrottleType)4, 600000, 180000, enabled: true, base.Id)),
			new PersistedSafetyNetStruct("OData_Timeout", this, new SafetyNetStruct((ThrottleScope)5, (ThrottleType)4, 600000, 180000, enabled: true, base.Id)),
			new PersistedSafetyNetStruct("OData_MetadataSize", this, new SafetyNetStruct((ThrottleScope)5, (ThrottleType)5, 150000000, 3000000, enabled: false, base.Id)),
			new PersistedSafetyNetStruct("Wcf_MetadataSize", this, new SafetyNetStruct((ThrottleScope)3, (ThrottleType)5, 150000000, 3000000, enabled: false, base.Id)),
			new PersistedSafetyNetStruct("Global_MaxModelSize", this, new SafetyNetStruct((ThrottleScope)0, (ThrottleType)6, 10000000, 5000000, enabled: false, base.Id)),
			new PersistedSafetyNetStruct("Global_MaxNumberOfModels", this, new SafetyNetStruct((ThrottleScope)0, (ThrottleType)7, 2000, 1000, enabled: false, base.Id))
		};
		foreach (PersistedSafetyNetStruct persistedSafetyNetStruct in array)
		{
			persistedSafetyNetStruct.Update();
			SafetNetStructCollection.Add(persistedSafetyNetStruct);
		}
	}
}
