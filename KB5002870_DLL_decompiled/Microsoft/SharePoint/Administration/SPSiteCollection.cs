using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration.Backup;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPSiteCollection : SPBaseCollection, IEnumerable<SPSite>, ICollection, IEnumerable
{
	internal enum Scope
	{
		WebApplication,
		ContentDatabase
	}

	internal enum CollectionType
	{
		All,
		Redirected,
		NonRedirected,
		Upgraded
	}

	private enum SPSiteAllowUnsafeUpdateTargetLevel
	{
		SiteLevelOnly,
		SiteRootWebLevelOnly,
		BothSiteAndRootWebLevels
	}

	private SPWebApplication m_Application;

	private SPUrlZone m_Zone;

	private SPContentDatabase m_Database;

	private IList<string> m_Names;

	private bool m_bInited;

	private static readonly Guid s_UseEnhancedUserKeyPipeline = new Guid("88D08A9D-059A-43DC-A8D2-4C578BA7E98F");

	private static readonly Guid s_UseSPVersionCompatLevel = new Guid("bff21322-2b51-4157-b1d4-5796e028cfc0");

	private Scope m_Scope;

	private CollectionType m_CollectionType;

	private static readonly Guid s_ShouldUseMonitorForDatabaseSelection = new Guid("bcb2b2a1-06f1-47b2-8cc3-1da4d79e5ed9");

	public string[] Names
	{
		get
		{
			EnsureSiteCollection();
			if (m_Names is List<string> list)
			{
				return list.ToArray();
			}
			string[] array = new string[m_Names.Count];
			m_Names.CopyTo(array, 0);
			return array;
		}
	}

	internal override bool IsDirty => !m_bInited;

	[Obsolete]
	public SPVirtualServer VirtualServer => new SPVirtualServer(m_Application, m_Zone);

	public SPWebApplication WebApplication => m_Application;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			EnsureSiteCollection();
			return m_Names.Count;
		}
	}

	public SPSite this[int index]
	{
		get
		{
			EnsureSiteCollection();
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			return this[m_Names[index]];
		}
	}

	public SPSite this[string strSiteName]
	{
		get
		{
			if (strSiteName == null)
			{
				throw new ArgumentNullException("strSiteName");
			}
			Uri uri = WebApplication.GetResponseUri(m_Zone, strSiteName);
			ValidateSiteUrl(uri);
			SPSite sPSite = null;
			try
			{
				if (!IsAttached)
				{
					bool isHostHeader = false;
					bool flag = strSiteName.IndexOf("://", StringComparison.Ordinal) >= 0;
					if (!string.IsNullOrEmpty(strSiteName) && !SPUtilityInternal.StsStartsWith(strSiteName, "/") && !flag)
					{
						uri = new Uri(uri.Scheme + "://" + strSiteName);
						isHostHeader = true;
					}
					else if (flag)
					{
						isHostHeader = SPUnattachedDatabaseUtility.IsHostHeaderUrl(WebApplication, uri);
					}
					return new SPSite(m_Database, uri, isHostHeader);
				}
				sPSite = new SPSite(WebApplication.Farm, uri, contextSite: false);
				if (m_Scope == Scope.ContentDatabase)
				{
					if (m_Database.Id != sPSite.ContentDatabaseId)
					{
						sPSite = null;
					}
				}
				else if (m_Scope == Scope.WebApplication && sPSite.WebApplication.Id != WebApplication.Id)
				{
					sPSite = null;
				}
			}
			catch (FileNotFoundException)
			{
				sPSite = null;
			}
			return sPSite;
		}
	}

	internal bool IsAttached
	{
		get
		{
			if (m_Database != null && !m_Database.IsAttachedToFarm)
			{
				string output = $"Database [{m_Database.Id}] is not attached to farm {m_Database.Farm.Id}.";
				ULS.SendTraceTag(23369564u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output);
				return false;
			}
			return true;
		}
	}

	internal SPSiteCollection(SPContentDatabase database, SPUrlZone urlZone)
		: this(database, urlZone, CollectionType.NonRedirected)
	{
	}

	internal SPSiteCollection(SPContentDatabase database, SPUrlZone urlZone, CollectionType collectionType)
	{
		m_Scope = Scope.ContentDatabase;
		m_Database = database;
		m_Application = database.WebApplication;
		m_Zone = urlZone;
		m_CollectionType = collectionType;
	}

	internal SPSiteCollection(SPWebApplication webApplication, SPUrlZone zone)
		: this(webApplication, zone, CollectionType.NonRedirected)
	{
	}

	internal SPSiteCollection(SPWebApplication webApplication, SPUrlZone zone, CollectionType collectionType)
	{
		m_Scope = Scope.WebApplication;
		m_Application = webApplication;
		m_Zone = zone;
		m_CollectionType = collectionType;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		EnsureSiteCollection();
		return this[iIndex];
	}

	internal override void Undirty()
	{
		EnsureSiteCollection();
	}

	public SPSite Add(string siteUrl, string ownerLogin, string ownerEmail)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.LCID = (uint)SPGlobal.ServerCulture.LCID;
		sPSiteCollectionAddParameters.WebTemplate = "STS";
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerLogin;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, bool useHostHeaderAsSiteName)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = useHostHeaderAsSiteName;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(string siteUrl, string title, string description, uint nLCID, int compatibiliyLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, bool useHostHeaderAsSiteName)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = compatibiliyLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = useHostHeaderAsSiteName;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, bool useHostHeaderAsSiteName)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = useHostHeaderAsSiteName;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, bool useHostHeaderAsSiteName)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = useHostHeaderAsSiteName;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.DatabaseServer = databaseServer;
		sPSiteCollectionAddParameters.DatabaseName = databaseName;
		sPSiteCollectionAddParameters.UserName = userName;
		sPSiteCollectionAddParameters.Password = password;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.DatabaseServer = databaseServer;
		sPSiteCollectionAddParameters.DatabaseName = databaseName;
		sPSiteCollectionAddParameters.UserName = userName;
		sPSiteCollectionAddParameters.Password = password;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.DatabaseServer = databaseServer;
		sPSiteCollectionAddParameters.DatabaseName = databaseName;
		sPSiteCollectionAddParameters.UserName = userName;
		sPSiteCollectionAddParameters.Password = password;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.DatabaseServer = databaseServer;
		sPSiteCollectionAddParameters.DatabaseName = databaseName;
		sPSiteCollectionAddParameters.UserName = userName;
		sPSiteCollectionAddParameters.Password = password;
		return Add(sPSiteCollectionAddParameters);
	}

	internal SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password, string strQuotaTemplate, string sscRootWebUrl, bool bUseHostHeaderAsSiteName)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.DatabaseServer = databaseServer;
		sPSiteCollectionAddParameters.DatabaseName = databaseName;
		sPSiteCollectionAddParameters.UserName = userName;
		sPSiteCollectionAddParameters.Password = password;
		sPSiteCollectionAddParameters.QuotaTemplate = strQuotaTemplate;
		sPSiteCollectionAddParameters.SSCRootWebUrl = sscRootWebUrl;
		sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = bUseHostHeaderAsSiteName;
		return Add(sPSiteCollectionAddParameters);
	}

	internal SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password, string strQuotaTemplate, string sscRootWebUrl, bool bUseHostHeaderAsSiteName)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.DatabaseServer = databaseServer;
		sPSiteCollectionAddParameters.DatabaseName = databaseName;
		sPSiteCollectionAddParameters.UserName = userName;
		sPSiteCollectionAddParameters.Password = password;
		sPSiteCollectionAddParameters.QuotaTemplate = strQuotaTemplate;
		sPSiteCollectionAddParameters.SSCRootWebUrl = sscRootWebUrl;
		sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = bUseHostHeaderAsSiteName;
		return Add(sPSiteCollectionAddParameters);
	}

	internal static void ValidateSiteCompatibilityLevel(SPWebApplication application, SPSiteSubscription siteSubscription, int compatibilityLevel)
	{
		if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
		{
			throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", compatibilityLevel));
		}
		SPCompatibilityRange sPCompatibilityRange = null;
		if (siteSubscription != null)
		{
			sPCompatibilityRange = SPTenantAdmin.GetEffectiveCompatibilityRange(application, siteSubscription);
			if (!sPCompatibilityRange.IsValid(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("UnsupportedCompatibilityLevelSiteSubscription", compatibilityLevel, siteSubscription.Id, sPCompatibilityRange.Serialize()));
			}
		}
		else if (application != null)
		{
			sPCompatibilityRange = application.CompatibilityRange;
			if (!sPCompatibilityRange.IsValid(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("UnsupportedCompatibilityLevelWebApp", compatibilityLevel, application.Id, sPCompatibilityRange.Serialize()));
			}
		}
	}

	internal static void ValidateSiteUrlEx(SPWebApplication application, SPUrlZone zone, ref string siteUrl, bool useHostHeaderAsSiteName, out Uri fullUri, out string strFullUrl)
	{
		string text = siteUrl;
		int num;
		if (SPUtilityInternal.StsStartsWith(text, "http://"))
		{
			text = text.Substring(7);
			if ((num = text.IndexOf(':')) > 0)
			{
				text = text.Substring(num + 1);
			}
			if ((num = text.IndexOf('/')) > 0)
			{
				text = text.Substring(num);
			}
		}
		else if (SPUtilityInternal.StsStartsWith(text, "https://"))
		{
			text = text.Substring(8);
			if ((num = text.IndexOf(':')) > 0)
			{
				text = text.Substring(num + 1);
			}
			if ((num = text.IndexOf('/')) > 0)
			{
				text = text.Substring(num);
			}
		}
		if ((num = SPUtilityInternal.IndexOfIllegalCharInUrlPath(text, allowPoundPercent: false)) >= 0)
		{
			throw new SPException(SPResource.GetString("ContainsIllegalChar", text, text[num]));
		}
		if (!useHostHeaderAsSiteName)
		{
			fullUri = application.GetResponseUri(zone, siteUrl);
		}
		else
		{
			fullUri = new Uri(siteUrl);
			if (fullUri.IsLoopback)
			{
				throw new ArgumentException(SPResource.GetString("HostHeaderModeUrlCannotContainLoopbackAddress", fullUri.OriginalString));
			}
			if (SPAlternateUrl.Lookup(SPAlternateUrl.Canonicalize(fullUri)) != null)
			{
				throw new ArgumentException(SPResource.GetString("HostHeaderModeUrlCannotMatchAlternateAccessUrl", fullUri.OriginalString));
			}
			Uri uri = SPAlternateUrl.Canonicalize(fullUri);
			if (!uri.Equals(fullUri))
			{
				ISPSiteLookupInfo iSPSiteLookupInfo = SPSiteCache.LookupHostHeaderSite(uri, application.Farm);
				if (iSPSiteLookupInfo == null)
				{
					throw new ArgumentException(SPResource.GetString("HostHeaderSiteCreationRequiresExistingHostHeaderRootSite", fullUri.ToString(), uri.ToString()));
				}
			}
		}
		if (useHostHeaderAsSiteName)
		{
			siteUrl = SPHttpUtility.UrlPathDecode(fullUri.OriginalString, allowHashParameter: false);
		}
		else
		{
			siteUrl = SPHttpUtility.UrlPathDecode(fullUri.AbsolutePath, allowHashParameter: false);
		}
		strFullUrl = fullUri.ToString();
		ValidateSiteUrl(fullUri);
		if (application.Prefixes.ContainsWildCardInclusion(siteUrl) || application.WebService.HostHeaderPrefixes.ContainsWildCardInclusion(siteUrl))
		{
			throw new SPException(SPResource.GetString("ContainsReservedName", strFullUrl));
		}
		siteUrl = siteUrl.TrimEnd('/');
		if (string.IsNullOrEmpty(siteUrl))
		{
			siteUrl = "/";
		}
	}

	internal SPSite Add(SPContentDatabase database, SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string quotaTemplate, string sscRootWebUrl, bool useHostHeaderAsSiteName)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.ContentDatabase = database;
		sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.QuotaTemplate = quotaTemplate;
		sPSiteCollectionAddParameters.SSCRootWebUrl = sscRootWebUrl;
		sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = useHostHeaderAsSiteName;
		return Add(sPSiteCollectionAddParameters);
	}

	internal SPSite Add(SPContentDatabase database, SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string quotaTemplate, string sscRootWebUrl, bool useHostHeaderAsSiteName, string denyPermMaskGroupId = null)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.ContentDatabase = database;
		sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.QuotaTemplate = quotaTemplate;
		sPSiteCollectionAddParameters.SSCRootWebUrl = sscRootWebUrl;
		sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = useHostHeaderAsSiteName;
		sPSiteCollectionAddParameters.DenyPermMaskGroupId = denyPermMaskGroupId;
		return Add(sPSiteCollectionAddParameters);
	}

	internal SPSite Add(SPContentDatabase database, SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string quotaTemplate, string sscRootWebUrl, bool useHostHeaderAsSiteName, bool overrideCompatibilityRestriction)
	{
		SPSiteCollectionAddParameters sPSiteCollectionAddParameters = new SPSiteCollectionAddParameters();
		sPSiteCollectionAddParameters.ContentDatabase = database;
		sPSiteCollectionAddParameters.SiteSubscription = siteSubscription;
		sPSiteCollectionAddParameters.SiteUrl = siteUrl;
		sPSiteCollectionAddParameters.Title = title;
		sPSiteCollectionAddParameters.Description = description;
		sPSiteCollectionAddParameters.LCID = nLCID;
		sPSiteCollectionAddParameters.CompatibilityLevel = compatibilityLevel;
		sPSiteCollectionAddParameters.WebTemplate = webTemplate;
		sPSiteCollectionAddParameters.OwnerLogin = ownerLogin;
		sPSiteCollectionAddParameters.OwnerName = ownerName;
		sPSiteCollectionAddParameters.OwnerEmail = ownerEmail;
		sPSiteCollectionAddParameters.SecondaryContactLogin = secondaryContactLogin;
		sPSiteCollectionAddParameters.SecondaryContactName = secondaryContactName;
		sPSiteCollectionAddParameters.SecondaryContactEmail = secondaryContactEmail;
		sPSiteCollectionAddParameters.QuotaTemplate = quotaTemplate;
		sPSiteCollectionAddParameters.SSCRootWebUrl = sscRootWebUrl;
		sPSiteCollectionAddParameters.UseHostHeaderAsSiteName = useHostHeaderAsSiteName;
		sPSiteCollectionAddParameters.OverrideCompatibilityRestriction = overrideCompatibilityRestriction;
		return Add(sPSiteCollectionAddParameters);
	}

	public SPSite Add(SPSiteCollectionAddParameters param)
	{
		bool flag = true;
		try
		{
			return AddInternal(param);
		}
		catch (Exception)
		{
			flag = false;
			throw;
		}
		finally
		{
			string text = string.Format(CultureInfo.InvariantCulture, "Succeeded:{0};CreateFromSiteMaster:{1};EffectiveCreateFromSiteMaster:{2};CreatingSiteMaster:{3};Template:{4};Description:{5}", flag, param.CreateFromSiteMaster, param.EffectiveCreateFromSiteMaster, param.CreatingSiteMaster, string.IsNullOrEmpty(param.WebTemplate) ? "NULL" : param.WebTemplate, string.IsNullOrEmpty(param.Description) ? "NULL" : param.Description);
			ULS.SendMappedEventTag(4297173u, ULSEvent.eventWSSSiteCreationResult, text);
		}
	}

	internal SPSite AddInternal(SPSiteCollectionAddParameters param)
	{
		string name = "Creating SPSite";
		try
		{
			name = string.Format(CultureInfo.InvariantCulture, "Creating SPSite: Title:[{0}];CreateFromSiteMaster:{1};EffectiveCreateFromSiteMaster:{2};CreatingSiteMaster:{3};Template:{4};BatchTableCopy:{6};Description:{5}", param.Title, param.CreateFromSiteMaster, param.EffectiveCreateFromSiteMaster, param.CreatingSiteMaster, string.IsNullOrEmpty(param.WebTemplate) ? "NULL" : param.WebTemplate, string.IsNullOrEmpty(param.Description) ? "NULL" : param.Description, param.BatchTableCopy);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9203871u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception while attempting to create Monitored Scope message: " + ex.ToString());
		}
		using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope(name, TraceSeverity.Medium, new SPSqlQueryCounter(0), new SPRequestUsageCounter(100), new SPServiceCallCounter(int.MaxValue), new SPLockWaitCounter(), new SPCPUCycleCounter(), new SPSiteCreationMonitor());
		DateTime utcNow = DateTime.UtcNow;
		DateTime dateTime = utcNow;
		DateTime dateTime2 = utcNow;
		DateTime dateTime3 = utcNow;
		DateTime dateTime4 = utcNow;
		DateTime dateTime5 = utcNow;
		DateTime dateTime6 = utcNow;
		DateTime dateTime7 = utcNow;
		DateTime dateTime8 = utcNow;
		DateTime dateTime9 = utcNow;
		VerifyAttachState();
		if (!SPKillSwitch.IsActivated(s_UseSPVersionCompatLevel, "2018/04/13", "POP_UseSPVersionCompatLevel"))
		{
			ULS.SendTraceTag(36976024u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "AddInternal: Skipping GetDefaultCompatibilityLevel, using SPVersion.MaxCompatibilityLevel [{0}].  Incoming value is [{1}]", 15, param.CompatibilityLevel);
			param.CompatibilityLevel = 15;
		}
		else
		{
			if (param.CompatibilityLevel == 0)
			{
				param.CompatibilityLevel = Microsoft.SharePoint.Utilities.SPUtility.GetDefaultCompatibilityLevel(WebApplication, param.SiteSubscription);
			}
			if (param.OverrideCompatibilityRestriction)
			{
				if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(param.CompatibilityLevel))
				{
					throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", param.CompatibilityLevel));
				}
				if (!param.CreatingSiteMaster && !WebApplication.Farm.CurrentUserIsAdministrator())
				{
					throw new UnauthorizedAccessException();
				}
			}
			else
			{
				ValidateSiteCompatibilityLevel(WebApplication, param.SiteSubscription, param.CompatibilityLevel);
			}
		}
		string siteUrl = param.SiteUrl;
		string userKey = null;
		string userKey2 = null;
		ValidateSiteUrlEx(WebApplication, m_Zone, ref siteUrl, param.UseHostHeaderAsSiteName, out var fullUri, out var strFullUrl);
		Uri uri = SPAlternateUrl.Canonicalize(fullUri);
		SPContentDatabase sPContentDatabase = param.ContentDatabase;
		if (null == sPContentDatabase)
		{
			if (!string.IsNullOrEmpty(param.DatabaseServer))
			{
				sPContentDatabase = WebApplication.ContentDatabases.Add(param.DatabaseServer, param.DatabaseName, param.UserName, param.Password, 2000, 5000, 0);
				WebApplication.Update();
			}
			else
			{
				sPContentDatabase = GetContentDatabaseForSiteCreation(param.SiteSubscription, param.UseHostHeaderAsSiteName, fullUri);
			}
		}
		dateTime = DateTime.UtcNow;
		bool flag = false;
		if (!(WebApplication is SPAdministrationWebApplication) && WebApplication.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts)
		{
			flag = true;
		}
		param.EffectiveCreateFromSiteMaster = sPContentDatabase.SiteMasterManager.GetEffectiveCreateFromSiteMasterFlag(param.CreateFromSiteMaster, param.WebTemplate, flag, param.CreatingSiteMaster, param.CompatibilityLevel);
		param.SiteDatabaseOnSqlAzure = sPContentDatabase.IsSqlAzure;
		string output = string.Format(CultureInfo.InvariantCulture, "Creating site: Url [{0}] HostHeader [{1}] CreateFromMaster [{2}] EffectiveCreateFromSiteMaster [{3}] Database [{4}]", siteUrl, param.UseHostHeaderAsSiteName, param.CreateFromSiteMaster, param.EffectiveCreateFromSiteMaster, sPContentDatabase.Name);
		ULS.SendTraceTag(959802224u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, output);
		bool isWindowsLegacyAccount = false;
		SPPrincipalInfo sPPrincipalInfo = null;
		if (flag && param.OwnerLogin == "@\\@")
		{
			isWindowsLegacyAccount = true;
		}
		else
		{
			sPPrincipalInfo = ResolvePrincipalForSiteCreation(fullUri, uri, param.OwnerLogin, out isWindowsLegacyAccount, out userKey);
			if (sPPrincipalInfo != null)
			{
				param.OwnerLogin = sPPrincipalInfo.LoginName;
			}
		}
		bool isWindowsLegacyAccount2 = false;
		if (!string.IsNullOrEmpty(param.SecondaryContactLogin))
		{
			if (flag && param.SecondaryContactLogin == "@\\@")
			{
				isWindowsLegacyAccount2 = true;
			}
			else
			{
				sPPrincipalInfo = ResolvePrincipalForSiteCreation(fullUri, uri, param.SecondaryContactLogin, out isWindowsLegacyAccount2, out userKey2);
				if (sPPrincipalInfo != null)
				{
					param.SecondaryContactLogin = sPPrincipalInfo.LoginName;
				}
			}
		}
		try
		{
			Microsoft.SharePoint.Utilities.SPUtility.ValidateFormDigest();
		}
		catch (InvalidOperationException)
		{
		}
		dateTime2 = DateTime.UtcNow;
		bool flag2 = param.SSCRootWebUrl != null;
		SPRequest sPRequest = SPGlobal.CreateSPRequestAndSetIdentity(string.Format(CultureInfo.InvariantCulture, "Site Creation: {0}", new object[1] { siteUrl }), flag2, siteUrl);
		ULS.SendTraceTag(959802225u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating top level site at {0}", strFullUrl);
		Guid guid = WebApplication.ConfigurationDatabase.CreateSite(WebApplication, sPContentDatabase, siteUrl, param.UseHostHeaderAsSiteName);
		dateTime3 = DateTime.UtcNow;
		Version schemaVersion = sPContentDatabase.SchemaVersion;
		int iDatabaseVersionMajor = ((!(schemaVersion == null)) ? schemaVersion.Major : 0);
		int iDatabaseVersionMinor = ((!(schemaVersion == null)) ? schemaVersion.Minor : 0);
		int iDatabaseVersionBuild = ((!(schemaVersion == null)) ? schemaVersion.Build : 0);
		int iDatabaseVersionRevision = ((!(schemaVersion == null)) ? schemaVersion.Revision : 0);
		Version storedProceduresSchemaVersion = sPContentDatabase.StoredProceduresSchemaVersion;
		int iSprocsVersionMajor = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Major : 0);
		int iSprocsVersionMinor = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Minor : 0);
		int iSprocsVersionBuild = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Build : 0);
		int iSprocsVersionRevision = ((!(storedProceduresSchemaVersion == null)) ? storedProceduresSchemaVersion.Revision : 0);
		SPSite sPSite = null;
		bool flag3 = true;
		string bstrSiteSchemaVersion = ((15 != param.CompatibilityLevel) ? SPConstant.WSSv4StartSchemaVersion.ToString() : SPConstant.WSSv5StartSchemaVersion.ToString());
		try
		{
			try
			{
				SPSiteSubscription siteSubscription = param.SiteSubscription;
				string text = string.Empty;
				string text2 = string.Empty;
				HttpContext current = HttpContext.Current;
				if (current != null)
				{
					SPWeb sPWeb = SPControl.TryGetContextWeb(current);
					if (sPWeb != null && sPWeb.PublicPropertiesInited && sPWeb.CurrentUser != null)
					{
						text = sPWeb.CurrentUser.Name;
						text2 = sPWeb.CurrentUser.LoginName;
					}
				}
				else
				{
					WindowsIdentity current2 = WindowsIdentity.GetCurrent();
					if (current2 != null)
					{
						text = current2.Name;
						text2 = current2.Name;
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				string text3 = text;
				text3 = text3.Replace(";", "%3B");
				stringBuilder.Append("Requestor Login: ");
				stringBuilder.Append(text3);
				text3 = text2;
				text3 = text3.Replace(";", "%3B");
				stringBuilder.Append("; Requestor ID: ");
				stringBuilder.Append(text3);
				text3 = ((param.OwnerName == null) ? param.OwnerLogin : param.OwnerName);
				text3 = text3.Replace(";", "%3B");
				stringBuilder.Append("; Admin Login: ");
				stringBuilder.Append(text3);
				text3 = param.OwnerLogin;
				text3 = text3.Replace(";", "%3B");
				stringBuilder.Append("; Admin ID: ");
				stringBuilder.Append(text3);
				text3 = strFullUrl;
				text3 = text3.Replace(";", "%3B");
				stringBuilder.Append("; Site URL: ");
				stringBuilder.Append(text3);
				if (siteSubscription != null)
				{
					stringBuilder.Append("; Tenant ID: ");
					stringBuilder.Append(siteSubscription.Id.Id);
				}
				ULSEvent.eventWSS_AuditSiteCollectionCreated.Send(stringBuilder.ToString());
				if (param.SecondaryContactName != null && param.SecondaryContactLogin != null)
				{
					stringBuilder = new StringBuilder();
					text3 = text;
					text3 = text3.Replace(";", "%3B");
					stringBuilder.Append("Requestor Login: ");
					stringBuilder.Append(text3);
					text3 = text2;
					text3 = text3.Replace(";", "%3B");
					stringBuilder.Append("; Requestor ID: ");
					stringBuilder.Append(text3);
					text3 = param.SecondaryContactName;
					text3 = text3.Replace(";", "%3B");
					stringBuilder.Append("; Admin Login: ");
					stringBuilder.Append(text3);
					text3 = param.SecondaryContactLogin;
					text3 = text3.Replace(";", "%3B");
					stringBuilder.Append("; Admin ID: ");
					stringBuilder.Append(text3);
					text3 = strFullUrl;
					text3 = text3.Replace(";", "%3B");
					stringBuilder.Append("; Site URL: ");
					stringBuilder.Append(text3);
					if (siteSubscription != null)
					{
						stringBuilder.Append("; Tenant ID: ");
						stringBuilder.Append(siteSubscription.Id.Id);
					}
					ULSEvent.eventWSS_AuditSiteCollectionCreated.Send(stringBuilder.ToString());
				}
			}
			catch (Exception)
			{
			}
			SPFeatureActivationContext.Current.Clear();
			SPFeatureActivationContext.Current.WebTemplate = GetFriendlyWebTemplate(param.WebTemplate);
			if (param.CreatingSiteMaster)
			{
				SPFeatureActivationContext.Current.ActivationPhase = SPFeatureActivationPhase.CreatingSiteMaster;
				SPFeatureActivationContext.Current.SiteMasterId = guid;
				if (IsDelayFeatureActivationEnabled(SPFeatureActivationContext.Current.WebTemplate) && SPFarm.CheckFlag((ServerDebugFlags)52013))
				{
					SPFeatureActivationContext.Current.DelayActivateCTypesFeature = true;
				}
			}
			string denyPermMaskGroupId = param.DenyPermMaskGroupId;
			dateTime4 = DateTime.UtcNow;
			if (!flag2)
			{
				sPRequest.CreateSite(WebApplication.Id, strFullUrl, 0, guid, sPContentDatabase.Id, (param.SiteSubscription != null) ? param.SiteSubscription.Id.Id : Guid.Empty, sPContentDatabase.Server, sPContentDatabase.Name, sPContentDatabase.Username, sPContentDatabase.Password, param.Title, param.Description, param.LCID, param.OwnerLogin, userKey, param.OwnerName, param.OwnerEmail, param.SecondaryContactLogin, userKey2, param.SecondaryContactName, param.SecondaryContactEmail, flag, param.UseHostHeaderAsSiteName, iDatabaseVersionMajor, iDatabaseVersionMinor, iDatabaseVersionBuild, iDatabaseVersionRevision, iSprocsVersionMajor, iSprocsVersionMinor, iSprocsVersionBuild, iSprocsVersionRevision, bstrSiteSchemaVersion, param.EffectiveCreateFromSiteMaster, denyPermMaskGroupId, param.DesignPackageId, param.HubSiteId);
				if (!param.UseHostHeaderAsSiteName && WebApplication.AlternateUrls[uri] == null)
				{
					WebApplication.AlternateUrls.Add(new SPAlternateUrl(uri, SPUrlZone.Default));
				}
			}
			else
			{
				sPRequest.SscCreateSite(WebApplication.Id, param.SSCRootWebUrl, strFullUrl, 0, guid, sPContentDatabase.Id, (param.SiteSubscription != null) ? param.SiteSubscription.Id.Id : Guid.Empty, sPContentDatabase.Server, sPContentDatabase.Name, sPContentDatabase.Username, sPContentDatabase.Password, param.Title, param.Description, param.LCID, param.OwnerLogin, userKey, param.OwnerName, param.OwnerEmail, param.SecondaryContactLogin, userKey2, param.SecondaryContactName, param.SecondaryContactEmail, flag, param.UseHostHeaderAsSiteName, iDatabaseVersionMajor, iDatabaseVersionMinor, iDatabaseVersionBuild, iDatabaseVersionRevision, iSprocsVersionMajor, iSprocsVersionMinor, iSprocsVersionBuild, iSprocsVersionRevision, bstrSiteSchemaVersion, param.EffectiveCreateFromSiteMaster, denyPermMaskGroupId, param.DesignPackageId, param.HubSiteId);
			}
			dateTime5 = DateTime.UtcNow;
			if (param.EffectiveCreateFromSiteMaster)
			{
				sPContentDatabase.SiteMasterManager.CopySiteFromSiteMaster(strFullUrl, guid, param, sPMonitoredScope);
			}
			sPSite = new SPSite(WebApplication.Farm, fullUri, contextSite: false);
			dateTime6 = DateTime.UtcNow;
			try
			{
				if (sPSite.HostHeaderIsSiteName)
				{
					SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(uri);
					sPSite.SetHostHeaderSiteScheme(uriScheme, requireFarmAdmin: false);
				}
				if (string.IsNullOrEmpty(param.QuotaTemplate))
				{
					param.QuotaTemplate = WebApplication.DefaultQuotaTemplate;
				}
				SPQuota sPQuota = WebApplication.WebService.QuotaTemplates[param.QuotaTemplate];
				if (!flag2)
				{
					sPSite.Quota = sPQuota;
					sPSite.AdministratorOperationMode = true;
				}
				else
				{
					if (sPQuota == null)
					{
						sPQuota = new SPQuota(sPSite);
						sPQuota.InitializeFromClone(null);
					}
					sPSite.ApplyQuotaForSSC(sPQuota);
				}
				sPSite.SetRequest(sPRequest);
				if (param.ShareByEmailEnabled && !sPSite.ShareByEmailEnabled)
				{
					sPSite.ShareByEmailEnabled = true;
				}
				if (!string.IsNullOrEmpty(param.Classification))
				{
					sPSite.Classification = param.Classification;
				}
				if (!sPSite.ThicketSupportDisabled)
				{
					sPSite.ThicketSupportDisabled = true;
				}
				if (param.SiteSubscription != null && !param.EffectiveCreateFromSiteMaster)
				{
					param.SiteSubscription.Add(sPSite);
				}
				dateTime7 = DateTime.UtcNow;
				if (!param.EffectiveCreateFromSiteMaster && !string.IsNullOrEmpty(param.WebTemplate))
				{
					SPWeb sPWeb2 = null;
					object value = SPThreadContext.Items[SPConstants.CachedProvisioningSPSite];
					try
					{
						if (SPFarm.Joined)
						{
							using SPSite sPSite2 = new SPSite(sPSite.ID, sPSite.SystemAccount.UserToken);
							if (SPFeatureActivationContext.Current.DelayActivateCTypesFeature)
							{
								sPSite2.ContentTypesAndFieldActivationPending = true;
							}
							using SPWeb sPWeb3 = new SPWeb(sPSite2, strFullUrl, bExactWebUrl: true, sPSite2.Request);
							try
							{
								string loginName = sPSite.RootWeb.CurrentUser.LoginName;
								SetSiteTimeZoneWebProperty(sPWeb3, param.TimeZoneId);
								sPSite.RootWeb.Close();
								SPUser sPUser = sPWeb3.SiteUsers[loginName];
								if ((sPSite2.Owner == null || sPUser.ID != sPSite2.Owner.ID) && (sPSite2.SecondaryContact == null || sPUser.ID != sPSite2.SecondaryContact.ID))
								{
									sPWeb3.SiteUsers.Remove(loginName);
								}
							}
							catch (SPException)
							{
							}
							sPWeb3.ApplyWebTemplate(param.WebTemplate);
						}
						else
						{
							sPWeb2 = new SPWeb(sPSite, strFullUrl, bExactWebUrl: true, sPRequest);
							SPThreadContext.Items[SPConstants.CachedProvisioningSPSite] = sPSite;
							SetSiteTimeZoneWebProperty(sPWeb2, param.TimeZoneId);
							sPWeb2.ApplyWebTemplate(param.WebTemplate);
						}
					}
					catch (Exception ex5)
					{
						ULS.SendTraceTag(1664694071u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception attempting to ApplyWebTemplate to SPSite {0}:\n{1}\nAttempting to delete the site collection.", strFullUrl, ex5.ToString());
						throw;
					}
					finally
					{
						SPThreadContext.Items[SPConstants.CachedProvisioningSPSite] = value;
						sPWeb2?.Dispose();
					}
				}
				if (!param.EffectiveCreateFromSiteMaster)
				{
					sPSite.NeedsUpgradeFalse();
					if (sPSite.CompatibilityLevel < 15)
					{
						sPSite.UpgradeManager.NeedsUpgradeFalsePreviousVersion(sPSite.RootWeb);
					}
					else
					{
						sPSite.UpgradeManager.NeedsUpgradeFalse(sPSite.RootWeb);
					}
				}
				dateTime8 = DateTime.UtcNow;
				if (!param.CreatingSiteMaster)
				{
					SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo(useAnonymousLoggingInfo: false);
					string currentUserKey;
					string currentUserName;
					if (currentIdentityLoggingInfo != null)
					{
						currentUserKey = currentIdentityLoggingInfo.UserKey;
						currentUserName = currentIdentityLoggingInfo.Name;
					}
					else
					{
						currentUserKey = string.Empty;
						currentUserName = string.Empty;
					}
					SPAuditContext sPAuditContext = new SPAuditContext();
					if (!string.IsNullOrWhiteSpace(param.RequestorUserKey))
					{
						sPAuditContext.CurrentUserKey = param.RequestorUserKey;
					}
					else
					{
						sPAuditContext.CurrentUserKey = currentUserKey;
					}
					if (!string.IsNullOrWhiteSpace(param.RequestorUserLogin))
					{
						sPAuditContext.CurrentUserName = param.RequestorUserLogin;
					}
					else
					{
						sPAuditContext.CurrentUserName = currentUserName;
					}
					if (!string.IsNullOrWhiteSpace(param.RequestorClientIP))
					{
						sPAuditContext.ClientIP = param.RequestorClientIP;
					}
					if (!string.IsNullOrWhiteSpace(param.RequestorUserAgent))
					{
						sPAuditContext.UserAgent = param.RequestorUserAgent;
					}
					ULS.SendTraceTag(23945690u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteCollection::AddInternal - CurrentUserName: {0}; CurrentUserKey: {1}; ClientIP: {2}; UserAgent: {3}; GroupId: {4}; AADUserId: {5}; ", sPAuditContext.CurrentUserName, sPAuditContext.CurrentUserKey, sPAuditContext.ClientIP, sPAuditContext.UserAgent, sPAuditContext.GroupId, sPAuditContext.AADUserId);
					using (SPAuditLog.AuditOverwriteUserScope.CreateAuditOverwriteUserScope("SHAREPOINT\\SiteProvisioningAccount", "S-1-0-0", UserType.System, (param.SiteSubscription != null) ? param.SiteSubscription.Id.Id.ToString() : string.Empty))
					{
						SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SiteCollectionCreated, sPSite, sPAuditContext);
					}
				}
				dateTime9 = DateTime.UtcNow;
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(1636499u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception attempting to Create Site SPSite {0}:\n{1}\nAttempting to delete the site collection.", strFullUrl, ex6.ToString());
				try
				{
					if (!SPKillSwitch.IsActivated(new Guid("D331338E-4B75-47E5-8341-4BAC0719A339"), "8/29/2017", "SNAP_GradualDeleteOnFailure"))
					{
						sPSite.Delete(SPSiteDeleteFlags.ExpireInRecycleBin);
					}
					else
					{
						sPSite.Delete();
					}
					flag3 = false;
				}
				catch (Exception ex7)
				{
					ULS.SendTraceTag(1664694072u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception attempting to delete SPSite {0} after ApplyWebTemplate failure:\n{1}\n", strFullUrl, ex7.ToString());
				}
				throw;
			}
		}
		catch (Exception ex8)
		{
			ULSEvent.eventWSSCreateSiteFailed.Send(siteUrl, ex8.Message);
			if (flag3)
			{
				if (sPContentDatabase != null)
				{
					if (!SPKillSwitch.IsActivated(new Guid("D331338E-4B75-47E5-8341-4BAC0719A339"), "8/29/2017", "SNAP_GradualDeleteOnFailure"))
					{
						sPContentDatabase.ForceDeleteSite(guid, gradualDelete: true, restorable: false);
					}
					else
					{
						sPContentDatabase.ForceDeleteSite(guid, gradualDelete: false, restorable: false);
					}
				}
				else
				{
					WebApplication.ConfigurationDatabase.RemoveSite(guid);
				}
			}
			throw;
		}
		if (isWindowsLegacyAccount || isWindowsLegacyAccount2)
		{
			if (isWindowsLegacyAccount)
			{
				sPSite.Owner.SyncInfoFromActiveDirectoryToListItem();
			}
			if (isWindowsLegacyAccount2 && sPSite.SecondaryContact != null)
			{
				sPSite.SecondaryContact.SyncInfoFromActiveDirectoryToListItem();
			}
		}
		if (sPSite.HostHeaderIsSiteName && SPWebService.ContentService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl)
		{
			SetUrlsForSiteCollection(sPSite);
		}
		try
		{
			SPExecutionTimeCounter monitor = sPMonitoredScope.GetMonitor<SPExecutionTimeCounter>();
			SPSqlQueryCounter monitor2 = sPMonitoredScope.GetMonitor<SPSqlQueryCounter>();
			SPServiceCallCounter monitor3 = sPMonitoredScope.GetMonitor<SPServiceCallCounter>();
			SPLockWaitCounter monitor4 = sPMonitoredScope.GetMonitor<SPLockWaitCounter>();
			SPCPUCycleCounter monitor5 = sPMonitoredScope.GetMonitor<SPCPUCycleCounter>();
			SPSiteCreationMonitor sPSiteCreationMonitor = null;
			try
			{
				sPSiteCreationMonitor = sPMonitoredScope.GetMonitor<SPSiteCreationMonitor>();
				if (sPSiteCreationMonitor != null)
				{
					sPSiteCreationMonitor.DatabaseCheckMillisec = (long)dateTime.Subtract(utcNow).TotalMilliseconds;
					sPSiteCreationMonitor.SiteMasterCheckMillisec = (long)dateTime2.Subtract(dateTime).TotalMilliseconds;
					sPSiteCreationMonitor.ConfigDBCreateSiteMillisec = (long)dateTime3.Subtract(dateTime2).TotalMilliseconds;
					sPSiteCreationMonitor.SpRequestCreateSiteMillisec = (long)dateTime5.Subtract(dateTime4).TotalMilliseconds;
					sPSiteCreationMonitor.QuotaTemplateMillisec = (long)dateTime7.Subtract(dateTime6).TotalMilliseconds;
					sPSiteCreationMonitor.NonSiteMasterBasedCreationMillisec = (long)dateTime8.Subtract(dateTime7).TotalMilliseconds;
					sPSiteCreationMonitor.SPUnifiedAuditingMillisec = (long)dateTime9.Subtract(dateTime8).TotalMilliseconds;
				}
			}
			catch (Exception ex9)
			{
				ULS.SendTraceTag(22582739u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception calculating granular times, resetting all to 0. Ignoring exception: {0}", ex9.ToString());
				if (sPSiteCreationMonitor != null)
				{
					sPSiteCreationMonitor.DatabaseCheckMillisec = 0L;
					sPSiteCreationMonitor.SiteMasterCheckMillisec = 0L;
					sPSiteCreationMonitor.ConfigDBCreateSiteMillisec = 0L;
					sPSiteCreationMonitor.SpRequestCreateSiteMillisec = 0L;
					sPSiteCreationMonitor.QuotaTemplateMillisec = 0L;
					sPSiteCreationMonitor.NonSiteMasterBasedCreationMillisec = 0L;
					sPSiteCreationMonitor.SPUnifiedAuditingMillisec = 0L;
				}
			}
			ULS.SendTraceTag(3781462u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Site created in {0} msecs using {1} queries. Url [{2}] FromMaster [{3}] Template [{4}] Language [{5}] CompatibilityLevel [{6}] BatchTableCopy [{7}] QueryDuration [{8}] SqlConnectionDuration [{9}] SlowestQueryDatabase [{10}] ServiceCallCount [{11}] Service CallDuration [{12}] LockWaitDuration [{13}] CPU Cycles [{14}] CPU Duration [{15}] databaseCheck [{16}] siteMasterCheck [{17}] configDBCreateSite [{18}] spRequestCreateSite [{19}] ensureSiteMaster [{20}] updateSiteSettings [{21}] updateRootWebProperties [{22}] copyFinalization [{23}] quotaTemplate [{24}] nonSiteMasterBasedCreation [{25}] spUnifiedAuditing [{26}]", (monitor != null) ? monitor.Value.ToString() : "N/A", (monitor2 != null) ? monitor2.Value.ToString() : "N/A", strFullUrl, param.EffectiveCreateFromSiteMaster.ToString(), param.WebTemplate, param.LCID, param.CompatibilityLevel, param.BatchTableCopy.ToString(), (monitor2 != null) ? monitor2.TotalDuration.ToString(CultureInfo.InvariantCulture) : "N/A", (monitor2 != null) ? monitor2.TotalConnectionDuration.ToString(CultureInfo.InvariantCulture) : "N/A", (monitor2 != null) ? monitor2.SlowestQueryDatabase : "N/A", (monitor3 != null) ? monitor3.Value.ToString() : "N/A", (monitor3 != null) ? monitor3.TotalDuration.ToString(CultureInfo.InvariantCulture) : "N/A", (monitor4 != null) ? monitor4.TotalDuration.ToString(CultureInfo.InvariantCulture) : "N/A", (monitor5 != null) ? monitor5.Value.ToString() : "N/A", (monitor5 != null) ? monitor5.ValueInMS.ToString() : "N/A", (sPSiteCreationMonitor != null) ? sPSiteCreationMonitor.DatabaseCheckMillisec.ToString() : "N/A", (sPSiteCreationMonitor != null) ? sPSiteCreationMonitor.SiteMasterCheckMillisec.ToString() : "N/A", (sPSiteCreationMonitor != null) ? sPSiteCreationMonitor.ConfigDBCreateSiteMillisec.ToString() : "N/A", (sPSiteCreationMonitor != null) ? sPSiteCreationMonitor.SpRequestCreateSiteMillisec.ToString() : "N/A", (sPSiteCreationMonitor != null) ? sPSiteCreationMonitor.EnsureSiteMasterMillisec.ToString() : "N/A", (sPSiteCreationMonitor != null) ? sPSiteCreationMonitor.UpdateSiteSettingsMillisec.ToString() : "N/A", (sPSiteCreationMonitor != null) ? sPSiteCreationMonitor.UpdateRootWebPropertiesMillisec.ToString() : "N/A", (sPSiteCreationMonitor != null) ? sPSiteCreationMonitor.CopyFinalizationMillisec.ToString() : "N/A", (sPSiteCreationMonitor != null) ? sPSiteCreationMonitor.QuotaTemplateMillisec.ToString() : "N/A", (sPSiteCreationMonitor != null) ? sPSiteCreationMonitor.NonSiteMasterBasedCreationMillisec.ToString() : "N/A", (sPSiteCreationMonitor != null) ? sPSiteCreationMonitor.SPUnifiedAuditingMillisec.ToString() : "N/A");
			SPSiteCreationUsageProvider.LogUsage(sPMonitoredScope, guid, param.WebTemplate, param.CreatingSiteMaster, param.EffectiveCreateFromSiteMaster, param.BatchTableCopy, param.SiteDatabaseOnSqlAzure);
		}
		catch (Exception ex10)
		{
			ULS.SendTraceTag(16778052u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception attempting to log resource usage for site creation: {0}\n", ex10.Message);
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Title", param.Title);
		dictionary.Add("Description", param.Description);
		dictionary.Add("OwnerEmail", param.OwnerEmail);
		dictionary.Add("OwnerName", param.OwnerName);
		dictionary.Add("QuotaTemplate", param.QuotaTemplate);
		dictionary.Add("SecondaryContactEmail", param.SecondaryContactEmail);
		dictionary.Add("WebApplication", WebApplication.DisplayName);
		Dictionary<string, string> details = dictionary;
		SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.Add", param.SiteUrl, details);
		return sPSite;
	}

	private void RevertAllowUnsafeUpsatesForSPWeb(SPWeb spwebToRevert, bool origSpWebAllowUnsafeUpdatesValue)
	{
		if (spwebToRevert == null)
		{
			ULS.SendTraceTag(20546953u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPWeb parameter is NULL!  Skipping revert to AllowUnsafeUpdates property.");
			return;
		}
		try
		{
			spwebToRevert.AllowUnsafeUpdates = origSpWebAllowUnsafeUpdatesValue;
			ULS.SendTraceTag(20546954u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::Revert back original AllowUnsafeUpdates for SPWeb [{0}] to value [{1}].", spwebToRevert.ID.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20546955u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::Failed to revert back original AllowUnsafeUpdates for SPWeb [{0]].  Swallowing this exception to not harm old behavior.  Exception [{1}]", spwebToRevert.ID.ToString(), ex.ToString());
		}
	}

	private void RevertAllowUnsafeUpsatesForSPSite(SPSite siteToRevert, SPSiteAllowUnsafeUpdateTargetLevel targetLevel, bool origSiteLevelAllowUnsafeUpdatesValue, bool origRootWebLevelAllowUnsafeUpdatesValue)
	{
		if (siteToRevert == null)
		{
			ULS.SendTraceTag(20546956u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite parameter is NULL!  Skipping revert to AllowUnsafeUpdates property.");
			return;
		}
		try
		{
			switch (targetLevel)
			{
			case SPSiteAllowUnsafeUpdateTargetLevel.SiteLevelOnly:
				siteToRevert.AllowUnsafeUpdates = origSiteLevelAllowUnsafeUpdatesValue;
				ULS.SendTraceTag(20546957u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite [{0}] AllowUnsafeUpdates property is set to its original value [{1}]", siteToRevert.ID.ToString(), origSiteLevelAllowUnsafeUpdatesValue.ToString());
				break;
			case SPSiteAllowUnsafeUpdateTargetLevel.SiteRootWebLevelOnly:
				if (siteToRevert.IsRootWebInitialized)
				{
					siteToRevert.RootWeb.AllowUnsafeUpdates = origRootWebLevelAllowUnsafeUpdatesValue;
					ULS.SendTraceTag(20546958u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite [{0}] RootWeb.AllowUnsafeUpdates property is set to its original value [{1}]", siteToRevert.ID.ToString(), origSiteLevelAllowUnsafeUpdatesValue.ToString());
				}
				else
				{
					ULS.SendTraceTag(20546959u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite [{0}] RootWeb property is null.  SKIPPING revert.", siteToRevert.ID.ToString(), origSiteLevelAllowUnsafeUpdatesValue.ToString());
				}
				break;
			case SPSiteAllowUnsafeUpdateTargetLevel.BothSiteAndRootWebLevels:
				siteToRevert.AllowUnsafeUpdates = origSiteLevelAllowUnsafeUpdatesValue;
				if (siteToRevert.IsRootWebInitialized)
				{
					siteToRevert.RootWeb.AllowUnsafeUpdates = origRootWebLevelAllowUnsafeUpdatesValue;
					ULS.SendTraceTag(20546960u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite AllowUnsafeUpdates [{0}] set to its Original value [{1}].  It's RootWeb.AllowUnsafeUpdates property is also set to its original value [{2}]", siteToRevert.ID.ToString(), origSiteLevelAllowUnsafeUpdatesValue.ToString(), origRootWebLevelAllowUnsafeUpdatesValue.ToString());
				}
				else
				{
					ULS.SendTraceTag(20546961u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite [{0}] RootWeb property is null.  SKIPPING revert.", siteToRevert.ID.ToString(), origSiteLevelAllowUnsafeUpdatesValue.ToString());
				}
				break;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20546962u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::Failed to revert back original AllowUnsafeUpdates for Site [{0]].  Swallowing this exception to not harm old behavior.  Exception [{1}]", siteToRevert.ID.ToString(), ex.ToString());
		}
	}

	private void EnsureAllowUnsafeUpdatesForSPSite(SPSite siteToUpdate, SPSiteCollectionAddParameters param, SPSiteAllowUnsafeUpdateTargetLevel targetLevel, out bool origSiteLevelAllowUnsafeUpdatesValue, out bool origRootWebLevelAllowUnsafeUpdatesValue, out bool isSPSiteAllowUnsafeUpdatesUpdated, out bool isRootWebAllowUnsafeUpdatesUpdated)
	{
		origSiteLevelAllowUnsafeUpdatesValue = false;
		origRootWebLevelAllowUnsafeUpdatesValue = false;
		isSPSiteAllowUnsafeUpdatesUpdated = false;
		isRootWebAllowUnsafeUpdatesUpdated = false;
		if (siteToUpdate == null)
		{
			ULS.SendTraceTag(20546963u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:EnsureAllowUnsafeUpdatesForSPWeb]::SPSite parameter is NULL!  Skipping update to AllowUnsafeUpdates property.");
		}
		else if (param == null)
		{
			ULS.SendTraceTag(20546964u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:EnsureAllowUnsafeUpdatesForSPWeb]::SPSiteCollectionAddParameters parameter is NULL! Skipping update to AllowUnsafeUpdates property.");
		}
	}

	private void EnsureAllowUnsafeUpdatesForSPWeb(SPWeb web, SPSiteCollectionAddParameters param, out bool origSPWebLevelAllowUnsafeUpdatesValue, out bool isSPWebAllowUnsafeUpdatesUpdated)
	{
		origSPWebLevelAllowUnsafeUpdatesValue = false;
		isSPWebAllowUnsafeUpdatesUpdated = false;
		if (web == null)
		{
			ULS.SendTraceTag(20546970u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:EnsureAllowUnsafeUpdatesForSPWeb]::SPWeb parameter is NULL!  Skipping update to AllowUnsafeUpdates property.");
		}
		else if (param == null)
		{
			ULS.SendTraceTag(20546971u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:EnsureAllowUnsafeUpdatesForSPWeb]::SPSiteCollectionAddParameters parameter is NULL! Skipping update to AllowUnsafeUpdates property.");
		}
	}

	private string GetFriendlyWebTemplate(string rawWebTemplate)
	{
		if (string.IsNullOrEmpty(rawWebTemplate) || !rawWebTemplate.Contains("#"))
		{
			return rawWebTemplate;
		}
		string[] separator = new string[1] { "#" };
		string[] array = rawWebTemplate.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length != 2)
		{
			return rawWebTemplate;
		}
		return array[0];
	}

	private bool IsDelayFeatureActivationEnabled(string template)
	{
		switch (template)
		{
		case "SPSPERS":
			return true;
		case "GROUP":
			return true;
		default:
			ULS.SendTraceTag(20255896u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Async Feature is not enabled for Template {0}", template);
			return false;
		}
	}

	private SPClaimsOperationContextScope CreateClaimOperationContextScopeOrDefault(Uri requestUrl)
	{
		SPClaimsOperationContextScope result = null;
		try
		{
			if (SPClaimsOperationContext.Current != null)
			{
				ULS.SendTraceTag(4486036u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since there is one on the thread already. Uri: '{0}'", SPClaimsOperationContext.Current.Uri);
			}
			else if (null == requestUrl)
			{
				ULS.SendTraceTag(4486037u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since requestUrl is null");
			}
			else
			{
				ULS.SendTraceTag(4486038u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Creating SPClaimsOperationContext using url: '{0}'", requestUrl);
				result = new SPClaimsOperationContextScope(SPClaimsOperationContext.Create(requestUrl));
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4486039u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't create claims operation. Exception: {0}", ex);
		}
		return result;
	}

	private void SetUrlsForSiteCollection(SPSite site)
	{
		Uri uri = new Uri(site.Url);
		Uri uri2 = SPAlternateUrl.Canonicalize(uri);
		if (uri2.Equals(uri))
		{
			return;
		}
		SPSite sPSite = new SPSite(WebApplication.Farm, uri2, contextSite: false);
		List<SPSiteUrl> urls = sPSite.GetUrls();
		string pathAndQuery = uri.PathAndQuery;
		foreach (SPSiteUrl item in urls)
		{
			if (!uri2.Equals(item.Url))
			{
				Uri uri3 = new Uri(item.Url, pathAndQuery);
				ULS.SendTraceTag(1716513u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting url {0} for the newly created site", uri3);
				site.SetManagedPathUrl(uri3, item.Zone);
			}
		}
	}

	public void Backup(string strSiteUrl, string strFilename, bool bOverwrite)
	{
		Backup(strSiteUrl, strFilename, bOverwrite, readOnlyMode: false, hadWriteLock: false, keepAbsId: false);
	}

	internal void Backup(string strSiteUrl, string strFilename, bool bOverwrite, bool readOnlyMode, bool hadWriteLock, bool keepAbsId, bool bypassExtensionsVersionCheck = false)
	{
		using (SPMonitoredScopeFactory.Create(1664316002u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Site Backup", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new SPExecutionTimeCounter(300000u)))
		{
			ValidateFileName(strFilename, bOverwrite);
			strSiteUrl = strSiteUrl.TrimEnd('/');
			Uri responseUri = WebApplication.GetResponseUri(m_Zone, strSiteUrl);
			string text = responseUri.ToString();
			ValidateSiteUrl(responseUri);
			SPSite sPSite = null;
			try
			{
				sPSite = (IsAttached ? new SPSite(text) : this[strSiteUrl]);
				Uri uri = new Uri(sPSite.Url);
				Uri uri2 = responseUri;
				if (uri.AbsolutePath != uri2.AbsolutePath)
				{
					throw new SPException(SPResource.GetString("BadBackupSiteUrl"));
				}
				ULSEvent.eventULS7942.Send(SPResource.GetString("StartSCBackupMessage", text, WindowsIdentity.GetCurrent().Name, strFilename));
				bool isADMode = false;
				if (IsAttached)
				{
					isADMode = WebApplication.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts;
				}
				sPSite.Backup(strFilename, bOverwrite, isADMode, readOnlyMode, hadWriteLock, keepAbsId, bypassExtensionsVersionCheck);
				ULSEvent.eventULS7943.Send(SPResource.GetString("CompletedSCBackupMessage", text, WindowsIdentity.GetCurrent().Name, strFilename));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5293894u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, "Error backing up site {0}. {1}", strSiteUrl, ex);
				throw;
			}
			finally
			{
				sPSite?.Close();
			}
		}
	}

	public void Restore(string strSiteUrl, string strFilename, bool bOverwrite)
	{
		Restore(strSiteUrl, strFilename, bOverwrite, hostHeaderAsSiteName: false);
	}

	public void Restore(string strSiteUrl, string strFilename, bool bOverwrite, bool hostHeaderAsSiteName)
	{
		Restore(strSiteUrl, strFilename, bOverwrite, bGradualDelete: false, hostHeaderAsSiteName);
	}

	internal void Restore(string strSiteUrl, string strFilename, bool bOverwrite, bool bGradualDelete, bool hostHeaderAsSiteName)
	{
		Restore(strSiteUrl, strFilename, bOverwrite, bGradualDelete, hostHeaderAsSiteName, preserveSiteId: false);
	}

	internal void Restore(string strSiteUrl, string strFilename, bool bOverwrite, bool bGradualDelete, bool hostHeaderAsSiteName, bool preserveSiteId, SPSiteSubscription spSiteSubscription = null, bool bypassExtensionsVersionCheck = false, SPContentDatabase contentDb = null)
	{
		Restore(strSiteUrl, strFilename, bOverwrite, bGradualDelete, hostHeaderAsSiteName, preserveSiteId, bypassExtensionsVersionCheck, useBulkCopy: false, spSiteSubscription, contentDb);
	}

	internal void Restore(string strSiteUrl, string strFilename, bool bOverwrite, bool bGradualDelete, bool hostHeaderAsSiteName, bool preserveSiteId, bool bypassExtensionsVersionCheck, bool useBulkCopy, SPSiteSubscription spSiteSubscription = null, SPContentDatabase contentDb = null)
	{
		using (SPMonitoredScopeFactory.Create(1697985328u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Site Restore", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new SPExecutionTimeCounter(300000u)))
		{
			bool flag = false;
			try
			{
				RestoreWithDeleteSupport(strSiteUrl, strFilename, bOverwrite, bGradualDelete, hostHeaderAsSiteName, preserveSiteId, bypassExtensionsVersionCheck, useBulkCopy, spSiteSubscription, contentDb);
			}
			catch (InvalidOperationException ex)
			{
				if (SPKillSwitch.IsActivated(new Guid("963E6C1B-6002-42DA-AEAB-168BCF8BFE0D"), "4/5/2018", "SNAP_NoRestoreOLD"))
				{
					flag = true;
				}
				ULS.SendTraceTag(19670691u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Unexpected, "UseOldRestore being invoked because InvalidOperationException: {0}. Parameters: strSiteUrl: {1}, strFileName: {2}, bOverwrite: {3}, bGradualDelete: {4}, hostHeaderAsSiteName: {5}, spSiteSubscription: {6}, bypassExtensionsVersionCheck:{7}.", ex.ToString(), (strSiteUrl != null) ? strSiteUrl : string.Empty, (strFilename != null) ? strFilename : string.Empty, bOverwrite, bGradualDelete, hostHeaderAsSiteName, (spSiteSubscription == null) ? "null" : spSiteSubscription.Id.Id.ToString(), bypassExtensionsVersionCheck);
			}
			if (flag)
			{
				RestoreOLD(strSiteUrl, strFilename, bOverwrite, bGradualDelete, hostHeaderAsSiteName, preserveSiteId, spSiteSubscription);
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Filename", strFilename);
			dictionary.Add("Overwrite", Convert.ToString(bOverwrite));
			dictionary.Add("GradualDelete", Convert.ToString(bGradualDelete));
			dictionary.Add("HostHeaderAsSiteName", Convert.ToString(hostHeaderAsSiteName));
			dictionary.Add("PreserveSiteId", Convert.ToString(preserveSiteId));
			Dictionary<string, string> details = dictionary;
			SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.BackupRestore.Restore", strSiteUrl, details);
		}
	}

	private void RestoreOLD(string strSiteUrl, string strFilename, bool bOverwrite, bool bGradualDelete, bool hostHeaderAsSiteName, bool preserveSiteId, SPSiteSubscription spSiteSubscription)
	{
		ULS.SendTraceTag(23369566u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Entering method RestoreOLD.");
		VerifyAttachState();
		VerifyCurrentUserIsAdministrator();
		ValidateSiteUrlEx(WebApplication, m_Zone, ref strSiteUrl, hostHeaderAsSiteName, out var fullUri, out var strFullUrl);
		bool flag = true;
		SPSite sPSite = null;
		try
		{
			sPSite = new SPSite(strFullUrl);
		}
		catch (FileNotFoundException)
		{
			flag = false;
		}
		VerifyHostHeader(flag, sPSite, hostHeaderAsSiteName, strSiteUrl);
		if (flag && sPSite != null)
		{
			bool flag2 = false;
			if (hostHeaderAsSiteName)
			{
				flag2 = !new Uri(strSiteUrl).Equals(sPSite.Url);
			}
			else if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(sPSite.ServerRelativeUrl, strSiteUrl))
			{
				flag2 = true;
			}
			if (flag2)
			{
				throw new SPException(SPResource.GetString("BadBackupSiteUrl"));
			}
		}
		VerifySiteNotAlreadyInUse(flag, bOverwrite, strFullUrl);
		string @string = SPResource.GetString("StartSCRestoreMessage", strFullUrl, WindowsIdentity.GetCurrent().Name, strFilename);
		string string2 = SPResource.GetString("CompletedSCRestoreMessage", strFullUrl, WindowsIdentity.GetCurrent().Name, strFilename);
		ULSEvent.eventULS7944.Send(@string);
		Guid guid;
		using (BinaryReader binaryReader = new BinaryReader(File.OpenRead(strFilename)))
		{
			guid = new Guid(binaryReader.ReadBytes(16));
		}
		if (preserveSiteId)
		{
			if (flag)
			{
				throw new SPException(SPResource.GetString("UrlAlreadyExistsRestoreSite", strFullUrl));
			}
			ValidatePreserveSiteId(guid);
		}
		SPContentDatabase sPContentDatabase = null;
		if (Scope.ContentDatabase == m_Scope)
		{
			sPContentDatabase = m_Database;
		}
		SPWebApplication webApplication = WebApplication;
		SPContentDatabase databaseTheSiteWillBeDeletedFrom = null;
		if (bOverwrite && sPSite != null && sPSite.ID == guid)
		{
			databaseTheSiteWillBeDeletedFrom = sPSite.ContentDatabase;
			ULS.SendTraceTag(5293895u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "Site {0} already exists and and found on database {1}", sPSite.Url, sPSite.ContentDatabase.Name);
		}
		if ((bGradualDelete || (bOverwrite && sPSite != null)) && null == sPContentDatabase)
		{
			SPSiteCreationParameters siteCreationParameters = SPSiteCreationParameters.Create(WebApplication, new Uri(strFullUrl), hostHeaderAsSiteName, spSiteSubscription);
			sPContentDatabase = webApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(siteCreationParameters, guid, (m_Scope == Scope.ContentDatabase) ? m_Database : null, databaseTheSiteWillBeDeletedFrom);
		}
		if (bOverwrite && sPSite != null)
		{
			try
			{
				SPSiteAdministration sPSiteAdministration = new SPSiteAdministration(sPSite);
				sPSiteAdministration.Delete(deleteADAccounts: false, bGradualDelete);
			}
			catch (FileNotFoundException)
			{
			}
			catch (DirectoryNotFoundException)
			{
			}
		}
		if (sPContentDatabase == null)
		{
			SPSiteCreationParameters siteCreationParameters2 = SPSiteCreationParameters.Create(WebApplication, new Uri(strFullUrl), hostHeaderAsSiteName, spSiteSubscription);
			sPContentDatabase = webApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(siteCreationParameters2, guid, (m_Scope == Scope.ContentDatabase) ? m_Database : null, null);
		}
		Guid empty = Guid.Empty;
		empty = ((!preserveSiteId) ? webApplication.ConfigurationDatabase.CreateSite(webApplication, sPContentDatabase, strSiteUrl, hostHeaderAsSiteName) : webApplication.ConfigurationDatabase.CreateSite(webApplication, sPContentDatabase, strSiteUrl, hostHeaderAsSiteName, guid));
		try
		{
			SPSite newSite = new SPSite(empty);
			try
			{
				ULS.SendTraceTag(5293896u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Site collection id: {0} is being restored into database {1}", new object[2] { newSite.ID, sPContentDatabase.Name }));
				newSite.RestoreOLD(strFilename, webApplication.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts, out var readOnlyMode, out var hadWriteLock);
				sPContentDatabase.RestoreSiteMap(WebApplication, resyncMode: true, empty);
				if (hostHeaderAsSiteName)
				{
					string authority = fullUri.Authority;
					sPContentDatabase.RenameHostHeaderSite(empty, authority);
					SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(fullUri);
					newSite.SetHostHeaderSiteScheme(uriScheme, requireFarmAdmin: true);
				}
				if (readOnlyMode)
				{
					newSite.MaintenanceMode = false;
					if (hadWriteLock)
					{
						newSite.WriteLocked = true;
					}
					else
					{
						newSite.WriteLocked = false;
					}
				}
				LogSiteRestoreToChangeLog(newSite);
				sPContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
				{
					extension.PostSiteRestore(newSite);
				});
			}
			finally
			{
				if (newSite != null)
				{
					((IDisposable)newSite).Dispose();
				}
			}
		}
		catch (Exception)
		{
			if (sPContentDatabase != null)
			{
				webApplication.ConfigurationDatabase.RemoveSite(empty, sPContentDatabase.Id);
			}
			else
			{
				webApplication.ConfigurationDatabase.RemoveSite(empty);
			}
			throw;
		}
		ULSEvent.eventULS7945.Send(string2);
		SPBackupRestoreSettings restoreSettings = SPBackupRestoreSettings.GetRestoreSettings(strFilename, bOverwrite ? "overwrite" : "new");
		restoreSettings.BackupMethod = SPBackupMethodType.Full;
		SPRestoreEventArgs e = new SPRestoreEventArgs(SPRestoreType.SiteCollection, restoreSettings);
		e.SiteCollectionUrl = fullUri.OriginalString;
		WebApplication.Farm.FireRestoreCompleteEvent(this, e);
	}

	private void RestoreWithDeleteSupport(string strSiteUrl, string strFilename, bool bOverwrite, bool bGradualDelete, bool hostHeaderAsSiteName, bool preserveSiteId, bool bypassExtensionsVersionCheck, bool useBulkCopy, SPSiteSubscription spSiteSubscription, SPContentDatabase contentDb)
	{
		ULS.SendTraceTag(23369567u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Entering [SPSiteCollection.RestoreWithDeleteSupport], site collection Url: {0}", strSiteUrl);
		VerifyAttachState();
		VerifyCurrentUserIsAdministrator();
		if (strSiteUrl != null)
		{
			strSiteUrl = strSiteUrl.TrimEnd('/');
		}
		ValidateSiteUrlEx(WebApplication, m_Zone, ref strSiteUrl, hostHeaderAsSiteName, out var fullUri, out var strFullUrl);
		SPContentDatabase sPContentDatabase = null;
		SPSite sPSite = null;
		bool flag = true;
		try
		{
			sPSite = new SPSite(strFullUrl);
		}
		catch (FileNotFoundException)
		{
			flag = false;
		}
		VerifyHostHeader(flag, sPSite, hostHeaderAsSiteName, strSiteUrl);
		if (flag && sPSite != null)
		{
			bool flag2 = false;
			if (hostHeaderAsSiteName)
			{
				flag2 = !new Uri(strSiteUrl).Equals(sPSite.Url);
			}
			else if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(sPSite.ServerRelativeUrl, strSiteUrl))
			{
				flag2 = true;
			}
			if (flag2)
			{
				throw new SPException(SPResource.GetString("BadBackupSiteUrl"));
			}
		}
		VerifySiteNotAlreadyInUse(flag, bOverwrite, strFullUrl);
		ULSEvent.eventULS7944.Send(SPResource.GetString("StartSCRestoreMessage", strFullUrl, WindowsIdentity.GetCurrent().Name, strFilename));
		Guid guid;
		using (BinaryReader binaryReader = new BinaryReader(File.OpenRead(strFilename)))
		{
			guid = new Guid(binaryReader.ReadBytes(16));
		}
		if (preserveSiteId)
		{
			if (flag)
			{
				throw new SPException(SPResource.GetString("UrlAlreadyExistsRestoreSite", strFullUrl));
			}
			ValidatePreserveSiteId(guid);
		}
		if (Scope.ContentDatabase == m_Scope)
		{
			sPContentDatabase = m_Database;
		}
		if (!SPCommonKillSwitches.IsSpecifyContentDBDuringRestoreKillSwitchActivated() && contentDb != null)
		{
			ULS.SendTraceTag(24663692u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "ContentDb is specified, Id: [{0}], Name: [{1}]", new object[2] { contentDb.Id, contentDb.Name }));
			sPContentDatabase = contentDb;
		}
		SPContentDatabase databaseTheSiteWillBeDeletedFrom = null;
		if (bOverwrite && sPSite != null && sPSite.ID == guid)
		{
			databaseTheSiteWillBeDeletedFrom = sPSite.ContentDatabase;
			ULS.SendTraceTag(1697985328u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "Site {0} already exists and was found on database {1}", sPSite.Url, sPSite.ContentDatabase.Name);
		}
		if ((bGradualDelete || (bOverwrite && sPSite != null)) && null == sPContentDatabase)
		{
			SPSiteCreationParameters siteCreationParameters = SPSiteCreationParameters.Create(WebApplication, new Uri(strFullUrl), hostHeaderAsSiteName, spSiteSubscription);
			sPContentDatabase = WebApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(siteCreationParameters, guid, (m_Scope == Scope.ContentDatabase) ? m_Database : null, databaseTheSiteWillBeDeletedFrom);
		}
		if (bOverwrite && sPSite != null)
		{
			try
			{
				using (new GrantSiteAdminInScope(sPSite))
				{
					sPSite.Delete(deleteADAccounts: false, bGradualDelete);
				}
			}
			catch (FileNotFoundException)
			{
			}
			catch (DirectoryNotFoundException)
			{
			}
		}
		if (sPContentDatabase == null)
		{
			SPSiteCreationParameters siteCreationParameters2 = SPSiteCreationParameters.Create(WebApplication, new Uri(strFullUrl), hostHeaderAsSiteName, spSiteSubscription);
			sPContentDatabase = WebApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(siteCreationParameters2, guid, (m_Scope == Scope.ContentDatabase) ? m_Database : null, null);
		}
		if (!sPContentDatabase.SupportsRestoreSiteAsDeleted)
		{
			throw new InvalidOperationException("Database needs to be upgraded");
		}
		Guid guid2 = (preserveSiteId ? guid : Guid.NewGuid());
		try
		{
			ULS.SendTraceTag(1664316002u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPSite [Url={0}][ID={1}] is being restored into database {1}.", new object[3] { strSiteUrl, guid2, sPContentDatabase.Name }));
			SPDeletedSite.AddToSiteDeletionQueue(sPContentDatabase, guid2, 2, bLogChange: false, bDeleteIsForMigration: true);
			ULS.SendTraceTag(23369568u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Added site {0} to deletion queue.", guid2);
			SPSite.RestoreAsDeleted(strFilename, sPContentDatabase, guid2, fullUri.LocalPath, fullUri.ToString(), hostHeaderAsSiteName, WebApplication.WebService.CreateActiveDirectoryAccounts, out var readOnlyMode, out var hadWriteLock, bypassExtensionsVersionCheck, useBulkCopy);
			SPDeletedSite.RemoveSiteFromDeletionQueue(sPContentDatabase, guid2);
			ULS.SendTraceTag(23369569u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Removed site {0} from deletion queue.", guid2);
			if (!SPCommonKillSwitches.IsImmediateForceDeleteEnabled())
			{
				sPContentDatabase.RestoreSiteMap(WebApplication, resyncMode: false, guid2, null, updateSubscriptionSettings: false);
			}
			else
			{
				sPContentDatabase.RestoreSiteMap(WebApplication, resyncMode: false, guid2);
			}
			SPSite newSite = new SPSite(guid2);
			try
			{
				using (new GrantSiteAdminInScope(newSite))
				{
					LogSiteRestoreToChangeLog(newSite);
					sPContentDatabase.LogChange(guid2, SPChangeCollection.SPChangeTypeSQL.Add, SPChangeCollection.SPChangeObjectType.Site);
					new SPEmailMap().RefreshEmailEnabledListsForSite(newSite);
					newSite.EnsureUrlsAfterSiteCollectionRestore(bEnsureSiteUrls: false);
					if ((newSite.Flags & SPSite.BitField.tenantAdministrationSite) != 0 && newSite.SiteSubscription != null)
					{
						SPTenantAdmin.SetTenantAdministrationSiteId(newSite.SiteSubscription, newSite.ID);
					}
					if (hostHeaderAsSiteName)
					{
						string authority = fullUri.Authority;
						sPContentDatabase.RenameHostHeaderSite(guid2, authority);
						SPHostHeaderSiteUriScheme uriScheme = SPHostHeaderSiteUri.SchemeFromUri(fullUri);
						newSite.SetHostHeaderSiteScheme(uriScheme, requireFarmAdmin: true);
					}
					if (readOnlyMode)
					{
						newSite.MaintenanceMode = false;
						if (hadWriteLock)
						{
							newSite.WriteLocked = true;
						}
						else
						{
							newSite.WriteLocked = false;
						}
					}
					sPContentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
					{
						extension.PostSiteRestore(newSite);
					});
				}
			}
			finally
			{
				if (newSite != null)
				{
					((IDisposable)newSite).Dispose();
				}
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(5293897u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not restore SPSite [Url={0}][ID={1}] from {2} with Preserve = {3}. {4}", strSiteUrl, guid2, strFilename, preserveSiteId, ex4));
			try
			{
				if (sPContentDatabase != null)
				{
					WebApplication.ConfigurationDatabase.RemoveSite(guid2, sPContentDatabase.Id);
				}
				else
				{
					WebApplication.ConfigurationDatabase.RemoveSite(guid2);
				}
				if (sPContentDatabase != null)
				{
					if (!SPCommonKillSwitches.IsImmediateForceDeleteEnabled() && sPContentDatabase.SupportsSiteDeleteBatchExtraCols)
					{
						ULS.SendTraceTag(24408132u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Force delete SPSite [ID={0}] Immediately.", new object[1] { guid2 }));
						sPContentDatabase.ForceDeleteSite(guid2, gradualDelete: true, restorable: false, updateSiteMap: false, deleteIsForMigration: true, executeImmediately: true);
					}
					else
					{
						sPContentDatabase.ForceDeleteSite(guid2, gradualDelete: true, restorable: false, updateSiteMap: false, deleteIsForMigration: true);
					}
				}
			}
			catch (Exception ex5)
			{
				ULS.SendTraceTag(5293898u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not delete SPSite {0} due to failed restore. {1}", new object[2] { strSiteUrl, ex5 }));
			}
			throw;
		}
		ULSEvent.eventULS7945.Send(SPResource.GetString("CompletedSCRestoreMessage", strFullUrl, WindowsIdentity.GetCurrent().Name, strFilename));
		SPBackupRestoreSettings restoreSettings = SPBackupRestoreSettings.GetRestoreSettings(strFilename, bOverwrite ? "overwrite" : "new");
		restoreSettings.BackupMethod = SPBackupMethodType.Full;
		SPRestoreEventArgs e = new SPRestoreEventArgs(SPRestoreType.SiteCollection, restoreSettings);
		e.SiteCollectionUrl = fullUri.OriginalString;
		WebApplication.Farm.FireRestoreCompleteEvent(this, e);
	}

	internal static void ValidatePreserveSiteId(Guid siteId)
	{
		ULS.SendTraceTag(23369570u, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Entering Method ValidatePreserveSiteId ...");
		SPSiteCache.ClearLookupIdCacheEntry(siteId);
		try
		{
			using SPSite sPSite = new SPSite(siteId);
			throw new SPException(SPResource.GetString("AlreadyInUseRestoreSiteId", sPSite.Url));
		}
		catch (FileNotFoundException)
		{
		}
		SPWebServiceCollection sPWebServiceCollection = new SPWebServiceCollection(SPFarm.Local);
		if (sPWebServiceCollection == null)
		{
			return;
		}
		SPWebApplicationCollection sPWebApplicationCollection = null;
		foreach (SPWebService item in sPWebServiceCollection)
		{
			sPWebApplicationCollection = item.WebApplications;
			if (sPWebApplicationCollection == null)
			{
				continue;
			}
			foreach (SPWebApplication item2 in sPWebApplicationCollection)
			{
				SPDeletedSiteCollection deletedSites = item2.GetDeletedSites(siteId);
				if (deletedSites != null && deletedSites.Count > 0)
				{
					throw new SPException(SPResource.GetString("SiteFoundAsDeleted", siteId));
				}
			}
		}
	}

	private void LogSiteRestoreToChangeLog(SPSite site)
	{
		using (new GrantSiteAdminInScope(site))
		{
			site.LogChange(SPChangeCollection.SPChangeTypeSQL.Restore, SPChangeCollection.SPChangeObjectType.Site, null, null, 1, null, null, null);
			foreach (SPWeb allWeb in site.AllWebs)
			{
				site.LogChange(SPChangeCollection.SPChangeTypeSQL.Restore, SPChangeCollection.SPChangeObjectType.Web, allWeb, null, 1, null, null, null);
				foreach (SPList list in allWeb.Lists)
				{
					site.LogChange(SPChangeCollection.SPChangeTypeSQL.Restore, SPChangeCollection.SPChangeObjectType.List, allWeb, list, 1, null, null, null);
				}
				allWeb.Close();
			}
		}
	}

	public void Delete(string strSiteUrl)
	{
		Delete(strSiteUrl, bDeleteADAccounts: false, bGradualDelete: false);
	}

	public void Delete(string strSiteUrl, bool bDeleteADAccounts)
	{
		Delete(strSiteUrl, bDeleteADAccounts, bGradualDelete: false);
	}

	public void Delete(string strSiteUrl, bool bDeleteADAccounts, bool bGradualDelete)
	{
		Delete(strSiteUrl, bDeleteADAccounts, bGradualDelete, bDeleteIsForMigration: false);
	}

	internal void Delete(string strSiteUrl, bool bDeleteADAccounts, bool bGradualDelete, bool bDeleteIsForMigration)
	{
		Delete(strSiteUrl, bDeleteADAccounts, bGradualDelete, bDeleteIsForMigration, bCheckComplianceFlags: true);
	}

	internal void Delete(string strSiteUrl, bool bDeleteADAccounts, bool bGradualDelete, bool bDeleteIsForMigration, bool bCheckComplianceFlags)
	{
		VerifyAttachState();
		Uri responseUri = WebApplication.GetResponseUri(SPUrlZone.Default, strSiteUrl);
		ValidateSiteUrl(responseUri);
		string text = responseUri.ToString();
		text = text.TrimEnd('/');
		using (SPRequest sPRequest = SPFarm.Request)
		{
			if (bGradualDelete)
			{
				sPRequest.LogHelper((SPREQUEST_LOGHELPER_ENUM)0, 7, "Scheduling top level site at " + text + " for deletion.");
			}
			else
			{
				sPRequest.LogHelper((SPREQUEST_LOGHELPER_ENUM)0, 7, "Deleting top level site at " + text + ".");
			}
		}
		if (bDeleteIsForMigration)
		{
			ULS.SendTraceTag(21066181u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Remove references to external resources without deprovisioning them. Site Url: {0}.", text);
		}
		this[text]?.Delete(bDeleteADAccounts, bGradualDelete, bDeleteIsForMigration, bCheckComplianceFlags);
	}

	private void EnsureSiteCollection()
	{
		if (SPGlobal.IsSPO)
		{
			SPSecurity.BlockNonadministrativeCallers();
		}
		if (!m_bInited)
		{
			ULS.SendTraceTag(879716464u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Enumerating all sites in {0}.", (m_Scope == Scope.ContentDatabase) ? m_Database.ToString() : m_Application.ToString());
			if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium))
			{
				ULS.SendTraceTag(879716465u, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Site Enumeration Stack: {0}", Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium));
			}
			if (IsAttached)
			{
				EnsureAttachedSiteCollection();
			}
			else
			{
				EnsureUnattachedSiteCollection();
			}
		}
	}

	private void EnsureAttachedSiteCollection()
	{
		if (m_bInited)
		{
			return;
		}
		SPPersistedObject sPPersistedObject = null;
		switch (m_Scope)
		{
		case Scope.WebApplication:
			sPPersistedObject = m_Application;
			break;
		case Scope.ContentDatabase:
			sPPersistedObject = m_Database;
			break;
		}
		SPSiteLookupProvider siteLookupProvider = sPPersistedObject.ConfigurationDatabase.SiteLookupProvider;
		SPConfigurationDatabaseSiteLookupProvider sPConfigurationDatabaseSiteLookupProvider = siteLookupProvider as SPConfigurationDatabaseSiteLookupProvider;
		SPSiteMapDatabaseSiteLookupProvider sPSiteMapDatabaseSiteLookupProvider = siteLookupProvider as SPSiteMapDatabaseSiteLookupProvider;
		if (sPConfigurationDatabaseSiteLookupProvider == null && sPSiteMapDatabaseSiteLookupProvider == null)
		{
			if (m_Scope == Scope.ContentDatabase)
			{
				m_Names = m_Database.GetSiteNames();
			}
			else
			{
				m_Names = siteLookupProvider.GetSiteNames(m_Application);
			}
		}
		else if (sPConfigurationDatabaseSiteLookupProvider != null)
		{
			if (m_Scope == Scope.ContentDatabase)
			{
				m_Names = m_Database.GetSiteNames(m_CollectionType);
			}
			else
			{
				m_Names = sPConfigurationDatabaseSiteLookupProvider.GetSiteNames(sPPersistedObject, m_Scope, m_CollectionType);
			}
		}
		else if (sPSiteMapDatabaseSiteLookupProvider != null)
		{
			if (m_Scope == Scope.ContentDatabase)
			{
				m_Names = m_Database.GetSiteNames(m_CollectionType);
			}
			else
			{
				m_Names = sPSiteMapDatabaseSiteLookupProvider.GetSiteNames(sPPersistedObject, m_Scope, m_CollectionType);
			}
		}
		m_bInited = true;
	}

	private void EnsureUnattachedSiteCollection()
	{
		if (m_bInited)
		{
			return;
		}
		m_Names = new List<string>();
		new List<string>();
		using SqlCommand sqlCommand = new SqlCommand(SPUnattachedDatabaseUtility.PopulateSiteCollection);
		sqlCommand.CommandType = CommandType.Text;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		SqlSession sqlSession = m_Database.SqlSession;
		using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
		{
			while (sqlDataReader.Read())
			{
				string item = sqlDataReader.GetString(0);
				m_Names.Add(item);
			}
		}
		if ((int)sqlParameter.Value == 0)
		{
			m_bInited = true;
			m_bInited = true;
			return;
		}
		throw new InvalidOperationException();
	}

	internal static void ValidateFileName(string filename, bool overwrite)
	{
		string text = Path.GetDirectoryName(filename);
		if (string.IsNullOrEmpty(text))
		{
			text = Directory.GetCurrentDirectory();
			filename = text + "\\" + filename;
		}
		if (File.Exists(filename) && !overwrite)
		{
			throw new SPException(SPResource.GetString("BackupFileAlreadyExistsStsadm", filename));
		}
		if (Directory.Exists(filename))
		{
			throw new SPException(SPResource.GetString("BackupFileIsExistingDirectory", filename));
		}
		if (!Directory.Exists(text) || (text.Length == 2 && text.EndsWith(":", StringComparison.CurrentCulture)))
		{
			throw new SPException(SPResource.GetString("BackupDirEmpty"));
		}
		try
		{
			using (Microsoft.SharePoint.Utilities.SecurityContext.RevertToSelf())
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(text);
				directoryInfo.GetFiles();
			}
		}
		catch (Exception ex)
		{
			throw new SPException(ex.Message);
		}
	}

	internal static void ValidateSiteUrl(Uri strFullUrl)
	{
		string text = HttpUtility.UrlDecode(strFullUrl.AbsolutePath);
		if (SPGlobal.ContainReservedWebNames(text, bCreate: false))
		{
			throw new SPException(SPResource.GetString("ContainsReservedName", text));
		}
		if (SPConstants.SiteNameMaxLength < text.Length)
		{
			throw new SPException(SPResource.GetString("NameTooLong", text, SPConstants.SiteNameMaxLength));
		}
	}

	IEnumerator<SPSite> IEnumerable<SPSite>.GetEnumerator()
	{
		return GetTypedEnumerator<SPSite>();
	}

	private void VerifyAttachState()
	{
		if (!IsAttached)
		{
			throw new NotSupportedException();
		}
	}

	private void VerifyCurrentUserIsAdministrator()
	{
		if (!WebApplication.Farm.CurrentUserIsAdministrator())
		{
			throw new SecurityException(SPResource.GetString("AccessDenied"));
		}
	}

	private void VerifySiteNotAlreadyInUse(bool siteAlreadyExists, bool bOverwrite, string strSiteUrl)
	{
		if (siteAlreadyExists && !bOverwrite)
		{
			throw new SPException(SPResource.GetString("AlreadyInUseRestoreSiteUrl", strSiteUrl));
		}
	}

	internal static void VerifyHostHeader(bool siteAlreadyExists, SPSite site, bool hostHeaderAsSiteName, string strSiteUrl)
	{
		if (siteAlreadyExists && site.HostHeaderIsSiteName && !hostHeaderAsSiteName)
		{
			throw new SPException(SPResource.GetString("HostHeaderNotSpecifiedSiteUrl", strSiteUrl));
		}
	}

	public SPContentDatabase GetContentDatabaseForSiteCreation(SPSiteSubscription siteSubscription, bool useHostHeaderAsSiteName, Uri siteUri)
	{
		SPContentDatabase sPContentDatabase = null;
		Guid guid = siteSubscription?.Id.Id ?? Guid.Empty;
		bool flag = !SPKillSwitch.IsActivated(s_ShouldUseMonitorForDatabaseSelection, "02/01/2018", "SPO POP DB Selection Monitor Killswitch");
		SPReliabilityMonitor sPReliabilityMonitor = null;
		if (flag)
		{
			sPReliabilityMonitor = new SPReliabilityMonitor(SPOperationId.SiteProvisioning_Provisioning_DatabaseSelection.ToString(), TaggingUtilities.ReserveTag(35656415u), TaggingUtilities.ReserveTag(35656416u), TaggingUtilities.ReserveTag(35656417u), SPComponentId.SiteProvisioning, SPFeatureId.SiteProvisioning_Provisioning, SPOperationId.SiteProvisioning_Provisioning_DatabaseSelection);
			sPReliabilityMonitor.SiteSubscriptionId = guid;
		}
		try
		{
			if (Scope.ContentDatabase == m_Scope)
			{
				sPContentDatabase = m_Database;
			}
			else
			{
				SPSiteCreationParameters siteCreationParameters = SPSiteCreationParameters.Create(WebApplication, siteUri, useHostHeaderAsSiteName, siteSubscription);
				sPContentDatabase = WebApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(siteCreationParameters);
			}
			Dictionary<string, object> properties = null;
			if (flag)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("SiteSubscriptionId", guid);
				dictionary.Add("SiteUrl", siteUri);
				dictionary.Add("Database", (sPContentDatabase != null) ? sPContentDatabase.Name : null);
				properties = dictionary;
			}
			if (sPContentDatabase == null)
			{
				bool flag2 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NonGMSiteCreationProviderLookup);
				string text = $"[GetContentDatabaseForSiteCreation]: Content database selected for [{siteUri}] with SPSiteSubscription [{guid}] is NULL! NonGMSiteCreationProviderLookup isEnabled = [{flag2}], throwing if true";
				if (flag)
				{
					sPReliabilityMonitor.UnexpectedFailure(text, properties);
				}
				ULS.SendTraceTag(36487182u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text);
				if (flag2)
				{
					throw new InvalidOperationException(text);
				}
			}
			if (flag)
			{
				sPReliabilityMonitor.Success(properties);
			}
		}
		catch (Exception ex)
		{
			if (flag)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex);
			}
			throw;
		}
		finally
		{
			if (flag)
			{
				sPReliabilityMonitor.Dispose();
			}
		}
		ULS.SendTraceTag(35656450u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[GetContentDatabaseForSiteCreation]: Successfully selected database [{0}] for site [{1}] with SPSiteSubscription: [{2}]", sPContentDatabase.Name, siteUri, guid);
		return sPContentDatabase;
	}

	private SPPrincipalInfo ResolvePrincipalForSiteCreation(Uri siteUri, Uri siteHostUri, string loginName, out bool isWindowsLegacyAccount, out string userKey)
	{
		isWindowsLegacyAccount = false;
		userKey = null;
		if (string.IsNullOrEmpty(loginName))
		{
			ULS.SendTraceTag(16798610u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The provided loginName is null or empty. Returning null.");
			return null;
		}
		ULS.SendTraceTag(16798611u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Trying to resolve principal. SiteUri: '{0}', LoginName: '{1}'.", siteUri, loginName);
		SPPrincipalInfo sPPrincipalInfo = null;
		using (CreateClaimOperationContextScopeForSiteCreation(siteUri, siteHostUri))
		{
			sPPrincipalInfo = Microsoft.SharePoint.Utilities.SPUtility.ResolvePrincipal(WebApplication, null, loginName, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.Windows, inputIsEmailOnly: false);
			if (sPPrincipalInfo != null)
			{
				isWindowsLegacyAccount = true;
			}
			else
			{
				sPPrincipalInfo = Microsoft.SharePoint.Utilities.SPUtility.ResolvePrincipal(WebApplication, null, loginName, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.MembershipProvider, inputIsEmailOnly: false);
				if (sPPrincipalInfo == null)
				{
					ULS.SendTraceTag(16798612u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The provided loginName did not resolve so throwing excepiton. SiteUri: '{0}', LoginName: '{1}'.", siteUri, loginName);
					throw new SPException(SPResource.GetString("CannotFindUser"));
				}
			}
			if (isWindowsLegacyAccount && !SPKillSwitch.IsActivated(s_UseEnhancedUserKeyPipeline, "6/28/2017", "Replacing flight with killswitch."))
			{
				ULS.SendTraceTag(16798613u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The matching principal is a windows legacy account. SiteUri: '{0}', LoginName: '{1}'.", siteUri, loginName);
			}
			else if (WebApplication.UseClaimsAuthentication)
			{
				ULS.SendTraceTag(16798614u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Getting user key for loginName match. SiteUri: '{0}', LoginName: '{1}'.", siteUri, loginName);
				userKey = Microsoft.SharePoint.Utilities.SPUtility.GetFullUserKeyFromFullName(sPPrincipalInfo.LoginName);
			}
		}
		return sPPrincipalInfo;
	}

	private SPClaimsOperationContextScope CreateClaimOperationContextScopeForSiteCreation(Uri siteUri, Uri siteHostUri)
	{
		SPClaimsOperationContextScope sPClaimsOperationContextScope = null;
		if (null == siteUri)
		{
			ULS.SendTraceTag(16798615u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The site uri is null.");
			return null;
		}
		if (null == siteHostUri)
		{
			ULS.SendTraceTag(16798616u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The site host uri is null.");
			return null;
		}
		if (!siteUri.IsAbsoluteUri)
		{
			ULS.SendTraceTag(16798617u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The site uri is not an absolute uri. SiteUri: '{0}'.", siteUri);
			return null;
		}
		if (!siteHostUri.IsAbsoluteUri)
		{
			ULS.SendTraceTag(16798618u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The site host uri is not an absolute uri. SiteHostUri: '{0}'.", siteHostUri);
			return null;
		}
		if (string.Equals(siteUri.AbsolutePath, "/", StringComparison.OrdinalIgnoreCase) && siteUri.Equals(siteHostUri))
		{
			ULS.SendTraceTag(16798619u, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Creating the root site so don't create a context. SiteUri: '{0}', SiteHostUri: '{1}'.", siteUri, siteHostUri);
			return null;
		}
		return CreateClaimOperationContextScopeOrDefault(siteHostUri);
	}

	private void SetSiteTimeZoneWebProperty(SPWeb spWeb, int timeZoneId)
	{
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SetSiteTimeZoneWebProperty);
		try
		{
			if (flag && timeZoneId > 0)
			{
				spWeb.RegionalSettings.TimeZone.ID = (ushort)timeZoneId;
				ULS.SendTraceTag(24749012u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:SetSiteTimeZoneWebProperty]::Timezone Web Property updated!.  shouldSetSiteTimeZoneWebProperty=[{0}]; timeZoneId=[{1}].", flag.ToString(), timeZoneId.ToString());
			}
			else
			{
				ULS.SendTraceTag(24749013u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:SetSiteTimeZoneWebProperty]::Timezone Web Property will NOT be updated.  shouldSetSiteTimeZoneWebProperty=[{0}]; timeZoneId=[{1}].", flag.ToString(), timeZoneId.ToString());
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24749014u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[SPSiteCollection:SetSiteTimeZoneWebProperty]:: Failed to update the Timezone on the Web Property!  shouldSetSiteTimeZoneWebProperty=[{0}]; timeZoneId=[{1}].  Exception: [{2}]", flag.ToString(), timeZoneId.ToString(), ex.ToString());
		}
	}
}
