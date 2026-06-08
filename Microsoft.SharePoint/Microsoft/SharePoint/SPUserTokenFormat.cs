using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02002CFC RID: 11516
	internal static class SPUserTokenFormat
	{
		// Token: 0x0401751D RID: 95517
		internal const int TokenHeaderSize = 40;

		// Token: 0x0401751E RID: 95518
		internal const int FieldOffsetTokenSize = 8;

		// Token: 0x0401751F RID: 95519
		internal const int FieldOffsetMagicNumber = 12;

		// Token: 0x04017520 RID: 95520
		internal const int FieldOffsetAuthenticationMode = 16;

		// Token: 0x04017521 RID: 95521
		internal const int FieldOffsetSidSize = 20;

		// Token: 0x04017522 RID: 95522
		internal const int FieldOffsetGroupsSize = 24;

		// Token: 0x04017523 RID: 95523
		internal const int FieldOffsetAppPrincipalType = 32;

		// Token: 0x04017524 RID: 95524
		internal const int FieldOffsetAppPrincipalSize = 36;
	}
}
