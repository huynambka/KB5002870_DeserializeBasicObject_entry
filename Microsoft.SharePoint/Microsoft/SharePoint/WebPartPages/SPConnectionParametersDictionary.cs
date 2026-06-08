using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F20 RID: 12064
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPConnectionParametersDictionary : HybridDictionary
	{
		// Token: 0x0601D2C6 RID: 119494 RVA: 0x009FAC18 File Offset: 0x009F8E18
		public SPConnectionParametersDictionary(IDictionary dict)
			: base((dict != null) ? dict.Count : 0)
		{
			if (dict != null && dict.Keys != null)
			{
				foreach (object obj in dict.Keys)
				{
					base.Add(obj, dict[obj]);
				}
			}
		}

		// Token: 0x170096BD RID: 38589
		// (get) Token: 0x0601D2C7 RID: 119495 RVA: 0x009FAC9C File Offset: 0x009F8E9C
		public IDictionary ValueAttributes
		{
			get
			{
				return this.m_valueAttributes;
			}
		}

		// Token: 0x040187E4 RID: 100324
		private HybridDictionary m_valueAttributes = new HybridDictionary();
	}
}
