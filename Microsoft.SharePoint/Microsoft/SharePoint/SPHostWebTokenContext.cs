using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020016D5 RID: 5845
	internal class SPHostWebTokenContext : SPAppTokenContext
	{
		// Token: 0x0600EDC2 RID: 60866 RVA: 0x005D2540 File Offset: 0x005D0740
		internal SPHostWebTokenContext(SPWeb hostWeb, SPAppRuntimeMetadata appRuntimeMetadata)
		{
			this.m_hostWeb = hostWeb;
			this.m_appRuntimeMetadata = appRuntimeMetadata;
		}

		// Token: 0x0600EDC3 RID: 60867 RVA: 0x005D2556 File Offset: 0x005D0756
		internal override string GetRemoteAppUrlTokenValue()
		{
			return this.LookupRuntimeMetaDataTokenValue("remoteAppUrl");
		}

		// Token: 0x0600EDC4 RID: 60868 RVA: 0x005D2563 File Offset: 0x005D0763
		internal override string GetAppWebUrlTokenValue()
		{
			return this.LookupRuntimeMetaDataTokenValue("appWebUrl");
		}

		// Token: 0x0600EDC5 RID: 60869 RVA: 0x005D2570 File Offset: 0x005D0770
		internal override string GetRedirectTokenValue()
		{
			string text = string.Empty;
			if (this.m_appRuntimeMetadata != null)
			{
				text = this.m_appRuntimeMetadata.GetOAuthAppId();
			}
			return text;
		}

		// Token: 0x0600EDC6 RID: 60870 RVA: 0x005D2598 File Offset: 0x005D0798
		internal override string GetHostUrlTokenValue()
		{
			string text = string.Empty;
			if (this.m_hostWeb != null)
			{
				text = this.m_hostWeb.Url;
			}
			return text;
		}

		// Token: 0x0600EDC7 RID: 60871 RVA: 0x005D25C0 File Offset: 0x005D07C0
		internal override string GetClientTagTokenValue()
		{
			short num = 0;
			try
			{
				if (this.m_hostWeb != null)
				{
					num = this.m_hostWeb.ClientTag;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2450210U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Unable to get the value for the CTag token.  Exception: {0}", new object[] { ex.ToString() });
			}
			return num.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600EDC8 RID: 60872 RVA: 0x005D262C File Offset: 0x005D082C
		internal override string GetHostTitleTokenValue()
		{
			string text = string.Empty;
			if (this.m_hostWeb != null)
			{
				text = this.m_hostWeb.Title;
			}
			return text;
		}

		// Token: 0x0600EDC9 RID: 60873 RVA: 0x005D2654 File Offset: 0x005D0854
		internal override string GetHostLogoUrlTokenValue()
		{
			return base.GetHostLogoUrlTokenValueCore(this.m_hostWeb);
		}

		// Token: 0x0600EDCA RID: 60874 RVA: 0x005D2662 File Offset: 0x005D0862
		internal bool GetIsUpgrading()
		{
			return this.m_appRuntimeMetadata != null && this.m_appRuntimeMetadata.GetIsUpgrading();
		}

		// Token: 0x0600EDCB RID: 60875 RVA: 0x005D2679 File Offset: 0x005D0879
		internal bool GetIsInstalled()
		{
			return this.m_appRuntimeMetadata == null || this.m_appRuntimeMetadata.GetIsInstalled();
		}

		// Token: 0x0600EDCC RID: 60876 RVA: 0x005D2690 File Offset: 0x005D0890
		internal bool GetIsKilled()
		{
			return this.m_appRuntimeMetadata != null && this.m_appRuntimeMetadata.GetIsKilled();
		}

		// Token: 0x0600EDCD RID: 60877 RVA: 0x005D26A8 File Offset: 0x005D08A8
		private string LookupRuntimeMetaDataTokenValue(string tokenKey)
		{
			string empty = string.Empty;
			if (this.m_appRuntimeMetadata != null)
			{
				Dictionary<string, string> tokens = this.m_appRuntimeMetadata.GetTokens();
				if (tokens != null)
				{
					tokens.TryGetValue(tokenKey, out empty);
				}
			}
			return empty;
		}

		// Token: 0x04009539 RID: 38201
		private SPWeb m_hostWeb;

		// Token: 0x0400953A RID: 38202
		private SPAppRuntimeMetadata m_appRuntimeMetadata;
	}
}
