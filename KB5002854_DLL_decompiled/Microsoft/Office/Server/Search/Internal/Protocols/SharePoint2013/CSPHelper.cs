using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Protocols.SiteData;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2013;

[ComVisible(true)]
[Guid("0FF1CE16-0017-0000-0000-000000000000")]
[ProgId("OSearch16.CSPHelper")]
internal class CSPHelper : MarshalByRefObject, ISPHelper
{
	internal delegate string UserFieldNormalizerDelegate(string[] userFieldValues);

	private CProtocolHelper m_ProtocolHelper;

	private static readonly string s_strWebServiceRelativeUrl = "/_vti_bin/sitedata.asmx";

	private static readonly string s_strSeparator = ";#";

	private static readonly string[] UserFieldUserValuesDelimiter = new string[1] { ",#" };

	private static readonly string s_strNormalizedUserFieldValueSeparatorPadded = " | ";

	private static readonly char s_chTaxonomySemicolonDelimiter = ';';

	private static readonly string s_strTaxonomyCatchAllDelimiter = ";#";

	private static readonly char s_chTaxonomyBarDelimiter = '|';

	private static readonly string s_strTaxFieldIdExt = "ows_taxId_";

	private static readonly string s_strTaxValuePrefixTaggingGuid = "GP0|";

	private static readonly string s_strTaxValuePrefixPathGuid = "GPP|";

	private static readonly string s_strTaxValuePrefixTSetGuid = "GTSet|";

	private static readonly string s_strTaxValuePrefixTaggingTermWithLabel = "L0|";

	private static readonly string s_strTaxAllTagsProperty = "MetadataAllTagsInfo";

	public CSPHelper()
	{
		ServicePointManager.DefaultConnectionLimit = 256;
		ServicePointManager.Expect100Continue = false;
		m_ProtocolHelper = new CProtocolHelper();
	}

	~CSPHelper()
	{
	}

	public uint Init(uint iAuthenticationType, string strUser, string strPassword, string strProxyName, bool fBypassLocal, string strBypassList, string strProxyUserName, string strProxyPassword, string strUserAgent, int iTimeout, IntPtr CertData, bool fIgnoreCertCNError, out string strDefaultTenantID, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		RequestInfo = default(sRequestInfo);
		strDefaultTenantID = string.Empty;
		try
		{
			m_ProtocolHelper.ResetLastError();
			m_ProtocolHelper.Init(iAuthenticationType, strUser, strPassword, strProxyName, fBypassLocal, strBypassList, strProxyUserName, strProxyPassword, strUserAgent, iTimeout, CertData);
			if (fIgnoreCertCNError && ServicePointManager.ServerCertificateValidationCallback == null)
			{
				ServicePointManager.ServerCertificateValidationCallback = (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors SslPolicyErrors) => true;
			}
			strDefaultTenantID = SPServiceApplicationUtilities.DefaultPartitionId.ToString();
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072272u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "Init failed error {0} {1}", result.ToString(), m_ProtocolHelper.GetLastError());
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		return result;
	}

	public uint SetClaimsCookies(string claimsCookies, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			m_ProtocolHelper.ClaimsCookies = claimsCookies;
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072273u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "SetClaimsCookies failed error {0} {1}", result.ToString(), m_ProtocolHelper.GetLastError());
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		return result;
	}

	public uint AddHTTPHeader(string strHeaderName, string strHeaderValue, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			m_ProtocolHelper.AddHTTPHeader(strHeaderName, strHeaderValue);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072274u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "AddHTTPHeader failed error {0} {1} header {2}", result.ToString(), m_ProtocolHelper.GetLastError(), strHeaderName);
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		return result;
	}

	public uint SetCrawlTarget(string strCrawlTarget, bool fUseSsl, bool fUseForIntranet, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			m_ProtocolHelper.SetCrawlTarget(strCrawlTarget, fUseSsl, fUseForIntranet);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072275u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "SetCrawlTarget failed error {0} {1} WFE {2}", result.ToString(), m_ProtocolHelper.GetLastError(), strCrawlTarget);
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		return result;
	}

	public uint GetContent(string strUrl, int lObjectType, string strObjectId, string strFolderUrl, string strItemId, bool fRetrieveChildItems, bool fSecurityOnly, ref string strLastItemIdOnPage, out string strXML, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		strXML = null;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			using SiteDataImpl siteDataImpl = new SiteDataImpl(m_ProtocolHelper);
			siteDataImpl.Url = strUrl + s_strWebServiceRelativeUrl;
			siteDataImpl.Credentials = m_ProtocolHelper.GetCredentials(siteDataImpl.Url);
			ULS.SendTraceTag(4072276u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetContent strUrl {0} ObjectType {1}", strUrl, ((ObjectType)lObjectType).ToString());
			strXML = siteDataImpl.GetContent((ObjectType)lObjectType, strObjectId, strFolderUrl, strItemId, fRetrieveChildItems, fSecurityOnly, ref strLastItemIdOnPage);
			ULS.SendTraceTag(4072277u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetContent strUrl {0} received WS response {1}", strUrl, strXML);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072278u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "GetContent failed error {0} {1} strUrl {2} ObjectType {3}", result.ToString(), m_ProtocolHelper.GetLastError(), strUrl, ((ObjectType)lObjectType).ToString());
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		RequestInfo.CorrelationID = m_ProtocolHelper.CorrelationID;
		RequestInfo.SPRequestDuration = m_ProtocolHelper.SPRequestDuration;
		RequestInfo.SPIISLatency = m_ProtocolHelper.SPIISLatency;
		RequestInfo.ContentLength = m_ProtocolHelper.ContentLength;
		RequestInfo.ResponseCookies = m_ProtocolHelper.ResponseCookies;
		return result;
	}

	public uint GetContentEx(string strUrl, int lVersion, string strXMLIn, out string strXML, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		strXML = null;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			using SiteDataImpl siteDataImpl = new SiteDataImpl(m_ProtocolHelper);
			siteDataImpl.Url = strUrl + s_strWebServiceRelativeUrl;
			siteDataImpl.Credentials = m_ProtocolHelper.GetCredentials(siteDataImpl.Url);
			ULS.SendTraceTag(4072279u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetContentEx strUrl {0} InputXml {1}", strUrl, strXMLIn);
			strXML = siteDataImpl.GetContentEx(lVersion, strXMLIn);
			ULS.SendTraceTag(4072280u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetContentEx strUrl {0} received WS response {1}", strUrl, strXML);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072281u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "GetContentEx failed error {0} {1} strUrl {2} InputXML {3}", result.ToString(), m_ProtocolHelper.GetLastError(), strUrl, strXMLIn);
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		RequestInfo.CorrelationID = m_ProtocolHelper.CorrelationID;
		RequestInfo.SPRequestDuration = m_ProtocolHelper.SPRequestDuration;
		RequestInfo.SPIISLatency = m_ProtocolHelper.SPIISLatency;
		RequestInfo.ContentLength = m_ProtocolHelper.ContentLength;
		RequestInfo.ResponseCookies = m_ProtocolHelper.ResponseCookies;
		return result;
	}

	public uint GetChangesEx(string strUrl, int lVersion, string strXMLIn, out string strXML, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		strXML = null;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			using SiteDataImpl siteDataImpl = new SiteDataImpl(m_ProtocolHelper);
			siteDataImpl.Url = strUrl + s_strWebServiceRelativeUrl;
			siteDataImpl.Credentials = m_ProtocolHelper.GetCredentials(siteDataImpl.Url);
			ULS.SendTraceTag(4072282u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetChangesEx strUrl {0} InputXml {1}", strUrl, strXMLIn);
			strXML = siteDataImpl.GetChangesEx(lVersion, strXMLIn);
			ULS.SendTraceTag(4072283u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "GetChangesEx strUrl {0} received WS response {1}", strUrl, strXML);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072284u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "GetChangesEx failed error {0} {1} strUrl {2} InputXML {3}", result.ToString(), m_ProtocolHelper.GetLastError(), strUrl, strXMLIn);
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		RequestInfo.CorrelationID = m_ProtocolHelper.CorrelationID;
		RequestInfo.SPRequestDuration = m_ProtocolHelper.SPRequestDuration;
		RequestInfo.SPIISLatency = m_ProtocolHelper.SPIISLatency;
		RequestInfo.ContentLength = m_ProtocolHelper.ContentLength;
		RequestInfo.ResponseCookies = m_ProtocolHelper.ResponseCookies;
		return result;
	}

	public uint GetSiteUrl(string strUrl, string strWSUrl, out string strSite, out string strSiteGuid, out sRequestInfo RequestInfo)
	{
		uint result = 0u;
		strSite = null;
		strSiteGuid = null;
		RequestInfo = default(sRequestInfo);
		try
		{
			m_ProtocolHelper.ResetLastError();
			using SiteDataImpl siteDataImpl = new SiteDataImpl(m_ProtocolHelper);
			siteDataImpl.Url = strWSUrl + s_strWebServiceRelativeUrl;
			siteDataImpl.Credentials = m_ProtocolHelper.GetCredentials(siteDataImpl.Url);
			siteDataImpl.GetSiteUrl(strUrl, out strSite, out strSiteGuid);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755542u);
			ULS.SendTraceTag(4072285u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "GetSiteUrl failed error {0} {1} strUrl {2}", result.ToString(), m_ProtocolHelper.GetLastError(), strUrl);
		}
		RequestInfo.ErrorDescription = m_ProtocolHelper.GetLastError();
		RequestInfo.CorrelationID = m_ProtocolHelper.CorrelationID;
		RequestInfo.ContentLength = m_ProtocolHelper.ContentLength;
		RequestInfo.ResponseCookies = m_ProtocolHelper.ResponseCookies;
		return result;
	}

	public uint ForceGCCollect()
	{
		ULS.SendTraceTag(4072286u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "ForceGCCollect");
		GC.Collect();
		return 0u;
	}

	public uint GetAutoDiscoveredProperty(string strName, string strType, string fieldType, out string strAutoPropertyName)
	{
		uint result = 0u;
		strAutoPropertyName = null;
		try
		{
			bool flag = false;
			if (AutoCreatedPropertyUtils.IsAutoDiscoveredField(strName, strType, fieldType, ref strAutoPropertyName, ref flag))
			{
				strAutoPropertyName = AutoCreatedPropertyUtils.InternalNameToCrawledPropertyName(strAutoPropertyName);
			}
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755539u);
			ULS.SendTraceTag(4543621u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "GetAutoDiscoveredProperty failed on property Name: {0}, Type: {1}, FieldType: {2}", strName, strType, fieldType);
		}
		return result;
	}

	public uint HexToUnicodeString(string strHex, out string strUnicode)
	{
		uint result = 0u;
		strUnicode = null;
		try
		{
			strUnicode = AutoCreatedPropertyUtils.HexToUnicodeString(strHex);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755539u);
			ULS.SendTraceTag(4543622u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "HexToUnicodeString failed for strHex: {0}", strHex);
		}
		return result;
	}

	internal static string CleanString(string stringToClean, char charToRemove)
	{
		if (!string.IsNullOrWhiteSpace(stringToClean))
		{
			return Regex.Replace(stringToClean, "[" + charToRemove + "]", "", RegexOptions.Compiled);
		}
		return stringToClean;
	}

	internal static string EncodeString(string phrase)
	{
		if (string.IsNullOrWhiteSpace(phrase))
		{
			return string.Empty;
		}
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(phrase);
		return BitConverter.ToString(bytes).Replace("-", string.Empty);
	}

	public uint InternalNameToCrawledPropertyName(string strInternalName, out string strCrawledPropertyName)
	{
		uint result = 0u;
		strCrawledPropertyName = null;
		try
		{
			strCrawledPropertyName = AutoCreatedPropertyUtils.InternalNameToCrawledPropertyName(strInternalName);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755539u);
			ULS.SendTraceTag(4543623u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "InternalNameToCrawledPropertyName failed for strInternalName: {0}", strInternalName);
		}
		return result;
	}

	public uint ConvertSimpleHtmlToText(string strSimpleHtml, out string strText)
	{
		string text = strSimpleHtml.Replace("<p>", "<p> ");
		uint result = 0u;
		strText = null;
		try
		{
			strText = SPHttpUtility.ConvertSimpleHtmlToText(text, -1);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755539u);
			ULS.SendTraceTag(4543624u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "ConvertSimpleHtmlToText failed for strSimpleHtml: {0}", text);
		}
		return result;
	}

	internal static string NormalizeGuid(string strGuid)
	{
		return "#" + strGuid.Replace("{", "").Replace("}", "");
	}

	internal static string DecompressGuid(string strGuid)
	{
		return "#" + new Guid(Convert.FromBase64String(strGuid)).ToString();
	}

	public uint ParseTaxonomyCatchallProperty(string strCatchallPropertyValue, string strTaxPropValue, string strTaxHiddentTextPropValue, string strTaxFieldName, string strTaxFieldValue, out string strRetrievableProperty, out sPropValue[] vPropValues)
	{
		uint result = 0u;
		vPropValues = null;
		strRetrievableProperty = null;
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Dictionary<string, string[]> dictionary = new Dictionary<string, string[]>();
			string[] separator = new string[1] { s_strTaxonomyCatchAllDelimiter };
			string[] array = strCatchallPropertyValue.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			char[] separator2 = new char[1] { s_chTaxonomyBarDelimiter };
			char[] separator3 = new char[1] { s_chTaxonomySemicolonDelimiter };
			for (int i = 0; i < array.Length; i += 2)
			{
				string key = array[i];
				if (i + 1 >= array.Length)
				{
					strRetrievableProperty = "";
					throw new CrawlException("Error processing Taxonomy Catchall property");
				}
				string[] value = array[i + 1].Split(separator2);
				dictionary[key] = value;
			}
			List<sPropValue> list = new List<sPropValue>();
			string[] array2 = strTaxPropValue.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			string[] array3 = strTaxHiddentTextPropValue.Split(separator3, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length != array3.Length * 2)
			{
				ULS.SendTraceTag(4458581u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Unexpected, "Unexpected condition. The Taxonomy property has {0} values, and hidden text has {1} values. Taxonomy should have exactly twice as many values as Hidden text. ", array2.Length, array3.Length);
				throw new CrawlException("Unexpected condition. The Taxonomy property has " + array2.Length + " values, and hidden text has " + array3.Length + " values. Taxonomy should have exactly twice as many values as Hidden text. ");
			}
			for (int j = 0; j < array3.Length; j++)
			{
				string text = array2[j * 2 + 1];
				string key2 = array2[j * 2];
				if (!dictionary.ContainsKey(key2))
				{
					continue;
				}
				string[] array4 = array3[j].Split(separator2);
				if (array4.Length < 2)
				{
					continue;
				}
				string text2 = NormalizeGuid(array4[1]);
				string strPropertyName = s_strTaxFieldIdExt + strTaxFieldName.Substring(4);
				string[] array5 = dictionary[key2];
				if (array5 == null || array5.Length < 2)
				{
					continue;
				}
				sPropValue item = new sPropValue
				{
					strPropertyName = strPropertyName,
					strValue = s_strTaxValuePrefixTaggingGuid + text2
				};
				list.Add(item);
				ULS.SendTraceTag(4458582u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Added tax column tagging guid value {0} for property {1}.", item.strValue, item.strPropertyName);
				sPropValue item2 = new sPropValue
				{
					strPropertyName = strPropertyName
				};
				string text3 = (item2.strValue = s_strTaxValuePrefixTaggingTermWithLabel + "#0" + text2.Substring(1) + s_chTaxonomyBarDelimiter + text);
				list.Add(item2);
				ULS.SendTraceTag(4458583u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Added tax column tagging guid and label value {0} for property {1}.", item2.strValue, item2.strPropertyName);
				for (int k = 1; k < array5.Length; k++)
				{
					sPropValue item3 = new sPropValue
					{
						strPropertyName = strPropertyName
					};
					string text4 = s_strTaxValuePrefixPathGuid;
					string text5 = "parent term";
					if (1 == k)
					{
						text4 = s_strTaxValuePrefixTSetGuid;
						text5 = "term set";
					}
					else if (2 == k)
					{
						continue;
					}
					item3.strValue = text4 + DecompressGuid(array5[k]);
					list.Add(item3);
					ULS.SendTraceTag(4458584u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Adding tax column {0} guid ancestor path value {1} for property {2}.", text5, item3.strValue, item3.strPropertyName);
				}
				string value2 = strTaxFieldName.Substring(4).Replace("_", "");
				string[] array6 = strTaxFieldValue.Split(s_chTaxonomyBarDelimiter);
				string value3 = array6[0];
				stringBuilder.Append(value2);
				stringBuilder.Append("|");
				stringBuilder.Append(value3);
				stringBuilder.Append("|");
				stringBuilder.Append(array5[0]);
				stringBuilder.Append("|");
				stringBuilder.Append(array5[1]);
				stringBuilder.Append("|");
				stringBuilder.Append(text2);
				stringBuilder.Append("|");
				stringBuilder.Append(text);
				stringBuilder.Append(";#");
				list.Add(new sPropValue
				{
					strPropertyName = s_strTaxFieldIdExt + s_strTaxAllTagsProperty,
					strValue = text3
				});
				ULS.SendTraceTag(4458585u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.VerboseEx, "Added tax alltags value {0} for property {1}.", text3, strTaxFieldName);
			}
			strRetrievableProperty = stringBuilder.ToString();
			vPropValues = list.ToArray();
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755539u);
			ULS.SendTraceTag(4543625u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "Failure in ParseTaxonomyCatchallProperty: {0} {1}", result.ToString(), m_ProtocolHelper.GetLastError());
		}
		return result;
	}

	internal static string NormalizeUserField(string strUserFieldValue, UserFieldNormalizerDelegate userFieldNormalizerDelegate, bool fReturnSingleValue = false)
	{
		if (string.IsNullOrEmpty(strUserFieldValue))
		{
			ULS.SendTraceTag(4458587u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "User field value is null or empty. Cannot normalize it.", strUserFieldValue);
			return strUserFieldValue;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string[] array = strUserFieldValue.Split(new string[1] { s_strSeparator }, StringSplitOptions.None);
		if (array.Length % 2 != 0)
		{
			ULS.SendTraceTag(4458588u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Medium, "User field value has malformed value '{0}'.  Cannot normalize it due to unexpected number of {1} separators.", strUserFieldValue, s_strSeparator);
			return strUserFieldValue;
		}
		bool flag = false;
		for (int i = 1; i <= array.Length; i += 2)
		{
			if (fReturnSingleValue && flag)
			{
				break;
			}
			string[] userFieldValues = array[i].Split(UserFieldUserValuesDelimiter, StringSplitOptions.None);
			string value = userFieldNormalizerDelegate(userFieldValues);
			if (!string.IsNullOrWhiteSpace(value))
			{
				stringBuilder.Append(value);
				stringBuilder.Append(s_chTaxonomySemicolonDelimiter);
				flag = true;
			}
		}
		ULS.SendTraceTag(4458589u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "User field with value '{0}' was normalized into '{1}. Single value requested: {2}.", strUserFieldValue, stringBuilder, fReturnSingleValue);
		return stringBuilder.ToString().TrimEnd(s_chTaxonomySemicolonDelimiter);
	}

	internal static string GetValueForShowFieldFromExpandedUserField(string[] userFieldValues)
	{
		int num = userFieldValues.Length;
		if (num < 1)
		{
			return string.Empty;
		}
		return userFieldValues[0];
	}

	internal static string GetNormalizedValueForUserField(string[] userFieldValues)
	{
		int num = userFieldValues.Length;
		if (num == 1)
		{
			return userFieldValues[0];
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append((userFieldValues.Length > 2) ? CleanString(userFieldValues[2], s_chTaxonomySemicolonDelimiter) : string.Empty);
		stringBuilder.Append(s_strNormalizedUserFieldValueSeparatorPadded);
		stringBuilder.Append((userFieldValues.Length > 4) ? userFieldValues[4] : string.Empty);
		stringBuilder.Append(s_strNormalizedUserFieldValueSeparatorPadded);
		if (userFieldValues.Length > 1)
		{
			stringBuilder.Append(EncodeString(userFieldValues[1]));
			stringBuilder.Append(" ");
			stringBuilder.Append(userFieldValues[1]);
		}
		return stringBuilder.ToString();
	}

	public uint NormalizeUserFieldForAutoCreatedProperties(string strInput, out string strNormalized)
	{
		uint result = 0u;
		strNormalized = null;
		try
		{
			strNormalized = NormalizeUserField(strInput, GetNormalizedValueForUserField);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755539u);
			ULS.SendTraceTag(4543626u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "NormalizeUserFieldForAutoCreatedProperties failed for strInput: {0}", strInput);
		}
		return result;
	}

	public uint NormalizeUserFieldForExpandedUserFields(string strInput, out string strNormalized)
	{
		uint result = 0u;
		strNormalized = null;
		try
		{
			strNormalized = NormalizeUserField(strInput, GetValueForShowFieldFromExpandedUserField);
		}
		catch (Exception ex)
		{
			result = m_ProtocolHelper.HandleException(ex, 2147755539u);
			ULS.SendTraceTag(4543627u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Monitorable, "NormalizeUserFieldForExpandedUserFields failed for strInput: {0}", strInput);
		}
		return result;
	}
}
