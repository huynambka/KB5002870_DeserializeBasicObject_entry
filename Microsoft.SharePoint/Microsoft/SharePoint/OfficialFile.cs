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

namespace Microsoft.SharePoint
{
	// Token: 0x02001550 RID: 5456
	internal class OfficialFile
	{
		// Token: 0x1700447E RID: 17534
		// (get) Token: 0x0600DFBB RID: 57275 RVA: 0x00586040 File Offset: 0x00584240
		public static string OfficialFileWebServiceUrl
		{
			get
			{
				return "/_vti_bin/officialfile.asmx";
			}
		}

		// Token: 0x1700447F RID: 17535
		// (get) Token: 0x0600DFBC RID: 57276 RVA: 0x00586047 File Offset: 0x00584247
		public static string FileSubmissionCustomPropertyType
		{
			get
			{
				return "OfficialFileCustomType";
			}
		}

		// Token: 0x17004480 RID: 17536
		// (get) Token: 0x0600DFBD RID: 57277 RVA: 0x0058604E File Offset: 0x0058424E
		public static string FileSubmissionActionPropertyName
		{
			get
			{
				return "OfficialFileAction";
			}
		}

		// Token: 0x17004481 RID: 17537
		// (get) Token: 0x0600DFBE RID: 57278 RVA: 0x00586055 File Offset: 0x00584255
		public static string FileSubmissionAuditHistoryPropertyType
		{
			get
			{
				return "Xml";
			}
		}

		// Token: 0x17004482 RID: 17538
		// (get) Token: 0x0600DFBF RID: 57279 RVA: 0x0058605C File Offset: 0x0058425C
		public static string FileSubmissionAuditHistoryPropertyName
		{
			get
			{
				return "AuditHistory";
			}
		}

		// Token: 0x17004483 RID: 17539
		// (get) Token: 0x0600DFC0 RID: 57280 RVA: 0x00586064 File Offset: 0x00584264
		internal static List<string> OfficialFileHostProperties
		{
			get
			{
				if (OfficialFile.officialFileHostProperties == null)
				{
					lock (OfficialFile.staticSyncRoot)
					{
						if (OfficialFile.officialFileHostProperties == null)
						{
							OfficialFile.officialFileHostProperties = new List<string>();
							OfficialFile.officialFileHostProperties.Add("vti_OfficialFileHosts");
							OfficialFile.officialFileHostProperties.Add("vti_OfficialFileHosts1");
							OfficialFile.officialFileHostProperties.Add("vti_OfficialFileHosts2");
							OfficialFile.officialFileHostProperties.Add("vti_OfficialFileHosts3");
							OfficialFile.officialFileHostProperties.Add("vti_OfficialFileHosts4");
							OfficialFile.officialFileHostProperties.Add("vti_OfficialFileHosts5");
						}
					}
				}
				return OfficialFile.officialFileHostProperties;
			}
		}

		// Token: 0x0600DFC1 RID: 57281 RVA: 0x00586118 File Offset: 0x00584318
		internal static void UpdateConnections(SPSiteSubscriptionPropertyCollection CurrentSiteSubscriptionProperties, Collection<SPOfficialFileHost> connections)
		{
			StringBuilder stringBuilder = new StringBuilder();
			int i = 0;
			string text = OfficialFile.OfficialFileHostProperties[i];
			foreach (SPOfficialFileHost spofficialFileHost in connections)
			{
				string text2 = spofficialFileHost.SerializeHost();
				if ((long)(stringBuilder.Length + ((stringBuilder.Length > 0) ? "__HOSTSEPARATOR__".Length : 0) + text2.Length) <= (long)((ulong)SPWebService.ContentService.MaxSiteSubscriptionSettingsValueLength))
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append("__HOSTSEPARATOR__");
					}
					stringBuilder.Append(text2);
				}
				else
				{
					CurrentSiteSubscriptionProperties.SetValue(text, stringBuilder.ToString());
					if (i == OfficialFile.OfficialFileHostProperties.Count - 1)
					{
						ULS.SendTraceTag(20252705U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "The total length of all connections exceed the limit of {0}", new object[] { (long)((ulong)SPWebService.ContentService.MaxSiteSubscriptionSettingsValueLength * (ulong)((long)OfficialFile.OfficialFileHostProperties.Count)) });
						throw new SPException(string.Format("The total length of all connections exceed the limit of {0}", (long)((ulong)SPWebService.ContentService.MaxSiteSubscriptionSettingsValueLength * (ulong)((long)OfficialFile.OfficialFileHostProperties.Count))));
					}
					stringBuilder.Clear();
					i++;
					text = OfficialFile.OfficialFileHostProperties[i];
					stringBuilder.Append(text2);
				}
			}
			CurrentSiteSubscriptionProperties.SetValue(text, stringBuilder.ToString());
			for (i++; i < OfficialFile.OfficialFileHostProperties.Count; i++)
			{
				text = OfficialFile.OfficialFileHostProperties[i];
				CurrentSiteSubscriptionProperties.SetValue(text, string.Empty);
			}
		}

		// Token: 0x0600DFC2 RID: 57282 RVA: 0x005862C8 File Offset: 0x005844C8
		private static SPOfficialFileHost GetLegacyDefaultOfficialFileHost(SPWeb web)
		{
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			SPOfficialFileHost spofficialFileHost = null;
			SPWebApplication local = SPAdministrationWebApplication.Local;
			if (local.OfficialFileUrl != null)
			{
				spofficialFileHost = new SPOfficialFileHost(false);
				spofficialFileHost.OfficialFileUrl = local.OfficialFileUrl;
				spofficialFileHost.OfficialFileName = local.OfficialFileName;
				spofficialFileHost.Action = SPOfficialFileAction.Copy;
			}
			else if (web.Site.WebApplication.OfficialFileHosts.Count == 1)
			{
				spofficialFileHost = web.Site.WebApplication.OfficialFileHosts[0];
			}
			return spofficialFileHost;
		}

		// Token: 0x0600DFC3 RID: 57283 RVA: 0x0058639C File Offset: 0x0058459C
		internal static OfficialFileResult SubmitFile(SPFile file, string strRecordSeries, RecordsRepositoryProperty[] rgofp, out string strAdditionalInfo, SPOfficialFileHost targetHost, string submitterEmail, SPOfficialFileSubmissionMode submissionMode)
		{
			if (file == null)
			{
				throw new ArgumentNullException("file");
			}
			SPWeb web = file.Web;
			if (targetHost == null)
			{
				targetHost = OfficialFile.GetLegacyDefaultOfficialFileHost(web);
				if (targetHost == null)
				{
					strAdditionalInfo = null;
				}
			}
			OfficialFileResult officialFileResult = targetHost.PrepareForSubmission(file, submissionMode, out strAdditionalInfo);
			if (officialFileResult == OfficialFileResult.Success)
			{
				byte[] array = file.OpenBinary(SPOpenBinaryOptions.Unprotected);
				SPListItem item = file.Item;
				if (item != null && (rgofp == null || rgofp.Length <= 0))
				{
					rgofp = targetHost.GetPropertiesForSubmission(item, true, null).ToArray();
				}
				string strTempAdditionalInfo = string.Empty;
				officialFileResult = OfficialFile.SubmitFile(web, new Uri(SPUrlUtility.CombineUrl(web.Url, file.Url), UriKind.RelativeOrAbsolute), array, rgofp, strRecordSeries, out strAdditionalInfo, targetHost, submitterEmail, delegate(XmlDocument submissionResult)
				{
					strTempAdditionalInfo = OfficialFile.DefaultPostProcessor(file, targetHost, submitterEmail, submissionMode, submissionResult);
				});
				if (!string.IsNullOrEmpty(strTempAdditionalInfo))
				{
					strAdditionalInfo = strTempAdditionalInfo;
				}
			}
			return officialFileResult;
		}

		// Token: 0x0600DFC4 RID: 57284 RVA: 0x0058655C File Offset: 0x0058475C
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
			OfficialFileResult officialFileResult = OfficialFileResult.UnknownError;
			string officialFileUrl = targetHost.OfficialFileUrl.AbsoluteUri;
			string strSoapResult = null;
			strAdditionalInfo = string.Empty;
			long maxFileSizeForExtensionInBytes = (long)web.Site.WebApplication.GetMaxFileSizeForExtensionInBytes(null);
			if (string.IsNullOrEmpty(officialFileUrl))
			{
				officialFileResult = OfficialFileResult.FileRejected;
				strAdditionalInfo = SPResource.GetString("OfficialFileSubmissionTargetEmpty", new object[0]);
			}
			else if ((long)rgbFile.Length >= maxFileSizeForExtensionInBytes)
			{
				officialFileResult = OfficialFileResult.FileRejected;
				strAdditionalInfo = SPResource.GetString("OfficialFileSubmissionTooBig", new object[0]);
			}
			bool flag = false;
			try
			{
				flag = web.AllowUnsafeUpdates;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					strSoapResult = new OfficialFileSoap(officialFileUrl)
					{
						Credentials = CredentialCache.DefaultCredentials,
						PreAuthenticate = true
					}.SubmitFile(rgbFile, rgofp, strRecordSeries, strSourceUrl, submitterEmail);
				});
				officialFileResult = targetHost.RunPostProcessing(strSoapResult, customProcessor, out strAdditionalInfo);
			}
			catch (WebException ex)
			{
				ULS.SendTraceTag(1714959668U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Monitorable, "OfficialFile::SubmitFile: Encountered WebException when sending file {0} to {1}: {2}", new object[] { strSourceUrl, officialFileUrl, ex.Message });
				if (ex.Status == WebExceptionStatus.ConnectFailure || ex.Status == WebExceptionStatus.NameResolutionFailure || ex.Status == WebExceptionStatus.ProtocolError)
				{
					officialFileResult = OfficialFileResult.InvalidConfiguration;
				}
				else if (ex.Status == WebExceptionStatus.Timeout)
				{
					officialFileResult = OfficialFileResult.UnknownError;
				}
				if (ex.Status == WebExceptionStatus.ProtocolError)
				{
					HttpWebResponse httpWebResponse = ex.Response as HttpWebResponse;
					if (httpWebResponse != null && (httpWebResponse.StatusCode == HttpStatusCode.NotFound || httpWebResponse.StatusCode == HttpStatusCode.Unauthorized))
					{
						officialFileResult = OfficialFileResult.NotFound;
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1714959669U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Monitorable, "OfficialFile::SubmitFile: Encountered error when sending file {0} to {1}: {2}", new object[] { strSourceUrl, officialFileUrl, ex2.Message });
				officialFileResult = OfficialFileResult.UnknownError;
			}
			finally
			{
				web.AllowUnsafeUpdates = flag;
			}
			OfficialFile.InterpretAndLogError(officialFileResult, officialFileUrl);
			return officialFileResult;
		}

		// Token: 0x0600DFC5 RID: 57285 RVA: 0x005867F4 File Offset: 0x005849F4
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
			string text = string.Empty;
			if (submissionResult == null)
			{
				return text;
			}
			XmlNode xmlNode = submissionResult.SelectSingleNode("//ResultCode");
			string text2 = xmlNode.InnerText.Trim();
			bool flag = text2.Equals("MOREINFORMATION", StringComparison.OrdinalIgnoreCase);
			if (text2.Equals("SUCCESS", StringComparison.OrdinalIgnoreCase) || flag)
			{
				bool flag2 = targetHost.Action.Equals(SPOfficialFileAction.Copy);
				SPAuditEventType spauditEventType = (flag2 ? SPAuditEventType.Copy : SPAuditEventType.Move);
				string text3 = string.Empty;
				XmlNode xmlNode2 = submissionResult.SelectSingleNode("//ResultUrl");
				if (xmlNode2 != null)
				{
					text3 = HttpUtility.HtmlDecode(xmlNode2.InnerText);
					if (flag)
					{
						text3 = OfficialFile.GetDocumentUrl(text3);
					}
				}
				text = "<Info>";
				item.Audit.WriteAuditEvent(spauditEventType, OfficialFile.GetSubmissionModeString(submissionMode, submitterEmail), string.Concat(new string[] { "<SubmitFile><DocLocation>", text3, "</DocLocation><Explanation>", targetHost.Explanation, "</Explanation></SubmitFile>" }));
				if (!flag2)
				{
					if (file.CheckOutType != SPFile.SPCheckOutType.None)
					{
						file.UndoCheckOut();
					}
					OfficialFileResult officialFileResult = OfficialFile.OfficialFilePostSubmitAction(file, targetHost, submissionMode, submitterEmail, text3);
					if (officialFileResult != OfficialFileResult.Success)
					{
						text += "<Error>" + (targetHost.Action.Equals(SPOfficialFileAction.Move) ? "MoveFailed" : "LinkFailed") + "</Error>";
					}
				}
				text = text + "<Url>" + HttpUtility.HtmlEncode(text3) + "</Url></Info>";
			}
			if (!flag)
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x0600DFC6 RID: 57286 RVA: 0x005869A4 File Offset: 0x00584BA4
		internal static OfficialFileResult ProcessSubmissionResult(XmlDocument submissionResult, out string submissionResultInfo)
		{
			submissionResultInfo = string.Empty;
			OfficialFileResult officialFileResult = OfficialFileResult.UnknownError;
			if (submissionResult == null)
			{
				return officialFileResult;
			}
			XmlNode xmlNode = submissionResult.SelectSingleNode("//ResultCode");
			string text;
			switch (text = xmlNode.InnerText.ToUpperInvariant())
			{
			case "SUCCESS":
			{
				string text2 = string.Empty;
				XmlNode xmlNode2 = submissionResult.SelectSingleNode("//ResultUrl");
				if (xmlNode2 != null)
				{
					text2 = HttpUtility.HtmlDecode(xmlNode2.InnerText);
				}
				submissionResultInfo = text2;
				officialFileResult = OfficialFileResult.Success;
				break;
			}
			case "FILEEXISTS":
				officialFileResult = OfficialFileResult.FileExists;
				break;
			case "MOREINFORMATION":
				xmlNode = submissionResult.SelectSingleNode("//ResultUrl");
				submissionResultInfo = HttpUtility.HtmlDecode(xmlNode.InnerText);
				if (submissionResultInfo != null && submissionResultInfo.Length > 0)
				{
					officialFileResult = OfficialFileResult.MoreInformation;
				}
				else
				{
					officialFileResult = OfficialFileResult.UnknownError;
				}
				break;
			case "FILEREJECTED":
				xmlNode = submissionResult.SelectSingleNode("//AdditionalInformation");
				submissionResultInfo = HttpUtility.HtmlDecode(xmlNode.InnerText);
				if (submissionResultInfo != null && submissionResultInfo.Length > 0)
				{
					officialFileResult = OfficialFileResult.FileRejected;
				}
				break;
			case "INVALIDCONFIGURATION":
				officialFileResult = OfficialFileResult.InvalidConfiguration;
				break;
			case "INVALIDROUTERCONFIGURATION":
				officialFileResult = OfficialFileResult.InvalidRouterConfiguration;
				break;
			case "NOTFOUND":
				officialFileResult = OfficialFileResult.NotFound;
				break;
			}
			return officialFileResult;
		}

		// Token: 0x0600DFC7 RID: 57287 RVA: 0x00586B18 File Offset: 0x00584D18
		private static string GetDocumentUrl(string resultUrl)
		{
			string text = resultUrl;
			if (string.IsNullOrEmpty(resultUrl))
			{
				return text;
			}
			Uri uri;
			if (!Uri.TryCreate(resultUrl, UriKind.Absolute, out uri))
			{
				return text;
			}
			string query = uri.Query;
			NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(query);
			string text2 = nameValueCollection.Get("Lnk");
			if (string.IsNullOrEmpty(text2))
			{
				nameValueCollection.Get("Fnl");
			}
			if (!string.IsNullOrEmpty(text2) && Uri.TryCreate(text2, UriKind.Absolute, out uri))
			{
				text = uri.AbsoluteUri;
			}
			return text;
		}

		// Token: 0x0600DFC8 RID: 57288 RVA: 0x00586B8B File Offset: 0x00584D8B
		internal static SPOfficialFileHost FindOfficialFileTarget(SPWebApplication app, string displayName, int index)
		{
			if (app == null || index < 0)
			{
				return null;
			}
			return OfficialFile.FindOfficialFileTarget(app.OfficialFileHosts, displayName, index);
		}

		// Token: 0x0600DFC9 RID: 57289 RVA: 0x00586BAC File Offset: 0x00584DAC
		internal static SPOfficialFileHost FindOfficialFileTarget(Collection<SPOfficialFileHost> hosts, string displayName, int index)
		{
			if (hosts == null || hosts.Count <= 0 || index < 0)
			{
				return null;
			}
			SPOfficialFileHost spofficialFileHost = null;
			int count = hosts.Count;
			if (index < count)
			{
				for (int i = 0; i < count; i++)
				{
					SPOfficialFileHost spofficialFileHost2 = hosts[i];
					if (string.Compare(spofficialFileHost2.OfficialFileName, displayName, StringComparison.OrdinalIgnoreCase) == 0 && i == index)
					{
						spofficialFileHost = spofficialFileHost2;
						break;
					}
				}
			}
			return spofficialFileHost;
		}

		// Token: 0x0600DFCA RID: 57290 RVA: 0x00586C04 File Offset: 0x00584E04
		internal static SPOfficialFileHost FindOfficialFileTarget(Collection<SPOfficialFileHost> hosts, Guid hostId)
		{
			if (hosts == null || hosts.Count <= 0 || hostId.Equals(Guid.Empty))
			{
				return null;
			}
			SPOfficialFileHost spofficialFileHost = null;
			int count = hosts.Count;
			for (int i = 0; i < count; i++)
			{
				SPOfficialFileHost spofficialFileHost2 = hosts[i];
				if (spofficialFileHost2.UniqueId == hostId)
				{
					spofficialFileHost = spofficialFileHost2;
					break;
				}
			}
			return spofficialFileHost;
		}

		// Token: 0x0600DFCB RID: 57291 RVA: 0x00586C60 File Offset: 0x00584E60
		internal static string SerializeConnections(Collection<SPOfficialFileHost> connections)
		{
			if (connections == null || connections.Count <= 0)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPOfficialFileHost spofficialFileHost in connections)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("__HOSTSEPARATOR__");
				}
				stringBuilder.Append(spofficialFileHost.SerializeHost());
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600DFCC RID: 57292 RVA: 0x00586CE4 File Offset: 0x00584EE4
		internal static Collection<SPOfficialFileHost> DeserializeConnections(string connections)
		{
			Collection<SPOfficialFileHost> collection = new Collection<SPOfficialFileHost>();
			if (string.IsNullOrEmpty(connections))
			{
				return collection;
			}
			string[] array = connections.Split(OfficialFile.ConnectionDelimiters, StringSplitOptions.RemoveEmptyEntries);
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

		// Token: 0x0600DFCD RID: 57293 RVA: 0x00586D94 File Offset: 0x00584F94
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
				OfficialFile.RunCodeAsAdmin(item, delegate(SPFile fileElevated)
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
			foreach (object obj in fields)
			{
				SPField spfield = (SPField)obj;
				string text = spfield.InternalName;
				if (!spfield.Id.Equals(SPBuiltInFieldId.CheckoutUser))
				{
					bool flag2 = spfield.Id.Equals(SPBuiltInFieldId.ContentType);
					RecordsRepositoryProperty recordsRepositoryProperty = new RecordsRepositoryProperty();
					if (bUseFieldGuid == null)
					{
						recordsRepositoryProperty.Name = text + ";#" + spfield.Id.ToString();
					}
					else
					{
						recordsRepositoryProperty.Name = ((bUseFieldGuid == true) ? spfield.Id.ToString() : text);
					}
					recordsRepositoryProperty.DisplayName = spfield.Title;
					recordsRepositoryProperty.Value = (flag2 ? item.ContentType.Name : OfficialFile.GetFieldValueAsString(item, spfield));
					ULS.SendTraceTag(963081059U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Verbose, "Serializing value for field {0} to {1}", new object[] { spfield.Title, recordsRepositoryProperty.Value });
					recordsRepositoryProperty.Type = spfield.TypeAsString;
					recordsRepositoryProperty.Other = "";
					list.Add(recordsRepositoryProperty);
				}
				hashtable.Add(text, spfield.Title);
			}
			IDictionaryEnumerator enumerator2 = item.Properties.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				string text = enumerator2.Key.ToString();
				if (!hashtable.ContainsKey(text) && !hashtable.ContainsValue(text))
				{
					Type type = enumerator2.Value.GetType();
					list.Add(new RecordsRepositoryProperty
					{
						Name = text,
						Value = enumerator2.Value.ToString(),
						Type = type.Name,
						Other = string.Empty
					});
				}
			}
			if (fHasAuditHistory)
			{
				list.Add(new RecordsRepositoryProperty
				{
					Name = OfficialFile.FileSubmissionAuditHistoryPropertyName,
					Value = string.Empty,
					Type = OfficialFile.FileSubmissionAuditHistoryPropertyType,
					Other = strAuditHistory
				});
			}
			if (flag)
			{
				string text2 = OfficialFile.OfficialFileActionAsString[(int)postOp];
				list.Add(new RecordsRepositoryProperty
				{
					Name = OfficialFile.FileSubmissionActionPropertyName,
					Value = text2,
					Type = OfficialFile.FileSubmissionCustomPropertyType,
					Other = string.Empty
				});
			}
			return list;
		}

		// Token: 0x0600DFCE RID: 57294 RVA: 0x005870F4 File Offset: 0x005852F4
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
					ULS.SendTraceTag(20979842U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Monitorable, "ArgumentException {0} possibly because look up for field {1} is corrupted. Item: {2}, Field Id {3}, Field Schema: {4}", new object[] { ex.Message, fld.Title, item.Url, fld.Id, fld.SchemaXml });
					throw;
				}
				ULS.SendTraceTag(1337315U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Monitorable, "ArgumentException {0} possibly because look up for field {1} was deleted. Field Schema: {2}", new object[] { ex.Message, fld.Title, fld.SchemaXml });
			}
			if (obj == null)
			{
				return string.Empty;
			}
			SPFieldType type = fld.Type;
			SPFieldType spfieldType = type;
			if (spfieldType == SPFieldType.DateTime)
			{
				DateTime dateTime = (DateTime)obj;
				if (dateTime.Kind != DateTimeKind.Utc)
				{
					dateTime = dateTime.ToUniversalTime();
				}
				return dateTime.ToString("r", DateTimeFormatInfo.InvariantInfo);
			}
			if (spfieldType != SPFieldType.User)
			{
				return obj.ToString();
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			SPFieldUser spfieldUser = (SPFieldUser)fld;
			if (spfieldUser.AllowMultipleValues)
			{
				SPFieldUserValueCollection spfieldUserValueCollection = (SPFieldUserValueCollection)obj;
				using (List<SPFieldUserValue>.Enumerator enumerator = spfieldUserValueCollection.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPFieldUserValue spfieldUserValue = enumerator.Current;
						if (spfieldUserValue.User != null)
						{
							if (stringBuilder.Length != 0)
							{
								stringBuilder.Append(";#");
							}
							stringBuilder.Append(spfieldUserValue.LookupId.ToString(CultureInfo.InvariantCulture));
							stringBuilder.Append(";#");
							stringBuilder.Append(spfieldUserValue.User.LoginName);
						}
					}
					goto IL_022F;
				}
			}
			string text = obj.ToString();
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			SPFieldUserValue spfieldUserValue2 = new SPFieldUserValue(item.Web, text);
			if (spfieldUserValue2.User != null)
			{
				stringBuilder.Append(spfieldUserValue2.LookupId.ToString(CultureInfo.InvariantCulture));
				stringBuilder.Append(";#");
				stringBuilder.Append(spfieldUserValue2.User.LoginName);
			}
			IL_022F:
			return stringBuilder.ToString();
		}

		// Token: 0x0600DFCF RID: 57295 RVA: 0x0058735C File Offset: 0x0058555C
		private static string InterpretAndLogError(OfficialFileResult result, string officialFileUrl)
		{
			string text = string.Empty;
			if (result != OfficialFileResult.Success && result != OfficialFileResult.MoreInformation && result != OfficialFileResult.FileCheckedOut && result != OfficialFileResult.FileRejected)
			{
				switch (result)
				{
				case OfficialFileResult.InvalidConfiguration:
					text = SPResource.GetString("SendToOfficialFileErrorInvalidConfig", new object[] { officialFileUrl });
					break;
				case OfficialFileResult.NotFound:
					text = SPResource.GetString("SendToOfficialFileErrorNotFound", new object[] { officialFileUrl });
					break;
				default:
					text = SPResource.GetString("SendToOfficialFileErrorInvalidConfig", new object[] { officialFileUrl });
					break;
				}
				ULSEvent.eventULS7022.Send(text);
			}
			return text;
		}

		// Token: 0x0600DFD0 RID: 57296 RVA: 0x005873EC File Offset: 0x005855EC
		private static OfficialFileResult OfficialFilePostSubmitAction(SPFile srcFile, SPOfficialFileHost targetHost, SPOfficialFileSubmissionMode sMode, string userName, string documentUrl)
		{
			switch (targetHost.Action)
			{
			case SPOfficialFileAction.Move:
				return OfficialFile.OfficialFilePostSubmitMoveAction(srcFile, targetHost);
			case SPOfficialFileAction.Link:
			{
				if (SPKillSwitch.IsActivated(OfficialFile.GrantACPKillSwitchId, "11/15/2017", "Grant AddAndCustomizePages permission"))
				{
					return OfficialFile.OfficialFilePostSubmitLinkAction(srcFile, targetHost, sMode, userName, documentUrl);
				}
				OfficialFileResult officialFileResult = OfficialFileResult.ReplaceLinkFailed;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddAndCustomizePages))
				{
					officialFileResult = OfficialFile.OfficialFilePostSubmitLinkAction(srcFile, targetHost, sMode, userName, documentUrl);
				}
				return officialFileResult;
			}
			default:
				return OfficialFileResult.Success;
			}
		}

		// Token: 0x0600DFD1 RID: 57297 RVA: 0x00587478 File Offset: 0x00585678
		private static OfficialFileResult OfficialFilePostSubmitMoveAction(SPFile srcFile, SPOfficialFileHost targetHost)
		{
			OfficialFileResult officialFileResult = OfficialFileResult.FileMoveFailed;
			string name = srcFile.Name;
			bool allowUnsafeUpdates = srcFile.Web.AllowUnsafeUpdates;
			try
			{
				srcFile.Web.AllowUnsafeUpdates = true;
				srcFile.Delete();
				officialFileResult = OfficialFileResult.Success;
			}
			catch (Exception ex)
			{
				if (ex is SPException)
				{
					ULS.SendTraceTag(1920626042U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. SPException {1} on post submit move action", new object[] { name, ex.Message });
				}
				else if (ex is UnauthorizedAccessException)
				{
					officialFileResult = OfficialFileResult.FileDeleteAccessDenied;
					ULS.SendTraceTag(1920626273U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Access denied exception {1} on post submit move action", new object[] { name, ex.Message });
				}
				else
				{
					ULS.SendTraceTag(1920626274U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Unknown Exception {1} on post submit move action", new object[] { name, ex.Message });
				}
				ULSEvent.eventWSS_SubmitFileMoveFailed_s.Send(ex.Message);
			}
			finally
			{
				srcFile.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			return officialFileResult;
		}

		// Token: 0x0600DFD2 RID: 57298 RVA: 0x00587598 File Offset: 0x00585798
		private static OfficialFileResult OfficialFilePostSubmitLinkAction(SPFile srcFile, SPOfficialFileHost targetHost, SPOfficialFileSubmissionMode sMode, string userName, string documentUrl)
		{
			OfficialFileResult officialFileResult = OfficialFileResult.ReplaceLinkFailed;
			string name = srcFile.Name;
			SPWeb web = srcFile.Web;
			SPList parentList = srcFile.Item.ParentList;
			int majorVersion = srcFile.MajorVersion;
			if (string.IsNullOrEmpty(documentUrl))
			{
				ULSEvent.eventULS2120.Send(targetHost.OfficialFileUrl.AbsoluteUri);
				ULS.SendTraceTag(1970102887U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Stub could not be generated for file {1} during \"move and link\" action", new object[] { name });
				return officialFileResult;
			}
			string progID = srcFile.ProgID;
			string text = Path.GetExtension(srcFile.Url).TrimStart(".".ToCharArray());
			bool allowUnsafeUpdates = web.AllowUnsafeUpdates;
			bool flag = false;
			try
			{
				string text2 = OfficialFile.GenerateStubFileContent(documentUrl, targetHost.Explanation, DateTime.Now.ToString(CultureInfo.CurrentCulture), sMode, userName);
				if (string.IsNullOrEmpty(text2))
				{
					ULS.SendTraceTag(1920626275U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Stub could not be generated for static url {1} during \"move and link\" action", new object[] { name, documentUrl });
					return officialFileResult;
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
					ULS.SendTraceTag(1920626276U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. SPException {1} on post submit version management action", new object[] { name, ex.Message });
					throw;
				}
				if (parentList.ForceCheckout && srcFile.CheckOutType == SPFile.SPCheckOutType.None)
				{
					srcFile.CheckOut();
					flag = true;
				}
				using (Stream stream = new MemoryStream(5120))
				{
					using (TextWriter textWriter = new StreamWriter(stream, Encoding.UTF8))
					{
						textWriter.Write(text2);
						textWriter.Flush();
						stream.Position = 0L;
						srcFile.SaveBinary(stream);
					}
				}
				string url = srcFile.Url;
				string text3 = Path.ChangeExtension(url, ".aspx");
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
				SPMoveOperations spmoveOperations = SPMoveOperations.None;
				try
				{
					if (flag2 && flag3)
					{
						spmoveOperations = SPMoveOperations.Overwrite;
					}
					srcFile.MoveTo(text3, spmoveOperations, false);
				}
				catch (Exception ex2)
				{
					if (flag2 && flag3)
					{
						ULS.SendTraceTag(1860951U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Could not overwrite file");
						throw;
					}
					ULS.SendTraceTag(845707366U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Verbose, "File {0} exists", new object[] { text3, ex2.Message });
					if (!flag2)
					{
						spmoveOperations = SPMoveOperations.Overwrite;
					}
					text3 = url + ".aspx";
					bool flag4 = true;
					bool flag5 = false;
					do
					{
						try
						{
							srcFile.MoveTo(text3, spmoveOperations, false);
							flag5 = false;
						}
						catch (Exception)
						{
							ULS.SendTraceTag(1860952U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "File {0} exists", new object[] { text3 });
							if (!flag2 || !flag4)
							{
								throw;
							}
							flag4 = false;
							flag5 = true;
							text3 = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", new object[]
							{
								url,
								DateTime.Now.ToString("u", CultureInfo.CurrentCulture).Replace(':', '-'),
								".aspx"
							});
						}
					}
					while (flag5);
				}
				srcFile = web.GetFile(srcFile.ServerRelativePath);
				if (srcFile == null)
				{
					ULS.SendTraceTag(845707367U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Stub file could not be refetched", new object[] { name });
					throw new FileNotFoundException(SPResource.GetString("StubFileNotFoundException", new object[0]), name);
				}
				srcFile.Item.Properties.Add("vti_LinkFile", bool.TrueString);
				srcFile.Item.AddIconAndOverlay(progID, text, "linkoverlay.gif");
				srcFile.Item.Update();
				if (flag)
				{
					srcFile.CheckIn(SPUtility.GetLocalizedString("$Resources:core,OfficialFile_SubmissionModeCheckInComment;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID), (majorVersion > 0) ? SPCheckinType.MajorCheckIn : SPCheckinType.MinorCheckIn);
					flag = false;
				}
				officialFileResult = OfficialFileResult.Success;
				ULS.SendTraceTag(1920626277U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Verbose, "File {0} was successfully submitted and then replaced with a stub", new object[] { name });
			}
			catch (Exception ex3)
			{
				officialFileResult = OfficialFileResult.ReplaceLinkFailed;
				if (ex3 is SPException)
				{
					ULS.SendTraceTag(1920626278U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. SPException {1} on post submit \"move and link\" action", new object[] { name, ex3.Message });
				}
				else if (ex3 is UnauthorizedAccessException)
				{
					officialFileResult = OfficialFileResult.FileDeleteAccessDenied;
					ULS.SendTraceTag(1920626279U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Access denied exception {1} on post submit \"move and link\" action", new object[] { name, ex3.Message });
				}
				else
				{
					ULS.SendTraceTag(1920626280U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "File {0} was successfully submitted. Unknown Exception {1} on post submit \"move and link\" action", new object[] { name, ex3.Message });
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
			return officialFileResult;
		}

		// Token: 0x0600DFD3 RID: 57299 RVA: 0x00587BC8 File Offset: 0x00585DC8
		private static string GenerateStubFileContent(string documentUrl, string moveExplanation, string moveDate, SPOfficialFileSubmissionMode submissionMode, string userName)
		{
			Uri uri = null;
			if (string.IsNullOrEmpty(documentUrl))
			{
				return string.Empty;
			}
			if (!Uri.TryCreate(documentUrl, UriKind.RelativeOrAbsolute, out uri))
			{
				ULS.SendTraceTag(1920626281U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "Incorrect Static url {0} on post submit \"move and link\" action", new object[] { documentUrl });
				return string.Empty;
			}
			string submissionModeString = OfficialFile.GetSubmissionModeString(submissionMode, userName);
			string text = "<%@ Page Language=\"C#\" MasterPageFile=\"~masterurl/default.master\" %>\r\n                            <%@ Register TagPrefix=\"wssuc\" TagName=\"InputFormSection\" src=\"~/{5}/InputFormSection.ascx\" %>\r\n                            <%@ Register TagPrefix=\"wssuc\" TagName=\"InputFormControl\" src=\"~/{5}/InputFormControl.ascx\" %>\r\n                            <%@ Register TagPrefix=\"wssuc\" TagName=\"ButtonSection\" src=\"~/{5}/ButtonSection.ascx\" %>\r\n                            <%@ Register Tagprefix=\"SharePoint\" Namespace=\"Microsoft.SharePoint.WebControls\" Assembly=\"Microsoft.SharePoint\" %>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderPageImage\" runat=\"server\">\r\n                                <img src=\"/{6}/images/blank.gif\" width=\"1\" height=\"1\" alt=\"\">\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderLeftNavBar\" runat=\"server\"/>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderPageTitle\" runat=\"server\"><SharePoint:ListProperty Property=\"Title\" runat=\"server\"/> - <SharePoint:ListItemProperty runat=\"server\"/></asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderPageTitleInTitleArea\" runat=\"server\"><SharePoint:ListProperty Property=\"LinkTitle\" runat=\"server\"/> : <SharePoint:ListItemProperty runat=\"server\"/></asp:Content>\r\n                            <asp:content contentplaceholderid=\"PlaceHolderMain\" runat=\"server\">\r\n                                <table>\r\n                                  <tr>\r\n                                    <td><img src=\"/{6}/images/{0}\" alt=\"\"/></td><td align=\"center\" valign=\"middle\"><h3 class=\"ms-standardheader\"><asp:Literal Text=\"<%$Resources:wss,OfficialFile_StubHeader%>\" runat=server/></h3></td>\r\n                                  </tr>\r\n                                </table>\r\n                                <table width=\"100%\" class=\"propertysheet\" cellspacing=\"0\" cellpadding=\"0\" border=\"0\"> \r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldLocation%>\">\r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\"><a href=\"{1}\">{1}</a></td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>\r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldReason%>\" >            \r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\">{2}</td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>\r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldMoveDate%>\" >\r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\">{3}</td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>\r\n                                    <wssuc:InputFormSection runat=\"server\"\r\n                                        Title=\"<%$Resources:wss,OfficialFile_StubFieldMoveInitiator%>\" >\r\n                                        <Template_InputFormControls>\r\n                                            <tr><td valign=\"middle\">{4}</td></tr>\r\n                                        </Template_InputFormControls>\r\n                                    </wssuc:InputFormSection>        \r\n                                </table>\r\n                            </asp:content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderTitleLeftBorder\" runat=\"server\">\r\n                            <table cellpadding=\"0\" height=\"100%\" width=\"100%\" cellspacing=\"0\">\r\n                             <tr><td class=\"ms-areaseparatorleft\"><img src=\"/{6}/images/blank.gif\" width=\"1\" height=\"1\" alt=\"\"></td></tr>\r\n                            </table>\r\n                            </asp:Content><asp:Content ContentPlaceHolderId=\"PlaceHolderBodyAreaClass\" runat=\"server\">\r\n                            <style type=\"text/css\">\r\n                            .ms-bodyareaframe {{\r\n                                padding: 8px;\r\n                                border: none;\r\n                            }}\r\n                            .ms-inputformcontrols {{\r\n                              width: 80%;\r\n                            }}\r\n                            </style>\r\n                            <SharePoint:CssRegistration Name=\"Themable/layouts.css\" runat=\"server\" />\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderBodyLeftBorder\" runat=\"server\">\r\n                            <div class='ms-areaseparatorleft'><img src=\"/{6}/images/blank.gif\" width=\"8\" height=\"100%\" alt=\"\" /></div>\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderTitleRightMargin\" runat=\"server\">\r\n                            <div class='ms-areaseparatorright'><img src=\"/{6}/images/blank.gif\" width=\"8\" height=\"100%\" alt=\"\" /></div>\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderBodyRightMargin\" runat=\"server\">\r\n                            <div class='ms-areaseparatorright'><img src=\"/{6}/images/blank.gif\" width=\"8\" height=\"100%\" alt=\"\" /></div>\r\n                            </asp:Content>\r\n                            <asp:Content ContentPlaceHolderId=\"PlaceHolderTitleAreaSeparator\" runat=\"server\"/> ";
			object[] array = new object[]
			{
				"lg_linkoverlay.png",
				SPHttpUtility.UrlPathEncode(documentUrl, true, false),
				SPHttpUtility.HtmlEncode(moveExplanation),
				moveDate,
				SPHttpUtility.HtmlEncode(submissionModeString),
				SPUtility.ContextControlTemplatesFolder,
				SPUtility.ContextLayoutsFolder
			};
			return string.Format(CultureInfo.InvariantCulture, text, array);
		}

		// Token: 0x0600DFD4 RID: 57300 RVA: 0x00587C84 File Offset: 0x00585E84
		private static string GetSubmissionModeString(SPOfficialFileSubmissionMode sMode, string userName)
		{
			switch (sMode)
			{
			case SPOfficialFileSubmissionMode.Manual:
				return string.Format(Thread.CurrentThread.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:core,OfficialFile_SubmissionModeManual;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID), new object[] { userName });
			case SPOfficialFileSubmissionMode.ExpirationPolicy:
				return SPUtility.GetLocalizedString("$Resources:core,OfficialFile_SubmissionModePolicy;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID);
			case SPOfficialFileSubmissionMode.Workflow:
				return SPUtility.GetLocalizedString("$Resources:core,OfficialFile_SubmissionModeWorkflow;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID);
			default:
				return string.Empty;
			}
		}

		// Token: 0x0600DFD5 RID: 57301 RVA: 0x00587D24 File Offset: 0x00585F24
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
				SPOfficialFileHost spofficialFileHost = webApp.OfficialFileHosts[i];
				if (spofficialFileHost.ShowOnSendToMenu)
				{
					string hostNameEntry = OfficialFile.GetHostNameEntry(spofficialFileHost);
					stringBuilder.Append(hostNameEntry);
					stringBuilder.Append("__HOSTSEPARATOR__");
				}
			}
			ICollection<SPOfficialFileHost> cachedSiteSubscriptionConnections = SubscriptionSendToConnectionsCache.GetCachedSiteSubscriptionConnections(SPSiteSubscriptionIdentifier.Default);
			if (cachedSiteSubscriptionConnections != null && cachedSiteSubscriptionConnections.Count > 0)
			{
				foreach (SPOfficialFileHost spofficialFileHost2 in cachedSiteSubscriptionConnections)
				{
					if (spofficialFileHost2.ShowOnSendToMenu)
					{
						string hostNameEntry2 = OfficialFile.GetHostNameEntry(spofficialFileHost2);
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
					foreach (SPOfficialFileHost spofficialFileHost3 in siteSubscriptionConnections)
					{
						if (spofficialFileHost3.ShowOnSendToMenu)
						{
							string hostNameEntry3 = OfficialFile.GetHostNameEntry(spofficialFileHost3);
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

		// Token: 0x0600DFD6 RID: 57302 RVA: 0x00587EC0 File Offset: 0x005860C0
		private static string GetHostNameEntry(SPOfficialFileHost officialHost)
		{
			string text = officialHost.UniqueId.ToString();
			string text2 = OfficialFile.OfficialFileActionAsString[(int)officialHost.Action];
			string text3 = officialHost.OfficialFileName.Replace(OfficialFile.AttributeListSecondaryEncodedDelimiter, OfficialFile.AttributeListSecondaryEncodedDelimiterEncoded);
			string text4 = text3.Replace(OfficialFile.AttributeListDelimiter, OfficialFile.AttributeListDelimiterEncoded);
			string[] array = new string[]
			{
				text4,
				OfficialFile.AttributeListDelimiter,
				text,
				OfficialFile.AttributeListDelimiter,
				text2
			};
			return string.Concat(array);
		}

		// Token: 0x0600DFD7 RID: 57303 RVA: 0x00587FF0 File Offset: 0x005861F0
		internal static void RunCodeAsAdmin(SPListItem item, OfficialFile.CodeToRunAsAdmin codeToRun)
		{
			OfficialFile.<>c__DisplayClassf CS$<>8__locals1 = new OfficialFile.<>c__DisplayClassf();
			CS$<>8__locals1.codeToRun = codeToRun;
			if (item == null)
			{
				throw new ArgumentNullException("web");
			}
			if (CS$<>8__locals1.codeToRun == null)
			{
				throw new ArgumentNullException("codeToRun");
			}
			SPFile spfile = null;
			try
			{
				spfile = item.File;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(963802216U, ULSCat.msoulscat_WSS_OfficialFile, ULSTraceLevel.Unexpected, "Cannot retrieve audit information. Item {0} has no associated file object, {1}", new object[] { item.Url, ex });
			}
			if (spfile == null)
			{
				return;
			}
			CS$<>8__locals1.web = item.Web;
			if (CS$<>8__locals1.web.Site.RootWeb.CurrentUser.IsSiteAdmin)
			{
				CS$<>8__locals1.codeToRun(spfile);
				return;
			}
			SPResourcePath strFilePath = SPUrlUtility.CombineUrl(CS$<>8__locals1.web.ServerRelativePath, item.Path);
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using (SPSite spsite = new SPSite(CS$<>8__locals1.web.Site.ID))
				{
					using (SPWeb spweb = spsite.OpenWeb(CS$<>8__locals1.web.ID))
					{
						SPFile file = spweb.GetFile(strFilePath);
						CS$<>8__locals1.codeToRun(file);
					}
				}
			});
		}

		// Token: 0x04008CA3 RID: 36003
		internal const string OverwriteFileLinkWebPropertyKey = "OverwriteFileLink";

		// Token: 0x04008CA4 RID: 36004
		internal const string OfficialFileLinkOverlay = "linkoverlay.gif";

		// Token: 0x04008CA5 RID: 36005
		internal const string LgOfficialFileLinkOverlay = "lg_linkoverlay.png";

		// Token: 0x04008CA6 RID: 36006
		internal const string CopyAction = "Copy";

		// Token: 0x04008CA7 RID: 36007
		internal const string MoveAction = "Move";

		// Token: 0x04008CA8 RID: 36008
		internal const string LinkAction = "Link";

		// Token: 0x04008CA9 RID: 36009
		internal const string StubLinkExtension = ".aspx";

		// Token: 0x04008CAA RID: 36010
		internal const string StubPropertyKey = "vti_LinkFile";

		// Token: 0x04008CAB RID: 36011
		internal const string strTenantConnectionsPropertyKey = "vti_OfficialFileHosts";

		// Token: 0x04008CAC RID: 36012
		internal const string strTenantConnectionsPropertyKey1 = "vti_OfficialFileHosts1";

		// Token: 0x04008CAD RID: 36013
		internal const string strTenantConnectionsPropertyKey2 = "vti_OfficialFileHosts2";

		// Token: 0x04008CAE RID: 36014
		internal const string strTenantConnectionsPropertyKey3 = "vti_OfficialFileHosts3";

		// Token: 0x04008CAF RID: 36015
		internal const string strTenantConnectionsPropertyKey4 = "vti_OfficialFileHosts4";

		// Token: 0x04008CB0 RID: 36016
		internal const string strTenantConnectionsPropertyKey5 = "vti_OfficialFileHosts5";

		// Token: 0x04008CB1 RID: 36017
		private const string LinkUrlParam = "Lnk";

		// Token: 0x04008CB2 RID: 36018
		private const string FinalUrlParam = "Fnl";

		// Token: 0x04008CB3 RID: 36019
		internal const string HOSTSEPARATOR = "__HOSTSEPARATOR__";

		// Token: 0x04008CB4 RID: 36020
		internal const string MoveFailedID = "MoveFailed";

		// Token: 0x04008CB5 RID: 36021
		internal const string LinkFailedID = "LinkFailed";

		// Token: 0x04008CB6 RID: 36022
		private const string fileSubmissionCustomPropertyKey = "OfficialFileCustomType";

		// Token: 0x04008CB7 RID: 36023
		private const string fileSubmissionHostAction = "OfficialFileAction";

		// Token: 0x04008CB8 RID: 36024
		private const string fileSubmissionAuditHistoryNameKey = "AuditHistory";

		// Token: 0x04008CB9 RID: 36025
		private const string fileSubmissionAuditHistoryTypeKey = "Xml";

		// Token: 0x04008CBA RID: 36026
		private const string FieldNameIdDelimiter = ";#";

		// Token: 0x04008CBB RID: 36027
		internal static string[] OfficialFileActionAsString = new string[] { "Copy", "Move", "Link" };

		// Token: 0x04008CBC RID: 36028
		private static List<string> officialFileHostProperties;

		// Token: 0x04008CBD RID: 36029
		internal static readonly string AttributeListDelimiter = ",";

		// Token: 0x04008CBE RID: 36030
		internal static readonly string AttributeListDelimiterEncoded = "%2c";

		// Token: 0x04008CBF RID: 36031
		internal static readonly string AttributeListSecondaryEncodedDelimiter = "%";

		// Token: 0x04008CC0 RID: 36032
		internal static readonly string AttributeListSecondaryEncodedDelimiterEncoded = "%25";

		// Token: 0x04008CC1 RID: 36033
		private static object staticSyncRoot = new object();

		// Token: 0x04008CC2 RID: 36034
		internal static readonly string[] ConnectionDelimiters = new string[] { "__HOSTSEPARATOR__" };

		// Token: 0x04008CC3 RID: 36035
		private static readonly Guid GrantACPKillSwitchId = new Guid("BA37F390-EB31-45F8-8B3B-8DAB36F0BD6F");

		// Token: 0x02001551 RID: 5457
		// (Invoke) Token: 0x0600DFDB RID: 57307
		internal delegate void CodeToRunAsAdmin(SPFile elevatedFile);
	}
}
