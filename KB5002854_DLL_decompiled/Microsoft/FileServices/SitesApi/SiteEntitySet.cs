using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.FileServices.Exceptions;
using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.FileServices.SitesApi;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", CollectionChildItemType = typeof(Site), CollectionIndexerMethodClientName = "GetById", RequiredRight = ResourceRight.None, RESTfulQueryResultMethodName = "GetSites", ServerTypeId = "26B6CE1E-BD18-46BF-977D-198905C38AC2", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class SiteEntitySet : IEnumerable<Site>, IEnumerable
{
	internal static readonly Guid VroomXGeoKillSwitch_SitesRoot = Guid.Parse("E8E63DBE-EAE5-467C-A450-D14966669A84");

	internal static readonly Guid SitesXGeoHostValidationKillSwitch = Guid.Parse("6E0AE588-E594-4D80-9B5D-F57F38FAAC9D");

	private static readonly char[] CompositeIdSeparators = new char[1] { ',' };

	private readonly ISPSiteWrapper m_spSiteWrapper;

	private readonly ISPWebWrapper m_spWebWrapper;

	private readonly bool m_useLegacyBetaBehavior;

	private static readonly Guid AuthZChecksForSitesSearchKillSwitch = Guid.Parse("C6FCC1E3-EB09-42A5-BFEC-52B6722B031C");

	private static readonly Guid ExcludeExternalKillSwitch = Guid.Parse("10ad966c-9c4c-4706-85c5-3e1b12a32270");

	private bool IsSubSites
	{
		get
		{
			if (m_spSiteWrapper != null)
			{
				return m_spWebWrapper != null;
			}
			return false;
		}
	}

	public SiteEntitySet(bool useLegacyBetaBehavior)
	{
		m_useLegacyBetaBehavior = useLegacyBetaBehavior;
	}

	public SiteEntitySet(bool useLegacyBetaBehavior, ISPSiteWrapper spSiteWrapper, ISPWebWrapper spWebWrapper)
	{
		if (spSiteWrapper == null)
		{
			throw new ArgumentNullException("spSiteWrapper");
		}
		if (spWebWrapper == null)
		{
			throw new ArgumentNullException("spWebWrapper");
		}
		m_spSiteWrapper = spSiteWrapper;
		m_spWebWrapper = spWebWrapper;
		m_useLegacyBetaBehavior = useLegacyBetaBehavior;
		if (m_useLegacyBetaBehavior)
		{
			SPTracer.Instance.SendTraceTag(TaggingUtilities.ReserveTag(25179091u), (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Sites API is being invoked in legacy mode.");
		}
	}

	[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, RequiredRight = ResourceRight.None)]
	public Site GetById(string id)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.GetSiteByIdMonitoringData.APIName, TaggingUtilities.ReserveTag(19171141u), TaggingUtilities.ReserveTag(19171142u), TaggingUtilities.ReserveTag(19171143u));
		string text = null;
		try
		{
			if (string.IsNullOrEmpty(id))
			{
				throw new BadArgumentFileServiceException(MonitoringDataProvider.GetSiteByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided identifier is malformed - id is specified");
			}
			ISPSiteWrapper iSPSiteWrapper = null;
			ISPWebWrapper iSPWebWrapper = null;
			string[] array = id.Split(CompositeIdSeparators, 3);
			if (m_useLegacyBetaBehavior)
			{
				if (array.Length > 2)
				{
					throw new BadArgumentFileServiceException(MonitoringDataProvider.GetSiteByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided id is not suitable for use under /sharePoint");
				}
			}
			else if ((!IsSubSites || array.Length > 1) && (array.Length != 1 || !"root".Equals(array[0], StringComparison.OrdinalIgnoreCase)))
			{
				if (!FeatureHelper.Instance.IsKilled(SitesXGeoHostValidationKillSwitch, "1/26/2018", "SitesXGeoHostValidationKillSwitch"))
				{
					if (!SPObjectFactory.Instance.CurrentSite.HostName.Equals(array[0], StringComparison.OrdinalIgnoreCase))
					{
						throw new BadArgumentFileServiceException(MonitoringDataProvider.GetSiteByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided id is not suitable for the current host");
					}
				}
				else if (!SPObjectFactory.Instance.CurrentSite.HostName.Equals(array[0], StringComparison.OrdinalIgnoreCase))
				{
					throw new BadArgumentFileServiceException(MonitoringDataProvider.GetSiteByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided id is not suitable for the current host");
				}
				text = array[0];
				if (array.Length == 1)
				{
					array[0] = "root";
				}
				else
				{
					string[] array2 = new string[array.Length - 1];
					Array.Copy(array, 1, array2, 0, array2.Length);
					array = array2;
				}
			}
			if (array.Length == 1)
			{
				if (!IsSubSites && array[0].Equals("root", StringComparison.OrdinalIgnoreCase))
				{
					if (!FeatureHelper.Instance.IsKilled(VroomXGeoKillSwitch_SitesRoot, "10/20/2017", "VroomXGeoKillSwitch_SitesRoot"))
					{
						FileServiceHelper.ValidateCurrentSiteWebForPermissionsAndXGeo();
					}
					iSPSiteWrapper = SPObjectFactory.Instance.CurrentSite;
					iSPWebWrapper = SPObjectFactory.Instance.CurrentWeb;
				}
				else
				{
					if (!Guid.TryParse(array[0], out var result))
					{
						throw new BadArgumentFileServiceException(MonitoringDataProvider.GetSiteByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided identifier is malformed - id is not valid");
					}
					if (IsSubSites)
					{
						iSPSiteWrapper = m_spSiteWrapper;
						iSPWebWrapper = iSPSiteWrapper.GetWeb(result);
					}
					else
					{
						iSPSiteWrapper = SPObjectFactory.Instance.GetSite(result);
						if (iSPSiteWrapper != null)
						{
							iSPWebWrapper = iSPSiteWrapper.RootWeb;
						}
					}
				}
			}
			else
			{
				if (!Guid.TryParse(array[0], out var result2))
				{
					throw new BadArgumentFileServiceException(MonitoringDataProvider.GetSiteByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided identifier is malformed - site collection id is not valid");
				}
				if (!Guid.TryParse(array[1], out var result3))
				{
					throw new BadArgumentFileServiceException(MonitoringDataProvider.GetSiteByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided identifier is malformed - site id is not valid");
				}
				if (IsSubSites)
				{
					if (m_spSiteWrapper.ID != result2)
					{
						throw new BadArgumentFileServiceException(MonitoringDataProvider.GetSiteByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Provided identifier is malformed - subsite's site collection id does not match parent site");
					}
					iSPSiteWrapper = m_spSiteWrapper;
				}
				else
				{
					iSPSiteWrapper = SPObjectFactory.Instance.GetSite(result2);
				}
				if (iSPSiteWrapper != null)
				{
					iSPWebWrapper = iSPSiteWrapper.GetWeb(result3);
				}
			}
			if (iSPSiteWrapper != null && iSPWebWrapper != null)
			{
				iSPReliabilityMonitorWrapper.Success();
				return new Site(m_useLegacyBetaBehavior, iSPSiteWrapper, iSPWebWrapper);
			}
			throw new ItemNotFoundFileServiceException(MonitoringDataProvider.GetSiteByIdMonitoringData, exposeMessageToClient: true, isExpected: true, null, "Requested site could not be found");
		}
		catch (SiteMovedFileServiceException ex)
		{
			if (text != null)
			{
				UriBuilder uriBuilder = new UriBuilder(ex.RedirectUri);
				string path = uriBuilder.Path;
				string text2 = "/_api/v2.0/sites/" + text;
				string text3 = "/_api/v2.0/sites/" + ex.NewSiteUri.Host;
				int num = path.IndexOf(text2);
				if (num >= 0)
				{
					uriBuilder.Path = path.Substring(0, num) + text3 + path.Substring(num + text2.Length);
				}
				else
				{
					SPTracer.Instance.SendTraceTag(0u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "SiteEntitySet: Could not find siteId to replace in redirect URL");
				}
				throw new SiteMovedFileServiceException(ex.NewSiteUri, uriBuilder.Uri, ex.Message);
			}
			throw;
		}
		catch (Exception e)
		{
			Exception ex2 = FileServiceErrorHandler.HandleException(MonitoringDataProvider.GetSiteByIdMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex2 != null)
			{
				throw ex2;
			}
			throw;
		}
	}

	public IEnumerator<Site> GetEnumerator()
	{
		return Enumerable.Empty<Site>().GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	internal RESTfulQueryResult<Site> GetSites(RESTfulQuery query)
	{
		using ISPReliabilityMonitorWrapper iSPReliabilityMonitorWrapper = SPObjectFactory.Instance.GetReliabilityMonitor(MonitoringDataProvider.EnumerateSitesMonitoringData.APIName, TaggingUtilities.ReserveTag(19171144u), TaggingUtilities.ReserveTag(19171145u), TaggingUtilities.ReserveTag(19171146u));
		try
		{
			if (!m_useLegacyBetaBehavior)
			{
				IRestRequestProcessor currentRestRequestProcessor = SPObjectFactory.Instance.CurrentRestRequestProcessor;
				if (currentRestRequestProcessor != null)
				{
					string text = currentRestRequestProcessor.QueryStrings["$search"];
					if (text != null)
					{
						RESTfulQueryResult<Site> result = Search(query, text);
						iSPReliabilityMonitorWrapper.Success();
						return result;
					}
				}
				if (!IsSubSites && !FileServiceUtility.CheckIfMySiteContext())
				{
					throw new BadArgumentFileServiceException(null, exposeMessageToClient: true, isExpected: true, null, "Cannot enumerate sites");
				}
			}
			Site[] array = null;
			array = ((!IsSubSites) ? new Site[1]
			{
				new Site(m_useLegacyBetaBehavior, SPObjectFactory.Instance.CurrentSite, SPObjectFactory.Instance.CurrentWeb)
			} : m_spWebWrapper.Webs.Select((ISPWebWrapper x) => new Site(m_useLegacyBetaBehavior, m_spSiteWrapper, x)).ToArray());
			FileServiceHelper.EnqueueForDisposalOnRequestEnd(array, "GetSites");
			RESTfulQueryResult<Site> result2 = ManualSkipToken.FromQuery(query).ApplyToList(array);
			iSPReliabilityMonitorWrapper.Success();
			return result2;
		}
		catch (Exception e)
		{
			Exception ex = FileServiceErrorHandler.HandleException(MonitoringDataProvider.EnumerateSitesMonitoringData, e, iSPReliabilityMonitorWrapper);
			if (ex != null)
			{
				throw ex;
			}
			throw;
		}
	}

	private RESTfulQueryResult<Site> Search(RESTfulQuery query, string searchTerm)
	{
		string text = "{searchterms}  -IsExternalContent:true  -SiteTemplateId:21 -SiteTemplateId:22 -WebTemplate:SPSPERS  -SiteId:null -WebId:null ( contentclass=STS_Site OR contentclass=STS_Web )";
		if (FeatureHelper.Instance.IsKilled(ExcludeExternalKillSwitch, "20171218", "ExcludeExternalKillSwitch"))
		{
			text = "{searchterms}  -SiteTemplateId:21 -SiteTemplateId:22 -WebTemplate:SPSPERS  -SiteId:null -WebId:null ( contentclass=STS_Site OR contentclass=STS_Web )";
		}
		ISPWebWrapper iSPWebWrapper = m_spWebWrapper ?? SPObjectFactory.Instance.CurrentWeb;
		if (iSPWebWrapper.Url != null && new Uri(iSPWebWrapper.Url).AbsolutePath.Length > 1)
		{
			text = text + " (path:" + iSPWebWrapper.Url + ")";
		}
		bool flag = FileServiceHelper.IsAppOnlyRequest();
		if (FeatureHelper.Instance.IsKilled(AuthZChecksForSitesSearchKillSwitch, "06/11/2018", "AuthZChecksForSitesSearchKillSwitch") && flag)
		{
			flag = FileServiceHelper.DoesRequestHaveScopeSubstrings("allsites");
		}
		Tuple<DataTable, string> tuple = SearchHelper.Instance.ExecuteKeywordQuerySearch(searchTerm, text, flag, iSPWebWrapper, "ContentClass", "Created", "Description", "FileName", "LastModifiedTime", "SiteId", "SiteTitle", "SPSiteUrl", "WebId", "Path");
		List<Site> list = new List<Site>();
		foreach (DataRow row in tuple.Item1.Rows)
		{
			try
			{
				list.Add(new Site(m_useLegacyBetaBehavior, new SearchSiteWrapper(row), new SearchWebWrapper(row)));
			}
			catch (Exception ex)
			{
				SPTracer.Instance.SendTraceTag(22418576u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_RESTfulListData, (ULSTraceLevel)50, "Failed to process search result.\r\nException: {0}\r\nMessage: {1}", ex.GetType().Name, ex.Message);
			}
		}
		FileServiceHelper.EnqueueForDisposalOnRequestEnd(list, "Search");
		RESTfulQueryResult<Site> rESTfulQueryResult = new RESTfulQueryResult<Site>(list);
		rESTfulQueryResult.NextPageSkipToken = tuple.Item2;
		return rESTfulQueryResult;
	}
}
