using System;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009A6 RID: 2470
	internal class SPResourceManifest : SPBaseManifest
	{
		// Token: 0x17001CE7 RID: 7399
		// (get) Token: 0x060065FB RID: 26107 RVA: 0x00302CA0 File Offset: 0x00300EA0
		// (set) Token: 0x060065FC RID: 26108 RVA: 0x00302CA8 File Offset: 0x00300EA8
		public ClientResources Resources { get; set; }

		// Token: 0x17001CE8 RID: 7400
		// (get) Token: 0x060065FD RID: 26109 RVA: 0x00302CB1 File Offset: 0x00300EB1
		// (set) Token: 0x060065FE RID: 26110 RVA: 0x00302CB9 File Offset: 0x00300EB9
		public ClientResources ResourcesV2 { get; set; }

		// Token: 0x17001CE9 RID: 7401
		// (get) Token: 0x060065FF RID: 26111 RVA: 0x00302CC4 File Offset: 0x00300EC4
		private bool ResourcesV2Enabled
		{
			get
			{
				HttpRequest request = SPContext.Current.HttpRequestContext.Request;
				string text = ((request == null) ? null : request["ManifestResources"]);
				return !SPKillSwitch.IsActivated(SPResourceManifest.KILLSWITCH_ClientResources_V2, "01/24/2018", "ResourcesV2Enabeld") && ((VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MinifiedAMDBundles) && (string.IsNullOrEmpty(text) || text.ToLowerInvariant() != "v1")) || (!string.IsNullOrEmpty(text) && text.ToLowerInvariant() == "v2"));
			}
		}

		// Token: 0x17001CEA RID: 7402
		// (get) Token: 0x06006600 RID: 26112 RVA: 0x00302D52 File Offset: 0x00300F52
		public ClientResources CurrentResources
		{
			get
			{
				if (this.ResourcesV2Enabled && this.ResourcesV2 != null)
				{
					return this.ResourcesV2;
				}
				return this.Resources;
			}
		}

		// Token: 0x17001CEB RID: 7403
		// (get) Token: 0x06006601 RID: 26113 RVA: 0x00302D71 File Offset: 0x00300F71
		public ClientResourcesVersion CurrentResourcesVersion
		{
			get
			{
				if (this.ResourcesV2Enabled && this.ResourcesV2 != null)
				{
					return ClientResourcesVersion.V2;
				}
				return ClientResourcesVersion.V1;
			}
		}

		// Token: 0x17001CEC RID: 7404
		// (get) Token: 0x06006602 RID: 26114 RVA: 0x00302D86 File Offset: 0x00300F86
		// (set) Token: 0x06006603 RID: 26115 RVA: 0x00302D8E File Offset: 0x00300F8E
		public string[] Cdns { get; set; }

		// Token: 0x17001CED RID: 7405
		// (get) Token: 0x06006604 RID: 26116 RVA: 0x00302D97 File Offset: 0x00300F97
		// (set) Token: 0x06006605 RID: 26117 RVA: 0x00302D9F File Offset: 0x00300F9F
		public string Key { get; set; }

		// Token: 0x17001CEE RID: 7406
		// (get) Token: 0x06006606 RID: 26118 RVA: 0x00302DA8 File Offset: 0x00300FA8
		// (set) Token: 0x06006607 RID: 26119 RVA: 0x00302DB0 File Offset: 0x00300FB0
		public string BuildNumber { get; set; }

		// Token: 0x17001CEF RID: 7407
		// (get) Token: 0x06006608 RID: 26120 RVA: 0x00302DB9 File Offset: 0x00300FB9
		// (set) Token: 0x06006609 RID: 26121 RVA: 0x00302DC1 File Offset: 0x00300FC1
		public string ScriptPath { get; set; }

		// Token: 0x17001CF0 RID: 7408
		// (get) Token: 0x0600660A RID: 26122 RVA: 0x00302DCC File Offset: 0x00300FCC
		// (set) Token: 0x0600660B RID: 26123 RVA: 0x00302E52 File Offset: 0x00301052
		public Uri DefaultBaseUri
		{
			get
			{
				if (this.baseUri == null)
				{
					if (this.Cdns != null)
					{
						Uri uri = new Uri(this.Cdns[0]);
						this.baseUri = new Uri(uri, this.Key + "/");
					}
					else if (SPBaseManifest.UsingRedirectCookie)
					{
						this.baseUri = SPBaseManifest.RedirectCookieUri;
					}
					if (this.baseUri == null)
					{
						this.baseUri = new Uri(string.Empty, UriKind.Relative);
					}
				}
				return this.baseUri;
			}
			set
			{
				this.baseUri = value;
			}
		}

		// Token: 0x0600660C RID: 26124 RVA: 0x00302E5B File Offset: 0x0030105B
		public static SPResourceManifest GetResourceManifest(string name, out bool isLocalManifest, bool bypassCache = false)
		{
			return (SPResourceManifest)SPBaseManifest.GetManifest<SPResourceManifest>(name, out isLocalManifest, bypassCache);
		}

		// Token: 0x0600660D RID: 26125 RVA: 0x00302E6A File Offset: 0x0030106A
		internal static SPResourceManifest DeserializeResourceManifest(string fileContents, string fileLocation)
		{
			return (SPResourceManifest)SPBaseManifest.DeserializeManifest<SPResourceManifest>(fileContents, fileLocation);
		}

		// Token: 0x0600660E RID: 26126 RVA: 0x00302E78 File Offset: 0x00301078
		internal static SPResourceManifest LoadResourceManifestFromUri(Uri manifestUri, bool disableCertificateValidation = false)
		{
			return (SPResourceManifest)SPBaseManifest.LoadManifest<SPResourceManifest>(manifestUri, disableCertificateValidation);
		}

		// Token: 0x0600660F RID: 26127 RVA: 0x00302E86 File Offset: 0x00301086
		internal string GetCulture(bool isLocalManifest)
		{
			return this.GetCulture(isLocalManifest, CultureInfo.CurrentUICulture);
		}

		// Token: 0x06006610 RID: 26128 RVA: 0x00302E94 File Offset: 0x00301094
		internal string GetCulture(bool isLocalManifest, CultureInfo preferredCulture)
		{
			string text = null;
			string[] cultures = this.Resources.Cultures;
			if (cultures != null && cultures.Length > 0)
			{
				if (SPContext.Current != null && (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DebugOnlyCookieRedirect2)))
				{
					string value = SPRequestParameterUtility.GetValue<string>(SPContext.Current.HttpRequestContext.Request, "market");
					if (!string.IsNullOrEmpty(value))
					{
						preferredCulture = new CultureInfo(value);
					}
				}
				CultureInfo cultureInfo = preferredCulture;
				bool flag = false;
				bool flag2 = cultureInfo.LCID != 1033;
				while (!flag && cultureInfo != null)
				{
					text = cultureInfo.Name.ToLowerInvariant();
					flag = this.Resources.HasCulture(text);
					if (!flag)
					{
						if (isLocalManifest)
						{
							cultureInfo = null;
						}
						else if (cultureInfo != cultureInfo.Parent)
						{
							cultureInfo = cultureInfo.Parent;
						}
						else
						{
							cultureInfo = null;
						}
						if (cultureInfo == null && flag2)
						{
							ULS.SendTraceTag(18424546U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Could not find locale specific resources for locale '{0}', attempt to fall-back on en-us.", new object[] { text });
							cultureInfo = new CultureInfo(1033);
							flag2 = false;
						}
					}
				}
				if (!flag)
				{
					text = cultures[0];
					ULS.SendTraceTag(18424547U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Could not find en-us resources, will fall-back on '{0}'.", new object[] { text });
				}
				else
				{
					ULS.SendTraceTag(18424576U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Found locale specific resources: '{0}'.", new object[] { text });
				}
			}
			if (!string.IsNullOrEmpty(text) && isLocalManifest)
			{
				CultureInfo cultureInfo2 = new CultureInfo(text);
				return cultureInfo2.LCID.ToString(CultureInfo.InvariantCulture);
			}
			return text;
		}

		// Token: 0x06006611 RID: 26129 RVA: 0x00303022 File Offset: 0x00301222
		private static SPResourceManifest LoadResourceManifestFromJsonFile(string fullFilePath)
		{
			return (SPResourceManifest)SPBaseManifest.LoadManifest<SPResourceManifest>(fullFilePath);
		}

		// Token: 0x04003CDF RID: 15583
		private const string MarketQueryStringKey = "market";

		// Token: 0x04003CE0 RID: 15584
		private const string ResourceManifestDebugString = "ManifestResources";

		// Token: 0x04003CE1 RID: 15585
		private static readonly SPVolatileCache<string, SPResourceManifest> resourceManifestCache = new SPVolatileCache<string, SPResourceManifest>("Resource Manifest Cache");

		// Token: 0x04003CE2 RID: 15586
		private Uri baseUri;

		// Token: 0x04003CE3 RID: 15587
		private static Guid KILLSWITCH_ClientResources_V2 = new Guid("5F9D927A-9387-4DF3-B665-7B433B37A347");
	}
}
