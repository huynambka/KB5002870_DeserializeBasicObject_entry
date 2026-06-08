using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal static class BdcModelFileUtil
{
	internal static readonly Dictionary<string, bool> s_dictPropertyWhiteList = new Dictionary<string, bool>(5)
	{
		{ "WcfMexDocumentUrl", true },
		{ "ODataServiceMetadataUrl", true },
		{ "ODataServiceUrl", true },
		{ "WcfEndpointAddress", true },
		{ "ODataConnectionSettingsId", true },
		{ "RdbConnection Data Source", true }
	};

	internal static XmlNodeList GetLobSystems(XmlDocument bdcXmlDoc, XmlNamespaceManager nsmgr)
	{
		return bdcXmlDoc.DocumentElement.SelectNodes("/ns:Model/ns:LobSystems/ns:LobSystem", nsmgr);
	}

	internal static XmlNode GetLobSystem(XmlDocument bdcXmlDoc, string lobSystemName, XmlNamespaceManager nsmgr, bool throwIfNotPresent = true)
	{
		XmlNode xmlNode = bdcXmlDoc.DocumentElement.SelectSingleNode("/ns:Model/ns:LobSystems/ns:LobSystem[@Name=\"" + lobSystemName + "\"]", nsmgr);
		if (xmlNode == null && throwIfNotPresent)
		{
			string message = SPResource.GetString("InvalidLobSystemName", lobSystemName);
			throw new ArgumentException(message);
		}
		return xmlNode;
	}

	internal static string GetLobSystemType(XmlDocument bdcXmlDoc, string lobSystemName, XmlNamespaceManager nsmgr)
	{
		XmlNode lobSystem = GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr);
		return SPUtility.XmlGetAttrVal(lobSystem, "Type");
	}

	internal static XmlNodeList GetLobSystemInstances(XmlDocument bdcXmlDoc, string lobSystemName, XmlNamespaceManager nsmgr)
	{
		XmlNode lobSystem = GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr);
		return lobSystem.SelectNodes("ns:LobSystemInstances/ns:LobSystemInstance", nsmgr);
	}

	internal static XmlNode GetLobSystemInstance(XmlDocument bdcXmlDoc, string lobSystemName, string lobSystemInstanceName, XmlNamespaceManager nsmgr, bool throwIfNotPresent = true)
	{
		XmlNode lobSystem = GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr);
		XmlNode xmlNode = lobSystem.SelectSingleNode("ns:LobSystemInstances/ns:LobSystemInstance[@Name=\"" + lobSystemInstanceName + "\"]", nsmgr);
		if (xmlNode == null && throwIfNotPresent)
		{
			string message = SPResource.GetString("InvalidLobSystemInstanceName", lobSystemInstanceName);
			throw new ArgumentException(message);
		}
		return xmlNode;
	}

	internal static XmlNodeList GetEntitiesInLobSystem(XmlDocument bdcXmlDoc, string lobSystemName, XmlNamespaceManager nsmgr)
	{
		XmlNode lobSystem = GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr);
		if (lobSystem == null)
		{
			throw new ArgumentException(lobSystemName);
		}
		return lobSystem.SelectNodes("ns:Entities/ns:Entity", nsmgr);
	}

	internal static string GetLobSystemProperty(XmlDocument bdcXmlDoc, string lobSystemName, string propertyName, XmlNamespaceManager nsmgr, bool throwIfNotPresent = true)
	{
		XmlNode lobSystem = GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr);
		bool isPropertyPresent;
		string property = GetProperty(bdcXmlDoc, lobSystem, propertyName, nsmgr, out isPropertyPresent);
		if (!isPropertyPresent && throwIfNotPresent)
		{
			string message = SPResource.GetString("InvalidLobSystemPropertyName", propertyName, lobSystemName);
			throw new ArgumentException(message);
		}
		return property;
	}

	internal static void SetLobSystemProperty(XmlDocument bdcXmlDoc, string lobSystemName, string propertyName, string propertyValue, XmlNamespaceManager nsmgr)
	{
		XmlNode lobSystem = GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr);
		SetProperty(bdcXmlDoc, lobSystem, propertyName, propertyValue, nsmgr);
	}

	internal static void RemoveLobSystemProperty(XmlDocument bdcXmlDoc, string lobSystemName, string propertyName, XmlNamespaceManager nsmgr)
	{
		XmlNode lobSystem = GetLobSystem(bdcXmlDoc, lobSystemName, nsmgr);
		RemoveProperty(lobSystem, propertyName, nsmgr);
	}

	internal static string GetLobSystemInstanceProperty(XmlDocument bdcXmlDoc, string lobSystemName, string lobSystemInstanceName, string propertyName, XmlNamespaceManager nsmgr, bool throwIfNotPresent = true)
	{
		XmlNode lobSystemInstance = GetLobSystemInstance(bdcXmlDoc, lobSystemName, lobSystemInstanceName, nsmgr);
		bool isPropertyPresent;
		string property = GetProperty(bdcXmlDoc, lobSystemInstance, propertyName, nsmgr, out isPropertyPresent);
		if (!isPropertyPresent && throwIfNotPresent)
		{
			string message = SPResource.GetString("InvalidLobSystemInstancePropertyName", propertyName, lobSystemInstanceName);
			throw new ArgumentException(message);
		}
		return property;
	}

	internal static void SetLobSystemInstanceProperty(XmlDocument bdcXmlDoc, string lobSystemName, string lobSystemInstanceName, string propertyName, string propertyValue, XmlNamespaceManager nsmgr)
	{
		XmlNode lobSystemInstance = GetLobSystemInstance(bdcXmlDoc, lobSystemName, lobSystemInstanceName, nsmgr);
		SetProperty(bdcXmlDoc, lobSystemInstance, propertyName, propertyValue, nsmgr);
	}

	internal static void RemoveLobSystemInstanceProperty(XmlDocument bdcXmlDoc, string lobSystemName, string lobSystemInstanceName, string propertyName, XmlNamespaceManager nsmgr)
	{
		XmlNode lobSystemInstance = GetLobSystemInstance(bdcXmlDoc, lobSystemName, lobSystemInstanceName, nsmgr);
		RemoveProperty(lobSystemInstance, propertyName, nsmgr);
	}

	private static string GetProperty(XmlDocument bdcXmlDoc, XmlNode parentNode, string propertyName, XmlNamespaceManager nsmgr, out bool isPropertyPresent)
	{
		string result = null;
		XmlNode xmlNode = parentNode.SelectSingleNode("ns:Properties/ns:Property[@Name=\"" + propertyName + "\"]", nsmgr);
		if (xmlNode != null)
		{
			isPropertyPresent = true;
			result = xmlNode.InnerText;
		}
		else
		{
			isPropertyPresent = false;
		}
		return result;
	}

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
			xmlNode = CreateProperty(bdcXmlDoc, propertyName, "System.String");
			xmlNode2.AppendChild(xmlNode);
		}
		xmlNode.InnerText = propertyValue;
	}

	private static void RemoveProperty(XmlNode parentNode, string propertyName, XmlNamespaceManager nsmgr)
	{
		XmlNode xmlNode = parentNode.SelectSingleNode("ns:Properties", nsmgr);
		XmlNode xmlNode2 = parentNode.SelectSingleNode("ns:Properties/ns:Property[@Name=\"" + propertyName + "\"]", nsmgr);
		if (xmlNode != null && xmlNode2 != null)
		{
			xmlNode.RemoveChild(xmlNode2);
		}
	}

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

	internal static string GetProperty(SPWeb web, string lobSystemName, string lobSystemInstanceName, string propertyName)
	{
		ValidateReadWriteAllowedOnProperty(lobSystemName, propertyName);
		SPFile bdcModelFile = GetBdcModelFile(web);
		if (bdcModelFile == null || !bdcModelFile.Exists)
		{
			string message = SPResource.GetString("MetadataCatalogFileNotAvailable", "BDCMetadata.bdcm", (web != null) ? web.Url : string.Empty);
			throw new FileNotFoundException(message);
		}
		string result = null;
		using (Stream bdcModelFileStream = bdcModelFile.OpenBinaryStream(SPOpenBinaryOptions.None))
		{
			XmlDocument xmlDocument = null;
			XmlNamespaceManager nsmgr = null;
			xmlDocument = LoadBdcModelFileStreamAsXmlDocument(bdcModelFileStream, out nsmgr);
			result = (string.IsNullOrEmpty(lobSystemInstanceName) ? GetLobSystemProperty(xmlDocument, lobSystemName, propertyName, nsmgr) : GetLobSystemInstanceProperty(xmlDocument, lobSystemName, lobSystemInstanceName, propertyName, nsmgr));
		}
		return result;
	}

	internal static void SetProperty(SPWeb web, string lobSystemName, string lobSystemInstanceName, string propertyName, string propertyValue)
	{
		ValidateReadWriteAllowedOnProperty(lobSystemName, propertyName);
		SPFile bdcModelFile = GetBdcModelFile(web);
		if (bdcModelFile == null || !bdcModelFile.Exists)
		{
			string message = SPResource.GetString("MetadataCatalogFileNotAvailable", "BDCMetadata.bdcm", (web != null) ? web.Url : string.Empty);
			throw new FileNotFoundException(message);
		}
		SPList metadataCatalogDocLib = bdcModelFile.DocumentLibrary;
		TemporaryDirectory tempBdcFileDirectory = new TemporaryDirectory();
		try
		{
			tempBdcFileDirectory.EnsureDirectoryExists();
			SecurityContext.RunAsProcess(delegate
			{
				using Stream bdcModelFileStream = bdcModelFile.OpenBinaryStream(SPOpenBinaryOptions.None);
				using Stream stream = File.Open(Path.Combine(tempBdcFileDirectory.FullPath, "BDCMetadata.bdcm"), FileMode.Create, FileAccess.ReadWrite);
				XmlDocument xmlDocument = null;
				XmlNamespaceManager nsmgr = null;
				xmlDocument = LoadBdcModelFileStreamAsXmlDocument(bdcModelFileStream, out nsmgr);
				if (!string.IsNullOrEmpty(lobSystemInstanceName))
				{
					SetLobSystemInstanceProperty(xmlDocument, lobSystemName, lobSystemInstanceName, propertyName, propertyValue, nsmgr);
				}
				else
				{
					SetLobSystemProperty(xmlDocument, lobSystemName, propertyName, propertyValue, nsmgr);
				}
				xmlDocument.Save(stream);
				metadataCatalogDocLib.RootFolder.Files.Add("BDCMetadata.bdcm", stream, overwrite: true);
				ULS.SendTraceTag(1065685u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Successfully updated the property '{0}' with value '{1}' in the BDC model provisioned on web {2}.", propertyName, propertyValue, web.Url);
			});
		}
		finally
		{
			if (tempBdcFileDirectory != null)
			{
				((IDisposable)tempBdcFileDirectory).Dispose();
			}
		}
	}

	private static void ValidateReadWriteAllowedOnProperty(string lobSystemName, string propertyName)
	{
		if (!s_dictPropertyWhiteList.ContainsKey(propertyName) || string.Compare(lobSystemName, "SQLAZURE", StringComparison.Ordinal) == 0)
		{
			string message = SPResource.GetString("ReadWriteNotAllowedOnProperty", propertyName);
			throw new InvalidOperationException(message);
		}
	}

	internal static XmlDocument LoadBdcModelFileStreamAsXmlDocument(Stream bdcModelFileStream, out XmlNamespaceManager nsmgr)
	{
		nsmgr = new XmlNamespaceManager(new NameTable());
		nsmgr.AddNamespace("ns", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog");
		XmlDocument xmlDocument = new XmlDocument(nsmgr.NameTable);
		using XmlReader reader = XmlReader.Create(bdcModelFileStream);
		xmlDocument.Load(reader);
		return xmlDocument;
	}

	internal static SPFile GetBdcModelFile(SPWeb web)
	{
		return web.Lists.TryGetList("BusinessDataMetadataCatalog")?.RootFolder.Files.GetFileByUrlNoThrow("BDCMetadata.bdcm");
	}

	internal static void LogImportedBdcModelSqmData(XmlDocument bdcXmlDoc, XmlNamespaceManager nsMgr, SPWeb web)
	{
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected I4, but got Unknown
		if (!SQM.IsSqmEnabled())
		{
			ULS.SendTraceTag(2167968u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "SQM is disabled. Not logging SQM data");
			return;
		}
		ULS.SendTraceTag(2109592u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Inside LogImportedBdcModelSqmData");
		uint num = 2u;
		uint num2 = 0u;
		if (web != null)
		{
			string empty = string.Empty;
			empty = ((SPAppRequestContext.Current == null) ? web.OAuthAppId : SPAppRequestContext.Current.AppIdentifier);
			string[] permissibleConnectionsForApp = SPBdcConnectionAppPermissionProvider.GetPermissibleConnectionsForApp(SPServiceContext.GetContext(web.Site), empty);
			num2 = (uint)permissibleConnectionsForApp.Length;
			ULS.SendTraceTag(2430874u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Total number of connections are {0}", num2);
			if (!string.IsNullOrEmpty(empty))
			{
				ULS.SendTraceTag(2430875u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "App Id is {0}", empty);
				num = 1u;
			}
		}
		else
		{
			ULS.SendTraceTag(2430876u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "web is null");
		}
		XmlNodeList lobSystems = GetLobSystems(bdcXmlDoc, nsMgr);
		foreach (XmlNode item in lobSystems)
		{
			string text = SPUtility.XmlGetAttrVal(item, "Type");
			string lobSystemName = SPUtility.XmlGetAttrVal(item, "Name");
			XmlNodeList lobSystemInstances = GetLobSystemInstances(bdcXmlDoc, lobSystemName, nsMgr);
			SystemType val = (SystemType)Enum.Parse(typeof(SystemType), text);
			string authModePropertyName = GetAuthModePropertyName(val);
			uint num3 = 0u;
			XmlNodeList entitiesInLobSystem = GetEntitiesInLobSystem(bdcXmlDoc, lobSystemName, nsMgr);
			if (entitiesInLobSystem != null)
			{
				num3 = (uint)entitiesInLobSystem.Count;
			}
			foreach (XmlNode item2 in lobSystemInstances)
			{
				string lobSystemInstanceName = SPUtility.XmlGetAttrVal(item2, "Name");
				string lobSystemInstanceProperty = GetLobSystemInstanceProperty(bdcXmlDoc, lobSystemName, lobSystemInstanceName, authModePropertyName, nsMgr, throwIfNotPresent: false);
				uint num4 = 0u;
				if (Enum.TryParse<SqmConstants.SqmLobAuthenticationMode>(lobSystemInstanceProperty, ignoreCase: true, out var result))
				{
					num4 = (uint)result;
				}
				uint[] values = new uint[5]
				{
					(uint)(int)val,
					num4,
					num2,
					num3,
					num
				};
				SQM.AddToStream(SQMDP.DATAID_BDC_UPLOAD_USAGE, ref values);
				ULS.SendTraceTag(1953927u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Verbose, "Sqm Data - System Type: {0}, AuthMode: {1}, Total Connections: {2}, Entity count: {3}, EctScrop: {4}", text, lobSystemInstanceProperty, num2, num3, num);
			}
		}
		ULS.SendTraceTag(2109593u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Out LogImportedBdcModelSqmData");
	}

	internal static string GetAuthModePropertyName(SystemType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected I4, but got Unknown
		string text = null;
		if ((int)type != 1)
		{
			return (type - 8) switch
			{
				0 => "WcfAuthenticationMode", 
				2 => "ODataServiceAuthenticationMode", 
				_ => string.Empty, 
			};
		}
		return "AuthenticationMode";
	}
}
