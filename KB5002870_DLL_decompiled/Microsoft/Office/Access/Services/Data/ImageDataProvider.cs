using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Schema;

namespace Microsoft.Office.Access.Services.Data;

internal static class ImageDataProvider
{
	private const string ImageTablePostfix = "?Images";

	public static string GetImageTableName(string tableName)
	{
		return tableName + "?Images";
	}

	public static bool IsImageTable(string tableName)
	{
		if (string.IsNullOrEmpty(tableName))
		{
			return false;
		}
		return tableName.EndsWith("?Images", StringComparison.OrdinalIgnoreCase);
	}

	internal static string GetBaseTableName(string recordSource, string fieldName, SecureSqlCommand command)
	{
		SqlParameter[] array = new SqlParameter[command.Parameters.Count];
		command.Parameters.CopyTo(array, 0);
		command.Parameters.Clear();
		command.SetCommandText(SqlString.Format("SELECT [BaseTable] FROM [AccessSystem].[GetFieldSchemaCache] WHERE [ObjectName] = {0} AND [Name] = {1}", SqlString.Value(recordSource), SqlString.Value(fieldName)), CommandType.Text);
		string text = null;
		object obj = command.ExecuteScalarLogged();
		text = ((!(obj is DBNull)) ? ((string)obj) : recordSource);
		command.Parameters.AddRange(array);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return recordSource;
	}

	internal static SqlString GetInsertImageCommandText(SecureSqlCommand command, string recordSource, string fieldName, int keyValue, byte[] newImageValue)
	{
		string baseTableName = GetBaseTableName(recordSource, fieldName, command);
		string imageTableName = GetImageTableName(baseTableName);
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		sqlStringBuilder.AppendLine(SqlString.Constant("DECLARE @id INT;"));
		sqlStringBuilder.AppendLine(SqlString.Format("INSERT INTO {0} ({1}) VALUES ({2}); SELECT @id = SCOPE_IDENTITY();", SqlString.QualifiedIdentifier("Access", imageTableName), SqlString.Identifier("Image"), SqlString.ValueAsConstant(newImageValue)));
		sqlStringBuilder.Append(SqlString.Format(" SELECT {0} FROM {1} WHERE {2} > (@id - {3});", SqlString.Identifier("ID"), SqlString.QualifiedIdentifier("Access", imageTableName), SqlString.Identifier("ID"), SqlString.ValueAsConstant(1)));
		if (keyValue > 0)
		{
			sqlStringBuilder.Append(SqlString.Format(" DELETE FROM {0} WHERE {1} = {2};", SqlString.QualifiedIdentifier("Access", imageTableName), SqlString.Identifier("ID"), SqlString.ValueAsConstant(keyValue)));
		}
		return sqlStringBuilder.ToString();
	}

	internal static SqlString GetRetreiveImageCommandText(SecureSqlCommand command, string recordSource, string imageField, int keyValue)
	{
		string baseTableName = GetBaseTableName(recordSource, imageField, command);
		string imageTableName = GetImageTableName(baseTableName);
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		sqlStringBuilder.Append(SqlString.Format(" SELECT {0} FROM {1} WHERE {2} = {3};", SqlString.Identifier("Image"), SqlString.QualifiedIdentifier("Access", imageTableName), SqlString.Identifier("ID"), SqlString.ValueAsConstant(keyValue)));
		return sqlStringBuilder.ToString();
	}

	internal static SqlString GetDeleteImagesAfterUpdateCommandText(SecureSqlCommand command, AccessObjectSchema objectSchema, string[] identifiers, object[] newValues, object[] oldValues)
	{
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		for (int i = 0; i < identifiers.Length; i++)
		{
			string fieldName = identifiers[i];
			FieldInfo fieldInfoObject = objectSchema.GetFieldInfoObject(fieldName);
			if (fieldInfoObject.IsImage && oldValues[i] != null && newValues[i] is DBNull)
			{
				string imageTableName = GetImageTableName(GetBaseTableName(objectSchema.ObjectName, fieldName, command));
				sqlStringBuilder.Append(SqlString.Format(" DELETE FROM {0} WHERE {1} = {2};", SqlString.QualifiedIdentifier("Access", imageTableName), SqlString.Identifier("ID"), SqlString.ValueAsConstant(Convert.ToInt32(oldValues[i], CultureInfo.InvariantCulture))));
			}
		}
		return sqlStringBuilder.ToString();
	}

	internal static SqlString GetDeleteImagesAfterDeleteCommandText(IEnumerable<Column> imageFields, string baseTableName, SqlString whereClause)
	{
		SqlString tempTableName = SqlString.Format("@{0}", SqlString.ValueAsConstant(Guid.NewGuid().ToByteArray()));
		SqlString sqlString = SqlString.Format("@{0}", SqlString.ValueAsConstant(Guid.NewGuid().ToByteArray()));
		SqlStringBuilder sqlStringBuilder = new SqlStringBuilder();
		string imageTableName = GetImageTableName(baseTableName);
		IEnumerable<SqlString> items = imageFields.Select((Column field) => SqlString.Identifier(field.Name) + SqlString.Space + SqlString.ValueAsConstant(field.SqlType));
		IEnumerable<SqlString> items2 = imageFields.Select((Column field) => SqlString.Identifier(field.Name));
		IEnumerable<SqlString> items3 = imageFields.Select((Column field) => SqlString.Constant("DELETED.") + SqlString.Identifier(field.Name));
		IEnumerable<SqlString> items4 = imageFields.Select((Column field) => SqlString.Constant("SELECT ") + SqlString.Identifier(field.Name) + SqlString.Format(" FROM {0}", tempTableName));
		sqlStringBuilder.Append(SqlString.Format(" DECLARE {0} table ({1}); ", tempTableName, items.SeparateBy(", ")));
		sqlStringBuilder.Append(SqlString.Format(" DECLARE {0} table(ImgId int); ", sqlString));
		sqlStringBuilder.Append(SqlString.Format("DELETE FROM {0} OUTPUT {1} INTO {2} ({3}) {4}; ", SqlString.QualifiedIdentifier("Access", baseTableName), items3.SeparateBy(", "), tempTableName, items2.SeparateBy(", "), SqlString.IsNullOrEmpty(whereClause) ? SqlString.Empty : whereClause));
		sqlStringBuilder.AppendLine(SqlString.Constant(" SELECT @@rowCount; "));
		sqlStringBuilder.Append(SqlString.Format("INSERT INTO {0} {1}; ", sqlString, items4.SeparateBy(" UNION ")));
		sqlStringBuilder.Append(SqlString.Format("DELETE FROM {0} WHERE [ID] IN (SELECT [ImgId] FROM {1}); ", SqlString.QualifiedIdentifier("Access", imageTableName), sqlString));
		return sqlStringBuilder.ToString();
	}
}
