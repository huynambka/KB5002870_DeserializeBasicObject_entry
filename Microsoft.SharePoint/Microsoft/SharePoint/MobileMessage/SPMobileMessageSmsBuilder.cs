using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x02001563 RID: 5475
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileMessageSmsBuilder : SPMobileMessageBuilder
	{
		// Token: 0x0600E025 RID: 57381 RVA: 0x005893A0 File Offset: 0x005875A0
		public static string BuildSmsMessage(SPMobileMessagingAccount account, string recipient, string messageText)
		{
			SPMobileMessageSmsBuilder spmobileMessageSmsBuilder = new SPMobileMessageSmsBuilder(account);
			spmobileMessageSmsBuilder.AddRecipient(recipient);
			spmobileMessageSmsBuilder.SetTextContent(messageText);
			return spmobileMessageSmsBuilder.GetMessageXml();
		}

		// Token: 0x0600E026 RID: 57382 RVA: 0x005893C9 File Offset: 0x005875C9
		public SPMobileMessageSmsBuilder(SPMobileMessagingAccount account)
			: base(new SPMobileSmsMessage(account))
		{
		}

		// Token: 0x0600E027 RID: 57383 RVA: 0x005893E2 File Offset: 0x005875E2
		public bool AddRecipient(string recipient)
		{
			return base.Message.AddRecipient(recipient);
		}

		// Token: 0x0600E028 RID: 57384 RVA: 0x005893F0 File Offset: 0x005875F0
		public void SetTextContent(string text)
		{
			this.SetTextContent(text, int.MaxValue);
		}

		// Token: 0x0600E029 RID: 57385 RVA: 0x00589400 File Offset: 0x00587600
		public void SetTextContent(string text, int maxPages)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			List<string> list = new List<string>();
			SPMobileSmsMessage spmobileSmsMessage = base.Message as SPMobileSmsMessage;
			if (spmobileSmsMessage == null)
			{
				throw new SPException("SPMobileMessageSmsBuilder must use an SPMobileSmsMessage object as it's message object!");
			}
			spmobileSmsMessage.Splitter.SplitText(text, maxPages, true, list);
			spmobileSmsMessage.ContentParts.Clear();
			foreach (string text2 in list)
			{
				spmobileSmsMessage.ContentParts.Add(spmobileSmsMessage.CreateTextContentPart(text2));
			}
		}

		// Token: 0x0600E02A RID: 57386 RVA: 0x005894A4 File Offset: 0x005876A4
		public void StartTextMessage()
		{
			this.m_Chunks.Clear();
		}

		// Token: 0x0600E02B RID: 57387 RVA: 0x005894B1 File Offset: 0x005876B1
		public bool AddChunk(string chunk)
		{
			if (chunk == null)
			{
				throw new ArgumentException("Null text chunk!");
			}
			if (chunk.Length > 0)
			{
				this.m_Chunks.Add(chunk);
				return true;
			}
			return false;
		}

		// Token: 0x0600E02C RID: 57388 RVA: 0x005894D9 File Offset: 0x005876D9
		public bool EndTextMessage()
		{
			return this.EndTextMessage(1, false, int.MaxValue);
		}

		// Token: 0x0600E02D RID: 57389 RVA: 0x005894E8 File Offset: 0x005876E8
		public bool EndTextMessage(int maxPagesPerChunk, bool hasPageNo, int maxPages)
		{
			List<string> list = new List<string>();
			SPMobileSmsMessage spmobileSmsMessage = base.Message as SPMobileSmsMessage;
			if (spmobileSmsMessage == null)
			{
				throw new SPException("SPMobileMessageSmsBuilder must use an SPMobileSmsMessage object as it's message object!");
			}
			bool flag = spmobileSmsMessage.Splitter.SplitChunks(this.m_Chunks, maxPages, maxPagesPerChunk, hasPageNo, list);
			spmobileSmsMessage.ContentParts.Clear();
			foreach (string text in list)
			{
				spmobileSmsMessage.ContentParts.Add(spmobileSmsMessage.CreateTextContentPart(text));
			}
			return flag;
		}

		// Token: 0x04008D01 RID: 36097
		private List<string> m_Chunks = new List<string>();
	}
}
