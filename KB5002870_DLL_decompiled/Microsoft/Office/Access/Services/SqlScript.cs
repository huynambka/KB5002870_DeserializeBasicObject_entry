using System;
using System.Collections.Generic;
using System.Data;

namespace Microsoft.Office.Access.Services;

public static class SqlScript
{
	private const string COLUMN_ = "COLUMN ";

	private const string CHECK_ = "CHECK ";

	private const string CONSTRAINT_ = "CONSTRAINT ";

	private const string DEFAULT_ = "DEFAULT ";

	private const string FOREIGN_KEY_ = "FOREIGN KEY ";

	private const string FULLTEXT_INDEX_ = "FULLTEXT INDEX ";

	private const string FUNCTION_ = "FUNCTION ";

	private const string INDEX_ = "INDEX ";

	private const string KEY_INDEX_ = "KEY INDEX ";

	private const string PRIMARY_KEY_ = "PRIMARY KEY ";

	private const string PROCEDURE_ = "PROCEDURE ";

	private const string TABLE_ = "TABLE ";

	private const string TRIGGER_ = "TRIGGER ";

	private const string UNIQUE_ = "UNIQUE ";

	private const string VIEW_ = "VIEW ";

	private const string ADD_ = "ADD ";

	private const string ALTER_ = "ALTER ";

	private const string CREATE_ = "CREATE ";

	private const string DELETE_ = "DELETE ";

	private const string DROP_ = "DROP ";

	private const string EXEC_ = "EXEC ";

	private const string INSERT_INTO_ = "INSERT INTO ";

	private const string SELECT_ = "SELECT ";

	private const string SELECT_DISTINCT_ = "SELECT DISTINCT ";

	private const string SET_ = "SET ";

	private const string UPDATE_ = "UPDATE ";

	private const string _AS_ = " AS ";

	private const string CASCADE = "CASCADE";

	private const string DECLARE_ = "DECLARE ";

	private const string ELSE_ = "ELSE ";

	private const string FOR_ = "FOR ";

	private const string FROM_ = "FROM ";

	private const string IF_EXISTS_ = "IF EXISTS ";

	private const string IF_NOT_EXISTS_ = "IF NOT EXISTS ";

	private const string _IS_NULL = " IS NULL";

	private const string _IDENTITY = " IDENTITY";

	private const string LOGIN_ = "LOGIN ";

	private const string _NOT_NULL = " NOT NULL";

	private const string NO_ACTION = "NO ACTION";

	private const string ON_ = "ON ";

	private const string ON_DELETE_ = "ON DELETE ";

	private const string _PERSISTED = " PERSISTED";

	private const string THROW_ = "THROW ";

	private const string REFERENCES_ = "REFERENCES ";

	private const string WHERE_ = "WHERE ";

	private const string WITH_ = "WITH ";

	private const string _WITH_NOCHECK_ = " WITH NOCHECK ";

	private const string _equals_ = " = ";

	private const string equals = "=";

	internal static SqlString AddClause(IEnumerable<SqlString> objectDescriptions, string separator)
	{
		return KeywordExpressionsClause("ADD ", objectDescriptions, separator, encloseInBrackets: false);
	}

	internal static SqlString AddClause(SqlString expression)
	{
		return SqlString.Constant("ADD ") + EncloseInParens(expression);
	}

	internal static SqlString AddConstraintClause(params string[] constraintNameParts)
	{
		return AddConstraintClause(constraintNameParts, checkData: true);
	}

	internal static SqlString AddConstraintClause(string[] constraintNameParts, bool checkData)
	{
		return (checkData ? SqlString.Empty : SqlString.Constant(" WITH NOCHECK ")) + KeywordObjectClause("ADD CONSTRAINT ", constraintNameParts, encloseInBrackets: false);
	}

	internal static SqlString AlterColumnClause(SqlString objectDescription)
	{
		return SqlString.Constant("ALTER COLUMN ") + objectDescription;
	}

	internal static SqlString AlterColumnClause(IEnumerable<SqlString> objectDescriptions, string separator)
	{
		return KeywordExpressionsClause("ALTER COLUMN ", objectDescriptions, separator, encloseInBrackets: false);
	}

	internal static SqlString AlterFullTextIndexClause(params string[] indexSourceParts)
	{
		return KeywordObjectClause("ALTER FULLTEXT INDEX ON ", indexSourceParts, encloseInBrackets: false);
	}

	internal static SqlString AlterLoginClause(params string[] login)
	{
		return KeywordObjectClause("ALTER LOGIN ", login, encloseInBrackets: false);
	}

	internal static SqlString AlterTableClause(params string[] tableSourceParts)
	{
		return KeywordObjectClause("ALTER TABLE ", tableSourceParts, encloseInBrackets: false);
	}

	internal static SqlString AsClause(SqlString lhsName, string rhsName)
	{
		return lhsName + SqlString.Constant(" AS ") + SqlString.Identifier(rhsName);
	}

	internal static SqlString AsClause(SqlString lhsName, SqlString rhsExpression)
	{
		return lhsName + SqlString.Constant(" AS ") + rhsExpression;
	}

	internal static SqlString CheckClause(SqlString expression)
	{
		return SqlString.Constant("CHECK ") + EncloseInParens(expression);
	}

	internal static SqlString ColumnDescription(string columnName, SqlDbType? sqlType, string columnWidthString, bool isIdentity, bool isNullable, string udt)
	{
		return SqlString.Identifier(columnName) + SqlString.Space + ((udt == null) ? SqlString.ValueAsConstant(sqlType) : SqlString.Constant(udt)) + ((udt == null) ? SqlString.SafeWidthStringAsConstant(columnWidthString) : SqlString.Empty) + (isIdentity ? SqlString.Constant(" IDENTITY") : SqlString.Empty) + (isNullable ? SqlString.Empty : SqlString.Constant(" NOT NULL"));
	}

	internal static SqlString ColumnDescription(string computedColumnName, SqlString expression)
	{
		return AsClause(SqlString.Identifier(computedColumnName), EncloseInParens(expression)) + SqlString.Constant(" PERSISTED");
	}

	internal static SqlString CreateFullTextIndexClause(params string[] indexSourceParts)
	{
		return KeywordObjectClause("CREATE FULLTEXT INDEX ON ", indexSourceParts, encloseInBrackets: false);
	}

	internal static SqlString CreateIndexClause(params string[] indexSourceParts)
	{
		return KeywordObjectClause("CREATE INDEX ", indexSourceParts, encloseInBrackets: false);
	}

	internal static SqlString CreateTableClause(params string[] tableSourceParts)
	{
		return KeywordObjectClause("CREATE TABLE ", tableSourceParts, encloseInBrackets: false);
	}

	internal static SqlString DeclareClause(SqlString lhsVariable, SqlString rhsExpression)
	{
		return SqlString.Constant("DECLARE ") + lhsVariable + SqlString.Space + rhsExpression;
	}

	internal static SqlString DefaultClause(SqlString expression)
	{
		return KeywordExpressionClause("DEFAULT ", expression, encloseInBrackets: true);
	}

	internal static SqlString DeleteFromClause(params string[] sourceParts)
	{
		return KeywordObjectClause("DELETE FROM ", sourceParts, encloseInBrackets: false);
	}

	internal static SqlString DropClause(IEnumerable<SqlString> objectDescriptions, string separator)
	{
		return KeywordExpressionsClause("DROP ", objectDescriptions, separator, encloseInBrackets: true);
	}

	internal static SqlString DropClause(SqlString expression)
	{
		return SqlString.Constant("DROP ") + EncloseInParens(expression);
	}

	internal static SqlString DropColumnClause(IEnumerable<SqlString> objectDescriptions, string separator)
	{
		return KeywordExpressionsClause("DROP COLUMN ", objectDescriptions, separator, encloseInBrackets: false);
	}

	internal static SqlString DropConstraintClause(params string[] constraintSourceParts)
	{
		return KeywordObjectClause("DROP CONSTRAINT ", constraintSourceParts, encloseInBrackets: false);
	}

	internal static SqlString DropFullTextIndexClause(params string[] indexSourceParts)
	{
		return KeywordObjectClause("DROP FULLTEXT INDEX ON ", indexSourceParts, encloseInBrackets: false);
	}

	internal static SqlString DropFunctionClause(params string[] functionSourceParts)
	{
		return KeywordObjectClause("DROP FUNCTION ", functionSourceParts, encloseInBrackets: false);
	}

	internal static SqlString DropIndexClause(params string[] indexSourceParts)
	{
		return KeywordObjectClause("DROP INDEX ", indexSourceParts, encloseInBrackets: false);
	}

	internal static SqlString DropProcedureClause(params string[] procedureSourceParts)
	{
		return KeywordObjectClause("DROP PROCEDURE ", procedureSourceParts, encloseInBrackets: false);
	}

	internal static SqlString DropTableClause(params string[] tableSourceParts)
	{
		return KeywordObjectClause("DROP TABLE ", tableSourceParts, encloseInBrackets: false);
	}

	internal static SqlString DropTriggerClause(params string[] triggerSourceParts)
	{
		return KeywordObjectClause("DROP TRIGGER ", triggerSourceParts, encloseInBrackets: false);
	}

	internal static SqlString DropViewClause(params string[] viewSourceParts)
	{
		return KeywordObjectClause("DROP VIEW ", viewSourceParts, encloseInBrackets: false);
	}

	internal static SqlString EqualsClause(SqlString lhsExpression, SqlString rhsExpression)
	{
		return lhsExpression + SqlString.Constant(" = ") + rhsExpression;
	}

	internal static SqlString ForClause(params string[] identifierSourceParts)
	{
		return SqlString.Constant("FOR ") + SqlString.QualifiedIdentifier(identifierSourceParts);
	}

	internal static SqlString FromClause(params string[] sourceParts)
	{
		return SqlString.Constant("FROM ") + SqlString.QualifiedIdentifier(sourceParts);
	}

	internal static SqlString FromClause(string[] sourceParts, params SqlString[] parameters)
	{
		return SqlString.Constant("FROM ") + SqlString.QualifiedIdentifier(sourceParts) + EncloseInParens(parameters.SeparateBy(", "));
	}

	internal static SqlString ForeignKeyClause(IEnumerable<SqlString> columnNames, string separator)
	{
		return KeywordExpressionsClause("FOREIGN KEY ", columnNames, separator, encloseInBrackets: true);
	}

	internal static SqlString IfExistsClause(SqlString condition)
	{
		return SqlString.Constant("IF EXISTS ") + EncloseInParens(condition);
	}

	internal static SqlString IfNotExistsClause(SqlString condition)
	{
		return SqlString.Constant("IF NOT EXISTS ") + EncloseInParens(condition);
	}

	internal static SqlString InsertIntoClause(params string[] sourceParts)
	{
		return KeywordObjectClause("INSERT INTO ", sourceParts, encloseInBrackets: false);
	}

	internal static SqlString IsNullClause(params string[] identifier)
	{
		return SqlString.QualifiedIdentifier(identifier) + SqlString.Constant(" IS NULL");
	}

	internal static SqlString KeyIndexClause(params string[] indexSourceParts)
	{
		return SqlString.Constant("KEY INDEX ") + SqlString.QualifiedIdentifier(indexSourceParts);
	}

	internal static SqlString OnClause(params string[] identifierSourceParts)
	{
		return SqlString.Constant("ON ") + SqlString.QualifiedIdentifier(identifierSourceParts);
	}

	internal static SqlString OnDeleteClause(bool isCascadeDelete)
	{
		return SqlString.Constant("ON DELETE ") + (isCascadeDelete ? SqlString.Constant("CASCADE") : SqlString.Constant("NO ACTION"));
	}

	internal static SqlString PrimaryKeyClause(IEnumerable<SqlString> columnNames, string separator)
	{
		return KeywordExpressionsClause("PRIMARY KEY ", columnNames, separator, encloseInBrackets: true);
	}

	internal static SqlString ReferencesClause(string[] objectSourceParts, IEnumerable<SqlString> columnNames, string separator)
	{
		return SqlString.Constant("REFERENCES ") + SqlString.QualifiedIdentifier(objectSourceParts) + EncloseInParens(columnNames, separator);
	}

	internal static SqlString SelectClause(SqlString selectExpression, bool isDistinct = false)
	{
		return KeywordExpressionClause(isDistinct ? "SELECT DISTINCT " : "SELECT ", selectExpression, encloseInBrackets: false);
	}

	internal static SqlString SelectClause(IEnumerable<SqlString> expressions, string separator = ", ", bool isDistinct = false)
	{
		return KeywordExpressionClause(isDistinct ? "SELECT DISTINCT " : "SELECT ", expressions.SeparateBy(separator), encloseInBrackets: false);
	}

	internal static SqlString SetClauseWithAmphere(SqlString lhsVariable, SqlString rhsExpression)
	{
		return SqlString.Constant("SET ") + EqualsClause(SqlString.Ampersat + lhsVariable, rhsExpression);
	}

	internal static SqlString SetClause(SqlString lhsVariable, SqlString rhsExpression)
	{
		return SqlString.Constant("SET ") + EqualsClause(lhsVariable, rhsExpression);
	}

	internal static SqlString UniqueClause(IEnumerable<SqlString> objectDescriptions, string separator)
	{
		return KeywordExpressionsClause("UNIQUE ", objectDescriptions, separator, encloseInBrackets: true);
	}

	internal static SqlString UpdateClause(params string[] objectNameParts)
	{
		return SqlString.Constant("UPDATE ") + SqlString.QualifiedIdentifier(objectNameParts);
	}

	internal static SqlString WhereClause(SqlString whereExpression)
	{
		return KeywordExpressionClause("WHERE ", whereExpression, encloseInBrackets: false);
	}

	internal static SqlString WithClause(SqlString withExpression)
	{
		return KeywordExpressionClause("WITH ", withExpression, encloseInBrackets: false);
	}

	internal static SqlString EncloseInParens(SqlString value)
	{
		return SqlString.OpenParen + value + SqlString.CloseParen;
	}

	internal static SqlString EncloseInParens(IEnumerable<SqlString> values, string separator)
	{
		return EncloseInParens(values.SeparateBy(separator));
	}

	internal static SqlString MethodCall(string methodName, params SqlString[] parameters)
	{
		return SqlString.Constant(methodName) + SqlString.OpenParen + parameters.SeparateBy(", ") + SqlString.CloseParen;
	}

	internal static SqlString DeleteFromStatement(string[] objectNameParts, SqlString whereExpression)
	{
		return Statement(DeleteFromClause(objectNameParts), (whereExpression != null) ? WhereClause(whereExpression) : null);
	}

	internal static SqlString ExecStatement(SqlString procedureName, params Tuple<SqlString, SqlString>[] parameters)
	{
		return SqlString.Constant("EXEC ") + procedureName + SqlString.Space + EqualsClauses(parameters).SeparateBy(", ");
	}

	internal static SqlString ExecStatement(SqlString procedureName, params SqlString[] parameters)
	{
		return SqlString.Constant("EXEC ") + procedureName + SqlString.Space + parameters.SeparateBy(", ");
	}

	internal static SqlString ThrowStatement(int errorNumber, SqlString message, int state)
	{
		return SqlString.Constant("THROW ") + new SqlString[3]
		{
			SqlString.ValueAsConstant(errorNumber),
			message,
			SqlString.ValueAsConstant(state)
		}.SeparateBy(", ") + SqlString.Semicolon;
	}

	internal static SqlString SelectStatement(SqlString selectExpression, string[] objectNameParts, SqlString whereExpression = null, bool isDisctinct = false)
	{
		return Statement(SelectClause(selectExpression, isDisctinct), FromClause(objectNameParts), (whereExpression != null) ? WhereClause(whereExpression) : null);
	}

	internal static SqlString SelectStatement(SqlString selectExpression, string[] objectNameParts, SqlString[] fromParameters, SqlString whereExpression = null, bool isDisctinct = false)
	{
		return Statement(SelectClause(selectExpression, isDisctinct), FromClause(objectNameParts, fromParameters), (whereExpression != null) ? WhereClause(whereExpression) : null);
	}

	internal static SqlString Statement(params SqlString[] clauses)
	{
		return clauses.SeparateBy(" ");
	}

	internal static SqlString AddInvalidObjectDefinitionTryCatch(SqlString tryScript, string objectName)
	{
		return EncloseInTryCatch(tryScript, SqlString.Format("THROW 50008, N'The application contains one or more objects with an invalid definition. Verify that {0} has a valid definition before proceeding.', 1;", SqlString.Identifier(objectName)));
	}

	internal static SqlString EncloseInTryCatch(SqlString tryScript, SqlString catchScript)
	{
		if (SqlString.IsNullOrEmpty(tryScript))
		{
			return SqlString.Empty;
		}
		return SqlString.Format("BEGIN TRY EXECUTE({0}); END TRY BEGIN CATCH {1} END CATCH", SqlString.Value(tryScript), catchScript);
	}

	private static IEnumerable<SqlString> EqualsClauses(IEnumerable<Tuple<SqlString, SqlString>> nameValuePairs)
	{
		foreach (Tuple<SqlString, SqlString> nameValue in nameValuePairs)
		{
			yield return nameValue.Item1 + SqlString.Constant("=") + nameValue.Item2;
		}
	}

	private static SqlString KeywordExpressionClause(string keyword, SqlString expression, bool encloseInBrackets)
	{
		return SqlString.Constant(keyword) + (encloseInBrackets ? EncloseInParens(expression) : expression);
	}

	private static SqlString KeywordExpressionsClause(string keyword, IEnumerable<SqlString> expressions, string separator, bool encloseInBrackets)
	{
		return SqlString.Constant(keyword) + (encloseInBrackets ? EncloseInParens(expressions.SeparateBy(separator)) : expressions.SeparateBy(separator));
	}

	private static SqlString KeywordObjectClause(string keyword, string[] objectSourceParts, bool encloseInBrackets)
	{
		return SqlString.Constant(keyword) + (encloseInBrackets ? EncloseInParens(SqlString.QualifiedIdentifier(objectSourceParts)) : SqlString.QualifiedIdentifier(objectSourceParts));
	}
}
