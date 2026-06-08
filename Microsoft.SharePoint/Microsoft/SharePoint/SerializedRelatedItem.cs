using System;
using System.Web.Script.Serialization;

namespace Microsoft.SharePoint
{
	// Token: 0x02001DE4 RID: 7652
	internal sealed class SerializedRelatedItem
	{
		// Token: 0x17005B36 RID: 23350
		// (get) Token: 0x06012E5C RID: 77404 RVA: 0x00745554 File Offset: 0x00743754
		// (set) Token: 0x06012E5D RID: 77405 RVA: 0x0074555C File Offset: 0x0074375C
		[ScriptIgnore]
		public string ListName
		{
			get
			{
				return this.ListId;
			}
			set
			{
				this.ListId = value;
			}
		}

		// Token: 0x17005B37 RID: 23351
		// (get) Token: 0x06012E5E RID: 77406 RVA: 0x00745565 File Offset: 0x00743765
		// (set) Token: 0x06012E5F RID: 77407 RVA: 0x0074556D File Offset: 0x0074376D
		[ScriptIgnore]
		public string WebUrl
		{
			get
			{
				return this.WebId;
			}
			set
			{
				this.WebId = value;
			}
		}

		// Token: 0x17005B38 RID: 23352
		// (get) Token: 0x06012E60 RID: 77408 RVA: 0x00745576 File Offset: 0x00743776
		// (set) Token: 0x06012E61 RID: 77409 RVA: 0x0074557E File Offset: 0x0074377E
		public int ItemId { get; set; }

		// Token: 0x17005B39 RID: 23353
		// (get) Token: 0x06012E62 RID: 77410 RVA: 0x00745587 File Offset: 0x00743787
		// (set) Token: 0x06012E63 RID: 77411 RVA: 0x0074558F File Offset: 0x0074378F
		public string WebId { get; set; }

		// Token: 0x17005B3A RID: 23354
		// (get) Token: 0x06012E64 RID: 77412 RVA: 0x00745598 File Offset: 0x00743798
		// (set) Token: 0x06012E65 RID: 77413 RVA: 0x007455A0 File Offset: 0x007437A0
		public string ListId { get; set; }
	}
}
