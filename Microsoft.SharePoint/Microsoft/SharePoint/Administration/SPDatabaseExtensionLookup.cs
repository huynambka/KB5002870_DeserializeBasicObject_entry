using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000897 RID: 2199
	[DataContract]
	internal class SPDatabaseExtensionLookup
	{
		// Token: 0x17001914 RID: 6420
		// (get) Token: 0x060059D8 RID: 23000 RVA: 0x002B25CA File Offset: 0x002B07CA
		// (set) Token: 0x060059D9 RID: 23001 RVA: 0x002B25D2 File Offset: 0x002B07D2
		[DataMember]
		public Dictionary<Guid, int> Data { get; set; }

		// Token: 0x060059DA RID: 23002 RVA: 0x002B25DC File Offset: 0x002B07DC
		internal bool EqualsTo(SPDatabaseExtensionLookup obj2)
		{
			if (obj2 == null)
			{
				return false;
			}
			Dictionary<Guid, int> data = this.Data;
			Dictionary<Guid, int> data2 = obj2.Data;
			if (data2 == null)
			{
				return false;
			}
			if (data.Count != data2.Count)
			{
				return false;
			}
			foreach (KeyValuePair<Guid, int> keyValuePair in data)
			{
				int num;
				if (!data.TryGetValue(keyValuePair.Key, out num))
				{
					return false;
				}
				if (num != keyValuePair.Value)
				{
					return false;
				}
			}
			return true;
		}
	}
}
