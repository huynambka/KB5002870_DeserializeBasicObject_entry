using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Sharing;

internal class DocumentSharingUnknownPrincipal : DocumentSharingPrincipal
{
	private readonly bool m_guestSignInRequired;

	private readonly bool m_includeAnonymousLinksInNotification;

	public bool GuestSignInRequired => m_guestSignInRequired;

	public bool IncludeAnonymousLinksInNotification => m_includeAnonymousLinksInNotification;

	public override UserSharingResult SharingResult => m_userSharingResult;

	public override string LoginName => m_userSharingResult.User;

	public DocumentSharingUnknownPrincipal(Role role, UserSharingResult userSharingResult, bool guestSignInRequired, bool includeAnonymousLinksInNotification)
		: base(role, userSharingResult)
	{
		m_guestSignInRequired = guestSignInRequired;
		m_includeAnonymousLinksInNotification = includeAnonymousLinksInNotification;
	}

	internal override void SetupEmailNotification(List<SPUser> editUsers, List<SPUser> viewUsers, List<string> externalLoginsForView, List<string> externalLoginsForEdit)
	{
		if (SPUtility.IsValidEmailAddress(GetExternalEmailAddress()))
		{
			if (base.SharingRole == Role.View)
			{
				externalLoginsForView.Add(GetExternalEmailAddress());
			}
			else if (base.SharingRole == Role.Edit || base.SharingRole == Role.Owner)
			{
				externalLoginsForEdit.Add(GetExternalEmailAddress());
			}
		}
	}

	private string GetExternalEmailAddress()
	{
		return m_userSharingResult.User;
	}

	public static void AddInvitationsBulk(SPWeb web, SPSecurableObject secObject, List<DocumentSharingUnknownPrincipal> unknownPrincipalDataAggregatorList, bool allowExternalSharing, string customMessage)
	{
		AddInvitationsBulk(web, secObject, unknownPrincipalDataAggregatorList, allowExternalSharing, customMessage, sendServerManagedNotification: true);
	}

	public static void AddInvitationsBulk(SPWeb web, SPSecurableObject secObject, List<DocumentSharingUnknownPrincipal> unknownPrincipalDataAggregatorList, bool allowExternalSharing, string customMessage, bool sendServerManagedNotification)
	{
		SPListItem item = secObject as SPListItem;
		SPWeb sPWeb = secObject as SPWeb;
		if ((item == null && sPWeb == null) || !allowExternalSharing || !SPSharingSettingsManager.IsShareByEmailAllowed(secObject))
		{
			foreach (DocumentSharingUnknownPrincipal unknownPrincipalDataAggregator in unknownPrincipalDataAggregatorList)
			{
				unknownPrincipalDataAggregator.InitializeShouldSendEmailNotification(shouldSendEmailNotification: false);
				unknownPrincipalDataAggregator.SharingResult.Status = false;
				if (!SPSharingSettingsManager.IsExternalSharingAllowedByDLP(item))
				{
					unknownPrincipalDataAggregator.SharingResult.Message = SPResource.GetString("GuestAccessPolicyConflict");
				}
				else
				{
					unknownPrincipalDataAggregator.SharingResult.Message = "DocumentSharing.GrantPermissionBulk: " + SPResource.GetString("GuestAccessNotSupported", unknownPrincipalDataAggregator.SharingResult.User);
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
			SPSiteSubscriptionSharingSettings siteSubscriptionSharingSettings = ((web != null && web.Site != null && web.Site.SiteSubscription != null) ? web.Site.SiteSubscription.SharingSettings : null);
			int num = 0;
			foreach (DocumentSharingUnknownPrincipal unknownPrincipalDataAggregator2 in unknownPrincipalDataAggregatorList)
			{
				if (SPUtility.IsValidEmailAddress(unknownPrincipalDataAggregator2.GetExternalEmailAddress()) && (unknownPrincipalDataAggregator2.GuestSignInRequired || unknownPrincipalDataAggregator2.IncludeAnonymousLinksInNotification))
				{
					num++;
				}
			}
			ULS.SendTraceTag(36487567u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingUnknownPrincipal.AddInvitationsBulk: validating external sharing throttle limit");
			SPSharingUtility.ValidateExternalSharingThrottleSettings(num, siteSubscriptionSharingSettings);
		}
		int invitedExternalUsersCount = 0;
		foreach (DocumentSharingUnknownPrincipal dspda in unknownPrincipalDataAggregatorList)
		{
			dspda.InitializeShouldSendEmailNotification(shouldSendEmailNotification: false);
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
							using SPSite sPSite = new SPSite(web.Site.ID);
							using SPWeb sPWeb2 = sPSite.OpenWeb(web.ID);
							bool fixAccessRequestListIfNeeded = SPContext.Current != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FixAccessRequestList);
							SPAccessRequestList sPAccessRequestList = new SPAccessRequestList(sPWeb2.FirstUniqueAncestorWeb, createIfAbsent: true, fixAccessRequestListIfNeeded);
							if (sPAccessRequestList != null)
							{
								SPRoleDefinition sPRoleDefinition = SPDocumentSharingManager.GetRoleDefinitionFromWeb(web, dspda.SharingRole);
								if (sPRoleDefinition == null && dspda.SharingRole == Role.Review)
								{
									SPStandardRoleInformation standardRoleDefinitions = SPStandardRoleInformation.GetStandardRoleDefinitions(web);
									sPRoleDefinition = standardRoleDefinitions.EnsureReviewer();
								}
								if (item != null)
								{
									IEnumerable<SPInvitationCreationResult> source = sPAccessRequestList.AddPendingInvitation(item, SPContext.Current.Web.CurrentUser, toEmailAddress, null, sPRoleDefinition, dspda.IncludeAnonymousLinksInNotification, null, customMessage, null, sendServerManagedNotification);
									if (source.Count() == 0)
									{
										dspda.SharingResult.Status = false;
									}
									else
									{
										dspda.SharingResult.Status = source.Last().Succeeded;
										dspda.SharingResult.InvitationLink = source.Last().InvitationLink;
										if (isExternalSharingThrottleFlightEnabled)
										{
											invitedExternalUsersCount++;
										}
									}
								}
								else
								{
									SPSharingHelper sPSharingHelper = new SPSharingHelper(AclUIMode.WEB, web, null, web, additivePermission: true);
									IEnumerable<SPInvitationCreationResult> source2 = sPAccessRequestList.AddPendingInvitation(web, null, null, web.CurrentUser, toEmailAddress, sPSharingHelper.SharingGroup(dspda.SharingRole), sPRoleDefinition, includeAnonymousLink: false, SPResource.GetString(CultureInfo.CurrentCulture, "ACLInviteDefaultSubject", web.CurrentUser.Name, web.Title), customMessage, null, sendServerManagedNotification);
									if (source2.Count() == 0)
									{
										dspda.SharingResult.Status = false;
									}
									else
									{
										dspda.SharingResult.Status = source2.Last().Succeeded;
										dspda.SharingResult.InvitationLink = source2.Last().InvitationLink;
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
						});
					}
					catch (Exception ex)
					{
						dspda.SetSharingResultFailure();
						ULS.SendTraceTag(7094430u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "{0}.GrantPermissionBulk:{1}:{2}", "DocumentSharing", ex.Message, ex.ToString());
					}
					if (!dspda.SharingResult.Status)
					{
						dspda.SharingResult.Message = "DocumentSharing: " + SPResource.GetString("ShareByEmailFailure", dspda.GetExternalEmailAddress());
					}
				}
				else if (dspda.IncludeAnonymousLinksInNotification)
				{
					dspda.SharingResult.Status = true;
					dspda.InitializeShouldSendEmailNotification(shouldSendEmailNotification: true);
					if (isExternalSharingThrottleFlightEnabled)
					{
						invitedExternalUsersCount++;
					}
				}
				else
				{
					dspda.SharingResult.Status = false;
					dspda.SharingResult.Message = "DocumentSharing: " + SPResource.GetString("UnknownRecipient", dspda.GetExternalEmailAddress());
				}
			}
			else
			{
				dspda.SharingResult.Status = false;
				dspda.SharingResult.Message = "DocumentSharing: " + SPResource.GetString("InvalidEmailForGuestUser", dspda.GetExternalEmailAddress());
			}
		}
		if (isExternalSharingThrottleFlightEnabled && invitedExternalUsersCount > 0)
		{
			SPAggregateResourceTally.ChargeCurrent(SPResourceKind.ExternalSharingInvitationEmails, invitedExternalUsersCount);
			ULS.SendTraceTag(36487568u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "DocumentSharingUnknownPrincipal.AddInvitationsBulk: {0} new invited external users counted.", invitedExternalUsersCount);
		}
	}
}
