using System;
using System.Net;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Internal.Protocols.SiteData;

namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal class SiteDataImpl : Microsoft.Office.Server.Search.Internal.Protocols.SiteData.SiteData
{
	internal const string s_strWebServiceRelativeUrl = "/_vti_bin/sitedata.asmx";

	internal const int REQUEST_TIME_TOOLONG = 500;

	protected uint m_iPostTime;

	protected uint m_iNumPostRequests;

	protected uint m_iHTTPGetTime;

	protected uint m_iNumGetRequests;

	protected CProtocolHelper m_ProtocolHelper;

	internal SiteDataVersions m_Version;

	protected int Version => (int)m_Version;

	public uint GetPostTime()
	{
		return m_iPostTime;
	}

	public uint GetNumPostRequests()
	{
		return m_iNumPostRequests;
	}

	public uint GetHTTPGetTime()
	{
		return m_iHTTPGetTime;
	}

	public uint GetNumGetRequests()
	{
		return m_iNumGetRequests;
	}

	internal SiteDataImpl(CProtocolHelper protocolHelper)
		: this(protocolHelper, SiteDataVersions.Office12)
	{
	}

	protected SiteDataImpl(CProtocolHelper ProtocolHelper, SiteDataVersions version)
	{
		m_ProtocolHelper = ProtocolHelper;
		m_Version = version;
		base.Timeout = m_ProtocolHelper.Timeout;
		if (m_ProtocolHelper.UseCertificate())
		{
			base.ClientCertificates.Clear();
			base.ClientCertificates.Add(m_ProtocolHelper.Certificate);
		}
	}

	protected sealed override WebRequest GetWebRequest(Uri uri)
	{
		return m_ProtocolHelper.CreateWebRequest(uri, base.GetWebRequest);
	}

	protected override WebResponse GetWebResponse(WebRequest request)
	{
		WebResponse webResponse = base.GetWebResponse(request);
		m_ProtocolHelper.ProcessResponse(webResponse);
		return webResponse;
	}

	public void LogHTTPGetTime(uint elapsed)
	{
		ULS.SendTraceTag(4072352u, ULSCat.msoulscat_SEARCH_PHSts, (elapsed < 500) ? ULSTraceLevel.Verbose : ULSTraceLevel.Medium, "Managed http GET CorrelationID {0} Url {1} Search RequestDuration {2} SPIISLatency {3} SP RequestDuration {4}", m_ProtocolHelper.CorrelationID, base.Url, elapsed, m_ProtocolHelper.SPIISLatency, m_ProtocolHelper.SPRequestDuration);
		m_iHTTPGetTime += elapsed;
		m_iNumGetRequests++;
		ULSEvent.eventCrawlerHit.Send(101, (int)elapsed, (int)m_ProtocolHelper.SPIISLatency, (int)m_ProtocolHelper.SPRequestDuration);
	}

	private int GetSPObjectType(ObjectType objectType)
	{
		return objectType switch
		{
			ObjectType.VirtualServer => 1, 
			ObjectType.ContentDatabase => 2, 
			ObjectType.SiteCollection => 3, 
			ObjectType.Site => 4, 
			ObjectType.List => 5, 
			ObjectType.Folder => 6, 
			ObjectType.ListItem => 7, 
			ObjectType.ListItemAttachments => 8, 
			_ => -1, 
		};
	}

	public void LogGetChangesTime(ObjectType objectType, uint elapsed)
	{
		ULS.SendTraceTag(4072353u, ULSCat.msoulscat_SEARCH_PHSts, (elapsed < 500) ? ULSTraceLevel.Verbose : ULSTraceLevel.Medium, "GetChanges CorrelationID {0} Url {1} Search RequestDuration {2} SPIISLatency {3} SP RequestDuration {4}", m_ProtocolHelper.CorrelationID, base.Url, elapsed, m_ProtocolHelper.SPIISLatency, m_ProtocolHelper.SPRequestDuration);
		m_iPostTime += elapsed;
		m_iNumPostRequests++;
		int sPObjectType = GetSPObjectType(objectType);
		if (sPObjectType > 0)
		{
			ULSEvent.eventCrawlerHit.Send(sPObjectType, (int)elapsed, (int)m_ProtocolHelper.SPIISLatency, (int)m_ProtocolHelper.SPRequestDuration);
		}
	}

	public void LogGetContentTime(ObjectType objectType, int elapsed)
	{
		m_iPostTime += (uint)elapsed;
		m_iNumPostRequests++;
		ULS.SendTraceTag(4072354u, ULSCat.msoulscat_SEARCH_PHSts, (elapsed < 500) ? ULSTraceLevel.Verbose : ULSTraceLevel.Medium, "GetContent CorrelationID {0} ObjectType {1} Url {2} Search RequestDuration {3} SPIISLatency {4} SP RequestDuration {5}", m_ProtocolHelper.CorrelationID, objectType, base.Url, elapsed, m_ProtocolHelper.SPIISLatency, m_ProtocolHelper.SPRequestDuration);
		int sPObjectType = GetSPObjectType(objectType);
		if (sPObjectType > 0)
		{
			ULSEvent.eventCrawlerHit.Send(sPObjectType, elapsed, (int)m_ProtocolHelper.SPIISLatency, (int)m_ProtocolHelper.SPRequestDuration);
		}
	}

	internal virtual string GetWSSContent(string wssServerUrl, ObjectType objectType, string objectId, string folderUrl, string itemId, bool retrieveChildItems, bool securityOnly, ref string lastItemIdOnPage, uint iRequestLoad = 100u)
	{
		base.Url = wssServerUrl + "/_vti_bin/sitedata.asmx";
		base.Credentials = m_ProtocolHelper.GetCredentials(base.Url);
		ULS.SendTraceTag(4072355u, ULSCat.msoulscat_SEARCH_PHSts, ULSTraceLevel.Verbose, "GetWSSContent Calling ObjectType {0} ObjectId {1} folderUrl {2} itemId {3} retrieveChildItems{4} securityOnly {5} lastItemIdOnPage{6}", objectType, objectId, folderUrl, itemId, retrieveChildItems, securityOnly, lastItemIdOnPage);
		using (new TimeTracker(this, 1, objectType))
		{
			return GetContent(objectType, objectId, folderUrl, itemId, retrieveChildItems, securityOnly, ref lastItemIdOnPage);
		}
	}

	internal virtual string GetWSSChanges(string wssServerUrl, ObjectType objectType, string contentDatabaseId, ref string lastChangeId, ref string currentChangeId, int timeout, out bool moreChanges, int iMaxItemSizeInKB = 1024)
	{
		base.Url = wssServerUrl + "/_vti_bin/sitedata.asmx";
		base.Credentials = m_ProtocolHelper.GetCredentials(base.Url);
		using (new TimeTracker(this, 2, objectType))
		{
			return GetChanges(objectType, contentDatabaseId, ref lastChangeId, ref currentChangeId, timeout, out moreChanges);
		}
	}

	internal virtual void ModifyProperty(string propertyName, object propertyValue)
	{
	}
}
