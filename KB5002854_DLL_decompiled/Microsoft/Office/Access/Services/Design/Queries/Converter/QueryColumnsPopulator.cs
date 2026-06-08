using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design.Queries.Converter;

internal sealed class QueryColumnsPopulator : IDisposable
{
	private enum JoinType
	{
		OneToOne,
		OneToMany,
		ManyToOne,
		ManyToMany
	}

	private const string QueryName = "QueryName";

	private const string QueryColumn = "QueryColumn";

	private const string Definition = "Definition";

	private const string SimpleDefinition = "SimpleDefinition";

	private const string DependentOn = "DependentOn";

	private const string IsUpdatable = "IsUpdatable";

	private const string Key = "Key";

	private const string FKeyDetails = "FkeyDetails";

	private const string BaseTable = "BaseTable";

	private const string BaseColumn = "BaseColumn";

	private const string BaseAlias = "BaseAlias";

	private const string ParentTable = "ParentTable";

	private const string ParentColumn = "ParentColumn";

	private DataTable m_queryColumns;

	private DataTable m_keyColumns;

	private Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject m_queryObject;

	private string SingleMostTable;

	private string MostManyTable;

	private SecureSqlCommand m_SqlCommand;

	internal DataTable QueryColumns
	{
		get
		{
			return m_queryColumns;
		}
		set
		{
			m_queryColumns = value;
		}
	}

	internal DataTable KeyColumns
	{
		get
		{
			return m_keyColumns;
		}
		set
		{
			m_keyColumns = value;
		}
	}

	internal QueryColumnsPopulator(SecureSqlCommand command)
	{
		m_SqlCommand = command;
		m_queryColumns = new DataTable();
		m_keyColumns = new DataTable();
		m_queryColumns.Locale = CultureInfo.InvariantCulture;
		m_keyColumns.Locale = CultureInfo.InvariantCulture;
	}

	public void PopulateQueryColumns(Microsoft.Office.Access.Services.Design.Queries.QueryObject.QueryObject queryObject)
	{
		if (queryObject == null)
		{
			ULS.SendTraceTag(791641u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Unexpected, "QueryColumnsPopulator.PopulateQueryColumns: queryObject is null.");
			throw new ArgumentNullException("queryObject");
		}
		m_queryObject = queryObject;
		try
		{
			ULS.SendTraceTag(791642u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "QueryColumnsPopulator.PopulateQueryColumns: Starting Population of QueryColumns for Query {0}", m_queryObject.Name);
			InsertQueryColumnsInDataTable();
			InsertTableDependenciesInformation();
			InsertIsUpdatableColumnInformation();
			CommitQueryColumnsDataTableToSql(m_queryObject.Name);
			ULS.SendTraceTag(791643u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "QueryColumnsPopulator.PopulateQueryColumns: Finished Population of QueryColumns for Query {0}", m_queryObject.Name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(791644u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Monitorable, "QueryColumnsPopulator.PopulateQueryColumns: Exception thrown: {{{0}}}", ex);
		}
	}

	public static void RemoveQueryColumns(string queryName, SqlCommandScope scope, SecureSqlCommand command)
	{
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "QueryColumnsDelete");
		command.CommandType = CommandType.StoredProcedure;
		command.Parameters.Clear();
		command.Parameters.Add("@objectName", SqlDbType.NVarChar).Value = queryName;
		command.ExecuteNonQueryLogged(scope);
	}

	public void CreateOrUpdateShimQuery(SqlSourceType queryType, bool create)
	{
		m_queryObject.Namespace = "AccessRunTime";
		m_queryObject.Restriction = null;
		m_queryObject.UpdateNamespaceOfQuerySources("AccessRunTime");
		try
		{
			SqlString commandText = QueryConverter.CreateQueryTSQL(m_queryObject, create);
			if (create)
			{
				m_SqlCommand.CommandType = CommandType.Text;
				m_SqlCommand.CommandText = SqlString.Format("IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'{0}')) DROP {1} {2}", SqlString.QualifiedIdentifier("AccessRunTime", m_queryObject.Name), SqlString.Constant((queryType == SqlSourceType.View) ? "VIEW" : "FUNCTION"), SqlString.QualifiedIdentifier("AccessRunTime", m_queryObject.Name));
				m_SqlCommand.ExecuteNonQueryLogged();
			}
			m_SqlCommand.SetCommandText(commandText, CommandType.Text);
			m_SqlCommand.ExecuteNonQueryLogged();
			ULS.SendTraceTag(791645u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Medium, "QueryColumnsPopulator.CreateOrUpdateShimQuery: Shim Query for {0} has been created/updated ", m_queryObject.Name);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(791646u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Monitorable, "QueryColumnsPopulator.CreateOrUpdateShimQuery: Exception thrown: {{{0}}}", ex);
		}
	}

	public static void DropShimQuery(string queryName, SqlSourceType objectType, SqlCommandScope scope, SecureSqlCommand command)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Format(" IF EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID(N'{0}') AND type IN ('V', 'IF')) {1}", SqlString.QualifiedIdentifier("AccessRunTime", queryName), (objectType == SqlSourceType.View) ? SqlScript.DropViewClause("AccessRunTime", queryName) : SqlScript.DropFunctionClause("AccessRunTime", queryName));
		command.ExecuteNonQueryLogged(scope);
	}

	public DataRow[] GetQueryColumns()
	{
		return m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}'", new object[1] { m_queryObject.Name }));
	}

	public void Dispose()
	{
		m_queryColumns.Dispose();
		m_keyColumns.Dispose();
	}

	private void InsertQueryColumnsInDataTable()
	{
		int num = 0;
		DataRow[] array = m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}'", new object[1] { m_queryObject.Name }));
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			dataRow.Delete();
		}
		m_queryColumns.AcceptChanges();
		ArrayList arrayList = new ArrayList();
		try
		{
			foreach (QueryObjectOutputBase output in m_queryObject.Outputs)
			{
				DataRow dataRow2 = m_queryColumns.NewRow();
				dataRow2["QueryName"] = m_queryObject.Name;
				if (output is QueryObjectOutputDirect queryObjectOutputDirect)
				{
					string name = queryObjectOutputDirect.Source.Name;
					string name2 = queryObjectOutputDirect.Name;
					string alias = queryObjectOutputDirect.Source.Alias;
					num++;
					arrayList.Add(new Tuple<string, string>(queryObjectOutputDirect.Name, "@P" + num));
					dataRow2["QueryColumn"] = queryObjectOutputDirect.DisplayName;
					dataRow2["Definition"] = queryObjectOutputDirect.Name;
					dataRow2["SimpleDefinition"] = "@P" + num;
					dataRow2["IsUpdatable"] = 1;
					dataRow2["BaseTable"] = name;
					dataRow2["BaseColumn"] = name2;
					dataRow2["BaseAlias"] = alias;
				}
				if (output is QueryObjectOutputCalculated queryObjectOutputCalculated)
				{
					string text = queryObjectOutputCalculated.Expression.GetSqlExpression().ToString();
					string text2 = string.Empty;
					foreach (Tuple<string, string> item in arrayList)
					{
						if (text.Contains(item.Item1.ToString()))
						{
							text = text.Replace("[" + item.Item1.ToString() + "]", item.Item2.ToString());
							text2 = text2 + item.Item2.ToString() + ",";
						}
					}
					dataRow2["QueryColumn"] = queryObjectOutputCalculated.DisplayName;
					dataRow2["Definition"] = queryObjectOutputCalculated.Expression.AxlExpression.ToString();
					dataRow2["SimpleDefinition"] = text;
					dataRow2["DependentOn"] = text2;
					dataRow2["IsUpdatable"] = 0;
				}
				m_queryColumns.Rows.Add(dataRow2);
				dataRow2.AcceptChanges();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(791647u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Unexpected, "QueryColumnsPopulator.InsertQueryColumnsInDataTable: Exception thrown trying to populate queryColumns {{{0}}}", ex);
			throw;
		}
	}

	private void InsertTableDependenciesInformation()
	{
		if (m_queryObject.Joins.Count <= 1)
		{
			if (m_queryObject.Joins[0] is QueryObjectSource queryObjectSource)
			{
				MostManyTable = queryObjectSource.Name;
			}
			else if (!InOrderTraversal(m_queryObject.Joins[0]))
			{
				SingleMostTable = string.Empty;
				MostManyTable = string.Empty;
				ULS.SendTraceTag(791648u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.Verbose, "QueryColumnsPopulator: MostManyTable not found for Query {0}", m_queryObject.Name);
			}
		}
	}

	private bool InOrderTraversal(QueryObjectJoinTreeNode node)
	{
		if (node is QueryObjectSource queryObjectSource)
		{
			if (m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}'", new object[1] { queryObjectSource.Name })).Length > 0)
			{
				queryObjectSource.Namespace = "AccessRunTime";
			}
			return true;
		}
		QueryObjectJoin queryObjectJoin = node as QueryObjectJoin;
		if (!InOrderTraversal(queryObjectJoin.LeftChild))
		{
			return false;
		}
		if (queryObjectJoin.KeyPairs.Count > 1)
		{
			return false;
		}
		QueryObjectJoin.JoinKeyPair firstJoinKey = GetFirstJoinKey(queryObjectJoin);
		string name = firstJoinKey.LeftSource.Name;
		string leftProperty = firstJoinKey.LeftProperty;
		string name2 = firstJoinKey.RightSource.Name;
		string rightProperty = firstJoinKey.RightProperty;
		switch (FindJoinType(name, leftProperty, name2, rightProperty))
		{
		case JoinType.OneToMany:
			InsertTableDependencyInformation(JoinType.OneToMany, firstJoinKey);
			if (queryObjectJoin.Type == QueryObjectJoin.QueryObjectJoinType.LeftOuter)
			{
				return false;
			}
			if (queryObjectJoin.Type == QueryObjectJoin.QueryObjectJoinType.Inner)
			{
				queryObjectJoin.Type = QueryObjectJoin.QueryObjectJoinType.FullOuter;
			}
			if (string.IsNullOrEmpty(MostManyTable) || MostManyTable == name)
			{
				if (string.IsNullOrEmpty(SingleMostTable))
				{
					SingleMostTable = name;
				}
				MostManyTable = name2;
			}
			else if (SingleMostTable == name2)
			{
				SingleMostTable = name;
			}
			else if (!(MostManyTable == name2))
			{
				return false;
			}
			break;
		case JoinType.ManyToOne:
			InsertTableDependencyInformation(JoinType.ManyToOne, firstJoinKey);
			if (queryObjectJoin.Type == QueryObjectJoin.QueryObjectJoinType.RightOuter)
			{
				return false;
			}
			if (queryObjectJoin.Type == QueryObjectJoin.QueryObjectJoinType.Inner)
			{
				queryObjectJoin.Type = QueryObjectJoin.QueryObjectJoinType.FullOuter;
			}
			if (string.IsNullOrEmpty(SingleMostTable) || SingleMostTable == name)
			{
				SingleMostTable = name2;
				if (string.IsNullOrEmpty(MostManyTable))
				{
					MostManyTable = name;
				}
			}
			else if (MostManyTable == name2)
			{
				MostManyTable = name;
			}
			else if (!(MostManyTable == name))
			{
				return false;
			}
			break;
		case JoinType.ManyToMany:
			return false;
		case JoinType.OneToOne:
			if (!string.IsNullOrEmpty(SingleMostTable) && !string.IsNullOrEmpty(MostManyTable))
			{
				if (name == SingleMostTable)
				{
					SingleMostTable = name2;
				}
				if (!(name == MostManyTable))
				{
					return false;
				}
				MostManyTable = name2;
			}
			break;
		}
		if (!InOrderTraversal(queryObjectJoin.RightChild))
		{
			return false;
		}
		return true;
	}

	private void InsertIsUpdatableColumnInformation()
	{
		DataRow[] array = m_keyColumns.Select(string.Format(CultureInfo.InvariantCulture, "TABLE_NAME = '{0}'", new object[1] { MostManyTable }));
		ICollection<string> collection = new List<string>(array.Length);
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			collection.Add(dataRow["COLUMN_NAME"].ToString());
		}
		array = m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}' AND Key = 'PKEY'", new object[1] { MostManyTable }));
		DataRow[] array3 = array;
		foreach (DataRow dataRow2 in array3)
		{
			collection.Add(dataRow2["QueryColumn"].ToString());
		}
		bool flag = m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}'", new object[1] { MostManyTable })).Length > 0;
		ICollection<string> collection2 = null;
		if (flag)
		{
			DataRow[] array4 = m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}' AND IsUpdatable = 1", new object[1] { MostManyTable }));
			if (array4.Length > 0)
			{
				collection2 = new List<string>();
				DataRow[] array5 = array4;
				foreach (DataRow dataRow3 in array5)
				{
					collection2.Add(dataRow3["QueryColumn"].ToString());
				}
			}
		}
		bool flag2 = m_queryObject.IsDistinct || m_queryObject.Groups.Count > 0;
		DataRow[] array6 = m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}'", new object[1] { m_queryObject.Name }));
		DataRow[] array7 = array6;
		foreach (DataRow dataRow4 in array7)
		{
			dataRow4.BeginEdit();
			if (dataRow4["BaseTable"].Equals(MostManyTable))
			{
				if (collection.Contains(dataRow4["BaseColumn"].ToString()))
				{
					dataRow4["IsUpdatable"] = false;
					dataRow4["Key"] = "PKEY";
					collection.Remove(dataRow4["BaseColumn"].ToString());
				}
				else
				{
					dataRow4["IsUpdatable"] = !flag2 && (!flag || (collection2?.Contains(dataRow4["BaseColumn"].ToString()) ?? false));
				}
			}
			if (!dataRow4["BaseTable"].Equals(MostManyTable))
			{
				dataRow4["IsUpdatable"] = 0;
			}
			DataRow[] array8 = m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}' AND QueryColumn = '{1}' ", new object[2]
			{
				dataRow4["BaseTable"],
				dataRow4["BaseColumn"]
			}));
			dataRow4["ParentTable"] = ((array8.Length > 0) ? array8[0]["ParentTable"] : ((dataRow4["BaseTable"] == null || Convert.IsDBNull(dataRow4["BaseTable"])) ? dataRow4["QueryName"] : dataRow4["BaseTable"]));
			dataRow4["ParentColumn"] = ((array8.Length > 0) ? array8[0]["ParentColumn"] : ((dataRow4["BaseColumn"] == null || Convert.IsDBNull(dataRow4["BaseColumn"])) ? dataRow4["QueryColumn"] : dataRow4["BaseColumn"]));
			dataRow4.AcceptChanges();
		}
		if (collection.Count > 0)
		{
			DataRow[] array9 = array6;
			foreach (DataRow dataRow5 in array9)
			{
				dataRow5["IsUpdatable"] = false;
			}
		}
	}

	private void CommitQueryColumnsDataTableToSql(string currentObjectName)
	{
		try
		{
			RemoveQueryColumns(currentObjectName, null, m_SqlCommand);
			QueryColumnsInsert(m_SqlCommand, GetDataTableToCommit(m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}'", new object[1] { currentObjectName }))));
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2212442u, ULSCat.msoulscat_ACCSRV_Query, ULSTraceLevel.High, "QueryColumnsPopulator.CommitQueryColumnsDataTableToSql: An unexpected error happened while Committing Querycolumns to SQL {{{0}}}.", ex);
			throw;
		}
	}

	private void InsertTableDependencyInformation(JoinType joinType, QueryObjectJoin.JoinKeyPair joinKey)
	{
		string text = ((joinType == JoinType.OneToMany) ? joinKey.LeftSource.Name : joinKey.RightSource.Name);
		string text2 = ((joinType == JoinType.OneToMany) ? joinKey.LeftProperty : joinKey.RightProperty);
		string text3 = ((joinType == JoinType.OneToMany) ? joinKey.RightSource.Name : joinKey.LeftSource.Name);
		string text4 = ((joinType == JoinType.OneToMany) ? joinKey.RightProperty : joinKey.LeftProperty);
		DataRow[] array = m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}' AND BaseTable = '{1}' AND BaseColumn = '{2}'", new object[3] { m_queryObject.Name, text3, text4 }));
		string value = string.Empty;
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			dataRow.BeginEdit();
			DataRow[] array3 = m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}' AND BaseTable = '{1}' AND BaseColumn = '{2}'", new object[3] { m_queryObject.Name, text, text2 }));
			if (array3.Length > 0)
			{
				dataRow["Key"] = "FKEY";
				dataRow["FkeyDetails"] = string.Concat(dataRow["FkeyDetails"], ",", array3[0]["QueryColumn"].ToString());
			}
			else
			{
				dataRow["Key"] = "FKEY";
			}
			value = dataRow["SimpleDefinition"].ToString();
			dataRow.AcceptChanges();
		}
		array = m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}' AND BaseTable = '{1}'", new object[2] { m_queryObject.Name, text }));
		DataRow[] array4 = array;
		foreach (DataRow dataRow2 in array4)
		{
			dataRow2.BeginEdit();
			dataRow2["DependentOn"] = value;
			dataRow2.AcceptChanges();
		}
	}

	private JoinType FindJoinType(string leftBaseTable, string leftBaseColumn, string rightBaseTable, string rightBaseColumn)
	{
		bool flag = false;
		bool flag2 = false;
		DataRow[] array = m_keyColumns.Select(string.Format(CultureInfo.InvariantCulture, "TABLE_NAME = '{0}' AND COLUMN_NAME='{1}'", new object[2] { leftBaseTable, leftBaseColumn }));
		if (array.Length > 0)
		{
			flag = true;
		}
		else
		{
			array = m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}' AND QueryColumn ='{1}' AND Key = '{2}'", new object[3] { leftBaseTable, leftBaseColumn, "PKEY" }));
			if (array.Length > 0)
			{
				flag = true;
			}
		}
		array = m_keyColumns.Select(string.Format(CultureInfo.InvariantCulture, "TABLE_NAME = '{0}' AND COLUMN_NAME='{1}'", new object[2] { rightBaseTable, rightBaseColumn }));
		if (array.Length > 0)
		{
			flag2 = true;
		}
		else
		{
			array = m_queryColumns.Select(string.Format(CultureInfo.InvariantCulture, "QueryName = '{0}' AND QueryColumn ='{1}' AND Key = '{2}'", new object[3] { rightBaseTable, rightBaseColumn, "PKEY" }));
			if (array.Length > 0)
			{
				flag2 = true;
			}
		}
		if (flag)
		{
			if (!flag2)
			{
				return JoinType.OneToMany;
			}
			return JoinType.OneToOne;
		}
		if (!flag2)
		{
			return JoinType.ManyToMany;
		}
		return JoinType.ManyToOne;
	}

	private static QueryObjectJoin.JoinKeyPair GetFirstJoinKey(QueryObjectJoin join)
	{
		IEnumerator enumerator = join.KeyPairs.GetEnumerator();
		if (enumerator.MoveNext())
		{
			return (QueryObjectJoin.JoinKeyPair)enumerator.Current;
		}
		return null;
	}

	private static void QueryColumnsInsert(SecureSqlCommand command, DataTable dataTableToCommit)
	{
		SqlParameter sqlParameter = new SqlParameter("@QueryColumnsData", SqlDbType.Structured);
		sqlParameter.TypeName = SqlSecurity.EscapeQualifiedIdentifier("AccessSystem", "QueryColumnsTable");
		sqlParameter.Value = dataTableToCommit;
		command.Parameters.Clear();
		command.Parameters.Add(sqlParameter);
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "QueryColumnsInsert");
		command.CommandType = CommandType.StoredProcedure;
		command.ExecuteNonQueryLogged();
	}

	private DataTable GetDataTableToCommit(DataRow[] rowsToCommit)
	{
		DataTable dataTable = m_queryColumns.Clone();
		foreach (DataRow row in rowsToCommit)
		{
			dataTable.ImportRow(row);
		}
		return dataTable;
	}
}
