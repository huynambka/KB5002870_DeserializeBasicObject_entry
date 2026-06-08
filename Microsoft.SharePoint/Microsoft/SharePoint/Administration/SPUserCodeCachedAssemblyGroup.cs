using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F9A RID: 8090
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUserCodeCachedAssemblyGroup : ISerializable, IValidatable
	{
		// Token: 0x17006046 RID: 24646
		// (get) Token: 0x06013F2D RID: 81709 RVA: 0x007B8C67 File Offset: 0x007B6E67
		public SPUserCodeAssemblyGroupId UserCodeAssemblyGroupId
		{
			get
			{
				return this.userCodeAssemblyGroupId;
			}
		}

		// Token: 0x17006047 RID: 24647
		// (get) Token: 0x06013F2E RID: 81710 RVA: 0x007B8C6F File Offset: 0x007B6E6F
		public string RootDirectoryPath
		{
			get
			{
				return this.rootDirectoryPath;
			}
		}

		// Token: 0x17006048 RID: 24648
		// (get) Token: 0x06013F2F RID: 81711 RVA: 0x007B8C77 File Offset: 0x007B6E77
		public DateTime LastAccessedTime
		{
			get
			{
				return this.lastAccessedTime;
			}
		}

		// Token: 0x06013F30 RID: 81712 RVA: 0x007B8C80 File Offset: 0x007B6E80
		public SPUserCodeCachedAssemblyGroup(SPUserCodeAssemblyGroupId userCodeAssemblyGroupId, string rootDirectoryPath)
		{
			this.userCodeAssemblyGroupId = userCodeAssemblyGroupId;
			this.rootDirectoryPath = rootDirectoryPath;
		}

		// Token: 0x06013F31 RID: 81713 RVA: 0x007B8CCC File Offset: 0x007B6ECC
		private SPUserCodeCachedAssemblyGroup(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.userCodeAssemblyGroupId = (SPUserCodeAssemblyGroupId)info.GetValue(SPUserCodeCachedAssemblyGroup.SerializedUserCodeAssemblyGroupIdKey, typeof(SPUserCodeAssemblyGroupId));
			this.rootDirectoryPath = info.GetString(SPUserCodeCachedAssemblyGroup.SerializedRootDirectoryPathKey);
			this.filesByFileName = (Dictionary<string, SPUserCodeCachedAssemblyGroupFile>)info.GetValue(SPUserCodeCachedAssemblyGroup.SerializedFilesByFileNameKey, typeof(Dictionary<string, SPUserCodeCachedAssemblyGroupFile>));
			this.assembliesByStrongName = (Dictionary<string, SPUserCodeCachedAssemblyGroupFile>)info.GetValue(SPUserCodeCachedAssemblyGroup.SerializedAssembliesByStrongNameKey, typeof(Dictionary<string, SPUserCodeCachedAssemblyGroupFile>));
		}

		// Token: 0x06013F32 RID: 81714 RVA: 0x007B8D8C File Offset: 0x007B6F8C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue(SPUserCodeCachedAssemblyGroup.SerializedUserCodeAssemblyGroupIdKey, this.UserCodeAssemblyGroupId);
			info.AddValue(SPUserCodeCachedAssemblyGroup.SerializedRootDirectoryPathKey, this.RootDirectoryPath);
			info.AddValue(SPUserCodeCachedAssemblyGroup.SerializedFilesByFileNameKey, this.filesByFileName);
			info.AddValue(SPUserCodeCachedAssemblyGroup.SerializedAssembliesByStrongNameKey, this.assembliesByStrongName);
		}

		// Token: 0x06013F33 RID: 81715 RVA: 0x007B8DEC File Offset: 0x007B6FEC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ".UserCodeAssemblyGroupId = \"{0}\"", new object[] { this.UserCodeAssemblyGroupId }));
			stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, ", .RootDirectoryPath = \"{0}\"", new object[] { this.RootDirectoryPath }));
			return stringBuilder.ToString();
		}

		// Token: 0x06013F34 RID: 81716 RVA: 0x007B8E54 File Offset: 0x007B7054
		public void Validate()
		{
			this.lastAccessedTime = DateTime.Now;
			if (!Directory.Exists(this.RootDirectoryPath))
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909093U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("RootDirectoryDoesNotExistsException", new object[] { "SPUserCodeCachedAssemblyGroup" })), "Root directory path: \"{0}\"", new object[] { this.RootDirectoryPath });
			}
			foreach (KeyValuePair<string, SPUserCodeCachedAssemblyGroupFile> keyValuePair in this.filesByFileName)
			{
				if (!File.Exists(keyValuePair.Value.FullFileName))
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909094U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("AssemblyFileDoesNotExistException", new object[] { "SPUserCodeCachedAssemblyGroup" })), "Full file name: \"{0}\"", new object[] { keyValuePair.Value.FullFileName });
				}
			}
			foreach (KeyValuePair<string, SPUserCodeCachedAssemblyGroupFile> keyValuePair2 in this.assembliesByStrongName)
			{
				if (!File.Exists(keyValuePair2.Value.FullFileName))
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909095U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("AssemblyFileDoesNotExistException", new object[] { "SPUserCodeCachedAssemblyGroup" })), "Full file name: \"{0}\"", new object[] { keyValuePair2.Value.FullFileName });
				}
				if (!this.filesByFileName.ContainsKey(keyValuePair2.Value.FileName))
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909096U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorInStrongNameButNotFileNameException", new object[] { "SPUserCodeCachedAssemblyGroup" })), "Full file name: \"{0}\"", new object[] { keyValuePair2.Value.FullFileName });
				}
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(this.RootDirectoryPath);
			FileInfo[] files = directoryInfo.GetFiles();
			foreach (FileInfo fileInfo in files)
			{
				bool flag = false;
				foreach (KeyValuePair<string, SPUserCodeCachedAssemblyGroupFile> keyValuePair3 in this.filesByFileName)
				{
					if (string.Compare(keyValuePair3.Value.FullFileName, fileInfo.FullName, StringComparison.OrdinalIgnoreCase) == 0 && fileInfo.Length == keyValuePair3.Value.FileSize)
					{
						if (fileInfo.Extension.ToUpperInvariant() == ".DLL")
						{
							string text = SPShimOutOfProcUtility.AssemblyCacheManager_GetStrongName(fileInfo.FullName);
							if (string.Compare(keyValuePair3.Value.StrongName, text, StringComparison.OrdinalIgnoreCase) == 0)
							{
								flag = true;
								break;
							}
						}
						else if (string.IsNullOrEmpty(keyValuePair3.Value.StrongName))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909097U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorFileNotInMemoryException", new object[] { "SPUserCodeCachedAssemblyGroup" })), "Full file name: \"{0}\"", new object[] { fileInfo.Name });
				}
			}
		}

		// Token: 0x06013F35 RID: 81717 RVA: 0x007B91D0 File Offset: 0x007B73D0
		public void Add(SPUserCodeAssemblyFileDefinition[] fileDefinitions)
		{
			using (new ScopedValidator(this))
			{
				lock (this.lockObject)
				{
					foreach (SPUserCodeAssemblyFileDefinition spuserCodeAssemblyFileDefinition in fileDefinitions)
					{
						this.Add(spuserCodeAssemblyFileDefinition);
					}
				}
			}
		}

		// Token: 0x06013F36 RID: 81718 RVA: 0x007B924C File Offset: 0x007B744C
		public void Add(SPUserCodeAssemblyFileDefinition assemblyGroupFileDefinition)
		{
			using (new ScopedValidator(this))
			{
				lock (this.lockObject)
				{
					Verify.ArgumentNotNullTag(1717909098U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupFileDefinition, "assemblyGroupFileDefinition");
					Verify.ArgumentNotEmptyTag(1717909099U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupFileDefinition.FileName, "assemblyGroupFileDefinition.FileName");
					if ((assemblyGroupFileDefinition.FileContents == null || assemblyGroupFileDefinition.FileContents.Length == 0) && (assemblyGroupFileDefinition.FileStream == null || assemblyGroupFileDefinition.FileStream.Length == 0L))
					{
						throw SPUserCodeTracing.TraceExceptionTag(1717909100U, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException("assemblyGroupFileDefinition", SPResource.GetString("AssemblyGroupNeedsContentException", new object[0])), "assemblyGroupFileDefinition.FileContents.Length = \"{0}\", assemblyGroupFileDefinition.FileStream.Length = \"{0}\"", new object[]
						{
							(assemblyGroupFileDefinition.FileContents == null) ? "<null>" : assemblyGroupFileDefinition.FileContents.Length.ToString(CultureInfo.InvariantCulture),
							(assemblyGroupFileDefinition.FileStream == null) ? "<null>" : assemblyGroupFileDefinition.FileStream.Length.ToString(CultureInfo.InvariantCulture)
						});
					}
					if (assemblyGroupFileDefinition.FileContents != null && assemblyGroupFileDefinition.FileContents.Length > 0 && assemblyGroupFileDefinition.FileStream != null && assemblyGroupFileDefinition.FileStream.Length > 0L)
					{
						throw SPUserCodeTracing.TraceExceptionTag(1717909101U, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException("assemblyGroupFileDefinition", SPResource.GetString("AssemblyGroupNeedsContentException", new object[0])), "assemblyGroupFileDefinition.FileContents.Length = \"{0}\", assemblyGroupFileDefinition.FileStream.Length = \"{0}\"", new object[]
						{
							(assemblyGroupFileDefinition.FileContents == null) ? "<null>" : assemblyGroupFileDefinition.FileContents.Length.ToString(CultureInfo.InvariantCulture),
							(assemblyGroupFileDefinition.FileStream == null) ? "<null>" : assemblyGroupFileDefinition.FileStream.Length.ToString(CultureInfo.InvariantCulture)
						});
					}
					int num = 0;
					if (assemblyGroupFileDefinition.FileContents != null && assemblyGroupFileDefinition.FileContents.Length > 0)
					{
						num = assemblyGroupFileDefinition.FileContents.Length;
					}
					else if (assemblyGroupFileDefinition.FileStream != null && assemblyGroupFileDefinition.FileStream.Length > 0L)
					{
						Verify.ArgumentWithinRangeTag<long>(0U, ULSCat.msoulscat_WSS_UserCode, assemblyGroupFileDefinition.FileStream.Length, "assemblyGroupFileDefinition", 0L, 2147483647L);
						num = (int)assemblyGroupFileDefinition.FileStream.Length;
					}
					string text = Path.Combine(this.RootDirectoryPath, assemblyGroupFileDefinition.FileName);
					if (File.Exists(text))
					{
						throw SPUserCodeTracing.TraceExceptionTag(1717909102U, ULSCat.msoulscat_WSS_UserCode, new ArgumentOutOfRangeException(SPResource.GetString("FileAlreadyExistsException", new object[0])), "cachedAssemblyGroupFileFullPath = {0}", new object[] { text });
					}
					string directoryName = Path.GetDirectoryName(text);
					if (!Directory.Exists(directoryName))
					{
						Directory.CreateDirectory(directoryName);
						SPUserCodeTracing.SendTraceTag(1714775398U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Created directory for user assembly. assembly Directory = \"{0}\"", new object[] { directoryName });
					}
					try
					{
						using (FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None))
						{
							if (assemblyGroupFileDefinition.FileContents != null)
							{
								fileStream.Write(assemblyGroupFileDefinition.FileContents, 0, assemblyGroupFileDefinition.FileContents.Length);
							}
							else if (assemblyGroupFileDefinition.FileStream != null)
							{
								byte[] array = new byte[262144];
								for (int i = 0; i < num; i += array.Length)
								{
									int num2 = num - i;
									int num3 = Math.Min(num2, array.Length);
									int num4 = assemblyGroupFileDefinition.FileStream.Read(array, 0, num3);
									fileStream.Write(array, 0, num4);
								}
							}
							if (assemblyGroupFileDefinition.FileStream != null)
							{
								assemblyGroupFileDefinition.FileStream.Dispose();
								assemblyGroupFileDefinition.FileStream = null;
							}
							fileStream.Flush();
							fileStream.Close();
							SPUserCodeTracing.SendTraceTag(1701392490U, ULSCat.msoulscat_WSS_UserCode, ULSTraceLevel.Verbose, "Successfully created assembly cache file. this.UserCodeAssemblyGroupId = \"{0}\", cachedAssemblyGroupFileFullPath = \"{1}\", length = {2}", new object[] { this.UserCodeAssemblyGroupId, text, num });
						}
					}
					catch (Exception ex)
					{
						throw SPUserCodeTracing.TraceExceptionTag(1717909103U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorCachingFileException", new object[0]), ex), "this.UserCodeAssemblyGroupId = \"{0}\", cachedAssemblyGroupFileFullPath = \"{1}\", length = {2}", new object[] { this.UserCodeAssemblyGroupId, text, num });
					}
					string text2 = null;
					if (Path.GetExtension(text).ToUpperInvariant() == ".DLL")
					{
						text2 = SPShimOutOfProcUtility.AssemblyCacheManager_GetStrongName(text);
						if (string.IsNullOrEmpty(text2))
						{
							throw SPUserCodeTracing.TraceExceptionTag(1717909104U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("NullOrEmptyStrongNameException", new object[0])), null, new object[0]);
						}
					}
					SPUserCodeCachedAssemblyGroupFile spuserCodeCachedAssemblyGroupFile = new SPUserCodeCachedAssemblyGroupFile(this.RootDirectoryPath, assemblyGroupFileDefinition.FileName, text2, (long)num);
					this.filesByFileName.Add(assemblyGroupFileDefinition.FileName, spuserCodeCachedAssemblyGroupFile);
					if (!string.IsNullOrEmpty(text2))
					{
						AssemblyName assemblyName = new AssemblyName(text2);
						this.assembliesByStrongName.Add(assemblyName.ToString(), spuserCodeCachedAssemblyGroupFile);
					}
				}
			}
		}

		// Token: 0x06013F37 RID: 81719 RVA: 0x007B9780 File Offset: 0x007B7980
		internal SPUserCodeCachedAssemblyGroupFile GetFile(string fileName)
		{
			if (fileName == null)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909105U, ULSCat.msoulscat_WSS_UserCode, new ArgumentException("fileName"), null, new object[0]);
			}
			return this.filesByFileName[fileName];
		}

		// Token: 0x06013F38 RID: 81720 RVA: 0x007B97B2 File Offset: 0x007B79B2
		private bool TryGetFile(string fileName, out SPUserCodeCachedAssemblyGroupFile file)
		{
			if (fileName == null)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909106U, ULSCat.msoulscat_WSS_UserCode, new ArgumentException("fileName"), null, new object[0]);
			}
			this.filesByFileName.TryGetValue(fileName, out file);
			return null != file;
		}

		// Token: 0x06013F39 RID: 81721 RVA: 0x007B97EE File Offset: 0x007B79EE
		public bool ContainsAssembly(string strongName)
		{
			if (strongName == null)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909107U, ULSCat.msoulscat_WSS_UserCode, new ArgumentException("strongName"), null, new object[0]);
			}
			return this.assembliesByStrongName.ContainsKey(strongName);
		}

		// Token: 0x06013F3A RID: 81722 RVA: 0x007B9820 File Offset: 0x007B7A20
		private string GetAssemblyFileLookupKey(string strongName)
		{
			string text = null;
			try
			{
				text = new AssemblyName(strongName).ToString();
			}
			catch (ArgumentException)
			{
			}
			return text;
		}

		// Token: 0x06013F3B RID: 81723 RVA: 0x007B9854 File Offset: 0x007B7A54
		internal bool TryGetAssemblyFile(string strongName, bool useBindingRedirects, out SPUserCodeCachedAssemblyGroupFile file)
		{
			file = null;
			if (strongName == null)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909108U, ULSCat.msoulscat_WSS_UserCode, new ArgumentException("strongName"), null, new object[0]);
			}
			string text = null;
			if (useBindingRedirects)
			{
				Dictionary<string, List<SPUserCodeCachedAssemblyGroup.DependentAssembly>> assemblyBindings = this.GetAssemblyBindings();
				if (assemblyBindings != null)
				{
					string text2 = this.BuildDependentAssemblyKey(strongName);
					List<SPUserCodeCachedAssemblyGroup.DependentAssembly> list;
					if (assemblyBindings.TryGetValue(text2, out list))
					{
						AssemblyName assemblyName = new AssemblyName(strongName);
						Version version = assemblyName.Version;
						foreach (SPUserCodeCachedAssemblyGroup.DependentAssembly dependentAssembly in list)
						{
							if (version >= dependentAssembly.OldVersionLowerBound && version <= dependentAssembly.OldVersionUpperBound)
							{
								text = dependentAssembly.AssemblyFileLookupKey;
								break;
							}
						}
					}
				}
			}
			if (text == null)
			{
				text = this.GetAssemblyFileLookupKey(strongName);
			}
			if (text != null)
			{
				this.assembliesByStrongName.TryGetValue(text, out file);
			}
			return null != file;
		}

		// Token: 0x06013F3C RID: 81724 RVA: 0x007B9948 File Offset: 0x007B7B48
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery)]
		private Assembly LoadAssembly(string assemblyName, bool throwOnError)
		{
			Verify.ArgumentNotEmptyTag(1717909109U, ULSCat.msoulscat_WSS_UserCode, assemblyName, "assemblyName");
			SPUserCodeCachedAssemblyGroupFile spuserCodeCachedAssemblyGroupFile = null;
			Assembly assembly = null;
			Exception ex = null;
			if (!this.TryGetAssemblyFile(assemblyName, true, out spuserCodeCachedAssemblyGroupFile))
			{
				ex = SPUserCodeTracing.TraceExceptionTag(1717909110U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorCachedAssemblyNotFoundException", new object[0])), "this.UserCodeAssemblyGroupId = \"{0}\", assemblyName = \"{1}\"", new object[] { this.UserCodeAssemblyGroupId, assemblyName });
			}
			else
			{
				try
				{
					assembly = Assembly.LoadFrom(spuserCodeCachedAssemblyGroupFile.FullFileName);
				}
				catch (Exception ex2)
				{
					ex = SPUserCodeTracing.TraceExceptionTag(1717909111U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorLoadingAssemblyException", new object[0]), ex2), "this.UserCodeAssemblyGroupId = \"{0}\", assemblyName = \"{1}\", cachedUserAssembly.AssemblyFullFileName = \"{2}\"", new object[] { this.UserCodeAssemblyGroupId, assemblyName, spuserCodeCachedAssemblyGroupFile.FullFileName });
				}
			}
			if (ex != null && throwOnError)
			{
				throw ex;
			}
			return assembly;
		}

		// Token: 0x06013F3D RID: 81725 RVA: 0x007B9A3C File Offset: 0x007B7C3C
		public object Activate(string assemblyName, string typeName)
		{
			Verify.ArgumentNotEmptyTag(1717909112U, ULSCat.msoulscat_WSS_UserCode, assemblyName, "assemblyName");
			Assembly assembly = this.LoadAssembly(assemblyName, true);
			object obj = null;
			try
			{
				obj = assembly.CreateInstance(typeName);
				if (obj == null)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909113U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorActivationReturnedNullException", new object[0])), "this.UserCodeAssemblyGroupId = \"{0}\", assemblyName = \"{1}\", typeName = \"{2}\"", new object[] { this.UserCodeAssemblyGroupId, assemblyName, typeName });
				}
			}
			catch (Exception ex)
			{
				throw SPUserCodeTracing.TraceExceptionTag(1717909114U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("ErrorTypeCouldNotBeActivatedException", new object[0]), ex), "this.UserCodeAssemblyGroupId = \"{0}\", assemblyName = \"{1}\", typeName = \"{2}\"", new object[] { this.UserCodeAssemblyGroupId, assemblyName, typeName });
			}
			return obj;
		}

		// Token: 0x06013F3E RID: 81726 RVA: 0x007B9B14 File Offset: 0x007B7D14
		public byte[] GetFileContents(string fileName)
		{
			byte[] array = null;
			using (FileStream fileStream = this.GetFileStream(fileName))
			{
				if (fileStream.Length >= 2147483647L)
				{
					throw SPUserCodeTracing.TraceExceptionTag(1717909296U, ULSCat.msoulscat_WSS_UserCode, new InvalidOperationException(SPResource.GetString("FileTooLargeException", new object[0])), null, new object[0]);
				}
				array = new byte[fileStream.Length];
				fileStream.Read(array, 0, (int)fileStream.Length);
			}
			return array;
		}

		// Token: 0x06013F3F RID: 81727 RVA: 0x007B9BA0 File Offset: 0x007B7DA0
		public FileStream GetFileStream(string fileName)
		{
			SPUserCodeCachedAssemblyGroupFile file = this.GetFile(fileName);
			if (file == null)
			{
				throw new ArgumentOutOfRangeException("fileName", SPResource.GetString("FileNotFoundInAssemblyGroupException", new object[0]));
			}
			return new FileStream(file.FullFileName, FileMode.Open, FileAccess.Read, FileShare.Read);
		}

		// Token: 0x06013F40 RID: 81728 RVA: 0x007B9BE1 File Offset: 0x007B7DE1
		[SecurityPermission(SecurityAction.Assert, ControlAppDomain = true)]
		public Assembly AssemblyResolveHandler(object sender, ResolveEventArgs e)
		{
			return this.LoadAssembly(e.Name, false);
		}

		// Token: 0x06013F41 RID: 81729 RVA: 0x007B9BF0 File Offset: 0x007B7DF0
		internal XmlDocument GetConfigurationFile()
		{
			XmlDocument xmlDocument = null;
			SPUserCodeCachedAssemblyGroupFile spuserCodeCachedAssemblyGroupFile;
			if (this.TryGetFile("web.config", out spuserCodeCachedAssemblyGroupFile))
			{
				xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(spuserCodeCachedAssemblyGroupFile.FullFileName))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
			}
			return xmlDocument;
		}

		// Token: 0x06013F42 RID: 81730 RVA: 0x007B9C4C File Offset: 0x007B7E4C
		internal Dictionary<string, List<SPUserCodeCachedAssemblyGroup.DependentAssembly>> GetAssemblyBindings()
		{
			if (this.m_builtDependentAssemblyList)
			{
				return this.m_AssemblyBindings;
			}
			XmlDocument configurationFile = this.GetConfigurationFile();
			if (configurationFile != null)
			{
				XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(configurationFile.NameTable);
				xmlNamespaceManager.AddNamespace("msasm", "urn:schemas-microsoft-com:asm.v1");
				XmlNodeList xmlNodeList = configurationFile.SelectNodes("configuration/runtime/msasm:assemblyBinding/msasm:dependentAssembly", xmlNamespaceManager);
				if (xmlNodeList != null)
				{
					foreach (object obj in xmlNodeList)
					{
						XmlNode xmlNode = (XmlNode)obj;
						XmlNode xmlNode2 = xmlNode.SelectSingleNode("msasm:assemblyIdentity", xmlNamespaceManager);
						XmlNodeList xmlNodeList2 = xmlNode.SelectNodes("msasm:bindingRedirect", xmlNamespaceManager);
						if (xmlNode2 != null && xmlNodeList2 != null)
						{
							string attributeValue = this.GetAttributeValue(xmlNode2, "name");
							string attributeValue2 = this.GetAttributeValue(xmlNode2, "publicKeyToken");
							string attributeValue3 = this.GetAttributeValue(xmlNode2, "culture");
							foreach (object obj2 in xmlNodeList2)
							{
								XmlNode xmlNode3 = (XmlNode)obj2;
								string attributeValue4 = this.GetAttributeValue(xmlNode3, "oldVersion");
								string attributeValue5 = this.GetAttributeValue(xmlNode3, "newVersion");
								this.AddAssemblyBinding(attributeValue, attributeValue2, attributeValue3, attributeValue5, attributeValue4);
							}
						}
					}
				}
			}
			this.m_builtDependentAssemblyList = true;
			return this.m_AssemblyBindings;
		}

		// Token: 0x06013F43 RID: 81731 RVA: 0x007B9DC8 File Offset: 0x007B7FC8
		private string GetAttributeValue(XmlNode node, string attributeName)
		{
			XmlAttribute xmlAttribute = node.Attributes[attributeName];
			if (xmlAttribute != null && xmlAttribute.Value != null)
			{
				return xmlAttribute.Value;
			}
			return null;
		}

		// Token: 0x06013F44 RID: 81732 RVA: 0x007B9DF8 File Offset: 0x007B7FF8
		private void AddAssemblyBinding(string name, string publicKeyTokenValue, string culture, string newVersion, string oldVersion)
		{
			if (this.m_AssemblyBindings == null)
			{
				this.m_AssemblyBindings = new Dictionary<string, List<SPUserCodeCachedAssemblyGroup.DependentAssembly>>(StringComparer.OrdinalIgnoreCase);
			}
			string text = this.BuildDependentAssemblyKey(name, publicKeyTokenValue, culture);
			List<SPUserCodeCachedAssemblyGroup.DependentAssembly> list;
			if (!this.m_AssemblyBindings.TryGetValue(text, out list))
			{
				list = new List<SPUserCodeCachedAssemblyGroup.DependentAssembly>();
				this.m_AssemblyBindings.Add(text, list);
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "{0}, publicKeyToken={1}, culture={2}, version= {3}", new object[] { name, publicKeyTokenValue, culture, newVersion });
			SPUserCodeCachedAssemblyGroup.DependentAssembly dependentAssembly = new SPUserCodeCachedAssemblyGroup.DependentAssembly();
			dependentAssembly.AssemblyFileLookupKey = this.GetAssemblyFileLookupKey(text2);
			string[] array = oldVersion.Split(new char[] { '-' });
			if (array.Length <= 2)
			{
				try
				{
					dependentAssembly.OldVersionLowerBound = new Version(array[0]);
					dependentAssembly.OldVersionUpperBound = ((array.Length == 2) ? new Version(array[0]) : dependentAssembly.OldVersionLowerBound);
				}
				catch (ArgumentException)
				{
				}
				list.Add(dependentAssembly);
			}
		}

		// Token: 0x06013F45 RID: 81733 RVA: 0x007B9EF8 File Offset: 0x007B80F8
		private string BuildDependentAssemblyKey(string name, string publicKeyTokenValue, string culture)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "{0}, publicKeyToken={1}, culture={2}", new object[] { name, publicKeyTokenValue, culture });
			return new AssemblyName(text).ToString();
		}

		// Token: 0x06013F46 RID: 81734 RVA: 0x007B9F34 File Offset: 0x007B8134
		private string BuildDependentAssemblyKey(string strongName)
		{
			return new AssemblyName(strongName)
			{
				Version = null
			}.ToString();
		}

		// Token: 0x0400D138 RID: 53560
		internal const string ConfigurationFileName = "web.config";

		// Token: 0x0400D139 RID: 53561
		private Dictionary<string, SPUserCodeCachedAssemblyGroupFile> filesByFileName = new Dictionary<string, SPUserCodeCachedAssemblyGroupFile>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400D13A RID: 53562
		private Dictionary<string, SPUserCodeCachedAssemblyGroupFile> assembliesByStrongName = new Dictionary<string, SPUserCodeCachedAssemblyGroupFile>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400D13B RID: 53563
		private bool m_builtDependentAssemblyList;

		// Token: 0x0400D13C RID: 53564
		private Dictionary<string, List<SPUserCodeCachedAssemblyGroup.DependentAssembly>> m_AssemblyBindings;

		// Token: 0x0400D13D RID: 53565
		private object lockObject = new object();

		// Token: 0x0400D13E RID: 53566
		private SPUserCodeAssemblyGroupId userCodeAssemblyGroupId;

		// Token: 0x0400D13F RID: 53567
		private string rootDirectoryPath;

		// Token: 0x0400D140 RID: 53568
		private DateTime lastAccessedTime;

		// Token: 0x0400D141 RID: 53569
		private static readonly string SerializedUserCodeAssemblyGroupIdKey = "UserCodeAssemblyGroupId";

		// Token: 0x0400D142 RID: 53570
		private static readonly string SerializedRootDirectoryPathKey = "RootDirectoryPath";

		// Token: 0x0400D143 RID: 53571
		private static readonly string SerializedFilesByFileNameKey = "FilesByFileName";

		// Token: 0x0400D144 RID: 53572
		private static readonly string SerializedAssembliesByStrongNameKey = "AssembliesByStrongName";

		// Token: 0x02001F9B RID: 8091
		internal class DependentAssembly
		{
			// Token: 0x0400D145 RID: 53573
			internal Version OldVersionLowerBound;

			// Token: 0x0400D146 RID: 53574
			internal Version OldVersionUpperBound;

			// Token: 0x0400D147 RID: 53575
			internal string AssemblyFileLookupKey;
		}
	}
}
