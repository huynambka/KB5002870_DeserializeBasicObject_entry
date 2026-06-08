using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Xml;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Links;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.Design.Tables;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

public class LinkedTable : AccessObject
{
	private Dictionary<string, Column> m_columns;

	private Key m_primaryKey;

	internal IDictionary<string, Column> Columns => m_columns;

	public LinkedTable()
		: base(InternalType.LinkedTable)
	{
		base.ObjectTypeDescription = SqlSourceType.LinkedTable;
	}

	internal override void Update(string newDescription, XmlNode newDefinition)
	{
		base.Description = (string.IsNullOrEmpty(newDescription) ? null : newDescription);
		Definition = newDefinition.OuterXml;
		CreateFromTableCompiler();
		Microsoft.Office.Access.Services.Design.Links.TsqlWriter tsqlWriter = new Microsoft.Office.Access.Services.Design.Links.TsqlWriter();
		tsqlWriter.WriteCreateOrUpdateLinkedTable(this, fUpdate: true);
		SqlString alterStatement = tsqlWriter.ToSqlString();
		ApplicationCommandScope scope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("CreateLinkedTable");
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				secureSqlCommand.CommandText = alterStatement;
				secureSqlCommand.ExecuteNonQueryLogged(scope);
				InitializeUpdateCommand(secureSqlCommand);
				secureSqlCommand.ExecuteNonQueryLogged(scope);
				AccessObject.UpdateSchemaCaches(scope, secureSqlCommand, base.Name);
				UpdatePrimaryKeyInformationInCache(scope, secureSqlCommand);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				sqlTransaction.Rollback();
				ULS.SendExceptionTag(1341526u, ULSCat.msoulscat_ACCSRV_Design, ex2, "LinkedTable.Update: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
	}

	internal override void Create()
	{
		CreateFromTableCompiler();
		Microsoft.Office.Access.Services.Design.Links.TsqlWriter tsqlWriter = new Microsoft.Office.Access.Services.Design.Links.TsqlWriter();
		tsqlWriter.WriteCreateOrUpdateLinkedTable(this, fUpdate: false);
		SqlString createStatement = tsqlWriter.ToSqlString();
		ApplicationCommandScope scope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("CreateLinkedTable");
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				secureSqlCommand.CommandText = createStatement;
				try
				{
					secureSqlCommand.ExecuteNonQueryLogged(scope);
				}
				catch (SqlException ex)
				{
					if (ex.Number == 2627)
					{
						throw new ApplicationDesignException(AccessServerMessageId.ObjectAlreadyExists);
					}
					throw;
				}
				InitializeInsertCommand(secureSqlCommand);
				secureSqlCommand.ExecuteNonQueryLogged(scope);
				base.ID = Convert.ToInt32(secureSqlCommand.Parameters["@id"].Value, CultureInfo.InvariantCulture);
				AccessObject.UpdateSchemaCaches(scope, secureSqlCommand, base.Name);
				UpdatePrimaryKeyInformationInCache(scope, secureSqlCommand);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				sqlTransaction.Rollback();
				ULS.SendExceptionTag(825035u, ULSCat.msoulscat_ACCSRV_Design, ex3, "LinkedTable.Create: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
	}

	internal override void Delete()
	{
		ULS.SendTraceTag(893278u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "LinkedTable.Delete: ID='{0}', Name='{1}'.", base.ID, base.Name);
		ApplicationCommandScope scope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("DeleteLinkedTable");
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				secureSqlCommand.CommandText = SqlScript.DropViewClause("Access", base.Name);
				secureSqlCommand.ExecuteNonQueryLogged(scope);
				InitializeDeleteCommand(secureSqlCommand);
				secureSqlCommand.ExecuteNonQueryLogged(scope);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				sqlTransaction.Rollback();
				ULS.SendExceptionTag(893279u, ULSCat.msoulscat_ACCSRV_Design, ex2, "LinkedTable.Delete: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
		ULS.SendTraceTag(893280u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "LinkedTable.Delete: Finished. Name='{0}'.", base.Name);
	}

	internal void CreateFromTableCompiler()
	{
		Table table = (Table)AccessObjectFactory.CreateAccessObject(base.Name, AccessObjectType.Table, base.DefinitionNode, null);
		CsdlCompiler csdlCompiler = new CsdlCompiler();
		csdlCompiler.CompileTableFromDefinition(table, table.Definition, new ValidateLinkedTableCsdl());
		m_columns = new Dictionary<string, Column>(table.Columns);
		m_primaryKey = table.PrimaryKey;
	}

	internal void UpdatePrimaryKeyInformationInCache(ApplicationCommandScope commandScope, SecureSqlCommand command)
	{
		if (m_primaryKey != null && m_primaryKey.KeyColumns != null)
		{
			string key = m_primaryKey.KeyColumns.Single().Key;
			command.SetCommandText(SqlString.QualifiedIdentifier("AccessSystem", "UpdateRemotingSchemaCachePKInfo"), CommandType.StoredProcedure);
			command.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = base.Name;
			command.Parameters.Add("@columnName", SqlDbType.NVarChar, 128).Value = key;
			command.ExecuteNonQueryLogged(commandScope);
		}
	}
}
