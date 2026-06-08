using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012AE RID: 4782
	internal class SPBdcModelElement : SPElementDefinition
	{
		// Token: 0x17003890 RID: 14480
		// (get) Token: 0x0600BD44 RID: 48452 RVA: 0x004C9DEA File Offset: 0x004C7FEA
		public static string RootTag
		{
			get
			{
				return "BdcModel";
			}
		}

		// Token: 0x17003891 RID: 14481
		// (get) Token: 0x0600BD45 RID: 48453 RVA: 0x004C9DF1 File Offset: 0x004C7FF1
		public string BdcModelFilePath
		{
			get
			{
				return base.GetRootAttrVal("Path").Trim();
			}
		}

		// Token: 0x17003892 RID: 14482
		// (get) Token: 0x0600BD46 RID: 48454 RVA: 0x004C9E03 File Offset: 0x004C8003
		public bool ValidateModel
		{
			get
			{
				return base.GetRootAttrIsTrue("ValidateModel");
			}
		}

		// Token: 0x0600BD47 RID: 48455 RVA: 0x004C9E10 File Offset: 0x004C8010
		internal override void Validate()
		{
			ULS.SendTraceTag(860313U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Validating BdcModel element in feature '{0}' with Id '{1}'.", new object[]
			{
				base.FeatureDefinition.DisplayName,
				base.FeatureDefinition.Id
			});
			base.Validate();
			this.ValidateBdcModelElementCount();
			this.ValidateBdcModelFilePath();
			XmlDocument xmlDocument = null;
			XmlNamespaceManager xmlNamespaceManager = null;
			using (Stream stream = base.FeatureDefinition.SPFeatureDefinitionContext.LoadFileAsStream(base.FeatureDefinition, this.BdcModelFilePath))
			{
				xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(stream, out xmlNamespaceManager);
			}
			this.ValidateLobSystemTypes(xmlDocument, xmlNamespaceManager);
			this.ValidateLobSystemAndLobSystemInstanceNodes(xmlDocument, xmlNamespaceManager);
			ULS.SendTraceTag(860315U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Validation for BdcModel element in feature '{0}' with Id '{1}' succeeded.", new object[]
			{
				base.FeatureDefinition.DisplayName,
				base.FeatureDefinition.Id
			});
		}

		// Token: 0x0600BD48 RID: 48456 RVA: 0x004C9F08 File Offset: 0x004C8108
		private void ValidateBdcModelElementCount()
		{
			int num = 0;
			SPElementDefinitionCollection elementDefinitions = base.FeatureDefinition.GetElementDefinitions(CultureInfo.InvariantCulture);
			foreach (object obj in ((IEnumerable)elementDefinitions))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				if (spelementDefinition is SPBdcModelElement)
				{
					num++;
					if (num > 1)
					{
						throw new SPException(SPResource.GetString("MultipleBdcModelElementsInFeature", new object[]
						{
							base.FeatureDefinition.DisplayName,
							base.FeatureDefinition.Id
						}));
					}
				}
			}
		}

		// Token: 0x0600BD49 RID: 48457 RVA: 0x004C9FB8 File Offset: 0x004C81B8
		private void ValidateBdcModelFilePath()
		{
			if (!base.FeatureDefinition.SPFeatureDefinitionContext.FileExists(base.FeatureDefinition, this.BdcModelFilePath))
			{
				throw new SPException(SPResource.GetString("MissingFileForBdcModelElement", new object[]
				{
					this.BdcModelFilePath,
					base.FeatureDefinition.DisplayName,
					base.FeatureDefinition.Id
				}));
			}
		}

		// Token: 0x0600BD4A RID: 48458 RVA: 0x004CA028 File Offset: 0x004C8228
		private void ValidateBdcModel(SPWeb web)
		{
			if (this.ValidateModel)
			{
				using (Stream stream = base.FeatureDefinition.SPFeatureDefinitionContext.LoadFileAsStream(base.FeatureDefinition, this.BdcModelFilePath))
				{
					try
					{
						string[] array;
						SPBdcModelElement.LoadAndValidateBdcModelFile(web, stream, out array);
					}
					catch (PackageFormatException ex)
					{
						throw new SPException(SPResource.GetString("InvalidBdcModel", new object[]
						{
							this.BdcModelFilePath,
							base.FeatureDefinition.DisplayName,
							base.FeatureDefinition.Id,
							ex.Message
						}), ex);
					}
				}
			}
		}

		// Token: 0x0600BD4B RID: 48459 RVA: 0x004CA0E0 File Offset: 0x004C82E0
		private void ValidateLobSystemTypes(XmlDocument bdcXmlDoc, XmlNamespaceManager nsmgr)
		{
			XmlNodeList lobSystems = BdcModelFileUtil.GetLobSystems(bdcXmlDoc, nsmgr);
			foreach (object obj in lobSystems)
			{
				XmlNode xmlNode = (XmlNode)obj;
				SystemType systemType = SystemType.Custom;
				Enum.TryParse<SystemType>(SPUtility.XmlGetAttrVal(xmlNode, "Type"), out systemType);
				if (systemType != SystemType.Database && systemType != SystemType.Wcf && systemType != SystemType.OData)
				{
					throw new SPException(SPResource.GetString("NotSupportedLobSystemType", new object[]
					{
						SPUtility.XmlGetAttrVal(xmlNode, "Name"),
						SPUtility.XmlGetAttrVal(xmlNode, "Type"),
						this.BdcModelFilePath,
						base.FeatureDefinition.DisplayName,
						base.FeatureDefinition.Id
					}));
				}
				if (systemType == SystemType.Wcf)
				{
					string text = SPUtility.XmlGetAttrVal(xmlNode, "Name");
					if (string.IsNullOrWhiteSpace(text))
					{
						throw new SPException(SPResource.GetString("InvalidBdcModel", new object[]
						{
							this.BdcModelFilePath,
							base.FeatureDefinition.DisplayName,
							base.FeatureDefinition.Id,
							SPResource.GetString("MissingLobSystemNameAttribute", new object[] { "Name" })
						}));
					}
					WcfAuthenticationMode wcfAuthenticationMode = WcfAuthenticationMode.Credentials;
					string text2 = BdcModelFileUtil.GetLobSystemProperty(bdcXmlDoc, text, "WsdlFetchAuthenticationMode", nsmgr, false);
					if (string.IsNullOrEmpty(text2) || !Enum.TryParse<WcfAuthenticationMode>(text2, out wcfAuthenticationMode) || wcfAuthenticationMode != WcfAuthenticationMode.PassThrough)
					{
						throw new SPException(SPResource.GetString("InvalidWcfMetadataAuthenticationMode", new object[]
						{
							text,
							this.BdcModelFilePath,
							base.FeatureDefinition.DisplayName,
							base.FeatureDefinition.Id
						}));
					}
					XmlNodeList lobSystemInstances = BdcModelFileUtil.GetLobSystemInstances(bdcXmlDoc, text, nsmgr);
					foreach (object obj2 in lobSystemInstances)
					{
						XmlNode xmlNode2 = (XmlNode)obj2;
						string text3 = SPUtility.XmlGetAttrVal(xmlNode2, "Name");
						if (string.IsNullOrWhiteSpace(text3))
						{
							throw new SPException(SPResource.GetString("InvalidBdcModel", new object[]
							{
								this.BdcModelFilePath,
								base.FeatureDefinition.DisplayName,
								base.FeatureDefinition.Id,
								SPResource.GetString("MissingLobSystemInstanceNameAttribute", new object[] { "Name" })
							}));
						}
						wcfAuthenticationMode = WcfAuthenticationMode.Credentials;
						text2 = BdcModelFileUtil.GetLobSystemInstanceProperty(bdcXmlDoc, text, text3, "WcfAuthenticationMode", nsmgr, false);
						if (string.IsNullOrEmpty(text2) || !Enum.TryParse<WcfAuthenticationMode>(text2, out wcfAuthenticationMode) || wcfAuthenticationMode != WcfAuthenticationMode.PassThrough)
						{
							throw new SPException(SPResource.GetString("InvalidWcfAuthenticationMode", new object[]
							{
								text3,
								text,
								this.BdcModelFilePath,
								base.FeatureDefinition.DisplayName,
								base.FeatureDefinition.Id
							}));
						}
					}
				}
			}
		}

		// Token: 0x0600BD4C RID: 48460 RVA: 0x004CA430 File Offset: 0x004C8630
		private void ValidateLobSystemAndLobSystemInstanceNodes(XmlDocument bdcXmlDoc, XmlNamespaceManager nsmgr)
		{
			foreach (SPBdcModelElement.LobSystemNode lobSystemNode in this.LobSystems)
			{
				XmlNode lobSystem = BdcModelFileUtil.GetLobSystem(bdcXmlDoc, lobSystemNode.Name, nsmgr, false);
				if (lobSystem == null)
				{
					throw new SPException(SPResource.GetString("LobSystemMissingInBdcModelFile", new object[]
					{
						lobSystemNode.Name,
						base.FeatureDefinition.DisplayName,
						base.FeatureDefinition.Id,
						this.BdcModelFilePath
					}));
				}
				string text = SPUtility.XmlGetAttrVal(lobSystem, "Type");
				if (string.CompareOrdinal(text, "Database") == 0 && lobSystemNode.PersistMetadataUriOnUpdate)
				{
					throw new SPException(SPResource.GetString("InvalidLobSystemAttributeValue", new object[] { lobSystemNode.Name }));
				}
				foreach (SPBdcModelElement.LobSystemInstanceNode lobSystemInstanceNode in lobSystemNode.LobSystemInstances)
				{
					if (BdcModelFileUtil.GetLobSystemInstance(bdcXmlDoc, lobSystemNode.Name, lobSystemInstanceNode.Name, nsmgr, false) == null)
					{
						throw new SPException(SPResource.GetString("LobSystemInstanceMissingInBdcModelFile", new object[]
						{
							lobSystemInstanceNode.Name,
							lobSystemNode.Name,
							base.FeatureDefinition.DisplayName,
							base.FeatureDefinition.Id,
							this.BdcModelFilePath
						}));
					}
				}
			}
		}

		// Token: 0x0600BD4D RID: 48461 RVA: 0x004CA7FC File Offset: 0x004C89FC
		internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
			SPBdcModelElement.<>c__DisplayClass1 CS$<>8__locals1 = new SPBdcModelElement.<>c__DisplayClass1();
			CS$<>8__locals1.web = web;
			CS$<>8__locals1.<>4__this = this;
			ULS.SendTraceTag(860316U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Provsioning BdcModel element in feature '{0}' with Id '{1}'.", new object[]
			{
				base.FeatureDefinition.DisplayName,
				base.FeatureDefinition.Id
			});
			this.ValidateBdcModel(CS$<>8__locals1.web);
			CS$<>8__locals1.metadataCatalogDocLib = CS$<>8__locals1.web.Lists.TryGetList("BusinessDataMetadataCatalog");
			if (CS$<>8__locals1.metadataCatalogDocLib == null)
			{
				Guid guid = CS$<>8__locals1.web.Lists.Add("BusinessDataMetadataCatalog", string.Empty, SPListTemplateType.DocumentLibrary);
				CS$<>8__locals1.metadataCatalogDocLib = CS$<>8__locals1.web.Lists.GetListById(guid, false);
			}
			CS$<>8__locals1.metadataCatalogDocLib.Hidden = true;
			CS$<>8__locals1.metadataCatalogDocLib.NoCrawl = true;
			CS$<>8__locals1.metadataCatalogDocLib.ReadOnlyUI = true;
			CS$<>8__locals1.logSqmData = false;
			CS$<>8__locals1.existingLobSystemInstanceUris = null;
			SPFile fileByUrlNoThrow = CS$<>8__locals1.metadataCatalogDocLib.RootFolder.Files.GetFileByUrlNoThrow("BDCMetadata.bdcm");
			if (fileByUrlNoThrow != null && fileByUrlNoThrow.Exists)
			{
				using (Stream stream = fileByUrlNoThrow.OpenBinaryStream(SPOpenBinaryOptions.None))
				{
					CS$<>8__locals1.existingLobSystemInstanceUris = this.ReadLobSystemInstanceUris(stream);
					goto IL_014E;
				}
			}
			CS$<>8__locals1.logSqmData = true;
			IL_014E:
			using (TemporaryDirectory outputBdcFileDirectory = new TemporaryDirectory())
			{
				outputBdcFileDirectory.EnsureDirectoryExists();
				SecurityContext.RunAsProcess(delegate
				{
					using (Stream stream2 = CS$<>8__locals1.<>4__this.FeatureDefinition.SPFeatureDefinitionContext.LoadFileAsStream(CS$<>8__locals1.<>4__this.FeatureDefinition, CS$<>8__locals1.<>4__this.BdcModelFilePath))
					{
						using (Stream stream3 = File.Open(Path.Combine(outputBdcFileDirectory.FullPath, "BdcModelTemp1.bdcm"), FileMode.Create, FileAccess.ReadWrite))
						{
							using (Stream stream4 = File.Open(Path.Combine(outputBdcFileDirectory.FullPath, "BdcModelTemp2.bdcm"), FileMode.Create, FileAccess.ReadWrite))
							{
								Stream stream5 = stream2;
								if (CS$<>8__locals1.existingLobSystemInstanceUris != null && CS$<>8__locals1.existingLobSystemInstanceUris.Keys.Count > 0)
								{
									SPBdcModelElement.FixupBdcModelWithLobSystemInstanceUris(stream5, CS$<>8__locals1.existingLobSystemInstanceUris, stream3);
									stream5 = stream3;
									stream5.Seek(0L, SeekOrigin.Begin);
								}
								SPBdcModelElement.RemoveSsoApplicationIdAndSetConnectionId(CS$<>8__locals1.web, stream5, stream4);
								stream5 = stream4;
								stream5.Seek(0L, SeekOrigin.Begin);
								CS$<>8__locals1.metadataCatalogDocLib.RootFolder.Files.Add("BDCMetadata.bdcm", stream5, true);
								if (CS$<>8__locals1.logSqmData)
								{
									try
									{
										XmlNamespaceManager xmlNamespaceManager = null;
										stream5.Seek(0L, SeekOrigin.Begin);
										XmlDocument xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(stream5, out xmlNamespaceManager);
										BdcModelFileUtil.LogImportedBdcModelSqmData(xmlDocument, xmlNamespaceManager, CS$<>8__locals1.web);
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(2109591U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Exception occured while logging Sqm data. Exception message: {0}", new object[] { ex.Message });
									}
								}
							}
						}
					}
				});
			}
			ULS.SendTraceTag(860318U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Provisioning for BdcModel element in feature '{0}' with Id '{1}' succeeded.", new object[]
			{
				base.FeatureDefinition.DisplayName,
				base.FeatureDefinition.Id
			});
		}

		// Token: 0x0600BD4E RID: 48462 RVA: 0x004CAA10 File Offset: 0x004C8C10
		internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
		}

		// Token: 0x17003893 RID: 14483
		// (get) Token: 0x0600BD4F RID: 48463 RVA: 0x004CAA12 File Offset: 0x004C8C12
		private IEnumerable<SPBdcModelElement.LobSystemNode> LobSystems
		{
			get
			{
				this.EnsureLobSystemsPopulated();
				return this.m_lobSystems;
			}
		}

		// Token: 0x0600BD50 RID: 48464 RVA: 0x004CAA20 File Offset: 0x004C8C20
		private void EnsureLobSystemsPopulated()
		{
			if (this.m_lobSystems == null)
			{
				this.m_lobSystems = new List<SPBdcModelElement.LobSystemNode>();
				XmlNodeList childNodes = base.XmlDefinition.ChildNodes;
				if (childNodes != null)
				{
					foreach (object obj in childNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						if (xmlNode.NodeType == XmlNodeType.Element && string.CompareOrdinal(xmlNode.Name, "LobSystem") == 0)
						{
							this.m_lobSystems.Add(new SPBdcModelElement.LobSystemNode(xmlNode));
						}
					}
				}
			}
		}

		// Token: 0x0600BD51 RID: 48465 RVA: 0x004CAAF8 File Offset: 0x004C8CF8
		private IDictionary<string, IDictionary<string, string>> ReadLobSystemInstanceUris(Stream bdcModelFileStream)
		{
			Dictionary<string, IDictionary<string, string>> dictionary = new Dictionary<string, IDictionary<string, string>>();
			XmlDocument xmlDocument = null;
			XmlNamespaceManager xmlNamespaceManager = null;
			xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(bdcModelFileStream, out xmlNamespaceManager);
			XmlNodeList lobSystems = BdcModelFileUtil.GetLobSystems(xmlDocument, xmlNamespaceManager);
			foreach (object obj in lobSystems)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string lobSystemName = SPUtility.XmlGetAttrVal(xmlNode, "Name");
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Type");
				string text2 = null;
				string text3 = null;
				string text4;
				if ((text4 = text) != null)
				{
					if (!(text4 == "OData"))
					{
						if (!(text4 == "Wcf"))
						{
							if (text4 == "Database")
							{
								text2 = "RdbConnection Data Source";
							}
						}
						else
						{
							text2 = "WcfEndpointAddress";
							text3 = "WcfMexDocumentUrl";
						}
					}
					else
					{
						text2 = "ODataServiceUrl";
						text3 = "ODataServiceMetadataUrl";
					}
				}
				SPBdcModelElement.LobSystemNode lobSystemNode = this.LobSystems.FirstOrDefault<SPBdcModelElement.LobSystemNode>((SPBdcModelElement.LobSystemNode ls) => string.CompareOrdinal(ls.Name, lobSystemName) == 0);
				dictionary.Add(lobSystemName, new Dictionary<string, string>());
				string lobSystemProperty = BdcModelFileUtil.GetLobSystemProperty(xmlDocument, lobSystemName, "ODataConnectionSettingsId", xmlNamespaceManager, false);
				if (lobSystemProperty != null)
				{
					dictionary[lobSystemName].Add("MetadataEndpointUri", "ODataConnectionSettingsId=" + lobSystemProperty);
				}
				else if (lobSystemNode != null && lobSystemNode.PersistMetadataUriOnUpdate)
				{
					string lobSystemProperty2 = BdcModelFileUtil.GetLobSystemProperty(xmlDocument, lobSystemName, text3, xmlNamespaceManager, false);
					if (lobSystemProperty2 != null)
					{
						dictionary[lobSystemName].Add("MetadataEndpointUri", text3 + "=" + lobSystemProperty2);
					}
				}
				XmlNodeList lobSystemInstances = BdcModelFileUtil.GetLobSystemInstances(xmlDocument, lobSystemName, xmlNamespaceManager);
				foreach (object obj2 in lobSystemInstances)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					string lobSystemInstanceName = SPUtility.XmlGetAttrVal(xmlNode2, "Name");
					SPBdcModelElement.LobSystemInstanceNode lobSystemInstanceNode = null;
					if (lobSystemNode != null)
					{
						lobSystemInstanceNode = lobSystemNode.LobSystemInstances.FirstOrDefault<SPBdcModelElement.LobSystemInstanceNode>((SPBdcModelElement.LobSystemInstanceNode lsi) => string.CompareOrdinal(lsi.Name, lobSystemInstanceName) == 0);
					}
					string lobSystemInstanceProperty = BdcModelFileUtil.GetLobSystemInstanceProperty(xmlDocument, lobSystemName, lobSystemInstanceName, "ODataConnectionSettingsId", xmlNamespaceManager, false);
					if (lobSystemInstanceProperty != null)
					{
						dictionary[lobSystemName].Add(lobSystemInstanceName, "ODataConnectionSettingsId=" + lobSystemInstanceProperty);
					}
					else if (lobSystemInstanceNode != null && lobSystemInstanceNode.PersistUriOnUpdate)
					{
						string lobSystemInstanceProperty2 = BdcModelFileUtil.GetLobSystemInstanceProperty(xmlDocument, lobSystemName, lobSystemInstanceName, text2, xmlNamespaceManager, false);
						if (lobSystemInstanceProperty2 != null)
						{
							dictionary[lobSystemName].Add(lobSystemInstanceName, text2 + "=" + lobSystemInstanceProperty2);
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0600BD52 RID: 48466 RVA: 0x004CAE08 File Offset: 0x004C9008
		private static void FixupBdcModelWithLobSystemInstanceUris(Stream bdcModelFileStream, IDictionary<string, IDictionary<string, string>> lobSystemInstanceUris, Stream outputFileStream)
		{
			XmlDocument xmlDocument = null;
			XmlNamespaceManager xmlNamespaceManager = null;
			xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(bdcModelFileStream, out xmlNamespaceManager);
			foreach (string text in lobSystemInstanceUris.Keys)
			{
				foreach (string text2 in lobSystemInstanceUris[text].Keys)
				{
					string text3 = lobSystemInstanceUris[text][text2];
					int num = text3.IndexOf('=');
					string text4 = text3.Substring(0, num);
					string text5 = text3.Substring(num + 1);
					if (string.CompareOrdinal(text2, "MetadataEndpointUri") == 0)
					{
						BdcModelFileUtil.SetLobSystemProperty(xmlDocument, text, text4, text5, xmlNamespaceManager);
					}
					else
					{
						BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, text, text2, text4, text5, xmlNamespaceManager);
					}
					ULS.SendTraceTag(860353U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Restored the property '{0}' for LobSystem/LobSystemInstance '{1}/{2}' in the BDC model file being provisioned from the existing model file.", new object[] { text4, text, text2 });
				}
			}
			xmlDocument.Save(outputFileStream);
		}

		// Token: 0x0600BD53 RID: 48467 RVA: 0x004CAF40 File Offset: 0x004C9140
		private static void RemoveSsoApplicationIdAndSetConnectionId(SPWeb web, Stream bdcModelFileStream, Stream outputFileStream)
		{
			XmlDocument xmlDocument = null;
			XmlNamespaceManager xmlNamespaceManager = null;
			xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(bdcModelFileStream, out xmlNamespaceManager);
			XmlNodeList lobSystems = BdcModelFileUtil.GetLobSystems(xmlDocument, xmlNamespaceManager);
			foreach (object obj in lobSystems)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text = SPUtility.XmlGetAttrVal(xmlNode, "Name");
				string text2 = SPUtility.XmlGetAttrVal(xmlNode, "Type");
				if (string.CompareOrdinal(text2, "Wcf") == 0)
				{
					BdcModelFileUtil.RemoveLobSystemProperty(xmlDocument, text, "WsdlFetchSsoApplicationId", xmlNamespaceManager);
					BdcModelFileUtil.RemoveLobSystemProperty(xmlDocument, text, "WsdlFetchSsoProviderImplementation", xmlNamespaceManager);
				}
				else if (string.CompareOrdinal(text2, "OData") == 0)
				{
					BdcModelFileUtil.RemoveLobSystemProperty(xmlDocument, text, "SsoApplicationId", xmlNamespaceManager);
					BdcModelFileUtil.RemoveLobSystemProperty(xmlDocument, text, "SsoProviderImplementation", xmlNamespaceManager);
				}
				XmlNodeList lobSystemInstances = BdcModelFileUtil.GetLobSystemInstances(xmlDocument, text, xmlNamespaceManager);
				if (string.CompareOrdinal(text2, "OData") == 0 && lobSystems.Count == 1 && lobSystemInstances.Count == 1)
				{
					SPBdcModelElement.BdcConnection appBdcConnection = SPBdcModelElement.GetAppBdcConnection(web);
					if (appBdcConnection.ConnectionId != null)
					{
						string text3 = SPUtility.XmlGetAttrVal(lobSystemInstances[0], "Name");
						BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, text, text3, "ODataConnectionSettingsId", appBdcConnection.ConnectionId, xmlNamespaceManager);
						ULS.SendTraceTag(1667100U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Successfully updated the lobSystemInstance {0} in the BDC model deployed on web {1} with the connection id {2}.", new object[] { text3, web.Url, appBdcConnection.ConnectionId });
					}
					if (appBdcConnection.MetadataConnectionId != null)
					{
						BdcModelFileUtil.SetLobSystemProperty(xmlDocument, text, "ODataConnectionSettingsId", appBdcConnection.ConnectionId, xmlNamespaceManager);
						ULS.SendTraceTag(1667101U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Successfully updated the lobSystem {0} in the BDC model deployed on web {1} with the metadata connection id {2}.", new object[] { text, web.Url, appBdcConnection.ConnectionId });
					}
				}
				foreach (object obj2 in lobSystemInstances)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					string text4 = SPUtility.XmlGetAttrVal(xmlNode2, "Name");
					BdcModelFileUtil.RemoveLobSystemInstanceProperty(xmlDocument, text, text4, "SsoApplicationId", xmlNamespaceManager);
					BdcModelFileUtil.RemoveLobSystemInstanceProperty(xmlDocument, text, text4, "SecondarySsoApplicationId", xmlNamespaceManager);
					BdcModelFileUtil.RemoveLobSystemInstanceProperty(xmlDocument, text, text4, "SsoProviderImplementation", xmlNamespaceManager);
				}
			}
			ULS.SendTraceTag(1622724U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Successfully removed SsoApplicationId properties from the BDC model.");
			xmlDocument.Save(outputFileStream);
		}

		// Token: 0x0600BD54 RID: 48468 RVA: 0x004CB1DC File Offset: 0x004C93DC
		private static SPBdcModelElement.BdcConnection GetAppBdcConnection(SPWeb web)
		{
			ConnectionSettings connectionSettings = null;
			string text = null;
			string text2 = null;
			if (!string.IsNullOrEmpty(web.OAuthAppId))
			{
				string[] permissibleConnectionsForApp = SPBdcConnectionAppPermissionProvider.GetPermissibleConnectionsForApp(SPServiceContext.GetContext(web.Site), web.OAuthAppId, true);
				if (permissibleConnectionsForApp.Length == 1)
				{
					try
					{
						ConnectionSettings bdcConnection = SPBdcConnectionAppPermissionProvider.GetBdcConnection(permissibleConnectionsForApp[0], out connectionSettings);
						text = bdcConnection.Name;
						if (connectionSettings != null)
						{
							text2 = connectionSettings.Name;
						}
					}
					catch (SPException)
					{
					}
				}
			}
			return new SPBdcModelElement.BdcConnection(text, text2);
		}

		// Token: 0x0600BD55 RID: 48469 RVA: 0x004CB258 File Offset: 0x004C9458
		private static IMetadataCatalog LoadAndValidateBdcModelFile(SPWeb web, Stream bdcModelFileStream, out string[] errors)
		{
			errors = new string[0];
			FileBackedMetadataCatalog fileBackedMetadataCatalog = new FileBackedMetadataCatalog(web);
			using (XmlReader xmlReader = XmlReader.Create(bdcModelFileStream))
			{
				ParseContext parseContext = new ParseContext();
				fileBackedMetadataCatalog.ImportPackage(xmlReader, parseContext, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties);
				errors = parseContext.Errors;
			}
			return fileBackedMetadataCatalog;
		}

		// Token: 0x04006F78 RID: 28536
		internal const string c_bdcMetadataDocLibName = "BusinessDataMetadataCatalog";

		// Token: 0x04006F79 RID: 28537
		internal const string c_bdcModelFileName = "BDCMetadata.bdcm";

		// Token: 0x04006F7A RID: 28538
		private List<SPBdcModelElement.LobSystemNode> m_lobSystems;

		// Token: 0x020012AF RID: 4783
		private class LobSystemNode
		{
			// Token: 0x0600BD57 RID: 48471 RVA: 0x004CB2B8 File Offset: 0x004C94B8
			internal LobSystemNode(XmlNode lsNode)
			{
				this.m_lsNode = lsNode;
				XmlNodeList childNodes = this.m_lsNode.ChildNodes;
				if (childNodes != null)
				{
					foreach (object obj in childNodes)
					{
						XmlNode xmlNode = (XmlNode)obj;
						if (xmlNode.NodeType == XmlNodeType.Element && string.CompareOrdinal(xmlNode.Name, "LobSystemInstance") == 0)
						{
							this.m_lsiNodes.Add(new SPBdcModelElement.LobSystemInstanceNode(xmlNode));
						}
					}
				}
			}

			// Token: 0x17003894 RID: 14484
			// (get) Token: 0x0600BD58 RID: 48472 RVA: 0x004CB358 File Offset: 0x004C9558
			internal string Name
			{
				get
				{
					return SPUtility.XmlGetAttrVal(this.m_lsNode, "Name");
				}
			}

			// Token: 0x17003895 RID: 14485
			// (get) Token: 0x0600BD59 RID: 48473 RVA: 0x004CB36A File Offset: 0x004C956A
			internal bool PersistMetadataUriOnUpdate
			{
				get
				{
					return SPUtility.XmlAttrAsBool(this.m_lsNode, "PersistMetadataUriOnUpdate");
				}
			}

			// Token: 0x17003896 RID: 14486
			// (get) Token: 0x0600BD5A RID: 48474 RVA: 0x004CB37C File Offset: 0x004C957C
			internal IEnumerable<SPBdcModelElement.LobSystemInstanceNode> LobSystemInstances
			{
				get
				{
					return this.m_lsiNodes;
				}
			}

			// Token: 0x04006F7B RID: 28539
			private XmlNode m_lsNode;

			// Token: 0x04006F7C RID: 28540
			private List<SPBdcModelElement.LobSystemInstanceNode> m_lsiNodes = new List<SPBdcModelElement.LobSystemInstanceNode>();
		}

		// Token: 0x020012B0 RID: 4784
		private class LobSystemInstanceNode
		{
			// Token: 0x0600BD5B RID: 48475 RVA: 0x004CB384 File Offset: 0x004C9584
			internal LobSystemInstanceNode(XmlNode lsiNode)
			{
				this.m_lsiNode = lsiNode;
			}

			// Token: 0x17003897 RID: 14487
			// (get) Token: 0x0600BD5C RID: 48476 RVA: 0x004CB393 File Offset: 0x004C9593
			internal string Name
			{
				get
				{
					return SPUtility.XmlGetAttrVal(this.m_lsiNode, "Name");
				}
			}

			// Token: 0x17003898 RID: 14488
			// (get) Token: 0x0600BD5D RID: 48477 RVA: 0x004CB3A5 File Offset: 0x004C95A5
			internal bool PersistUriOnUpdate
			{
				get
				{
					return SPUtility.XmlAttrAsBool(this.m_lsiNode, "PersistUriOnUpdate");
				}
			}

			// Token: 0x04006F7D RID: 28541
			private XmlNode m_lsiNode;
		}

		// Token: 0x020012B1 RID: 4785
		private struct BdcConnection
		{
			// Token: 0x0600BD5E RID: 48478 RVA: 0x004CB3B7 File Offset: 0x004C95B7
			public BdcConnection(string connectionId, string metadataConnectionId)
			{
				this = default(SPBdcModelElement.BdcConnection);
				this.ConnectionId = connectionId;
				this.MetadataConnectionId = metadataConnectionId;
			}

			// Token: 0x17003899 RID: 14489
			// (get) Token: 0x0600BD5F RID: 48479 RVA: 0x004CB3CE File Offset: 0x004C95CE
			// (set) Token: 0x0600BD60 RID: 48480 RVA: 0x004CB3D6 File Offset: 0x004C95D6
			public string ConnectionId { get; private set; }

			// Token: 0x1700389A RID: 14490
			// (get) Token: 0x0600BD61 RID: 48481 RVA: 0x004CB3DF File Offset: 0x004C95DF
			// (set) Token: 0x0600BD62 RID: 48482 RVA: 0x004CB3E7 File Offset: 0x004C95E7
			public string MetadataConnectionId { get; private set; }
		}
	}
}
