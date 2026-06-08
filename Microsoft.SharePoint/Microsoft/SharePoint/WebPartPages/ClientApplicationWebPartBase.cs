using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D79 RID: 11641
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public abstract class ClientApplicationWebPartBase : WebPart, ITrackingPersonalizable
	{
		// Token: 0x0601C35C RID: 115548 RVA: 0x0099CC6C File Offset: 0x0099AE6C
		protected SPExternalApplicationRequestResult GetExternalApplicationRequestResult()
		{
			SPExternalApplicationRequestResult spexternalApplicationRequestResult = null;
			if (string.IsNullOrEmpty(this.SourceUrl) && string.IsNullOrEmpty(this.ApplicationXml))
			{
				throw new InvalidOperationException();
			}
			try
			{
				SPExternalApplicationRequestProperties spexternalApplicationRequestProperties = new SPExternalApplicationRequestProperties(SPContext.Current.Web, this.Url, this.ApplicationXml, (this.ExternalApplicationInfo == null) ? null : this.ExternalApplicationInfo.LoginName, (this.RequestToken == null) ? null : this.RequestToken.TokenPrefix);
				spexternalApplicationRequestResult = SPExternalApplicationProvider.Provider.OnApplicationWebPartCreateChildControls(spexternalApplicationRequestProperties);
			}
			catch (SPExternalApplicationRegistrationException)
			{
				throw;
			}
			if (spexternalApplicationRequestResult != null && this.RequestToken != null)
			{
				this.RequestToken.ClientHash = spexternalApplicationRequestResult.ClientHash;
			}
			return spexternalApplicationRequestResult;
		}

		// Token: 0x0601C35D RID: 115549 RVA: 0x0099CD24 File Offset: 0x0099AF24
		protected string GetInitParams()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("MS.SP.url");
			stringBuilder.Append("=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPContext.Current.Web.Url));
			FormDigest formDigest = FormDigest.GetCurrent(this.Page);
			if (formDigest == null)
			{
				formDigest = new FormDigest();
			}
			stringBuilder.Append(",");
			stringBuilder.Append("MS.SP.formDigest");
			stringBuilder.Append("=");
			stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(formDigest.DigestValue));
			stringBuilder.Append(",");
			stringBuilder.Append("MS.SP.formDigestTimeoutSeconds");
			stringBuilder.Append("=");
			stringBuilder.Append(((int)SPContext.Current.Site.WebApplication.FormDigestSettings.Timeout.TotalSeconds).ToString(CultureInfo.InvariantCulture));
			if (SPWebService.ContentService.ExternalApplicationSettings.Enabled && this.ExternalApplicationInfo != null)
			{
				if (this.RequestToken != null)
				{
					stringBuilder.Append(",");
					stringBuilder.Append("MS.SP.requestToken");
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(this.RequestToken.ToString()));
				}
				if (!string.IsNullOrEmpty(this.ForwardRequestHandlerUrl))
				{
					stringBuilder.Append(",");
					stringBuilder.Append("MS.SP.viaUrl");
					stringBuilder.Append("=");
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(this.ForwardRequestHandlerUrl));
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x170092CE RID: 37582
		// (get) Token: 0x0601C35E RID: 115550 RVA: 0x0099CEBC File Offset: 0x0099B0BC
		// (set) Token: 0x0601C35F RID: 115551 RVA: 0x0099CEE9 File Offset: 0x0099B0E9
		[Personalizable(PersonalizationScope.Shared)]
		[ManagedLink]
		public string Url
		{
			get
			{
				string text = this.ViewState["Url"] as string;
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Url"] = value;
			}
		}

		// Token: 0x170092CF RID: 37583
		// (get) Token: 0x0601C360 RID: 115552 RVA: 0x0099CEFC File Offset: 0x0099B0FC
		// (set) Token: 0x0601C361 RID: 115553 RVA: 0x0099CF29 File Offset: 0x0099B129
		[Personalizable(PersonalizationScope.Shared)]
		public string ApplicationXml
		{
			get
			{
				string text = this.ViewState["ApplicationXml"] as string;
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["ApplicationXml"] = value;
				this.m_appInfo = null;
			}
		}

		// Token: 0x170092D0 RID: 37584
		// (get) Token: 0x0601C362 RID: 115554 RVA: 0x0099CF44 File Offset: 0x0099B144
		protected string SourceUrl
		{
			get
			{
				string text;
				if (this.ExternalApplicationInfo != null)
				{
					text = this.ExternalApplicationInfo.Url;
				}
				else
				{
					text = this.Url;
				}
				return SPUtility.GetServerRelativeUrlFromPrefixedUrl(text);
			}
		}

		// Token: 0x170092D1 RID: 37585
		// (get) Token: 0x0601C363 RID: 115555 RVA: 0x0099CF78 File Offset: 0x0099B178
		private SPExternalApplication ExternalApplicationInfo
		{
			get
			{
				if (this.m_appInfo == null && !string.IsNullOrEmpty(this.ApplicationXml))
				{
					try
					{
						this.m_appInfo = SPExternalApplication.ParseFromXml(this.ApplicationXml, true, false);
					}
					catch (Exception)
					{
						throw new SPExternalApplicationRegistrationException(SPResource.GetString("InvalidApplicationXml", new object[0]));
					}
				}
				return this.m_appInfo;
			}
		}

		// Token: 0x170092D2 RID: 37586
		// (get) Token: 0x0601C364 RID: 115556 RVA: 0x0099CFDC File Offset: 0x0099B1DC
		private ClientExternalApplicationRequestToken RequestToken
		{
			get
			{
				if (this.m_requestToken == null && this.ExternalApplicationInfo != null && !string.IsNullOrEmpty(this.ExternalApplicationInfo.LoginName))
				{
					this.m_requestToken = SPExternalApplicationRequestToken.CreateToken(SPContext.Current.Web, this.ExternalApplicationInfo.Id, this.ExternalApplicationInfo.LoginName);
				}
				return this.m_requestToken;
			}
		}

		// Token: 0x170092D3 RID: 37587
		// (get) Token: 0x0601C365 RID: 115557 RVA: 0x0099D03C File Offset: 0x0099B23C
		private string ForwardRequestHandlerUrl
		{
			get
			{
				if (this.ExternalApplicationInfo == null || string.IsNullOrEmpty(this.ExternalApplicationInfo.ForwardUrl))
				{
					return string.Empty;
				}
				string serverRelativeUrlFromPrefixedUrl = SPUtility.GetServerRelativeUrlFromPrefixedUrl(this.ExternalApplicationInfo.Url);
				Uri uri = null;
				if (!Uri.TryCreate(serverRelativeUrlFromPrefixedUrl, UriKind.Absolute, out uri))
				{
					throw new SPException(WebPartPageResource.GetString("FluidWebPartSourceUrlMustBeAbsolute"));
				}
				Uri uri2 = null;
				if (Uri.TryCreate(uri, this.ExternalApplicationInfo.ForwardUrl, out uri2))
				{
					return uri2.ToString();
				}
				throw new SPException(WebPartPageResource.GetString("FluidWebPartForwardingUrlCouldNotBeFormed"));
			}
		}

		// Token: 0x0601C366 RID: 115558 RVA: 0x0099D0C4 File Offset: 0x0099B2C4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void BeginLoad()
		{
		}

		// Token: 0x0601C367 RID: 115559 RVA: 0x0099D0C8 File Offset: 0x0099B2C8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void BeginSave()
		{
			if (!string.IsNullOrEmpty(this.ApplicationXml))
			{
				if (!SPWebService.ContentService.ExternalApplicationSettings.Enabled)
				{
					throw new SPException(SPResource.GetString("ExternalApplicationSettingsNotEnabled", new object[0]));
				}
				if (this.ApplicationXml.Length > SPWebService.ContentService.ExternalApplicationSettings.ApplicationXMLMaximum)
				{
					throw new SPException(SPResource.GetString("ApplicationXMLTooLong", new object[0]));
				}
			}
		}

		// Token: 0x0601C368 RID: 115560 RVA: 0x0099D13B File Offset: 0x0099B33B
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void EndLoad()
		{
		}

		// Token: 0x0601C369 RID: 115561 RVA: 0x0099D13D File Offset: 0x0099B33D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void EndSave()
		{
		}

		// Token: 0x170092D4 RID: 37588
		// (get) Token: 0x0601C36A RID: 115562 RVA: 0x0099D13F File Offset: 0x0099B33F
		public bool TracksChanges
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x04017829 RID: 96297
		private SPExternalApplication m_appInfo;

		// Token: 0x0401782A RID: 96298
		private ClientExternalApplicationRequestToken m_requestToken;
	}
}
