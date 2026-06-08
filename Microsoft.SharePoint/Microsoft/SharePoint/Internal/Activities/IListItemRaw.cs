using System;

namespace Microsoft.SharePoint.Internal.Activities
{
	// Token: 0x0200024A RID: 586
	public interface IListItemRaw
	{
		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06001E8B RID: 7819
		int itemId { get; }

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06001E8C RID: 7820
		Guid uniqueId { get; }

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06001E8D RID: 7821
		Guid listId { get; }
	}
}
