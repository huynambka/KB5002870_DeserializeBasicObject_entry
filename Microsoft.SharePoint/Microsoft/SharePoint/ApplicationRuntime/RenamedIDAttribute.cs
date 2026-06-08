using System;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000F98 RID: 3992
	internal class RenamedIDAttribute
	{
		// Token: 0x0600A2BD RID: 41661 RVA: 0x0041DDA8 File Offset: 0x0041BFA8
		internal RenamedIDAttribute(string originalID, string newID)
		{
			this.OriginalID = originalID;
			this.NewID = newID;
		}

		// Token: 0x04005D98 RID: 23960
		internal string OriginalID;

		// Token: 0x04005D99 RID: 23961
		internal string NewID;
	}
}
