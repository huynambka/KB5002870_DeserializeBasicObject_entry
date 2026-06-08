using System;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DCB RID: 11723
	internal class Dvwp
	{
		// Token: 0x170093BF RID: 37823
		// (get) Token: 0x0601C6AE RID: 116398 RVA: 0x009B2B80 File Offset: 0x009B0D80
		public static XmlQualifiedName ErrorCodeNullResponse
		{
			get
			{
				return new XmlQualifiedName("DataViewWebPart.NullResponse", "http://schemas.microsoft.com/office/fpddw");
			}
		}

		// Token: 0x170093C0 RID: 37824
		// (get) Token: 0x0601C6AF RID: 116399 RVA: 0x009B2B91 File Offset: 0x009B0D91
		public static XmlQualifiedName ErrorCodeCouldNotInstantiateAdapter
		{
			get
			{
				return new XmlQualifiedName("DataViewWebPart.CouldNotInstantiateAdapter", "http://schemas.microsoft.com/office/fpddw");
			}
		}

		// Token: 0x170093C1 RID: 37825
		// (get) Token: 0x0601C6B0 RID: 116400 RVA: 0x009B2BA2 File Offset: 0x009B0DA2
		public static XmlQualifiedName ErrorCodeEmptyXslText
		{
			get
			{
				return new XmlQualifiedName("DataViewWebPart.EmptyXslText", "http://schemas.microsoft.com/office/fpddw");
			}
		}

		// Token: 0x170093C2 RID: 37826
		// (get) Token: 0x0601C6B1 RID: 116401 RVA: 0x009B2BB3 File Offset: 0x009B0DB3
		public static XmlQualifiedName ErrorCodeBadXslXmlText
		{
			get
			{
				return new XmlQualifiedName("DataViewWebPart.BadXslXmlText", "http://schemas.microsoft.com/office/fpddw");
			}
		}

		// Token: 0x170093C3 RID: 37827
		// (get) Token: 0x0601C6B2 RID: 116402 RVA: 0x009B2BC4 File Offset: 0x009B0DC4
		public static XmlQualifiedName ErrorCodeIncompatibleDataQueryVersion
		{
			get
			{
				return new XmlQualifiedName("DataViewWebPart.IncompatibleDataQueryVersion", "http://schemas.microsoft.com/office/fpddw");
			}
		}

		// Token: 0x04017A15 RID: 96789
		public const string DspNamespace = "http://schemas.microsoft.com/sharepoint/dsp";

		// Token: 0x04017A16 RID: 96790
		public const string UdcNamespace = "http://schemas.microsoft.com/data/udc";

		// Token: 0x04017A17 RID: 96791
		public const string UdcsNamespace = "http://schemas.microsoft.com/data/udc/soap";

		// Token: 0x04017A18 RID: 96792
		public const string DdwNamespace = "http://schemas.microsoft.com/office/fpddw";

		// Token: 0x04017A19 RID: 96793
		public const string XmlUrlNamespace = "http://schemas.microsoft.com/sharepoint/dsp/xmlurl";

		// Token: 0x04017A1A RID: 96794
		public const string RuntimeNamespace = "http://schemas.microsoft.com/WebParts/v2/DataView/runtime";

		// Token: 0x04017A1B RID: 96795
		public const string XslNamespace = "http://www.w3.org/1999/XSL/Transform";

		// Token: 0x04017A1C RID: 96796
		public const string SoapNamespace = "http://schemas.xmlsoap.org/soap/envelope/";

		// Token: 0x04017A1D RID: 96797
		public const string XsdNamespace = "http://www.w3.org/2001/XMLSchema";

		// Token: 0x04017A1E RID: 96798
		public const string XmlUrlAdapter = "XMLURLDataAdapter";

		// Token: 0x04017A1F RID: 96799
		public const string CgiXmlAdapter = "CGIXMLDataAdapter";

		// Token: 0x04017A20 RID: 96800
		public const string OLEDBAdapter = "OLEDBDataAdapter";

		// Token: 0x04017A21 RID: 96801
		public const string StsAdapter = "STSDataAdapter";

		// Token: 0x04017A22 RID: 96802
		public const string SoapAdapter = "SoapDataAdapter";

		// Token: 0x04017A23 RID: 96803
		public const string SCHEMA = "Schema";

		// Token: 0x04017A24 RID: 96804
		public const string OWS = "ows_";

		// Token: 0x04017A25 RID: 96805
		public const string ORDERBY = "OrderBy";

		// Token: 0x04017A26 RID: 96806
		public const string ORDERFIELD = "OrderField";

		// Token: 0x04017A27 RID: 96807
		public const string FIELDREF = "FieldRef";

		// Token: 0x04017A28 RID: 96808
		public const string SharepointAscending = "Ascending";

		// Token: 0x04017A29 RID: 96809
		public const string FALSE = "FALSE";

		// Token: 0x04017A2A RID: 96810
		public const string WHERE = "Where";

		// Token: 0x04017A2B RID: 96811
		public const string VALUE = "Value";

		// Token: 0x04017A2C RID: 96812
		public const string BOOLEAN = "boolean";

		// Token: 0x04017A2D RID: 96813
		public const string FormatDateTimeStr = "yyyy-MM-ddTHH:mm:ssZ";

		// Token: 0x04017A2E RID: 96814
		public const string SORTDISABLE = "SortDisable";

		// Token: 0x04017A2F RID: 96815
		public const string HTTP_HOST = "HttpHost";

		// Token: 0x04017A30 RID: 96816
		public const string IMAGESPATH = "ImagesPath";

		// Token: 0x04017A31 RID: 96817
		public const string LANGUAGE = "Language";

		// Token: 0x04017A32 RID: 96818
		public const string LIST = "List";

		// Token: 0x04017A33 RID: 96819
		public const string HTTP_PATH = "HttpPath";

		// Token: 0x04017A34 RID: 96820
		public const string HTTP_VDIR = "HttpVDir";

		// Token: 0x04017A35 RID: 96821
		public const string HTTP_VDIR_UNIENCODED = "HttpVDirUniEncoded";

		// Token: 0x04017A36 RID: 96822
		public const string HTTP_VDIR_SCRIPTENCODED = "HttpVDirScriptEncoded";

		// Token: 0x04017A37 RID: 96823
		public const string HTTP_VDIR_SCRIPTENCODED_KS = "HttpVDirScriptEncoded2";

		// Token: 0x04017A38 RID: 96824
		public const string PresenceEnabled = "PresenceEnabled";

		// Token: 0x04017A39 RID: 96825
		public const string LIST_URLDIR = "ListUrlDir";

		// Token: 0x04017A3A RID: 96826
		public const string LIST_URLDIRT = "ListUrlDir_TRUE";

		// Token: 0x04017A3B RID: 96827
		public const string LIST_URLDIRF = "ListUrlDir_FALSE";

		// Token: 0x04017A3C RID: 96828
		public const string PAGE_URL = "PageUrl";

		// Token: 0x04017A3D RID: 96829
		public const string PAGE_PATH = "PagePath";

		// Token: 0x04017A3E RID: 96830
		public const string PROJECT = "Project";

		// Token: 0x04017A3F RID: 96831
		public const string TEMPLATEURL = "ListProperty_TemplateUrl";

		// Token: 0x04017A40 RID: 96832
		public const string VIEW = "View";

		// Token: 0x04017A41 RID: 96833
		public const string VIEWTITLE = "ViewTitle";

		// Token: 0x04017A42 RID: 96834
		public const string URL_NEW = "URL_New";

		// Token: 0x04017A43 RID: 96835
		public const string URL_New = "URL_NEW";

		// Token: 0x04017A44 RID: 96836
		public const string URL_EDIT = "URL_EDIT";

		// Token: 0x04017A45 RID: 96837
		public const string URL_Edit = "URL_Edit";

		// Token: 0x04017A46 RID: 96838
		public const string URL_DISP = "URL_Display";

		// Token: 0x04017A47 RID: 96839
		public const string URL_DISPLAY = "URL_DISPLAY";

		// Token: 0x04017A48 RID: 96840
		public const string ROOT_SITE_URL = "RootSiteUrl";

		// Token: 0x04017A49 RID: 96841
		public const long FORMATDATE_SHOWDATE = 1L;

		// Token: 0x04017A4A RID: 96842
		public const long FORMATDATE_LONGDATE = 2L;

		// Token: 0x04017A4B RID: 96843
		public const long FORMATDATE_SHOWTIME = 4L;

		// Token: 0x04017A4C RID: 96844
		public const long FORMATDATE_LONGTIME = 8L;

		// Token: 0x04017A4D RID: 96845
		public const string PAGE_NEWFORM_URL = "newform";

		// Token: 0x04017A4E RID: 96846
		public const string PAGE_EDITFORM_URL = "editform";

		// Token: 0x04017A4F RID: 96847
		public const string PAGE_DISPLAYFORM_URL = "displayform";

		// Token: 0x04017A50 RID: 96848
		public const string PAGE_DEFAULTVIEW_URL = "defaultviewurl";

		// Token: 0x04017A51 RID: 96849
		public const string ScriptPermissionsError = "<table border=\"0\" cellspacing=\"0\" width=\"138\"><tr><td bgcolor=\"#C0C0C0\" bordercolor=\"#000000\" height=\"48\" width=\"138\" style=\"border-style: solid; border-width: 1\" ><font face=\"Tahoma\" size=\"2\">{0}</font></td></tr></table>";

		// Token: 0x04017A52 RID: 96850
		public const string DataSource = "Data Source";

		// Token: 0x04017A53 RID: 96851
		public const string UserID = "User ID";

		// Token: 0x04017A54 RID: 96852
		public const string Userid = "Userid";

		// Token: 0x04017A55 RID: 96853
		public const string Password = "Password";

		// Token: 0x04017A56 RID: 96854
		public const string equal = "=";

		// Token: 0x04017A57 RID: 96855
		public const string semicolon = ";";

		// Token: 0x04017A58 RID: 96856
		public const string doubleQuote = "\"";

		// Token: 0x04017A59 RID: 96857
		public const string keyXMLCache = "DVWPXML";

		// Token: 0x04017A5A RID: 96858
		public const string keyXSLCache = "DVWPXSL";

		// Token: 0x04017A5B RID: 96859
		public const string keyFormURLCache = "FormURL";

		// Token: 0x04017A5C RID: 96860
		public const string keySPListCache = "SPList";

		// Token: 0x04017A5D RID: 96861
		public const string keyFormUserTable = "UserTable";

		// Token: 0x04017A5E RID: 96862
		public const string keyListTimestamp = "DVWPListTS";

		// Token: 0x04017A5F RID: 96863
		public const string CAMLVariable = "CAMLVariable";

		// Token: 0x04017A60 RID: 96864
		public const int CURRENT_DATASOURCE_MAJORVERSION = 1;

		// Token: 0x04017A61 RID: 96865
		public const int CURRENT_DATASOURCE_MINORVERSION = 0;

		// Token: 0x04017A62 RID: 96866
		public const int CURRENT_SOAP_MAJORVERSION = 1;

		// Token: 0x04017A63 RID: 96867
		public const int CURRENT_SOAP_MINORVERSION = 0;

		// Token: 0x04017A64 RID: 96868
		public const int CURRENT_DSP_MAJORVERSION = 1;

		// Token: 0x04017A65 RID: 96869
		public const int CURRENT_DSP_MINORVERSION = 0;

		// Token: 0x04017A66 RID: 96870
		public const string APOS_WORKAROUND_ENTITY = "&#8242;";

		// Token: 0x04017A67 RID: 96871
		public const string APOS_WORKAROUND_ENTITY_VAR = "dvt_apos";

		// Token: 0x04017A68 RID: 96872
		public const string RootStr = "dsQueryResponse";
	}
}
