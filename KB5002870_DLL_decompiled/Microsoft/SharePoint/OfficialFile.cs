using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class OfficialFile
{
	internal delegate void CodeToRunAsAdmin(SPFile elevatedFile);

	internal const string OverwriteFileLinkWebPropertyKey = "OverwriteFileLink";

	internal const string OfficialFileLinkOverlay = "linkoverlay.gif";

	internal const string LgOfficialFileLinkOverlay = "lg_linkoverlay.png";

	internal const string CopyAction = "Copy";

	internal const string MoveAction = "Move";

	internal const string LinkAction = "Link";

	internal const string StubLinkExtension = ".aspx";

	internal const string StubPropertyKey = "vti_LinkFile";

	internal const string strTenantConnectionsPropertyKey = "vti_OfficialFileHosts";

	internal const string strTenantConnectionsPropertyKey1 = "vti_OfficialFileHosts1";

	internal const string strTenantConnectionsPropertyKey2 = "vti_OfficialFileHosts2";

	internal const string strTenantConnectionsPropertyKey3 = "vti_OfficialFileHosts3";

	internal const string strTenantConnectionsPropertyKey4 = "vti_OfficialFileHosts4";

	internal const string strTenantConnectionsPropertyKey5 = "vti_OfficialFileHosts5";

	private const string LinkUrlParam = "Lnk";

	private const string FinalUrlParam = "Fnl";

	internal const string HOSTSEPARATOR = "__HOSTSEPARATOR__";

	internal const string MoveFailedID = "MoveFailed";

	internal const string LinkFailedID = "LinkFailed";

	private const string fileSubmissionCustomPropertyKey = "OfficialFileCustomType";

	private const string fileSubmissionHostAction = "OfficialFileAction";

	private const string fileSubmissionAuditHistoryNameKey = "AuditHistory";

	private const string fileSubmissionAuditHistoryTypeKey = "Xml";

	private const string FieldNameIdDelimiter = ";#";

	internal static string[] OfficialFileActionAsString = new string[3] { "Copy", "Move", "Link" };

	private static List<string> officialFileHostProperties;

	internal static readonly string AttributeListDelimiter = ",";

	internal static readonly string AttributeListDelimiterEncoded = "%2c";

	internal static readonly string AttributeListSecondaryEncodedDelimiter = "%";

	internal static readonly string AttributeListSecondaryEncodedDelimiterEncoded = "%25";

	private static object staticSyncRoot = new object();

	internal static readonly string[] ConnectionDelimiters = new string[1] { "__HOSTSEPARATOR__" };

	private static readonly Guid GrantACPKillSwitchId = new Guid("BA37F390-EB31-45F8-8B3B-8DAB36F0BD6F");

	public static string OfficialFileWebServiceUrl => "/_vti_bin/officialfile.asmx";

	public static string FileSubmissionCustomPropertyType => "OfficialFileCustomType";

	public static string FileSubmissionActionPropertyName => "OfficialFileAction";

	public static string FileSubmissionAuditHistoryPropertyType => "Xml";

	public static string FileSubmissionAuditHistoryPropertyName => "AuditHistory";

	internal static List<string> OfficialFileHostProperties
	{
		get
		{
			if (officialFileHostProperties == null)
			{
				lock (staticSyncRoot)
				{
					if (officialFileHostProperties == null)
					{
						officialFileHostProperties = new List<string>();
						officialFileHostProperties.Add("vti_OfficialFileHosts");
						officialFileHostProperties.Add("vti_OfficialFileHosts1");
						officialFileHostProperties.Add("vti_OfficialFileHosts2");
						officialFileHostProperties.Add("vti_OfficialFileHosts3");
						officialFileHostProperties.Add("vti_OfficialFileHosts4");
						officialFileHostProperties.Add("vti_OfficialFileHosts5");
					}
				}
			}
			return officialFileHostProperties;
		}
	}

	internal static void UpdateConnections(SPSiteSubscriptionPropertyCollection CurrentSiteSubscriptionProperties, Collection<SPOfficialFileHost> connections)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		string key = OfficialFileHostProperties[num];
		foreach (SPOfficialFileHost connection in connections)
		{
			string text = connection.SerializeHost();
			if (stringBuilder.Length + ((stringBuilder.Length > 0) ? "__HOSTSEPARATOR__".Length : 0) + text.Length <= SPWebService.ContentService.MaxSiteSubscriptionSettingsValueLength)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("__HOSTSEPARATOR__");
				}
				stringBuilder.Append(text);
				continue;
			}
			CurrentSiteSubscriptionProperties.SetValue(key, stringBuilder.ToString());
			if (num == OfficialFileHostProperties.Count - 1)
			{
				ULS.SendTraceTag(20252705u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "The total length of all connections exceed the limit of {0}", SPWebService.ContentService.MaxSiteSubscriptionSettingsValueLength * OfficialFileHostProperties.Count);
				throw new SPException($"The total length of all connections exceed the limit of {SPWebService.ContentService.MaxSiteSubscriptionSettingsValueLength * OfficialFileHostProperties.Count}");
			}
			stringBuilder.Clear();
			num++;
			key = OfficialFileHostProperties[num];
			stringBuilder.Append(text);
		}
		CurrentSiteSubscriptionProperties.SetValue(key, stringBuilder.ToString());
		for (num++; num < OfficialFileHostProperties.Count; num++)
		{
			key = OfficialFileHostProperties[num];
			CurrentSiteSubscriptionProperties.SetValue(key, string.Empty);
		}
	}

	private static SPOfficialFileHost GetLegacyDefaultOfficialFileHost(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		SPOfficialFileHost sPOfficialFileHost = null;
		SPWebApplication local = SPAdministrationWebApplication.Local;
		if (local.OfficialFileUrl != null)
		{
			sPOfficialFileHost = new SPOfficialFileHost(bCreateUniqueId: false);
			sPOfficialFileHost.OfficialFileUrl = local.OfficialFileUrl;
			sPOfficialFileHost.OfficialFileName = local.OfficialFileName;
			sPOfficialFileHost.Action = SPOfficialFileAction.Copy;
		}
		else if (web.Site.WebApplication.OfficialFileHosts.Count == 1)
		{
			sPOfficialFileHost = web.Site.WebApplication.OfficialFileHosts[0];
		}
		return sPOfficialFileHost;
	}

	internal static OfficialFileResult SubmitFile(SPFile file, string strRecordSeries, RecordsRepositoryProperty[] rgofp, out string strAdditionalInfo, SPOfficialFileHost targetHost, string submitterEmail, SPOfficialFileSubmissionMode submissionMode)
	{
		if (file == null)
		{
			throw new ArgumentNullException("file");
		}
		OfficialFileResult officialFileResult = OfficialFileResult.UnknownError;
		SPWeb web = file.Web;
		if (targetHost == null)
		{
			targetHost = GetLegacyDefaultOfficialFileHost(web);
			if (targetHost == null)
			{
				officialFileResult = OfficialFileResult.InvalidConfiguration;
				strAdditionalInfo = null;
			}
		}
		officialFileResult = targetHost.PrepareForSubmission(file, submissionMode, out strAdditionalInfo);
		if (officialFileResult == OfficialFileResult.Success)
		{
			byte[] rgbFile = file.OpenBinary(SPOpenBinaryOptions.Unprotected);
			SPListItem item = file.Item;
			if (item != null && (rgofp == null || rgofp.Length <= 0))
			{
				rgofp = targetHost.GetPropertiesForSubmission(item, bIncludeAuditHistory: true, null).ToArray();
			}
			string strTempAdditionalInfo = string.Empty;
			officialFileResult = SubmitFile(web, new Uri(SPUrlUtility.CombineUrl(web.Url, file.Url), UriKind.RelativeOrAbsolute), rgbFile, rgofp, strRecordSeries, out strAdditionalInfo, targetHost, submitterEmail, delegate(XmlDocument submissionResult)
			{
				strTempAdditionalInfo = DefaultPostProcessor(file, targetHost, submitterEmail, submissionMode, submissionResult);
			});
			if (!string.IsNullOrEmpty(strTempAdditionalInfo))
			{
				strAdditionalInfo = strTempAdditionalInfo;
			}
		}
		return officialFileResult;
	}

	internal static OfficialFileResult SubmitFile(SPWeb web, Uri objectUrl, byte[] rgbFile, RecordsRepositoryProperty[] rgofp, string strRecordSeries, out string strAdditionalInfo, SPOfficialFileHost targetHost, string submitterEmail, SPFile.CustomFileSubmissionPostProcessing customProcessor)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (rgbFile == null)
		{
			throw new ArgumentNullException("rgbFile");
		}
		if (objectUrl == null)
		{
			throw new ArgumentNullException("objectUrl");
		}
		if (targetHost == null)
		{
			throw new ArgumentNullException("targetHost");
		}
		string strSourceUrl = objectUrl.AbsoluteUri;
		OfficialFileResult result = OfficialFileResult.UnknownError;
		string officialFileUrl = targetHost.OfficialFileUrl.AbsoluteUri;
		string strSoapResult = null;
		strAdditionalInfo = string.Empty;
		long maxFileSizeForExtensionInBytes = (long)web.Site.WebApplication.GetMaxFileSizeForExtensionInBytes(null);
		if (string.IsNullOrEmpty(officialFileUrl))
		{
			result = OfficialFileResult.FileRejected;
			strAdditionalInfo = SPResource.GetString("OfficialFileSubmissionTargetEmpty");
		}
		else if (rgbFile.Length >= maxFileSizeForExtensionInBytes)
		{
			result = OfficialFileResult.FileRejected;
			strAdditionalInfo = SPResource.GetString("OfficialFileSubmissionTooBig");
		}
		bool allowUnsafeUpdates = false;
		try
		{
			allowUnsafeUpdates = web.AllowUnsafeUpdates;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				strSoapResult = new OfficialFileSoap(officialFileUrl)
				{
					Credentials = CredentialCache.DefaultCredentials,
					PreAuthenticate = true
				}.SubmitFile(rgbFile, rgofp, strRecordSeries, strSourceUrl, submitterEmail);
			});
			result = targetHost.RunPostProcessing(strSoapResult, customProcessor, out strAdditionalInfo);
		}
		catch (WebException ex)
		{
			ULS.SendTraceTag(1714959668u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Monitorable, "OfficialFile::SubmitFile: Encountered WebException when sending file {0} to {1}: {2}", strSourceUrl, officialFileUrl, ex.Message);
			if (ex.Status == WebExceptionStatus.ConnectFailure || ex.Status == WebExceptionStatus.NameResolutionFailure || ex.Status == WebExceptionStatus.ProtocolError)
			{
				result = OfficialFileResult.InvalidConfiguration;
			}
			else if (ex.Status == WebExceptionStatus.Timeout)
			{
				result = OfficialFileResult.UnknownError;
			}
			if (ex.Status == WebExceptionStatus.ProtocolError && ex.Response is HttpWebResponse httpWebResponse && (httpWebResponse.StatusCode == HttpStatusCode.NotFound || httpWebResponse.StatusCode == HttpStatusCode.Unauthorized))
			{
				result = OfficialFileResult.NotFound;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1714959669u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Monitorable, "OfficialFile::SubmitFile: Encountered error when sending file {0} to {1}: {2}", strSourceUrl, officialFileUrl, ex2.Message);
			result = OfficialFileResult.UnknownError;
		}
		finally
		{
			web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		InterpretAndLogError(result, officialFileUrl);
		return result;
	}

	internal static string DefaultPostProcessor(SPFile file, SPOfficialFileHost targetHost, string submitterEmail, SPOfficialFileSubmissionMode submissionMode, XmlDocument submissionResult)
	{
		if (file == null || file.Item == null)
		{
			throw new ArgumentNullException("file");
		}
		if (targetHost == null)
		{
			throw new ArgumentNullException("targetHost");
		}
		SPListItem item = file.Item;
		string result = string.Empty;
		if (submissionResult == null)
		{
			return result;
		}
		XmlNode xmlNode = submissionResult.SelectSingleNode("//ResultCode");
		string text = xmlNode.InnerText.Trim();
		bool flag = text.Equals("MOREINFORMATION", StringComparison.OrdinalIgnoreCase);
		if (text.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase) || flag)
		{
			bool flag2 = targetHost.Action.Equals(SPOfficialFileAction.Copy);
			SPAuditEventType eventId = (flag2 ? SPAuditEventType.Copy : SPAuditEventType.Move);
			string text2 = string.Empty;
			XmlNode xmlNode2 = submissionResult.SelectSingleNode("//ResultUrl");
			if (xmlNode2 != null)
			{
				text2 = HttpUtility.HtmlDecode(xmlNode2.InnerText);
				if (flag)
				{
					text2 = GetDocumentUrl(text2);
				}
			}
			result = "<Info>";
			item.Audit.WriteAuditEvent(eventId, GetSubmissionModeString(submissionMode, submitterEmail), "<SubmitFile><DocLocation>" + text2 + "</DocLocation><Explanation>" + targetHost.Explanation + "</Explanation></SubmitFile>");
			if (!flag2)
			{
				if (file.CheckOutType != SPFile.SPCheckOutType.None)
				{
					file.UndoCheckOut();
				}
				if (OfficialFilePostSubmitAction(file, targetHost, submissionMode, submitterEmail, text2) != OfficialFileResult.Success)
				{
					result = string.Concat(result, "<Error>" + (targetHost.Action.Equals(SPOfficialFileAction.Move) ? "MoveFailed" : "LinkFailed") + "</Error>");
				}
			}
			result = result + "<Url>" + HttpUtility.HtmlEncode(text2) + "</Url></Info>";
		}
		if (!flag)
		{
			return result;
		}
		return string.Empty;
	}

	internal static OfficialFileResult ProcessSubmissionResult(XmlDocument submissionResult, out string submissionResultInfo)
	{
		submissionResultInfo = string.Empty;
		OfficialFileResult result = OfficialFileResult.UnknownError;
		if (submissionResult == null)
		{
			return result;
		}
		XmlNode xmlNode = submissionResult.SelectSingleNode("//ResultCode");
		switch (xmlNode.InnerText.ToUpperInvariant())
		{
		case "SUCCESS":
		{
			string text = string.Empty;
			XmlNode xmlNode2 = submissionResult.SelectSingleNode("//ResultUrl");
			if (xmlNode2 != null)
			{
				text = HttpUtility.HtmlDecode(xmlNode2.InnerText);
			}
			submissionResultInfo = text;
			result = OfficialFileResult.Success;
			break;
		}
		case "FILEEXISTS":
			result = OfficialFileResult.FileExists;
			break;
		case "MOREINFORMATION":
			xmlNode = submissionResult.SelectSingleNode("//ResultUrl");
			submissionResultInfo = HttpUtility.HtmlDecode(xmlNode.InnerText);
			result = ((submissionResultInfo != null && submissionResultInfo.Length > 0) ? OfficialFileResult.MoreInformation : OfficialFileResult.UnknownError);
			break;
		case "FILEREJECTED":
			xmlNode = submissionResult.SelectSingleNode("//AdditionalInformation");
			submissionResultInfo = HttpUtility.HtmlDecode(xmlNode.InnerText);
			if (submissionResultInfo != null && submissionResultInfo.Length > 0)
			{
				result = OfficialFileResult.FileRejected;
			}
			break;
		case "INVALIDCONFIGURATION":
			result = OfficialFileResult.InvalidConfiguration;
			break;
		case "INVALIDROUTERCONFIGURATION":
			result = OfficialFileResult.InvalidRouterConfiguration;
			break;
		case "NOTFOUND":
			result = OfficialFileResult.NotFound;
			break;
		}
		return result;
	}

	private static string GetDocumentUrl(string resultUrl)
	{
		string result = resultUrl;
		if (string.IsNullOrEmpty(resultUrl))
		{
			return result;
		}
		if (!Uri.TryCreate(resultUrl, UriKind.Absolute, out var result2))
		{
			return result;
		}
		string query = result2.Query;
		NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(query);
		string text = nameValueCollection.Get("Lnk");
		if (string.IsNullOrEmpty(text))
		{
			nameValueCollection.Get("Fnl");
		}
		if (!string.IsNullOrEmpty(text) && Uri.TryCreate(text, UriKind.Absolute, out result2))
		{
			result = result2.AbsoluteUri;
		}
		return result;
	}

	internal static SPOfficialFileHost FindOfficialFileTarget(SPWebApplication app, string displayName, int index)
	{
		if (app == null || index < 0)
		{
			return null;
		}
		return FindOfficialFileTarget(app.OfficialFileHosts, displayName, index);
	}

	internal static SPOfficialFileHost FindOfficialFileTarget(Collection<SPOfficialFileHost> hosts, string displayName, int index)
	{
		if (hosts == null || hosts.Count <= 0 || index < 0)
		{
			return null;
		}
		SPOfficialFileHost result = null;
		int count = hosts.Count;
		if (index < count)
		{
			for (int i = 0; i < count; i++)
			{
				SPOfficialFileHost sPOfficialFileHost = hosts[i];
				if (string.Compare(sPOfficialFileHost.OfficialFileName, displayName, StringComparison.OrdinalIgnoreCase) == 0 && i == index)
				{
					result = sPOfficialFileHost;
					break;
				}
			}
		}
		return result;
	}

	internal static SPOfficialFileHost FindOfficialFileTarget(Collection<SPOfficialFileHost> hosts, Guid hostId)
	{
		if (hosts == null || hosts.Count <= 0 || hostId.Equals(Guid.Empty))
		{
			return null;
		}
		SPOfficialFileHost result = null;
		int count = hosts.Count;
		for (int i = 0; i < count; i++)
		{
			SPOfficialFileHost sPOfficialFileHost = hosts[i];
			if (sPOfficialFileHost.UniqueId == hostId)
			{
				result = sPOfficialFileHost;
				break;
			}
		}
		return result;
	}

	internal static string SerializeConnections(Collection<SPOfficialFileHost> connections)
	{
		if (connections == null || connections.Count <= 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SPOfficialFileHost connection in connections)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append("__HOSTSEPARATOR__");
			}
			stringBuilder.Append(connection.SerializeHost());
		}
		return stringBuilder.ToString();
	}

	internal static Collection<SPOfficialFileHost> DeserializeConnections(string connections)
	{
		Collection<SPOfficialFileHost> collection = new Collection<SPOfficialFileHost>();
		if (string.IsNullOrEmpty(connections))
		{
			return collection;
		}
		string[] array = connections.Split(ConnectionDelimiters, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length <= 0)
		{
			return collection;
		}
		for (int i = 0; i < array.Length; i++)
		{
			collection.Add(new SPOfficialFileHost(array[i]));
		}
		return collection;
	}

	internal static List<RecordsRepositoryProperty> RgofpFromListItem(SPListItem item, SPOfficialFileAction postOp, bool bIncludeAuditHistory, bool? bUseFieldGuid)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		Hashtable hashtable = new Hashtable();
		bool flag = postOp != SPOfficialFileAction.Copy;
		SPFieldCollection fields = item.Fields;
		Hashtable properties = item.Properties;
		int totalProperties = fields.Count + properties.Count + (flag ? 1 : 0);
		string strAuditHistory = null;
		bool fHasAuditHistory = false;
		if (bIncludeAuditHistory)
		{
			RunCodeAsAdmin(item, delegate(SPFile fileElevated)
			{
				SPAuditEntryCollection entries = fileElevated.Item.Audit.GetEntries();
				fHasAuditHistory = entries != null && entries.Count > 0;
				if (fHasAuditHistory)
				{
					strAuditHistory = entries.ToString();
					totalProperties++;
				}
			});
		}
		List<RecordsRepositoryProperty> list = new List<RecordsRepositoryProperty>(totalProperties);
		string text = null;
		foreach (SPField item2 in fields)
		{
			text = item2.InternalName;
			if (!item2.Id.Equals(SPBuiltInFieldId.CheckoutUser))
			{
				bool flag2 = item2.Id.Equals(SPBuiltInFieldId.ContentType);
				RecordsRepositoryProperty recordsRepositoryProperty = new RecordsRepositoryProperty();
				if (!bUseFieldGuid.HasValue)
				{
					recordsRepositoryProperty.Name = text + ";#" + item2.Id.ToString();
				}
				else
				{
					recordsRepositoryProperty.Name = ((bUseFieldGuid == true) ? item2.Id.ToString() : text);
				}
				recordsRepositoryProperty.DisplayName = item2.Title;
				recordsRepositoryProperty.Value = (flag2 ? item.ContentType.Name : GetFieldValueAsString(item, item2));
				ULS.SendTraceTag(963081059u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Verbose, "Serializing value for field {0} to {1}", item2.Title, recordsRepositoryProperty.Value);
				recordsRepositoryProperty.Type = item2.TypeAsString;
				recordsRepositoryProperty.Other = "";
				list.Add(recordsRepositoryProperty);
			}
			hashtable.Add(text, item2.Title);
		}
		IDictionaryEnumerator enumerator2 = item.Properties.GetEnumerator();
		while (enumerator2.MoveNext())
		{
			text = enumerator2.Key.ToString();
			if (!hashtable.ContainsKey(text) && !hashtable.ContainsValue(text))
			{
				Type type = enumerator2.Value.GetType();
				RecordsRepositoryProperty recordsRepositoryProperty = new RecordsRepositoryProperty();
				recordsRepositoryProperty.Name = text;
				recordsRepositoryProperty.Value = enumerator2.Value.ToString();
				recordsRepositoryProperty.Type = type.Name;
				recordsRepositoryProperty.Other = string.Empty;
				list.Add(recordsRepositoryProperty);
			}
		}
		if (fHasAuditHistory)
		{
			RecordsRepositoryProperty recordsRepositoryProperty = new RecordsRepositoryProperty();
			recordsRepositoryProperty.Name = FileSubmissionAuditHistoryPropertyName;
			recordsRepositoryProperty.Value = string.Empty;
			recordsRepositoryProperty.Type = FileSubmissionAuditHistoryPropertyType;
			recordsRepositoryProperty.Other = strAuditHistory;
			list.Add(recordsRepositoryProperty);
		}
		if (flag)
		{
			string value = OfficialFileActionAsString[(int)postOp];
			RecordsRepositoryProperty recordsRepositoryProperty = new RecordsRepositoryProperty();
			recordsRepositoryProperty.Name = FileSubmissionActionPropertyName;
			recordsRepositoryProperty.Value = value;
			recordsRepositoryProperty.Type = FileSubmissionCustomPropertyType;
			recordsRepositoryProperty.Other = string.Empty;
			list.Add(recordsRepositoryProperty);
		}
		return list;
	}

	private static string GetFieldValueAsString(SPListItem item, SPField fld)
	{
		if (item == null || fld == null)
		{
			return string.Empty;
		}
		object obj = null;
		try
		{
			obj = item[fld.Id];
		}
		catch (ArgumentException ex)
		{
			if (fld.Type != SPFieldType.Lookup)
			{
				ULS.SendTraceTag(20979842u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Monitorable, "ArgumentException {0} possibly because look up for field {1} is corrupted. Item: {2}, Field Id {3}, Field Schema: {4}", ex.Message, fld.Title, item.Url, fld.Id, fld.SchemaXml);
				throw;
			}
			ULS.SendTraceTag(1337315u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Monitorable, "ArgumentException {0} possibly because look up for field {1} was deleted. Field Schema: {2}", ex.Message, fld.Title, fld.SchemaXml);
		}
		if (obj == null)
		{
			return string.Empty;
		}
		switch (fld.Type)
		{
		case SPFieldType.DateTime:
		{
			DateTime dateTime = (DateTime)obj;
			if (dateTime.Kind != DateTimeKind.Utc)
			{
				dateTime = dateTime.ToUniversalTime();
			}
			return dateTime.ToString("r", DateTimeFormatInfo.InvariantInfo);
		}
		case SPFieldType.User:
		{
			StringBuilder stringBuilder = new StringBuilder(1024);
			SPFieldUser sPFieldUser = (SPFieldUser)fld;
			if (sPFieldUser.AllowMultipleValues)
			{
				SPFieldUserValueCollection sPFieldUserValueCollection = (SPFieldUserValueCollection)obj;
				foreach (SPFieldUserValue item2 in sPFieldUserValueCollection)
				{
					if (item2.User != null)
					{
						if (stringBuilder.Length != 0)
						{
							stringBuilder.Append(";#");
						}
						stringBuilder.Append(item2.LookupId.ToString(CultureInfo.InvariantCulture));
						stringBuilder.Append(";#");
						stringBuilder.Append(item2.User.LoginName);
					}
				}
			}
			else
			{
				string text = obj.ToString();
				if (string.IsNullOrEmpty(text))
				{
					return text;
				}
				SPFieldUserValue sPFieldUserValue = new SPFieldUserValue(item.Web, text);
				if (sPFieldUserValue.User != null)
				{
					stringBuilder.Append(sPFieldUserValue.LookupId.ToString(CultureInfo.InvariantCulture));
					stringBuilder.Append(";#");
					stringBuilder.Append(sPFieldUserValue.User.LoginName);
				}
			}
			return stringBuilder.ToString();
		}
		default:
			return obj.ToString();
		}
	}

	private static string InterpretAndLogError(OfficialFileResult result, string officialFileUrl)
	{
		string text = string.Empty;
		switch (result)
		{
		case OfficialFileResult.InvalidConfiguration:
			text = SPResource.GetString("SendToOfficialFileErrorInvalidConfig", officialFileUrl);
			goto IL_0075;
		case OfficialFileResult.NotFound:
			text = SPResource.GetString("SendToOfficialFileErrorNotFound", officialFileUrl);
			goto IL_0075;
		default:
			text = SPResource.GetString("SendToOfficialFileErrorInvalidConfig", officialFileUrl);
			goto IL_0075;
		case OfficialFileResult.Success:
		case OfficialFileResult.MoreInformation:
		case OfficialFileResult.FileRejected:
		case OfficialFileResult.FileCheckedOut:
			break;
			IL_0075:
			ULSEvent.eventULS7022.Send(text);
			break;
		}
		return text;
	}

	private static OfficialFileResult OfficialFilePostSubmitAction(SPFile srcFile, SPOfficialFileHost targetHost, SPOfficialFileSubmissionMode sMode, string userName, string documentUrl)
	{
		switch (targetHost.Action)
		{
		case SPOfficialFileAction.Move:
			return OfficialFilePostSubmitMoveAction(srcFile, targetHost);
		case SPOfficialFileAction.Link:
		{
			if (SPKillSwitch.IsActivated(GrantACPKillSwitchId, "11/15/2017", "Grant AddAndCustomizePages permission"))
			{
				return OfficialFilePostSubmitLinkAction(srcFile, targetHost, sMode, userName, documentUrl);
			}
			OfficialFileResult officialFileResult = OfficialFileResult.ReplaceLinkFailed;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
			{
				return OfficialFilePostSubmitLinkAction(srcFile, targetHost, sMode, userName, documentUrl);
			}
		}
		default:
			return OfficialFileResult.Success;
		}
	}

	private static OfficialFileResult OfficialFilePostSubmitMoveAction(SPFile srcFile, SPOfficialFileHost targetHost)
	{
		OfficialFileResult result = OfficialFileResult.FileMoveFailed;
		string name = srcFile.Name;
		bool allowUnsafeUpdates = srcFile.Web.AllowUnsafeUpdates;
		try
		{
			srcFile.Web.AllowUnsafeUpdates = true;
			srcFile.Delete();
			result = OfficialFileResult.Success;
		}
		catch (Exception ex)
		{
			if (ex is SPException)
			{
				ULS.SendTraceTag(1920626042u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. SPException {1} on post submit move action", name, ex.Message);
			}
			else if (ex is UnauthorizedAccessException)
			{
				result = OfficialFileResult.FileDeleteAccessDenied;
				ULS.SendTraceTag(1920626273u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Access denied exception {1} on post submit move action", name, ex.Message);
			}
			else
			{
				ULS.SendTraceTag(1920626274u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Unknown Exception {1} on post submit move action", name, ex.Message);
			}
			ULSEvent.eventWSS_SubmitFileMoveFailed_s.Send(ex.Message);
		}
		finally
		{
			srcFile.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		return result;
	}

	private static OfficialFileResult OfficialFilePostSubmitLinkAction(SPFile srcFile, SPOfficialFileHost targetHost, SPOfficialFileSubmissionMode sMode, string userName, string documentUrl)
	{
		OfficialFileResult result = OfficialFileResult.ReplaceLinkFailed;
		string name = srcFile.Name;
		SPWeb web = srcFile.Web;
		SPList parentList = srcFile.Item.ParentList;
		int majorVersion = srcFile.MajorVersion;
		if (string.IsNullOrEmpty(documentUrl))
		{
			ULSEvent.eventULS2120.Send(targetHost.OfficialFileUrl.AbsoluteUri);
			ULS.SendTraceTag(1970102887u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Stub could not be generated for file {1} during \"move and link\" action", name);
			return result;
		}
		string progID = srcFile.ProgID;
		string fileType = Path.GetExtension(srcFile.Url).TrimStart(".".ToCharArray());
		bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
		bool flag = false;
		try
		{
			string value = GenerateStubFileContent(documentUrl, targetHost.Explanation, DateTime.Now.ToString(CultureInfo.CurrentCulture), sMode, userName);
			if (string.IsNullOrEmpty(value))
			{
				ULS.SendTraceTag(1920626275u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Stub could not be generated for static url {1} during \"move and link\" action", name, documentUrl);
				return result;
			}
			web.AllowUnsafeUpdates = true;
			try
			{
				SPFileVersionCollection versions = srcFile.Versions;
				if (versions != null && versions.Count > 0)
				{
					versions.RecycleAll();
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(1920626276u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. SPException {1} on post submit version management action", name, ex.Message);
				throw;
			}
			if (parentList.ForceCheckout && srcFile.CheckOutType == SPFile.SPCheckOutType.None)
			{
				srcFile.CheckOut();
				flag = true;
			}
			using (Stream stream = new MemoryStream(5120))
			{
				using TextWriter textWriter = new StreamWriter(stream, Encoding.UTF8);
				textWriter.Write(value);
				textWriter.Flush();
				stream.Position = 0L;
				srcFile.SaveBinary(stream);
			}
			string url = srcFile.Url;
			string text = Path.ChangeExtension(url, ".aspx");
			bool flag2 = false;
			bool flag3 = false;
			if (web.Site.WebApplication.Properties.ContainsKey("OverwriteFileLink"))
			{
				try
				{
					flag3 = Convert.ToBoolean(web.Site.WebApplication.Properties["OverwriteFileLink"], CultureInfo.InvariantCulture);
					flag2 = true;
				}
				catch (InvalidCastException)
				{
				}
				catch (FormatException)
				{
				}
				catch (ArgumentException)
				{
				}
			}
			SPMoveOperations flags = SPMoveOperations.None;
			try
			{
				if (flag2 && flag3)
				{
					flags = SPMoveOperations.Overwrite;
				}
				srcFile.MoveTo(text, flags, requireWebFilePermission: false);
			}
			catch (Exception ex5)
			{
				if (flag2 && flag3)
				{
					ULS.SendTraceTag(1860951u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not overwrite file");
					throw;
				}
				ULS.SendTraceTag(845707366u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Verbose, "File {0} exists", text, ex5.Message);
				if (!flag2)
				{
					flags = SPMoveOperations.Overwrite;
				}
				text = url + ".aspx";
				bool flag4 = true;
				bool flag5 = false;
				do
				{
					try
					{
						srcFile.MoveTo(text, flags, requireWebFilePermission: false);
						flag5 = false;
					}
					catch (Exception)
					{
						ULS.SendTraceTag(1860952u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "File {0} exists", text);
						if (flag2 && flag4)
						{
							flag4 = false;
							flag5 = true;
							text = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[3]
							{
								url,
								DateTime.Now.ToString("u", CultureInfo.CurrentCulture).Replace(':', '-'),
								".aspx"
							});
							continue;
						}
						throw;
					}
				}
				while (flag5);
			}
			srcFile = web.GetFile(srcFile.ServerRelativePath);
			if (srcFile == null)
			{
				ULS.SendTraceTag(845707367u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Stub file could not be refetched", name);
				throw new FileNotFoundException(SPResource.GetString("StubFileNotFoundException"), name);
			}
			srcFile.Item.Properties.Add("vti_LinkFile", bool.TrueString);
			srcFile.Item.AddIconAndOverlay(progID, fileType, "linkoverlay.gif");
			srcFile.Item.Update();
			if (flag)
			{
				srcFile.CheckIn(SPUtility.GetLocalizedString("$Resources:core,OfficialFile_SubmissionModeCheckInComment;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID), (majorVersion > 0) ? SPCheckinType.MajorCheckIn : SPCheckinType.MinorCheckIn);
				flag = false;
			}
			result = OfficialFileResult.Success;
			ULS.SendTraceTag(1920626277u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Verbose, "File {0} was successfully submitted and then replaced with a stub", name);
		}
		catch (Exception ex7)
		{
			result = OfficialFileResult.ReplaceLinkFailed;
			if (ex7 is SPException)
			{
				ULS.SendTraceTag(1920626278u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. SPException {1} on post submit \"move and link\" action", name, ex7.Message);
			}
			else if (ex7 is UnauthorizedAccessException)
			{
				result = OfficialFileResult.FileDeleteAccessDenied;
				ULS.SendTraceTag(1920626279u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Access denied exception {1} on post submit \"move and link\" action", name, ex7.Message);
			}
			else
			{
				ULS.SendTraceTag(1920626280u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Unknown Exception {1} on post submit \"move and link\" action", name, ex7.Message);
			}
			ULSEvent.eventULS2121.Send(targetHost.OfficialFileUrl.AbsoluteUri);
		}
		finally
		{
			if (flag)
			{
				srcFile.UndoCheckOut();
			}
			srcFile.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
		return result;
	}

	private static string GenerateStubFileContent(string documentUrl, string moveExplanation, string moveDate, SPOfficialFileSubmissionMode submissionMode, string userName)
	{
		Uri result = null;
		if (string.IsNullOrEmpty(documentUrl))
		{
			return string.Empty;
		}
		if (!Uri.TryCreate(documentUrl, UriKind.RelativeOrAbsolute, out result))
		{
			ULS.SendTraceTag(1920626281u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "Incorrect Static url {0} on post submit \"move and link\" action", documentUrl);
			return string.Empty;
		}
		string submissionModeString = GetSubmissionModeString(submissionMode, userName);
		string format = "<%@ Page Language=\"C#\" MasterPageFile=\"~masterurl/default.master\" %>\r\n                            <%@ Register TagPrefix=\"wssuc\" TagName=\"InputFormSection\" src=\"~/{5}/InputFormSection.ascx\" %>\r\n                            <%@ Register TagPrefix=\"wssuc\" TagName=\"InputFormControl\" src=\"~/{5}/InputFormControl.ascx\" %>\r\n                            <%@ Register TagPrefix=\"wssuc\" TagName=\"ButtonSection\" src=\"~/{5}/ButtonSection.ascx\" %>\r\n                            <%@ Register Tagprefix=\"SharePoint\" Namespace=\"Microsoft.SharePoint.WebControls\" Assembly=\"Microsoft.SharePoint\" %>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderPageImage\" runat=\"server\">\r\n                                <img src=\"/{6}/images/blank.gif\" width=\"1\" height=\"1\" alt=\"\">\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderLeftNavBar\" runat=\"server\"/>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderPageTitle\" runat=\"server\"><SharePoint:ListProperty Property=\"Title\" runat=\"server\"/> - <SharePoint:ListItemProperty runat=\"server\"/></asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderPageTitleInTitleArea\" runat=\"server\"><SharePoint:ListProperty Property=\"LinkTitle\" runat=\"server\"/> : <SharePoint:ListItemProperty runat=\"server\"/></asp:Content>\r\n                            <asp:content contentplaceholderid=\"PlaceHolderMain\" runat=\"server\">\r\n                                <table>\r\n                                  <tr>\r\n                                    <td><img src=\"/{6}/images/{0}\" alt=\"\"/></td><td align=\"center\" valign=\"middle\"><h3 class=\"ms-standardheader\"><asp:Literal Text=\"<%$Resources:wss,OfficialFile_StubHeader%>\" runat=server/></h3></td>\r\n                                  </tr>\r\n                                </table>\r\n                                <table width=\"100%\" class=\"propertysheet\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"> \r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldLocation%>\">\r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\"><a href=\"{1}\">{1}</a></td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>\r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldReason%>\" >            \r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\">{2}</td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>\r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldMoveDate%>\" >\r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\">{3}</td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>\r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldMoveInitiator%>\" >\r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\">{4}</td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>        \r\n                                </table>\r\n                            </asp:content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderTitleLeftBorder\" runat=\"server\">\r\n                            <table cellpadding=\"0\" height=\"100%\" width=\"100%\" cellspacing=\"0\">\r\n                             <tr><td class=\"ms-areaseparatorleft\"><img src=\"/{6}/images/blank.gif\" width=\"1\" height=\"1\" alt=\"\"></td></tr>\r\n                            </table>\r\n                            </asp:Content><asp:Content ContentPlaceHolderId=\"PlaceHolderBodyAreaClass\" runat=\"server\">\r\n                            <style type=\"text/css\">\r\n                            .ms-bodyareaframe {{\r\n                                padding: 8px;\r\n                                border: none;\r\n                            }}\r\n                            .ms-inputformcontrols {{\r\n                              width: 80%;\r\n                            }}\r\n                            </style>\r\n                            <SharePoint:CssRegistration Name=\"Themable/layouts.css\" runat=\"server\" />\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderBodyLeftBorder\" runat=\"server\">\r\n                            <div class='ms-areaseparatorleft'><img src=\"/{6}/images/blank.gif\" width=\"8\" height=\"100%\" alt=\"\" /></div>\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderTitleRightMargin\" runat=\"server\">\r\n                            <div class='ms-areaseparatorright'><img src=\"/{6}/images/blank.gif\" width=\"8\" height=\"100%\" alt=\"\" /></div>\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderBodyRightMargin\" runat=\"server\">\r\n                            <div class='ms-areaseparatorright'><img src=\"/{6}/images/blank.gif\" width=\"8\" height=\"100%\" alt=\"\" /></div>\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderTitleAreaSeparator\" runat=\"server\"/> ";
		object[] args = new object[7]
		{
			"lg_linkoverlay.png",
			SPHttpUtility.UrlPathEncode(documentUrl, allowHashParameter: true, encodeUnicodeCharacters: false),
			SPHttpUtility.HtmlEncode(moveExplanation),
			moveDate,
			SPHttpUtility.HtmlEncode(submissionModeString),
			SPUtility.ContextControlTemplatesFolder,
			SPUtility.ContextLayoutsFolder
		};
		return string.Format(CultureInfo.InvariantCulture, format, args);
	}

	private static string GetSubmissionModeString(SPOfficialFileSubmissionMode sMode, string userName)
	{
		return sMode switch
		{
			SPOfficialFileSubmissionMode.ExpirationPolicy => SPUtility.GetLocalizedString("$Resources:core,OfficialFile_SubmissionModePolicy;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID), 
			SPOfficialFileSubmissionMode.Workflow => SPUtility.GetLocalizedString("$Resources:core,OfficialFile_SubmissionModeWorkflow;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID), 
			SPOfficialFileSubmissionMode.Manual => string.Format(Thread.CurrentThread.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:core,OfficialFile_SubmissionModeManual;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID), new object[1] { userName }), 
			_ => string.Empty, 
		};
	}

	internal static void GetOfficialFileNames(SPWebApplication webApp, out string serializedNames)
	{
		if (webApp == null)
		{
			throw new ArgumentNullException("site");
		}
		serializedNames = string.Empty;
		StringBuilder stringBuilder = new StringBuilder();
		if (webApp == null)
		{
			return;
		}
		for (int i = 0; i < webApp.OfficialFileHosts.Count; i++)
		{
			SPOfficialFileHost sPOfficialFileHost = webApp.OfficialFileHosts[i];
			if (sPOfficialFileHost.ShowOnSendToMenu)
			{
				string hostNameEntry = GetHostNameEntry(sPOfficialFileHost);
				stringBuilder.Append(hostNameEntry);
				stringBuilder.Append("__HOSTSEPARATOR__");
			}
		}
		ICollection<SPOfficialFileHost> cachedSiteSubscriptionConnections = SubscriptionSendToConnectionsCache.GetCachedSiteSubscriptionConnections(SPSiteSubscriptionIdentifier.Default);
		if (cachedSiteSubscriptionConnections != null && cachedSiteSubscriptionConnections.Count > 0)
		{
			foreach (SPOfficialFileHost item in cachedSiteSubscriptionConnections)
			{
				if (item.ShowOnSendToMenu)
				{
					string hostNameEntry2 = GetHostNameEntry(item);
					stringBuilder.Append(hostNameEntry2);
					stringBuilder.Append("__HOSTSEPARATOR__");
				}
			}
		}
		if (cachedSiteSubscriptionConnections == null)
		{
			Collection<SPOfficialFileHost> siteSubscriptionConnections = SubscriptionSendToConnectionsCache.GetSiteSubscriptionConnections(SPSiteSubscriptionIdentifier.Default);
			if (siteSubscriptionConnections != null && siteSubscriptionConnections.Count > 0)
			{
				foreach (SPOfficialFileHost item2 in siteSubscriptionConnections)
				{
					if (item2.ShowOnSendToMenu)
					{
						string hostNameEntry3 = GetHostNameEntry(item2);
						stringBuilder.Append(hostNameEntry3);
						stringBuilder.Append("__HOSTSEPARATOR__");
					}
				}
			}
		}
		if (stringBuilder.Length > 0)
		{
			serializedNames = stringBuilder.ToString(0, stringBuilder.Length - "__HOSTSEPARATOR__".Length);
		}
	}

	private static string GetHostNameEntry(SPOfficialFileHost officialHost)
	{
		string text = officialHost.UniqueId.ToString();
		string text2 = OfficialFileActionAsString[(int)officialHost.Action];
		string text3 = officialHost.OfficialFileName.Replace(AttributeListSecondaryEncodedDelimiter, AttributeListSecondaryEncodedDelimiterEncoded);
		string text4 = text3.Replace(AttributeListDelimiter, AttributeListDelimiterEncoded);
		string[] array = new string[5] { text4, AttributeListDelimiter, text, AttributeListDelimiter, text2 };
		return string.Concat(array);
	}

	internal static void RunCodeAsAdmin(SPListItem item, CodeToRunAsAdmin codeToRun)
	{
		if (item == null)
		{
			throw new ArgumentNullException("web");
		}
		if (codeToRun == null)
		{
			throw new ArgumentNullException("codeToRun");
		}
		SPFile sPFile = null;
		try
		{
			sPFile = item.File;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(963802216u, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "Cannot retrieve audit information. Item {0} has no associated file object, {1}", item.Url, ex);
		}
		if (sPFile == null)
		{
			return;
		}
		SPWeb web = item.Web;
		if (web.Site.RootWeb.CurrentUser.IsSiteAdmin)
		{
			codeToRun(sPFile);
			return;
		}
		SPResourcePath strFilePath = SPUrlUtility.CombineUrl(web.ServerRelativePath, item.Path);
		SPSecurity.RunWithElevatedPrivileges(delegate
		{
			using SPSite sPSite = new SPSite(web.Site.ID);
			using SPWeb sPWeb = sPSite.OpenWeb(web.ID);
			SPFile file = sPWeb.GetFile(strFilePath);
			codeToRun(file);
		});
	}
}
