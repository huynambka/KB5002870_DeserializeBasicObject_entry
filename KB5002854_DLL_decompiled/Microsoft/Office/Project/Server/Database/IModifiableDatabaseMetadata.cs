namespace Microsoft.Office.Project.Server.Database;

public interface IModifiableDatabaseMetadata
{
	void AddTable(string schemaName, string tableName);

	void RemoveTable(string schemaName, string tableName);

	void AddTableColumn(string schemaName, string tableName, string columnIdentifier, string dataType, bool isIdentity, bool isComputed, bool isNullable, string defaultExpression);

	void RemoveTableColumn(string schemaName, string tableName, string columnIdentifier);

	void RenameTableColumn(string schemaName, string tableName, string columnIdentifierOld, string columnIdentifierNew);

	void AddTableIndex(string schemaName, string tableName, string indexName, string[] columns, string[] includedColumns, bool isPrimary, bool isClustered, bool isUnique);

	void RemoveTableIndex(string schemaName, string tableName, string indexName);

	void AddForeignKeyConstraint(string schemaName, string foreignKeyName, string primaryTable, string referencedTable, string[] primaryColumns, string[] referencedColumns);

	void RemoveForeignKeyConstraint(string schemaName, string foreignKeyName);

	void AddTablePrimaryKeyConstraint(string schemaName, string tableName, string primaryKeyName, string[] columns, bool isClustered);

	void RemoveTablePrimaryKeyConstraint(string schemaName, string tableName, string primaryKeyName);

	void AddTableUniqueConstraint(string schemaName, string tableName, string uniqueConstraintName, string[] columns, bool isClustered);

	void RemoveTableUniqueConstraint(string schemaName, string tableName, string uniqueConstraintName);

	void AddUserDefinedDataType(string name, string fullText, string dataType, bool isNullable);
}
