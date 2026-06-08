using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BE5 RID: 3045
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class RUMUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x170026BE RID: 9918
		// (get) Token: 0x060082E1 RID: 33505 RVA: 0x003AB298 File Offset: 0x003A9498
		public override Type ParentType
		{
			get
			{
				return typeof(RUMUsageProvider);
			}
		}

		// Token: 0x170026BF RID: 9919
		// (get) Token: 0x060082E2 RID: 33506 RVA: 0x003AB2A4 File Offset: 0x003A94A4
		public override Guid CorrelationId
		{
			get
			{
				if (this.m_pcId == Guid.Empty)
				{
					return base.CorrelationId;
				}
				return this.m_pcId;
			}
		}

		// Token: 0x060082E3 RID: 33507 RVA: 0x003AB2C5 File Offset: 0x003A94C5
		public RUMUsageEntry()
		{
		}

		// Token: 0x060082E4 RID: 33508 RVA: 0x003AB2E4 File Offset: 0x003A94E4
		internal RUMUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			List<RUMColl> list = SPRUMConstants.TsNames[0U];
			for (int i = 0; i < list.Count; i++)
			{
				object obj;
				if (info.TryGetValue<object>(list[i].name, out obj))
				{
					this.m_values[list[i].name] = obj;
				}
			}
		}

		// Token: 0x060082E5 RID: 33509 RVA: 0x003AB359 File Offset: 0x003A9559
		internal RUMUsageEntry(object[] values)
			: base(values)
		{
			this.Initialize(values);
		}

		// Token: 0x060082E6 RID: 33510 RVA: 0x003AB37F File Offset: 0x003A957F
		internal RUMUsageEntry(Guid pageCorrelationId, uint teamId, Dictionary<uint, object> values)
		{
			this.Initialize(pageCorrelationId, teamId, values);
		}

		// Token: 0x060082E7 RID: 33511 RVA: 0x003AB3A8 File Offset: 0x003A95A8
		private void Initialize(object[] values)
		{
			List<RUMColl> list = SPRUMConstants.TsNames[0U];
			int num = SPUsageEntry.CommonColumnCount;
			for (int i = 0; i < list.Count; i++)
			{
				object obj = values[num];
				if (Convert.IsDBNull(obj))
				{
					obj = list[i].defaultValue;
				}
				this.m_values[list[i].name] = obj;
				num++;
			}
		}

		// Token: 0x060082E8 RID: 33512 RVA: 0x003AB410 File Offset: 0x003A9610
		private void Initialize(Guid pageCorrelationId, uint teamId, Dictionary<uint, object> values)
		{
			List<RUMColl> list = SPRUMConstants.TsNames[teamId];
			this.m_pcId = pageCorrelationId;
			uint num = 0U;
			while ((ulong)num < (ulong)((long)list.Count))
			{
				string name = list[(int)num].name;
				if (values.ContainsKey(num))
				{
					if (!this.m_values.ContainsKey(name))
					{
						this.m_values.Add(name, values[num]);
					}
					else
					{
						this.m_values[name] = values[num];
					}
				}
				else
				{
					this.m_values[name] = 0;
				}
				num += 1U;
			}
		}

		// Token: 0x060082E9 RID: 33513 RVA: 0x003AB4A4 File Offset: 0x003A96A4
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			base.GetBaseObjectData(info);
			List<RUMColl> list = SPRUMConstants.TsNames[0U];
			for (int i = 0; i < list.Count; i++)
			{
				info.AddValue(list[i].name, this.m_values[list[i].name]);
			}
		}

		// Token: 0x0400499F RID: 18847
		private Guid m_pcId = Guid.Empty;

		// Token: 0x040049A0 RID: 18848
		private Dictionary<string, object> m_values = new Dictionary<string, object>();
	}
}
