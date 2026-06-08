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

namespace Microsoft.SharePoint
{
	// Token: 0x020014BD RID: 5309
	[ClientCallableType(Name = "HubSites", ServerTypeId = "{7892C6E1-F09E-4C3A-8EBB-B69A553D4736}", CollectionChildItemType = typeof(SPHubSite), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", ClientLibraryTargets = ClientLibraryTargets.RESTful, SampleUrl = "{apiroot}/HubSites", IsBeta = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPHubSiteCollection : SPBaseCollection, IEnumerable
	{
		// Token: 0x0600D71F RID: 55071 RVA: 0x0054F39C File Offset: 0x0054D59C
		[ClientCallableMethod(RequiredRight = ResourceRight.None, IsBeta = true)]
		public SPHubSiteCollection()
		{
			if (SPContext.Current == null || SPContext.Current.Site == null)
			{
				throw new NotSupportedException();
			}
			this.Initialize(SPContext.Current.Site);
		}

		// Token: 0x0600D720 RID: 55072 RVA: 0x0054F3F8 File Offset: 0x0054D5F8
		internal SPHubSiteCollection(Guid spSiteSubscriptionId)
		{
			this.m_spSiteSubscriptionId = spSiteSubscriptionId;
		}

		// Token: 0x0600D721 RID: 55073 RVA: 0x0054F427 File Offset: 0x0054D627
		internal SPHubSiteCollection(SPSite site)
		{
			this.m_site = site;
			this.Initialize(site);
		}

		// Token: 0x0600D722 RID: 55074 RVA: 0x0054F45D File Offset: 0x0054D65D
		private void Initialize(SPSite site)
		{
			if (site == null)
			{
				throw new NotSupportedException();
			}
			SPHubSite.VerifyHubSiteFeatureSupportedThrow(site.SiteSubscription);
			this.m_spSiteSubscriptionId = ((site.SiteSubscription != null) ? site.SiteSubscription.Id.Id : Guid.Empty);
		}

		// Token: 0x170041C8 RID: 16840
		// (get) Token: 0x0600D723 RID: 55075 RVA: 0x0054F498 File Offset: 0x0054D698
		[ClientCallableProperty(ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal static bool CanCreate
		{
			get
			{
				return SPHubSite.IsCurrentUserAdministrator();
			}
		}

		// Token: 0x0600D724 RID: 55076 RVA: 0x0054F49F File Offset: 0x0054D69F
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Read, IsBeta = true)]
		public static SPHubSiteCollection Load()
		{
			return new SPHubSiteCollection();
		}

		// Token: 0x0600D725 RID: 55077 RVA: 0x0054F4A8 File Offset: 0x0054D6A8
		[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		public SPHubSite Create([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPHubSiteCreationInformation parameters)
		{
			SPHubSite sphubSite = null;
			if (this.ContextSite == null)
			{
				throw new NotSupportedException();
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AddHubSite", TaggingUtilities.ReserveTag(24405004U), TaggingUtilities.ReserveTag(24405005U), TaggingUtilities.ReserveTag(24405006U), SPLogType.Engagement, null))
			{
				if (parameters == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405007U), "Invalid parameters.", null);
					throw new ArgumentNullException("parameters");
				}
				if (!SPHubSite.IsCurrentUserAdministrator())
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405008U), "Access denied.", null);
					throw new UnauthorizedAccessException();
				}
				SPList hubSitesList = this.GetHubSitesList(true);
				if (hubSitesList == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405009U), "No hub sites list found.", null);
					throw new InvalidOperationException();
				}
				if (hubSitesList.ItemCount >= 50)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(34627856U), "Max HubSite count has been reached.", null);
					throw new SPException(SPResource.GetString("MaxHubSiteLimitReached", new object[0]));
				}
				sphubSite = SPHubSite.Create(this, hubSitesList, parameters);
				if (this.m_hubSites != null)
				{
					this.m_hubSites.Add(sphubSite);
					this.m_fDirty = true;
				}
				spreliabilityMonitor.Success(null);
			}
			return sphubSite;
		}

		// Token: 0x0600D726 RID: 55078 RVA: 0x0054F5DC File Offset: 0x0054D7DC
		internal void Delete(SPHubSite hubSite)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("DeleteHubSite", TaggingUtilities.ReserveTag(24405010U), TaggingUtilities.ReserveTag(24405011U), TaggingUtilities.ReserveTag(24405012U), SPLogType.Engagement, null))
			{
				if (hubSite == null)
				{
					throw new ArgumentNullException("hubSite");
				}
				if (!SPHubSite.IsCurrentUserAdministrator())
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405017U), "Access denied.", null);
					throw new UnauthorizedAccessException();
				}
				SPListItem listItemById = this.GetListItemById(hubSite.ID);
				if (listItemById == null)
				{
					throw new ResourceNotFoundException();
				}
				listItemById.Delete();
				this.Remove(hubSite);
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0600D727 RID: 55079 RVA: 0x0054F690 File Offset: 0x0054D890
		internal bool Remove(SPHubSite hubSite)
		{
			bool flag = false;
			if (this.m_hubSites != null && this.m_hubSites.Remove(hubSite))
			{
				this.m_fDirty = true;
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600D728 RID: 55080 RVA: 0x0054F6C0 File Offset: 0x0054D8C0
		[ClientCallableMethod(CacheReturnValue = true, OperationType = OperationType.Read, IsBeta = true)]
		internal SPHubSite GetById(Guid hubSiteId)
		{
			SPHubSite sphubSite = this[hubSiteId];
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.HubSitesMultiGeo) && this.updateHubSiteByProxyRequest)
			{
				this.updateHubSiteByProxyRequest = false;
				return sphubSite;
			}
			if (sphubSite == null)
			{
				throw new ResourceNotFoundException();
			}
			if (!SPKillSwitch.IsActivated(SPSite.FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch") && !sphubSite.AvailableToCurrentUser)
			{
				if (!SPKillSwitch.IsActivated(this.CheckForSiteAdminKillSwitch, "04/11/2018", "FixHubPermissionsKillSwitch2"))
				{
					using (SPSite spsite = new SPSite(sphubSite.SiteId))
					{
						if (!spsite.UserIsSiteAdminInSystem)
						{
							throw new UnauthorizedAccessException();
						}
						return sphubSite;
					}
				}
				throw new UnauthorizedAccessException();
			}
			return sphubSite;
		}

		// Token: 0x170041C9 RID: 16841
		public SPHubSite this[Guid hubSiteId]
		{
			get
			{
				SPHubSite sphubSite = null;
				SPListItem listItemById = this.GetListItemById(hubSiteId);
				if (listItemById != null)
				{
					sphubSite = new SPHubSite(this, listItemById);
				}
				return sphubSite;
			}
		}

		// Token: 0x170041CA RID: 16842
		// (get) Token: 0x0600D72A RID: 55082 RVA: 0x0054F79F File Offset: 0x0054D99F
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureHubSitesData(false);
				if (this.m_hubSites == null)
				{
					return 0;
				}
				return this.m_hubSites.Count;
			}
		}

		// Token: 0x170041CB RID: 16843
		// (get) Token: 0x0600D72B RID: 55083 RVA: 0x0054F7BD File Offset: 0x0054D9BD
		private SPSite ContextSite
		{
			get
			{
				SPSite spsite;
				if ((spsite = this.m_site) == null)
				{
					if (SPContext.Current == null)
					{
						return null;
					}
					spsite = SPContext.Current.Site;
				}
				return spsite;
			}
		}

		// Token: 0x170041CC RID: 16844
		// (get) Token: 0x0600D72C RID: 55084 RVA: 0x0054F7DC File Offset: 0x0054D9DC
		internal override bool IsDirty
		{
			get
			{
				return this.m_fDirty;
			}
		}

		// Token: 0x0600D72D RID: 55085 RVA: 0x0054F7E4 File Offset: 0x0054D9E4
		internal override void Undirty()
		{
			this.m_hubSites = null;
			this.EnsureHubSitesData(false);
		}

		// Token: 0x170041CD RID: 16845
		// (get) Token: 0x0600D72E RID: 55086 RVA: 0x0054F7F4 File Offset: 0x0054D9F4
		internal bool AllowGroupsInHubSiteTargets
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600D72F RID: 55087 RVA: 0x0054F7F7 File Offset: 0x0054D9F7
		internal bool CurrentUserHasMembership(Guid membershipID)
		{
			if (this.m_currentUserMemberships == null)
			{
				this.m_currentUserMemberships = new HashSet<Guid>();
			}
			return this.m_currentUserMemberships.Contains(membershipID);
		}

		// Token: 0x0600D730 RID: 55088 RVA: 0x0054F818 File Offset: 0x0054DA18
		internal override object ItemAtIndex(int iIndex)
		{
			this.EnsureHubSitesData(false);
			if (iIndex < 0 || iIndex >= this.Count)
			{
				throw new IndexOutOfRangeException();
			}
			if (this.m_hubSites == null)
			{
				return null;
			}
			return this.m_hubSites[iIndex];
		}

		// Token: 0x0600D731 RID: 55089 RVA: 0x0054F84C File Offset: 0x0054DA4C
		internal SPListItem GetListItemById(Guid hubSiteId)
		{
			SPListItem splistItem;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetListItemById", TaggingUtilities.ReserveTag(24405013U), TaggingUtilities.ReserveTag(24405014U), TaggingUtilities.ReserveTag(24405015U), SPLogType.Engagement, null))
			{
				if (hubSiteId == Guid.Empty)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405016U), "Invalid hub site ID.", null);
					throw new ArgumentException("hubSiteId");
				}
				SPList hubSitesList = this.GetHubSitesList(false);
				if (hubSitesList == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405018U), "No hub sites list found.", null);
					throw new ResourceNotFoundException();
				}
				SPListItemCollection items = hubSitesList.GetItems(new SPQuery
				{
					Query = "<Where><Eq><FieldRef Name='HubSiteID'/><Value Type='Text'>" + hubSiteId.ToString() + "</Value></Eq></Where>",
					RowLimit = 1U
				});
				if (items.Count != 1)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24405019U), "Hub site not found.", null);
					splistItem = null;
				}
				else
				{
					spreliabilityMonitor.Success(null);
					splistItem = items[0];
				}
			}
			return splistItem;
		}

		// Token: 0x0600D732 RID: 55090 RVA: 0x0054F964 File Offset: 0x0054DB64
		internal static HttpWebRequest CreateProxyRequestToDefaultInstanceRootSite(string requestAPI, string requestMethod = null, string acceptTypes = null, string contentType = null, string postData = null, bool preventLoopback = true)
		{
			ULS.SendTraceTag(36739149U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Current instance is not default instance, creating proxy request {0}", new object[] { requestAPI });
			return null;
		}

		// Token: 0x0600D733 RID: 55091 RVA: 0x0054F998 File Offset: 0x0054DB98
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
				httpWebRequest.ContentLength = (long)bytes.Length;
				using (Stream requestStream = httpWebRequest.GetRequestStream())
				{
					requestStream.Write(bytes, 0, bytes.Length);
				}
			}
			return httpWebRequest;
		}

		// Token: 0x0600D734 RID: 55092 RVA: 0x0054FA6C File Offset: 0x0054DC6C
		internal static string ParseWebExceptionErrorMessage(WebException ex)
		{
			string text;
			if (ex.Response != null)
			{
				try
				{
					using (StreamReader streamReader = new StreamReader(ex.Response.GetResponseStream(), Encoding.UTF8))
					{
						JObject jobject = JObject.Parse(streamReader.ReadToEnd());
						text = (string)jobject["odata.error"]["message"]["value"];
					}
					return text;
				}
				catch (Exception)
				{
					return ex.Message;
				}
			}
			text = ex.Message;
			return text;
		}

		// Token: 0x0600D735 RID: 55093 RVA: 0x0054FB04 File Offset: 0x0054DD04
		private SPList GetHubSitesList(bool fCreateHubSitesList = false)
		{
			SPList splist;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetHubSitesList", TaggingUtilities.ReserveTag(24405020U), TaggingUtilities.ReserveTag(24405021U), TaggingUtilities.ReserveTag(24405022U), SPLogType.Engagement, null))
			{
				SPWeb spweb = null;
				if (this.m_spSiteSubscriptionId != Guid.Empty)
				{
					SPTenantStore sptenantStore = SPTenantStore.TryLoadFromSiteSubscriptionId(this.m_spSiteSubscriptionId, false);
					if (sptenantStore == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405023U), "No tenant store found.", null);
						return null;
					}
					spweb = sptenantStore.FundamentalWeb;
				}
				else if (this.ContextSite != null && !SPFarm.IsSPO)
				{
					spweb = this.ContextSite.WebApplication.Sites[this.ContextSite.ServerUrl].RootWeb;
				}
				if (spweb == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405024U), "No fundamental web found.", null);
					splist = null;
				}
				else
				{
					if (spweb.Site.Features[this.HUBSITES_LIST_FEATURE_GUID] == null)
					{
						if (!fCreateHubSitesList)
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405025U), "No hub sites list found.", null);
							return null;
						}
						spweb.Site.Features.Add(this.HUBSITES_LIST_FEATURE_GUID, true);
					}
					SPList splist2 = spweb.Lists.TryGetList("HubSites");
					if (splist2 == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405026U), "No hub sites list found.", null);
					}
					else
					{
						spreliabilityMonitor.Success(null);
					}
					splist = splist2;
				}
			}
			return splist;
		}

		// Token: 0x0600D736 RID: 55094 RVA: 0x0054FC8C File Offset: 0x0054DE8C
		private void EnsureHubSitesData(bool fCreateHubSitesList = false)
		{
			if (this.m_hubSites != null)
			{
				return;
			}
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("EnsureHubSitesData", TaggingUtilities.ReserveTag(24405027U), TaggingUtilities.ReserveTag(24405056U), TaggingUtilities.ReserveTag(24405057U), SPLogType.Engagement, null))
			{
				SPList hubSitesList = this.GetHubSitesList(fCreateHubSitesList);
				if (hubSitesList == null)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24405058U), "No hub sites list found.", null);
				}
				else
				{
					SPListItemCollection items = hubSitesList.GetItems(new SPQuery
					{
						Query = "<OrderBy><FieldRef Name=\"Title\"></FieldRef></OrderBy>",
						RowLimit = 5000U
					});
					this.m_hubSites = new List<SPHubSite>(items.Count);
					bool flag = items.Count > 0 && SPHubSite.IsCurrentUserAdministrator();
					foreach (object obj in items)
					{
						SPListItem splistItem = (SPListItem)obj;
						SPHubSite sphubSite = new SPHubSite(this, splistItem);
						if (flag || sphubSite.AvailableToCurrentUser)
						{
							this.m_hubSites.Add(sphubSite);
						}
					}
					this.m_fDirty = false;
					spreliabilityMonitor.Success(null);
				}
			}
		}

		// Token: 0x0600D737 RID: 55095 RVA: 0x0054FDD0 File Offset: 0x0054DFD0
		private string GetRequestContents(HttpRequest Request)
		{
			string text;
			using (Stream bufferlessInputStream = Request.GetBufferlessInputStream())
			{
				using (StreamReader streamReader = new StreamReader(bufferlessInputStream, Encoding.UTF8))
				{
					text = streamReader.ReadToEnd();
				}
			}
			return text;
		}

		// Token: 0x040087D0 RID: 34768
		private const string HUBSITES_LIST_NAME = "HubSites";

		// Token: 0x040087D1 RID: 34769
		private const string HUBSITES_API = "/_api/HubSites";

		// Token: 0x040087D2 RID: 34770
		private const string GET_HUBSITES_BY_ID_API = "/_api/HubSites/GetById(hubSiteId='{0}')";

		// Token: 0x040087D3 RID: 34771
		private const string GET_REQUEST = "GET";

		// Token: 0x040087D4 RID: 34772
		private const string POST_REQUEST = "POST";

		// Token: 0x040087D5 RID: 34773
		private const string ODATA_NO_METADATA = "odata=nometadata";

		// Token: 0x040087D6 RID: 34774
		private const string ODATA_VERBOSE = "odata=verbose";

		// Token: 0x040087D7 RID: 34775
		private const string APPLICATION_JSON = "application/json";

		// Token: 0x040087D8 RID: 34776
		private const int MAX_ROW_LIMIT = 5000;

		// Token: 0x040087D9 RID: 34777
		private readonly Guid HUBSITES_LIST_FEATURE_GUID = new Guid("6510CCF0-5492-40DE-AE3A-4E36CD1EC2E5");

		// Token: 0x040087DA RID: 34778
		private Guid m_spSiteSubscriptionId;

		// Token: 0x040087DB RID: 34779
		private List<SPHubSite> m_hubSites;

		// Token: 0x040087DC RID: 34780
		private HashSet<Guid> m_currentUserMemberships;

		// Token: 0x040087DD RID: 34781
		private SPSite m_site;

		// Token: 0x040087DE RID: 34782
		private bool m_fDirty;

		// Token: 0x040087DF RID: 34783
		private bool updateHubSiteByProxyRequest;

		// Token: 0x040087E0 RID: 34784
		private readonly Guid CheckForSiteAdminKillSwitch = new Guid("C0A09C21-5F11-4264-9143-AFE8B32AA4BC");
	}
}
