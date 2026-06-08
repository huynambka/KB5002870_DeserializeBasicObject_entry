using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Xml;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.Win32;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class UrlManager
{
	private struct LocalizedServerFilePath : IBinarySerializable
	{
		public string localizedPath;

		public string neutralPath;

		public string physicalLocalizedPath;

		public string physicalNeutralPath;

		public bool useFileHash;

		void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
		{
			writer.WriteStringOrNull(localizedPath);
			writer.WriteStringOrNull(neutralPath);
			writer.WriteStringOrNull(physicalLocalizedPath);
			writer.WriteStringOrNull(physicalNeutralPath);
			writer.WriteCompressedInt(useFileHash ? 1 : 0);
		}

		internal LocalizedServerFilePath(EnhancedBinaryReader reader)
		{
			localizedPath = reader.ReadStringOrNull();
			neutralPath = reader.ReadStringOrNull();
			physicalLocalizedPath = reader.ReadStringOrNull();
			physicalNeutralPath = reader.ReadStringOrNull();
			useFileHash = reader.ReadCompressedInt() == 1;
		}
	}

	private struct ImageInfo : IBinarySerializable
	{
		private int _xOffset;

		private int _yOffset;

		private int _width;

		private int _height;

		internal int YOffset => _yOffset;

		internal int XOffset => _xOffset;

		internal int Width => _width;

		internal int Height => _height;

		internal ImageInfo(int xOffset, int yOffset, int width, int height)
		{
			_xOffset = xOffset;
			_yOffset = yOffset;
			_width = width;
			_height = height;
		}

		void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
		{
			writer.Write(_xOffset);
			writer.Write(_yOffset);
			writer.Write(_width);
			writer.Write(_height);
		}

		internal ImageInfo(EnhancedBinaryReader reader)
		{
			_xOffset = reader.ReadInt32();
			_yOffset = reader.ReadInt32();
			_width = reader.ReadInt32();
			_height = reader.ReadInt32();
		}
	}

	private enum SubFolder
	{
		Inc,
		Images,
		LocalizedImages
	}

	private struct FileLocation
	{
		private string _fileName;

		private SubFolder _subFolder;

		private bool _addRevision;

		private int _compatibilityLevel;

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

		internal SubFolder SubFolder
		{
			get
			{
				return _subFolder;
			}
			set
			{
				_subFolder = value;
			}
		}

		internal bool AddRevision
		{
			get
			{
				return _addRevision;
			}
			set
			{
				_addRevision = value;
			}
		}

		internal int CompatibilityLevel
		{
			get
			{
				return _compatibilityLevel;
			}
			set
			{
				_compatibilityLevel = value;
			}
		}

		internal bool HasStaticPaths => SubFolder != SubFolder.LocalizedImages;

		internal string PhysicalPath
		{
			get
			{
				int num = ((CompatibilityLevel > 0) ? CompatibilityLevel : 15);
				if (SubFolder == SubFolder.Inc)
				{
					return SPUtility.GetVersionedGenericSetupPath("template\\layouts", num) + "\\" + "inc" + "\\" + _fileName;
				}
				if (SubFolder == SubFolder.Images)
				{
					return SPUtility.GetVersionedGenericSetupPath("template\\images", num) + "\\" + _fileName;
				}
				return null;
			}
		}

		internal string RuntimePath
		{
			get
			{
				if (SubFolder == SubFolder.LocalizedImages)
				{
					return null;
				}
				return "/" + ((SubFolder == SubFolder.Inc) ? "inc" : "images") + "/" + _fileName;
			}
		}
	}

	private const string LAYOUTS_PATH = "template\\layouts";

	private const string IMAGES_PATH = "template\\images";

	private const string IpfsLayoutsSubFolder = "inc";

	private const string SharedImagesSubFolder = "images";

	private const string IpfsLayoutsLocalizedSubFolder = "inc\\{0}";

	private const string LocalizedServerFilesPathFormat = "/inc/{0}/";

	internal const string FormResourcePage = "/FormResource.aspx";

	private const string FormFirstRequestPage = "/FormServer.aspx";

	private const string FormPrintLoaderPage = "/PrintLoader.FormServer.aspx";

	private const string FormTestOMPage = "/FormServer.aspx.TestOM.asmx";

	private const string LocalizedImageClusterKey = "localizedImageCluster";

	private static string[] ServerFilePaths;

	private static LocalizedServerFilePath[] LocalizedServerFilePaths;

	private static string[] ConverterGeneratedFileNames;

	private static ImageInfo[] ImageInformation;

	private static Dictionary<string, string> serverFilePathsWithHash;

	private static object lockOject;

	private static string IpfsLayoutsRoot(SPSite contextSite)
	{
		return contextSite.Url + "/" + SPUtility.GetLayoutsFolder(contextSite);
	}

	internal static bool IsFormLoadingPage(SPSite contextSite, string pageUrl)
	{
		if (!pageUrl.StartsWith(FirstRequestPage(contextSite) + "?", StringComparison.OrdinalIgnoreCase))
		{
			return pageUrl.StartsWith(PrintLoaderPage(contextSite), StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static string FirstRequestPage(SPSite contextSite)
	{
		return IpfsLayoutsRoot(contextSite) + "/FormServer.aspx";
	}

	private static string PrintLoaderPage(SPSite contextSite)
	{
		return IpfsLayoutsRoot(contextSite) + "/PrintLoader.FormServer.aspx";
	}

	private static string ResourcePage(SPSite contextSite)
	{
		return IpfsLayoutsRoot(contextSite) + "/FormResource.aspx";
	}

	static UrlManager()
	{
		serverFilePathsWithHash = new Dictionary<string, string>(StringComparer.Ordinal);
		lockOject = new object();
		if (!PartialTrustExecutorHelper.IsPartialTrustAppDomain)
		{
			try
			{
				XmlDocument fileNameMap = OpenFileNameMap();
				ServerFilePaths = ConstructServerFilePaths(fileNameMap);
				LocalizedServerFilePaths = ConstructLocalizedServerFilePaths(fileNameMap);
				ImageInformation = ConstructImageInformation(fileNameMap);
				ConverterGeneratedFileNames = ConstructConverterGeneratedFileNames();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1831892845u, ULSCat.msoulscat_formservices_runtime, ex, "UrlManager static constructor failed", null);
				Monitoring.LogExceptionTag(1831892846u, MonitoringEvent.IpfsWebFilesListLoadFailed, ex);
				throw;
			}
		}
	}

	private static XmlDocument OpenFileNameMap()
	{
		string binPath = null;
		SafeXmlDocument fileNameMap = null;
		SecurityContext.RunAsProcess(delegate
		{
			binPath = (string)Registry.GetValue("HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\Office Server\\16.0", "BinPath", null);
			fileNameMap = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
			using FileStream inStream = new FileStream(Path.Combine(binPath, "ifsFileNames.xml"), FileMode.Open, FileAccess.Read, FileShare.Read);
			fileNameMap.SafeLoad(inStream);
		});
		return fileNameMap;
	}

	private static LocalizedServerFilePath[] ConstructLocalizedServerFilePaths(XmlDocument fileNameMap)
	{
		FileLocation[] fileLocations = GetFileLocations<LocalizedServerFile>(fileNameMap, "localizedServerFiles");
		LocalizedServerFilePath[] array = new LocalizedServerFilePath[fileLocations.Length];
		for (int i = 0; i < array.Length; i++)
		{
			if (i == 0)
			{
				array[i].localizedPath = "/UnknownFile";
				array[i].neutralPath = "/UnknownFile";
				continue;
			}
			array[i].localizedPath = "/inc/{0}/" + fileLocations[i].FileName;
			array[i].physicalLocalizedPath = GetIpfsLayoutsLocalizedSubFolderPhysicalPath(fileLocations[i].FileName);
			if (fileLocations[i].HasStaticPaths)
			{
				array[i].physicalNeutralPath = fileLocations[i].PhysicalPath;
				if (fileLocations[i].AddRevision)
				{
					string physicalPath = fileLocations[i].PhysicalPath;
					string fileHash = GetFileHash(physicalPath);
					array[i].neutralPath = fileLocations[i].RuntimePath + "?rev=" + fileHash;
					array[i].useFileHash = true;
				}
				else
				{
					array[i].neutralPath = fileLocations[i].RuntimePath;
					array[i].useFileHash = false;
				}
			}
			else
			{
				array[i].physicalNeutralPath = null;
				array[i].neutralPath = null;
				array[i].useFileHash = false;
			}
		}
		return array;
	}

	private static ImageInfo[] ConstructImageInformation(XmlDocument fileNameMap)
	{
		ImageInfo[] array = new ImageInfo[Enum.GetValues(typeof(ServerFile)).Length];
		XmlNodeList xmlNodeList = fileNameMap.SelectNodes("/fileNameMap/serverFiles/fileName");
		foreach (XmlNode item in xmlNodeList)
		{
			int num = (int)Enum.Parse(typeof(ServerFile), item.Attributes["id"].Value);
			XmlAttribute xmlAttribute = item.Attributes["xOffset"];
			XmlAttribute xmlAttribute2 = item.Attributes["yOffset"];
			XmlAttribute xmlAttribute3 = item.Attributes["width"];
			XmlAttribute xmlAttribute4 = item.Attributes["height"];
			if (xmlAttribute != null && xmlAttribute3 != null && xmlAttribute4 != null && xmlAttribute2 != null)
			{
				ref ImageInfo reference = ref array[num];
				reference = new ImageInfo(int.Parse(xmlAttribute.Value, CultureInfo.InvariantCulture), int.Parse(xmlAttribute2.Value, CultureInfo.InvariantCulture), int.Parse(xmlAttribute3.Value, CultureInfo.InvariantCulture), int.Parse(xmlAttribute4.Value, CultureInfo.InvariantCulture));
			}
		}
		return array;
	}

	private static FileLocation[] GetFileLocations<FileEnumType>(XmlDocument fileNameMap, string mapSectionName)
	{
		FileLocation[] array = new FileLocation[Enum.GetValues(typeof(FileEnumType)).Length];
		XmlNodeList xmlNodeList = fileNameMap.SelectNodes(string.Format(CultureInfo.InvariantCulture, "/fileNameMap/{0}/fileName", new object[1] { mapSectionName }));
		foreach (XmlNode item in xmlNodeList)
		{
			int num = (int)Enum.Parse(typeof(FileEnumType), item.Attributes["id"].Value);
			XmlAttribute xmlAttribute = item.Attributes["location"];
			array[num].FileName = item.InnerText;
			if (xmlAttribute != null && xmlAttribute.Value.Equals("images", StringComparison.Ordinal))
			{
				array[num].SubFolder = SubFolder.Images;
			}
			else if (xmlAttribute != null && xmlAttribute.Value.Equals("localizedImageCluster", StringComparison.Ordinal))
			{
				array[num].SubFolder = SubFolder.LocalizedImages;
			}
			else
			{
				array[num].SubFolder = SubFolder.Inc;
			}
			XmlAttribute xmlAttribute2 = item.Attributes["addRevision"];
			if (xmlAttribute2 != null && xmlAttribute2.Value.Equals("false", StringComparison.Ordinal))
			{
				array[num].AddRevision = false;
			}
			else
			{
				array[num].AddRevision = true;
			}
			XmlAttribute xmlAttribute3 = item.Attributes["compatibilityLevel"];
			if (xmlAttribute3 != null)
			{
				array[num].CompatibilityLevel = int.Parse(xmlAttribute3.Value, CultureInfo.InvariantCulture);
			}
			else
			{
				array[num].CompatibilityLevel = 0;
			}
		}
		return array;
	}

	private static string[] ConstructServerFilePaths(XmlDocument fileNameMap)
	{
		string mapSectionName = "serverFiles";
		FileLocation[] fileLocations = GetFileLocations<ServerFile>(fileNameMap, mapSectionName);
		string[] array = new string[fileLocations.Length];
		for (int i = 0; i < array.Length; i++)
		{
			string text;
			if (i == 0)
			{
				text = "/UnknownFile";
			}
			else if (fileLocations[i].HasStaticPaths)
			{
				if (fileLocations[i].AddRevision)
				{
					string physicalPath = fileLocations[i].PhysicalPath;
					string fileHash = GetFileHash(physicalPath);
					text = fileLocations[i].RuntimePath + "?rev=" + fileHash;
				}
				else
				{
					text = fileLocations[i].RuntimePath;
				}
			}
			else
			{
				text = "localizedImageCluster";
			}
			array[i] = text;
		}
		return array;
	}

	private static string GetIpfsLayoutsLocalizedSubFolderPhysicalPath(string fileName)
	{
		return SPUtility.GetVersionedGenericSetupPath("template\\layouts", SPUtility.ContextCompatibilityLevel) + "\\" + "inc\\{0}" + "\\" + fileName;
	}

	private static string GetFileHash(string physicalFilePath)
	{
		byte[] hash = null;
		SecurityContext.RunAsProcess(delegate
		{
			using FileStream inputStream = new FileStream(physicalFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
			SHA512 sHA = new SHA512Managed();
			hash = sHA.ComputeHash(inputStream);
		});
		return SPHttpUtility.UrlKeyValueEncode(Convert.ToBase64String(hash));
	}

	private static string[] ConstructConverterGeneratedFileNames()
	{
		string[] array = new string[Enum.GetValues(typeof(ConverterGeneratedFile)).Length];
		array[0] = "UnknownFile";
		array[1] = "View.js";
		array[2] = "View.css";
		return array;
	}

	internal static string GetFilePath(ServerFile file, bool includeLayouts = true)
	{
		if (ServerFilePaths[(int)file].Equals("localizedImageCluster", StringComparison.Ordinal))
		{
			return GetFilePath(LocalizedServerFile.ImageCluster);
		}
		if (includeLayouts)
		{
			return SiteAndWebCache.Fetch().EnsureLayoutsRoot() + ServerFilePaths[(int)file];
		}
		return ServerFilePaths[(int)file];
	}

	internal static string GetImageXOffset(ServerFile file)
	{
		return ImageInformation[(int)file].XOffset + "px";
	}

	internal static string GetImageRightXOffset(ServerFile file)
	{
		return ImageInformation[(int)file].XOffset + ImageInformation[(int)file].Width + "px";
	}

	internal static string GetImageYOffset(ServerFile file)
	{
		return ImageInformation[(int)file].YOffset + "px";
	}

	internal static string GetImageBottomYOffset(ServerFile file)
	{
		return ImageInformation[(int)file].YOffset + ImageInformation[(int)file].Height + "px";
	}

	internal static string GetImageWidth(ServerFile file)
	{
		return ImageInformation[(int)file].Width + "px";
	}

	internal static string GetImageHeight(ServerFile file)
	{
		return ImageInformation[(int)file].Height + "px";
	}

	internal static string GetFilePath(LocalizedServerFile file)
	{
		LocalizedServerFilePath localizedServerFilePath = LocalizedServerFilePaths[(int)file];
		string text = SiteAndWebCache.Fetch().EnsureLayoutsRoot();
		string text2 = text + localizedServerFilePath.neutralPath;
		string format = text + localizedServerFilePath.localizedPath;
		bool flag = text2 != null;
		string text3 = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.LocalizedLayoutsSubfolderName);
		if (flag && text3 == "1033")
		{
			return text2;
		}
		string text4 = string.Format(CultureInfo.InvariantCulture, format, new object[1] { text3 });
		string physicalPath = string.Format(CultureInfo.InvariantCulture, localizedServerFilePath.physicalLocalizedPath, new object[1] { text3 });
		if (localizedServerFilePath.useFileHash)
		{
			string hash = GetHash(text4, physicalPath, text);
			return text4 + "?rev=" + hash;
		}
		return text4;
	}

	internal static string GetLocalFilePath(LocalizedServerFile file)
	{
		string text = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.LocalizedLayoutsSubfolderName);
		if (text == "1033")
		{
			return LocalizedServerFilePaths[(int)file].physicalNeutralPath;
		}
		return string.Format(CultureInfo.InvariantCulture, LocalizedServerFilePaths[(int)file].physicalLocalizedPath, new object[1] { text });
	}

	private static string GetHash(string urlPath, string physicalPath, string wssLayoutsRoot)
	{
		lock (lockOject)
		{
			if (!serverFilePathsWithHash.TryGetValue(urlPath, out var value))
			{
				value = GetFileHash(physicalPath);
				serverFilePathsWithHash.Add(urlPath, value);
			}
			return value;
		}
	}

	internal static ConverterGeneratedFile ParseConverterGeneratedFile(string fileName)
	{
		for (int i = 1; i < ConverterGeneratedFileNames.Length; i++)
		{
			if (i != 0 && string.Equals(fileName, ConverterGeneratedFileNames[i], StringComparison.OrdinalIgnoreCase))
			{
				return (ConverterGeneratedFile)i;
			}
		}
		return ConverterGeneratedFile.UnknownFile;
	}

	internal static string GetConverterGeneratedFilePath(ConverterGeneratedFile file, Document document)
	{
		return GetConverterGeneratedFilePath(ResourcePage(document.ContextSite), document.Solution.Information.SolutionId.ClientSideId, document.CurrentView.GetPositionInViewsCollection(), document.Browser.Name, file);
	}

	internal static string GetConverterGeneratedFilePath(string resourcePage, string clientSideId, int view, string browserName, ConverterGeneratedFile file)
	{
		string text = "1";
		return string.Format(CultureInfo.InvariantCulture, "{0}?solutionId={1}&view={2}&browser={3}&viewFile={4}&version={5}", resourcePage, clientSideId, view, browserName, SPHttpUtility.UrlKeyValueEncode(ConverterGeneratedFileNames[(int)file]), SPHttpUtility.UrlKeyValueEncode(text));
	}

	internal static string GetSolutionFilePath(string file, Document document)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}?solutionId={1}&solutionFile={2}", new object[3]
		{
			ResourcePage(document.ContextSite),
			document.Solution.Information.SolutionId.ClientSideId,
			SPHttpUtility.UrlKeyValueEncode(file)
		});
	}

	internal static string GetCultureInfoFilePath(int lcid)
	{
		return string.Format(CultureInfo.InvariantCulture, SiteAndWebCache.Fetch().EnsureCultureInfoTemplate(), new object[2] { lcid, "1" });
	}

	internal static string GetCultureInvariantDataFilePath(Browser browser)
	{
		return string.Format(CultureInfo.InvariantCulture, SiteAndWebCache.Fetch().EnsureCultureInvariantDataTemplate(), new object[2] { browser.Name, "1" });
	}

	internal static void SerializeToBinaryWriter(EnhancedBinaryWriter writer)
	{
		writer.WriteArray(ServerFilePaths);
		writer.WriteObjectArray(LocalizedServerFilePaths);
		writer.WriteArray(ConverterGeneratedFileNames);
		writer.WriteObjectArray(ImageInformation);
		writer.WriteMap(serverFilePathsWithHash);
	}

	internal static void DeserializeFromBinaryReader(EnhancedBinaryReader reader)
	{
		ServerFilePaths = reader.ReadStringArray();
		LocalizedServerFilePaths = reader.ReadObjectArray(delegate(EnhancedBinaryReader innerReader, out LocalizedServerFilePath item)
		{
			item = new LocalizedServerFilePath(innerReader);
		});
		ConverterGeneratedFileNames = reader.ReadStringArray();
		ImageInformation = reader.ReadObjectArray(delegate(EnhancedBinaryReader innerReader, out ImageInfo item)
		{
			item = new ImageInfo(innerReader);
		});
		serverFilePathsWithHash.Clear();
		reader.ReadMap(serverFilePathsWithHash);
	}
}
