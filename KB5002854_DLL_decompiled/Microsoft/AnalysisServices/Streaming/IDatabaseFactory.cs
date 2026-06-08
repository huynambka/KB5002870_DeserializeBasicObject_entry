using System;
using System.IO;

namespace Microsoft.AnalysisServices.Streaming;

internal interface IDatabaseFactory
{
	IDatabase CreateCloningDatabase(Guid imageId, Guid parentImageId, bool isReadOnly, string tenantName, string parentDatabaseUri);

	IDatabase CreateDatabase(Guid imageId, bool isReadOnly, string tenantName, string loadedDatabaseUri);

	IDatabase CreateLoadingDatabase(Guid imageId, Guid itemId, Stream workbookStream, bool isReadOnly, string tenantName);
}
