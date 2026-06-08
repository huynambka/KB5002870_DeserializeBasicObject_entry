using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Dsp;

[Obsolete("Use the Lists web service instead.")]
public abstract class DspAdapter : WebService
{
	[Obsolete("Use the Lists web service instead.")]
	internal enum AuthenticationMethod
	{
		None,
		Windows,
		Explicit
	}

	[Obsolete("Use the Lists web service instead.")]
	internal enum ObjectProperty
	{
		id,
		displayName,
		contentType,
		serverParameters,
		updateable,
		supportFiltering,
		supportOrdering,
		supportPaging,
		comparisonLocale,
		unSafe,
		querySupport
	}

	[Obsolete("Use the Lists web service instead.")]
	internal enum ServerParametersType
	{
		none,
		optional,
		required
	}

	[Obsolete("Use the Lists web service instead.")]
	internal class ColumnInfo
	{
		internal enum SchemaDataTypes
		{
			Primitive,
			Enumeration
		}

		internal string m_szName;

		internal string m_szBaseType;

		internal SchemaDataTypes m_xsdtCategory;

		internal bool m_fAllowNull = true;

		internal bool m_fReadOnly = true;

		internal bool m_fShowInDisplayForm = true;

		internal bool m_fShowInNewForm = true;

		internal bool m_fShowInEditForm = true;

		internal bool m_fUserField;

		internal bool m_fSortable = true;

		internal bool m_fUrlDescription;

		internal int m_iFilterSupport;

		internal int m_iCurrency;

		internal string[] m_rgszEnumValues;

		internal string[] m_rgszLookupIds;

		internal bool m_fLookup;

		internal bool m_fRichText;

		internal string m_szDisplayName;

		[Obsolete("Use the Lists web service instead.")]
		internal ColumnInfo()
		{
		}

		[Obsolete("Use the Lists web service instead.")]
		internal ColumnInfo(string szName, string szDT)
		{
			Init(szName, szDT, fAllowNull: true, fReadOnly: true, fShowInDisplayForm: true, fShowInNewForm: true, fShowInEditForm: true, fSortable: true, fUserField: false, fUrlDescription: false, fRichText: false, 0, 0, null, SchemaDataTypes.Primitive, null, null, fLookup: false);
		}

		[Obsolete("Use the Lists web service instead.")]
		internal ColumnInfo(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fShowInDisplayForm, bool fShowInNewForm, bool fShowInEditForm, bool fSortable, bool fUserField, bool fUrlDescription, bool fRichText, int iFilterSupport, int iCurrency, string szDisplayName)
		{
			Init(szName, szDT, fAllowNull, fReadOnly, fShowInDisplayForm, fShowInNewForm, fShowInEditForm, fSortable, fUserField, fUrlDescription, fRichText, iFilterSupport, iCurrency, szDisplayName, SchemaDataTypes.Primitive, null, null, fLookup: false);
		}

		[Obsolete("Use the Lists web service instead.")]
		internal ColumnInfo(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fSortable, bool fUserField, bool fUrlDescription, bool fRichText, int iFilterSupport, int iCurrency, string szDisplayName)
		{
			Init(szName, szDT, fAllowNull, fReadOnly, fShowInDisplayForm: true, fShowInNewForm: true, fShowInEditForm: true, fSortable, fUserField, fUrlDescription, fRichText, iFilterSupport, iCurrency, szDisplayName, SchemaDataTypes.Primitive, null, null, fLookup: false);
		}

		[Obsolete("Use the Lists web service instead.")]
		internal ColumnInfo(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fShowInDisplayForm, bool fShowInNewForm, bool fShowInEditForm, bool fSortable, bool fUserField, int iFilterSupport, int iCurrency, string szDisplayName, SchemaDataTypes xsdtCategory, string[] rgszEnumValues, bool fLookup)
		{
			Init(szName, szDT, fAllowNull, fReadOnly, fShowInDisplayForm, fShowInNewForm, fShowInEditForm, fSortable, fUserField, fUrlDescription: false, fRichText: false, iFilterSupport, iCurrency, szDisplayName, xsdtCategory, rgszEnumValues, null, fLookup);
		}

		[Obsolete("Use the Lists web service instead.")]
		internal ColumnInfo(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fSortable, bool fUserField, int iFilterSupport, int iCurrency, string szDisplayName, SchemaDataTypes xsdtCategory, string[] rgszEnumValues)
		{
			Init(szName, szDT, fAllowNull, fReadOnly, fShowInDisplayForm: true, fShowInNewForm: true, fShowInEditForm: true, fSortable, fUserField, fUrlDescription: false, fRichText: false, iFilterSupport, iCurrency, szDisplayName, xsdtCategory, rgszEnumValues, null, fLookup: false);
		}

		[Obsolete("Use the Lists web service instead.")]
		internal ColumnInfo(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fSortable, int iFilterSupport, int iCurrency, string szDisplayName, SchemaDataTypes xsdtCategory, string[] rgszEnumValues, string[] rgszLookupIds)
		{
			Init(szName, szDT, fAllowNull, fReadOnly, fShowInDisplayForm: true, fShowInNewForm: true, fShowInEditForm: true, fSortable, m_fUserField, fUrlDescription: false, fRichText: false, iFilterSupport, iCurrency, szDisplayName, xsdtCategory, rgszEnumValues, rgszLookupIds, fLookup: true);
		}

		private void Init(string szName, string szDT, bool fAllowNull, bool fReadOnly, bool fShowInDisplayForm, bool fShowInNewForm, bool fShowInEditForm, bool fSortable, bool fUserField, bool fUrlDescription, bool fRichText, int iFilterSupport, int iCurrency, string szDisplayName, SchemaDataTypes xsdtCategory, string[] rgszEnumValues, string[] rgszLookupIds, bool fLookup)
		{
			m_szName = szName;
			m_szBaseType = szDT;
			m_fAllowNull = fAllowNull;
			m_fReadOnly = fReadOnly;
			m_fShowInDisplayForm = fShowInDisplayForm;
			m_fShowInNewForm = fShowInNewForm;
			m_fShowInEditForm = fShowInEditForm;
			m_fSortable = fSortable;
			m_fUserField = fUserField;
			m_fUrlDescription = fUrlDescription;
			m_fRichText = fRichText;
			m_iFilterSupport = iFilterSupport;
			m_iCurrency = iCurrency;
			m_szDisplayName = szDisplayName;
			m_xsdtCategory = xsdtCategory;
			m_rgszEnumValues = rgszEnumValues;
			m_rgszLookupIds = rgszLookupIds;
			m_fLookup = fLookup;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal struct TableAttribute
	{
		internal string szName;

		internal string szType;

		internal bool szRequired;

		[Obsolete("Use the Lists web service instead.")]
		internal TableAttribute(string szName, string szType, bool szRequired)
		{
			this.szName = szName;
			this.szType = szType;
			this.szRequired = szRequired;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal struct BasicAuth
	{
		internal string szUserId;

		internal string szPassword;

		[Obsolete("Use the Lists web service instead.")]
		internal BasicAuth(string szUid, string szPwd)
		{
			szUserId = szUid;
			szPassword = szPwd;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal class FilterSupportLevel
	{
		internal const ushort IsNull = 0;

		internal const ushort IsNotNull = 1;

		internal const ushort Eq = 2;

		internal const ushort Neq = 3;

		internal const ushort Lt = 4;

		internal const ushort Gt = 5;

		internal const ushort Leq = 6;

		internal const ushort Geq = 7;

		internal const ushort Contains = 8;

		internal const ushort NotContains = 9;

		internal const ushort BeginsWith = 10;

		internal const ushort NotBeginsWith = 11;

		internal const ushort Like = 12;

		internal const ushort NotLike = 13;

		internal const ushort Max = 13;
	}

	[Obsolete("Use the Lists web service instead.")]
	internal class XsdTypes
	{
		internal const string BINARY = "base64Binary";

		internal const string BOOLEAN = "boolean";

		internal const string BYTE = "byte";

		internal const string DATETIME = "dateTime";

		internal const string DECIMAL = "decimal";

		internal const string DOUBLE = "double";

		internal const string DURATION = "duration";

		internal const string FLOAT = "float";

		internal const string INT = "int";

		internal const string INTEGER = "integer";

		internal const string LONG = "long";

		internal const string SHORT = "short";

		internal const string STRING = "string";

		internal const string UNSIGNEDBYTE = "unsignedByte";

		internal const string UNSIGNEDINT = "unsignedInt";

		internal const string UNSIGNEDLONG = "unsignedLong";

		internal const string UNSIGNEDSHORT = "unsignedShort";

		internal const string URI = "anyURI";
	}

	private const uint c_uiVerMajor = 1u;

	private const uint c_uiVerMinor = 0u;

	private const uint c_uiPropertyCount = 10u;

	private const uint c_uiMaxRecursion = 30u;

	private static ArrayList s_alLcids;

	internal Authentication m_authHeader;

	internal Versions m_versHeader;

	internal DataRoot m_drootHeader;

	internal RequestHeader m_rqhdrRequestHeader;

	internal Connection m_cnHeader;

	internal SoapUnknownHeader[] m_suhUnknownHeaders;

	internal bool m_fLocal;

	internal string m_szDefaultWebUrl = "http://" + Environment.MachineName;

	internal SPDataRetrievalServicesSettings m_adminSettings;

	internal string m_szRoot;

	internal int m_iLocale = -1;

	internal string m_szNS;

	internal string m_szPrefix;

	internal string m_szResultRoot;

	internal string m_szResultRow;

	internal DspQuery m_dspq;

	internal ResultContentType m_rctResultContent;

	internal ColumnMappingType m_cmtColumnMapping;

	internal bool m_fPassThrough;

	internal bool m_fDoPaging;

	internal bool m_fEndOfRS;

	internal bool m_fBeginningOfRS;

	internal ArrayList m_alAuthMethod;

	internal int m_iLastAuthMode = -1;

	internal BasicAuth m_basicAuth;

	internal MemoryStream m_msData;

	internal XmlTextWriter m_xtwData;

	private static string[] s_rgszMetaDataFields = new string[11]
	{
		"id", "displayName", "contentType", "serverParameters", "updateable", "supportFiltering", "supportOrdering", "supportPaging", "comparisonLocale", "unsafe",
		"querySupport"
	};

	private static Hashtable s_htMetaDataFields;

	[Obsolete("Use the Lists web service instead.")]
	public Authentication Authentication
	{
		get
		{
			return m_authHeader;
		}
		set
		{
			m_authHeader = value;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	public Versions Versions
	{
		get
		{
			return m_versHeader;
		}
		set
		{
			m_versHeader = value;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	public DataRoot DataRoot
	{
		get
		{
			return m_drootHeader;
		}
		set
		{
			m_drootHeader = value;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	public RequestHeader Request
	{
		get
		{
			return m_rqhdrRequestHeader;
		}
		set
		{
			m_rqhdrRequestHeader = value;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	public Connection Connection
	{
		get
		{
			return m_cnHeader;
		}
		set
		{
			m_cnHeader = value;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	public SoapUnknownHeader[] Unknown
	{
		get
		{
			return m_suhUnknownHeaders;
		}
		set
		{
			m_suhUnknownHeaders = value;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	public bool LocalClient
	{
		get
		{
			return m_fLocal;
		}
		set
		{
			m_fLocal = value;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	public string DefaultWebUrl
	{
		get
		{
			return m_szDefaultWebUrl;
		}
		set
		{
			m_szDefaultWebUrl = value;
		}
	}

	[DllImport("Advapi32.dll")]
	[Obsolete("Use the Lists web service instead.")]
	internal static extern bool GetTokenInformation(IntPtr TokenHandle, int TokenInformationClass, ref int TokenInformation, int TokenInformationLength, ref int ReturnLength);

	[Obsolete("Use the Lists web service instead.")]
	internal void Reset()
	{
		m_szRoot = null;
		m_iLocale = -1;
		m_szNS = null;
		m_szPrefix = null;
		m_szResultRoot = null;
		m_szResultRow = null;
		m_dspq = null;
		m_fPassThrough = false;
		m_fDoPaging = false;
		m_fEndOfRS = false;
		m_fBeginningOfRS = false;
		m_alAuthMethod = null;
		m_iLastAuthMode = -1;
		m_msData = null;
		m_xtwData = null;
	}

	[Obsolete("Use the Lists web service instead.")]
	internal static void RejectUnAuthenticatedUser()
	{
		int tokenInformationClass = 8;
		int TokenInformation = 0;
		int ReturnLength = 0;
		int tokenInformationLength = 4;
		try
		{
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			GetTokenInformation(current.Token, tokenInformationClass, ref TokenInformation, tokenInformationLength, ref ReturnLength);
			HttpContext current2 = HttpContext.Current;
			if (current2 != null && current2.Request != null && (TokenInformation != 2 || !current2.Request.IsAuthenticated))
			{
				current2.Response.StatusCode = 401;
				current2.Response.StatusDescription = "You are not authorized to view this page.";
				current2.Response.Flush();
				current2.Response.End();
			}
		}
		catch (Exception ex)
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.InternalError", ex.Message);
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal static void CheckDspEnabled(ref SPWeb spweb, ref SPDataRetrievalServicesSettings adSettings, string szDefaultWebUrl)
	{
		if (adSettings == null)
		{
			adSettings = GetAdminSettings(ref spweb, szDefaultWebUrl);
		}
		if (adSettings == null || !adSettings.ServicesEnabled)
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.Configuration.Disabled", "The DSP adapter you are trying to use has been disabled by the site administrator.");
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void ProcessCommonHeaders(string[] rgszVersions)
	{
		DspTrace("Processing common header elements");
		DspAssert(rgszVersions != null && rgszVersions.Length > 0);
		bool flag = false;
		if (m_versHeader == null)
		{
			DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Missing required element '{0}'.", "versions"));
		}
		if (m_versHeader.Version[0] != null)
		{
			if (m_versHeader.Version.Length > 1)
			{
				DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Version", string.Format("Query syntax error near '{0}'.", "versions"));
			}
			for (int i = 0; i < rgszVersions.Length; i++)
			{
				string[] array = DspTrim(m_versHeader.Version[0]).Split(new char[1] { '.' }, 2);
				string[] array2 = rgszVersions[i].Split(new char[1] { '.' }, 2);
				try
				{
					if (Convert.ToUInt32(array[0]) == Convert.ToUInt32(array2[0]) && (array.Length == 1 || Convert.ToUInt32(array[1]) == Convert.ToUInt32(array2[1])))
					{
						flag = true;
						break;
					}
				}
				catch
				{
					DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Version", "This data retrieval service does not support the version specified in the request.");
				}
			}
		}
		if (!flag)
		{
			DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Version", "This data retrieval service does not support the version specified in the request.");
		}
		if (m_drootHeader != null && m_drootHeader.Root != null)
		{
			m_szRoot = m_drootHeader.Root.Trim();
		}
		if (m_rqhdrRequestHeader == null)
		{
			DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Missing required element '{0}'.", "request"));
		}
		if (m_suhUnknownHeaders != null)
		{
			SoapUnknownHeader[] suhUnknownHeaders = m_suhUnknownHeaders;
			foreach (SoapHeader soapHeader in suhUnknownHeaders)
			{
				soapHeader.DidUnderstand = false;
			}
		}
		DspTrace("Done Processing common headers");
	}

	[Obsolete("Use the Lists web service instead.")]
	internal WebProxy GetWebConfigProxySetting()
	{
		try
		{
			string currentGenericSetupPath = SPUtility.GetCurrentGenericSetupPath("config");
			if (currentGenericSetupPath != null && currentGenericSetupPath.Length > 0)
			{
				string filename = currentGenericSetupPath + "\\web.config";
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(filename);
				XmlNode xmlNode = xmlDocument.SelectSingleNode("configuration/system.net/defaultProxy/proxy");
				if (xmlNode != null && xmlNode.Attributes != null)
				{
					XmlAttribute xmlAttribute = xmlNode.Attributes["proxyaddress"];
					XmlAttribute xmlAttribute2 = xmlNode.Attributes["bypassonlocal"];
					string empty = string.Empty;
					bool bypassOnLocal = false;
					if (xmlAttribute != null)
					{
						empty = xmlAttribute.Value;
						if (xmlAttribute2 != null && string.Compare(xmlAttribute2.Value, "true", ignoreCase: true) == 0)
						{
							bypassOnLocal = true;
						}
						return new WebProxy(empty, bypassOnLocal);
					}
					return new WebProxy();
				}
			}
		}
		catch (Exception)
		{
			return new WebProxy();
		}
		return new WebProxy();
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void ProcessAuthHeader()
	{
		ProcessAuthHeader(bRejectUnAuthenticatedUser: true);
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void ProcessAuthHeader(bool bRejectUnAuthenticatedUser)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (m_authHeader != null)
		{
			if (m_authHeader.Authentications == null)
			{
				DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Missing required element '{0}'.", "windows/basic"));
			}
			int num = 0;
			m_alAuthMethod = new ArrayList();
			for (num = 0; num < m_authHeader.Authentications.Length; num++)
			{
				if (m_authHeader.Authentications[num].Value != null && m_authHeader.Authentications[num].Value.Length != 0)
				{
					DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Query syntax error near '{0}'.", "authentication"));
				}
				if (m_authHeader.Authentications[num].LocalName == "windows")
				{
					if (flag)
					{
						DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Duplicate element '{0}' found in the request. Only one instance of this element is allowed in a request message.", "windows"));
					}
					if (m_authHeader.Authentications[num].ChildNodes.Count != 0)
					{
						DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Query syntax error near '{0}'.", "windows"));
					}
					m_alAuthMethod.Add(AuthenticationMethod.Windows);
					flag = true;
				}
				else if (m_authHeader.Authentications[num].LocalName == "basic")
				{
					if (flag2)
					{
						DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Duplicate element '{0}' found in the request. Only one instance of this element is allowed in a request message.", "basic"));
					}
					flag2 = true;
					XmlNode nextNonWhitespaceNode = GetNextNonWhitespaceNode(m_authHeader.Authentications[num].FirstChild);
					if (nextNonWhitespaceNode == null)
					{
						DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Missing required element '{0}'.", "useExplicit"));
					}
					while (nextNonWhitespaceNode != null)
					{
						if (nextNonWhitespaceNode.LocalName == "useExplicit")
						{
							if (flag3)
							{
								DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Duplicate element '{0}' found in the request. Only one instance of this element is allowed in a request message.", "useExplicit"));
							}
							flag3 = true;
							m_alAuthMethod.Add(AuthenticationMethod.Explicit);
							XmlNode nextNonWhitespaceNode2 = GetNextNonWhitespaceNode(nextNonWhitespaceNode.FirstChild);
							if (nextNonWhitespaceNode2 == null)
							{
								DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Missing required element '{0}'.", "userId"));
							}
							if (nextNonWhitespaceNode2 != null && nextNonWhitespaceNode2.LocalName != "userId")
							{
								if (nextNonWhitespaceNode2.LocalName == "password")
								{
									DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Missing required element '{0}'.", "userId"));
								}
								else
								{
									DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Query syntax error near '{0}'.", "useExplicit"));
								}
							}
							XmlNode nextNonWhitespaceNode3 = GetNextNonWhitespaceNode(nextNonWhitespaceNode2.NextSibling);
							if (nextNonWhitespaceNode3 == null)
							{
								DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Missing required element '{0}'.", "password"));
							}
							if (nextNonWhitespaceNode3.LocalName == "userId")
							{
								DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Duplicate element '{0}' found in the request. Only one instance of this element is allowed in a request message.", "userId"));
							}
							if (nextNonWhitespaceNode3.LocalName != "password")
							{
								DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Query syntax error near '{0}'.", "useExplicit"));
							}
							XmlNode nextNonWhitespaceNode4 = GetNextNonWhitespaceNode(nextNonWhitespaceNode3.NextSibling);
							if (nextNonWhitespaceNode4 != null)
							{
								if (nextNonWhitespaceNode4.LocalName == "userId" || nextNonWhitespaceNode4.LocalName == "password")
								{
									DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", $"Duplicate element '{nextNonWhitespaceNode4.LocalName}' found in the request. Only one instance of this element is allowed in a request message.");
								}
								DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Query syntax error near '{0}'.", "useExplicit"));
							}
							m_basicAuth = new BasicAuth(DspTrim(nextNonWhitespaceNode2.InnerText), DspTrim(nextNonWhitespaceNode3.InnerText));
						}
						else
						{
							DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Query syntax error near '{0}'.", "authentication"));
						}
						nextNonWhitespaceNode = GetNextNonWhitespaceNode(nextNonWhitespaceNode.NextSibling);
					}
				}
				else
				{
					DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", string.Format("Query syntax error near '{0}'.", "authentication"));
				}
			}
		}
		if (!flag2 && bRejectUnAuthenticatedUser)
		{
			RejectUnAuthenticatedUser();
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void RestrictLocalhost(string szRoot, string[] arRootRestrictions, string[] arUrlRestrictions)
	{
		if (m_fLocal || szRoot == null || arRootRestrictions == null || arRootRestrictions.Length <= 0 || arUrlRestrictions == null || arUrlRestrictions.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < arRootRestrictions.Length; i++)
		{
			int length = arRootRestrictions[i].Length;
			if ((szRoot.Length != length || string.Compare(szRoot, arRootRestrictions[i], ignoreCase: true, CultureInfo.InvariantCulture) != 0) && (szRoot.Length <= length || szRoot[length] != '\\' || string.Compare(szRoot.Substring(0, length), arRootRestrictions[i], ignoreCase: true, CultureInfo.InvariantCulture) != 0))
			{
				continue;
			}
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				break;
			}
			string url = SPControl.GetContextWeb(current).Url;
			if (url == null)
			{
				break;
			}
			bool flag = false;
			for (int j = 0; j < arUrlRestrictions.Length; j++)
			{
				if (url.IndexOf(arUrlRestrictions[j]) == 0 && (url.Length == arUrlRestrictions[j].Length || url[arUrlRestrictions[j].Length] == '/'))
				{
					flag = true;
				}
			}
			if (!flag)
			{
				DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax.DataRoot.Localhost", "The 'localhost' dataRoot is not supported.");
			}
			break;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal bool FIsSecureConnection()
	{
		bool result = false;
		HttpContext current = HttpContext.Current;
		if (current != null && current.Request != null)
		{
			result = current.Request.IsSecureConnection;
		}
		return result;
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void SetResponseAuthHeader()
	{
		if (m_authHeader != null)
		{
			m_authHeader.Authentications = null;
		}
		if (m_iLastAuthMode != -1 && m_alAuthMethod != null && m_alAuthMethod.Count > 0)
		{
			XmlDocument xmlDocument = new XmlDocument();
			if ((AuthenticationMethod)m_alAuthMethod[m_iLastAuthMode] == AuthenticationMethod.Windows)
			{
				XmlElement xmlElement = xmlDocument.CreateElement(null, "windows", "http://schemas.microsoft.com/sharepoint/dsp");
				m_authHeader.Authentications = new XmlElement[1];
				m_authHeader.Authentications[0] = xmlElement;
			}
			else if ((AuthenticationMethod)m_alAuthMethod[m_iLastAuthMode] == AuthenticationMethod.Explicit)
			{
				XmlElement xmlElement2 = xmlDocument.CreateElement(null, "basic", "http://schemas.microsoft.com/sharepoint/dsp");
				XmlElement newChild = xmlDocument.CreateElement(null, "useExplicit", "http://schemas.microsoft.com/sharepoint/dsp");
				xmlElement2.AppendChild(newChild);
				m_authHeader.Authentications = new XmlElement[1];
				m_authHeader.Authentications[0] = xmlElement2;
			}
			else
			{
				DspAssert(condition: false, "Invalid authentication mode encountered when setting the authentication header in the response message.");
			}
		}
		if (m_authHeader != null && m_authHeader.Authentications == null)
		{
			m_authHeader = null;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal ObjectProperty[] GetSelectedMetaFields(DspQuery dspq)
	{
		ObjectProperty[] array;
		if (dspq == null || dspq.Fields == null || dspq.Fields.FieldArray == null || dspq.Fields.FieldArray.Length == 0)
		{
			array = new ObjectProperty[s_rgszMetaDataFields.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (ObjectProperty)i;
			}
		}
		else
		{
			if ((long)dspq.Fields.FieldArray.Length > 10L)
			{
				DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "Too many fields selected.");
			}
			if (s_htMetaDataFields == null)
			{
				s_htMetaDataFields = new Hashtable(s_rgszMetaDataFields.Length);
				for (int i = 0; i < s_rgszMetaDataFields.Length; i++)
				{
					s_htMetaDataFields.Add(s_rgszMetaDataFields[i], i);
				}
			}
			array = new ObjectProperty[dspq.Fields.FieldArray.Length];
			for (int i = 0; i < dspq.Fields.FieldArray.Length; i++)
			{
				if (dspq.Fields.FieldArray[i].Alias != null)
				{
					DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "The 'Alias' attribute is not supported for metadata queries.");
				}
				try
				{
					array[i] = (ObjectProperty)s_htMetaDataFields[dspq.Fields.FieldArray[i].Name];
				}
				catch
				{
					DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", $"Field {i + 1} is not a member of the selected object.");
				}
			}
		}
		return array;
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void CreateNewXmlTextWriter(out XmlTextWriter xtw, out MemoryStream ms)
	{
		ms = new MemoryStream(4096);
		xtw = new XmlTextWriter(ms, new UTF8Encoding());
		xtw.Formatting = Formatting.Indented;
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void WriteSchemaStart(out XmlTextWriter xtw, string szTargetNS)
	{
		CreateNewXmlTextWriter(out m_xtwData, out m_msData);
		xtw = m_xtwData;
		WriteResponseOpenTag(xtw);
		xtw.WriteStartElement("x", "schema", "http://www.w3.org/2001/XMLSchema");
		xtw.WriteAttributeString("xmlns", "d", null, "http://schemas.microsoft.com/sharepoint/dsp");
		if (szTargetNS != null && szTargetNS.Length > 0)
		{
			xtw.WriteAttributeString(null, "targetNamespace", null, szTargetNS);
			xtw.WriteAttributeString(null, "elementFormDefault", null, "qualified");
			xtw.WriteAttributeString(null, "attributeFormDefault", null, "unqualified");
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void WriteDataStart(out XmlTextWriter xtw)
	{
		if (m_xtwData == null)
		{
			CreateNewXmlTextWriter(out m_xtwData, out m_msData);
			xtw = m_xtwData;
			WriteResponseOpenTag(xtw);
		}
		else
		{
			DspAssert(m_msData != null);
			xtw = m_xtwData;
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void WriteResponseOpenTag(XmlTextWriter xtw)
	{
		if (m_fPassThrough)
		{
			xtw.WriteStartElement(null, "ptQueryResponse", null);
			xtw.WriteAttributeString(null, "status", null, "success");
			return;
		}
		xtw.WriteStartElement(null, "dsQueryResponse", null);
		xtw.WriteAttributeString(null, "status", null, "success");
		if (m_iLocale != -1 && m_dspq != null && (m_dspq.OrderBy != null || m_dspq.WhereCondition != null))
		{
			xtw.WriteAttributeString(null, "comparisonLocale", null, m_iLocale.ToString(NumberFormatInfo.InvariantInfo));
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void WriteMetadataSchema(string szContainer, string[] rgszElement, ObjectProperty[] rgoprop)
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Invalid comparison between Unknown and I4
		m_szNS = "http://schemas.microsoft.com/sharepoint/dsp";
		m_szPrefix = "d";
		WriteSchemaStart(out var xtw, m_szNS);
		DspAssert(xtw != null);
		WriteObjectPropertiesType(xtw, rgoprop);
		xtw.WriteStartElement("x", "element", null);
		xtw.WriteAttributeString(null, "name", null, szContainer);
		xtw.WriteStartElement("x", "complexType", null);
		xtw.WriteStartElement("x", "sequence", null);
		foreach (string value in rgszElement)
		{
			xtw.WriteStartElement("x", "element", null);
			xtw.WriteAttributeString(null, "name", null, value);
			xtw.WriteStartAttribute(null, "type", null);
			xtw.WriteQualifiedName("ObjectPropertiesType", "http://schemas.microsoft.com/sharepoint/dsp");
			xtw.WriteEndAttribute();
			xtw.WriteAttributeString(null, "minOccurs", null, "0");
			xtw.WriteAttributeString(null, "maxOccurs", null, "unbounded");
			xtw.WriteEndElement();
		}
		xtw.WriteEndElement();
		WriteObjectPropertySchema(xtw, "id", "string", fRequired: true);
		xtw.WriteEndElement();
		xtw.WriteEndElement();
		xtw.WriteEndElement();
		if ((int)m_rctResultContent == 1)
		{
			xtw.WriteEndElement();
			xtw.Flush();
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void WriteObjectPropertiesType(XmlTextWriter xtw, ObjectProperty[] rgoprop)
	{
		xtw.WriteStartElement("x", "complexType", null);
		xtw.WriteAttributeString(null, "name", null, "ObjectPropertiesType");
		for (int i = 0; i < rgoprop.Length; i++)
		{
			switch (rgoprop[i])
			{
			case ObjectProperty.id:
				WriteObjectPropertySchema(xtw, "id", "string", fRequired: true);
				break;
			case ObjectProperty.displayName:
				WriteObjectPropertySchema(xtw, "displayName", "string", fRequired: false);
				break;
			case ObjectProperty.contentType:
				WriteObjectPropertySchema(xtw, "contentType", "string", fRequired: true);
				break;
			case ObjectProperty.serverParameters:
				WriteObjectPropertySchema(xtw, "serverParameters", "string", fRequired: true);
				break;
			case ObjectProperty.supportFiltering:
				WriteObjectPropertySchema(xtw, "supportFiltering", "boolean", fRequired: false);
				break;
			case ObjectProperty.supportOrdering:
				WriteObjectPropertySchema(xtw, "supportOrdering", "boolean", fRequired: false);
				break;
			case ObjectProperty.supportPaging:
				WriteObjectPropertySchema(xtw, "supportPaging", "string", fRequired: false);
				break;
			case ObjectProperty.comparisonLocale:
				WriteObjectPropertySchema(xtw, "comparisonLocale", "int", fRequired: false);
				break;
			case ObjectProperty.unSafe:
				WriteObjectPropertySchema(xtw, "unsafe", "boolean", fRequired: false);
				break;
			case ObjectProperty.querySupport:
				WriteObjectPropertySchema(xtw, "querySupport", "string", fRequired: false);
				break;
			}
		}
		xtw.WriteEndElement();
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void WriteObjectPropertySchema(XmlTextWriter xtw, string szPropName, string szPropType, bool fRequired)
	{
		xtw.WriteStartElement("x", "attribute", null);
		xtw.WriteAttributeString(null, "name", null, szPropName);
		xtw.WriteStartAttribute(null, "type", null);
		xtw.WriteQualifiedName(szPropType, "http://www.w3.org/2001/XMLSchema");
		xtw.WriteEndAttribute();
		if (fRequired)
		{
			xtw.WriteAttributeString(null, "use", null, "required");
		}
		xtw.WriteEndElement();
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void WriteDataXsd(ArrayList alColumns, string szTable, string szRow, TableAttribute[] rgtat)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Invalid comparison between Unknown and I4
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Invalid comparison between Unknown and I4
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cb: Invalid comparison between Unknown and I4
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Invalid comparison between Unknown and I4
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Invalid comparison between Unknown and I4
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		DspAssert(alColumns != null);
		DspTrace("Write result data schema");
		if (alColumns == null)
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.InternalError", "Invalid arguments.", m_fPassThrough);
		}
		try
		{
			WriteSchemaStart(out var xtw, m_szNS);
			xtw.WriteStartElement("x", "element", null);
			xtw.WriteAttributeString(null, "name", null, szTable);
			xtw.WriteStartElement("x", "complexType", null);
			xtw.WriteStartElement("x", "sequence", null);
			xtw.WriteAttributeString(null, "maxOccurs", null, "unbounded");
			xtw.WriteStartElement("x", "element", null);
			xtw.WriteAttributeString(null, "name", null, szRow);
			xtw.WriteAttributeString(null, "minOccurs", null, "0");
			xtw.WriteStartElement("x", "complexType", null);
			if ((int)m_cmtColumnMapping != 1)
			{
				xtw.WriteStartElement("x", "sequence", null);
			}
			for (int i = 0; i < alColumns.Count; i++)
			{
				if ((int)m_cmtColumnMapping == 1)
				{
					xtw.WriteStartElement("x", "attribute", null);
				}
				else
				{
					xtw.WriteStartElement("x", "element", null);
				}
				xtw.WriteAttributeString(null, "name", null, ((ColumnInfo)alColumns[i]).m_szName);
				if (((ColumnInfo)alColumns[i]).m_fAllowNull)
				{
					if ((int)m_cmtColumnMapping == 0)
					{
						xtw.WriteAttributeString(null, "minOccurs", null, "0");
					}
				}
				else if ((int)m_cmtColumnMapping == 1)
				{
					xtw.WriteAttributeString(null, "use", null, "required");
				}
				if (!((ColumnInfo)alColumns[i]).m_fSortable)
				{
					xtw.WriteAttributeString("d", "sortable", "http://schemas.microsoft.com/sharepoint/dsp", "false");
				}
				if (((ColumnInfo)alColumns[i]).m_fReadOnly)
				{
					xtw.WriteAttributeString("d", "readOnly", "http://schemas.microsoft.com/sharepoint/dsp", "true");
				}
				if (((ColumnInfo)alColumns[i]).m_fShowInDisplayForm)
				{
					xtw.WriteAttributeString("d", "showInDisplayForm", "http://schemas.microsoft.com/sharepoint/dsp", "true");
				}
				if (((ColumnInfo)alColumns[i]).m_fShowInNewForm)
				{
					xtw.WriteAttributeString("d", "showInNewForm", "http://schemas.microsoft.com/sharepoint/dsp", "true");
				}
				if (((ColumnInfo)alColumns[i]).m_fShowInEditForm)
				{
					xtw.WriteAttributeString("d", "showInEditForm", "http://schemas.microsoft.com/sharepoint/dsp", "true");
				}
				if (((ColumnInfo)alColumns[i]).m_fUserField)
				{
					xtw.WriteAttributeString("d", "userField", "http://schemas.microsoft.com/sharepoint/dsp", "true");
				}
				if (((ColumnInfo)alColumns[i]).m_fLookup)
				{
					xtw.WriteAttributeString("d", "lookupField", "http://schemas.microsoft.com/sharepoint/dsp", "true");
				}
				if (((ColumnInfo)alColumns[i]).m_fUrlDescription)
				{
					xtw.WriteAttributeString("d", "urlDescription", "http://schemas.microsoft.com/sharepoint/dsp", "true");
				}
				if (((ColumnInfo)alColumns[i]).m_fRichText)
				{
					xtw.WriteAttributeString("d", "html", "http://schemas.microsoft.com/sharepoint/dsp", "true");
				}
				if (((ColumnInfo)alColumns[i]).m_iFilterSupport != 0)
				{
					xtw.WriteAttributeString("d", "filterSupport", "http://schemas.microsoft.com/sharepoint/dsp", GetFilterSupportText(((ColumnInfo)alColumns[i]).m_iFilterSupport, 0));
				}
				if (((ColumnInfo)alColumns[i]).m_iCurrency != 0)
				{
					xtw.WriteAttributeString("d", "currency", "http://schemas.microsoft.com/sharepoint/dsp", ((ColumnInfo)alColumns[i]).m_iCurrency.ToString(NumberFormatInfo.InvariantInfo));
				}
				if (((ColumnInfo)alColumns[i]).m_szDisplayName != null)
				{
					xtw.WriteAttributeString("d", "displayName", "http://schemas.microsoft.com/sharepoint/dsp", ((ColumnInfo)alColumns[i]).m_szDisplayName);
				}
				if (((ColumnInfo)alColumns[i]).m_xsdtCategory == ColumnInfo.SchemaDataTypes.Enumeration)
				{
					xtw.WriteStartElement("x", "simpleType", null);
					xtw.WriteStartElement("x", "restriction", null);
					xtw.WriteStartAttribute(null, "base", null);
					xtw.WriteQualifiedName(((ColumnInfo)alColumns[i]).m_szBaseType, "http://www.w3.org/2001/XMLSchema");
					xtw.WriteEndAttribute();
					bool flag = false;
					DspAssert(((ColumnInfo)alColumns[i]).m_rgszEnumValues != null);
					if (((ColumnInfo)alColumns[i]).m_fLookup)
					{
						flag = true;
						DspAssert(((ColumnInfo)alColumns[i]).m_rgszLookupIds == null || ((ColumnInfo)alColumns[i]).m_rgszLookupIds.Length == ((ColumnInfo)alColumns[i]).m_rgszEnumValues.Length);
					}
					for (int j = 0; j < ((ColumnInfo)alColumns[i]).m_rgszEnumValues.Length; j++)
					{
						xtw.WriteStartElement("x", "enumeration", null);
						xtw.WriteAttributeString(null, "value", null, ((ColumnInfo)alColumns[i]).m_rgszEnumValues[j]);
						if (flag && ((ColumnInfo)alColumns[i]).m_rgszLookupIds != null)
						{
							xtw.WriteAttributeString("d", "lookupId", "http://schemas.microsoft.com/sharepoint/dsp", ((ColumnInfo)alColumns[i]).m_rgszLookupIds[j]);
						}
						xtw.WriteEndElement();
					}
					xtw.WriteEndElement();
					xtw.WriteEndElement();
				}
				else
				{
					xtw.WriteStartAttribute(null, "type", null);
					if (((ColumnInfo)alColumns[i]).m_fUrlDescription)
					{
						xtw.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
					}
					else
					{
						xtw.WriteQualifiedName(((ColumnInfo)alColumns[i]).m_szBaseType, "http://www.w3.org/2001/XMLSchema");
					}
					xtw.WriteEndAttribute();
				}
				xtw.WriteEndElement();
			}
			if ((int)m_cmtColumnMapping != 1)
			{
				xtw.WriteEndElement();
				if (rgtat != null)
				{
					for (int k = 0; k < rgtat.Length; k++)
					{
						xtw.WriteStartElement("x", "attribute", null);
						xtw.WriteAttributeString(null, "name", null, rgtat[k].szName);
						xtw.WriteStartAttribute(null, "type", null);
						xtw.WriteQualifiedName(rgtat[k].szType, "http://www.w3.org/2001/XMLSchema");
						xtw.WriteEndAttribute();
						if (rgtat[k].szRequired)
						{
							xtw.WriteAttributeString(null, "use", null, "required");
						}
						xtw.WriteEndElement();
					}
				}
			}
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			if ((int)m_rctResultContent == 1)
			{
				xtw.WriteEndElement();
				xtw.Flush();
			}
		}
		catch (Exception ex)
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.InternalError", ex.Message, m_fPassThrough);
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void WriteParamInfoXMLDataSchema(string szRROType, bool fAllowNull)
	{
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Invalid comparison between Unknown and I4
		try
		{
			m_szNS = "http://schemas.microsoft.com/sharepoint/dsp";
			m_szPrefix = "d";
			WriteSchemaStart(out var xtw, m_szNS);
			xtw.WriteStartElement("x", "element", null);
			xtw.WriteAttributeString(null, "name", null, szRROType);
			xtw.WriteStartElement("x", "complexType", null);
			xtw.WriteStartElement("x", "choice", null);
			xtw.WriteStartElement("x", "element", null);
			xtw.WriteAttributeString(null, "name", null, "ServerParameter");
			xtw.WriteAttributeString(null, "nillable", null, "true");
			xtw.WriteAttributeString(null, "minOccurs", null, "0");
			xtw.WriteAttributeString(null, "maxOccurs", null, "unbounded");
			xtw.WriteStartElement("x", "complexType", null);
			xtw.WriteStartElement("x", "attribute", null);
			xtw.WriteAttributeString(null, "name", null, "Name");
			xtw.WriteStartAttribute(null, "type", null);
			xtw.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
			xtw.WriteEndAttribute();
			xtw.WriteAttributeString(null, "use", null, "required");
			xtw.WriteEndElement();
			xtw.WriteStartElement("x", "attribute", null);
			xtw.WriteAttributeString(null, "name", null, "Type");
			xtw.WriteStartAttribute(null, "type", null);
			xtw.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
			xtw.WriteEndAttribute();
			xtw.WriteAttributeString(null, "use", null, "required");
			xtw.WriteEndElement();
			xtw.WriteStartElement("x", "attribute", null);
			xtw.WriteAttributeString(null, "name", null, "Required");
			xtw.WriteStartAttribute(null, "type", null);
			xtw.WriteQualifiedName("boolean", "http://www.w3.org/2001/XMLSchema");
			xtw.WriteEndAttribute();
			xtw.WriteEndElement();
			xtw.WriteStartElement("x", "attribute", null);
			xtw.WriteAttributeString(null, "name", null, "Default");
			xtw.WriteStartAttribute(null, "type", null);
			xtw.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
			xtw.WriteEndAttribute();
			xtw.WriteEndElement();
			xtw.WriteStartElement("x", "attribute", null);
			xtw.WriteAttributeString(null, "name", null, "Description");
			xtw.WriteStartAttribute(null, "type", null);
			xtw.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
			xtw.WriteEndAttribute();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteStartElement("x", "attribute", null);
			xtw.WriteAttributeString(null, "name", null, "id");
			xtw.WriteStartAttribute(null, "type", null);
			xtw.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
			xtw.WriteEndAttribute();
			xtw.WriteAttributeString(null, "use", null, "required");
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			if ((int)m_rctResultContent == 1)
			{
				xtw.WriteEndElement();
				xtw.Flush();
			}
		}
		catch (Exception ex)
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.InternalError", ex.Message);
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal static void LimitRecursion(uint uiLevel)
	{
		if (uiLevel >= 30)
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", $"The query is too complex. The maximum complexity level is {30u}.");
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal static string DspTrim(string szValue)
	{
		return szValue?.Trim('\n');
	}

	[Obsolete("Use the Lists web service instead.")]
	internal string GetResultXmlFromStream()
	{
		string result = null;
		try
		{
			m_msData.Position = 0L;
			StreamReader streamReader = new StreamReader(m_msData, new UTF8Encoding(), detectEncodingFromByteOrderMarks: true, 4096);
			result = streamReader.ReadToEnd();
		}
		catch (Exception ex)
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.InternalError", ex.Message);
		}
		return result;
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void GetSystemInfo(string szServiceName, string szElmParent, string szElmChild, string[] rgszValues, bool fOptional)
	{
		GetSystemInfo(szServiceName, szElmParent, szElmChild, rgszValues, fOptional, null, null);
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void GetSystemInfo(string szServiceName, string szElmParent, string szElmChild, string[] rgszValues, bool fOptional, string[] rgszAttrNames, string[] rgszAttrValues)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		DspTrace("Getting System Info for: " + szElmParent);
		try
		{
			if ((int)m_rctResultContent != 2)
			{
				WriteSystemInfoSchema(szServiceName, fAll: false, szElmParent, szElmChild, fOptional, rgszAttrNames);
			}
			if ((int)m_rctResultContent != 1)
			{
				WriteDataStart(out var xtw);
				xtw.WriteStartElement(m_szPrefix, szServiceName, m_szNS);
				WriteSystemInfoData(xtw, szServiceName, szElmParent, szElmChild, rgszValues, rgszAttrNames, rgszAttrValues);
				xtw.WriteEndElement();
				xtw.WriteEndElement();
				xtw.Flush();
			}
		}
		catch (Exception ex)
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.InternalError", ex.Message);
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void GetAllSystemInfo(string szServiceName, string[] rgszVersions, string[] rgszTypes, string[] rgszFormats, string[] rgszAuthMethods)
	{
		GetAllSystemInfo(szServiceName, rgszVersions, rgszTypes, rgszFormats, rgszAuthMethods, null, null);
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void GetAllSystemInfo(string szServiceName, string[] rgszVersions, string[] rgszTypes, string[] rgszFormats, string[] rgszAuthMethods, string[] rgszAttrNames, string[] rgszAttrValues)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		DspTrace("Getting All Service Info");
		try
		{
			if ((int)m_rctResultContent != 2)
			{
				WriteSystemInfoSchema(szServiceName, fAll: true, null, null, fOptional: true, rgszAttrNames);
			}
			if ((int)m_rctResultContent != 1)
			{
				WriteDataStart(out var xtw);
				xtw.WriteStartElement(m_szPrefix, szServiceName, m_szNS);
				WriteSystemInfoData(xtw, szServiceName, "versions", "version", rgszVersions, null, null);
				WriteSystemInfoData(xtw, szServiceName, "querySupport", "queryType", rgszTypes, null, null);
				WriteSystemInfoData(xtw, szServiceName, "dataRoot", "rootFormat", rgszFormats, rgszAttrNames, rgszAttrValues);
				WriteSystemInfoData(xtw, szServiceName, "authentication", "authMethod", rgszAuthMethods, null, null);
				xtw.WriteEndElement();
				xtw.WriteEndElement();
				xtw.Flush();
			}
		}
		catch (Exception ex)
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.InternalError", ex.Message);
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void WriteSystemInfoSchema(string szServiceName, bool fAll, string szElmParent, string szElmChild, bool fOptional, string[] rgszAttrNames)
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Invalid comparison between Unknown and I4
		DspAssert(szServiceName != null && szServiceName.Length > 0);
		if (szServiceName == null || szServiceName.Length <= 0)
		{
			return;
		}
		try
		{
			m_szNS = "http://schemas.microsoft.com/sharepoint/dsp";
			m_szPrefix = "d";
			WriteSchemaStart(out var xtw, m_szNS);
			xtw.WriteStartElement("x", "element", null);
			xtw.WriteAttributeString(null, "name", null, szServiceName);
			xtw.WriteStartElement("x", "complexType", null);
			xtw.WriteStartElement("x", "all", null);
			if (fAll)
			{
				WriteSystemElementSchema(xtw, "versions", "version", fOptional: false, null);
				WriteSystemElementSchema(xtw, "querySupport", "queryType", fOptional: false, null);
				WriteSystemElementSchema(xtw, "dataRoot", "rootFormat", fOptional: true, rgszAttrNames);
				WriteSystemElementSchema(xtw, "authentication", "authMethod", fOptional: true, null);
			}
			else
			{
				WriteSystemElementSchema(xtw, szElmParent, szElmChild, fOptional, rgszAttrNames);
			}
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			xtw.WriteEndElement();
			if ((int)m_rctResultContent == 1)
			{
				xtw.WriteEndElement();
				xtw.Flush();
			}
		}
		catch (Exception ex)
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.InternalError", ex.Message);
		}
	}

	private void WriteSystemElementSchema(XmlTextWriter xtw, string szElmParent, string szElmChild, bool fOptional, string[] rgszAttrNames)
	{
		DspAssert(szElmParent != null && szElmParent.Length > 0);
		if (szElmParent == null || szElmParent.Length <= 0)
		{
			return;
		}
		try
		{
			xtw.WriteStartElement("x", "element", null);
			xtw.WriteAttributeString(null, "name", null, szElmParent);
			if (szElmChild == null || szElmChild.Length == 0)
			{
				xtw.WriteStartAttribute(null, "type", null);
				xtw.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
				xtw.WriteEndAttribute();
			}
			else
			{
				xtw.WriteStartElement("x", "complexType", null);
				xtw.WriteStartElement("x", "sequence", null);
				xtw.WriteStartElement("x", "element", null);
				xtw.WriteAttributeString(null, "name", null, szElmChild);
				if (fOptional)
				{
					xtw.WriteAttributeString(null, "minOccurs", null, "0");
				}
				xtw.WriteAttributeString(null, "maxOccurs", null, "unbounded");
				if (rgszAttrNames != null && rgszAttrNames.Length > 0)
				{
					xtw.WriteStartElement("x", "complexType", null);
					xtw.WriteStartElement("x", "simpleContent", null);
					xtw.WriteStartElement("x", "extension", null);
					xtw.WriteStartAttribute(null, "base", null);
					xtw.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
					xtw.WriteEndAttribute();
					for (int i = 0; i < rgszAttrNames.Length; i++)
					{
						xtw.WriteStartElement("x", "attribute", null);
						xtw.WriteAttributeString(null, "name", null, rgszAttrNames[i]);
						xtw.WriteStartAttribute(null, "type", null);
						xtw.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
						xtw.WriteEndAttribute();
						xtw.WriteEndElement();
					}
					xtw.WriteEndElement();
					xtw.WriteEndElement();
					xtw.WriteEndElement();
				}
				else
				{
					xtw.WriteStartAttribute(null, "type", null);
					xtw.WriteQualifiedName("string", "http://www.w3.org/2001/XMLSchema");
					xtw.WriteEndAttribute();
				}
				xtw.WriteEndElement();
				xtw.WriteEndElement();
				xtw.WriteEndElement();
			}
			xtw.WriteEndElement();
		}
		catch (Exception ex)
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.InternalError", ex.Message);
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void WriteSystemInfoData(XmlTextWriter xtw, string szServiceName, string szElmParent, string szElmChild, string[] rgszValues, string[] rgszAttrNames, string[] rgszAttrValues)
	{
		DspAssert(szServiceName != null && szServiceName.Length > 0 && szElmParent != null && szElmParent.Length > 0 && szElmChild != null && szElmChild.Length != 0);
		if (szServiceName == null || szServiceName.Length <= 0 || szElmParent == null || szElmParent.Length <= 0 || szElmChild == null || szElmChild.Length <= 0)
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "Error occurred when executing system query.");
		}
		try
		{
			xtw.WriteStartElement(m_szPrefix, szElmParent, m_szNS);
			if (rgszValues != null)
			{
				for (int i = 0; i < rgszValues.Length; i++)
				{
					xtw.WriteStartElement(m_szPrefix, szElmChild, m_szNS);
					if (rgszAttrNames != null && rgszAttrValues != null)
					{
						DspAssert(rgszAttrNames.Length == rgszAttrValues.Length);
						for (int j = 0; j < rgszAttrNames.Length; j++)
						{
							xtw.WriteAttributeString(rgszAttrNames[j], null, rgszAttrValues[j]);
						}
					}
					xtw.WriteString(rgszValues[i]);
					xtw.WriteEndElement();
				}
			}
			xtw.WriteEndElement();
		}
		catch (Exception ex)
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.InternalError", ex.Message);
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal string[,] ProcessSelect(string szSelect)
	{
		string[,] array = null;
		int num = 0;
		try
		{
			if (szSelect == null || szSelect.Length == 0 || szSelect[0] != '/')
			{
				DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "Syntax error in the select expression.");
			}
			if (szSelect.Length == 1)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			while (num < szSelect.Length)
			{
				if (szSelect[num] != '/')
				{
					DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "Syntax error in the select expression.");
				}
				num++;
				int num2 = szSelect.IndexOf('[', num);
				if (num2 == -1)
				{
					DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "Syntax error in the select expression.");
				}
				arrayList.Add(szSelect.Substring(num, num2 - num));
				num = num2 + 1;
				if (szSelect.Substring(num, 5) != "@id='")
				{
					DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "Syntax error in the select expression.");
				}
				num += 5;
				num2 = szSelect.IndexOf('\'', num);
				if (num2 == -1)
				{
					DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "Syntax error in the select expression.");
				}
				arrayList2.Add(szSelect.Substring(num, num2 - num));
				num = num2 + 1;
				if (szSelect[num] != ']')
				{
					DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "Syntax error in the select expression.");
				}
				num++;
			}
			array = new string[arrayList.Count, 2];
			for (int i = 0; i < arrayList.Count; i++)
			{
				array[i, 0] = (string)arrayList[i];
				array[i, 1] = XmlConvert.DecodeName((string)arrayList2[i]);
			}
		}
		catch
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "Syntax error in the select expression.");
		}
		return array;
	}

	private bool EvalMetaQueryFilterGroup(XmlNode xnRoot, string szServerParam, bool fUnSafe, uint uiLevel)
	{
		uint num = 0u;
		LimitRecursion(uiLevel++);
		if (xnRoot == null)
		{
			return true;
		}
		DspTrace($"Evaluate meta query group, root is {xnRoot.LocalName}");
		if (xnRoot.LocalName != "And" && xnRoot.LocalName != "Or")
		{
			return EvalMetaQueryFilter(xnRoot, szServerParam, fUnSafe);
		}
		XmlNode nextNonWhitespaceNode = GetNextNonWhitespaceNode(xnRoot.FirstChild);
		num++;
		bool flag = xnRoot.LocalName == "And";
		while (nextNonWhitespaceNode != null)
		{
			flag = ((nextNonWhitespaceNode.LocalName == "And" || nextNonWhitespaceNode.LocalName == "Or") ? ((!(nextNonWhitespaceNode.LocalName == "And")) ? (flag || EvalMetaQueryFilterGroup(nextNonWhitespaceNode, szServerParam, fUnSafe, uiLevel)) : (flag && EvalMetaQueryFilterGroup(nextNonWhitespaceNode, szServerParam, fUnSafe, uiLevel))) : ((!(xnRoot.LocalName == "And")) ? (flag || EvalMetaQueryFilter(nextNonWhitespaceNode, szServerParam, fUnSafe)) : (flag && EvalMetaQueryFilter(nextNonWhitespaceNode, szServerParam, fUnSafe))));
			nextNonWhitespaceNode = GetNextNonWhitespaceNode(nextNonWhitespaceNode.NextSibling);
			if (nextNonWhitespaceNode != null)
			{
				num++;
			}
			if (num != 2)
			{
				DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", string.Format("Query syntax error near '{0}'.", "Where"));
			}
		}
		return flag;
	}

	[Obsolete("Use the Lists web service instead.")]
	internal bool EvalMetaQueryFilterGroup(XmlNode xnRoot, string szServerParam, bool fUnSafe)
	{
		return EvalMetaQueryFilterGroup(xnRoot, szServerParam, fUnSafe, 0u);
	}

	[Obsolete("Use the Lists web service instead.")]
	internal bool EvalMetaQueryFilter(XmlNode xnOp, string szServerParam, bool fUnSafe)
	{
		bool result = true;
		if (xnOp.LocalName != "Eq" && xnOp.LocalName != "Neq")
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "This version of the data retrieval service supports equality filtering on the 'serverParameters' and the 'unsafe' attribute only when querying for metadata.");
		}
		XmlNode nextNonWhitespaceNode = GetNextNonWhitespaceNode(xnOp.FirstChild);
		XmlNode nextNonWhitespaceNode2 = GetNextNonWhitespaceNode(nextNonWhitespaceNode.NextSibling);
		if (nextNonWhitespaceNode == null || nextNonWhitespaceNode.LocalName != "FieldRef" || nextNonWhitespaceNode.Attributes == null || nextNonWhitespaceNode.Attributes.Count != 1 || nextNonWhitespaceNode.Attributes[0].LocalName != "Name")
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", string.Format("Query syntax error near '{0}'.", "Where"));
		}
		if (nextNonWhitespaceNode2 == null || nextNonWhitespaceNode2.LocalName != "Value")
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", string.Format("Query syntax error near '{0}'.", "Where"));
		}
		string value = nextNonWhitespaceNode.Attributes[0].Value;
		if (value == "unsafe")
		{
			bool flag = XmlConvert.ToBoolean(nextNonWhitespaceNode2.InnerText);
			if (xnOp.LocalName == "Eq")
			{
				result = flag == fUnSafe;
			}
			else if (xnOp.LocalName == "Neq")
			{
				result = flag != fUnSafe;
			}
			else
			{
				DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "This version of the data retrieval service supports equality filtering on the 'serverParameters' and the 'unsafe' attribute only when querying for metadata.");
			}
		}
		else if (value == "serverParameters")
		{
			if (xnOp.LocalName == "Eq")
			{
				result = nextNonWhitespaceNode2.InnerText == szServerParam;
			}
			else if (xnOp.LocalName == "Neq")
			{
				result = nextNonWhitespaceNode2.InnerText != szServerParam;
			}
			else
			{
				DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "This version of the data retrieval service supports equality filtering on the 'serverParameters' and the 'unsafe' attribute only when querying for metadata.");
			}
		}
		else
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", "This version of the data retrieval service supports equality filtering on the 'serverParameters' and the 'unsafe' attribute only when querying for metadata.");
		}
		return result;
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void ValidateResultXML(Stream s)
	{
	}

	[Obsolete("Use the Lists web service instead.")]
	internal string GetValueString(object o, bool fUTCFormat)
	{
		if (o.GetType() == typeof(byte[]))
		{
			return Convert.ToBase64String((byte[])o);
		}
		if (o.GetType() == typeof(DateTime))
		{
			if (fUTCFormat)
			{
				return ((DateTime)o).ToString("yyyy-MM-ddTHH:mm:ssZ", DateTimeFormatInfo.InvariantInfo);
			}
			return ((DateTime)o).ToString("yyyy-MM-ddTHH:mm:ss", DateTimeFormatInfo.InvariantInfo);
		}
		if (o.GetType() == typeof(bool))
		{
			if (!(bool)o)
			{
				return "0";
			}
			return "1";
		}
		return Convert.ToString(o, CultureInfo.InvariantCulture);
	}

	[Obsolete("Use the Lists web service instead.")]
	internal static string BinaryToHex(byte[] rgbt)
	{
		StringBuilder stringBuilder = new StringBuilder("0x");
		for (int i = 0; i < rgbt.Length; i++)
		{
			if (rgbt[i] < 16)
			{
				stringBuilder.Append("0");
			}
			stringBuilder.Append(rgbt[i].ToString("x"));
		}
		return stringBuilder.ToString();
	}

	[Obsolete("Use the Lists web service instead.")]
	internal byte[] GetBase64Value(string szType)
	{
		try
		{
			return Convert.FromBase64String(szType);
		}
		catch (Exception ex)
		{
			DspExceptionHandler.ThrowSoapException("Client.Dsp.Syntax", ex.Message);
			return null;
		}
	}

	private int IsValidLcid(string szLcid)
	{
		int num = 0;
		try
		{
			num = Convert.ToInt32(szLcid);
		}
		catch
		{
			return 0;
		}
		if (s_alLcids == null)
		{
			PopulateLcidList(ref s_alLcids);
		}
		if (s_alLcids.IndexOf(num) == -1)
		{
			return 0;
		}
		return num;
	}

	private void PopulateLcidList(ref ArrayList al)
	{
		DspTrace("Populate collation table.");
		if (al != null)
		{
			DspAssert(condition: false, "Lcid list is not empty");
			return;
		}
		al = new ArrayList();
		CultureInfo[] cultures = CultureInfo.GetCultures(CultureTypes.InstalledWin32Cultures);
		for (int i = 0; i < cultures.Length; i++)
		{
			al.Add(cultures[i].LCID);
		}
	}

	[Obsolete("Use the Lists web service instead.")]
	internal XmlNode GetNextNonWhitespaceNode(XmlNode xn)
	{
		while (xn != null && xn.NodeType != XmlNodeType.Element)
		{
			if (xn.NodeType != XmlNodeType.SignificantWhitespace && xn.NodeType != XmlNodeType.Whitespace && xn.NodeType != XmlNodeType.Comment)
			{
				DspExceptionHandler.ThrowSoapHeaderException("Client.Dsp.Syntax", "Query syntax error in request.");
			}
			xn = xn.NextSibling;
		}
		return xn;
	}

	[Obsolete("Use the Lists web service instead.")]
	internal string GetFilterSupportText(int iSupportValue, int iSupportLevel)
	{
		if (iSupportValue == 0 || iSupportLevel > 13)
		{
			return null;
		}
		if (iSupportValue % 2 == 0)
		{
			return GetFilterSupportText(iSupportValue / 2, iSupportLevel + 1);
		}
		return FilterLevelToText(iSupportLevel) + GetFilterSupportText(iSupportValue / 2, iSupportLevel + 1);
	}

	[Obsolete("Use the Lists web service instead.")]
	internal string FilterLevelToText(int iFilterSupportLevel)
	{
		return iFilterSupportLevel switch
		{
			0 => "IsNull;", 
			1 => "IsNotNull;", 
			2 => "Eq;", 
			3 => "Neq;", 
			4 => "Lt;", 
			5 => "Gt;", 
			6 => "Leq;", 
			7 => "Geq;", 
			8 => "Contains;", 
			9 => "NotContains;", 
			10 => "BeginsWith;", 
			11 => "NotBeginsWith;", 
			12 => "Like;", 
			13 => "NotLike;", 
			_ => null, 
		};
	}

	[Obsolete("Use the Lists web service instead.")]
	internal static void DspTrace(string szData)
	{
	}

	[Obsolete("Use the Lists web service instead.")]
	internal static void DspAssert(bool condition, string message)
	{
	}

	[Obsolete("Use the Lists web service instead.")]
	internal static void DspAssert(bool condition)
	{
	}

	[Obsolete("Use the Lists web service instead.")]
	internal static SPDataRetrievalServicesSettings GetAdminSettings(ref SPWeb spweb, string szDefaultWebUrl)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		SPDataRetrievalServicesSettings result = null;
		try
		{
			if (spweb == null)
			{
				HttpContext current = HttpContext.Current;
				if (current != null)
				{
					spweb = SPControl.GetContextWeb(current);
				}
				else
				{
					SPSite val = new SPSite(szDefaultWebUrl);
					spweb = val.OpenWeb();
				}
			}
			result = spweb.DataRetrievalServicesSettings;
		}
		catch
		{
			DspExceptionHandler.ThrowSoapException("Server.Dsp.Configuration", "There was an error reading the configuration from the SharePoint site.");
		}
		return result;
	}

	[Obsolete("Use the Lists web service instead.")]
	internal void InitAdminSettings(ref SPWeb spweb)
	{
		m_adminSettings = GetAdminSettings(ref spweb, m_szDefaultWebUrl);
	}
}
