using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016D4 RID: 5844
	internal class SPAppWebTokenContext : SPAppTokenContext
	{
		// Token: 0x0600EDB7 RID: 60855 RVA: 0x005D2120 File Offset: 0x005D0320
		internal SPAppWebTokenContext(HttpContext context, SPWeb web)
		{
			this.m_httpContext = context;
			this.m_web = web;
		}

		// Token: 0x0600EDB8 RID: 60856 RVA: 0x005D2138 File Offset: 0x005D0338
		internal override string GetRemoteAppUrlTokenValue()
		{
			string text = string.Empty;
			try
			{
				if (this.m_web != null && this.m_web.IsAppWeb && null != this.m_web.RemoteAppUrl)
				{
					text = this.m_web.RemoteAppUrl.ToString();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680150U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the RemoteAppUrl token.  Exception: {0}", new object[] { ex.ToString() });
			}
			return text;
		}

		// Token: 0x0600EDB9 RID: 60857 RVA: 0x005D21C4 File Offset: 0x005D03C4
		internal override string GetAppWebUrlTokenValue()
		{
			string text = string.Empty;
			try
			{
				if (this.m_web != null && this.m_web.IsAppWeb)
				{
					text = this.m_web.Url;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1716372U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the AppWebUrl token.  Exception: {0}", new object[] { ex.ToString() });
			}
			return text;
		}

		// Token: 0x0600EDBA RID: 60858 RVA: 0x005D2238 File Offset: 0x005D0438
		internal override string GetHostUrlTokenValue()
		{
			string text = string.Empty;
			try
			{
				if (this.m_web != null && this.m_web.IsAppWeb)
				{
					text = this.m_web.ParentWeb.NonHostHeaderUrl;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1716373U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Unable to get the value for the HostUrl token.  Exception: {0}", new object[] { ex.ToString() });
			}
			return text;
		}

		// Token: 0x0600EDBB RID: 60859 RVA: 0x005D22B0 File Offset: 0x005D04B0
		internal override string GetClientTagTokenValue()
		{
			short num = 0;
			try
			{
				if (this.m_web != null && this.m_web.IsAppWeb)
				{
					num = this.m_web.ParentWeb.ClientTag;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2450209U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Unable to get the value for the CTag token.  Exception: {0}", new object[] { ex.ToString() });
			}
			return num.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600EDBC RID: 60860 RVA: 0x005D2330 File Offset: 0x005D0530
		internal override string GetHostTitleTokenValue()
		{
			string text = string.Empty;
			if (this.m_web != null && this.m_web.IsAppWeb)
			{
				try
				{
					text = string.Empty;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1716374U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Unable to get the value for the HostTitle token.  Exception: {0}", new object[] { ex.ToString() });
				}
			}
			return text;
		}

		// Token: 0x0600EDBD RID: 60861 RVA: 0x005D239C File Offset: 0x005D059C
		internal override string GetHostLogoUrlTokenValue()
		{
			string text = string.Empty;
			if (this.m_web != null && this.m_web.IsAppWeb)
			{
				text = base.GetHostLogoUrlTokenValueCore(this.m_web.ParentWeb);
			}
			return text;
		}

		// Token: 0x0600EDBE RID: 60862 RVA: 0x005D23D8 File Offset: 0x005D05D8
		internal override string GetRedirectTokenValue()
		{
			string text = string.Empty;
			if (this.m_web != null && this.m_web.IsAppWeb)
			{
				text = this.m_web.OAuthAppId;
			}
			return text;
		}

		// Token: 0x0600EDBF RID: 60863 RVA: 0x005D2410 File Offset: 0x005D0610
		internal string GetAppContextTokenValue()
		{
			string empty = string.Empty;
			string redirectTokenValue = this.GetRedirectTokenValue();
			if (null == this.m_appEndpointUrl)
			{
				string remoteAppUrlTokenValue = this.GetRemoteAppUrlTokenValue();
				if (!string.IsNullOrEmpty(remoteAppUrlTokenValue))
				{
					this.m_appEndpointUrl = new Uri(remoteAppUrlTokenValue);
				}
			}
			return SPAppContextTokenValue.GetAppContextTokenValue(this.m_httpContext, redirectTokenValue, this.m_appEndpointUrl);
		}

		// Token: 0x0600EDC0 RID: 60864 RVA: 0x005D2468 File Offset: 0x005D0668
		internal string GetLayoutsTokenValue()
		{
			string text = string.Empty;
			if (this.m_web != null)
			{
				try
				{
					text = SPUtility.GetLayoutsFolder(this.m_web.Site);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1680148U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the Layouts token.  Exception: {0}", new object[] { ex.ToString() });
				}
			}
			return text;
		}

		// Token: 0x0600EDC1 RID: 60865 RVA: 0x005D24D4 File Offset: 0x005D06D4
		internal string GetControlTemplatesTokenValue()
		{
			string text = string.Empty;
			if (this.m_web != null)
			{
				try
				{
					text = SPUtility.GetControlTemplatesFolder(this.m_web.Site);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1680149U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the ControlTemplates token.  Exception: {0}", new object[] { ex.ToString() });
				}
			}
			return text;
		}

		// Token: 0x04009536 RID: 38198
		private HttpContext m_httpContext;

		// Token: 0x04009537 RID: 38199
		private SPWeb m_web;

		// Token: 0x04009538 RID: 38200
		private Uri m_appEndpointUrl;
	}
}
