using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal sealed class VirtualServerWebPartDataProvider
{
	private static SPVolatileCache<string, Hashtable> __serverTable = new SPVolatileCache<string, Hashtable>();

	private SPWeb _web;

	private string _virtualRootPath;

	private Hashtable _cultureWebPartList;

	private string LibraryPath
	{
		get
		{
			if (Web == null)
			{
				throw new InvalidOperationException();
			}
			return VirtualRootPath + "\\wpcatalog";
		}
	}

	private string VirtualRootPath
	{
		get
		{
			if (Web == null)
			{
				throw new InvalidOperationException();
			}
			if (_virtualRootPath == null)
			{
				_virtualRootPath = SPAssemblyLoader.FindWebApplicationPath(Web.Site).ToLower(CultureInfo.InvariantCulture);
			}
			return _virtualRootPath;
		}
	}

	private SPWeb Web
	{
		get
		{
			return _web;
		}
		set
		{
			_web = value;
		}
	}

	internal Hashtable ServerResultTable
	{
		get
		{
			if (Web == null)
			{
				throw new InvalidOperationException();
			}
			return __serverTable[VirtualRootPath];
		}
	}

	internal Hashtable WebpartListForWebCulture
	{
		get
		{
			if (_cultureWebPartList == null)
			{
				if (Web == null)
				{
					throw new InvalidOperationException();
				}
				CultureInfo cultureInfo = new CultureInfo((int)Web.Language);
				Hashtable hashtable = new Hashtable();
				if (ServerResultTable != null)
				{
					foreach (WebPartData value in ServerResultTable.Values)
					{
						if (value.Culture.Equals(cultureInfo))
						{
							hashtable[value.FileName] = value;
						}
						else if (hashtable.ContainsKey(value.FileName))
						{
							WebPartData webPartData2 = (WebPartData)hashtable[value.FileName];
							if (!webPartData2.Culture.Equals(cultureInfo) && IsAncestorCulture(webPartData2.Culture, value.Culture) && IsAncestorCulture(value.Culture, cultureInfo))
							{
								hashtable[value.FileName] = value;
							}
						}
						else if (IsAncestorCulture(value.Culture, cultureInfo))
						{
							hashtable[value.FileName] = value;
						}
					}
				}
				_cultureWebPartList = hashtable;
			}
			return _cultureWebPartList;
		}
	}

	internal VirtualServerWebPartDataProvider(SPWeb web)
	{
		Web = web;
		if (__serverTable.ContainsKey(VirtualRootPath))
		{
			return;
		}
		try
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					if (Directory.Exists(LibraryPath))
					{
						__serverTable[VirtualRootPath] = CreateResultTable(LibraryPath);
						StartMonitoring(LibraryPath);
					}
				}
			}
			catch (Exception)
			{
				throw;
			}
		}
		catch
		{
			__serverTable.Remove(VirtualRootPath);
		}
	}

	private static Hashtable CreateResultTable(string path)
	{
		Hashtable hashtable = new Hashtable();
		if (Directory.Exists(path))
		{
			CreateEntriesForDirectory(path, hashtable);
			string[] directories = Directory.GetDirectories(path);
			if (directories != null && directories.Length > 0)
			{
				string[] array = directories;
				foreach (string path2 in array)
				{
					CreateEntriesForDirectory(path2, hashtable);
				}
			}
		}
		return hashtable;
	}

	private static void CreateEntriesForDirectory(string path, Hashtable resultTable)
	{
		CreateEntriesForFiles(path, "*.dwp", resultTable);
		CreateEntriesForFiles(path, "*.webpart", resultTable);
	}

	private static void CreateEntriesForFiles(string path, string searchPattern, Hashtable resultTable)
	{
		try
		{
			string[] files = Directory.GetFiles(path, searchPattern);
			if (files != null && files.Length > 0)
			{
				string[] array = files;
				foreach (string filePath in array)
				{
					WebPartData webPartData = WebPartData.InitWebPartDataFromFile(filePath);
					FillEntryForFile(webPartData);
					resultTable[webPartData.FilePath] = webPartData;
				}
			}
		}
		catch
		{
		}
	}

	private static void FillEntryForFile(WebPartData webPartData)
	{
		if (webPartData.FilePath == null || webPartData.FilePath.Length == 0)
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlTextReader xmlTextReader = null;
		SecurityContext secCon = SecurityContext.RevertToSelf();
		bool isSecurityContextDisposed = false;
		try
		{
			xmlTextReader = new XmlTextReader(webPartData.FilePath);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.None;
			xmlTextReader.MoveToContent();
			xmlDocument.Load(xmlTextReader);
			if (webPartData.FilePath.EndsWith(".webpart"))
			{
				XmlNodeList elementsByTagName = xmlDocument.GetElementsByTagName("property", "http://schemas.microsoft.com/WebPart/v3");
				foreach (XmlNode item in elementsByTagName)
				{
					if (item.LastChild != null)
					{
						switch (item.Attributes["name"].Value)
						{
						case "Title":
							webPartData.Title = item.LastChild.Value;
							break;
						case "Description":
							webPartData.Description = item.LastChild.Value;
							break;
						case "CatalogIconImageUrl":
							webPartData.PartImageLink = item.LastChild.Value;
							break;
						}
					}
				}
				elementsByTagName = xmlDocument.GetElementsByTagName("type", "http://schemas.microsoft.com/WebPart/v3");
				if (elementsByTagName != null && elementsByTagName.Count == 1)
				{
					string value = elementsByTagName[0].Attributes["name"].Value;
					if (value != null)
					{
						int num = value.IndexOf(',');
						if (num > -1)
						{
							webPartData.Assembly = value.Substring(num + 1);
							webPartData.TypeName = value.Substring(0, num);
						}
					}
				}
			}
			else
			{
				XmlNodeList elementsByTagName2 = xmlDocument.GetElementsByTagName("Title", "http://schemas.microsoft.com/WebPart/v2");
				if (elementsByTagName2 != null && elementsByTagName2.Count == 1 && elementsByTagName2[0].LastChild != null)
				{
					webPartData.Title = elementsByTagName2[0].LastChild.Value;
				}
				else
				{
					webPartData.Title = string.Empty;
				}
				elementsByTagName2 = xmlDocument.GetElementsByTagName("Description", "http://schemas.microsoft.com/WebPart/v2");
				if (elementsByTagName2 != null && elementsByTagName2.Count == 1 && elementsByTagName2[0].LastChild != null)
				{
					webPartData.Description = elementsByTagName2[0].LastChild.Value;
				}
				else
				{
					webPartData.Description = string.Empty;
				}
				elementsByTagName2 = xmlDocument.GetElementsByTagName("PartImageLarge", "http://schemas.microsoft.com/WebPart/v2");
				if (elementsByTagName2 != null && elementsByTagName2.Count == 1 && elementsByTagName2[0].LastChild != null)
				{
					webPartData.PartImageLink = elementsByTagName2[0].LastChild.Value;
				}
				else
				{
					webPartData.PartImageLink = string.Empty;
				}
				elementsByTagName2 = xmlDocument.GetElementsByTagName("Assembly", "http://schemas.microsoft.com/WebPart/v2");
				if (elementsByTagName2 != null && elementsByTagName2.Count == 1 && elementsByTagName2[0].LastChild != null)
				{
					webPartData.Assembly = elementsByTagName2[0].LastChild.Value;
				}
				else
				{
					webPartData.Assembly = string.Empty;
				}
				elementsByTagName2 = xmlDocument.GetElementsByTagName("TypeName", "http://schemas.microsoft.com/WebPart/v2");
				if (elementsByTagName2 != null && elementsByTagName2.Count == 1 && elementsByTagName2[0].LastChild != null)
				{
					webPartData.TypeName = elementsByTagName2[0].LastChild.Value;
				}
				else
				{
					webPartData.TypeName = string.Empty;
				}
			}
			webPartData.PartImageLink = Utility.ReplaceClassResourcePathTokens(webPartData.PartImageLink, webPartData.Assembly, webPartData.TypeName);
		}
		catch
		{
		}
		finally
		{
			DisposeSecurityContext(secCon, ref isSecurityContextDisposed);
			if (xmlTextReader != null && xmlTextReader.ReadState != ReadState.Closed)
			{
				xmlTextReader.Close();
			}
		}
	}

	private static void DisposeSecurityContext(SecurityContext secCon, ref bool isSecurityContextDisposed)
	{
		if (secCon != null && !isSecurityContextDisposed)
		{
			isSecurityContextDisposed = true;
			secCon.Dispose();
		}
	}

	private static void StartMonitoring(string path)
	{
		using (FileSystemWatcher fileSystemWatcher = new FileSystemWatcher())
		{
			fileSystemWatcher.Path = path;
			fileSystemWatcher.IncludeSubdirectories = true;
			fileSystemWatcher.Filter = "*.dwp";
			fileSystemWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
			fileSystemWatcher.Changed += OnFileChanged;
			fileSystemWatcher.Renamed += OnFileRenamed;
			fileSystemWatcher.Created += OnFileCreated;
			fileSystemWatcher.Deleted += OnFileDeleted;
			fileSystemWatcher.Error += OnFileOrDirectoryError;
			fileSystemWatcher.EnableRaisingEvents = true;
		}
		using (FileSystemWatcher fileSystemWatcher2 = new FileSystemWatcher())
		{
			fileSystemWatcher2.Path = path;
			fileSystemWatcher2.IncludeSubdirectories = true;
			fileSystemWatcher2.Filter = "*.webpart";
			fileSystemWatcher2.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
			fileSystemWatcher2.Changed += OnFileChanged;
			fileSystemWatcher2.Renamed += OnFileRenamed;
			fileSystemWatcher2.Created += OnFileCreated;
			fileSystemWatcher2.Deleted += OnFileDeleted;
			fileSystemWatcher2.Error += OnFileOrDirectoryError;
			fileSystemWatcher2.EnableRaisingEvents = true;
		}
		using FileSystemWatcher fileSystemWatcher3 = new FileSystemWatcher();
		fileSystemWatcher3.Path = path;
		fileSystemWatcher3.IncludeSubdirectories = true;
		fileSystemWatcher3.Filter = "";
		fileSystemWatcher3.NotifyFilter = NotifyFilters.DirectoryName;
		fileSystemWatcher3.Renamed += OnDirectoryRenamed;
		fileSystemWatcher3.Created += OnDirectoryCreated;
		fileSystemWatcher3.Deleted += OnDirectoryDeleted;
		fileSystemWatcher3.Error += OnFileOrDirectoryError;
		fileSystemWatcher3.EnableRaisingEvents = true;
	}

	private static void OnFileChanged(object sender, FileSystemEventArgs e)
	{
		string text = e.FullPath.ToLower(CultureInfo.InvariantCulture);
		Hashtable hashtable = __serverTable[VrPathForDwp(text)];
		if (hashtable.ContainsKey(text))
		{
			try
			{
				WebPartData webPartData = (WebPartData)hashtable[text];
				FillEntryForFile(webPartData);
			}
			catch
			{
				hashtable.Remove(text);
			}
		}
	}

	private static void OnFileRenamed(object sender, RenamedEventArgs e)
	{
		string text = e.FullPath.ToLower(CultureInfo.InvariantCulture);
		string key = e.OldFullPath.ToLower(CultureInfo.InvariantCulture);
		Hashtable hashtable = __serverTable[VrPathForDwp(text)];
		WebPartData webPartData = (WebPartData)hashtable[key];
		if (webPartData != null)
		{
			webPartData.FilePath = text;
			hashtable.Remove(key);
			hashtable.Add(text, webPartData);
			return;
		}
		try
		{
			webPartData = WebPartData.InitWebPartDataFromFile(text);
			FillEntryForFile(webPartData);
			hashtable[text] = webPartData;
		}
		catch
		{
			hashtable.Remove(text);
		}
	}

	private static void OnFileCreated(object sender, FileSystemEventArgs e)
	{
		string text = e.FullPath.ToLower(CultureInfo.InvariantCulture);
		Hashtable hashtable = __serverTable[VrPathForDwp(text)];
		try
		{
			WebPartData webPartData = WebPartData.InitWebPartDataFromFile(text);
			FillEntryForFile(webPartData);
			hashtable[text] = webPartData;
		}
		catch
		{
		}
	}

	private static void OnFileDeleted(object sender, FileSystemEventArgs e)
	{
		string text = e.FullPath.ToLower(CultureInfo.InvariantCulture);
		Hashtable hashtable = __serverTable[VrPathForDwp(text)];
		int num = text.LastIndexOf('\\');
		if (num > 0)
		{
			string text2 = text.Substring(0, num);
			Hashtable hashtable2 = new Hashtable();
			CreateEntriesForDirectory(text2, hashtable2);
			ArrayList arrayList = new ArrayList();
			foreach (string key3 in hashtable.Keys)
			{
				if (key3.StartsWith(text2))
				{
					string text4 = key3.Substring(text2.Length + 1);
					if (text4.IndexOf('\\') < 0)
					{
						arrayList.Add(key3);
					}
				}
			}
			foreach (string item in arrayList)
			{
				hashtable.Remove(item);
			}
			{
				foreach (string key4 in hashtable2.Keys)
				{
					hashtable.Add(key4, hashtable2[key4]);
				}
				return;
			}
		}
		hashtable.Remove(text);
	}

	private static void OnFileOrDirectoryError(object sender, ErrorEventArgs e)
	{
		__serverTable = null;
	}

	private static void OnDirectoryRenamed(object sender, RenamedEventArgs e)
	{
		string text = e.FullPath.ToLower(CultureInfo.InvariantCulture) + "\\";
		string text2 = e.OldFullPath.ToLower(CultureInfo.InvariantCulture) + "\\";
		Hashtable hashtable = __serverTable[VrPathForDwp(text)];
		WebPartData webPartData = null;
		ArrayList arrayList = new ArrayList();
		foreach (string key in hashtable.Keys)
		{
			if (key.StartsWith(text2))
			{
				arrayList.Add(key);
			}
		}
		for (int i = 0; i < arrayList.Count; i++)
		{
			webPartData = (WebPartData)hashtable[arrayList[i]];
			webPartData.FilePath = ((string)arrayList[i]).Replace(text2, text);
			hashtable.Remove(arrayList[i]);
			hashtable.Add(webPartData.FilePath, webPartData);
		}
	}

	private static void OnDirectoryCreated(object sender, FileSystemEventArgs e)
	{
		string text = e.FullPath.ToLower(CultureInfo.InvariantCulture);
		Hashtable resultTable = __serverTable[VrPathForDwp(text)];
		CreateEntriesForDirectory(text, resultTable);
	}

	private static void OnDirectoryDeleted(object sender, FileSystemEventArgs e)
	{
		string text = e.FullPath.ToLower(CultureInfo.InvariantCulture) + "\\";
		Hashtable hashtable = __serverTable[VrPathForDwp(text)];
		ArrayList arrayList = new ArrayList();
		foreach (string key in hashtable.Keys)
		{
			if (key.StartsWith(text))
			{
				arrayList.Add(key);
			}
		}
		for (int i = 0; i < arrayList.Count; i++)
		{
			hashtable.Remove(arrayList[i]);
		}
	}

	private static string VrPathForDwp(string dwpPath)
	{
		if (dwpPath == null || dwpPath.Length == 0)
		{
			return null;
		}
		int num = dwpPath.LastIndexOf("\\wpcatalog");
		if (num == -1)
		{
			return null;
		}
		return dwpPath.Substring(0, num).ToLower(CultureInfo.InvariantCulture);
	}

	private bool IsAncestorCulture(CultureInfo ancestor, CultureInfo descendant)
	{
		if (ancestor.Equals(CultureInfo.InvariantCulture))
		{
			return true;
		}
		CultureInfo parent = descendant.Parent;
		while (parent != null && !parent.Equals(CultureInfo.InvariantCulture))
		{
			if (ancestor.Equals(parent))
			{
				return true;
			}
			parent = parent.Parent;
		}
		return false;
	}
}
