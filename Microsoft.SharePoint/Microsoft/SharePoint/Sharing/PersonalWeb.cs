using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E45 RID: 7749
	[ClientCallableType(ServerTypeId = "df04740c-846c-466e-a30f-e3128f45f8c0 ", Name = "PersonalWeb", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
	internal static class PersonalWeb
	{
		// Token: 0x060131F9 RID: 78329 RVA: 0x0075D2F4 File Offset: 0x0075B4F4
		[ClientCallableMethod(Name = "GetOversharedWebInfo", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true, OperationType = OperationType.Read)]
		internal static OversharedWebInfo GetOversharedWebInfo_Client()
		{
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				return SPContext.Current.Web.GetOversharedWebInfo();
			}
			throw new InvalidOperationException("This method only works in the context of a SharePoint web.");
		}

		// Token: 0x060131FA RID: 78330 RVA: 0x0075D324 File Offset: 0x0075B524
		internal static OversharedWebInfo GetOversharedWebInfo(this SPWeb web)
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OversharingODB))
			{
				throw new SPExperimentalFeatureException();
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.WebTemplateId != 21)
			{
				Microsoft.SharePoint.Diagnostics.ULS.SendTraceTag(25445334U, Microsoft.SharePoint.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Diagnostics.ULSTraceLevel.High, "Given web is not a personal web");
				throw new NotSupportedException(SPResource.GetString("InvalidPersonalWeb", new object[0]));
			}
			SPUser currentUser = web.CurrentUser;
			if (currentUser == null)
			{
				throw new UnauthorizedAccessException();
			}
			if (!currentUser.IsSiteAdmin && !currentUser.IsSiteAuditor)
			{
				throw new UnauthorizedAccessException();
			}
			List<Principal> list = null;
			OversharedWebInfo oversharedWebInfo = null;
			SPList splist = web.DefaultDocumentLibrary();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("PersonalWeb.OversharedPrincipals", TaggingUtilities.ReserveTag(25445335U), TaggingUtilities.ReserveTag(25445336U), TaggingUtilities.ReserveTag(25445337U), SPComponentId.Sharing, SPFeatureId.Sharing_OversharingOdb, SPOperationId.Sharing_OversharingOdb_GetOversharedWebInfo, SPLogType.Engagement, null))
			{
				try
				{
					SPRoleAssignmentCollection roleAssignments = splist.RoleAssignments;
					list = new List<Principal>();
					foreach (object obj in roleAssignments)
					{
						SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj;
						if (sproleAssignment.Member != null)
						{
							foreach (object obj2 in sproleAssignment.RoleDefinitionBindings)
							{
								SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj2;
								if (sproleDefinition.BasePermissions != SPBasePermissions.EmptyMask)
								{
									sproleDefinition.BasePermissions ^= SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs;
									if (sproleDefinition.BasePermissions > SPBasePermissions.EmptyMask)
									{
										Principal principal = new Principal(sproleAssignment.Member);
										list.Add(principal);
										break;
									}
								}
							}
						}
					}
					oversharedWebInfo = new OversharedWebInfo();
					oversharedWebInfo.Principals = list;
					oversharedWebInfo.HasUniqueRoleAssignmentsForList = splist.HasUniqueRoleAssignments;
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					Microsoft.SharePoint.Diagnostics.ULS.SendTraceTag(25445338U, Microsoft.SharePoint.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Diagnostics.ULSTraceLevel.High, "Exception occured while getting list of users having access to the ODB: {0}", new object[] { ex });
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
			return oversharedWebInfo;
		}

		// Token: 0x060131FB RID: 78331 RVA: 0x0075D5A8 File Offset: 0x0075B7A8
		[ClientCallableMethod(Name = "RemovePermissionForUsers", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
		internal static IEnumerable<UserSharingResult> RemovePermissionForUsers_Client(Principal[] users)
		{
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				return SPContext.Current.Web.RemovePermissionForUsers(users);
			}
			throw new InvalidOperationException("This method only works in the context of a SharePoint web.");
		}

		// Token: 0x060131FC RID: 78332 RVA: 0x0075D5D8 File Offset: 0x0075B7D8
		internal static IEnumerable<UserSharingResult> RemovePermissionForUsers(this SPWeb web, Principal[] users)
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OversharingODB))
			{
				throw new SPExperimentalFeatureException();
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.CurrentUser == null)
			{
				throw new UnauthorizedAccessException();
			}
			if (!web.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException(SPResource.GetString("UserMustBeAdmin", new object[0]));
			}
			if (web.WebTemplateId != 21)
			{
				Microsoft.SharePoint.Diagnostics.ULS.SendTraceTag(25445339U, Microsoft.SharePoint.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Diagnostics.ULSTraceLevel.High, "Given web is not a personal web");
				throw new NotSupportedException(SPResource.GetString("InvalidPersonalWeb", new object[0]));
			}
			if (users == null || users.Length == 0)
			{
				throw new ArgumentNullException("users");
			}
			SPList splist = web.DefaultDocumentLibrary();
			IEnumerable<UserSharingResult> enumerable;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("PersonalWeb.RemovePermissionForUsers", TaggingUtilities.ReserveTag(25445340U), TaggingUtilities.ReserveTag(25445341U), TaggingUtilities.ReserveTag(25445342U), SPComponentId.Sharing, SPFeatureId.Sharing_OversharingOdb, SPOperationId.Sharing_OversharingOdb_RemovePermissionForUsers, SPLogType.Engagement, null))
			{
				try
				{
					List<UserRoleAssignment> list = new List<UserRoleAssignment>();
					foreach (Principal principal in users)
					{
						UserRoleAssignment userRoleAssignment = new UserRoleAssignment(principal.LoginName, Role.None);
						list.Add(userRoleAssignment);
					}
					List<UserSharingResult> list2 = SPDocumentSharingManager.UpdateDocumentSharingInfo(web, splist, null, list, true, null, false, false, null, false, false, true);
					spreliabilityMonitor.Success(null);
					enumerable = list2;
				}
				catch (UnauthorizedAccessException ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25445343U), ex, null);
					throw;
				}
				catch (SPException ex2)
				{
					int errorCode = ex2.ErrorCode;
					if (errorCode == -2147023556)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25445344U), ex2, null);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(25445345U), ex2, null);
					}
					throw;
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(ex3, null);
					throw;
				}
			}
			return enumerable;
		}

		// Token: 0x060131FD RID: 78333 RVA: 0x0075D7C8 File Offset: 0x0075B9C8
		[ClientCallableMethod(Name = "FixPermissionInheritance", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
		internal static void FixPermissionInheritance_Client()
		{
			if (SPContext.Current != null && SPContext.Current.Web != null)
			{
				SPContext.Current.Web.FixPermissionInheritance();
				return;
			}
			throw new InvalidOperationException("This method only works in the context of a SharePoint web.");
		}

		// Token: 0x060131FE RID: 78334 RVA: 0x0075D7F8 File Offset: 0x0075B9F8
		internal static void FixPermissionInheritance(this SPWeb web)
		{
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OversharingODB))
			{
				throw new SPExperimentalFeatureException();
			}
			if (web == null)
			{
				throw new ArgumentNullException("web");
			}
			if (web.CurrentUser == null)
			{
				throw new UnauthorizedAccessException();
			}
			if (!web.CurrentUser.IsSiteAdmin)
			{
				throw new UnauthorizedAccessException(SPResource.GetString("UserMustBeAdmin", new object[0]));
			}
			if (web.WebTemplateId != 21)
			{
				Microsoft.SharePoint.Diagnostics.ULS.SendTraceTag(25445346U, Microsoft.SharePoint.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Diagnostics.ULSTraceLevel.High, "Given web is not a personal web");
				throw new NotSupportedException(SPResource.GetString("InvalidPersonalWeb", new object[0]));
			}
			SPList splist = web.DefaultDocumentLibrary();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("PersonalWeb.FixPermissionInheritance", TaggingUtilities.ReserveTag(25445347U), TaggingUtilities.ReserveTag(25445376U), TaggingUtilities.ReserveTag(25445377U), SPComponentId.Sharing, SPFeatureId.Sharing_OversharingOdb, SPOperationId.Sharing_OversharingOdb_FixPermissionInheritance, SPLogType.Engagement, null))
			{
				try
				{
					splist.BreakRoleInheritance(false);
					SPRoleAssignmentCollection roleAssignments = splist.RoleAssignments;
					List<SPRoleDefinition> list = new List<SPRoleDefinition>();
					for (int i = 0; i < roleAssignments.Count; i++)
					{
						SPRoleDefinitionBindingCollection roleDefinitionBindings = roleAssignments[i].RoleDefinitionBindings;
						list = new List<SPRoleDefinition>();
						foreach (object obj in roleDefinitionBindings)
						{
							SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj;
							if (sproleDefinition.Type != SPRoleType.Guest)
							{
								list.Add(sproleDefinition);
							}
						}
						foreach (SPRoleDefinition sproleDefinition2 in list)
						{
							roleDefinitionBindings.Remove(sproleDefinition2);
						}
						roleAssignments[i].Update();
					}
					if (splist.HasUniqueScopes)
					{
						SPUser spuser = SPAllUserClaimProvider.EveryoneExceptExternalUsersClaim(web);
						if (spuser != null)
						{
							splist.RoleAssignments.Remove(spuser);
							splist.RoleAssignments.Add(spuser);
							Microsoft.SharePoint.Administration.Diagnostics.ULS.SendTraceTag(25445378U, Microsoft.SharePoint.Administration.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Administration.Diagnostics.ULSTraceLevel.Medium, "Created Limited Access EEEU claim ", new object[0]);
						}
						else
						{
							Microsoft.SharePoint.Diagnostics.ULS.SendTraceTag(25445379U, Microsoft.SharePoint.Diagnostics.ULSCat.msoulscat_WSS_General, Microsoft.SharePoint.Diagnostics.ULSTraceLevel.Medium, "Could not find EEEU claim in the web");
						}
					}
				}
				catch (Exception ex)
				{
					spreliabilityMonitor.UnexpectedFailure(ex, null);
					throw;
				}
			}
		}
	}
}
