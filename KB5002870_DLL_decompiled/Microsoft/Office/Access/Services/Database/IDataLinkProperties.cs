using System.Net;

namespace Microsoft.Office.Access.Services.Database;

internal interface IDataLinkProperties
{
	string ServerName { get; set; }

	string DatabaseName { get; set; }

	NetworkCredential Credentials { get; set; }
}
