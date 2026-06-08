using System;
using System.Globalization;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class SqlTableReference : ISqlPart
{
	private string tableName;

	private string tableTvfName;

	private string schema;

	private string alias;

	private IProjectServerSqlSessionProvider sessionProvider;

	public string TableAlias
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(alias))
			{
				return alias;
			}
			return tableTvfName;
		}
	}

	public string TableKey
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(alias))
			{
				return alias;
			}
			return tableName;
		}
	}

	protected SqlTableReference(string schema, string tableName, string alias, IProjectServerSqlSessionProvider sessionProvider)
	{
		this.tableName = tableName;
		tableTvfName = PSDatabaseUtility.GetSiteSelectionSqlFunctionName(tableName);
		this.sessionProvider = sessionProvider;
		this.schema = schema;
		this.alias = alias;
	}

	public static SqlTableReference GetInstance(string schema, string tableName, string alias, IProjectServerSqlSessionProvider sessionProvider)
	{
		if (string.IsNullOrWhiteSpace(schema))
		{
			throw new ArgumentException("schema parameter must not be null or an emtpy string");
		}
		if (string.IsNullOrWhiteSpace(tableName))
		{
			throw new ArgumentException("tableName parameter must not be null or an empty string");
		}
		return new SqlTableReference(schema, tableName, string.IsNullOrWhiteSpace(alias) ? null : alias, sessionProvider);
	}

	public bool IsSameTable(SqlTableReference otherTableRef)
	{
		if (string.IsNullOrWhiteSpace(schema) ? string.IsNullOrWhiteSpace(otherTableRef.schema) : schema.Equals(otherTableRef.schema, StringComparison.OrdinalIgnoreCase))
		{
			return tableName.Equals(otherTableRef.tableName, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	public virtual string GetSqlString()
	{
		string text = (string.IsNullOrWhiteSpace(schema) ? string.Format(CultureInfo.InvariantCulture, "[{0}](@siteId)", new object[1] { tableTvfName }) : string.Format(CultureInfo.InvariantCulture, "[{0}].[{1}](@siteId)", new object[2] { schema, tableTvfName }));
		if (!string.IsNullOrWhiteSpace(alias))
		{
			return string.Format(CultureInfo.InvariantCulture, "{0} AS [{1}]", new object[2] { text, alias });
		}
		return text;
	}
}
