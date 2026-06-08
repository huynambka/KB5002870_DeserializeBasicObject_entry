using System;
using Microsoft.Office.Server.Directory;
using Microsoft.Vroom.Wrappers;

namespace Microsoft.Vroom.Application.Provisioning;

internal interface IProfileProxy
{
	string GetMySiteUrl(ISPWeb web, bool forceProvision = true);

	string GetMySiteUrlFromOid(ISPWeb web, Guid oid, bool forceProvision = true);

	string GetMySiteUrlFromUpn(ISPWeb web, string upn, bool forceProvision = true);

	Guid GetUserIdFromUpn(DirectorySession fbiSession, string upn);
}
