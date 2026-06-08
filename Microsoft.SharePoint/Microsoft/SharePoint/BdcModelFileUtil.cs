using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020012B2 RID: 4786
	internal static class BdcModelFileUtil
	{
		// Token: 0x0600BD63 RID: 48483 RVA: 0x004CB3F0 File Offset: 0x004C95F0
		internal static XmlNodeList GetLobSystems(XmlDocument bdcXmlDoc, XmlNamespaceManager nsmgr)
		{
			return bdcXmlDoc.DocumentElement.SelectNodes("/ns:Model/ns:LobSystems/ns:LobSystem", nsmgr);
		}

		// Token: 0x0600BD64 RID: 48484 RVA: 0x004CB404 File Offset: 0x004C9604
		internal static XmlNode GetLobSystem(XmlDocument bdcXmlDoc, string lobSystemName, XmlNamespaceManager nsmgr, bool throwIfNotPresent = true)
		{
			XmlNode xmlNode = bdcXmlDoc.DocumentElement.SelectSingleNode("/ns:Model/ns:LobSystems/ns:LobSystem[@Name=\"" + lobSystemName + "\"]", nsmgr);
			if (xmlNode == null && throwIfNotPresent)
			{
				string @string = SPResource.GetString("InvalidLobSystemName", new object[] { lobSystemName });
				throw new ArgumentException(@string);
			}
			return xmlNode;
		}

		// Token: 0x0600BD65 RID: 48485 RVA: 0x004CB454 File Offset: 0x004C9654
		internal static string GetLobSystemType(XmlDocument bdcXmlDoc, string lobSystemName, XmlNamespaceManager nsmgr)
		{
			XmlNode lobSystem = BdcModelFileUtil.GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr, true);
			return SPUtility.XmlGetAttrVal(lobSystem, "Type");
		}

		// Token: 0x0600BD66 RID: 48486 RVA: 0x004CB478 File Offset: 0x004C9678
		internal static XmlNodeList GetLobSystemInstances(XmlDocument bdcXmlDoc, string lobSystemName, XmlNamespaceManager nsmgr)
		{
			XmlNode lobSystem = BdcModelFileUtil.GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr, true);
			return lobSystem.SelectNodes("ns:LobSystemInstances/ns:LobSystemInstance", nsmgr);
		}

		// Token: 0x0600BD67 RID: 48487 RVA: 0x004CB49C File Offset: 0x004C969C
		internal static XmlNode GetLobSystemInstance(XmlDocument bdcXmlDoc, string lobSystemName, string lobSystemInstanceName, XmlNamespaceManager nsmgr, bool throwIfNotPresent = true)
		{
			XmlNode lobSystem = BdcModelFileUtil.GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr, true);
			XmlNode xmlNode = lobSystem.SelectSingleNode("ns:LobSystemInstances/ns:LobSystemInstance[@Name=\"" + lobSystemInstanceName + "\"]", nsmgr);
			if (xmlNode == null && throwIfNotPresent)
			{
				string @string = SPResource.GetString("InvalidLobSystemInstanceName", new object[] { lobSystemInstanceName });
				throw new ArgumentException(@string);
			}
			return xmlNode;
		}

		// Token: 0x0600BD68 RID: 48488 RVA: 0x004CB4F4 File Offset: 0x004C96F4
		internal static XmlNodeList GetEntitiesInLobSystem(XmlDocument bdcXmlDoc, string lobSystemName, XmlNamespaceManager nsmgr)
		{
			XmlNode lobSystem = BdcModelFileUtil.GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr, true);
			if (lobSystem == null)
			{
				throw new ArgumentException(lobSystemName);
			}
			return lobSystem.SelectNodes("ns:Entities/ns:Entity", nsmgr);
		}

		// Token: 0x0600BD69 RID: 48489 RVA: 0x004CB524 File Offset: 0x004C9724
		internal static string GetLobSystemProperty(XmlDocument bdcXmlDoc, string lobSystemName, string propertyName, XmlNamespaceManager nsmgr, bool throwIfNotPresent = true)
		{
			XmlNode lobSystem = BdcModelFileUtil.GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr, true);
			bool flag;
			string property = BdcModelFileUtil.GetProperty(bdcXmlDoc, lobSystem, propertyName, nsmgr, out flag);
			if (!flag && throwIfNotPresent)
			{
				string @string = SPResource.GetString("InvalidLobSystemPropertyName", new object[] { propertyName, lobSystemName });
				throw new ArgumentException(@string);
			}
			return property;
		}

		// Token: 0x0600BD6A RID: 48490 RVA: 0x004CB578 File Offset: 0x004C9778
		internal static void SetLobSystemProperty(XmlDocument bdcXmlDoc, string lobSystemName, string propertyName, string propertyValue, XmlNamespaceManager nsmgr)
		{
			XmlNode lobSystem = BdcModelFileUtil.GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr, true);
			BdcModelFileUtil.SetProperty(bdcXmlDoc, lobSystem, propertyName, propertyValue, nsmgr);
		}

		// Token: 0x0600BD6B RID: 48491 RVA: 0x004CB59C File Offset: 0x004C979C
		internal static void RemoveLobSystemProperty(XmlDocument bdcXmlDoc, string lobSystemName, string propertyName, XmlNamespaceManager nsmgr)
		{
			XmlNode lobSystem = BdcModelFileUtil.GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr, true);
			BdcModelFileUtil.RemoveProperty(lobSystem, propertyName, nsmgr);
		}

		// Token: 0x0600BD6C RID: 48492 RVA: 0x004CB5BC File Offset: 0x004C97BC
		internal static string GetLobSystemInstanceProperty(XmlDocument bdcXmlDoc, string lobSystemName, string lobSystemInstanceName, string propertyName, XmlNamespaceManager nsmgr, bool throwIfNotPresent = true)
		{
			XmlNode lobSystemInstance = BdcModelFileUtil.GetLobSystemInstance(bdcXmlDoc, lobSystemName, lobSystemInstanceName, nsmgr, true);
			bool flag;
			string property = BdcModelFileUtil.GetProperty(bdcXmlDoc, lobSystemInstance, propertyName, nsmgr, out flag);
			if (!flag && throwIfNotPresent)
			{
				string @string = SPResource.GetString("InvalidLobSystemInstancePropertyName", new object[] { propertyName, lobSystemInstanceName });
				throw new ArgumentException(@string);
			}
			return property;
		}

		// Token: 0x0600BD6D RID: 48493 RVA: 0x004CB610 File Offset: 0x004C9810
		internal static void SetLobSystemInstanceProperty(XmlDocument bdcXmlDoc, string lobSystemName, string lobSystemInstanceName, string propertyName, string propertyValue, XmlNamespaceManager nsmgr)
		{
			XmlNode lobSystemInstance = BdcModelFileUtil.GetLobSystemInstance(bdcXmlDoc, lobSystemName, lobSystemInstanceName, nsmgr, true);
			BdcModelFileUtil.SetProperty(bdcXmlDoc, lobSystemInstance, propertyName, propertyValue, nsmgr);
		}

		// Token: 0x0600BD6E RID: 48494 RVA: 0x004CB638 File Offset: 0x004C9838
		internal static void RemoveLobSystemInstanceProperty(XmlDocument bdcXmlDoc, string lobSystemName, string lobSystemInstanceName, string propertyName, XmlNamespaceManager nsmgr)
		{
			XmlNode lobSystemInstance = BdcModelFileUtil.GetLobSystemInstance(bdcXmlDoc, lobSystemName, lobSystemInstanceName, nsmgr, true);
			BdcModelFileUtil.RemoveProperty(lobSystemInstance, propertyName, nsmgr);
		}

		// Token: 0x0600BD6F RID: 48495 RVA: 0x004CB65C File Offset: 0x004C985C
		private static string GetProperty(XmlDocument bdcXmlDoc, XmlNode parentNode, string propertyName, XmlNamespaceManager nsmgr, out bool isPropertyPresent)
		{
			string text = null;
			XmlNode xmlNode = parentNode.SelectSingleNode("ns:Properties/ns:Property[@Name=\"" + propertyName + "\"]", nsmgr);
			if (xmlNode != null)
			{
				isPropertyPresent = true;
				text = xmlNode.InnerText;
			}
			else
			{
				isPropertyPresent = false;
			}
			return text;
		}

		// Token: 0x0600BD70 RID: 48496 RVA: 0x004CB698 File Offset: 0x004C9898
		private static void SetProperty(XmlDocument bdcXmlDoc, XmlNode parentNode, string propertyName, string propertyValue, XmlNamespaceManager nsmgr)
		{
			XmlNode xmlNode = parentNode.SelectSingleNode("ns:Properties/ns:Property[@Name=\"" + propertyName + "\"]", nsmgr);
			if (xmlNode == null)
			{
				XmlNode xmlNode2 = parentNode.SelectSingleNode("ns:Properties", nsmgr);
				if (xmlNode2 == null)
				{
					xmlNode2 = bdcXmlDoc.CreateElement("Properties", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog");
					parentNode.AppendChild(xmlNode2);
				}
				xmlNode = BdcModelFileUtil.CreateProperty(bdcXmlDoc, propertyName, "System.String", null);
				xmlNode2.AppendChild(xmlNode);
			}
			xmlNode.InnerText = propertyValue;
		}

		// Token: 0x0600BD71 RID: 48497 RVA: 0x004CB708 File Offset: 0x004C9908
		private static void RemoveProperty(XmlNode parentNode, string propertyName, XmlNamespaceManager nsmgr)
		{
			XmlNode xmlNode = parentNode.SelectSingleNode("ns:Properties", nsmgr);
			XmlNode xmlNode2 = parentNode.SelectSingleNode("ns:Properties/ns:Property[@Name=\"" + propertyName + "\"]", nsmgr);
			if (xmlNode != null && xmlNode2 != null)
			{
				xmlNode.RemoveChild(xmlNode2);
			}
		}

		// Token: 0x0600BD72 RID: 48498 RVA: 0x004CB748 File Offset: 0x004C9948
		private static XmlNode CreateProperty(XmlDocument xmlDoc, string name, string type, string value = null)
		{
			XmlNode xmlNode = xmlDoc.CreateElement("Property", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog");
			XmlAttribute xmlAttribute = xmlDoc.CreateAttribute("Name");
			xmlAttribute.Value = name;
			XmlAttribute xmlAttribute2 = xmlDoc.CreateAttribute("Type");
			xmlAttribute2.Value = type;
			xmlNode.Attributes.Append(xmlAttribute);
			xmlNode.Attributes.Append(xmlAttribute2);
			if (value != null)
			{
				xmlNode.InnerText = value;
			}
			return xmlNode;
		}

		// Token: 0x0600BD73 RID: 48499 RVA: 0x004CB7B4 File Offset: 0x004C99B4
		internal static string GetProperty(SPWeb web, string lobSystemName, string lobSystemInstanceName, string propertyName)
		{
			BdcModelFileUtil.ValidateReadWriteAllowedOnProperty(lobSystemName, propertyName);
			SPFile bdcModelFile = BdcModelFileUtil.GetBdcModelFile(web);
			if (bdcModelFile == null || !bdcModelFile.Exists)
			{
				string @string = SPResource.GetString("MetadataCatalogFileNotAvailable", new object[]
				{
					"BDCMetadata.bdcm",
					(web != null) ? web.Url : string.Empty
				});
				throw new FileNotFoundException(@string);
			}
			string text = null;
			using (Stream stream = bdcModelFile.OpenBinaryStream(SPOpenBinaryOptions.None))
			{
				XmlNamespaceManager xmlNamespaceManager = null;
				XmlDocument xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(stream, out xmlNamespaceManager);
				if (!string.IsNullOrEmpty(lobSystemInstanceName))
				{
					text = BdcModelFileUtil.GetLobSystemInstanceProperty(xmlDocument, lobSystemName, lobSystemInstanceName, propertyName, xmlNamespaceManager, true);
				}
				else
				{
					text = BdcModelFileUtil.GetLobSystemProperty(xmlDocument, lobSystemName, propertyName, xmlNamespaceManager, true);
				}
			}
			return text;
		}

		// Token: 0x0600BD74 RID: 48500 RVA: 0x004CBA00 File Offset: 0x004C9C00
		internal static void SetProperty(SPWeb web, string lobSystemName, string lobSystemInstanceName, string propertyName, string propertyValue)
		{
			BdcModelFileUtil.<>c__DisplayClass1 CS$<>8__locals1 = new BdcModelFileUtil.<>c__DisplayClass1();
			CS$<>8__locals1.web = web;
			CS$<>8__locals1.lobSystemName = lobSystemName;
			CS$<>8__locals1.lobSystemInstanceName = lobSystemInstanceName;
			CS$<>8__locals1.propertyName = propertyName;
			CS$<>8__locals1.propertyValue = propertyValue;
			BdcModelFileUtil.ValidateReadWriteAllowedOnProperty(CS$<>8__locals1.lobSystemName, CS$<>8__locals1.propertyName);
			CS$<>8__locals1.bdcModelFile = BdcModelFileUtil.GetBdcModelFile(CS$<>8__locals1.web);
			if (CS$<>8__locals1.bdcModelFile == null || !CS$<>8__locals1.bdcModelFile.Exists)
			{
				string @string = SPResource.GetString("MetadataCatalogFileNotAvailable", new object[]
				{
					"BDCMetadata.bdcm",
					(CS$<>8__locals1.web != null) ? CS$<>8__locals1.web.Url : string.Empty
				});
				throw new FileNotFoundException(@string);
			}
			CS$<>8__locals1.metadataCatalogDocLib = CS$<>8__locals1.bdcModelFile.DocumentLibrary;
			using (TemporaryDirectory tempBdcFileDirectory = new TemporaryDirectory())
			{
				tempBdcFileDirectory.EnsureDirectoryExists();
				SecurityContext.RunAsProcess(delegate
				{
					using (Stream stream = CS$<>8__locals1.bdcModelFile.OpenBinaryStream(SPOpenBinaryOptions.None))
					{
						using (Stream stream2 = File.Open(Path.Combine(tempBdcFileDirectory.FullPath, "BDCMetadata.bdcm"), FileMode.Create, FileAccess.ReadWrite))
						{
							XmlNamespaceManager xmlNamespaceManager = null;
							XmlDocument xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(stream, out xmlNamespaceManager);
							if (!string.IsNullOrEmpty(CS$<>8__locals1.lobSystemInstanceName))
							{
								BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, CS$<>8__locals1.lobSystemName, CS$<>8__locals1.lobSystemInstanceName, CS$<>8__locals1.propertyName, CS$<>8__locals1.propertyValue, xmlNamespaceManager);
							}
							else
							{
								BdcModelFileUtil.SetLobSystemProperty(xmlDocument, CS$<>8__locals1.lobSystemName, CS$<>8__locals1.propertyName, CS$<>8__locals1.propertyValue, xmlNamespaceManager);
							}
							xmlDocument.Save(stream2);
							CS$<>8__locals1.metadataCatalogDocLib.RootFolder.Files.Add("BDCMetadata.bdcm", stream2, true);
							ULS.SendTraceTag(1065685U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully updated the property '{0}' with value '{1}' in the BDC model provisioned on web {2}.", new object[]
							{
								CS$<>8__locals1.propertyName,
								CS$<>8__locals1.propertyValue,
								CS$<>8__locals1.web.Url
							});
						}
					}
				});
			}
		}

		// Token: 0x0600BD75 RID: 48501 RVA: 0x004CBB24 File Offset: 0x004C9D24
		private static void ValidateReadWriteAllowedOnProperty(string lobSystemName, string propertyName)
		{
			if (!BdcModelFileUtil.s_dictPropertyWhiteList.ContainsKey(propertyName) || string.Compare(lobSystemName, "SQLAZURE", StringComparison.Ordinal) == 0)
			{
				string @string = SPResource.GetString("ReadWriteNotAllowedOnProperty", new object[] { propertyName });
				throw new InvalidOperationException(@string);
			}
		}

		// Token: 0x0600BD76 RID: 48502 RVA: 0x004CBB6C File Offset: 0x004C9D6C
		internal static XmlDocument LoadBdcModelFileStreamAsXmlDocument(Stream bdcModelFileStream, out XmlNamespaceManager nsmgr)
		{
			nsmgr = new XmlNamespaceManager(new NameTable());
			nsmgr.AddNamespace("ns", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog");
			XmlDocument xmlDocument = new XmlDocument(nsmgr.NameTable);
			using (XmlReader xmlReader = XmlReader.Create(bdcModelFileStream))
			{
				xmlDocument.Load(xmlReader);
			}
			return xmlDocument;
		}

		// Token: 0x0600BD77 RID: 48503 RVA: 0x004CBBD0 File Offset: 0x004C9DD0
		internal static SPFile GetBdcModelFile(SPWeb web)
		{
			SPList splist = web.Lists.TryGetList("BusinessDataMetadataCatalog");
			if (splist == null)
			{
				return null;
			}
			return splist.RootFolder.Files.GetFileByUrlNoThrow("BDCMetadata.bdcm");
		}

		// Token: 0x0600BD78 RID: 48504 RVA: 0x004CBC0C File Offset: 0x004C9E0C
		internal static void LogImportedBdcModelSqmData(XmlDocument bdcXmlDoc, XmlNamespaceManager nsMgr, SPWeb web)
		{
			if (!SQM.IsSqmEnabled())
			{
				ULS.SendTraceTag(2167968U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SQM is disabled. Not logging SQM data");
				return;
			}
			ULS.SendTraceTag(2109592U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Inside LogImportedBdcModelSqmData");
			uint num = 2U;
			uint num2 = 0U;
			if (web != null)
			{
				string text = string.Empty;
				if (SPAppRequestContext.Current != null)
				{
					text = SPAppRequestContext.Current.AppIdentifier;
				}
				else
				{
					text = web.OAuthAppId;
				}
				string[] permissibleConnectionsForApp = SPBdcConnectionAppPermissionProvider.GetPermissibleConnectionsForApp(SPServiceContext.GetContext(web.Site), text, true);
				num2 = (uint)permissibleConnectionsForApp.Length;
				ULS.SendTraceTag(2430874U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Total number of connections are {0}", new object[] { num2 });
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(2430875U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "App Id is {0}", new object[] { text });
					num = 1U;
				}
			}
			else
			{
				ULS.SendTraceTag(2430876U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "web is null");
			}
			XmlNodeList lobSystems = BdcModelFileUtil.GetLobSystems(bdcXmlDoc, nsMgr);
			foreach (object obj in lobSystems)
			{
				XmlNode xmlNode = (XmlNode)obj;
				string text2 = SPUtility.XmlGetAttrVal(xmlNode, "Type");
				string text3 = SPUtility.XmlGetAttrVal(xmlNode, "Name");
				XmlNodeList lobSystemInstances = BdcModelFileUtil.GetLobSystemInstances(bdcXmlDoc, text3, nsMgr);
				SystemType systemType = (SystemType)Enum.Parse(typeof(SystemType), text2);
				string authModePropertyName = BdcModelFileUtil.GetAuthModePropertyName(systemType);
				uint num3 = 0U;
				XmlNodeList entitiesInLobSystem = BdcModelFileUtil.GetEntitiesInLobSystem(bdcXmlDoc, text3, nsMgr);
				if (entitiesInLobSystem != null)
				{
					num3 = (uint)entitiesInLobSystem.Count;
				}
				foreach (object obj2 in lobSystemInstances)
				{
					XmlNode xmlNode2 = (XmlNode)obj2;
					string text4 = SPUtility.XmlGetAttrVal(xmlNode2, "Name");
					string lobSystemInstanceProperty = BdcModelFileUtil.GetLobSystemInstanceProperty(bdcXmlDoc, text3, text4, authModePropertyName, nsMgr, false);
					uint num4 = 0U;
					SqmConstants.SqmLobAuthenticationMode sqmLobAuthenticationMode;
					if (Enum.TryParse<SqmConstants.SqmLobAuthenticationMode>(lobSystemInstanceProperty, true, out sqmLobAuthenticationMode))
					{
						num4 = (uint)sqmLobAuthenticationMode;
					}
					uint[] array = new uint[]
					{
						(uint)systemType,
						num4,
						num2,
						num3,
						num
					};
					SQM.AddToStream(SQMDP.DATAID_BDC_UPLOAD_USAGE, ref array);
					ULS.SendTraceTag(1953927U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Sqm Data - System Type: {0}, AuthMode: {1}, Total Connections: {2}, Entity count: {3}, EctScrop: {4}", new object[] { text2, lobSystemInstanceProperty, num2, num3, num });
				}
			}
			ULS.SendTraceTag(2109593U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Out LogImportedBdcModelSqmData");
		}

		// Token: 0x0600BD79 RID: 48505 RVA: 0x004CBEE4 File Offset: 0x004CA0E4
		internal static string GetAuthModePropertyName(SystemType type)
		{
			string text;
			if (type != SystemType.Database)
			{
				switch (type)
				{
				case SystemType.Wcf:
					return "WcfAuthenticationMode";
				case SystemType.OData:
					return "ODataServiceAuthenticationMode";
				}
				text = string.Empty;
			}
			else
			{
				text = "AuthenticationMode";
			}
			return text;
		}

		// Token: 0x04006F80 RID: 28544
		internal static readonly Dictionary<string, bool> s_dictPropertyWhiteList = new Dictionary<string, bool>(5)
		{
			{ "WcfMexDocumentUrl", true },
			{ "ODataServiceMetadataUrl", true },
			{ "ODataServiceUrl", true },
			{ "WcfEndpointAddress", true },
			{ "ODataConnectionSettingsId", true },
			{ "RdbConnection Data Source", true }
		};
	}
}
