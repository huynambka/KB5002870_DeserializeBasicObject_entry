using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Help
{
	// Token: 0x02001ADA RID: 6874
	internal class HelpCabImporter
	{
		// Token: 0x170053FF RID: 21503
		// (get) Token: 0x0601120D RID: 70157 RVA: 0x006A3134 File Offset: 0x006A1334
		// (set) Token: 0x0601120E RID: 70158 RVA: 0x006A313C File Offset: 0x006A133C
		public string CabFile
		{
			get
			{
				return this.m_CabFile;
			}
			set
			{
				this.m_CabFile = value;
			}
		}

		// Token: 0x17005400 RID: 21504
		// (get) Token: 0x0601120F RID: 70159 RVA: 0x006A3145 File Offset: 0x006A1345
		// (set) Token: 0x06011210 RID: 70160 RVA: 0x006A314D File Offset: 0x006A134D
		public string ManifestFilePath
		{
			get
			{
				return this.m_ManifestFilePath;
			}
			set
			{
				this.m_ManifestFilePath = value;
			}
		}

		// Token: 0x17005401 RID: 21505
		// (get) Token: 0x06011211 RID: 70161 RVA: 0x006A3156 File Offset: 0x006A1356
		// (set) Token: 0x06011212 RID: 70162 RVA: 0x006A315E File Offset: 0x006A135E
		public string ContentDir
		{
			get
			{
				return this.m_ContentDir;
			}
			set
			{
				this.m_ContentDir = value;
			}
		}

		// Token: 0x17005402 RID: 21506
		// (get) Token: 0x06011213 RID: 70163 RVA: 0x006A3167 File Offset: 0x006A1367
		// (set) Token: 0x06011214 RID: 70164 RVA: 0x006A316F File Offset: 0x006A136F
		public string MetadataDir
		{
			get
			{
				return this.m_MetadataDir;
			}
			set
			{
				this.m_MetadataDir = value;
			}
		}

		// Token: 0x17005403 RID: 21507
		// (get) Token: 0x06011215 RID: 70165 RVA: 0x006A3178 File Offset: 0x006A1378
		// (set) Token: 0x06011216 RID: 70166 RVA: 0x006A3180 File Offset: 0x006A1380
		public string TempDir
		{
			get
			{
				return this.m_TempDir;
			}
			set
			{
				this.m_TempDir = value;
			}
		}

		// Token: 0x17005404 RID: 21508
		// (get) Token: 0x06011217 RID: 70167 RVA: 0x006A3189 File Offset: 0x006A1389
		// (set) Token: 0x06011218 RID: 70168 RVA: 0x006A3191 File Offset: 0x006A1391
		public HelpImportThrottlingMode ThrottlingMode
		{
			get
			{
				return this.m_throttlingMode;
			}
			set
			{
				this.m_throttlingMode = value;
			}
		}

		// Token: 0x06011219 RID: 70169 RVA: 0x006A319A File Offset: 0x006A139A
		public HelpCabImporter(SPList helpLibrary)
		{
			this.m_HelpLib = helpLibrary;
			this.m_hasBeenValidated = false;
			this.LoadHelpContentTypes();
		}

		// Token: 0x0601121A RID: 70170 RVA: 0x006A31B8 File Offset: 0x006A13B8
		internal void ExtractCab()
		{
			try
			{
				using (SPRequest request = SPFarm.Request)
				{
					request.ExtractFilesFromCabinet(this.m_TempDir, this.m_CabFile);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1630629487U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { ex.ToString() });
			}
			this.ValidateExtractedCabFolder();
		}

		// Token: 0x0601121B RID: 70171 RVA: 0x006A3238 File Offset: 0x006A1438
		internal void ValidateExtractedCabFolder()
		{
			this.m_hasBeenValidated = true;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SPResource.GetString("HelpUnableToProcessCabInManifDir", new object[0]));
			string[] files = Directory.GetFiles(this.TempDir, "*.manifest.xml");
			if (files.Length == 0)
			{
				stringBuilder.Append(SPResource.GetString("HelpManifFileNotFoundOnFileSys", new object[] { this.TempDir }));
				throw new SPException(stringBuilder.ToString());
			}
			this.m_ManifestFilePath = files[0];
			string text = Path.Combine(this.TempDir, "content");
			string text2 = Path.Combine(this.TempDir, "metadata");
			if (!Directory.Exists(text) || !Directory.Exists(text2))
			{
				stringBuilder.Append(SPResource.GetString("HelpReqSubdirMetadataOrContent", new object[] { this.TempDir }));
				throw new SPException(stringBuilder.ToString());
			}
			this.m_ContentDir = Path.Combine(this.TempDir, "content");
			this.m_MetadataDir = Path.Combine(this.TempDir, "metadata");
		}

		// Token: 0x0601121C RID: 70172 RVA: 0x006A3348 File Offset: 0x006A1548
		internal void LoadData()
		{
			if (!this.m_hasBeenValidated)
			{
				this.ValidateExtractedCabFolder();
			}
			this.InitializeThrottling();
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(this.m_ManifestFilePath))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			Dictionary<string, HelpItem> dictionary;
			Hashtable collectionProperties;
			try
			{
				this.allHelpItems = this.ReadCabManifest(xmlDocument, out dictionary);
				collectionProperties = this.GetCollectionProperties(xmlDocument);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1702259255U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { SPResource.GetString("HelpErrorProcessingFile", new object[]
				{
					this.m_ManifestFilePath,
					"\n",
					ex.ToString()
				}) });
				throw;
			}
			SPFolder spfolder = this.m_HelpLib.RootFolder.SubFolders.GetFolderByUrl((string)collectionProperties["Name"]);
			if (spfolder != null)
			{
				spfolder.Delete();
			}
			try
			{
				spfolder = HelpCabImporter.AddHelpFolder(this.m_HelpLib.RootFolder, (string)collectionProperties["Name"], collectionProperties);
				this.resources = new StringBuilder();
				string valueOfRequiredParameter = HelpCabImporter.GetValueOfRequiredParameter(xmlDocument, "rootCategory");
				this.FillSPFolder(spfolder, valueOfRequiredParameter);
				dictionary.Remove(valueOfRequiredParameter);
				int count = this.allHelpItems[valueOfRequiredParameter].Children.Count;
				foreach (KeyValuePair<string, HelpItem> keyValuePair in dictionary)
				{
					try
					{
						this.AddAssetToFolder(spfolder, keyValuePair.Key, count);
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(1681142833U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { SPResource.GetString("HelpErrorImportingItemWithId", new object[]
						{
							keyValuePair.Key,
							"\n",
							ex2.ToString()
						}) });
						throw;
					}
				}
				spfolder.Properties["HelpResources"] = this.resources.ToString();
				spfolder.Update();
			}
			catch
			{
				if (spfolder != null)
				{
					spfolder.Delete();
				}
				throw;
			}
		}

		// Token: 0x0601121D RID: 70173 RVA: 0x006A35F0 File Offset: 0x006A17F0
		private Dictionary<string, HelpItem> ReadCabManifest(XmlDocument manifestFile, out Dictionary<string, HelpItem> itemsNotInHierarchy)
		{
			if (manifestFile == null)
			{
				throw new ArgumentNullException("manifestFile");
			}
			if (!this.m_hasBeenValidated)
			{
				this.ValidateExtractedCabFolder();
			}
			Dictionary<string, HelpItem> dictionary = new Dictionary<string, HelpItem>();
			itemsNotInHierarchy = new Dictionary<string, HelpItem>();
			foreach (object obj in manifestFile.SelectNodes("/helpCollection/helpItems/helpItem"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.FirstChild != null)
				{
					string innerText = xmlNode.FirstChild.InnerText;
					HelpItem helpItem;
					if (!dictionary.ContainsKey(innerText))
					{
						helpItem = new HelpItem();
						helpItem.MetadataDoc = this.GetXmlDocument(innerText);
						dictionary[innerText] = helpItem;
					}
					else
					{
						helpItem = dictionary[innerText];
					}
					XmlNodeList xmlNodeList = xmlNode.SelectNodes("parents/parent");
					if (xmlNodeList == null || xmlNodeList.Count < 1)
					{
						if (!itemsNotInHierarchy.ContainsKey(innerText))
						{
							itemsNotInHierarchy.Add(innerText, helpItem);
						}
					}
					else
					{
						foreach (object obj2 in xmlNodeList)
						{
							XmlNode xmlNode2 = (XmlNode)obj2;
							string innerText2 = xmlNode2.InnerText;
							XmlAttribute xmlAttribute = xmlNode2.Attributes["sortOrder"];
							HelpItem helpItem2;
							if (!dictionary.ContainsKey(innerText2))
							{
								helpItem2 = new HelpItem();
								helpItem2.MetadataDoc = this.GetXmlDocument(innerText2);
								dictionary[innerText2] = helpItem2;
							}
							else
							{
								helpItem2 = dictionary[innerText2];
							}
							if (!helpItem2.Children.ContainsKey(innerText) && xmlAttribute != null)
							{
								int num;
								if (int.TryParse(xmlAttribute.Value, out num))
								{
									helpItem2.Children.Add(innerText, num);
								}
								else
								{
									helpItem2.Children.Add(innerText, 0);
								}
							}
						}
					}
					foreach (object obj3 in xmlNode.SelectNodes("relatedItemsPointingToMe/item"))
					{
						XmlNode xmlNode3 = (XmlNode)obj3;
						string innerText3 = xmlNode3.InnerText;
						HelpItem helpItem3;
						if (!dictionary.ContainsKey(innerText3))
						{
							helpItem3 = new HelpItem();
							helpItem3.MetadataDoc = this.GetXmlDocument(innerText3);
							dictionary[innerText3] = helpItem3;
						}
						else
						{
							helpItem3 = dictionary[innerText3];
						}
						if (!helpItem3.SeeAlso.Contains(innerText))
						{
							helpItem3.SeeAlso.Add(innerText);
						}
						if (helpItem3.MetadataDoc.DocumentElement.Name.Equals("helpcontext", StringComparison.OrdinalIgnoreCase) && helpItem3.MetadataDoc.DocumentElement["url"] == null)
						{
							if (string.IsNullOrEmpty(helpItem.ContextKey))
							{
								helpItem.ContextKey = HelpCabImporter.GetValueOfRequiredParameter(helpItem3.MetadataDoc, "name");
							}
							else
							{
								helpItem.ContextKey = helpItem.ContextKey + ";# " + HelpCabImporter.GetValueOfRequiredParameter(helpItem3.MetadataDoc, "name");
							}
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0601121E RID: 70174 RVA: 0x006A3940 File Offset: 0x006A1B40
		private void InitializeThrottling()
		{
			if (this.ThrottlingMode == HelpImportThrottlingMode.Provisioning)
			{
				this.m_numItemsImportedPerThrottlingOperation = 37;
				this.m_throttlingSleepDuration = 3001;
			}
			else
			{
				this.m_numItemsImportedPerThrottlingOperation = 74;
				this.m_throttlingSleepDuration = (int)Math.Floor(1500.5);
			}
			this.m_numImportedItemsInThisSession = 0;
		}

		// Token: 0x0601121F RID: 70175 RVA: 0x006A398E File Offset: 0x006A1B8E
		private void UpdateThrottling()
		{
			if (this.m_numImportedItemsInThisSession == this.m_numItemsImportedPerThrottlingOperation)
			{
				this.m_numImportedItemsInThisSession = 0;
				Thread.Sleep(this.m_throttlingSleepDuration);
				return;
			}
			this.m_numImportedItemsInThisSession++;
		}

		// Token: 0x06011220 RID: 70176 RVA: 0x006A39BF File Offset: 0x006A1BBF
		private void AddAssetIdToResourcesList(string assetId)
		{
			if (string.IsNullOrEmpty(assetId))
			{
				return;
			}
			if (this.resources.Length > 0)
			{
				this.resources.Append(";#");
			}
			this.resources.Append(assetId);
		}

		// Token: 0x06011221 RID: 70177 RVA: 0x006A39F6 File Offset: 0x006A1BF6
		public void DeleteTempDir()
		{
			Directory.Delete(this.m_TempDir, true);
		}

		// Token: 0x06011222 RID: 70178 RVA: 0x006A3A04 File Offset: 0x006A1C04
		private void FillSPFolder(SPFolder folder, string assetId)
		{
			HelpItem helpItem = this.allHelpItems[assetId];
			foreach (KeyValuePair<string, int> keyValuePair in helpItem.Children)
			{
				try
				{
					SPFolder spfolder = this.AddAssetToFolder(folder, keyValuePair.Key, keyValuePair.Value);
					this.UpdateThrottling();
					if (spfolder != null)
					{
						this.FillSPFolder(spfolder, keyValuePair.Key);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1681142834U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { SPResource.GetString("HelpErrorImportingItemWithId", new object[]
					{
						keyValuePair.Key,
						"\n",
						ex.ToString()
					}) });
					throw;
				}
			}
		}

		// Token: 0x06011223 RID: 70179 RVA: 0x006A3AFC File Offset: 0x006A1CFC
		private SPFolder AddAssetToFolder(SPFolder folder, string asset, int sortOrder)
		{
			SPFolder spfolder = null;
			HelpItem helpItem = this.allHelpItems[asset];
			XmlDocument metadataDoc = helpItem.MetadataDoc;
			XmlElement xmlElement = metadataDoc.DocumentElement["contentFileExtension"];
			string text;
			if (xmlElement == null)
			{
				text = null;
			}
			else
			{
				string text2 = "." + xmlElement.InnerText;
				text = asset + text2;
			}
			string text3;
			if ((text3 = metadataDoc.DocumentElement.Name.ToUpperInvariant()) != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6010dca-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6010dca-1 = new Dictionary<string, int>(6)
					{
						{ "HELPTOPIC", 0 },
						{ "HELPIMAGE", 1 },
						{ "HELPSCRIPT", 2 },
						{ "HELPCSS", 3 },
						{ "HELPCATEGORY", 4 },
						{ "HELPCONTEXT", 5 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6010dca-1.TryGetValue(text3, out num))
				{
					Hashtable hashtable;
					switch (num)
					{
					case 0:
					{
						hashtable = this.GetTopicProperties(metadataDoc);
						hashtable["HelpSeeAlso"] = HelpCabImporter.CreateSeeAlsoString(helpItem.SeeAlso);
						if (!string.IsNullOrEmpty(helpItem.ContextKey))
						{
							if (!string.IsNullOrEmpty(hashtable["HelpContextKey"].ToString()))
							{
								Hashtable hashtable2;
								object obj;
								(hashtable2 = hashtable)[obj = "HelpContextKey"] = hashtable2[obj] + ";# " + helpItem.ContextKey;
							}
							else
							{
								hashtable["HelpContextKey"] = helpItem.ContextKey;
							}
						}
						hashtable["HelpItemOrder"] = sortOrder;
						using (FileStream fileStream = File.Open(Path.Combine(this.m_ContentDir, text), FileMode.Open, FileAccess.Read, FileShare.None))
						{
							HelpCabImporter.AddHelpFile(folder, text, fileStream, hashtable);
							return spfolder;
						}
						break;
					}
					case 1:
						break;
					case 2:
						goto IL_0215;
					case 3:
					{
						hashtable = this.GetMediaProperties(metadataDoc);
						hashtable["HelpItemOrder"] = sortOrder;
						using (FileStream fileStream2 = File.Open(Path.Combine(this.m_ContentDir, text), FileMode.Open, FileAccess.Read, FileShare.None))
						{
							HelpCabImporter.AddHelpFile(folder, text, fileStream2, hashtable);
						}
						this.AddAssetIdToResourcesList((string)hashtable["HelpAssetId"]);
						return spfolder;
					}
					case 4:
						hashtable = this.GetCategoryProperties(metadataDoc);
						if (!string.IsNullOrEmpty(helpItem.ContextKey))
						{
							if (!string.IsNullOrEmpty(hashtable["HelpContextKey"].ToString()))
							{
								Hashtable hashtable3;
								object obj2;
								(hashtable3 = hashtable)[obj2 = "HelpContextKey"] = hashtable3[obj2] + ";# " + helpItem.ContextKey;
							}
							else
							{
								hashtable["HelpContextKey"] = helpItem.ContextKey;
							}
						}
						hashtable["HelpItemOrder"] = sortOrder;
						return HelpCabImporter.AddHelpFolder(folder, asset, hashtable);
					case 5:
					{
						hashtable = this.GetTopicProperties(metadataDoc);
						hashtable["HelpContextKey"] = helpItem.ContextKey;
						string valueOfRequiredParameter = HelpCabImporter.GetValueOfRequiredParameter(metadataDoc, "name");
						XmlElement xmlElement2 = metadataDoc.DocumentElement["url"];
						if (xmlElement2 != null)
						{
							string innerText = xmlElement2.InnerText;
							string text4 = string.Format(CultureInfo.InvariantCulture, "\r\n                            <!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">\r\n                            <html>\r\n                            <head>\r\n                            <title>{0}</title>\r\n                            <meta http-equiv=\"REFRESH\" content=\"0;url={1}\"></HEAD>\r\n                            <BODY>\r\n                            </BODY>\r\n                            </HTML>\r\n                            ", new object[] { valueOfRequiredParameter, innerText });
							using (MemoryStream memoryStream = new MemoryStream(Encoding.Default.GetBytes(text4)))
							{
								HelpCabImporter.AddHelpFile(folder, valueOfRequiredParameter + ".htm", memoryStream, hashtable);
							}
							return spfolder;
						}
						return spfolder;
					}
					default:
						return spfolder;
					}
					hashtable = this.GetMediaProperties(metadataDoc);
					hashtable["HelpItemOrder"] = sortOrder;
					using (FileStream fileStream3 = File.Open(Path.Combine(this.m_ContentDir, text), FileMode.Open, FileAccess.Read, FileShare.None))
					{
						HelpCabImporter.AddHelpFile(folder, text, fileStream3, hashtable);
						return spfolder;
					}
					IL_0215:
					hashtable = this.GetMediaProperties(metadataDoc);
					hashtable["HelpItemOrder"] = sortOrder;
					using (FileStream fileStream4 = File.Open(Path.Combine(this.m_ContentDir, text), FileMode.Open, FileAccess.Read, FileShare.None))
					{
						HelpCabImporter.AddHelpFile(folder, text, fileStream4, hashtable);
					}
					this.AddAssetIdToResourcesList((string)hashtable["HelpAssetId"]);
				}
			}
			return spfolder;
		}

		// Token: 0x06011224 RID: 70180 RVA: 0x006A3F58 File Offset: 0x006A2158
		private XmlDocument GetXmlDocument(string asset)
		{
			XmlDocument xmlDocument = new XmlDocument();
			try
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(Path.Combine(this.m_MetadataDir, asset + ".xml")))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
			}
			catch (IOException)
			{
				ULS.SendTraceTag(1681142835U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { SPResource.GetString("HelpManifFileNotFoundOnFileSys", new object[] { Path.Combine(this.m_MetadataDir, asset + ".xml") }) });
				throw;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1681142836U, ULSCat.msoulscat_WSS_ServerHelp, ULSTraceLevel.Medium, "{0}", new object[] { SPResource.GetString("HelpErrorProcessingFile", new object[]
				{
					Path.Combine(this.m_MetadataDir, asset + ".xml"),
					"\n",
					ex.ToString()
				}) });
				throw;
			}
			return xmlDocument;
		}

		// Token: 0x06011225 RID: 70181 RVA: 0x006A408C File Offset: 0x006A228C
		private static SPFolder AddHelpFolder(SPFolder parent, string name, Hashtable properties)
		{
			SPFolder spfolder = parent.SubFolders.Add(name);
			HelpCabImporter.SetItemProperties(spfolder.Properties, properties);
			spfolder.Update();
			return spfolder;
		}

		// Token: 0x06011226 RID: 70182 RVA: 0x006A40BC File Offset: 0x006A22BC
		private static SPFile AddHelpFile(SPFolder parent, string fileUrl, Stream file, Hashtable properties)
		{
			SPFile spfile = parent.Files.Add(fileUrl, file, properties, true);
			if (spfile.CheckOutType != SPFile.SPCheckOutType.None)
			{
				spfile.CheckIn(SPResource.GetString("HelpAssetCheckedInByCabImporter", new object[0]));
			}
			return spfile;
		}

		// Token: 0x06011227 RID: 70183 RVA: 0x006A40FC File Offset: 0x006A22FC
		private static void SetItemProperties(Hashtable itemProperties, Hashtable properties)
		{
			foreach (object obj in properties)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				itemProperties[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
		}

		// Token: 0x06011228 RID: 70184 RVA: 0x006A4160 File Offset: 0x006A2360
		private static string CreateSeeAlsoString(List<string> seeAlsoList)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in seeAlsoList)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(";#");
				}
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06011229 RID: 70185 RVA: 0x006A41D0 File Offset: 0x006A23D0
		private Hashtable GetTopicProperties(XmlDocument assetMetadata)
		{
			Hashtable hashtable = new Hashtable();
			string text = "";
			foreach (object obj in assetMetadata.SelectNodes("/helpTopic/keywords/keyword"))
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (!string.IsNullOrEmpty(text))
				{
					text += ";#";
				}
				text += xmlNode.InnerText;
			}
			hashtable["Name"] = HelpCabImporter.GetValueOfRequiredParameter(assetMetadata, "id");
			hashtable["vti_title"] = HelpCabImporter.GetValueOfRequiredParameter(assetMetadata, "name");
			hashtable["HelpAssetId"] = HelpCabImporter.GetValueOfRequiredParameter(assetMetadata, "id");
			hashtable["Comments"] = "";
			hashtable["Keywords"] = text;
			hashtable["HelpSeeAlso"] = "";
			hashtable["HelpContextKey"] = HelpCabImporter.GetValueOfMultiValuedParameter(assetMetadata, "/helpTopic/contextKeys/contextKey");
			hashtable["ContentTypeId"] = this.helpTopicId.ToString();
			hashtable["HelpItemOrder"] = 0;
			return hashtable;
		}

		// Token: 0x0601122A RID: 70186 RVA: 0x006A430C File Offset: 0x006A250C
		private Hashtable GetMediaProperties(XmlDocument assetMetadata)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["Name"] = HelpCabImporter.GetValueOfRequiredParameter(assetMetadata, "id");
			hashtable["vti_title"] = HelpCabImporter.GetValueOfRequiredParameter(assetMetadata, "name");
			hashtable["HelpAssetId"] = HelpCabImporter.GetValueOfRequiredParameter(assetMetadata, "id");
			hashtable["ContentTypeId"] = this.helpMediaFileId.ToString();
			hashtable["HelpItemOrder"] = 0;
			return hashtable;
		}

		// Token: 0x0601122B RID: 70187 RVA: 0x006A4390 File Offset: 0x006A2590
		private Hashtable GetCategoryProperties(XmlDocument assetMetadata)
		{
			Hashtable hashtable = new Hashtable();
			hashtable["Name"] = HelpCabImporter.GetValueOfRequiredParameter(assetMetadata, "id");
			hashtable["vti_title"] = HelpCabImporter.GetValueOfRequiredParameter(assetMetadata, "name");
			hashtable["HelpAssetId"] = HelpCabImporter.GetValueOfRequiredParameter(assetMetadata, "id");
			hashtable["Comments"] = "";
			hashtable["Keywords"] = "";
			hashtable["HelpContextKey"] = HelpCabImporter.GetValueOfMultiValuedParameter(assetMetadata, "/helpCategory/contextKeys/contextKey");
			hashtable["ContentTypeId"] = this.helpCategoryId.ToString();
			hashtable["HelpItemOrder"] = 0;
			return hashtable;
		}

		// Token: 0x0601122C RID: 70188 RVA: 0x006A444C File Offset: 0x006A264C
		private Hashtable GetCollectionProperties(XmlDocument manifestDocument)
		{
			Hashtable hashtable = new Hashtable();
			string text = HelpCabImporter.GetValueOfOptionalParameter(manifestDocument, "lcid", string.Empty);
			if (string.IsNullOrEmpty(text))
			{
				text = HelpCabImporter.GetValueOfMultiValuedParameter(manifestDocument, "/helpCollection/lcids/lcid");
			}
			if (string.IsNullOrEmpty(text))
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
				{
					SPResource.GetString("HelpUnableToProcessCabInManifDir", new object[0]),
					SPResource.GetString("HelpMissingRequiredParameter", new object[] { "LCID" })
				});
				throw new SPException(text2);
			}
			string valueOfRequiredParameter = HelpCabImporter.GetValueOfRequiredParameter(manifestDocument, "name");
			string text3 = HelpCabImporter.GetValueOfOptionalParameter(manifestDocument, "product", string.Empty);
			if (string.IsNullOrEmpty(text3))
			{
				text3 = valueOfRequiredParameter;
			}
			if (string.IsNullOrEmpty(text3))
			{
				string text4 = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
				{
					SPResource.GetString("HelpUnableToProcessCabInManifDir", new object[0]),
					SPResource.GetString("HelpMissingRequiredParameter", new object[] { "Product" })
				});
				throw new SPException(text4);
			}
			int num;
			bool majorVersion = HelpCabImporter.GetMajorVersion(manifestDocument, out num);
			HelpItem helpItem = this.allHelpItems[HelpCabImporter.GetValueOfRequiredParameter(manifestDocument, "rootCategory")];
			string valueOfRequiredParameter2 = HelpCabImporter.GetValueOfRequiredParameter(helpItem.MetadataDoc, "name");
			hashtable["Name"] = string.Format(CultureInfo.InvariantCulture, "{0}.{1}{2}", new object[]
			{
				valueOfRequiredParameter,
				text.Replace(";#", "."),
				majorVersion ? ("." + num) : ""
			});
			hashtable["vti_title"] = valueOfRequiredParameter2;
			hashtable["HelpResources"] = "";
			hashtable["HelpCollectionProduct"] = text3;
			hashtable["HelpLocaleId"] = text;
			hashtable["HelpCollectionId"] = HelpCabImporter.GetValueOfRequiredParameter(manifestDocument, "id");
			hashtable["HelpBrandingImage"] = HelpCabImporter.GetValueOfOptionalParameter(manifestDocument, "brandingImage", "");
			if (majorVersion)
			{
				hashtable["HelpCollectionVersion"] = num;
			}
			XmlNode xmlNode = manifestDocument.DocumentElement["hosting"];
			if (xmlNode != null)
			{
				XmlAttribute xmlAttribute = xmlNode.Attributes["officeOnline"];
				if (xmlAttribute != null)
				{
					bool flag;
					if (bool.TryParse(xmlAttribute.Value, out flag))
					{
						hashtable["HelpCollectionIsOfficeOnlineHelp"] = flag.ToString(CultureInfo.InvariantCulture);
					}
					else
					{
						hashtable["HelpCollectionIsOfficeOnlineHelp"] = false.ToString(CultureInfo.InvariantCulture);
					}
				}
			}
			else
			{
				hashtable["HelpCollectionIsOfficeOnlineHelp"] = true.ToString(CultureInfo.InvariantCulture);
			}
			XmlNode xmlNode2 = manifestDocument.DocumentElement["enabled"];
			if (xmlNode2 != null)
			{
				XmlAttribute xmlAttribute2 = xmlNode2.Attributes["onByDefault"];
				if (xmlAttribute2 != null)
				{
					bool flag2;
					if (bool.TryParse(xmlAttribute2.Value, out flag2))
					{
						hashtable["HelpCollectionIsOnByDefault"] = flag2.ToString(CultureInfo.InvariantCulture);
					}
					else
					{
						hashtable["HelpCollectionIsOnByDefault"] = false.ToString(CultureInfo.InvariantCulture);
					}
				}
			}
			else
			{
				hashtable["HelpCollectionIsOnByDefault"] = true.ToString(CultureInfo.InvariantCulture);
			}
			hashtable["HelpCollectionsOverride"] = HelpCabImporter.GetValueOfOptionalParameter(manifestDocument, "overriddenCollection", "");
			hashtable["HelpCollectionOnlineSearchUrl"] = HelpCabImporter.GetValueOfOptionalParameter(manifestDocument, "onlineSearchUrl", "");
			hashtable["HelpCollectionOnlineBrowseUrl"] = HelpCabImporter.GetValueOfOptionalParameter(manifestDocument, "onlineBrowseUrl", "");
			hashtable["ContentTypeId"] = this.helpCollectionId.ToString();
			hashtable["HelpItemOrder"] = 0;
			return hashtable;
		}

		// Token: 0x0601122D RID: 70189 RVA: 0x006A4814 File Offset: 0x006A2A14
		private static string GetValueOfOptionalParameter(XmlDocument manifestDocument, string field, string defaultValue)
		{
			XmlNode xmlNode = manifestDocument.DocumentElement[field];
			if (xmlNode != null)
			{
				return xmlNode.InnerText;
			}
			return defaultValue;
		}

		// Token: 0x0601122E RID: 70190 RVA: 0x006A483C File Offset: 0x006A2A3C
		private static string GetValueOfRequiredParameter(XmlDocument manifestDocument, string field)
		{
			XmlNode xmlNode = manifestDocument.DocumentElement[field];
			if (xmlNode != null)
			{
				return xmlNode.InnerText;
			}
			string text = string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
			{
				SPResource.GetString("HelpUnableToProcessCabInManifDir", new object[0]),
				SPResource.GetString("HelpMissingRequiredParameter", new object[] { field })
			});
			throw new SPException(text);
		}

		// Token: 0x0601122F RID: 70191 RVA: 0x006A48AC File Offset: 0x006A2AAC
		private static string GetValueOfMultiValuedParameter(XmlDocument manifestDocument, string fieldsPath)
		{
			string text = string.Empty;
			XmlNodeList xmlNodeList = manifestDocument.SelectNodes(fieldsPath);
			if (xmlNodeList != null && xmlNodeList.Count > 0)
			{
				foreach (object obj in xmlNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					string innerText = xmlNode.InnerText;
					if (string.IsNullOrEmpty(text))
					{
						text = innerText;
					}
					else if (!string.IsNullOrEmpty(innerText) && !text.Contains(innerText))
					{
						text = text + ";# " + innerText;
					}
				}
			}
			return text;
		}

		// Token: 0x06011230 RID: 70192 RVA: 0x006A494C File Offset: 0x006A2B4C
		private static bool GetMajorVersion(XmlDocument manifestDocument, out int versionMajor)
		{
			string text = HelpCabImporter.GetValueOfOptionalParameter(manifestDocument, "version", string.Empty);
			int num = text.IndexOf('.');
			if (num > -1)
			{
				text = text.Substring(0, num);
			}
			return int.TryParse(text, out versionMajor);
		}

		// Token: 0x06011231 RID: 70193 RVA: 0x006A4988 File Offset: 0x006A2B88
		private void LoadHelpContentTypes()
		{
			SPContentTypeCollection contentTypes = this.m_HelpLib.ContentTypes;
			this.helpTopicId = contentTypes.BestMatch(new SPContentTypeId("0x0101002BC33ABE0D8E4c16869C931114180652"));
			this.helpMediaFileId = contentTypes.BestMatch(new SPContentTypeId("0x01010200843A16AAA75E4183BE3B5C15E22CD5F3"));
			this.helpCategoryId = contentTypes.BestMatch(new SPContentTypeId("0x0120008DA1DFDB55E84aa7BE833756C834A9AD"));
			this.helpCollectionId = contentTypes.BestMatch(new SPContentTypeId("0x01200096501358E9504b1a98FE7E8AC436060F"));
		}

		// Token: 0x0400B558 RID: 46424
		private Dictionary<string, HelpItem> allHelpItems;

		// Token: 0x0400B559 RID: 46425
		private SPList m_HelpLib;

		// Token: 0x0400B55A RID: 46426
		private SPContentTypeId helpTopicId;

		// Token: 0x0400B55B RID: 46427
		private SPContentTypeId helpMediaFileId;

		// Token: 0x0400B55C RID: 46428
		private SPContentTypeId helpCategoryId;

		// Token: 0x0400B55D RID: 46429
		private SPContentTypeId helpCollectionId;

		// Token: 0x0400B55E RID: 46430
		private string m_CabFile;

		// Token: 0x0400B55F RID: 46431
		private string m_ManifestFilePath;

		// Token: 0x0400B560 RID: 46432
		private string m_ContentDir;

		// Token: 0x0400B561 RID: 46433
		private string m_MetadataDir;

		// Token: 0x0400B562 RID: 46434
		private string m_TempDir;

		// Token: 0x0400B563 RID: 46435
		private StringBuilder resources;

		// Token: 0x0400B564 RID: 46436
		private HelpImportThrottlingMode m_throttlingMode;

		// Token: 0x0400B565 RID: 46437
		private int m_numItemsImportedPerThrottlingOperation;

		// Token: 0x0400B566 RID: 46438
		private int m_throttlingSleepDuration;

		// Token: 0x0400B567 RID: 46439
		private int m_numImportedItemsInThisSession;

		// Token: 0x0400B568 RID: 46440
		private bool m_hasBeenValidated;
	}
}
