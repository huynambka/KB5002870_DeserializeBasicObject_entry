using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.Ceres.ContentEngine.ContentPush.Encryption;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration.ContentPush;
using Microsoft.Office.Server.Search.Administration.ContentPush.Wrappers;
using Microsoft.Office.Server.Search.ContentPush;
using Microsoft.Office.Server.Search.SpAclParser;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Client.Search.ContentPush;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.AzureSearchService;

[ClassInterface(ClassInterfaceType.None)]
[ComVisible(true)]
[Guid("0FF1CE16-0042-0000-0000-000000000000")]
[ProgId("OSearch16.AzureServiceProxy")]
internal class AzureServiceProxy : MarshalByRefObject, IAzureServiceProxy
{
	private const int m_maxErrorMessageLength = 200;

	private const string m_apiVersion = "v1.0";

	private static string m_testId;

	private static readonly Guid SNAP_AzureServiceProxy = new Guid("65D16C67-A0C4-43AA-B862-50E0D0CAD4F4");

	private static readonly Guid UseCopiedCredentialCodeKillSwitch = new Guid("ae037bbd-44cd-4d4f-a085-9e6f11757400");

	private static readonly Guid SetAuthMethodHeaderKillSwitch = new Guid("624a5014-db70-42e1-b5a9-519d97da1988");

	private static string BuildVersion = (((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null) ? SPFarm.Local.BuildVersion.ToString() : string.Empty);

	private static IEnumerable<X509Certificate2> m_EncryptionCerts = null;

	private static object m_EncryptionCertsLock = new object();

	private static string m_AzureServiceLocation = null;

	private static object m_AzureServiceLocationLock = new object();

	private static object m_ContentFarmIdLock = new object();

	private static string m_ContentFarmId = string.Empty;

	public ulong SubmitDocuments(string azureServiceLocation, string authRealm, string SPOServiceTenantID, string SearchContentService_ContentFarmId, string portalURL, string testId, string farmLabel, string encryptionCert, bool allowUnencryptedSubmit, sSubmitDocument[] documents, out sDocumentResult[] results, out sAzureRequestInfo RequestInfo)
	{
		results = new sDocumentResult[documents.Length];
		RequestInfo = default(sAzureRequestInfo);
		try
		{
			if (m_EncryptionCerts == null)
			{
				if (!string.IsNullOrEmpty(encryptionCert))
				{
					lock (m_EncryptionCertsLock)
					{
						if (m_EncryptionCerts == null)
						{
							byte[] rawData = Convert.FromBase64String(encryptionCert);
							List<X509Certificate2> list = new List<X509Certificate2>(1);
							X509Certificate2 x509Certificate = new X509Certificate2();
							x509Certificate.Import(rawData);
							list.Add(x509Certificate);
							m_EncryptionCerts = list;
						}
					}
				}
				else if (!string.IsNullOrEmpty(portalURL) && !string.IsNullOrEmpty(authRealm))
				{
					lock (m_EncryptionCertsLock)
					{
						if (m_EncryptionCerts == null)
						{
							m_EncryptionCerts = GetCerts(portalURL, authRealm);
						}
					}
				}
				else if (!string.IsNullOrEmpty(farmLabel))
				{
					lock (m_EncryptionCertsLock)
					{
						if (m_EncryptionCerts == null)
						{
							X509KeyStoreFactory keyStoreFactory = new X509KeyStoreFactory(StoreLocation.LocalMachine);
							CertificateReader certificateReader = new CertificateReader(keyStoreFactory);
							IList<X509Certificate2> rawCertificatesForFarm = certificateReader.GetRawCertificatesForFarm(farmLabel);
							if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Verbose))
							{
								ULS.SendTraceTag(7419733u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Verbose, "AzureServiceProxy::SubmitDocuments: Found {0} certificate(s) for farm {1}", rawCertificatesForFarm.Count, farmLabel);
							}
							if (rawCertificatesForFarm.Count > 0)
							{
								m_EncryptionCerts = rawCertificatesForFarm;
							}
							else
							{
								ULS.SendTraceTag(7619913u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "No encryption certificates found for farm label {0} in local cert store", farmLabel);
							}
						}
					}
				}
				else if (!allowUnencryptedSubmit)
				{
					ULS.SendTraceTag(7619914u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::SubmitDocuments: No encryption certificates found and unecrypted submit is not allowed");
					throw new AzureException("Neither cert server nor farm label configured, unable to retrieve encryption certificates, cannot submit documents to Azure (unecrypted submit is not allowed)");
				}
			}
			return SubmitDocumentsInternal(azureServiceLocation, authRealm, SPOServiceTenantID, SearchContentService_ContentFarmId, portalURL, testId, farmLabel, m_EncryptionCerts, allowUnencryptedSubmit, enableSearchContentServiceAPI: false, documents, ref results, ref RequestInfo);
		}
		catch (Exception ex)
		{
			return HandleException(ex, ref RequestInfo);
		}
	}

	public ulong SubmitDocumentsWithoutEncryption(string azureServiceLocation, string authRealm, string SPOServiceTenantID, string SearchContentService_ContentFarmId, string portalURL, string testId, string farmLabel, bool enableSearchContentServiceAPI, sSubmitDocument[] documents, out sDocumentResult[] results, out sAzureRequestInfo RequestInfo)
	{
		results = new sDocumentResult[documents.Length];
		RequestInfo = default(sAzureRequestInfo);
		try
		{
			return SubmitDocumentsInternal(azureServiceLocation, authRealm, SPOServiceTenantID, SearchContentService_ContentFarmId, portalURL, testId, farmLabel, null, allowUnencryptedSubmit: true, enableSearchContentServiceAPI, documents, ref results, ref RequestInfo);
		}
		catch (Exception ex)
		{
			return HandleException(ex, ref RequestInfo);
		}
	}

	private ulong SubmitDocumentsInternal(string azureServiceLocation, string authRealm, string SPOServiceTenantID, string SearchContentService_ContentFarmId, string portalURL, string testId, string farmLabel, IEnumerable<X509Certificate2> encryptionCerts, bool allowUnencryptedSubmit, bool enableSearchContentServiceAPI, sSubmitDocument[] documents, ref sDocumentResult[] results, ref sAzureRequestInfo RequestInfo)
	{
		m_testId = testId;
		try
		{
			if (encryptionCerts == null && !allowUnencryptedSubmit)
			{
				throw new AzureException("The param encryptionCerts is not set, cannot submit documents to Azure (unecrypted submit is not allowed)");
			}
			object obj = default(object);
			if (string.IsNullOrEmpty(m_AzureServiceLocation))
			{
				if (!string.IsNullOrEmpty(azureServiceLocation))
				{
					bool lockTaken = false;
					try
					{
						Monitor.Enter(obj = m_AzureServiceLocationLock, ref lockTaken);
						if (m_AzureServiceLocation == null)
						{
							if (azureServiceLocation[azureServiceLocation.Length - 1] == '/')
							{
								azureServiceLocation = azureServiceLocation.Substring(0, azureServiceLocation.Length - 1);
							}
							m_AzureServiceLocation = azureServiceLocation;
						}
					}
					finally
					{
						if (lockTaken)
						{
							Monitor.Exit(obj);
						}
					}
				}
				else
				{
					if (string.IsNullOrEmpty(portalURL) || string.IsNullOrEmpty(authRealm))
					{
						throw new AzureException("AzureServiceLocation is not set and AzurePlugin was not able to get it from configuration server");
					}
					bool lockTaken2 = false;
					try
					{
						Monitor.Enter(obj = m_AzureServiceLocationLock, ref lockTaken2);
						if (string.IsNullOrEmpty(m_AzureServiceLocation))
						{
							GetAzureTenantInfo(portalURL, authRealm, out m_AzureServiceLocation, "EndpointAddress");
						}
					}
					finally
					{
						if (lockTaken2)
						{
							Monitor.Exit(obj);
						}
					}
				}
			}
			if (string.IsNullOrEmpty(m_ContentFarmId))
			{
				if (!string.IsNullOrEmpty(SearchContentService_ContentFarmId))
				{
					bool lockTaken3 = false;
					try
					{
						Monitor.Enter(obj = m_ContentFarmIdLock, ref lockTaken3);
						if (string.IsNullOrEmpty(m_ContentFarmId))
						{
							m_ContentFarmId = SearchContentService_ContentFarmId;
						}
					}
					finally
					{
						if (lockTaken3)
						{
							Monitor.Exit(obj);
						}
					}
				}
				else if (!string.IsNullOrEmpty(portalURL) && !string.IsNullOrEmpty(authRealm))
				{
					bool lockTaken4 = false;
					try
					{
						Monitor.Enter(obj = m_ContentFarmIdLock, ref lockTaken4);
						if (string.IsNullOrEmpty(m_ContentFarmId))
						{
							GetAzureTenantInfo(portalURL, authRealm, out m_ContentFarmId, "ServiceProperties");
						}
					}
					finally
					{
						if (lockTaken4)
						{
							Monitor.Exit(obj);
						}
					}
				}
			}
			string farmOwnerIdentity = SearchContentServiceClientHelper.GetFarmOwnerIdentity();
			Uri uri = new Uri(m_AzureServiceLocation);
			string host = uri.Host;
			MultipartContent multipartContent = new MultipartContent("mixed");
			List<StringContent> list = new List<StringContent>();
			List<uint> list2 = new List<uint>();
			bool flag = false;
			MultipartContent multipartContent2 = new MultipartContent("mixed");
			int num = 0;
			for (num = 0; num < documents.Length; num++)
			{
				string text = documents[num].TenantID;
				if (text[0] == '{' && text[text.Length - 1] == '}')
				{
					text = text.Substring(1, text.Length - 2);
				}
				string sPOIndexTypeName = documents[num].SPOIndexTypeName;
				string oldSPOIndexTypeName = documents[num].OldSPOIndexTypeName;
				string oldSCSClientID = documents[num].OldSCSClientID;
				string correlationID = documents[num].CorrelationID;
				string text2 = string.Empty;
				string text3;
				string text5;
				if (!string.IsNullOrEmpty(documents[num].UpdateGroup))
				{
					text3 = documents[num].DocIDString;
					string text4 = (documents[num].IsExternalContent ? "E" : "I");
					if (documents[num].UpdateGroup == "graph")
					{
						text4 = "G";
					}
					text5 = string.Format(CultureInfo.InvariantCulture, "/{0}/{1}/index/{2}/{3}/{4}", "v1.0", text, text4, sPOIndexTypeName, text3);
				}
				else
				{
					using (SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider())
					{
						byte[] array = sHA256CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(documents[num].DocIDString));
						text3 = BitConverter.ToString(array).Replace("-", string.Empty).ToLower();
					}
					results[num].SCSClientID = text3;
					text5 = string.Format(CultureInfo.InvariantCulture, "/{0}/{1}/index/{2}/{3}", "v1.0", text, sPOIndexTypeName, text3);
					if (!string.IsNullOrEmpty(oldSPOIndexTypeName))
					{
						text2 = (string.IsNullOrEmpty(oldSCSClientID) ? string.Format(CultureInfo.InvariantCulture, "/{0}/{1}/index/{2}/{3}", "v1.0", text, oldSPOIndexTypeName, text3) : string.Format(CultureInfo.InvariantCulture, "/{0}/{1}/index/{2}/{3}", "v1.0", text, oldSPOIndexTypeName, oldSCSClientID));
					}
					else if (!string.IsNullOrEmpty(oldSCSClientID) && oldSCSClientID != text3)
					{
						text2 = string.Format(CultureInfo.InvariantCulture, "/{0}/{1}/index/{2}/{3}", "v1.0", text, sPOIndexTypeName, oldSCSClientID);
					}
				}
				string text6 = m_AzureServiceLocation + text5;
				string text7 = string.Empty;
				if (!string.IsNullOrEmpty(text2))
				{
					text7 = m_AzureServiceLocation + text2;
					ULS.SendTraceTag(18901132u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Verbose, "AzureServiceProxy::SubmitDocuments: submitting document : {0}, fullUri : {1}, sending delete for fullUri : {2}", documents[num].DocID, text6, text7);
				}
				ULS.SendTraceTag(9250398u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Verbose, "AzureServiceProxy::SubmitDocuments: submitting document : {0}, DocIDString : {1}, operation : {2}, fullUri : {3}", documents[num].DocID, documents[num].DocIDString, documents[num].Operation, text6);
				if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.VerboseEx) || documents[num].IsDocumentTraceEnabled)
				{
					string text8 = string.Empty;
					int num2 = 0;
					if (!string.IsNullOrEmpty(documents[num].CrawlProperties))
					{
						num2 = documents[num].CrawlProperties.Length;
						if (documents[num].CrawlProperties.Contains("spacl"))
						{
							try
							{
								string text9 = documents[num].CrawlProperties.Split(new string[1] { "spacl" }, StringSplitOptions.None)[1];
								text9 = text9.Split(new string[1] { "\"}" }, StringSplitOptions.None)[0];
								text9 = text9.Substring(text9.LastIndexOf('"') + 1);
								if (!string.IsNullOrEmpty(text9))
								{
									text8 = DecodeSpAcl.GetTransformedSpAcl(Convert.FromBase64String(text9));
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(7975878u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::SubmitDocuments: submitting document: Parsing SpAcl. " + ex.Message);
							}
						}
					}
					int num3 = ((documents[num].ParsedContent != null) ? documents[num].ParsedContent.Length : 0);
					ULS.SendTraceTag(7651720u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::SubmitDocuments: submitting document : {0}, DocIDString : {1}, operation : {2}, fullUri : {3}, crawled properties length : {4}, SPAcl parsed information: {5}, parsed content length: {6}", documents[num].DocID, documents[num].DocIDString, documents[num].Operation, text6, num2, text8, num3);
					TraceDocumentProperties(documents[num].CrawlProperties, string.Format(CultureInfo.InvariantCulture, "AzureServiceProxy::SubmitDocuments: submitting document: {0}, SCSClientID : {1}, crawl properties : ", new object[2]
					{
						documents[num].DocID,
						text3
					}));
				}
				Guid result = Guid.Empty;
				if (Guid.TryParse(correlationID, out result) && result != Guid.Empty)
				{
					ULS.CorrelationStart(result);
				}
				ULS.SendTraceTag(18957516u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Medium, "AzureServiceProxy::SubmitDocuments: DocID : {0}, DocIDString : {1}, Operation : {2}, Correlation : {3}, resourceUri : {4}", documents[num].DocID, documents[num].DocIDString, documents[num].Operation, correlationID, text5);
				if (!string.IsNullOrEmpty(text7))
				{
					ULS.SendTraceTag(23364868u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Medium, "AzureServiceProxy::SubmitDocuments sending delete for id change : DocID : {0}, DocIDString : {1}, Operation : {2}, Correlation : {3}, fullUri : {4}", documents[num].DocID, documents[num].DocIDString, AzureOperationType.OperationDelete, correlationID, text7);
				}
				if (result != Guid.Empty)
				{
					ULS.CorrelationEnd();
				}
				if (documents[num].IsDocumentContentTraceEnabled)
				{
					TraceDocumentProperties(documents[num].ParsedContent, string.Format(CultureInfo.InvariantCulture, "AzureServiceProxy::SubmitDocuments: submitting document : {0}, Parsed Content : ", new object[1] { documents[num].DocID }));
				}
				if (documents[num].Operation == 0 || documents[num].Operation == 2)
				{
					string value = "PUT ";
					if (documents[num].Operation == 2)
					{
						value = "PATCH ";
					}
					StringBuilder stringBuilder = new StringBuilder(documents[num].ParsedContent);
					if (stringBuilder.Length > 0)
					{
						stringBuilder[stringBuilder.Length - 1] = ',';
					}
					else
					{
						stringBuilder.Append("{");
					}
					stringBuilder.Append(documents[num].CrawlProperties);
					stringBuilder.Append("}");
					string text10 = stringBuilder.ToString();
					if (encryptionCerts != null)
					{
						text10 = string.Format(CultureInfo.InvariantCulture, "\"{0}\"", new object[1] { Encryptor.EncryptString(text10, encryptionCerts) });
					}
					StringBuilder stringBuilder2 = new StringBuilder(256);
					stringBuilder2.Append(value).Append(text5).Append(" HTTP/1.1\r\n");
					stringBuilder2.Append("Host: ").Append(host).Append("\r\n");
					stringBuilder2.Append("Content-Type: application/json; charset=utf-8\r\n");
					stringBuilder2.Append("X-Priority: ").Append(documents[num].Priority.ToString()).Append("\r\n");
					stringBuilder2.Append("X-Crawler-Id: ").Append(documents[num].DocID.ToString()).Append("\r\n");
					if (!string.IsNullOrEmpty(testId))
					{
						stringBuilder2.Append("X-Test-Id: ").Append(testId).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(correlationID))
					{
						stringBuilder2.Append("X-Correlation-Id: ").Append(correlationID).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(m_ContentFarmId))
					{
						stringBuilder2.Append("X-Farm-Label: ").Append(m_ContentFarmId).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(farmOwnerIdentity))
					{
						stringBuilder2.Append("X-Queue-Owner: ").Append(farmOwnerIdentity).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(documents[num].SiteCollectionID))
					{
						stringBuilder2.Append("X-Site-Collection-Id: ").Append(documents[num].SiteCollectionID).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(documents[num].WebID))
					{
						stringBuilder2.Append("X-Web-Id: ").Append(documents[num].WebID).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(documents[num].ListID))
					{
						stringBuilder2.Append("X-List-Id: ").Append(documents[num].ListID).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(documents[num].UniqueID))
					{
						stringBuilder2.Append("X-Unique-Id: ").Append(documents[num].UniqueID).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(documents[num].UserProfileID))
					{
						stringBuilder2.Append("X-User-Profile-Guid: ").Append(documents[num].UserProfileID).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(documents[num].SubmitDateTime) && DateTime.TryParse(documents[num].SubmitDateTime, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var result2))
					{
						stringBuilder2.Append("X-Submit-Time: ").Append(result2.Ticks.ToString()).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(documents[num].ChangeTime) && DateTime.TryParse(documents[num].ChangeTime, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal, out var result3))
					{
						stringBuilder2.Append("X-Change-Time: ").Append(result3.Ticks.ToString()).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(documents[num].LastModifiedDateTime) && DateTime.TryParse(documents[num].LastModifiedDateTime, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out var result4))
					{
						stringBuilder2.Append("X-Last-Modified: ").Append(result4.ToUniversalTime().Ticks.ToString()).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(documents[num].UpdateGroup))
					{
						stringBuilder2.Append("X-UpdateGroup: ").Append(documents[num].UpdateGroup).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(documents[num].GroupID))
					{
						stringBuilder2.Append("X-Group-Id: ").Append(documents[num].GroupID).Append("\r\n");
					}
					stringBuilder2.Append("X-NoIndex: ").Append(documents[num].NoIndex.ToString()).Append("\r\n");
					stringBuilder2.Append("X-OldNoIndex: ").Append(documents[num].OldNoIndex.ToString()).Append("\r\n");
					if (!SPKillSwitch.IsActivated(SetAuthMethodHeaderKillSwitch, "12/12/2017", "SNAP_Crawler_AuthMethodHeaderKillSwitch"))
					{
						if (SPOServiceTenantID != null && SPOServiceTenantID.EndsWith("evo", StringComparison.InvariantCultureIgnoreCase))
						{
							stringBuilder2.Append("X-SCS-ForceAuth: evo\r\n");
						}
						else
						{
							stringBuilder2.Append("X-SCS-ForceAuth: acs\r\n");
						}
					}
					if (!SPKillSwitch.IsActivated(SNAP_AzureServiceProxy, "2018-01-24", "SNAP_AzureServiceProxy_KillSwitch"))
					{
						AddMNTenantInfoToHeader(stringBuilder2, documents[num].TenantID, documents[num].GeoLocation);
					}
					stringBuilder2.Append("\r\n");
					stringBuilder2.Append(text10);
					StringContent stringContent = new StringContent(stringBuilder2.ToString(), Encoding.UTF8, "application/http");
					stringContent.Headers.ContentType.Parameters.Add(new NameValueHeaderValue("msgtype", "request"));
					multipartContent.Add(stringContent);
					if (flag)
					{
						StringContent stringContent2 = new StringContent(stringBuilder2.ToString(), Encoding.UTF8, "application/http");
						stringContent2.Headers.ContentType.Parameters.Add(new NameValueHeaderValue("msgtype", "request"));
						multipartContent2.Add(stringContent2);
					}
					if (string.IsNullOrEmpty(text7))
					{
						continue;
					}
					StringBuilder stringBuilder3 = new StringBuilder(256);
					stringBuilder3.Append("DELETE ").Append(text2).Append(" HTTP/1.1\r\n");
					stringBuilder3.Append("Host: ").Append(host).Append("\r\n");
					stringBuilder3.Append("Content-Type: application/json; charset=utf-8\r\n");
					stringBuilder3.Append("X-Crawler-Id: ").Append(documents[num].DocID.ToString()).Append("\r\n");
					stringBuilder3.Append("X-DeleteFromIndexOnly: true").Append("\r\n");
					if (!string.IsNullOrEmpty(testId))
					{
						stringBuilder3.Append("X-Test-Id: ").Append(testId).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(m_ContentFarmId))
					{
						stringBuilder3.Append("X-Farm-Label: ").Append(m_ContentFarmId).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(farmOwnerIdentity))
					{
						stringBuilder3.Append("X-Queue-Owner: ").Append(farmOwnerIdentity).Append("\r\n");
					}
					if (!SPKillSwitch.IsActivated(SNAP_AzureServiceProxy, "2018-01-24", "SNAP_AzureServiceProxy_KillSwitch"))
					{
						AddMNTenantInfoToHeader(stringBuilder3, documents[num].TenantID, documents[num].GeoLocation);
					}
					if (!SPKillSwitch.IsActivated(SetAuthMethodHeaderKillSwitch, "12/12/2017", "SNAP_Crawler_AuthMethodHeaderKillSwitch"))
					{
						if (SPOServiceTenantID != null && SPOServiceTenantID.EndsWith("evo", StringComparison.InvariantCultureIgnoreCase))
						{
							stringBuilder3.Append("X-SCS-ForceAuth: evo\r\n");
						}
						else
						{
							stringBuilder3.Append("X-SCS-ForceAuth: acs\r\n");
						}
					}
					stringBuilder3.Append("\r\n");
					StringContent stringContent3 = new StringContent(stringBuilder3.ToString(), Encoding.UTF8, "application/http");
					stringContent3.Headers.ContentType.Parameters.Add(new NameValueHeaderValue("msgtype", "request"));
					list.Add(stringContent3);
					list2.Add(documents[num].DocID);
					continue;
				}
				if (documents[num].Operation == 1)
				{
					StringBuilder stringBuilder4 = new StringBuilder(256);
					stringBuilder4.Append("DELETE ").Append(text5).Append(" HTTP/1.1\r\n");
					stringBuilder4.Append("Host: ").Append(host).Append("\r\n");
					stringBuilder4.Append("Content-Type: application/json; charset=utf-8\r\n");
					stringBuilder4.Append("X-Priority: ").Append(documents[num].Priority.ToString()).Append("\r\n");
					stringBuilder4.Append("X-Crawler-Id: ").Append(documents[num].DocID.ToString()).Append("\r\n");
					if (!string.IsNullOrEmpty(testId))
					{
						stringBuilder4.Append("X-Test-Id: ").Append(testId).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(m_ContentFarmId))
					{
						stringBuilder4.Append("X-Farm-Label: ").Append(m_ContentFarmId).Append("\r\n");
					}
					if (!string.IsNullOrEmpty(farmOwnerIdentity))
					{
						stringBuilder4.Append("X-Queue-Owner: ").Append(farmOwnerIdentity).Append("\r\n");
					}
					if (!SPKillSwitch.IsActivated(SNAP_AzureServiceProxy, "2018-01-24", "SNAP_AzureServiceProxy_KillSwitch"))
					{
						AddMNTenantInfoToHeader(stringBuilder4, documents[num].TenantID, documents[num].GeoLocation);
					}
					if (!SPKillSwitch.IsActivated(SetAuthMethodHeaderKillSwitch, "12/12/2017", "SNAP_Crawler_AuthMethodHeaderKillSwitch"))
					{
						if (SPOServiceTenantID != null && SPOServiceTenantID.EndsWith("evo", StringComparison.InvariantCultureIgnoreCase))
						{
							stringBuilder4.Append("X-SCS-ForceAuth: evo\r\n");
						}
						else
						{
							stringBuilder4.Append("X-SCS-ForceAuth: acs\r\n");
						}
					}
					stringBuilder4.Append("\r\n");
					StringContent stringContent4 = new StringContent(stringBuilder4.ToString(), Encoding.UTF8, "application/http");
					stringContent4.Headers.ContentType.Parameters.Add(new NameValueHeaderValue("msgtype", "request"));
					multipartContent.Add(stringContent4);
					if (flag)
					{
						StringContent stringContent5 = new StringContent(stringBuilder4.ToString(), Encoding.UTF8, "application/http");
						stringContent5.Headers.ContentType.Parameters.Add(new NameValueHeaderValue("msgtype", "request"));
						multipartContent2.Add(stringContent5);
					}
					continue;
				}
				ULS.SendTraceTag(5849296u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::SubmitDocuments: unknown operation {0}", documents[num].Operation);
				throw new AzureException("Unknown operation");
			}
			if (flag)
			{
				string result5 = multipartContent2.ReadAsStringAsync().Result;
				string path = string.Empty;
				for (int i = 0; i < 10000; i++)
				{
					path = $"d:\\JSONFiles\\batch_{i}.txt";
					if (!File.Exists(path))
					{
						break;
					}
				}
				File.AppendAllText(path, "\n\nBATCH\n" + result5);
			}
			if (list.Count > 0)
			{
				foreach (StringContent item in list)
				{
					multipartContent.Add(item);
				}
			}
			List<HttpMessageAux> list3 = null;
			string requestUri = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/batch", new object[2] { m_AzureServiceLocation, "v1.0" });
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, requestUri);
			httpRequestMessage.Content = multipartContent;
			HttpRequestMessage httpRequestMessage2 = httpRequestMessage;
			httpRequestMessage2.Headers.Add("User-Agent", $"SP2019/{BuildVersion}");
			if (!string.IsNullOrEmpty(testId))
			{
				httpRequestMessage2.Headers.Add("X-Test-Id", testId);
			}
			if (!string.IsNullOrEmpty(m_ContentFarmId))
			{
				httpRequestMessage2.Headers.Add("X-Farm-Label", m_ContentFarmId);
			}
			if (!string.IsNullOrEmpty(farmOwnerIdentity))
			{
				httpRequestMessage2.Headers.Add("X-Queue-Owner", farmOwnerIdentity);
			}
			if (!SPKillSwitch.IsActivated(SetAuthMethodHeaderKillSwitch, "12/12/2017", "SNAP_Crawler_AuthMethodHeaderKillSwitch"))
			{
				if (SPOServiceTenantID != null && SPOServiceTenantID.EndsWith("evo", StringComparison.InvariantCultureIgnoreCase))
				{
					httpRequestMessage2.Headers.Add("X-SCS-ForceAuth", "evo");
				}
				else
				{
					httpRequestMessage2.Headers.Add("X-SCS-ForceAuth", "acs");
				}
			}
			if (enableSearchContentServiceAPI)
			{
				httpRequestMessage2.Headers.Add("X-HybridClientId", "SearchContentServiceAPI");
			}
			if (string.IsNullOrEmpty(authRealm))
			{
				httpRequestMessage2.Headers.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes("crawler:crawler")));
				using HttpClient client = new HttpClient();
				list3 = SubmitDocumentsRequest(client, httpRequestMessage2, documents.Length, list.Count);
			}
			else
			{
				httpRequestMessage2.Headers.Add("X-RequestTenantId", authRealm);
				HttpClientHandler httpClientHandler = new HttpClientHandler();
				httpClientHandler.Credentials = GetCredentials(authRealm, SPOServiceTenantID);
				httpClientHandler.AllowAutoRedirect = true;
				httpClientHandler.PreAuthenticate = true;
				using HttpClientHandler handler = httpClientHandler;
				using HttpClient client2 = new HttpClient(handler);
				list3 = SubmitDocumentsRequest(client2, httpRequestMessage2, documents.Length, list.Count);
			}
			num = 0;
			foreach (HttpMessageAux item2 in list3)
			{
				if (item2.statusCode == HttpStatusCode.Accepted)
				{
					if (num >= documents.Length)
					{
						ULS.SendTraceTag(18901133u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Medium, "AzureServiceProxy::SubmitDocuments: successfully submitted remove to fix SPOIndexTypeName change for DocID {0}", list2[num - documents.Length]);
					}
					else
					{
						DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(AzureSubmitResult));
						byte[] bytes = Encoding.UTF8.GetBytes(item2.content);
						MemoryStream stream = new MemoryStream(bytes);
						AzureSubmitResult azureSubmitResult = dataContractJsonSerializer.ReadObject(stream) as AzureSubmitResult;
						results[num].OperationID = azureSubmitResult.status;
						results[num].DocErrorID = 0u;
						ULS.SendTraceTag(9250399u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Medium, "AzureServiceProxy::SubmitDocuments: successfully submitted : {0}, DocIDString : {1}, operationID : {2}", documents[num].DocID, documents[num].DocIDString, results[num].OperationID);
					}
				}
				else if (item2.statusCode == HttpStatusCode.OK && documents[num].Operation == 1)
				{
					if (num >= documents.Length)
					{
						ULS.SendTraceTag(18901134u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Medium, "AzureServiceProxy::SubmitDocuments: received HttpStatusCode.OK for delete to fix SPOIndexTypeName change for DocID {0}", list2[num - documents.Length]);
					}
					else
					{
						results[num].OperationID = string.Empty;
						results[num].DocErrorID = 2147749337u;
						ULS.SendTraceTag(9250400u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Medium, "AzureServiceProxy::SubmitDocuments: received HttpStatusCode.OK for delete : {0}, DocIDString : {1}", documents[num].DocID, documents[num].DocIDString);
					}
				}
				else
				{
					if (item2.statusCode == (HttpStatusCode)429)
					{
						if (num >= documents.Length)
						{
							throw new AzureException(HttpStatusCodeToHRESULT(item2.statusCode), $"Throttling error while submitting remove to fix SPOIndexTypeName change for DocID : {list2[num - documents.Length]}");
						}
						throw new AzureException(HttpStatusCodeToHRESULT(item2.statusCode), $"Throttling error while submitting document : {documents[num].DocID.ToString()}");
					}
					if (num >= documents.Length)
					{
						if (item2.statusCode == HttpStatusCode.NotFound)
						{
							ULS.SendTraceTag(18901135u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::SubmitDocuments: submit of remove to fix SPOIndexTypeName change for DocID {0} failed with NotFound - reporting success", list2[num - documents.Length]);
						}
						else
						{
							ULS.SendTraceTag(18901136u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::SubmitDocuments: submit of remove to fix SPOIndexTypeName change for DocID {0} failed with {1}", list2[num - documents.Length], item2.statusCode);
						}
					}
					else
					{
						if (documents[num].Operation != 1 || item2.statusCode != HttpStatusCode.NotFound)
						{
							int num4 = ((documents[num].ParsedContent != null) ? documents[num].ParsedContent.Length : 0);
							int num5 = ((!string.IsNullOrEmpty(documents[num].CrawlProperties)) ? documents[num].CrawlProperties.Length : 0);
							ULS.SendTraceTag(6317836u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::SubmitDocuments: submit failed for the document: {0}, HTTP status: {1}, Message : {2}, parsed content length: {3}, number of documents in batch: {4}, document correlation id: {5}, document crawled properties length: {6}", documents[num].DocID, item2.statusCode, item2.content, num4, documents.Length, documents[num].CorrelationID, num5);
						}
						results[num].OperationID = string.Empty;
						results[num].DocErrorID = HttpStatusCodeToHRESULT(item2.statusCode);
						ULS.SendTraceTag(9250401u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.Verbose, "AzureServiceProxy::SubmitDocuments: submit returned : {0}, docid : {1} DocIDString : {2}", item2.statusCode, documents[num].DocID, documents[num].DocIDString);
					}
				}
				num++;
			}
		}
		catch (Exception ex2)
		{
			return HandleException(ex2, ref RequestInfo);
		}
		return 0uL;
	}

	private void TraceDocumentProperties(string content, string message, int maxLength = 20000)
	{
		try
		{
			if (!string.IsNullOrEmpty(content))
			{
				int num = 1;
				int num2 = 0;
				while (num2 < content.Length)
				{
					ULS.SendTraceTag(8708629u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "{0} Part {1}: {2}", new object[3]
					{
						message,
						num,
						content.Substring(num2, Math.Min(maxLength, content.Length - num2))
					}));
					num2 += maxLength;
					num++;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8708630u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::SplitContentByLength Error: {0}", ex.Message);
		}
	}

	private List<HttpMessageAux> SubmitDocumentsRequest(HttpClient client, HttpRequestMessage batchRequest, int numDocs, int numRemoves_SPOIndexTypeName)
	{
		client.Timeout = new TimeSpan(0, 0, 180);
		DateTime utcNow = DateTime.UtcNow;
		HttpResponseMessage result = client.SendAsync(batchRequest).Result;
		string result2 = result.Content.ReadAsStringAsync().Result;
		if (!result.IsSuccessStatusCode)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.VerboseEx))
			{
				ULS.SendTraceTag(7386178u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.VerboseEx, "AzureServiceProxy::SubmitDocuments: submit failed : response : {0}", result2);
			}
			string text = ParseErrorMessage(result2);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(6411460u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::SubmitDocuments: submit failed : status code {0}, submit duration {1}, response {2} ", result.StatusCode, (DateTime.UtcNow - utcNow).TotalSeconds, result2);
				throw new AzureException(HttpStatusCodeToHRESULT(result.StatusCode), result.ReasonPhrase);
			}
			ULS.SendTraceTag(6411461u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::SubmitDocuments: submit failed : status code {0}, submit duration {1}, parsed error {2}", result.StatusCode, (DateTime.UtcNow - utcNow).TotalSeconds, text);
			throw new AzureException(HttpStatusCodeToHRESULT(result.StatusCode), result.ReasonPhrase + " : " + text);
		}
		List<HttpMessageAux> httpMessages = GetHttpMessages(result2);
		if (httpMessages.Count != numDocs + numRemoves_SPOIndexTypeName)
		{
			ULS.SendTraceTag(6104731u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::SubmitDocuments: submit failed : number of messages in batch != numExpectedResponses");
			throw new AzureException("Parameter mismatch error");
		}
		return httpMessages;
	}

	public ulong GetDocumentsStatus(string authRealm, string SPOServiceTenantID, string[] operationsURLs, out sStatusResult[] results, out sAzureRequestInfo RequestInfo)
	{
		RequestInfo = default(sAzureRequestInfo);
		results = new sStatusResult[operationsURLs.Length];
		try
		{
			Uri uri = new Uri(m_AzureServiceLocation);
			string host = uri.Host;
			MultipartContent multipartContent = new MultipartContent("mixed");
			int num = 0;
			for (num = 0; num < operationsURLs.Length; num++)
			{
				string text = Uri.UnescapeDataString(operationsURLs[num]);
				int num2 = text.IndexOf(host);
				StringBuilder stringBuilder = new StringBuilder(256);
				stringBuilder.Append("GET ").Append(text.Substring(num2 + host.Length, text.Length - (num2 + host.Length))).Append(" HTTP/1.1\r\n");
				stringBuilder.Append("Host: ").Append(host).Append("\r\n");
				stringBuilder.Append("Content-Type: application/json; charset=utf-8\r\n");
				if (!string.IsNullOrEmpty(m_testId))
				{
					stringBuilder.Append("X-Test-Id: ").Append(m_testId).Append("\r\n");
				}
				if (!string.IsNullOrEmpty(m_ContentFarmId))
				{
					stringBuilder.Append("X-Farm-Label: ").Append(m_ContentFarmId).Append("\r\n");
				}
				stringBuilder.Append("\r\n");
				StringContent stringContent = new StringContent(stringBuilder.ToString(), Encoding.UTF8, "application/http");
				stringContent.Headers.ContentType.Parameters.Add(new NameValueHeaderValue("msgtype", "request"));
				multipartContent.Add(stringContent);
			}
			string requestUri = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/batch", new object[2] { m_AzureServiceLocation, "v1.0" });
			HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Post, requestUri);
			httpRequestMessage.Content = multipartContent;
			HttpRequestMessage httpRequestMessage2 = httpRequestMessage;
			httpRequestMessage2.Headers.Add("User-Agent", $"SP2019/{BuildVersion}");
			if (!string.IsNullOrEmpty(m_testId))
			{
				httpRequestMessage2.Headers.Add("X-Test-Id", m_testId);
			}
			if (!string.IsNullOrEmpty(m_ContentFarmId))
			{
				httpRequestMessage2.Headers.Add("X-Farm-Label", m_ContentFarmId);
			}
			List<HttpMessageAux> list = null;
			if (string.IsNullOrEmpty(authRealm))
			{
				httpRequestMessage2.Headers.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes("crawler:crawler")));
				using HttpClient client = new HttpClient();
				list = CheckStatusRequest(client, httpRequestMessage2, operationsURLs.Length);
			}
			else
			{
				httpRequestMessage2.Headers.Add("X-RequestTenantId", authRealm);
				HttpClientHandler httpClientHandler = new HttpClientHandler();
				httpClientHandler.Credentials = GetCredentials(authRealm, SPOServiceTenantID);
				httpClientHandler.AllowAutoRedirect = true;
				httpClientHandler.PreAuthenticate = true;
				using HttpClientHandler handler = httpClientHandler;
				using HttpClient client2 = new HttpClient(handler);
				list = CheckStatusRequest(client2, httpRequestMessage2, operationsURLs.Length);
			}
			num = 0;
			foreach (HttpMessageAux item in list)
			{
				if (item.statusCode == HttpStatusCode.OK)
				{
					DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(AzureMetadata));
					byte[] bytes = Encoding.UTF8.GetBytes(item.content);
					MemoryStream stream = new MemoryStream(bytes);
					AzureMetadata azureMetadata = dataContractJsonSerializer.ReadObject(stream) as AzureMetadata;
					if (azureMetadata.status == "Processing")
					{
						results[num].Status = 1u;
					}
					else if (azureMetadata.status == "Indexed")
					{
						results[num].Status = 2u;
					}
					else if (azureMetadata.status == "Failed")
					{
						results[num].Status = 3u;
						if (azureMetadata.error.message.Length > 200)
						{
							results[num].ErrorMessage = azureMetadata.error.message.Substring(0, 200);
						}
						else
						{
							results[num].ErrorMessage = azureMetadata.error.message;
						}
					}
					else
					{
						ULS.SendTraceTag(6037923u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetDocumentsStatus: Unknown status {0} returned for url {1}", azureMetadata.status, operationsURLs[num]);
						results[num].Status = 0u;
					}
				}
				else if (item.statusCode == HttpStatusCode.NotFound)
				{
					ULS.SendTraceTag(7651721u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetDocumentsStatus: Error StatusCode HttpStatusCode.NotFound returned for url {0}. Marking document as lost", operationsURLs[num]);
					results[num].Status = 0u;
				}
				else if (item.statusCode == (HttpStatusCode)429)
				{
					ULS.SendTraceTag(7999840u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetDocumentsStatus: Error StatusCode {0} (throttling) returned for url {1}", item.statusCode, operationsURLs[num]);
					results[num].Status = 5u;
				}
				else
				{
					ULS.SendTraceTag(6317837u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetDocumentsStatus: Error StatusCode {0} returned for url {1}", item.statusCode, operationsURLs[num]);
					results[num].Status = 4u;
				}
				num++;
			}
		}
		catch (Exception ex)
		{
			return HandleException(ex, ref RequestInfo);
		}
		return 0uL;
	}

	private List<HttpMessageAux> CheckStatusRequest(HttpClient client, HttpRequestMessage batchRequest, int numDocs)
	{
		client.Timeout = new TimeSpan(0, 0, 180);
		HttpResponseMessage result = client.SendAsync(batchRequest).Result;
		if (!result.IsSuccessStatusCode)
		{
			ULSTraceLevel level = ULSTraceLevel.High;
			if (result.StatusCode == (HttpStatusCode)429)
			{
				level = ULSTraceLevel.VerboseEx;
			}
			ULS.SendTraceTag(6411462u, ULSCat.msoulscat_SEARCH_AzurePI, level, "AzureServiceProxy::GetDocumentsStatus: submit failed : status code {0}", result.StatusCode);
			throw new AzureException(HttpStatusCodeToHRESULT(result.StatusCode), "Check Status Error");
		}
		string result2 = result.Content.ReadAsStringAsync().Result;
		List<HttpMessageAux> httpMessages = GetHttpMessages(result2);
		if (httpMessages.Count != numDocs)
		{
			ULS.SendTraceTag(6375193u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetDocumentsStatus: submit failed : number of messages in batch != operationsURLs.Length");
			throw new AzureException("Parameter mismatch error");
		}
		return httpMessages;
	}

	private bool IsInvalidCodePoint(string str, int pos)
	{
		if (!IsNonCharacterCodePoint(str[pos]) && (!char.IsHighSurrogate(str[pos]) || (pos != str.Length - 1 && char.IsLowSurrogate(str[pos + 1]))))
		{
			if (char.IsLowSurrogate(str[pos]))
			{
				if (pos != 0)
				{
					return !char.IsHighSurrogate(str[pos - 1]);
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private bool IsNonCharacterCodePoint(char c)
	{
		if (c != '\uffff' && c != '\ufffe')
		{
			if (c >= '\ufdd0')
			{
				return c <= '\ufdef';
			}
			return false;
		}
		return true;
	}

	private string ParseErrorMessage(string stringResult)
	{
		string text = "\"exceptionMessage\":\"";
		int num = stringResult.IndexOf(text);
		if (num == -1)
		{
			return string.Empty;
		}
		num += text.Length;
		int num2 = stringResult.IndexOf("\"", num);
		if (num2 == -1)
		{
			return string.Empty;
		}
		return stringResult.Substring(num, num2 - num);
	}

	private ICredentials GetCredentials(string realm, string SPOServiceTenantID)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		CodeToRunElevated val = null;
		CodeToRunElevated val2 = null;
		if (!SPKillSwitch.IsActivated(UseCopiedCredentialCodeKillSwitch, "12/12/2017", "SNAP_Crawler_CopiedGetCredentialsKillSwitch"))
		{
			return SearchContentServiceClientHelper.GetCredentials(realm, SPOServiceTenantID);
		}
		ICredentials credentials = null;
		if ("systemtenant".Equals(SPOServiceTenantID, StringComparison.OrdinalIgnoreCase))
		{
			SPServiceContextScope val3 = new SPServiceContextScope(SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, new SPSiteSubscriptionIdentifier(SPSiteSubscriptionIdentifier.op_Implicit(SPSiteSubscriptionIdentifier.Default))));
			try
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						credentials = (ICredentials)SPOAuth2BearerCredentials.Create(SPIdentityContext.SystemTenant, (string)null, realm);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
		}
		else
		{
			Guid result;
			SPSiteSubscriptionIdentifier val4 = ((string.IsNullOrEmpty(SPOServiceTenantID) || !Guid.TryParse(SPOServiceTenantID, out result)) ? new SPSiteSubscriptionIdentifier(SPSiteSubscriptionIdentifier.op_Implicit(SPSiteSubscriptionIdentifier.Default)) : new SPSiteSubscriptionIdentifier(result));
			SPServiceContext context = SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, val4);
			SPServiceContextScope val5 = new SPServiceContextScope(context);
			try
			{
				if (val2 == null)
				{
					val2 = (CodeToRunElevated)delegate
					{
						credentials = (ICredentials)SPOAuth2BearerCredentials.Create((string)null, realm);
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val2);
			}
			finally
			{
				((IDisposable)val5)?.Dispose();
			}
		}
		return credentials;
	}

	private IEnumerable<X509Certificate2> GetCerts(string portalURL, string realm)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		try
		{
			ClientContext appClientContext = GetAppClientContext(portalURL, realm);
			try
			{
				CertificateService val = new CertificateService((ClientRuntimeContext)(object)appClientContext);
				IEnumerable<byte[]> source = val.ValidContentEncryptionCertificates();
				((ClientRuntimeContext)appClientContext).ExecuteQuery();
				IList<byte[]> list = source.ToList();
				if (list.Count == 0)
				{
					ULS.SendTraceTag(7619915u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "No encryption certificates returned from cert server {0} for realm {1}, documents will be send unencrypted (if unecrypted submit is allowed)", portalURL, realm);
					return null;
				}
				List<X509Certificate2> list2 = new List<X509Certificate2>(list.Count);
				foreach (byte[] item in list)
				{
					X509Certificate2 x509Certificate = new X509Certificate2();
					x509Certificate.Import(item);
					list2.Add(x509Certificate);
				}
				return list2;
			}
			finally
			{
				((IDisposable)appClientContext)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6848585u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetCerts caught AggregateException: {0} ", ex.Message);
		}
		ULS.SendTraceTag(7619916u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetCerts: Failed to get encryption certificates from cert server {0} for realm {1}, documents will be send unencrypted (if unecrypted submit is allowed)", portalURL, realm);
		return null;
	}

	private void GetAzureTenantInfo(string portalURL, string realm, out string returnPropertyValue, string propertyName)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		returnPropertyValue = string.Empty;
		try
		{
			ClientContext appClientContext = GetAppClientContext(portalURL, realm);
			try
			{
				PushTenantManager val = new PushTenantManager((ClientRuntimeContext)(object)appClientContext);
				PushTenantServiceInfo pushServiceInfo = val.GetPushServiceInfo();
				((ClientObject)pushServiceInfo).Retrieve(new string[1] { propertyName });
				((ClientRuntimeContext)appClientContext).ExecuteQuery();
				if (propertyName.Equals("EndpointAddress"))
				{
					Uri uri = new Uri(pushServiceInfo.EndpointAddress);
					returnPropertyValue = uri.AbsoluteUri;
					if (!string.IsNullOrEmpty(returnPropertyValue) && returnPropertyValue[returnPropertyValue.Length - 1] == '/')
					{
						returnPropertyValue = returnPropertyValue.Substring(0, returnPropertyValue.Length - 1);
					}
				}
				if (propertyName.Equals("ServiceProperties") && pushServiceInfo.ServiceProperties != null && pushServiceInfo.ServiceProperties.Keys != null && pushServiceInfo.ServiceProperties.Keys.Contains("SearchContentService_ContentFarmId"))
				{
					returnPropertyValue = (string)pushServiceInfo.ServiceProperties["SearchContentService_ContentFarmId"];
				}
			}
			finally
			{
				((IDisposable)appClientContext)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8197520u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetAzureTenantInfo caught AggregateException: {0}, unable to get {1}, submit is blocked ", ex.Message, propertyName);
			throw new AzureException("AzurePlugin was not able to get Tenant Info from configuration server");
		}
	}

	public ClientContext GetAppClientContext(string siteUrl, string realm)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		SPServiceContext val = SPServiceContext.Current ?? SPServiceContext.GetContext(SPServiceApplicationProxyGroup.Default, SPSiteSubscriptionIdentifier.Default);
		SPServiceContextScope val2 = new SPServiceContextScope(val);
		try
		{
			ClientContext val3 = new ClientContext(siteUrl);
			ICredentials credentials = null;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				credentials = (ICredentials)SPOAuth2BearerCredentials.Create((string)null, realm);
			});
			((ClientRuntimeContext)val3).Credentials = credentials;
			val3.FormDigestHandlingEnabled = false;
			((ClientRuntimeContext)val3).ExecutingWebRequest += delegate(object sndr, WebRequestEventArgs request)
			{
				request.WebRequestExecutor.RequestHeaders.Add(HttpRequestHeader.Authorization, "Bearer");
				request.WebRequestExecutor.WebRequest.PreAuthenticate = true;
			};
			return val3;
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	public ulong ConvertBLOB2String(byte[] blob, out string output, out sAzureRequestInfo RequestInfo)
	{
		output = string.Empty;
		RequestInfo = default(sAzureRequestInfo);
		try
		{
			output = Convert.ToBase64String(blob);
		}
		catch (Exception ex)
		{
			return HandleException(ex, ref RequestInfo);
		}
		return 0uL;
	}

	public ulong SerializeString(string input, out string output, out sAzureRequestInfo RequestInfo)
	{
		output = string.Empty;
		RequestInfo = default(sAzureRequestInfo);
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			output = javaScriptSerializer.Serialize(input);
		}
		catch (Exception ex)
		{
			return HandleException(ex, ref RequestInfo);
		}
		return 0uL;
	}

	private uint HttpStatusCodeToHRESULT(HttpStatusCode statusCode)
	{
		switch (statusCode)
		{
		case HttpStatusCode.MovedPermanently:
		case HttpStatusCode.Found:
			return 2147749327u;
		case HttpStatusCode.Unauthorized:
		case HttpStatusCode.Forbidden:
			return 2147749333u;
		case HttpStatusCode.BadRequest:
			return 2147749335u;
		case HttpStatusCode.Conflict:
			return 2147749336u;
		case HttpStatusCode.NotFound:
			return 2147749337u;
		case HttpStatusCode.RequestTimeout:
			return 2147749338u;
		case HttpStatusCode.InternalServerError:
			return 2147749327u;
		case (HttpStatusCode)429:
			return 2147749329u;
		case HttpStatusCode.ServiceUnavailable:
			return 2147749342u;
		default:
			return 2147749327u;
		}
	}

	private ulong HandleException(Exception ex, ref sAzureRequestInfo RequestInfo)
	{
		uint num = 0u;
		if (ex is AzureException)
		{
			RequestInfo.ErrorDescription = "AzureException " + ex.Message;
			AzureException ex2 = (AzureException)ex;
			num = ex2.ExceptionCode;
		}
		if (ex != null)
		{
			ULSTraceLevel level = ULSTraceLevel.High;
			if (num == 429)
			{
				level = ULSTraceLevel.VerboseEx;
			}
			ULS.SendTraceTag(6317838u, ULSCat.msoulscat_SEARCH_AzurePI, level, "AzureServiceProxy caught Exception: *** {0} ***", ex.ToString());
		}
		if (ex is AzureException)
		{
			return num;
		}
		if (ex is AggregateException)
		{
			StringBuilder completeMessage = new StringBuilder();
			Exception innerException = GetInnerException(ex, 0, ref completeMessage);
			ULS.SendTraceTag(6411463u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy caught AggregateException: *** {0} ***", completeMessage);
			if (!(innerException is WebException))
			{
				RequestInfo.ErrorDescription = "AggregateException " + completeMessage;
				return (ulong)innerException.HResult;
			}
			ex = innerException;
		}
		if (ex is WebException)
		{
			WebException ex3 = (WebException)ex;
			RequestInfo.ErrorDescription = "WebException: " + ex3.Status.ToString() + "; " + ex3.Message;
			switch (ex3.Status)
			{
			case WebExceptionStatus.ProtocolError:
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)ex3.Response;
				RequestInfo.ErrorDescription = "WebException : HttpStatusCode " + httpWebResponse.StatusCode.ToString() + "; " + ex3.Message;
				return HttpStatusCodeToHRESULT(httpWebResponse.StatusCode);
			}
			case WebExceptionStatus.Timeout:
				return 2147749338uL;
			case WebExceptionStatus.NameResolutionFailure:
				return 2147749339uL;
			case WebExceptionStatus.ConnectFailure:
				return 2147749340uL;
			case WebExceptionStatus.RequestCanceled:
				return 2147749340uL;
			default:
				return 2147749327uL;
			}
		}
		RequestInfo.ErrorDescription = "Unknown Error " + ex.Message;
		return 2147749327uL;
	}

	private Exception GetInnerException(Exception ex, int level, ref StringBuilder completeMessage)
	{
		completeMessage.Append("  (" + level + ") " + ex.Message);
		if (ex.InnerException == null || level == 5)
		{
			return ex;
		}
		return GetInnerException(ex.InnerException, level + 1, ref completeMessage);
	}

	private static List<HttpMessageAux> GetHttpMessages(string input)
	{
		int num = 38;
		List<HttpMessageAux> list = new List<HttpMessageAux>();
		if (input.Length < num)
		{
			return list;
		}
		string text = input.Substring(0, num);
		int num2 = num;
		while (num2 < input.Length)
		{
			int num3 = input.IndexOf(text, num2);
			if (num3 == -1)
			{
				break;
			}
			string text2 = input.Substring(num2, num3 - num2);
			HttpMessageAux httpMessageAux = new HttpMessageAux();
			httpMessageAux.statusCode = GetHttpStatusCode(text2);
			if (httpMessageAux.statusCode == HttpStatusCode.OK || httpMessageAux.statusCode == HttpStatusCode.Accepted)
			{
				int num4 = text2.IndexOf("{");
				httpMessageAux.content = text2.Substring(num4, text2.Length - num4 - 1);
			}
			list.Add(httpMessageAux);
			num2 = num3 + text.Length;
		}
		return list;
	}

	private static HttpStatusCode GetHttpStatusCode(string input)
	{
		int num = input.IndexOf("HTTP/1.1 200");
		if (num != -1)
		{
			return HttpStatusCode.OK;
		}
		int num2 = input.IndexOf("HTTP/1.1 201");
		if (num2 != -1)
		{
			return HttpStatusCode.Created;
		}
		int num3 = input.IndexOf("HTTP/1.1 202");
		if (num3 != -1)
		{
			return HttpStatusCode.Accepted;
		}
		int num4 = input.IndexOf("HTTP/1.1 401");
		if (num4 != -1)
		{
			return HttpStatusCode.Unauthorized;
		}
		int num5 = input.IndexOf("HTTP/1.1 403");
		if (num5 != -1)
		{
			return HttpStatusCode.Forbidden;
		}
		int num6 = input.IndexOf("HTTP/1.1 404");
		if (num6 != -1)
		{
			return HttpStatusCode.NotFound;
		}
		int num7 = input.IndexOf("HTTP/1.1 406");
		if (num7 != -1)
		{
			return HttpStatusCode.NotAcceptable;
		}
		int num8 = input.IndexOf("HTTP/1.1 408");
		if (num8 != -1)
		{
			return HttpStatusCode.RequestTimeout;
		}
		int num9 = input.IndexOf("HTTP/1.1 500");
		if (num9 != -1)
		{
			return HttpStatusCode.InternalServerError;
		}
		int num10 = input.IndexOf("HTTP/1.1 429");
		if (num10 != -1)
		{
			return (HttpStatusCode)429;
		}
		int num11 = input.IndexOf("HTTP/1.1 413");
		if (num11 != -1)
		{
			return HttpStatusCode.RequestEntityTooLarge;
		}
		ULS.SendTraceTag(6375194u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetHttpStatusCode: Unknown HttpStatusCode : {0}", input);
		return HttpStatusCode.Unused;
	}

	public ulong FileTimeToDateTime(long fileTime, out string dateTime, out sAzureRequestInfo RequestInfo)
	{
		dateTime = string.Empty;
		RequestInfo = default(sAzureRequestInfo);
		try
		{
			dateTime = DateTime.FromFileTime(fileTime).ToString("yyyy-MM-ddTHH:mm:sszzz", DateTimeFormatInfo.InvariantInfo);
		}
		catch (Exception ex)
		{
			return HandleException(ex, ref RequestInfo);
		}
		return 0uL;
	}

	public ulong CheckString(string input, out bool isCorrect)
	{
		isCorrect = true;
		for (int i = 0; i < input.Length; i++)
		{
			if (IsInvalidCodePoint(input, i))
			{
				isCorrect = false;
				break;
			}
		}
		return 0uL;
	}

	public ulong GetStatus(string portalURL, string tenantID, string authRealm, string SPOIndexTypeName, string accessURL, out bool bSearchable, out bool bIndexing)
	{
		string text;
		using (SHA256CryptoServiceProvider sHA256CryptoServiceProvider = new SHA256CryptoServiceProvider())
		{
			byte[] array = sHA256CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes(accessURL));
			text = BitConverter.ToString(array).Replace("-", string.Empty).ToLower();
		}
		string requestUri = string.Format(CultureInfo.InvariantCulture, "/{0}/{1}/index/{2}/{3}", "v1.0", tenantID, SPOIndexTypeName, text);
		GetAzureTenantInfo(portalURL, authRealm, out var returnPropertyValue, "EndpointAddress");
		GetAzureTenantInfo(portalURL, authRealm, out var returnPropertyValue2, "ServiceProperties");
		string text2 = string.Empty;
		if (string.IsNullOrEmpty(authRealm))
		{
			using HttpClient httpClient = new HttpClient();
			httpClient.Timeout = new TimeSpan(0, 0, 180);
			httpClient.BaseAddress = new Uri(returnPropertyValue);
			httpClient.DefaultRequestHeaders.Accept.Clear();
			httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
			httpClient.DefaultRequestHeaders.UserAgent.Clear();
			httpClient.DefaultRequestHeaders.UserAgent.ParseAdd($"SP2019/{BuildVersion}");
			if (!string.IsNullOrEmpty(returnPropertyValue2))
			{
				httpClient.DefaultRequestHeaders.Add("X-Farm-Label", returnPropertyValue2);
			}
			httpClient.DefaultRequestHeaders.Add("Authorization", "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes("crawler:crawler")));
			HttpResponseMessage result = httpClient.GetAsync(requestUri).Result;
			if (result.IsSuccessStatusCode)
			{
				text2 = result.Content.ReadAsStringAsync().Result;
			}
			else
			{
				ULS.SendTraceTag(18911841u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetStatus: failed with error : {0}", result.IsSuccessStatusCode);
			}
		}
		else
		{
			HttpClientHandler httpClientHandler = new HttpClientHandler();
			httpClientHandler.Credentials = GetCredentials(authRealm, string.Empty);
			httpClientHandler.AllowAutoRedirect = true;
			httpClientHandler.PreAuthenticate = true;
			using HttpClientHandler handler = httpClientHandler;
			using HttpClient httpClient2 = new HttpClient(handler);
			httpClient2.Timeout = new TimeSpan(0, 0, 180);
			httpClient2.BaseAddress = new Uri(returnPropertyValue);
			httpClient2.DefaultRequestHeaders.Accept.Clear();
			httpClient2.DefaultRequestHeaders.Add("Accept", "application/json");
			httpClient2.DefaultRequestHeaders.UserAgent.Clear();
			httpClient2.DefaultRequestHeaders.UserAgent.ParseAdd($"SP2019/{BuildVersion}");
			if (!string.IsNullOrEmpty(returnPropertyValue2))
			{
				httpClient2.DefaultRequestHeaders.Add("X-Farm-Label", returnPropertyValue2);
			}
			httpClient2.DefaultRequestHeaders.Add("X-RequestTenantId", authRealm);
			HttpResponseMessage result2 = httpClient2.GetAsync(requestUri).Result;
			if (result2.IsSuccessStatusCode)
			{
				text2 = result2.Content.ReadAsStringAsync().Result;
				ULS.SendTraceTag(18911842u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetStatus: returned : {0}", result2.Content.ReadAsStringAsync().Result);
			}
			else
			{
				ULS.SendTraceTag(18911843u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetStatus: failed with error : {0}", result2.IsSuccessStatusCode);
			}
		}
		bSearchable = false;
		bIndexing = false;
		if (!string.IsNullOrEmpty(text2))
		{
			ULS.SendTraceTag(18911872u, ULSCat.msoulscat_SEARCH_AzurePI, ULSTraceLevel.High, "AzureServiceProxy::GetStatus: returned : {0}", text2);
			int num = 0;
			for (int num2 = text2.IndexOf(',', num); num2 != -1; num2 = text2.IndexOf(',', num))
			{
				string text3 = text2.Substring(num, num2 - num);
				if (text3.IndexOf("searchable") != -1)
				{
					bSearchable = GetBool(text3);
				}
				else if (text3.IndexOf("indexing") != -1)
				{
					bIndexing = GetBool(text3);
				}
				num = num2 + 1;
			}
			return 0uL;
		}
		throw new AzureException("GetStatus service returned empty message");
	}

	private bool GetBool(string str)
	{
		if (str.IndexOf("true") != -1)
		{
			return true;
		}
		if (str.IndexOf("false") != -1)
		{
			return false;
		}
		throw new AzureException("GetStatus service returned property in wrong format : " + str);
	}

	private void AddMNTenantInfoToHeader(StringBuilder submitString, string strTenantID, string strGeoLocation)
	{
		submitString.Append("X-TenantInstanceId: ").Append(GetTenantInstanceID(strTenantID)).Append("\r\n");
		submitString.Append("X-GeoLocation: ").Append(strGeoLocation).Append("\r\n");
	}

	private static string GetTenantInstanceID(string strTenantID)
	{
		return string.Empty;
	}
}
