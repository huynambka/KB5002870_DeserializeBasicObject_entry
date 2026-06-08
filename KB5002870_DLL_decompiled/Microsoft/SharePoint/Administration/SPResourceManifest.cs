using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration;

internal class SPResourceManifest : SPBaseManifest
{
	private const string MarketQueryStringKey = "market";

	private const string ResourceManifestDebugString = "ManifestResources";

	private static readonly SPVolatileCache<string, SPResourceManifest> resourceManifestCache = new SPVolatileCache<string, SPResourceManifest>("Resource Manifest Cache");

	private Uri baseUri;

	private static Guid KILLSWITCH_ClientResources_V2 = new Guid("5F9D927A-9387-4DF3-B665-7B433B37A347");

	public ClientResources Resources { get; set; }

	public ClientResources ResourcesV2 { get; set; }

	private bool ResourcesV2Enabled
	{
		get
		{
			string text = SPContext.Current.HttpRequestContext.Request?["ManifestResources"];
			if (!SPKillSwitch.IsActivated(KILLSWITCH_ClientResources_V2, "01/24/2018", "ResourcesV2Enabeld"))
			{
				if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MinifiedAMDBundles) || (!string.IsNullOrEmpty(text) && !(text.ToLowerInvariant() != "v1")))
				{
					if (!string.IsNullOrEmpty(text))
					{
						return text.ToLowerInvariant() == "v2";
					}
					return false;
				}
				return true;
			}
			return false;
		}
	}

	public ClientResources CurrentResources
	{
		get
		{
			if (ResourcesV2Enabled && ResourcesV2 != null)
			{
				return ResourcesV2;
			}
			return Resources;
		}
	}

	public ClientResourcesVersion CurrentResourcesVersion
	{
		get
		{
			if (ResourcesV2Enabled && ResourcesV2 != null)
			{
				return ClientResourcesVersion.V2;
			}
			return ClientResourcesVersion.V1;
		}
	}

	public string[] Cdns { get; set; }

	public string Key { get; set; }

	public string BuildNumber { get; set; }

	public string ScriptPath { get; set; }

	public Uri DefaultBaseUri
	{
		get
		{
			if (baseUri == null)
			{
				if (Cdns != null)
				{
					Uri uri = new Uri(Cdns[0]);
					baseUri = new Uri(uri, Key + "/");
				}
				else if (SPBaseManifest.UsingRedirectCookie)
				{
					baseUri = SPBaseManifest.RedirectCookieUri;
				}
				if (baseUri == null)
				{
					baseUri = new Uri(string.Empty, UriKind.Relative);
				}
			}
			return baseUri;
		}
		set
		{
			baseUri = value;
		}
	}

	public static SPResourceManifest GetResourceManifest(string name, out bool isLocalManifest, bool bypassCache = false)
	{
		return (SPResourceManifest)SPBaseManifest.GetManifest<SPResourceManifest>(name, out isLocalManifest, bypassCache);
	}

	internal static SPResourceManifest DeserializeResourceManifest(string fileContents, string fileLocation)
	{
		return (SPResourceManifest)SPBaseManifest.DeserializeManifest<SPResourceManifest>(fileContents, fileLocation);
	}

	internal static SPResourceManifest LoadResourceManifestFromUri(Uri manifestUri, bool disableCertificateValidation = false)
	{
		return (SPResourceManifest)SPBaseManifest.LoadManifest<SPResourceManifest>(manifestUri, disableCertificateValidation);
	}

	internal string GetCulture(bool isLocalManifest)
	{
		return GetCulture(isLocalManifest, CultureInfo.CurrentUICulture);
	}

	internal string GetCulture(bool isLocalManifest, CultureInfo preferredCulture)
	{
		string text = null;
		string[] cultures = Resources.Cultures;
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
				flag = Resources.HasCulture(text);
				if (!flag)
				{
					cultureInfo = (isLocalManifest ? null : ((cultureInfo == cultureInfo.Parent) ? null : cultureInfo.Parent));
					if (cultureInfo == null && flag2)
					{
						ULS.SendTraceTag(18424546u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Could not find locale specific resources for locale '{0}', attempt to fall-back on en-us.", text);
						cultureInfo = new CultureInfo(1033);
						flag2 = false;
					}
				}
			}
			if (!flag)
			{
				text = cultures[0];
				ULS.SendTraceTag(18424547u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Could not find en-us resources, will fall-back on '{0}'.", text);
			}
			else
			{
				ULS.SendTraceTag(18424576u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "Found locale specific resources: '{0}'.", text);
			}
		}
		if (!string.IsNullOrEmpty(text) && isLocalManifest)
		{
			CultureInfo cultureInfo2 = new CultureInfo(text);
			return cultureInfo2.LCID.ToString(CultureInfo.InvariantCulture);
		}
		return text;
	}

	private static SPResourceManifest LoadResourceManifestFromJsonFile(string fullFilePath)
	{
		return (SPResourceManifest)SPBaseManifest.LoadManifest<SPResourceManifest>(fullFilePath);
	}
}
