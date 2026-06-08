using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F64 RID: 8036
	[Serializable]
	internal sealed class WebPartData
	{
		// Token: 0x0400CFD6 RID: 53206
		internal Guid StorageKey;

		// Token: 0x0400CFD7 RID: 53207
		internal string ZoneId;

		// Token: 0x0400CFD8 RID: 53208
		internal int ZoneIndex;

		// Token: 0x0400CFD9 RID: 53209
		internal bool IsClosed;

		// Token: 0x0400CFDA RID: 53210
		internal bool IsPageStatic;

		// Token: 0x0400CFDB RID: 53211
		internal byte ChromeState;

		// Token: 0x0400CFDC RID: 53212
		internal string AssemblyFullName;

		// Token: 0x0400CFDD RID: 53213
		internal string TypeFullName;

		// Token: 0x0400CFDE RID: 53214
		internal byte[] AllUsersProperties;

		// Token: 0x0400CFDF RID: 53215
		internal byte[] PerUserProperties;

		// Token: 0x0400CFE0 RID: 53216
		internal string[][] UnverifiedProperties;

		// Token: 0x0400CFE1 RID: 53217
		internal string WebPartIdProperty;

		// Token: 0x0400CFE2 RID: 53218
		internal byte WebPartType;

		// Token: 0x0400CFE3 RID: 53219
		internal string NamingContainerID;

		// Token: 0x0400CFE4 RID: 53220
		internal string NamingContainerUniqueID;

		// Token: 0x0400CFE5 RID: 53221
		internal bool EnablePagePropertiesForWebPart;
	}
}
