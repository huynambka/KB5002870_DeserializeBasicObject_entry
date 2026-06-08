using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x0200300C RID: 12300
	internal interface IBinaryWebPartDatabaseSerializedData
	{
		// Token: 0x0601DC82 RID: 121986
		byte[] GetSharedData();

		// Token: 0x0601DC83 RID: 121987
		byte[] GetUserData();

		// Token: 0x0601DC84 RID: 121988
		string[] GetSharedDataLinks();
	}
}
