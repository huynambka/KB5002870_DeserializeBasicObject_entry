using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000034 RID: 52
	internal class SPAppDeployment : SPSimpleUsageEvent
	{
		// Token: 0x060002B9 RID: 697 RVA: 0x000742B4 File Offset: 0x000724B4
		public SPAppDeployment(string pOperation, string pErrorMessage, string pSPAppInstanceAppTitle, string pSPAppInstanceInstallationLocaleSettings, Guid pSPAppInstanceSiteId, Guid pSPAppInstanceWebId, string pSPAppAssetId, Guid pSPAppProductId, string pSPAppSource, string pSPAppVersionString)
		{
			this.Operation = pOperation;
			this.ErrorMessage = pErrorMessage;
			this.SPAppInstanceAppTitle = pSPAppInstanceAppTitle;
			this.SPAppInstanceInstallationLocaleSettings = pSPAppInstanceInstallationLocaleSettings;
			this.SPAppInstanceSiteId = pSPAppInstanceSiteId;
			this.SPAppInstanceWebId = pSPAppInstanceWebId;
			this.SPAppAssetId = pSPAppAssetId;
			this.SPAppProductId = pSPAppProductId;
			this.SPAppSource = pSPAppSource;
			this.SPAppVersionString = pSPAppVersionString;
		}

		// Token: 0x060002BA RID: 698 RVA: 0x00074314 File Offset: 0x00072514
		internal SPAppDeployment()
		{
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0007431C File Offset: 0x0007251C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "Operation", this.Operation },
					{ "ErrorMessage", this.ErrorMessage },
					{ "SPAppInstanceAppTitle", this.SPAppInstanceAppTitle },
					{ "SPAppInstanceInstallationLocaleSettings", this.SPAppInstanceInstallationLocaleSettings },
					{ "SPAppInstanceSiteId", this.SPAppInstanceSiteId },
					{ "SPAppInstanceWebId", this.SPAppInstanceWebId },
					{ "SPAppAssetId", this.SPAppAssetId },
					{ "SPAppProductId", this.SPAppProductId },
					{ "SPAppSource", this.SPAppSource },
					{ "SPAppVersionString", this.SPAppVersionString }
				};
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000743E9 File Offset: 0x000725E9
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SPAppDeployment", this.PropertyDictionary);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x000743FC File Offset: 0x000725FC
		public static void WriteLog(string pOperation, string pErrorMessage, string pSPAppInstanceAppTitle, string pSPAppInstanceInstallationLocaleSettings, Guid pSPAppInstanceSiteId, Guid pSPAppInstanceWebId, string pSPAppAssetId, Guid pSPAppProductId, string pSPAppSource, string pSPAppVersionString)
		{
			SPSimpleUsageEventLog.WriteLog("SPAppDeployment", new Dictionary<string, object>
			{
				{ "Operation", pOperation },
				{ "ErrorMessage", pErrorMessage },
				{ "SPAppInstanceAppTitle", pSPAppInstanceAppTitle },
				{ "SPAppInstanceInstallationLocaleSettings", pSPAppInstanceInstallationLocaleSettings },
				{ "SPAppInstanceSiteId", pSPAppInstanceSiteId },
				{ "SPAppInstanceWebId", pSPAppInstanceWebId },
				{ "SPAppAssetId", pSPAppAssetId },
				{ "SPAppProductId", pSPAppProductId },
				{ "SPAppSource", pSPAppSource },
				{ "SPAppVersionString", pSPAppVersionString }
			});
		}

		// Token: 0x040000B0 RID: 176
		internal string Operation;

		// Token: 0x040000B1 RID: 177
		internal string ErrorMessage;

		// Token: 0x040000B2 RID: 178
		internal string SPAppInstanceAppTitle;

		// Token: 0x040000B3 RID: 179
		internal string SPAppInstanceInstallationLocaleSettings;

		// Token: 0x040000B4 RID: 180
		internal Guid SPAppInstanceSiteId;

		// Token: 0x040000B5 RID: 181
		internal Guid SPAppInstanceWebId;

		// Token: 0x040000B6 RID: 182
		internal string SPAppAssetId;

		// Token: 0x040000B7 RID: 183
		internal Guid SPAppProductId;

		// Token: 0x040000B8 RID: 184
		internal string SPAppSource;

		// Token: 0x040000B9 RID: 185
		internal string SPAppVersionString;
	}
}
