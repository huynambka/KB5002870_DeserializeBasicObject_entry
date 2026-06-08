using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001564 RID: 5476
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileMessageStreamMmsBuilder : SPMobileMessageBuilder
	{
		// Token: 0x17004494 RID: 17556
		// (get) Token: 0x0600E02E RID: 57390 RVA: 0x00589584 File Offset: 0x00587784
		// (set) Token: 0x0600E02F RID: 57391 RVA: 0x00589591 File Offset: 0x00587791
		public string Subject
		{
			get
			{
				return base.Message.Subject;
			}
			set
			{
				base.Message.Subject = value;
			}
		}

		// Token: 0x17004495 RID: 17557
		// (get) Token: 0x0600E030 RID: 57392 RVA: 0x0058959F File Offset: 0x0058779F
		public SPMobileMmsMessage Mms
		{
			get
			{
				return (SPMobileMmsMessage)base.Message;
			}
		}

		// Token: 0x0600E031 RID: 57393 RVA: 0x005895AC File Offset: 0x005877AC
		public SPMobileMessageStreamMmsBuilder(SPMobileMessagingAccount account)
			: base(new SPMobileMmsMessage(account))
		{
			if (account.ServiceProvider == null || account.ServiceProvider.MmsSender == null)
			{
				throw new InvalidOperationException("The ServiceProvider does not support MMS!");
			}
		}

		// Token: 0x0600E032 RID: 57394 RVA: 0x005895DA File Offset: 0x005877DA
		public bool AddRecipient(string recipient)
		{
			return base.Message.AddRecipient(recipient);
		}

		// Token: 0x0600E033 RID: 57395 RVA: 0x005895E8 File Offset: 0x005877E8
		public bool AddTextContentPart(string textContent)
		{
			SPMobileMessageContentPart spmobileMessageContentPart = base.Message.CreateTextContentPart(textContent);
			if (base.Message.EstimateMessageSize() + spmobileMessageContentPart.Size > (long)this.Mms.MmsSender.MaxSizePerMessage)
			{
				return false;
			}
			base.Message.ContentParts.Add(spmobileMessageContentPart);
			return true;
		}

		// Token: 0x0600E034 RID: 57396 RVA: 0x0058963C File Offset: 0x0058783C
		public bool AddBinaryContentPart(string mimeType, string extension, Stream contentStream)
		{
			SPMobileMessageContentPart spmobileMessageContentPart = base.Message.CreateContentPart(mimeType, extension, contentStream);
			if (base.Message.EstimateMessageSize() + spmobileMessageContentPart.Size > (long)this.Mms.MmsSender.MaxSizePerMessage)
			{
				return false;
			}
			base.Message.ContentParts.Add(spmobileMessageContentPart);
			return true;
		}
	}
}
