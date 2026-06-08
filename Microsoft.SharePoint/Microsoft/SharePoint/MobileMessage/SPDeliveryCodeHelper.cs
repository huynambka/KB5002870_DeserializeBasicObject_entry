using System;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001592 RID: 5522
	internal static class SPDeliveryCodeHelper
	{
		// Token: 0x0600E194 RID: 57748 RVA: 0x0058E154 File Offset: 0x0058C354
		public static string ToDescription(SPMobileMessageDeliveryCode deliveryCode)
		{
			if (deliveryCode == SPMobileMessageDeliveryCode.Succeeded)
			{
				return "No error was encountered.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.ServiceUpdated)
			{
				return "Serivce has been updated.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.InvalidUser)
			{
				return "Invalid User.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.UnregisteredUser)
			{
				return "Unregistered User.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.ExpiredUser)
			{
				return "Expired User";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.UnregisteredService)
			{
				return "Unregistered Service.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.InvalidRecipient)
			{
				return "Invalid Recipient.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.CrossCarrier)
			{
				return "Cross Carrier.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.InvalidChar)
			{
				return "Invalid characters.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.InvalidMedia)
			{
				return "Invalid media.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.PerDayMessageLimit)
			{
				return "Per day message limit.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.PerMonthMessageLimit)
			{
				return "Per month message limit.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.LengthLimit)
			{
				return "Length limit.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.SizeLimit)
			{
				return "Size limit.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.SlidesLimit)
			{
				return "Slides Limit.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.InvalidFormat)
			{
				return "Invalid Format.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.ServiceNetwork)
			{
				return "Service Network.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.NoScheduled)
			{
				return "No Scheduled.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.LowBalance)
			{
				return "Low Balance.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.CeasedService)
			{
				return "Ceased Serivce.";
			}
			if (deliveryCode == SPMobileMessageDeliveryCode.UnknownError)
			{
				return "Unknown Error.";
			}
			return "Unknown Error.";
		}
	}
}
