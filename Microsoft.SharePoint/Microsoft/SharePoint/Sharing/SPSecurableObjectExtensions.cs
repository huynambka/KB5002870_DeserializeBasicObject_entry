using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E93 RID: 7827
	[ClientCallableType(ServerTypeId = "7479EB87-DFD9-4F5F-94B6-DFB5B4296150", Name = "SecurableObjectExtensions", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
	internal static class SPSecurableObjectExtensions
	{
		// Token: 0x0601356D RID: 79213 RVA: 0x0076B51C File Offset: 0x0076971C
		[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal static ShareLinkResponse ShareLink(this SPListItem listItem, ShareLinkRequest request)
		{
			SharingLinkInfo sharingLinkInfo = null;
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			if (request == null)
			{
				throw new ArgumentNullException("request");
			}
			if (listItem.Web.Site.CompatibilityLevel < 15)
			{
				ULS.SendTraceTag(19170825U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called in a site with CompatibilityLevel 14.");
				throw new NotImplementedException("Sharing links can only be created for 15 mode or higher site collections");
			}
			SharingLinkKind sharingLinkKind = ((request.Settings != null) ? request.Settings.LinkKind : request.LinkKind);
			if (sharingLinkKind == SharingLinkKind.Direct || sharingLinkKind == SharingLinkKind.Uninitialized)
			{
				ULS.SendTraceTag(19170826U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called with LinkKind = [{0}].", new object[] { sharingLinkKind });
				throw new ArgumentException("LinkKind cannot be Direct or Uninitialized");
			}
			if (sharingLinkKind == SharingLinkKind.Flexible)
			{
				ULS.SendTraceTag(38134490U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called with LinkKind = [{0}].", new object[] { sharingLinkKind });
				throw new ArgumentException("LinkKind cannot be flexible");
			}
			DateTime? dateTime = null;
			if (request.Settings != null && !string.IsNullOrWhiteSpace(request.Settings.Expiration))
			{
				dateTime = new DateTime?(SPSharingUtility.ParseExpirationDate(request.Settings.Expiration));
			}
			else if (!string.IsNullOrWhiteSpace(request.Expiration))
			{
				dateTime = new DateTime?(SPSharingUtility.ParseExpirationDate(request.Expiration));
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "linkKind", sharingLinkKind },
				{
					"sendEmail",
					request.EmailData != null
				}
			};
			NullableEnum nullableEnum = SPComponentId.Sharing_ShareLinkAPI;
			NullableEnum nullableEnum2 = sharingLinkKind;
			IncomingRequestQosEvent incomingRequestQosEvent = new IncomingRequestQosEvent(null, SPScenarioId.SharePoint, nullableEnum, nullableEnum2, SPPropertyId.SharePoint, true, null, default(Guid));
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.ShareLink", TaggingUtilities.ReserveTag(19170827U), TaggingUtilities.ReserveTag(19170828U), TaggingUtilities.ReserveTag(19170829U), SPLogType.Engagement, dictionary))
			{
				SPShareByLinkHelper.LogPerfTimeToULS("Start-ShareLink");
				SPUser currentUser = listItem.Web.CurrentUser;
				using (ObjectSharingContext objectSharingContext = new ObjectSharingContext(listItem, false, true))
				{
					SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-ShareLink-AfterOSC");
					try
					{
						ArrayList arrayList = null;
						bool flag = request.EmailData != null;
						string text = null;
						if (!string.IsNullOrWhiteSpace(request.PeoplePickerInput))
						{
							arrayList = SPSharingUtility.ValidatePeoplePickerInput(request.PeoplePickerInput, objectSharingContext);
							SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-ShareLink-AfterValidatePeoplePickerInput");
						}
						else
						{
							flag = false;
						}
						if (flag)
						{
							text = request.EmailData.Body;
						}
						SPShareSettings spshareSettings = null;
						if (request.Settings == null)
						{
							spshareSettings = new SPShareSettings(sharingLinkKind)
							{
								ExpirationDateTime = dateTime,
								CurrentUser = currentUser
							};
						}
						else
						{
							spshareSettings = ((request.Settings.ShareId != Guid.Empty) ? new SPShareSettings(sharingLinkKind, request.Settings.ShareId)
							{
								ExpirationDateTime = dateTime,
								CurrentUser = currentUser
							} : new SPShareSettings(sharingLinkKind)
							{
								ExpirationDateTime = dateTime,
								CurrentUser = currentUser
							});
							bool flag2 = SPShareByLinkHelper.CSLSupportsPasswordsFlightEnabled();
							if (sharingLinkKind == SharingLinkKind.AnonymousView || sharingLinkKind == SharingLinkKind.AnonymousEdit || sharingLinkKind == SharingLinkKind.Flexible || flag2)
							{
								spshareSettings.Password = request.Settings.Password;
								spshareSettings.UpdatePassword = request.Settings.UpdatePassword;
							}
							if (sharingLinkKind == SharingLinkKind.Flexible)
							{
								spshareSettings.Group = null;
								using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
								{
									SPWeb firstUniqueRoleDefinitionWeb = objectSharingContext.Web.GetFirstUniqueRoleDefinitionWeb(false);
									spshareSettings.RoleDefinition = SPDocumentSharingManager.GetRoleDefinitionFromWeb(firstUniqueRoleDefinitionWeb, request.Settings.Role);
									if (spshareSettings.RoleDefinition == null && request.Settings.Role == Role.Review)
									{
										SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(firstUniqueRoleDefinitionWeb);
										spshareSettings.RoleDefinition = standardRoleDefinitions.EnsureReviewer();
									}
								}
								spshareSettings.AllowAnonymousAccess = request.Settings.AllowAnonymousAccess;
								if (spshareSettings.RoleDefinition == null)
								{
									ULS.SendTraceTag(21096583U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShareLink: Settings is missing or has incorrect role for Flexible share.");
									throw new NotSupportedException("Flexible shares must have a Role that aligns to a valid Role Definition in the web");
								}
								if (!SPKillSwitch.IsActivated(SPSecurableObjectExtensions.SupportInviteeRemovalKillSwitchId, "2/18/2018", "Sharing_SupportInviteeRemoval"))
								{
									List<Invitee> inviteesListFromPrincipalsList = SPSecurableObjectExtensions.GetInviteesListFromPrincipalsList(request.Settings.InviteesToRemove, listItem.Web);
									spshareSettings.InviteesToRemove = inviteesListFromPrincipalsList;
								}
								spshareSettings.RestrictShareMembership = request.Settings.RestrictShareMembership;
								if (spshareSettings.RestrictShareMembership)
								{
									if (sharingLinkKind != SharingLinkKind.Flexible)
									{
										ULS.SendTraceTag(23634306U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShareLink: Only Flexible shares support RestrictShareMembership.");
										throw new NotSupportedException("Only Flexible shares can enforce access restrictions");
									}
									if (spshareSettings.AllowAnonymousAccess)
									{
										ULS.SendTraceTag(23634307U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShareLink: AllowAnonymousAccess and RestrictShareMembership are not compatible with each other.");
										throw new NotSupportedException("AllowAnonymousAccess and RestrictShareMembership are not compatible with each other");
									}
									spshareSettings.AllowExternalUserAccess = true;
								}
							}
						}
						sharingLinkInfo = objectSharingContext.ShareLink(spshareSettings, arrayList, request.CreateLink, flag, text);
						if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.New && flag)
						{
							incomingRequestQosEvent.OperationName = SPSecurableObjectExtensions.IncomingQosEventOperation.NewShare_EmailSendTrue;
						}
						else if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.New && !flag)
						{
							incomingRequestQosEvent.OperationName = SPSecurableObjectExtensions.IncomingQosEventOperation.NewShare_EmailSendFalse;
						}
						else if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.Update && flag)
						{
							incomingRequestQosEvent.OperationName = SPSecurableObjectExtensions.IncomingQosEventOperation.UpdateShare_EmailSendTrue;
						}
						else if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.Update && !flag)
						{
							incomingRequestQosEvent.OperationName = SPSecurableObjectExtensions.IncomingQosEventOperation.UpdateShare_EmailSendFalse;
						}
						else if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.Undefined && !flag)
						{
							incomingRequestQosEvent.OperationName = SPSecurableObjectExtensions.IncomingQosEventOperation.UndefinedShare_EmailSendFalse;
						}
						else if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.Undefined && flag)
						{
							incomingRequestQosEvent.OperationName = SPSecurableObjectExtensions.IncomingQosEventOperation.UndefinedShare_EmailSendTrue;
						}
						incomingRequestQosEvent.SetResult(QosErrorType.Success, "", 0, null);
						SPLogger.LogEvent(incomingRequestQosEvent, SPLogLevel.Information, "ShareLink", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Sharing\\SPSecurableObjectExtensions.cs", 311);
						spreliabilityMonitor.Success(null);
					}
					catch (InvalidOperationException ex)
					{
						ULS.SendTraceTag(21233943U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.ShareLink: Invalid Operation Exception  LinkKind: [{0}]. CreateLink: [{1}]. Exception: [{2}].", new object[] { sharingLinkKind, request.CreateLink, ex });
						ShareByLinkFailureReason shareByLinkFailureReason;
						if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out shareByLinkFailureReason))
						{
							switch (shareByLinkFailureReason)
							{
							case ShareByLinkFailureReason.ForceCheckoutEditLink:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233944U), "ForceCheckoutEditLink", null);
								goto IL_097F;
							case ShareByLinkFailureReason.Disabled:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233945U), "ShareByLink Disabled", null);
								goto IL_097F;
							case ShareByLinkFailureReason.NotSupportedByWOPI:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233946U), "NotSupportedByWOPI", null);
								goto IL_097F;
							case ShareByLinkFailureReason.ListItemNotFound:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233947U), ex, null);
								goto IL_097F;
							case ShareByLinkFailureReason.ParentListIsPrivate:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233949U), "ParentListIsPrivate", null);
								goto IL_097F;
							case ShareByLinkFailureReason.DocLibIsCatalog:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233950U), "DocLibIsCatalog", null);
								goto IL_097F;
							case ShareByLinkFailureReason.IRMIsEnabled:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233951U), "IRMIsEnabled", null);
								goto IL_097F;
							case ShareByLinkFailureReason.ParentListIsNull:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233952U), ex, null);
								goto IL_097F;
							case ShareByLinkFailureReason.RoledefinitionNotFound:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233953U), ex, null);
								goto IL_097F;
							case ShareByLinkFailureReason.ListItemNotShareableByLink:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233948U), ex, null);
								goto IL_097F;
							case ShareByLinkFailureReason.DocumentIsProtectedByDLP:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233984U), "DocumentIsProtectedByDLP", null);
								goto IL_097F;
							case ShareByLinkFailureReason.AnonymousEditLinkNotAllowedByTenant:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233954U), "AnonymousEditLinkNotAllowedByTenant", null);
								goto IL_097F;
							case ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233955U), "UserBlockedByWhoCanShareSettings", null);
								goto IL_097F;
							case ShareByLinkFailureReason.ExternalInviteeNotAllowed:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962944U), "ExternalInviteeIsNotAllowed", null);
								goto IL_097F;
							case ShareByLinkFailureReason.UserIsInBlockedSecurityGroupForODB:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36300758U), ex, null);
								goto IL_097F;
							}
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233985U), ex, null);
						}
						else if (ex.Data != null && ex.Data.Contains(ObjectSharingContext.ShareFailureKey))
						{
							ObjectSharingContext.ShareFailure valueOrDefault = (ex.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?).GetValueOrDefault();
							ObjectSharingContext.ShareFailure? shareFailure;
							if (shareFailure != null)
							{
								switch (valueOrDefault)
								{
								case ObjectSharingContext.ShareFailure.InvitationNotSent:
									if (ex.Data.Contains(ObjectSharingContext.ExpectedShareFailureKey) && (bool)ex.Data[ObjectSharingContext.ExpectedShareFailureKey])
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845507U), ex, null);
										goto IL_097F;
									}
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845508U), ex, null);
									goto IL_097F;
								case ObjectSharingContext.ShareFailure.ClaimNotAllowed:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845506U), ex, null);
									goto IL_097F;
								case ObjectSharingContext.ShareFailure.SharingToBlockedDomain:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962945U), ex, null);
									goto IL_097F;
								case ObjectSharingContext.ShareFailure.SharingToInvalidEmail:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962946U), ex, null);
									goto IL_097F;
								case ObjectSharingContext.ShareFailure.SharingToUnresolvedEntity:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962947U), ex, null);
									goto IL_097F;
								case ObjectSharingContext.ShareFailure.SharingToBlockedUserOnODB:
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36300759U), ex, null);
									goto IL_097F;
								}
							}
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845509U), ex, null);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233986U), ex, null);
						}
						IL_097F:
						SPShareByLinkImplementation.LogSharingExceptionToCil(incomingRequestQosEvent, ex);
						throw;
					}
					catch (SPException ex2)
					{
						ULS.SendTraceTag(19170830U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.ShareLink: SPException while sharing a link. LinkKind: [{0}]. CreateLink: [{1}]. SPException: [{2}] [{3}].", new object[] { sharingLinkKind, request.CreateLink, ex2.ErrorCode, ex2 });
						int errorCode = ex2.ErrorCode;
						if (errorCode <= -2130575306)
						{
							if (errorCode <= -2147023556)
							{
								if (errorCode == -2147352566)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24993807U), ex2, null);
									goto IL_0B89;
								}
								if (errorCode == -2147024860)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24993808U), ex2, null);
									goto IL_0B89;
								}
								if (errorCode != -2147023556)
								{
									goto IL_0B75;
								}
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36795354U), ex2, null);
								goto IL_0B89;
							}
							else if (errorCode != -2147023080)
							{
								if (errorCode == -2146232060)
								{
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233990U), ex2, null);
									goto IL_0B89;
								}
								if (errorCode != -2130575306)
								{
									goto IL_0B75;
								}
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233988U), ex2, null);
								goto IL_0B89;
							}
						}
						else if (errorCode <= -2130575136)
						{
							if (errorCode != -2130575282 && errorCode != -2130575260)
							{
								if (errorCode != -2130575136)
								{
									goto IL_0B75;
								}
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19170831U), "No resolved users", null);
								goto IL_0B89;
							}
						}
						else
						{
							switch (errorCode)
							{
							case -2130575132:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19170832U), "Share by link is not enabled.", null);
								goto IL_0B89;
							case -2130575131:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233989U), ex2, null);
								goto IL_0B89;
							default:
								if (errorCode != -2130245277 && errorCode != -2130239147)
								{
									goto IL_0B75;
								}
								break;
							}
						}
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233987U), ex2, null);
						goto IL_0B89;
						IL_0B75:
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19170833U), ex2, null);
						IL_0B89:
						SPShareByLinkImplementation.LogSharingExceptionToCil(incomingRequestQosEvent, ex2);
						throw;
					}
					catch (UnauthorizedAccessException ex3)
					{
						ULS.SendTraceTag(19170834U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.ShareLink: UnauthorizedAccessException while sharing a link. LinkKind: [{0}]. CreateLink: [{1}]. Exception: [{2}].", new object[] { sharingLinkKind, request.CreateLink, ex3 });
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19170835U), ex3, null);
						SPShareByLinkImplementation.LogSharingExceptionToCil(incomingRequestQosEvent, ex3);
						throw;
					}
					catch (Exception ex4)
					{
						ULS.SendTraceTag(19170836U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.ShareLink: Exception while sharing a link. LinkKind: [{0}]. CreateLink: [{1}]. Exception: [{2}].", new object[] { sharingLinkKind, request.CreateLink, ex4 });
						spreliabilityMonitor.UnexpectedFailure(ex4, null);
						SPShareByLinkImplementation.LogSharingExceptionToCil(incomingRequestQosEvent, ex4);
						throw;
					}
				}
			}
			ShareLinkResponse shareLinkResponse = new ShareLinkResponse();
			shareLinkResponse.SharingLinkInfo = sharingLinkInfo;
			SPShareByLinkHelper.LogPerfTimeToULS("End-ShareLink");
			return shareLinkResponse;
		}

		// Token: 0x0601356E RID: 79214 RVA: 0x0076C25C File Offset: 0x0076A45C
		[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal static IEnumerable<EntityPermission> CheckPermissions(this SPListItem listItem, Recipient[] recipients)
		{
			List<RecipientInternal> list = new List<RecipientInternal>();
			foreach (Recipient recipient in recipients)
			{
				list.Add(new RecipientInternal(recipient));
			}
			List<SPUserPermissionResult> list2 = listItem.CheckPermissionsInternal(list.ToArray());
			return list2.Select<SPUserPermissionResult, EntityPermission>((SPUserPermissionResult x) => x.Permission);
		}

		// Token: 0x0601356F RID: 79215 RVA: 0x0076C2C4 File Offset: 0x0076A4C4
		internal static PickerEntity ResolveRecipient(this SPWeb spWeb, RecipientInternal recipient, ref SPUserPermissionResult entityPerm, out SPUser spUser)
		{
			spUser = null;
			PickerEntity pickerEntity = null;
			Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters
			{
				AllowEmailAddresses = false,
				AllowMultipleEntities = false,
				MaximumEntitySuggestions = 1,
				Web = spWeb,
				PrincipalSource = SPPrincipalSource.All,
				PrincipalType = (SPPrincipalType.User | SPPrincipalType.SecurityGroup | SPPrincipalType.SharePointGroup)
			};
			if (!string.IsNullOrEmpty(recipient.ObjectId))
			{
				clientPeoplePickerQueryParameters.QueryString = recipient.ObjectId;
				pickerEntity = ClientPeoplePicker.ClientPeoplePickerResolveUser_Client(clientPeoplePickerQueryParameters);
			}
			else if (!string.IsNullOrEmpty(recipient.Email))
			{
				clientPeoplePickerQueryParameters.QueryString = recipient.Email;
			}
			else
			{
				clientPeoplePickerQueryParameters.QueryString = recipient.Alias;
			}
			if (pickerEntity == null && !string.IsNullOrEmpty(clientPeoplePickerQueryParameters.QueryString))
			{
				List<PickerEntity> list = ClientPeoplePicker.ClientPeoplePickerSearchUser_Client(clientPeoplePickerQueryParameters);
				pickerEntity = ((list != null && list.Count > 0 && list[0].IsResolved) ? list[0] : null);
			}
			entityPerm.InputEntity = clientPeoplePickerQueryParameters.QueryString;
			if (pickerEntity != null && !pickerEntity.EntityData.ContainsKey(PeopleEditor.PeopleInfo.SPGroupId))
			{
				spUser = spWeb.AllUsers.GetByLoginNoThrow(pickerEntity.Key);
			}
			return pickerEntity;
		}

		// Token: 0x06013570 RID: 79216 RVA: 0x0076C3C8 File Offset: 0x0076A5C8
		internal static List<SPUserPermissionResult> CheckPermissionsInternal(this SPListItem listItem, RecipientInternal[] recipients)
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			if (recipients == null || recipients.Length == 0)
			{
				throw new ArgumentNullException("recipients");
			}
			if (recipients.Length > 30)
			{
				throw new InvalidOperationException(string.Format("Max recipients allowed is: {0}", 30.ToString()));
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object> { { "recipientsCount", recipients.Length } };
			List<SPUserPermissionResult> list2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.CheckPermissions", TaggingUtilities.ReserveTag(20300737U), TaggingUtilities.ReserveTag(20300738U), TaggingUtilities.ReserveTag(20300739U), SPLogType.Engagement, dictionary))
			{
				List<SPUserPermissionResult> list = new List<SPUserPermissionResult>();
				try
				{
					SPStandardRoleInformation standardRoleDefinitions;
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(listItem.Web);
					}
					if (!standardRoleDefinitions.HasStandardRoles)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20300740U), "Missing StandardRoles", dictionary);
						throw new InvalidOperationException("Missing StandardRoles");
					}
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
					{
						Role role = DocumentInformation.MapToRole(listItem.EffectiveBasePermissions);
						int i = 0;
						while (i < recipients.Length)
						{
							RecipientInternal recipientInternal = recipients[i];
							SPUserPermissionResult spuserPermissionResult = new SPUserPermissionResult
							{
								Role = Role.None,
								HasAccess = false,
								Provider = recipientInternal.Provider
							};
							SPUser spuser = null;
							PickerEntity pickerEntity = listItem.Web.ResolveRecipient(recipientInternal, ref spuserPermissionResult, out spuser);
							if (pickerEntity == null)
							{
								goto IL_023C;
							}
							spuserPermissionResult.ResolvedEntity = pickerEntity.Key;
							if (!PeopleEditor.FIsEntityPendingGuestUser(pickerEntity) || pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email] == null)
							{
								if (spuser != null)
								{
									try
									{
										spuserPermissionResult.Role = DocumentInformation.MapToRole(listItem.GetUserEffectivePermissionsOptimized(spuser));
										spuserPermissionResult.User = spuser;
										goto IL_0219;
									}
									catch (Exception ex)
									{
										ULS.SendTraceTag(20300741U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.CheckPermissions: Exception while using GetUserEffectivePermissionsOptimized. Exception: [{0}]", new object[] { ex });
										goto IL_0219;
									}
									goto Block_18;
								}
								goto IL_01D4;
								IL_0219:
								if (spuserPermissionResult.Role != Role.None)
								{
									spuserPermissionResult.HasAccess = true;
								}
								if (role == Role.View || role == Role.LimitedView)
								{
									spuserPermissionResult.Role = Role.None;
									goto IL_023C;
								}
								goto IL_023C;
								Block_18:
								try
								{
									IL_01D4:
									spuserPermissionResult.Role = DocumentInformation.MapToRole(listItem.GetUserEffectivePermissions(pickerEntity.Key));
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(20300742U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.CheckPermissions: Exception while using GetUserEffectivePermissions. Exception: [{0}]", new object[] { ex2 });
								}
								goto IL_0219;
							}
							IL_0244:
							i++;
							continue;
							IL_023C:
							list.Add(spuserPermissionResult);
							goto IL_0244;
						}
					}
					spreliabilityMonitor.Success(null);
				}
				catch (UnauthorizedAccessException ex3)
				{
					ULS.SendTraceTag(20300743U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.CheckPermissions: UnauthorizedAccessException while Checking Permissions. Exception: [{0}]", new object[] { ex3 });
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20300744U), ex3, null);
					throw;
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(20300745U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.CheckPermissions: Exception while Checking Permissions. Exception: [{0}]", new object[] { ex4 });
					spreliabilityMonitor.UnexpectedFailure(ex4, null);
					throw;
				}
				list2 = list;
			}
			return list2;
		}

		// Token: 0x06013571 RID: 79217 RVA: 0x0076C770 File Offset: 0x0076A970
		[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, OperationType = OperationType.Default)]
		internal static SharingInformation GetSharingInformation(this SPListItem listItem, SharingInformationRequest request)
		{
			if (listItem == null)
			{
				throw new ArgumentNullException("listItem");
			}
			if (request == null)
			{
				request = new SharingInformationRequest();
				request.MaxPrincipalsToReturn = 30;
				request.ClientSupportedFeatures = string.Empty;
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			SharingInformation sharingInformation2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.GetSharingInformation", TaggingUtilities.ReserveTag(20572244U), TaggingUtilities.ReserveTag(20572245U), TaggingUtilities.ReserveTag(20572246U), SPLogType.Engagement, dictionary))
			{
				SharingInformation sharingInformation;
				try
				{
					SPStandardRoleInformation standardRoleDefinitions;
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(listItem.Web);
					}
					SharingAbilities sharingAbilities = null;
					UserSharingCapabilities userSharingCapabilities = UserSharingCapabilities.None;
					SPObjectSharingInformation.GetCurrentUserSharingAbilites(listItem, out sharingAbilities, out userSharingCapabilities);
					sharingInformation = new SharingInformation(listItem, userSharingCapabilities, request.MaxPrincipalsToReturn);
					sharingInformation.CanUseSimplifiedRoles = standardRoleDefinitions.HasStandardRoles;
					sharingInformation.CurrentRole = DocumentInformation.MapToRole(listItem.EffectiveBasePermissions);
					sharingInformation.CanAddExternalPrincipal = (userSharingCapabilities & UserSharingCapabilities.CanShareExternally) == UserSharingCapabilities.CanShareExternally;
					sharingInformation.CanAddInternalPrincipal = (userSharingCapabilities & UserSharingCapabilities.CanShareInternally) == UserSharingCapabilities.CanShareInternally;
					sharingInformation.CanSendEmail = SPUtility.IsEmailServerSet(listItem.Web);
					if (listItem.Web.RequestAccessEnabled && listItem.ParentList.RequestAccessEnabled)
					{
						sharingInformation.CanRequestAccessForGrantAccess = true;
					}
					sharingInformation.SharingAbilities = sharingAbilities;
					SPSiteSubscription siteSubscription = listItem.Web.Site.SiteSubscription;
					if (siteSubscription != null)
					{
						sharingInformation.DefaultLinkKind = SPSharingSettingsManager.GetDefaultLinkKind(listItem.Web, listItem);
						sharingInformation.DefaultShareLinkPermission = SPSharingSettingsManager.GetDefaultLinkPermission(listItem.Web);
						sharingInformation.AnonymousLinkExpirationRestrictionDays = ((siteSubscription.SharingSettings != null) ? siteSubscription.SharingSettings.AnonymousLinkExpirationInDays : SPCollaborationTypesHelper.GetRequireAnonymousLinksExpireInDays(siteSubscription));
						sharingInformation.ShowExternalSharingWarning = SPCollaborationTypesHelper.GetShowExternalSharingWarningOnFarm();
					}
					else
					{
						ULS.SendTraceTag(20572247U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetSharingInformation: Failed to get listItem.Web.Site.SiteSubscription to get Tenant Settings");
					}
					sharingInformation.HasUniquePermissions = listItem.HasUniqueRoleAssignments;
					if (listItem.FileSystemObjectType == SPFileSystemObjectType.File)
					{
						sharingInformation.SharedObjectType = SPSharedObjectType.File;
					}
					else if (listItem.FileSystemObjectType == SPFileSystemObjectType.Folder)
					{
						sharingInformation.SharedObjectType = SPSharedObjectType.Folder;
					}
					else
					{
						sharingInformation.SharedObjectType = SPSharedObjectType.Item;
					}
					sharingInformation.DirectUrl = SPObjectSharingInformation.GetDirectUrl(listItem, true);
					sharingInformation.WebUrl = SPHttpUtility.UrlPathEncodeEx(listItem.Web.Url, true);
					sharingInformation.ShareUiUrl = SPUtility.GetShareUiUrl(listItem, "clientId", false);
					if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn())
					{
						sharingInformation.BlockPeoplePickerAndSharing = !SPPreventExternalUsersFromResharingUtility.CanUserShareSecurable(listItem);
					}
					if (!SPKillSwitch.IsActivated(SPSecurableObjectExtensions.IncludeSharingStatusKillSwitchId, "1/26/2018", "IncludeSharingStatusKillSwitch"))
					{
						sharingInformation.SharingStatus = SharingStatus.Shared;
						if (listItem.ParentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
						{
							try
							{
								int num = Convert.ToInt32(listItem.GetValue("PrincipalCount", true));
								if (num < 1)
								{
									sharingInformation.SharingStatus = SharingStatus.Private;
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(35206303U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetSharingInformation: Exception while getting principalCount. Exception: [{0}]", new object[] { ex });
								sharingInformation.SharingStatus = SharingStatus.Unavailable;
							}
						}
					}
					spreliabilityMonitor.Success(dictionary);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(20572249U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetSharingInformation: Exception while getting SharingInformation. Exception: [{0}]", new object[] { ex2 });
					spreliabilityMonitor.UnexpectedFailure(ex2, null);
					throw;
				}
				sharingInformation2 = sharingInformation;
			}
			return sharingInformation2;
		}

		// Token: 0x06013572 RID: 79218 RVA: 0x0076D164 File Offset: 0x0076B364
		internal static bool GetPermissionInfoData(SPListItem listItem, UserSharingCapabilities usc, Role currentRole, int maxPrincipalsToReturn, out PermissionCollection permissions)
		{
			bool flag = true;
			permissions = new PermissionCollection();
			permissions.Principals = new List<PrincipalInfo>();
			permissions.Links = new List<LinkInfo>();
			permissions.SiteAdmins = new List<PrincipalInfo>();
			Hashtable hUsersNeedingInfo = new Hashtable();
			Hashtable hashtable = new Hashtable();
			SPSite siteAsSystem = null;
			SPWeb webAsSystem = null;
			bool flag2 = false;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int numberOfLinksFound = 0;
			List<Guid> list = new List<Guid>();
			List<int> sharingPrincipalIds = new List<int>();
			List<SharingLinkKind> supportedLinkKinds = new List<SharingLinkKind>();
			supportedLinkKinds.Add(SharingLinkKind.AnonymousEdit);
			supportedLinkKinds.Add(SharingLinkKind.AnonymousView);
			supportedLinkKinds.Add(SharingLinkKind.OrganizationEdit);
			supportedLinkKinds.Add(SharingLinkKind.OrganizationView);
			bool includeUsePSLChecksWhenGettingPermissionInfoDataKillSwitchActive = SPKillSwitch.IsActivated(SPSecurableObjectExtensions.IncludeUsePSLChecksWhenGettingPermissionInfoDataKillSwitchId, "11/30/2017", "Sharing_IncludeUsePSLChecksWhenGettingPermissionInfoData");
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.GetPermissionInfoData", TaggingUtilities.ReserveTag(23208094U), TaggingUtilities.ReserveTag(23208095U), TaggingUtilities.ReserveTag(23208096U), SPLogType.Engagement, dictionary))
			{
				try
				{
					Role role = Role.None;
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
					{
						SPRoleAssignmentCollection roleAssignments = listItem.RoleAssignments;
						foreach (object obj in roleAssignments)
						{
							SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj;
							SPPrincipal member = sproleAssignment.Member;
							if (member.IsHiddenInUI)
							{
								Guid guid;
								Guid guid2;
								SharingLinkKind sharingLinkKind;
								bool flag3;
								if (SPShareByLinkHelper.GetLinkDetailsFromUserName(member.Name, out guid, out guid2, out sharingLinkKind, out flag3))
								{
									if (guid == listItem.UniqueId)
									{
										if (!flag3)
										{
											flag2 = true;
										}
										else
										{
											ULS.SendTraceTag(23208097U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: Found forms link for List Item Id [{0}], but not including in results", new object[] { guid });
										}
									}
									else if (!list.Contains(guid))
									{
										list.Add(guid);
									}
									if (!sharingPrincipalIds.Contains(member.ID))
									{
										sharingPrincipalIds.Add(member.ID);
									}
								}
							}
							else
							{
								SPRoleDefinitionBindingCollection roleDefinitionBindings = sproleAssignment.RoleDefinitionBindings;
								bool flag4 = false;
								bool flag5 = false;
								bool flag6 = false;
								bool flag7 = false;
								bool flag8 = false;
								foreach (object obj2 in roleDefinitionBindings)
								{
									SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj2;
									role = DocumentInformation.MapToRole(sproleDefinition.BasePermissions);
									if (role == Role.Owner)
									{
										flag5 = true;
										flag4 = true;
										break;
									}
									if (role == Role.Edit)
									{
										flag6 = true;
										flag4 = true;
									}
									else if (role == Role.View)
									{
										flag7 = true;
										flag4 = true;
									}
									else if (role == Role.Review)
									{
										flag8 = true;
										flag4 = true;
									}
									else if (role != Role.None)
									{
										flag4 = true;
									}
								}
								if (flag5)
								{
									role = Role.Owner;
								}
								else if (flag6)
								{
									role = Role.Edit;
								}
								else if (flag8)
								{
									role = Role.Review;
								}
								else if (flag7)
								{
									role = Role.View;
								}
								if (flag4 && member.PrincipalType == SPPrincipalType.SharePointGroup)
								{
									SPGroup spgroup = (SPGroup)member;
									Guid guid3;
									Guid guid4;
									SharingLinkKind sharingLinkKind2;
									if (SPSharingGroupProvider.GetSharingLinkDetailsFromSPGroupName(spgroup.Name, out guid3, out guid4, out sharingLinkKind2))
									{
										if (guid3 == listItem.UniqueId)
										{
											flag2 = true;
										}
										else if (!list.Contains(guid3))
										{
											list.Add(guid3);
										}
										if (!sharingPrincipalIds.Contains(spgroup.ID))
										{
											sharingPrincipalIds.Add(spgroup.ID);
										}
									}
									else
									{
										PrincipalInfo principalInfo = new PrincipalInfo();
										principalInfo.Principal = new Principal(member);
										if (currentRole != Role.View)
										{
											principalInfo.Role = role;
										}
										permissions.Principals.Add(principalInfo);
										num2++;
										if (permissions.Principals.Count > maxPrincipalsToReturn)
										{
											break;
										}
										if (permissions.Principals.Count > 100)
										{
											break;
										}
									}
								}
								else if (flag4 && (member.PrincipalType == SPPrincipalType.User || member.PrincipalType == SPPrincipalType.SecurityGroup))
								{
									PrincipalInfo principalInfo2 = new PrincipalInfo();
									Principal principal4 = new Principal(member);
									if (principal4.PrincipalType == SPPrincipalType.User && !hUsersNeedingInfo.Contains(principal4.Id))
									{
										hUsersNeedingInfo.Add(principal4.Id, principal4);
									}
									principalInfo2.Principal = principal4;
									if (currentRole != Role.View)
									{
										principalInfo2.Role = role;
									}
									permissions.Principals.Add(principalInfo2);
									if (!hashtable.Contains(principal4.Id))
									{
										hashtable.Add(principal4.Id, principal4.Id);
									}
									num2++;
									if (permissions.Principals.Count > maxPrincipalsToReturn || permissions.Principals.Count > 100)
									{
										break;
									}
								}
							}
						}
						List<LinkInfo> links = new List<LinkInfo>();
						List<SPListItem> listItems = new List<SPListItem>();
						if (flag2)
						{
							listItems.Add(listItem);
						}
						if (list.Count > 0)
						{
							SPQuery spquery = SPSecurableObjectExtensions.BuildCamlQueryItemsByUniqueId(listItem.ParentList, list);
							SPListItemCollection items = listItem.ParentList.GetItems(spquery);
							foreach (object obj3 in items)
							{
								SPListItem splistItem = (SPListItem)obj3;
								listItems.Add(splistItem);
							}
						}
						if (flag2 && !list.Contains(listItem.UniqueId))
						{
							list.Add(listItem.UniqueId);
						}
						num4 = listItems.Count;
						num = sharingPrincipalIds.Count;
						if (listItems.Count > 0)
						{
							List<ISPShareableByLinkObject> sharedObjects = new List<ISPShareableByLinkObject>();
							foreach (SPListItem splistItem2 in listItems)
							{
								sharedObjects.Add(SPShareByLinkHelper.GetISPShareableByLinkObject(splistItem2));
							}
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								if (siteAsSystem == null)
								{
									siteAsSystem = new SPSite(listItem.Web.Site.ID);
								}
								if (webAsSystem == null)
								{
									webAsSystem = siteAsSystem.OpenWeb(listItem.Web.ServerRelativeUrl);
								}
								SPSharingManager spsharingManager = (SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive() ? null : new SPSharingManager(webAsSystem));
								SPShareCollection spshareCollection = ((spsharingManager == null) ? SPSharingManager.OldGetSharesBySharedObjectsAndSharingPrincipalIds(webAsSystem, sharedObjects, sharingPrincipalIds, null, 0, SPShareCollectionQuerySettings.ActiveShares) : spsharingManager.GetSharesBySharedObjectsAndSharingPrincipalIds(sharedObjects, sharingPrincipalIds, null, 0, SPShareCollectionQuerySettings.ActiveShares));
								numberOfLinksFound = spshareCollection.Count;
								foreach (SPListItem splistItem3 in listItems)
								{
									Guid sharedObjectId = splistItem3.UniqueId;
									if (links.Count > 30)
									{
										break;
									}
									SharingAbilities sharingAbilities = null;
									UserSharingCapabilities usc2 = usc;
									if (sharedObjectId != listItem.UniqueId)
									{
										try
										{
											SPObjectSharingInformation.GetCurrentUserSharingAbilites(splistItem3, out sharingAbilities, out usc2);
										}
										catch (Exception ex2)
										{
											ULS.SendTraceTag(23208098U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: Exception while getting inherited List Item Id [{0}]. Exception: [{1}]", new object[] { sharedObjectId, ex2 });
											continue;
										}
									}
									if ((usc2 & UserSharingCapabilities.CanUseReadonlyLink) == UserSharingCapabilities.CanUseReadonlyLink || (usc2 & UserSharingCapabilities.CanUseReadWriteLink) == UserSharingCapabilities.CanUseReadWriteLink || (usc2 & UserSharingCapabilities.CanUseOrganizationReadonlyLink) == UserSharingCapabilities.CanUseOrganizationReadonlyLink || (usc2 & UserSharingCapabilities.CanUseOrganizationReadWriteLink) == UserSharingCapabilities.CanUseOrganizationReadWriteLink || (!includeUsePSLChecksWhenGettingPermissionInfoDataKillSwitchActive && ((usc2 & UserSharingCapabilities.CanUsePeopleSharingReadonlyLink) == UserSharingCapabilities.CanUsePeopleSharingReadonlyLink || (usc2 & UserSharingCapabilities.CanUsePeopleSharingReadWriteLink) == UserSharingCapabilities.CanUsePeopleSharingReadWriteLink)))
									{
										IEnumerable<SPShare> enumerable = spshareCollection.Where<SPShare>((SPShare share) => share.ShareableObjectUniqueId == sharedObjectId);
										using (IEnumerator<SPShare> enumerator6 = enumerable.GetEnumerator())
										{
											while (enumerator6.MoveNext())
											{
												SPShare spshare = enumerator6.Current;
												bool flag12 = false;
												bool flag13 = false;
												bool flag14 = false;
												bool flag15 = false;
												bool flag16 = false;
												SPSecurableObjectExtensions.GetLinkDerivedInfo(spshare, usc2, out flag12, out flag15, out flag16, out flag13, out flag14);
												if (!includeUsePSLChecksWhenGettingPermissionInfoDataKillSwitchActive)
												{
													ULS.SendTraceTag(25973589U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: SharedObjectId:{0} ShareId:{1} isReadWrite:{2} allowsAnonymous:{3} isPeopleSharingLink:{4} canUseLink:{5} canManageLink:{6} usc:{7}", new object[] { sharedObjectId, spshare.Id, flag12, flag15, flag16, flag13, flag14, usc2 });
												}
												if (flag13)
												{
													SPGroup byIDNoThrow = roleAssignments.Groups.GetByIDNoThrow(spshare.SharingGroupId);
													if (byIDNoThrow != null)
													{
														SharingLinkInfo sharingLinkInfoFromSPShare = SPSharingManager.GetSharingLinkInfoFromSPShare(spshare, true, flag14);
														List<Principal> list2 = null;
														if (flag14)
														{
															list2 = new List<Principal>();
															ULS.SendTraceTag(23208099U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: Elevated permissions to get members in Link's SPGroup.");
															SPGroup byName = webAsSystem.SiteGroups.GetByName(byIDNoThrow.Name);
															bool flag17 = false;
															foreach (object obj5 in byName.Users)
															{
																SPUser spuser2 = (SPUser)obj5;
																if (!spuser2.IsHiddenInUI)
																{
																	Principal principal3 = new Principal(spuser2);
																	if (principal3.PrincipalType == SPPrincipalType.User && !hUsersNeedingInfo.Contains(principal3.Id))
																	{
																		hUsersNeedingInfo.Add(principal3.Id, principal3);
																	}
																	list2.Add(principal3);
																	if (list2.Count > 30)
																	{
																		flag17 = true;
																		break;
																	}
																}
															}
															if (flag17)
															{
																ULS.SendTraceTag(23208128U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: returning only {0} of {1} members for SPGroup {2}", new object[]
																{
																	list2.Count,
																	byIDNoThrow.Users.Count,
																	byIDNoThrow.Name
																});
															}
														}
														LinkInfo linkInfo2 = new LinkInfo
														{
															SharedObjectId = sharedObjectId,
															IsInherited = (sharedObjectId != listItem.UniqueId),
															LinkDetails = sharingLinkInfoFromSPShare,
															LinkMembers = list2
														};
														if (!linkInfo2.IsInherited)
														{
															supportedLinkKinds.Remove(spshare.ShareKind);
														}
														links.Add(linkInfo2);
														if (links.Count > 30)
														{
															break;
														}
													}
												}
											}
											continue;
										}
									}
									ULS.SendTraceTag(23372035U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: User has insufficient access for the links on the object. ObjectId: {0} UserCapabilities: {1}", new object[]
									{
										sharedObjectId,
										usc.ToString()
									});
								}
							});
						}
						permissions.Links = links;
						foreach (SharingLinkKind sharingLinkKind3 in supportedLinkKinds)
						{
							bool flag11;
							if (SPKillSwitch.IsActivated(SPSecurableObjectExtensions.RemoveShareTypeFromChecksKillSwitchId, "2/21/2018", "Sharing_RemoveShareTypeFromChecks"))
							{
								SPShareByLinkHelper.SharingType sharingType;
								bool flag9;
								bool flag10;
								SPSecurableObjectExtensions.GetLinkDerivedInfo(sharingLinkKind3, usc, out sharingType, out flag9, out flag10, out flag11);
							}
							else
							{
								bool flag9;
								bool flag10;
								SPSecurableObjectExtensions.GetLinkDerivedInfo(sharingLinkKind3, usc, out flag9, out flag10, out flag11);
							}
							if (flag11)
							{
								LinkInfo linkInfo = new LinkInfo();
								linkInfo.IsInherited = false;
								linkInfo.LinkDetails = new SharingLinkInfo(sharingLinkKind3, null, null, false, null);
								linkInfo.LinkMembers = new List<Principal>();
								permissions.Links.Add(linkInfo);
							}
						}
						SPUser currentUser = listItem.Web.CurrentUser;
						if (currentUser != null && currentUser.IsSiteAuditor)
						{
							SPUserCollection siteAdministrators = listItem.Web.SiteAdministrators;
							if (siteAdministrators.Count <= 0)
							{
								goto IL_0956;
							}
							using (IEnumerator enumerator = siteAdministrators.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj4 = enumerator.Current;
									SPUser spuser = (SPUser)obj4;
									PrincipalInfo principalInfo3 = new PrincipalInfo();
									principalInfo3.Role = Role.Owner;
									Principal principal2 = new Principal(spuser);
									if (principal2.PrincipalType == SPPrincipalType.User && !hUsersNeedingInfo.Contains(principal2.Id))
									{
										hUsersNeedingInfo.Add(principal2.Id, principal2);
									}
									principalInfo3.Principal = principal2;
									permissions.SiteAdmins.Add(principalInfo3);
								}
								goto IL_0956;
							}
						}
						if (listItem.Web.WebTemplateId == 21)
						{
							PrincipalInfo principalInfo4 = new PrincipalInfo();
							Principal principal = new Principal(listItem.Web.Site.GetOwner(true));
							if (!hashtable.Contains(principal.Id))
							{
								if (!hUsersNeedingInfo.Contains(principal.Id))
								{
									hUsersNeedingInfo.Add(principal.Id, principal);
								}
								principalInfo4.Role = Role.Owner;
								principalInfo4.Principal = principal;
								permissions.Principals.Add(principalInfo4);
							}
							else
							{
								principalInfo4 = permissions.Principals.Find((PrincipalInfo x) => x.Principal.Id == principal.Id);
								principalInfo4.Role = Role.Owner;
							}
						}
						IL_0956:
						SPList splist = null;
						if (listItem.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
						{
							splist = listItem.Web.SiteUserInfoList;
						}
						if (splist != null)
						{
							ULS.SendTraceTag(21104078U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSecurableObjectExtensions::GetPermissionInfoData: Attempting to UpdatePrincipalsWithUserInfoData");
							SPSecurableObjectExtensions.UpdatePrincipalsWithUserInfoData(splist, ref hUsersNeedingInfo, ref permissions);
						}
						flag = true;
						Dictionary<string, object> dictionary2 = new Dictionary<string, object>
						{
							{ "numberofRoleAssignments", roleAssignments.Count },
							{ "numberOfSharingPrincipalsFound", num },
							{ "numberofObjectsQueriedForShares", num4 },
							{ "numberofSharingLinksFound", numberOfLinksFound },
							{
								"numberofSharingLinksReturned",
								permissions.Links.Count
							},
							{
								"numberofPrincipalsReturned",
								permissions.Principals.Count
							},
							{ "numberOfUsersReturned", num2 },
							{ "numberOfSPGroupsReturned", num3 },
							{ "currentRole", currentRole }
						};
						spreliabilityMonitor.Success(dictionary2);
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20572252U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetPermissionInfoData: Exception while getting GetPermissionInfoData. Exception: [{0}]", new object[] { ex });
					flag = false;
				}
				finally
				{
					if (webAsSystem != null)
					{
						webAsSystem.Dispose();
					}
					if (siteAsSystem != null)
					{
						siteAsSystem.Dispose();
					}
				}
			}
			return flag;
		}

		// Token: 0x06013573 RID: 79219 RVA: 0x0076DFC8 File Offset: 0x0076C1C8
		internal static bool GetSharedWithMeUsers(SPListItem listItem, out List<SPPrincipal> outPrincipals)
		{
			bool flag = true;
			Dictionary<int, SPPrincipal> PrincipalsDict = new Dictionary<int, SPPrincipal>();
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.GetSharedWithMeUsers", TaggingUtilities.ReserveTag(23627466U), TaggingUtilities.ReserveTag(23627467U), TaggingUtilities.ReserveTag(23627468U), SPComponentId.Sharing, SPFeatureId.Sharing_SharedWithMe, SPOperationId.Sharing_SharedWithMe_GetSharedWithMeUsers, SPLogType.Engagement, null))
			{
				bool allowUnsafeUpdates = listItem.Web.AllowUnsafeUpdates;
				try
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
					{
						Role curPrinRole = Role.None;
						SPRoleAssignmentCollection roleAssignments;
						SPSecurity.RunWithSystemSiteAndWeb(listItem.Web, delegate(SPSite siteAsSystem, SPWeb webAsSystem)
						{
							roleAssignments = listItem.RoleAssignments;
							foreach (object obj in roleAssignments)
							{
								SPRoleAssignment sproleAssignment = (SPRoleAssignment)obj;
								SPPrincipal member = sproleAssignment.Member;
								SPRoleDefinitionBindingCollection roleDefinitionBindings = sproleAssignment.RoleDefinitionBindings;
								bool flag2 = false;
								foreach (object obj2 in roleDefinitionBindings)
								{
									SPRoleDefinition sproleDefinition = (SPRoleDefinition)obj2;
									curPrinRole = DocumentInformation.MapToRole(sproleDefinition.BasePermissions);
									if (curPrinRole != Role.None)
									{
										flag2 = true;
									}
								}
								if (flag2 && !PrincipalsDict.ContainsKey(member.ID))
								{
									bool flag3 = false;
									if (member.PrincipalType == SPPrincipalType.SharePointGroup)
									{
										SPGroup spgroup = (SPGroup)member;
										Guid guid;
										Guid guid2;
										SharingLinkKind sharingLinkKind;
										if (SPSharingGroupProvider.GetSharingLinkDetailsFromSPGroupName(spgroup.Name, out guid, out guid2, out sharingLinkKind))
										{
											SPGroup byName = webAsSystem.SiteGroups.GetByName(spgroup.Name);
											flag3 = true;
											foreach (object obj3 in byName.Users)
											{
												SPPrincipal spprincipal = (SPPrincipal)obj3;
												if (SPSecurableObjectExtensions.RelevantPrincipal(spprincipal) && !PrincipalsDict.ContainsKey(spprincipal.ID))
												{
													PrincipalsDict[spprincipal.ID] = spprincipal;
												}
												if (PrincipalsDict.Count > SPSecurableObjectExtensions.MaxUsersCount)
												{
													break;
												}
											}
										}
									}
									if (!flag3 && SPSecurableObjectExtensions.RelevantPrincipal(member))
									{
										PrincipalsDict[member.ID] = member;
									}
									if (PrincipalsDict.Count > SPSecurableObjectExtensions.MaxUsersCount)
									{
										break;
									}
								}
							}
						});
					}
					flag = true;
					spreliabilityMonitor.Success(null);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23627469U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetSharedWithMeUsers: Exception while getting GetSharedWithMeUsers. Exception: [{0}]", new object[] { ex });
					flag = false;
				}
				finally
				{
					listItem.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
			outPrincipals = PrincipalsDict.Values.ToList<SPPrincipal>();
			return flag;
		}

		// Token: 0x06013574 RID: 79220 RVA: 0x0076E138 File Offset: 0x0076C338
		private static bool RelevantPrincipal(SPPrincipal principal)
		{
			SPUser spuser = principal as SPUser;
			if (spuser != null && !spuser.IsConfidential && !spuser.IsHidden)
			{
				if (spuser.IsSiteAdmin)
				{
					return false;
				}
			}
			else if (principal.PrincipalType != SPPrincipalType.SharePointGroup)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06013575 RID: 79221 RVA: 0x0076E178 File Offset: 0x0076C378
		private static List<Invitee> GetInviteesListFromPrincipalsList(List<Principal> sharingPrincipals, SPWeb web)
		{
			if (sharingPrincipals == null)
			{
				return null;
			}
			List<Invitee> list = new List<Invitee>();
			foreach (Principal principal in sharingPrincipals)
			{
				Invitee invitee = null;
				if (principal.PrincipalType == SPPrincipalType.User || principal.PrincipalType == SPPrincipalType.SecurityGroup)
				{
					SPUser spuser = web.SiteUsers.GetByLoginNoThrow(principal.LoginName);
					if (spuser == null && principal.Id != 0 && principal.Id != -1)
					{
						spuser = web.SiteUsers.GetByIDNoThrow(principal.Id);
					}
					if (spuser != null)
					{
						if (spuser.IsEmailAuthenticationGuestUser)
						{
							invitee = new EmailInvitee
							{
								EmailAddress = spuser.Email.Trim().ToUpperInvariant()
							};
						}
						else if (spuser.IsDomainGroup)
						{
							invitee = new GroupInvitee
							{
								PrincipalId = spuser.ID
							};
						}
						else
						{
							invitee = new UserInvitee
							{
								PrincipalId = spuser.ID,
								IsShareByEmailGuest = spuser.IsShareByEmailGuestUser
							};
						}
					}
					else if ((principal.Id == 0 || principal.Id == -1) && principal.IsExternal)
					{
						invitee = new EmailInvitee
						{
							EmailAddress = principal.Email.Trim().ToUpperInvariant()
						};
					}
					else if (principal.PrincipalType == SPPrincipalType.SecurityGroup)
					{
						invitee = new GroupInvitee
						{
							PrincipalId = principal.Id
						};
					}
					else
					{
						invitee = new UserInvitee
						{
							PrincipalId = principal.Id,
							IsShareByEmailGuest = principal.IsExternal
						};
					}
				}
				else if (principal.IsExternal)
				{
					invitee = new EmailInvitee
					{
						EmailAddress = principal.Email.Trim().ToUpperInvariant()
					};
				}
				else
				{
					ULS.SendTraceTag(36274651U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetInviteesListFromPrincipalsList: Principal is in unexpected state.");
				}
				if (invitee != null)
				{
					list.Add(invitee);
				}
			}
			return list;
		}

		// Token: 0x06013576 RID: 79222 RVA: 0x0076E380 File Offset: 0x0076C580
		private static void UpdatePrincipalsWithUserInfoData(SPList userInfoList, ref Hashtable hUsersNeedingInfo, ref PermissionCollection permissionCollection)
		{
			List<string> list = new List<string>();
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in hUsersNeedingInfo)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (num < 60)
				{
					stringBuilder.Append(string.Format("<Value Type='Counter'>{0}</Value>", dictionaryEntry.Key.ToString()));
					num++;
				}
				else
				{
					list.Add(stringBuilder.ToString());
					stringBuilder.Clear();
					stringBuilder.Append(string.Format("<Value Type='Counter'>{0}</Value>", dictionaryEntry.Key.ToString()));
					num = 1;
				}
			}
			if (!string.IsNullOrEmpty(stringBuilder.ToString()))
			{
				list.Add(stringBuilder.ToString());
			}
			foreach (string text in list)
			{
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append("<OrderBy Override='TRUE'><FieldRef Name='ID'/></OrderBy><Where><In><FieldRef Name='ID'/><Values>");
				stringBuilder2.Append(text);
				stringBuilder2.Append("</Values></In></Where>");
				SPListItemCollection items = userInfoList.GetItems(new SPQuery
				{
					Query = stringBuilder2.ToString(),
					ViewFields = "<FieldRef Name='ID'/><FieldRef Name='JobTitle'/>",
					ViewFieldsOnly = true,
					RowLimit = 60U
				});
				foreach (object obj2 in items)
				{
					SPListItem splistItem = (SPListItem)obj2;
					Principal principal = (Principal)hUsersNeedingInfo[splistItem.ID];
					principal.JobTitle = (string)splistItem["JobTitle"];
				}
			}
			foreach (PrincipalInfo principalInfo in permissionCollection.Principals)
			{
				if (principalInfo.Principal.PrincipalType == SPPrincipalType.User)
				{
					Principal principal2 = (Principal)hUsersNeedingInfo[principalInfo.Principal.Id];
					principalInfo.Principal.JobTitle = principal2.JobTitle;
				}
			}
			foreach (PrincipalInfo principalInfo2 in permissionCollection.SiteAdmins)
			{
				if (principalInfo2.Principal.PrincipalType == SPPrincipalType.User)
				{
					Principal principal3 = (Principal)hUsersNeedingInfo[principalInfo2.Principal.Id];
					principalInfo2.Principal.JobTitle = principal3.JobTitle;
				}
			}
			foreach (LinkInfo linkInfo in permissionCollection.Links)
			{
				foreach (Principal principal4 in linkInfo.LinkMembers)
				{
					if (principal4.PrincipalType == SPPrincipalType.User)
					{
						Principal principal5 = (Principal)hUsersNeedingInfo[principal4.Id];
						principal4.JobTitle = principal5.JobTitle;
					}
				}
			}
		}

		// Token: 0x06013577 RID: 79223 RVA: 0x0076E720 File Offset: 0x0076C920
		private static void GetLinkDerivedInfo(SharingLinkKind kind, UserSharingCapabilities usc, out bool isReadWrite, out bool canUseLink, out bool canManageLink)
		{
			isReadWrite = false;
			canUseLink = false;
			canManageLink = false;
			switch (kind)
			{
			case SharingLinkKind.OrganizationView:
				isReadWrite = false;
				canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadonlyLink) == UserSharingCapabilities.CanUseOrganizationReadonlyLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadonlyLink) == UserSharingCapabilities.CanManageOrganizationReadonlyLink;
				return;
			case SharingLinkKind.OrganizationEdit:
				isReadWrite = true;
				canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadWriteLink) == UserSharingCapabilities.CanUseOrganizationReadWriteLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadWriteLink) == UserSharingCapabilities.CanManageOrganizationReadWriteLink;
				return;
			case SharingLinkKind.AnonymousView:
				isReadWrite = false;
				canUseLink = (usc & UserSharingCapabilities.CanUseReadonlyLink) == UserSharingCapabilities.CanUseReadonlyLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageReadonlyLink) == UserSharingCapabilities.CanManageReadonlyLink;
				return;
			case SharingLinkKind.AnonymousEdit:
				isReadWrite = true;
				canUseLink = (usc & UserSharingCapabilities.CanUseReadWriteLink) == UserSharingCapabilities.CanUseReadWriteLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageReadWriteLink) == UserSharingCapabilities.CanManageReadWriteLink;
				return;
			default:
				ULS.SendTraceTag(36283268U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Unsupported SharingLinkKind = [{0}].", new object[] { kind });
				return;
			}
		}

		// Token: 0x06013578 RID: 79224 RVA: 0x0076E7EC File Offset: 0x0076C9EC
		private static void GetLinkDerivedInfo(SharingLinkKind kind, UserSharingCapabilities usc, out SPShareByLinkHelper.SharingType sharingType, out bool isReadWrite, out bool canUseLink, out bool canManageLink)
		{
			sharingType = SPShareByLinkHelper.SharingType.Default;
			isReadWrite = false;
			canUseLink = false;
			canManageLink = false;
			switch (kind)
			{
			case SharingLinkKind.OrganizationView:
				sharingType = SPShareByLinkHelper.SharingType.Organization;
				isReadWrite = false;
				canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadonlyLink) == UserSharingCapabilities.CanUseOrganizationReadonlyLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadonlyLink) == UserSharingCapabilities.CanManageOrganizationReadonlyLink;
				return;
			case SharingLinkKind.OrganizationEdit:
				sharingType = SPShareByLinkHelper.SharingType.Organization;
				isReadWrite = true;
				canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadWriteLink) == UserSharingCapabilities.CanUseOrganizationReadWriteLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadWriteLink) == UserSharingCapabilities.CanManageOrganizationReadWriteLink;
				return;
			case SharingLinkKind.AnonymousView:
				sharingType = SPShareByLinkHelper.SharingType.Default;
				isReadWrite = false;
				canUseLink = (usc & UserSharingCapabilities.CanUseReadonlyLink) == UserSharingCapabilities.CanUseReadonlyLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageReadonlyLink) == UserSharingCapabilities.CanManageReadonlyLink;
				return;
			case SharingLinkKind.AnonymousEdit:
				sharingType = SPShareByLinkHelper.SharingType.Default;
				isReadWrite = true;
				canUseLink = (usc & UserSharingCapabilities.CanUseReadWriteLink) == UserSharingCapabilities.CanUseReadWriteLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageReadWriteLink) == UserSharingCapabilities.CanManageReadWriteLink;
				return;
			default:
				ULS.SendTraceTag(20572253U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Unsupported SharingLinkKind = [{0}].", new object[] { kind });
				return;
			}
		}

		// Token: 0x06013579 RID: 79225 RVA: 0x0076E8D0 File Offset: 0x0076CAD0
		private static void GetLinkDerivedInfo(SPShare share, UserSharingCapabilities usc, out bool isReadWrite, out bool allowsAnonymous, out bool isPeopleSharingLink, out bool canUseLink, out bool canManageLink)
		{
			canUseLink = false;
			canManageLink = false;
			allowsAnonymous = share.AllowAnonymous;
			isReadWrite = share.ProvidesEditAccess;
			isPeopleSharingLink = share.RestrictShareMembership;
			if (isReadWrite)
			{
				if (isPeopleSharingLink)
				{
					canUseLink = (usc & UserSharingCapabilities.CanUsePeopleSharingReadWriteLink) == UserSharingCapabilities.CanUsePeopleSharingReadWriteLink;
					canManageLink = (usc & UserSharingCapabilities.CanManagePeopleSharingReadWriteLink) == UserSharingCapabilities.CanManagePeopleSharingReadWriteLink;
					return;
				}
				if (allowsAnonymous)
				{
					canUseLink = (usc & UserSharingCapabilities.CanUseReadWriteLink) == UserSharingCapabilities.CanUseReadWriteLink;
					canManageLink = (usc & UserSharingCapabilities.CanManageReadWriteLink) == UserSharingCapabilities.CanManageReadWriteLink;
					return;
				}
				canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadWriteLink) == UserSharingCapabilities.CanUseOrganizationReadWriteLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadWriteLink) == UserSharingCapabilities.CanManageOrganizationReadWriteLink;
				return;
			}
			else
			{
				if (isPeopleSharingLink)
				{
					canUseLink = (usc & UserSharingCapabilities.CanUsePeopleSharingReadonlyLink) == UserSharingCapabilities.CanUsePeopleSharingReadonlyLink;
					canManageLink = (usc & UserSharingCapabilities.CanManagePeopleSharingReadonlyLink) == UserSharingCapabilities.CanManagePeopleSharingReadonlyLink;
					return;
				}
				if (allowsAnonymous)
				{
					canUseLink = (usc & UserSharingCapabilities.CanUseReadonlyLink) == UserSharingCapabilities.CanUseReadonlyLink;
					canManageLink = (usc & UserSharingCapabilities.CanManageReadonlyLink) == UserSharingCapabilities.CanManageReadonlyLink;
					return;
				}
				canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadonlyLink) == UserSharingCapabilities.CanUseOrganizationReadonlyLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadonlyLink) == UserSharingCapabilities.CanManageOrganizationReadonlyLink;
				return;
			}
		}

		// Token: 0x0601357A RID: 79226 RVA: 0x0076E9C4 File Offset: 0x0076CBC4
		private static SPQuery BuildCamlQueryItemsByUniqueId(SPList spList, List<Guid> itemUniqueIds)
		{
			SPQuery spquery = new SPQuery();
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
			{
				ConformanceLevel = ConformanceLevel.Fragment
			}))
			{
				xmlWriter.WriteStartElement("Where");
				xmlWriter.WriteStartElement("In");
				xmlWriter.WriteStartElement("FieldRef");
				xmlWriter.WriteAttributeString("Name", "UniqueId");
				xmlWriter.WriteEndElement();
				xmlWriter.WriteStartElement("Values");
				foreach (Guid guid in itemUniqueIds)
				{
					xmlWriter.WriteStartElement("Value");
					xmlWriter.WriteAttributeString("Type", "Text");
					xmlWriter.WriteValue(guid.ToString());
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
			}
			spquery.Query = stringBuilder.ToString();
			spquery.ProjectedFields = "<Field Name=\"Author_x005f_Name\" Type=\"Lookup\" FieldRef=\"Author\" ShowField=\"Name\" /><Field Name=\"Author_x005f_Title\" Type=\"Lookup\" FieldRef=\"Author\" ShowField=\"Title\" /><Field Name=\"Editor_x005f_Name\" Type=\"Lookup\" FieldRef=\"Editor\" ShowField=\"Name\" /><Field Name=\"Editor_x005f_Title\" Type=\"Lookup\" FieldRef=\"Editor\" ShowField=\"Title\" />";
			spquery.ViewFieldsOnly = true;
			spquery.ViewFields = SPSecurableObjectExtensions.GetViewFields();
			spquery.Folder = spList.RootFolder;
			return spquery;
		}

		// Token: 0x0601357B RID: 79227 RVA: 0x0076EB0C File Offset: 0x0076CD0C
		private static string GetViewFields()
		{
			string[] array = new string[]
			{
				"ID", "UniqueId", "ProgId", "ItemChildCount", "Last_x0020_Modified", "Created_x0020_Date", "FileRef", "File_x0020_Size", "FSObjType", "DocConcurrencyNumber",
				"ContentVersion", "StreamHash", "Author", "Author_x005f_Name", "Author_x005f_Title", "Editor", "Editor_x005f_Name", "Editor_x005f_Title", "AppAuthor", "AppEditor",
				"FolderChildCount", "FileLeafRef"
			};
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, new XmlWriterSettings
			{
				ConformanceLevel = ConformanceLevel.Fragment
			}))
			{
				foreach (string text in array)
				{
					xmlWriter.WriteStartElement("FieldRef");
					xmlWriter.WriteAttributeString("Name", text);
					xmlWriter.WriteEndElement();
				}
				xmlWriter.Flush();
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601357C RID: 79228 RVA: 0x0076EC78 File Offset: 0x0076CE78
		[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal static SharingResult ShareObject(this SPListItem item, string peoplePickerInput, string roleValue, int groupId, bool propagateAcl, bool sendEmail, bool includeAnonymousLinkInEmail, string emailSubject, string emailBody, bool useSimplifiedRoles)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "role", roleValue },
				{ "propagateAcl", propagateAcl },
				{ "sendEmail", sendEmail },
				{ "includeAnonymousLinkInEmail", includeAnonymousLinkInEmail }
			};
			SharingResult sharingResult2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.ShareObject", TaggingUtilities.ReserveTag(20489856U), TaggingUtilities.ReserveTag(20489857U), TaggingUtilities.ReserveTag(20489858U), SPLogType.Engagement, dictionary))
			{
				SharingResult sharingResult = null;
				try
				{
					using (ObjectSharingContext objectSharingContext = new ObjectSharingContext(item, false, useSimplifiedRoles))
					{
						sharingResult = SPWeb.ShareObjectInternal(objectSharingContext, peoplePickerInput, roleValue, groupId, propagateAcl, sendEmail, includeAnonymousLinkInEmail, emailSubject, emailBody);
						Dictionary<string, object> dictionary2 = new Dictionary<string, object>
						{
							{ "shareMode", sharingResult.ShareMode },
							{ "objectType", objectSharingContext.UIMode },
							{ "numberOfExternalUsers", sharingResult.NumberOfExternalUsers },
							{ "numberOfGroups", sharingResult.NumberOfGroups },
							{ "numberOfUsers", sharingResult.NumberOfUsers },
							{
								"webTemplate",
								(objectSharingContext.Web != null) ? objectSharingContext.Web.WebTemplateId : (-1)
							}
						};
						spreliabilityMonitor.Success(dictionary2);
					}
				}
				catch (SPQueryThrottledException ex)
				{
					sharingResult = new SharingResult(ex.Message, SharingOperationStatusCode.UnknowError);
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489859U), ex, null);
				}
				catch (SPException ex2)
				{
					if (sharingResult == null)
					{
						sharingResult = new SharingResult();
					}
					sharingResult.ErrorMessage = ex2.Message;
					int errorCode = ex2.ErrorCode;
					if (errorCode <= -2130575282)
					{
						if (errorCode <= -2147023556)
						{
							if (errorCode == -2147352566)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25798666U), ex2, null);
								sharingResult.StatusCode = SharingOperationStatusCode.TooManyChildItemsWithUniqueScopes;
								sharingResult.ErrorMessage = SPSharingUtility.GetResourceString("aclinv_ErrorMsg_TooManySubscopes", new object[0]);
								goto IL_0443;
							}
							if (errorCode == -2147024684)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20992847U), ex2, null);
								sharingResult.StatusCode = SharingOperationStatusCode.CapabilityDisabled;
								goto IL_0443;
							}
							if (errorCode != -2147023556)
							{
								goto IL_0428;
							}
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489863U), ex2, null);
							sharingResult.StatusCode = SharingOperationStatusCode.ListUniqueScopesExceeded;
							goto IL_0443;
						}
						else if (errorCode != -2147023080)
						{
							switch (errorCode)
							{
							case -2130575336:
							case -2130575335:
							case -2130575334:
							case -2130575333:
							case -2130575332:
							case -2130575331:
							case -2130575330:
							case -2130575329:
							case -2130575328:
							case -2130575327:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24166400U), ex2, null);
								sharingResult.StatusCode = SharingOperationStatusCode.InvalidValue;
								goto IL_0443;
							default:
								if (errorCode != -2130575282)
								{
									goto IL_0428;
								}
								break;
							}
						}
					}
					else if (errorCode <= -2130575251)
					{
						if (errorCode == -2130575276)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24957710U), "Securable.ShareObject: User does not exist", null);
							sharingResult.StatusCode = SharingOperationStatusCode.UserDoesNotExist;
							goto IL_0443;
						}
						if (errorCode != -2130575260)
						{
							switch (errorCode)
							{
							case -2130575252:
							case -2130575251:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489865U), ex2, null);
								sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
								goto IL_0443;
							default:
								goto IL_0428;
							}
						}
					}
					else
					{
						switch (errorCode)
						{
						case -2130575137:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489861U), "SPSecurableObjectExtensions.ShareObject: Insufficient permissions.", null);
							sharingResult.StatusCode = SharingOperationStatusCode.AccessDenied;
							goto IL_0443;
						case -2130575136:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489860U), "SPSecurableObjectExtensions.ShareObject: No resolved users", null);
							sharingResult.StatusCode = SharingOperationStatusCode.NoResolvedUsers;
							goto IL_0443;
						case -2130575135:
						case -2130575134:
							goto IL_0428;
						case -2130575133:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489862U), "SPSecurableObjectExtensions.ShareObject: Email body too long.", null);
							sharingResult.StatusCode = SharingOperationStatusCode.EmailBodyTooLong;
							goto IL_0443;
						case -2130575132:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489864U), ex2, dictionary);
							sharingResult.StatusCode = SharingOperationStatusCode.CapabilityDisabled;
							goto IL_0443;
						default:
							if (errorCode != -2130245277 && errorCode != -2130239147)
							{
								goto IL_0428;
							}
							break;
						}
					}
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24164579U), ex2, null);
					sharingResult.StatusCode = SharingOperationStatusCode.QuotaExceeded;
					goto IL_0443;
					IL_0428:
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489866U), ex2, null);
					sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
					IL_0443:;
				}
				catch (NotSupportedException ex3)
				{
					sharingResult = new SharingResult(ex3.Message, SharingOperationStatusCode.ObjectNotSupported);
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489867U), ex3, null);
				}
				catch (InvalidOperationException ex4)
				{
					ShareByLinkFailureReason shareByLinkFailureReason;
					if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex4, out shareByLinkFailureReason))
					{
						switch (shareByLinkFailureReason)
						{
						case ShareByLinkFailureReason.ForceCheckoutEditLink:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738071U), "ForceCheckoutEditLink", null);
							goto IL_07D9;
						case ShareByLinkFailureReason.Disabled:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738072U), "ShareByLink Disabled", null);
							goto IL_07D9;
						case ShareByLinkFailureReason.NotSupportedByWOPI:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738073U), "NotSupportedByWOPI", null);
							goto IL_07D9;
						case ShareByLinkFailureReason.ListItemNotFound:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738074U), ex4, null);
							goto IL_07D9;
						case ShareByLinkFailureReason.ParentListIsPrivate:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738076U), "ParentListIsPrivate", null);
							goto IL_07D9;
						case ShareByLinkFailureReason.DocLibIsCatalog:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738077U), "DocLibIsCatalog", null);
							goto IL_07D9;
						case ShareByLinkFailureReason.IRMIsEnabled:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738078U), "IRMIsEnabled", null);
							goto IL_07D9;
						case ShareByLinkFailureReason.ParentListIsNull:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738079U), ex4, null);
							goto IL_07D9;
						case ShareByLinkFailureReason.RoledefinitionNotFound:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738080U), ex4, null);
							goto IL_07D9;
						case ShareByLinkFailureReason.ListItemNotShareableByLink:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738075U), ex4, null);
							goto IL_07D9;
						case ShareByLinkFailureReason.DocumentIsProtectedByDLP:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738083U), "DocumentIsProtectedByDLP", null);
							goto IL_07D9;
						case ShareByLinkFailureReason.AnonymousEditLinkNotAllowedByTenant:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738081U), "AnonymousEditLinkNotAllowedByTenant", null);
							goto IL_07D9;
						case ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738082U), "UserBlockedByWhoCanShareSettings", null);
							goto IL_07D9;
						}
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738112U), ex4, null);
					}
					else if (ex4.Data != null && ex4.Data.Contains(ObjectSharingContext.ShareFailureKey))
					{
						ObjectSharingContext.ShareFailure valueOrDefault = (ex4.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?).GetValueOrDefault();
						ObjectSharingContext.ShareFailure? shareFailure;
						if (shareFailure != null)
						{
							switch (valueOrDefault)
							{
							case ObjectSharingContext.ShareFailure.InvitationNotSent:
								if (ex4.Data.Contains(ObjectSharingContext.ExpectedShareFailureKey) && (bool)ex4.Data[ObjectSharingContext.ExpectedShareFailureKey])
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20992848U), ex4, null);
									goto IL_07D9;
								}
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489868U), ex4, null);
								goto IL_07D9;
							case ObjectSharingContext.ShareFailure.ClaimNotAllowed:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21528674U), ex4, null);
								goto IL_07D9;
							case ObjectSharingContext.ShareFailure.SharingAnonymousLink:
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22902610U), ex4, null);
								goto IL_07D9;
							case ObjectSharingContext.ShareFailure.SharingToBlockedDomain:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962948U), ex4, null);
								goto IL_07D9;
							case ObjectSharingContext.ShareFailure.SharingToInvalidEmail:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962949U), ex4, null);
								goto IL_07D9;
							case ObjectSharingContext.ShareFailure.SharingToUnresolvedEntity:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962950U), ex4, null);
								goto IL_07D9;
							case ObjectSharingContext.ShareFailure.SharingToBlockedUserOnODB:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36300760U), ex4, null);
								goto IL_07D9;
							case ObjectSharingContext.ShareFailure.InvalidPermissionLevel:
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508176U), ex4, dictionary);
								goto IL_07D9;
							}
						}
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489869U), ex4, null);
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489870U), ex4, null);
					}
					IL_07D9:
					sharingResult = new SharingResult(ex4.Message, SharingOperationStatusCode.UnknowError);
				}
				catch (UnauthorizedAccessException ex5)
				{
					sharingResult = new SharingResult(ex5.Message, SharingOperationStatusCode.AccessDenied);
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489871U), ex5, null);
				}
				catch (Exception ex6)
				{
					if (sharingResult == null)
					{
						sharingResult = new SharingResult();
					}
					sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
					sharingResult.ErrorMessage = ex6.Message;
					spreliabilityMonitor.UnexpectedFailure(ex6, null);
				}
				sharingResult2 = sharingResult;
			}
			return sharingResult2;
		}

		// Token: 0x0601357D RID: 79229 RVA: 0x0076F598 File Offset: 0x0076D798
		[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal static SharingResult ForwardObjectLink(this SPListItem item, string peoplePickerInput, string emailSubject, string emailBody)
		{
			SharingResult sharingResult2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.ForwardObjectLink", TaggingUtilities.ReserveTag(22684489U), TaggingUtilities.ReserveTag(22684490U), TaggingUtilities.ReserveTag(22684491U), SPLogType.Engagement, null))
			{
				SharingResult sharingResult = null;
				try
				{
					using (ObjectSharingContext objectSharingContext = new ObjectSharingContext(item, false, false))
					{
						sharingResult = SPWeb.ForwardObjectLinkInternal(objectSharingContext, peoplePickerInput, emailSubject, emailBody);
						Dictionary<string, object> dictionary = new Dictionary<string, object>
						{
							{ "shareMode", sharingResult.ShareMode },
							{ "objectType", objectSharingContext.UIMode },
							{ "numberOfExternalUsers", sharingResult.NumberOfExternalUsers },
							{ "numberOfGroups", sharingResult.NumberOfGroups },
							{ "numberOfUsers", sharingResult.NumberOfUsers },
							{
								"webTemplate",
								(objectSharingContext.Web != null) ? objectSharingContext.Web.WebTemplateId : (-1)
							},
							{
								"WebId",
								objectSharingContext.Web.ID
							},
							{
								"SiteId",
								objectSharingContext.Web.Site.ID
							}
						};
						spreliabilityMonitor.Success(dictionary);
					}
				}
				catch (SPException ex)
				{
					if (sharingResult == null)
					{
						sharingResult = new SharingResult();
					}
					sharingResult.ErrorMessage = ex.Message;
					switch (ex.ErrorCode)
					{
					case -2130575137:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22684493U), ex, null);
						sharingResult.StatusCode = SharingOperationStatusCode.AccessDenied;
						break;
					case -2130575136:
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22684492U), ex, null);
						sharingResult.StatusCode = SharingOperationStatusCode.NoResolvedUsers;
						break;
					default:
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22684494U), ex, null);
						sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
						break;
					}
				}
				catch (InvalidOperationException ex2)
				{
					if (sharingResult == null)
					{
						sharingResult = new SharingResult();
					}
					sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
					sharingResult.ErrorMessage = ex2.Message;
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22684495U), ex2, null);
				}
				catch (Exception ex3)
				{
					if (sharingResult == null)
					{
						sharingResult = new SharingResult();
					}
					sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
					sharingResult.ErrorMessage = ex3.Message;
					spreliabilityMonitor.UnexpectedFailure(ex3, null);
				}
				sharingResult2 = sharingResult;
			}
			return sharingResult2;
		}

		// Token: 0x0601357E RID: 79230 RVA: 0x0076F85C File Offset: 0x0076DA5C
		[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal static ObjectSharingSettings GetObjectSharingSettings(this SPListItem item, bool useSimplifiedRoles)
		{
			ObjectSharingSettings settings;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.GetObjectSharingSettings", TaggingUtilities.ReserveTag(20489872U), TaggingUtilities.ReserveTag(20489873U), TaggingUtilities.ReserveTag(20489874U), SPLogType.Engagement, null))
			{
				try
				{
					using (ObjectSharingContext objectSharingContext = new ObjectSharingContext(item, true, useSimplifiedRoles))
					{
						spreliabilityMonitor.Success(null);
						settings = objectSharingContext.Settings;
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489875U), ex, null);
					throw;
				}
				catch (SPException ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489876U), ex2, null);
					throw;
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(ex3, null);
					throw;
				}
			}
			return settings;
		}

		// Token: 0x0601357F RID: 79231 RVA: 0x0076F93C File Offset: 0x0076DB3C
		[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal static List<UserSharingResult> UpdateDocumentSharingInfo(this SPListItem item, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, bool additiveMode, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification, bool propagateAcl)
		{
			List<UserSharingResult> list = null;
			List<UserSharingResult> list2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.UpdateDocumentSharingInfo", TaggingUtilities.ReserveTag(20489877U), TaggingUtilities.ReserveTag(20489878U), TaggingUtilities.ReserveTag(20489879U), SPLogType.Engagement, null))
			{
				try
				{
					int webTemplateId = item.Web.WebTemplateId;
					list = SPDocumentSharingManager.UpdateDocumentSharingInfo(item.Web, item.ParentList, item, userRoleAssignments, validateExistingPermissions, null, additiveMode, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, propagateAcl, true);
					int num = 0;
					int num2 = 0;
					if (list != null)
					{
						foreach (UserSharingResult userSharingResult in list)
						{
							if (userSharingResult.IsUserKnown)
							{
								num++;
							}
							else
							{
								num2++;
							}
						}
					}
					Dictionary<string, object> dictionary = new Dictionary<string, object>
					{
						{ "webTemplate", webTemplateId },
						{ "numberOfKnownUsers", num },
						{ "numberOfExternalUSers", num2 }
					};
					spreliabilityMonitor.Success(dictionary);
					list2 = list;
				}
				catch (UnauthorizedAccessException ex)
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489880U), ex, null);
					throw;
				}
				catch (InvalidOperationException ex2)
				{
					if (ex2.Data != null && ex2.Data.Contains("UpdateDocumentSharingInfoFailure"))
					{
						SPDocumentSharingManager.UpdateDocumentSharingInfoFailure? updateDocumentSharingInfoFailure = ex2.Data["UpdateDocumentSharingInfoFailure"] as SPDocumentSharingManager.UpdateDocumentSharingInfoFailure?;
						if (updateDocumentSharingInfoFailure != null)
						{
							if (updateDocumentSharingInfoFailure == SPDocumentSharingManager.UpdateDocumentSharingInfoFailure.InvalidRoleAssignment)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489881U), "Invalid role assignment", null);
								throw;
							}
							if (updateDocumentSharingInfoFailure == SPDocumentSharingManager.UpdateDocumentSharingInfoFailure.UnsupportedList)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489882U), "Unsupported list", null);
								throw;
							}
						}
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489883U), ex2, null);
					}
					else if (ex2.Data != null && ex2.Data.Contains(ObjectSharingContext.ShareFailureKey))
					{
						ObjectSharingContext.ShareFailure? shareFailure = ex2.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?;
						if (shareFailure != null && shareFailure == ObjectSharingContext.ShareFailure.ClaimNotAllowed)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21528675U), "EveryoneClaimNotAllowed", null);
							throw;
						}
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489884U), ex2, null);
					}
					throw;
				}
				catch (SPException ex3)
				{
					int errorCode = ex3.ErrorCode;
					if (errorCode != -2147352566)
					{
						if (errorCode != -2147023556)
						{
							if (errorCode != -2130575133)
							{
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489887U), ex3, null);
							}
							else
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489886U), "Email body too long.", null);
							}
						}
						else
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489885U), ex3, null);
						}
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25798667U), ex3, null);
					}
					throw;
				}
				catch (Exception ex4)
				{
					spreliabilityMonitor.UnexpectedFailure(ex4, null);
					throw;
				}
			}
			return list2;
		}

		// Token: 0x06013580 RID: 79232 RVA: 0x0076FCD0 File Offset: 0x0076DED0
		[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal static SharingResult UnshareObject(this SPListItem item)
		{
			SharingResult sharingResult2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.UnshareObject", TaggingUtilities.ReserveTag(20489888U), TaggingUtilities.ReserveTag(20489889U), TaggingUtilities.ReserveTag(20489890U), SPLogType.Engagement, null))
			{
				SharingResult sharingResult = null;
				Exception ex = null;
				try
				{
					using (ObjectSharingContext objectSharingContext = new ObjectSharingContext(item, false, true))
					{
						sharingResult = objectSharingContext.Unshare();
					}
				}
				catch (Exception ex2)
				{
					if (sharingResult == null)
					{
						sharingResult = new SharingResult();
					}
					sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
					sharingResult.ErrorMessage = ex2.Message;
					ex = ex2;
				}
				switch (sharingResult.StatusCode)
				{
				case SharingOperationStatusCode.AccessDenied:
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489891U), "UnshareObject: Insufficient permissions.", null);
					goto IL_00BB;
				case SharingOperationStatusCode.CompletedSuccessfully:
					spreliabilityMonitor.Success(null);
					goto IL_00BB;
				}
				spreliabilityMonitor.UnexpectedFailure(ex, null);
				IL_00BB:
				sharingResult2 = sharingResult;
			}
			return sharingResult2;
		}

		// Token: 0x06013581 RID: 79233 RVA: 0x0076FDD4 File Offset: 0x0076DFD4
		[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal static void DeleteLinkByKind(this SPListItem item, SharingLinkKind linkKind)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (linkKind == SharingLinkKind.Uninitialized || linkKind == SharingLinkKind.Direct || linkKind == SharingLinkKind.Flexible)
			{
				ULS.SendTraceTag(21283472U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DeleteLinkByKind: Called with LinkKind = [{0}].", new object[] { linkKind });
				throw new InvalidOperationException();
			}
			item.UnshareLink(linkKind, default(Guid));
		}

		// Token: 0x06013582 RID: 79234 RVA: 0x0076FE38 File Offset: 0x0076E038
		[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
		internal static void UnshareLink(this SPListItem item, SharingLinkKind linkKind, Guid shareId = default(Guid))
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (linkKind == SharingLinkKind.Uninitialized || linkKind == SharingLinkKind.Direct)
			{
				ULS.SendTraceTag(20489920U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "UnshareLink: Called with LinkKind = [{0}].", new object[] { linkKind });
				throw new InvalidOperationException();
			}
			if (linkKind == SharingLinkKind.Flexible && shareId == Guid.Empty)
			{
				ULS.SendTraceTag(21283473U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "UnshareLink: Called with LinkKind = [{0}] but no ShareId.", new object[] { linkKind });
				throw new ArgumentNullException("shareId");
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{ "linkKind", linkKind },
				{ "shareId", shareId }
			};
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.DeleteLinkByKind", TaggingUtilities.ReserveTag(20489922U), TaggingUtilities.ReserveTag(20489923U), TaggingUtilities.ReserveTag(20489924U), SPLogType.Engagement, dictionary))
			{
				try
				{
					using (ObjectSharingContext objectSharingContext = new ObjectSharingContext(item, false, true))
					{
						objectSharingContext.DestroyLink(linkKind, new Guid?(shareId), SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup);
					}
					spreliabilityMonitor.Success(dictionary);
				}
				catch (InvalidOperationException ex)
				{
					ShareByLinkFailureReason shareByLinkFailureReason;
					if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out shareByLinkFailureReason))
					{
						switch (shareByLinkFailureReason)
						{
						case ShareByLinkFailureReason.ForceCheckoutEditLink:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489925U), "ForceCheckoutEditLink", dictionary);
							break;
						case ShareByLinkFailureReason.Disabled:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489926U), "ShareByLink Disabled", dictionary);
							break;
						case ShareByLinkFailureReason.NotSupportedByWOPI:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489927U), "NotSupportedByWOPI", dictionary);
							break;
						case ShareByLinkFailureReason.ListItemNotFound:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489928U), ex, dictionary);
							break;
						case ShareByLinkFailureReason.ParentListIsPrivate:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489930U), "ParentListIsPrivate", dictionary);
							break;
						case ShareByLinkFailureReason.DocLibIsCatalog:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489931U), "DocLibIsCatalog", dictionary);
							break;
						case ShareByLinkFailureReason.IRMIsEnabled:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489932U), "IRMIsEnabled", dictionary);
							break;
						case ShareByLinkFailureReason.NonClaimsWebapp:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489933U), "NonClaimsWebapp", dictionary);
							break;
						case ShareByLinkFailureReason.ParentListIsNull:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489934U), ex, dictionary);
							break;
						case ShareByLinkFailureReason.RoledefinitionNotFound:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489935U), ex, dictionary);
							break;
						case ShareByLinkFailureReason.ListItemNotShareableByLink:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489929U), ex, dictionary);
							break;
						default:
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489936U), ex, dictionary);
							break;
						}
					}
					else
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489937U), ex, dictionary);
					}
					throw;
				}
				catch (UnauthorizedAccessException ex2)
				{
					ShareByLinkFailureReason shareByLinkFailureReason2;
					if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex2, out shareByLinkFailureReason2))
					{
						switch (shareByLinkFailureReason2)
						{
						case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489938U), "Access Denied : User is Anonymous Guest", dictionary);
							break;
						case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489939U), "Access Denied : User does not have enough permissions", dictionary);
							break;
						default:
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489940U), ex2, dictionary);
							break;
						}
					}
					else
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489941U), ex2, dictionary);
					}
					throw;
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(ex3, dictionary);
					throw;
				}
			}
		}

		// Token: 0x0400C9E4 RID: 51684
		private static readonly Guid IncludeUsePSLChecksWhenGettingPermissionInfoDataKillSwitchId = new Guid("896D7F9A-C043-4694-9D75-3D16811A8624");

		// Token: 0x0400C9E5 RID: 51685
		private static readonly Guid IncludeSharingStatusKillSwitchId = new Guid("7CEA058F-97F1-4548-9591-8357420840F8");

		// Token: 0x0400C9E6 RID: 51686
		private static readonly Guid SupportInviteeRemovalKillSwitchId = new Guid("F845E08F-CE74-4DCF-B60A-7619926D98E8");

		// Token: 0x0400C9E7 RID: 51687
		private static readonly Guid RemoveShareTypeFromChecksKillSwitchId = new Guid("7C68BB27-C236-46CC-9D46-95D070EC834A");

		// Token: 0x0400C9E8 RID: 51688
		private static readonly int MaxUsersCount = 30;

		// Token: 0x02001E94 RID: 7828
		[Flags]
		private enum IncomingQosEventOperation
		{
			// Token: 0x0400C9EB RID: 51691
			NewShare_EmailSendTrue = 0,
			// Token: 0x0400C9EC RID: 51692
			NewShare_EmailSendFalse = 1,
			// Token: 0x0400C9ED RID: 51693
			UpdateShare_EmailSendTrue = 2,
			// Token: 0x0400C9EE RID: 51694
			UpdateShare_EmailSendFalse = 3,
			// Token: 0x0400C9EF RID: 51695
			UndefinedShare_EmailSendTrue = 4,
			// Token: 0x0400C9F0 RID: 51696
			UndefinedShare_EmailSendFalse = 5
		}
	}
}
