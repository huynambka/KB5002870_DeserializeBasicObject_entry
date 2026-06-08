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

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009D1 RID: 2513
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPSiteCollection : SPBaseCollection, IEnumerable<SPSite>, ICollection, IEnumerable
	{
		// Token: 0x06006846 RID: 26694 RVA: 0x0030F316 File Offset: 0x0030D516
		internal SPSiteCollection(SPContentDatabase database, SPUrlZone urlZone)
			: this(database, urlZone, SPSiteCollection.CollectionType.NonRedirected)
		{
		}

		// Token: 0x06006847 RID: 26695 RVA: 0x0030F321 File Offset: 0x0030D521
		internal SPSiteCollection(SPContentDatabase database, SPUrlZone urlZone, SPSiteCollection.CollectionType collectionType)
		{
			this.m_Scope = SPSiteCollection.Scope.ContentDatabase;
			this.m_Database = database;
			this.m_Application = database.WebApplication;
			this.m_Zone = urlZone;
			this.m_CollectionType = collectionType;
		}

		// Token: 0x06006848 RID: 26696 RVA: 0x0030F351 File Offset: 0x0030D551
		internal SPSiteCollection(SPWebApplication webApplication, SPUrlZone zone)
			: this(webApplication, zone, SPSiteCollection.CollectionType.NonRedirected)
		{
		}

		// Token: 0x06006849 RID: 26697 RVA: 0x0030F35C File Offset: 0x0030D55C
		internal SPSiteCollection(SPWebApplication webApplication, SPUrlZone zone, SPSiteCollection.CollectionType collectionType)
		{
			this.m_Scope = SPSiteCollection.Scope.WebApplication;
			this.m_Application = webApplication;
			this.m_Zone = zone;
			this.m_CollectionType = collectionType;
		}

		// Token: 0x17001DA9 RID: 7593
		// (get) Token: 0x0600684A RID: 26698 RVA: 0x0030F380 File Offset: 0x0030D580
		public string[] Names
		{
			get
			{
				this.EnsureSiteCollection();
				List<string> list = this.m_Names as List<string>;
				if (list != null)
				{
					return list.ToArray();
				}
				string[] array = new string[this.m_Names.Count];
				this.m_Names.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x17001DAA RID: 7594
		// (get) Token: 0x0600684B RID: 26699 RVA: 0x0030F3C8 File Offset: 0x0030D5C8
		internal override bool IsDirty
		{
			get
			{
				return !this.m_bInited;
			}
		}

		// Token: 0x17001DAB RID: 7595
		// (get) Token: 0x0600684C RID: 26700 RVA: 0x0030F3D3 File Offset: 0x0030D5D3
		[Obsolete]
		public SPVirtualServer VirtualServer
		{
			get
			{
				return new SPVirtualServer(this.m_Application, this.m_Zone);
			}
		}

		// Token: 0x17001DAC RID: 7596
		// (get) Token: 0x0600684D RID: 26701 RVA: 0x0030F3E6 File Offset: 0x0030D5E6
		public SPWebApplication WebApplication
		{
			get
			{
				return this.m_Application;
			}
		}

		// Token: 0x17001DAD RID: 7597
		// (get) Token: 0x0600684E RID: 26702 RVA: 0x0030F3EE File Offset: 0x0030D5EE
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				this.EnsureSiteCollection();
				return this.m_Names.Count;
			}
		}

		// Token: 0x0600684F RID: 26703 RVA: 0x0030F401 File Offset: 0x0030D601
		internal override object ItemAtIndex(int iIndex)
		{
			this.EnsureSiteCollection();
			return this[iIndex];
		}

		// Token: 0x06006850 RID: 26704 RVA: 0x0030F410 File Offset: 0x0030D610
		internal override void Undirty()
		{
			this.EnsureSiteCollection();
		}

		// Token: 0x17001DAE RID: 7598
		public SPSite this[int index]
		{
			get
			{
				this.EnsureSiteCollection();
				if (index < 0 || index >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this[this.m_Names[index]];
			}
		}

		// Token: 0x17001DAF RID: 7599
		public SPSite this[string strSiteName]
		{
			get
			{
				if (strSiteName == null)
				{
					throw new ArgumentNullException("strSiteName");
				}
				Uri uri = this.WebApplication.GetResponseUri(this.m_Zone, strSiteName);
				SPSiteCollection.ValidateSiteUrl(uri);
				SPSite spsite = null;
				try
				{
					if (!this.IsAttached)
					{
						bool flag = false;
						bool flag2 = strSiteName.IndexOf("://", StringComparison.Ordinal) >= 0;
						if (!string.IsNullOrEmpty(strSiteName) && !SPUtilityInternal.StsStartsWith(strSiteName, "/") && !flag2)
						{
							uri = new Uri(uri.Scheme + "://" + strSiteName);
							flag = true;
						}
						else if (flag2)
						{
							flag = SPUnattachedDatabaseUtility.IsHostHeaderUrl(this.WebApplication, uri);
						}
						spsite = new SPSite(this.m_Database, uri, flag);
						return spsite;
					}
					spsite = new SPSite(this.WebApplication.Farm, uri, false);
					if (this.m_Scope == SPSiteCollection.Scope.ContentDatabase)
					{
						if (this.m_Database.Id != spsite.ContentDatabaseId)
						{
							spsite = null;
						}
					}
					else if (this.m_Scope == SPSiteCollection.Scope.WebApplication && spsite.WebApplication.Id != this.WebApplication.Id)
					{
						spsite = null;
					}
				}
				catch (FileNotFoundException)
				{
					spsite = null;
				}
				return spsite;
			}
		}

		// Token: 0x17001DB0 RID: 7600
		// (get) Token: 0x06006853 RID: 26707 RVA: 0x0030F56C File Offset: 0x0030D76C
		internal bool IsAttached
		{
			get
			{
				if (this.m_Database != null && !this.m_Database.IsAttachedToFarm)
				{
					string text = string.Format("Database [{0}] is not attached to farm {1}.", this.m_Database.Id, this.m_Database.Farm.Id);
					ULS.SendTraceTag(23369564U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, text);
					return false;
				}
				return true;
			}
		}

		// Token: 0x06006854 RID: 26708 RVA: 0x0030F5DC File Offset: 0x0030D7DC
		public SPSite Add(string siteUrl, string ownerLogin, string ownerEmail)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				LCID = (uint)SPGlobal.ServerCulture.LCID,
				WebTemplate = "STS",
				OwnerLogin = ownerLogin,
				OwnerName = ownerLogin,
				OwnerEmail = ownerEmail
			});
		}

		// Token: 0x06006855 RID: 26709 RVA: 0x0030F630 File Offset: 0x0030D830
		public SPSite Add(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail
			});
		}

		// Token: 0x06006856 RID: 26710 RVA: 0x0030F688 File Offset: 0x0030D888
		public SPSite Add(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail
			});
		}

		// Token: 0x06006857 RID: 26711 RVA: 0x0030F6F8 File Offset: 0x0030D8F8
		public SPSite Add(string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = compatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail
			});
		}

		// Token: 0x06006858 RID: 26712 RVA: 0x0030F770 File Offset: 0x0030D970
		public SPSite Add(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, bool useHostHeaderAsSiteName)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				UseHostHeaderAsSiteName = useHostHeaderAsSiteName
			});
		}

		// Token: 0x06006859 RID: 26713 RVA: 0x0030F7E8 File Offset: 0x0030D9E8
		public SPSite Add(string siteUrl, string title, string description, uint nLCID, int compatibiliyLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, bool useHostHeaderAsSiteName)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = compatibiliyLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				UseHostHeaderAsSiteName = useHostHeaderAsSiteName
			});
		}

		// Token: 0x0600685A RID: 26714 RVA: 0x0030F868 File Offset: 0x0030DA68
		public SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, bool useHostHeaderAsSiteName)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteSubscription = siteSubscription,
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				UseHostHeaderAsSiteName = useHostHeaderAsSiteName
			});
		}

		// Token: 0x0600685B RID: 26715 RVA: 0x0030F8E8 File Offset: 0x0030DAE8
		public SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, bool useHostHeaderAsSiteName)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteSubscription = siteSubscription,
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = compatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				UseHostHeaderAsSiteName = useHostHeaderAsSiteName
			});
		}

		// Token: 0x0600685C RID: 26716 RVA: 0x0030F970 File Offset: 0x0030DB70
		public SPSite Add(string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				DatabaseServer = databaseServer,
				DatabaseName = databaseName,
				UserName = userName,
				Password = password
			});
		}

		// Token: 0x0600685D RID: 26717 RVA: 0x0030FA00 File Offset: 0x0030DC00
		public SPSite Add(string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = compatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				DatabaseServer = databaseServer,
				DatabaseName = databaseName,
				UserName = userName,
				Password = password
			});
		}

		// Token: 0x0600685E RID: 26718 RVA: 0x0030FA98 File Offset: 0x0030DC98
		public SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteSubscription = siteSubscription,
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				DatabaseServer = databaseServer,
				DatabaseName = databaseName,
				UserName = userName,
				Password = password
			});
		}

		// Token: 0x0600685F RID: 26719 RVA: 0x0030FB30 File Offset: 0x0030DD30
		public SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteSubscription = siteSubscription,
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = compatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				DatabaseServer = databaseServer,
				DatabaseName = databaseName,
				UserName = userName,
				Password = password
			});
		}

		// Token: 0x06006860 RID: 26720 RVA: 0x0030FBD0 File Offset: 0x0030DDD0
		internal SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password, string strQuotaTemplate, string sscRootWebUrl, bool bUseHostHeaderAsSiteName)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteSubscription = siteSubscription,
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				DatabaseServer = databaseServer,
				DatabaseName = databaseName,
				UserName = userName,
				Password = password,
				QuotaTemplate = strQuotaTemplate,
				SSCRootWebUrl = sscRootWebUrl,
				UseHostHeaderAsSiteName = bUseHostHeaderAsSiteName
			});
		}

		// Token: 0x06006861 RID: 26721 RVA: 0x0030FC80 File Offset: 0x0030DE80
		internal SPSite Add(SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string databaseServer, string databaseName, string userName, string password, string strQuotaTemplate, string sscRootWebUrl, bool bUseHostHeaderAsSiteName)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				SiteSubscription = siteSubscription,
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = compatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				DatabaseServer = databaseServer,
				DatabaseName = databaseName,
				UserName = userName,
				Password = password,
				QuotaTemplate = strQuotaTemplate,
				SSCRootWebUrl = sscRootWebUrl,
				UseHostHeaderAsSiteName = bUseHostHeaderAsSiteName
			});
		}

		// Token: 0x06006862 RID: 26722 RVA: 0x0030FD38 File Offset: 0x0030DF38
		internal static void ValidateSiteCompatibilityLevel(SPWebApplication application, SPSiteSubscription siteSubscription, int compatibilityLevel)
		{
			if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(compatibilityLevel))
			{
				throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { compatibilityLevel }));
			}
			if (siteSubscription != null)
			{
				SPCompatibilityRange spcompatibilityRange = SPTenantAdmin.GetEffectiveCompatibilityRange(application, siteSubscription);
				if (!spcompatibilityRange.IsValid(compatibilityLevel))
				{
					throw new SPException(SPResource.GetString("UnsupportedCompatibilityLevelSiteSubscription", new object[]
					{
						compatibilityLevel,
						siteSubscription.Id,
						spcompatibilityRange.Serialize()
					}));
				}
			}
			else if (application != null)
			{
				SPCompatibilityRange spcompatibilityRange = application.CompatibilityRange;
				if (!spcompatibilityRange.IsValid(compatibilityLevel))
				{
					throw new SPException(SPResource.GetString("UnsupportedCompatibilityLevelWebApp", new object[]
					{
						compatibilityLevel,
						application.Id,
						spcompatibilityRange.Serialize()
					}));
				}
			}
		}

		// Token: 0x06006863 RID: 26723 RVA: 0x0030FE0C File Offset: 0x0030E00C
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
			if ((num = SPUtilityInternal.IndexOfIllegalCharInUrlPath(text, false)) >= 0)
			{
				throw new SPException(SPResource.GetString("ContainsIllegalChar", new object[]
				{
					text,
					text[num]
				}));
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
					throw new ArgumentException(SPResource.GetString("HostHeaderModeUrlCannotContainLoopbackAddress", new object[] { fullUri.OriginalString }));
				}
				if (SPAlternateUrl.Lookup(SPAlternateUrl.Canonicalize(fullUri)) != null)
				{
					throw new ArgumentException(SPResource.GetString("HostHeaderModeUrlCannotMatchAlternateAccessUrl", new object[] { fullUri.OriginalString }));
				}
				Uri uri = SPAlternateUrl.Canonicalize(fullUri);
				if (!uri.Equals(fullUri) && SPSiteCache.LookupHostHeaderSite(uri, application.Farm) == null)
				{
					throw new ArgumentException(SPResource.GetString("HostHeaderSiteCreationRequiresExistingHostHeaderRootSite", new object[]
					{
						fullUri.ToString(),
						uri.ToString()
					}));
				}
			}
			if (useHostHeaderAsSiteName)
			{
				siteUrl = SPHttpUtility.UrlPathDecode(fullUri.OriginalString, false);
			}
			else
			{
				siteUrl = SPHttpUtility.UrlPathDecode(fullUri.AbsolutePath, false);
			}
			strFullUrl = fullUri.ToString();
			SPSiteCollection.ValidateSiteUrl(fullUri);
			if (application.Prefixes.ContainsWildCardInclusion(siteUrl) || application.WebService.HostHeaderPrefixes.ContainsWildCardInclusion(siteUrl))
			{
				throw new SPException(SPResource.GetString("ContainsReservedName", new object[] { strFullUrl }));
			}
			siteUrl = siteUrl.TrimEnd(new char[] { '/' });
			if (string.IsNullOrEmpty(siteUrl))
			{
				siteUrl = "/";
			}
		}

		// Token: 0x06006864 RID: 26724 RVA: 0x00310058 File Offset: 0x0030E258
		internal SPSite Add(SPContentDatabase database, SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string quotaTemplate, string sscRootWebUrl, bool useHostHeaderAsSiteName)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				ContentDatabase = database,
				SiteSubscription = siteSubscription,
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				QuotaTemplate = quotaTemplate,
				SSCRootWebUrl = sscRootWebUrl,
				UseHostHeaderAsSiteName = useHostHeaderAsSiteName
			});
		}

		// Token: 0x06006865 RID: 26725 RVA: 0x003100F0 File Offset: 0x0030E2F0
		internal SPSite Add(SPContentDatabase database, SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string quotaTemplate, string sscRootWebUrl, bool useHostHeaderAsSiteName, string denyPermMaskGroupId = null)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				ContentDatabase = database,
				SiteSubscription = siteSubscription,
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = compatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				QuotaTemplate = quotaTemplate,
				SSCRootWebUrl = sscRootWebUrl,
				UseHostHeaderAsSiteName = useHostHeaderAsSiteName,
				DenyPermMaskGroupId = denyPermMaskGroupId
			});
		}

		// Token: 0x06006866 RID: 26726 RVA: 0x00310198 File Offset: 0x0030E398
		internal SPSite Add(SPContentDatabase database, SPSiteSubscription siteSubscription, string siteUrl, string title, string description, uint nLCID, int compatibilityLevel, string webTemplate, string ownerLogin, string ownerName, string ownerEmail, string secondaryContactLogin, string secondaryContactName, string secondaryContactEmail, string quotaTemplate, string sscRootWebUrl, bool useHostHeaderAsSiteName, bool overrideCompatibilityRestriction)
		{
			return this.Add(new SPSiteCollectionAddParameters
			{
				ContentDatabase = database,
				SiteSubscription = siteSubscription,
				SiteUrl = siteUrl,
				Title = title,
				Description = description,
				LCID = nLCID,
				CompatibilityLevel = compatibilityLevel,
				WebTemplate = webTemplate,
				OwnerLogin = ownerLogin,
				OwnerName = ownerName,
				OwnerEmail = ownerEmail,
				SecondaryContactLogin = secondaryContactLogin,
				SecondaryContactName = secondaryContactName,
				SecondaryContactEmail = secondaryContactEmail,
				QuotaTemplate = quotaTemplate,
				SSCRootWebUrl = sscRootWebUrl,
				UseHostHeaderAsSiteName = useHostHeaderAsSiteName,
				OverrideCompatibilityRestriction = overrideCompatibilityRestriction
			});
		}

		// Token: 0x06006867 RID: 26727 RVA: 0x00310240 File Offset: 0x0030E440
		public SPSite Add(SPSiteCollectionAddParameters param)
		{
			bool flag = true;
			SPSite spsite;
			try
			{
				spsite = this.AddInternal(param);
			}
			catch (Exception)
			{
				flag = false;
				throw;
			}
			finally
			{
				string text = string.Format(CultureInfo.InvariantCulture, "Succeeded:{0};CreateFromSiteMaster:{1};EffectiveCreateFromSiteMaster:{2};CreatingSiteMaster:{3};Template:{4};Description:{5}", new object[]
				{
					flag,
					param.CreateFromSiteMaster,
					param.EffectiveCreateFromSiteMaster,
					param.CreatingSiteMaster,
					string.IsNullOrEmpty(param.WebTemplate) ? "NULL" : param.WebTemplate,
					string.IsNullOrEmpty(param.Description) ? "NULL" : param.Description
				});
				ULS.SendMappedEventTag(4297173U, ULSEvent.eventWSSSiteCreationResult, new object[] { text });
			}
			return spsite;
		}

		// Token: 0x06006868 RID: 26728 RVA: 0x00310324 File Offset: 0x0030E524
		internal SPSite AddInternal(SPSiteCollectionAddParameters param)
		{
			string text = "Creating SPSite";
			try
			{
				text = string.Format(CultureInfo.InvariantCulture, "Creating SPSite: Title:[{0}];CreateFromSiteMaster:{1};EffectiveCreateFromSiteMaster:{2};CreatingSiteMaster:{3};Template:{4};BatchTableCopy:{6};Description:{5}", new object[]
				{
					param.Title,
					param.CreateFromSiteMaster,
					param.EffectiveCreateFromSiteMaster,
					param.CreatingSiteMaster,
					string.IsNullOrEmpty(param.WebTemplate) ? "NULL" : param.WebTemplate,
					string.IsNullOrEmpty(param.Description) ? "NULL" : param.Description,
					param.BatchTableCopy
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9203871U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception while attempting to create Monitored Scope message: " + ex.ToString());
			}
			SPSite spsite3;
			using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope(text, TraceSeverity.Medium, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(0),
				new SPRequestUsageCounter(100),
				new SPServiceCallCounter(int.MaxValue),
				new SPLockWaitCounter(),
				new SPCPUCycleCounter(),
				new SPSiteCreationMonitor()
			}))
			{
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
				this.VerifyAttachState();
				if (!SPKillSwitch.IsActivated(SPSiteCollection.s_UseSPVersionCompatLevel, "2018/04/13", "POP_UseSPVersionCompatLevel"))
				{
					ULS.SendTraceTag(36976024U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "AddInternal: Skipping GetDefaultCompatibilityLevel, using SPVersion.MaxCompatibilityLevel [{0}].  Incoming value is [{1}]", new object[] { 15, param.CompatibilityLevel });
					param.CompatibilityLevel = 15;
				}
				else
				{
					if (param.CompatibilityLevel == 0)
					{
						param.CompatibilityLevel = Microsoft.SharePoint.Utilities.SPUtility.GetDefaultCompatibilityLevel(this.WebApplication, param.SiteSubscription);
					}
					if (param.OverrideCompatibilityRestriction)
					{
						if (!Microsoft.SharePoint.Utilities.SPUtility.IsValidCompatibilityLevel(param.CompatibilityLevel))
						{
							throw new SPException(SPResource.GetString("InvalidCompatibilityLevel", new object[] { param.CompatibilityLevel }));
						}
						if (!param.CreatingSiteMaster && !this.WebApplication.Farm.CurrentUserIsAdministrator())
						{
							throw new UnauthorizedAccessException();
						}
					}
					else
					{
						SPSiteCollection.ValidateSiteCompatibilityLevel(this.WebApplication, param.SiteSubscription, param.CompatibilityLevel);
					}
				}
				string siteUrl = param.SiteUrl;
				string text2 = null;
				string text3 = null;
				Uri uri;
				string text4;
				SPSiteCollection.ValidateSiteUrlEx(this.WebApplication, this.m_Zone, ref siteUrl, param.UseHostHeaderAsSiteName, out uri, out text4);
				Uri uri2 = SPAlternateUrl.Canonicalize(uri);
				SPContentDatabase spcontentDatabase = param.ContentDatabase;
				if (null == spcontentDatabase)
				{
					if (!string.IsNullOrEmpty(param.DatabaseServer))
					{
						spcontentDatabase = this.WebApplication.ContentDatabases.Add(param.DatabaseServer, param.DatabaseName, param.UserName, param.Password, 2000, 5000, 0);
						this.WebApplication.Update();
					}
					else
					{
						spcontentDatabase = this.GetContentDatabaseForSiteCreation(param.SiteSubscription, param.UseHostHeaderAsSiteName, uri);
					}
				}
				dateTime = DateTime.UtcNow;
				bool flag = false;
				if (!(this.WebApplication is SPAdministrationWebApplication) && this.WebApplication.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts)
				{
					flag = true;
				}
				param.EffectiveCreateFromSiteMaster = spcontentDatabase.SiteMasterManager.GetEffectiveCreateFromSiteMasterFlag(param.CreateFromSiteMaster, param.WebTemplate, flag, param.CreatingSiteMaster, param.CompatibilityLevel);
				param.SiteDatabaseOnSqlAzure = spcontentDatabase.IsSqlAzure;
				string text5 = string.Format(CultureInfo.InvariantCulture, "Creating site: Url [{0}] HostHeader [{1}] CreateFromMaster [{2}] EffectiveCreateFromSiteMaster [{3}] Database [{4}]", new object[] { siteUrl, param.UseHostHeaderAsSiteName, param.CreateFromSiteMaster, param.EffectiveCreateFromSiteMaster, spcontentDatabase.Name });
				ULS.SendTraceTag(959802224U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text5);
				bool flag2 = false;
				if (flag && param.OwnerLogin == "@\\@")
				{
					flag2 = true;
				}
				else
				{
					SPPrincipalInfo spprincipalInfo = this.ResolvePrincipalForSiteCreation(uri, uri2, param.OwnerLogin, out flag2, out text2);
					if (spprincipalInfo != null)
					{
						param.OwnerLogin = spprincipalInfo.LoginName;
					}
				}
				bool flag3 = false;
				if (!string.IsNullOrEmpty(param.SecondaryContactLogin))
				{
					if (flag && param.SecondaryContactLogin == "@\\@")
					{
						flag3 = true;
					}
					else
					{
						SPPrincipalInfo spprincipalInfo = this.ResolvePrincipalForSiteCreation(uri, uri2, param.SecondaryContactLogin, out flag3, out text3);
						if (spprincipalInfo != null)
						{
							param.SecondaryContactLogin = spprincipalInfo.LoginName;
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
				bool flag4 = param.SSCRootWebUrl != null;
				SPRequest sprequest = SPGlobal.CreateSPRequestAndSetIdentity(string.Format(CultureInfo.InvariantCulture, "Site Creation: {0}", new object[] { siteUrl }), flag4, siteUrl);
				ULS.SendTraceTag(959802225U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Creating top level site at {0}", new object[] { text4 });
				Guid guid = this.WebApplication.ConfigurationDatabase.CreateSite(this.WebApplication, spcontentDatabase, siteUrl, param.UseHostHeaderAsSiteName);
				dateTime3 = DateTime.UtcNow;
				Version schemaVersion = spcontentDatabase.SchemaVersion;
				int num = ((schemaVersion == null) ? 0 : schemaVersion.Major);
				int num2 = ((schemaVersion == null) ? 0 : schemaVersion.Minor);
				int num3 = ((schemaVersion == null) ? 0 : schemaVersion.Build);
				int num4 = ((schemaVersion == null) ? 0 : schemaVersion.Revision);
				Version storedProceduresSchemaVersion = spcontentDatabase.StoredProceduresSchemaVersion;
				int num5 = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Major);
				int num6 = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Minor);
				int num7 = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Build);
				int num8 = ((storedProceduresSchemaVersion == null) ? 0 : storedProceduresSchemaVersion.Revision);
				SPSite spsite = null;
				bool flag5 = true;
				string text6;
				if (15 == param.CompatibilityLevel)
				{
					text6 = SPConstant.WSSv5StartSchemaVersion.ToString();
				}
				else
				{
					text6 = SPConstant.WSSv4StartSchemaVersion.ToString();
				}
				try
				{
					try
					{
						SPSiteSubscription siteSubscription = param.SiteSubscription;
						string text7 = string.Empty;
						string text8 = string.Empty;
						HttpContext httpContext = HttpContext.Current;
						if (httpContext != null)
						{
							SPWeb spweb = SPControl.TryGetContextWeb(httpContext);
							if (spweb != null && spweb.PublicPropertiesInited && spweb.CurrentUser != null)
							{
								text7 = spweb.CurrentUser.Name;
								text8 = spweb.CurrentUser.LoginName;
							}
						}
						else
						{
							WindowsIdentity current = WindowsIdentity.GetCurrent();
							if (current != null)
							{
								text7 = current.Name;
								text8 = current.Name;
							}
						}
						StringBuilder stringBuilder = new StringBuilder();
						string text9 = text7;
						text9 = text9.Replace(";", "%3B");
						stringBuilder.Append("Requestor Login: ");
						stringBuilder.Append(text9);
						text9 = text8;
						text9 = text9.Replace(";", "%3B");
						stringBuilder.Append("; Requestor ID: ");
						stringBuilder.Append(text9);
						text9 = ((param.OwnerName == null) ? param.OwnerLogin : param.OwnerName);
						text9 = text9.Replace(";", "%3B");
						stringBuilder.Append("; Admin Login: ");
						stringBuilder.Append(text9);
						text9 = param.OwnerLogin;
						text9 = text9.Replace(";", "%3B");
						stringBuilder.Append("; Admin ID: ");
						stringBuilder.Append(text9);
						text9 = text4;
						text9 = text9.Replace(";", "%3B");
						stringBuilder.Append("; Site URL: ");
						stringBuilder.Append(text9);
						if (siteSubscription != null)
						{
							stringBuilder.Append("; Tenant ID: ");
							stringBuilder.Append(siteSubscription.Id.Id);
						}
						ULSEvent.eventWSS_AuditSiteCollectionCreated.Send(stringBuilder.ToString());
						if (param.SecondaryContactName != null && param.SecondaryContactLogin != null)
						{
							stringBuilder = new StringBuilder();
							text9 = text7;
							text9 = text9.Replace(";", "%3B");
							stringBuilder.Append("Requestor Login: ");
							stringBuilder.Append(text9);
							text9 = text8;
							text9 = text9.Replace(";", "%3B");
							stringBuilder.Append("; Requestor ID: ");
							stringBuilder.Append(text9);
							text9 = param.SecondaryContactName;
							text9 = text9.Replace(";", "%3B");
							stringBuilder.Append("; Admin Login: ");
							stringBuilder.Append(text9);
							text9 = param.SecondaryContactLogin;
							text9 = text9.Replace(";", "%3B");
							stringBuilder.Append("; Admin ID: ");
							stringBuilder.Append(text9);
							text9 = text4;
							text9 = text9.Replace(";", "%3B");
							stringBuilder.Append("; Site URL: ");
							stringBuilder.Append(text9);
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
					SPFeatureActivationContext.Current.WebTemplate = this.GetFriendlyWebTemplate(param.WebTemplate);
					if (param.CreatingSiteMaster)
					{
						SPFeatureActivationContext.Current.ActivationPhase = SPFeatureActivationPhase.CreatingSiteMaster;
						SPFeatureActivationContext.Current.SiteMasterId = guid;
						if (this.IsDelayFeatureActivationEnabled(SPFeatureActivationContext.Current.WebTemplate) && SPFarm.CheckFlag(ServerDebugFlags.DelayCTypesCreation))
						{
							SPFeatureActivationContext.Current.DelayActivateCTypesFeature = true;
						}
					}
					string denyPermMaskGroupId = param.DenyPermMaskGroupId;
					dateTime4 = DateTime.UtcNow;
					if (!flag4)
					{
						sprequest.CreateSite(this.WebApplication.Id, text4, 0, guid, spcontentDatabase.Id, (param.SiteSubscription != null) ? param.SiteSubscription.Id.Id : Guid.Empty, spcontentDatabase.Server, spcontentDatabase.Name, spcontentDatabase.Username, spcontentDatabase.Password, param.Title, param.Description, param.LCID, param.OwnerLogin, text2, param.OwnerName, param.OwnerEmail, param.SecondaryContactLogin, text3, param.SecondaryContactName, param.SecondaryContactEmail, flag, param.UseHostHeaderAsSiteName, num, num2, num3, num4, num5, num6, num7, num8, text6, param.EffectiveCreateFromSiteMaster, denyPermMaskGroupId, param.DesignPackageId, param.HubSiteId);
						if (!param.UseHostHeaderAsSiteName && this.WebApplication.AlternateUrls[uri2] == null)
						{
							this.WebApplication.AlternateUrls.Add(new SPAlternateUrl(uri2, SPUrlZone.Default));
						}
					}
					else
					{
						sprequest.SscCreateSite(this.WebApplication.Id, param.SSCRootWebUrl, text4, 0, guid, spcontentDatabase.Id, (param.SiteSubscription != null) ? param.SiteSubscription.Id.Id : Guid.Empty, spcontentDatabase.Server, spcontentDatabase.Name, spcontentDatabase.Username, spcontentDatabase.Password, param.Title, param.Description, param.LCID, param.OwnerLogin, text2, param.OwnerName, param.OwnerEmail, param.SecondaryContactLogin, text3, param.SecondaryContactName, param.SecondaryContactEmail, flag, param.UseHostHeaderAsSiteName, num, num2, num3, num4, num5, num6, num7, num8, text6, param.EffectiveCreateFromSiteMaster, denyPermMaskGroupId, param.DesignPackageId, param.HubSiteId);
					}
					dateTime5 = DateTime.UtcNow;
					if (param.EffectiveCreateFromSiteMaster)
					{
						spcontentDatabase.SiteMasterManager.CopySiteFromSiteMaster(text4, guid, param, spmonitoredScope);
					}
					spsite = new SPSite(this.WebApplication.Farm, uri, false);
					dateTime6 = DateTime.UtcNow;
					try
					{
						if (spsite.HostHeaderIsSiteName)
						{
							SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(uri2);
							spsite.SetHostHeaderSiteScheme(sphostHeaderSiteUriScheme, false);
						}
						if (string.IsNullOrEmpty(param.QuotaTemplate))
						{
							param.QuotaTemplate = this.WebApplication.DefaultQuotaTemplate;
						}
						SPQuota spquota = this.WebApplication.WebService.QuotaTemplates[param.QuotaTemplate];
						if (!flag4)
						{
							spsite.Quota = spquota;
							spsite.AdministratorOperationMode = true;
						}
						else
						{
							if (spquota == null)
							{
								spquota = new SPQuota(spsite);
								spquota.InitializeFromClone(null);
							}
							spsite.ApplyQuotaForSSC(spquota);
						}
						spsite.SetRequest(sprequest);
						if (param.ShareByEmailEnabled && !spsite.ShareByEmailEnabled)
						{
							spsite.ShareByEmailEnabled = true;
						}
						if (!string.IsNullOrEmpty(param.Classification))
						{
							spsite.Classification = param.Classification;
						}
						if (!spsite.ThicketSupportDisabled)
						{
							spsite.ThicketSupportDisabled = true;
						}
						if (param.SiteSubscription != null && !param.EffectiveCreateFromSiteMaster)
						{
							param.SiteSubscription.Add(spsite);
						}
						dateTime7 = DateTime.UtcNow;
						if (!param.EffectiveCreateFromSiteMaster && !string.IsNullOrEmpty(param.WebTemplate))
						{
							SPWeb spweb2 = null;
							object obj = SPThreadContext.Items[SPConstants.CachedProvisioningSPSite];
							try
							{
								if (SPFarm.Joined)
								{
									using (SPSite spsite2 = new SPSite(spsite.ID, spsite.SystemAccount.UserToken))
									{
										if (SPFeatureActivationContext.Current.DelayActivateCTypesFeature)
										{
											spsite2.ContentTypesAndFieldActivationPending = true;
										}
										using (SPWeb spweb3 = new SPWeb(spsite2, text4, true, spsite2.Request))
										{
											try
											{
												string loginName = spsite.RootWeb.CurrentUser.LoginName;
												this.SetSiteTimeZoneWebProperty(spweb3, param.TimeZoneId);
												spsite.RootWeb.Close();
												SPUser spuser = spweb3.SiteUsers[loginName];
												if ((spsite2.Owner == null || spuser.ID != spsite2.Owner.ID) && (spsite2.SecondaryContact == null || spuser.ID != spsite2.SecondaryContact.ID))
												{
													spweb3.SiteUsers.Remove(loginName);
												}
											}
											catch (SPException)
											{
											}
											spweb3.ApplyWebTemplate(param.WebTemplate);
										}
										goto IL_0DC4;
									}
								}
								spweb2 = new SPWeb(spsite, text4, true, sprequest);
								SPThreadContext.Items[SPConstants.CachedProvisioningSPSite] = spsite;
								this.SetSiteTimeZoneWebProperty(spweb2, param.TimeZoneId);
								spweb2.ApplyWebTemplate(param.WebTemplate);
								IL_0DC4:;
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(1664694071U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception attempting to ApplyWebTemplate to SPSite {0}:\n{1}\nAttempting to delete the site collection.", new object[]
								{
									text4,
									ex2.ToString()
								});
								throw;
							}
							finally
							{
								SPThreadContext.Items[SPConstants.CachedProvisioningSPSite] = obj;
								if (spweb2 != null)
								{
									spweb2.Dispose();
								}
							}
						}
						if (!param.EffectiveCreateFromSiteMaster)
						{
							spsite.NeedsUpgradeFalse();
							if (spsite.CompatibilityLevel < 15)
							{
								spsite.UpgradeManager.NeedsUpgradeFalsePreviousVersion(spsite.RootWeb);
							}
							else
							{
								spsite.UpgradeManager.NeedsUpgradeFalse(spsite.RootWeb);
							}
						}
						dateTime8 = DateTime.UtcNow;
						if (!param.CreatingSiteMaster)
						{
							SPSecurity.IdentityLoggingInfo currentIdentityLoggingInfo = SPSecurity.GetCurrentIdentityLoggingInfo(false);
							string text10;
							string text11;
							if (currentIdentityLoggingInfo != null)
							{
								text10 = currentIdentityLoggingInfo.UserKey;
								text11 = currentIdentityLoggingInfo.Name;
							}
							else
							{
								text10 = string.Empty;
								text11 = string.Empty;
							}
							SPAuditContext spauditContext = new SPAuditContext();
							if (!string.IsNullOrWhiteSpace(param.RequestorUserKey))
							{
								spauditContext.CurrentUserKey = param.RequestorUserKey;
							}
							else
							{
								spauditContext.CurrentUserKey = text10;
							}
							if (!string.IsNullOrWhiteSpace(param.RequestorUserLogin))
							{
								spauditContext.CurrentUserName = param.RequestorUserLogin;
							}
							else
							{
								spauditContext.CurrentUserName = text11;
							}
							if (!string.IsNullOrWhiteSpace(param.RequestorClientIP))
							{
								spauditContext.ClientIP = param.RequestorClientIP;
							}
							if (!string.IsNullOrWhiteSpace(param.RequestorUserAgent))
							{
								spauditContext.UserAgent = param.RequestorUserAgent;
							}
							ULS.SendTraceTag(23945690U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "SPSiteCollection::AddInternal - CurrentUserName: {0}; CurrentUserKey: {1}; ClientIP: {2}; UserAgent: {3}; GroupId: {4}; AADUserId: {5}; ", new object[] { spauditContext.CurrentUserName, spauditContext.CurrentUserKey, spauditContext.ClientIP, spauditContext.UserAgent, spauditContext.GroupId, spauditContext.AADUserId });
							using (SPAuditLog.AuditOverwriteUserScope.CreateAuditOverwriteUserScope("SHAREPOINT\\SiteProvisioningAccount", "S-1-0-0", UserType.System, (param.SiteSubscription != null) ? param.SiteSubscription.Id.Id.ToString() : string.Empty))
							{
								SharePointAuditRecord.WriteSiteItem(SharePointAuditOperation.SiteCollectionCreated, spsite, spauditContext, false);
							}
						}
						dateTime9 = DateTime.UtcNow;
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(1636499U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception attempting to Create Site SPSite {0}:\n{1}\nAttempting to delete the site collection.", new object[]
						{
							text4,
							ex3.ToString()
						});
						try
						{
							if (!SPKillSwitch.IsActivated(new Guid("D331338E-4B75-47E5-8341-4BAC0719A339"), "8/29/2017", "SNAP_GradualDeleteOnFailure"))
							{
								spsite.Delete(SPSiteDeleteFlags.ExpireInRecycleBin);
							}
							else
							{
								spsite.Delete();
							}
							flag5 = false;
						}
						catch (Exception ex4)
						{
							ULS.SendTraceTag(1664694072U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "Exception attempting to delete SPSite {0} after ApplyWebTemplate failure:\n{1}\n", new object[]
							{
								text4,
								ex4.ToString()
							});
						}
						throw;
					}
				}
				catch (Exception ex5)
				{
					ULSEvent.eventWSSCreateSiteFailed.Send(siteUrl, ex5.Message);
					if (flag5)
					{
						if (spcontentDatabase != null)
						{
							if (!SPKillSwitch.IsActivated(new Guid("D331338E-4B75-47E5-8341-4BAC0719A339"), "8/29/2017", "SNAP_GradualDeleteOnFailure"))
							{
								spcontentDatabase.ForceDeleteSite(guid, true, false);
							}
							else
							{
								spcontentDatabase.ForceDeleteSite(guid, false, false);
							}
						}
						else
						{
							this.WebApplication.ConfigurationDatabase.RemoveSite(guid);
						}
					}
					throw;
				}
				if (flag2 || flag3)
				{
					if (flag2)
					{
						spsite.Owner.SyncInfoFromActiveDirectoryToListItem();
					}
					if (flag3 && spsite.SecondaryContact != null)
					{
						spsite.SecondaryContact.SyncInfoFromActiveDirectoryToListItem();
					}
				}
				if (spsite.HostHeaderIsSiteName && SPWebService.ContentService.RequestRoutingMode == SPRequestRoutingMode.HostHeaderSiteBasedMultiUrl)
				{
					this.SetUrlsForSiteCollection(spsite);
				}
				try
				{
					SPExecutionTimeCounter monitor = spmonitoredScope.GetMonitor<SPExecutionTimeCounter>();
					SPSqlQueryCounter monitor2 = spmonitoredScope.GetMonitor<SPSqlQueryCounter>();
					SPServiceCallCounter monitor3 = spmonitoredScope.GetMonitor<SPServiceCallCounter>();
					SPLockWaitCounter monitor4 = spmonitoredScope.GetMonitor<SPLockWaitCounter>();
					SPCPUCycleCounter monitor5 = spmonitoredScope.GetMonitor<SPCPUCycleCounter>();
					SPSiteCreationMonitor spsiteCreationMonitor = null;
					try
					{
						spsiteCreationMonitor = spmonitoredScope.GetMonitor<SPSiteCreationMonitor>();
						if (spsiteCreationMonitor != null)
						{
							spsiteCreationMonitor.DatabaseCheckMillisec = (long)dateTime.Subtract(utcNow).TotalMilliseconds;
							spsiteCreationMonitor.SiteMasterCheckMillisec = (long)dateTime2.Subtract(dateTime).TotalMilliseconds;
							spsiteCreationMonitor.ConfigDBCreateSiteMillisec = (long)dateTime3.Subtract(dateTime2).TotalMilliseconds;
							spsiteCreationMonitor.SpRequestCreateSiteMillisec = (long)dateTime5.Subtract(dateTime4).TotalMilliseconds;
							spsiteCreationMonitor.QuotaTemplateMillisec = (long)dateTime7.Subtract(dateTime6).TotalMilliseconds;
							spsiteCreationMonitor.NonSiteMasterBasedCreationMillisec = (long)dateTime8.Subtract(dateTime7).TotalMilliseconds;
							spsiteCreationMonitor.SPUnifiedAuditingMillisec = (long)dateTime9.Subtract(dateTime8).TotalMilliseconds;
						}
					}
					catch (Exception ex6)
					{
						ULS.SendTraceTag(22582739U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception calculating granular times, resetting all to 0. Ignoring exception: {0}", new object[] { ex6.ToString() });
						if (spsiteCreationMonitor != null)
						{
							spsiteCreationMonitor.DatabaseCheckMillisec = 0L;
							spsiteCreationMonitor.SiteMasterCheckMillisec = 0L;
							spsiteCreationMonitor.ConfigDBCreateSiteMillisec = 0L;
							spsiteCreationMonitor.SpRequestCreateSiteMillisec = 0L;
							spsiteCreationMonitor.QuotaTemplateMillisec = 0L;
							spsiteCreationMonitor.NonSiteMasterBasedCreationMillisec = 0L;
							spsiteCreationMonitor.SPUnifiedAuditingMillisec = 0L;
						}
					}
					ULS.SendTraceTag(3781462U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Site created in {0} msecs using {1} queries. Url [{2}] FromMaster [{3}] Template [{4}] Language [{5}] CompatibilityLevel [{6}] BatchTableCopy [{7}] QueryDuration [{8}] SqlConnectionDuration [{9}] SlowestQueryDatabase [{10}] ServiceCallCount [{11}] Service CallDuration [{12}] LockWaitDuration [{13}] CPU Cycles [{14}] CPU Duration [{15}] databaseCheck [{16}] siteMasterCheck [{17}] configDBCreateSite [{18}] spRequestCreateSite [{19}] ensureSiteMaster [{20}] updateSiteSettings [{21}] updateRootWebProperties [{22}] copyFinalization [{23}] quotaTemplate [{24}] nonSiteMasterBasedCreation [{25}] spUnifiedAuditing [{26}]", new object[]
					{
						(monitor != null) ? monitor.Value.ToString() : "N/A",
						(monitor2 != null) ? monitor2.Value.ToString() : "N/A",
						text4,
						param.EffectiveCreateFromSiteMaster.ToString(),
						param.WebTemplate,
						param.LCID,
						param.CompatibilityLevel,
						param.BatchTableCopy.ToString(),
						(monitor2 != null) ? monitor2.TotalDuration.ToString(CultureInfo.InvariantCulture) : "N/A",
						(monitor2 != null) ? monitor2.TotalConnectionDuration.ToString(CultureInfo.InvariantCulture) : "N/A",
						(monitor2 != null) ? monitor2.SlowestQueryDatabase : "N/A",
						(monitor3 != null) ? monitor3.Value.ToString() : "N/A",
						(monitor3 != null) ? monitor3.TotalDuration.ToString(CultureInfo.InvariantCulture) : "N/A",
						(monitor4 != null) ? monitor4.TotalDuration.ToString(CultureInfo.InvariantCulture) : "N/A",
						(monitor5 != null) ? monitor5.Value.ToString() : "N/A",
						(monitor5 != null) ? monitor5.ValueInMS.ToString() : "N/A",
						(spsiteCreationMonitor != null) ? spsiteCreationMonitor.DatabaseCheckMillisec.ToString() : "N/A",
						(spsiteCreationMonitor != null) ? spsiteCreationMonitor.SiteMasterCheckMillisec.ToString() : "N/A",
						(spsiteCreationMonitor != null) ? spsiteCreationMonitor.ConfigDBCreateSiteMillisec.ToString() : "N/A",
						(spsiteCreationMonitor != null) ? spsiteCreationMonitor.SpRequestCreateSiteMillisec.ToString() : "N/A",
						(spsiteCreationMonitor != null) ? spsiteCreationMonitor.EnsureSiteMasterMillisec.ToString() : "N/A",
						(spsiteCreationMonitor != null) ? spsiteCreationMonitor.UpdateSiteSettingsMillisec.ToString() : "N/A",
						(spsiteCreationMonitor != null) ? spsiteCreationMonitor.UpdateRootWebPropertiesMillisec.ToString() : "N/A",
						(spsiteCreationMonitor != null) ? spsiteCreationMonitor.CopyFinalizationMillisec.ToString() : "N/A",
						(spsiteCreationMonitor != null) ? spsiteCreationMonitor.QuotaTemplateMillisec.ToString() : "N/A",
						(spsiteCreationMonitor != null) ? spsiteCreationMonitor.NonSiteMasterBasedCreationMillisec.ToString() : "N/A",
						(spsiteCreationMonitor != null) ? spsiteCreationMonitor.SPUnifiedAuditingMillisec.ToString() : "N/A"
					});
					SPSiteCreationUsageProvider.LogUsage(spmonitoredScope, guid, param.WebTemplate, param.CreatingSiteMaster, param.EffectiveCreateFromSiteMaster, param.BatchTableCopy, param.SiteDatabaseOnSqlAzure);
				}
				catch (Exception ex7)
				{
					ULS.SendTraceTag(16778052U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Exception attempting to log resource usage for site creation: {0}\n", new object[] { ex7.Message });
				}
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{ "Title", param.Title },
					{ "Description", param.Description },
					{ "OwnerEmail", param.OwnerEmail },
					{ "OwnerName", param.OwnerName },
					{ "QuotaTemplate", param.QuotaTemplate },
					{ "SecondaryContactEmail", param.SecondaryContactEmail },
					{
						"WebApplication",
						this.WebApplication.DisplayName
					}
				};
				SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.Add", param.SiteUrl, dictionary);
				spsite3 = spsite;
			}
			return spsite3;
		}

		// Token: 0x06006869 RID: 26729 RVA: 0x00311B58 File Offset: 0x0030FD58
		private void RevertAllowUnsafeUpsatesForSPWeb(SPWeb spwebToRevert, bool origSpWebAllowUnsafeUpdatesValue)
		{
			if (spwebToRevert == null)
			{
				ULS.SendTraceTag(20546953U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPWeb parameter is NULL!  Skipping revert to AllowUnsafeUpdates property.");
				return;
			}
			try
			{
				spwebToRevert.AllowUnsafeUpdates = origSpWebAllowUnsafeUpdatesValue;
				ULS.SendTraceTag(20546954U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::Revert back original AllowUnsafeUpdates for SPWeb [{0}] to value [{1}].", new object[] { spwebToRevert.ID.ToString() });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20546955U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::Failed to revert back original AllowUnsafeUpdates for SPWeb [{0]].  Swallowing this exception to not harm old behavior.  Exception [{1}]", new object[]
				{
					spwebToRevert.ID.ToString(),
					ex.ToString()
				});
			}
		}

		// Token: 0x0600686A RID: 26730 RVA: 0x00311C10 File Offset: 0x0030FE10
		private void RevertAllowUnsafeUpsatesForSPSite(SPSite siteToRevert, SPSiteCollection.SPSiteAllowUnsafeUpdateTargetLevel targetLevel, bool origSiteLevelAllowUnsafeUpdatesValue, bool origRootWebLevelAllowUnsafeUpdatesValue)
		{
			if (siteToRevert == null)
			{
				ULS.SendTraceTag(20546956U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite parameter is NULL!  Skipping revert to AllowUnsafeUpdates property.");
				return;
			}
			try
			{
				switch (targetLevel)
				{
				case SPSiteCollection.SPSiteAllowUnsafeUpdateTargetLevel.SiteLevelOnly:
					siteToRevert.AllowUnsafeUpdates = origSiteLevelAllowUnsafeUpdatesValue;
					ULS.SendTraceTag(20546957U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite [{0}] AllowUnsafeUpdates property is set to its original value [{1}]", new object[]
					{
						siteToRevert.ID.ToString(),
						origSiteLevelAllowUnsafeUpdatesValue.ToString()
					});
					break;
				case SPSiteCollection.SPSiteAllowUnsafeUpdateTargetLevel.SiteRootWebLevelOnly:
					if (siteToRevert.IsRootWebInitialized)
					{
						siteToRevert.RootWeb.AllowUnsafeUpdates = origRootWebLevelAllowUnsafeUpdatesValue;
						ULS.SendTraceTag(20546958U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite [{0}] RootWeb.AllowUnsafeUpdates property is set to its original value [{1}]", new object[]
						{
							siteToRevert.ID.ToString(),
							origSiteLevelAllowUnsafeUpdatesValue.ToString()
						});
					}
					else
					{
						ULS.SendTraceTag(20546959U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite [{0}] RootWeb property is null.  SKIPPING revert.", new object[]
						{
							siteToRevert.ID.ToString(),
							origSiteLevelAllowUnsafeUpdatesValue.ToString()
						});
					}
					break;
				case SPSiteCollection.SPSiteAllowUnsafeUpdateTargetLevel.BothSiteAndRootWebLevels:
					siteToRevert.AllowUnsafeUpdates = origSiteLevelAllowUnsafeUpdatesValue;
					if (siteToRevert.IsRootWebInitialized)
					{
						siteToRevert.RootWeb.AllowUnsafeUpdates = origRootWebLevelAllowUnsafeUpdatesValue;
						ULS.SendTraceTag(20546960U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite AllowUnsafeUpdates [{0}] set to its Original value [{1}].  It's RootWeb.AllowUnsafeUpdates property is also set to its original value [{2}]", new object[]
						{
							siteToRevert.ID.ToString(),
							origSiteLevelAllowUnsafeUpdatesValue.ToString(),
							origRootWebLevelAllowUnsafeUpdatesValue.ToString()
						});
					}
					else
					{
						ULS.SendTraceTag(20546961U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::SPSite [{0}] RootWeb property is null.  SKIPPING revert.", new object[]
						{
							siteToRevert.ID.ToString(),
							origSiteLevelAllowUnsafeUpdatesValue.ToString()
						});
					}
					break;
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20546962U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:RevertAllosUnsafeUpsatesForSPWeb]::Failed to revert back original AllowUnsafeUpdates for Site [{0]].  Swallowing this exception to not harm old behavior.  Exception [{1}]", new object[]
				{
					siteToRevert.ID.ToString(),
					ex.ToString()
				});
			}
		}

		// Token: 0x0600686B RID: 26731 RVA: 0x00311E58 File Offset: 0x00310058
		private void EnsureAllowUnsafeUpdatesForSPSite(SPSite siteToUpdate, SPSiteCollectionAddParameters param, SPSiteCollection.SPSiteAllowUnsafeUpdateTargetLevel targetLevel, out bool origSiteLevelAllowUnsafeUpdatesValue, out bool origRootWebLevelAllowUnsafeUpdatesValue, out bool isSPSiteAllowUnsafeUpdatesUpdated, out bool isRootWebAllowUnsafeUpdatesUpdated)
		{
			origSiteLevelAllowUnsafeUpdatesValue = false;
			origRootWebLevelAllowUnsafeUpdatesValue = false;
			isSPSiteAllowUnsafeUpdatesUpdated = false;
			isRootWebAllowUnsafeUpdatesUpdated = false;
			if (siteToUpdate == null)
			{
				ULS.SendTraceTag(20546963U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:EnsureAllowUnsafeUpdatesForSPWeb]::SPSite parameter is NULL!  Skipping update to AllowUnsafeUpdates property.");
				return;
			}
			if (param == null)
			{
				ULS.SendTraceTag(20546964U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:EnsureAllowUnsafeUpdatesForSPWeb]::SPSiteCollectionAddParameters parameter is NULL! Skipping update to AllowUnsafeUpdates property.");
			}
		}

		// Token: 0x0600686C RID: 26732 RVA: 0x00311EA8 File Offset: 0x003100A8
		private void EnsureAllowUnsafeUpdatesForSPWeb(SPWeb web, SPSiteCollectionAddParameters param, out bool origSPWebLevelAllowUnsafeUpdatesValue, out bool isSPWebAllowUnsafeUpdatesUpdated)
		{
			origSPWebLevelAllowUnsafeUpdatesValue = false;
			isSPWebAllowUnsafeUpdatesUpdated = false;
			if (web == null)
			{
				ULS.SendTraceTag(20546970U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:EnsureAllowUnsafeUpdatesForSPWeb]::SPWeb parameter is NULL!  Skipping update to AllowUnsafeUpdates property.");
				return;
			}
			if (param == null)
			{
				ULS.SendTraceTag(20546971U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "[SPSiteCollection:EnsureAllowUnsafeUpdatesForSPWeb]::SPSiteCollectionAddParameters parameter is NULL! Skipping update to AllowUnsafeUpdates property.");
			}
		}

		// Token: 0x0600686D RID: 26733 RVA: 0x00311EE4 File Offset: 0x003100E4
		private string GetFriendlyWebTemplate(string rawWebTemplate)
		{
			if (string.IsNullOrEmpty(rawWebTemplate) || !rawWebTemplate.Contains("#"))
			{
				return rawWebTemplate;
			}
			string[] array = new string[] { "#" };
			string[] array2 = rawWebTemplate.Split(array, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length != 2)
			{
				return rawWebTemplate;
			}
			return array2[0];
		}

		// Token: 0x0600686E RID: 26734 RVA: 0x00311F30 File Offset: 0x00310130
		private bool IsDelayFeatureActivationEnabled(string template)
		{
			if (template != null)
			{
				if (template == "SPSPERS")
				{
					return true;
				}
				if (template == "GROUP")
				{
					return true;
				}
			}
			ULS.SendTraceTag(20255896U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "Async Feature is not enabled for Template {0}", new object[] { template });
			return false;
		}

		// Token: 0x0600686F RID: 26735 RVA: 0x00311F88 File Offset: 0x00310188
		private SPClaimsOperationContextScope CreateClaimOperationContextScopeOrDefault(Uri requestUrl)
		{
			SPClaimsOperationContextScope spclaimsOperationContextScope = null;
			try
			{
				if (SPClaimsOperationContext.Current != null)
				{
					ULS.SendTraceTag(4486036U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since there is one on the thread already. Uri: '{0}'", new object[] { SPClaimsOperationContext.Current.Uri });
				}
				else if (null == requestUrl)
				{
					ULS.SendTraceTag(4486037U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Not creating SPClaimsOperationContext since requestUrl is null");
				}
				else
				{
					ULS.SendTraceTag(4486038U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Creating SPClaimsOperationContext using url: '{0}'", new object[] { requestUrl });
					spclaimsOperationContextScope = new SPClaimsOperationContextScope(SPClaimsOperationContext.Create(requestUrl));
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4486039U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "Couldn't create claims operation. Exception: {0}", new object[] { ex });
			}
			return spclaimsOperationContextScope;
		}

		// Token: 0x06006870 RID: 26736 RVA: 0x00312058 File Offset: 0x00310258
		private void SetUrlsForSiteCollection(SPSite site)
		{
			Uri uri = new Uri(site.Url);
			Uri uri2 = SPAlternateUrl.Canonicalize(uri);
			if (!uri2.Equals(uri))
			{
				SPSite spsite = new SPSite(this.WebApplication.Farm, uri2, false);
				List<SPSiteUrl> urls = spsite.GetUrls();
				string pathAndQuery = uri.PathAndQuery;
				foreach (SPSiteUrl spsiteUrl in urls)
				{
					if (!uri2.Equals(spsiteUrl.Url))
					{
						Uri uri3 = new Uri(spsiteUrl.Url, pathAndQuery);
						ULS.SendTraceTag(1716513U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Setting url {0} for the newly created site", new object[] { uri3 });
						site.SetManagedPathUrl(uri3, spsiteUrl.Zone);
					}
				}
			}
		}

		// Token: 0x06006871 RID: 26737 RVA: 0x00312138 File Offset: 0x00310338
		public void Backup(string strSiteUrl, string strFilename, bool bOverwrite)
		{
			this.Backup(strSiteUrl, strFilename, bOverwrite, false, false, false, false);
		}

		// Token: 0x06006872 RID: 26738 RVA: 0x00312148 File Offset: 0x00310348
		internal void Backup(string strSiteUrl, string strFilename, bool bOverwrite, bool readOnlyMode, bool hadWriteLock, bool keepAbsId, bool bypassExtensionsVersionCheck = false)
		{
			using (SPMonitoredScopeFactory.Create(1664316002U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Site Backup", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(300000U)
			}))
			{
				SPSiteCollection.ValidateFileName(strFilename, bOverwrite);
				strSiteUrl = strSiteUrl.TrimEnd(new char[] { '/' });
				Uri responseUri = this.WebApplication.GetResponseUri(this.m_Zone, strSiteUrl);
				string text = responseUri.ToString();
				SPSiteCollection.ValidateSiteUrl(responseUri);
				SPSite spsite = null;
				try
				{
					if (!this.IsAttached)
					{
						spsite = this[strSiteUrl];
					}
					else
					{
						spsite = new SPSite(text);
					}
					Uri uri = new Uri(spsite.Url);
					Uri uri2 = responseUri;
					if (uri.AbsolutePath != uri2.AbsolutePath)
					{
						throw new SPException(SPResource.GetString("BadBackupSiteUrl", new object[0]));
					}
					ULSEvent.eventULS7942.Send(SPResource.GetString("StartSCBackupMessage", new object[]
					{
						text,
						WindowsIdentity.GetCurrent().Name,
						strFilename
					}));
					bool flag = false;
					if (this.IsAttached)
					{
						flag = this.WebApplication.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts;
					}
					spsite.Backup(strFilename, bOverwrite, flag, readOnlyMode, hadWriteLock, keepAbsId, bypassExtensionsVersionCheck);
					ULSEvent.eventULS7943.Send(SPResource.GetString("CompletedSCBackupMessage", new object[]
					{
						text,
						WindowsIdentity.GetCurrent().Name,
						strFilename
					}));
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(5293894U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, "Error backing up site {0}. {1}", new object[] { strSiteUrl, ex });
					throw;
				}
				finally
				{
					if (spsite != null)
					{
						spsite.Close();
					}
				}
			}
		}

		// Token: 0x06006873 RID: 26739 RVA: 0x00312358 File Offset: 0x00310558
		public void Restore(string strSiteUrl, string strFilename, bool bOverwrite)
		{
			this.Restore(strSiteUrl, strFilename, bOverwrite, false);
		}

		// Token: 0x06006874 RID: 26740 RVA: 0x00312364 File Offset: 0x00310564
		public void Restore(string strSiteUrl, string strFilename, bool bOverwrite, bool hostHeaderAsSiteName)
		{
			this.Restore(strSiteUrl, strFilename, bOverwrite, false, hostHeaderAsSiteName);
		}

		// Token: 0x06006875 RID: 26741 RVA: 0x00312374 File Offset: 0x00310574
		internal void Restore(string strSiteUrl, string strFilename, bool bOverwrite, bool bGradualDelete, bool hostHeaderAsSiteName)
		{
			this.Restore(strSiteUrl, strFilename, bOverwrite, bGradualDelete, hostHeaderAsSiteName, false, null, false, null);
		}

		// Token: 0x06006876 RID: 26742 RVA: 0x00312394 File Offset: 0x00310594
		internal void Restore(string strSiteUrl, string strFilename, bool bOverwrite, bool bGradualDelete, bool hostHeaderAsSiteName, bool preserveSiteId, SPSiteSubscription spSiteSubscription = null, bool bypassExtensionsVersionCheck = false, SPContentDatabase contentDb = null)
		{
			this.Restore(strSiteUrl, strFilename, bOverwrite, bGradualDelete, hostHeaderAsSiteName, preserveSiteId, bypassExtensionsVersionCheck, false, spSiteSubscription, contentDb);
		}

		// Token: 0x06006877 RID: 26743 RVA: 0x003123B8 File Offset: 0x003105B8
		internal void Restore(string strSiteUrl, string strFilename, bool bOverwrite, bool bGradualDelete, bool hostHeaderAsSiteName, bool preserveSiteId, bool bypassExtensionsVersionCheck, bool useBulkCopy, SPSiteSubscription spSiteSubscription = null, SPContentDatabase contentDb = null)
		{
			using (SPMonitoredScopeFactory.Create(1697985328U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Site Restore", SPFlexibleMonitoredScope.SPMonitoredScopeOutputFlags.ULS, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(300000U)
			}))
			{
				bool flag = false;
				try
				{
					this.RestoreWithDeleteSupport(strSiteUrl, strFilename, bOverwrite, bGradualDelete, hostHeaderAsSiteName, preserveSiteId, bypassExtensionsVersionCheck, useBulkCopy, spSiteSubscription, contentDb);
				}
				catch (InvalidOperationException ex)
				{
					if (SPKillSwitch.IsActivated(new Guid("963E6C1B-6002-42DA-AEAB-168BCF8BFE0D"), "4/5/2018", "SNAP_NoRestoreOLD"))
					{
						flag = true;
					}
					ULS.SendTraceTag(19670691U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Unexpected, "UseOldRestore being invoked because InvalidOperationException: {0}. Parameters: strSiteUrl: {1}, strFileName: {2}, bOverwrite: {3}, bGradualDelete: {4}, hostHeaderAsSiteName: {5}, spSiteSubscription: {6}, bypassExtensionsVersionCheck:{7}.", new object[]
					{
						ex.ToString(),
						(strSiteUrl != null) ? strSiteUrl : string.Empty,
						(strFilename != null) ? strFilename : string.Empty,
						bOverwrite,
						bGradualDelete,
						hostHeaderAsSiteName,
						(spSiteSubscription == null) ? "null" : spSiteSubscription.Id.Id.ToString(),
						bypassExtensionsVersionCheck
					});
				}
				if (flag)
				{
					this.RestoreOLD(strSiteUrl, strFilename, bOverwrite, bGradualDelete, hostHeaderAsSiteName, preserveSiteId, spSiteSubscription);
				}
				Dictionary<string, string> dictionary = new Dictionary<string, string>
				{
					{ "Filename", strFilename },
					{
						"Overwrite",
						Convert.ToString(bOverwrite)
					},
					{
						"GradualDelete",
						Convert.ToString(bGradualDelete)
					},
					{
						"HostHeaderAsSiteName",
						Convert.ToString(hostHeaderAsSiteName)
					},
					{
						"PreserveSiteId",
						Convert.ToString(preserveSiteId)
					}
				};
				SPAdministratorActionProvider.LogAdministratorAction("Administration.SiteCollection.BackupRestore.Restore", strSiteUrl, dictionary);
			}
		}

		// Token: 0x06006878 RID: 26744 RVA: 0x003125A8 File Offset: 0x003107A8
		private void RestoreOLD(string strSiteUrl, string strFilename, bool bOverwrite, bool bGradualDelete, bool hostHeaderAsSiteName, bool preserveSiteId, SPSiteSubscription spSiteSubscription)
		{
			ULS.SendTraceTag(23369566U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Entering method RestoreOLD.");
			this.VerifyAttachState();
			this.VerifyCurrentUserIsAdministrator();
			Uri uri;
			string text;
			SPSiteCollection.ValidateSiteUrlEx(this.WebApplication, this.m_Zone, ref strSiteUrl, hostHeaderAsSiteName, out uri, out text);
			bool flag = true;
			SPSite spsite = null;
			try
			{
				spsite = new SPSite(text);
			}
			catch (FileNotFoundException)
			{
				flag = false;
			}
			SPSiteCollection.VerifyHostHeader(flag, spsite, hostHeaderAsSiteName, strSiteUrl);
			if (flag && spsite != null)
			{
				bool flag2 = false;
				if (hostHeaderAsSiteName)
				{
					flag2 = !new Uri(strSiteUrl).Equals(spsite.Url);
				}
				else if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(spsite.ServerRelativeUrl, strSiteUrl))
				{
					flag2 = true;
				}
				if (flag2)
				{
					throw new SPException(SPResource.GetString("BadBackupSiteUrl", new object[0]));
				}
			}
			this.VerifySiteNotAlreadyInUse(flag, bOverwrite, text);
			string @string = SPResource.GetString("StartSCRestoreMessage", new object[]
			{
				text,
				WindowsIdentity.GetCurrent().Name,
				strFilename
			});
			string string2 = SPResource.GetString("CompletedSCRestoreMessage", new object[]
			{
				text,
				WindowsIdentity.GetCurrent().Name,
				strFilename
			});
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
					throw new SPException(SPResource.GetString("UrlAlreadyExistsRestoreSite", new object[] { text }));
				}
				SPSiteCollection.ValidatePreserveSiteId(guid);
			}
			SPContentDatabase spcontentDatabase = null;
			if (SPSiteCollection.Scope.ContentDatabase == this.m_Scope)
			{
				spcontentDatabase = this.m_Database;
			}
			SPWebApplication webApplication = this.WebApplication;
			SPContentDatabase spcontentDatabase2 = null;
			if (bOverwrite && spsite != null && spsite.ID == guid)
			{
				spcontentDatabase2 = spsite.ContentDatabase;
				ULS.SendTraceTag(5293895U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "Site {0} already exists and and found on database {1}", new object[]
				{
					spsite.Url,
					spsite.ContentDatabase.Name
				});
			}
			if ((bGradualDelete || (bOverwrite && spsite != null)) && null == spcontentDatabase)
			{
				SPSiteCreationParameters spsiteCreationParameters = SPSiteCreationParameters.Create(this.WebApplication, new Uri(text), hostHeaderAsSiteName, spSiteSubscription, null);
				spcontentDatabase = webApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(spsiteCreationParameters, guid, (this.m_Scope == SPSiteCollection.Scope.ContentDatabase) ? this.m_Database : null, spcontentDatabase2);
			}
			if (bOverwrite && spsite != null)
			{
				try
				{
					SPSiteAdministration spsiteAdministration = new SPSiteAdministration(spsite);
					spsiteAdministration.Delete(false, bGradualDelete);
				}
				catch (FileNotFoundException)
				{
				}
				catch (DirectoryNotFoundException)
				{
				}
			}
			if (spcontentDatabase == null)
			{
				SPSiteCreationParameters spsiteCreationParameters2 = SPSiteCreationParameters.Create(this.WebApplication, new Uri(text), hostHeaderAsSiteName, spSiteSubscription, null);
				spcontentDatabase = webApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(spsiteCreationParameters2, guid, (this.m_Scope == SPSiteCollection.Scope.ContentDatabase) ? this.m_Database : null, null);
			}
			Guid guid2 = Guid.Empty;
			if (preserveSiteId)
			{
				guid2 = webApplication.ConfigurationDatabase.CreateSite(webApplication, spcontentDatabase, strSiteUrl, hostHeaderAsSiteName, guid);
			}
			else
			{
				guid2 = webApplication.ConfigurationDatabase.CreateSite(webApplication, spcontentDatabase, strSiteUrl, hostHeaderAsSiteName);
			}
			try
			{
				using (SPSite newSite = new SPSite(guid2))
				{
					ULS.SendTraceTag(5293896U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "Site collection id: {0} is being restored into database {1}", new object[] { newSite.ID, spcontentDatabase.Name }));
					bool flag3;
					bool flag4;
					newSite.RestoreOLD(strFilename, webApplication.Farm.Services.GetValue<SPWebService>().CreateActiveDirectoryAccounts, out flag3, out flag4);
					spcontentDatabase.RestoreSiteMap(this.WebApplication, true, guid2);
					if (hostHeaderAsSiteName)
					{
						string authority = uri.Authority;
						spcontentDatabase.RenameHostHeaderSite(guid2, authority);
						SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(uri);
						newSite.SetHostHeaderSiteScheme(sphostHeaderSiteUriScheme, true);
					}
					if (flag3)
					{
						newSite.MaintenanceMode = false;
						if (flag4)
						{
							newSite.WriteLocked = true;
						}
						else
						{
							newSite.WriteLocked = false;
						}
					}
					this.LogSiteRestoreToChangeLog(newSite);
					spcontentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
					{
						extension.PostSiteRestore(newSite);
					}, false);
				}
			}
			catch (Exception)
			{
				if (spcontentDatabase != null)
				{
					webApplication.ConfigurationDatabase.RemoveSite(guid2, spcontentDatabase.Id);
				}
				else
				{
					webApplication.ConfigurationDatabase.RemoveSite(guid2);
				}
				throw;
			}
			ULSEvent.eventULS7945.Send(string2);
			SPBackupRestoreSettings restoreSettings = SPBackupRestoreSettings.GetRestoreSettings(strFilename, bOverwrite ? "overwrite" : "new");
			restoreSettings.BackupMethod = SPBackupMethodType.Full;
			SPRestoreEventArgs e = new SPRestoreEventArgs(SPRestoreType.SiteCollection, restoreSettings);
			e.SiteCollectionUrl = uri.OriginalString;
			this.WebApplication.Farm.FireRestoreCompleteEvent(this, e);
		}

		// Token: 0x06006879 RID: 26745 RVA: 0x00312B04 File Offset: 0x00310D04
		private void RestoreWithDeleteSupport(string strSiteUrl, string strFilename, bool bOverwrite, bool bGradualDelete, bool hostHeaderAsSiteName, bool preserveSiteId, bool bypassExtensionsVersionCheck, bool useBulkCopy, SPSiteSubscription spSiteSubscription, SPContentDatabase contentDb)
		{
			ULS.SendTraceTag(23369567U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Entering [SPSiteCollection.RestoreWithDeleteSupport], site collection Url: {0}", new object[] { strSiteUrl });
			this.VerifyAttachState();
			this.VerifyCurrentUserIsAdministrator();
			if (strSiteUrl != null)
			{
				strSiteUrl = strSiteUrl.TrimEnd(new char[] { '/' });
			}
			Uri uri;
			string text;
			SPSiteCollection.ValidateSiteUrlEx(this.WebApplication, this.m_Zone, ref strSiteUrl, hostHeaderAsSiteName, out uri, out text);
			SPContentDatabase spcontentDatabase = null;
			SPSite spsite = null;
			bool flag = true;
			try
			{
				spsite = new SPSite(text);
			}
			catch (FileNotFoundException)
			{
				flag = false;
			}
			SPSiteCollection.VerifyHostHeader(flag, spsite, hostHeaderAsSiteName, strSiteUrl);
			if (flag && spsite != null)
			{
				bool flag2 = false;
				if (hostHeaderAsSiteName)
				{
					flag2 = !new Uri(strSiteUrl).Equals(spsite.Url);
				}
				else if (!Microsoft.SharePoint.Utilities.SPUtility.StsCompareStrings(spsite.ServerRelativeUrl, strSiteUrl))
				{
					flag2 = true;
				}
				if (flag2)
				{
					throw new SPException(SPResource.GetString("BadBackupSiteUrl", new object[0]));
				}
			}
			this.VerifySiteNotAlreadyInUse(flag, bOverwrite, text);
			ULSEvent.eventULS7944.Send(SPResource.GetString("StartSCRestoreMessage", new object[]
			{
				text,
				WindowsIdentity.GetCurrent().Name,
				strFilename
			}));
			Guid guid;
			using (BinaryReader binaryReader = new BinaryReader(File.OpenRead(strFilename)))
			{
				guid = new Guid(binaryReader.ReadBytes(16));
			}
			if (preserveSiteId)
			{
				if (flag)
				{
					throw new SPException(SPResource.GetString("UrlAlreadyExistsRestoreSite", new object[] { text }));
				}
				SPSiteCollection.ValidatePreserveSiteId(guid);
			}
			if (SPSiteCollection.Scope.ContentDatabase == this.m_Scope)
			{
				spcontentDatabase = this.m_Database;
			}
			if (!SPCommonKillSwitches.IsSpecifyContentDBDuringRestoreKillSwitchActivated() && contentDb != null)
			{
				ULS.SendTraceTag(24663692U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "ContentDb is specified, Id: [{0}], Name: [{1}]", new object[] { contentDb.Id, contentDb.Name }));
				spcontentDatabase = contentDb;
			}
			SPContentDatabase spcontentDatabase2 = null;
			if (bOverwrite && spsite != null && spsite.ID == guid)
			{
				spcontentDatabase2 = spsite.ContentDatabase;
				ULS.SendTraceTag(1697985328U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, "Site {0} already exists and was found on database {1}", new object[]
				{
					spsite.Url,
					spsite.ContentDatabase.Name
				});
			}
			if ((bGradualDelete || (bOverwrite && spsite != null)) && null == spcontentDatabase)
			{
				SPSiteCreationParameters spsiteCreationParameters = SPSiteCreationParameters.Create(this.WebApplication, new Uri(text), hostHeaderAsSiteName, spSiteSubscription, null);
				spcontentDatabase = this.WebApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(spsiteCreationParameters, guid, (this.m_Scope == SPSiteCollection.Scope.ContentDatabase) ? this.m_Database : null, spcontentDatabase2);
			}
			if (bOverwrite && spsite != null)
			{
				try
				{
					using (new GrantSiteAdminInScope(spsite))
					{
						spsite.Delete(false, bGradualDelete);
					}
				}
				catch (FileNotFoundException)
				{
				}
				catch (DirectoryNotFoundException)
				{
				}
			}
			if (spcontentDatabase == null)
			{
				SPSiteCreationParameters spsiteCreationParameters2 = SPSiteCreationParameters.Create(this.WebApplication, new Uri(text), hostHeaderAsSiteName, spSiteSubscription, null);
				spcontentDatabase = this.WebApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(spsiteCreationParameters2, guid, (this.m_Scope == SPSiteCollection.Scope.ContentDatabase) ? this.m_Database : null, null);
			}
			if (!spcontentDatabase.SupportsRestoreSiteAsDeleted)
			{
				throw new InvalidOperationException("Database needs to be upgraded");
			}
			Guid guid2 = (preserveSiteId ? guid : Guid.NewGuid());
			try
			{
				ULS.SendTraceTag(1664316002U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Verbose, string.Format(CultureInfo.InvariantCulture, "SPSite [Url={0}][ID={1}] is being restored into database {1}.", new object[] { strSiteUrl, guid2, spcontentDatabase.Name }));
				SPDeletedSite.AddToSiteDeletionQueue(spcontentDatabase, guid2, 2, false, true);
				ULS.SendTraceTag(23369568U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Added site {0} to deletion queue.", new object[] { guid2 });
				bool flag3;
				bool flag4;
				SPSite.RestoreAsDeleted(strFilename, spcontentDatabase, guid2, uri.LocalPath, uri.ToString(), hostHeaderAsSiteName, this.WebApplication.WebService.CreateActiveDirectoryAccounts, out flag3, out flag4, bypassExtensionsVersionCheck, useBulkCopy);
				SPDeletedSite.RemoveSiteFromDeletionQueue(spcontentDatabase, guid2);
				ULS.SendTraceTag(23369569U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Removed site {0} from deletion queue.", new object[] { guid2 });
				if (!SPCommonKillSwitches.IsImmediateForceDeleteEnabled())
				{
					spcontentDatabase.RestoreSiteMap(this.WebApplication, false, guid2, null, false, false);
				}
				else
				{
					spcontentDatabase.RestoreSiteMap(this.WebApplication, false, guid2);
				}
				using (SPSite newSite = new SPSite(guid2))
				{
					using (new GrantSiteAdminInScope(newSite))
					{
						this.LogSiteRestoreToChangeLog(newSite);
						spcontentDatabase.LogChange(guid2, SPChangeCollection.SPChangeTypeSQL.Add, SPChangeCollection.SPChangeObjectType.Site, null);
						new SPEmailMap().RefreshEmailEnabledListsForSite(newSite);
						newSite.EnsureUrlsAfterSiteCollectionRestore(false);
						if ((newSite.Flags & SPSite.BitField.tenantAdministrationSite) > ~(SPSite.BitField.writeLock | SPSite.BitField.readLock | SPSite.BitField.otherLock | SPSite.BitField.diskLock | SPSite.BitField.bandwidthLock | SPSite.BitField.nonpaymentLock | SPSite.BitField.violationLock | SPSite.BitField.diskLockMsgSent | SPSite.BitField.bandwidthLockMsgSent | SPSite.BitField.userLockMsgSent | SPSite.BitField.diskWarningSent | SPSite.BitField.bandwidthWarningSent | SPSite.BitField.recycleBinDisabled | SPSite.BitField.syndicationDisabled | SPSite.BitField.emailDisabled | SPSite.BitField.mayHaveSiteAlerts | SPSite.BitField.trimAuditLog | SPSite.BitField.readOnlyLock | SPSite.BitField.prescanned | SPSite.BitField.userAccountRestriction | SPSite.BitField.userSolutionActivated | SPSite.BitField.resourceWarnSent | SPSite.BitField.resourceMaxSent | SPSite.BitField.resourceMaxLock | SPSite.BitField.hasSiteScopedUserCustomActions | SPSite.BitField.uiVersionConfigurationEnabled | SPSite.BitField.shareByLinkEnabled | SPSite.BitField.tenantAdministrationSite | SPSite.BitField.userDefinedWorkflowsDisabled | SPSite.BitField.httpsHostHeaderSiteUrlScheme | SPSite.BitField.clientObjectModelBypassUseRemoteAPIsPermission | SPSite.BitField.shareByEmailEnabled) && newSite.SiteSubscription != null)
						{
							SPTenantAdmin.SetTenantAdministrationSiteId(newSite.SiteSubscription, newSite.ID);
						}
						if (hostHeaderAsSiteName)
						{
							string authority = uri.Authority;
							spcontentDatabase.RenameHostHeaderSite(guid2, authority);
							SPHostHeaderSiteUriScheme sphostHeaderSiteUriScheme = SPHostHeaderSiteUri.SchemeFromUri(uri);
							newSite.SetHostHeaderSiteScheme(sphostHeaderSiteUriScheme, true);
						}
						if (flag3)
						{
							newSite.MaintenanceMode = false;
							if (flag4)
							{
								newSite.WriteLocked = true;
							}
							else
							{
								newSite.WriteLocked = false;
							}
						}
						spcontentDatabase.DatabaseExtensions.ExecuteForAllExtensions(delegate(SPContentDatabaseExtension extension)
						{
							extension.PostSiteRestore(newSite);
						}, false);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(5293897U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not restore SPSite [Url={0}][ID={1}] from {2} with Preserve = {3}. {4}", new object[] { strSiteUrl, guid2, strFilename, preserveSiteId, ex }));
				try
				{
					if (spcontentDatabase != null)
					{
						this.WebApplication.ConfigurationDatabase.RemoveSite(guid2, spcontentDatabase.Id);
					}
					else
					{
						this.WebApplication.ConfigurationDatabase.RemoveSite(guid2);
					}
					if (spcontentDatabase != null)
					{
						if (!SPCommonKillSwitches.IsImmediateForceDeleteEnabled() && spcontentDatabase.SupportsSiteDeleteBatchExtraCols)
						{
							ULS.SendTraceTag(24408132U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, string.Format(CultureInfo.InvariantCulture, "Force delete SPSite [ID={0}] Immediately.", new object[] { guid2 }));
							spcontentDatabase.ForceDeleteSite(guid2, true, false, false, true, true);
						}
						else
						{
							spcontentDatabase.ForceDeleteSite(guid2, true, false, false, true);
						}
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(5293898U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "Could not delete SPSite {0} due to failed restore. {1}", new object[] { strSiteUrl, ex2 }));
				}
				throw;
			}
			ULSEvent.eventULS7945.Send(SPResource.GetString("CompletedSCRestoreMessage", new object[]
			{
				text,
				WindowsIdentity.GetCurrent().Name,
				strFilename
			}));
			SPBackupRestoreSettings restoreSettings = SPBackupRestoreSettings.GetRestoreSettings(strFilename, bOverwrite ? "overwrite" : "new");
			restoreSettings.BackupMethod = SPBackupMethodType.Full;
			SPRestoreEventArgs e = new SPRestoreEventArgs(SPRestoreType.SiteCollection, restoreSettings);
			e.SiteCollectionUrl = uri.OriginalString;
			this.WebApplication.Farm.FireRestoreCompleteEvent(this, e);
		}

		// Token: 0x0600687A RID: 26746 RVA: 0x0031331C File Offset: 0x0031151C
		internal static void ValidatePreserveSiteId(Guid siteId)
		{
			ULS.SendTraceTag(23369570U, ULSCat.msoulscat_WSS_Backup_Restore, ULSTraceLevel.Medium, "Entering Method ValidatePreserveSiteId ...");
			SPSiteCache.ClearLookupIdCacheEntry(siteId);
			try
			{
				using (SPSite spsite = new SPSite(siteId))
				{
					throw new SPException(SPResource.GetString("AlreadyInUseRestoreSiteId", new object[] { spsite.Url }));
				}
			}
			catch (FileNotFoundException)
			{
			}
			SPWebServiceCollection spwebServiceCollection = new SPWebServiceCollection(SPFarm.Local);
			if (spwebServiceCollection == null)
			{
				return;
			}
			foreach (SPWebService spwebService in spwebServiceCollection)
			{
				SPWebApplicationCollection webApplications = spwebService.WebApplications;
				if (webApplications != null)
				{
					foreach (SPWebApplication spwebApplication in webApplications)
					{
						SPDeletedSiteCollection deletedSites = spwebApplication.GetDeletedSites(siteId);
						if (deletedSites != null && deletedSites.Count > 0)
						{
							throw new SPException(SPResource.GetString("SiteFoundAsDeleted", new object[] { siteId }));
						}
					}
				}
			}
		}

		// Token: 0x0600687B RID: 26747 RVA: 0x00313460 File Offset: 0x00311660
		private void LogSiteRestoreToChangeLog(SPSite site)
		{
			using (new GrantSiteAdminInScope(site))
			{
				site.LogChange(SPChangeCollection.SPChangeTypeSQL.Restore, SPChangeCollection.SPChangeObjectType.Site, null, null, new int?(1), null, null, null);
				foreach (object obj in site.AllWebs)
				{
					SPWeb spweb = (SPWeb)obj;
					site.LogChange(SPChangeCollection.SPChangeTypeSQL.Restore, SPChangeCollection.SPChangeObjectType.Web, spweb, null, new int?(1), null, null, null);
					foreach (object obj2 in spweb.Lists)
					{
						SPList splist = (SPList)obj2;
						site.LogChange(SPChangeCollection.SPChangeTypeSQL.Restore, SPChangeCollection.SPChangeObjectType.List, spweb, splist, new int?(1), null, null, null);
					}
					spweb.Close();
				}
			}
		}

		// Token: 0x0600687C RID: 26748 RVA: 0x003135CC File Offset: 0x003117CC
		public void Delete(string strSiteUrl)
		{
			this.Delete(strSiteUrl, false, false);
		}

		// Token: 0x0600687D RID: 26749 RVA: 0x003135D7 File Offset: 0x003117D7
		public void Delete(string strSiteUrl, bool bDeleteADAccounts)
		{
			this.Delete(strSiteUrl, bDeleteADAccounts, false);
		}

		// Token: 0x0600687E RID: 26750 RVA: 0x003135E2 File Offset: 0x003117E2
		public void Delete(string strSiteUrl, bool bDeleteADAccounts, bool bGradualDelete)
		{
			this.Delete(strSiteUrl, bDeleteADAccounts, bGradualDelete, false);
		}

		// Token: 0x0600687F RID: 26751 RVA: 0x003135EE File Offset: 0x003117EE
		internal void Delete(string strSiteUrl, bool bDeleteADAccounts, bool bGradualDelete, bool bDeleteIsForMigration)
		{
			this.Delete(strSiteUrl, bDeleteADAccounts, bGradualDelete, bDeleteIsForMigration, true);
		}

		// Token: 0x06006880 RID: 26752 RVA: 0x003135FC File Offset: 0x003117FC
		internal void Delete(string strSiteUrl, bool bDeleteADAccounts, bool bGradualDelete, bool bDeleteIsForMigration, bool bCheckComplianceFlags)
		{
			this.VerifyAttachState();
			Uri responseUri = this.WebApplication.GetResponseUri(SPUrlZone.Default, strSiteUrl);
			SPSiteCollection.ValidateSiteUrl(responseUri);
			string text = responseUri.ToString();
			text = text.TrimEnd(new char[] { '/' });
			using (SPRequest request = SPFarm.Request)
			{
				if (bGradualDelete)
				{
					request.LogHelper(SPREQUEST_LOGHELPER_ENUM.SPREQUEST_LOGHELPER_LOG, 7, "Scheduling top level site at " + text + " for deletion.");
				}
				else
				{
					request.LogHelper(SPREQUEST_LOGHELPER_ENUM.SPREQUEST_LOGHELPER_LOG, 7, "Deleting top level site at " + text + ".");
				}
			}
			if (bDeleteIsForMigration)
			{
				ULS.SendTraceTag(21066181U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "Remove references to external resources without deprovisioning them. Site Url: {0}.", new object[] { text });
			}
			SPSite spsite = this[text];
			if (spsite != null)
			{
				spsite.Delete(bDeleteADAccounts, bGradualDelete, bDeleteIsForMigration, bCheckComplianceFlags);
			}
		}

		// Token: 0x06006881 RID: 26753 RVA: 0x003136D8 File Offset: 0x003118D8
		private void EnsureSiteCollection()
		{
			if (SPGlobal.IsSPO)
			{
				SPSecurity.BlockNonadministrativeCallers();
			}
			if (!this.m_bInited)
			{
				ULS.SendTraceTag(879716464U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.High, "Enumerating all sites in {0}.", new object[] { (this.m_Scope == SPSiteCollection.Scope.ContentDatabase) ? this.m_Database.ToString() : this.m_Application.ToString() });
				if (ULS.ShouldTrace(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium))
				{
					ULS.SendTraceTag(879716465U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium, "Site Enumeration Stack: {0}", new object[] { Microsoft.SharePoint.Utilities.SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Medium) });
				}
				if (this.IsAttached)
				{
					this.EnsureAttachedSiteCollection();
					return;
				}
				this.EnsureUnattachedSiteCollection();
			}
		}

		// Token: 0x06006882 RID: 26754 RVA: 0x00313790 File Offset: 0x00311990
		private void EnsureAttachedSiteCollection()
		{
			if (!this.m_bInited)
			{
				SPPersistedObject sppersistedObject = null;
				switch (this.m_Scope)
				{
				case SPSiteCollection.Scope.WebApplication:
					sppersistedObject = this.m_Application;
					break;
				case SPSiteCollection.Scope.ContentDatabase:
					sppersistedObject = this.m_Database;
					break;
				}
				SPSiteLookupProvider siteLookupProvider = sppersistedObject.ConfigurationDatabase.SiteLookupProvider;
				SPConfigurationDatabaseSiteLookupProvider spconfigurationDatabaseSiteLookupProvider = siteLookupProvider as SPConfigurationDatabaseSiteLookupProvider;
				SPSiteMapDatabaseSiteLookupProvider spsiteMapDatabaseSiteLookupProvider = siteLookupProvider as SPSiteMapDatabaseSiteLookupProvider;
				if (spconfigurationDatabaseSiteLookupProvider == null && spsiteMapDatabaseSiteLookupProvider == null)
				{
					if (this.m_Scope == SPSiteCollection.Scope.ContentDatabase)
					{
						this.m_Names = this.m_Database.GetSiteNames(SPSiteCollection.CollectionType.NonRedirected);
					}
					else
					{
						this.m_Names = siteLookupProvider.GetSiteNames(this.m_Application);
					}
				}
				else if (spconfigurationDatabaseSiteLookupProvider != null)
				{
					if (this.m_Scope == SPSiteCollection.Scope.ContentDatabase)
					{
						this.m_Names = this.m_Database.GetSiteNames(this.m_CollectionType);
					}
					else
					{
						this.m_Names = spconfigurationDatabaseSiteLookupProvider.GetSiteNames(sppersistedObject, this.m_Scope, this.m_CollectionType);
					}
				}
				else if (spsiteMapDatabaseSiteLookupProvider != null)
				{
					if (this.m_Scope == SPSiteCollection.Scope.ContentDatabase)
					{
						this.m_Names = this.m_Database.GetSiteNames(this.m_CollectionType);
					}
					else
					{
						this.m_Names = spsiteMapDatabaseSiteLookupProvider.GetSiteNames(sppersistedObject, this.m_Scope, this.m_CollectionType);
					}
				}
				this.m_bInited = true;
			}
		}

		// Token: 0x06006883 RID: 26755 RVA: 0x003138AC File Offset: 0x00311AAC
		private void EnsureUnattachedSiteCollection()
		{
			if (this.m_bInited)
			{
				return;
			}
			this.m_Names = new List<string>();
			new List<string>();
			using (SqlCommand sqlCommand = new SqlCommand(SPUnattachedDatabaseUtility.PopulateSiteCollection))
			{
				sqlCommand.CommandType = CommandType.Text;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				SqlSession sqlSession = this.m_Database.SqlSession;
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
				{
					while (sqlDataReader.Read())
					{
						string @string = sqlDataReader.GetString(0);
						this.m_Names.Add(@string);
					}
				}
				int num = (int)sqlParameter.Value;
				if (num != 0)
				{
					throw new InvalidOperationException();
				}
				this.m_bInited = true;
				this.m_bInited = true;
			}
		}

		// Token: 0x06006884 RID: 26756 RVA: 0x00313990 File Offset: 0x00311B90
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
				throw new SPException(SPResource.GetString("BackupFileAlreadyExistsStsadm", new object[] { filename }));
			}
			if (Directory.Exists(filename))
			{
				throw new SPException(SPResource.GetString("BackupFileIsExistingDirectory", new object[] { filename }));
			}
			if (!Directory.Exists(text) || (text.Length == 2 && text.EndsWith(":", StringComparison.CurrentCulture)))
			{
				throw new SPException(SPResource.GetString("BackupDirEmpty", new object[0]));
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

		// Token: 0x06006885 RID: 26757 RVA: 0x00313A94 File Offset: 0x00311C94
		internal static void ValidateSiteUrl(Uri strFullUrl)
		{
			string text = HttpUtility.UrlDecode(strFullUrl.AbsolutePath);
			if (SPGlobal.ContainReservedWebNames(text, false))
			{
				throw new SPException(SPResource.GetString("ContainsReservedName", new object[] { text }));
			}
			if (SPConstants.SiteNameMaxLength < text.Length)
			{
				throw new SPException(SPResource.GetString("NameTooLong", new object[]
				{
					text,
					SPConstants.SiteNameMaxLength
				}));
			}
		}

		// Token: 0x06006886 RID: 26758 RVA: 0x00313B08 File Offset: 0x00311D08
		IEnumerator<SPSite> IEnumerable<SPSite>.GetEnumerator()
		{
			return base.GetTypedEnumerator<SPSite>();
		}

		// Token: 0x06006887 RID: 26759 RVA: 0x00313B10 File Offset: 0x00311D10
		private void VerifyAttachState()
		{
			if (!this.IsAttached)
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06006888 RID: 26760 RVA: 0x00313B20 File Offset: 0x00311D20
		private void VerifyCurrentUserIsAdministrator()
		{
			if (!this.WebApplication.Farm.CurrentUserIsAdministrator())
			{
				throw new SecurityException(SPResource.GetString("AccessDenied", new object[0]));
			}
		}

		// Token: 0x06006889 RID: 26761 RVA: 0x00313B4C File Offset: 0x00311D4C
		private void VerifySiteNotAlreadyInUse(bool siteAlreadyExists, bool bOverwrite, string strSiteUrl)
		{
			if (siteAlreadyExists && !bOverwrite)
			{
				throw new SPException(SPResource.GetString("AlreadyInUseRestoreSiteUrl", new object[] { strSiteUrl }));
			}
		}

		// Token: 0x0600688A RID: 26762 RVA: 0x00313B7C File Offset: 0x00311D7C
		internal static void VerifyHostHeader(bool siteAlreadyExists, SPSite site, bool hostHeaderAsSiteName, string strSiteUrl)
		{
			if (siteAlreadyExists && site.HostHeaderIsSiteName && !hostHeaderAsSiteName)
			{
				throw new SPException(SPResource.GetString("HostHeaderNotSpecifiedSiteUrl", new object[] { strSiteUrl }));
			}
		}

		// Token: 0x0600688B RID: 26763 RVA: 0x00313BB4 File Offset: 0x00311DB4
		public SPContentDatabase GetContentDatabaseForSiteCreation(SPSiteSubscription siteSubscription, bool useHostHeaderAsSiteName, Uri siteUri)
		{
			SPContentDatabase spcontentDatabase = null;
			Guid guid = ((siteSubscription != null) ? siteSubscription.Id.Id : Guid.Empty);
			bool flag = !SPKillSwitch.IsActivated(SPSiteCollection.s_ShouldUseMonitorForDatabaseSelection, "02/01/2018", "SPO POP DB Selection Monitor Killswitch");
			SPReliabilityMonitor spreliabilityMonitor = null;
			if (flag)
			{
				spreliabilityMonitor = new SPReliabilityMonitor(SPOperationId.SiteProvisioning_Provisioning_DatabaseSelection.ToString(), TaggingUtilities.ReserveTag(35656415U), TaggingUtilities.ReserveTag(35656416U), TaggingUtilities.ReserveTag(35656417U), SPComponentId.SiteProvisioning, SPFeatureId.SiteProvisioning_Provisioning, SPOperationId.SiteProvisioning_Provisioning_DatabaseSelection, SPLogType.Engagement, null);
				spreliabilityMonitor.SiteSubscriptionId = guid;
			}
			try
			{
				if (SPSiteCollection.Scope.ContentDatabase == this.m_Scope)
				{
					spcontentDatabase = this.m_Database;
				}
				else
				{
					SPSiteCreationParameters spsiteCreationParameters = SPSiteCreationParameters.Create(this.WebApplication, siteUri, useHostHeaderAsSiteName, siteSubscription, null);
					spcontentDatabase = this.WebApplication.ContentDatabases.FindBestContentDatabaseForSiteCreation(spsiteCreationParameters);
				}
				Dictionary<string, object> dictionary = null;
				if (flag)
				{
					dictionary = new Dictionary<string, object>
					{
						{ "SiteSubscriptionId", guid },
						{ "SiteUrl", siteUri },
						{
							"Database",
							(spcontentDatabase != null) ? spcontentDatabase.Name : null
						}
					};
				}
				if (spcontentDatabase == null)
				{
					bool flag2 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.NonGMSiteCreationProviderLookup);
					string text = string.Format("[GetContentDatabaseForSiteCreation]: Content database selected for [{0}] with SPSiteSubscription [{1}] is NULL! NonGMSiteCreationProviderLookup isEnabled = [{2}], throwing if true", siteUri, guid, flag2);
					if (flag)
					{
						spreliabilityMonitor.UnexpectedFailure(text, dictionary);
					}
					ULS.SendTraceTag(36487182U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, text);
					if (flag2)
					{
						throw new InvalidOperationException(text);
					}
				}
				if (flag)
				{
					spreliabilityMonitor.Success(dictionary);
				}
			}
			catch (Exception ex)
			{
				if (flag)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
				}
				throw;
			}
			finally
			{
				if (flag)
				{
					spreliabilityMonitor.Dispose();
				}
			}
			ULS.SendTraceTag(35656450U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[GetContentDatabaseForSiteCreation]: Successfully selected database [{0}] for site [{1}] with SPSiteSubscription: [{2}]", new object[] { spcontentDatabase.Name, siteUri, guid });
			return spcontentDatabase;
		}

		// Token: 0x0600688C RID: 26764 RVA: 0x00313DA8 File Offset: 0x00311FA8
		private SPPrincipalInfo ResolvePrincipalForSiteCreation(Uri siteUri, Uri siteHostUri, string loginName, out bool isWindowsLegacyAccount, out string userKey)
		{
			isWindowsLegacyAccount = false;
			userKey = null;
			if (string.IsNullOrEmpty(loginName))
			{
				ULS.SendTraceTag(16798610U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The provided loginName is null or empty. Returning null.");
				return null;
			}
			ULS.SendTraceTag(16798611U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Trying to resolve principal. SiteUri: '{0}', LoginName: '{1}'.", new object[] { siteUri, loginName });
			SPPrincipalInfo spprincipalInfo = null;
			using (this.CreateClaimOperationContextScopeForSiteCreation(siteUri, siteHostUri))
			{
				spprincipalInfo = Microsoft.SharePoint.Utilities.SPUtility.ResolvePrincipal(this.WebApplication, null, loginName, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.Windows, false);
				if (spprincipalInfo != null)
				{
					isWindowsLegacyAccount = true;
				}
				else
				{
					spprincipalInfo = Microsoft.SharePoint.Utilities.SPUtility.ResolvePrincipal(this.WebApplication, null, loginName, SPPrincipalType.User | SPPrincipalType.SecurityGroup, SPPrincipalSource.MembershipProvider, false);
					if (spprincipalInfo == null)
					{
						ULS.SendTraceTag(16798612U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "The provided loginName did not resolve so throwing excepiton. SiteUri: '{0}', LoginName: '{1}'.", new object[] { siteUri, loginName });
						throw new SPException(SPResource.GetString("CannotFindUser", new object[0]));
					}
				}
				if (isWindowsLegacyAccount && !SPKillSwitch.IsActivated(SPSiteCollection.s_UseEnhancedUserKeyPipeline, "6/28/2017", "Replacing flight with killswitch."))
				{
					ULS.SendTraceTag(16798613U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "The matching principal is a windows legacy account. SiteUri: '{0}', LoginName: '{1}'.", new object[] { siteUri, loginName });
				}
				else if (this.WebApplication.UseClaimsAuthentication)
				{
					ULS.SendTraceTag(16798614U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Verbose, "Getting user key for loginName match. SiteUri: '{0}', LoginName: '{1}'.", new object[] { siteUri, loginName });
					userKey = Microsoft.SharePoint.Utilities.SPUtility.GetFullUserKeyFromFullName(spprincipalInfo.LoginName);
				}
			}
			return spprincipalInfo;
		}

		// Token: 0x0600688D RID: 26765 RVA: 0x00313F44 File Offset: 0x00312144
		private SPClaimsOperationContextScope CreateClaimOperationContextScopeForSiteCreation(Uri siteUri, Uri siteHostUri)
		{
			SPClaimsOperationContextScope spclaimsOperationContextScope;
			if (null == siteUri)
			{
				ULS.SendTraceTag(16798615U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The site uri is null.");
				spclaimsOperationContextScope = null;
			}
			else if (null == siteHostUri)
			{
				ULS.SendTraceTag(16798616U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The site host uri is null.");
				spclaimsOperationContextScope = null;
			}
			else if (!siteUri.IsAbsoluteUri)
			{
				ULS.SendTraceTag(16798617U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The site uri is not an absolute uri. SiteUri: '{0}'.", new object[] { siteUri });
				spclaimsOperationContextScope = null;
			}
			else if (!siteHostUri.IsAbsoluteUri)
			{
				ULS.SendTraceTag(16798618U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Unexpected, "The site host uri is not an absolute uri. SiteHostUri: '{0}'.", new object[] { siteHostUri });
				spclaimsOperationContextScope = null;
			}
			else if (string.Equals(siteUri.AbsolutePath, "/", StringComparison.OrdinalIgnoreCase) && siteUri.Equals(siteHostUri))
			{
				ULS.SendTraceTag(16798619U, ULSCat.msoulscat_WSS_ClaimsAuthentication, ULSTraceLevel.Medium, "Creating the root site so don't create a context. SiteUri: '{0}', SiteHostUri: '{1}'.", new object[] { siteUri, siteHostUri });
				spclaimsOperationContextScope = null;
			}
			else
			{
				spclaimsOperationContextScope = this.CreateClaimOperationContextScopeOrDefault(siteHostUri);
			}
			return spclaimsOperationContextScope;
		}

		// Token: 0x0600688E RID: 26766 RVA: 0x0031404C File Offset: 0x0031224C
		private void SetSiteTimeZoneWebProperty(SPWeb spWeb, int timeZoneId)
		{
			bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SetSiteTimeZoneWebProperty);
			try
			{
				if (flag && timeZoneId > 0)
				{
					spWeb.RegionalSettings.TimeZone.ID = (ushort)timeZoneId;
					ULS.SendTraceTag(24749012U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:SetSiteTimeZoneWebProperty]::Timezone Web Property updated!.  shouldSetSiteTimeZoneWebProperty=[{0}]; timeZoneId=[{1}].", new object[]
					{
						flag.ToString(),
						timeZoneId.ToString()
					});
				}
				else
				{
					ULS.SendTraceTag(24749013U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Medium, "[SPSiteCollection:SetSiteTimeZoneWebProperty]::Timezone Web Property will NOT be updated.  shouldSetSiteTimeZoneWebProperty=[{0}]; timeZoneId=[{1}].", new object[]
					{
						flag.ToString(),
						timeZoneId.ToString()
					});
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24749014U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.Unexpected, "[SPSiteCollection:SetSiteTimeZoneWebProperty]:: Failed to update the Timezone on the Web Property!  shouldSetSiteTimeZoneWebProperty=[{0}]; timeZoneId=[{1}].  Exception: [{2}]", new object[]
				{
					flag.ToString(),
					timeZoneId.ToString(),
					ex.ToString()
				});
			}
		}

		// Token: 0x04003DCE RID: 15822
		private SPWebApplication m_Application;

		// Token: 0x04003DCF RID: 15823
		private SPUrlZone m_Zone;

		// Token: 0x04003DD0 RID: 15824
		private SPContentDatabase m_Database;

		// Token: 0x04003DD1 RID: 15825
		private IList<string> m_Names;

		// Token: 0x04003DD2 RID: 15826
		private bool m_bInited;

		// Token: 0x04003DD3 RID: 15827
		private static readonly Guid s_UseEnhancedUserKeyPipeline = new Guid("88D08A9D-059A-43DC-A8D2-4C578BA7E98F");

		// Token: 0x04003DD4 RID: 15828
		private static readonly Guid s_UseSPVersionCompatLevel = new Guid("bff21322-2b51-4157-b1d4-5796e028cfc0");

		// Token: 0x04003DD5 RID: 15829
		private SPSiteCollection.Scope m_Scope;

		// Token: 0x04003DD6 RID: 15830
		private SPSiteCollection.CollectionType m_CollectionType;

		// Token: 0x04003DD7 RID: 15831
		private static readonly Guid s_ShouldUseMonitorForDatabaseSelection = new Guid("bcb2b2a1-06f1-47b2-8cc3-1da4d79e5ed9");

		// Token: 0x020009D2 RID: 2514
		internal enum Scope
		{
			// Token: 0x04003DD9 RID: 15833
			WebApplication,
			// Token: 0x04003DDA RID: 15834
			ContentDatabase
		}

		// Token: 0x020009D3 RID: 2515
		internal enum CollectionType
		{
			// Token: 0x04003DDC RID: 15836
			All,
			// Token: 0x04003DDD RID: 15837
			Redirected,
			// Token: 0x04003DDE RID: 15838
			NonRedirected,
			// Token: 0x04003DDF RID: 15839
			Upgraded
		}

		// Token: 0x020009D4 RID: 2516
		private enum SPSiteAllowUnsafeUpdateTargetLevel
		{
			// Token: 0x04003DE1 RID: 15841
			SiteLevelOnly,
			// Token: 0x04003DE2 RID: 15842
			SiteRootWebLevelOnly,
			// Token: 0x04003DE3 RID: 15843
			BothSiteAndRootWebLevels
		}
	}
}
