using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001CFB RID: 7419
	internal class SPAppRequest
	{
		// Token: 0x1700591A RID: 22810
		// (get) Token: 0x06012566 RID: 75110 RVA: 0x00709F67 File Offset: 0x00708167
		// (set) Token: 0x06012567 RID: 75111 RVA: 0x00709F6F File Offset: 0x0070816F
		internal Guid RequestID { get; set; }

		// Token: 0x1700591B RID: 22811
		// (get) Token: 0x06012568 RID: 75112 RVA: 0x00709F78 File Offset: 0x00708178
		// (set) Token: 0x06012569 RID: 75113 RVA: 0x00709F80 File Offset: 0x00708180
		internal string AssetID { get; set; }

		// Token: 0x1700591C RID: 22812
		// (get) Token: 0x0601256A RID: 75114 RVA: 0x00709F89 File Offset: 0x00708189
		// (set) Token: 0x0601256B RID: 75115 RVA: 0x00709F91 File Offset: 0x00708191
		internal Guid ProductID { get; set; }

		// Token: 0x1700591D RID: 22813
		// (get) Token: 0x0601256C RID: 75116 RVA: 0x00709F9A File Offset: 0x0070819A
		// (set) Token: 0x0601256D RID: 75117 RVA: 0x00709FA2 File Offset: 0x007081A2
		internal string BillingMarket { get; set; }

		// Token: 0x1700591E RID: 22814
		// (get) Token: 0x0601256E RID: 75118 RVA: 0x00709FAB File Offset: 0x007081AB
		// (set) Token: 0x0601256F RID: 75119 RVA: 0x00709FB3 File Offset: 0x007081B3
		internal string ContentMarket { get; set; }

		// Token: 0x1700591F RID: 22815
		// (get) Token: 0x06012570 RID: 75120 RVA: 0x00709FBC File Offset: 0x007081BC
		// (set) Token: 0x06012571 RID: 75121 RVA: 0x00709FC4 File Offset: 0x007081C4
		internal string Title { get; set; }

		// Token: 0x17005920 RID: 22816
		// (get) Token: 0x06012572 RID: 75122 RVA: 0x00709FCD File Offset: 0x007081CD
		// (set) Token: 0x06012573 RID: 75123 RVA: 0x00709FD5 File Offset: 0x007081D5
		internal string ThumbnailUrl { get; set; }

		// Token: 0x17005921 RID: 22817
		// (get) Token: 0x06012574 RID: 75124 RVA: 0x00709FDE File Offset: 0x007081DE
		// (set) Token: 0x06012575 RID: 75125 RVA: 0x00709FE6 File Offset: 0x007081E6
		internal int Seats { get; set; }

		// Token: 0x17005922 RID: 22818
		// (get) Token: 0x06012576 RID: 75126 RVA: 0x00709FEF File Offset: 0x007081EF
		// (set) Token: 0x06012577 RID: 75127 RVA: 0x00709FF7 File Offset: 0x007081F7
		internal bool IsSiteLicense { get; set; }

		// Token: 0x17005923 RID: 22819
		// (get) Token: 0x06012578 RID: 75128 RVA: 0x0070A000 File Offset: 0x00708200
		// (set) Token: 0x06012579 RID: 75129 RVA: 0x0070A008 File Offset: 0x00708208
		internal string Justification { get; set; }

		// Token: 0x17005924 RID: 22820
		// (get) Token: 0x0601257A RID: 75130 RVA: 0x0070A011 File Offset: 0x00708211
		// (set) Token: 0x0601257B RID: 75131 RVA: 0x0070A019 File Offset: 0x00708219
		internal SPAppRequestStatus Status { get; set; }

		// Token: 0x17005925 RID: 22821
		// (get) Token: 0x0601257C RID: 75132 RVA: 0x0070A022 File Offset: 0x00708222
		// (set) Token: 0x0601257D RID: 75133 RVA: 0x0070A02A File Offset: 0x0070822A
		internal string ApproverComments { get; set; }

		// Token: 0x17005926 RID: 22822
		// (get) Token: 0x0601257E RID: 75134 RVA: 0x0070A033 File Offset: 0x00708233
		// (set) Token: 0x0601257F RID: 75135 RVA: 0x0070A03B File Offset: 0x0070823B
		internal SPUser RequestedBy { get; set; }

		// Token: 0x17005927 RID: 22823
		// (get) Token: 0x06012580 RID: 75136 RVA: 0x0070A044 File Offset: 0x00708244
		// (set) Token: 0x06012581 RID: 75137 RVA: 0x0070A04C File Offset: 0x0070824C
		internal DateTime RequestedDate { get; set; }

		// Token: 0x17005928 RID: 22824
		// (get) Token: 0x06012582 RID: 75138 RVA: 0x0070A055 File Offset: 0x00708255
		// (set) Token: 0x06012583 RID: 75139 RVA: 0x0070A05D File Offset: 0x0070825D
		internal string ApproverName { get; private set; }

		// Token: 0x17005929 RID: 22825
		// (get) Token: 0x06012584 RID: 75140 RVA: 0x0070A066 File Offset: 0x00708266
		// (set) Token: 0x06012585 RID: 75141 RVA: 0x0070A06E File Offset: 0x0070826E
		internal string PermissionXml { get; set; }

		// Token: 0x1700592A RID: 22826
		// (get) Token: 0x06012586 RID: 75142 RVA: 0x0070A077 File Offset: 0x00708277
		// (set) Token: 0x06012587 RID: 75143 RVA: 0x0070A07F File Offset: 0x0070827F
		internal Guid InstallationSiteId { get; set; }

		// Token: 0x1700592B RID: 22827
		// (get) Token: 0x06012588 RID: 75144 RVA: 0x0070A088 File Offset: 0x00708288
		// (set) Token: 0x06012589 RID: 75145 RVA: 0x0070A090 File Offset: 0x00708290
		internal Guid InstallationWebId { get; set; }

		// Token: 0x1700592C RID: 22828
		// (get) Token: 0x0601258A RID: 75146 RVA: 0x0070A099 File Offset: 0x00708299
		// (set) Token: 0x0601258B RID: 75147 RVA: 0x0070A0A1 File Offset: 0x007082A1
		internal int Catalog { get; set; }

		// Token: 0x1700592D RID: 22829
		// (get) Token: 0x0601258C RID: 75148 RVA: 0x0070A0AA File Offset: 0x007082AA
		// (set) Token: 0x0601258D RID: 75149 RVA: 0x0070A0B2 File Offset: 0x007082B2
		internal SPUser ApprovedBy
		{
			get
			{
				return this.approvedBy;
			}
			set
			{
				this.approvedBy = value;
				if (this.approvedBy != null)
				{
					this.ApproverName = this.approvedBy.Name;
				}
			}
		}

		// Token: 0x0601258E RID: 75150 RVA: 0x0070A0D4 File Offset: 0x007082D4
		internal SPAppRequest()
		{
		}

		// Token: 0x0601258F RID: 75151 RVA: 0x0070A0DC File Offset: 0x007082DC
		internal SPAppRequest(SPListItem listItem)
		{
			SPAppRequest.CheckContentType(listItem);
			this.RequestID = listItem.UniqueId;
			this.AssetID = listItem[GuidConstants.AssetIDFieldID] as string;
			this.BillingMarket = listItem[GuidConstants.AppBillingMarketFieldID] as string;
			this.ContentMarket = listItem[GuidConstants.AppContentMarketFieldID] as string;
			this.Title = listItem[GuidConstants.TitleFieldID] as string;
			this.ThumbnailUrl = SPCorporateCuratedGalleryHelper.GetUrlStringFromUrlField(listItem, GuidConstants.ThumbnailUrlFieldID);
			object obj = listItem[GuidConstants.AppRequestSeatsFieldID];
			this.Seats = ((obj == null) ? 0 : ((int)obj));
			this.IsSiteLicense = (bool)listItem[GuidConstants.AppRequestsIsSiteLicenseFieldID];
			this.Justification = listItem[GuidConstants.AppRequestJustificationFieldID] as string;
			this.ApprovedBy = SPAppRequest.ReadUserField(listItem, GuidConstants.AppRequestApprovedByFieldID);
			this.ApproverComments = listItem[GuidConstants.AppRequestApproverCommentsFieldID] as string;
			this.RequestedBy = SPAppRequest.ReadUserField(listItem, GuidConstants.AppRequesterFieldID);
			this.RequestedDate = SPCorporateCuratedGalleryHelper.ReadDateTimeFromDateTimeField(listItem, SPBuiltInFieldId.Created_x0020_Date);
			this.ReadProductID(listItem);
			this.ReadRequestStatusFromListItem(listItem);
			this.PermissionXml = listItem[GuidConstants.AppRequestPermissionXMLFieldID] as string;
			Guid guid = Guid.Empty;
			SPCorporateCuratedGalleryHelper.TryReadGuidFromField(listItem, GuidConstants.AppRequestInstallationSiteIdFieldID, out guid);
			this.InstallationSiteId = guid;
			guid = Guid.Empty;
			SPCorporateCuratedGalleryHelper.TryReadGuidFromField(listItem, GuidConstants.AppRequestInstallationWebIdFieldID, out guid);
			this.InstallationWebId = guid;
			object obj2 = listItem[GuidConstants.AppRequestCatalogFieldID];
			this.Catalog = ((obj2 == null) ? 0 : ((int)obj2));
		}

		// Token: 0x06012590 RID: 75152 RVA: 0x0070A278 File Offset: 0x00708478
		internal static void CopyTo(SPAppRequest appRequest, SPListItem listItem)
		{
			listItem[GuidConstants.AssetIDFieldID] = appRequest.AssetID;
			listItem[GuidConstants.AppBillingMarketFieldID] = appRequest.BillingMarket;
			listItem[GuidConstants.AppContentMarketFieldID] = appRequest.ContentMarket;
			listItem[GuidConstants.TitleFieldID] = appRequest.Title;
			listItem[GuidConstants.ThumbnailUrlFieldID] = appRequest.ThumbnailUrl;
			listItem[GuidConstants.AppRequestJustificationFieldID] = appRequest.Justification;
			listItem[GuidConstants.ProductIDFieldID] = appRequest.ProductID;
			listItem[GuidConstants.AppRequestStatusFieldID] = appRequest.GetStatusAsLocalizedText(listItem.Web.Language);
			if (appRequest.RequestedBy != null)
			{
				listItem[GuidConstants.AppRequesterFieldID] = new SPFieldUserValue(listItem.Web, appRequest.RequestedBy.ID, appRequest.RequestedBy.LoginName);
			}
			if (appRequest.ApprovedBy != null)
			{
				listItem[GuidConstants.AppRequestApprovedByFieldID] = appRequest.ApprovedBy;
			}
			listItem[GuidConstants.AppRequestApproverCommentsFieldID] = appRequest.ApproverComments;
			listItem[GuidConstants.AppRequestsIsSiteLicenseFieldID] = appRequest.IsSiteLicense;
			if (appRequest.IsSiteLicense)
			{
				listItem[GuidConstants.AppRequestSeatsFieldID] = null;
			}
			else
			{
				listItem[GuidConstants.AppRequestSeatsFieldID] = appRequest.Seats;
			}
			if (SPAppRequestsAccessor.DoesListHavePermissionFlowSchema(listItem.ListItems.List))
			{
				if (appRequest.PermissionXml != null)
				{
					listItem[GuidConstants.AppRequestPermissionXMLFieldID] = appRequest.PermissionXml;
				}
				listItem[GuidConstants.AppRequestInstallationSiteIdFieldID] = appRequest.InstallationSiteId;
				listItem[GuidConstants.AppRequestInstallationWebIdFieldID] = appRequest.InstallationWebId;
				listItem[GuidConstants.AppRequestCatalogFieldID] = appRequest.Catalog;
			}
		}

		// Token: 0x06012591 RID: 75153 RVA: 0x0070A42A File Offset: 0x0070862A
		internal string GetStatusAsLocalizedText(CultureInfo cultureInfo)
		{
			return this.GetStatusAsLocalizedText((uint)cultureInfo.LCID);
		}

		// Token: 0x06012592 RID: 75154 RVA: 0x0070A438 File Offset: 0x00708638
		internal string GetSeatsAsLocalizedText(CultureInfo cultureInfo)
		{
			if (this.IsSiteLicense)
			{
				return SPResource.GetString(cultureInfo, "AppRequests_SeatsDescriptionForSiteLicense", new object[0]);
			}
			return this.Seats.ToString(cultureInfo);
		}

		// Token: 0x06012593 RID: 75155 RVA: 0x0070A46E File Offset: 0x0070866E
		private static void CheckContentType(SPListItem listItem)
		{
			if (!SPCorporateCuratedGalleryHelper.CheckContentType(listItem, "0x0112"))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_InvalidContentType", new object[0]));
			}
		}

		// Token: 0x06012594 RID: 75156 RVA: 0x0070A498 File Offset: 0x00708698
		private void ReadRequestStatusFromListItem(SPListItem listItem)
		{
			string text = listItem[GuidConstants.AppRequestStatusFieldID] as string;
			SPAppRequestStatus spappRequestStatus = SPAppRequestStatus.NewRequest;
			if (string.IsNullOrWhiteSpace(text))
			{
				this.HandleInvalidStatus(text);
			}
			else if (SPAppRequest.Matches(text, "$Resources:core,Marketplace_AppRequestStatus_New;", listItem.Web))
			{
				spappRequestStatus = SPAppRequestStatus.NewRequest;
			}
			else if (SPAppRequest.Matches(text, "$Resources:core,Marketplace_AppRequestStatus_Pending;", listItem.Web))
			{
				spappRequestStatus = SPAppRequestStatus.Pending;
			}
			else if (SPAppRequest.Matches(text, "$Resources:core,Marketplace_AppRequestStatus_PendingPermission;", listItem.Web))
			{
				spappRequestStatus = SPAppRequestStatus.PendingPermission;
			}
			else if (SPAppRequest.Matches(text, "$Resources:core,Marketplace_AppRequestStatus_Approved;", listItem.Web))
			{
				spappRequestStatus = SPAppRequestStatus.Approved;
			}
			else if (SPAppRequest.Matches(text, "$Resources:core,Marketplace_AppRequestStatus_Declined;", listItem.Web))
			{
				spappRequestStatus = SPAppRequestStatus.Declined;
			}
			else if (SPAppRequest.Matches(text, "$Resources:core,Marketplace_AppRequestStatus_Canceled;", listItem.Web))
			{
				spappRequestStatus = SPAppRequestStatus.Canceled;
			}
			else if (SPAppRequest.Matches(text, "$Resources:core,Marketplace_AppRequestStatus_ApproveClosed;", listItem.Web))
			{
				spappRequestStatus = SPAppRequestStatus.ApproveClosed;
			}
			else if (SPAppRequest.Matches(text, "$Resources:core,Marketplace_AppRequestStatus_DeclineClosed;", listItem.Web))
			{
				spappRequestStatus = SPAppRequestStatus.DeclineClosed;
			}
			else
			{
				this.HandleInvalidStatus(text);
			}
			this.Status = spappRequestStatus;
		}

		// Token: 0x06012595 RID: 75157 RVA: 0x0070A5A0 File Offset: 0x007087A0
		private static bool Matches(string statusAsString, string statusDisplayNameToken, SPWeb web)
		{
			string localizedString = SPUtility.GetLocalizedString(statusDisplayNameToken, "core", web.Language);
			return string.Compare(statusAsString, localizedString, true, web.LanguageCulture) == 0;
		}

		// Token: 0x06012596 RID: 75158 RVA: 0x0070A5D0 File Offset: 0x007087D0
		private void HandleInvalidStatus(string statusAsLocalizedString)
		{
			ULS.SendTraceTag(1980510U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid App Request Status: {0}", new object[] { statusAsLocalizedString });
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_InvalidRequestStatus", new object[] { statusAsLocalizedString }));
		}

		// Token: 0x06012597 RID: 75159 RVA: 0x0070A61F File Offset: 0x0070881F
		private string GetStatusAsLocalizedText(uint locale)
		{
			return SPAppRequest.GetStatusAsLocalizedText(locale, this.Status);
		}

		// Token: 0x06012598 RID: 75160 RVA: 0x0070A630 File Offset: 0x00708830
		internal static string GetStatusAsLocalizedText(uint locale, SPAppRequestStatus appRequestStatus)
		{
			if (appRequestStatus <= SPAppRequestStatus.Canceled)
			{
				switch (appRequestStatus)
				{
				case SPAppRequestStatus.NewRequest:
					return SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_New;", "core", locale);
				case SPAppRequestStatus.Pending:
					return SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_Pending;", "core", locale);
				case SPAppRequestStatus.NewRequest | SPAppRequestStatus.Pending:
					break;
				case SPAppRequestStatus.Approved:
					return SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_Approved;", "core", locale);
				default:
					if (appRequestStatus == SPAppRequestStatus.Declined)
					{
						return SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_Declined;", "core", locale);
					}
					if (appRequestStatus != SPAppRequestStatus.Canceled)
					{
					}
					break;
				}
			}
			else
			{
				if (appRequestStatus == SPAppRequestStatus.ApproveClosed)
				{
					return SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_ApproveClosed;", "core", locale);
				}
				if (appRequestStatus == SPAppRequestStatus.DeclineClosed)
				{
					return SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_DeclineClosed;", "core", locale);
				}
				if (appRequestStatus == SPAppRequestStatus.PendingPermission)
				{
					return SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_PendingPermission;", "core", locale);
				}
			}
			return SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_Canceled;", "core", locale);
		}

		// Token: 0x06012599 RID: 75161 RVA: 0x0070A724 File Offset: 0x00708924
		private void ReadProductID(SPListItem listItem)
		{
			Guid guid;
			if (!SPCorporateCuratedGalleryHelper.TryReadGuidFromField(listItem, GuidConstants.ProductIDFieldID, out guid))
			{
				string text = listItem[GuidConstants.ProductIDFieldID] as string;
				ULS.SendTraceTag(1980511U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid Product ID {0}", new object[] { text });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidProductID", new object[] { text }));
			}
			this.ProductID = guid;
		}

		// Token: 0x0601259A RID: 75162 RVA: 0x0070A79C File Offset: 0x0070899C
		private static SPUser ReadUserField(SPListItem listItem, Guid fieldId)
		{
			SPFieldUser spfieldUser = listItem.ParentList.Fields[fieldId] as SPFieldUser;
			SPUser spuser = null;
			if (spfieldUser != null)
			{
				string text = listItem[fieldId] as string;
				SPFieldUserValue spfieldUserValue = spfieldUser.GetFieldValue(text) as SPFieldUserValue;
				if (spfieldUserValue != null)
				{
					spuser = spfieldUserValue.User;
				}
			}
			return spuser;
		}

		// Token: 0x0400C182 RID: 49538
		private SPUser approvedBy;
	}
}
