using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.DataMacros;
using Microsoft.Office.Access.Services.Design.DataMacros.Compiler;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

public class DataMacro : AccessObject
{
	private readonly int EventDataMacroNameSuffixLength = "_AFTER_INSERT".Length;

	private DataMacroEventType m_eventType;

	internal DataMacroEventType EventType
	{
		get
		{
			if (m_eventType != DataMacroEventType.Unknown)
			{
				return m_eventType;
			}
			if (base.Name.StartsWith("_dm_", StringComparison.Ordinal))
			{
				switch (base.Name.Substring(base.Name.Length - EventDataMacroNameSuffixLength))
				{
				case "_AFTER_INSERT":
					m_eventType = DataMacroEventType.AfterInsert;
					break;
				case "_AFTER_UPDATE":
					m_eventType = DataMacroEventType.AfterUpdate;
					break;
				case "_AFTER_DELETE":
					m_eventType = DataMacroEventType.AfterDelete;
					break;
				}
			}
			else
			{
				m_eventType = DataMacroEventType.None;
			}
			return m_eventType;
		}
		set
		{
			m_eventType = value;
		}
	}

	public DataMacro()
		: base(InternalType.SqlObject)
	{
		m_eventType = DataMacroEventType.Unknown;
	}

	internal override void Create()
	{
		ULS.SendTraceTag(262809u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.Create: Name='{0}'.", base.Name);
		SqlString macroCreationScript = CompileToTsql(isNew: true);
		ApplicationCommandScope scope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("CreateProc");
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				secureSqlCommand.CommandType = CommandType.Text;
				secureSqlCommand.CommandText = macroCreationScript;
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
				base.ID = InsertMetadata(scope, secureSqlCommand);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				ULS.SendExceptionTag(128386u, ULSCat.msoulscat_ACCSRV_Design, ex3, "DataMacro.Create: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
				sqlTransaction.Rollback();
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
		ULS.SendTraceTag(128387u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.Create: Finished. Name='{0}'.", base.Name);
	}

	internal override void Rename(string newName)
	{
		ULS.SendTraceTag(824610u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.Rename: ID: '{0}'. Name: '{1}'. New Name: '{2}'.", base.ID, base.Name, newName);
		if (IsOnDeployMacro(base.Name))
		{
			ULS.SendTraceTag(4470367u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.Rename: Blocked the attempt to rename '{0}' Data Macro.", base.Name);
			throw new ApplicationDesignException(AccessServerMessageId.AccessRenameException_ObjectRenameDisallowed, base.Name);
		}
		if (string.Equals(base.Name, newName, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(824611u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.Rename: No changes detected. Name: '{0}'.", base.Name);
			return;
		}
		string oldName = base.Name;
		try
		{
			base.Name = newName;
			SqlString commandText = CompileToTsql(isNew: true);
			ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
			SqlRetryUtil.TransactionalSession session = delegate
			{
				using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
				using SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction();
				secureSqlCommand.Transaction = sqlTransaction;
				try
				{
					DeleteDatabaseObject(commandScope, secureSqlCommand, oldName);
					secureSqlCommand.CommandType = CommandType.Text;
					secureSqlCommand.CommandText = commandText;
					try
					{
						secureSqlCommand.ExecuteNonQueryLogged(commandScope);
					}
					catch (SqlException ex)
					{
						if (ex.Number == 2627)
						{
							throw new ApplicationDesignException(AccessServerMessageId.ObjectAlreadyExists);
						}
						throw;
					}
					UpdateMetadata(commandScope, secureSqlCommand);
					sqlTransaction.Commit();
				}
				catch (ConnectionRetryException)
				{
					throw;
				}
				catch (Exception ex3)
				{
					sqlTransaction.Rollback();
					ULS.SendExceptionTag(824640u, ULSCat.msoulscat_ACCSRV_Design, ex3, "DataMacro.Rename: Failed to apply T-SQL command(s): '{0}'. Transaction rolled back.", secureSqlCommand.CommandText);
					throw;
				}
			};
			SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
		}
		catch
		{
			base.Name = oldName;
			throw;
		}
	}

	internal override void Update(string newDescription, XmlNode newDefinition)
	{
		ULS.SendTraceTag(381074u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.Update: Name='{0}'.", base.Name);
		string outerXml = newDefinition.OuterXml;
		if (string.Equals(newDescription, base.Description, StringComparison.Ordinal) && string.Equals(outerXml, Definition, StringComparison.Ordinal))
		{
			ULS.SendTraceTag(381075u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "DataMacro.Update: No change was detected. Name='{0}'.", base.Name);
			return;
		}
		base.Description = (string.IsNullOrEmpty(newDescription) ? null : newDescription);
		Definition = outerXml;
		SqlString macroCreationScript = CompileToTsql(isNew: false);
		ApplicationCommandScope scope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("UpdateProc");
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				secureSqlCommand.CommandType = CommandType.Text;
				secureSqlCommand.CommandText = macroCreationScript;
				secureSqlCommand.ExecuteNonQueryLogged(scope);
				UpdateMetadata(scope, secureSqlCommand);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				sqlTransaction.Rollback();
				ULS.SendExceptionTag(381077u, ULSCat.msoulscat_ACCSRV_Design, ex2, "DataMacro.Update: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
		ULS.SendTraceTag(381078u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.Update: Finished. Name='{0}'.", base.Name);
	}

	internal override void Delete()
	{
		ULS.SendTraceTag(381079u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.Delete: ID='{0}', Name='{1}'.", base.ID, base.Name);
		ApplicationCommandScope scope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("DeleteProc");
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				DeleteDatabaseObject(scope, secureSqlCommand);
				DeleteMetadata(scope, secureSqlCommand);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				sqlTransaction.Rollback();
				ULS.SendExceptionTag(381080u, ULSCat.msoulscat_ACCSRV_Design, ex2, "DataMacro.Delete: Failed to apply command '{0}' to Sql. Rolling back transaction.", secureSqlCommand.CommandText);
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
		ULS.SendTraceTag(549986u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.Delete: Finished. Name='{0}'.", base.Name);
	}

	internal SqlString CompileToTsql(bool isNew)
	{
		return CompileToTsql(isNew, null, null, isIgnoreCompilationErrors: false);
	}

	internal SqlString CompileToTsql(bool isNew, Table hostingTable)
	{
		return CompileToTsql(isNew, hostingTable, null, isIgnoreCompilationErrors: false);
	}

	internal SqlString CompileToTsql(bool isNew, Table hostingTable, SecureSqlCommand command, bool isIgnoreCompilationErrors)
	{
		try
		{
			XElement element = Axl.Parse(Definition);
			AxlToTSqlContext context = new AxlToTSqlContext(this, isNew, hostingTable, command);
			return AxlFragmentCompiler.GetFragmentCompiler("DataMacro").CompileXmlChunk(context, element);
		}
		catch (Exception ex)
		{
			if (isIgnoreCompilationErrors && (ex is MacroCompilationException || ex is SqlException))
			{
				ULS.SendTraceTag(2154891u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.CompileToTsql: Ignoring the exception during macro compilation. Macro: '{0}'. Exception: '{1}'.", base.Name, ex.Message);
				return SqlString.Empty;
			}
			throw;
		}
	}

	private void DeleteDatabaseObject(ApplicationCommandScope commandScope, SecureSqlCommand command)
	{
		DeleteDatabaseObject(commandScope, command, base.Name);
	}

	private static void DeleteDatabaseObject(ApplicationCommandScope commandScope, SecureSqlCommand command, string name)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = SqlScript.DropProcedureClause("Access", name);
		command.ExecuteNonQueryLogged(commandScope);
	}

	private int InsertMetadata(ApplicationCommandScope commandScope, SecureSqlCommand command)
	{
		InitializeInsertCommand(command);
		command.ExecuteNonQueryLogged(commandScope);
		return Convert.ToInt32(command.Parameters["@id"].Value, CultureInfo.InvariantCulture);
	}

	private void UpdateMetadata(ApplicationCommandScope commandScope, SecureSqlCommand command)
	{
		InitializeUpdateCommand(command);
		command.ExecuteNonQueryLogged(commandScope);
	}

	private void DeleteMetadata(ApplicationCommandScope commandScope, SecureSqlCommand command)
	{
		InitializeDeleteCommand(command);
		command.ExecuteNonQueryLogged(commandScope);
	}

	internal static void AlterDependentDataMacros(string objectName, List<string> actionsInConcern, SecureSqlCommand command, ApplicationCommandScope scope)
	{
		ULS.SendTraceTag(1950931u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.AlterDependentDataMacros: Recompile Data Macros which are dependent on the object: Name ='{0}'.", objectName);
		List<SqlString> scriptForDependentDataMacros = GetScriptForDependentDataMacros(objectName, actionsInConcern, command, isIgnoreRecompilationFailures: false);
		command.CommandType = CommandType.Text;
		command.Parameters.Clear();
		SqlClientExtensions.ExecuteMultipleNonQueryLogged(command, scope, scriptForDependentDataMacros);
	}

	internal static List<SqlString> GetScriptForDependentDataMacros(string objectName, List<string> actionsInConcern, SecureSqlCommand command, bool isIgnoreRecompilationFailures)
	{
		return GetScriptForDependentDataMacros(objectName, actionsInConcern, command, isIgnoreRecompilationFailures, encloseScriptWithTryCatch: false);
	}

	internal static List<SqlString> GetScriptForDependentDataMacros(string objectName, List<string> actionsInConcern, SecureSqlCommand command, bool isIgnoreRecompilationFailures, bool encloseScriptWithTryCatch)
	{
		List<SqlString> list = new List<SqlString>();
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		command.CommandType = CommandType.Text;
		command.Parameters.Clear();
		command.CommandText = SqlString.Constant("SELECT ObjectName, Definition FROM [AccessSystem].[ObjectSelect] WHERE TypeDescription = 'P'");
		command.FillLogged(dataSet);
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			DataMacro dataMacro = new DataMacro();
			dataMacro.EventType = DataMacroEventType.None;
			string definition = (string)row["Definition"];
			if (!string.IsNullOrEmpty(objectName) && !IsDependentDM(definition, objectName, actionsInConcern))
			{
				continue;
			}
			dataMacro.Definition = definition;
			dataMacro.Name = (string)row["ObjectName"];
			SqlString empty = SqlString.Empty;
			try
			{
				ULS.SendTraceTag(2446930u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.GetScriptForDependentDataMacros: Recompiling Named data macro: Name ='{0}'.", dataMacro.Name);
				empty = dataMacro.CompileToTsql(isNew: false, null, command, isIgnoreRecompilationFailures);
			}
			catch (AccessServerMessageIdException ex)
			{
				ULS.SendTraceTag(2209604u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.GetScriptForDependentDataMacros: Recompiling Named data macros failed: Name ='{0}'. Error = '{1}'.", dataMacro.Name, ex.Message);
				if (encloseScriptWithTryCatch)
				{
					throw new AccessException(AccessServerMessageId.ValidateApplicationException_InvalidUserObjectDefinition, dataMacro.Name);
				}
				throw;
			}
			catch (SqlException ex2)
			{
				ULS.SendTraceTag(2209605u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.GetScriptForDependentDataMacros: Recompiling Named data macros failed: Name ='{0}'. Error = '{1}'.", dataMacro.Name, ex2.Message);
				if (encloseScriptWithTryCatch)
				{
					AccessException accessException = new AccessSqlExceptionHandler(ex2, designTime: true).AccessException;
					if (accessException.ExceptionMessage.Id != AccessServerMessageId.AccessSqlException_GenericError)
					{
						throw new AccessException(AccessServerMessageId.ValidateApplicationException_InvalidUserObjectDefinition, dataMacro.Name);
					}
				}
				throw;
			}
			if (encloseScriptWithTryCatch)
			{
				empty = SqlScript.AddInvalidObjectDefinitionTryCatch(empty, dataMacro.Name);
			}
			list.Add(empty);
		}
		dataSet.Dispose();
		DataSet dataSet2 = new DataSet();
		dataSet2.Locale = CultureInfo.InvariantCulture;
		command.CommandType = CommandType.Text;
		command.Parameters.Clear();
		command.CommandText = SqlString.Constant("SELECT parent.ObjectName as [ParentName], child.ObjectName, child.Definition\r\n\t\t\t\tFROM [AccessSystem].[ObjectSelect] child\r\n\t\t\t\tINNER JOIN [AccessSystem].[ObjectSelect] parent ON child.ParentID = parent.ID AND child.TypeDescription = 'TR'");
		command.FillLogged(dataSet2);
		foreach (DataRow row2 in dataSet2.Tables[0].Rows)
		{
			DataMacro dataMacro2 = new DataMacro();
			string definition2 = (string)row2["Definition"];
			if (!string.IsNullOrEmpty(objectName) && !IsDependentDM(definition2, objectName, actionsInConcern))
			{
				continue;
			}
			dataMacro2.Definition = definition2;
			dataMacro2.Name = (string)row2["ObjectName"];
			Table table = new Table();
			table.Name = (string)row2["ParentName"];
			SqlString empty2 = SqlString.Empty;
			try
			{
				ULS.SendTraceTag(2446931u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.GetScriptForDependentDataMacros: Recompiling event data macro: Name ='{0}'. Parent = '{1}'.", dataMacro2.Name, table.Name);
				empty2 = dataMacro2.CompileToTsql(isNew: false, table, command, isIgnoreRecompilationFailures);
			}
			catch (AccessServerMessageIdException ex3)
			{
				ULS.SendTraceTag(2209606u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.GetScriptForDependentDataMacros: Recompiling event data macro failed: Name ='{0}'. Parent = '{1}'. Error = '{2}'.", dataMacro2.Name, table.Name, ex3.Message);
				if (encloseScriptWithTryCatch)
				{
					throw new AccessException(AccessServerMessageId.ValidateApplicationException_InvalidEventDatamacroDefinition, table.Name);
				}
				throw;
			}
			catch (SqlException ex4)
			{
				ULS.SendTraceTag(2209607u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "DataMacro.GetScriptForDependentDataMacros: Recompiling event data macro failed: Name ='{0}'. Parent = '{1}'. Error = '{2}'.", dataMacro2.Name, table.Name, ex4.Message);
				if (encloseScriptWithTryCatch)
				{
					AccessException accessException2 = new AccessSqlExceptionHandler(ex4, designTime: true).AccessException;
					if (accessException2.ExceptionMessage.Id != AccessServerMessageId.AccessSqlException_GenericError)
					{
						throw new AccessException(AccessServerMessageId.ValidateApplicationException_InvalidEventDatamacroDefinition, table.Name);
					}
				}
				throw;
			}
			if (encloseScriptWithTryCatch)
			{
				empty2 = SqlScript.AddInvalidObjectDefinitionTryCatch(empty2, dataMacro2.Name);
			}
			list.Add(empty2);
		}
		dataSet2.Dispose();
		return list.Where((SqlString script) => !SqlString.IsNullOrEmpty(script)).ToList();
	}

	internal static bool IsDependentDM(string definition, string objectName, List<string> actions)
	{
		if (!definition.Contains(objectName))
		{
			return false;
		}
		foreach (string action in actions)
		{
			if (definition.Contains(action))
			{
				return true;
			}
		}
		return false;
	}

	internal static bool IsOnDeployMacro(string macroName)
	{
		return string.Equals(macroName, "Access_OnDeploy", StringComparison.OrdinalIgnoreCase);
	}
}
