using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E1B RID: 7707
	internal class DocumentSharingUnknownPrincipal : DocumentSharingPrincipal
	{
		// Token: 0x06012FB1 RID: 77745 RVA: 0x0074D7FC File Offset: 0x0074B9FC
		public DocumentSharingUnknownPrincipal(Role role, UserSharingResult userSharingResult, bool guestSignInRequired, bool includeAnonymousLinksInNotification)
			: base(role, userSharingResult)
		{
			this.m_guestSignInRequired = guestSignInRequired;
			this.m_includeAnonymousLinksInNotification = includeAnonymousLinksInNotification;
		}

		// Token: 0x17005B82 RID: 23426
		// (get) Token: 0x06012FB2 RID: 77746 RVA: 0x0074D815 File Offset: 0x0074BA15
		public bool GuestSignInRequired
		{
			get
			{
				return this.m_guestSignInRequired;
			}
		}

		// Token: 0x17005B83 RID: 23427
		// (get) Token: 0x06012FB3 RID: 77747 RVA: 0x0074D81D File Offset: 0x0074BA1D
		public bool IncludeAnonymousLinksInNotification
		{
			get
			{
				return this.m_includeAnonymousLinksInNotification;
			}
		}

		// Token: 0x17005B84 RID: 23428
		// (get) Token: 0x06012FB4 RID: 77748 RVA: 0x0074D825 File Offset: 0x0074BA25
		public override UserSharingResult SharingResult
		{
			get
			{
				return this.m_userSharingResult;
			}
		}

		// Token: 0x06012FB5 RID: 77749 RVA: 0x0074D830 File Offset: 0x0074BA30
		internal override void SetupEmailNotification(List<SPUser> editUsers, List<SPUser> viewUsers, List<string> externalLoginsForView, List<string> externalLoginsForEdit)
		{
			if (SPUtility.IsValidEmailAddress(this.GetExternalEmailAddress()))
			{
				if (base.SharingRole == Role.View)
				{
					externalLoginsForView.Add(this.GetExternalEmailAddress());
					return;
				}
				if (base.SharingRole == Role.Edit || base.SharingRole == Role.Owner)
				{
					externalLoginsForEdit.Add(this.GetExternalEmailAddress());
				}
			}
		}

		// Token: 0x17005B85 RID: 23429
		// (get) Token: 0x06012FB6 RID: 77750 RVA: 0x0074D87F File Offset: 0x0074BA7F
		public override string LoginName
		{
			get
			{
				return this.m_userSharingResult.User;
			}
		}

		// Token: 0x06012FB7 RID: 77751 RVA: 0x0074D88C File Offset: 0x0074BA8C
		private string GetExternalEmailAddress()
		{
			return this.m_userSharingResult.User;
		}

		// Token: 0x06012FB8 RID: 77752 RVA: 0x0074D899 File Offset: 0x0074BA99
		public static void AddInvitationsBulk(SPWeb web, SPSecurableObject secObject, List<DocumentSharingUnknownPrincipal> unknownPrincipalDataAggregatorList, bool allowExternalSharing, string customMessage)
		{
			DocumentSharingUnknownPrincipal.AddInvitationsBulk(web, secObject, unknownPrincipalDataAggregatorList, allowExternalSharing, customMessage, true);
		}

		// Token: 0x06012FB9 RID: 77753 RVA: 0x0074DC24 File Offset: 0x0074BE24
		public static void AddInvitationsBulk(SPWeb web, SPSecurableObject secObject, List<DocumentSharingUnknownPrincipal> unknownPrincipalDataAggregatorList, bool allowExternalSharing, string customMessage, bool sendServerManagedNotification)
		{
			SPListItem item = secObject as SPListItem;
			SPWeb spweb = secObject as SPWeb;
			bool flag = (item == null && spweb == null) || !allowExternalSharing || !SPSharingSettingsManager.IsShareByEmailAllowed(secObject);
			if (flag)
			{
				foreach (DocumentSharingUnknownPrincipal documentSharingUnknownPrincipal in unknownPrincipalDataAggregatorList)
				{
					documentSharingUnknownPrincipal.InitializeShouldSendEmailNotification(false);
					documentSharingUnknownPrincipal.SharingResult.Status = false;
					if (!SPSharingSettingsManager.IsExternalSharingAllowedByDLP(item))
					{
						documentSharingUnknownPrincipal.SharingResult.Message = SPResource.GetString("GuestAccessPolicyConflict", new object[0]);
					}
					else
					{
						documentSharingUnknownPrincipal.SharingResult.Message = "DocumentSharing.GrantPermissionBulk: " + SPResource.GetString("GuestAccessNotSupported", new object[] { documentSharingUnknownPrincipal.SharingResult.User });
					}
				}
				return;
			}
			if (unknownPrincipalDataAggregatorList != null && unknownPrincipalDataAggregatorList.Count > 0)
			{
				SPUserEngagement.WriteLog("AddInvitationsBulkExternalEmailCount", new Dictionary<string, object> { { "ExternalEmailCount", unknownPrincipalDataAggregatorList.Count } });
			}
			bool isExternalSharingThrottleFlightEnabled = SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ExternalSharingThrottle);
			if (isExternalSharingThrottleFlightEnabled && unknownPrincipalDataAggregatorList != null && unknownPrincipalDataAggregatorList.Count > 0)
			{
				SPSiteSubscriptionSharingSettings spsiteSubscriptionSharingSettings = ((web != null && web.Site != null && web.Site.SiteSubscription != null) ? web.Site.SiteSubscription.SharingSettings : null);
				int num = 0;
				foreach (DocumentSharingUnknownPrincipal documentSharingUnknownPrincipal2 in unknownPrincipalDataAggregatorList)
				{
					if (SPUtility.IsValidEmailAddress(documentSharingUnknownPrincipal2.GetExternalEmailAddress()) && (documentSharingUnknownPrincipal2.GuestSignInRequired || documentSharingUnknownPrincipal2.IncludeAnonymousLinksInNotification))
					{
						num++;
					}
				}
				ULS.SendTraceTag(36487567U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingUnknownPrincipal.AddInvitationsBulk: validating external sharing throttle limit");
				SPSharingUtility.ValidateExternalSharingThrottleSettings(num, spsiteSubscriptionSharingSettings);
			}
			int invitedExternalUsersCount = 0;
			using (List<DocumentSharingUnknownPrincipal>.Enumerator enumerator3 = unknownPrincipalDataAggregatorList.GetEnumerator())
			{
				while (enumerator3.MoveNext())
				{
					DocumentSharingUnknownPrincipal dspda = enumerator3.Current;
					dspda.InitializeShouldSendEmailNotification(false);
					if (SPUtility.IsValidEmailAddress(dspda.GetExternalEmailAddress()))
					{
						if (dspda.GuestSignInRequired)
						{
							List<string> toEmailAddress = new List<string>();
							toEmailAddress.Add(dspda.GetExternalEmailAddress());
							try
							{
								SPSecurity.RunWithElevatedPrivileges(delegate
								{
									using (SPSite spsite = new SPSite(web.Site.ID))
									{
										using (SPWeb spweb2 = spsite.OpenWeb(web.ID))
										{
											bool flag2 = SPContext.Current != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FixAccessRequestList);
											SPAccessRequestList spaccessRequestList = new SPAccessRequestList(spweb2.FirstUniqueAncestorWeb, true, flag2);
											if (spaccessRequestList != null)
											{
												SPRoleDefinition sproleDefinition = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, dspda.SharingRole);
												if (sproleDefinition == null && dspda.SharingRole == Role.Review)
												{
													SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(web);
													sproleDefinition = standardRoleDefinitions.EnsureReviewer();
												}
												if (item != null)
												{
													IEnumerable<SPInvitationCreationResult> enumerable = spaccessRequestList.AddPendingInvitation(item, SPContext.Current.Web.CurrentUser, toEmailAddress, null, sproleDefinition, dspda.IncludeAnonymousLinksInNotification, null, customMessage, null, sendServerManagedNotification);
													if (enumerable.Count<SPInvitationCreationResult>() == 0)
													{
														dspda.SharingResult.Status = false;
													}
													else
													{
														dspda.SharingResult.Status = enumerable.Last<SPInvitationCreationResult>().Succeeded;
														dspda.SharingResult.InvitationLink = enumerable.Last<SPInvitationCreationResult>().InvitationLink;
														if (isExternalSharingThrottleFlightEnabled)
														{
															invitedExternalUsersCount++;
														}
													}
												}
												else
												{
													SPSharingHelper spsharingHelper = new SPSharingHelper(AclUIMode.WEB, web, null, web, true);
													IEnumerable<SPInvitationCreationResult> enumerable2 = spaccessRequestList.AddPendingInvitation(web, null, null, web.CurrentUser, toEmailAddress, spsharingHelper.SharingGroup(dspda.SharingRole), sproleDefinition, false, SPResource.GetString(CultureInfo.CurrentCulture, "ACLInviteDefaultSubject", new object[]
													{
														web.CurrentUser.Name,
														web.Title
													}), customMessage, null, sendServerManagedNotification);
													if (enumerable2.Count<SPInvitationCreationResult>() == 0)
													{
														dspda.SharingResult.Status = false;
													}
													else
													{
														dspda.SharingResult.Status = enumerable2.Last<SPInvitationCreationResult>().Succeeded;
														dspda.SharingResult.InvitationLink = enumerable2.Last<SPInvitationCreationResult>().InvitationLink;
														if (isExternalSharingThrottleFlightEnabled)
														{
															invitedExternalUsersCount++;
														}
													}
												}
											}
											else
											{
												dspda.SharingResult.Status = false;
											}
										}
									}
								});
							}
							catch (Exception ex)
							{
								dspda.SetSharingResultFailure();
								ULS.SendTraceTag(7094430U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.GrantPermissionBulk:{1}:{2}", new object[]
								{
									"DocumentSharing",
									ex.Message,
									ex.ToString()
								});
							}
							if (!dspda.SharingResult.Status)
							{
								dspda.SharingResult.Message = "DocumentSharing: " + SPResource.GetString("ShareByEmailFailure", new object[] { dspda.GetExternalEmailAddress() });
							}
						}
						else if (dspda.IncludeAnonymousLinksInNotification)
						{
							dspda.SharingResult.Status = true;
							dspda.InitializeShouldSendEmailNotification(true);
							if (isExternalSharingThrottleFlightEnabled)
							{
								invitedExternalUsersCount++;
							}
						}
						else
						{
							dspda.SharingResult.Status = false;
							dspda.SharingResult.Message = "DocumentSharing: " + SPResource.GetString("UnknownRecipient", new object[] { dspda.GetExternalEmailAddress() });
						}
					}
					else
					{
						dspda.SharingResult.Status = false;
						dspda.SharingResult.Message = "DocumentSharing: " + SPResource.GetString("InvalidEmailForGuestUser", new object[] { dspda.GetExternalEmailAddress() });
					}
				}
			}
			if (isExternalSharingThrottleFlightEnabled && invitedExternalUsersCount > 0)
			{
				SPAggregateResourceTally.ChargeCurrent(SPResourceKind.ExternalSharingInvitationEmails, invitedExternalUsersCount);
				ULS.SendTraceTag(36487568U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingUnknownPrincipal.AddInvitationsBulk: {0} new invited external users counted.", new object[] { invitedExternalUsersCount });
			}
		}

		// Token: 0x0400C710 RID: 50960
		private readonly bool m_guestSignInRequired;

		// Token: 0x0400C711 RID: 50961
		private readonly bool m_includeAnonymousLinksInNotification;
	}
}
