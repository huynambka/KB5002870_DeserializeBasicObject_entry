using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using System.Xml.Schema;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.Win32;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ApplicationRegistry : IndividuallySecurableMetadataObject
{
	public const string BdcMetadataElementNamespace = "http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog";

	private const string RegKeyOfficeServerBin = "SOFTWARE\\Microsoft\\Office Server\\16.0";

	private const string RegKeyValueBinPath = "BinPath";

	private const string BdcMetadataSchemaFile = "BDCMetadata.xsd";

	private const string BdcMetadataResourceSchemaFile = "BDCMetadataResource.xsd";

	private static ApplicationRegistry instance;

	private static object sync = new object();

	private static XmlSchemaSet metadataPackageSchemaSet;

	private static XmlSchemaSet metadataResourcePackageSchemaSet;

	private static RegistryPermission registryPermission = new RegistryPermission(PermissionState.Unrestricted);

	private static FileIOPermission filePermission = new FileIOPermission(PermissionState.Unrestricted);

	private LobSystemInstanceCollection lobSystemInstanceCollection;

	private LobSystemCollection lobSystemCollection;

	public static ApplicationRegistry Instance
	{
		get
		{
			if (instance == null)
			{
				lock (sync)
				{
					if (instance == null)
					{
						Initialize();
					}
				}
			}
			return instance;
		}
	}

	public LobSystemCollection LobSystems => lobSystemCollection;

	public LobSystemInstanceCollection LobSystemInstances => lobSystemInstanceCollection;

	private ApplicationRegistry(uint applicationRegistryId)
		: base(applicationRegistryId, "ApplicationRegistry", isCached: true, 0)
	{
		lobSystemCollection = new LobSystemCollection();
		lobSystemInstanceCollection = new LobSystemInstanceCollection();
	}

	public LobSystemCollection GetLobSystemsLikeName(string nameQuery)
	{
		return new LobSystemCollection(nameQuery);
	}

	public LobSystemInstanceCollection GetLobSystemInstancesLikeName(string nameQuery)
	{
		return new LobSystemInstanceCollection(nameQuery);
	}

	public LobSystem ImportPackage(string xml, ParseContext context, Encoding encoding, PackageContents packageContents)
	{
		if (xml == null)
		{
			throw new ArgumentNullException("xml");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (encoding == null)
		{
			throw new ArgumentNullException("encoding");
		}
		MemoryStream memoryStream = new MemoryStream(encoding.GetBytes(xml));
		try
		{
			return ImportPackage(memoryStream, context, packageContents);
		}
		finally
		{
			memoryStream.Close();
		}
	}

	public LobSystem ImportPackage(Stream stream, ParseContext context, PackageContents packageContents)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.IsDirty)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8773));
		}
		XmlTextReader xmlTextReader = null;
		try
		{
			xmlTextReader = new XmlTextReader(stream);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			return ImportPackage(xmlTextReader, context, packageContents);
		}
		finally
		{
			xmlTextReader?.Close();
		}
	}

	public LobSystem ImportPackage(XmlReader reader, ParseContext context, PackageContents packageContents)
	{
		FormDigestWrapper.ValidateFormDigest();
		if (reader == null)
		{
			throw new ArgumentNullException("reader");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (context.IsDirty)
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8773));
		}
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ConformanceLevel = ConformanceLevel.Document;
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		if ((packageContents & PackageContents.Model) == PackageContents.Model)
		{
			xmlReaderSettings.Schemas = metadataPackageSchemaSet;
		}
		else
		{
			xmlReaderSettings.Schemas = metadataResourcePackageSchemaSet;
		}
		XmlReader xmlReader = XmlReader.Create(reader, xmlReaderSettings);
		IXmlLineInfo xmlLineInfo = xmlReader as IXmlLineInfo;
		try
		{
			context.IsDirty = true;
			ULS.SendTraceTag(959473712u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Starting Import of package. ");
			LobSystem lobSystem = null;
			lobSystem = (((packageContents & PackageContents.Model) != PackageContents.Model) ? LobSystem.MergeXml(xmlReader, context, packageContents) : LobSystem.ReadXml(xmlReader, context, packageContents));
			ULS.SendTraceTag(959473713u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Completed Import of package {0}. ", lobSystem.Name);
			return lobSystem;
		}
		catch (XmlException ex)
		{
			if (context.ImportedLobSystem != null && (packageContents & PackageContents.Model) == PackageContents.Model)
			{
				context.ImportedLobSystem.Delete();
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8599), new object[3] { ex.Message, ex.LineNumber, ex.LinePosition }), ex, context);
		}
		catch (XmlSchemaValidationException ex2)
		{
			if (context.ImportedLobSystem != null && (packageContents & PackageContents.Model) == PackageContents.Model)
			{
				context.ImportedLobSystem.Delete();
			}
			throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8599), new object[3] { ex2.Message, ex2.LineNumber, ex2.LinePosition }), ex2, context);
		}
		catch (PackageFormatException ex3)
		{
			if (context.ImportedLobSystem != null && (packageContents & PackageContents.Model) == PackageContents.Model)
			{
				context.ImportedLobSystem.Delete();
			}
			if (xmlLineInfo != null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8599), new object[3] { ex3.Message, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition }), ex3.InnerException, context);
			}
			throw;
		}
		catch (Exception ex4)
		{
			if (context.ImportedLobSystem != null && (packageContents & PackageContents.Model) == PackageContents.Model)
			{
				context.ImportedLobSystem.Delete();
			}
			if (xmlLineInfo != null)
			{
				throw new PackageFormatException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8599), new object[3] { ex4.Message, xmlLineInfo.LineNumber, xmlLineInfo.LinePosition }), ex4, context);
			}
			throw new PackageFormatException(ex4.Message, ex4);
		}
		finally
		{
			xmlReader.Close();
		}
	}

	public void ExportPackage(string lobSystemName, Stream stream, PackageContents packageContents)
	{
		if (string.IsNullOrEmpty(lobSystemName))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8772), "lobSystemName");
		}
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		ExportPackage(lobSystemName, stream, Encoding.UTF8, packageContents);
	}

	public void ExportPackage(string lobSystemName, Stream stream, Encoding encoding, PackageContents packageContents)
	{
		if (string.IsNullOrEmpty(lobSystemName))
		{
			throw new ArgumentException(StringResourceManager.GetString((LocStringId)8772), "lobSystemName");
		}
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (encoding == null)
		{
			throw new ArgumentNullException("encoding");
		}
		LobSystem lobSystem = null;
		foreach (LobSystem lobSystem2 in Instance.LobSystems)
		{
			if (lobSystem2.Name.Equals(lobSystemName))
			{
				lobSystem = lobSystem2;
				break;
			}
		}
		if (lobSystem == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8598), new object[1] { lobSystemName }), "lobSystemName");
		}
		if (!lobSystem.GetAccessControlList().AccessCheck(BdcRights.Edit))
		{
			throw new AccessDeniedException(lobSystem.GetAccessControlList(), lobSystem.GetType(), lobSystem.Name);
		}
		XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
		xmlWriterSettings.Encoding = encoding;
		xmlWriterSettings.Indent = true;
		XmlWriter xmlWriter = XmlWriter.Create(stream, xmlWriterSettings);
		xmlWriter.WriteStartDocument(standalone: true);
		try
		{
			ULS.SendTraceTag(959473714u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Starting Export of package {0}. ", lobSystemName);
			lobSystem.WriteXml(xmlWriter, packageContents);
			ULS.SendTraceTag(959473715u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, "Completed Export of package {0}. ", lobSystemName);
		}
		finally
		{
			xmlWriter.Close();
		}
	}

	protected override IList<IndividuallySecurableMetadataObject> GetIndividuallySecurableMetadataObjectChildren()
	{
		IList<IndividuallySecurableMetadataObject> list = new List<IndividuallySecurableMetadataObject>();
		foreach (LobSystem lobSystem in LobSystems)
		{
			list.Add(lobSystem);
		}
		return list;
	}

	private static void Initialize()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		uint applicationRegistryId = 0u;
		SqlCommand sqlCommand = new SqlCommand("SELECT Id FROM AR_ApplicationRegistry");
		sqlCommand.CommandType = CommandType.Text;
		SqlDataReader sqlDataReader = null;
		try
		{
			SqlSession sqlSession = SqlSessionProvider.Instance().GetSqlSession();
			sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			if (!sqlDataReader.Read())
			{
				throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8774));
			}
			applicationRegistryId = Convert.ToUInt32((int)sqlDataReader[0]);
		}
		finally
		{
			sqlDataReader?.Close();
		}
		metadataPackageSchemaSet = new XmlSchemaSet();
		metadataResourcePackageSchemaSet = new XmlSchemaSet();
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			registryPermission.Assert();
			string text = "";
			try
			{
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Office Server\\16.0");
				text = (string)registryKey.GetValue("BinPath");
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			filePermission.Assert();
			try
			{
				metadataPackageSchemaSet.Add("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog", text + "\\BDCMetadata.xsd");
				metadataResourcePackageSchemaSet.Add("http://schemas.microsoft.com/office/2006/03/BusinessDataCatalog", text + "\\BDCMetadataResource.xsd");
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		});
		instance = new ApplicationRegistry(applicationRegistryId);
	}
}
