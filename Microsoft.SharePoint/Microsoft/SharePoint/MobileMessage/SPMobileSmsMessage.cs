using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001571 RID: 5489
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileSmsMessage : SPMobileMessage
	{
		// Token: 0x170044AF RID: 17583
		// (get) Token: 0x0600E086 RID: 57478 RVA: 0x0058AA80 File Offset: 0x00588C80
		// (set) Token: 0x0600E087 RID: 57479 RVA: 0x0058AA88 File Offset: 0x00588C88
		internal MessageSplitter Splitter
		{
			get
			{
				return this.m_Splitter;
			}
			set
			{
				this.m_Splitter = value;
			}
		}

		// Token: 0x170044B0 RID: 17584
		// (get) Token: 0x0600E088 RID: 57480 RVA: 0x0058AA91 File Offset: 0x00588C91
		public SPMobileMessageServiceProvider.SmsSenderInfo SmsSender
		{
			get
			{
				return base.Account.ServiceProvider.SmsSender;
			}
		}

		// Token: 0x0600E089 RID: 57481 RVA: 0x0058AAA4 File Offset: 0x00588CA4
		public SPMobileSmsMessage(SPMobileMessagingAccount account)
			: base(account, SPMobileMessage.Format.SMS, SPMobileMessage.RequiredService.SMS_SENDER)
		{
			if (base.Account.ServiceProvider == null || base.Account.ServiceProvider.SmsSender == null)
			{
				throw new SPException(SPResource.GetString("ServiceProviderNotSupportSMS", new object[0]));
			}
			this.m_Splitter = new MessageSplitter(this.SmsSender);
		}

		// Token: 0x0600E08A RID: 57482 RVA: 0x0058AB00 File Offset: 0x00588D00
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

		// Token: 0x04008D3F RID: 36159
		private MessageSplitter m_Splitter;
	}
}
