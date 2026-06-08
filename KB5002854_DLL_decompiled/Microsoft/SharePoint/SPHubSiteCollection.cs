using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Permissions;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "HubSites", ServerTypeId = "{7892C6E1-F09E-4C3A-8EBB-B69A553D4736}", CollectionChildItemType = typeof(SPHubSite), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", ClientLibraryTargets = ClientLibraryTargets.RESTful, SampleUrl = "{apiroot}/HubSites", IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPHubSiteCollection : SPBaseCollection, IEnumerable
{
	private const string HUBSITES_LIST_NAME = "HubSites";

	private const string HUBSITES_API = "/_api/HubSites";

	private const string GET_HUBSITES_BY_ID_API = "/_api/HubSites/GetById(hubSiteId='{0}')";

	private const string GET_REQUEST = "GET";

	private const string POST_REQUEST = "POST";

	private const string ODATA_NO_METADATA = "odata=nometadata";

	private const string ODATA_VERBOSE = "odata=verbose";

	private const string APPLICATION_JSON = "application/json";

	private const int MAX_ROW_LIMIT = 5000;

	private readonly Guid HUBSITES_LIST_FEATURE_GUID = new Guid("6510CCF0-5492-40DE-AE3A-4E36CD1EC2E5");

	private Guid m_spSiteSubscriptionId;

	private List<SPHubSite> m_hubSites;

	private HashSet<Guid> m_currentUserMemberships;

	private SPSite m_site;

	private bool m_fDirty;

	private bool updateHubSiteByProxyRequest;

	private readonly Guid CheckForSiteAdminKillSwitch = new Guid("C0A09C21-5F11-4264-9143-AFE8B32AA4BC");

	[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal static bool CanCreate => SPHubSite.IsCurrentUserAdministrator();

	public SPHubSite this[Guid hubSiteId]
	{
		get
		{
			SPHubSite result = null;
			SPListItem listItemById = GetListItemById(hubSiteId);
			if (listItemById != null)
			{
				result = new SPHubSite(this, listItemById);
			}
			return result;
		}
	}

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureHubSitesData();
			if (m_hubSites == null)
			{
				return 0;
			}
			return m_hubSites.Count;
		}
	}

	private SPSite ContextSite
	{
		get
		{
			SPSite site = m_site;
			if (site == null)
			{
				if (SPContext.Current == null)
				{
					return null;
				}
				site = SPContext.Current.Site;
			}
			return site;
		}
	}

	internal override bool IsDirty => m_fDirty;

	internal bool AllowGroupsInHubSiteTargets => false;

	[ClientCallableMethod(RequiredRight = ResourceRight.None, IsBeta = true)]
	public SPHubSiteCollection()
	{
		if (SPContext.Current == null || SPContext.Current.Site == null)
		{
			throw new NotSupportedException();
		}
		Initialize(SPContext.Current.Site);
	}

	internal SPHubSiteCollection(Guid spSiteSubscriptionId)
	{
		m_spSiteSubscriptionId = spSiteSubscriptionId;
	}

	internal SPHubSiteCollection(SPSite site)
	{
		m_site = site;
		Initialize(site);
	}

	private void Initialize(SPSite site)
	{
		if (site == null)
		{
			throw new NotSupportedException();
		}
		SPHubSite.VerifyHubSiteFeatureSupportedThrow(site.SiteSubscription);
		m_spSiteSubscriptionId = ((site.SiteSubscription != null) ? site.SiteSubscription.Id.Id : Guid.Empty);
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
	public static SPHubSiteCollection Load()
	{
		return new SPHubSiteCollection();
	}

	[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	public SPHubSite Create([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPHubSiteCreationInformation parameters)
	{
		SPHubSite sPHubSite = null;
		if (ContextSite == null)
		{
			throw new NotSupportedException();
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AddHubSite", TaggingUtilities.ReserveTag(24405004u), TaggingUtilities.ReserveTag(24405005u), TaggingUtilities.ReserveTag(24405006u));
		if (parameters == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405007u), "Invalid parameters.");
			throw new ArgumentNullException("parameters");
		}
		if (!SPHubSite.IsCurrentUserAdministrator())
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405008u), "Access denied.");
			throw new UnauthorizedAccessException();
		}
		SPList hubSitesList = GetHubSitesList(fCreateHubSitesList: true);
		if (hubSitesList == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405009u), "No hub sites list found.");
			throw new InvalidOperationException();
		}
		if (hubSitesList.ItemCount >= 50)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34627856u), "Max HubSite count has been reached.");
			throw new SPException(SPResource.GetString("MaxHubSiteLimitReached"));
		}
		sPHubSite = SPHubSite.Create(this, hubSitesList, parameters);
		if (m_hubSites != null)
		{
			m_hubSites.Add(sPHubSite);
			m_fDirty = true;
		}
		sPReliabilityMonitor.Success();
		return sPHubSite;
	}

	internal void Delete(SPHubSite hubSite)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("DeleteHubSite", TaggingUtilities.ReserveTag(24405010u), TaggingUtilities.ReserveTag(24405011u), TaggingUtilities.ReserveTag(24405012u));
		if (hubSite == null)
		{
			throw new ArgumentNullException("hubSite");
		}
		if (!SPHubSite.IsCurrentUserAdministrator())
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405017u), "Access denied.");
			throw new UnauthorizedAccessException();
		}
		SPListItem listItemById = GetListItemById(hubSite.ID);
		if (listItemById == null)
		{
			throw new ResourceNotFoundException();
		}
		listItemById.Delete();
		listItemById = null;
		Remove(hubSite);
		sPReliabilityMonitor.Success();
	}

	internal bool Remove(SPHubSite hubSite)
	{
		bool result = false;
		if (m_hubSites != null && m_hubSites.Remove(hubSite))
		{
			m_fDirty = true;
			result = true;
		}
		return result;
	}

	[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read, IsBeta = true)]
	internal SPHubSite GetById(Guid hubSiteId)
	{
		SPHubSite sPHubSite = this[hubSiteId];
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.HubSitesMultiGeo) && updateHubSiteByProxyRequest)
		{
			updateHubSiteByProxyRequest = false;
			return sPHubSite;
		}
		if (sPHubSite == null)
		{
			throw new ResourceNotFoundException();
		}
		if (!SPKillSwitch.IsActivated(SPSite.FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch") && !sPHubSite.AvailableToCurrentUser)
		{
			if (SPKillSwitch.IsActivated(CheckForSiteAdminKillSwitch, "04/11/2018", "FixHubPermissionsKillSwitch2"))
			{
				throw new UnauthorizedAccessException();
			}
			using SPSite sPSite = new SPSite(sPHubSite.SiteId);
			if (!sPSite.UserIsSiteAdminInSystem)
			{
				throw new UnauthorizedAccessException();
			}
		}
		return sPHubSite;
	}

	internal override void Undirty()
	{
		m_hubSites = null;
		EnsureHubSitesData();
	}

	internal bool CurrentUserHasMembership(Guid membershipID)
	{
		if (m_currentUserMemberships == null)
		{
			m_currentUserMemberships = new HashSet<Guid>();
		}
		return m_currentUserMemberships.Contains(membershipID);
	}

	internal override object ItemAtIndex(int iIndex)
	{
		EnsureHubSitesData();
		if (iIndex < 0 || iIndex >= Count)
		{
			throw new IndexOutOfRangeException();
		}
		if (m_hubSites == null)
		{
			return null;
		}
		return m_hubSites[iIndex];
	}

	internal SPListItem GetListItemById(Guid hubSiteId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetListItemById", TaggingUtilities.ReserveTag(24405013u), TaggingUtilities.ReserveTag(24405014u), TaggingUtilities.ReserveTag(24405015u));
		if (hubSiteId == Guid.Empty)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405016u), "Invalid hub site ID.");
			throw new ArgumentException("hubSiteId");
		}
		SPList hubSitesList = GetHubSitesList();
		if (hubSitesList == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405018u), "No hub sites list found.");
			throw new ResourceNotFoundException();
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name='HubSiteID'/><Value Type='Text'>" + hubSiteId.ToString() + "</Value></Eq></Where>";
		sPQuery.RowLimit = 1u;
		SPListItemCollection items = hubSitesList.GetItems(sPQuery);
		if (items.Count != 1)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405019u), "Hub site not found.");
			return null;
		}
		sPReliabilityMonitor.Success();
		return items[0];
	}

	internal static HttpWebRequest CreateProxyRequestToDefaultInstanceRootSite(string requestAPI, string requestMethod = null, string acceptTypes = null, string contentType = null, string postData = null, bool preventLoopback = true)
	{
		ULS.SendTraceTag(36739149u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Current instance is not default instance, creating proxy request {0}", requestAPI);
		return null;
	}

	internal static HttpWebRequest CreateProxyRequest(Uri proxyRequestUri, string requestMethod = null, string acceptTypes = null, string contentType = null, string postData = null, bool preventLoopback = true)
	{
		if (proxyRequestUri == null)
		{
			throw new ArgumentNullException();
		}
		HttpWebRequest httpWebRequest = SPWebRequest.SafeCreateXGeo(proxyRequestUri, SPContext.Current, typeof(SPHubSiteCollection), "static", HttpContext.Current.Request, preventLoopback);
		if (!string.IsNullOrEmpty(requestMethod))
		{
			httpWebRequest.Method = requestMethod;
		}
		if (!string.IsNullOrEmpty(acceptTypes))
		{
			httpWebRequest.Accept = acceptTypes;
		}
		if (!string.IsNullOrEmpty(contentType))
		{
			httpWebRequest.ContentType = contentType;
		}
		if (httpWebRequest.Method == "POST" && !string.IsNullOrEmpty(postData))
		{
			byte[] bytes = Encoding.UTF8.GetBytes(postData);
			httpWebRequest.ContentLength = bytes.Length;
			using Stream stream = httpWebRequest.GetRequestStream();
			stream.Write(bytes, 0, bytes.Length);
		}
		return httpWebRequest;
	}

	internal static string ParseWebExceptionErrorMessage(WebException ex)
	{
		if (ex.Response != null)
		{
			try
			{
				using StreamReader streamReader = new StreamReader(ex.Response.GetResponseStream(), Encoding.UTF8);
				JObject val = JObject.Parse(streamReader.ReadToEnd());
				return (string)val["odata.error"][(object)"message"][(object)"value"];
			}
			catch (Exception)
			{
				return ex.Message;
			}
		}
		return ex.Message;
	}

	private SPList GetHubSitesList(bool fCreateHubSitesList = false)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetHubSitesList", TaggingUtilities.ReserveTag(24405020u), TaggingUtilities.ReserveTag(24405021u), TaggingUtilities.ReserveTag(24405022u));
		SPWeb sPWeb = null;
		if (m_spSiteSubscriptionId != Guid.Empty)
		{
			SPTenantStore sPTenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(m_spSiteSubscriptionId, useTenantStoreCache: false);
			if (sPTenantStore == null)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405023u), "No tenant store found.");
				return null;
			}
			sPWeb = sPTenantStore.FundamentalWeb;
		}
		else if (ContextSite != null && !SPFarm.IsSPO)
		{
			sPWeb = ContextSite.WebApplication.Sites[ContextSite.ServerUrl].RootWeb;
		}
		if (sPWeb == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405024u), "No fundamental web found.");
			return null;
		}
		if (sPWeb.Site.Features[HUBSITES_LIST_FEATURE_GUID] == null)
		{
			if (!fCreateHubSitesList)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405025u), "No hub sites list found.");
				return null;
			}
			sPWeb.Site.Features.Add(HUBSITES_LIST_FEATURE_GUID, force: true);
		}
		SPList sPList = sPWeb.Lists.TryGetList("HubSites");
		if (sPList == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405026u), "No hub sites list found.");
		}
		else
		{
			sPReliabilityMonitor.Success();
		}
		return sPList;
	}

	private void EnsureHubSitesData(bool fCreateHubSitesList = false)
	{
		if (m_hubSites != null)
		{
			return;
		}
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("EnsureHubSitesData", TaggingUtilities.ReserveTag(24405027u), TaggingUtilities.ReserveTag(24405056u), TaggingUtilities.ReserveTag(24405057u));
		SPList hubSitesList = GetHubSitesList(fCreateHubSitesList);
		if (hubSitesList == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405058u), "No hub sites list found.");
			return;
		}
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<OrderBy><FieldRef Name=\"Title\"></FieldRef></OrderBy>";
		sPQuery.RowLimit = 5000u;
		SPListItemCollection items = hubSitesList.GetItems(sPQuery);
		m_hubSites = new List<SPHubSite>(items.Count);
		bool flag = items.Count > 0 && SPHubSite.IsCurrentUserAdministrator();
		foreach (SPListItem item in items)
		{
			SPHubSite sPHubSite = new SPHubSite(this, item);
			if (flag || sPHubSite.AvailableToCurrentUser)
			{
				m_hubSites.Add(sPHubSite);
			}
		}
		m_fDirty = false;
		sPReliabilityMonitor.Success();
	}

	private string GetRequestContents(HttpRequest Request)
	{
		using Stream stream = Request.GetBufferlessInputStream();
		using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
		return streamReader.ReadToEnd();
	}
}
