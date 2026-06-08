using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Schema;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030AD RID: 12461
	internal sealed class SPXmlConfiguration : XmlDocument
	{
		// Token: 0x17009B3F RID: 39743
		// (get) Token: 0x0601E363 RID: 123747 RVA: 0x00A7573C File Offset: 0x00A7393C
		private static Stream ResourceStream
		{
			get
			{
				if (SPXmlConfiguration.m_strmResource == null)
				{
					Assembly executingAssembly = Assembly.GetExecutingAssembly();
					SPXmlConfiguration.m_strmResource = executingAssembly.GetManifestResourceStream("Microsoft.SharePoint.Upgrade.XmlConfigurationSchema.xsd");
				}
				return SPXmlConfiguration.m_strmResource;
			}
		}

		// Token: 0x17009B40 RID: 39744
		// (get) Token: 0x0601E364 RID: 123748 RVA: 0x00A7576B File Offset: 0x00A7396B
		private static XmlTextReader XsdXmlTextReader
		{
			get
			{
				if (SPXmlConfiguration.m_xtrXsd == null)
				{
					SPXmlConfiguration.m_xtrXsd = new XmlTextReader(SPXmlConfiguration.ResourceStream);
					SPXmlConfiguration.m_xtrXsd.DtdProcessing = DtdProcessing.Prohibit;
				}
				return SPXmlConfiguration.m_xtrXsd;
			}
		}

		// Token: 0x17009B41 RID: 39745
		// (get) Token: 0x0601E365 RID: 123749 RVA: 0x00A75794 File Offset: 0x00A73994
		internal static XmlNamespaceManager XmlNamespaceManager
		{
			get
			{
				if (SPXmlConfiguration.m_xnManager == null)
				{
					XmlNameTable xmlNameTable = new NameTable();
					SPXmlConfiguration.m_xnManager = new XmlNamespaceManager(xmlNameTable);
					SPXmlConfiguration.m_xnManager.AddNamespace("u", "urn:Microsoft.SharePoint.Upgrade");
				}
				return SPXmlConfiguration.m_xnManager;
			}
		}

		// Token: 0x17009B42 RID: 39746
		// (get) Token: 0x0601E366 RID: 123750 RVA: 0x00A757D2 File Offset: 0x00A739D2
		internal string FileName
		{
			get
			{
				return this.m_strFile;
			}
		}

		// Token: 0x17009B43 RID: 39747
		// (get) Token: 0x0601E367 RID: 123751 RVA: 0x00A757DA File Offset: 0x00A739DA
		internal SPLog Log
		{
			get
			{
				if (this.m_log == null)
				{
					this.m_log = SPLog.GetInstance(base.GetType());
				}
				return this.m_log;
			}
		}

		// Token: 0x0601E368 RID: 123752 RVA: 0x00A757FB File Offset: 0x00A739FB
		internal SPXmlConfiguration(string strFile)
		{
			this.m_strFile = strFile;
			this.Load();
			this.Parse();
		}

		// Token: 0x0601E369 RID: 123753 RVA: 0x00A75818 File Offset: 0x00A73A18
		internal List<SPXmlWebTemplateConfiguration> GetWebTemplateConfigurations(int idSiteTemplate, uint lcid)
		{
			List<SPXmlWebTemplateConfiguration> list = new List<SPXmlWebTemplateConfiguration>();
			string text = string.Format(CultureInfo.InvariantCulture, SPXmlConfiguration.WebTemplateUpgradeXPath, new object[] { idSiteTemplate });
			XmlNodeList xmlNodeList = base.DocumentElement.SelectNodes(text, SPXmlConfiguration.XmlNamespaceManager);
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				SPXmlWebTemplateConfiguration spxmlWebTemplateConfiguration = new SPXmlWebTemplateConfiguration(this, xmlNode);
				if (spxmlWebTemplateConfiguration.SupportsLanguage(lcid))
				{
					list.Add(spxmlWebTemplateConfiguration);
				}
			}
			return list;
		}

		// Token: 0x0601E36A RID: 123754 RVA: 0x00A758C4 File Offset: 0x00A73AC4
		private void Load()
		{
			XmlTextReader xmlTextReader = null;
			XmlReader xmlReader = null;
			new FileIOPermission(FileIOPermissionAccess.Read, this.m_strFile).Assert();
			try
			{
				xmlTextReader = new XmlTextReader(this.m_strFile);
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ValidationType = ValidationType.Schema;
				xmlReaderSettings.Schemas.Add("urn:Microsoft.SharePoint.Upgrade", SPXmlConfiguration.XsdXmlTextReader);
				xmlReaderSettings.ValidationEventHandler += this.ValidationCallBack;
				xmlReader = XmlReader.Create(xmlTextReader, xmlReaderSettings);
				SPXmlConfiguration.ResourceStream.Seek(0L, SeekOrigin.Begin);
				SPXmlConfiguration.XsdXmlTextReader.ResetState();
				base.Load(xmlReader);
				if (this.m_cerr == 0)
				{
					this.IsValid = true;
				}
				else
				{
					this.Log.ErrorTag(2459290U, "Errors found in file " + this.m_strFile);
				}
			}
			catch (XmlException ex)
			{
				this.Log.ErrorTag(2459291U, "Failed to load XML upgrade configuration file " + this.m_strFile + ".  Aborting the upgrade.", ex);
				throw;
			}
			catch (XmlSchemaException ex2)
			{
				this.Log.ErrorTag(2459292U, "Failed to validate the schema of XML upgrade configuration file " + this.m_strFile + ".  Aborting the upgrade.", ex2);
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

		// Token: 0x0601E36B RID: 123755 RVA: 0x00A75A24 File Offset: 0x00A73C24
		private void Parse()
		{
			if (!this.IsValid)
			{
				return;
			}
			this.InitializeAssemblyFields();
		}

		// Token: 0x0601E36C RID: 123756 RVA: 0x00A75A38 File Offset: 0x00A73C38
		private void InitializeAssemblyFields()
		{
			XmlNode xmlNode = base.SelectSingleNode(SPXmlConfiguration.AssemblyXPath, SPXmlConfiguration.XmlNamespaceManager);
			if (xmlNode == null)
			{
				return;
			}
			XmlAttributeCollection attributes = xmlNode.Attributes;
			XmlNode namedItem = attributes.GetNamedItem("Name");
			string value = namedItem.Value;
			XmlNode firstChild = xmlNode.FirstChild;
			this.AssemblyOrder = uint.Parse(firstChild.InnerXml, CultureInfo.InvariantCulture);
			try
			{
				this.Assembly = Assembly.Load(value);
			}
			catch (FileNotFoundException ex)
			{
				this.Log.ErrorTag(2459293U, null, ex);
				throw;
			}
			catch (Exception ex2)
			{
				this.Log.ErrorTag(2459294U, null, ex2);
				throw;
			}
		}

		// Token: 0x0601E36D RID: 123757 RVA: 0x00A75AEC File Offset: 0x00A73CEC
		private void ValidationCallBack(object sender, ValidationEventArgs args)
		{
			this.m_cerr++;
			this.Log.ErrorTag(2459295U, "\r\nValidation error: " + args.Message);
			XmlSchemaException exception = args.Exception;
			if (exception != null)
			{
				this.Log.ErrorTag(2459296U, "\r\n    Line " + exception.LineNumber.ToString(CultureInfo.InvariantCulture) + ", character " + exception.LinePosition.ToString(CultureInfo.InvariantCulture));
			}
		}

		// Token: 0x0401929F RID: 103071
		internal const string NameSpacePrefix = "u";

		// Token: 0x040192A0 RID: 103072
		internal const string NameSpaceUri = "urn:Microsoft.SharePoint.Upgrade";

		// Token: 0x040192A1 RID: 103073
		internal const string SchemaName = "Microsoft.SharePoint.Upgrade.XmlConfigurationSchema.xsd";

		// Token: 0x040192A2 RID: 103074
		internal const string attrName = "Name";

		// Token: 0x040192A3 RID: 103075
		internal static readonly string ConfigXPath = "/u:Config";

		// Token: 0x040192A4 RID: 103076
		internal static readonly string AssemblyXPath = SPXmlConfiguration.ConfigXPath + "/u:Assembly";

		// Token: 0x040192A5 RID: 103077
		internal static readonly string DelegatePropertyXPath = SPXmlConfiguration.ConfigXPath + "/u:SequenceProperties";

		// Token: 0x040192A6 RID: 103078
		internal static readonly string WebTemplateUpgradeXPath = SPXmlConfiguration.ConfigXPath + "/u:WebTemplate";

		// Token: 0x040192A7 RID: 103079
		internal static readonly string FeatureUpgradeXPath = SPXmlConfiguration.ConfigXPath + "/u:FeatureUpgrade";

		// Token: 0x040192A8 RID: 103080
		private static XmlTextReader m_xtrXsd;

		// Token: 0x040192A9 RID: 103081
		private static Stream m_strmResource;

		// Token: 0x040192AA RID: 103082
		private static XmlNamespaceManager m_xnManager;

		// Token: 0x040192AB RID: 103083
		private string m_strFile;

		// Token: 0x040192AC RID: 103084
		private SPLog m_log;

		// Token: 0x040192AD RID: 103085
		private int m_cerr;

		// Token: 0x040192AE RID: 103086
		internal bool IsValid;

		// Token: 0x040192AF RID: 103087
		internal Assembly Assembly;

		// Token: 0x040192B0 RID: 103088
		internal uint AssemblyOrder;
	}
}
