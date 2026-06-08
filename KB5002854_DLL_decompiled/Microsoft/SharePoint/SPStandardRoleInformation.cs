using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint;

internal class SPStandardRoleInformation
{
	internal const string STANDARD_EDITOR_ROLE_DEFINITION_NAME = "StandardEditorRoleDefinitionId";

	internal const string STANDARD_READER_ROLE_DEFINITION_NAME = "StandardReaderRoleDefinitionId";

	private const string LimitedRead_RoleDefinition_NameInternal = "System.LimitedView";

	private const string LimitedEdit_RoleDefinition_NameInternal = "System.LimitedEdit";

	private const int ErrorCode_DuplicateRoleGroupName = -2130575293;

	private static readonly Guid AlwaysElevatePermissionsOnFindingStandardRolesKillswitchId = new Guid("F6151C72-8253-42B2-AC61-0822FB431D31");

	private static readonly SPBasePermissions LimitRead_BasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs;

	private static readonly SPBasePermissions LimitEdit_BasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs;

	private SPWeb web;

	private bool initialized;

	private SPRoleDefinition owner;

	private SPRoleDefinition reader;

	private SPRoleDefinition editor;

	private bool limitedRoleInitialized;

	private SPRoleDefinition limitedReader;

	private SPRoleDefinition limitedEditor;

	private bool restrictedReaderInitialized;

	private SPRoleDefinition restrictedReader;

	private bool webIsAccessible;

	private SPRoleDefinition reviewer;

	private bool reviewerRoleInitialized;

	internal bool HasStandardRoles
	{
		get
		{
			InitializeStandardRoleDefinitions();
			if (Reader == null)
			{
				return Editor != null;
			}
			return true;
		}
	}

	internal SPRoleDefinition Reader
	{
		get
		{
			InitializeStandardRoleDefinitions();
			return reader;
		}
	}

	internal SPRoleDefinition Editor
	{
		get
		{
			InitializeStandardRoleDefinitions();
			return editor;
		}
	}

	internal SPRoleDefinition Owner
	{
		get
		{
			InitializeStandardRoleDefinitions();
			return owner;
		}
	}

	internal SPRoleDefinition LimitedReader
	{
		get
		{
			InitializeLimitedRoleDefinitions();
			return limitedReader;
		}
	}

	internal SPRoleDefinition LimitedEditor
	{
		get
		{
			InitializeLimitedRoleDefinitions();
			return limitedEditor;
		}
	}

	internal SPRoleDefinition RestrictedReader
	{
		get
		{
			InitializeRestrictedReaderRoleDefinition();
			return restrictedReader;
		}
	}

	internal SPRoleDefinition Reviewer
	{
		get
		{
			if (reviewer == null)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					SPRoleDefinitionCollection roleDefinitions = web.RoleDefinitions;
					SPRoleDefinition byTypeNoThrow = roleDefinitions.GetByTypeNoThrow(SPRoleType.Reviewer);
					if (byTypeNoThrow != null)
					{
						reviewer = byTypeNoThrow;
						reviewerRoleInitialized = true;
					}
				}
			}
			return reviewer;
		}
	}

	private SPStandardRoleInformation(SPWeb web)
	{
		this.web = web;
		if (SPKillSwitch.IsActivated(AlwaysElevatePermissionsOnFindingStandardRolesKillswitchId, "2/28/2018", "Sharing_AlwaysElevatePermissionsOnFindingStandardRoles"))
		{
			webIsAccessible = this.web.DoesUserHavePermissions(SPBasePermissions.Open | SPBasePermissions.EnumeratePermissions);
		}
	}

	internal static SPStandardRoleInformation GetStandardRoleDefinitions(SPWeb web)
	{
		return new SPStandardRoleInformation(web);
	}

	internal SPRoleDefinition EnsureReviewer()
	{
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ReviewPermission) && !reviewerRoleInitialized)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				SPRoleDefinitionCollection sPRoleDefinitionCollection = null;
				SPRoleDefinition sPRoleDefinition = null;
				SPWeb firstUniqueRoleDefinitionWeb = web.FirstUniqueRoleDefinitionWeb;
				try
				{
					sPRoleDefinitionCollection = firstUniqueRoleDefinitionWeb.RoleDefinitions;
					sPRoleDefinition = sPRoleDefinitionCollection.GetByTypeNoThrow(SPRoleType.Reviewer);
					if (sPRoleDefinition == null)
					{
						sPRoleDefinition = new SPRoleDefinition(sPRoleDefinitionCollection, firstUniqueRoleDefinitionWeb, -1, "$Resources:core,ReviewRole;", "$Resources:core,ReviewRoleDesc;", hidden: false, 112, SPRoleType.Reviewer, SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.ReviewListItems | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts, -1);
						firstUniqueRoleDefinitionWeb.RoleDefinitions.AddReviewerRole(sPRoleDefinition);
						reviewer = sPRoleDefinitionCollection.GetByType(SPRoleType.Reviewer);
						ULS.SendTraceTag(25190722u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Successfully added Review role {0}", sPRoleDefinition.Name);
					}
					else
					{
						reviewer = sPRoleDefinition;
					}
				}
				catch (SPException ex)
				{
					if (ex.ErrorCode == -2130575293)
					{
						for (int i = 0; i < 4; i++)
						{
							sPRoleDefinitionCollection.ClearAllVars();
							sPRoleDefinition = sPRoleDefinitionCollection.GetByTypeNoThrow(SPRoleType.Reviewer);
							if (sPRoleDefinition == null)
							{
								throw;
							}
							reviewer = sPRoleDefinition;
						}
					}
					ULS.SendTraceTag(25190723u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to create Review Role Definition. SPException: {0}", ex);
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(25190724u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to create Review Role Definition. Exception: {0}", ex2);
					throw;
				}
				finally
				{
					if (firstUniqueRoleDefinitionWeb != web)
					{
						firstUniqueRoleDefinitionWeb.Close();
					}
				}
				reviewerRoleInitialized = true;
			}
		}
		return reviewer;
	}

	internal static bool IsRestrictedReaderRole(SPRoleDefinition roleDef)
	{
		if (roleDef != null && roleDef.Type == SPRoleType.RestrictedReader)
		{
			return roleDef.BasePermissions == (SPBasePermissions.ViewListItems | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.ViewItemsRequiresOpen);
		}
		return false;
	}

	private void InitializeStandardRoleDefinition(string overridingProperty, SPRoleType fallbackRoleType, out SPRoleDefinition role)
	{
		role = null;
		if (SPKillSwitch.IsActivated(AlwaysElevatePermissionsOnFindingStandardRolesKillswitchId, "2/28/2018", "Sharing_AlwaysElevatePermissionsOnFindingStandardRoles") && !webIsAccessible)
		{
			return;
		}
		SPRoleDefinitionCollection roleDefinitions = web.RoleDefinitions;
		if (!string.IsNullOrEmpty(overridingProperty) && web.AllProperties.ContainsKey(overridingProperty))
		{
			int num = (int)web.AllProperties[overridingProperty];
			role = roleDefinitions.GetByIdNoThrow(num);
			if (role == null)
			{
				ULS.SendTraceTag(20763462u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "InitializeStandardRoleDefinition Role not found by id: {0}", num);
			}
		}
		if (role == null)
		{
			ULS.SendTraceTag(20763463u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "InitializeStandardRoleDefinition fallback to RoleType: {0}", fallbackRoleType.ToString());
			role = roleDefinitions.GetByTypeNoThrow(fallbackRoleType);
			if (role == null)
			{
				ULS.SendTraceTag(20763464u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "InitializeStandardRoleDefinition failed without finding role after fallback.");
			}
		}
	}

	private void InitializeStandardRoleDefinitions()
	{
		if (initialized)
		{
			return;
		}
		if (SPKillSwitch.IsActivated(AlwaysElevatePermissionsOnFindingStandardRolesKillswitchId, "2/28/2018", "Sharing_AlwaysElevatePermissionsOnFindingStandardRoles"))
		{
			InitializeStandardRoleDefinition("StandardReaderRoleDefinitionId", SPRoleType.Reader, out reader);
			InitializeStandardRoleDefinition("StandardEditorRoleDefinitionId", SPRoleType.Contributor, out editor);
			InitializeStandardRoleDefinition(null, SPRoleType.Administrator, out owner);
		}
		else
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				InitializeStandardRoleDefinition("StandardReaderRoleDefinitionId", SPRoleType.Reader, out reader);
				InitializeStandardRoleDefinition("StandardEditorRoleDefinitionId", SPRoleType.Contributor, out editor);
				InitializeStandardRoleDefinition(null, SPRoleType.Administrator, out owner);
			}
		}
		initialized = true;
	}

	private void EnusureLimitedRoleDefinitions(bool initRestrictedReader = false)
	{
		SPRoleDefinitionCollection sPRoleDefinitionCollection = null;
		SPRoleDefinition sPRoleDefinition = null;
		SPWeb firstUniqueRoleDefinitionWeb = web.FirstUniqueRoleDefinitionWeb;
		bool allowUnsafeUpdates = firstUniqueRoleDefinitionWeb.AllowUnsafeUpdates;
		try
		{
			firstUniqueRoleDefinitionWeb.AllowUnsafeUpdates = true;
			sPRoleDefinitionCollection = firstUniqueRoleDefinitionWeb.RoleDefinitions;
			if (sPRoleDefinitionCollection.GetByNameInternalNoThrow("System.LimitedView") == null)
			{
				SPRoleDefinition sPRoleDefinition2 = new SPRoleDefinition();
				sPRoleDefinition2.Name = "System.LimitedView";
				sPRoleDefinition2.BasePermissions = LimitRead_BasePermissions;
				sPRoleDefinition = sPRoleDefinition2;
				sPRoleDefinitionCollection.AddSystemRole(sPRoleDefinition);
				ULS.SendTraceTag(19399510u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Successfully added system role {0}", sPRoleDefinition.Name);
			}
			if (sPRoleDefinitionCollection.GetByNameInternalNoThrow("System.LimitedEdit") == null)
			{
				SPRoleDefinition sPRoleDefinition3 = new SPRoleDefinition();
				sPRoleDefinition3.Name = "System.LimitedEdit";
				sPRoleDefinition3.BasePermissions = LimitEdit_BasePermissions;
				sPRoleDefinition = sPRoleDefinition3;
				sPRoleDefinitionCollection.AddSystemRole(sPRoleDefinition);
				ULS.SendTraceTag(19399511u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Successfully added system role {0}", sPRoleDefinition.Name);
			}
			if (initRestrictedReader)
			{
				sPRoleDefinitionCollection.EnsureRestrictedReaderRole();
			}
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode == -2130575293)
			{
				for (int i = 0; i < 4; i++)
				{
					sPRoleDefinitionCollection.ClearAllVars();
					if (sPRoleDefinitionCollection.GetByNameInternalNoThrow("System.LimitedView") != null && sPRoleDefinitionCollection.GetByNameInternalNoThrow("System.LimitedEdit") != null && (!initRestrictedReader || sPRoleDefinitionCollection.GetByTypeNoThrow(SPRoleType.RestrictedReader) != null))
					{
						return;
					}
					Thread.Sleep(50);
				}
			}
			ULS.SendTraceTag(19744897u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to create Limited Role Definitions. SPException: {0}", ex);
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(19399512u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to create Limited Role Definitions. Exception: {0}", ex2);
			throw;
		}
		finally
		{
			if (firstUniqueRoleDefinitionWeb == web)
			{
				firstUniqueRoleDefinitionWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
			else
			{
				firstUniqueRoleDefinitionWeb.Close();
			}
		}
	}

	private void InitializeLimitedRoleDefinitions()
	{
		if (limitedRoleInitialized)
		{
			return;
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			SPRoleDefinitionCollection roleDefinitions = web.RoleDefinitions;
			limitedReader = roleDefinitions.GetByNameInternalNoThrow("System.LimitedView");
			limitedEditor = roleDefinitions.GetByNameInternalNoThrow("System.LimitedEdit");
			if (limitedReader == null || limitedEditor == null)
			{
				EnusureLimitedRoleDefinitions();
				roleDefinitions.ClearAllVars();
				initialized = false;
				limitedReader = roleDefinitions.GetByNameInternalNoThrow("System.LimitedView");
				limitedEditor = roleDefinitions.GetByNameInternalNoThrow("System.LimitedEdit");
			}
			limitedRoleInitialized = true;
		}
	}

	private void InitializeRestrictedReaderRoleDefinition()
	{
		if (restrictedReaderInitialized)
		{
			return;
		}
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
		{
			SPRoleDefinitionCollection roleDefinitions = web.RoleDefinitions;
			restrictedReader = roleDefinitions.GetByTypeNoThrow(SPRoleType.RestrictedReader);
			if (restrictedReader == null)
			{
				EnusureLimitedRoleDefinitions(initRestrictedReader: true);
				roleDefinitions.ClearAllVars();
				initialized = false;
				restrictedReader = roleDefinitions.GetByTypeNoThrow(SPRoleType.RestrictedReader);
			}
			restrictedReaderInitialized = true;
		}
	}
}
