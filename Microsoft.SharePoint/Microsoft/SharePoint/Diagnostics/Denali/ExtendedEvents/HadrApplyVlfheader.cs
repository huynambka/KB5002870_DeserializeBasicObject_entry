using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200292A RID: 10538
	internal sealed class HadrApplyVlfheader : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B68 RID: 31592
		// (get) Token: 0x060191CD RID: 102861 RVA: 0x0093121E File Offset: 0x0092F41E
		// (set) Token: 0x060191CE RID: 102862 RVA: 0x00931226 File Offset: 0x0092F426
		public ulong LogBlockId { get; set; }

		// Token: 0x17007B69 RID: 31593
		// (get) Token: 0x060191CF RID: 102863 RVA: 0x0093122F File Offset: 0x0092F42F
		// (set) Token: 0x060191D0 RID: 102864 RVA: 0x00931237 File Offset: 0x0092F437
		public ushort FileId { get; set; }

		// Token: 0x17007B6A RID: 31594
		// (get) Token: 0x060191D1 RID: 102865 RVA: 0x00931240 File Offset: 0x0092F440
		// (set) Token: 0x060191D2 RID: 102866 RVA: 0x00931248 File Offset: 0x0092F448
		public Guid HadrDatabaseId { get; set; }

		// Token: 0x17007B6B RID: 31595
		// (get) Token: 0x060191D3 RID: 102867 RVA: 0x00931251 File Offset: 0x0092F451
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_apply_vlfheader";
			}
		}

		// Token: 0x060191D4 RID: 102868 RVA: 0x00931258 File Offset: 0x0092F458
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.HadrDatabaseId = Guid.Parse(value);
				return;
			default:
				return;
			}
		}
	}
}
