using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ClientSideComponent;

internal static class LocalizedManifestHelper
{
	private const string DefaultKey = "default";

	private static string GetLocalizedValue(CultureInfo culture, Dictionary<string, object> localeDictionary, bool useDebugScript)
	{
		if (localeDictionary == null)
		{
			return null;
		}
		if (culture == null)
		{
			culture = CultureInfo.CurrentUICulture;
		}
		object value = null;
		while (culture != null && culture.Parent != null && culture.Name != culture.Parent.Name && !localeDictionary.TryGetValue(culture.Name, out value))
		{
			ULS.SendTraceTag(20267420u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Could not get value for current locale '{0}'. Trying parent locale.", new object[1] { culture.Name }));
			culture = culture.Parent;
		}
		if (value == null && !localeDictionary.TryGetValue("default", out value))
		{
			ULS.SendTraceTag(20267421u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not get value for current locale or parent locale or 'default'.");
		}
		SPClientSideComponentModulePath sPClientSideComponentModulePath = value as SPClientSideComponentModulePath;
		if (useDebugScript)
		{
			return sPClientSideComponentModulePath?.Debug;
		}
		if (sPClientSideComponentModulePath == null)
		{
			return value as string;
		}
		return sPClientSideComponentModulePath.Default;
	}

	private static Dictionary<string, string> GetLocalizedManifestProperty(CultureInfo culture, Dictionary<string, string> manifestProperty, string manifestPropertyName)
	{
		if (manifestProperty == null)
		{
			return null;
		}
		if (culture == null)
		{
			culture = CultureInfo.CurrentUICulture;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string value = null;
		while (culture != null && culture.Parent != null && culture.Name != culture.Parent.Name && !manifestProperty.TryGetValue(culture.Name, out value))
		{
			ULS.SendTraceTag(20267422u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Could not get property '{0}' for current locale '{1}'. Trying parent locale.", new object[2] { manifestPropertyName, culture.Name }));
			culture = culture.Parent;
		}
		if (value == null && !manifestProperty.TryGetValue("default", out value))
		{
			ULS.SendTraceTag(20267423u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Could not get property '{0}' for current locale or parent locale or 'default'.", new object[1] { manifestPropertyName }));
		}
		dictionary.Add("default", value);
		return dictionary;
	}

	internal static SPClientSideComponentManifest GetLocalizedComponentManifest(SPClientSideComponentManifest manifest, CultureInfo culture, bool useDebugScript = false)
	{
		if (manifest == null)
		{
			throw new ArgumentNullException("manifest");
		}
		if (culture == null)
		{
			culture = CultureInfo.CurrentUICulture;
		}
		if (manifest.LoaderConfig != null && manifest.LoaderConfig.ScriptResources != null)
		{
			foreach (string item in manifest.LoaderConfig.ScriptResources.Keys.ToList())
			{
				if (manifest.LoaderConfig.ScriptResources[item] != null && (manifest.LoaderConfig.ScriptResources[item].TypeString == "localized" || manifest.LoaderConfig.ScriptResources[item].Type == ModuleConfigType.LocalizedPath))
				{
					Dictionary<string, object> paths = manifest.LoaderConfig.ScriptResources[item].Paths;
					string localizedValue = GetLocalizedValue(culture, paths, useDebugScript: false);
					if (localizedValue != null)
					{
						manifest.LoaderConfig.ScriptResources[item].Paths = null;
						manifest.LoaderConfig.ScriptResources[item].DefaultPath = new SPClientSideComponentModulePath
						{
							Default = localizedValue,
							Debug = (useDebugScript ? GetLocalizedValue(culture, paths, useDebugScript: true) : null)
						};
					}
				}
			}
		}
		return manifest;
	}

	public static SPClientSideApplicationManifest GetLocalizedApplicationManifest(SPClientSideApplicationManifest manifest, CultureInfo culture, bool useDebugScript)
	{
		if (manifest == null)
		{
			throw new ArgumentNullException("manifest");
		}
		if (culture == null)
		{
			culture = CultureInfo.CurrentUICulture;
		}
		manifest = GetLocalizedComponentManifest(manifest, culture, useDebugScript) as SPClientSideApplicationManifest;
		manifest.Title = GetLocalizedManifestProperty(culture, manifest.Title, "Manifest.Title");
		manifest.Description = GetLocalizedManifestProperty(culture, manifest.Description, "Manifest.Description");
		return manifest;
	}

	internal static SPClientSideWebPartManifest GetLocalizedWebPartManifest(SPClientSideWebPartManifest manifest, CultureInfo culture, bool useDebugScript)
	{
		if (manifest == null)
		{
			throw new ArgumentNullException("manifest");
		}
		if (culture == null)
		{
			culture = CultureInfo.CurrentUICulture;
		}
		manifest = GetLocalizedComponentManifest(manifest, culture, useDebugScript) as SPClientSideWebPartManifest;
		if (manifest.PreConfiguredEntries != null)
		{
			SPClientSideWebPartManifestEntry[] preConfiguredEntries = manifest.PreConfiguredEntries;
			foreach (SPClientSideWebPartManifestEntry sPClientSideWebPartManifestEntry in preConfiguredEntries)
			{
				sPClientSideWebPartManifestEntry.Title = GetLocalizedManifestProperty(culture, sPClientSideWebPartManifestEntry.Title, "Entry.Title");
				sPClientSideWebPartManifestEntry.Description = GetLocalizedManifestProperty(culture, sPClientSideWebPartManifestEntry.Description, "Entry.Description");
			}
		}
		return manifest;
	}

	internal static SPClientSideLibraryManifest GetLocalizedLibraryManifest(SPClientSideLibraryManifest manifest, CultureInfo culture, bool useDebugScript)
	{
		if (manifest == null)
		{
			throw new ArgumentNullException("manifest");
		}
		if (culture == null)
		{
			culture = CultureInfo.CurrentUICulture;
		}
		manifest = GetLocalizedComponentManifest(manifest, culture, useDebugScript) as SPClientSideLibraryManifest;
		return manifest;
	}
}
