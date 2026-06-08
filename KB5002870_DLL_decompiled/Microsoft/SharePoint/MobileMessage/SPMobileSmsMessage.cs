using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileSmsMessage : SPMobileMessage
{
	private MessageSplitter m_Splitter;

	internal MessageSplitter Splitter
	{
		get
		{
			return m_Splitter;
		}
		set
		{
			m_Splitter = value;
		}
	}

	public SPMobileMessageServiceProvider.SmsSenderInfo SmsSender => base.Account.ServiceProvider.SmsSender;

	public SPMobileSmsMessage(SPMobileMessagingAccount account)
		: base(account, Format.SMS, RequiredService.SMS_SENDER)
	{
		if (base.Account.ServiceProvider == null || base.Account.ServiceProvider.SmsSender == null)
		{
			throw new SPException(SPResource.GetString("ServiceProviderNotSupportSMS"));
		}
		m_Splitter = new MessageSplitter(SmsSender);
	}

	public override bool AddRecipient(string recipient)
	{
		if (recipient == null)
		{
			throw new ArgumentException("Empty recipient!");
		}
		if (base.RecipientList.Count < base.Account.ServiceProvider.SmsSender.MaxRecipientsPerMessage)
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
