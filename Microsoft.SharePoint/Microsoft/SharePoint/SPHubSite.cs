using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Groups;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x020014BB RID: 5307
	[ClientCallableType(Name = "HubSite", ServerTypeId = "{2126D1CE-6A09-463B-80D3-532FC70BC0FE}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ObjectVersionPropertyName = "Version", ETagPropertyName = "Version", PatchUpdateMethodClientName = "UpdateWithFieldValues", DeleteMethodClientName = "Delete", SampleUrl = "{apiroot}/HubSites/HubSite({id})", IsBeta = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPHubSite
	{
		// Token: 0x0600D6F8 RID: 55032 RVA: 0x0054E7D7 File Offset: 0x0054C9D7
		internal static void VerifyHubSiteFeatureSupportedThrow(SPSiteSubscription siteSubscription)
		{
			if (SPGlobal.IsSPO)
			{
				if (siteSubscription == null)
				{
					throw new NotSupportedException();
				}
				if (!VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.HubSites, siteSubscription))
				{
					throw new SPExperimentalFeatureException();
				}
			}
			else if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DepartmentNav))
			{
				throw new SPExperimentalFeatureException();
			}
		}

		// Token: 0x0600D6F9 RID: 55033 RVA: 0x0054E80E File Offset: 0x0054CA0E
		internal static bool IsCurrentUserAdministrator()
		{
			if (SPGlobal.IsSPO)
			{
				return SPTenantAdmin.IsCurrentUserTenantAdministrator();
			}
			return SPFarm.Local.CurrentUserIsAdministrator(true);
		}

		// Token: 0x0600D6FA RID: 55034 RVA: 0x0054E828 File Offset: 0x0054CA28
		internal SPHubSite(SPHubSiteCollection hubSites, SPListItem hubSite)
		{
			if (hubSite == null || hubSites == null)
			{
				throw new ArgumentNullException();
			}
			this.m_HubSites = hubSites;
			Guid guid;
			if (Guid.TryParse(hubSite["HubSiteID"] as string, out guid))
			{
				this.ID = guid;
			}
			this.Title = hubSite.Title;
			if (Guid.TryParse(hubSite["SiteID"] as string, out guid))
			{
				this.SiteId = guid;
			}
			if (Guid.TryParse(hubSite["TenantInstanceID"] as string, out guid))
			{
				this.TenantInstanceId = guid;
			}
			this.SiteUrl = new SPFieldUrlValue(hubSite["SiteURL"] as string).Url;
			this.LogoUrl = new SPFieldUrlValue(hubSite["LogoURL"] as string).Url;
			this.Description = hubSite["Description"] as string;
			this.TargetsAcl = SPHubSite.DeserializeTargetsAcl(hubSite["Targets"] as string);
			Guid guid2;
			if (Guid.TryParse(hubSite["SiteDesignID"] as string, out guid2))
			{
				this.SiteDesignId = guid2;
			}
			this.Version = hubSite.OwsHiddenVersion;
		}

		// Token: 0x0600D6FB RID: 55035 RVA: 0x0054E958 File Offset: 0x0054CB58
		internal SPHubSite(SPHubSiteCollection hubSites, SPHubSiteInformation parameters)
		{
			if (parameters == null || hubSites == null)
			{
				throw new ArgumentNullException();
			}
			this.m_HubSites = hubSites;
			this.ID = parameters.ID;
			this.Title = parameters.Title;
			this.SiteId = parameters.SiteId;
			this.TenantInstanceId = parameters.TenantInstanceId;
			this.SiteUrl = new SPFieldUrlValue(parameters.SiteUrl).Url;
			this.LogoUrl = new SPFieldUrlValue(parameters.LogoUrl).Url;
			this.Description = parameters.Description;
			this.TargetsAcl = SPHubSite.DeserializeTargetsAcl(parameters.Targets);
			this.Version = parameters.Version.Replace("\"", "");
		}

		// Token: 0x0600D6FC RID: 55036 RVA: 0x0054EA14 File Offset: 0x0054CC14
		internal static SPHubSite Create(SPHubSiteCollection hubSites, SPList hubSitesList, SPHubSiteCreationInformation parameters)
		{
			SPListItem splistItem = hubSitesList.Items.Add();
			splistItem["Title"] = parameters.Title;
			splistItem["HubSiteID"] = parameters.SiteId.ToString();
			splistItem["SiteID"] = parameters.SiteId.ToString();
			splistItem["TenantInstanceID"] = parameters.TenantInstanceId;
			splistItem["SiteURL"] = parameters.SiteUrl;
			splistItem["LogoURL"] = parameters.LogoUrl;
			splistItem["Description"] = parameters.Description;
			splistItem["SiteDesignID"] = parameters.SiteDesignId;
			splistItem.Update();
			return new SPHubSite(hubSites, splistItem);
		}

		// Token: 0x170041BC RID: 16828
		// (get) Token: 0x0600D6FD RID: 55037 RVA: 0x0054EAE8 File Offset: 0x0054CCE8
		// (set) Token: 0x0600D6FE RID: 55038 RVA: 0x0054EAF0 File Offset: 0x0054CCF0
		[ClientCallableProperty(IsBeta = true)]
		public Guid ID { get; set; }

		// Token: 0x170041BD RID: 16829
		// (get) Token: 0x0600D6FF RID: 55039 RVA: 0x0054EAF9 File Offset: 0x0054CCF9
		// (set) Token: 0x0600D700 RID: 55040 RVA: 0x0054EB01 File Offset: 0x0054CD01
		[ClientCallable(IsBeta = true)]
		public string Title { get; set; }

		// Token: 0x170041BE RID: 16830
		// (get) Token: 0x0600D701 RID: 55041 RVA: 0x0054EB0A File Offset: 0x0054CD0A
		// (set) Token: 0x0600D702 RID: 55042 RVA: 0x0054EB12 File Offset: 0x0054CD12
		[ClientCallableProperty(IsBeta = true)]
		public Guid SiteId { get; set; }

		// Token: 0x170041BF RID: 16831
		// (get) Token: 0x0600D703 RID: 55043 RVA: 0x0054EB1B File Offset: 0x0054CD1B
		// (set) Token: 0x0600D704 RID: 55044 RVA: 0x0054EB23 File Offset: 0x0054CD23
		[ClientCallableProperty(IsBeta = true)]
		public Guid TenantInstanceId { get; set; }

		// Token: 0x170041C0 RID: 16832
		// (get) Token: 0x0600D705 RID: 55045 RVA: 0x0054EB2C File Offset: 0x0054CD2C
		// (set) Token: 0x0600D706 RID: 55046 RVA: 0x0054EB34 File Offset: 0x0054CD34
		[ClientCallableProperty(IsBeta = true)]
		public string SiteUrl { get; set; }

		// Token: 0x170041C1 RID: 16833
		// (get) Token: 0x0600D707 RID: 55047 RVA: 0x0054EB3D File Offset: 0x0054CD3D
		// (set) Token: 0x0600D708 RID: 55048 RVA: 0x0054EB45 File Offset: 0x0054CD45
		[ClientCallableProperty(IsBeta = true)]
		public string LogoUrl { get; set; }

		// Token: 0x170041C2 RID: 16834
		// (get) Token: 0x0600D709 RID: 55049 RVA: 0x0054EB4E File Offset: 0x0054CD4E
		// (set) Token: 0x0600D70A RID: 55050 RVA: 0x0054EB56 File Offset: 0x0054CD56
		[ClientCallableProperty(IsBeta = true)]
		public string Description { get; set; }

		// Token: 0x170041C3 RID: 16835
		// (get) Token: 0x0600D70B RID: 55051 RVA: 0x0054EB5F File Offset: 0x0054CD5F
		// (set) Token: 0x0600D70C RID: 55052 RVA: 0x0054EB89 File Offset: 0x0054CD89
		[ClientCallableProperty(IsBeta = true)]
		public string Targets
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPHubSite.UseTargetsStringKillSwitch, "01/19/2018", "Use Targets string instead of serilized TargetsAcl"))
				{
					return SPHubSite.SerializeTargetsAcl(this.TargetsAcl);
				}
				return this._targets;
			}
			set
			{
				if (!SPKillSwitch.IsActivated(SPHubSite.UseTargetsStringKillSwitch, "01/19/2018", "Use Targets string instead of serilized TargetsAcl"))
				{
					this.TargetsAcl = SPHubSite.DeserializeTargetsAcl(value);
					return;
				}
				this._targets = value;
			}
		}

		// Token: 0x170041C4 RID: 16836
		// (get) Token: 0x0600D70D RID: 55053 RVA: 0x0054EBB5 File Offset: 0x0054CDB5
		// (set) Token: 0x0600D70E RID: 55054 RVA: 0x0054EBBD File Offset: 0x0054CDBD
		[ClientCallableProperty(IsBeta = true)]
		public Guid SiteDesignId { get; set; }

		// Token: 0x170041C5 RID: 16837
		// (get) Token: 0x0600D70F RID: 55055 RVA: 0x0054EBC6 File Offset: 0x0054CDC6
		// (set) Token: 0x0600D710 RID: 55056 RVA: 0x0054EBCE File Offset: 0x0054CDCE
		internal SPAcl<SPHubSite.HubSiteUserRights> TargetsAcl { get; set; }

		// Token: 0x170041C6 RID: 16838
		// (get) Token: 0x0600D711 RID: 55057 RVA: 0x0054EBD7 File Offset: 0x0054CDD7
		// (set) Token: 0x0600D712 RID: 55058 RVA: 0x0054EBDF File Offset: 0x0054CDDF
		internal string Version { get; private set; }

		// Token: 0x170041C7 RID: 16839
		// (get) Token: 0x0600D713 RID: 55059 RVA: 0x0054EBE8 File Offset: 0x0054CDE8
		internal bool AvailableToCurrentUser
		{
			get
			{
				if ((!SPKillSwitch.IsActivated(SPSite.FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch") && SPHubSite.IsCurrentUserAdministrator()) || this.TargetsAcl == null || this.TargetsAcl.Count == 0)
				{
					return true;
				}
				if (this.TargetsAcl.DoesUserHavePermissions(SPHubSite.HubSiteUserRights.Join))
				{
					return true;
				}
				if (this.m_HubSites.AllowGroupsInHubSiteTargets)
				{
					foreach (SPAce<SPHubSite.HubSiteUserRights> space in this.TargetsAcl)
					{
						if ((space.GrantRightsMask & SPHubSite.HubSiteUserRights.Join) == SPHubSite.HubSiteUserRights.Join)
						{
							string principalName = space.PrincipalName;
							if (SPUnifiedGroup.IsUnifiedGroup(principalName) && SPClaimEncodingManager.IsEncodedClaim(principalName))
							{
								SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(principalName);
								Guid guid;
								if (Guid.TryParse(spclaim.Value, out guid) && this.m_HubSites.CurrentUserHasMembership(guid))
								{
									ULS.SendTraceTag(36574935U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPHubSite.AvailableToCurrentUser: User has access to this HubSite due to membership in group {0}.", new object[] { spclaim.Value });
									return true;
								}
							}
						}
					}
					return false;
				}
				return false;
			}
		}

		// Token: 0x0600D714 RID: 55060 RVA: 0x0054ED08 File Offset: 0x0054CF08
		internal void GrantRights(string principalName, string displayName, SPHubSite.HubSiteUserRights grantedRights)
		{
			if (this.TargetsAcl == null)
			{
				this.TargetsAcl = new SPAcl<SPHubSite.HubSiteUserRights>();
			}
			if (!SPKillSwitch.IsActivated(SPHubSite.HubSiteRightsDisplayNameKillSwitch, "3/05/2018", "Store DisplayName in HubSite rights SPAcl"))
			{
				this.TargetsAcl.Add(principalName, displayName, null, grantedRights, SPHubSite.HubSiteUserRights.None);
				return;
			}
			this.TargetsAcl.Add(principalName, grantedRights, SPHubSite.HubSiteUserRights.None);
		}

		// Token: 0x0600D715 RID: 55061 RVA: 0x0054ED61 File Offset: 0x0054CF61
		internal void RevokeRights(string principalName)
		{
			if (this.TargetsAcl != null)
			{
				this.TargetsAcl.Remove(principalName);
			}
		}

		// Token: 0x0600D716 RID: 55062 RVA: 0x0054ED77 File Offset: 0x0054CF77
		internal static SPAcl<SPHubSite.HubSiteUserRights> DeserializeTargetsAcl(string serializedAcl)
		{
			if (!string.IsNullOrEmpty(serializedAcl))
			{
				return new SPAcl<SPHubSite.HubSiteUserRights>(serializedAcl);
			}
			return null;
		}

		// Token: 0x0600D717 RID: 55063 RVA: 0x0054ED89 File Offset: 0x0054CF89
		private static string SerializeTargetsAcl(SPAcl<SPHubSite.HubSiteUserRights> hubAcl)
		{
			if (hubAcl == null)
			{
				return null;
			}
			return hubAcl.Serialize();
		}

		// Token: 0x0600D718 RID: 55064 RVA: 0x0054ED98 File Offset: 0x0054CF98
		[ClientCallableMethod(Name = "Delete", RemoveThisObjectFromParentCollection = true)]
		public void Delete()
		{
			if (SPKillSwitch.IsActivated(SPHubSite.DeleteHubSiteFixKillSwitch, "04/20/2018", "DeleteHubSiteFix") && !string.IsNullOrEmpty(this.SiteUrl))
			{
				try
				{
					using (SPSite spsite = new SPSite(this.SiteUrl))
					{
						spsite.RemoveHubSite();
						this.m_HubSites.Remove(this);
						return;
					}
				}
				catch (FileNotFoundException ex)
				{
					ULS.SendExceptionTag(25207201U, ULSCat.msoulscat_WSS_General, ex, "SPHubSite.Delete: Failed to unregister hub site. Will attempt to delete the hubsite record.", new object[0]);
				}
			}
			this.m_HubSites.Delete(this);
		}

		// Token: 0x0600D719 RID: 55065 RVA: 0x0054EE3C File Offset: 0x0054D03C
		[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
		public void Update()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("HubSite_Update", TaggingUtilities.ReserveTag(25207202U), TaggingUtilities.ReserveTag(25207203U), TaggingUtilities.ReserveTag(25207232U), SPLogType.Engagement, null))
			{
				SPListItem listItemById = this.m_HubSites.GetListItemById(this.ID);
				if (listItemById == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25207233U), "Item not found.", null);
					throw new ResourceNotFoundException();
				}
				listItemById["Title"] = this.Title;
				listItemById["SiteID"] = this.SiteId.ToString();
				listItemById["TenantInstanceID"] = this.TenantInstanceId;
				listItemById["SiteURL"] = this.SiteUrl;
				listItemById["LogoURL"] = this.LogoUrl;
				listItemById["Description"] = this.Description;
				listItemById["Targets"] = SPHubSite.SerializeTargetsAcl(this.TargetsAcl);
				listItemById["SiteDesignID"] = this.SiteDesignId;
				listItemById.Update();
				if (!SPKillSwitch.IsActivated(SPHubSite.RefreshSiteDuringHubSiteUpdateKillSwitch, "11/07/2017", "Refresh HubSite data cache for site during HubSite Update"))
				{
					this.PushHubSiteDataToSite();
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0600D71A RID: 55066 RVA: 0x0054EF9C File Offset: 0x0054D19C
		[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
		internal void UpdateWithFieldValues()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("UpdateHubSite", TaggingUtilities.ReserveTag(24405001U), TaggingUtilities.ReserveTag(24405002U), TaggingUtilities.ReserveTag(24405003U), SPLogType.Engagement, null))
			{
				SPListItem listItemById = this.m_HubSites.GetListItemById(this.ID);
				if (listItemById == null)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24912590U), "Item not found.", null);
					throw new ResourceNotFoundException();
				}
				if (SPKillSwitch.IsActivated(SPHubSite.FixHubSiteUpdateKillSwitch, "09/18/2017", "Fix HubSite Update"))
				{
					listItemById.UpdateWithFieldValues();
				}
				else
				{
					if (RESTfulUpdateOperationContext.Current == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24912591U), "Invalid operation context.", null);
						throw new InvalidOperationException();
					}
					if (RESTfulUpdateOperationContext.Current.UpdateOperationType != RESTfulUpdateOperationType.Patch)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24912592U), "Invalid operation type.", null);
						throw new InvalidOperationException();
					}
					NamedClientValueCollection requestValues = RESTfulUpdateOperationContext.Current.RequestValues;
					foreach (string text in SPHubSite.FieldNames)
					{
						ClientValue clientValue;
						if (requestValues.TryGetValue(this.ConvertFieldNameToPropertyName(text), out clientValue) && clientValue != null)
						{
							object obj = null;
							if (clientValue.IsNull == null || !clientValue.IsNull.Value)
							{
								obj = this.ConvertToFieldValue(text, clientValue);
							}
							listItemById[text] = obj;
						}
					}
					listItemById.Update();
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0600D71B RID: 55067 RVA: 0x0054F124 File Offset: 0x0054D324
		private void PushHubSiteDataToSite()
		{
			if (!string.IsNullOrEmpty(this.SiteUrl))
			{
				try
				{
					using (SPSite spsite = new SPSite(this.SiteUrl))
					{
						SPHubSiteData.RetrieveHubSiteData(spsite.RootWeb, null);
					}
				}
				catch (FileNotFoundException)
				{
					ULS.SendTraceTag(25297032U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPHubSite.PushHubSiteDataToSite: SPSite not found. Skipping HubSiteData cache refresh on site.");
				}
			}
		}

		// Token: 0x0600D71C RID: 55068 RVA: 0x0054F19C File Offset: 0x0054D39C
		private string ConvertFieldNameToPropertyName(string fieldName)
		{
			if (fieldName != null)
			{
				if (fieldName == "SiteID")
				{
					return "SiteId";
				}
				if (fieldName == "TenantInstanceID")
				{
					return "TenantInstanceId";
				}
				if (fieldName == "SiteURL")
				{
					return "SiteUrl";
				}
				if (fieldName == "LogoURL")
				{
					return "LogoUrl";
				}
				if (fieldName == "SiteDesignID")
				{
					return "SiteDesignId";
				}
			}
			return fieldName;
		}

		// Token: 0x0600D71D RID: 55069 RVA: 0x0054F210 File Offset: 0x0054D410
		private object ConvertToFieldValue(string fieldName, ClientValue clientValue)
		{
			object obj;
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RunSiteDesignScriptOnHubSiteJoin))
			{
				if (fieldName != null)
				{
					if (fieldName == "SiteDesignID")
					{
						obj = clientValue.ConvertTo(typeof(Guid));
						return obj.ToString();
					}
					if (fieldName == "SiteURL" || fieldName == "LogoURL")
					{
						obj = clientValue.ConvertTo(typeof(string));
						return new SPFieldUrlValue((string)obj);
					}
				}
				return clientValue.ConvertTo(typeof(string));
			}
			obj = clientValue.ConvertTo(typeof(string));
			if (fieldName != null && (fieldName == "SiteURL" || fieldName == "LogoURL"))
			{
				return new SPFieldUrlValue((string)obj);
			}
			return obj;
		}

		// Token: 0x040087B1 RID: 34737
		private const string TITLE = "Title";

		// Token: 0x040087B2 RID: 34738
		private const string HUB_SITE_ID = "HubSiteID";

		// Token: 0x040087B3 RID: 34739
		private const string SITE_ID = "SiteID";

		// Token: 0x040087B4 RID: 34740
		private const string TENANT_INSTANCE_ID = "TenantInstanceID";

		// Token: 0x040087B5 RID: 34741
		private const string SITE_URL = "SiteURL";

		// Token: 0x040087B6 RID: 34742
		private const string LOGO_URL = "LogoURL";

		// Token: 0x040087B7 RID: 34743
		private const string DESCRIPTION = "Description";

		// Token: 0x040087B8 RID: 34744
		private const string TARGETS = "Targets";

		// Token: 0x040087B9 RID: 34745
		private const string SITE_DESIGN_ID = "SiteDesignID";

		// Token: 0x040087BA RID: 34746
		internal static readonly Guid DefaultNoHubLogoKillSwitch = new Guid("9205DBEF-0DB5-4792-9F99-E9DA8EE6ED04");

		// Token: 0x040087BB RID: 34747
		private readonly SPHubSiteCollection m_HubSites;

		// Token: 0x040087BC RID: 34748
		private static Guid UseTargetsStringKillSwitch = new Guid("BD5E3604-55F3-4B0E-B5A7-9095880BB51D");

		// Token: 0x040087BD RID: 34749
		private string _targets;

		// Token: 0x040087BE RID: 34750
		private static readonly Guid HubSiteRightsDisplayNameKillSwitch = new Guid("7479585F-1D32-45CF-AC19-FDDF957E9BC1");

		// Token: 0x040087BF RID: 34751
		private static Guid DeleteHubSiteFixKillSwitch = new Guid("EBBF6667-DE1C-4EAA-B587-8EE1B65F33F5");

		// Token: 0x040087C0 RID: 34752
		private static Guid RefreshSiteDuringHubSiteUpdateKillSwitch = new Guid("16118C55-1349-42DC-81D0-653439586F58");

		// Token: 0x040087C1 RID: 34753
		private static readonly Guid FixHubSiteUpdateKillSwitch = new Guid("3705C962-41A3-4EDB-8F9A-3E984DFFF8E2");

		// Token: 0x040087C2 RID: 34754
		private static readonly string[] FieldNames = new string[] { "Title", "SiteID", "TenantInstanceID", "SiteURL", "LogoURL", "Description", "Targets", "SiteDesignID" };

		// Token: 0x020014BC RID: 5308
		[Flags]
		internal enum HubSiteUserRights : ulong
		{
			// Token: 0x040087CE RID: 34766
			None = 0UL,
			// Token: 0x040087CF RID: 34767
			Join = 1UL
		}
	}
}
