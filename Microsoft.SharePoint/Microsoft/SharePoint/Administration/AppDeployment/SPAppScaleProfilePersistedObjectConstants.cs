using System;

namespace Microsoft.SharePoint.Administration.AppDeployment
{
	// Token: 0x020006D3 RID: 1747
	internal static class SPAppScaleProfilePersistedObjectConstants
	{
		// Token: 0x170012D2 RID: 4818
		// (get) Token: 0x0600446D RID: 17517 RVA: 0x0021BC7B File Offset: 0x00219E7B
		public static Guid Id
		{
			get
			{
				return SPAppScaleProfilePersistedObjectConstants.scaleProfilePersistedObjectGuid;
			}
		}

		// Token: 0x170012D3 RID: 4819
		// (get) Token: 0x0600446E RID: 17518 RVA: 0x0021BC82 File Offset: 0x00219E82
		public static string Name
		{
			get
			{
				return "SPAppScaleProfile";
			}
		}

		// Token: 0x04002B72 RID: 11122
		internal const int MinRemoteWebSiteInstanceCount = 1;

		// Token: 0x04002B73 RID: 11123
		internal const int MaxRemoteWebSiteInstanceCount = 255;

		// Token: 0x04002B74 RID: 11124
		private static Guid scaleProfilePersistedObjectGuid = new Guid("F5F5E386-5D53-457E-A7E7-B579A42C7BC8");
	}
}
