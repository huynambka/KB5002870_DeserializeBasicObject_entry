using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200109F RID: 4255
	public class SPClientSideAssemblyUrlGenerator : IClientSideAssemblyUrlGenerator
	{
		// Token: 0x0600ABBC RID: 43964 RVA: 0x00450E74 File Offset: 0x0044F074
		public SPClientSideAssemblyUrlGenerator()
		{
			this.manifestReader = new SPClientSideComponentManifestReader();
			this.devCookie = new SPClientSideDevCookie();
		}

		// Token: 0x0600ABBD RID: 43965 RVA: 0x00450E92 File Offset: 0x0044F092
		public SPClientSideAssemblyUrlGenerator(IClientSideComponentManifestReader manifestReader, IClientSideDevCookie devCookie)
		{
			this.manifestReader = manifestReader;
			this.devCookie = devCookie;
		}

		// Token: 0x0600ABBE RID: 43966 RVA: 0x00450EA8 File Offset: 0x0044F0A8
		public string GetAssemblyUrl(SPClientSideApplicationManifest appManifest, CultureInfo culture, bool useDebugScript)
		{
			Guid guid = this.ChooseAssemblyForApplication(appManifest, useDebugScript);
			SPClientSideLibraryManifest assemblyManifest = this.GetAssemblyManifest(guid, culture, useDebugScript);
			return SPClientSideAssemblyUrlGenerator.BuildAssemblyUrl(assemblyManifest, useDebugScript);
		}

		// Token: 0x0600ABBF RID: 43967 RVA: 0x00450ED0 File Offset: 0x0044F0D0
		private Guid ChooseAssemblyForApplication(SPClientSideApplicationManifest appManifest, bool useDebugScript)
		{
			if (useDebugScript)
			{
				ULS.SendTraceTag(25216653U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyUrl] Debug flag enabled. Using minimal assembly.", new object[0]));
				return SPWellKnownComponentIds.SPLoaderAssemblyComponentId;
			}
			if (appManifest == null || string.IsNullOrEmpty(appManifest.Id))
			{
				ULS.SendTraceTag(25216654U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyUrl] No application requested. Returning default assembly.", new object[0]));
				return SPWellKnownComponentIds.DefaultAssemblyComponentId;
			}
			if (appManifest.AssemblyId != Guid.Empty)
			{
				return appManifest.AssemblyId;
			}
			return SPWellKnownComponentIds.DefaultAssemblyComponentId;
		}

		// Token: 0x0600ABC0 RID: 43968 RVA: 0x00450F68 File Offset: 0x0044F168
		private SPClientSideLibraryManifest GetAssemblyManifest(Guid assemblyId, CultureInfo culture, bool useDebugScript)
		{
			SPClientSideComponentQueryResult clientSideComponentQueryResult = this.manifestReader.GetClientSideComponentQueryResult(assemblyId, this.devCookie);
			if (clientSideComponentQueryResult == null || clientSideComponentQueryResult.ManifestObject == null || clientSideComponentQueryResult.Status != SPClientSideQueryStatus.Success)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyManifest] Invalid assembly id '{0}'.", new object[] { assemblyId }));
			}
			SPClientSideLibraryManifest localizedLibraryManifest = LocalizedManifestHelper.GetLocalizedLibraryManifest(clientSideComponentQueryResult.ManifestObject as SPClientSideLibraryManifest, culture, useDebugScript);
			if (localizedLibraryManifest == null || localizedLibraryManifest.LoaderConfig == null || localizedLibraryManifest.LoaderConfig.EntryModuleId == null || localizedLibraryManifest.LoaderConfig.ScriptResources[localizedLibraryManifest.LoaderConfig.EntryModuleId] == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyManifest] Invalid assembly manifest with id '{0}'.", new object[] { assemblyId }));
			}
			return localizedLibraryManifest;
		}

		// Token: 0x0600ABC1 RID: 43969 RVA: 0x00451030 File Offset: 0x0044F230
		private static string BuildAssemblyUrl(SPClientSideLibraryManifest assemblyManifest, bool useDebugScript)
		{
			return SPUrlUtility.CombineUrl(assemblyManifest.LoaderConfig.InternalModuleBaseUrls[0], SPClientSideAssemblyUrlGenerator.GetPathFromLoaderConfig(assemblyManifest.LoaderConfig.ScriptResources[assemblyManifest.LoaderConfig.EntryModuleId], useDebugScript));
		}

		// Token: 0x0600ABC2 RID: 43970 RVA: 0x00451068 File Offset: 0x0044F268
		private static string GetPathFromLoaderConfig(SPClientSideModuleConfig moduleConfig, bool useDebugScript)
		{
			string text = null;
			SPClientSideComponentModulePath spclientSideComponentModulePath;
			if (moduleConfig.Type == ModuleConfigType.Path)
			{
				spclientSideComponentModulePath = moduleConfig.Path as SPClientSideComponentModulePath;
				if (spclientSideComponentModulePath == null)
				{
					text = moduleConfig.Path as string;
				}
			}
			else
			{
				if (moduleConfig.Type != ModuleConfigType.LocalizedPath)
				{
					ULS.SendTraceTag(25216656U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Path cannot be fetched from a '{0}' module config type.", new object[] { moduleConfig.Type }));
					throw new InvalidOperationException("Framework or unsupported module config type.");
				}
				if (moduleConfig.DefaultPath != null)
				{
					spclientSideComponentModulePath = moduleConfig.DefaultPath as SPClientSideComponentModulePath;
					if (spclientSideComponentModulePath == null)
					{
						text = moduleConfig.DefaultPath as string;
					}
				}
				else
				{
					if (moduleConfig.Paths == null || moduleConfig.Paths["default"] == null)
					{
						ULS.SendTraceTag(25216655U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not find default locale value in a localized module config.");
						throw new InvalidOperationException("Localized module config does not contain the default locale value.");
					}
					spclientSideComponentModulePath = moduleConfig.Paths["default"] as SPClientSideComponentModulePath;
					if (spclientSideComponentModulePath == null)
					{
						text = moduleConfig.Paths["default"] as string;
					}
				}
			}
			if (spclientSideComponentModulePath != null)
			{
				if (!useDebugScript || string.IsNullOrEmpty(spclientSideComponentModulePath.Debug))
				{
					return spclientSideComponentModulePath.Default;
				}
				return spclientSideComponentModulePath.Debug;
			}
			else
			{
				if (text != null)
				{
					return text;
				}
				ULS.SendTraceTag(25216657U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot find valid Path in module config.");
				throw new InvalidOperationException("Cannot find valid Path in module config.");
			}
		}

		// Token: 0x04006278 RID: 25208
		private IClientSideComponentManifestReader manifestReader;

		// Token: 0x04006279 RID: 25209
		private IClientSideDevCookie devCookie;
	}
}
