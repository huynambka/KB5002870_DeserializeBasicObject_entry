using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001287 RID: 4743
	internal class SPListTile : SPCommonListTile
	{
		// Token: 0x0600BC20 RID: 48160 RVA: 0x004C3CD5 File Offset: 0x004C1ED5
		internal SPListTile(SPList list, SPAppTileCollection collection)
			: base(list, collection)
		{
		}

		// Token: 0x17003836 RID: 14390
		// (get) Token: 0x0600BC21 RID: 48161 RVA: 0x004C3CDF File Offset: 0x004C1EDF
		internal override AppType AppType
		{
			get
			{
				return AppType.List;
			}
		}
	}
}
