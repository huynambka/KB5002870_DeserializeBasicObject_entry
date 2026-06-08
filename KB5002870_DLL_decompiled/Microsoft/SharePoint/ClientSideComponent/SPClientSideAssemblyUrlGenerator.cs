using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

public class SPClientSideAssemblyUrlGenerator : IClientSideAssemblyUrlGenerator
{
	private IClientSideComponentManifestReader manifestReader;

	private IClientSideDevCookie devCookie;

	public SPClientSideAssemblyUrlGenerator()
	{
		manifestReader = new SPClientSideComponentManifestReader();
		devCookie = new SPClientSideDevCookie();
	}

	public SPClientSideAssemblyUrlGenerator(IClientSideComponentManifestReader manifestReader, IClientSideDevCookie devCookie)
	{
		this.manifestReader = manifestReader;
		this.devCookie = devCookie;
	}

	public string GetAssemblyUrl(SPClientSideApplicationManifest appManifest, CultureInfo culture, bool useDebugScript)
	{
		Guid assemblyId = ChooseAssemblyForApplication(appManifest, useDebugScript);
		SPClientSideLibraryManifest assemblyManifest = GetAssemblyManifest(assemblyId, culture, useDebugScript);
		return BuildAssemblyUrl(assemblyManifest, useDebugScript);
	}

	private Guid ChooseAssemblyForApplication(SPClientSideApplicationManifest appManifest, bool useDebugScript)
	{
		if (useDebugScript)
		{
			ULS.SendTraceTag(25216653u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyUrl] Debug flag enabled. Using minimal assembly."));
			return SPWellKnownComponentIds.SPLoaderAssemblyComponentId;
		}
		if (appManifest == null || string.IsNullOrEmpty(appManifest.Id))
		{
			ULS.SendTraceTag(25216654u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyUrl] No application requested. Returning default assembly."));
			return SPWellKnownComponentIds.DefaultAssemblyComponentId;
		}
		if (appManifest.AssemblyId != Guid.Empty)
		{
			return appManifest.AssemblyId;
		}
		return SPWellKnownComponentIds.DefaultAssemblyComponentId;
	}

	private SPClientSideLibraryManifest GetAssemblyManifest(Guid assemblyId, CultureInfo culture, bool useDebugScript)
	{
		SPClientSideComponentQueryResult clientSideComponentQueryResult = manifestReader.GetClientSideComponentQueryResult(assemblyId, devCookie);
		if (clientSideComponentQueryResult == null || clientSideComponentQueryResult.ManifestObject == null || clientSideComponentQueryResult.Status != SPClientSideQueryStatus.Success)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyManifest] Invalid assembly id '{0}'.", new object[1] { assemblyId }));
		}
		SPClientSideLibraryManifest localizedLibraryManifest = LocalizedManifestHelper.GetLocalizedLibraryManifest(clientSideComponentQueryResult.ManifestObject as SPClientSideLibraryManifest, culture, useDebugScript);
		if (localizedLibraryManifest == null || localizedLibraryManifest.LoaderConfig == null || localizedLibraryManifest.LoaderConfig.EntryModuleId == null || localizedLibraryManifest.LoaderConfig.ScriptResources[localizedLibraryManifest.LoaderConfig.EntryModuleId] == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "[SPClientSideHtmlGenerator.GetAssemblyManifest] Invalid assembly manifest with id '{0}'.", new object[1] { assemblyId }));
		}
		return localizedLibraryManifest;
	}

	private static string BuildAssemblyUrl(SPClientSideLibraryManifest assemblyManifest, bool useDebugScript)
	{
		return SPUrlUtility.CombineUrl(assemblyManifest.LoaderConfig.InternalModuleBaseUrls[0], GetPathFromLoaderConfig(assemblyManifest.LoaderConfig.ScriptResources[assemblyManifest.LoaderConfig.EntryModuleId], useDebugScript));
	}

	private static string GetPathFromLoaderConfig(SPClientSideModuleConfig moduleConfig, bool useDebugScript)
	{
		SPClientSideComponentModulePath sPClientSideComponentModulePath = null;
		string text = null;
		if (moduleConfig.Type == ModuleConfigType.Path)
		{
			sPClientSideComponentModulePath = moduleConfig.Path as SPClientSideComponentModulePath;
			if (sPClientSideComponentModulePath == null)
			{
				text = moduleConfig.Path as string;
			}
		}
		else
		{
			if (moduleConfig.Type != ModuleConfigType.LocalizedPath)
			{
				ULS.SendTraceTag(25216656u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "Path cannot be fetched from a '{0}' module config type.", new object[1] { moduleConfig.Type }));
				throw new InvalidOperationException("Framework or unsupported module config type.");
			}
			if (moduleConfig.DefaultPath != null)
			{
				sPClientSideComponentModulePath = moduleConfig.DefaultPath as SPClientSideComponentModulePath;
				if (sPClientSideComponentModulePath == null)
				{
					text = moduleConfig.DefaultPath as string;
				}
			}
			else
			{
				if (moduleConfig.Paths == null || moduleConfig.Paths["default"] == null)
				{
					ULS.SendTraceTag(25216655u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Could not find default locale value in a localized module config.");
					throw new InvalidOperationException("Localized module config does not contain the default locale value.");
				}
				sPClientSideComponentModulePath = moduleConfig.Paths["default"] as SPClientSideComponentModulePath;
				if (sPClientSideComponentModulePath == null)
				{
					text = moduleConfig.Paths["default"] as string;
				}
			}
		}
		if (sPClientSideComponentModulePath != null)
		{
			if (!useDebugScript || string.IsNullOrEmpty(sPClientSideComponentModulePath.Debug))
			{
				return sPClientSideComponentModulePath.Default;
			}
			return sPClientSideComponentModulePath.Debug;
		}
		if (text != null)
		{
			return text;
		}
		ULS.SendTraceTag(25216657u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Cannot find valid Path in module config.");
		throw new InvalidOperationException("Cannot find valid Path in module config.");
	}
}
