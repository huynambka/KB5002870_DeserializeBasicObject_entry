using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(ServerTypeId = "7479EB87-DFD9-4F5F-94B6-DFB5B4296150", Name = "SecurableObjectExtensions", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
internal static class SPSecurableObjectExtensions
{
	[Flags]
	private enum IncomingQosEventOperation
	{
		NewShare_EmailSendTrue = 0,
		NewShare_EmailSendFalse = 1,
		UpdateShare_EmailSendTrue = 2,
		UpdateShare_EmailSendFalse = 3,
		UndefinedShare_EmailSendTrue = 4,
		UndefinedShare_EmailSendFalse = 5
	}

	private static readonly Guid IncludeUsePSLChecksWhenGettingPermissionInfoDataKillSwitchId = new Guid("896D7F9A-C043-4694-9D75-3D16811A8624");

	private static readonly Guid IncludeSharingStatusKillSwitchId = new Guid("7CEA058F-97F1-4548-9591-8357420840F8");

	private static readonly Guid SupportInviteeRemovalKillSwitchId = new Guid("F845E08F-CE74-4DCF-B60A-7619926D98E8");

	private static readonly Guid RemoveShareTypeFromChecksKillSwitchId = new Guid("7C68BB27-C236-46CC-9D46-95D070EC834A");

	private static readonly int MaxUsersCount = 30;

	[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal static ShareLinkResponse ShareLink(this SPListItem listItem, ShareLinkRequest request)
	{
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_04c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		ShareLinkResponse shareLinkResponse = null;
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
			ULS.SendTraceTag(19170825u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called in a site with CompatibilityLevel 14.");
			throw new NotImplementedException("Sharing links can only be created for 15 mode or higher site collections");
		}
		SharingLinkKind sharingLinkKind = ((request.Settings != null) ? request.Settings.LinkKind : request.LinkKind);
		switch (sharingLinkKind)
		{
		case SharingLinkKind.Uninitialized:
		case SharingLinkKind.Direct:
			ULS.SendTraceTag(19170826u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called with LinkKind = [{0}].", sharingLinkKind);
			throw new ArgumentException("LinkKind cannot be Direct or Uninitialized");
		case SharingLinkKind.Flexible:
			ULS.SendTraceTag(38134490u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ShareLink: Called with LinkKind = [{0}].", sharingLinkKind);
			throw new ArgumentException("LinkKind cannot be flexible");
		default:
		{
			DateTime? expirationDateTime = null;
			if (request.Settings != null && !string.IsNullOrWhiteSpace(request.Settings.Expiration))
			{
				expirationDateTime = SPSharingUtility.ParseExpirationDate(request.Settings.Expiration);
			}
			else if (!string.IsNullOrWhiteSpace(request.Expiration))
			{
				expirationDateTime = SPSharingUtility.ParseExpirationDate(request.Expiration);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("linkKind", sharingLinkKind);
			dictionary.Add("sendEmail", request.EmailData != null);
			Dictionary<string, object> properties = dictionary;
			NullableEnum val = NullableEnum.op_Implicit((Enum)SPComponentId.Sharing_ShareLinkAPI);
			NullableEnum val2 = NullableEnum.op_Implicit((Enum)sharingLinkKind);
			IncomingRequestQosEvent val3 = new IncomingRequestQosEvent(NullableEnum.op_Implicit((Enum)null), NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), val, val2, NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), true, (string)null, default(Guid));
			using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.ShareLink", TaggingUtilities.ReserveTag(19170827u), TaggingUtilities.ReserveTag(19170828u), TaggingUtilities.ReserveTag(19170829u), SPLogType.Engagement, properties))
			{
				SPShareByLinkHelper.LogPerfTimeToULS("Start-ShareLink");
				SPUser currentUser = listItem.Web.CurrentUser;
				using ObjectSharingContext objectSharingContext = new ObjectSharingContext(listItem, retrieveSharingInformation: false);
				SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-ShareLink-AfterOSC");
				try
				{
					ArrayList resolvedEntities = null;
					bool flag = request.EmailData != null;
					string message = null;
					if (!string.IsNullOrWhiteSpace(request.PeoplePickerInput))
					{
						resolvedEntities = SPSharingUtility.ValidatePeoplePickerInput(request.PeoplePickerInput, objectSharingContext);
						SPShareByLinkHelper.LogPerfTimeToULS("Checkpoint-ShareLink-AfterValidatePeoplePickerInput");
					}
					else
					{
						flag = false;
					}
					if (flag)
					{
						message = request.EmailData.Body;
					}
					SPShareSettings sPShareSettings = null;
					if (request.Settings == null)
					{
						SPShareSettings sPShareSettings2 = new SPShareSettings(sharingLinkKind);
						sPShareSettings2.ExpirationDateTime = expirationDateTime;
						sPShareSettings2.CurrentUser = currentUser;
						sPShareSettings = sPShareSettings2;
					}
					else
					{
						SPShareSettings sPShareSettings4;
						if (!(request.Settings.ShareId != Guid.Empty))
						{
							SPShareSettings sPShareSettings3 = new SPShareSettings(sharingLinkKind);
							sPShareSettings3.ExpirationDateTime = expirationDateTime;
							sPShareSettings3.CurrentUser = currentUser;
							sPShareSettings4 = sPShareSettings3;
						}
						else
						{
							SPShareSettings sPShareSettings5 = new SPShareSettings(sharingLinkKind, request.Settings.ShareId);
							sPShareSettings5.ExpirationDateTime = expirationDateTime;
							sPShareSettings5.CurrentUser = currentUser;
							sPShareSettings4 = sPShareSettings5;
						}
						sPShareSettings = sPShareSettings4;
						bool flag2 = SPShareByLinkHelper.CSLSupportsPasswordsFlightEnabled();
						if (sharingLinkKind == SharingLinkKind.AnonymousView || sharingLinkKind == SharingLinkKind.AnonymousEdit || sharingLinkKind == SharingLinkKind.Flexible || flag2)
						{
							sPShareSettings.Password = request.Settings.Password;
							sPShareSettings.UpdatePassword = request.Settings.UpdatePassword;
						}
						if (sharingLinkKind == SharingLinkKind.Flexible)
						{
							sPShareSettings.Group = null;
							using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
							{
								SPWeb firstUniqueRoleDefinitionWeb = objectSharingContext.Web.GetFirstUniqueRoleDefinitionWeb(bFetchMetaInfo: false);
								sPShareSettings.RoleDefinition = SPDocumentSharingManager.GetRoleDefinitionFromWeb(firstUniqueRoleDefinitionWeb, request.Settings.Role);
								if (sPShareSettings.RoleDefinition == null && request.Settings.Role == Role.Review)
								{
									SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(firstUniqueRoleDefinitionWeb);
									sPShareSettings.RoleDefinition = standardRoleDefinitions.EnsureReviewer();
								}
							}
							sPShareSettings.AllowAnonymousAccess = request.Settings.AllowAnonymousAccess;
							if (sPShareSettings.RoleDefinition == null)
							{
								ULS.SendTraceTag(21096583u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShareLink: Settings is missing or has incorrect role for Flexible share.");
								throw new NotSupportedException("Flexible shares must have a Role that aligns to a valid Role Definition in the web");
							}
							if (!SPKillSwitch.IsActivated(SupportInviteeRemovalKillSwitchId, "2/18/2018", "Sharing_SupportInviteeRemoval"))
							{
								List<Invitee> inviteesListFromPrincipalsList = GetInviteesListFromPrincipalsList(request.Settings.InviteesToRemove, listItem.Web);
								sPShareSettings.InviteesToRemove = inviteesListFromPrincipalsList;
							}
							sPShareSettings.RestrictShareMembership = request.Settings.RestrictShareMembership;
							if (sPShareSettings.RestrictShareMembership)
							{
								if (sharingLinkKind != SharingLinkKind.Flexible)
								{
									ULS.SendTraceTag(23634306u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShareLink: Only Flexible shares support RestrictShareMembership.");
									throw new NotSupportedException("Only Flexible shares can enforce access restrictions");
								}
								if (sPShareSettings.AllowAnonymousAccess)
								{
									ULS.SendTraceTag(23634307u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "ShareLink: AllowAnonymousAccess and RestrictShareMembership are not compatible with each other.");
									throw new NotSupportedException("AllowAnonymousAccess and RestrictShareMembership are not compatible with each other");
								}
								sPShareSettings.AllowExternalUserAccess = true;
							}
						}
					}
					sharingLinkInfo = objectSharingContext.ShareLink(sPShareSettings, resolvedEntities, request.CreateLink, flag, message);
					if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.New && flag)
					{
						val3.OperationName = NullableEnum.op_Implicit((Enum)IncomingQosEventOperation.NewShare_EmailSendTrue);
					}
					else if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.New && !flag)
					{
						val3.OperationName = NullableEnum.op_Implicit((Enum)IncomingQosEventOperation.NewShare_EmailSendFalse);
					}
					else if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.Update && flag)
					{
						val3.OperationName = NullableEnum.op_Implicit((Enum)IncomingQosEventOperation.UpdateShare_EmailSendTrue);
					}
					else if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.Update && !flag)
					{
						val3.OperationName = NullableEnum.op_Implicit((Enum)IncomingQosEventOperation.UpdateShare_EmailSendFalse);
					}
					else if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.Undefined && !flag)
					{
						val3.OperationName = NullableEnum.op_Implicit((Enum)IncomingQosEventOperation.UndefinedShare_EmailSendFalse);
					}
					else if (sharingLinkInfo.SharingLinkStatus == SharingLinkStatus.Undefined && flag)
					{
						val3.OperationName = NullableEnum.op_Implicit((Enum)IncomingQosEventOperation.UndefinedShare_EmailSendTrue);
					}
					((QosEventBase)val3).SetResult((QosErrorType)0, "", 0, (string)null);
					SPLogger.LogEvent(val3, SPLogLevel.Information, "ShareLink", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Sharing\\SPSecurableObjectExtensions.cs", 311);
					sPReliabilityMonitor.Success();
				}
				catch (InvalidOperationException ex)
				{
					ULS.SendTraceTag(21233943u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.ShareLink: Invalid Operation Exception  LinkKind: [{0}]. CreateLink: [{1}]. Exception: [{2}].", sharingLinkKind, request.CreateLink, ex);
					if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out var r))
					{
						switch (r)
						{
						case ShareByLinkFailureReason.ForceCheckoutEditLink:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233944u), "ForceCheckoutEditLink");
							break;
						case ShareByLinkFailureReason.Disabled:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233945u), "ShareByLink Disabled");
							break;
						case ShareByLinkFailureReason.NotSupportedByWOPI:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233946u), "NotSupportedByWOPI");
							break;
						case ShareByLinkFailureReason.ListItemNotFound:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233947u), ex);
							break;
						case ShareByLinkFailureReason.ListItemNotShareableByLink:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233948u), ex);
							break;
						case ShareByLinkFailureReason.ParentListIsPrivate:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233949u), "ParentListIsPrivate");
							break;
						case ShareByLinkFailureReason.DocLibIsCatalog:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233950u), "DocLibIsCatalog");
							break;
						case ShareByLinkFailureReason.IRMIsEnabled:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233951u), "IRMIsEnabled");
							break;
						case ShareByLinkFailureReason.ParentListIsNull:
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233952u), ex);
							break;
						case ShareByLinkFailureReason.RoledefinitionNotFound:
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233953u), ex);
							break;
						case ShareByLinkFailureReason.AnonymousEditLinkNotAllowedByTenant:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233954u), "AnonymousEditLinkNotAllowedByTenant");
							break;
						case ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233955u), "UserBlockedByWhoCanShareSettings");
							break;
						case ShareByLinkFailureReason.DocumentIsProtectedByDLP:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233984u), "DocumentIsProtectedByDLP");
							break;
						case ShareByLinkFailureReason.ExternalInviteeNotAllowed:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962944u), "ExternalInviteeIsNotAllowed");
							break;
						case ShareByLinkFailureReason.UserIsInBlockedSecurityGroupForODB:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36300758u), ex);
							break;
						default:
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233985u), ex);
							break;
						}
					}
					else if (ex.Data != null && ex.Data.Contains(ObjectSharingContext.ShareFailureKey))
					{
						switch (ex.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?)
						{
						case ObjectSharingContext.ShareFailure.ClaimNotAllowed:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845506u), ex);
							break;
						case ObjectSharingContext.ShareFailure.InvitationNotSent:
							if (ex.Data.Contains(ObjectSharingContext.ExpectedShareFailureKey) && (bool)ex.Data[ObjectSharingContext.ExpectedShareFailureKey])
							{
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21845507u), ex);
							}
							else
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845508u), ex);
							}
							break;
						case ObjectSharingContext.ShareFailure.SharingToBlockedDomain:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962945u), ex);
							break;
						case ObjectSharingContext.ShareFailure.SharingToInvalidEmail:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962946u), ex);
							break;
						case ObjectSharingContext.ShareFailure.SharingToUnresolvedEntity:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962947u), ex);
							break;
						case ObjectSharingContext.ShareFailure.SharingToBlockedUserOnODB:
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36300759u), ex);
							break;
						default:
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21845509u), ex);
							break;
						}
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233986u), ex);
					}
					SPShareByLinkImplementation.LogSharingExceptionToCil(val3, ex);
					throw;
				}
				catch (SPException ex2)
				{
					ULS.SendTraceTag(19170830u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.ShareLink: SPException while sharing a link. LinkKind: [{0}]. CreateLink: [{1}]. SPException: [{2}] [{3}].", sharingLinkKind, request.CreateLink, ex2.ErrorCode, ex2);
					switch (ex2.ErrorCode)
					{
					case -2130575136:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19170831u), "No resolved users");
						break;
					case -2130575132:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19170832u), "Share by link is not enabled.");
						break;
					case -2147023080:
					case -2130575282:
					case -2130575260:
					case -2130245277:
					case -2130239147:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233987u), ex2);
						break;
					case -2130575306:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21233988u), ex2);
						break;
					case -2147352566:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24993807u), ex2);
						break;
					case -2147024860:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24993808u), ex2);
						break;
					case -2130575131:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233989u), ex2);
						break;
					case -2146232060:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(21233990u), ex2);
						break;
					case -2147023556:
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36795354u), ex2);
						break;
					default:
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19170833u), ex2);
						break;
					}
					SPShareByLinkImplementation.LogSharingExceptionToCil(val3, ex2);
					throw;
				}
				catch (UnauthorizedAccessException ex3)
				{
					ULS.SendTraceTag(19170834u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.ShareLink: UnauthorizedAccessException while sharing a link. LinkKind: [{0}]. CreateLink: [{1}]. Exception: [{2}].", sharingLinkKind, request.CreateLink, ex3);
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19170835u), ex3);
					SPShareByLinkImplementation.LogSharingExceptionToCil(val3, ex3);
					throw;
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(19170836u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.ShareLink: Exception while sharing a link. LinkKind: [{0}]. CreateLink: [{1}]. Exception: [{2}].", sharingLinkKind, request.CreateLink, ex4);
					sPReliabilityMonitor.UnexpectedFailure(ex4);
					SPShareByLinkImplementation.LogSharingExceptionToCil(val3, ex4);
					throw;
				}
			}
			shareLinkResponse = new ShareLinkResponse();
			shareLinkResponse.SharingLinkInfo = sharingLinkInfo;
			SPShareByLinkHelper.LogPerfTimeToULS("End-ShareLink");
			return shareLinkResponse;
		}
		}
	}

	[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal static IEnumerable<EntityPermission> CheckPermissions(this SPListItem listItem, Recipient[] recipients)
	{
		List<RecipientInternal> list = new List<RecipientInternal>();
		foreach (Recipient recipient in recipients)
		{
			list.Add(new RecipientInternal(recipient));
		}
		List<SPUserPermissionResult> source = listItem.CheckPermissionsInternal(list.ToArray());
		return source.Select((SPUserPermissionResult x) => x.Permission);
	}

	internal static PickerEntity ResolveRecipient(this SPWeb spWeb, RecipientInternal recipient, ref SPUserPermissionResult entityPerm, out SPUser spUser)
	{
		spUser = null;
		PickerEntity pickerEntity = null;
		ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new ClientPeoplePickerQueryParameters();
		clientPeoplePickerQueryParameters.AllowEmailAddresses = false;
		clientPeoplePickerQueryParameters.AllowMultipleEntities = false;
		clientPeoplePickerQueryParameters.MaximumEntitySuggestions = 1;
		clientPeoplePickerQueryParameters.Web = spWeb;
		clientPeoplePickerQueryParameters.PrincipalSource = SPPrincipalSource.All;
		clientPeoplePickerQueryParameters.PrincipalType = SPPrincipalType.User | SPPrincipalType.SecurityGroup | SPPrincipalType.SharePointGroup;
		ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters2 = clientPeoplePickerQueryParameters;
		if (!string.IsNullOrEmpty(recipient.ObjectId))
		{
			clientPeoplePickerQueryParameters2.QueryString = recipient.ObjectId;
			pickerEntity = ClientPeoplePicker.ClientPeoplePickerResolveUser_Client(clientPeoplePickerQueryParameters2);
		}
		else if (!string.IsNullOrEmpty(recipient.Email))
		{
			clientPeoplePickerQueryParameters2.QueryString = recipient.Email;
		}
		else
		{
			clientPeoplePickerQueryParameters2.QueryString = recipient.Alias;
		}
		if (pickerEntity == null && !string.IsNullOrEmpty(clientPeoplePickerQueryParameters2.QueryString))
		{
			List<PickerEntity> list = ClientPeoplePicker.ClientPeoplePickerSearchUser_Client(clientPeoplePickerQueryParameters2);
			pickerEntity = ((list != null && list.Count > 0 && list[0].IsResolved) ? list[0] : null);
		}
		entityPerm.InputEntity = clientPeoplePickerQueryParameters2.QueryString;
		if (pickerEntity != null && !pickerEntity.EntityData.ContainsKey(PeopleEditor.PeopleInfo.SPGroupId))
		{
			spUser = spWeb.AllUsers.GetByLoginNoThrow(pickerEntity.Key);
		}
		return pickerEntity;
	}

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
			throw new InvalidOperationException($"Max recipients allowed is: {30.ToString()}");
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("recipientsCount", recipients.Length);
		Dictionary<string, object> properties = dictionary;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.CheckPermissions", TaggingUtilities.ReserveTag(20300737u), TaggingUtilities.ReserveTag(20300738u), TaggingUtilities.ReserveTag(20300739u), SPLogType.Engagement, properties);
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
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20300740u), "Missing StandardRoles", properties);
				throw new InvalidOperationException("Missing StandardRoles");
			}
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
			{
				Role role = DocumentInformation.MapToRole(listItem.EffectiveBasePermissions);
				foreach (RecipientInternal recipientInternal in recipients)
				{
					SPUserPermissionResult sPUserPermissionResult = new SPUserPermissionResult();
					sPUserPermissionResult.Role = Role.None;
					sPUserPermissionResult.HasAccess = false;
					sPUserPermissionResult.Provider = recipientInternal.Provider;
					SPUserPermissionResult entityPerm = sPUserPermissionResult;
					SPUser spUser = null;
					PickerEntity pickerEntity = listItem.Web.ResolveRecipient(recipientInternal, ref entityPerm, out spUser);
					if (pickerEntity != null)
					{
						entityPerm.ResolvedEntity = pickerEntity.Key;
						if (PeopleEditor.FIsEntityPendingGuestUser(pickerEntity) && pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email] != null)
						{
							continue;
						}
						if (spUser != null)
						{
							try
							{
								entityPerm.Role = DocumentInformation.MapToRole(listItem.GetUserEffectivePermissionsOptimized(spUser));
								entityPerm.User = spUser;
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(20300741u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.CheckPermissions: Exception while using GetUserEffectivePermissionsOptimized. Exception: [{0}]", ex);
							}
						}
						else
						{
							try
							{
								entityPerm.Role = DocumentInformation.MapToRole(listItem.GetUserEffectivePermissions(pickerEntity.Key));
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(20300742u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.CheckPermissions: Exception while using GetUserEffectivePermissions. Exception: [{0}]", ex2);
							}
						}
						if (entityPerm.Role != Role.None)
						{
							entityPerm.HasAccess = true;
						}
						if (role == Role.View || role == Role.LimitedView)
						{
							entityPerm.Role = Role.None;
						}
					}
					list.Add(entityPerm);
				}
			}
			sPReliabilityMonitor.Success();
		}
		catch (UnauthorizedAccessException ex3)
		{
			ULS.SendTraceTag(20300743u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.CheckPermissions: UnauthorizedAccessException while Checking Permissions. Exception: [{0}]", ex3);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20300744u), ex3);
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(20300745u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.CheckPermissions: Exception while Checking Permissions. Exception: [{0}]", ex4);
			sPReliabilityMonitor.UnexpectedFailure(ex4);
			throw;
		}
		return list;
	}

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
		Dictionary<string, object> properties = new Dictionary<string, object>();
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.GetSharingInformation", TaggingUtilities.ReserveTag(20572244u), TaggingUtilities.ReserveTag(20572245u), TaggingUtilities.ReserveTag(20572246u), SPLogType.Engagement, properties);
		SharingInformation sharingInformation;
		try
		{
			SPStandardRoleInformation standardRoleDefinitions;
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.FullMask))
			{
				standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(listItem.Web);
			}
			SharingAbilities abilitiesMatrix = null;
			UserSharingCapabilities usc = UserSharingCapabilities.None;
			SPObjectSharingInformation.GetCurrentUserSharingAbilites(listItem, out abilitiesMatrix, out usc);
			sharingInformation = new SharingInformation(listItem, usc, request.MaxPrincipalsToReturn);
			sharingInformation.CanUseSimplifiedRoles = standardRoleDefinitions.HasStandardRoles;
			sharingInformation.CurrentRole = DocumentInformation.MapToRole(listItem.EffectiveBasePermissions);
			sharingInformation.CanAddExternalPrincipal = (usc & UserSharingCapabilities.CanShareExternally) == UserSharingCapabilities.CanShareExternally;
			sharingInformation.CanAddInternalPrincipal = (usc & UserSharingCapabilities.CanShareInternally) == UserSharingCapabilities.CanShareInternally;
			sharingInformation.CanSendEmail = SPUtility.IsEmailServerSet(listItem.Web);
			if (listItem.Web.RequestAccessEnabled && listItem.ParentList.RequestAccessEnabled)
			{
				sharingInformation.CanRequestAccessForGrantAccess = true;
			}
			sharingInformation.SharingAbilities = abilitiesMatrix;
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
				ULS.SendTraceTag(20572247u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetSharingInformation: Failed to get listItem.Web.Site.SiteSubscription to get Tenant Settings");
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
			sharingInformation.DirectUrl = SPObjectSharingInformation.GetDirectUrl(listItem, bEncode: true);
			sharingInformation.WebUrl = SPHttpUtility.UrlPathEncodeEx(listItem.Web.Url, allowHashParameter: true);
			sharingInformation.ShareUiUrl = SPUtility.GetShareUiUrl(listItem);
			if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn())
			{
				sharingInformation.BlockPeoplePickerAndSharing = !SPPreventExternalUsersFromResharingUtility.CanUserShareSecurable(listItem);
			}
			if (!SPKillSwitch.IsActivated(IncludeSharingStatusKillSwitchId, "1/26/2018", "IncludeSharingStatusKillSwitch"))
			{
				sharingInformation.SharingStatus = SharingStatus.Shared;
				if (listItem.ParentList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
				{
					try
					{
						int num = Convert.ToInt32(listItem.GetValue("PrincipalCount", bThrowException: true));
						if (num < 1)
						{
							sharingInformation.SharingStatus = SharingStatus.Private;
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(35206303u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetSharingInformation: Exception while getting principalCount. Exception: [{0}]", ex);
						sharingInformation.SharingStatus = SharingStatus.Unavailable;
					}
				}
			}
			sPReliabilityMonitor.Success(properties);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(20572249u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetSharingInformation: Exception while getting SharingInformation. Exception: [{0}]", ex2);
			sPReliabilityMonitor.UnexpectedFailure(ex2);
			throw;
		}
		return sharingInformation;
	}

	internal static bool GetPermissionInfoData(SPListItem listItem, UserSharingCapabilities usc, Role currentRole, int maxPrincipalsToReturn, out PermissionCollection permissions)
	{
		bool result = true;
		permissions = new PermissionCollection();
		permissions.Principals = new List<PrincipalInfo>();
		permissions.Links = new List<LinkInfo>();
		permissions.SiteAdmins = new List<PrincipalInfo>();
		Hashtable hUsersNeedingInfo = new Hashtable();
		Hashtable hashtable = new Hashtable();
		SPSite siteAsSystem = null;
		SPWeb webAsSystem = null;
		bool flag = false;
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
		bool includeUsePSLChecksWhenGettingPermissionInfoDataKillSwitchActive = SPKillSwitch.IsActivated(IncludeUsePSLChecksWhenGettingPermissionInfoDataKillSwitchId, "11/30/2017", "Sharing_IncludeUsePSLChecksWhenGettingPermissionInfoData");
		Dictionary<string, object> properties = new Dictionary<string, object>();
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.GetPermissionInfoData", TaggingUtilities.ReserveTag(23208094u), TaggingUtilities.ReserveTag(23208095u), TaggingUtilities.ReserveTag(23208096u), SPLogType.Engagement, properties))
		{
			try
			{
				Role role = Role.None;
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.EnumeratePermissions))
				{
					SPRoleAssignmentCollection roleAssignments = listItem.RoleAssignments;
					foreach (SPRoleAssignment item2 in roleAssignments)
					{
						SPPrincipal member = item2.Member;
						if (member.IsHiddenInUI)
						{
							if (!SPShareByLinkHelper.GetLinkDetailsFromUserName(member.Name, out var sharedObjectId, out var _, out var _, out var isFormsLink))
							{
								continue;
							}
							if (sharedObjectId == listItem.UniqueId)
							{
								if (!isFormsLink)
								{
									flag = true;
								}
								else
								{
									ULS.SendTraceTag(23208097u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: Found forms link for List Item Id [{0}], but not including in results", sharedObjectId);
								}
							}
							else if (!list.Contains(sharedObjectId))
							{
								list.Add(sharedObjectId);
							}
							if (!sharingPrincipalIds.Contains(member.ID))
							{
								sharingPrincipalIds.Add(member.ID);
							}
							continue;
						}
						SPRoleDefinitionBindingCollection roleDefinitionBindings = item2.RoleDefinitionBindings;
						bool flag2 = false;
						bool flag3 = false;
						bool flag4 = false;
						bool flag5 = false;
						bool flag6 = false;
						foreach (SPRoleDefinition item3 in roleDefinitionBindings)
						{
							role = DocumentInformation.MapToRole(item3.BasePermissions);
							switch (role)
							{
							case Role.Owner:
								flag3 = true;
								flag2 = true;
								goto end_IL_02ac;
							case Role.Edit:
								flag4 = true;
								flag2 = true;
								break;
							case Role.View:
								flag5 = true;
								flag2 = true;
								break;
							case Role.Review:
								flag6 = true;
								flag2 = true;
								break;
							default:
								flag2 = true;
								break;
							case Role.None:
								break;
							}
							continue;
							end_IL_02ac:
							break;
						}
						if (flag3)
						{
							role = Role.Owner;
						}
						else if (flag4)
						{
							role = Role.Edit;
						}
						else if (flag6)
						{
							role = Role.Review;
						}
						else if (flag5)
						{
							role = Role.View;
						}
						if (flag2 && member.PrincipalType == SPPrincipalType.SharePointGroup)
						{
							SPGroup sPGroup = (SPGroup)member;
							if (SPSharingGroupProvider.GetSharingLinkDetailsFromSPGroupName(sPGroup.Name, out var sharedObjectId2, out var _, out var _))
							{
								if (sharedObjectId2 == listItem.UniqueId)
								{
									flag = true;
								}
								else if (!list.Contains(sharedObjectId2))
								{
									list.Add(sharedObjectId2);
								}
								if (!sharingPrincipalIds.Contains(sPGroup.ID))
								{
									sharingPrincipalIds.Add(sPGroup.ID);
								}
								continue;
							}
							PrincipalInfo principalInfo = new PrincipalInfo();
							principalInfo.Principal = new Principal(member);
							if (currentRole != Role.View)
							{
								principalInfo.Role = role;
							}
							permissions.Principals.Add(principalInfo);
							num2++;
							if (permissions.Principals.Count > maxPrincipalsToReturn || permissions.Principals.Count > 100)
							{
								break;
							}
						}
						else if (flag2 && (member.PrincipalType == SPPrincipalType.User || member.PrincipalType == SPPrincipalType.SecurityGroup))
						{
							PrincipalInfo principalInfo2 = new PrincipalInfo();
							Principal principal = new Principal(member);
							if (principal.PrincipalType == SPPrincipalType.User && !hUsersNeedingInfo.Contains(principal.Id))
							{
								hUsersNeedingInfo.Add(principal.Id, principal);
							}
							principalInfo2.Principal = principal;
							if (currentRole != Role.View)
							{
								principalInfo2.Role = role;
							}
							permissions.Principals.Add(principalInfo2);
							if (!hashtable.Contains(principal.Id))
							{
								hashtable.Add(principal.Id, principal.Id);
							}
							num2++;
							if (permissions.Principals.Count > maxPrincipalsToReturn || permissions.Principals.Count > 100)
							{
								break;
							}
						}
					}
					List<LinkInfo> links = new List<LinkInfo>();
					List<SPListItem> listItems = new List<SPListItem>();
					if (flag)
					{
						listItems.Add(listItem);
					}
					if (list.Count > 0)
					{
						SPQuery query = BuildCamlQueryItemsByUniqueId(listItem.ParentList, list);
						SPListItemCollection items = listItem.ParentList.GetItems(query);
						foreach (SPListItem item4 in items)
						{
							listItems.Add(item4);
						}
					}
					if (flag && !list.Contains(listItem.UniqueId))
					{
						list.Add(listItem.UniqueId);
					}
					num4 = listItems.Count;
					num = sharingPrincipalIds.Count;
					if (listItems.Count > 0)
					{
						List<ISPShareableByLinkObject> sharedObjects = new List<ISPShareableByLinkObject>();
						foreach (SPListItem item5 in listItems)
						{
							sharedObjects.Add(SPShareByLinkHelper.GetISPShareableByLinkObject(item5));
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
							SPSharingManager sPSharingManager = (SPSharingManager.IsDeepReferenceStorageManagerKillswitchActive() ? null : new SPSharingManager(webAsSystem));
							SPShareCollection sPShareCollection = ((sPSharingManager == null) ? SPSharingManager.OldGetSharesBySharedObjectsAndSharingPrincipalIds(webAsSystem, sharedObjects, sharingPrincipalIds, null, 0, SPShareCollectionQuerySettings.ActiveShares) : sPSharingManager.GetSharesBySharedObjectsAndSharingPrincipalIds(sharedObjects, sharingPrincipalIds, null, 0, SPShareCollectionQuerySettings.ActiveShares));
							numberOfLinksFound = sPShareCollection.Count;
							foreach (SPListItem item6 in listItems)
							{
								Guid sharedObjectId3 = item6.UniqueId;
								if (links.Count > 30)
								{
									break;
								}
								SharingAbilities abilitiesMatrix = null;
								UserSharingCapabilities usc2 = usc;
								if (sharedObjectId3 != listItem.UniqueId)
								{
									try
									{
										SPObjectSharingInformation.GetCurrentUserSharingAbilites(item6, out abilitiesMatrix, out usc2);
									}
									catch (Exception ex2)
									{
										ULS.SendTraceTag(23208098u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: Exception while getting inherited List Item Id [{0}]. Exception: [{1}]", sharedObjectId3, ex2);
										continue;
									}
								}
								if ((usc2 & UserSharingCapabilities.CanUseReadonlyLink) == UserSharingCapabilities.CanUseReadonlyLink || (usc2 & UserSharingCapabilities.CanUseReadWriteLink) == UserSharingCapabilities.CanUseReadWriteLink || (usc2 & UserSharingCapabilities.CanUseOrganizationReadonlyLink) == UserSharingCapabilities.CanUseOrganizationReadonlyLink || (usc2 & UserSharingCapabilities.CanUseOrganizationReadWriteLink) == UserSharingCapabilities.CanUseOrganizationReadWriteLink || (!includeUsePSLChecksWhenGettingPermissionInfoDataKillSwitchActive && ((usc2 & UserSharingCapabilities.CanUsePeopleSharingReadonlyLink) == UserSharingCapabilities.CanUsePeopleSharingReadonlyLink || (usc2 & UserSharingCapabilities.CanUsePeopleSharingReadWriteLink) == UserSharingCapabilities.CanUsePeopleSharingReadWriteLink)))
								{
									IEnumerable<SPShare> enumerable = sPShareCollection.Where((SPShare share) => share.ShareableObjectUniqueId == sharedObjectId3);
									foreach (SPShare item7 in enumerable)
									{
										bool isReadWrite2 = false;
										bool canUseLink2 = false;
										bool canManageLink2 = false;
										bool allowsAnonymous = false;
										bool isPeopleSharingLink = false;
										GetLinkDerivedInfo(item7, usc2, out isReadWrite2, out allowsAnonymous, out isPeopleSharingLink, out canUseLink2, out canManageLink2);
										if (!includeUsePSLChecksWhenGettingPermissionInfoDataKillSwitchActive)
										{
											ULS.SendTraceTag(25973589u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: SharedObjectId:{0} ShareId:{1} isReadWrite:{2} allowsAnonymous:{3} isPeopleSharingLink:{4} canUseLink:{5} canManageLink:{6} usc:{7}", sharedObjectId3, item7.Id, isReadWrite2, allowsAnonymous, isPeopleSharingLink, canUseLink2, canManageLink2, usc2);
										}
										if (canUseLink2)
										{
											SPGroup byIDNoThrow = roleAssignments.Groups.GetByIDNoThrow(item7.SharingGroupId);
											if (byIDNoThrow != null)
											{
												SharingLinkInfo sharingLinkInfoFromSPShare = SPSharingManager.GetSharingLinkInfoFromSPShare(item7, populateUrl: true, canManageLink2);
												List<Principal> list2 = null;
												if (canManageLink2)
												{
													list2 = new List<Principal>();
													ULS.SendTraceTag(23208099u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: Elevated permissions to get members in Link's SPGroup.");
													SPGroup byName = webAsSystem.SiteGroups.GetByName(byIDNoThrow.Name);
													bool flag7 = false;
													foreach (SPUser user in byName.Users)
													{
														if (!user.IsHiddenInUI)
														{
															Principal principal4 = new Principal(user);
															if (principal4.PrincipalType == SPPrincipalType.User && !hUsersNeedingInfo.Contains(principal4.Id))
															{
																hUsersNeedingInfo.Add(principal4.Id, principal4);
															}
															list2.Add(principal4);
															if (list2.Count > 30)
															{
																flag7 = true;
																break;
															}
														}
													}
													if (flag7)
													{
														ULS.SendTraceTag(23208128u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: returning only {0} of {1} members for SPGroup {2}", list2.Count, byIDNoThrow.Users.Count, byIDNoThrow.Name);
													}
												}
												LinkInfo linkInfo2 = new LinkInfo
												{
													SharedObjectId = sharedObjectId3,
													IsInherited = (sharedObjectId3 != listItem.UniqueId),
													LinkDetails = sharingLinkInfoFromSPShare,
													LinkMembers = list2
												};
												if (!linkInfo2.IsInherited)
												{
													supportedLinkKinds.Remove(item7.ShareKind);
												}
												links.Add(linkInfo2);
												if (links.Count > 30)
												{
													break;
												}
											}
										}
									}
								}
								else
								{
									ULS.SendTraceTag(23372035u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSecurableObjectExtensions.GetPermissionInfoData: User has insufficient access for the links on the object. ObjectId: {0} UserCapabilities: {1}", sharedObjectId3, usc.ToString());
								}
							}
						});
					}
					permissions.Links = links;
					foreach (SharingLinkKind item8 in supportedLinkKinds)
					{
						bool isReadWrite;
						bool canUseLink;
						bool canManageLink;
						if (SPKillSwitch.IsActivated(RemoveShareTypeFromChecksKillSwitchId, "2/21/2018", "Sharing_RemoveShareTypeFromChecks"))
						{
							GetLinkDerivedInfo(item8, usc, out var _, out isReadWrite, out canUseLink, out canManageLink);
						}
						else
						{
							GetLinkDerivedInfo(item8, usc, out isReadWrite, out canUseLink, out canManageLink);
						}
						if (canManageLink)
						{
							LinkInfo linkInfo = new LinkInfo();
							linkInfo.IsInherited = false;
							linkInfo.LinkDetails = new SharingLinkInfo(item8, null, null, isActive: false);
							linkInfo.LinkMembers = new List<Principal>();
							permissions.Links.Add(linkInfo);
						}
					}
					SPUser currentUser = listItem.Web.CurrentUser;
					if (currentUser != null && currentUser.IsSiteAuditor)
					{
						SPUserCollection siteAdministrators = listItem.Web.SiteAdministrators;
						if (siteAdministrators.Count > 0)
						{
							foreach (SPUser item9 in siteAdministrators)
							{
								PrincipalInfo principalInfo3 = new PrincipalInfo();
								principalInfo3.Role = Role.Owner;
								Principal principal2 = new Principal(item9);
								if (principal2.PrincipalType == SPPrincipalType.User && !hUsersNeedingInfo.Contains(principal2.Id))
								{
									hUsersNeedingInfo.Add(principal2.Id, principal2);
								}
								principalInfo3.Principal = principal2;
								permissions.SiteAdmins.Add(principalInfo3);
							}
						}
					}
					else if (listItem.Web.WebTemplateId == 21)
					{
						PrincipalInfo principalInfo4 = new PrincipalInfo();
						Principal principal3 = new Principal(listItem.Web.Site.GetOwner(bNoAdminCheck: true));
						if (!hashtable.Contains(principal3.Id))
						{
							if (!hUsersNeedingInfo.Contains(principal3.Id))
							{
								hUsersNeedingInfo.Add(principal3.Id, principal3);
							}
							principalInfo4.Role = Role.Owner;
							principalInfo4.Principal = principal3;
							permissions.Principals.Add(principalInfo4);
						}
						else
						{
							principalInfo4 = permissions.Principals.Find((PrincipalInfo x) => x.Principal.Id == principal3.Id);
							principalInfo4.Role = Role.Owner;
						}
					}
					SPList sPList = null;
					if (listItem.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo))
					{
						sPList = listItem.Web.SiteUserInfoList;
					}
					if (sPList != null)
					{
						ULS.SendTraceTag(21104078u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSecurableObjectExtensions::GetPermissionInfoData: Attempting to UpdatePrincipalsWithUserInfoData");
						UpdatePrincipalsWithUserInfoData(sPList, ref hUsersNeedingInfo, ref permissions);
					}
					result = true;
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("numberofRoleAssignments", roleAssignments.Count);
					dictionary.Add("numberOfSharingPrincipalsFound", num);
					dictionary.Add("numberofObjectsQueriedForShares", num4);
					dictionary.Add("numberofSharingLinksFound", numberOfLinksFound);
					dictionary.Add("numberofSharingLinksReturned", permissions.Links.Count);
					dictionary.Add("numberofPrincipalsReturned", permissions.Principals.Count);
					dictionary.Add("numberOfUsersReturned", num2);
					dictionary.Add("numberOfSPGroupsReturned", num3);
					dictionary.Add("currentRole", currentRole);
					Dictionary<string, object> properties2 = dictionary;
					sPReliabilityMonitor.Success(properties2);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20572252u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetPermissionInfoData: Exception while getting GetPermissionInfoData. Exception: [{0}]", ex);
				result = false;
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
		return result;
	}

	internal static bool GetSharedWithMeUsers(SPListItem listItem, out List<SPPrincipal> outPrincipals)
	{
		bool result = true;
		Dictionary<int, SPPrincipal> PrincipalsDict = new Dictionary<int, SPPrincipal>();
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.GetSharedWithMeUsers", TaggingUtilities.ReserveTag(23627466u), TaggingUtilities.ReserveTag(23627467u), TaggingUtilities.ReserveTag(23627468u), SPComponentId.Sharing, SPFeatureId.Sharing_SharedWithMe, SPOperationId.Sharing_SharedWithMe_GetSharedWithMeUsers))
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
						foreach (SPRoleAssignment item in roleAssignments)
						{
							SPPrincipal member = item.Member;
							SPRoleDefinitionBindingCollection roleDefinitionBindings = item.RoleDefinitionBindings;
							bool flag = false;
							foreach (SPRoleDefinition item2 in roleDefinitionBindings)
							{
								curPrinRole = DocumentInformation.MapToRole(item2.BasePermissions);
								if (curPrinRole != Role.None)
								{
									flag = true;
								}
							}
							if (flag && !PrincipalsDict.ContainsKey(member.ID))
							{
								bool flag2 = false;
								if (member.PrincipalType == SPPrincipalType.SharePointGroup)
								{
									SPGroup sPGroup = (SPGroup)member;
									if (SPSharingGroupProvider.GetSharingLinkDetailsFromSPGroupName(sPGroup.Name, out var _, out var _, out var _))
									{
										SPGroup byName = webAsSystem.SiteGroups.GetByName(sPGroup.Name);
										flag2 = true;
										foreach (SPPrincipal user in byName.Users)
										{
											if (RelevantPrincipal(user) && !PrincipalsDict.ContainsKey(user.ID))
											{
												PrincipalsDict[user.ID] = user;
											}
											if (PrincipalsDict.Count > MaxUsersCount)
											{
												break;
											}
										}
									}
								}
								if (!flag2 && RelevantPrincipal(member))
								{
									PrincipalsDict[member.ID] = member;
								}
								if (PrincipalsDict.Count > MaxUsersCount)
								{
									break;
								}
							}
						}
					});
				}
				result = true;
				sPReliabilityMonitor.Success();
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23627469u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetSharedWithMeUsers: Exception while getting GetSharedWithMeUsers. Exception: [{0}]", ex);
				result = false;
			}
			finally
			{
				listItem.Web.AllowUnsafeUpdates = allowUnsafeUpdates;
			}
		}
		outPrincipals = PrincipalsDict.Values.ToList();
		return result;
	}

	private static bool RelevantPrincipal(SPPrincipal principal)
	{
		if (principal is SPUser { IsConfidential: false, IsHidden: false } sPUser)
		{
			if (sPUser.IsSiteAdmin)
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

	private static List<Invitee> GetInviteesListFromPrincipalsList(List<Principal> sharingPrincipals, SPWeb web)
	{
		if (sharingPrincipals == null)
		{
			return null;
		}
		List<Invitee> list = new List<Invitee>();
		foreach (Principal sharingPrincipal in sharingPrincipals)
		{
			Invitee invitee = null;
			if (sharingPrincipal.PrincipalType == SPPrincipalType.User || sharingPrincipal.PrincipalType == SPPrincipalType.SecurityGroup)
			{
				SPUser sPUser = web.SiteUsers.GetByLoginNoThrow(sharingPrincipal.LoginName);
				if (sPUser == null && sharingPrincipal.Id != 0 && sharingPrincipal.Id != -1)
				{
					sPUser = web.SiteUsers.GetByIDNoThrow(sharingPrincipal.Id);
				}
				if (sPUser != null)
				{
					if (sPUser.IsEmailAuthenticationGuestUser)
					{
						EmailInvitee emailInvitee = new EmailInvitee();
						emailInvitee.EmailAddress = sPUser.Email.Trim().ToUpperInvariant();
						invitee = emailInvitee;
					}
					else if (sPUser.IsDomainGroup)
					{
						GroupInvitee groupInvitee = new GroupInvitee();
						groupInvitee.PrincipalId = sPUser.ID;
						invitee = groupInvitee;
					}
					else
					{
						UserInvitee userInvitee = new UserInvitee();
						userInvitee.PrincipalId = sPUser.ID;
						userInvitee.IsShareByEmailGuest = sPUser.IsShareByEmailGuestUser;
						invitee = userInvitee;
					}
				}
				else if ((sharingPrincipal.Id == 0 || sharingPrincipal.Id == -1) && sharingPrincipal.IsExternal)
				{
					EmailInvitee emailInvitee2 = new EmailInvitee();
					emailInvitee2.EmailAddress = sharingPrincipal.Email.Trim().ToUpperInvariant();
					invitee = emailInvitee2;
				}
				else if (sharingPrincipal.PrincipalType == SPPrincipalType.SecurityGroup)
				{
					GroupInvitee groupInvitee2 = new GroupInvitee();
					groupInvitee2.PrincipalId = sharingPrincipal.Id;
					invitee = groupInvitee2;
				}
				else
				{
					UserInvitee userInvitee2 = new UserInvitee();
					userInvitee2.PrincipalId = sharingPrincipal.Id;
					userInvitee2.IsShareByEmailGuest = sharingPrincipal.IsExternal;
					invitee = userInvitee2;
				}
			}
			else if (sharingPrincipal.IsExternal)
			{
				EmailInvitee emailInvitee3 = new EmailInvitee();
				emailInvitee3.EmailAddress = sharingPrincipal.Email.Trim().ToUpperInvariant();
				invitee = emailInvitee3;
			}
			else
			{
				ULS.SendTraceTag(36274651u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSecurableObjectExtensions.GetInviteesListFromPrincipalsList: Principal is in unexpected state.");
			}
			if (invitee != null)
			{
				list.Add(invitee);
			}
		}
		return list;
	}

	private static void UpdatePrincipalsWithUserInfoData(SPList userInfoList, ref Hashtable hUsersNeedingInfo, ref PermissionCollection permissionCollection)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (DictionaryEntry item in hUsersNeedingInfo)
		{
			if (num < 60)
			{
				stringBuilder.Append($"<Value Type='Counter'>{item.Key.ToString()}</Value>");
				num++;
				continue;
			}
			list.Add(stringBuilder.ToString());
			stringBuilder.Clear();
			stringBuilder.Append($"<Value Type='Counter'>{item.Key.ToString()}</Value>");
			num = 1;
		}
		if (!string.IsNullOrEmpty(stringBuilder.ToString()))
		{
			list.Add(stringBuilder.ToString());
		}
		foreach (string item2 in list)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("<OrderBy Override='TRUE'><FieldRef Name='ID'/></OrderBy><Where><In><FieldRef Name='ID'/><Values>");
			stringBuilder2.Append(item2);
			stringBuilder2.Append("</Values></In></Where>");
			SPQuery sPQuery = new SPQuery();
			sPQuery.Query = stringBuilder2.ToString();
			sPQuery.ViewFields = "<FieldRef Name='ID'/><FieldRef Name='JobTitle'/>";
			sPQuery.ViewFieldsOnly = true;
			sPQuery.RowLimit = 60u;
			SPListItemCollection items = userInfoList.GetItems(sPQuery);
			foreach (SPListItem item3 in items)
			{
				Principal principal = (Principal)hUsersNeedingInfo[item3.ID];
				principal.JobTitle = (string)item3["JobTitle"];
			}
		}
		foreach (PrincipalInfo principal5 in permissionCollection.Principals)
		{
			if (principal5.Principal.PrincipalType == SPPrincipalType.User)
			{
				Principal principal2 = (Principal)hUsersNeedingInfo[principal5.Principal.Id];
				principal5.Principal.JobTitle = principal2.JobTitle;
			}
		}
		foreach (PrincipalInfo siteAdmin in permissionCollection.SiteAdmins)
		{
			if (siteAdmin.Principal.PrincipalType == SPPrincipalType.User)
			{
				Principal principal3 = (Principal)hUsersNeedingInfo[siteAdmin.Principal.Id];
				siteAdmin.Principal.JobTitle = principal3.JobTitle;
			}
		}
		foreach (LinkInfo link in permissionCollection.Links)
		{
			foreach (Principal linkMember in link.LinkMembers)
			{
				if (linkMember.PrincipalType == SPPrincipalType.User)
				{
					Principal principal4 = (Principal)hUsersNeedingInfo[linkMember.Id];
					linkMember.JobTitle = principal4.JobTitle;
				}
			}
		}
	}

	private static void GetLinkDerivedInfo(SharingLinkKind kind, UserSharingCapabilities usc, out bool isReadWrite, out bool canUseLink, out bool canManageLink)
	{
		isReadWrite = false;
		canUseLink = false;
		canManageLink = false;
		switch (kind)
		{
		case SharingLinkKind.AnonymousEdit:
			isReadWrite = true;
			canUseLink = (usc & UserSharingCapabilities.CanUseReadWriteLink) == UserSharingCapabilities.CanUseReadWriteLink;
			canManageLink = (usc & UserSharingCapabilities.CanManageReadWriteLink) == UserSharingCapabilities.CanManageReadWriteLink;
			break;
		case SharingLinkKind.AnonymousView:
			isReadWrite = false;
			canUseLink = (usc & UserSharingCapabilities.CanUseReadonlyLink) == UserSharingCapabilities.CanUseReadonlyLink;
			canManageLink = (usc & UserSharingCapabilities.CanManageReadonlyLink) == UserSharingCapabilities.CanManageReadonlyLink;
			break;
		case SharingLinkKind.OrganizationEdit:
			isReadWrite = true;
			canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadWriteLink) == UserSharingCapabilities.CanUseOrganizationReadWriteLink;
			canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadWriteLink) == UserSharingCapabilities.CanManageOrganizationReadWriteLink;
			break;
		case SharingLinkKind.OrganizationView:
			isReadWrite = false;
			canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadonlyLink) == UserSharingCapabilities.CanUseOrganizationReadonlyLink;
			canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadonlyLink) == UserSharingCapabilities.CanManageOrganizationReadonlyLink;
			break;
		default:
			ULS.SendTraceTag(36283268u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Unsupported SharingLinkKind = [{0}].", kind);
			break;
		}
	}

	private static void GetLinkDerivedInfo(SharingLinkKind kind, UserSharingCapabilities usc, out SPShareByLinkHelper.SharingType sharingType, out bool isReadWrite, out bool canUseLink, out bool canManageLink)
	{
		sharingType = SPShareByLinkHelper.SharingType.Default;
		isReadWrite = false;
		canUseLink = false;
		canManageLink = false;
		switch (kind)
		{
		case SharingLinkKind.AnonymousEdit:
			sharingType = SPShareByLinkHelper.SharingType.Default;
			isReadWrite = true;
			canUseLink = (usc & UserSharingCapabilities.CanUseReadWriteLink) == UserSharingCapabilities.CanUseReadWriteLink;
			canManageLink = (usc & UserSharingCapabilities.CanManageReadWriteLink) == UserSharingCapabilities.CanManageReadWriteLink;
			break;
		case SharingLinkKind.AnonymousView:
			sharingType = SPShareByLinkHelper.SharingType.Default;
			isReadWrite = false;
			canUseLink = (usc & UserSharingCapabilities.CanUseReadonlyLink) == UserSharingCapabilities.CanUseReadonlyLink;
			canManageLink = (usc & UserSharingCapabilities.CanManageReadonlyLink) == UserSharingCapabilities.CanManageReadonlyLink;
			break;
		case SharingLinkKind.OrganizationEdit:
			sharingType = SPShareByLinkHelper.SharingType.Organization;
			isReadWrite = true;
			canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadWriteLink) == UserSharingCapabilities.CanUseOrganizationReadWriteLink;
			canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadWriteLink) == UserSharingCapabilities.CanManageOrganizationReadWriteLink;
			break;
		case SharingLinkKind.OrganizationView:
			sharingType = SPShareByLinkHelper.SharingType.Organization;
			isReadWrite = false;
			canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadonlyLink) == UserSharingCapabilities.CanUseOrganizationReadonlyLink;
			canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadonlyLink) == UserSharingCapabilities.CanManageOrganizationReadonlyLink;
			break;
		default:
			ULS.SendTraceTag(20572253u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Unsupported SharingLinkKind = [{0}].", kind);
			break;
		}
	}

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
			}
			else if (allowsAnonymous)
			{
				canUseLink = (usc & UserSharingCapabilities.CanUseReadWriteLink) == UserSharingCapabilities.CanUseReadWriteLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageReadWriteLink) == UserSharingCapabilities.CanManageReadWriteLink;
			}
			else
			{
				canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadWriteLink) == UserSharingCapabilities.CanUseOrganizationReadWriteLink;
				canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadWriteLink) == UserSharingCapabilities.CanManageOrganizationReadWriteLink;
			}
		}
		else if (isPeopleSharingLink)
		{
			canUseLink = (usc & UserSharingCapabilities.CanUsePeopleSharingReadonlyLink) == UserSharingCapabilities.CanUsePeopleSharingReadonlyLink;
			canManageLink = (usc & UserSharingCapabilities.CanManagePeopleSharingReadonlyLink) == UserSharingCapabilities.CanManagePeopleSharingReadonlyLink;
		}
		else if (allowsAnonymous)
		{
			canUseLink = (usc & UserSharingCapabilities.CanUseReadonlyLink) == UserSharingCapabilities.CanUseReadonlyLink;
			canManageLink = (usc & UserSharingCapabilities.CanManageReadonlyLink) == UserSharingCapabilities.CanManageReadonlyLink;
		}
		else
		{
			canUseLink = (usc & UserSharingCapabilities.CanUseOrganizationReadonlyLink) == UserSharingCapabilities.CanUseOrganizationReadonlyLink;
			canManageLink = (usc & UserSharingCapabilities.CanManageOrganizationReadonlyLink) == UserSharingCapabilities.CanManageOrganizationReadonlyLink;
		}
	}

	private static SPQuery BuildCamlQueryItemsByUniqueId(SPList spList, List<Guid> itemUniqueIds)
	{
		SPQuery sPQuery = new SPQuery();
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
			foreach (Guid itemUniqueId in itemUniqueIds)
			{
				xmlWriter.WriteStartElement("Value");
				xmlWriter.WriteAttributeString("Type", "Text");
				xmlWriter.WriteValue(itemUniqueId.ToString());
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
		}
		sPQuery.Query = stringBuilder.ToString();
		sPQuery.ProjectedFields = "<Field Name=\"Author_x005f_Name\" Type=\"Lookup\" FieldRef=\"Author\" ShowField=\"Name\" /><Field Name=\"Author_x005f_Title\" Type=\"Lookup\" FieldRef=\"Author\" ShowField=\"Title\" /><Field Name=\"Editor_x005f_Name\" Type=\"Lookup\" FieldRef=\"Editor\" ShowField=\"Name\" /><Field Name=\"Editor_x005f_Title\" Type=\"Lookup\" FieldRef=\"Editor\" ShowField=\"Title\" />";
		sPQuery.ViewFieldsOnly = true;
		sPQuery.ViewFields = GetViewFields();
		sPQuery.Folder = spList.RootFolder;
		return sPQuery;
	}

	private static string GetViewFields()
	{
		string[] array = new string[22]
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
			string[] array2 = array;
			foreach (string value in array2)
			{
				xmlWriter.WriteStartElement("FieldRef");
				xmlWriter.WriteAttributeString("Name", value);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.Flush();
		}
		return stringBuilder.ToString();
	}

	[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal static SharingResult ShareObject(this SPListItem item, string peoplePickerInput, string roleValue, int groupId, bool propagateAcl, bool sendEmail, bool includeAnonymousLinkInEmail, string emailSubject, string emailBody, bool useSimplifiedRoles)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("role", roleValue);
		dictionary.Add("propagateAcl", propagateAcl);
		dictionary.Add("sendEmail", sendEmail);
		dictionary.Add("includeAnonymousLinkInEmail", includeAnonymousLinkInEmail);
		Dictionary<string, object> properties = dictionary;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.ShareObject", TaggingUtilities.ReserveTag(20489856u), TaggingUtilities.ReserveTag(20489857u), TaggingUtilities.ReserveTag(20489858u), SPLogType.Engagement, properties);
		SharingResult sharingResult = null;
		try
		{
			using ObjectSharingContext objectSharingContext = new ObjectSharingContext(item, retrieveSharingInformation: false, useSimplifiedRoles);
			sharingResult = SPWeb.ShareObjectInternal(objectSharingContext, peoplePickerInput, roleValue, groupId, propagateAcl, sendEmail, includeAnonymousLinkInEmail, emailSubject, emailBody);
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
			dictionary2.Add("shareMode", sharingResult.ShareMode);
			dictionary2.Add("objectType", objectSharingContext.UIMode);
			dictionary2.Add("numberOfExternalUsers", sharingResult.NumberOfExternalUsers);
			dictionary2.Add("numberOfGroups", sharingResult.NumberOfGroups);
			dictionary2.Add("numberOfUsers", sharingResult.NumberOfUsers);
			dictionary2.Add("webTemplate", (objectSharingContext.Web != null) ? objectSharingContext.Web.WebTemplateId : (-1));
			Dictionary<string, object> properties2 = dictionary2;
			sPReliabilityMonitor.Success(properties2);
		}
		catch (SPQueryThrottledException ex)
		{
			sharingResult = new SharingResult(ex.Message, SharingOperationStatusCode.UnknowError);
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489859u), ex);
		}
		catch (SPException ex2)
		{
			if (sharingResult == null)
			{
				sharingResult = new SharingResult();
			}
			sharingResult.ErrorMessage = ex2.Message;
			switch (ex2.ErrorCode)
			{
			case -2130575136:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489860u), "SPSecurableObjectExtensions.ShareObject: No resolved users");
				sharingResult.StatusCode = SharingOperationStatusCode.NoResolvedUsers;
				break;
			case -2130575276:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24957710u), "Securable.ShareObject: User does not exist");
				sharingResult.StatusCode = SharingOperationStatusCode.UserDoesNotExist;
				break;
			case -2130575137:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489861u), "SPSecurableObjectExtensions.ShareObject: Insufficient permissions.");
				sharingResult.StatusCode = SharingOperationStatusCode.AccessDenied;
				break;
			case -2130575133:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489862u), "SPSecurableObjectExtensions.ShareObject: Email body too long.");
				sharingResult.StatusCode = SharingOperationStatusCode.EmailBodyTooLong;
				break;
			case -2147023556:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489863u), ex2);
				sharingResult.StatusCode = SharingOperationStatusCode.ListUniqueScopesExceeded;
				break;
			case -2130575132:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489864u), ex2, properties);
				sharingResult.StatusCode = SharingOperationStatusCode.CapabilityDisabled;
				break;
			case -2130575252:
			case -2130575251:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489865u), ex2);
				sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
				break;
			case -2147024684:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20992847u), ex2);
				sharingResult.StatusCode = SharingOperationStatusCode.CapabilityDisabled;
				break;
			case -2147023080:
			case -2130575282:
			case -2130575260:
			case -2130245277:
			case -2130239147:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24164579u), ex2);
				sharingResult.StatusCode = SharingOperationStatusCode.QuotaExceeded;
				break;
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
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24166400u), ex2);
				sharingResult.StatusCode = SharingOperationStatusCode.InvalidValue;
				break;
			case -2147352566:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25798666u), ex2);
				sharingResult.StatusCode = SharingOperationStatusCode.TooManyChildItemsWithUniqueScopes;
				sharingResult.ErrorMessage = SPSharingUtility.GetResourceString("aclinv_ErrorMsg_TooManySubscopes");
				break;
			default:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489866u), ex2);
				sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
				break;
			}
		}
		catch (NotSupportedException ex3)
		{
			sharingResult = new SharingResult(ex3.Message, SharingOperationStatusCode.ObjectNotSupported);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489867u), ex3);
		}
		catch (InvalidOperationException ex4)
		{
			if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex4, out var r))
			{
				switch (r)
				{
				case ShareByLinkFailureReason.ForceCheckoutEditLink:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738071u), "ForceCheckoutEditLink");
					break;
				case ShareByLinkFailureReason.Disabled:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738072u), "ShareByLink Disabled");
					break;
				case ShareByLinkFailureReason.NotSupportedByWOPI:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738073u), "NotSupportedByWOPI");
					break;
				case ShareByLinkFailureReason.ListItemNotFound:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738074u), ex4);
					break;
				case ShareByLinkFailureReason.ListItemNotShareableByLink:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738075u), ex4);
					break;
				case ShareByLinkFailureReason.ParentListIsPrivate:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738076u), "ParentListIsPrivate");
					break;
				case ShareByLinkFailureReason.DocLibIsCatalog:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738077u), "DocLibIsCatalog");
					break;
				case ShareByLinkFailureReason.IRMIsEnabled:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738078u), "IRMIsEnabled");
					break;
				case ShareByLinkFailureReason.ParentListIsNull:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738079u), ex4);
					break;
				case ShareByLinkFailureReason.RoledefinitionNotFound:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738080u), ex4);
					break;
				case ShareByLinkFailureReason.AnonymousEditLinkNotAllowedByTenant:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738081u), "AnonymousEditLinkNotAllowedByTenant");
					break;
				case ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738082u), "UserBlockedByWhoCanShareSettings");
					break;
				case ShareByLinkFailureReason.DocumentIsProtectedByDLP:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(23738083u), "DocumentIsProtectedByDLP");
					break;
				default:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(23738112u), ex4);
					break;
				}
			}
			else if (ex4.Data != null && ex4.Data.Contains(ObjectSharingContext.ShareFailureKey))
			{
				switch (ex4.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?)
				{
				case ObjectSharingContext.ShareFailure.ClaimNotAllowed:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21528674u), ex4);
					break;
				case ObjectSharingContext.ShareFailure.SharingAnonymousLink:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22902610u), ex4);
					break;
				case ObjectSharingContext.ShareFailure.InvitationNotSent:
					if (ex4.Data.Contains(ObjectSharingContext.ExpectedShareFailureKey) && (bool)ex4.Data[ObjectSharingContext.ExpectedShareFailureKey])
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20992848u), ex4);
					}
					else
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489868u), ex4);
					}
					break;
				case ObjectSharingContext.ShareFailure.SharingToBlockedDomain:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962948u), ex4);
					break;
				case ObjectSharingContext.ShareFailure.SharingToInvalidEmail:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962949u), ex4);
					break;
				case ObjectSharingContext.ShareFailure.SharingToUnresolvedEntity:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24962950u), ex4);
					break;
				case ObjectSharingContext.ShareFailure.SharingToBlockedUserOnODB:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36300760u), ex4);
					break;
				case ObjectSharingContext.ShareFailure.InvalidPermissionLevel:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(36508176u), ex4, properties);
					break;
				default:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489869u), ex4);
					break;
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489870u), ex4);
			}
			sharingResult = new SharingResult(ex4.Message, SharingOperationStatusCode.UnknowError);
		}
		catch (UnauthorizedAccessException ex5)
		{
			sharingResult = new SharingResult(ex5.Message, SharingOperationStatusCode.AccessDenied);
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489871u), ex5);
		}
		catch (Exception ex6)
		{
			if (sharingResult == null)
			{
				sharingResult = new SharingResult();
			}
			sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
			sharingResult.ErrorMessage = ex6.Message;
			sPReliabilityMonitor.UnexpectedFailure(ex6);
		}
		return sharingResult;
	}

	[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal static SharingResult ForwardObjectLink(this SPListItem item, string peoplePickerInput, string emailSubject, string emailBody)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.ForwardObjectLink", TaggingUtilities.ReserveTag(22684489u), TaggingUtilities.ReserveTag(22684490u), TaggingUtilities.ReserveTag(22684491u));
		SharingResult sharingResult = null;
		try
		{
			using ObjectSharingContext objectSharingContext = new ObjectSharingContext(item, retrieveSharingInformation: false, useSimplifiedRoles: false);
			sharingResult = SPWeb.ForwardObjectLinkInternal(objectSharingContext, peoplePickerInput, emailSubject, emailBody);
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("shareMode", sharingResult.ShareMode);
			dictionary.Add("objectType", objectSharingContext.UIMode);
			dictionary.Add("numberOfExternalUsers", sharingResult.NumberOfExternalUsers);
			dictionary.Add("numberOfGroups", sharingResult.NumberOfGroups);
			dictionary.Add("numberOfUsers", sharingResult.NumberOfUsers);
			dictionary.Add("webTemplate", (objectSharingContext.Web != null) ? objectSharingContext.Web.WebTemplateId : (-1));
			dictionary.Add("WebId", objectSharingContext.Web.ID);
			dictionary.Add("SiteId", objectSharingContext.Web.Site.ID);
			Dictionary<string, object> properties = dictionary;
			sPReliabilityMonitor.Success(properties);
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
			case -2130575136:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22684492u), ex);
				sharingResult.StatusCode = SharingOperationStatusCode.NoResolvedUsers;
				break;
			case -2130575137:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22684493u), ex);
				sharingResult.StatusCode = SharingOperationStatusCode.AccessDenied;
				break;
			default:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22684494u), ex);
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
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22684495u), ex2);
		}
		catch (Exception ex3)
		{
			if (sharingResult == null)
			{
				sharingResult = new SharingResult();
			}
			sharingResult.StatusCode = SharingOperationStatusCode.UnknowError;
			sharingResult.ErrorMessage = ex3.Message;
			sPReliabilityMonitor.UnexpectedFailure(ex3);
		}
		return sharingResult;
	}

	[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal static ObjectSharingSettings GetObjectSharingSettings(this SPListItem item, bool useSimplifiedRoles)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.GetObjectSharingSettings", TaggingUtilities.ReserveTag(20489872u), TaggingUtilities.ReserveTag(20489873u), TaggingUtilities.ReserveTag(20489874u));
		try
		{
			using ObjectSharingContext objectSharingContext = new ObjectSharingContext(item, retrieveSharingInformation: true, useSimplifiedRoles);
			sPReliabilityMonitor.Success();
			return objectSharingContext.Settings;
		}
		catch (UnauthorizedAccessException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489875u), ex);
			throw;
		}
		catch (SPException ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489876u), ex2);
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex3);
			throw;
		}
	}

	[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal static List<UserSharingResult> UpdateDocumentSharingInfo(this SPListItem item, List<UserRoleAssignment> userRoleAssignments, bool validateExistingPermissions, bool additiveMode, bool sendServerManagedNotification, string customMessage, bool includeAnonymousLinksInNotification, bool propagateAcl)
	{
		List<UserSharingResult> list = null;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.UpdateDocumentSharingInfo", TaggingUtilities.ReserveTag(20489877u), TaggingUtilities.ReserveTag(20489878u), TaggingUtilities.ReserveTag(20489879u));
		try
		{
			int webTemplateId = item.Web.WebTemplateId;
			list = SPDocumentSharingManager.UpdateDocumentSharingInfo(item.Web, item.ParentList, item, userRoleAssignments, validateExistingPermissions, null, additiveMode, sendServerManagedNotification, customMessage, includeAnonymousLinksInNotification, propagateAcl);
			int num = 0;
			int num2 = 0;
			if (list != null)
			{
				foreach (UserSharingResult item2 in list)
				{
					if (item2.IsUserKnown)
					{
						num++;
					}
					else
					{
						num2++;
					}
				}
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("webTemplate", webTemplateId);
			dictionary.Add("numberOfKnownUsers", num);
			dictionary.Add("numberOfExternalUSers", num2);
			Dictionary<string, object> properties = dictionary;
			sPReliabilityMonitor.Success(properties);
			return list;
		}
		catch (UnauthorizedAccessException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489880u), ex);
			throw;
		}
		catch (InvalidOperationException ex2)
		{
			if (ex2.Data != null && ex2.Data.Contains("UpdateDocumentSharingInfoFailure"))
			{
				SPDocumentSharingManager.UpdateDocumentSharingInfoFailure? updateDocumentSharingInfoFailure = ex2.Data["UpdateDocumentSharingInfoFailure"] as SPDocumentSharingManager.UpdateDocumentSharingInfoFailure?;
				if (updateDocumentSharingInfoFailure.HasValue)
				{
					if (updateDocumentSharingInfoFailure == SPDocumentSharingManager.UpdateDocumentSharingInfoFailure.InvalidRoleAssignment)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489881u), "Invalid role assignment");
						throw;
					}
					SPDocumentSharingManager.UpdateDocumentSharingInfoFailure? updateDocumentSharingInfoFailure2 = updateDocumentSharingInfoFailure;
					if (updateDocumentSharingInfoFailure2.GetValueOrDefault() == SPDocumentSharingManager.UpdateDocumentSharingInfoFailure.UnsupportedList && updateDocumentSharingInfoFailure2.HasValue)
					{
						sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489882u), "Unsupported list");
						throw;
					}
				}
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489883u), ex2);
			}
			else if (ex2.Data != null && ex2.Data.Contains(ObjectSharingContext.ShareFailureKey))
			{
				ObjectSharingContext.ShareFailure? shareFailure = ex2.Data[ObjectSharingContext.ShareFailureKey] as ObjectSharingContext.ShareFailure?;
				if (shareFailure.HasValue && shareFailure == ObjectSharingContext.ShareFailure.ClaimNotAllowed)
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(21528675u), "EveryoneClaimNotAllowed");
					throw;
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489884u), ex2);
			}
			throw;
		}
		catch (SPException ex3)
		{
			switch (ex3.ErrorCode)
			{
			case -2147023556:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489885u), ex3);
				break;
			case -2130575133:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489886u), "Email body too long.");
				break;
			case -2147352566:
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(25798667u), ex3);
				break;
			default:
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489887u), ex3);
				break;
			}
			throw;
		}
		catch (Exception ex4)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex4);
			throw;
		}
	}

	[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal static SharingResult UnshareObject(this SPListItem item)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.UnshareObject", TaggingUtilities.ReserveTag(20489888u), TaggingUtilities.ReserveTag(20489889u), TaggingUtilities.ReserveTag(20489890u));
		SharingResult sharingResult = null;
		Exception ex = null;
		try
		{
			using ObjectSharingContext objectSharingContext = new ObjectSharingContext(item, retrieveSharingInformation: false);
			sharingResult = objectSharingContext.Unshare();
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
		case SharingOperationStatusCode.CompletedSuccessfully:
			sPReliabilityMonitor.Success();
			break;
		case SharingOperationStatusCode.AccessDenied:
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489891u), "UnshareObject: Insufficient permissions.");
			break;
		default:
			sPReliabilityMonitor.UnexpectedFailure(ex);
			break;
		}
		return sharingResult;
	}

	[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal static void DeleteLinkByKind(this SPListItem item, SharingLinkKind linkKind)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (linkKind == SharingLinkKind.Uninitialized || linkKind == SharingLinkKind.Direct || linkKind == SharingLinkKind.Flexible)
		{
			ULS.SendTraceTag(21283472u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DeleteLinkByKind: Called with LinkKind = [{0}].", linkKind);
			throw new InvalidOperationException();
		}
		item.UnshareLink(linkKind);
	}

	[ClientCallableMethod(IsBeta = true, Internal = true, RESTfulExtensionMethod = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
	internal static void UnshareLink(this SPListItem item, SharingLinkKind linkKind, Guid shareId = default(Guid))
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		switch (linkKind)
		{
		case SharingLinkKind.Uninitialized:
		case SharingLinkKind.Direct:
			ULS.SendTraceTag(20489920u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "UnshareLink: Called with LinkKind = [{0}].", linkKind);
			throw new InvalidOperationException();
		case SharingLinkKind.Flexible:
			if (shareId == Guid.Empty)
			{
				ULS.SendTraceTag(21283473u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "UnshareLink: Called with LinkKind = [{0}] but no ShareId.", linkKind);
				throw new ArgumentNullException("shareId");
			}
			break;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("linkKind", linkKind);
		dictionary.Add("shareId", shareId);
		Dictionary<string, object> properties = dictionary;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPSecurableObjectExtensions.DeleteLinkByKind", TaggingUtilities.ReserveTag(20489922u), TaggingUtilities.ReserveTag(20489923u), TaggingUtilities.ReserveTag(20489924u), SPLogType.Engagement, properties);
		try
		{
			using (ObjectSharingContext objectSharingContext = new ObjectSharingContext(item, retrieveSharingInformation: false))
			{
				objectSharingContext.DestroyLink(linkKind, shareId, SPShareByLinkHelper.ShareByLinkOptions.RemoveSharingLinkGroup);
			}
			sPReliabilityMonitor.Success(properties);
		}
		catch (InvalidOperationException ex)
		{
			if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex, out var r))
			{
				switch (r)
				{
				case ShareByLinkFailureReason.ForceCheckoutEditLink:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489925u), "ForceCheckoutEditLink", properties);
					break;
				case ShareByLinkFailureReason.Disabled:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489926u), "ShareByLink Disabled", properties);
					break;
				case ShareByLinkFailureReason.NotSupportedByWOPI:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489927u), "NotSupportedByWOPI", properties);
					break;
				case ShareByLinkFailureReason.ListItemNotFound:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489928u), ex, properties);
					break;
				case ShareByLinkFailureReason.ListItemNotShareableByLink:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489929u), ex, properties);
					break;
				case ShareByLinkFailureReason.ParentListIsPrivate:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489930u), "ParentListIsPrivate", properties);
					break;
				case ShareByLinkFailureReason.DocLibIsCatalog:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489931u), "DocLibIsCatalog", properties);
					break;
				case ShareByLinkFailureReason.IRMIsEnabled:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489932u), "IRMIsEnabled", properties);
					break;
				case ShareByLinkFailureReason.NonClaimsWebapp:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489933u), "NonClaimsWebapp", properties);
					break;
				case ShareByLinkFailureReason.ParentListIsNull:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489934u), ex, properties);
					break;
				case ShareByLinkFailureReason.RoledefinitionNotFound:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489935u), ex, properties);
					break;
				default:
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489936u), ex, properties);
					break;
				}
			}
			else
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(20489937u), ex, properties);
			}
			throw;
		}
		catch (UnauthorizedAccessException ex2)
		{
			if (SPShareByLinkHelper.GetShareByLinkFailureReason(ex2, out var r2))
			{
				switch (r2)
				{
				case ShareByLinkFailureReason.AccessDeniedToAnonGuest:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489938u), "Access Denied : User is Anonymous Guest", properties);
					break;
				case ShareByLinkFailureReason.AccessDeniedNotEnoughPermissions:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489939u), "Access Denied : User does not have enough permissions", properties);
					break;
				default:
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489940u), ex2, properties);
					break;
				}
			}
			else
			{
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(20489941u), ex2, properties);
			}
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex3, properties);
			throw;
		}
	}
}
