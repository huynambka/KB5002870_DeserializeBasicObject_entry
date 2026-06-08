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

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "HubSite", ServerTypeId = "{2126D1CE-6A09-463B-80D3-532FC70BC0FE}", ClientLibraryTargets = ClientLibraryTargets.RESTful, ObjectVersionPropertyName = "Version", ETagPropertyName = "Version", PatchUpdateMethodClientName = "UpdateWithFieldValues", DeleteMethodClientName = "Delete", SampleUrl = "{apiroot}/HubSites/HubSite({id})", IsBeta = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPHubSite
{
	[Flags]
	internal enum HubSiteUserRights : ulong
	{
		None = 0uL,
		Join = 1uL
	}

	private const string TITLE = "Title";

	private const string HUB_SITE_ID = "HubSiteID";

	private const string SITE_ID = "SiteID";

	private const string TENANT_INSTANCE_ID = "TenantInstanceID";

	private const string SITE_URL = "SiteURL";

	private const string LOGO_URL = "LogoURL";

	private const string DESCRIPTION = "Description";

	private const string TARGETS = "Targets";

	private const string SITE_DESIGN_ID = "SiteDesignID";

	internal static readonly Guid DefaultNoHubLogoKillSwitch = new Guid("9205DBEF-0DB5-4792-9F99-E9DA8EE6ED04");

	private readonly SPHubSiteCollection m_HubSites;

	private static Guid UseTargetsStringKillSwitch = new Guid("BD5E3604-55F3-4B0E-B5A7-9095880BB51D");

	private string _targets;

	private static readonly Guid HubSiteRightsDisplayNameKillSwitch = new Guid("7479585F-1D32-45CF-AC19-FDDF957E9BC1");

	private static Guid DeleteHubSiteFixKillSwitch = new Guid("EBBF6667-DE1C-4EAA-B587-8EE1B65F33F5");

	private static Guid RefreshSiteDuringHubSiteUpdateKillSwitch = new Guid("16118C55-1349-42DC-81D0-653439586F58");

	private static readonly Guid FixHubSiteUpdateKillSwitch = new Guid("3705C962-41A3-4EDB-8F9A-3E984DFFF8E2");

	private static readonly string[] FieldNames = new string[8] { "Title", "SiteID", "TenantInstanceID", "SiteURL", "LogoURL", "Description", "Targets", "SiteDesignID" };

	[ClientCallableProperty(IsBeta = true)]
	public Guid ID { get; set; }

	[ClientCallable(IsBeta = true)]
	public string Title { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	public Guid SiteId { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	public Guid TenantInstanceId { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	public string SiteUrl { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	public string LogoUrl { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	public string Description { get; set; }

	[ClientCallableProperty(IsBeta = true)]
	public string Targets
	{
		get
		{
			if (!SPKillSwitch.IsActivated(UseTargetsStringKillSwitch, "01/19/2018", "Use Targets string instead of serilized TargetsAcl"))
			{
				return SerializeTargetsAcl(TargetsAcl);
			}
			return _targets;
		}
		set
		{
			if (!SPKillSwitch.IsActivated(UseTargetsStringKillSwitch, "01/19/2018", "Use Targets string instead of serilized TargetsAcl"))
			{
				TargetsAcl = DeserializeTargetsAcl(value);
			}
			else
			{
				_targets = value;
			}
		}
	}

	[ClientCallableProperty(IsBeta = true)]
	public Guid SiteDesignId { get; set; }

	internal SPAcl<HubSiteUserRights> TargetsAcl { get; set; }

	internal string Version { get; private set; }

	internal bool AvailableToCurrentUser
	{
		get
		{
			if ((!SPKillSwitch.IsActivated(SPSite.FixHubPermissionsKillSwitch, "03/06/2018", "FixHubPermissionsKillSwitch") && IsCurrentUserAdministrator()) || TargetsAcl == null || TargetsAcl.Count == 0)
			{
				return true;
			}
			if (TargetsAcl.DoesUserHavePermissions(HubSiteUserRights.Join))
			{
				return true;
			}
			if (m_HubSites.AllowGroupsInHubSiteTargets)
			{
				foreach (SPAce<HubSiteUserRights> item in TargetsAcl)
				{
					if ((item.GrantRightsMask & HubSiteUserRights.Join) != HubSiteUserRights.Join)
					{
						continue;
					}
					string principalName = item.PrincipalName;
					if (SPUnifiedGroup.IsUnifiedGroup(principalName) && SPClaimEncodingManager.IsEncodedClaim(principalName))
					{
						SPClaim sPClaim = SPClaimEncodingManager.DecodeClaim(principalName);
						if (Guid.TryParse(sPClaim.Value, out var result) && m_HubSites.CurrentUserHasMembership(result))
						{
							ULS.SendTraceTag(36574935u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPHubSite.AvailableToCurrentUser: User has access to this HubSite due to membership in group {0}.", sPClaim.Value);
							return true;
						}
					}
				}
			}
			return false;
		}
	}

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

	internal static bool IsCurrentUserAdministrator()
	{
		if (SPGlobal.IsSPO)
		{
			return SPTenantAdmin.IsCurrentUserTenantAdministrator();
		}
		return SPFarm.Local.CurrentUserIsAdministrator(allowContentApplicationAccess: true);
	}

	internal SPHubSite(SPHubSiteCollection hubSites, SPListItem hubSite)
	{
		if (hubSite == null || hubSites == null)
		{
			throw new ArgumentNullException();
		}
		m_HubSites = hubSites;
		if (Guid.TryParse(hubSite["HubSiteID"] as string, out var result))
		{
			ID = result;
		}
		Title = hubSite.Title;
		if (Guid.TryParse(hubSite["SiteID"] as string, out result))
		{
			SiteId = result;
		}
		if (Guid.TryParse(hubSite["TenantInstanceID"] as string, out result))
		{
			TenantInstanceId = result;
		}
		SiteUrl = new SPFieldUrlValue(hubSite["SiteURL"] as string).Url;
		LogoUrl = new SPFieldUrlValue(hubSite["LogoURL"] as string).Url;
		Description = hubSite["Description"] as string;
		TargetsAcl = DeserializeTargetsAcl(hubSite["Targets"] as string);
		if (Guid.TryParse(hubSite["SiteDesignID"] as string, out var result2))
		{
			SiteDesignId = result2;
		}
		Version = hubSite.OwsHiddenVersion;
	}

	internal SPHubSite(SPHubSiteCollection hubSites, SPHubSiteInformation parameters)
	{
		if (parameters == null || hubSites == null)
		{
			throw new ArgumentNullException();
		}
		m_HubSites = hubSites;
		ID = parameters.ID;
		Title = parameters.Title;
		SiteId = parameters.SiteId;
		TenantInstanceId = parameters.TenantInstanceId;
		SiteUrl = new SPFieldUrlValue(parameters.SiteUrl).Url;
		LogoUrl = new SPFieldUrlValue(parameters.LogoUrl).Url;
		Description = parameters.Description;
		TargetsAcl = DeserializeTargetsAcl(parameters.Targets);
		Version = parameters.Version.Replace("\"", "");
	}

	internal static SPHubSite Create(SPHubSiteCollection hubSites, SPList hubSitesList, SPHubSiteCreationInformation parameters)
	{
		SPListItem sPListItem = hubSitesList.Items.Add();
		sPListItem["Title"] = parameters.Title;
		sPListItem["HubSiteID"] = parameters.SiteId.ToString();
		sPListItem["SiteID"] = parameters.SiteId.ToString();
		sPListItem["TenantInstanceID"] = parameters.TenantInstanceId;
		sPListItem["SiteURL"] = parameters.SiteUrl;
		sPListItem["LogoURL"] = parameters.LogoUrl;
		sPListItem["Description"] = parameters.Description;
		sPListItem["SiteDesignID"] = parameters.SiteDesignId;
		sPListItem.Update();
		return new SPHubSite(hubSites, sPListItem);
	}

	internal void GrantRights(string principalName, string displayName, HubSiteUserRights grantedRights)
	{
		if (TargetsAcl == null)
		{
			TargetsAcl = new SPAcl<HubSiteUserRights>();
		}
		if (!SPKillSwitch.IsActivated(HubSiteRightsDisplayNameKillSwitch, "3/05/2018", "Store DisplayName in HubSite rights SPAcl"))
		{
			TargetsAcl.Add(principalName, displayName, null, grantedRights, HubSiteUserRights.None);
		}
		else
		{
			TargetsAcl.Add(principalName, grantedRights, HubSiteUserRights.None);
		}
	}

	internal void RevokeRights(string principalName)
	{
		if (TargetsAcl != null)
		{
			TargetsAcl.Remove(principalName);
		}
	}

	internal static SPAcl<HubSiteUserRights> DeserializeTargetsAcl(string serializedAcl)
	{
		if (!string.IsNullOrEmpty(serializedAcl))
		{
			return new SPAcl<HubSiteUserRights>(serializedAcl);
		}
		return null;
	}

	private static string SerializeTargetsAcl(SPAcl<HubSiteUserRights> hubAcl)
	{
		return hubAcl?.Serialize();
	}

	[ClientCallableMethod(Name = "Delete", RemoveThisObjectFromParentCollection = true)]
	public void Delete()
	{
		if (SPKillSwitch.IsActivated(DeleteHubSiteFixKillSwitch, "04/20/2018", "DeleteHubSiteFix") && !string.IsNullOrEmpty(SiteUrl))
		{
			try
			{
				using SPSite sPSite = new SPSite(SiteUrl);
				sPSite.RemoveHubSite();
				m_HubSites.Remove(this);
				return;
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendExceptionTag(25207201u, ULSCat.msoulscat_WSS_General, ex, "SPHubSite.Delete: Failed to unregister hub site. Will attempt to delete the hubsite record.");
			}
		}
		m_HubSites.Delete(this);
	}

	[ClientCallableMethod(IsBeta = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void Update()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("HubSite_Update", TaggingUtilities.ReserveTag(25207202u), TaggingUtilities.ReserveTag(25207203u), TaggingUtilities.ReserveTag(25207232u));
		SPListItem listItemById = m_HubSites.GetListItemById(ID);
		if (listItemById == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25207233u), "Item not found.");
			throw new ResourceNotFoundException();
		}
		listItemById["Title"] = Title;
		listItemById["SiteID"] = SiteId.ToString();
		listItemById["TenantInstanceID"] = TenantInstanceId;
		listItemById["SiteURL"] = SiteUrl;
		listItemById["LogoURL"] = LogoUrl;
		listItemById["Description"] = Description;
		listItemById["Targets"] = SerializeTargetsAcl(TargetsAcl);
		listItemById["SiteDesignID"] = SiteDesignId;
		listItemById.Update();
		if (!SPKillSwitch.IsActivated(RefreshSiteDuringHubSiteUpdateKillSwitch, "11/07/2017", "Refresh HubSite data cache for site during HubSite Update"))
		{
			PushHubSiteDataToSite();
		}
		sPReliabilityMonitor.Success();
	}

	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void UpdateWithFieldValues()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("UpdateHubSite", TaggingUtilities.ReserveTag(24405001u), TaggingUtilities.ReserveTag(24405002u), TaggingUtilities.ReserveTag(24405003u));
		SPListItem listItemById = m_HubSites.GetListItemById(ID);
		if (listItemById == null)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24912590u), "Item not found.");
			throw new ResourceNotFoundException();
		}
		if (SPKillSwitch.IsActivated(FixHubSiteUpdateKillSwitch, "09/18/2017", "Fix HubSite Update"))
		{
			listItemById.UpdateWithFieldValues();
		}
		else
		{
			if (RESTfulUpdateOperationContext.Current == null)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24912591u), "Invalid operation context.");
				throw new InvalidOperationException();
			}
			if (RESTfulUpdateOperationContext.Current.UpdateOperationType != RESTfulUpdateOperationType.Patch)
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24912592u), "Invalid operation type.");
				throw new InvalidOperationException();
			}
			NamedClientValueCollection requestValues = RESTfulUpdateOperationContext.Current.RequestValues;
			string[] fieldNames = FieldNames;
			foreach (string fieldName in fieldNames)
			{
				if (requestValues.TryGetValue(ConvertFieldNameToPropertyName(fieldName), out var value) && value != null)
				{
					object value2 = null;
					if (!value.IsNull.HasValue || !value.IsNull.Value)
					{
						value2 = ConvertToFieldValue(fieldName, value);
					}
					listItemById[fieldName] = value2;
				}
			}
			listItemById.Update();
		}
		sPReliabilityMonitor.Success();
	}

	private void PushHubSiteDataToSite()
	{
		if (string.IsNullOrEmpty(SiteUrl))
		{
			return;
		}
		try
		{
			using SPSite sPSite = new SPSite(SiteUrl);
			SPHubSiteData.RetrieveHubSiteData(sPSite.RootWeb);
		}
		catch (FileNotFoundException)
		{
			ULS.SendTraceTag(25297032u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPHubSite.PushHubSiteDataToSite: SPSite not found. Skipping HubSiteData cache refresh on site.");
		}
	}

	private string ConvertFieldNameToPropertyName(string fieldName)
	{
		return fieldName switch
		{
			"SiteID" => "SiteId", 
			"TenantInstanceID" => "TenantInstanceId", 
			"SiteURL" => "SiteUrl", 
			"LogoURL" => "LogoUrl", 
			"SiteDesignID" => "SiteDesignId", 
			_ => fieldName, 
		};
	}

	private object ConvertToFieldValue(string fieldName, ClientValue clientValue)
	{
		object obj;
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RunSiteDesignScriptOnHubSiteJoin))
		{
			switch (fieldName)
			{
			case "SiteDesignID":
				obj = clientValue.ConvertTo(typeof(Guid));
				return obj.ToString();
			case "SiteURL":
			case "LogoURL":
				obj = clientValue.ConvertTo(typeof(string));
				return new SPFieldUrlValue((string)obj);
			default:
				return clientValue.ConvertTo(typeof(string));
			}
		}
		obj = clientValue.ConvertTo(typeof(string));
		switch (fieldName)
		{
		case "SiteURL":
		case "LogoURL":
			return new SPFieldUrlValue((string)obj);
		default:
			return obj;
		}
	}
}
