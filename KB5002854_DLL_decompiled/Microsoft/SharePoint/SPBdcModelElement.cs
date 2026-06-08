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

namespace Microsoft.SharePoint;

internal class SPBdcModelElement : SPElementDefinition
{
	private class LobSystemNode
	{
		private XmlNode m_lsNode;

		private List<LobSystemInstanceNode> m_lsiNodes = new List<LobSystemInstanceNode>();

		internal string Name => SPUtility.XmlGetAttrVal(m_lsNode, "Name");

		internal bool PersistMetadataUriOnUpdate => SPUtility.XmlAttrAsBool(m_lsNode, "PersistMetadataUriOnUpdate");

		internal IEnumerable<LobSystemInstanceNode> LobSystemInstances => m_lsiNodes;

		internal LobSystemNode(XmlNode lsNode)
		{
			m_lsNode = lsNode;
			XmlNodeList childNodes = m_lsNode.ChildNodes;
			if (childNodes == null)
			{
				return;
			}
			foreach (XmlNode item in childNodes)
			{
				if (item.NodeType == XmlNodeType.Element && string.CompareOrdinal(item.Name, "LobSystemInstance") == 0)
				{
					m_lsiNodes.Add(new LobSystemInstanceNode(item));
				}
			}
		}
	}

	private class LobSystemInstanceNode
	{
		private XmlNode m_lsiNode;

		internal string Name => SPUtility.XmlGetAttrVal(m_lsiNode, "Name");

		internal bool PersistUriOnUpdate => SPUtility.XmlAttrAsBool(m_lsiNode, "PersistUriOnUpdate");

		internal LobSystemInstanceNode(XmlNode lsiNode)
		{
			m_lsiNode = lsiNode;
		}
	}

	private struct BdcConnection
	{
		public string ConnectionId { get; private set; }

		public string MetadataConnectionId { get; private set; }

		public BdcConnection(string connectionId, string metadataConnectionId)
		{
			this = default(BdcConnection);
			ConnectionId = connectionId;
			MetadataConnectionId = metadataConnectionId;
		}
	}

	internal const string c_bdcMetadataDocLibName = "BusinessDataMetadataCatalog";

	internal const string c_bdcModelFileName = "BDCMetadata.bdcm";

	private List<LobSystemNode> m_lobSystems;

	public static string RootTag => "BdcModel";

	public string BdcModelFilePath => GetRootAttrVal("Path").Trim();

	public bool ValidateModel => GetRootAttrIsTrue("ValidateModel");

	private IEnumerable<LobSystemNode> LobSystems
	{
		get
		{
			EnsureLobSystemsPopulated();
			return m_lobSystems;
		}
	}

	internal override void Validate()
	{
		ULS.SendTraceTag(860313u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Validating BdcModel element in feature '{0}' with Id '{1}'.", base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id);
		base.Validate();
		ValidateBdcModelElementCount();
		ValidateBdcModelFilePath();
		XmlDocument bdcXmlDoc = null;
		XmlNamespaceManager nsmgr = null;
		using (Stream bdcModelFileStream = base.FeatureDefinition.SPFeatureDefinitionContext.LoadFileAsStream(base.FeatureDefinition, BdcModelFilePath))
		{
			bdcXmlDoc = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(bdcModelFileStream, out nsmgr);
		}
		ValidateLobSystemTypes(bdcXmlDoc, nsmgr);
		ValidateLobSystemAndLobSystemInstanceNodes(bdcXmlDoc, nsmgr);
		ULS.SendTraceTag(860315u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Validation for BdcModel element in feature '{0}' with Id '{1}' succeeded.", base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id);
	}

	private void ValidateBdcModelElementCount()
	{
		int num = 0;
		SPElementDefinitionCollection elementDefinitions = base.FeatureDefinition.GetElementDefinitions(CultureInfo.InvariantCulture);
		foreach (SPElementDefinition item in (IEnumerable)elementDefinitions)
		{
			if (item is SPBdcModelElement)
			{
				num++;
				if (num > 1)
				{
					throw new SPException(SPResource.GetString("MultipleBdcModelElementsInFeature", base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id));
				}
			}
		}
	}

	private void ValidateBdcModelFilePath()
	{
		if (!base.FeatureDefinition.SPFeatureDefinitionContext.FileExists(base.FeatureDefinition, BdcModelFilePath))
		{
			throw new SPException(SPResource.GetString("MissingFileForBdcModelElement", BdcModelFilePath, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id));
		}
	}

	private void ValidateBdcModel(SPWeb web)
	{
		if (!ValidateModel)
		{
			return;
		}
		using Stream bdcModelFileStream = base.FeatureDefinition.SPFeatureDefinitionContext.LoadFileAsStream(base.FeatureDefinition, BdcModelFilePath);
		try
		{
			LoadAndValidateBdcModelFile(web, bdcModelFileStream, out var _);
		}
		catch (PackageFormatException ex)
		{
			throw new SPException(SPResource.GetString("InvalidBdcModel", BdcModelFilePath, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id, ex.Message), ex);
		}
	}

	private void ValidateLobSystemTypes(XmlDocument bdcXmlDoc, XmlNamespaceManager nsmgr)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Invalid comparison between Unknown and I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Invalid comparison between Unknown and I4
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		XmlNodeList lobSystems = BdcModelFileUtil.GetLobSystems(bdcXmlDoc, nsmgr);
		foreach (XmlNode item in lobSystems)
		{
			SystemType result = (SystemType)6;
			Enum.TryParse<SystemType>(SPUtility.XmlGetAttrVal(item, "Type"), out result);
			if ((int)result != 1 && (int)result != 8 && (int)result != 10)
			{
				throw new SPException(SPResource.GetString("NotSupportedLobSystemType", SPUtility.XmlGetAttrVal(item, "Name"), SPUtility.XmlGetAttrVal(item, "Type"), BdcModelFilePath, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id));
			}
			if ((int)result != 8)
			{
				continue;
			}
			string text = SPUtility.XmlGetAttrVal(item, "Name");
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new SPException(SPResource.GetString("InvalidBdcModel", BdcModelFilePath, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id, SPResource.GetString("MissingLobSystemNameAttribute", "Name")));
			}
			WcfAuthenticationMode result2 = WcfAuthenticationMode.Credentials;
			string lobSystemProperty = BdcModelFileUtil.GetLobSystemProperty(bdcXmlDoc, text, "WsdlFetchAuthenticationMode", nsmgr, throwIfNotPresent: false);
			if (string.IsNullOrEmpty(lobSystemProperty) || !Enum.TryParse<WcfAuthenticationMode>(lobSystemProperty, out result2) || result2 != WcfAuthenticationMode.PassThrough)
			{
				throw new SPException(SPResource.GetString("InvalidWcfMetadataAuthenticationMode", text, BdcModelFilePath, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id));
			}
			XmlNodeList lobSystemInstances = BdcModelFileUtil.GetLobSystemInstances(bdcXmlDoc, text, nsmgr);
			foreach (XmlNode item2 in lobSystemInstances)
			{
				string text2 = SPUtility.XmlGetAttrVal(item2, "Name");
				if (string.IsNullOrWhiteSpace(text2))
				{
					throw new SPException(SPResource.GetString("InvalidBdcModel", BdcModelFilePath, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id, SPResource.GetString("MissingLobSystemInstanceNameAttribute", "Name")));
				}
				result2 = WcfAuthenticationMode.Credentials;
				lobSystemProperty = BdcModelFileUtil.GetLobSystemInstanceProperty(bdcXmlDoc, text, text2, "WcfAuthenticationMode", nsmgr, throwIfNotPresent: false);
				if (string.IsNullOrEmpty(lobSystemProperty) || !Enum.TryParse<WcfAuthenticationMode>(lobSystemProperty, out result2) || result2 != WcfAuthenticationMode.PassThrough)
				{
					throw new SPException(SPResource.GetString("InvalidWcfAuthenticationMode", text2, text, BdcModelFilePath, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id));
				}
			}
		}
	}

	private void ValidateLobSystemAndLobSystemInstanceNodes(XmlDocument bdcXmlDoc, XmlNamespaceManager nsmgr)
	{
		foreach (LobSystemNode lobSystem2 in LobSystems)
		{
			XmlNode lobSystem = BdcModelFileUtil.GetLobSystem(bdcXmlDoc, lobSystem2.Name, nsmgr, throwIfNotPresent: false);
			if (lobSystem == null)
			{
				throw new SPException(SPResource.GetString("LobSystemMissingInBdcModelFile", lobSystem2.Name, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id, BdcModelFilePath));
			}
			string strA = SPUtility.XmlGetAttrVal(lobSystem, "Type");
			if (string.CompareOrdinal(strA, "Database") == 0 && lobSystem2.PersistMetadataUriOnUpdate)
			{
				throw new SPException(SPResource.GetString("InvalidLobSystemAttributeValue", lobSystem2.Name));
			}
			foreach (LobSystemInstanceNode lobSystemInstance2 in lobSystem2.LobSystemInstances)
			{
				XmlNode lobSystemInstance = BdcModelFileUtil.GetLobSystemInstance(bdcXmlDoc, lobSystem2.Name, lobSystemInstance2.Name, nsmgr, throwIfNotPresent: false);
				if (lobSystemInstance == null)
				{
					throw new SPException(SPResource.GetString("LobSystemInstanceMissingInBdcModelFile", lobSystemInstance2.Name, lobSystem2.Name, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id, BdcModelFilePath));
				}
			}
		}
	}

	internal override void ElementActivated(SPFeaturePropertyCollection props, SPSqlCommand sqlcmdAppendOnly, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
	{
		ULS.SendTraceTag(860316u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Provsioning BdcModel element in feature '{0}' with Id '{1}'.", base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id);
		ValidateBdcModel(web);
		SPList metadataCatalogDocLib = web.Lists.TryGetList("BusinessDataMetadataCatalog");
		if (metadataCatalogDocLib == null)
		{
			Guid uniqueID = web.Lists.Add("BusinessDataMetadataCatalog", string.Empty, SPListTemplateType.DocumentLibrary);
			metadataCatalogDocLib = web.Lists.GetListById(uniqueID, bThrowException: false);
		}
		metadataCatalogDocLib.Hidden = true;
		metadataCatalogDocLib.NoCrawl = true;
		metadataCatalogDocLib.ReadOnlyUI = true;
		bool logSqmData = false;
		IDictionary<string, IDictionary<string, string>> existingLobSystemInstanceUris = null;
		SPFile fileByUrlNoThrow = metadataCatalogDocLib.RootFolder.Files.GetFileByUrlNoThrow("BDCMetadata.bdcm");
		if (fileByUrlNoThrow != null && fileByUrlNoThrow.Exists)
		{
			using Stream bdcModelFileStream = fileByUrlNoThrow.OpenBinaryStream(SPOpenBinaryOptions.None);
			existingLobSystemInstanceUris = ReadLobSystemInstanceUris(bdcModelFileStream);
		}
		else
		{
			logSqmData = true;
		}
		TemporaryDirectory outputBdcFileDirectory = new TemporaryDirectory();
		try
		{
			outputBdcFileDirectory.EnsureDirectoryExists();
			SecurityContext.RunAsProcess(delegate
			{
				using Stream stream = base.FeatureDefinition.SPFeatureDefinitionContext.LoadFileAsStream(base.FeatureDefinition, BdcModelFilePath);
				using Stream stream2 = File.Open(Path.Combine(outputBdcFileDirectory.FullPath, "BdcModelTemp1.bdcm"), FileMode.Create, FileAccess.ReadWrite);
				using Stream stream3 = File.Open(Path.Combine(outputBdcFileDirectory.FullPath, "BdcModelTemp2.bdcm"), FileMode.Create, FileAccess.ReadWrite);
				Stream stream4 = stream;
				if (existingLobSystemInstanceUris != null && existingLobSystemInstanceUris.Keys.Count > 0)
				{
					FixupBdcModelWithLobSystemInstanceUris(stream4, existingLobSystemInstanceUris, stream2);
					stream4 = stream2;
					stream4.Seek(0L, SeekOrigin.Begin);
				}
				RemoveSsoApplicationIdAndSetConnectionId(web, stream4, stream3);
				stream4 = stream3;
				stream4.Seek(0L, SeekOrigin.Begin);
				metadataCatalogDocLib.RootFolder.Files.Add("BDCMetadata.bdcm", stream4, overwrite: true);
				if (logSqmData)
				{
					try
					{
						XmlNamespaceManager nsmgr = null;
						stream4.Seek(0L, SeekOrigin.Begin);
						XmlDocument bdcXmlDoc = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(stream4, out nsmgr);
						BdcModelFileUtil.LogImportedBdcModelSqmData(bdcXmlDoc, nsmgr, web);
						return;
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2109591u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Medium, "Exception occured while logging Sqm data. Exception message: {0}", ex.Message);
						return;
					}
				}
			});
		}
		finally
		{
			if (outputBdcFileDirectory != null)
			{
				((IDisposable)outputBdcFileDirectory).Dispose();
			}
		}
		ULS.SendTraceTag(860318u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Provisioning for BdcModel element in feature '{0}' with Id '{1}' succeeded.", base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id);
	}

	internal override void ElementDeactivating(SPSqlCommand sqlcmdAppendOnly, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
	{
	}

	private void EnsureLobSystemsPopulated()
	{
		if (m_lobSystems != null)
		{
			return;
		}
		m_lobSystems = new List<LobSystemNode>();
		XmlNodeList childNodes = base.XmlDefinition.ChildNodes;
		if (childNodes == null)
		{
			return;
		}
		foreach (XmlNode item in childNodes)
		{
			if (item.NodeType == XmlNodeType.Element && string.CompareOrdinal(item.Name, "LobSystem") == 0)
			{
				m_lobSystems.Add(new LobSystemNode(item));
			}
		}
	}

	private IDictionary<string, IDictionary<string, string>> ReadLobSystemInstanceUris(Stream bdcModelFileStream)
	{
		Dictionary<string, IDictionary<string, string>> dictionary = new Dictionary<string, IDictionary<string, string>>();
		XmlDocument xmlDocument = null;
		XmlNamespaceManager nsmgr = null;
		xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(bdcModelFileStream, out nsmgr);
		XmlNodeList lobSystems = BdcModelFileUtil.GetLobSystems(xmlDocument, nsmgr);
		foreach (XmlNode item in lobSystems)
		{
			string lobSystemName = SPUtility.XmlGetAttrVal(item, "Name");
			string text = SPUtility.XmlGetAttrVal(item, "Type");
			string text2 = null;
			string text3 = null;
			switch (text)
			{
			case "OData":
				text2 = "ODataServiceUrl";
				text3 = "ODataServiceMetadataUrl";
				break;
			case "Wcf":
				text2 = "WcfEndpointAddress";
				text3 = "WcfMexDocumentUrl";
				break;
			case "Database":
				text2 = "RdbConnection Data Source";
				break;
			}
			LobSystemNode lobSystemNode = LobSystems.FirstOrDefault((LobSystemNode ls) => string.CompareOrdinal(ls.Name, lobSystemName) == 0);
			dictionary.Add(lobSystemName, new Dictionary<string, string>());
			string lobSystemProperty = BdcModelFileUtil.GetLobSystemProperty(xmlDocument, lobSystemName, "ODataConnectionSettingsId", nsmgr, throwIfNotPresent: false);
			if (lobSystemProperty != null)
			{
				dictionary[lobSystemName].Add("MetadataEndpointUri", "ODataConnectionSettingsId=" + lobSystemProperty);
			}
			else if (lobSystemNode != null && lobSystemNode.PersistMetadataUriOnUpdate)
			{
				string lobSystemProperty2 = BdcModelFileUtil.GetLobSystemProperty(xmlDocument, lobSystemName, text3, nsmgr, throwIfNotPresent: false);
				if (lobSystemProperty2 != null)
				{
					dictionary[lobSystemName].Add("MetadataEndpointUri", text3 + "=" + lobSystemProperty2);
				}
			}
			XmlNodeList lobSystemInstances = BdcModelFileUtil.GetLobSystemInstances(xmlDocument, lobSystemName, nsmgr);
			foreach (XmlNode item2 in lobSystemInstances)
			{
				string lobSystemInstanceName = SPUtility.XmlGetAttrVal(item2, "Name");
				LobSystemInstanceNode lobSystemInstanceNode = null;
				if (lobSystemNode != null)
				{
					lobSystemInstanceNode = lobSystemNode.LobSystemInstances.FirstOrDefault((LobSystemInstanceNode lsi) => string.CompareOrdinal(lsi.Name, lobSystemInstanceName) == 0);
				}
				string lobSystemInstanceProperty = BdcModelFileUtil.GetLobSystemInstanceProperty(xmlDocument, lobSystemName, lobSystemInstanceName, "ODataConnectionSettingsId", nsmgr, throwIfNotPresent: false);
				if (lobSystemInstanceProperty != null)
				{
					dictionary[lobSystemName].Add(lobSystemInstanceName, "ODataConnectionSettingsId=" + lobSystemInstanceProperty);
				}
				else if (lobSystemInstanceNode != null && lobSystemInstanceNode.PersistUriOnUpdate)
				{
					string lobSystemInstanceProperty2 = BdcModelFileUtil.GetLobSystemInstanceProperty(xmlDocument, lobSystemName, lobSystemInstanceName, text2, nsmgr, throwIfNotPresent: false);
					if (lobSystemInstanceProperty2 != null)
					{
						dictionary[lobSystemName].Add(lobSystemInstanceName, text2 + "=" + lobSystemInstanceProperty2);
					}
				}
			}
		}
		return dictionary;
	}

	private static void FixupBdcModelWithLobSystemInstanceUris(Stream bdcModelFileStream, IDictionary<string, IDictionary<string, string>> lobSystemInstanceUris, Stream outputFileStream)
	{
		XmlDocument xmlDocument = null;
		XmlNamespaceManager nsmgr = null;
		xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(bdcModelFileStream, out nsmgr);
		foreach (string key in lobSystemInstanceUris.Keys)
		{
			foreach (string key2 in lobSystemInstanceUris[key].Keys)
			{
				string text = lobSystemInstanceUris[key][key2];
				int num = text.IndexOf('=');
				string text2 = text.Substring(0, num);
				string propertyValue = text.Substring(num + 1);
				if (string.CompareOrdinal(key2, "MetadataEndpointUri") == 0)
				{
					BdcModelFileUtil.SetLobSystemProperty(xmlDocument, key, text2, propertyValue, nsmgr);
				}
				else
				{
					BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, key, key2, text2, propertyValue, nsmgr);
				}
				ULS.SendTraceTag(860353u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Restored the property '{0}' for LobSystem/LobSystemInstance '{1}/{2}' in the BDC model file being provisioned from the existing model file.", text2, key, key2);
			}
		}
		xmlDocument.Save(outputFileStream);
	}

	private static void RemoveSsoApplicationIdAndSetConnectionId(SPWeb web, Stream bdcModelFileStream, Stream outputFileStream)
	{
		XmlDocument xmlDocument = null;
		XmlNamespaceManager nsmgr = null;
		xmlDocument = BdcModelFileUtil.LoadBdcModelFileStreamAsXmlDocument(bdcModelFileStream, out nsmgr);
		XmlNodeList lobSystems = BdcModelFileUtil.GetLobSystems(xmlDocument, nsmgr);
		foreach (XmlNode item in lobSystems)
		{
			string text = SPUtility.XmlGetAttrVal(item, "Name");
			string strA = SPUtility.XmlGetAttrVal(item, "Type");
			if (string.CompareOrdinal(strA, "Wcf") == 0)
			{
				BdcModelFileUtil.RemoveLobSystemProperty(xmlDocument, text, "WsdlFetchSsoApplicationId", nsmgr);
				BdcModelFileUtil.RemoveLobSystemProperty(xmlDocument, text, "WsdlFetchSsoProviderImplementation", nsmgr);
			}
			else if (string.CompareOrdinal(strA, "OData") == 0)
			{
				BdcModelFileUtil.RemoveLobSystemProperty(xmlDocument, text, "SsoApplicationId", nsmgr);
				BdcModelFileUtil.RemoveLobSystemProperty(xmlDocument, text, "SsoProviderImplementation", nsmgr);
			}
			XmlNodeList lobSystemInstances = BdcModelFileUtil.GetLobSystemInstances(xmlDocument, text, nsmgr);
			if (string.CompareOrdinal(strA, "OData") == 0 && lobSystems.Count == 1 && lobSystemInstances.Count == 1)
			{
				BdcConnection appBdcConnection = GetAppBdcConnection(web);
				if (appBdcConnection.ConnectionId != null)
				{
					string text2 = SPUtility.XmlGetAttrVal(lobSystemInstances[0], "Name");
					BdcModelFileUtil.SetLobSystemInstanceProperty(xmlDocument, text, text2, "ODataConnectionSettingsId", appBdcConnection.ConnectionId, nsmgr);
					ULS.SendTraceTag(1667100u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Successfully updated the lobSystemInstance {0} in the BDC model deployed on web {1} with the connection id {2}.", text2, web.Url, appBdcConnection.ConnectionId);
				}
				if (appBdcConnection.MetadataConnectionId != null)
				{
					BdcModelFileUtil.SetLobSystemProperty(xmlDocument, text, "ODataConnectionSettingsId", appBdcConnection.ConnectionId, nsmgr);
					ULS.SendTraceTag(1667101u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Successfully updated the lobSystem {0} in the BDC model deployed on web {1} with the metadata connection id {2}.", text, web.Url, appBdcConnection.ConnectionId);
				}
			}
			foreach (XmlNode item2 in lobSystemInstances)
			{
				string lobSystemInstanceName = SPUtility.XmlGetAttrVal(item2, "Name");
				BdcModelFileUtil.RemoveLobSystemInstanceProperty(xmlDocument, text, lobSystemInstanceName, "SsoApplicationId", nsmgr);
				BdcModelFileUtil.RemoveLobSystemInstanceProperty(xmlDocument, text, lobSystemInstanceName, "SecondarySsoApplicationId", nsmgr);
				BdcModelFileUtil.RemoveLobSystemInstanceProperty(xmlDocument, text, lobSystemInstanceName, "SsoProviderImplementation", nsmgr);
			}
		}
		ULS.SendTraceTag(1622724u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, ULSTraceLevel.Verbose, "Successfully removed SsoApplicationId properties from the BDC model.");
		xmlDocument.Save(outputFileStream);
	}

	private static BdcConnection GetAppBdcConnection(SPWeb web)
	{
		ConnectionSettings val = null;
		ConnectionSettings metadataConnection = null;
		string connectionId = null;
		string metadataConnectionId = null;
		if (!string.IsNullOrEmpty(web.OAuthAppId))
		{
			string[] permissibleConnectionsForApp = SPBdcConnectionAppPermissionProvider.GetPermissibleConnectionsForApp(SPServiceContext.GetContext(web.Site), web.OAuthAppId);
			if (permissibleConnectionsForApp.Length == 1)
			{
				try
				{
					val = SPBdcConnectionAppPermissionProvider.GetBdcConnection(permissibleConnectionsForApp[0], out metadataConnection);
					connectionId = val.Name;
					if (metadataConnection != null)
					{
						metadataConnectionId = metadataConnection.Name;
					}
				}
				catch (SPException)
				{
				}
			}
		}
		return new BdcConnection(connectionId, metadataConnectionId);
	}

	private static IMetadataCatalog LoadAndValidateBdcModelFile(SPWeb web, Stream bdcModelFileStream, out string[] errors)
	{
		errors = new string[0];
		FileBackedMetadataCatalog fileBackedMetadataCatalog = new FileBackedMetadataCatalog(web);
		using XmlReader reader = XmlReader.Create(bdcModelFileStream);
		ParseContext parseContext = new ParseContext();
		fileBackedMetadataCatalog.ImportPackage(reader, parseContext, PackageContents.Model | PackageContents.LocalizedNames | PackageContents.Permissions | PackageContents.Properties);
		errors = parseContext.Errors;
		return (IMetadataCatalog)(object)fileBackedMetadataCatalog;
	}
}
