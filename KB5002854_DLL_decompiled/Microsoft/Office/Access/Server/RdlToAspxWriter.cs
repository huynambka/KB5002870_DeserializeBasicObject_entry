using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Access.Server;

[CLSCompliant(false)]
public static class RdlToAspxWriter
{
	private static class RdlTransform
	{
		private static XslCompiledTransform s_xslCompiledTransform = CreateRdlTransform();

		internal static XslCompiledTransform Instance => s_xslCompiledTransform;

		private static XslCompiledTransform CreateRdlTransform()
		{
			XmlReader xmlReader = null;
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform(enableDebug: false);
			Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("rdl.xsl");
			xmlReader = XmlReader.Create(new StreamReader(manifestResourceStream, Encoding.ASCII));
			xslCompiledTransform.Load(xmlReader, null, null);
			return xslCompiledTransform;
		}
	}

	private class RdlTransformExtension
	{
		private SPWeb m_web;

		private MSysAso m_msysasoList;

		private List<SystemQuery> m_systemQueries;

		private string m_reportName;

		private int m_autoGenQueryCount;

		protected MSysAso MSysAsoList
		{
			get
			{
				if (m_msysasoList == null)
				{
					m_msysasoList = new MSysAso(m_web);
				}
				return m_msysasoList;
			}
		}

		public IEnumerable<SystemQuery> GeneratedQueries => m_systemQueries;

		public RdlTransformExtension(SPWeb web, string reportName)
		{
			m_web = web;
			m_reportName = reportName;
			m_systemQueries = new List<SystemQuery>(2);
		}

		public string GetImageUrl(string imageName)
		{
			string result = string.Empty;
			if (imageName.StartsWith("=", StringComparison.Ordinal) || imageName.StartsWith("/", StringComparison.Ordinal))
			{
				return imageName;
			}
			SPListItem item = MSysAsoList.GetItem(imageName, AccessServerObjectType.Image);
			if (item != null)
			{
				SPAttachmentCollection attachments = item.Attachments;
				if (attachments.Count > 0)
				{
					string urlPrefix = attachments.UrlPrefix;
					urlPrefix = "/" + ImageObjectHandler.GetDocumentLibraryFolder(item.Web).Url + "/";
					result = urlPrefix + attachments[0];
				}
				else
				{
					ULS.SendTraceTag(1630697586u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Monitorable, "Image \"{0}\" not available during report compilation and will be omitted from report.", imageName);
					result = imageName;
				}
			}
			return result;
		}

		public string GetReplacementQueryName(string commandText, XPathNodeIterator fields)
		{
			if (fields.Count == 0)
			{
				return null;
			}
			SchemaFields schemaFields = new SchemaFields();
			ISchemaProvider schemaProvider = new QueryManager(m_web, null);
			IObjectMetaData metaData = schemaProvider.GetMetaData(commandText, AccessServerObjectType.Unknown);
			if (metaData != null && metaData.Fields != null)
			{
				schemaFields = metaData.Fields;
			}
			foreach (XPathNavigator field in fields)
			{
				if (schemaFields.FindByDisplayName(field.Value) == null)
				{
					throw new CompilationException(AccessServerMessageId.QueryException_InvalidResultPropertyName, field.Value);
				}
			}
			m_autoGenQueryCount++;
			string text = "_sq_r" + m_reportName + "_" + m_autoGenQueryCount.ToString(CultureInfo.InvariantCulture);
			string baseQueryName = commandText;
			if (!QueryUtilities.ValidObjectName(commandText))
			{
				m_autoGenQueryCount++;
				string text2 = "_sq_r" + m_reportName + "_" + m_autoGenQueryCount.ToString(CultureInfo.InvariantCulture);
				m_systemQueries.Add(new SystemQuery
				{
					QueryName = text2,
					SystemAxl = commandText
				});
				baseQueryName = text2;
			}
			using StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			SystemTableHandler.BuildShimQuery(stringWriter, baseQueryName, from XPathNavigator field in fields
				select field.Value);
			m_systemQueries.Add(new SystemQuery
			{
				QueryName = text,
				SystemAxl = stringWriter.ToString()
			});
			return text;
		}
	}

	internal struct SystemQuery
	{
		public string QueryName { get; set; }

		public string SystemAxl { get; set; }
	}

	private enum Collation
	{
		Albanian,
		Arabic,
		Chinese_PRC,
		Chinese_PRC_Stroke,
		Chinese_Taiwan_Bopomofo,
		Chinese_Taiwan_Stroke,
		Croatian,
		Cyrillic_General,
		Czech,
		Danish_Norwegian,
		Estonian,
		Finnish_Swedish,
		French,
		Georgian_Modern_Sort,
		German_PhoneBook,
		Greek,
		Hebrew,
		Hindi,
		Hungarian,
		Hungarian_Technical,
		Icelandic,
		Japanese,
		Japanese_Unicode,
		Korean_Wansung,
		Korean_Wansung_Unicode,
		Latin1_General,
		Latvian,
		Lithuanian,
		Lithuanian_Classic,
		Traditional_Spanish,
		Modern_Spanish,
		Polish,
		Romanian,
		Slovak,
		Slovenian,
		Thai,
		Turkish,
		Ukrainian,
		Vietnamese,
		Azeri_Cyrillic_90,
		Azeri_Latin_90,
		Chinese_Hong_Kong_Stroke_90,
		Divehi_90,
		Indic_General_90,
		Kazakh_90,
		Macedonian_FYROM_90,
		Syriac_90,
		Tatar_90,
		Uzbek_Latin_90
	}

	public const int DefaultSharedDataSourceSize = 350;

	public const int DefaultReportAspxSize = 1700;

	public const int ReportTransformPadding = 400;

	private const string EventHandlerPrefix = "Access.AccessApplication.";

	private const string RdlTransformResourceName = "rdl.xsl";

	private const string DataSourceResourceName = "ads.rsds";

	private const string ReportPageResourceName = "report.aspx";

	private const string ReportElement = "Report";

	private const string CustomPropertiesElement = "CustomProperties";

	private const string CustomPropertyElement = "CustomProperty";

	private const string NameElement = "Name";

	private const string ValueElement = "Value";

	private const string CaptionPropertyName = "Caption";

	internal static void WriteRsds(TextWriter textWriter, SPWeb web)
	{
		using StreamReader streamReader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("ads.rsds"));
		textWriter.Write(streamReader.ReadToEnd());
	}

	internal static void WriteAspx(TextWriter textWriter, string rdlString, string reportName, string reportPath)
	{
		string reportCaption = GetReportCaption(rdlString);
		reportCaption = (string.IsNullOrEmpty(reportCaption) ? reportName : reportCaption);
		using StreamReader streamReader = new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("report.aspx"));
		textWriter.Write(string.Format(CultureInfo.InvariantCulture, streamReader.ReadToEnd(), new object[2]
		{
			SPHttpUtility.HtmlEncode(reportCaption),
			SPHttpUtility.HtmlEncode(reportPath)
		}));
	}

	internal static void WriteRdl(TextWriter textWriter, SPWeb web, string reportName, string rdlString, out IEnumerable<SystemQuery> generatedQueries)
	{
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(rdlString));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		XmlTextWriter xmlTextWriter = new XmlTextWriter(textWriter);
		XsltArgumentList xsltArgumentList = new XsltArgumentList();
		RdlTransformExtension rdlTransformExtension = new RdlTransformExtension(web, reportName);
		xsltArgumentList.AddParam("SharedDataSource", string.Empty, "AccessDataSource.rsds");
		xsltArgumentList.AddParam("CollationName", string.Empty, GetCollationName(web));
		xsltArgumentList.AddExtensionObject("urn:accsrv", rdlTransformExtension);
		xmlTextWriter.Formatting = Formatting.Indented;
		RdlTransform.Instance.Transform(xmlTextReader, xsltArgumentList, xmlTextWriter, null);
		generatedQueries = rdlTransformExtension.GeneratedQueries;
	}

	private static string GetCollationName(SPWeb web)
	{
		short collation = web.RegionalSettings.Collation;
		Collation collation2 = (Collation)collation;
		if (IsValidCollation(collation2))
		{
			return collation2.ToString();
		}
		ULS.ShipAssertTag(1718773560u, ULSCat.msoulscat_ACCSRV14_Publish, false, "RdlToAspxWriter.GetCollationName: Invalid collation ID: {0}", collation);
		return Collation.Latin1_General.ToString();
	}

	private static bool IsValidCollation(Collation collation)
	{
		if (collation >= Collation.Albanian && collation <= Collation.Uzbek_Latin_90 && collation != Collation.Greek)
		{
			return collation != Collation.Lithuanian_Classic;
		}
		return false;
	}

	private static string GetReportCaption(string rdl)
	{
		XmlReader reader = Rdl.CreateRdlReader(rdl, validate: true);
		XPathDocument xPathDocument = new XPathDocument(reader);
		XPathNavigator xPathNavigator = xPathDocument.CreateNavigator();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xPathNavigator.NameTable);
		xmlNamespaceManager.AddNamespace("r", "http://schemas.microsoft.com/office/accessservices/2009/11/reports");
		return xPathNavigator.SelectSingleNode("/r:Report/r:CustomProperties/r:CustomProperty[r:Name='Caption']/r:Value", xmlNamespaceManager)?.Value;
	}
}
