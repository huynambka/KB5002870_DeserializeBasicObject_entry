using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.Administration;

internal class PersistedFileCache
{
	internal class CachedFileInfo
	{
		private string _fileName;

		private bool _shouldBeCached;

		private Guid _persistedObjectId;

		internal string FileName
		{
			get
			{
				return _fileName;
			}
			set
			{
				_fileName = value;
			}
		}

		internal Guid PersistedObjectId
		{
			get
			{
				return _persistedObjectId;
			}
			set
			{
				_persistedObjectId = value;
			}
		}

		internal bool ShouldBeCached
		{
			get
			{
				return _shouldBeCached;
			}
			set
			{
				_shouldBeCached = value;
			}
		}
	}

	private const string PersistedFileExtension = ".persistedfile";

	private const string GuidFormatSpecifier = "N";

	private static int GuidPortionLength = Guid.Empty.ToString("N").Length;

	private static string CacheDirectoryPath
	{
		get
		{
			Guid id = ((SPPersistedObject)FormsService.GetLocal()).Id;
			return Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\Microsoft\\SharePoint\\Config\\" + id.ToString("N");
		}
	}

	internal static Stream GetStream(SPFarm farm, FormTemplate.TemplateInformation versionInformation)
	{
		Guid convertedBytesId = versionInformation.ConvertedBytesId;
		SPPersistedFile val = null;
		Stream stream = null;
		if (convertedBytesId != Guid.Empty)
		{
			SPPersistedObject obj = farm.GetObject(convertedBytesId);
			val = (SPPersistedFile)(object)((obj is SPPersistedFile) ? obj : null);
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(1832007525u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Converted data not available for template:{0} ({1}) version {2}. May require reconverallformtemplates STSADM operation.", versionInformation.Parent.OriginalFileName, versionInformation.Parent.FormId, versionInformation.Version);
		}
		else
		{
			string persistedFileName = FileNameInCache(versionInformation, ((SPPersistedObject)val).Id);
			stream = TryGetCachedFile(persistedFileName);
			if (stream == null)
			{
				stream = GetUncachedFile(val, persistedFileName);
				ULS.SendTraceTag(1832007526u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "Converted data read from config database for template:{0} ({1}) version {2}. Verify if Forms Services maintenance timer job is running.", versionInformation.Parent.OriginalFileName, versionInformation.Parent.FormId, versionInformation.Version);
			}
			else
			{
				ULS.SendTraceTag(1832007527u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Converted data read from cached stream for template:{0} ({1}) version {2}", versionInformation.Parent.OriginalFileName, versionInformation.Parent.FormId, versionInformation.Version);
			}
		}
		return stream;
	}

	internal static void CacheNewFiles(SPFarm farm)
	{
		ULS.SendTraceTag(1832007528u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Timer job: CacheNewFiles");
		List<FormTemplate.TemplateInformation> filesToCopy = EnumeratePersistedStreams();
		Dictionary<Guid, CachedFileInfo> cachedFiles = EnumerateCachedFiles();
		UpdateCache(farm, cachedFiles, filesToCopy);
	}

	private static Stream TryGetCachedFile(string persistedFileName)
	{
		Stream dataStream = null;
		SecurityContext.RunAsProcess(delegate
		{
			string cacheDirectoryPath = CacheDirectoryPath;
			string path = Path.Combine(cacheDirectoryPath, persistedFileName);
			if (File.Exists(path))
			{
				dataStream = new FileStream(path, FileMode.Open, FileAccess.Read);
			}
		});
		return dataStream;
	}

	private static Stream GetUncachedFile(SPPersistedFile storedData, string persistedFileName)
	{
		Stream dataStream = null;
		SecurityContext.RunAsProcess(delegate
		{
			using TemporaryFolder temporaryFolder = TemporaryFolder.Create();
			string text = Path.Combine(temporaryFolder.Location, persistedFileName);
			storedData.SaveAs(text);
			using Stream stream = new FileStream(text, FileMode.Open, FileAccess.Read);
			byte[] array = new byte[stream.Length];
			stream.Read(array, 0, array.Length);
			dataStream = new MemoryStream(array, writable: false);
		});
		if (dataStream == null)
		{
			ULS.SendTraceTag(1832007529u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.High, "Failed to get file from SPPersistedFile object id={0}. Failing with generic Forms Server exception.", ((SPPersistedObject)storedData).Id.ToString());
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		return dataStream;
	}

	private static string EnsureCacheFolder()
	{
		string text = null;
		text = CacheDirectoryPath;
		if (!Directory.Exists(text))
		{
			ULS.SendTraceTag(1832007530u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "TimerJob: Creating cache directory at: {0}", text);
			Directory.CreateDirectory(text);
		}
		return text;
	}

	private static string FileNameInCache(FormTemplate.TemplateInformation versionInformation, Guid storedDataId)
	{
		StringBuilder stringBuilder = new StringBuilder(100);
		stringBuilder.Append(storedDataId.ToString("N"));
		stringBuilder.Append(".");
		stringBuilder.Append(((SPPersistedObject)versionInformation.Parent).Id.ToString("N"));
		stringBuilder.Append(".");
		stringBuilder.Append(versionInformation.Version);
		stringBuilder.Append(".persistedfile");
		return stringBuilder.ToString();
	}

	private static CachedFileInfo TryGetCachedInfoFromFileName(string fileName)
	{
		CachedFileInfo cachedFileInfo = null;
		if (fileName.Length > GuidPortionLength)
		{
			string g = fileName.Substring(0, GuidPortionLength);
			Guid guid = Guid.Empty;
			try
			{
				guid = new Guid(g);
			}
			catch (FormatException)
			{
			}
			if (guid != Guid.Empty)
			{
				cachedFileInfo = new CachedFileInfo();
				cachedFileInfo.FileName = fileName;
				cachedFileInfo.PersistedObjectId = guid;
			}
		}
		if (cachedFileInfo == null)
		{
			ULS.SendTraceTag(1832007532u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "Cannot parse file name:{0} in the cache", fileName);
		}
		return cachedFileInfo;
	}

	private static void CacheFile(SPFarm farm, FormTemplate.TemplateInformation versionInformation)
	{
		SPPersistedObject obj = farm.GetObject(versionInformation.ConvertedBytesId);
		SPPersistedFile val = (SPPersistedFile)(object)((obj is SPPersistedFile) ? obj : null);
		if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
		{
			return;
		}
		string path = FileNameInCache(versionInformation, ((SPPersistedObject)val).Id);
		string path2 = EnsureCacheFolder();
		string text = Path.Combine(path2, path);
		if (!File.Exists(text))
		{
			try
			{
				val.SaveAs(text);
				ULS.SendTraceTag(1832007533u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "TimerJob: Caching SPPersistedFile id={0} to file {1} for FormTemplate: {2} ({3}) version {4}.", ((SPPersistedObject)val).Id.ToString(), text, versionInformation.Parent.FormId, versionInformation.Parent.OriginalFileName, versionInformation.Version);
			}
			catch (IOException ex)
			{
				ULS.SendTraceTag(1832007534u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "TimerJob: Ignored - Caching SPPersistedFile id={0} to file {1} failed with exception:{2}.", ((SPPersistedObject)val).Id.ToString(), text, ex.Message);
			}
		}
	}

	private static void UncacheFile(CachedFileInfo cachedFile)
	{
		string path = EnsureCacheFolder();
		string text = Path.Combine(path, cachedFile.FileName);
		if (File.Exists(text))
		{
			ULS.SendTraceTag(1832007535u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "TimerJob: Deleting cached file at {0}", text);
			try
			{
				File.Delete(text);
			}
			catch (IOException)
			{
				ULS.SendTraceTag(1832007536u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "TimerJob: Failed to delete cached file with IOException at {0}", text);
			}
			catch (UnauthorizedAccessException)
			{
				ULS.SendTraceTag(1832007537u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Medium, "TimerJob: Failed to delete cached file with UnauthorizedAccessException at {0}", text);
			}
		}
	}

	private static void UpdateCache(SPFarm farm, Dictionary<Guid, CachedFileInfo> cachedFiles, List<FormTemplate.TemplateInformation> filesToCopy)
	{
		foreach (FormTemplate.TemplateInformation item in filesToCopy)
		{
			bool flag = false;
			if (!cachedFiles.TryGetValue(item.ConvertedBytesId, out var value))
			{
				flag = true;
			}
			else
			{
				string text = FileNameInCache(item, item.ConvertedBytesId);
				if (string.Equals(text, value.FileName, StringComparison.OrdinalIgnoreCase))
				{
					value.ShouldBeCached = true;
					ULS.SendTraceTag(1832007538u, ULSCat.msoulscat_formservices_deployment, ULSTraceLevel.Verbose, "TimerJob: Already cached - SPPersistedFile id={0} to file {1}.", item.ConvertedBytesId.ToString(), text);
				}
				else
				{
					flag = true;
				}
			}
			if (flag)
			{
				CacheFile(farm, item);
			}
		}
		foreach (CachedFileInfo value2 in cachedFiles.Values)
		{
			if (!value2.ShouldBeCached)
			{
				UncacheFile(value2);
			}
		}
	}

	private static Dictionary<Guid, CachedFileInfo> EnumerateCachedFiles()
	{
		Dictionary<Guid, CachedFileInfo> dictionary = new Dictionary<Guid, CachedFileInfo>();
		string path = EnsureCacheFolder();
		string[] files = Directory.GetFiles(path, "*.persistedfile", SearchOption.TopDirectoryOnly);
		foreach (string fileName in files)
		{
			FileInfo fileInfo = new FileInfo(fileName);
			CachedFileInfo cachedFileInfo = TryGetCachedInfoFromFileName(fileInfo.Name);
			if (cachedFileInfo != null)
			{
				dictionary.Add(cachedFileInfo.PersistedObjectId, cachedFileInfo);
			}
		}
		return dictionary;
	}

	private static List<FormTemplate.TemplateInformation> EnumeratePersistedStreams()
	{
		List<FormTemplate.TemplateInformation> result = new List<FormTemplate.TemplateInformation>();
		FormTemplateCollection formTemplates = FormsService.GetLocal().FormTemplates;
		SPFarm farm = formTemplates.Farm;
		formTemplates.ForEachTemplateVersionReadOnly(delegate(FormTemplate.TemplateInformation information)
		{
			if (information.ConvertedBytesId != Guid.Empty)
			{
				SPPersistedObject obj = farm.GetObject(information.ConvertedBytesId);
				SPPersistedFile val = (SPPersistedFile)(object)((obj is SPPersistedFile) ? obj : null);
				if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
				{
					result.Add(information);
				}
			}
		});
		return result;
	}
}
