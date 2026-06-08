using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200156C RID: 5484
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileMmsMessage : SPMobileMessage
	{
		// Token: 0x170044A7 RID: 17575
		// (get) Token: 0x0600E06E RID: 57454 RVA: 0x0058A314 File Offset: 0x00588514
		public SPMobileMessageServiceProvider.MmsSenderInfo MmsSender
		{
			get
			{
				return base.Account.ServiceProvider.MmsSender;
			}
		}

		// Token: 0x0600E06F RID: 57455 RVA: 0x0058A326 File Offset: 0x00588526
		public SPMobileMmsMessage(SPMobileMessagingAccount account)
			: base(account, SPMobileMessage.Format.MMS, SPMobileMessage.RequiredService.MMS_SENDER)
		{
			if (base.Account.ServiceProvider == null || base.Account.ServiceProvider.MmsSender == null)
			{
				throw new SPException(SPResource.GetString("ServiceProviderNotSupportMMS", new object[0]));
			}
		}

		// Token: 0x0600E070 RID: 57456 RVA: 0x0058A368 File Offset: 0x00588568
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
}
