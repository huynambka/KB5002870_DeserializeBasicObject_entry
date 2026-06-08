using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020017F2 RID: 6130
	internal class SerializationInfoHelper
	{
		// Token: 0x0600FD72 RID: 64882 RVA: 0x0063C654 File Offset: 0x0063A854
		private SerializationInfoHelper()
		{
		}

		// Token: 0x0600FD73 RID: 64883 RVA: 0x0063C65C File Offset: 0x0063A85C
		public SerializationInfoHelper(SerializationInfo info)
		{
			this.m_info = info;
		}

		// Token: 0x17004DB5 RID: 19893
		// (get) Token: 0x0600FD74 RID: 64884 RVA: 0x0063C66B File Offset: 0x0063A86B
		public SerializationInfo Info
		{
			get
			{
				return this.m_info;
			}
		}

		// Token: 0x0600FD75 RID: 64885 RVA: 0x0063C673 File Offset: 0x0063A873
		public void AddValue(string entryName, object entryValue)
		{
			this.m_info.AddValue(entryName, entryValue);
		}

		// Token: 0x0600FD76 RID: 64886 RVA: 0x0063C682 File Offset: 0x0063A882
		public void AddValue(string entryName, int column, DataRow row, bool nullable)
		{
			if (!(row.ItemArray[column] is DBNull))
			{
				this.AddValue(entryName, row.ItemArray[column]);
			}
		}

		// Token: 0x0600FD77 RID: 64887 RVA: 0x0063C6A2 File Offset: 0x0063A8A2
		public void AddValue(string entryName, int column, DataRow row, int defaultValue)
		{
			if (!(row.ItemArray[column] is DBNull))
			{
				this.AddValue(entryName, row.ItemArray[column]);
				return;
			}
			this.AddValue(entryName, defaultValue);
		}

		// Token: 0x0600FD78 RID: 64888 RVA: 0x0063C6D1 File Offset: 0x0063A8D1
		public bool Contains(string entryName)
		{
			if (this.m_infoEntries == null)
			{
				this.PopulateEntriesList();
			}
			return this.m_infoEntries.BinarySearch(entryName) >= 0;
		}

		// Token: 0x0600FD79 RID: 64889 RVA: 0x0063C6F4 File Offset: 0x0063A8F4
		private void PopulateEntriesList()
		{
			this.m_infoEntries = new List<string>(this.m_info.MemberCount);
			foreach (SerializationEntry serializationEntry in this.m_info)
			{
				this.m_infoEntries.Add(serializationEntry.Name);
			}
			this.m_infoEntries.Sort();
		}

		// Token: 0x04009C45 RID: 40005
		private SerializationInfo m_info;

		// Token: 0x04009C46 RID: 40006
		private List<string> m_infoEntries;
	}
}
