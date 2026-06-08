using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001288 RID: 4744
	internal class SPDocLibTile : SPListTile
	{
		// Token: 0x0600BC22 RID: 48162 RVA: 0x004C3CE2 File Offset: 0x004C1EE2
		internal SPDocLibTile(SPList doclib, SPAppTileCollection collection)
			: base(doclib, collection)
		{
		}

		// Token: 0x17003837 RID: 14391
		// (get) Token: 0x0600BC23 RID: 48163 RVA: 0x004C3CEC File Offset: 0x004C1EEC
		internal override AppType AppType
		{
			get
			{
				return AppType.Doclib;
			}
		}
	}
}
