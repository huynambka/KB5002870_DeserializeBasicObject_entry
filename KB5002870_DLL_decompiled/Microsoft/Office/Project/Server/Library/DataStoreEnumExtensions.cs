using System;

namespace Microsoft.Office.Project.Server.Library;

public static class DataStoreEnumExtensions
{
	public static string GetSchemaName(this DataStoreEnum store, DatabaseType dbType)
	{
		return store switch
		{
			DataStoreEnum.PublishedStore => "pjpub", 
			DataStoreEnum.ReportingStore => "pjrep", 
			DataStoreEnum.VersionsStore => "pjver", 
			DataStoreEnum.WorkingStore => "pjdraft", 
			DataStoreEnum.DiagnosticStore => "pjdiag", 
			DataStoreEnum.TypeStore => "pjpub", 
			_ => throw new InvalidOperationException("Unable to determine schema name of data store " + store), 
		};
	}
}
