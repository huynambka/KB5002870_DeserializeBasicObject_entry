using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.Server.Directory;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.GlobalEnums;
using Microsoft.SharePoint.IdentityModel;
using Microsoft.SharePoint.IdentityModel.OAuth2;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E6B RID: 7787
	[ClientCallableType(ServerTypeId = "92EE6C48-9E9C-456A-801F-63E68A88C184", Name = "SharingUtility", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
	internal static class SPSharingUtility
	{
		// Token: 0x06013393 RID: 78739 RVA: 0x00760420 File Offset: 0x0075E620
		internal static bool ShouldAllowEveryoneClaim()
		{
			return SPCollaborationTypesHelper.GetStringSubscriptionSettingAsBool(SPContext.Current.SiteSubscription, SPCollaborationTypesHelper.PropertyName.EveryoneClaim, SPCollaborationTypesHelper.GetEveryoneClaimEnabledDefaultValue(SPContext.Current.SiteSubscription));
		}

		// Token: 0x06013394 RID: 78740 RVA: 0x00760441 File Offset: 0x0075E641
		internal static bool ShouldAllowAllUsersClaim()
		{
			return SPKillSwitch.IsActivated(SPSharingUtility.AllowEveryoneExceptExternalUsersClaimKSId, "11/28/2017", "AllowEveryoneExceptExternalUsersClaimKSId") || SPCollaborationTypesHelper.GetStringSubscriptionSettingAsBool(SPContext.Current.SiteSubscription, SPCollaborationTypesHelper.PropertyName.AllUserClaim, SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue(SPContext.Current.SiteSubscription));
		}

		// Token: 0x06013395 RID: 78741 RVA: 0x0076047A File Offset: 0x0075E67A
		internal static bool ShouldAllowEveryoneExceptExternalUsersClaim()
		{
			return SPKillSwitch.IsActivated(SPSharingUtility.AllowEveryoneExceptExternalUsersClaimKSId, "11/28/2017", "AllowEveryoneExceptExternalUsersClaimKSId") || SPCollaborationTypesHelper.GetStringSubscriptionSettingAsBool(SPContext.Current.SiteSubscription, SPCollaborationTypesHelper.PropertyName.EveryoneExceptExternalClaim, true);
		}

		// Token: 0x06013396 RID: 78742 RVA: 0x007604A8 File Offset: 0x0075E6A8
		internal static bool IsEveryoneClaim(string loginName)
		{
			if (SPClaimEncodingManager.IsEncodedClaim(loginName))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(loginName);
				return spclaim != null && SPAllUserClaimProvider.IsClaimEveryone(spclaim);
			}
			return false;
		}

		// Token: 0x06013397 RID: 78743 RVA: 0x007604D4 File Offset: 0x0075E6D4
		internal static bool IsEveryoneExceptExternalClaim(string loginName)
		{
			return false;
		}

		// Token: 0x06013398 RID: 78744 RVA: 0x007604E4 File Offset: 0x0075E6E4
		internal static bool IsClaimAllowed(string loginName, bool allowEveryoneClaim, bool allowEEEUClaim, bool allowAllUsersClaim)
		{
			return string.IsNullOrWhiteSpace(loginName) || ((allowEveryoneClaim || !SPSharingUtility.IsEveryoneClaim(loginName)) && (allowEEEUClaim || !SPSharingUtility.IsEveryoneExceptExternalClaim(loginName)) && (allowAllUsersClaim || !SPSharingUtility.IsIdentityProviderClaim(loginName)));
		}

		// Token: 0x06013399 RID: 78745 RVA: 0x00760514 File Offset: 0x0075E714
		internal static bool IsIdentityProviderClaim(string loginName)
		{
			if (SPClaimEncodingManager.IsEncodedClaim(loginName))
			{
				SPClaim spclaim = SPClaimEncodingManager.DecodeClaim(loginName);
				return spclaim != null && SPAllUserClaimProvider.IsIdentityProviderClaim(spclaim);
			}
			return false;
		}

		// Token: 0x0601339A RID: 78746 RVA: 0x00760540 File Offset: 0x0075E740
		internal static Exception CreateClaimNotAllowedException(string username)
		{
			return new InvalidOperationException(SPResource.GetString("SharingClaimNotAllowed", new object[] { username }))
			{
				Data = { 
				{
					ObjectSharingContext.ShareFailureKey,
					ObjectSharingContext.ShareFailure.ClaimNotAllowed
				} }
			};
		}

		// Token: 0x0601339B RID: 78747 RVA: 0x00760580 File Offset: 0x0075E780
		internal static bool FValidString(string strIn)
		{
			return SPSharingUtility.FValidString(strIn, 2048U);
		}

		// Token: 0x0601339C RID: 78748 RVA: 0x0076058D File Offset: 0x0075E78D
		internal static bool FValidString(string strIn, uint nMaxLength)
		{
			return !string.IsNullOrEmpty(strIn) && (long)strIn.Length <= (long)((ulong)nMaxLength);
		}

		// Token: 0x0601339D RID: 78749 RVA: 0x007605A8 File Offset: 0x0075E7A8
		internal static ArrayList GetPickerEntities(PickerSettings ps, string peoplePickerInput)
		{
			if (SPKillSwitch.IsActivated(SPSharingUtility.ResolvePickerEntitiesKSId, "03/21/2018", "ResolvePickerEntities"))
			{
				ClientPeoplePicker clientPeoplePicker = new ClientPeoplePicker();
				clientPeoplePicker.AllowEmailAddresses = ps.AllowEmailAddresses;
				clientPeoplePicker.PrincipalSource = ps.PrincipalSource;
				clientPeoplePicker.PrincipalAccountType = ps.PrincipalAccountType;
				clientPeoplePicker.WebApplicationID = SPContext.Current.Site.WebApplication.Id;
				try
				{
					clientPeoplePicker.LoadPostDataFromJSON(peoplePickerInput);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(25207073U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "Error loading post data from json. PeoplePickerInput: {0}, ex: {1}", new object[]
					{
						peoplePickerInput,
						ex.ToString()
					});
					throw new SPException(ex.ToString(), -2130575136);
				}
				return clientPeoplePicker.ResolvedEntities;
			}
			return SPSharingUtility.ResolvePickerEntities(ps, peoplePickerInput);
		}

		// Token: 0x0601339E RID: 78750 RVA: 0x00760678 File Offset: 0x0075E878
		internal static ArrayList ResolvePickerEntities(PickerSettings pickerSettings, string peoplePickerInput)
		{
			if (pickerSettings == null)
			{
				throw new ArgumentNullException("pickerSettings");
			}
			if (string.IsNullOrWhiteSpace(peoplePickerInput))
			{
				ULS.SendTraceTag(36710562U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ResolvePickerEntities: PeoplePickerInput is null or empty");
				throw new SPException(SPResource.GetString("ShareAPINoResolvedUsers", new object[0]), -2130575136);
			}
			List<PickerEntity> list = ClientPeoplePicker.LoadSerializedEntities(peoplePickerInput);
			if (list == null || list.Count == 0)
			{
				ULS.SendTraceTag(36710563U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ResolvePickerEntities: Unable to parse any entities from the people picker input = {0}", new object[] { peoplePickerInput });
				throw new SPException(SPResource.GetString("ShareAPINoResolvedUsers", new object[0]), -2130575136);
			}
			bool[] array = new bool[4];
			bool[] array2 = array;
			PeopleEditor.SetAccountSelection(pickerSettings.PrincipalAccountType, ref array2);
			Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters clientPeoplePickerQueryParameters = new Microsoft.SharePoint.ApplicationPages.ClientPickerQuery.ClientPeoplePickerQueryParameters
			{
				AllowEmailAddresses = pickerSettings.AllowEmailAddresses,
				PrincipalSource = pickerSettings.PrincipalSource,
				PrincipalType = PeopleEditor.ConvertAccountSelectionToPrincipalTypes(array2),
				QuerySettings = pickerSettings.QuerySettings,
				Web = ((SPContext.Current != null) ? SPContext.Current.Web : null),
				MaximumEntitySuggestions = 1
			};
			ArrayList arrayList = new ArrayList(list.Count);
			foreach (PickerEntity pickerEntity in list)
			{
				if (pickerEntity == null || string.IsNullOrWhiteSpace(pickerEntity.Key))
				{
					ULS.SendTraceTag(36710592U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ResolvePickerEntities: Unable to resolve null/empty entity. People picker input = {0}", new object[] { peoplePickerInput });
					throw new SPException(SPResource.GetString("ShareAPINoResolvedUsers", new object[0]), -2130575136);
				}
				clientPeoplePickerQueryParameters.QueryString = pickerEntity.Key;
				PickerEntity pickerEntity2 = ClientPeoplePicker.ClientPeoplePickerResolveUser_Client(clientPeoplePickerQueryParameters);
				if (pickerEntity2 != null && pickerEntity2.IsResolved)
				{
					arrayList.Add(pickerEntity2);
				}
				else
				{
					if (!SPKillSwitch.IsActivated(SPSharingUtility.BlockedUserToBeSharedToOnODBErrorMsgKillSwitchId, "04/16/2018", "Show correct error message for entity blocked from sharing on ODB.") && pickerEntity2 != null && pickerEntity2.IsBlockedOnODB)
					{
						ULS.SendTraceTag(36966721U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ResolvePickerEntities: Entity {0} is not in allowed security group to have access to ODB.", new object[] { pickerEntity.Key });
						throw new InvalidOperationException(SPResource.GetString("ClientPeoplePickerEmailBlockedForODBByAdmin", new object[0]))
						{
							Data = 
							{
								{
									ObjectSharingContext.ShareFailureKey,
									ObjectSharingContext.ShareFailure.SharingToBlockedUserOnODB
								},
								{
									ObjectSharingContext.ExpectedShareFailureKey,
									true
								}
							}
						};
					}
					ULS.SendTraceTag(36710593U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ResolvePickerEntities: Unable to resolve entity with key = {0}", new object[] { pickerEntity.Key });
					throw new InvalidOperationException(SPResource.GetString("ShareAPIUnresolvedUser", new object[] { pickerEntity.Key }))
					{
						Data = 
						{
							{
								ObjectSharingContext.ShareFailureKey,
								ObjectSharingContext.ShareFailure.SharingToUnresolvedEntity
							},
							{
								ObjectSharingContext.ExpectedShareFailureKey,
								true
							}
						}
					};
				}
			}
			return arrayList;
		}

		// Token: 0x0601339F RID: 78751 RVA: 0x00760990 File Offset: 0x0075EB90
		internal static bool IsCrossSiteRequest(SPWeb web1, SPWeb web2)
		{
			if (web1 == null)
			{
				throw new ArgumentNullException("web1");
			}
			if (web2 == null)
			{
				throw new ArgumentNullException("web2");
			}
			ULS.SendTraceTag(7115274U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "IsCrossSiteRequest: Validating web compatibility for {0} and {1}", new object[] { web1.Url, web2.Url });
			return web1.ID != web2.ID || !SPSite.ValidateDomainCompatibility(web1.Site, web2.Site);
		}

		// Token: 0x060133A0 RID: 78752 RVA: 0x00760A14 File Offset: 0x0075EC14
		internal static string GetResourceString(string strId, params object[] values)
		{
			string text = HttpContext.GetGlobalResourceObject("wss", strId, CultureInfo.CurrentUICulture) as string;
			return SPUtility.SubstituteArgumentValues(text, values);
		}

		// Token: 0x060133A1 RID: 78753 RVA: 0x00760A3E File Offset: 0x0075EC3E
		internal static string GetVersionedResourceString15(string strId, params object[] values)
		{
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				strId += "_15";
			}
			return SPSharingUtility.GetResourceString(strId, values);
		}

		// Token: 0x060133A2 RID: 78754 RVA: 0x00760A5C File Offset: 0x0075EC5C
		internal static void RegisterSharingLockdownScript(Page page, SPWeb web, HtmlGenericControl container)
		{
			if (container != null && web != null)
			{
				string text = "setTimeout(function() {{ RenderLockdownModeInContainer(\"{0}\", \"{1}\", {2}); }}, 0);";
				string text2 = "AclInv - Cannot share folders while limited access lockdown is enabled on this site (Template: {0}). Rendering the lockdown mode dialog instead.";
				if (web.WebTemplate == "SPSPERS")
				{
					ULS.SendTraceTag(7115275U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text2, new object[] { web.WebTemplate });
				}
				else
				{
					ULS.SendTraceTag(7115276U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, text2, new object[] { web.WebTemplate });
				}
				container.Controls.Clear();
				ScriptLink.RegisterScriptAfterUI(page, "sharing.js", false, false);
				SPPageContentManager.RegisterStartupScript(page, typeof(SPSharingUtility), "RenderLockdownModeInContainer", string.Format(CultureInfo.InvariantCulture, text, new object[]
				{
					container.ClientID,
					web.Url,
					web.CurrentUser.IsSiteAdmin ? "true" : "false"
				}));
			}
		}

		// Token: 0x060133A3 RID: 78755 RVA: 0x00760B50 File Offset: 0x0075ED50
		internal static bool ShouldUseDownloadUrl(SPListItem listItem)
		{
			bool flag = false;
			try
			{
				flag = listItem.FileSystemObjectType == SPFileSystemObjectType.File && listItem.DownloadUrl != null && !listItem.Web.IsSafeForBuildProvider(listItem.Url, listItem.NoExecute);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20022535U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "ShouldUseDownloadUrl: Couldn't determine whether to use download URL or not. Exception = {0}", new object[] { ex });
			}
			return flag;
		}

		// Token: 0x060133A4 RID: 78756 RVA: 0x00760BCC File Offset: 0x0075EDCC
		internal static ArrayList ValidatePeoplePickerInput(string peoplePickerInput, ObjectSharingContext sharingContext)
		{
			ArrayList pickerEntities = SPSharingUtility.GetPickerEntities(sharingContext.PickerSettings, peoplePickerInput);
			if (pickerEntities.Count == 0)
			{
				string text = string.Format(CultureInfo.InvariantCulture, "ValidetePeoplePickerInput: no resolved users. ShareByEmailEnabled: {0}, CanPickerAcceptAnyEmail: {1} PickerInput: {2}", new object[]
				{
					sharingContext.Settings.ShareByEmailEnabled,
					sharingContext.PickerSettings.AcceptAnyEmailAddresses,
					peoplePickerInput
				});
				ULS.SendTraceTag(19170822U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, text);
				SPReliabilityMonitorBase.WriteFailureTag(19170823U, text, null, default(Guid), SPLogType.Engagement, null, null, null, null, null);
				throw new SPException(text, -2130575136);
			}
			foreach (object obj in pickerEntities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				if (SPSharingUtility.IsEveryoneClaim(pickerEntity.Key))
				{
					ULS.SendTraceTag(21571283U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ValidatePeoplePickerInput: Everyone claims are not allowed.");
					throw new InvalidOperationException("Everyone claim is not allowed")
					{
						Data = 
						{
							{
								ObjectSharingContext.ShareFailureKey,
								ObjectSharingContext.ShareFailure.ClaimNotAllowed
							},
							{
								ObjectSharingContext.ExpectedShareFailureKey,
								true
							}
						}
					};
				}
				if (SPSharingUtility.IsIdentityProviderClaim(pickerEntity.Key))
				{
					ULS.SendTraceTag(21571285U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "ValidatePeoplePickerInput: All Authenticated Users claims are not allowed.");
					throw new InvalidOperationException("All Authenticated Users claim is not allowed")
					{
						Data = 
						{
							{
								ObjectSharingContext.ShareFailureKey,
								ObjectSharingContext.ShareFailure.ClaimNotAllowed
							},
							{
								ObjectSharingContext.ExpectedShareFailureKey,
								true
							}
						}
					};
				}
			}
			return pickerEntities;
		}

		// Token: 0x060133A5 RID: 78757 RVA: 0x00760D7C File Offset: 0x0075EF7C
		internal static void ValidatePeoplePickerEntitiesAreResolved(ArrayList resolvedEntities)
		{
			if (resolvedEntities != null)
			{
				ULS.SendTraceTag(24962910U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidatePeoplePickerInputEmailAddresses: Validating entity resolved");
				foreach (object obj in resolvedEntities)
				{
					PickerEntity pickerEntity = (PickerEntity)obj;
					if (!pickerEntity.IsResolved)
					{
						ULS.SendTraceTag(24962911U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidatePeoplePickerEntitiesAreResolved: Unresolved entity found. {0}", new object[] { pickerEntity.Key });
						string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidEmailForGuestUser", new object[] { pickerEntity.Key });
						throw new InvalidOperationException(@string)
						{
							Data = 
							{
								{
									ObjectSharingContext.ShareFailureKey,
									ObjectSharingContext.ShareFailure.SharingToUnresolvedEntity
								},
								{
									ObjectSharingContext.ExpectedShareFailureKey,
									true
								}
							}
						};
					}
				}
			}
		}

		// Token: 0x060133A6 RID: 78758 RVA: 0x00760E7C File Offset: 0x0075F07C
		internal static void ValidatePeoplePickerInputEmailAddresses(ArrayList resolvedEntities, bool validateForSendingEmail)
		{
			if (resolvedEntities != null)
			{
				ULS.SendTraceTag(24962912U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidatePeoplePickerInputEmailAddresses: Validating entity email format");
				foreach (object obj in resolvedEntities)
				{
					PickerEntity pickerEntity = (PickerEntity)obj;
					string text = ((pickerEntity.EntityData != null && !string.IsNullOrEmpty((string)pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email])) ? ((string)pickerEntity.EntityData[PeopleEditor.PeopleInfo.Email]) : null);
					bool flag = PeopleEditor.FIsEntityFromAcceptAnyEmailAddress(pickerEntity);
					if (flag && !SPUtility.IsValidEmailAddress(pickerEntity.Key))
					{
						ULS.SendTraceTag(24962913U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidatePeoplePickerInputEmailAddresses: Unverified email address has a bad format. {0}", new object[] { pickerEntity.Key });
						string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidEmailForGuestUser", new object[] { pickerEntity.Key });
						throw new InvalidOperationException(@string)
						{
							Data = 
							{
								{
									ObjectSharingContext.ShareFailureKey,
									ObjectSharingContext.ShareFailure.SharingToInvalidEmail
								},
								{
									ObjectSharingContext.ExpectedShareFailureKey,
									true
								}
							}
						};
					}
					if (!flag && !string.IsNullOrEmpty(text) && !SPUtility.IsValidEmailAddress(text) && validateForSendingEmail)
					{
						ULS.SendTraceTag(24962914U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "ValidatePeoplePickerInputEmailAddresses: Email address has a bad format. {0}", new object[] { text });
						string string2 = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidEmailForGuestUser", new object[] { text });
						throw new InvalidOperationException(string2)
						{
							Data = 
							{
								{
									ObjectSharingContext.ShareFailureKey,
									ObjectSharingContext.ShareFailure.SharingToInvalidEmail
								},
								{
									ObjectSharingContext.ExpectedShareFailureKey,
									true
								}
							}
						};
					}
				}
			}
		}

		// Token: 0x060133A7 RID: 78759 RVA: 0x00761080 File Offset: 0x0075F280
		internal static DateTime ParseExpirationDate(string expiration)
		{
			if (string.IsNullOrWhiteSpace(expiration))
			{
				throw new ArgumentNullException("expiration");
			}
			string[] array = new string[]
			{
				"yyyy-MM-ddTHH:mm:ssK", "yyyyMMddTHHmmssK", "yyyy-MM-ddTHH:mm:ss.fK", "yyyy - MM - ddTHH:mm: ss.ffK", "yyyy-MM-ddTHH:mm:ss.fffK", "yyyyMMddTHHmmssfffK", "yyyy-MM-ddTHH:mm:ssZ", "yyyyMMddTHHmmssZ", "yyyy-MM-ddTHH:mm:ss.fZ", "yyyy-MM-ddTHH:mm:ss.ffZ",
				"yyyy-MM-ddTHH:mm:ss.fffZ", "yyyyMMddTHHmmssfffZ"
			};
			DateTime dateTime;
			try
			{
				dateTime = DateTime.ParseExact(expiration, array, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind).ToUniversalTime();
			}
			catch (FormatException ex)
			{
				ULS.SendTraceTag(19170824U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Exception while parsing date/time string for link expiration. An incorrect format was provided in the string: {0} Exception: {1}", new object[] { expiration, ex.Message });
				throw;
			}
			return dateTime;
		}

		// Token: 0x060133A8 RID: 78760 RVA: 0x0076117C File Offset: 0x0075F37C
		internal static bool IsLegacySharingUrl(string url)
		{
			return !string.IsNullOrWhiteSpace(url) && url.IndexOf("/aclinv.aspx", StringComparison.OrdinalIgnoreCase) >= 0;
		}

		// Token: 0x060133A9 RID: 78761 RVA: 0x0076119C File Offset: 0x0075F39C
		internal static SharingState GetODBAccessRequestsStateFromTenantAdmin(SPWeb web)
		{
			SharingState sharingState = SharingState.Unspecified;
			SharingState sharingState2;
			try
			{
				if (SPGlobal.IsSPO && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ODBAccessRequests) && web.WebTemplateId == 21)
				{
					ULS.SendTraceTag(20316561U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SharingUtility:GetODBAccessRequestsStateFromTenantAdmin(): Flight for ODBAccessRequestsPolicy is On. Getting from TenantStore.");
					sharingState = SPCollaborationTypesHelper.GetODBAccessRequests(web.Site.SiteSubscription);
					ULS.SendTraceTag(20316562U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SharingUtility:GetODBAccessRequestsStateFromTenantAdmin(): ODBAccessRequests from TenantStore is {0}.", new object[] { sharingState.ToString() });
				}
				sharingState2 = sharingState;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20316563U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SharingUtility:GetODBAccessRequestsStateFromTenantAdmin(): Error while trying to get ODBAccessRequestsState from Tenant Admin. Exception: {0}", new object[] { ex.ToString() });
				sharingState = SharingState.Unspecified;
				sharingState2 = sharingState;
			}
			return sharingState2;
		}

		// Token: 0x060133AA RID: 78762 RVA: 0x00761270 File Offset: 0x0075F470
		internal static SPAcl<SPShareRights> GetAcls(string strAcls)
		{
			SPAcl<SPShareRights> spacl = null;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("TAWhoCanShareSetting_SPSharingUtility_GetAcls", TaggingUtilities.ReserveTag(19961366U), TaggingUtilities.ReserveTag(19961367U), TaggingUtilities.ReserveTag(19961368U), SPLogType.Engagement, null))
			{
				if (!string.IsNullOrEmpty(strAcls))
				{
					try
					{
						spacl = new SPAcl<SPShareRights>(strAcls);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(19961369U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingUtility.GetAcls: Exception while parsing tenant who can share access control list. Incorrect acs was provided in the string: {0} Exception: {1}", new object[] { strAcls, ex.Message });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19961370U), ex, null);
					}
				}
				spreliabilityMonitor.Success(null);
			}
			return spacl;
		}

		// Token: 0x060133AB RID: 78763 RVA: 0x0076132C File Offset: 0x0075F52C
		internal static bool ValidateSecurityGroupList(string groupAcls, out string errorMessage)
		{
			errorMessage = string.Empty;
			if (string.IsNullOrEmpty(groupAcls))
			{
				return true;
			}
			SPAcl<SPShareRights> spacl = null;
			try
			{
				spacl = new SPAcl<SPShareRights>(groupAcls);
			}
			catch (Exception)
			{
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidWhoCanShareAclFormat", new object[0]);
				return false;
			}
			if (spacl.Count > 1000)
			{
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "TooManyWhoCanShareAcls", new object[] { 1000 });
				return false;
			}
			List<string> list = new List<string>();
			foreach (SPAce<SPShareRights> space in spacl)
			{
				list.Add(space.PrincipalName);
			}
			if (list.Count == 0)
			{
				return true;
			}
			string text = string.Empty;
			text = string.Join(new string(PeopleEditor.GetCommaSeparatorCharArray()), list);
			foreach (object obj in new PeopleEditor
			{
				SelectionSet = "SecGroup",
				ValidatorEnabled = true,
				CommaSeparatedAccounts = text
			}.ResolvedEntities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				if (!SPSharingUtility.IsValidSecurityGroupEntity(pickerEntity))
				{
					errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "WhoCanShareInvalidSecurityGroup", new object[0]);
					return false;
				}
			}
			return true;
		}

		// Token: 0x060133AC RID: 78764 RVA: 0x007614BC File Offset: 0x0075F6BC
		internal static SPWeb GetSPWebFromSecurableObject(SPSecurableObject target)
		{
			SPWeb spweb = target as SPWeb;
			if (spweb == null)
			{
				SPList splist = target as SPList;
				if (splist != null)
				{
					spweb = splist.ParentWeb;
				}
				else
				{
					SPListItem splistItem = target as SPListItem;
					if (splistItem != null)
					{
						spweb = splistItem.Web;
					}
				}
			}
			if (spweb == null)
			{
				ULS.SendTraceTag(36726347U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingUtility.GetSPWebFromSecurableObject: SPWeb is null.");
			}
			return spweb;
		}

		// Token: 0x060133AD RID: 78765 RVA: 0x00761514 File Offset: 0x0075F714
		internal static bool IsValidSecurityGroupEntity(PickerEntity entity)
		{
			if (entity == null)
			{
				ULS.SendTraceTag(20731599U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingUtility.IsValidSecurityGroupEntity: entity is null.");
				return false;
			}
			SPPrincipalInfo spprincipalInfo = null;
			try
			{
				spprincipalInfo = SPUtility.ResolvePrincipal(SPContext.Current.Web, entity.Key, SPPrincipalType.SecurityGroup, SPPrincipalSource.All, null, false);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(20731600U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingUtility.IsValidSecurityGroupEntity: Exception thrown when resolving security group entity {0}. Exception: {1}.", new object[]
				{
					entity.Key,
					ex.ToString()
				});
			}
			if (spprincipalInfo == null)
			{
				ULS.SendTraceTag(20731601U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingUtility.IsValidSecurityGroupEntity: Can not resolve security group entity {0}.", new object[] { entity.Key });
				return false;
			}
			return true;
		}

		// Token: 0x060133AE RID: 78766 RVA: 0x007615CC File Offset: 0x0075F7CC
		private static void ValidateExternalUsersLimitPerEmailSharing(int externalUserCount, SPSiteSubscriptionSharingSettings siteSubscriptionSharingSettings)
		{
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle) && externalUserCount > 0)
			{
				int num = 100;
				if (siteSubscriptionSharingSettings != null)
				{
					num = siteSubscriptionSharingSettings.ExternalUsersLimitPerEmailSharing;
				}
				int num2 = ((num >= 1) ? num : 100);
				ULS.SendTraceTag(36487573U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateExternalUsersLimitPerEmailSharing: Check external users limit per email sharing request. external user count:{0}, tenant external user limit setting:{1}, external user per email sharing throttle limit:{2}", new object[] { externalUserCount, num, num2 });
				if (externalUserCount > num2)
				{
					throw new SPException(string.Format(SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalUsersLimitPerSharingMessage", new object[0]), num2));
				}
			}
			else
			{
				ULS.SendTraceTag(36487574U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateExternalUsersLimitPerEmailSharing: Flight ExternalSharingThrottle is not enabled or no external users, no check for external users limit per email sharing.");
			}
		}

		// Token: 0x060133AF RID: 78767 RVA: 0x00761688 File Offset: 0x0075F888
		private static void ValidateExternalSharingInvitationsPerUser(int externalUserCount, SPSiteSubscriptionSharingSettings siteSubscriptionSharingSettings)
		{
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle) && externalUserCount > 0)
			{
				int num = externalUserCount;
				SPWeb web = SPContext.Current.Web;
				int num2 = 0;
				if (siteSubscriptionSharingSettings != null)
				{
					int externalSharingInvitationEmailsTenantOverride = siteSubscriptionSharingSettings.ExternalSharingInvitationEmailsTenantOverride;
					ULS.SendTraceTag(36487575U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: start validating external sharing throttle limits. external user count:{0}, tenant:{1}, ExternalSharingInvitationEmailsTenantOverride:{2}.", new object[]
					{
						externalUserCount,
						(siteSubscriptionSharingSettings.SiteSubscriptionSettings == null) ? "" : siteSubscriptionSharingSettings.SiteSubscriptionSettings.SiteSubscriptionId.Id.ToString(),
						externalSharingInvitationEmailsTenantOverride
					});
					if (externalSharingInvitationEmailsTenantOverride >= 1)
					{
						try
						{
							SPWebApplication spwebApplication = ((web != null) ? web.Site.WebApplication : ((HttpContext.Current == null) ? null : SPControl.GetContextWebApplication(HttpContext.Current)));
							SPUserResourceTrackingSettings2 spuserResourceTrackingSettings = ((spwebApplication == null) ? null : spwebApplication.UserResourceTrackingSettingsCore2);
							SPResourceTrackingRuleCollection spresourceTrackingRuleCollection = ((spuserResourceTrackingSettings == null) ? null : spuserResourceTrackingSettings.Rules);
							SPResourceTrackingRule spresourceTrackingRule = null;
							if (spresourceTrackingRuleCollection != null)
							{
								spresourceTrackingRuleCollection.TryGetValue(SPResourceKind.ExternalSharingInvitationEmails, null, out spresourceTrackingRule);
							}
							else
							{
								ULS.SendTraceTag(36487576U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: Cannot get throttling rules.");
							}
							if (spresourceTrackingRule != null)
							{
								int throttlingLimit = spresourceTrackingRule.ThrottlingLimit;
								ULS.SendTraceTag(36487577U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: Try to calculate the value for throttling check. current external user count: {0}, throttle limit: {1},  ExternalSharingInvitationEmailsTenantOverride: {2}.", new object[] { externalUserCount, throttlingLimit, externalSharingInvitationEmailsTenantOverride });
								if (throttlingLimit > 0)
								{
									try
									{
										num = checked(externalUserCount + (throttlingLimit - externalSharingInvitationEmailsTenantOverride));
										num2 = externalSharingInvitationEmailsTenantOverride;
									}
									catch (OverflowException)
									{
										ULS.SendTraceTag(36487578U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: overflow when calculating check value for throttling check.");
									}
								}
								ULS.SendTraceTag(36487579U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: Calculated new value for throttling check: {0}.", new object[] { num });
							}
							else
							{
								ULS.SendTraceTag(36487580U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: Cannot get throttling rule:ExternalSharingInvitationEmails.");
							}
							goto IL_0279;
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(36487581U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: exception happened when getting ExternalSharingInvitationEmails throttling limit for User: {0}. Exception:{1}. use global throttle limit only.", new object[]
							{
								(web != null && web.CurrentUser != null) ? web.CurrentUser.LoginName : "",
								ex.ToString()
							});
							goto IL_0279;
						}
					}
					ULS.SendTraceTag(36487582U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: ExternalSharingInvitationEmailsTenantOverride:{0} is not set or is invalid, so skip it.", new object[] { externalSharingInvitationEmailsTenantOverride });
				}
				else
				{
					ULS.SendTraceTag(36487583U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: siteSubscriptionSharingSettings is null, will not check ExternalSharingInvitationEmailsTenantOverride tenant settings.");
				}
				try
				{
					IL_0279:
					SPAggregateResourceTally.CheckCurrent(SPResourceKind.ExternalSharingInvitationEmails, num);
					return;
				}
				catch (SPResourceBudgetExceededException ex2)
				{
					ULS.SendTraceTag(36487584U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: per user external sharing resource budget exceeded. User: '{0}'. Exception:{1}", new object[]
					{
						(web != null && web.CurrentUser != null) ? web.CurrentUser.LoginName : "",
						ex2.ToString()
					});
					throw new SPException(string.Format(SPResource.GetString(CultureInfo.CurrentUICulture, "ExternalEmailsLimitPerUserMessage", new object[0]), (num2 >= 1) ? num2 : ex2.Limit));
				}
			}
			ULS.SendTraceTag(36487585U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateExternalSharingInvitationsPerUser: Flight ExternalSharingThrottle is not enabled or no external users, no check for external sharing invitations limit per user.");
		}

		// Token: 0x060133B0 RID: 78768 RVA: 0x00761A00 File Offset: 0x0075FC00
		internal static void ValidateExternalSharingThrottleSettings(int externalUserCount, SPSiteSubscriptionSharingSettings siteSubscriptionSharingSettings)
		{
			SPSharingUtility.ValidateExternalUsersLimitPerEmailSharing(externalUserCount, siteSubscriptionSharingSettings);
			SPSharingUtility.ValidateExternalSharingInvitationsPerUser(externalUserCount, siteSubscriptionSharingSettings);
		}

		// Token: 0x060133B1 RID: 78769 RVA: 0x00761A10 File Offset: 0x0075FC10
		internal static Uri PreviewerUrlForItem(SPListItem item)
		{
			if (item != null && item.Web != null && item.ParentList != null)
			{
				try
				{
					SPWeb web = item.Web;
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("id", web.GetServerRelativeUrlFromUrl(item.Path, true, false).DecodedUrl));
					if (item.Folder == null)
					{
						if (item.File == null || item.File.ParentFolder == null)
						{
							ULS.SendTraceTag(22053831U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PreviewerUrlForFile: Couldn't build uri for file. Item.File or Item.File.ParentFolder was null");
							return null;
						}
						stringBuilder.Append("&");
						stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode("parent", web.GetServerRelativeUrlFromUrl(item.File.ParentFolder.Path, true, false).DecodedUrl));
					}
					SPList parentList = item.ParentList;
					SPListTemplateType baseTemplate = parentList.BaseTemplate;
					if (baseTemplate == SPListTemplateType.DocumentLibrary || (!SPKillSwitch.IsActivated(SPSharingUtility.SupportPictureLibraryPreviewersKillSwitchId, "3-29-2018", "Enable redirecting to previewers in Picture Libraries") && baseTemplate == SPListTemplateType.PictureLibrary))
					{
						UriBuilder uriBuilder = new UriBuilder(SPUtility.GetFullUrl(web.Site, SPHttpUtility.UrlPathEncodeEx(parentList.DefaultViewPath)));
						stringBuilder.Append("&p=true");
						uriBuilder.Query = stringBuilder.ToString();
						return uriBuilder.Uri;
					}
					if (baseTemplate == SPListTemplateType.MySiteDocumentLibrary)
					{
						return new UriBuilder(SPUtility.DetermineLayoutsUrl(web, HttpContext.Current, false, true) + "onedrive.aspx")
						{
							Query = stringBuilder.ToString()
						}.Uri;
					}
					if (!SPKillSwitch.IsActivated(SPSharingUtility.LogInvalidTemplateTypeForPreviewerKillSwitchId, "3-29-2018", "Log invalte list template type when generating previewer url"))
					{
						ULS.SendTraceTag(36741260U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "PreviewerUrlForFile: Item is not in a document library. template = {0}", new object[] { baseTemplate });
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(22053832U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "PreviewerUrlForFile: Couldn't build uri for file. Exception: '{0}'.", new object[] { ex });
				}
			}
			return null;
		}

		// Token: 0x060133B2 RID: 78770 RVA: 0x00761C20 File Offset: 0x0075FE20
		internal static bool IsExistingGuestSharingValidationFlightEnabled()
		{
			return SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExistingGuestSharingValidation);
		}

		// Token: 0x060133B3 RID: 78771 RVA: 0x00761C3C File Offset: 0x0075FE3C
		internal static bool IsEmailAuthenticationGuestUsersEnabled()
		{
			if (!SPContext.IsCurrentContextInitialized || !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EmailAuthGuestUser) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingSupportsEmailAuthGuest))
			{
				ULS.SendTraceTag(25256594U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsEmailAuthenticationGuestUsersEnabled: Email Authentication Guest Users flights are not enabled.");
				return false;
			}
			if (SPCollaborationTypesHelper.GetTenantEmailAuthGuestsDisabled(SPContext.Current.SiteSubscription))
			{
				ULS.SendTraceTag(25256593U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsEmailAuthenticationGuestUsersEnabled: Email Authentication Guest Users are disabled by tenant setting.");
				return false;
			}
			return true;
		}

		// Token: 0x060133B4 RID: 78772 RVA: 0x00761CAF File Offset: 0x0075FEAF
		internal static bool IsEmailAttestationFlightEnabled()
		{
			return SPContext.IsCurrentContextInitialized && VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.EmailAttestationAuthChecks) && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EmailAttestationPolicy);
		}

		// Token: 0x060133B5 RID: 78773 RVA: 0x00761CD5 File Offset: 0x0075FED5
		internal static bool IsTOAAAllowOrganizationAccountSignInFlightEnabled()
		{
			return SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TOAAAllowOrganizationAccountSignIn);
		}

		// Token: 0x060133B6 RID: 78774 RVA: 0x00761CF0 File Offset: 0x0075FEF0
		internal static bool HasExistingGuestUsers(List<SPUserInfo> userInfos)
		{
			bool flag = false;
			if (userInfos != null)
			{
				foreach (SPUserInfo spuserInfo in userInfos)
				{
					if (spuserInfo.IsExternalUser)
					{
						ULS.SendTraceTag(22358240U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.HasExistingGuestUsers: Found one existing external user in userInfos.");
						flag = true;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x060133B7 RID: 78775 RVA: 0x00761D60 File Offset: 0x0075FF60
		internal static bool IsOneNoteClassNotebookSectionGroup(SPFolder folder)
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneNoteClasNotebookSectionGroupFixup) && folder != null && folder.Item != null && SPSharingUtility.HasOneNoteNotebookSectionGroupFields(folder.Item);
		}

		// Token: 0x060133B8 RID: 78776 RVA: 0x00761D92 File Offset: 0x0075FF92
		internal static bool IsOneNoteClassNotebookSectionGroup(SPListItem item)
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneNoteClasNotebookSectionGroupFixup) && item != null && item.Folder != null && SPSharingUtility.HasOneNoteNotebookSectionGroupFields(item);
		}

		// Token: 0x060133B9 RID: 78777 RVA: 0x00761DC0 File Offset: 0x0075FFC0
		private static bool HasOneNoteNotebookSectionGroupFields(SPListItem item)
		{
			if (string.IsNullOrEmpty(item.ProgId) && item.Fields.ContainsField("Folder Type"))
			{
				string formattedValue = item.GetFormattedValue("Folder Type");
				if (!string.IsNullOrEmpty(formattedValue) && !formattedValue.Equals("Notebook", StringComparison.InvariantCultureIgnoreCase))
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ViewListItems))
					{
						SPFolder parentFolder = item.Folder.ParentFolder;
						return parentFolder != null && !string.IsNullOrEmpty(parentFolder.ProgID) && parentFolder.ProgID.Equals("OneNote.Notebook", StringComparison.InvariantCultureIgnoreCase);
					}
					return false;
				}
			}
			return false;
		}

		// Token: 0x060133BA RID: 78778 RVA: 0x00761E68 File Offset: 0x00760068
		internal static bool IsCrossTenantUserQueryFlightEnabled()
		{
			return SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TOAACrossTenantUserQuery);
		}

		// Token: 0x060133BB RID: 78779 RVA: 0x00761E98 File Offset: 0x00760098
		internal static UserDirectoryInfo GetGuestUserByEmail(string email)
		{
			if (string.IsNullOrEmpty(email))
			{
				ULS.SendTraceTag(24994262U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - email is null or empty.");
				throw new ArgumentNullException("email");
			}
			string text = "";
			UserDirectoryInfo userDirectoryInfo = null;
			using (new SPMonitoredScope("GetGuestUserByEmail-SPSharingUtility.GetGuestUserByEmail", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSharingUtility.GetGuestUserByEmail", TaggingUtilities.ReserveTag(24994263U), TaggingUtilities.ReserveTag(24994264U), TaggingUtilities.ReserveTag(24994265U), SPComponentId.Sharing, SPFeatureId.Sharing_EmailAttestation, SPOperationId.Sharing_EmailAttestation_GetGuestUserByEmail, SPLogType.Engagement, null))
				{
					try
					{
						text = SPSharingUtility.GetPortalUrlForGuestUser(email);
						if (string.IsNullOrEmpty(text))
						{
							ULS.SendTraceTag(24994266U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - can not get portal url for user:{0}.", new object[] { email });
							return null;
						}
						string text2 = string.Format(CultureInfo.InvariantCulture, "{0}/_api/SP.SharingUtility.GetUserDirectoryInfoByEmail(email='{1}')", new object[]
						{
							text,
							SPHttpUtility.UrlKeyValueEncode(email)
						});
						HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(text2));
						httpWebRequest.Method = "GET";
						httpWebRequest.ContentType = "application/json";
						httpWebRequest.Accept = "application/json";
						SPOAuth2BearerCredentials tenantCredentials = null;
						SPSite spsite = ((SPContext.Current != null) ? SPContext.Current.Site : null);
						if (spsite != null)
						{
							SPServiceContext context = SPServiceContext.GetContext(spsite);
							using (new SPServiceContextScope(context))
							{
								SPSecurity.RunWithElevatedPrivileges(delegate
								{
									tenantCredentials = SPOAuth2BearerCredentials.Create();
								});
							}
							tenantCredentials.CrossTenant = true;
							httpWebRequest.PreAuthenticate = true;
							httpWebRequest.Credentials = tenantCredentials;
							httpWebRequest.Timeout = 60000;
							httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
							IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(null, null);
							asyncResult.AsyncWaitHandle.WaitOne();
							using (WebResponse webResponse = httpWebRequest.EndGetResponse(asyncResult))
							{
								HttpWebResponse httpWebResponse = webResponse as HttpWebResponse;
								if (httpWebResponse != null)
								{
									ULS.SendTraceTag(24994267U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - Response received from {0} HttpStatus: {1}:{2}.", new object[]
									{
										text,
										httpWebResponse.StatusCode.ToString(),
										(httpWebResponse.StatusDescription == null) ? "" : httpWebResponse.StatusDescription
									});
									using (Stream responseStream = httpWebResponse.GetResponseStream())
									{
										if (responseStream != null && responseStream.CanRead)
										{
											if (httpWebResponse.StatusCode == HttpStatusCode.OK)
											{
												DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(UserDirectoryInfo));
												userDirectoryInfo = dataContractJsonSerializer.ReadObject(responseStream) as UserDirectoryInfo;
												if (userDirectoryInfo != null)
												{
													ULS.SendTraceTag(24994268U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - found the guest user with email: {0} form tenant {1}. The user's netid is:{2}", new object[] { email, text, userDirectoryInfo.NetId });
												}
												else
												{
													ULS.SendTraceTag(24994269U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - user with email:{0} not found.", new object[] { email });
												}
												spreliabilityMonitor.Success(null);
											}
											else
											{
												string text3 = "";
												using (StreamReader streamReader = new StreamReader(responseStream))
												{
													text3 = streamReader.ReadToEnd();
												}
												ULS.SendTraceTag(24994270U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - GetGuestUserByEmail response status code: {0}, status description: {1}, response string: {2}", new object[]
												{
													httpWebResponse.StatusCode,
													(httpWebResponse.StatusDescription == null) ? "" : httpWebResponse.StatusDescription,
													(text3 == null) ? "" : text3
												});
												spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994271U), "response status code is not OK", null);
											}
										}
										else
										{
											ULS.SendTraceTag(24994272U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail - Unable to read response stream");
											spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994273U), "Unable to read response stream", null);
										}
										goto IL_0441;
									}
								}
								ULS.SendTraceTag(24994274U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail: no response received from portal:{0} for user email:{1}.", new object[] { text, email });
								spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994275U), "no response received", null);
								IL_0441:
								goto IL_047B;
							}
						}
						ULS.SendTraceTag(24994304U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail: context site is null.");
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994305U), "context site is null", null);
						IL_047B:;
					}
					catch (WebException ex)
					{
						ULS.SendTraceTag(24994306U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail: error getting guest user by email:{0} in target tenant:{1}, exception:{2}.", new object[]
						{
							email,
							text,
							ex.ToString()
						});
						if (ex.Status == WebExceptionStatus.Timeout)
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24994307U), ex, null);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994308U), ex, null);
						}
					}
					catch (Exception ex2)
					{
						ULS.SendTraceTag(24994309U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetGuestUserByEmail: error getting guest user by email:{0} in target tenant:{1}, exception:{2}.", new object[]
						{
							email,
							text,
							ex2.ToString()
						});
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994310U), ex2, null);
					}
				}
			}
			return userDirectoryInfo;
		}

		// Token: 0x060133BC RID: 78780 RVA: 0x007624C0 File Offset: 0x007606C0
		internal static bool IsSameGuestUser(string primaryEmail, string otherEmail, string principalName = "")
		{
			bool flag = false;
			if (string.IsNullOrEmpty(primaryEmail) || string.IsNullOrEmpty(otherEmail))
			{
				ULS.SendTraceTag(24646161U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser:primaryEmail or otherEmail is null or empty.");
				return false;
			}
			if (string.Equals(primaryEmail, otherEmail, StringComparison.OrdinalIgnoreCase))
			{
				flag = true;
			}
			else
			{
				string portalUrlForGuestUser = SPSharingUtility.GetPortalUrlForGuestUser(primaryEmail);
				if (!string.IsNullOrEmpty(portalUrlForGuestUser))
				{
					flag = SPSharingUtility.IsSameGuestUser(portalUrlForGuestUser, primaryEmail, otherEmail, principalName);
				}
			}
			ULS.SendTraceTag(24646162U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.IsSameGuestUser: primaryEmail {0} and otherEmail {1} is same user ? {2}.", new object[] { primaryEmail, otherEmail, flag });
			return flag;
		}

		// Token: 0x060133BD RID: 78781 RVA: 0x00762564 File Offset: 0x00760764
		private static bool IsSameGuestUser(string siteSubscriptionPortalUrl, string primaryEmail, string otherEmail, string principalName = "")
		{
			bool flag = false;
			if (string.IsNullOrEmpty(siteSubscriptionPortalUrl))
			{
				ULS.SendTraceTag(24646163U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - siteSubscriptionPortalUrl is null or empty.");
				throw new ArgumentNullException("siteSubscriptionPortalUrl");
			}
			if (string.IsNullOrEmpty(primaryEmail))
			{
				ULS.SendTraceTag(24646164U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - primaryEmail is null or empty.");
				throw new ArgumentNullException("primaryEmail");
			}
			if (string.IsNullOrEmpty(otherEmail))
			{
				ULS.SendTraceTag(24646165U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - otherEmail is null or empty.");
				throw new ArgumentNullException("otherEmail");
			}
			using (new SPMonitoredScope("Check same user by emails-SPSharingUtility.IsSameGuestUser", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				try
				{
					string text;
					if (!SPKillSwitch.IsActivated(SPSharingUtility.QueryDirectoryUserByMultipleFieldsKillSwitchId, "2/9/2018", "QueryDirectoryUserByMultipleFieldsKillSwitch"))
					{
						if (principalName == null)
						{
							principalName = "";
							ULS.SendTraceTag(36234517U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - principalName is null.");
						}
						text = string.Format(CultureInfo.InvariantCulture, "{0}/_api/SP.SharingUtility.ValidateSameUserEmails(primaryEmail='{1}', otherEmail='{2}', principalName='{3}')", new object[]
						{
							siteSubscriptionPortalUrl,
							SPHttpUtility.UrlKeyValueEncode(primaryEmail),
							SPHttpUtility.UrlKeyValueEncode(otherEmail),
							SPHttpUtility.UrlKeyValueEncode(principalName)
						});
					}
					else
					{
						text = string.Format(CultureInfo.InvariantCulture, "{0}/_api/SP.SharingUtility.ValidateSameUserEmails(primaryEmail='{1}', otherEmail='{2}')", new object[]
						{
							siteSubscriptionPortalUrl,
							SPHttpUtility.UrlKeyValueEncode(primaryEmail),
							SPHttpUtility.UrlKeyValueEncode(otherEmail)
						});
					}
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(new Uri(text));
					httpWebRequest.Method = "GET";
					httpWebRequest.ContentType = "application/json";
					httpWebRequest.Accept = "application/json";
					SPOAuth2BearerCredentials tenantCredentials = null;
					SPSite spsite = ((SPContext.Current != null) ? SPContext.Current.Site : null);
					if (spsite != null)
					{
						SPServiceContext context = SPServiceContext.GetContext(spsite);
						using (new SPServiceContextScope(context))
						{
							SPSecurity.RunWithElevatedPrivileges(delegate
							{
								tenantCredentials = SPOAuth2BearerCredentials.Create();
							});
						}
						tenantCredentials.CrossTenant = true;
						httpWebRequest.PreAuthenticate = true;
						httpWebRequest.Credentials = tenantCredentials;
						httpWebRequest.Timeout = 60000;
						httpWebRequest.Headers.Add(HttpRequestHeader.Authorization, "Bearer");
						IAsyncResult asyncResult = httpWebRequest.BeginGetResponse(null, null);
						asyncResult.AsyncWaitHandle.WaitOne();
						using (WebResponse webResponse = httpWebRequest.EndGetResponse(asyncResult))
						{
							HttpWebResponse httpWebResponse = webResponse as HttpWebResponse;
							if (httpWebResponse != null)
							{
								ULS.SendTraceTag(24646166U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - Response received from {0} HttpStatus: {1}:{2}.", new object[]
								{
									siteSubscriptionPortalUrl,
									httpWebResponse.StatusCode.ToString(),
									(httpWebResponse.StatusDescription == null) ? "" : httpWebResponse.StatusDescription
								});
								using (Stream responseStream = httpWebResponse.GetResponseStream())
								{
									if (responseStream != null && responseStream.CanRead)
									{
										if (httpWebResponse.StatusCode == HttpStatusCode.OK)
										{
											DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(ValidateSameUserEmailsResponse));
											ValidateSameUserEmailsResponse validateSameUserEmailsResponse = dataContractJsonSerializer.ReadObject(responseStream) as ValidateSameUserEmailsResponse;
											if (validateSameUserEmailsResponse != null)
											{
												flag = validateSameUserEmailsResponse.Result;
												ULS.SendTraceTag(24646167U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - primaryEmail {0} and otherEmail {1} form tenant {2} is same user? {3}", new object[] { primaryEmail, otherEmail, siteSubscriptionPortalUrl, flag });
											}
											else
											{
												ULS.SendTraceTag(24646168U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - Unable to read response object");
											}
										}
										else
										{
											string text2 = "";
											using (StreamReader streamReader = new StreamReader(responseStream))
											{
												text2 = streamReader.ReadToEnd();
											}
											ULS.SendTraceTag(24646169U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - ValidateSameUserEmails response status code: {0}, status description: {1}, response string: {2}", new object[]
											{
												httpWebResponse.StatusCode,
												(httpWebResponse.StatusDescription == null) ? "" : httpWebResponse.StatusDescription,
												(text2 == null) ? "" : text2
											});
										}
									}
									else
									{
										ULS.SendTraceTag(24646170U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser - Unable to read response stream");
									}
									goto IL_043B;
								}
							}
							ULS.SendTraceTag(24646171U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser: no response received from {0}.", new object[] { siteSubscriptionPortalUrl });
							IL_043B:
							goto IL_045F;
						}
					}
					ULS.SendTraceTag(24646172U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser: context site is null.");
					IL_045F:;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24646173U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.IsSameGuestUser: error validating guest user emails:{0}, {1} in target tenant:{2}, exception:{3}.", new object[]
					{
						primaryEmail,
						otherEmail,
						siteSubscriptionPortalUrl,
						ex.ToString()
					});
				}
			}
			return flag;
		}

		// Token: 0x060133BE RID: 78782 RVA: 0x00762ADC File Offset: 0x00760CDC
		private static string GetPortalUrlForGuestUser(string email)
		{
			if (string.IsNullOrEmpty(email))
			{
				ULS.SendTraceTag(24646174U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetPortalUrlForGuestUser: email is empty or null.");
				return null;
			}
			string text = null;
			using (new SPMonitoredScope("Get guest user portal url by primary email SPSharingUtility.GetPortalUrlForGuestUser", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSharingUtility.GetPortalUrlForGuestUser", TaggingUtilities.ReserveTag(24994311U), TaggingUtilities.ReserveTag(24994312U), TaggingUtilities.ReserveTag(24994313U), SPComponentId.Sharing, SPFeatureId.Sharing_EmailAttestation, SPOperationId.Sharing_EmailAttestation_GetPortalUrlByEmail, SPLogType.Engagement, null))
				{
					try
					{
						if (SPContext.IsCurrentContextInitialized)
						{
							SPSite site = SPContext.Current.Site;
							SPServiceContext context = SPServiceContext.GetContext(site);
							using (new SPServiceContextScope(context))
							{
								DirectorySession directorySession = new DirectorySession(ClientType.TOAACrossTenantUserQuery, DirectorySessionOptions.AllowCrossTenantRequest, null);
								List<KeyValuePair<string, object>> propertyToSearch = new List<KeyValuePair<string, object>>
								{
									new KeyValuePair<string, object>(Microsoft.Office.Server.Directory.User.BuiltInSchema.Properties.Mail, email)
								};
								UserRequestSchema userSchema = new UserRequestSchema();
								userSchema.Properties.Add(Microsoft.Office.Server.Directory.User.BuiltInSchema.Properties.PortalUrl);
								IEnumerable<Microsoft.Office.Server.Directory.User> users = null;
								if (!SPKillSwitch.IsActivated(SPSharingUtility.ElevateForGetPortalUrlKillSwitchId, "3/27/2018", "Sharing_ElevateForGetPortalUrlKillSwitchId"))
								{
									SecurityContext.RunAsProcess(delegate
									{
										users = directorySession.GetUsers(propertyToSearch, MatchOption.Exact, userSchema);
									});
								}
								else
								{
									users = directorySession.GetUsers(propertyToSearch, MatchOption.Exact, userSchema);
								}
								if (users == null || !users.Any<Microsoft.Office.Server.Directory.User>())
								{
									ULS.SendTraceTag(24646175U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetPortalUrlForGuestUser:User not found from federated directory for guest user email: {0}", new object[] { email });
								}
								else
								{
									Microsoft.Office.Server.Directory.User user = users.FirstOrDefault<Microsoft.Office.Server.Directory.User>();
									if (string.IsNullOrEmpty(user.PortalUrl))
									{
										ULS.SendTraceTag(24646176U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetPortalUrlForGuestUser:User PortalUrl Property not retrieved from federated directory for guest user email: {0}, ContextSiteId: {1}, ContextSiteSubscriptionId: {2}", new object[]
										{
											email,
											site.ID.ToString(),
											(site.SiteSubscription == null) ? "" : site.SiteSubscription.Id.Id.ToString()
										});
									}
									else
									{
										text = user.PortalUrl;
										ULS.SendTraceTag(24646177U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetPortalUrlForGuestUser: guest user: {0} portal url: {1}.", new object[] { email, text });
									}
								}
							}
						}
						spreliabilityMonitor.Success(null);
					}
					catch (Exception ex)
					{
						string text2 = string.Format(CultureInfo.InvariantCulture, "SPSharingUtility.GetPortalUrlForGuestUser:Failed to load guest User and Properties. email: '{0}'. Exception: '{1}'", new object[]
						{
							email,
							ex.ToString()
						});
						ULS.SendTraceTag(24646178U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text2);
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24994314U), ex, null);
					}
				}
			}
			return text;
		}

		// Token: 0x060133BF RID: 78783 RVA: 0x00762E68 File Offset: 0x00761068
		[ClientCallableMethod(OperationType = OperationType.Read, RequiredRight = ResourceRight.AllowCrossTenantCall, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true, Internal = true)]
		internal static bool ValidateSameUserEmails(string primaryEmail, string otherEmail, string principalName = "")
		{
			if (!SPClaimsUtility.IsCrossTenantCall())
			{
				ULS.SendTraceTag(24646179U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateSameUserEmails - API was called with a token that is not cross tenant.");
				throw new UnauthorizedAccessException("Only Cross-Tenant calls are allowed for this API");
			}
			ULS.SendTraceTag(36287115U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateSameUserEmails: try to query the user by email:{0} or principal name:{1}. Email to match:{2}.", new object[]
			{
				(primaryEmail == null) ? "" : primaryEmail,
				(principalName == null) ? "" : principalName,
				(otherEmail == null) ? "" : otherEmail
			});
			bool flag = false;
			if (SPSharingUtility.IsCrossTenantUserQueryFlightEnabled())
			{
				if (string.IsNullOrEmpty(primaryEmail))
				{
					ULS.SendTraceTag(24646208U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateSameUserEmails: primaryEmail is null or empty");
					throw new ArgumentNullException("primaryEmail");
				}
				if (string.IsNullOrEmpty(otherEmail))
				{
					ULS.SendTraceTag(24646209U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.ValidateSameUserEmails: otherEmail is null or empty");
					throw new ArgumentNullException("otherEmail");
				}
				if (string.Equals(primaryEmail, otherEmail, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
				}
				else
				{
					Collection<string> userOtherEmailsInDirectory = SPSharingUtility.GetUserOtherEmailsInDirectory(primaryEmail, principalName);
					if (userOtherEmailsInDirectory != null && userOtherEmailsInDirectory.Count > 0)
					{
						ULS.SendTraceTag(24646210U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateSameUserEmails: found {0} other emails for primary email:{1}.", new object[] { userOtherEmailsInDirectory.Count, primaryEmail });
						using (IEnumerator<string> enumerator = userOtherEmailsInDirectory.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								string text = enumerator.Current;
								if (string.Equals(otherEmail, text, StringComparison.OrdinalIgnoreCase) || (text.IndexOf(":") >= 0 && string.Equals(otherEmail, text.Substring(text.IndexOf(":") + 1), StringComparison.OrdinalIgnoreCase)))
								{
									flag = true;
									break;
								}
							}
							goto IL_01A4;
						}
					}
					ULS.SendTraceTag(24646211U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateSameUserEmails: other emails are not found.");
				}
				IL_01A4:
				ULS.SendTraceTag(24646212U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.ValidateSameUserEmails: primaryEmail {0} and otherEmail {1} are from the same user? {2}.", new object[] { primaryEmail, otherEmail, flag });
			}
			else
			{
				ULS.SendTraceTag(24646213U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSharingUtility.ValidateSameUserEmails: flight CrossTenantUserQuery is not enabled.");
			}
			return flag;
		}

		// Token: 0x060133C0 RID: 78784 RVA: 0x00763078 File Offset: 0x00761278
		[ClientCallableMethod(OperationType = OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.RESTful, RequiredRight = ResourceRight.AllowCrossTenantCall, IsBeta = true, Internal = true)]
		internal static UserDirectoryInfo GetUserDirectoryInfoByEmail(string email)
		{
			if (!SPClaimsUtility.IsCrossTenantCall())
			{
				ULS.SendTraceTag(24646214U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserDirectoryInfoByEmail - API was called with a token that is not cross tenant.");
				throw new UnauthorizedAccessException("Only Cross-Tenant calls are allowed for this API");
			}
			UserDirectoryInfo userDirectoryInfo = null;
			if (SPSharingUtility.IsCrossTenantUserQueryFlightEnabled())
			{
				if (string.IsNullOrEmpty(email))
				{
					ULS.SendTraceTag(24646215U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserDirectoryInfoByEmail: email is null or empty");
					throw new ArgumentNullException("email");
				}
				try
				{
					Microsoft.Office.Server.Directory.User userByEmail = SPSharingUtility.GetUserByEmail(email, "");
					if (userByEmail != null)
					{
						ULS.SendTraceTag(24646216U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserDirectoryInfoByEmail: found user with primary email:{0}, user netid:{1}", new object[]
						{
							email,
							(userByEmail.NetId == null) ? "" : userByEmail.NetId
						});
						userDirectoryInfo = new UserDirectoryInfo();
						userDirectoryInfo.Name = userByEmail.DisplayName;
						userDirectoryInfo.NetId = userByEmail.NetId;
						userDirectoryInfo.PrincipalName = userByEmail.PrincipalName;
						userDirectoryInfo.PrimaryEmail = userByEmail.PrimarySMTPAddress;
					}
					else
					{
						ULS.SendTraceTag(24646217U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserDirectoryInfoByEmail: user with email {0} is not found.", new object[] { email });
					}
					return userDirectoryInfo;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(24646218U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserDirectoryInfoByEmail: error getting user by email:{0}, exception:{1}.", new object[]
					{
						email,
						ex.ToString()
					});
					return userDirectoryInfo;
				}
			}
			ULS.SendTraceTag(24646219U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Verbose, "SPSharingUtility.GetUserDirectoryInfoByEmail: flight CrossTenantUserQuery is not enabled.");
			return userDirectoryInfo;
		}

		// Token: 0x060133C1 RID: 78785 RVA: 0x007631E4 File Offset: 0x007613E4
		private static Microsoft.Office.Server.Directory.User GetUserByEmail(string email, string principalName = "")
		{
			if (string.IsNullOrEmpty(email))
			{
				ULS.SendTraceTag(24646220U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserByEmail: email is null or empty");
				throw new ArgumentNullException(email);
			}
			ULS.SendTraceTag(36287116U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetUserByEmail: try to query the user by email:{0} or principal name:{1}.", new object[]
			{
				(email == null) ? "" : email,
				(principalName == null) ? "" : principalName
			});
			IEnumerable<Microsoft.Office.Server.Directory.User> users;
			using (new SPMonitoredScope("Get user by primary email-SPSharingUtility.GetUserByEmail", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter(),
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				ULS.SendTraceTag(24646221U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "Start to get user by email: {0}", new object[] { email });
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPSharingUtility.GetUserByEmail", TaggingUtilities.ReserveTag(24646222U), TaggingUtilities.ReserveTag(24646223U), TaggingUtilities.ReserveTag(24646224U), SPComponentId.Sharing, SPFeatureId.Sharing_EmailAttestation, SPOperationId.Sharing_EmailAttestation_GetUserByEmail, SPLogType.Engagement, null))
				{
					UserRequestSchema userRequestSchema = new UserRequestSchema();
					userRequestSchema.Properties.Add(Microsoft.Office.Server.Directory.User.BuiltInSchema.Properties.DisplayName);
					userRequestSchema.Properties.Add(Microsoft.Office.Server.Directory.User.BuiltInSchema.Properties.ProxyAddresses);
					userRequestSchema.Properties.Add(Microsoft.Office.Server.Directory.User.BuiltInSchema.Properties.NetId);
					userRequestSchema.Properties.Add(Microsoft.Office.Server.Directory.User.BuiltInSchema.Properties.PrincipalName);
					userRequestSchema.Properties.Add(Microsoft.Office.Server.Directory.User.BuiltInSchema.Properties.PrimarySMTPAddress);
					try
					{
						Dictionary<string, object> dictionary = new Dictionary<string, object>();
						if (!SPKillSwitch.IsActivated(SPSharingUtility.QueryDirectoryUserByMultipleFieldsKillSwitchId, "2/9/2018", "QueryDirectoryUserByMultipleFieldsKillSwitch"))
						{
							ULS.SendTraceTag(36234518U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserByEmail: Try to get user by email: {0} or principalName:{1}.", new object[]
							{
								email,
								(principalName == null) ? "" : principalName
							});
							dictionary.Add(DirectoryObject.BuiltInSchema.Properties.Mail, email);
							dictionary.Add(Microsoft.Office.Server.Directory.User.BuiltInSchema.Properties.PrimarySMTPAddress, email);
							Collection<string> collection = new Collection<string> { string.Format(CultureInfo.InvariantCulture, "SMTP:{0}", new object[] { email }) };
							dictionary.Add(Microsoft.Office.Server.Directory.User.BuiltInSchema.Properties.ProxyAddresses, collection);
							if (!string.IsNullOrEmpty(principalName))
							{
								dictionary.Add(Microsoft.Office.Server.Directory.User.BuiltInSchema.Properties.PrincipalName, principalName);
							}
						}
						else
						{
							dictionary.Add(DirectoryObject.BuiltInSchema.Properties.Mail, email);
						}
						DirectorySession directorySession = new DirectorySession(ClientType.TOAACrossTenantUserQuery);
						users = directorySession.GetUsers(dictionary, MatchOption.Exact, userRequestSchema);
					}
					catch (FederatedDirectoryThrottledException ex)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24646225U), ex, null);
						ULS.SendExceptionTag(24646226U, ULSCat.msoulscat_WSS_DocumentSharing, ex, "SPSharingUtility.GetUserByEmail: get user request is throttled by Federated Directory service. Email:{0}.", new object[] { email });
						throw;
					}
					catch (Exception ex2)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(24646227U), ex2, null);
						ULS.SendExceptionTag(24646228U, ULSCat.msoulscat_WSS_DocumentSharing, ex2, "SPSharingUtility.GetUserByEmail: Failed to find user with primary email:{0}.", new object[] { email });
						throw;
					}
					spreliabilityMonitor.Success(null);
				}
			}
			if (users == null || !users.Any<Microsoft.Office.Server.Directory.User>())
			{
				ULS.SendTraceTag(24646229U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserByEmail. User not Found.");
				return null;
			}
			if (users.Count<Microsoft.Office.Server.Directory.User>() > 1)
			{
				ULS.SendTraceTag(24646230U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserByEmail. found {0} users by email: {1}.", new object[]
				{
					users.Count<Microsoft.Office.Server.Directory.User>(),
					email
				});
				throw new InvalidOperationException("Found more than one matching user for user email:" + email);
			}
			ULS.SendTraceTag(24646231U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetUserByEmail. found one user for email: {0}.", new object[] { email });
			return users.First<Microsoft.Office.Server.Directory.User>();
		}

		// Token: 0x060133C2 RID: 78786 RVA: 0x00763628 File Offset: 0x00761828
		private static Collection<string> GetUserOtherEmailsInDirectory(string email, string principalName = "")
		{
			if (string.IsNullOrEmpty(email))
			{
				ULS.SendTraceTag(24646232U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserOtherEmailsInDirectory: email is null or empty");
				throw new ArgumentNullException(email);
			}
			Collection<string> collection = null;
			try
			{
				Microsoft.Office.Server.Directory.User userByEmail = SPSharingUtility.GetUserByEmail(email, principalName);
				if (userByEmail != null)
				{
					collection = userByEmail.ProxyAddresses;
				}
				else
				{
					ULS.SendTraceTag(24646233U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetUserOtherEmailsInDirectory: can not find user with email:{0}.", new object[] { email });
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24646234U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingUtility.GetUserOtherEmailsInDirectory. can not find user by email:{0}, exception:{1}.", new object[]
				{
					email,
					ex.ToString()
				});
			}
			if (collection == null)
			{
				collection = new Collection<string>();
			}
			ULS.SendTraceTag(24646235U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingUtility.GetUserOtherEmailsInDirectory. found {0} other email for user with email:{1}.", new object[] { collection.Count, email });
			return collection;
		}

		// Token: 0x0400C8ED RID: 51437
		private const uint DefaultQueryStringMaxLength = 2048U;

		// Token: 0x0400C8EE RID: 51438
		private static readonly Guid AllowEveryoneExceptExternalUsersClaimKSId = new Guid("EF761090-B372-4DA0-89BE-AAE9D98E01CE");

		// Token: 0x0400C8EF RID: 51439
		internal static readonly Guid QueryDirectoryUserByMultipleFieldsKillSwitchId = new Guid("7A54E9DE-190E-437C-B27B-9E3439870172");

		// Token: 0x0400C8F0 RID: 51440
		private static readonly Guid ElevateForGetPortalUrlKillSwitchId = new Guid("5798F5D3-2944-410E-82C3-3A27E8D9F2A3");

		// Token: 0x0400C8F1 RID: 51441
		private static readonly Guid ResolvePickerEntitiesKSId = new Guid("B380580C-57B3-47C8-9809-552838B8D536");

		// Token: 0x0400C8F2 RID: 51442
		private static readonly Guid LogInvalidTemplateTypeForPreviewerKillSwitchId = new Guid("EE17DD76-3B87-4B61-A9BB-262B9E586981");

		// Token: 0x0400C8F3 RID: 51443
		internal static readonly Guid SupportPictureLibraryPreviewersKillSwitchId = new Guid("D83B8A2F-98A3-40FD-9C9A-C8100F7C6495");

		// Token: 0x0400C8F4 RID: 51444
		private static readonly Guid BlockedUserToBeSharedToOnODBErrorMsgKillSwitchId = new Guid("5357DD4E-B279-46B2-A0AF-DE9D12817996");

		// Token: 0x02001E6C RID: 7788
		internal static class QueryStringKeys
		{
			// Token: 0x0400C8F5 RID: 51445
			internal const string Group = "Group";

			// Token: 0x0400C8F6 RID: 51446
			internal const string RecycleBinLeftNav = "ql";

			// Token: 0x0400C8F7 RID: 51447
			internal const string TabToShow = "tts";

			// Token: 0x0400C8F8 RID: 51448
			internal const string ForSharing = "forSharing";
		}

		// Token: 0x02001E6D RID: 7789
		internal static class Pages
		{
			// Token: 0x0400C8F9 RID: 51449
			internal const string User = "user.aspx";

			// Token: 0x0400C8FA RID: 51450
			internal const string RecycleBin = "RecycleBin.aspx";

			// Token: 0x0400C8FB RID: 51451
			internal const string AdminRecycleBin = "AdminRecycleBin.aspx";

			// Token: 0x0400C8FC RID: 51452
			internal const string MyPermissions = "MyPermissions.aspx";

			// Token: 0x0400C8FD RID: 51453
			internal const string People = "people.aspx";
		}

		// Token: 0x02001E6E RID: 7790
		internal static class Commands
		{
			// Token: 0x0400C8FE RID: 51454
			internal const string DisableLink = "DISABLELINK";

			// Token: 0x0400C8FF RID: 51455
			internal const string CreateLink = "CREATELINK";
		}
	}
}
