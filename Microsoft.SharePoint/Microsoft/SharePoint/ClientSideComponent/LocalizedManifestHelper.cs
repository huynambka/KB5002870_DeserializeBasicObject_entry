using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200109C RID: 4252
	internal static class LocalizedManifestHelper
	{
		// Token: 0x0600ABB1 RID: 43953 RVA: 0x004509D0 File Offset: 0x0044EBD0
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
			object obj = null;
			while (culture != null && culture.Parent != null && culture.Name != culture.Parent.Name && !localeDictionary.TryGetValue(culture.Name, out obj))
			{
				ULS.SendTraceTag(20267420U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Could not get value for current locale '{0}'. Trying parent locale.", new object[] { culture.Name }));
				culture = culture.Parent;
			}
			if (obj == null && !localeDictionary.TryGetValue("default", out obj))
			{
				ULS.SendTraceTag(20267421U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not get value for current locale or parent locale or 'default'.");
			}
			SPClientSideComponentModulePath spclientSideComponentModulePath = obj as SPClientSideComponentModulePath;
			if (useDebugScript)
			{
				if (spclientSideComponentModulePath == null)
				{
					return null;
				}
				return spclientSideComponentModulePath.Debug;
			}
			else
			{
				if (spclientSideComponentModulePath == null)
				{
					return obj as string;
				}
				return spclientSideComponentModulePath.Default;
			}
		}

		// Token: 0x0600ABB2 RID: 43954 RVA: 0x00450AAC File Offset: 0x0044ECAC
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
			string text = null;
			while (culture != null && culture.Parent != null && culture.Name != culture.Parent.Name && !manifestProperty.TryGetValue(culture.Name, out text))
			{
				ULS.SendTraceTag(20267422U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Could not get property '{0}' for current locale '{1}'. Trying parent locale.", new object[] { manifestPropertyName, culture.Name }));
				culture = culture.Parent;
			}
			if (text == null && !manifestProperty.TryGetValue("default", out text))
			{
				ULS.SendTraceTag(20267423U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Could not get property '{0}' for current locale or parent locale or 'default'.", new object[] { manifestPropertyName }));
			}
			dictionary.Add("default", text);
			return dictionary;
		}

		// Token: 0x0600ABB3 RID: 43955 RVA: 0x00450B90 File Offset: 0x0044ED90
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
				foreach (string text in manifest.LoaderConfig.ScriptResources.Keys.ToList<string>())
				{
					if (manifest.LoaderConfig.ScriptResources[text] != null && (manifest.LoaderConfig.ScriptResources[text].TypeString == "localized" || manifest.LoaderConfig.ScriptResources[text].Type == ModuleConfigType.LocalizedPath))
					{
						Dictionary<string, object> paths = manifest.LoaderConfig.ScriptResources[text].Paths;
						string localizedValue = LocalizedManifestHelper.GetLocalizedValue(culture, paths, false);
						if (localizedValue != null)
						{
							manifest.LoaderConfig.ScriptResources[text].Paths = null;
							manifest.LoaderConfig.ScriptResources[text].DefaultPath = new SPClientSideComponentModulePath
							{
								Default = localizedValue,
								Debug = (useDebugScript ? LocalizedManifestHelper.GetLocalizedValue(culture, paths, true) : null)
							};
						}
					}
				}
			}
			return manifest;
		}

		// Token: 0x0600ABB4 RID: 43956 RVA: 0x00450CEC File Offset: 0x0044EEEC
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
			manifest = LocalizedManifestHelper.GetLocalizedComponentManifest(manifest, culture, useDebugScript) as SPClientSideApplicationManifest;
			manifest.Title = LocalizedManifestHelper.GetLocalizedManifestProperty(culture, manifest.Title, "Manifest.Title");
			manifest.Description = LocalizedManifestHelper.GetLocalizedManifestProperty(culture, manifest.Description, "Manifest.Description");
			return manifest;
		}

		// Token: 0x0600ABB5 RID: 43957 RVA: 0x00450D50 File Offset: 0x0044EF50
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
			manifest = LocalizedManifestHelper.GetLocalizedComponentManifest(manifest, culture, useDebugScript) as SPClientSideWebPartManifest;
			if (manifest.PreConfiguredEntries != null)
			{
				foreach (SPClientSideWebPartManifestEntry spclientSideWebPartManifestEntry in manifest.PreConfiguredEntries)
				{
					spclientSideWebPartManifestEntry.Title = LocalizedManifestHelper.GetLocalizedManifestProperty(culture, spclientSideWebPartManifestEntry.Title, "Entry.Title");
					spclientSideWebPartManifestEntry.Description = LocalizedManifestHelper.GetLocalizedManifestProperty(culture, spclientSideWebPartManifestEntry.Description, "Entry.Description");
				}
			}
			return manifest;
		}

		// Token: 0x0600ABB6 RID: 43958 RVA: 0x00450DD4 File Offset: 0x0044EFD4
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
			manifest = LocalizedManifestHelper.GetLocalizedComponentManifest(manifest, culture, useDebugScript) as SPClientSideLibraryManifest;
			return manifest;
		}

		// Token: 0x04006270 RID: 25200
		private const string DefaultKey = "default";
	}
}
