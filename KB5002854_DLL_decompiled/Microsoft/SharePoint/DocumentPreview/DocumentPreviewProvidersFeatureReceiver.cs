using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;

namespace Microsoft.SharePoint.DocumentPreview;

internal sealed class DocumentPreviewProvidersFeatureReceiver : SPFeatureReceiver
{
	private static readonly Type MetroDocumentPreviewProviderType = typeof(MetroPreviewAlternateStreamProvider);

	private static readonly Type ExcelAlternateStreamProviderType = typeof(ExcelPreviewAlternateStreamProvider);

	private static readonly Type PDFAlternateStreamProviderType = typeof(PDFPreviewAlternateStreamProvider);

	private static readonly Type PowerPointMultiSlidePreviewAlternateStreamProviderType = typeof(PowerPointMultiSlidePreviewAlternateStreamProvider);

	private static readonly Type ImageThumbnailAlternateStreamProviderType = typeof(ImageThumbnailAlternateStreamProvider);

	private static readonly Type VectorImageThumbnailAlternateStreamProviderType = typeof(VectorImageThumbnailAlternateStreamProvider);

	private static readonly Type SitePageAlternateStreamProviderType = typeof(SitePageThumbnailAlternateStreamProvider);

	internal static readonly Dictionary<string, Func<SPAlternateStreamProvider>> DefaultPreviewProviders = new[]
	{
		new
		{
			ext = "bmp",
			constructor = (Func<SPAlternateStreamProvider>)CreateImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "jpg",
			constructor = (Func<SPAlternateStreamProvider>)CreateImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "jpeg",
			constructor = (Func<SPAlternateStreamProvider>)CreateImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "tiff",
			constructor = (Func<SPAlternateStreamProvider>)CreateImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "tif",
			constructor = (Func<SPAlternateStreamProvider>)CreateImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "png",
			constructor = (Func<SPAlternateStreamProvider>)CreateImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "gif",
			constructor = (Func<SPAlternateStreamProvider>)CreateImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "emf",
			constructor = (Func<SPAlternateStreamProvider>)CreateImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "wmf",
			constructor = (Func<SPAlternateStreamProvider>)CreateImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "psd",
			constructor = (Func<SPAlternateStreamProvider>)CreateVectorImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "svg",
			constructor = (Func<SPAlternateStreamProvider>)CreateVectorImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "ai",
			constructor = (Func<SPAlternateStreamProvider>)CreateVectorImageThumbnailAlternateStreamProvider
		},
		new
		{
			ext = "eps",
			constructor = (Func<SPAlternateStreamProvider>)CreateVectorImageThumbnailAlternateStreamProvider
		}
	}.ToDictionary(arg => arg.ext, arg => arg.constructor);

	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ULS.SendTraceTag(5248847u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::FeatureActivated");
		List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> providers = GetProviders();
		SPWebService webService = properties.Feature.Parent as SPWebService;
		RegisterOOBAlternateStreamProviders(webService, providers);
		LogAlternateStreamProviders();
		base.FeatureActivated(properties);
	}

	public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
	{
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		ULS.SendTraceTag(5248848u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::FeatureDeactivating");
		List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> providers = GetProviders();
		SPWebService webService = properties.Feature.Parent as SPWebService;
		UnregisterOOBAlternateStreamProviders(webService, providers);
		LogAlternateStreamProviders();
		base.FeatureDeactivating(properties);
	}

	public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
	{
		try
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			ULS.SendTraceTag(9204049u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::FeatureUpgrading, version {0}", properties.Feature.Version.ToString());
			string text;
			if ((text = upgradeActionName) != null && text == "DocumentPreview_UpdateProviders")
			{
				List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> providers = GetProviders();
				SPWebService webService = properties.Feature.Parent as SPWebService;
				RegisterOOBAlternateStreamProviders(webService, providers);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9204050u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DocumentPreviewProvidersFeatureReceiver::FeatureUpgrading::Unexpected failure - {0}", ex.ToString());
			throw;
		}
		LogAlternateStreamProviders();
		base.FeatureUpgrading(properties, upgradeActionName, parameters);
	}

	internal static void RegisterOOBAlternateStreamProviders(SPWebService webService, IList<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> providers)
	{
		ULS.SendTraceTag(6107282u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::RegisterOOBAlternateStreamProviders, registering {0} providers", providers.Count);
		foreach (KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider> provider in providers)
		{
			if (!webService.AlternateStreamProviders.ContainsKey(provider.Key))
			{
				webService.AlternateStreamProviders[provider.Key] = provider.Value;
				ULS.SendTraceTag(9310729u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::RegisterOOBAlternateStreamProviders, extension: {0}", provider.Key);
			}
		}
		webService.Update();
		ULS.SendTraceTag(9310730u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::RegisterOOBAlternateStreamProviders, webService updated");
	}

	internal static void UnregisterOOBAlternateStreamProviders(SPWebService webService, IList<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> providers)
	{
		ULS.SendTraceTag(6107283u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::RegisterOOBAlternateStreamProviders, unregistering {0} providers", providers.Count);
		foreach (KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider> provider in providers)
		{
			if (webService.AlternateStreamProviders.ContainsKey(provider.Key))
			{
				webService.AlternateStreamProviders.Remove(provider.Key);
			}
		}
		webService.Update();
	}

	internal static List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> GetOldProviders()
	{
		return new List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>>();
	}

	internal static List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> GetProviders()
	{
		return DefaultPreviewProviders.Select((KeyValuePair<string, Func<SPAlternateStreamProvider>> pair) => new KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>(new SPAlternateStreamProviderKey(pair.Key, PartitionDefinition.DocVizPreview.Id.ToString("D")), pair.Value())).ToList();
	}

	private void LogAlternateStreamProviders()
	{
		SPWebService contentService = SPWebService.ContentService;
		IDictionary<SPAlternateStreamProviderKey, SPAlternateStreamProvider> alternateStreamProviders = contentService.AlternateStreamProviders;
		string[] value = alternateStreamProviders.Keys.Select((SPAlternateStreamProviderKey x) => x.Extension).ToArray();
		string text = string.Join(", ", value);
		ULS.SendTraceTag(9310731u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::FeatureUpgrading::Updated alternate provider extensions - {0}", text);
	}

	private static SPAlternateStreamProvider CreateExcelPreviewAlternateStreamProvider()
	{
		return new SPAlternateStreamProvider(ExcelAlternateStreamProviderType.Assembly.FullName, ExcelAlternateStreamProviderType.FullName, ExcelPreviewAlternateStreamProvider.Version, canFallBack: false);
	}

	private static SPAlternateStreamProvider CreateMetroPreviewAlternateStreamProvider()
	{
		return new SPAlternateStreamProvider(MetroDocumentPreviewProviderType.Assembly.FullName, MetroDocumentPreviewProviderType.FullName, MetroPreviewAlternateStreamProvider.Version, canFallBack: true);
	}

	private static SPAlternateStreamProvider CreatePowerPointMultiSlidePreviewAlternateStreamProvider()
	{
		return new SPAlternateStreamProvider(PowerPointMultiSlidePreviewAlternateStreamProviderType.Assembly.FullName, PowerPointMultiSlidePreviewAlternateStreamProviderType.FullName, 1, canFallBack: true, supportsMultipleStreams: true);
	}

	private static SPAlternateStreamProvider CreatePDFPreviewAlternateStreamProvider()
	{
		return new SPAlternateStreamProvider(PDFAlternateStreamProviderType.Assembly.FullName, PDFAlternateStreamProviderType.FullName, PDFPreviewAlternateStreamProvider.Version, canFallBack: false);
	}

	private static SPAlternateStreamProvider CreateImageThumbnailAlternateStreamProvider()
	{
		return new SPAlternateStreamProvider(ImageThumbnailAlternateStreamProviderType.Assembly.FullName, ImageThumbnailAlternateStreamProviderType.FullName, ImageThumbnailAlternateStreamProvider.Version, canFallBack: true);
	}

	private static SPAlternateStreamProvider CreateVectorImageThumbnailAlternateStreamProvider()
	{
		return new SPAlternateStreamProvider(VectorImageThumbnailAlternateStreamProviderType.Assembly.FullName, VectorImageThumbnailAlternateStreamProviderType.FullName, VectorImageThumbnailAlternateStreamProvider.Version, canFallBack: true);
	}

	private static SPAlternateStreamProvider CreateSitePageThumbnailAlternateStreamProvider()
	{
		return new SPAlternateStreamProvider(SitePageAlternateStreamProviderType.Assembly.FullName, SitePageAlternateStreamProviderType.FullName, SitePageThumbnailAlternateStreamProvider.Version, canFallBack: false);
	}
}
