using System;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint
{
	// Token: 0x0200168D RID: 5773
	internal class SPStandardRoleInformation
	{
		// Token: 0x0600EAB1 RID: 60081 RVA: 0x005BD57F File Offset: 0x005BB77F
		private SPStandardRoleInformation(SPWeb web)
		{
			this.web = web;
			if (SPKillSwitch.IsActivated(SPStandardRoleInformation.AlwaysElevatePermissionsOnFindingStandardRolesKillswitchId, "2/28/2018", "Sharing_AlwaysElevatePermissionsOnFindingStandardRoles"))
			{
				this.webIsAccessible = this.web.DoesUserHavePermissions(SPBasePermissions.Open | SPBasePermissions.EnumeratePermissions);
			}
		}

		// Token: 0x0600EAB2 RID: 60082 RVA: 0x005BD5BE File Offset: 0x005BB7BE
		internal static SPStandardRoleInformation GetStandardRoleDefinitions(SPWeb web)
		{
			return new SPStandardRoleInformation(web);
		}

		// Token: 0x170047C1 RID: 18369
		// (get) Token: 0x0600EAB3 RID: 60083 RVA: 0x005BD5C6 File Offset: 0x005BB7C6
		internal bool HasStandardRoles
		{
			get
			{
				this.InitializeStandardRoleDefinitions();
				return this.Reader != null || this.Editor != null;
			}
		}

		// Token: 0x170047C2 RID: 18370
		// (get) Token: 0x0600EAB4 RID: 60084 RVA: 0x005BD5E4 File Offset: 0x005BB7E4
		internal SPRoleDefinition Reader
		{
			get
			{
				this.InitializeStandardRoleDefinitions();
				return this.reader;
			}
		}

		// Token: 0x170047C3 RID: 18371
		// (get) Token: 0x0600EAB5 RID: 60085 RVA: 0x005BD5F2 File Offset: 0x005BB7F2
		internal SPRoleDefinition Editor
		{
			get
			{
				this.InitializeStandardRoleDefinitions();
				return this.editor;
			}
		}

		// Token: 0x170047C4 RID: 18372
		// (get) Token: 0x0600EAB6 RID: 60086 RVA: 0x005BD600 File Offset: 0x005BB800
		internal SPRoleDefinition Owner
		{
			get
			{
				this.InitializeStandardRoleDefinitions();
				return this.owner;
			}
		}

		// Token: 0x170047C5 RID: 18373
		// (get) Token: 0x0600EAB7 RID: 60087 RVA: 0x005BD60E File Offset: 0x005BB80E
		internal SPRoleDefinition LimitedReader
		{
			get
			{
				this.InitializeLimitedRoleDefinitions();
				return this.limitedReader;
			}
		}

		// Token: 0x170047C6 RID: 18374
		// (get) Token: 0x0600EAB8 RID: 60088 RVA: 0x005BD61C File Offset: 0x005BB81C
		internal SPRoleDefinition LimitedEditor
		{
			get
			{
				this.InitializeLimitedRoleDefinitions();
				return this.limitedEditor;
			}
		}

		// Token: 0x170047C7 RID: 18375
		// (get) Token: 0x0600EAB9 RID: 60089 RVA: 0x005BD62A File Offset: 0x005BB82A
		internal SPRoleDefinition RestrictedReader
		{
			get
			{
				this.InitializeRestrictedReaderRoleDefinition();
				return this.restrictedReader;
			}
		}

		// Token: 0x170047C8 RID: 18376
		// (get) Token: 0x0600EABA RID: 60090 RVA: 0x005BD638 File Offset: 0x005BB838
		internal SPRoleDefinition Reviewer
		{
			get
			{
				if (this.reviewer == null)
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						SPRoleDefinitionCollection roleDefinitions = this.web.RoleDefinitions;
						SPRoleDefinition byTypeNoThrow = roleDefinitions.GetByTypeNoThrow(SPRoleType.Reviewer);
						if (byTypeNoThrow != null)
						{
							this.reviewer = byTypeNoThrow;
							this.reviewerRoleInitialized = true;
						}
					}
				}
				return this.reviewer;
			}
		}

		// Token: 0x0600EABB RID: 60091 RVA: 0x005BD6A4 File Offset: 0x005BB8A4
		internal SPRoleDefinition EnsureReviewer()
		{
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ReviewPermission) && !this.reviewerRoleInitialized)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					SPRoleDefinitionCollection sproleDefinitionCollection = null;
					SPWeb firstUniqueRoleDefinitionWeb = this.web.FirstUniqueRoleDefinitionWeb;
					try
					{
						sproleDefinitionCollection = firstUniqueRoleDefinitionWeb.RoleDefinitions;
						SPRoleDefinition sproleDefinition = sproleDefinitionCollection.GetByTypeNoThrow(SPRoleType.Reviewer);
						if (sproleDefinition == null)
						{
							sproleDefinition = new SPRoleDefinition(sproleDefinitionCollection, firstUniqueRoleDefinitionWeb, -1, "$Resources:core,ReviewRole;", "$Resources:core,ReviewRoleDesc;", false, 112, SPRoleType.Reviewer, SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewVersions | SPBasePermissions.ViewFormPages | SPBasePermissions.ReviewListItems | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.CreateSSCSite | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.CreateAlerts, -1);
							firstUniqueRoleDefinitionWeb.RoleDefinitions.AddReviewerRole(sproleDefinition);
							this.reviewer = sproleDefinitionCollection.GetByType(SPRoleType.Reviewer);
							ULS.SendTraceTag(25190722U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Successfully added Review role {0}", new object[] { sproleDefinition.Name });
						}
						else
						{
							this.reviewer = sproleDefinition;
						}
					}
					catch (SPException ex)
					{
						if (ex.ErrorCode == -2130575293)
						{
							for (int i = 0; i < 4; i++)
							{
								sproleDefinitionCollection.ClearAllVars();
								SPRoleDefinition sproleDefinition = sproleDefinitionCollection.GetByTypeNoThrow(SPRoleType.Reviewer);
								if (sproleDefinition == null)
								{
									throw;
								}
								this.reviewer = sproleDefinition;
							}
						}
						ULS.SendTraceTag(25190723U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to create Review Role Definition. SPException: {0}", new object[] { ex });
						throw;
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(25190724U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to create Review Role Definition. Exception: {0}", new object[] { ex2 });
						throw;
					}
					finally
					{
						if (firstUniqueRoleDefinitionWeb != this.web)
						{
							firstUniqueRoleDefinitionWeb.Close();
						}
					}
					this.reviewerRoleInitialized = true;
				}
			}
			return this.reviewer;
		}

		// Token: 0x0600EABC RID: 60092 RVA: 0x005BD898 File Offset: 0x005BBA98
		internal static bool IsRestrictedReaderRole(SPRoleDefinition roleDef)
		{
			return roleDef != null && roleDef.Type == SPRoleType.RestrictedReader && roleDef.BasePermissions == (SPBasePermissions.ViewListItems | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.ViewItemsRequiresOpen);
		}

		// Token: 0x0600EABD RID: 60093 RVA: 0x005BD8BC File Offset: 0x005BBABC
		private void InitializeStandardRoleDefinition(string overridingProperty, SPRoleType fallbackRoleType, out SPRoleDefinition role)
		{
			role = null;
			if (!SPKillSwitch.IsActivated(SPStandardRoleInformation.AlwaysElevatePermissionsOnFindingStandardRolesKillswitchId, "2/28/2018", "Sharing_AlwaysElevatePermissionsOnFindingStandardRoles") || this.webIsAccessible)
			{
				SPRoleDefinitionCollection roleDefinitions = this.web.RoleDefinitions;
				if (!string.IsNullOrEmpty(overridingProperty) && this.web.AllProperties.ContainsKey(overridingProperty))
				{
					int num = (int)this.web.AllProperties[overridingProperty];
					role = roleDefinitions.GetByIdNoThrow(num);
					if (role == null)
					{
						ULS.SendTraceTag(20763462U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "InitializeStandardRoleDefinition Role not found by id: {0}", new object[] { num });
					}
				}
				if (role == null)
				{
					ULS.SendTraceTag(20763463U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "InitializeStandardRoleDefinition fallback to RoleType: {0}", new object[] { fallbackRoleType.ToString() });
					role = roleDefinitions.GetByTypeNoThrow(fallbackRoleType);
					if (role == null)
					{
						ULS.SendTraceTag(20763464U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "InitializeStandardRoleDefinition failed without finding role after fallback.");
					}
				}
			}
		}

		// Token: 0x0600EABE RID: 60094 RVA: 0x005BD9B4 File Offset: 0x005BBBB4
		private void InitializeStandardRoleDefinitions()
		{
			if (!this.initialized)
			{
				if (SPKillSwitch.IsActivated(SPStandardRoleInformation.AlwaysElevatePermissionsOnFindingStandardRolesKillswitchId, "2/28/2018", "Sharing_AlwaysElevatePermissionsOnFindingStandardRoles"))
				{
					this.InitializeStandardRoleDefinition("StandardReaderRoleDefinitionId", SPRoleType.Reader, out this.reader);
					this.InitializeStandardRoleDefinition("StandardEditorRoleDefinitionId", SPRoleType.Contributor, out this.editor);
					this.InitializeStandardRoleDefinition(null, SPRoleType.Administrator, out this.owner);
				}
				else
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						this.InitializeStandardRoleDefinition("StandardReaderRoleDefinitionId", SPRoleType.Reader, out this.reader);
						this.InitializeStandardRoleDefinition("StandardEditorRoleDefinitionId", SPRoleType.Contributor, out this.editor);
						this.InitializeStandardRoleDefinition(null, SPRoleType.Administrator, out this.owner);
					}
				}
				this.initialized = true;
			}
		}

		// Token: 0x0600EABF RID: 60095 RVA: 0x005BDA7C File Offset: 0x005BBC7C
		private void EnusureLimitedRoleDefinitions(bool initRestrictedReader = false)
		{
			SPRoleDefinitionCollection sproleDefinitionCollection = null;
			SPWeb firstUniqueRoleDefinitionWeb = this.web.FirstUniqueRoleDefinitionWeb;
			bool allowUnsafeUpdates = firstUniqueRoleDefinitionWeb.AllowUnsafeUpdates;
			try
			{
				firstUniqueRoleDefinitionWeb.AllowUnsafeUpdates = true;
				sproleDefinitionCollection = firstUniqueRoleDefinitionWeb.RoleDefinitions;
				if (sproleDefinitionCollection.GetByNameInternalNoThrow("System.LimitedView") == null)
				{
					SPRoleDefinition sproleDefinition = new SPRoleDefinition
					{
						Name = "System.LimitedView",
						BasePermissions = SPStandardRoleInformation.LimitRead_BasePermissions
					};
					sproleDefinitionCollection.AddSystemRole(sproleDefinition);
					ULS.SendTraceTag(19399510U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Successfully added system role {0}", new object[] { sproleDefinition.Name });
				}
				if (sproleDefinitionCollection.GetByNameInternalNoThrow("System.LimitedEdit") == null)
				{
					SPRoleDefinition sproleDefinition = new SPRoleDefinition
					{
						Name = "System.LimitedEdit",
						BasePermissions = SPStandardRoleInformation.LimitEdit_BasePermissions
					};
					sproleDefinitionCollection.AddSystemRole(sproleDefinition);
					ULS.SendTraceTag(19399511U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Successfully added system role {0}", new object[] { sproleDefinition.Name });
				}
				if (initRestrictedReader)
				{
					sproleDefinitionCollection.EnsureRestrictedReaderRole();
				}
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2130575293)
				{
					for (int i = 0; i < 4; i++)
					{
						sproleDefinitionCollection.ClearAllVars();
						if (sproleDefinitionCollection.GetByNameInternalNoThrow("System.LimitedView") != null && sproleDefinitionCollection.GetByNameInternalNoThrow("System.LimitedEdit") != null && (!initRestrictedReader || sproleDefinitionCollection.GetByTypeNoThrow(SPRoleType.RestrictedReader) != null))
						{
							return;
						}
						Thread.Sleep(50);
					}
				}
				ULS.SendTraceTag(19744897U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to create Limited Role Definitions. SPException: {0}", new object[] { ex });
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(19399512U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Failed to create Limited Role Definitions. Exception: {0}", new object[] { ex2 });
				throw;
			}
			finally
			{
				if (firstUniqueRoleDefinitionWeb == this.web)
				{
					firstUniqueRoleDefinitionWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
				else
				{
					firstUniqueRoleDefinitionWeb.Close();
				}
			}
		}

		// Token: 0x0600EAC0 RID: 60096 RVA: 0x005BDC8C File Offset: 0x005BBE8C
		private void InitializeLimitedRoleDefinitions()
		{
			if (!this.limitedRoleInitialized)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					SPRoleDefinitionCollection roleDefinitions = this.web.RoleDefinitions;
					this.limitedReader = roleDefinitions.GetByNameInternalNoThrow("System.LimitedView");
					this.limitedEditor = roleDefinitions.GetByNameInternalNoThrow("System.LimitedEdit");
					if (this.limitedReader == null || this.limitedEditor == null)
					{
						this.EnusureLimitedRoleDefinitions(false);
						roleDefinitions.ClearAllVars();
						this.initialized = false;
						this.limitedReader = roleDefinitions.GetByNameInternalNoThrow("System.LimitedView");
						this.limitedEditor = roleDefinitions.GetByNameInternalNoThrow("System.LimitedEdit");
					}
					this.limitedRoleInitialized = true;
				}
			}
		}

		// Token: 0x0600EAC1 RID: 60097 RVA: 0x005BDD4C File Offset: 0x005BBF4C
		private void InitializeRestrictedReaderRoleDefinition()
		{
			if (!this.restrictedReaderInitialized)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
				{
					SPRoleDefinitionCollection roleDefinitions = this.web.RoleDefinitions;
					this.restrictedReader = roleDefinitions.GetByTypeNoThrow(SPRoleType.RestrictedReader);
					if (this.restrictedReader == null)
					{
						this.EnusureLimitedRoleDefinitions(true);
						roleDefinitions.ClearAllVars();
						this.initialized = false;
						this.restrictedReader = roleDefinitions.GetByTypeNoThrow(SPRoleType.RestrictedReader);
					}
					this.restrictedReaderInitialized = true;
				}
			}
		}

		// Token: 0x04009377 RID: 37751
		internal const string STANDARD_EDITOR_ROLE_DEFINITION_NAME = "StandardEditorRoleDefinitionId";

		// Token: 0x04009378 RID: 37752
		internal const string STANDARD_READER_ROLE_DEFINITION_NAME = "StandardReaderRoleDefinitionId";

		// Token: 0x04009379 RID: 37753
		private const string LimitedRead_RoleDefinition_NameInternal = "System.LimitedView";

		// Token: 0x0400937A RID: 37754
		private const string LimitedEdit_RoleDefinition_NameInternal = "System.LimitedEdit";

		// Token: 0x0400937B RID: 37755
		private const int ErrorCode_DuplicateRoleGroupName = -2130575293;

		// Token: 0x0400937C RID: 37756
		private static readonly Guid AlwaysElevatePermissionsOnFindingStandardRolesKillswitchId = new Guid("F6151C72-8253-42B2-AC61-0822FB431D31");

		// Token: 0x0400937D RID: 37757
		private static readonly SPBasePermissions LimitRead_BasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs;

		// Token: 0x0400937E RID: 37758
		private static readonly SPBasePermissions LimitEdit_BasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.AddListItems | SPBasePermissions.EditListItems | SPBasePermissions.OpenItems | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs;

		// Token: 0x0400937F RID: 37759
		private SPWeb web;

		// Token: 0x04009380 RID: 37760
		private bool initialized;

		// Token: 0x04009381 RID: 37761
		private SPRoleDefinition owner;

		// Token: 0x04009382 RID: 37762
		private SPRoleDefinition reader;

		// Token: 0x04009383 RID: 37763
		private SPRoleDefinition editor;

		// Token: 0x04009384 RID: 37764
		private bool limitedRoleInitialized;

		// Token: 0x04009385 RID: 37765
		private SPRoleDefinition limitedReader;

		// Token: 0x04009386 RID: 37766
		private SPRoleDefinition limitedEditor;

		// Token: 0x04009387 RID: 37767
		private bool restrictedReaderInitialized;

		// Token: 0x04009388 RID: 37768
		private SPRoleDefinition restrictedReader;

		// Token: 0x04009389 RID: 37769
		private bool webIsAccessible;

		// Token: 0x0400938A RID: 37770
		private SPRoleDefinition reviewer;

		// Token: 0x0400938B RID: 37771
		private bool reviewerRoleInitialized;
	}
}
