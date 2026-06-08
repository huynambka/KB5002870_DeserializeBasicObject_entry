using System;

namespace Microsoft.Office.Server.Search.WebServices;

public interface IRedirectionInfoProvider
{
	RedirectionInfo GetRedirectionInfo(Guid realm);
}
