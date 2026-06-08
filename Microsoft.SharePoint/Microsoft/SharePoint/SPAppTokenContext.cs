using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020016D3 RID: 5843
	internal abstract class SPAppTokenContext
	{
		// Token: 0x0600EDA8 RID: 60840
		internal abstract string GetRemoteAppUrlTokenValue();

		// Token: 0x0600EDA9 RID: 60841
		internal abstract string GetAppWebUrlTokenValue();

		// Token: 0x0600EDAA RID: 60842
		internal abstract string GetHostUrlTokenValue();

		// Token: 0x0600EDAB RID: 60843
		internal abstract string GetHostTitleTokenValue();

		// Token: 0x0600EDAC RID: 60844
		internal abstract string GetHostLogoUrlTokenValue();

		// Token: 0x0600EDAD RID: 60845
		internal abstract string GetClientTagTokenValue();

		// Token: 0x0600EDAE RID: 60846 RVA: 0x005D1DD8 File Offset: 0x005CFFD8
		internal string GetProductNumberTokenValue()
		{
			return SPVersion.FullBuildVersion.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600EDAF RID: 60847
		internal abstract string GetRedirectTokenValue();

		// Token: 0x0600EDB0 RID: 60848 RVA: 0x005D1DEC File Offset: 0x005CFFEC
		internal string GetSiteTokenValue()
		{
			string text = string.Empty;
			try
			{
				text = SPUtility.GetServerRelativeUrlFromPrefixedUrl("~site/");
				if (!string.IsNullOrEmpty(text) && '/' == text[text.Length - 1])
				{
					text = text.Substring(0, text.Length - 1);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680145U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the Site token.  Exception: {0}", new object[] { ex.ToString() });
			}
			return text;
		}

		// Token: 0x0600EDB1 RID: 60849 RVA: 0x005D1E74 File Offset: 0x005D0074
		internal string GetSiteCollectionTokenValue()
		{
			string text = string.Empty;
			try
			{
				text = SPUtility.GetServerRelativeUrlFromPrefixedUrl("~siteCollection/");
				if (!string.IsNullOrEmpty(text) && '/' == text[text.Length - 1])
				{
					text = text.Substring(0, text.Length - 1);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680146U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the SiteCollection token.  Exception: {0}", new object[] { ex.ToString() });
			}
			return text;
		}

		// Token: 0x0600EDB2 RID: 60850 RVA: 0x005D1EFC File Offset: 0x005D00FC
		internal string GetLanguageTokenValue()
		{
			string text = string.Empty;
			try
			{
				text = SPTenantAppUtils.GetLanguageTokenValue();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680147U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the Language token.  Exception: {0}", new object[] { ex.ToString() });
			}
			return text;
		}

		// Token: 0x0600EDB3 RID: 60851 RVA: 0x005D1F54 File Offset: 0x005D0154
		internal string GetStandardTokensTokenValue()
		{
			string text = string.Empty;
			try
			{
				StringBuilder stringBuilder = new StringBuilder(200);
				this.AppendQueryParam(stringBuilder, "SPHostUrl", this.GetHostUrlTokenValue());
				this.AppendQueryParam(stringBuilder, "SPHostTitle", this.GetHostTitleTokenValue());
				this.AppendQueryParam(stringBuilder, "SPAppWebUrl", this.GetAppWebUrlTokenValue());
				this.AppendQueryParam(stringBuilder, "SPLanguage", this.GetLanguageTokenValue());
				this.AppendQueryParam(stringBuilder, "SPClientTag", this.GetClientTagTokenValue());
				this.AppendQueryParam(stringBuilder, "SPProductNumber", this.GetProductNumberTokenValue());
				text = stringBuilder.ToString();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1845446U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Unable to get the value for the StandardTokens token.  Exception: {0}", new object[] { ex.ToString() });
			}
			return text;
		}

		// Token: 0x0600EDB4 RID: 60852 RVA: 0x005D2024 File Offset: 0x005D0224
		private void AppendQueryParam(StringBuilder builder, string paramName, string paramValue)
		{
			if (builder.Length > 0)
			{
				builder.Append("&");
			}
			builder.Append(paramName);
			builder.Append("=");
			if (!string.IsNullOrEmpty(paramValue))
			{
				builder.Append(SPHttpUtility.UrlKeyValueEncode(paramValue));
			}
		}

		// Token: 0x0600EDB5 RID: 60853 RVA: 0x005D2064 File Offset: 0x005D0264
		protected string GetHostLogoUrlTokenValueCore(SPWeb hostWeb)
		{
			string text = string.Empty;
			if (hostWeb != null)
			{
				try
				{
					if (string.IsNullOrEmpty(hostWeb.SiteLogoUrl))
					{
						StringBuilder stringBuilder = new StringBuilder(200);
						stringBuilder.Append(SPUtility.GetNonAppDomainWebLayoutsFolder(hostWeb));
						stringBuilder.Append("images/");
						stringBuilder.Append("siteicon.png");
						text = stringBuilder.ToString();
					}
					else
					{
						Uri fullUrlFromUrl = hostWeb.GetFullUrlFromUrl(hostWeb.SiteLogoUrl);
						text = fullUrlFromUrl.ToString();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1716375U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Unable to get the value for the HostLogoUrl token.  Exception: {0}", new object[] { ex.ToString() });
				}
			}
			return text;
		}
	}
}
