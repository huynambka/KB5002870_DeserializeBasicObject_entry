using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Access.Services.Database;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

internal class AccessObjectCollection
{
	private const string ObjectIdentityTableIdColumn = "ID";

	private const string ObjectIdentityTableVersionColumn = "Version";

	internal static List<AccessObject> GetParentAndChildren(Application app, int id, bool validateColumnInTableCsdl = true)
	{
		ApplicationCommandScope commandScope = app.GetCommandScope(ContextScope.Current.User, UserPrivileges.ReadMetadata);
		using SecureSqlCommand command = commandScope.CreateCommand();
		return GetParentAndChildrenFromSql(commandScope, command, id, validateColumnInTableCsdl);
	}

	internal static List<AccessObject> GetParentAndChildrenFromSql(ApplicationCommandScope commandScope, SecureSqlCommand command, int id, bool validateColumnInTableCsdl = true)
	{
		command.Parameters.Clear();
		command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "GetObjects");
		command.CommandType = CommandType.StoredProcedure;
		command.Parameters.Add("@objectId", SqlDbType.Int).Value = id;
		return FetchAccessObjectsFromSql(commandScope, command, validateColumnInTableCsdl);
	}

	internal static List<AccessObject> GetAll(Application app)
	{
		ApplicationCommandScope commandScope = app.GetCommandScope(ContextScope.Current.User, UserPrivileges.ReadMetadata);
		using SecureSqlCommand secureSqlCommand = commandScope.CreateCommand();
		secureSqlCommand.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "GetObjects");
		secureSqlCommand.CommandType = CommandType.StoredProcedure;
		secureSqlCommand.Parameters.Add("@objectId", SqlDbType.Int).Value = DBNull.Value;
		return FetchAccessObjectsFromSql(commandScope, secureSqlCommand);
	}

	internal static void GetChanges(Application application, List<AccessObjectIdentity> knownObjects, out List<AccessObject> newObjects, out List<AccessObject> updatedObjects, out List<int> deletedObjects)
	{
		ApplicationCommandScope commandScope = application.GetCommandScope(ContextScope.Current.User, UserPrivileges.ReadMetadata);
		DataTable identityTable = CreateObjectIdentityTable(knownObjects);
		using (SecureSqlCommand secureSqlCommand = commandScope.CreateCommand())
		{
			AddObjectIdentityTableParameter(secureSqlCommand, "@ClientObjects", identityTable);
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Constant("SELECT * FROM [AccessSystem].[GetUpdatedObjects](@ClientObjects) ORDER BY [ParentId], [ID];");
			newObjects = new List<AccessObject>();
			updatedObjects = new List<AccessObject>();
			using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetChanges");
			monitoredScopeToLogResponseData.AppendNote(secureSqlCommand);
			using SqlDataReader reader = secureSqlCommand.ExecuteReaderLogged(CommandBehavior.SingleResult);
			using DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			dataTable.Load(reader);
			Dictionary<int, AccessObject> dictionary = new Dictionary<int, AccessObject>(dataTable.Rows.Count);
			foreach (DataRow row in dataTable.Rows)
			{
				if (!IsObjectTypeAppForOffice(row))
				{
					AccessObject accessObject = AccessObjectFactory.CreateAccessObjectFromDataRow(row);
					dictionary.Add(accessObject.ID, accessObject);
					if (!accessObject.IsEmbedded)
					{
						(((bool)row["ClientHas"]) ? updatedObjects : newObjects).Add(accessObject);
						continue;
					}
					if (dictionary.ContainsKey(accessObject.ParentId.Value))
					{
						dictionary[accessObject.ParentId.Value].ChildObjects.Add(accessObject);
						continue;
					}
					ULS.SendTraceTag(2427029u, ULSCat.msoulscat_ACCSRV_Data, ULSTraceLevel.Unexpected, "AccessObjectCollection.GetChanges: Embedded object without updated parent encountered. ID='{0}', Name='{1}', ParentId='{2}'.", accessObject.ID, accessObject.Name, accessObject.ParentId);
				}
			}
		}
		using SecureSqlCommand secureSqlCommand2 = commandScope.CreateCommand();
		AddObjectIdentityTableParameter(secureSqlCommand2, "@ClientObjects", identityTable);
		secureSqlCommand2.CommandType = CommandType.Text;
		secureSqlCommand2.CommandText = SqlString.Constant("SELECT * FROM [AccessSystem].[GetDeletedObjects](@ClientObjects);");
		deletedObjects = new List<int>();
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData2 = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GetChanges");
		monitoredScopeToLogResponseData2.AppendNote(secureSqlCommand2);
		using SqlDataReader sqlDataReader = secureSqlCommand2.ExecuteReaderLogged(CommandBehavior.SingleResult);
		while (sqlDataReader.Read())
		{
			deletedObjects.Add((int)sqlDataReader["ID"]);
		}
	}

	internal static void GetDependentObjectsForRename(Application application, int objectID, out List<AccessObject> dependentObjects)
	{
		ApplicationCommandScope commandScope = application.GetCommandScope(ContextScope.Current.User, UserPrivileges.ReadMetadata);
		using SecureSqlCommand command = commandScope.CreateCommand();
		dependentObjects = (from obj in GetDependentObjectsForRenameFromSql(commandScope, command, objectID)
			where !obj.IsEmbedded
			select obj).ToList();
	}

	internal static List<AccessObject> GetDependentObjectsForRenameFromSql(ApplicationCommandScope commandScope, SecureSqlCommand command, int objectID, bool validateColumnInTableCsdl = true)
	{
		command.Parameters.Clear();
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("SELECT * FROM [AccessSystem].[GetParentAndChildDependentObjectsByID](@objectId);");
		command.Parameters.Add("@objectId", SqlDbType.Int).Value = objectID;
		return FetchAccessObjectsFromSql(commandScope, command, validateColumnInTableCsdl);
	}

	internal static string GenerateObjectName(Application application, string nameBase)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
		ApplicationCommandScope commandScope = application.GetCommandScope(ContextScope.Current.User, UserPrivileges.ReadMetadata);
		using (SecureSqlCommand secureSqlCommand = commandScope.CreateCommand())
		{
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format("SELECT [ObjectName] FROM [AccessSystem].[ObjectSelect] WHERE [ObjectTypeNumber] = {0} OR [ObjectTypeNumber] = {1}", SqlString.ValueAsConstant(100), SqlString.ValueAsConstant(101));
			using (new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "GenerateObjectName"))
			{
				using SqlDataReader sqlDataReader = secureSqlCommand.ExecuteReaderLogged(CommandBehavior.SingleResult);
				while (sqlDataReader.Read())
				{
					dictionary.Add((string)sqlDataReader["ObjectName"], null);
				}
			}
		}
		string text = nameBase;
		int num = 0;
		while (dictionary.ContainsKey(text))
		{
			num++;
			text = nameBase + num.ToString(application.Culture);
		}
		return text;
	}

	private static SqlParameter AddObjectIdentityTableParameter(SecureSqlCommand command, string parameterName, DataTable identityTable)
	{
		SqlParameter sqlParameter = AddObjectIdentityTableParameter(command, parameterName);
		sqlParameter.Value = identityTable;
		return sqlParameter;
	}

	private static SqlParameter AddObjectIdentityTableParameter(SecureSqlCommand command, string parameterName)
	{
		SqlParameter sqlParameter = command.Parameters.Add(parameterName, SqlDbType.Structured);
		sqlParameter.TypeName = "[AccessSystem].[ObjectIdentityTable]";
		return sqlParameter;
	}

	private static DataTable CreateObjectIdentityTable(List<AccessObjectIdentity> objectIdentities)
	{
		DataTable dataTable = CreateObjectIdentityTable();
		foreach (AccessObjectIdentity objectIdentity in objectIdentities)
		{
			if (dataTable.Rows.Contains(objectIdentity.ID))
			{
				ULS.SendTraceTag(3989976u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Monitorable, "AccessObjectCollection.CreateObjectIdentityTable: Looks like this object has already been added to the identityTable, so ignore this entry: ID='{0}', Version = '{1}'.", objectIdentity.ID, objectIdentity.Version);
			}
			else
			{
				dataTable.Rows.Add(objectIdentity.ID, objectIdentity.Version);
			}
		}
		return dataTable;
	}

	private static DataTable CreateObjectIdentityTable()
	{
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("ID", typeof(int));
		dataTable.Columns.Add("Version", typeof(string));
		dataTable.PrimaryKey = new DataColumn[1] { dataTable.Columns["ID"] };
		return dataTable;
	}

	private static List<AccessObject> FetchAccessObjectsFromSql(ApplicationCommandScope scope, SecureSqlCommand command, bool validateColumnsInTableCsdl = true)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "FetchAccessObjectsFromSql");
		monitoredScopeToLogResponseData.AppendNote(command);
		using DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		monitoredScopeToLogResponseData.AppendNote(command);
		using (SqlDataReader reader = command.ExecuteReaderLogged(scope))
		{
			dataTable.Load(reader);
		}
		if (dataTable.Rows.Count != 0)
		{
			Dictionary<int, AccessObject> dictionary = new Dictionary<int, AccessObject>(dataTable.Rows.Count);
			foreach (DataRow row in dataTable.Rows)
			{
				if (IsObjectTypeAppForOffice(row))
				{
					continue;
				}
				AccessObject accessObject = AccessObjectFactory.CreateAccessObjectFromDataRow(row, command, validateColumnsInTableCsdl);
				if (accessObject.IsEmbedded && accessObject.ObjectType == AccessObjectType.DataMacro)
				{
					try
					{
						AccessObject accessObject2 = dictionary[accessObject.ParentId.Value].ChildObjects.First((AccessObject a) => string.Equals(a.Name, accessObject.Name, StringComparison.Ordinal));
						accessObject2.InitializePropertiesFromSqlDataRow(row);
					}
					catch (Exception)
					{
						throw;
					}
				}
				else if (accessObject.IsEmbedded && dictionary.ContainsKey(accessObject.ParentId.Value))
				{
					dictionary[accessObject.ParentId.Value].ChildObjects.Add(accessObject);
				}
				else
				{
					dictionary.Add(accessObject.ID, accessObject);
				}
			}
			return dictionary.Values.ToList();
		}
		return new List<AccessObject>();
	}

	private static bool IsObjectTypeAppForOffice(DataRow row)
	{
		bool result = false;
		int num = Convert.ToInt32(row["ObjectTypeNumber"], CultureInfo.InvariantCulture);
		if (num == 112)
		{
			result = true;
		}
		return result;
	}
}
