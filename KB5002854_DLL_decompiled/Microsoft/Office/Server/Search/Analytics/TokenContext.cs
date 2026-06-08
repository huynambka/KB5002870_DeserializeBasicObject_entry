using System;
using System.Net.Mail;
using System.Security.Cryptography.X509Certificates;

namespace Microsoft.Office.Server.Search.Analytics;

internal class TokenContext
{
	internal string AuthorityUrl { get; set; }

	internal AppTokenInfo AppToken { get; set; }

	internal X509Certificate2 Certificate { get; set; }

	internal Uri AzureActiveDirectoryUri { get; set; }

	internal Uri ExchangeEndpointUri { get; set; }

	internal MailAddress SmtpAddress { get; set; }

	internal bool TokenReadFromCache { get; set; }

	internal Guid TenantId { get; set; }

	internal Guid CorrelationId { get; set; }
}
