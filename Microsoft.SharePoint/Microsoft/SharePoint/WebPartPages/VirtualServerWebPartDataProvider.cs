using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002ED1 RID: 11985
	internal sealed class VirtualServerWebPartDataProvider
	{
		// Token: 0x170095EE RID: 38382
		// (get) Token: 0x0601CFB1 RID: 118705 RVA: 0x009E9FA8 File Offset: 0x009E81A8
		private string LibraryPath
		{
			get
			{
				if (this.Web == null)
				{
					throw new InvalidOperationException();
				}
				return this.VirtualRootPath + "\\wpcatalog";
			}
		}

		// Token: 0x170095EF RID: 38383
		// (get) Token: 0x0601CFB2 RID: 118706 RVA: 0x009E9FC8 File Offset: 0x009E81C8
		private string VirtualRootPath
		{
			get
			{
				if (this.Web == null)
				{
					throw new InvalidOperationException();
				}
				if (this._virtualRootPath == null)
				{
					this._virtualRootPath = SPAssemblyLoader.FindWebApplicationPath(this.Web.Site).ToLower(CultureInfo.InvariantCulture);
				}
				return this._virtualRootPath;
			}
		}

		// Token: 0x170095F0 RID: 38384
		// (get) Token: 0x0601CFB3 RID: 118707 RVA: 0x009EA006 File Offset: 0x009E8206
		// (set) Token: 0x0601CFB4 RID: 118708 RVA: 0x009EA00E File Offset: 0x009E820E
		private SPWeb Web
		{
			get
			{
				return this._web;
			}
			set
			{
				this._web = value;
			}
		}

		// Token: 0x170095F1 RID: 38385
		// (get) Token: 0x0601CFB5 RID: 118709 RVA: 0x009EA017 File Offset: 0x009E8217
		internal Hashtable ServerResultTable
		{
			get
			{
				if (this.Web == null)
				{
					throw new InvalidOperationException();
				}
				return VirtualServerWebPartDataProvider.__serverTable[this.VirtualRootPath];
			}
		}

		// Token: 0x170095F2 RID: 38386
		// (get) Token: 0x0601CFB6 RID: 118710 RVA: 0x009EA038 File Offset: 0x009E8238
		internal Hashtable WebpartListForWebCulture
		{
			get
			{
				if (this._cultureWebPartList == null)
				{
					if (this.Web == null)
					{
						throw new InvalidOperationException();
					}
					CultureInfo cultureInfo = new CultureInfo((int)this.Web.Language);
					Hashtable hashtable = new Hashtable();
					if (this.ServerResultTable != null)
					{
						foreach (object obj in this.ServerResultTable.Values)
						{
							WebPartData webPartData = (WebPartData)obj;
							if (webPartData.Culture.Equals(cultureInfo))
							{
								hashtable[webPartData.FileName] = webPartData;
							}
							else if (hashtable.ContainsKey(webPartData.FileName))
							{
								WebPartData webPartData2 = (WebPartData)hashtable[webPartData.FileName];
								if (!webPartData2.Culture.Equals(cultureInfo) && this.IsAncestorCulture(webPartData2.Culture, webPartData.Culture) && this.IsAncestorCulture(webPartData.Culture, cultureInfo))
								{
									hashtable[webPartData.FileName] = webPartData;
								}
							}
							else if (this.IsAncestorCulture(webPartData.Culture, cultureInfo))
							{
								hashtable[webPartData.FileName] = webPartData;
							}
						}
					}
					this._cultureWebPartList = hashtable;
				}
				return this._cultureWebPartList;
			}
		}

		// Token: 0x0601CFB7 RID: 118711 RVA: 0x009EA180 File Offset: 0x009E8380
		internal VirtualServerWebPartDataProvider(SPWeb web)
		{
			this.Web = web;
			if (!VirtualServerWebPartDataProvider.__serverTable.ContainsKey(this.VirtualRootPath))
			{
				try
				{
					try
					{
						using (SecurityContext.RevertToSelf())
						{
							if (Directory.Exists(this.LibraryPath))
							{
								VirtualServerWebPartDataProvider.__serverTable[this.VirtualRootPath] = VirtualServerWebPartDataProvider.CreateResultTable(this.LibraryPath);
								VirtualServerWebPartDataProvider.StartMonitoring(this.LibraryPath);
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
					VirtualServerWebPartDataProvider.__serverTable.Remove(this.VirtualRootPath);
				}
			}
		}

		// Token: 0x0601CFB8 RID: 118712 RVA: 0x009EA234 File Offset: 0x009E8434
		private static Hashtable CreateResultTable(string path)
		{
			Hashtable hashtable = new Hashtable();
			if (Directory.Exists(path))
			{
				VirtualServerWebPartDataProvider.CreateEntriesForDirectory(path, hashtable);
				string[] directories = Directory.GetDirectories(path);
				if (directories != null && directories.Length > 0)
				{
					foreach (string text in directories)
					{
						VirtualServerWebPartDataProvider.CreateEntriesForDirectory(text, hashtable);
					}
				}
			}
			return hashtable;
		}

		// Token: 0x0601CFB9 RID: 118713 RVA: 0x009EA287 File Offset: 0x009E8487
		private static void CreateEntriesForDirectory(string path, Hashtable resultTable)
		{
			VirtualServerWebPartDataProvider.CreateEntriesForFiles(path, "*.dwp", resultTable);
			VirtualServerWebPartDataProvider.CreateEntriesForFiles(path, "*.webpart", resultTable);
		}

		// Token: 0x0601CFBA RID: 118714 RVA: 0x009EA2A4 File Offset: 0x009E84A4
		private static void CreateEntriesForFiles(string path, string searchPattern, Hashtable resultTable)
		{
			try
			{
				string[] files = Directory.GetFiles(path, searchPattern);
				if (files != null && files.Length > 0)
				{
					foreach (string text in files)
					{
						WebPartData webPartData = WebPartData.InitWebPartDataFromFile(text);
						VirtualServerWebPartDataProvider.FillEntryForFile(webPartData);
						resultTable[webPartData.FilePath] = webPartData;
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0601CFBB RID: 118715 RVA: 0x009EA30C File Offset: 0x009E850C
		private static void FillEntryForFile(WebPartData webPartData)
		{
			if (webPartData.FilePath == null || webPartData.FilePath.Length == 0)
			{
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			XmlTextReader xmlTextReader = null;
			SecurityContext securityContext = SecurityContext.RevertToSelf();
			bool flag = false;
			try
			{
				xmlTextReader = new XmlTextReader(webPartData.FilePath);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlTextReader.WhitespaceHandling = WhitespaceHandling.None;
				xmlTextReader.MoveToContent();
				xmlDocument.Load(xmlTextReader);
				if (webPartData.FilePath.EndsWith(".webpart"))
				{
					XmlNodeList xmlNodeList = xmlDocument.GetElementsByTagName("property", "http://schemas.microsoft.com/WebPart/v3");
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						string value;
						if (xmlNode.LastChild != null && (value = xmlNode.Attributes["name"].Value) != null)
						{
							if (!(value == "Title"))
							{
								if (!(value == "Description"))
								{
									if (value == "CatalogIconImageUrl")
									{
										webPartData.PartImageLink = xmlNode.LastChild.Value;
									}
								}
								else
								{
									webPartData.Description = xmlNode.LastChild.Value;
								}
							}
							else
							{
								webPartData.Title = xmlNode.LastChild.Value;
							}
						}
					}
					xmlNodeList = xmlDocument.GetElementsByTagName("type", "http://schemas.microsoft.com/WebPart/v3");
					if (xmlNodeList != null && xmlNodeList.Count == 1)
					{
						string value2 = xmlNodeList[0].Attributes["name"].Value;
						if (value2 != null)
						{
							int num = value2.IndexOf(',');
							if (num > -1)
							{
								webPartData.Assembly = value2.Substring(num + 1);
								webPartData.TypeName = value2.Substring(0, num);
							}
						}
					}
				}
				else
				{
					XmlNodeList xmlNodeList2 = xmlDocument.GetElementsByTagName("Title", "http://schemas.microsoft.com/WebPart/v2");
					if (xmlNodeList2 != null && xmlNodeList2.Count == 1 && xmlNodeList2[0].LastChild != null)
					{
						webPartData.Title = xmlNodeList2[0].LastChild.Value;
					}
					else
					{
						webPartData.Title = string.Empty;
					}
					xmlNodeList2 = xmlDocument.GetElementsByTagName("Description", "http://schemas.microsoft.com/WebPart/v2");
					if (xmlNodeList2 != null && xmlNodeList2.Count == 1 && xmlNodeList2[0].LastChild != null)
					{
						webPartData.Description = xmlNodeList2[0].LastChild.Value;
					}
					else
					{
						webPartData.Description = string.Empty;
					}
					xmlNodeList2 = xmlDocument.GetElementsByTagName("PartImageLarge", "http://schemas.microsoft.com/WebPart/v2");
					if (xmlNodeList2 != null && xmlNodeList2.Count == 1 && xmlNodeList2[0].LastChild != null)
					{
						webPartData.PartImageLink = xmlNodeList2[0].LastChild.Value;
					}
					else
					{
						webPartData.PartImageLink = string.Empty;
					}
					xmlNodeList2 = xmlDocument.GetElementsByTagName("Assembly", "http://schemas.microsoft.com/WebPart/v2");
					if (xmlNodeList2 != null && xmlNodeList2.Count == 1 && xmlNodeList2[0].LastChild != null)
					{
						webPartData.Assembly = xmlNodeList2[0].LastChild.Value;
					}
					else
					{
						webPartData.Assembly = string.Empty;
					}
					xmlNodeList2 = xmlDocument.GetElementsByTagName("TypeName", "http://schemas.microsoft.com/WebPart/v2");
					if (xmlNodeList2 != null && xmlNodeList2.Count == 1 && xmlNodeList2[0].LastChild != null)
					{
						webPartData.TypeName = xmlNodeList2[0].LastChild.Value;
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
				VirtualServerWebPartDataProvider.DisposeSecurityContext(securityContext, ref flag);
				if (xmlTextReader != null && xmlTextReader.ReadState != ReadState.Closed)
				{
					xmlTextReader.Close();
				}
			}
		}

		// Token: 0x0601CFBC RID: 118716 RVA: 0x009EA710 File Offset: 0x009E8910
		private static void DisposeSecurityContext(SecurityContext secCon, ref bool isSecurityContextDisposed)
		{
			if (secCon != null && !isSecurityContextDisposed)
			{
				isSecurityContextDisposed = true;
				secCon.Dispose();
			}
		}

		// Token: 0x0601CFBD RID: 118717 RVA: 0x009EA724 File Offset: 0x009E8924
		private static void StartMonitoring(string path)
		{
			using (FileSystemWatcher fileSystemWatcher = new FileSystemWatcher())
			{
				fileSystemWatcher.Path = path;
				fileSystemWatcher.IncludeSubdirectories = true;
				fileSystemWatcher.Filter = "*.dwp";
				fileSystemWatcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
				fileSystemWatcher.Changed += VirtualServerWebPartDataProvider.OnFileChanged;
				fileSystemWatcher.Renamed += VirtualServerWebPartDataProvider.OnFileRenamed;
				fileSystemWatcher.Created += VirtualServerWebPartDataProvider.OnFileCreated;
				fileSystemWatcher.Deleted += VirtualServerWebPartDataProvider.OnFileDeleted;
				fileSystemWatcher.Error += VirtualServerWebPartDataProvider.OnFileOrDirectoryError;
				fileSystemWatcher.EnableRaisingEvents = true;
			}
			using (FileSystemWatcher fileSystemWatcher2 = new FileSystemWatcher())
			{
				fileSystemWatcher2.Path = path;
				fileSystemWatcher2.IncludeSubdirectories = true;
				fileSystemWatcher2.Filter = "*.webpart";
				fileSystemWatcher2.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
				fileSystemWatcher2.Changed += VirtualServerWebPartDataProvider.OnFileChanged;
				fileSystemWatcher2.Renamed += VirtualServerWebPartDataProvider.OnFileRenamed;
				fileSystemWatcher2.Created += VirtualServerWebPartDataProvider.OnFileCreated;
				fileSystemWatcher2.Deleted += VirtualServerWebPartDataProvider.OnFileDeleted;
				fileSystemWatcher2.Error += VirtualServerWebPartDataProvider.OnFileOrDirectoryError;
				fileSystemWatcher2.EnableRaisingEvents = true;
			}
			using (FileSystemWatcher fileSystemWatcher3 = new FileSystemWatcher())
			{
				fileSystemWatcher3.Path = path;
				fileSystemWatcher3.IncludeSubdirectories = true;
				fileSystemWatcher3.Filter = "";
				fileSystemWatcher3.NotifyFilter = NotifyFilters.DirectoryName;
				fileSystemWatcher3.Renamed += VirtualServerWebPartDataProvider.OnDirectoryRenamed;
				fileSystemWatcher3.Created += VirtualServerWebPartDataProvider.OnDirectoryCreated;
				fileSystemWatcher3.Deleted += VirtualServerWebPartDataProvider.OnDirectoryDeleted;
				fileSystemWatcher3.Error += VirtualServerWebPartDataProvider.OnFileOrDirectoryError;
				fileSystemWatcher3.EnableRaisingEvents = true;
			}
		}

		// Token: 0x0601CFBE RID: 118718 RVA: 0x009EA904 File Offset: 0x009E8B04
		private static void OnFileChanged(object sender, FileSystemEventArgs e)
		{
			string text = e.FullPath.ToLower(CultureInfo.InvariantCulture);
			Hashtable hashtable = VirtualServerWebPartDataProvider.__serverTable[VirtualServerWebPartDataProvider.VrPathForDwp(text)];
			if (hashtable.ContainsKey(text))
			{
				try
				{
					WebPartData webPartData = (WebPartData)hashtable[text];
					VirtualServerWebPartDataProvider.FillEntryForFile(webPartData);
				}
				catch
				{
					hashtable.Remove(text);
				}
			}
		}

		// Token: 0x0601CFBF RID: 118719 RVA: 0x009EA96C File Offset: 0x009E8B6C
		private static void OnFileRenamed(object sender, RenamedEventArgs e)
		{
			string text = e.FullPath.ToLower(CultureInfo.InvariantCulture);
			string text2 = e.OldFullPath.ToLower(CultureInfo.InvariantCulture);
			Hashtable hashtable = VirtualServerWebPartDataProvider.__serverTable[VirtualServerWebPartDataProvider.VrPathForDwp(text)];
			WebPartData webPartData = (WebPartData)hashtable[text2];
			if (webPartData != null)
			{
				webPartData.FilePath = text;
				hashtable.Remove(text2);
				hashtable.Add(text, webPartData);
				return;
			}
			try
			{
				webPartData = WebPartData.InitWebPartDataFromFile(text);
				VirtualServerWebPartDataProvider.FillEntryForFile(webPartData);
				hashtable[text] = webPartData;
			}
			catch
			{
				hashtable.Remove(text);
			}
		}

		// Token: 0x0601CFC0 RID: 118720 RVA: 0x009EAA04 File Offset: 0x009E8C04
		private static void OnFileCreated(object sender, FileSystemEventArgs e)
		{
			string text = e.FullPath.ToLower(CultureInfo.InvariantCulture);
			Hashtable hashtable = VirtualServerWebPartDataProvider.__serverTable[VirtualServerWebPartDataProvider.VrPathForDwp(text)];
			try
			{
				WebPartData webPartData = WebPartData.InitWebPartDataFromFile(text);
				VirtualServerWebPartDataProvider.FillEntryForFile(webPartData);
				hashtable[text] = webPartData;
			}
			catch
			{
			}
		}

		// Token: 0x0601CFC1 RID: 118721 RVA: 0x009EAA60 File Offset: 0x009E8C60
		private static void OnFileDeleted(object sender, FileSystemEventArgs e)
		{
			string text = e.FullPath.ToLower(CultureInfo.InvariantCulture);
			Hashtable hashtable = VirtualServerWebPartDataProvider.__serverTable[VirtualServerWebPartDataProvider.VrPathForDwp(text)];
			int num = text.LastIndexOf('\\');
			if (num > 0)
			{
				string text2 = text.Substring(0, num);
				Hashtable hashtable2 = new Hashtable();
				VirtualServerWebPartDataProvider.CreateEntriesForDirectory(text2, hashtable2);
				ArrayList arrayList = new ArrayList();
				foreach (object obj in hashtable.Keys)
				{
					string text3 = (string)obj;
					if (text3.StartsWith(text2))
					{
						string text4 = text3.Substring(text2.Length + 1);
						if (text4.IndexOf('\\') < 0)
						{
							arrayList.Add(text3);
						}
					}
				}
				foreach (object obj2 in arrayList)
				{
					string text5 = (string)obj2;
					hashtable.Remove(text5);
				}
				using (IEnumerator enumerator3 = hashtable2.Keys.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						object obj3 = enumerator3.Current;
						string text6 = (string)obj3;
						hashtable.Add(text6, hashtable2[text6]);
					}
					return;
				}
			}
			hashtable.Remove(text);
		}

		// Token: 0x0601CFC2 RID: 118722 RVA: 0x009EABEC File Offset: 0x009E8DEC
		private static void OnFileOrDirectoryError(object sender, ErrorEventArgs e)
		{
			VirtualServerWebPartDataProvider.__serverTable = null;
		}

		// Token: 0x0601CFC3 RID: 118723 RVA: 0x009EABF4 File Offset: 0x009E8DF4
		private static void OnDirectoryRenamed(object sender, RenamedEventArgs e)
		{
			string text = e.FullPath.ToLower(CultureInfo.InvariantCulture) + "\\";
			string text2 = e.OldFullPath.ToLower(CultureInfo.InvariantCulture) + "\\";
			Hashtable hashtable = VirtualServerWebPartDataProvider.__serverTable[VirtualServerWebPartDataProvider.VrPathForDwp(text)];
			ArrayList arrayList = new ArrayList();
			foreach (object obj in hashtable.Keys)
			{
				string text3 = (string)obj;
				if (text3.StartsWith(text2))
				{
					arrayList.Add(text3);
				}
			}
			for (int i = 0; i < arrayList.Count; i++)
			{
				WebPartData webPartData = (WebPartData)hashtable[arrayList[i]];
				webPartData.FilePath = ((string)arrayList[i]).Replace(text2, text);
				hashtable.Remove(arrayList[i]);
				hashtable.Add(webPartData.FilePath, webPartData);
			}
		}

		// Token: 0x0601CFC4 RID: 118724 RVA: 0x009EAD14 File Offset: 0x009E8F14
		private static void OnDirectoryCreated(object sender, FileSystemEventArgs e)
		{
			string text = e.FullPath.ToLower(CultureInfo.InvariantCulture);
			Hashtable hashtable = VirtualServerWebPartDataProvider.__serverTable[VirtualServerWebPartDataProvider.VrPathForDwp(text)];
			VirtualServerWebPartDataProvider.CreateEntriesForDirectory(text, hashtable);
		}

		// Token: 0x0601CFC5 RID: 118725 RVA: 0x009EAD4C File Offset: 0x009E8F4C
		private static void OnDirectoryDeleted(object sender, FileSystemEventArgs e)
		{
			string text = e.FullPath.ToLower(CultureInfo.InvariantCulture) + "\\";
			Hashtable hashtable = VirtualServerWebPartDataProvider.__serverTable[VirtualServerWebPartDataProvider.VrPathForDwp(text)];
			ArrayList arrayList = new ArrayList();
			foreach (object obj in hashtable.Keys)
			{
				string text2 = (string)obj;
				if (text2.StartsWith(text))
				{
					arrayList.Add(text2);
				}
			}
			for (int i = 0; i < arrayList.Count; i++)
			{
				hashtable.Remove(arrayList[i]);
			}
		}

		// Token: 0x0601CFC6 RID: 118726 RVA: 0x009EAE0C File Offset: 0x009E900C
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

		// Token: 0x0601CFC7 RID: 118727 RVA: 0x009EAE4C File Offset: 0x009E904C
		private bool IsAncestorCulture(CultureInfo ancestor, CultureInfo descendant)
		{
			if (ancestor.Equals(CultureInfo.InvariantCulture))
			{
				return true;
			}
			CultureInfo cultureInfo = descendant.Parent;
			while (cultureInfo != null && !cultureInfo.Equals(CultureInfo.InvariantCulture))
			{
				if (ancestor.Equals(cultureInfo))
				{
					return true;
				}
				cultureInfo = cultureInfo.Parent;
			}
			return false;
		}

		// Token: 0x040181E0 RID: 98784
		private static SPVolatileCache<string, Hashtable> __serverTable = new SPVolatileCache<string, Hashtable>();

		// Token: 0x040181E1 RID: 98785
		private SPWeb _web;

		// Token: 0x040181E2 RID: 98786
		private string _virtualRootPath;

		// Token: 0x040181E3 RID: 98787
		private Hashtable _cultureWebPartList;
	}
}
