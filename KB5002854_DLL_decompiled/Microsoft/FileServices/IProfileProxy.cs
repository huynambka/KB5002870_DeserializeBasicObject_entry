using System;
using Microsoft.Office.Server.Directory;

namespace Microsoft.FileServices;

internal interface IProfileProxy
{
	string GetMySiteUrl(bool forceProvision = true);

	string GetMySiteUrlFromOid(Guid oid, bool forceProvision = true);

	string GetMySiteUrlFromUpn(string upn, bool forceProvision = true);

	Guid GetUserIdFromUpn(DirectorySession fbiSession, string upn);
}
