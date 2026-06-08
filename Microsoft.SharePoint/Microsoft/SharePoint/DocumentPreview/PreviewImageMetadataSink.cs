using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview
{
	// Token: 0x020019FD RID: 6653
	internal sealed class PreviewImageMetadataSink
	{
		// Token: 0x06010C2B RID: 68651 RVA: 0x0067C39C File Offset: 0x0067A59C
		private static List<IPreviewImageMetadataProcessor> GetPreviewEventListeners()
		{
			List<IPreviewImageMetadataProcessor> list = new List<IPreviewImageMetadataProcessor>();
			string[] array = PreviewImageMetadataSink.processorAssemblies;
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				Assembly assembly = null;
				string name = text;
				SecurityContext.RunAsProcess(delegate
				{
					AssemblyName assemblyName = new AssemblyName(name);
					AssemblyName name2 = Assembly.GetExecutingAssembly().GetName();
					assemblyName.Version = name2.Version;
					assemblyName.ProcessorArchitecture = name2.ProcessorArchitecture;
					assemblyName.CultureInfo = name2.CultureInfo;
					assemblyName.SetPublicKeyToken(name2.GetPublicKeyToken());
					try
					{
						assembly = Assembly.Load(assemblyName);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(4796434U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewImageMetadataSink::Exception loading assembly '{0}', details:{1}", new object[]
						{
							name,
							ex.GetType()
						});
					}
				});
				if (!(assembly == null))
				{
					PreviewImageMetadataSink.ScanAssemblyForPreviewMetadataProcessors(assembly, list);
				}
			}
			return list;
		}

		// Token: 0x06010C2C RID: 68652 RVA: 0x0067C40C File Offset: 0x0067A60C
		private static void ScanAssemblyForPreviewMetadataProcessors(Assembly assembly, List<IPreviewImageMetadataProcessor> result)
		{
			Type[] array;
			try
			{
				array = assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				array = ex.Types;
			}
			foreach (Type type in array)
			{
				bool flag = false;
				try
				{
					flag = type.GetCustomAttribute<PreviewImageMetadataProcessorAttribute>() != null;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(4796435U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewImageMetadataSink::Exception invoking GetCustomAttribute:{0}", new object[] { ex2 });
				}
				if (flag)
				{
					IPreviewImageMetadataProcessor previewImageMetadataProcessor = null;
					try
					{
						previewImageMetadataProcessor = (IPreviewImageMetadataProcessor)Activator.CreateInstance(type);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(4796436U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewImageMetadataSink::Exception creating an IPreviewEventListener:{0}", new object[] { ex3 });
					}
					if (previewImageMetadataProcessor != null)
					{
						result.Add(previewImageMetadataProcessor);
					}
				}
			}
		}

		// Token: 0x06010C2D RID: 68653 RVA: 0x0067C4FC File Offset: 0x0067A6FC
		internal static void OnPreviewAvailable(SPServiceContext spServiceContext, Guid documentId, Guid tenantId, Guid webId, Guid siteId, Guid listId, string crawlUrl, long searchDocumentId, PreviewMetadataInfo previewMetadataInfo)
		{
			ULS.SendTraceTag(6295575U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PreviewImageMetadataSink::OnPreviewAvailable, images:{0}", new object[] { previewMetadataInfo.PreviewImages.Count });
			foreach (PreviewImageMetadataInfo previewImageMetadataInfo in previewMetadataInfo.PreviewImages)
			{
				ULS.SendTraceTag(4796437U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "PreviewImageMetadataSink::Preview event, height: {0}, width: {1}, source:{2}", new object[] { previewImageMetadataInfo.PreviewImageHeight, previewImageMetadataInfo.PreviewImageWidth, previewImageMetadataInfo.PreviewImageSource });
			}
			ULS.SendTraceTag(4796438U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "PreviewImageMetadataSink::Notifying {0} listener(s)", new object[] { PreviewImageMetadataSink.processors.Value.Count });
			foreach (IPreviewImageMetadataProcessor previewImageMetadataProcessor in PreviewImageMetadataSink.processors.Value)
			{
				try
				{
					previewImageMetadataProcessor.OnPreviewAvailable(spServiceContext, new PreviewMetadataDocumentInfo(tenantId, documentId, webId, siteId, listId, crawlUrl, searchDocumentId), previewMetadataInfo);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4796439U, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewImageMetadataSink::Exception in preview event handler: {0}", new object[] { ex });
				}
			}
		}

		// Token: 0x0400ABDE RID: 43998
		private const string ULSPrefix = "PreviewImageMetadataSink::";

		// Token: 0x0400ABDF RID: 43999
		private static readonly Lazy<List<IPreviewImageMetadataProcessor>> processors = new Lazy<List<IPreviewImageMetadataProcessor>>(new Func<List<IPreviewImageMetadataProcessor>>(PreviewImageMetadataSink.GetPreviewEventListeners));

		// Token: 0x0400ABE0 RID: 44000
		private static readonly string[] processorAssemblies = new string[] { "Microsoft.Office.Server.Search" };
	}
}
