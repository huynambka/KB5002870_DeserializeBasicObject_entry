using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200271C RID: 10012
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPScaleOutDatabaseInconsistency
	{
		// Token: 0x06018247 RID: 98887 RVA: 0x0091E804 File Offset: 0x0091CA04
		public SPScaleOutDatabaseInconsistency(SPScaleoutDatabaseInconsistencyType type, SPScaleoutDatabaseInconsistencyLocation inconsistencyLocationOnPrimary, SPDatabase primaryDatabase, SPScaleOutDatabaseDataRange primaryDatabaseRange, SPDatabase secondaryDatabase, SPScaleOutDatabaseDataRange secondaryDatabaseRange, byte[] rangeStart, byte[] rangeEnd)
		{
			this.InconsistencyType = type;
			this.InconsistencyLocationOnPrimary = inconsistencyLocationOnPrimary;
			this.PrimaryDatabase = primaryDatabase;
			this.PrimaryDatabaseRange = primaryDatabaseRange;
			this.SecondaryDatabase = secondaryDatabase;
			this.SecondaryDatabaseRange = secondaryDatabaseRange;
			this.RangeStart = rangeStart;
			this.RangeEnd = rangeEnd;
		}

		// Token: 0x1700745A RID: 29786
		// (get) Token: 0x06018248 RID: 98888 RVA: 0x0091E854 File Offset: 0x0091CA54
		// (set) Token: 0x06018249 RID: 98889 RVA: 0x0091E85C File Offset: 0x0091CA5C
		public SPScaleoutDatabaseInconsistencyType InconsistencyType { get; private set; }

		// Token: 0x1700745B RID: 29787
		// (get) Token: 0x0601824A RID: 98890 RVA: 0x0091E865 File Offset: 0x0091CA65
		// (set) Token: 0x0601824B RID: 98891 RVA: 0x0091E86D File Offset: 0x0091CA6D
		public SPScaleoutDatabaseInconsistencyLocation InconsistencyLocationOnPrimary { get; private set; }

		// Token: 0x1700745C RID: 29788
		// (get) Token: 0x0601824C RID: 98892 RVA: 0x0091E876 File Offset: 0x0091CA76
		// (set) Token: 0x0601824D RID: 98893 RVA: 0x0091E87E File Offset: 0x0091CA7E
		public SPDatabase PrimaryDatabase { get; private set; }

		// Token: 0x1700745D RID: 29789
		// (get) Token: 0x0601824E RID: 98894 RVA: 0x0091E887 File Offset: 0x0091CA87
		// (set) Token: 0x0601824F RID: 98895 RVA: 0x0091E88F File Offset: 0x0091CA8F
		public SPScaleOutDatabaseDataRange PrimaryDatabaseRange { get; private set; }

		// Token: 0x1700745E RID: 29790
		// (get) Token: 0x06018250 RID: 98896 RVA: 0x0091E898 File Offset: 0x0091CA98
		// (set) Token: 0x06018251 RID: 98897 RVA: 0x0091E8A0 File Offset: 0x0091CAA0
		public SPDatabase SecondaryDatabase { get; private set; }

		// Token: 0x1700745F RID: 29791
		// (get) Token: 0x06018252 RID: 98898 RVA: 0x0091E8A9 File Offset: 0x0091CAA9
		// (set) Token: 0x06018253 RID: 98899 RVA: 0x0091E8B1 File Offset: 0x0091CAB1
		public SPScaleOutDatabaseDataRange SecondaryDatabaseRange { get; private set; }

		// Token: 0x17007460 RID: 29792
		// (get) Token: 0x06018254 RID: 98900 RVA: 0x0091E8BA File Offset: 0x0091CABA
		// (set) Token: 0x06018255 RID: 98901 RVA: 0x0091E8C2 File Offset: 0x0091CAC2
		public byte[] RangeStart { get; private set; }

		// Token: 0x17007461 RID: 29793
		// (get) Token: 0x06018256 RID: 98902 RVA: 0x0091E8CB File Offset: 0x0091CACB
		// (set) Token: 0x06018257 RID: 98903 RVA: 0x0091E8D3 File Offset: 0x0091CAD3
		public byte[] RangeEnd { get; private set; }
	}
}
