using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.Design.Queries;
using Microsoft.Office.Access.Services.Design.Queries.Compiler;
using Microsoft.Office.Access.Services.Design.Queries.Converter;
using Microsoft.Office.Access.Services.Design.Queries.QueryObject;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

public class Query : AccessObject
{
	private IEnumerable<ObjectSourceInfo> m_supportingObjects;

	protected override IEnumerable<ObjectSourceInfo> SupportingObjects => m_supportingObjects;

	public Query()
		: base(InternalType.SqlObject)
	{
	}

	internal static void GetDependentQueries(ApplicationCommandScope scope, DataTable result, string objectName)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetDependentQueries");
		using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
		secureSqlCommand.CommandType = CommandType.Text;
		secureSqlCommand.CommandText = SqlString.Constant("SELECT * FROM [AccessSystem].[GetDependentQueries](@accessObjectName) ORDER BY [NestingLevel];");
		secureSqlCommand.Parameters.Add("@accessObjectName", SqlDbType.NVarChar, 128).Value = objectName;
		monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
		using SqlDataReader reader = secureSqlCommand.ExecuteReaderLogged();
		result.Load(reader);
	}

	internal static void RefreshDependentQueries(string objectName, string oldName = null, bool nameFixup = false, IList<KeyValuePair<string, string>> renamedColumnSequence = null)
	{
		ULS.SendTraceTag(894750u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.RefreshDependentQueries: Source Name='{0}'.", objectName);
		ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		try
		{
			using DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			GetDependentQueries(commandScope, dataTable, objectName);
			foreach (DataRow row in dataTable.Rows)
			{
				int queryId = (int)row["ID"];
				IList<AccessObject> objectAndItsChildren = ContextScope.Current.Application.GetObjectAndItsChildren(queryId);
				if (objectAndItsChildren.Count == 0)
				{
					ULS.SendTraceTag(1848675u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.RefreshDependentQueries: Dependent query with ID '{0}' can't be found in the application and it is not refreshed.", queryId);
					continue;
				}
				Query query = objectAndItsChildren.First((AccessObject obj) => obj.ID == queryId) as Query;
				if (nameFixup)
				{
					if (!string.IsNullOrEmpty(oldName))
					{
						query.NameFixup(null, null, NameFixupType.ParentTableRecordSourceRename, oldName, objectName);
					}
					else if (renamedColumnSequence != null && renamedColumnSequence.Count > 0)
					{
						query.NameFixup(null, null, NameFixupType.ParentTableColumnRename, objectName, renamedColumnSequence);
					}
				}
				try
				{
					query.Update(query.Description, query.DefinitionNode, !nameFixup);
				}
				catch (SqlException ex)
				{
					ULS.SendTraceTag(894752u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.RefreshDependentQueries: Update query failed for query Name:{0}, Exception:{1}.", query.Name, ex);
				}
				catch (QueryException ex2)
				{
					ULS.SendTraceTag(894753u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.RefreshDependentQueries: Update query failed for query Name:{0}, Exception:{1}.", query.Name, ex2);
				}
			}
		}
		catch (Exception ex3)
		{
			ULS.SendExceptionTag(894754u, ULSCat.msoulscat_ACCSRV_Design, ex3);
			throw;
		}
		ULS.SendTraceTag(894755u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.RefreshDependentQueries: Finished. Source Name='{0}'.", objectName);
	}

	internal QueryObject CompileFromDefinition(string name, string description, string definition)
	{
		QueryObject queryObject = Compiler.Compile(name, description, definition);
		m_supportingObjects = from source in queryObject.Sources.GetSourceNames()
			select new ObjectSourceInfo(source, DependencyType.DataFlow);
		return queryObject;
	}

	internal override void Create()
	{
		ULS.SendTraceTag(139924u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.Create: Name='{0}'.", base.Name);
		QueryObject queryObject = CompileFromDefinition(base.Name, base.Description, Definition);
		DataSet result = new DataSet();
		result.Locale = CultureInfo.InvariantCulture;
		ApplicationCommandScope scope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("PrepareDatabase");
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				GenerateDatabaseObject(scope, secureSqlCommand, queryObject, alterExisting: false);
				base.ID = InsertMetadata(scope, secureSqlCommand, queryObject, result);
				PopulateQueryColumns(secureSqlCommand, base.ObjectTypeDescription, queryObject, result, isNewQuery: true);
				AccessObject.UpdateSchemaCaches(scope, secureSqlCommand, queryObject.Name);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1107591u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.Create: Failed to apply command '{0}' to Sql. Rolling back transaction. Exception thrown: {{{1}}}", secureSqlCommand.CommandText, ex2);
				sqlTransaction.Rollback();
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
		ULS.SendTraceTag(139926u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.Create: Finished. Name='{0}'.", base.Name);
		result.Dispose();
		RefreshDependentQueries(base.Name);
	}

	internal override void Rename(string newName)
	{
		ULS.SendTraceTag(824641u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.Rename: ID: '{0}'. Name: '{1}'. New Name: '{2}'.", base.ID, base.Name, newName);
		if (string.Equals(newName, base.Name))
		{
			ULS.SendTraceTag(824642u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.Rename: No changes detected. Name: '{0}'.", base.Name);
			return;
		}
		string oldName = base.Name;
		QueryObject queryObject = CompileFromDefinition(newName, base.Description, Definition);
		DataSet result = new DataSet();
		try
		{
			result.Locale = CultureInfo.InvariantCulture;
			ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
			SqlRetryUtil.TransactionalSession session = delegate
			{
				using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
				using SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction();
				secureSqlCommand.Transaction = sqlTransaction;
				try
				{
					GenerateDatabaseObject(commandScope, secureSqlCommand, queryObject, alterExisting: false);
					DeleteDatabaseObject(commandScope, secureSqlCommand);
					DeleteQueryColumns(oldName, base.ObjectTypeDescription, commandScope, secureSqlCommand);
					base.Name = newName;
					UpdateMetadata(commandScope, secureSqlCommand, queryObject, result, onlyUpdateOrderByStatement: false);
					secureSqlCommand.Parameters.Clear();
					List<DependencyType> dependencyTypes = new List<DependencyType>
					{
						DependencyType.DataFlow,
						DependencyType.Lookup,
						DependencyType.Form
					};
					AccessObject.InitializeUpdateObjectDependenciesSupportingObjectNameCommand(secureSqlCommand, oldName, newName, dependencyTypes);
					secureSqlCommand.ExecuteNonQueryLogged(commandScope);
					PopulateQueryColumns(secureSqlCommand, base.ObjectTypeDescription, queryObject, result, isNewQuery: true);
					AccessObject.UpdateSchemaCaches(commandScope, secureSqlCommand, queryObject.Name);
					UpdateDependentObjects(commandScope, sqlTransaction, oldName, base.Name, base.ID);
					sqlTransaction.Commit();
				}
				catch (ConnectionRetryException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1107592u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.Rename: Failed to apply command '{0}' to Sql. Rolling back transaction. Exception thrown: {{{1}}}", secureSqlCommand.CommandText, ex2);
					sqlTransaction.Rollback();
					base.Name = oldName;
					throw;
				}
			};
			SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
			RefreshDependentQueries(base.Name, oldName, nameFixup: true);
		}
		finally
		{
			if (result != null)
			{
				((IDisposable)result).Dispose();
			}
		}
	}

	internal override void Update(string newDescription, XmlNode newDefinition)
	{
		Update(newDescription, newDefinition, dependencyCompilation: false);
	}

	internal void Update(string newDescription, XmlNode newDefinition, bool dependencyCompilation)
	{
		ULS.SendTraceTag(139927u, ULSCat.msoulscat_ACCSRV_Publish, ULSTraceLevel.Medium, "Query.Update: Name='{0}'.", base.Name);
		string newDefinitionString = newDefinition.OuterXml;
		DataSet result = new DataSet();
		result.Locale = CultureInfo.InvariantCulture;
		bool needToCreateNewQuery = false;
		QueryObject queryObject = CompileFromDefinition(base.Name, newDescription, newDefinitionString);
		string oldOrdering = base.Ordering;
		string newOrdering = QueryConverter.GetOrderBy(queryObject);
		ApplicationCommandScope scope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = scope.CreateCommand();
			using SqlTransaction sqlTransaction = scope.Connection.BeginTransaction("UpdateQuery");
			secureSqlCommand.Transaction = sqlTransaction;
			string description = base.Description;
			string definition = Definition;
			try
			{
				needToCreateNewQuery = IfNeedToDropAndCreateNewQuery(queryObject);
				if (needToCreateNewQuery)
				{
					DeleteDatabaseObject(scope, secureSqlCommand);
				}
				GenerateDatabaseObject(scope, secureSqlCommand, queryObject, !needToCreateNewQuery);
				base.Description = (string.IsNullOrEmpty(newDescription) ? null : newDescription);
				Definition = newDefinitionString;
				UpdateMetadata(scope, secureSqlCommand, queryObject, result, dependencyCompilation);
				PopulateQueryColumns(secureSqlCommand, base.ObjectTypeDescription, queryObject, result, needToCreateNewQuery);
				AccessObject.UpdateSchemaCaches(scope, secureSqlCommand, queryObject.Name);
				if (!QueryUtilities.IsEqualOrdering(base.Name, oldOrdering, newOrdering))
				{
					List<string> actionsInConcern = new List<string> { "ForEachRecord", "LookUpRecord" };
					DataMacro.AlterDependentDataMacros(base.Name, actionsInConcern, secureSqlCommand, scope);
				}
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1107593u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.Update: Failed to apply command '{0}' to Sql. Rolling back transaction. Exception thrown: {{{1}}}", secureSqlCommand.CommandText, ex2);
				sqlTransaction.Rollback();
				base.Description = description;
				Definition = definition;
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, scope);
		ULS.SendTraceTag(139930u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.Update: Finished. Name='{0}'.", base.Name);
		result.Dispose();
		if (!dependencyCompilation)
		{
			RefreshDependentQueries(base.Name);
		}
	}

	internal override void Delete()
	{
		ULS.SendTraceTag(628929u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.Delete: ID: '{0}'. Name: '{1}'.", base.ID, base.Name);
		ApplicationCommandScope commandScope = ContextScope.Current.Application.GetCommandScope(UserPrivileges.Author);
		SqlRetryUtil.TransactionalSession session = delegate
		{
			using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
			using SqlTransaction sqlTransaction = commandScope.Connection.BeginTransaction("DeleteQuery");
			secureSqlCommand.Transaction = sqlTransaction;
			try
			{
				DeleteDatabaseObject(commandScope, secureSqlCommand);
				DeleteMetadata(commandScope, secureSqlCommand);
				DeleteQueryColumns(base.Name, base.ObjectTypeDescription, commandScope, secureSqlCommand);
				sqlTransaction.Commit();
			}
			catch (ConnectionRetryException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(1107594u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.Delete: Failed to apply command '{0}' to Sql. Rolling back transaction. Exception thrown: {{{1}}}", secureSqlCommand.CommandText, ex2);
				sqlTransaction.Rollback();
				throw;
			}
		};
		SqlRetryUtil.ExecuteTransactionalSession(session, commandScope);
	}

	internal override void NameFixup(ApplicationCommandScope scope, SqlTransaction transaction, NameFixupType type, string oldName, string newName)
	{
		switch (type)
		{
		case NameFixupType.ParentTableRecordSourceRename:
		case NameFixupType.ParentQueryRecordSourceRename:
		{
			ULS.SendTraceTag(2144455u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.NameFixup Begin");
			XElement xElement = XElement.Parse(Definition);
			XName descendentName = XName.Get("Reference", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName, "Source", oldName, newName);
			XName descendentName2 = XName.Get("Property", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName2, "Source", oldName, newName);
			XName descendentName3 = XName.Get("Group", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName3, "Source", oldName, newName);
			XName descendentName4 = XName.Get("Order", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName4, "Source", oldName, newName);
			XName descendentName5 = XName.Get("Join", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName5, "Left", oldName, newName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName5, "Right", oldName, newName);
			NameFixupHelper nameFixupHelper = new NameFixupHelper(oldName, newName);
			XName name = XName.Get("Original", xElement.Name.NamespaceName);
			IEnumerable<XElement> enumerable = xElement.Descendants(name);
			foreach (XElement item in enumerable)
			{
				if (!string.IsNullOrEmpty(item.Value))
				{
					item.Value = nameFixupHelper.FixupTableWithBrackets(item.Value);
				}
			}
			XName name2 = XName.Get("Identifier", xElement.Name.NamespaceName);
			IEnumerable<XElement> enumerable2 = from node in xElement.Descendants(name2)
				where null != node.Attribute("Name")
				select node;
			foreach (XElement item2 in enumerable2)
			{
				item2.SetAttributeValue("Name", nameFixupHelper.FixupTable(item2.Attribute("Name").Value));
			}
			XmlDocument xmlDocumentFromXElement = XmlUtilities.GetXmlDocumentFromXElement(xElement);
			base.DefinitionNode = xmlDocumentFromXElement;
			ULS.SendTraceTag(2144456u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.NameFixup End");
			break;
		}
		case NameFixupType.QueryRecordSourceRename:
			break;
		}
	}

	internal override void NameFixup(ApplicationCommandScope scope, SqlTransaction transaction, NameFixupType type, string parentObjectName, IList<KeyValuePair<string, string>> renamedColumnSequence)
	{
		XElement xElement = XElement.Parse(Definition);
		if (type != NameFixupType.ParentTableColumnRename)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in renamedColumnSequence)
		{
			string key = item.Key;
			string value = item.Value;
			ULS.SendTraceTag(2365583u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.NameFixupForColumnRename Begin");
			XName descendentName = XName.Get("Property", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName, "Name", key, value);
			XName descendentName2 = XName.Get("Group", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName2, "Name", key, value);
			XName descendentName3 = XName.Get("Order", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName3, "Name", key, value);
			XName descendentName4 = XName.Get("Join", xElement.Name.NamespaceName);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName4, "LeftProperty", key, value);
			XmlUtilities.UpdateAttributeOfAllDescendents(xElement, descendentName4, "RightProperty", key, value);
			NameFixupHelper nameFixupHelper = new NameFixupHelper(key, value);
			XName name = XName.Get("Original", xElement.Name.NamespaceName);
			IEnumerable<XElement> enumerable = xElement.Descendants(name);
			foreach (XElement item2 in enumerable)
			{
				if (!string.IsNullOrEmpty(item2.Value))
				{
					item2.Value = nameFixupHelper.FixupColumnWithBrackets(item2.Value);
				}
			}
			XName name2 = XName.Get("Identifier", xElement.Name.NamespaceName);
			IEnumerable<XElement> enumerable2 = from node in xElement.Descendants(name2)
				where null != node.Attribute("Name")
				select node;
			foreach (XElement item3 in enumerable2)
			{
				item3.SetAttributeValue("Name", nameFixupHelper.FixupColumn(item3.Attribute("Name").Value));
			}
			XmlDocument xmlDocumentFromXElement = XmlUtilities.GetXmlDocumentFromXElement(xElement);
			base.DefinitionNode = xmlDocumentFromXElement;
			ULS.SendTraceTag(2365584u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.NameFixupForColumnRename End");
		}
	}

	internal override void UpdateDependentObjects(ApplicationCommandScope commandScope, SqlTransaction transaction, string oldName, string newName, int objectID)
	{
		ULS.SendTraceTag(2144457u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.UpdateDependentObjects: Source Name='{0}'.", newName);
		using (SecureSqlCommand secureSqlCommand = commandScope.CreateCommand())
		{
			secureSqlCommand.Transaction = transaction;
			try
			{
				using DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				AccessObject.GetDependentObjects(secureSqlCommand, dataTable, objectID);
				foreach (DataRow row in dataTable.Rows)
				{
					int num = (int)row["DependentID"];
					IList<AccessObject> parentAndChildrenFromSql = AccessObjectCollection.GetParentAndChildrenFromSql(commandScope, secureSqlCommand, num);
					if (parentAndChildrenFromSql.Count == 0)
					{
						ULS.SendTraceTag(2144459u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.UpdateDependentObjects: Dependent query with ID '{0}' can't be found in the application and it is not refreshed.", num);
						continue;
					}
					foreach (AccessObject item in parentAndChildrenFromSql)
					{
						NameFixupType nameFixupType = NameFixupType.QueryRecordSourceRename;
						if (item.ObjectType == AccessObjectType.Table)
						{
							nameFixupType = NameFixupType.ParentQueryRecordSourceRename;
						}
						else
						{
							if (item.ObjectType != AccessObjectType.Form)
							{
								continue;
							}
							nameFixupType = NameFixupType.QueryRecordSourceRename;
						}
						item.NameFixup(commandScope, transaction, nameFixupType, oldName, newName);
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(2144460u, ULSCat.msoulscat_ACCSRV_Design, ex);
				throw;
			}
		}
		ULS.SendTraceTag(2144461u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Table.UpdateDependentObjects: Finished. Source Name='{0}'.", newName);
	}

	internal static IList<SqlString> GetScriptForUserQueries(SecureSqlCommand command, bool encloseScriptWithTryCatch)
	{
		List<SqlString> list = new List<SqlString>();
		using (DataSet dataSet = new DataSet())
		{
			dataSet.Locale = CultureInfo.InvariantCulture;
			command.CommandType = CommandType.Text;
			command.Parameters.Clear();
			command.CommandText = SqlString.Constant("SELECT query.[ObjectName], query.[Description], query.[Definition], parent.[ObjectName] AS ParentName\r\nFROM [AccessSystem].[ObjectSelect] AS query\r\nLEFT OUTER JOIN [AccessSystem].[ObjectSelect] AS parent\r\nON query.[ParentId] = parent.[ID]\r\nWHERE query.[TypeDescription] IN ('V', 'TF', 'IF') AND query.[SqlObjectId] IS NOT NULL");
			command.FillLogged(dataSet);
			foreach (DataRow row in dataSet.Tables[0].Rows)
			{
				Query query = new Query();
				query.Name = (string)row["ObjectName"];
				string definition = (string)row["Definition"];
				string description = ((!Convert.IsDBNull(row["Description"])) ? ((string)row["Description"]) : string.Empty);
				string text = ((!Convert.IsDBNull(row["ParentName"])) ? ((string)row["ParentName"]) : string.Empty);
				try
				{
					ULS.SendTraceTag(2446932u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.GetScriptForUserQueries: Recompiling query: Name ='{0}'.", query.Name);
					QueryObject queryObject = query.CompileFromDefinition(query.Name, description, definition);
					SqlString sqlString = QueryConverter.CreateQueryTSQL(queryObject, isNewQuery: false);
					if (encloseScriptWithTryCatch)
					{
						sqlString = SqlScript.AddInvalidObjectDefinitionTryCatch(sqlString, string.IsNullOrEmpty(text) ? query.Name : text);
					}
					list.Add(sqlString);
				}
				catch (AccessServerMessageIdException ex)
				{
					ULS.SendTraceTag(2446933u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.GetScriptForUserQueries: Recompiling query failed: Name ='{0}'. Error = '{{{1}}}'.", query.Name, ex);
					if (encloseScriptWithTryCatch)
					{
						throw new AccessException(AccessServerMessageId.ValidateApplicationException_InvalidUserObjectDefinition, query.Name);
					}
					throw;
				}
				catch (SqlException ex2)
				{
					ULS.SendTraceTag(2446934u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "Query.GetScriptForUserQueries: Recompiling query failed: Name ='{0}'. Error = '{1}'.", query.Name, ex2.Message);
					if (encloseScriptWithTryCatch)
					{
						AccessException accessException = new AccessSqlExceptionHandler(ex2, designTime: true).AccessException;
						if (accessException.ExceptionMessage.Id != AccessServerMessageId.AccessSqlException_GenericError)
						{
							throw new AccessException(AccessServerMessageId.ValidateApplicationException_InvalidUserObjectDefinition, query.Name);
						}
					}
					throw;
				}
			}
		}
		return list.Where((SqlString script) => !SqlString.IsNullOrEmpty(script)).ToList();
	}

	private static void GenerateDatabaseObject(ApplicationCommandScope commandScope, SecureSqlCommand command, QueryObject queryObject, bool alterExisting)
	{
		command.Parameters.Clear();
		command.CommandType = CommandType.Text;
		command.CommandText = QueryConverter.CreateQueryTSQL(queryObject, !alterExisting);
		try
		{
			command.ExecuteNonQueryLogged(commandScope);
		}
		catch (SqlException ex)
		{
			if (ex.Number == 2627)
			{
				throw new ApplicationDesignException(AccessServerMessageId.ObjectAlreadyExists);
			}
			throw;
		}
	}

	private void InitializeQueryInsertCommand(SecureSqlCommand command)
	{
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "QueryObjectInsert");
		command.CommandType = CommandType.StoredProcedure;
		InitializeObjectInsertParameters(command);
	}

	private void InitializeQueryUpdateCommand(SecureSqlCommand command)
	{
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "QueryObjectUpdate");
		command.CommandType = CommandType.StoredProcedure;
		InitializeObjectUpdateParameters(command);
	}

	private void InitializeQueryOrderUpdateCommand(SecureSqlCommand command)
	{
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "QueryObjectUpdateOrderBy");
		command.CommandType = CommandType.StoredProcedure;
		command.Parameters.Clear();
		command.Parameters.Add("@id", SqlDbType.Int).Value = base.ID;
	}

	private static void PopulateQueryColumns(SecureSqlCommand command, SqlSourceType objectType, QueryObject queryObject, DataSet data, bool isNewQuery)
	{
		QueryColumnsPopulator queryColumnsPopulator = new QueryColumnsPopulator(command);
		queryColumnsPopulator.QueryColumns = data.Tables[0];
		queryColumnsPopulator.KeyColumns = data.Tables[1];
		queryColumnsPopulator.PopulateQueryColumns(queryObject);
		queryColumnsPopulator.CreateOrUpdateShimQuery(objectType, isNewQuery);
	}

	private static void DeleteQueryColumns(string queryName, SqlSourceType objectType, SqlCommandScope scope, SecureSqlCommand command)
	{
		QueryColumnsPopulator.RemoveQueryColumns(queryName, scope, command);
		QueryColumnsPopulator.DropShimQuery(queryName, objectType, scope, command);
	}

	private bool IfNeedToDropAndCreateNewQuery(QueryObject queryObject)
	{
		if (base.ObjectTypeDescription != SqlSourceType.View || queryObject.Parameters.Count <= 0)
		{
			if (base.ObjectTypeDescription == SqlSourceType.InlineTVF)
			{
				return queryObject.Parameters.Count == 0;
			}
			return false;
		}
		return true;
	}

	private void DeleteDatabaseObject(ApplicationCommandScope commandScope, SecureSqlCommand command)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = ((base.ObjectTypeDescription == SqlSourceType.View) ? SqlScript.DropViewClause("Access", base.Name) : SqlScript.DropFunctionClause("Access", base.Name));
		command.ExecuteNonQueryLogged(commandScope);
	}

	private int InsertMetadata(ApplicationCommandScope commandScope, SecureSqlCommand command, QueryObject queryObject, DataSet result)
	{
		InitializeQueryInsertCommand(command);
		string orderBy = QueryConverter.GetOrderBy(queryObject);
		if (!string.IsNullOrEmpty(orderBy))
		{
			command.Parameters.Add("@orderBy", SqlDbType.NVarChar).Value = orderBy;
		}
		command.FillLogged(result, commandScope);
		return Convert.ToInt32(command.Parameters["@id"].Value, CultureInfo.InvariantCulture);
	}

	private void UpdateMetadata(ApplicationCommandScope commandScope, SecureSqlCommand command, QueryObject queryObject, DataSet result, bool onlyUpdateOrderByStatement)
	{
		if (onlyUpdateOrderByStatement)
		{
			InitializeQueryOrderUpdateCommand(command);
		}
		else
		{
			InitializeQueryUpdateCommand(command);
		}
		string orderBy = QueryConverter.GetOrderBy(queryObject);
		if (!string.IsNullOrEmpty(orderBy))
		{
			command.Parameters.Add("@orderBy", SqlDbType.NVarChar).Value = orderBy;
		}
		command.FillLogged(result, commandScope);
	}

	private void DeleteMetadata(ApplicationCommandScope commandScope, SecureSqlCommand command)
	{
		InitializeDeleteCommand(command);
		command.ExecuteNonQueryLogged(commandScope);
	}
}
