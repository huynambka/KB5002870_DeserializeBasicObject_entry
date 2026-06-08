using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008E1 RID: 2273
	internal class SPFileSystemCache : SPCache<Guid, SPPersistedObject>, ISPFileSystemCache
	{
		// Token: 0x06005DF5 RID: 24053 RVA: 0x002CCC0E File Offset: 0x002CAE0E
		protected override SPPersistedObject GetValue(Guid id)
		{
			if (!this.ISPFSCache.Initialized)
			{
				return null;
			}
			return this.FetchObjectFromFileSystem(id);
		}

		// Token: 0x06005DF6 RID: 24054 RVA: 0x002CCC26 File Offset: 0x002CAE26
		protected override void SetValue(Guid id, SPPersistedObject obj)
		{
			this.PutObjectInFileSystem(obj);
		}

		// Token: 0x06005DF7 RID: 24055 RVA: 0x002CCC30 File Offset: 0x002CAE30
		protected override bool RemoveByKey(Guid id)
		{
			FileInfo fileInfoFromId = this.GetFileInfoFromId(id);
			bool exists = fileInfoFromId.Exists;
			if (exists)
			{
				if (SPConfigurationDatabaseDebuggingSettings.TrustDerivedCollectionCacheRefresh && !SPKillSwitch.IsActivated(SPFileSystemCache.s_SPEED_ConfigCache_tryDirectConfigCacheFileDeleteKillSwitch, "01/30/2016", "tryDirectConfigCacheFileDelete"))
				{
					try
					{
						fileInfoFromId.Delete();
						return exists;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(17945953U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.High, "SPFileSystemCache.RemoveKey: Encountered exception when trying to directly delete file {0}, will try classic delete: {1}.", new object[] { fileInfoFromId.FullName, ex });
					}
				}
				SPServer.DeleteFileOrDirectory(fileInfoFromId);
			}
			return exists;
		}

		// Token: 0x06005DF8 RID: 24056 RVA: 0x002CCCC4 File Offset: 0x002CAEC4
		internal override bool Invalidate(Guid id)
		{
			return this.Invalidate(id, "NONE");
		}

		// Token: 0x06005DF9 RID: 24057 RVA: 0x002CCCD4 File Offset: 0x002CAED4
		internal bool Invalidate(Guid id, string reason)
		{
			if (!this.ISPFSCache.Enabled)
			{
				return false;
			}
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(8217351U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "SPFileSystemCache:Invalidating the cache for [{0}] due to [{1}] with stack trace:{2}.", new object[]
				{
					id,
					reason,
					SPUtility.StackTraceString(ULSCat.msoulscat_WSS_ConfigDB, ULSTraceLevel.Verbose)
				}));
			}
			FileInfo fileInfoFromId = this.GetFileInfoFromId(id);
			bool exists = fileInfoFromId.Exists;
			if (exists)
			{
				File.SetLastWriteTime(fileInfoFromId.FullName, DateTime.Now);
			}
			return exists;
		}

		// Token: 0x06005DFA RID: 24058 RVA: 0x002CCD68 File Offset: 0x002CAF68
		internal Guid GetParentId(Guid id)
		{
			return this.GetContainerFields(id).ParentId;
		}

		// Token: 0x06005DFB RID: 24059 RVA: 0x002CCD84 File Offset: 0x002CAF84
		internal SPPersistedObjectContainerFields GetContainerFields(Guid id)
		{
			SPPersistedObjectContainerFields sppersistedObjectContainerFields;
			this.FetchObjectFromFileSystem(id, true, out sppersistedObjectContainerFields);
			return sppersistedObjectContainerFields;
		}

		// Token: 0x06005DFC RID: 24060 RVA: 0x002CCDA0 File Offset: 0x002CAFA0
		internal long GetVersion(Guid id)
		{
			return this.GetContainerFields(id).Version;
		}

		// Token: 0x06005DFD RID: 24061 RVA: 0x002CCDBC File Offset: 0x002CAFBC
		internal HashSet<Guid> GetAllLocalObjectIds()
		{
			HashSet<Guid> hashSet = new HashSet<Guid>();
			try
			{
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18958546U), ULSCat.msoulscat_WSS_ConfigCache, TraceSeverity.High, "SPFileSystemCache.GetAllLocalObjectIds", new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}))
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(this.m_CacheDirectory);
					if (directoryInfo.Exists)
					{
						foreach (FileInfo fileInfo in directoryInfo.GetFiles("*.xml"))
						{
							Guid guid;
							if (fileInfo.Name.Length > 36 && Guid.TryParse(fileInfo.Name.Substring(0, 36), out guid))
							{
								hashSet.Add(guid);
							}
							else
							{
								ULS.SendTraceTag(18958547U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "SPFileSystemCache.GetAllLocalObjectIds: Skipping unmatched file {0}.", new object[] { fileInfo.Name });
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(18958548U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPFileSystemCache.GetAllLocalIds: Encountered exception: {0}.", new object[] { ex });
				hashSet = null;
			}
			return hashSet;
		}

		// Token: 0x06005DFE RID: 24062 RVA: 0x002CCEF0 File Offset: 0x002CB0F0
		internal Dictionary<Guid, SPPersistedObjectContainerFields> GetContainerFieldsForAllObjects()
		{
			Dictionary<Guid, SPPersistedObjectContainerFields> dictionary = new Dictionary<Guid, SPPersistedObjectContainerFields>();
			try
			{
				using (new SPMonitoredScope(TaggingUtilities.ReserveTag(18958549U), ULSCat.msoulscat_WSS_ConfigCache, TraceSeverity.High, "SPFileSystemCache.GetContainerFieldsForAllObjects", new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}))
				{
					HashSet<Guid> allLocalObjectIds = this.GetAllLocalObjectIds();
					if (allLocalObjectIds != null)
					{
						foreach (Guid guid in allLocalObjectIds)
						{
							SPPersistedObjectContainerFields containerFields = this.GetContainerFields(guid);
							if (containerFields.Id == Guid.Empty)
							{
								ULS.SendTraceTag(17945954U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Monitorable, "SPFileSystemCache.GetContainerFieldsForAllObjects: Encountered empty fields for existing object id {0} -- possible corruption..", new object[] { guid });
							}
							else
							{
								dictionary[guid] = containerFields;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17945984U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Unexpected, "SPFileSystemCache.GetContainerFieldsForAllObjects: Encountered exception: {0}.", new object[] { ex });
				dictionary = null;
			}
			return dictionary;
		}

		// Token: 0x06005DFF RID: 24063 RVA: 0x002CD01C File Offset: 0x002CB21C
		internal SPFileSystemCache()
		{
			this.Enabled = true;
		}

		// Token: 0x06005E00 RID: 24064 RVA: 0x002CD02B File Offset: 0x002CB22B
		internal void Initialize(SPConfigurationDatabase configurationDatabase)
		{
			this.m_ConfigurationDatabase = configurationDatabase;
			this.m_CacheDirectory = this.m_ConfigurationDatabase.CachePath;
		}

		// Token: 0x17001A54 RID: 6740
		// (get) Token: 0x06005E01 RID: 24065 RVA: 0x002CD045 File Offset: 0x002CB245
		bool ISPFileSystemCache.Initialized
		{
			get
			{
				return this.m_CacheDirectory != null && this.m_ConfigurationDatabase != null;
			}
		}

		// Token: 0x17001A55 RID: 6741
		// (get) Token: 0x06005E02 RID: 24066 RVA: 0x002CD05D File Offset: 0x002CB25D
		string ISPFileSystemCache.CacheDirectory
		{
			get
			{
				return this.m_CacheDirectory;
			}
		}

		// Token: 0x17001A56 RID: 6742
		// (get) Token: 0x06005E03 RID: 24067 RVA: 0x002CD065 File Offset: 0x002CB265
		// (set) Token: 0x06005E04 RID: 24068 RVA: 0x002CD06D File Offset: 0x002CB26D
		bool ISPFileSystemCache.Enabled
		{
			get
			{
				return this.Enabled;
			}
			set
			{
				this.Enabled = value;
			}
		}

		// Token: 0x17001A57 RID: 6743
		// (get) Token: 0x06005E05 RID: 24069 RVA: 0x002CD076 File Offset: 0x002CB276
		internal ISPFileSystemCache ISPFSCache
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06005E06 RID: 24070 RVA: 0x002CD07C File Offset: 0x002CB27C
		private SPPersistedObject FetchObjectFromFileSystem(Guid id)
		{
			SPPersistedObjectContainerFields sppersistedObjectContainerFields;
			return this.FetchObjectFromFileSystem(id, false, out sppersistedObjectContainerFields);
		}

		// Token: 0x06005E07 RID: 24071 RVA: 0x002CD094 File Offset: 0x002CB294
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		private SPPersistedObject FetchObjectFromFileSystem(Guid id, bool idFieldsOnly, out SPPersistedObjectContainerFields fields)
		{
			SPPersistedObject sppersistedObject = null;
			fields = default(SPPersistedObjectContainerFields);
			FileInfo fileInfoFromId = this.GetFileInfoFromId(id);
			try
			{
				SPMonitoredScope spmonitoredScope2;
				SPMonitoredScope spmonitoredScope = (spmonitoredScope2 = new SPMonitoredScope(TaggingUtilities.ReserveTag(7612191U), ULSCat.msoulscat_WSS_ConfigCache, TraceSeverity.Verbose, string.Format(CultureInfo.InvariantCulture, "FetchObjectFromFileSystem: Fetching object [{0}], IdFieldsOnly = [{1}].", new object[] { id, idFieldsOnly }), new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}));
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						if (!fileInfoFromId.Exists)
						{
							return null;
						}
						using (FileStream fileStream = SPServer.OpenFile(fileInfoFromId, false))
						{
							if (fileStream == null)
							{
								return null;
							}
							using (XmlTextReader xmlTextReader = new XmlTextReader(fileStream))
							{
								xmlTextReader.MoveToContent();
								Guid guid = new Guid(xmlTextReader.GetAttribute("id"));
								Guid guid2 = new Guid(xmlTextReader.GetAttribute("parentId"));
								Guid guid3 = new Guid(xmlTextReader.GetAttribute("classId"));
								string text = XmlConvert.DecodeName(xmlTextReader.GetAttribute("name"));
								SPObjectStatus spobjectStatus = (SPObjectStatus)int.Parse(xmlTextReader.GetAttribute("status"), NumberFormatInfo.InvariantInfo);
								long num = long.Parse(xmlTextReader.GetAttribute("version"), NumberFormatInfo.InvariantInfo);
								fields = new SPPersistedObjectContainerFields(guid, guid2, guid3, spobjectStatus, num, text);
								if (!idFieldsOnly)
								{
									xmlTextReader.Read();
									if (xmlTextReader.IsStartElement() && xmlTextReader.Name == SPConstants.SerializedObjectElement)
									{
										using (XmlReader xmlReader = xmlTextReader.ReadSubtree())
										{
											XElement xelement = XElement.Load(xmlReader);
											sppersistedObject = (SPPersistedObject)SPPersistedObject.GetInstance(xelement, guid3, this.m_ConfigurationDatabase.AutoResolveMissingTypes);
											if (sppersistedObject != null)
											{
												sppersistedObject.Initialize(this.m_ConfigurationDatabase, guid, guid2, text, spobjectStatus, num, xelement);
												this.VerifyDeserialization(sppersistedObject, xelement);
											}
											goto IL_01DE;
										}
									}
									throw new FormatException(string.Format("Improperly formed config  XML for SPPersistedObject {0}: -- expected <object> element.", id));
								}
								IL_01DE:;
							}
						}
					}
				}
				finally
				{
					if (spmonitoredScope2 != null)
					{
						((IDisposable)spmonitoredScope2).Dispose();
					}
				}
				if (sppersistedObject != null && !idFieldsOnly)
				{
					SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(sppersistedObject.Id, sppersistedObject.GetType().GUID.ToString(), sppersistedObject.Name, SPPersistedObjectOperation.FetchObjectFromFileSystem, 0, spmonitoredScope);
				}
			}
			catch (UnauthorizedAccessException)
			{
				sppersistedObject = null;
			}
			catch (XmlException)
			{
				sppersistedObject = null;
			}
			catch (FileNotFoundException)
			{
				sppersistedObject = null;
			}
			catch (DirectoryNotFoundException)
			{
				sppersistedObject = null;
			}
			catch (Exception)
			{
				sppersistedObject = null;
				throw;
			}
			return sppersistedObject;
		}

		// Token: 0x06005E08 RID: 24072 RVA: 0x002CD404 File Offset: 0x002CB604
		private void VerifyDeserialization(SPPersistedObject obj, XElement oldState)
		{
			try
			{
				ULSTraceLevel ulstraceLevel = ULSTraceLevel.Verbose;
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel))
				{
					XmlDocument stateXml = obj.GetStateXml(false);
					string text = oldState.ToString();
					XElement xelement;
					string text2;
					using (XmlNodeReader xmlNodeReader = new XmlNodeReader(stateXml))
					{
						xelement = XElement.Load(xmlNodeReader);
						text2 = xelement.ToString();
					}
					if (!XNode.DeepEquals(oldState, xelement))
					{
						ULS.SendTraceTag(8128289U, ULSCat.msoulscat_WSS_ConfigCache, ulstraceLevel, "Reserialized XML document not equal to original XML source: old [{0}] != new [{1}]", new object[] { text, text2 });
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06005E09 RID: 24073 RVA: 0x002CD4AC File Offset: 0x002CB6AC
		private void PutObjectInFileSystem(SPPersistedObject obj)
		{
			object[] array = new object[SPConstants.ObjectTableColumns];
			int num = 0;
			array[num++] = obj.Id;
			array[num++] = obj.ParentId;
			array[num++] = obj.GetType().GUID;
			array[num++] = XmlConvert.EncodeLocalName(obj.Name);
			array[num++] = (int)obj.Status;
			array[num++] = obj.Version.ToString(NumberFormatInfo.InvariantInfo);
			try
			{
				SPMonitoredScope spmonitoredScope2;
				SPMonitoredScope spmonitoredScope = (spmonitoredScope2 = new SPMonitoredScope(false, TaggingUtilities.ReserveTag(7612192U), ULSCat.msoulscat_WSS_ConfigCache, SPDiagnosticsService.TraceSeverityToULSTraceSeverity(TraceSeverity.Medium), string.Format(CultureInfo.InvariantCulture, "PutObjectInFileSystem: Storing object [{0}] with id [{1}] and version [{2}].", new object[] { obj, obj.Id, obj.Version }), true, true, true, null, new ISPScopedPerformanceMonitor[]
				{
					new SPCPUCycleCounter()
				}));
				try
				{
					using (SecurityContext.RevertToSelf())
					{
						string fullName = this.GetFileInfoFromId(obj.Id).FullName;
						FileInfo fileInfo = new FileInfo(fullName + ".tmp");
						using (StreamWriter streamWriter = new StreamWriter(SPServer.OpenFile(fileInfo, true)))
						{
							streamWriter.WriteLine(SPFileSystemCache.s_ObjectFileDeclaration);
							streamWriter.WriteLine(SPFileSystemCache.s_XmlFormatString, array);
							streamWriter.WriteLine(obj.GetStateXml().InnerXml);
							streamWriter.WriteLine("</PersistedObject>");
							streamWriter.Flush();
						}
						SPServer.CopyFile(fileInfo, fullName, true);
						SPServer.DeleteFileOrDirectory(new FileInfo(fullName + ".tmp"));
					}
				}
				finally
				{
					if (spmonitoredScope2 != null)
					{
						((IDisposable)spmonitoredScope2).Dispose();
					}
				}
				SPPersistedObjectStatisticsProvider.LogSPPersistedObjectStatistic(obj.Id, obj.GetType().GUID.ToString(), obj.Name, SPPersistedObjectOperation.PutObjectInFileSystem, 0, spmonitoredScope);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1719040053U, ULSCat.msoulscat_WSS_ConfigCache, ULSTraceLevel.Medium, "An item could not be added to the configuration file system cache.  The item will be placed in the cache on the next fetch. {0}", new object[] { ex.ToString() });
			}
		}

		// Token: 0x06005E0A RID: 24074 RVA: 0x002CD738 File Offset: 0x002CB938
		private FileInfo GetFileInfoFromId(Guid objectId)
		{
			string cacheDirectory = this.m_CacheDirectory;
			new FileIOPermission(FileIOPermissionAccess.Read, cacheDirectory).Assert();
			return new FileInfo(cacheDirectory + objectId.ToString() + ".xml");
		}

		// Token: 0x040038B5 RID: 14517
		private static string s_ObjectFileDeclaration = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"no\" ?>";

		// Token: 0x040038B6 RID: 14518
		private static string s_XmlFormatString = "<PersistedObject id=\"{0}\" parentId=\"{1}\" classId=\"{2}\" name=\"{3}\" status=\"{4}\" version=\"{5}\">";

		// Token: 0x040038B7 RID: 14519
		private string m_CacheDirectory;

		// Token: 0x040038B8 RID: 14520
		private SPConfigurationDatabase m_ConfigurationDatabase;

		// Token: 0x040038B9 RID: 14521
		internal static readonly Guid s_SPEED_ConfigCache_tryDirectConfigCacheFileDeleteKillSwitch = new Guid("3200b23f-6db8-4465-97a9-552cfc5de31d");
	}
}
