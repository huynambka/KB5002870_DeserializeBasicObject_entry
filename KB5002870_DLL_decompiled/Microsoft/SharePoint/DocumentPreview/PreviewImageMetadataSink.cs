using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DocumentPreview;

internal sealed class PreviewImageMetadataSink
{
	private const string ULSPrefix = "PreviewImageMetadataSink::";

	private static readonly Lazy<List<IPreviewImageMetadataProcessor>> processors = new Lazy<List<IPreviewImageMetadataProcessor>>(GetPreviewEventListeners);

	private static readonly string[] processorAssemblies = new string[1] { "Microsoft.Office.Server.Search" };

	private static List<IPreviewImageMetadataProcessor> GetPreviewEventListeners()
	{
		List<IPreviewImageMetadataProcessor> result = new List<IPreviewImageMetadataProcessor>();
		string[] array = processorAssemblies;
		foreach (string text in array)
		{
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
					ULS.SendTraceTag(4796434u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewImageMetadataSink::Exception loading assembly '{0}', details:{1}", name, ex.GetType());
				}
			});
			if (!(assembly == null))
			{
				ScanAssemblyForPreviewMetadataProcessors(assembly, result);
			}
		}
		return result;
	}

	private static void ScanAssemblyForPreviewMetadataProcessors(Assembly assembly, List<IPreviewImageMetadataProcessor> result)
	{
		Type[] types;
		try
		{
			types = assembly.GetTypes();
		}
		catch (ReflectionTypeLoadException ex)
		{
			types = ex.Types;
		}
		Type[] array = types;
		foreach (Type type in array)
		{
			bool flag = false;
			try
			{
				flag = type.GetCustomAttribute<PreviewImageMetadataProcessorAttribute>() != null;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(4796435u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewImageMetadataSink::Exception invoking GetCustomAttribute:{0}", ex2);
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
					ULS.SendTraceTag(4796436u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewImageMetadataSink::Exception creating an IPreviewEventListener:{0}", ex3);
				}
				if (previewImageMetadataProcessor != null)
				{
					result.Add(previewImageMetadataProcessor);
				}
			}
		}
	}

	internal static void OnPreviewAvailable(SPServiceContext spServiceContext, Guid documentId, Guid tenantId, Guid webId, Guid siteId, Guid listId, string crawlUrl, long searchDocumentId, PreviewMetadataInfo previewMetadataInfo)
	{
		ULS.SendTraceTag(6295575u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Medium, "PreviewImageMetadataSink::OnPreviewAvailable, images:{0}", previewMetadataInfo.PreviewImages.Count);
		foreach (PreviewImageMetadataInfo previewImage in previewMetadataInfo.PreviewImages)
		{
			ULS.SendTraceTag(4796437u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "PreviewImageMetadataSink::Preview event, height: {0}, width: {1}, source:{2}", previewImage.PreviewImageHeight, previewImage.PreviewImageWidth, previewImage.PreviewImageSource);
		}
		ULS.SendTraceTag(4796438u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.Verbose, "PreviewImageMetadataSink::Notifying {0} listener(s)", processors.Value.Count);
		foreach (IPreviewImageMetadataProcessor item in processors.Value)
		{
			try
			{
				item.OnPreviewAvailable(spServiceContext, new PreviewMetadataDocumentInfo(tenantId, documentId, webId, siteId, listId, crawlUrl, searchDocumentId), previewMetadataInfo);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4796439u, ULSCat.msoulscat_WSS_Files, ULSTraceLevel.High, "PreviewImageMetadataSink::Exception in preview event handler: {0}", ex);
			}
		}
	}
}
