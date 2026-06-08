using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x0200150D RID: 5389
	internal class SPListItemEntityLookupPropertyInfo
	{
		// Token: 0x170043BD RID: 17341
		// (get) Token: 0x0600DBC3 RID: 56259 RVA: 0x005679AD File Offset: 0x00565BAD
		// (set) Token: 0x0600DBC4 RID: 56260 RVA: 0x005679B5 File Offset: 0x00565BB5
		public string FieldName { get; set; }

		// Token: 0x170043BE RID: 17342
		// (get) Token: 0x0600DBC5 RID: 56261 RVA: 0x005679BE File Offset: 0x00565BBE
		// (set) Token: 0x0600DBC6 RID: 56262 RVA: 0x005679C6 File Offset: 0x00565BC6
		public string TargetListItemEntityTypeFullName { get; set; }

		// Token: 0x170043BF RID: 17343
		// (get) Token: 0x0600DBC7 RID: 56263 RVA: 0x005679CF File Offset: 0x00565BCF
		// (set) Token: 0x0600DBC8 RID: 56264 RVA: 0x005679D7 File Offset: 0x00565BD7
		public string TargetListItemEntitySetFullName { get; set; }

		// Token: 0x170043C0 RID: 17344
		// (get) Token: 0x0600DBC9 RID: 56265 RVA: 0x005679E0 File Offset: 0x00565BE0
		public List<SPListItemEntityScalarPropertyInfo> TargetItemPropInfos
		{
			get
			{
				return this.m_targetItemPropInfos;
			}
		}

		// Token: 0x04008AC2 RID: 35522
		private List<SPListItemEntityScalarPropertyInfo> m_targetItemPropInfos = new List<SPListItemEntityScalarPropertyInfo>();
	}
}
