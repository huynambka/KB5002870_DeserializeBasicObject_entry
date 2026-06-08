using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileMmsMessage : SPMobileMessage
{
	public SPMobileMessageServiceProvider.MmsSenderInfo MmsSender => base.Account.ServiceProvider.MmsSender;

	public SPMobileMmsMessage(SPMobileMessagingAccount account)
		: base(account, Format.MMS, RequiredService.MMS_SENDER)
	{
		if (base.Account.ServiceProvider == null || base.Account.ServiceProvider.MmsSender == null)
		{
			throw new SPException(SPResource.GetString("ServiceProviderNotSupportMMS"));
		}
	}

	public override bool AddRecipient(string recipient)
	{
		if (recipient == null)
		{
			throw new ArgumentException("Empty recipient!");
		}
		if (base.RecipientList.Count < base.Account.ServiceProvider.MmsSender.MaxRecipientsPerMessage)
		{
			string text = recipient.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				base.RecipientList.Add(text);
				return true;
			}
		}
		return false;
	}
}
