using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.FileStore;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019EB RID: 6635
	internal sealed class DocumentPreviewProvidersFeatureReceiver : SPFeatureReceiver
	{
		// Token: 0x06010B89 RID: 68489 RVA: 0x0067768C File Offset: 0x0067588C
		public override void FeatureActivated(SPFeatureReceiverProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			ULS.SendTraceTag(5248847U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::FeatureActivated");
			List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> providers = DocumentPreviewProvidersFeatureReceiver.GetProviders();
			SPWebService spwebService = properties.Feature.Parent as SPWebService;
			DocumentPreviewProvidersFeatureReceiver.RegisterOOBAlternateStreamProviders(spwebService, providers);
			this.LogAlternateStreamProviders();
			base.FeatureActivated(properties);
		}

		// Token: 0x06010B8A RID: 68490 RVA: 0x006776E8 File Offset: 0x006758E8
		public override void FeatureDeactivating(SPFeatureReceiverProperties properties)
		{
			if (properties == null)
			{
				throw new ArgumentNullException("properties");
			}
			ULS.SendTraceTag(5248848U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::FeatureDeactivating");
			List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> providers = DocumentPreviewProvidersFeatureReceiver.GetProviders();
			SPWebService spwebService = properties.Feature.Parent as SPWebService;
			DocumentPreviewProvidersFeatureReceiver.UnregisterOOBAlternateStreamProviders(spwebService, providers);
			this.LogAlternateStreamProviders();
			base.FeatureDeactivating(properties);
		}

		// Token: 0x06010B8B RID: 68491 RVA: 0x00677744 File Offset: 0x00675944
		public override void FeatureUpgrading(SPFeatureReceiverProperties properties, string upgradeActionName, IDictionary<string, string> parameters)
		{
			try
			{
				if (properties == null)
				{
					throw new ArgumentNullException("properties");
				}
				ULS.SendTraceTag(9204049U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::FeatureUpgrading, version {0}", new object[] { properties.Feature.Version.ToString() });
				if (upgradeActionName != null && upgradeActionName == "DocumentPreview_UpdateProviders")
				{
					List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> providers = DocumentPreviewProvidersFeatureReceiver.GetProviders();
					SPWebService spwebService = properties.Feature.Parent as SPWebService;
					DocumentPreviewProvidersFeatureReceiver.RegisterOOBAlternateStreamProviders(spwebService, providers);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9204050U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DocumentPreviewProvidersFeatureReceiver::FeatureUpgrading::Unexpected failure - {0}", new object[] { ex.ToString() });
				throw;
			}
			this.LogAlternateStreamProviders();
			base.FeatureUpgrading(properties, upgradeActionName, parameters);
		}

		// Token: 0x06010B8C RID: 68492 RVA: 0x00677810 File Offset: 0x00675A10
		internal static void RegisterOOBAlternateStreamProviders(SPWebService webService, IList<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> providers)
		{
			ULS.SendTraceTag(6107282U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::RegisterOOBAlternateStreamProviders, registering {0} providers", new object[] { providers.Count });
			foreach (KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider> keyValuePair in providers)
			{
				if (!webService.AlternateStreamProviders.ContainsKey(keyValuePair.Key))
				{
					webService.AlternateStreamProviders[keyValuePair.Key] = keyValuePair.Value;
					ULS.SendTraceTag(9310729U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::RegisterOOBAlternateStreamProviders, extension: {0}", new object[] { keyValuePair.Key });
				}
			}
			webService.Update();
			ULS.SendTraceTag(9310730U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::RegisterOOBAlternateStreamProviders, webService updated");
		}

		// Token: 0x06010B8D RID: 68493 RVA: 0x006778F0 File Offset: 0x00675AF0
		internal static void UnregisterOOBAlternateStreamProviders(SPWebService webService, IList<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> providers)
		{
			ULS.SendTraceTag(6107283U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::RegisterOOBAlternateStreamProviders, unregistering {0} providers", new object[] { providers.Count });
			foreach (KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider> keyValuePair in providers)
			{
				if (webService.AlternateStreamProviders.ContainsKey(keyValuePair.Key))
				{
					webService.AlternateStreamProviders.Remove(keyValuePair.Key);
				}
			}
			webService.Update();
		}

		// Token: 0x06010B8E RID: 68494 RVA: 0x0067798C File Offset: 0x00675B8C
		internal static List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> GetOldProviders()
		{
			return new List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>>();
		}

		// Token: 0x06010B8F RID: 68495 RVA: 0x006779D5 File Offset: 0x00675BD5
		internal static List<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>> GetProviders()
		{
			return DocumentPreviewProvidersFeatureReceiver.DefaultPreviewProviders.Select<KeyValuePair<string, Func<SPAlternateStreamProvider>>, KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>>((KeyValuePair<string, Func<SPAlternateStreamProvider>> pair) => new KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>(new SPAlternateStreamProviderKey(pair.Key, PartitionDefinition.DocVizPreview.Id.ToString("D")), pair.Value())).ToList<KeyValuePair<SPAlternateStreamProviderKey, SPAlternateStreamProvider>>();
		}

		// Token: 0x06010B90 RID: 68496 RVA: 0x00677A0C File Offset: 0x00675C0C
		private void LogAlternateStreamProviders()
		{
			SPWebService contentService = SPWebService.ContentService;
			IDictionary<SPAlternateStreamProviderKey, SPAlternateStreamProvider> alternateStreamProviders = contentService.AlternateStreamProviders;
			string[] array = alternateStreamProviders.Keys.Select<SPAlternateStreamProviderKey, string>((SPAlternateStreamProviderKey x) => x.Extension).ToArray<string>();
			string text = string.Join(", ", array);
			ULS.SendTraceTag(9310731U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DocumentPreviewProvidersFeatureReceiver::FeatureUpgrading::Updated alternate provider extensions - {0}", new object[] { text });
		}

		// Token: 0x06010B91 RID: 68497 RVA: 0x00677A85 File Offset: 0x00675C85
		private static SPAlternateStreamProvider CreateExcelPreviewAlternateStreamProvider()
		{
			return new SPAlternateStreamProvider(DocumentPreviewProvidersFeatureReceiver.ExcelAlternateStreamProviderType.Assembly.FullName, DocumentPreviewProvidersFeatureReceiver.ExcelAlternateStreamProviderType.FullName, ExcelPreviewAlternateStreamProvider.Version, false);
		}

		// Token: 0x06010B92 RID: 68498 RVA: 0x00677AAB File Offset: 0x00675CAB
		private static SPAlternateStreamProvider CreateMetroPreviewAlternateStreamProvider()
		{
			return new SPAlternateStreamProvider(DocumentPreviewProvidersFeatureReceiver.MetroDocumentPreviewProviderType.Assembly.FullName, DocumentPreviewProvidersFeatureReceiver.MetroDocumentPreviewProviderType.FullName, MetroPreviewAlternateStreamProvider.Version, true);
		}

		// Token: 0x06010B93 RID: 68499 RVA: 0x00677AD1 File Offset: 0x00675CD1
		private static SPAlternateStreamProvider CreatePowerPointMultiSlidePreviewAlternateStreamProvider()
		{
			return new SPAlternateStreamProvider(DocumentPreviewProvidersFeatureReceiver.PowerPointMultiSlidePreviewAlternateStreamProviderType.Assembly.FullName, DocumentPreviewProvidersFeatureReceiver.PowerPointMultiSlidePreviewAlternateStreamProviderType.FullName, 1, true, true);
		}

		// Token: 0x06010B94 RID: 68500 RVA: 0x00677AF4 File Offset: 0x00675CF4
		private static SPAlternateStreamProvider CreatePDFPreviewAlternateStreamProvider()
		{
			return new SPAlternateStreamProvider(DocumentPreviewProvidersFeatureReceiver.PDFAlternateStreamProviderType.Assembly.FullName, DocumentPreviewProvidersFeatureReceiver.PDFAlternateStreamProviderType.FullName, PDFPreviewAlternateStreamProvider.Version, false);
		}

		// Token: 0x06010B95 RID: 68501 RVA: 0x00677B1A File Offset: 0x00675D1A
		private static SPAlternateStreamProvider CreateImageThumbnailAlternateStreamProvider()
		{
			return new SPAlternateStreamProvider(DocumentPreviewProvidersFeatureReceiver.ImageThumbnailAlternateStreamProviderType.Assembly.FullName, DocumentPreviewProvidersFeatureReceiver.ImageThumbnailAlternateStreamProviderType.FullName, ImageThumbnailAlternateStreamProvider.Version, true);
		}

		// Token: 0x06010B96 RID: 68502 RVA: 0x00677B40 File Offset: 0x00675D40
		private static SPAlternateStreamProvider CreateVectorImageThumbnailAlternateStreamProvider()
		{
			return new SPAlternateStreamProvider(DocumentPreviewProvidersFeatureReceiver.VectorImageThumbnailAlternateStreamProviderType.Assembly.FullName, DocumentPreviewProvidersFeatureReceiver.VectorImageThumbnailAlternateStreamProviderType.FullName, VectorImageThumbnailAlternateStreamProvider.Version, true);
		}

		// Token: 0x06010B97 RID: 68503 RVA: 0x00677B66 File Offset: 0x00675D66
		private static SPAlternateStreamProvider CreateSitePageThumbnailAlternateStreamProvider()
		{
			return new SPAlternateStreamProvider(DocumentPreviewProvidersFeatureReceiver.SitePageAlternateStreamProviderType.Assembly.FullName, DocumentPreviewProvidersFeatureReceiver.SitePageAlternateStreamProviderType.FullName, SitePageThumbnailAlternateStreamProvider.Version, false);
		}

		// Token: 0x0400AB84 RID: 43908
		private static readonly Type MetroDocumentPreviewProviderType = typeof(MetroPreviewAlternateStreamProvider);

		// Token: 0x0400AB85 RID: 43909
		private static readonly Type ExcelAlternateStreamProviderType = typeof(ExcelPreviewAlternateStreamProvider);

		// Token: 0x0400AB86 RID: 43910
		private static readonly Type PDFAlternateStreamProviderType = typeof(PDFPreviewAlternateStreamProvider);

		// Token: 0x0400AB87 RID: 43911
		private static readonly Type PowerPointMultiSlidePreviewAlternateStreamProviderType = typeof(PowerPointMultiSlidePreviewAlternateStreamProvider);

		// Token: 0x0400AB88 RID: 43912
		private static readonly Type ImageThumbnailAlternateStreamProviderType = typeof(ImageThumbnailAlternateStreamProvider);

		// Token: 0x0400AB89 RID: 43913
		private static readonly Type VectorImageThumbnailAlternateStreamProviderType = typeof(VectorImageThumbnailAlternateStreamProvider);

		// Token: 0x0400AB8A RID: 43914
		private static readonly Type SitePageAlternateStreamProviderType = typeof(SitePageThumbnailAlternateStreamProvider);

		// Token: 0x0400AB8B RID: 43915
		internal static readonly Dictionary<string, Func<SPAlternateStreamProvider>> DefaultPreviewProviders = new <>f__AnonymousType3<string, Func<SPAlternateStreamProvider>>[]
		{
			new
			{
				ext = "bmp",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "jpg",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "jpeg",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "tiff",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "tif",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "png",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "gif",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "emf",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "wmf",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "psd",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateVectorImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "svg",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateVectorImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "ai",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateVectorImageThumbnailAlternateStreamProvider)
			},
			new
			{
				ext = "eps",
				constructor = new Func<SPAlternateStreamProvider>(DocumentPreviewProvidersFeatureReceiver.CreateVectorImageThumbnailAlternateStreamProvider)
			}
		}.ToDictionary(arg => arg.ext, arg => arg.constructor);
	}
}
