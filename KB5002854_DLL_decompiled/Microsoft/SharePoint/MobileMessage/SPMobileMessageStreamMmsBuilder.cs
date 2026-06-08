using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileMessage;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileMessageStreamMmsBuilder : SPMobileMessageBuilder
{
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

	public SPMobileMmsMessage Mms => (SPMobileMmsMessage)base.Message;

	public SPMobileMessageStreamMmsBuilder(SPMobileMessagingAccount account)
		: base(new SPMobileMmsMessage(account))
	{
		if (account.ServiceProvider == null || account.ServiceProvider.MmsSender == null)
		{
			throw new InvalidOperationException("The ServiceProvider does not support MMS!");
		}
	}

	public bool AddRecipient(string recipient)
	{
		return base.Message.AddRecipient(recipient);
	}

	public bool AddTextContentPart(string textContent)
	{
		SPMobileMessageContentPart sPMobileMessageContentPart = base.Message.CreateTextContentPart(textContent);
		if (base.Message.EstimateMessageSize() + sPMobileMessageContentPart.Size > Mms.MmsSender.MaxSizePerMessage)
		{
			return false;
		}
		base.Message.ContentParts.Add(sPMobileMessageContentPart);
		return true;
	}

	public bool AddBinaryContentPart(string mimeType, string extension, Stream contentStream)
	{
		SPMobileMessageContentPart sPMobileMessageContentPart = base.Message.CreateContentPart(mimeType, extension, contentStream);
		if (base.Message.EstimateMessageSize() + sPMobileMessageContentPart.Size > Mms.MmsSender.MaxSizePerMessage)
		{
			return false;
		}
		base.Message.ContentParts.Add(sPMobileMessageContentPart);
		return true;
	}
}
