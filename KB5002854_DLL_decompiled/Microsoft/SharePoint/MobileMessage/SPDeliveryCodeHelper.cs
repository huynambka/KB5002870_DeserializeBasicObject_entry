namespace Microsoft.SharePoint.MobileMessage;

internal static class SPDeliveryCodeHelper
{
	public static string ToDescription(SPMobileMessageDeliveryCode deliveryCode)
	{
		return deliveryCode switch
		{
			SPMobileMessageDeliveryCode.Succeeded => "No error was encountered.", 
			SPMobileMessageDeliveryCode.ServiceUpdated => "Serivce has been updated.", 
			SPMobileMessageDeliveryCode.InvalidUser => "Invalid User.", 
			SPMobileMessageDeliveryCode.UnregisteredUser => "Unregistered User.", 
			SPMobileMessageDeliveryCode.ExpiredUser => "Expired User", 
			SPMobileMessageDeliveryCode.UnregisteredService => "Unregistered Service.", 
			SPMobileMessageDeliveryCode.InvalidRecipient => "Invalid Recipient.", 
			SPMobileMessageDeliveryCode.CrossCarrier => "Cross Carrier.", 
			SPMobileMessageDeliveryCode.InvalidChar => "Invalid characters.", 
			SPMobileMessageDeliveryCode.InvalidMedia => "Invalid media.", 
			SPMobileMessageDeliveryCode.PerDayMessageLimit => "Per day message limit.", 
			SPMobileMessageDeliveryCode.PerMonthMessageLimit => "Per month message limit.", 
			SPMobileMessageDeliveryCode.LengthLimit => "Length limit.", 
			SPMobileMessageDeliveryCode.SizeLimit => "Size limit.", 
			SPMobileMessageDeliveryCode.SlidesLimit => "Slides Limit.", 
			SPMobileMessageDeliveryCode.InvalidFormat => "Invalid Format.", 
			SPMobileMessageDeliveryCode.ServiceNetwork => "Service Network.", 
			SPMobileMessageDeliveryCode.NoScheduled => "No Scheduled.", 
			SPMobileMessageDeliveryCode.LowBalance => "Low Balance.", 
			SPMobileMessageDeliveryCode.CeasedService => "Ceased Serivce.", 
			SPMobileMessageDeliveryCode.UnknownError => "Unknown Error.", 
			_ => "Unknown Error.", 
		};
	}
}
