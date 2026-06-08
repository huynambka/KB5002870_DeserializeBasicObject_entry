using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;

namespace Microsoft.SharePoint.Upgrade;

internal sealed class SPXmlConfiguration : XmlDocument
{
	internal const string NameSpacePrefix = "u";

	internal const string NameSpaceUri = "urn:Microsoft.SharePoint.Upgrade";

	internal const string SchemaName = "Microsoft.SharePoint.Upgrade.XmlConfigurationSchema.xsd";

	internal const string attrName = "Name";

	internal static readonly string ConfigXPath = "/u:Config";

	internal static readonly string AssemblyXPath = ConfigXPath + "/u:Assembly";

	internal static readonly string DelegatePropertyXPath = ConfigXPath + "/u:SequenceProperties";

	internal static readonly string WebTemplateUpgradeXPath = ConfigXPath + "/u:WebTemplate";

	internal static readonly string FeatureUpgradeXPath = ConfigXPath + "/u:FeatureUpgrade";

	private static XmlTextReader m_xtrXsd;

	private static Stream m_strmResource;

	private static XmlNamespaceManager m_xnManager;

	private string m_strFile;

	private SPLog m_log;

	private int m_cerr;

	internal bool IsValid;

	internal Assembly Assembly;

	internal uint AssemblyOrder;

	private static Stream ResourceStream
	{
		get
		{
			if (m_strmResource == null)
			{
				Assembly executingAssembly = Assembly.GetExecutingAssembly();
				m_strmResource = executingAssembly.GetManifestResourceStream("Microsoft.SharePoint.Upgrade.XmlConfigurationSchema.xsd");
			}
			return m_strmResource;
		}
	}

	private static XmlTextReader XsdXmlTextReader
	{
		get
		{
			if (m_xtrXsd == null)
			{
				m_xtrXsd = new XmlTextReader(ResourceStream);
				m_xtrXsd.DtdProcessing = DtdProcessing.Prohibit;
			}
			return m_xtrXsd;
		}
	}

	internal static XmlNamespaceManager XmlNamespaceManager
	{
		get
		{
			if (m_xnManager == null)
			{
				XmlNameTable nameTable = new NameTable();
				m_xnManager = new XmlNamespaceManager(nameTable);
				m_xnManager.AddNamespace("u", "urn:Microsoft.SharePoint.Upgrade");
			}
			return m_xnManager;
		}
	}

	internal string FileName => m_strFile;

	internal SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(GetType());
			}
			return m_log;
		}
	}

	internal SPXmlConfiguration(string strFile)
	{
		m_strFile = strFile;
		Load();
		Parse();
	}

	internal List<SPXmlWebTemplateConfiguration> GetWebTemplateConfigurations(int idSiteTemplate, uint lcid)
	{
		List<SPXmlWebTemplateConfiguration> list = new List<SPXmlWebTemplateConfiguration>();
		string xpath = string.Format(CultureInfo.InvariantCulture, WebTemplateUpgradeXPath, new object[1] { idSiteTemplate });
		XmlNodeList xmlNodeList = base.DocumentElement.SelectNodes(xpath, XmlNamespaceManager);
		foreach (XmlNode item in xmlNodeList)
		{
			SPXmlWebTemplateConfiguration sPXmlWebTemplateConfiguration = new SPXmlWebTemplateConfiguration(this, item);
			if (sPXmlWebTemplateConfiguration.SupportsLanguage(lcid))
			{
				list.Add(sPXmlWebTemplateConfiguration);
			}
		}
		return list;
	}

	private void Load()
	{
		XmlTextReader xmlTextReader = null;
		XmlReader xmlReader = null;
		XmlReaderSettings xmlReaderSettings = null;
		new FileIOPermission(FileIOPermissionAccess.Read, m_strFile).Assert();
		try
		{
			xmlTextReader = new XmlTextReader(m_strFile);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.Schemas.Add("urn:Microsoft.SharePoint.Upgrade", XsdXmlTextReader);
			xmlReaderSettings.ValidationEventHandler += ValidationCallBack;
			xmlReader = XmlReader.Create(xmlTextReader, xmlReaderSettings);
			ResourceStream.Seek(0L, SeekOrigin.Begin);
			XsdXmlTextReader.ResetState();
			base.Load(xmlReader);
			if (m_cerr == 0)
			{
				IsValid = true;
			}
			else
			{
				Log.ErrorTag(2459290u, "Errors found in file " + m_strFile);
			}
		}
		catch (XmlException exception)
		{
			Log.ErrorTag(2459291u, "Failed to load XML upgrade configuration file " + m_strFile + ".  Aborting the upgrade.", exception);
			throw;
		}
		catch (XmlSchemaException exception2)
		{
			Log.ErrorTag(2459292u, "Failed to validate the schema of XML upgrade configuration file " + m_strFile + ".  Aborting the upgrade.", exception2);
			throw;
		}
		finally
		{
			if (xmlTextReader != null)
			{
				xmlTextReader.Close();
				xmlTextReader = null;
			}
			if (xmlReader != null)
			{
				xmlReader.Close();
				xmlReader = null;
			}
			CodeAccessPermission.RevertAssert();
		}
	}

	private void Parse()
	{
		if (IsValid)
		{
			InitializeAssemblyFields();
		}
	}

	private void InitializeAssemblyFields()
	{
		XmlNode xmlNode = SelectSingleNode(AssemblyXPath, XmlNamespaceManager);
		if (xmlNode == null)
		{
			return;
		}
		XmlAttributeCollection attributes = xmlNode.Attributes;
		XmlNode namedItem = attributes.GetNamedItem("Name");
		string value = namedItem.Value;
		XmlNode firstChild = xmlNode.FirstChild;
		AssemblyOrder = uint.Parse(firstChild.InnerXml, CultureInfo.InvariantCulture);
		try
		{
			Assembly = Assembly.Load(value);
		}
		catch (FileNotFoundException exception)
		{
			Log.ErrorTag(2459293u, null, exception);
			throw;
		}
		catch (Exception exception2)
		{
			Log.ErrorTag(2459294u, null, exception2);
			throw;
		}
	}

	private void ValidationCallBack(object sender, ValidationEventArgs args)
	{
		m_cerr++;
		Log.ErrorTag(2459295u, "\r\nValidation error: " + args.Message);
		XmlSchemaException exception = args.Exception;
		if (exception != null)
		{
			Log.ErrorTag(2459296u, "\r\n    Line " + exception.LineNumber.ToString(CultureInfo.InvariantCulture) + ", character " + exception.LinePosition.ToString(CultureInfo.InvariantCulture));
		}
	}
}
