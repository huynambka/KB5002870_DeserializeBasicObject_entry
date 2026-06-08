using System;

namespace Microsoft.SharePoint.Packaging;

internal interface IConnectionStringSource
{
	void GetConnectionStringParts(out string sssTargetAppId, out string databaseName, out Guid serverReferenceId);
}
