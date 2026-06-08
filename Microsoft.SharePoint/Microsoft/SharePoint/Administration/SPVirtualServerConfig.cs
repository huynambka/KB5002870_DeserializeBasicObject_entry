using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A5F RID: 2655
	[Obsolete("Use SPWebApplication or SPIisSettings instead.", false)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPVirtualServerConfig
	{
		// Token: 0x06006E93 RID: 28307 RVA: 0x0033A424 File Offset: 0x00338624
		internal SPVirtualServerConfig(SPVirtualServer virtualServer)
		{
			this.m_VirtualServer = virtualServer;
		}

		// Token: 0x17001F61 RID: 8033
		// (get) Token: 0x06006E94 RID: 28308 RVA: 0x0033A433 File Offset: 0x00338633
		public SPVirtualServer VirtualServer
		{
			get
			{
				return this.m_VirtualServer;
			}
		}

		// Token: 0x17001F62 RID: 8034
		// (get) Token: 0x06006E95 RID: 28309 RVA: 0x0033A43C File Offset: 0x0033863C
		// (set) Token: 0x06006E96 RID: 28310 RVA: 0x0033A474 File Offset: 0x00338674
		public bool SelfServiceSiteCreationEnabled
		{
			get
			{
				string text = this.Properties["ssc"];
				return text != null && string.Compare(text, "yes", true, CultureInfo.InvariantCulture) == 0;
			}
			set
			{
				SPSite spsite = this.VirtualServer.Sites["/"];
				bool flag = spsite != null;
				if (value)
				{
					if (!flag)
					{
						throw new SPException(SPResource.GetString("NoRootSiteToEnableSsc", new object[0]));
					}
					spsite.ConfirmUsage(true);
				}
				else if (flag)
				{
					try
					{
						spsite.ConfirmUsage(false);
					}
					catch (Exception)
					{
					}
				}
				this.Properties["ssc"] = (value ? "yes" : "no");
			}
		}

		// Token: 0x17001F63 RID: 8035
		// (get) Token: 0x06006E97 RID: 28311 RVA: 0x0033A504 File Offset: 0x00338704
		// (set) Token: 0x06006E98 RID: 28312 RVA: 0x0033A53B File Offset: 0x0033873B
		public bool SelfServiceSiteCreationRequireContact
		{
			get
			{
				string text = this.Properties["ssc-contact"];
				return text != null && string.Compare(text, "yes", true, CultureInfo.InvariantCulture) == 0;
			}
			set
			{
				this.Properties["ssc-contact"] = (value ? "yes" : "no");
			}
		}

		// Token: 0x17001F64 RID: 8036
		// (get) Token: 0x06006E99 RID: 28313 RVA: 0x0033A55C File Offset: 0x0033875C
		// (set) Token: 0x06006E9A RID: 28314 RVA: 0x0033A55F File Offset: 0x0033875F
		[Obsolete("E-Mail Inserts have been removed from WSS V3.")]
		public bool EmailInsertsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17001F65 RID: 8037
		// (get) Token: 0x06006E9B RID: 28315 RVA: 0x0033A561 File Offset: 0x00338761
		// (set) Token: 0x06006E9C RID: 28316 RVA: 0x0033A568 File Offset: 0x00338768
		[Obsolete("E-Mail Inserts have been removed from WSS V3.")]
		public string JobEmailInserts
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x17001F66 RID: 8038
		// (get) Token: 0x06006E9D RID: 28317 RVA: 0x0033A56A File Offset: 0x0033876A
		// (set) Token: 0x06006E9E RID: 28318 RVA: 0x0033A571 File Offset: 0x00338771
		[Obsolete("The V2 E-Mail Inserts feature has been removed in V3.  This property always returns an empty string.  Setting this property has no effect.", true)]
		public string PublicFolderUrl
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x17001F67 RID: 8039
		// (get) Token: 0x06006E9F RID: 28319 RVA: 0x0033A573 File Offset: 0x00338773
		// (set) Token: 0x06006EA0 RID: 28320 RVA: 0x0033A586 File Offset: 0x00338786
		public string DefaultZoneOutgoingUrl
		{
			get
			{
				return this.AlternateUrls.GetResponseUrl(SPUrlZone.Default).IncomingUrl;
			}
			set
			{
				if (string.IsNullOrEmpty(value) || !SPAlternateUrl.IsValidUrl(new Uri(value)))
				{
					throw new ArgumentException();
				}
				this.AlternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Default));
			}
		}

		// Token: 0x17001F68 RID: 8040
		// (get) Token: 0x06006EA1 RID: 28321 RVA: 0x0033A5B5 File Offset: 0x003387B5
		// (set) Token: 0x06006EA2 RID: 28322 RVA: 0x0033A5C8 File Offset: 0x003387C8
		public string IntranetZoneOutgoingUrl
		{
			get
			{
				return this.AlternateUrls.GetResponseUrl(SPUrlZone.Intranet).IncomingUrl;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.AlternateUrls.UnsetResponseUrl(SPUrlZone.Intranet);
					return;
				}
				if (!SPAlternateUrl.IsValidUrl(new Uri(value)))
				{
					throw new ArgumentException();
				}
				this.AlternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Intranet));
			}
		}

		// Token: 0x17001F69 RID: 8041
		// (get) Token: 0x06006EA3 RID: 28323 RVA: 0x0033A604 File Offset: 0x00338804
		// (set) Token: 0x06006EA4 RID: 28324 RVA: 0x0033A617 File Offset: 0x00338817
		public string InternetZoneOutgoingUrl
		{
			get
			{
				return this.AlternateUrls.GetResponseUrl(SPUrlZone.Internet).IncomingUrl;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.AlternateUrls.UnsetResponseUrl(SPUrlZone.Internet);
					return;
				}
				if (!SPAlternateUrl.IsValidUrl(new Uri(value)))
				{
					throw new ArgumentException();
				}
				this.AlternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Internet));
			}
		}

		// Token: 0x17001F6A RID: 8042
		// (get) Token: 0x06006EA5 RID: 28325 RVA: 0x0033A653 File Offset: 0x00338853
		// (set) Token: 0x06006EA6 RID: 28326 RVA: 0x0033A666 File Offset: 0x00338866
		public string ExtranetZoneOutgoingUrl
		{
			get
			{
				return this.AlternateUrls.GetResponseUrl(SPUrlZone.Extranet).IncomingUrl;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.AlternateUrls.UnsetResponseUrl(SPUrlZone.Extranet);
					return;
				}
				if (!SPAlternateUrl.IsValidUrl(new Uri(value)))
				{
					throw new ArgumentException();
				}
				this.AlternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Extranet));
			}
		}

		// Token: 0x17001F6B RID: 8043
		// (get) Token: 0x06006EA7 RID: 28327 RVA: 0x0033A6A2 File Offset: 0x003388A2
		// (set) Token: 0x06006EA8 RID: 28328 RVA: 0x0033A6B5 File Offset: 0x003388B5
		public string CustomZoneOutgoingUrl
		{
			get
			{
				return this.AlternateUrls.GetResponseUrl(SPUrlZone.Custom).IncomingUrl;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this.AlternateUrls.UnsetResponseUrl(SPUrlZone.Custom);
					return;
				}
				if (!SPAlternateUrl.IsValidUrl(new Uri(value)))
				{
					throw new ArgumentException();
				}
				this.AlternateUrls.SetResponseUrl(new SPAlternateUrl(value, SPUrlZone.Custom));
			}
		}

		// Token: 0x17001F6C RID: 8044
		// (get) Token: 0x06006EA9 RID: 28329 RVA: 0x0033A6F4 File Offset: 0x003388F4
		// (set) Token: 0x06006EAA RID: 28330 RVA: 0x0033A72B File Offset: 0x0033892B
		[Obsolete("Use V3 style events")]
		public bool EventHandlersEnabled
		{
			get
			{
				string text = this.Properties["eventhandlersenabled"];
				return text != null && string.Compare(text, bool.TrueString, true, CultureInfo.InvariantCulture) == 0;
			}
			set
			{
				this.Properties["eventhandlersenabled"] = (value ? bool.TrueString : bool.FalseString);
			}
		}

		// Token: 0x17001F6D RID: 8045
		// (get) Token: 0x06006EAB RID: 28331 RVA: 0x0033A74C File Offset: 0x0033894C
		public SPAlternateUrlCollection AlternateUrls
		{
			get
			{
				return this.GetApplication().AlternateUrls;
			}
		}

		// Token: 0x17001F6E RID: 8046
		// (get) Token: 0x06006EAC RID: 28332 RVA: 0x0033A759 File Offset: 0x00338959
		public SPPrefixCollection Prefixes
		{
			get
			{
				return this.GetApplication().Prefixes;
			}
		}

		// Token: 0x17001F6F RID: 8047
		// (get) Token: 0x06006EAD RID: 28333 RVA: 0x0033A766 File Offset: 0x00338966
		public SPPropertyBag Properties
		{
			get
			{
				if (this.m_Properties == null)
				{
					this.m_Properties = new SPVirtualServerConfig.SPVirtualServerPropertyBagger(this).PropertyBag;
				}
				return this.m_Properties;
			}
		}

		// Token: 0x06006EAE RID: 28334 RVA: 0x0033A787 File Offset: 0x00338987
		[Obsolete("This method is obsolete.  Please use properties directly.", true)]
		public string ToXmlString()
		{
			return null;
		}

		// Token: 0x06006EAF RID: 28335 RVA: 0x0033A78A File Offset: 0x0033898A
		private SPWebApplication GetApplication()
		{
			return this.VirtualServer.WebApplication;
		}

		// Token: 0x04004097 RID: 16535
		private SPVirtualServer m_VirtualServer;

		// Token: 0x04004098 RID: 16536
		private SPPropertyBag m_Properties;

		// Token: 0x02000A60 RID: 2656
		private class SPVirtualServerPropertyBagger : SPWebApplicationPropertyBagger
		{
			// Token: 0x06006EB0 RID: 28336 RVA: 0x0033A797 File Offset: 0x00338997
			public SPVirtualServerPropertyBagger(SPVirtualServerConfig config)
				: base(config.GetApplication())
			{
			}

			// Token: 0x06006EB1 RID: 28337 RVA: 0x0033A7A5 File Offset: 0x003389A5
			protected override void UpdateProperties(StringDictionary data)
			{
				base.UpdateProperties(data);
			}
		}
	}
}
