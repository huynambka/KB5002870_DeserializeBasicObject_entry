using System.Collections.Generic;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class SchemaRowsetCacheData
{
	private string requestType;

	private string relationColumnName;

	private string uniqueNameColumnName;

	private string[] primaryKeyColumns;

	private InternalObjectType objectType;

	private KeyValuePair<string, string>[] additionalStaticRestrictions;

	internal string RequestType => requestType;

	internal string UniqueNameColumnName => uniqueNameColumnName;

	internal string RelationColumnName => relationColumnName;

	internal string[] PrimaryKeyColumns => primaryKeyColumns;

	internal InternalObjectType ObjectType => objectType;

	internal KeyValuePair<string, string>[] AdditionalStaticRestrictions => additionalStaticRestrictions;

	internal bool HasAdditionalRestrictions => additionalStaticRestrictions != null;

	internal SchemaRowsetCacheData(InternalObjectType objectType, string requestType, string relationColumnName, string[] primaryKeyColumns, string uniqueNameColumnName)
		: this(objectType, requestType, relationColumnName, primaryKeyColumns, uniqueNameColumnName, null)
	{
	}

	internal SchemaRowsetCacheData(InternalObjectType objectType, string requestType, string relationColumnName, string[] primaryKeyColumns, string uniqueNameColumnName, KeyValuePair<string, string>[] additionalStaticRestrictions)
	{
		this.objectType = objectType;
		this.requestType = requestType;
		this.relationColumnName = relationColumnName;
		this.primaryKeyColumns = primaryKeyColumns;
		this.uniqueNameColumnName = uniqueNameColumnName;
		this.additionalStaticRestrictions = additionalStaticRestrictions;
	}
}
