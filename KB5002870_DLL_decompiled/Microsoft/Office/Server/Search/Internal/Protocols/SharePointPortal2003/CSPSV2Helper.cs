using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Security;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Protocols.SPSCrawl;
using Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePointPortal2003;

[ComVisible(true)]
[Guid("0FF1CE16-0015-0000-0000-000000000000")]
[ProgId("OSearch16.CSPSV2Helper")]
internal class CSPSV2Helper : MarshalByRefObject, ISPSV2Helper, IReportRepositoryTime
{
	private class TaxonomyTerm
	{
		private const string taxonomySplitChar = ";#";

		private const string taxonomySubSplitChar = "|";

		private const char splitChar = '|';

		private const char subSplitChar = ':';

		private const int PropertyStoreCharLimit = 4000;

		internal string ColumnInternalName = string.Empty;

		internal string ColumnDisplayName = string.Empty;

		internal string Label = string.Empty;

		internal Guid StoreID = Guid.Empty;

		internal Guid TermsetID = Guid.Empty;

		internal Guid TermID = Guid.Empty;

		internal Guid[] ParentPathIDs;

		internal string IndexablePropertyURI => "ows_taxId_" + ColumnInternalName;

		private TaxonomyTerm()
		{
		}

		public static TaxonomyTerm Parse(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				ULS.SendTraceTag(4072341u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Medium, "Not valid TaxonomyTerm because string is null or empty.");
				return null;
			}
			ULS.SendTraceTag(4072340u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Parsing for TaxonomyTerm from string '{0}'", s);
			string[] array = s.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
			if (array == null || array.Length != 6)
			{
				ULS.SendTraceTag(4072342u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Medium, "Not valid TaxonomyTerm because string does not have 6 segments. String: {0}", s);
				return null;
			}
			ULSTraceLevel level = ULSTraceLevel.Verbose;
			Guid guid = new Guid("a53af988-06ce-4be0-9ca3-0557b2d4a7ea");
			if (!SPKillSwitch.IsActivated(guid, "03/13/2017", "Sets ULS level to high for errors in people taxonomy parsing"))
			{
				level = ULSTraceLevel.High;
			}
			TaxonomyTerm taxonomyTerm = new TaxonomyTerm();
			taxonomyTerm.ColumnInternalName = array[0];
			taxonomyTerm.ColumnInternalName = taxonomyTerm.ColumnInternalName.Replace("_", "u").Replace("-", "h");
			taxonomyTerm.ColumnDisplayName = array[1];
			taxonomyTerm.Label = array[5];
			taxonomyTerm.StoreID = ParseGuid(array[2]);
			if (taxonomyTerm.StoreID == Guid.Empty)
			{
				ULS.SendTraceTag(4072343u, ULSCat.msoulscat_SEARCH_PHMatrix, level, "Not valid TaxonomyTerm because StoreID is not a valid GUID. String: {0}", s);
				return null;
			}
			taxonomyTerm.TermsetID = ParseGuid(array[3]);
			if (taxonomyTerm.TermsetID == Guid.Empty)
			{
				ULS.SendTraceTag(4072344u, ULSCat.msoulscat_SEARCH_PHMatrix, level, "Not valid TaxonomyTerm because TermsetID is not a valid GUID.  String: {0}", s);
				return null;
			}
			string[] array2 = array[4].Split(new char[1] { ':' }, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length < 1)
			{
				ULS.SendTraceTag(4072345u, ULSCat.msoulscat_SEARCH_PHMatrix, level, "Not valid TaxonomyTerm because TermID is missing. String: {0}", s);
				return null;
			}
			int num = array2.Length - 1;
			taxonomyTerm.ParentPathIDs = new Guid[num];
			taxonomyTerm.TermID = ParseGuid(array2[num]);
			if (taxonomyTerm.TermID == Guid.Empty)
			{
				ULS.SendTraceTag(4072346u, ULSCat.msoulscat_SEARCH_PHMatrix, level, "Not valid TaxonomyTerm because TermID is not a valid GUID.  String: {0}", s);
				return null;
			}
			for (int i = 0; i < num; i++)
			{
				Guid guid2 = ParseGuid(array2[i]);
				if (taxonomyTerm.TermID == Guid.Empty)
				{
					ULS.SendTraceTag(4072347u, ULSCat.msoulscat_SEARCH_PHMatrix, level, "Not valid TaxonomyTerm because at least one PatID is not a valid GUID. String: {0}", s);
					return null;
				}
				taxonomyTerm.ParentPathIDs[i] = guid2;
			}
			return taxonomyTerm;
		}

		private static string CompressGuid(Guid id)
		{
			return Convert.ToBase64String(id.ToByteArray(), Base64FormattingOptions.None);
		}

		private static Guid ParseGuid(string guid)
		{
			Guid result = Guid.Empty;
			if (!string.IsNullOrEmpty(guid))
			{
				try
				{
					result = new Guid(guid);
				}
				catch (FormatException)
				{
				}
			}
			return result;
		}

		internal bool AppendRetrievablePropertyValue(StringBuilder sb)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(ColumnInternalName);
			stringBuilder.Append("|");
			stringBuilder.Append(ColumnDisplayName);
			stringBuilder.Append("|");
			stringBuilder.Append(CompressGuid(StoreID));
			stringBuilder.Append("|");
			stringBuilder.Append(CompressGuid(TermsetID));
			stringBuilder.Append("|");
			stringBuilder.Append(CSTS3Helper.NormalizeGuid(TermID.ToString()));
			stringBuilder.Append("|");
			stringBuilder.Append(Label);
			stringBuilder.Append(";#");
			Guid guid = new Guid("d8755bee-86be-4413-972c-52355bb8a37a");
			if (sb.Length + stringBuilder.Length >= 4000)
			{
				if (!SPKillSwitch.IsActivated(guid, "10/03/2017", "Remove the 4K char limit on people crawl taxonomy properties length"))
				{
					ULS.SendTraceTag(25049035u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Medium, "PropertyStore length exceeds {0} chars but continuing since we no longer limit to 4k chars", 4000);
					sb.Append(stringBuilder.ToString());
					return true;
				}
				ULS.SendTraceTag(4072348u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Medium, "Dropping taxonomy term '{0}' due to property store size limit and kill switch has been enabled.", stringBuilder.ToString());
				return false;
			}
			sb.Append(stringBuilder.ToString());
			return true;
		}

		internal void AppendAllTagsProperty(List<SPSPropValue> propValuesToReturn)
		{
			SPSPropValue newPropValue = GetNewPropValue("ows_taxId_MetadataAllTagsInfo", "#0" + CSTS3Helper.NormalizeGuid(TermID.ToString()).Substring(1), 0, 0u);
			propValuesToReturn.Add(newPropValue);
		}

		internal void AppendIndexableProperty(List<SPSPropValue> propValuesToReturn)
		{
			string text = CSTS3Helper.NormalizeGuid(TermID.ToString());
			SPSPropValue newPropValue = GetNewPropValue(IndexablePropertyURI, text, 0, 0u);
			propValuesToReturn.Add(newPropValue);
			newPropValue = GetNewPropValue(IndexablePropertyURI, "#0" + text.Substring(1), 0, 0u);
			propValuesToReturn.Add(newPropValue);
			newPropValue = GetNewPropValue(IndexablePropertyURI, CSTS3Helper.NormalizeGuid(TermsetID.ToString()), 0, 0u);
			propValuesToReturn.Add(newPropValue);
			for (int i = 0; i < ParentPathIDs.Length; i++)
			{
				newPropValue = GetNewPropValue(IndexablePropertyURI, CSTS3Helper.NormalizeGuid(ParentPathIDs[i].ToString()), 0, 0u);
				propValuesToReturn.Add(newPropValue);
			}
		}

		internal static SPSPropValue GetNewPropValue(string URI, string value, int useLCID, uint LCID)
		{
			return new SPSPropValue
			{
				URI = URI,
				Value = value,
				Type = "string",
				Count = 1,
				UseLCID = useLCID,
				LCID = LCID
			};
		}
	}

	private const string m_strWebServiceRelativeUrl = "/_vti_bin/spscrawl.asmx";

	private const string m_strStringType = "string";

	private const string m_strMultiStringType = "multistring";

	private const string QuickLinksURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:QuickLinks";

	private const string WeightedMembershipsURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:WeightedMemberships";

	private const string LevelToTopURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:LevelsToTop";

	private const string DepartmentURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:Department";

	private const string OrgNamesURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:OrganizationNames";

	private const string TitleURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:Title";

	private const string JobTitleURI = "urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-JobTitle";

	private CProtocolHelper m_ProtocolHelper;

	protected uint m_iRepositoryTime;

	protected uint m_iNumPostRequests;

	private static uint SPS_INTERNAL_ERROR = 2147755543u;

	public CSPSV2Helper()
	{
		ServicePointManager.DefaultConnectionLimit = 10;
		m_ProtocolHelper = new CProtocolHelper();
	}

	~CSPSV2Helper()
	{
	}

	public uint Init(uint iAuthenticationType, string strUser, string strPassword, string strProxyName, bool fBypassLocal, string strBypassList, string strProxyUserName, string strProxyPassword, string strUserAgent, int iTimeout, IntPtr CertData, bool fIgnoreCertCNError)
	{
		m_ProtocolHelper.ResetLastError();
		try
		{
			m_ProtocolHelper.Init(iAuthenticationType, strUser, strPassword, strProxyName, fBypassLocal, strBypassList, strProxyUserName, strProxyPassword, strUserAgent, iTimeout, CertData);
			if (fIgnoreCertCNError && ServicePointManager.ServerCertificateValidationCallback == null)
			{
				ServicePointManager.ServerCertificateValidationCallback = (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors SslPolicyErrors) => true;
			}
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, SPS_INTERNAL_ERROR);
		}
		return 0u;
	}

	public uint GetRepositoryAccessTimes(out uint lRepositoryAccessTime)
	{
		lRepositoryAccessTime = m_iRepositoryTime;
		return 0u;
	}

	public uint GetNumPostRequests(out uint lNumPostRequests)
	{
		lNumPostRequests = m_iNumPostRequests;
		return 0u;
	}

	public uint SetClaimsCookies(string claimsCookies)
	{
		m_ProtocolHelper.ResetLastError();
		try
		{
			m_ProtocolHelper.ClaimsCookies = claimsCookies;
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, SPS_INTERNAL_ERROR);
		}
		return 0u;
	}

	public uint GetResponseCookies(out string strCookies)
	{
		m_ProtocolHelper.ResetLastError();
		try
		{
			strCookies = m_ProtocolHelper.ResponseCookies;
		}
		catch (Exception ex)
		{
			strCookies = null;
			return m_ProtocolHelper.HandleException(ex, SPS_INTERNAL_ERROR);
		}
		return 0u;
	}

	public uint EnumerateMySiteHostBuckets(string strWebAppUrl, out SPSItem[] vItems)
	{
		ULS.SendTraceTag(4072287u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Entering CSPSV2Helper: EnumerateMySiteHostBuckets. WebAppUrl: '{0}'", strWebAppUrl);
		m_ProtocolHelper.ResetLastError();
		vItems = null;
		try
		{
			strWebAppUrl = strWebAppUrl.Trim();
			if (strWebAppUrl.EndsWith("/"))
			{
				strWebAppUrl = strWebAppUrl.Substring(0, strWebAppUrl.Length - 1);
			}
			using SPSCrawlImpl sPSCrawlImpl = new SPSCrawlImpl(m_ProtocolHelper);
			sPSCrawlImpl.Url = strWebAppUrl + "/_vti_bin/spscrawl.asmx";
			sPSCrawlImpl.Credentials = m_ProtocolHelper.GetCredentials(sPSCrawlImpl.Url);
			_PortalItem[] vItems2;
			using (new RepositoryTimeTracker(this))
			{
				sPSCrawlImpl.EnumerateMySiteHostBuckets(out vItems2);
			}
			if (vItems2 != null && vItems2.Length > 0)
			{
				vItems = new SPSItem[vItems2.Length];
				for (int i = 0; i < vItems2.Length; i++)
				{
					vItems[i].ID = vItems2[i].ID;
					vItems[i].LastModified = vItems2[i].LastModified.ToString("u");
					ULS.SendTraceTag(4072288u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "CSPSV2Helper - EnumerateMySiteHostBuckets: Emitting site '{0}'", vItems[i].ID);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072289u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "Exception in CSPSV2Helper: EnumerateMySiteHostBuckets. Message: '{0}', Stacktrace: '{1}'", ex.Message, ex.StackTrace);
			return m_ProtocolHelper.HandleException(ex, SPS_INTERNAL_ERROR);
		}
		ULS.SendTraceTag(4072290u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Leaving CSPSV2Helper: EnumerateMySiteHostBuckets. strWebAppUrl: '{0}'", strWebAppUrl);
		return 0u;
	}

	private void EnumerateMySiteHostsExInternal(string strWebAppUrl, string bucketId, SPSCrawlImpl SPSCrawl, out SPSSite[] vSites)
	{
		vSites = null;
		_PortalSite[] vSites2;
		using (new RepositoryTimeTracker(this))
		{
			SPSCrawl.EnumerateMySiteHostsEx(bucketId, out vSites2);
		}
		if (vSites2 != null && vSites2.Length > 0)
		{
			vSites = new SPSSite[vSites2.Length];
			for (int i = 0; i < vSites2.Length; i++)
			{
				vSites[i].strPortalUrl = vSites2[i].strPortalUrl;
				vSites[i].strPartitionId = vSites2[i].strPartitionId;
				ULS.SendTraceTag(6571138u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "CSPSV2Helper - EnumerateMySiteHostsExInternal: Emitting site '{0}'", vSites[i].strPortalUrl);
			}
		}
	}

	private void EnumerateMySiteHostsInternal(string strWebAppUrl, string strBucketId, SPSCrawlImpl SPSCrawl, out SPSSite[] vSites)
	{
		vSites = null;
		_PortalItem[] vItems;
		using (new RepositoryTimeTracker(this))
		{
			SPSCrawl.EnumerateMySiteHosts(strBucketId, out vItems);
		}
		if (vItems != null && vItems.Length > 0)
		{
			vSites = new SPSSite[vItems.Length];
			for (int i = 0; i < vItems.Length; i++)
			{
				vSites[i].strPortalUrl = vItems[i].ID;
				vSites[i].strPartitionId = Guid.Empty.ToString();
				ULS.SendTraceTag(4072320u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "CSPSV2Helper - EnumerateMySiteHostsInternal: Emitting site '{0}'", vSites[i].strPortalUrl);
			}
		}
	}

	public uint EnumerateMySiteHosts(string strWebAppUrl, string strBucketId, out SPSSite[] vSites)
	{
		vSites = null;
		m_ProtocolHelper.ResetLastError();
		try
		{
			strWebAppUrl = strWebAppUrl.Trim();
			if (strWebAppUrl.EndsWith("/"))
			{
				strWebAppUrl = strWebAppUrl.Substring(0, strWebAppUrl.Length - 1);
			}
			using SPSCrawlImpl sPSCrawlImpl = new SPSCrawlImpl(m_ProtocolHelper);
			sPSCrawlImpl.Url = strWebAppUrl + "/_vti_bin/spscrawl.asmx";
			sPSCrawlImpl.Credentials = m_ProtocolHelper.GetCredentials(sPSCrawlImpl.Url);
			try
			{
				EnumerateMySiteHostsExInternal(strWebAppUrl, strBucketId, sPSCrawlImpl, out vSites);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4072321u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "Exception in CSPSV2Helper: EnumerateMySiteHostsExInternal. Message: '{0}', Stacktrace: '{1}'", ex.Message, ex.StackTrace);
				m_ProtocolHelper.ResetLastError();
				EnumerateMySiteHostsInternal(strWebAppUrl, strBucketId, sPSCrawlImpl, out vSites);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(6571139u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "Exception in CSPSV2Helper: EnumerateMySiteHosts. Message: '{0}', Stacktrace: '{1}'", ex2.Message, ex2.StackTrace);
			return m_ProtocolHelper.HandleException(ex2, SPS_INTERNAL_ERROR);
		}
		return 0u;
	}

	public uint GetSite(string strSiteUrl, out SPSSite site)
	{
		ULS.SendTraceTag(4072323u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Entering CSPSV2Helper: GetSite. SiteUrl: '{0}'", strSiteUrl);
		m_ProtocolHelper.ResetLastError();
		site = default(SPSSite);
		try
		{
			using SPSCrawlImpl sPSCrawlImpl = new SPSCrawlImpl(m_ProtocolHelper);
			sPSCrawlImpl.Url = strSiteUrl + "/_vti_bin/spscrawl.asmx";
			sPSCrawlImpl.Credentials = m_ProtocolHelper.GetCredentials(sPSCrawlImpl.Url);
			_PortalSite sSite = new _PortalSite();
			using (new RepositoryTimeTracker(this))
			{
				sPSCrawlImpl.GetSite(ref sSite);
			}
			site.strSiteId = sSite.strSiteId;
			site.strPortalUrl = sSite.strPortalUrl;
			site.strPortalUrlLastModified = sSite.strPortalUrlLastModified;
			site.iLocale = sSite.iLocale;
			site.strSiteName = sSite.strSiteName;
			site.strApplicationId = sSite.strApplicationId;
			site.strPartitionId = sSite.strPartitionId;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072324u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "Exception in CSPSV2Helper: GetSite. Message: '{0}', Stacktrace: '{1}'", ex.Message, ex.StackTrace);
			return m_ProtocolHelper.HandleException(ex, SPS_INTERNAL_ERROR);
		}
		ULS.SendTraceTag(4072325u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Leaving CSPSV2Helper: GetSite. SiteUrl: '{0}'", strSiteUrl);
		return 0u;
	}

	public uint CheckMySiteHostExists(string partitionId, string strSiteUrl, out bool exists)
	{
		m_ProtocolHelper.ResetLastError();
		exists = false;
		try
		{
			using SPSCrawlImpl sPSCrawlImpl = new SPSCrawlImpl(m_ProtocolHelper);
			sPSCrawlImpl.Url = "http://peoplecrawl/_vti_bin/spscrawl.asmx";
			sPSCrawlImpl.Credentials = m_ProtocolHelper.GetCredentials(sPSCrawlImpl.Url);
			new _PortalItem();
			using (new RepositoryTimeTracker(this))
			{
				sPSCrawlImpl.CheckMySiteHostExists(partitionId, strSiteUrl, out exists);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6571140u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "Exception in CSPSV2Helper: CheckMySiteHostExists. Message: '{0}', Stacktrace: '{1}'", ex.Message, ex.StackTrace);
			return m_ProtocolHelper.HandleException(ex, SPS_INTERNAL_ERROR);
		}
		ULS.SendTraceTag(6571141u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Leaving CSPSV2Helper: CheckMySiteHostExists. SiteUrl: '{0}'", strSiteUrl);
		return 0u;
	}

	public uint EnumerateSPSFolder(string strSiteUrl, string strFolder, string strCatalog, string strScope, out SPSItem[] vItems)
	{
		ULS.SendTraceTag(4072326u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Entering CSPSV2Helper: EnumerateSPSFolder. SiteUrl: '{0}', Folder: '{1}', Catalog: '{2}', Scope: '{3}'", strSiteUrl, strFolder, strCatalog, strScope);
		m_ProtocolHelper.ResetLastError();
		vItems = null;
		try
		{
			using SPSCrawlImpl sPSCrawlImpl = new SPSCrawlImpl(m_ProtocolHelper);
			sPSCrawlImpl.Url = strSiteUrl + "/_vti_bin/spscrawl.asmx";
			sPSCrawlImpl.Credentials = m_ProtocolHelper.GetCredentials(sPSCrawlImpl.Url);
			_PortalItem[] vItems2;
			using (new RepositoryTimeTracker(this))
			{
				sPSCrawlImpl.EnumerateFolder(strFolder, strCatalog, strScope, out vItems2);
			}
			if (vItems2 != null && vItems2.Length > 0)
			{
				vItems = new SPSItem[vItems2.Length];
				for (int i = 0; i < vItems2.Length; i++)
				{
					vItems[i].ID = vItems2[i].ID;
					vItems[i].LastModified = vItems2[i].LastModified.ToString("u");
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072327u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "Exception in CSPSV2Helper: EnumerateSPSFolder. Message: '{0}', Stacktrace: '{1}'", ex.Message, ex.StackTrace);
			return m_ProtocolHelper.HandleException(ex, SPS_INTERNAL_ERROR);
		}
		ULS.SendTraceTag(4072328u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Leaving CSPSV2Helper: EnumerateSPSFolder. SiteUrl: '{0}', Folder: '{1}', Catalog: '{2}', Scope: '{3}'", strSiteUrl, strFolder, strCatalog, strScope);
		return 0u;
	}

	public uint EnumerateSPSBucket(string strSiteUrl, string strFolder, string strBucketId, string strCatalog, string strScope, out SPSItem[] vItems)
	{
		ULS.SendTraceTag(4072329u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Entering CSPSV2Helper: EnumerateSPSBucket. SiteUrl: '{0}', Folder: '{1}', BucketId: '{2}', Catalog: '{3}', Scope: '{4}'", strSiteUrl, strFolder, strBucketId, strCatalog, strScope);
		m_ProtocolHelper.ResetLastError();
		vItems = null;
		try
		{
			using SPSCrawlImpl sPSCrawlImpl = new SPSCrawlImpl(m_ProtocolHelper);
			sPSCrawlImpl.Url = strSiteUrl + "/_vti_bin/spscrawl.asmx";
			sPSCrawlImpl.Credentials = m_ProtocolHelper.GetCredentials(sPSCrawlImpl.Url);
			_PortalItem[] vItems2;
			using (new RepositoryTimeTracker(this))
			{
				sPSCrawlImpl.EnumerateBucket(strFolder, strBucketId, strCatalog, strScope, out vItems2);
			}
			if (vItems2 != null && vItems2.Length > 0)
			{
				vItems = new SPSItem[vItems2.Length];
				for (int i = 0; i < vItems2.Length; i++)
				{
					vItems[i].ID = vItems2[i].ID;
					vItems[i].LastModified = vItems2[i].LastModified.ToString("u");
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072330u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "Exception in CSPSV2Helper: EnumerateSPSBucket. Message: '{0}', Stacktrace: '{1}'", ex.Message, ex.StackTrace);
			return m_ProtocolHelper.HandleException(ex, SPS_INTERNAL_ERROR);
		}
		ULS.SendTraceTag(4072331u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Leaving CSPSV2Helper: EnumerateSPSBucket. SiteUrl: '{0}', Folder: '{1}', BucketId: '{2}', Catalog: '{3}', Scope: '{4}'", strSiteUrl, strFolder, strBucketId, strCatalog, strScope);
		return 0u;
	}

	public uint GetSPSBucket(string strSiteUrl, string strFolder, string strBucketId, out SPSPropValue[] vPropValues)
	{
		ULS.SendTraceTag(4072332u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Entering CSPSV2Helper: GetSPSBucket. SiteUrl: '{0}', Folder: '{1}', BucketId: '{2}'", strSiteUrl, strFolder, strBucketId);
		m_ProtocolHelper.ResetLastError();
		vPropValues = null;
		try
		{
			using SPSCrawlImpl sPSCrawlImpl = new SPSCrawlImpl(m_ProtocolHelper);
			sPSCrawlImpl.Url = strSiteUrl + "/_vti_bin/spscrawl.asmx";
			sPSCrawlImpl.Credentials = m_ProtocolHelper.GetCredentials(sPSCrawlImpl.Url);
			_PortalPropValue[] vPropValues2;
			using (new RepositoryTimeTracker(this))
			{
				sPSCrawlImpl.GetBucket(strFolder, strBucketId, out vPropValues2);
			}
			if (vPropValues2 != null && vPropValues2.Length > 0)
			{
				vPropValues = new SPSPropValue[vPropValues2.Length];
				for (int i = 0; i < vPropValues2.Length; i++)
				{
					vPropValues[i].URI = vPropValues2[i].URI;
					vPropValues[i].Value = vPropValues2[i].Value;
					vPropValues[i].Type = vPropValues2[i].Type;
					vPropValues[i].Count = vPropValues2[i].Count;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072333u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "Exception in CSPSV2Helper: GetSPSBucket. Message: '{0}', Stacktrace: '{1}'", ex.Message, ex.StackTrace);
			return m_ProtocolHelper.HandleException(ex, SPS_INTERNAL_ERROR);
		}
		ULS.SendTraceTag(4072334u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Leaving CSPSV2Helper: GetSPSBucket. SiteUrl: '{0}', Folder: '{1}', BucketId: '{2}'", strSiteUrl, strFolder, strBucketId);
		return 0u;
	}

	public uint GetSPSItem(string strSiteUrl, string strFolder, string strItemId, out SPSPropValue[] vPropValues)
	{
		ULS.SendTraceTag(4072335u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Entering CSPSV2Helper: GetSPSItem. SiteUrl: '{0}', Folder: '{1}', ItemId: '{2}'", strSiteUrl, strFolder, strItemId);
		m_ProtocolHelper.ResetLastError();
		vPropValues = null;
		try
		{
			using SPSCrawlImpl sPSCrawlImpl = new SPSCrawlImpl(m_ProtocolHelper);
			sPSCrawlImpl.Url = strSiteUrl + "/_vti_bin/spscrawl.asmx";
			sPSCrawlImpl.Credentials = m_ProtocolHelper.GetCredentials(sPSCrawlImpl.Url);
			_PortalPropValue[] vPropValues2;
			using (new RepositoryTimeTracker(this))
			{
				sPSCrawlImpl.GetItem(strFolder, strItemId, out vPropValues2);
			}
			if (vPropValues2 != null && vPropValues2.Length > 0)
			{
				List<SPSPropValue> list = new List<SPSPropValue>(vPropValues2.Length);
				List<SPSPropValue> list2 = new List<SPSPropValue>();
				List<SPSPropValue> list3 = new List<SPSPropValue>();
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = false;
				bool flag2 = false;
				_PortalPropValue portalPropValue = null;
				_PortalPropValue portalPropValue2 = null;
				string strB = null;
				string strB2 = null;
				for (int i = 0; i < vPropValues2.Length; i++)
				{
					portalPropValue = vPropValues2[i];
					if (portalPropValue == null)
					{
						continue;
					}
					string type = portalPropValue.Type;
					if (!string.IsNullOrEmpty(type))
					{
						strB = type;
					}
					string uRI = portalPropValue.URI;
					if (!string.IsNullOrEmpty(uRI))
					{
						strB2 = uRI;
						Guid guid = new Guid("90fe42da-6408-4260-9fba-a3795cef3563");
						if (!SPKillSwitch.IsActivated(guid, "12/07/2017", "Trace the GetItem call properties for a particular profile"))
						{
							ULS.SendTraceTag(33855300u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Medium, "Current URI : '{0}', Value : '{1}'.", uRI, portalPropValue.Value);
						}
					}
					if (string.Compare("urn:schemas-microsoft-com:sharepoint:portal:profile:LevelsToTop", strB2, StringComparison.OrdinalIgnoreCase) == 0)
					{
						portalPropValue2 = portalPropValue;
						continue;
					}
					string text = portalPropValue.Value;
					if (string.Compare("string", strB, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare("multistring", strB, StringComparison.OrdinalIgnoreCase) == 0)
					{
						if (string.Compare("urn:schemas-microsoft-com:sharepoint:portal:profile:Department", strB2, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare("urn:schemas-microsoft-com:sharepoint:portal:profile:OrganizationNames", strB2, StringComparison.OrdinalIgnoreCase) == 0)
						{
							if (!string.IsNullOrEmpty(text))
							{
								flag = true;
							}
						}
						else if ((string.Compare("urn:schemas-microsoft-com:sharepoint:portal:profile:Title", strB2, StringComparison.OrdinalIgnoreCase) == 0 || string.Compare("urn:schemas-microsoft-com:sharepoint:portal:profile:SPS-JobTitle", strB2, StringComparison.OrdinalIgnoreCase) == 0) && !string.IsNullOrEmpty(text))
						{
							flag2 = true;
						}
						if (string.Compare("urn:schemas-microsoft-com:sharepoint:portal:profile:QuickLinks", strB2, StringComparison.OrdinalIgnoreCase) == 0)
						{
							if (!string.IsNullOrEmpty(text))
							{
								string[] array = text.Split(new char[1] { '|' }, StringSplitOptions.RemoveEmptyEntries);
								if (array != null && array.Length == 2)
								{
									long result = -1L;
									if (long.TryParse(array[0], out result))
									{
										text = array[1];
									}
								}
							}
						}
						else
						{
							TaxonomyTerm taxonomyTerm = TaxonomyTerm.Parse(text);
							if (taxonomyTerm != null)
							{
								text = taxonomyTerm.Label;
								if (taxonomyTerm.AppendRetrievablePropertyValue(stringBuilder))
								{
									taxonomyTerm.AppendAllTagsProperty(list2);
									taxonomyTerm.AppendIndexableProperty(list3);
								}
							}
						}
					}
					list.Add(new SPSPropValue
					{
						URI = portalPropValue.URI,
						Value = text,
						Type = type,
						Count = portalPropValue.Count,
						UseLCID = (portalPropValue.UseLCID ? 1 : 0),
						LCID = portalPropValue.LCID
					});
				}
				if (stringBuilder.Length > 0)
				{
					list.Add(new SPSPropValue
					{
						URI = "ows_MetadataFacetInfo",
						Value = stringBuilder.ToString(),
						Type = "string",
						Count = 1,
						UseLCID = 0,
						LCID = 0u
					});
				}
				list.AddRange(list2);
				list.AddRange(list3);
				if (portalPropValue2 != null)
				{
					int result2 = -1;
					if (int.TryParse(portalPropValue2.Value, out result2))
					{
						SPSPropValue item = new SPSPropValue
						{
							URI = portalPropValue2.URI
						};
						if (flag && flag2 && result2 > -1)
						{
							item.Value = result2.ToString(CultureInfo.InvariantCulture);
						}
						else if (result2 > -1)
						{
							item.Value = (result2 + 20).ToString(CultureInfo.InvariantCulture);
							ULS.SendTraceTag(4072336u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Overwriting levels to top value. Profile ID: '{0}' Original value: '{1}' New value: '{2}' Has department: '{3}' Has job title: '{4}'", strItemId, result2, result2 + 20, flag, flag2);
						}
						else
						{
							item.Value = "30";
							ULS.SendTraceTag(4072337u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Overwriting levels to top value. Profile ID: '{0}' Original value: '{1}' New value: '{2}' Has department: '{3}' Has job title: '{4}'", strItemId, result2, 20, flag, flag2);
						}
						item.Type = portalPropValue2.Type;
						item.Count = portalPropValue2.Count;
						item.UseLCID = (portalPropValue2.UseLCID ? 1 : 0);
						item.LCID = portalPropValue2.LCID;
						list.Add(item);
					}
				}
				vPropValues = list.ToArray();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4072338u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.High, "Exception in CSPSV2Helper: GetSPSItem. Message: '{0}', Stacktrace: '{1}'", ex.Message, ex.StackTrace);
			return m_ProtocolHelper.HandleException(ex, SPS_INTERNAL_ERROR);
		}
		ULS.SendTraceTag(4072339u, ULSCat.msoulscat_SEARCH_PHMatrix, ULSTraceLevel.Verbose, "Leaving CSPSV2Helper: GetSPSItem. SiteUrl: '{0}', Folder: '{1}', ItemId: '{2}'", strSiteUrl, strFolder, strItemId);
		return 0u;
	}

	public uint SetCrawlTarget(string strCrawlTarget, bool fUseSsl, bool fUseForIntranet)
	{
		try
		{
			m_ProtocolHelper.ResetLastError();
			m_ProtocolHelper.SetCrawlTarget(strCrawlTarget, fUseSsl, fUseForIntranet);
		}
		catch (Exception ex)
		{
			return m_ProtocolHelper.HandleException(ex, SPS_INTERNAL_ERROR);
		}
		return 0u;
	}

	public void LogElapsedTime(uint elapsed)
	{
		m_iRepositoryTime += elapsed;
		m_iNumPostRequests++;
	}

	public uint GetLastError(out string strLastError)
	{
		strLastError = m_ProtocolHelper.GetLastError();
		return 0u;
	}
}
