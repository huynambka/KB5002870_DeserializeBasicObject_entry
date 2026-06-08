using System;
using System.Globalization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace;

internal class SPAppRequest
{
	private SPUser approvedBy;

	internal Guid RequestID { get; set; }

	internal string AssetID { get; set; }

	internal Guid ProductID { get; set; }

	internal string BillingMarket { get; set; }

	internal string ContentMarket { get; set; }

	internal string Title { get; set; }

	internal string ThumbnailUrl { get; set; }

	internal int Seats { get; set; }

	internal bool IsSiteLicense { get; set; }

	internal string Justification { get; set; }

	internal SPAppRequestStatus Status { get; set; }

	internal string ApproverComments { get; set; }

	internal SPUser RequestedBy { get; set; }

	internal DateTime RequestedDate { get; set; }

	internal string ApproverName { get; private set; }

	internal string PermissionXml { get; set; }

	internal Guid InstallationSiteId { get; set; }

	internal Guid InstallationWebId { get; set; }

	internal int Catalog { get; set; }

	internal SPUser ApprovedBy
	{
		get
		{
			return approvedBy;
		}
		set
		{
			approvedBy = value;
			if (approvedBy != null)
			{
				ApproverName = approvedBy.Name;
			}
		}
	}

	internal SPAppRequest()
	{
	}

	internal SPAppRequest(SPListItem listItem)
	{
		CheckContentType(listItem);
		RequestID = listItem.UniqueId;
		AssetID = listItem[GuidConstants.AssetIDFieldID] as string;
		BillingMarket = listItem[GuidConstants.AppBillingMarketFieldID] as string;
		ContentMarket = listItem[GuidConstants.AppContentMarketFieldID] as string;
		Title = listItem[GuidConstants.TitleFieldID] as string;
		ThumbnailUrl = SPCorporateCuratedGalleryHelper.GetUrlStringFromUrlField(listItem, GuidConstants.ThumbnailUrlFieldID);
		object obj = listItem[GuidConstants.AppRequestSeatsFieldID];
		Seats = ((obj != null) ? ((int)obj) : 0);
		IsSiteLicense = (bool)listItem[GuidConstants.AppRequestsIsSiteLicenseFieldID];
		Justification = listItem[GuidConstants.AppRequestJustificationFieldID] as string;
		ApprovedBy = ReadUserField(listItem, GuidConstants.AppRequestApprovedByFieldID);
		ApproverComments = listItem[GuidConstants.AppRequestApproverCommentsFieldID] as string;
		RequestedBy = ReadUserField(listItem, GuidConstants.AppRequesterFieldID);
		RequestedDate = SPCorporateCuratedGalleryHelper.ReadDateTimeFromDateTimeField(listItem, SPBuiltInFieldId.Created_x0020_Date);
		ReadProductID(listItem);
		ReadRequestStatusFromListItem(listItem);
		PermissionXml = listItem[GuidConstants.AppRequestPermissionXMLFieldID] as string;
		Guid guid = Guid.Empty;
		SPCorporateCuratedGalleryHelper.TryReadGuidFromField(listItem, GuidConstants.AppRequestInstallationSiteIdFieldID, out guid);
		InstallationSiteId = guid;
		guid = Guid.Empty;
		SPCorporateCuratedGalleryHelper.TryReadGuidFromField(listItem, GuidConstants.AppRequestInstallationWebIdFieldID, out guid);
		InstallationWebId = guid;
		object obj2 = listItem[GuidConstants.AppRequestCatalogFieldID];
		Catalog = ((obj2 != null) ? ((int)obj2) : 0);
	}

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

	internal string GetStatusAsLocalizedText(CultureInfo cultureInfo)
	{
		return GetStatusAsLocalizedText((uint)cultureInfo.LCID);
	}

	internal string GetSeatsAsLocalizedText(CultureInfo cultureInfo)
	{
		if (IsSiteLicense)
		{
			return SPResource.GetString(cultureInfo, "AppRequests_SeatsDescriptionForSiteLicense");
		}
		return Seats.ToString(cultureInfo);
	}

	private static void CheckContentType(SPListItem listItem)
	{
		if (!SPCorporateCuratedGalleryHelper.CheckContentType(listItem, "0x0112"))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_InvalidContentType"));
		}
	}

	private void ReadRequestStatusFromListItem(SPListItem listItem)
	{
		string text = listItem[GuidConstants.AppRequestStatusFieldID] as string;
		SPAppRequestStatus status = SPAppRequestStatus.NewRequest;
		if (string.IsNullOrWhiteSpace(text))
		{
			HandleInvalidStatus(text);
		}
		else if (Matches(text, "$Resources:core,Marketplace_AppRequestStatus_New;", listItem.Web))
		{
			status = SPAppRequestStatus.NewRequest;
		}
		else if (Matches(text, "$Resources:core,Marketplace_AppRequestStatus_Pending;", listItem.Web))
		{
			status = SPAppRequestStatus.Pending;
		}
		else if (Matches(text, "$Resources:core,Marketplace_AppRequestStatus_PendingPermission;", listItem.Web))
		{
			status = SPAppRequestStatus.PendingPermission;
		}
		else if (Matches(text, "$Resources:core,Marketplace_AppRequestStatus_Approved;", listItem.Web))
		{
			status = SPAppRequestStatus.Approved;
		}
		else if (Matches(text, "$Resources:core,Marketplace_AppRequestStatus_Declined;", listItem.Web))
		{
			status = SPAppRequestStatus.Declined;
		}
		else if (Matches(text, "$Resources:core,Marketplace_AppRequestStatus_Canceled;", listItem.Web))
		{
			status = SPAppRequestStatus.Canceled;
		}
		else if (Matches(text, "$Resources:core,Marketplace_AppRequestStatus_ApproveClosed;", listItem.Web))
		{
			status = SPAppRequestStatus.ApproveClosed;
		}
		else if (Matches(text, "$Resources:core,Marketplace_AppRequestStatus_DeclineClosed;", listItem.Web))
		{
			status = SPAppRequestStatus.DeclineClosed;
		}
		else
		{
			HandleInvalidStatus(text);
		}
		Status = status;
	}

	private static bool Matches(string statusAsString, string statusDisplayNameToken, SPWeb web)
	{
		string localizedString = SPUtility.GetLocalizedString(statusDisplayNameToken, "core", web.Language);
		return string.Compare(statusAsString, localizedString, ignoreCase: true, web.LanguageCulture) == 0;
	}

	private void HandleInvalidStatus(string statusAsLocalizedString)
	{
		ULS.SendTraceTag(1980510u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid App Request Status: {0}", statusAsLocalizedString);
		throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppRequestsException_InvalidRequestStatus", statusAsLocalizedString));
	}

	private string GetStatusAsLocalizedText(uint locale)
	{
		return GetStatusAsLocalizedText(locale, Status);
	}

	internal static string GetStatusAsLocalizedText(uint locale, SPAppRequestStatus appRequestStatus)
	{
		string text = null;
		return appRequestStatus switch
		{
			SPAppRequestStatus.NewRequest => SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_New;", "core", locale), 
			SPAppRequestStatus.Pending => SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_Pending;", "core", locale), 
			SPAppRequestStatus.PendingPermission => SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_PendingPermission;", "core", locale), 
			SPAppRequestStatus.Approved => SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_Approved;", "core", locale), 
			SPAppRequestStatus.Declined => SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_Declined;", "core", locale), 
			SPAppRequestStatus.ApproveClosed => SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_ApproveClosed;", "core", locale), 
			SPAppRequestStatus.DeclineClosed => SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_DeclineClosed;", "core", locale), 
			_ => SPUtility.GetLocalizedString("$Resources:core,Marketplace_AppRequestStatus_Canceled;", "core", locale), 
		};
	}

	private void ReadProductID(SPListItem listItem)
	{
		if (!SPCorporateCuratedGalleryHelper.TryReadGuidFromField(listItem, GuidConstants.ProductIDFieldID, out var guid))
		{
			string text = listItem[GuidConstants.ProductIDFieldID] as string;
			ULS.SendTraceTag(1980511u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid Product ID {0}", text);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidProductID", text));
		}
		ProductID = guid;
	}

	private static SPUser ReadUserField(SPListItem listItem, Guid fieldId)
	{
		SPFieldUser sPFieldUser = listItem.ParentList.Fields[fieldId] as SPFieldUser;
		SPUser result = null;
		if (sPFieldUser != null)
		{
			string value = listItem[fieldId] as string;
			if (sPFieldUser.GetFieldValue(value) is SPFieldUserValue sPFieldUserValue)
			{
				result = sPFieldUserValue.User;
			}
		}
		return result;
	}
}
