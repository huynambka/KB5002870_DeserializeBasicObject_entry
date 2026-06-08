using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using Microsoft.SharePoint;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Parser;

namespace Microsoft.Office.SharePoint.ClientExtensions.Publishing;

internal static class EntityTransmogrifier
{
	internal static readonly string EntityFileName;

	private static readonly string InvalidSPWebInstanceDescription;

	private static readonly string InvalidDestinationUrlDescription;

	private static readonly string MissingDestinationUrlDescription;

	public static readonly string PropertyNameEntityNamespace;

	public static readonly string PropertyNameEntityName;

	static EntityTransmogrifier()
	{
		EntityFileName = "metadata.xml.deploy";
		InvalidSPWebInstanceDescription = "Invalid SPWeb instance.";
		InvalidDestinationUrlDescription = "Invalid destination Url specified.";
		MissingDestinationUrlDescription = "The specified destination Url does not exist.";
		PropertyNameEntityNamespace = "EntityNamespace";
		PropertyNameEntityName = "Entity";
	}

	public static void Transform(SPWeb spWeb, string destinationUrl)
	{
		if (spWeb == null)
		{
			throw new ArgumentException(InvalidSPWebInstanceDescription, "spWeb");
		}
		if (string.IsNullOrEmpty(destinationUrl))
		{
			throw new ArgumentNullException("destinationUrl", InvalidDestinationUrlDescription);
		}
		SPFolder folder = spWeb.GetFolder(destinationUrl);
		if (folder == null || !folder.Exists)
		{
			throw new ArgumentException(MissingDestinationUrlDescription, "destinationUrl");
		}
		List<SPList> entityLists = GetEntityLists(spWeb);
		if (entityLists != null && entityLists.Count != 0)
		{
			DoTransform(folder, entityLists);
		}
	}

	public static void Transform(SPWeb spWeb, List<Entity> entities, SPFolder destinationFolder, Version clientVersion)
	{
		if (spWeb == null)
		{
			throw new ArgumentException(InvalidSPWebInstanceDescription, "spWeb");
		}
		if (destinationFolder == null || !destinationFolder.Exists)
		{
			throw new ArgumentException(MissingDestinationUrlDescription, "destinationFolder");
		}
		if (entities != null && entities.Count != 0)
		{
			DoTransform(destinationFolder, entities, clientVersion);
		}
	}

	private static void DoTransform(SPFolder entityFolder, List<SPList> entityLists)
	{
		SPSite site = entityFolder.ParentWeb.Site;
		SPServiceContext context = SPServiceContext.GetContext(site);
		AdministrationMetadataCatalog administrationMetadataCatalog = BdcServiceApplicationHelper.GetAdministrationMetadataCatalog(context);
		string text = GenerateTempModelName(entityFolder);
		Model val = null;
		try
		{
			val = Model.Create(text, false, administrationMetadataCatalog);
			foreach (SPList entityList in entityLists)
			{
				Entity entity = administrationMetadataCatalog.GetEntity(entityList.DataSource.GetProperty(PropertyNameEntityNamespace), entityList.DataSource.GetProperty(PropertyNameEntityName));
				val.AddEntity(entity);
			}
			MemoryStream memoryStream = new MemoryStream();
			administrationMetadataCatalog.ExportPackage(text, (Stream)memoryStream, Encoding.Unicode, (PackageContents)31, "Client");
			if (memoryStream != null && memoryStream.CanSeek)
			{
				memoryStream.Seek(0L, SeekOrigin.Begin);
			}
			entityFolder.Files.Add(EntityFileName, (Stream)memoryStream, true);
		}
		finally
		{
			if (val != null)
			{
				val.DeleteNoCascade();
			}
		}
	}

	private static MemoryStream FixClientSpecificProperties(MemoryStream modelStream, Version clientVersion)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(new NameTable());
		xmlNamespaceManager.AddNamespace("ns", "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog");
		XmlDocument xmlDocument = new XmlDocument(xmlNamespaceManager.NameTable);
		using (XmlReader reader = XmlReader.Create(modelStream))
		{
			xmlDocument.Load(reader);
		}
		LobiClientInfo officeClientInfo = LobiClientUtility.GetOfficeClientInfo(clientVersion);
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("ns:Model/ns:LobSystems/ns:LobSystem/ns:Entities/ns:Entity/ns:Methods/ns:Method//ns:Property[@Name='RdbCommandType'] | ns:Model/ns:LobSystems/ns:LobSystem/ns:Entities/ns:Entity/ns:Methods/ns:Method//ns:TypeDescriptor[contains(@TypeName,'System.Data')]", xmlNamespaceManager);
		foreach (XmlNode item in xmlNodeList)
		{
			XmlAttribute xmlAttribute = null;
			xmlAttribute = ((string.Compare(item.Name, "Property", StringComparison.OrdinalIgnoreCase) != 0) ? item.Attributes["TypeName"] : item.Attributes["Type"]);
			xmlAttribute.Value = Regex.Replace(xmlAttribute.Value, "System.Data,[ \t]*Version[ \t]*=[ \t]*[0-9]+.[0-9].[0-9].[0-9]", "System.Data, Version=" + officeClientInfo.DotNetRuntimeVersion.ToString(2) + ".0.0", RegexOptions.IgnoreCase);
		}
		xmlNodeList = xmlDocument.SelectNodes("ns:Model/ns:LobSystems/ns:LobSystem//ns:Properties/ns:Property[@Name='WsdlFetchSsoProviderImplementation' or @Name='SsoProviderImplementation']", xmlNamespaceManager);
		foreach (XmlNode item2 in xmlNodeList)
		{
			item2.InnerXml = Regex.Replace(item2.InnerXml, "Microsoft.Office.SecureStoreService.Server.SecureStoreProvider[ \t]*,[ \t]*Microsoft.Office.SecureStoreService,[ \t]*Version[ \t]*=[ \t]*[0-9]+.0.0.0", "Microsoft.Office.BusinessData.Infrastructure.SecureStore.LocalSecureStoreProvider, Microsoft.Office.BusinessData, Version=" + officeClientInfo.OfficeAssemblyVersion.Major + ".0.0.0", RegexOptions.IgnoreCase);
		}
		MemoryStream memoryStream = new MemoryStream();
		using (XmlWriter xmlWriter = XmlWriter.Create(memoryStream, new XmlWriterSettings
		{
			Indent = true,
			Encoding = Encoding.Unicode,
			CloseOutput = false
		}))
		{
			xmlDocument.WriteTo(xmlWriter);
			xmlWriter.Flush();
		}
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	private static void FixAcls(Stream modelStream)
	{
		string decodedNtAuthUsers = BdcAccessControlList.DecodedNtAuthUsers;
		string text = "http://schemas.microsoft.com/windows/2007/BusinessDataCatalog";
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlReader reader = XmlReader.Create(modelStream))
		{
			xmlDocument.Load(reader);
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("bdc", text);
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes("//bdc:AccessControlList", xmlNamespaceManager);
		modelStream.SetLength(0L);
		XmlElement xmlElement = xmlDocument.CreateElement("AccessControlList", text);
		xmlElement.InnerXml = "<AccessControlEntry Principal=\"" + decodedNtAuthUsers + "\" xmlns=\"" + text + "\"><Right BdcRight=\"Execute\" /></AccessControlEntry>";
		foreach (XmlNode item in xmlNodeList)
		{
			item.ParentNode.ReplaceChild(xmlElement.CloneNode(deep: true), item);
		}
		using (XmlWriter xmlWriter = XmlWriter.Create(modelStream, new XmlWriterSettings
		{
			Indent = true,
			Encoding = Encoding.Unicode,
			CloseOutput = false
		}))
		{
			xmlDocument.WriteTo(xmlWriter);
			xmlWriter.Flush();
		}
		modelStream.Seek(0L, SeekOrigin.Begin);
	}

	private static void DoTransform(SPFolder entityFolder, List<Entity> entities, Version clientVersion)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		SPSite site = entityFolder.ParentWeb.Site;
		SPServiceContext context = SPServiceContext.GetContext(site);
		AdministrationMetadataCatalog administrationMetadataCatalog = BdcServiceApplicationHelper.GetAdministrationMetadataCatalog(context);
		string text = GenerateTempModelName(entityFolder);
		Model val = null;
		MemoryStream memoryStream = null;
		try
		{
			val = Model.Create(text, false, administrationMetadataCatalog);
			bool flag = false;
			foreach (Entity entity in entities)
			{
				if ((int)entity.LobSystem.SystemType == 9)
				{
					flag = true;
				}
				val.AddEntity(entity);
			}
			PackageContents val2 = (PackageContents)31;
			LobiClientInfo officeClientInfo = LobiClientUtility.GetOfficeClientInfo(clientVersion);
			if (!LobiClientUtility.IsCurrentVersion(officeClientInfo) && !flag)
			{
				val2 = (PackageContents)15;
			}
			memoryStream = new MemoryStream();
			administrationMetadataCatalog.ExportPackage(text, (Stream)memoryStream, Encoding.Unicode, val2, "Client");
			if (memoryStream != null && memoryStream.CanSeek)
			{
				memoryStream.Seek(0L, SeekOrigin.Begin);
			}
			FixAcls(memoryStream);
			MemoryStream memoryStream2 = null;
			using (memoryStream2 = FixClientSpecificProperties(memoryStream, clientVersion))
			{
				SPFile val3 = entityFolder.Files.Add(EntityFileName, (Stream)memoryStream2, true);
				if (val3 != null)
				{
					MageUtil.SetDontSaveInTemplateFlag(val3);
				}
			}
		}
		finally
		{
			if (val != null)
			{
				val.DeleteNoCascade();
			}
		}
	}

	private static string GenerateTempModelName(SPFolder entityFolder)
	{
		string text = entityFolder.ServerRelativeUrl + Guid.NewGuid().ToString("N");
		if (text.Length > 255)
		{
			text = text.Substring(text.Length - 255 - 1);
		}
		return text;
	}

	internal static List<SPList> GetEntityLists(SPWeb spWeb)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected O, but got Unknown
		List<SPList> list = new List<SPList>();
		if (spWeb != null && spWeb.Lists != null && ((SPBaseCollection)spWeb.Lists).Count > 0)
		{
			foreach (SPList item in (SPBaseCollection)spWeb.Lists)
			{
				SPList val = item;
				if (val.DataSource != null)
				{
					list.Add(val);
				}
			}
		}
		return list;
	}
}
