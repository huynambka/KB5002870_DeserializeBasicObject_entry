using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileMessageSmsBuilder : SPMobileMessageBuilder
{
	private List<string> m_Chunks = new List<string>();

	public static string BuildSmsMessage(SPMobileMessagingAccount account, string recipient, string messageText)
	{
		SPMobileMessageSmsBuilder sPMobileMessageSmsBuilder = new SPMobileMessageSmsBuilder(account);
		sPMobileMessageSmsBuilder.AddRecipient(recipient);
		sPMobileMessageSmsBuilder.SetTextContent(messageText);
		return sPMobileMessageSmsBuilder.GetMessageXml();
	}

	public SPMobileMessageSmsBuilder(SPMobileMessagingAccount account)
		: base(new SPMobileSmsMessage(account))
	{
	}

	public bool AddRecipient(string recipient)
	{
		return base.Message.AddRecipient(recipient);
	}

	public void SetTextContent(string text)
	{
		SetTextContent(text, int.MaxValue);
	}

	public void SetTextContent(string text, int maxPages)
	{
		if (text == null)
		{
			throw new ArgumentNullException("text");
		}
		List<string> list = new List<string>();
		if (!(base.Message is SPMobileSmsMessage sPMobileSmsMessage))
		{
			throw new SPException("SPMobileMessageSmsBuilder must use an SPMobileSmsMessage object as it's message object!");
		}
		sPMobileSmsMessage.Splitter.SplitText(text, maxPages, hasPageNo: true, list);
		sPMobileSmsMessage.ContentParts.Clear();
		foreach (string item in list)
		{
			sPMobileSmsMessage.ContentParts.Add(sPMobileSmsMessage.CreateTextContentPart(item));
		}
	}

	public void StartTextMessage()
	{
		m_Chunks.Clear();
	}

	public bool AddChunk(string chunk)
	{
		if (chunk == null)
		{
			throw new ArgumentException("Null text chunk!");
		}
		if (chunk.Length > 0)
		{
			m_Chunks.Add(chunk);
			return true;
		}
		return false;
	}

	public bool EndTextMessage()
	{
		return EndTextMessage(1, hasPageNo: false, int.MaxValue);
	}

	public bool EndTextMessage(int maxPagesPerChunk, bool hasPageNo, int maxPages)
	{
		List<string> list = new List<string>();
		if (!(base.Message is SPMobileSmsMessage sPMobileSmsMessage))
		{
			throw new SPException("SPMobileMessageSmsBuilder must use an SPMobileSmsMessage object as it's message object!");
		}
		bool result = sPMobileSmsMessage.Splitter.SplitChunks(m_Chunks, maxPages, maxPagesPerChunk, hasPageNo, list);
		sPMobileSmsMessage.ContentParts.Clear();
		foreach (string item in list)
		{
			sPMobileSmsMessage.ContentParts.Add(sPMobileSmsMessage.CreateTextContentPart(item));
		}
		return result;
	}
}
