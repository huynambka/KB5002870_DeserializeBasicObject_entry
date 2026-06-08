using System;

namespace Microsoft.SharePoint.Packaging;

internal interface IConnectionStringDestination
{
	void SetConnectionStringParts(string sssTargetAppId, string databaseName, Guid serverReferenceId);
}
