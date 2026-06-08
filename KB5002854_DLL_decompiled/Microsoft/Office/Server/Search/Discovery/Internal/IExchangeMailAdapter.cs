using System;
using System.Net.Mail;
using Microsoft.SharePoint.IdentityModel;

namespace Microsoft.Office.Server.Search.Discovery.Internal;

internal interface IExchangeMailAdapter
{
	SendMailMessageResponse SendMailMessage(Guid partitionId, ExchangeSettings exchangeSettings, MailMessage message, bool userInitiated, SPIdentityContext identityContext, bool doNotSaveCopy, bool useMailboxAsFrom);
}
