using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02003023 RID: 12323
	internal abstract class WebPartDataSet
	{
		// Token: 0x17009942 RID: 39234
		// (get) Token: 0x0601DD49 RID: 122185
		public abstract int Count { get; }

		// Token: 0x17009943 RID: 39235
		// (get) Token: 0x0601DD4A RID: 122186
		// (set) Token: 0x0601DD4B RID: 122187
		public abstract int Index { get; set; }

		// Token: 0x17009944 RID: 39236
		// (get) Token: 0x0601DD4C RID: 122188
		public abstract Guid StorageKey { get; }

		// Token: 0x17009945 RID: 39237
		// (get) Token: 0x0601DD4D RID: 122189
		public abstract string ZoneId { get; }

		// Token: 0x17009946 RID: 39238
		// (get) Token: 0x0601DD4E RID: 122190
		public abstract int PartOrder { get; }

		// Token: 0x17009947 RID: 39239
		// (get) Token: 0x0601DD4F RID: 122191
		// (set) Token: 0x0601DD50 RID: 122192
		public abstract WebPartType WebPartType { get; set; }

		// Token: 0x17009948 RID: 39240
		// (get) Token: 0x0601DD51 RID: 122193
		public abstract string ID { get; }

		// Token: 0x17009949 RID: 39241
		// (get) Token: 0x0601DD52 RID: 122194
		public abstract string Source { get; }

		// Token: 0x1700994A RID: 39242
		// (get) Token: 0x0601DD53 RID: 122195
		// (set) Token: 0x0601DD54 RID: 122196
		public abstract byte[] AllUsersProperties { get; set; }

		// Token: 0x1700994B RID: 39243
		// (get) Token: 0x0601DD55 RID: 122197
		// (set) Token: 0x0601DD56 RID: 122198
		public abstract byte[] PerUserProperties { get; set; }

		// Token: 0x1700994C RID: 39244
		// (get) Token: 0x0601DD57 RID: 122199
		public abstract WebPartDataOrigin DataOrigin { get; }
	}
}
