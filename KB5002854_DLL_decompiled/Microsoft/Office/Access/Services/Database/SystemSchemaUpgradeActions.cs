using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Access.Services.Design.DataMacros;
using Microsoft.Office.Access.Services.Design.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal static class SystemSchemaUpgradeActions
{
	public enum ReprovisionableEntitySpecificType
	{
		Procedure,
		ScalarFunction,
		TableFunction,
		Trigger,
		View,
		Type
	}

	public enum ReprovisionableEntitySqlType
	{
		Procedure,
		Function,
		Trigger,
		View,
		Type
	}

	internal class SystemSchemaUpgradeAction
	{
		public Version Version { get; private set; }

		public Action<SecureSqlCommand, DeferredActions> Action { get; private set; }

		public SystemSchemaUpgradeAction(Version version, Action<SecureSqlCommand, DeferredActions> action)
		{
			Version = version;
			Action = action;
		}

		public static void DoNothing(SecureSqlCommand command, DeferredActions deferredActions)
		{
		}

		public static void Fail(SecureSqlCommand command, DeferredActions deferredActions)
		{
			ApplicationDatabaseUpgrader.Fail();
		}
	}

	internal enum DeferUntil
	{
		AfterObjectCreation,
		AfterTransaction
	}

	internal class DeferredActions
	{
		private struct EntityInfo
		{
			public readonly string Name;

			public readonly ReprovisionableEntitySqlType Type;

			public EntityInfo(string name, ReprovisionableEntitySqlType type)
			{
				Name = name;
				Type = type;
			}
		}

		private readonly List<EntityInfo> m_provisionableEntitiesInOrder;

		private readonly HashSet<EntityInfo> m_entitiesToCreate;

		private readonly Dictionary<DeferUntil, List<Action<SecureSqlCommand, IDatabaseConfiguration>>> m_deferredActions;

		private readonly SqlString m_provisionScript;

		private readonly SqlString m_provisionSqlSecurityScript;

		public DeferredActions(Version targetSystemSchemaVersion)
		{
			m_entitiesToCreate = new HashSet<EntityInfo>();
			m_deferredActions = new Dictionary<DeferUntil, List<Action<SecureSqlCommand, IDatabaseConfiguration>>>();
			m_provisionScript = ServerUpgradeVersionManager.LoadProvisioningResource(targetSystemSchemaVersion, "ProvisionApplication.sql");
			m_provisionSqlSecurityScript = ServerUpgradeVersionManager.LoadProvisioningResource(targetSystemSchemaVersion, "ProvisionApplicationDBProviderSqlSecurity.sql");
			m_provisionableEntitiesInOrder = GetProvisionableEntitiesInOrder(m_provisionScript.ToString());
			foreach (DeferUntil value in Enum.GetValues(typeof(DeferUntil)))
			{
				m_deferredActions[value] = new List<Action<SecureSqlCommand, IDatabaseConfiguration>>();
			}
		}

		public void AddEntityToCreate(string name, ReprovisionableEntitySpecificType type)
		{
			ULS.SendTraceTag(2218074u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Deferring provisioning of {0} entity: '{1}'.", type, name);
			m_entitiesToCreate.Add(new EntityInfo(name, MapEntityTypeToSqlType(type)));
		}

		public void AddDeferredAction(DeferUntil deferUntil, Action<SecureSqlCommand, IDatabaseConfiguration> action)
		{
			ULS.SendTraceTag(2218075u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Deferring action '{0}', until {1}.", action.Method.Name, deferUntil);
			List<Action<SecureSqlCommand, IDatabaseConfiguration>> list = m_deferredActions[deferUntil];
			list.Add(action);
		}

		public void CreateEntities(SecureSqlCommand command)
		{
			ULS.SendTraceTag(2218076u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "System Schema Upgrade: Doing deferred object provisioning.");
			foreach (EntityInfo item in m_provisionableEntitiesInOrder)
			{
				if (m_entitiesToCreate.Contains(item))
				{
					ULS.SendTraceTag(2218077u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Provisioning deferred {0} object: '{1}'.", item.Type, item.Name);
					ProvisionEntity(command, item.Name, item.Type, alter: false);
				}
			}
			ULS.SendTraceTag(2218078u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "System Schema Upgrade: Done provisioning deferred objects.");
		}

		public void PerformDeferredActions(DeferUntil deferredUntil, SecureSqlCommand command, IDatabaseConfiguration databaseConfiguration)
		{
			ULS.SendTraceTag(2218079u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "System Schema Upgrade: Performing actions which were deferred until {0}.", deferredUntil);
			List<Action<SecureSqlCommand, IDatabaseConfiguration>> list = m_deferredActions[deferredUntil];
			foreach (Action<SecureSqlCommand, IDatabaseConfiguration> item in list)
			{
				ULS.SendTraceTag(2218080u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "Performing deferred action '{0}'.", item.Method.Name);
				try
				{
					item(command, databaseConfiguration);
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(2218081u, ULSCat.msoulscat_ACCSRV_Database, ex, "Deferred action '{0}' failed.", item.Method.Name);
					if (deferredUntil != DeferUntil.AfterTransaction)
					{
						throw;
					}
				}
			}
			ULS.SendTraceTag(2218082u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "System Schema Upgrade: Done performing actions which were deferred until {0}.", deferredUntil);
		}

		private static List<EntityInfo> GetProvisionableEntitiesInOrder(string provisionScript)
		{
			List<EntityInfo> list = new List<EntityInfo>();
			int currentIndex = 0;
			while ((currentIndex = provisionScript.IndexOf("CREATE ", currentIndex, StringComparison.OrdinalIgnoreCase)) >= 0)
			{
				currentIndex += "CREATE ".Length;
				string nextWord = GetNextWord(provisionScript, ref currentIndex);
				string nextWord2 = GetNextWord(provisionScript, ref currentIndex);
				if (Enum.TryParse<ReprovisionableEntitySqlType>(nextWord, ignoreCase: true, out var result))
				{
					list.Add(new EntityInfo(nextWord2, result));
				}
			}
			return list;
		}

		private static string GetNextWord(string stringToExamine, ref int currentIndex)
		{
			string text = new string(stringToExamine.Skip(currentIndex).SkipWhile(char.IsWhiteSpace).TakeWhile((char c) => !char.IsWhiteSpace(c) && c != '(')
				.ToArray());
			currentIndex += text.Length;
			return text;
		}

		private void ProvisionEntity(SecureSqlCommand command, string name, ReprovisionableEntitySqlType type, bool alter)
		{
			string text = type.ToString().ToUpperInvariant();
			int num = m_provisionScript.IndexOf("CREATE " + text + " " + name, StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				command.CommandText = SqlString.Format(alter ? "ALTER{0}" : "CREATE{0}", SqlString.RegexReplace(m_provisionScript.Substring(num + 6), "^\\s*(GO\\s*$|CREATE\\s|ALTER\\s)(.|\\n)*", SqlString.Empty, RegexOptions.IgnoreCase | RegexOptions.Multiline));
				command.ExecuteNonQueryLogged();
				SqlString sqlString = SqlString.RegexMatches(m_provisionSqlSecurityScript, "^\\s*GRANT\\s.*\\sON\\s+(?:.*\\:\\:\\s*)?" + Regex.Escape(name) + "\\s+TO\\s.*\\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
				if (!SqlString.IsNullOrEmpty(sqlString))
				{
					command.CommandText = sqlString;
					command.ExecuteNonQueryLogged();
				}
			}
		}
	}

	private static readonly SystemSchemaUpgradeAction[] s_systemSchemaUpgradeActions = new SystemSchemaUpgradeAction[41]
	{
		new SystemSchemaUpgradeAction(new Version(15, 0, 45, 0), SystemSchemaUpgradeAction.Fail),
		new SystemSchemaUpgradeAction(new Version(15, 0, 46, 0), SystemSchemaUpgradeAction.DoNothing),
		new SystemSchemaUpgradeAction(new Version(15, 0, 47, 0), UpgradeSchemaToVersion15_0_47_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 48, 0), UpgradeSchemaToVersion15_0_48_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 49, 0), UpgradeSchemaToVersion15_0_49_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 50, 0), UpgradeSchemaToVersion15_0_50_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 51, 0), UpgradeSchemaToVersion15_0_51_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 52, 0), UpgradeSchemaToVersion15_0_52_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 53, 0), UpgradeSchemaToVersion15_0_53_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 54, 0), UpgradeSchemaToVersion15_0_54_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 55, 0), UpgradeSchemaToVersion15_0_55_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 56, 0), UpgradeSchemaToVersion15_0_56_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 57, 0), UpgradeSchemaToVersion15_0_57_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 58, 0), UpgradeSchemaToVersion15_0_58_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 59, 0), UpgradeSchemaToVersion15_0_59_0),
		new SystemSchemaUpgradeAction(new Version(15, 0, 60, 0), UpgradeSchemaToVersion15_0_60_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 0, 0), UpgradeSchemaToVersion16_0_0_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 1, 0), UpgradeSchemaToVersion16_0_1_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 2, 0), UpgradeSchemaToVersion16_0_2_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 3, 0), UpgradeSchemaToVersion16_0_3_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 4, 0), UpgradeSchemaToVersion16_0_4_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 5, 0), UpgradeSchemaToVersion16_0_5_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 6, 0), UpgradeSchemaToVersion16_0_6_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 7, 0), UpgradeSchemaToVersion16_0_7_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 8, 0), UpgradeSchemaToVersion16_0_8_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 9, 0), UpgradeSchemaToVersion16_0_9_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 10, 0), UpgradeSchemaToVersion16_0_10_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 11, 0), UpgradeSchemaToVersion16_0_11_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 12, 0), UpgradeSchemaToVersion16_0_12_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 13, 0), UpgradeSchemaToVersion16_0_13_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 14, 0), UpgradeSchemaToVersion16_0_14_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 15, 0), SystemSchemaUpgradeAction.DoNothing),
		new SystemSchemaUpgradeAction(new Version(16, 0, 16, 0), UpgradeSchemaToVersion16_0_16_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 17, 0), UpgradeSchemaToVersion16_0_17_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 18, 0), UpgradeSchemaToVersion16_0_18_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 19, 0), UpgradeSchemaToVersion16_0_19_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 20, 0), UpgradeSchemaToVersion16_0_20_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 21, 0), UpgradeSchemaToVersion16_0_21_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 22, 0), UpgradeSchemaToVersion16_0_22_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 23, 0), UpgradeSchemaToVersion16_0_23_0),
		new SystemSchemaUpgradeAction(new Version(16, 0, 24, 0), UpgradeSchemaToVersion16_0_24_0)
	};

	public static SystemSchemaUpgradeAction[] List => s_systemSchemaUpgradeActions;

	private static void UpgradeSchemaToVersion15_0_47_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetDependentObjectsByID]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetParentAndChildDependentObjectsByID]"));
	}

	private static void UpgradeSchemaToVersion15_0_48_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		DropEntity(command, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[GetObjectSchema]"));
		command.SetCommandText(SqlString.Constant("\r\n\t\t\t\tIF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = 'FieldSchemaCache' and [schema_id] = SCHEMA_ID('AccessSystem'))\r\n\t\t\t\tBEGIN\r\n\t\t\t\t\tCREATE TABLE [AccessSystem].[FieldSchemaCache](\r\n\t\t\t\t\t\t\t\t\t[ObjectId] [int] NOT NULL,\r\n\t\t\t\t\t\t\t\t\t[Name] [nvarchar] (128) NULL,\r\n\t\t\t\t\t\t\t\t\t[Type] [nvarchar] (128) NULL,\r\n\t\t\t\t\t\t\t\t\t[MaxLength] [smallint] NULL,\r\n\t\t\t\t\t\t\t\t\t[IsNullable] [bit] NULL,\r\n\t\t\t\t\t\t\t\t\t[IsIdentity] [bit] NULL,\r\n\t\t\t\t\t\t\t\t\t[Precision] [tinyint]  NULL,\r\n\t\t\t\t\t\t\t\t\t[Scale] [tinyint]  NULL,\r\n\t\t\t\t\t\t\t\t\t[ComputedValue] [nvarchar] (max) NULL,\r\n\t\t\t\t\t\t\t\t\t[DefaultValue] [nvarchar] (max) NULL,\r\n\t\t\t\t\t\t\t\t\t[IsPrimaryKey] [bit] NULL,\r\n\t\t\t\t\t\t\t\t\t[AccessProperties] [nvarchar] (max) NULL,\r\n\t\t\t\t\t\t\t\t\t[ExtendedAttributes] [nvarchar] (max) NULL,\r\n\t\t\t\t\t\t\t\t\t[QueryName] [nvarchar] (128) NULL,\r\n\t\t\t\t\t\t\t\t\t[QueryColumn] [nvarchar](128) NULL,\r\n\t\t\t\t\t\t\t\t\t[Definition] [nvarchar] (max) NULL,\r\n\t\t\t\t\t\t\t\t\t[SimpleDefinition] [nvarchar](256) NULL,\r\n\t\t\t\t\t\t\t\t\t[DependentOn] [nvarchar](128) NULL,\r\n\t\t\t\t\t\t\t\t\t[IsUpdatable] [bit] NULL,\r\n\t\t\t\t\t\t\t\t\t[Key] [nvarchar](4) NULL,\r\n\t\t\t\t\t\t\t\t\t[FKeyDetails] [nvarchar] (256) NULL,\r\n\t\t\t\t\t\t\t\t\t[BaseTable] [nvarchar](128) NULL,\r\n\t\t\t\t\t\t\t\t\t[BaseColumn] [nvarchar] (128) NULL,\r\n\t\t\t\t\t\t\t\t\t[BaseAlias] [nvarchar] (128) NULL,\r\n\t\t\t\t\t\t\t\t\t[ParentTable] [nvarchar] (128) NULL,\r\n\t\t\t\t\t\t\t\t\t[ParentColumn] [nvarchar] (128) NULL\r\n\t\t\t\t\t\t\t\t)\r\n\r\n\t\t\t\t\t\t\t\tCREATE CLUSTERED INDEX FieldSchemaCache_ObjectId_Index ON [AccessSystem].[FieldSchemaCache]([ObjectId])\r\n\t\t\t\t\t\t\t\tALTER TABLE [AccessSystem].[FieldSchemaCache] ADD CONSTRAINT FK_FieldSchemaCache_ObjectId FOREIGN KEY ([ObjectId]) REFERENCES [AccessSystem].[Objects]([ID]) ON DELETE CASCADE\r\n\t\t\t\tEND"), CommandType.Text);
		command.ExecuteNonQueryLogged();
		command.SetCommandText(SqlString.Constant("\r\n\t\t\t\tIF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = 'RemotingSchemaCache' and [schema_id] = SCHEMA_ID('AccessSystem'))\r\n\t\t\t\tBEGIN\r\n\t\t\t\t\tCREATE TABLE [AccessSystem].[RemotingSchemaCache](\r\n\t\t\t\t\t\t\t\t\t[ObjectId] [int] NOT NULL,\r\n\t\t\t\t\t\t\t\t\t[DependentObjectId] [int] NOT NULL,\r\n\t\t\t\t\t\t\t\t\t[ObjectName] [nvarchar] (128) NULL,\r\n\t\t\t\t\t\t\t\t\t[Definition] [nvarchar] (max) NULL,\r\n\t\t\t\t\t\t\t\t\t[LinkedTable] [int] NULL\r\n\t\t\t\t\t\t\t\t)\r\n\r\n\t\t\t\t\t\t\t\tCREATE CLUSTERED INDEX RemotingSchemaCache_ObjectId_Index ON [AccessSystem].[RemotingSchemaCache]([ObjectId])\r\n\t\t\t\t\t\t\t\tALTER TABLE [AccessSystem].[RemotingSchemaCache] ADD CONSTRAINT FK_RemotingSchemaCache_ObjectId FOREIGN KEY ([ObjectId]) REFERENCES [AccessSystem].[Objects]([ID]) ON DELETE CASCADE\r\n\t\t\t\tEND"), CommandType.Text);
		command.ExecuteNonQueryLogged();
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[UpdateSchemaCaches]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.View, SqlString.Constant("[AccessSystem].[GetFieldSchemaCache]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetParameterSchema]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.View, SqlString.Constant("[AccessSystem].[GetRemotingSchemaCache]"));
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, UpdateSchemaCachesForAllObjects);
	}

	private static void UpgradeSchemaToVersion15_0_49_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		command.CommandText = SqlString.Constant("IF NOT EXISTS (SELECT 1 FROM [AccessSystem].[ApplicationProperties] WHERE [PropertyName] = N'OriginalSystemSchemaVersion')\nINSERT INTO [AccessSystem].[ApplicationProperties] ([PropertyName], [PropertyValue]) VALUES\n(N'OriginalSystemSchemaVersion', (SELECT [PropertyValue] FROM [AccessSystem].[ApplicationProperties] WHERE [PropertyName] = N'SystemSchemaVersion')),\n(N'OriginalProtocolVersion', (SELECT [PropertyValue] FROM [AccessSystem].[ApplicationProperties] WHERE [PropertyName] = N'ProtocolVersion'))");
		command.ExecuteNonQueryLogged();
	}

	private static void UpgradeSchemaToVersion15_0_50_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[ColumnPropertiesUpdate]"));
	}

	private static void UpgradeSchemaToVersion15_0_51_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("ALTER TABLE [AccessSystem].[QueryColumns] ALTER COLUMN [SimpleDefinition] [nvarchar] (max) NULL;", "ALTER TABLE [AccessSystem].[FieldSchemaCache] ALTER COLUMN [SimpleDefinition] [nvarchar] (max) NULL;");
		command.ExecuteNonQueryLogged();
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[QueryColumnsInsert]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Type, SqlString.Constant("[AccessSystem].[QueryColumnsTable]"));
	}

	private static void UpgradeSchemaToVersion15_0_52_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetDependentObjectsByID]"));
	}

	private static void UpgradeSchemaToVersion15_0_53_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetUpdatedObjects]"));
	}

	private static void UpgradeSchemaToVersion15_0_54_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[UpdateRemotingSchemaCachePKInfo]"));
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, FixupPKInfoForLinkedTables);
	}

	private static void UpgradeSchemaToVersion15_0_55_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, delegate(SecureSqlCommand cmd, IDatabaseConfiguration databaseConfiguration)
		{
			using SecureSqlConnection secureSqlConnection = DataHost.OpenConnectionForDatabaseManagement(databaseConfiguration).Connection;
			using SecureSqlCommand secureSqlCommand = secureSqlConnection.CreateCommand();
			secureSqlCommand.CommandType = CommandType.Text;
			secureSqlCommand.CommandText = SqlString.Format("ALTER DATABASE {0} SET RECURSIVE_TRIGGERS ON;", SqlString.Identifier(databaseConfiguration.DatabaseName));
			secureSqlCommand.ExecuteNonQuery();
		});
	}

	private static void UpgradeSchemaToVersion15_0_56_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetUpdatedObjects]"));
	}

	private static void UpgradeSchemaToVersion15_0_57_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetDependentObjectsByID]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[UpdateStorageObjectName]"));
	}

	private static void UpgradeSchemaToVersion15_0_58_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetUpdatedObjects]"));
	}

	private static void UpgradeSchemaToVersion15_0_59_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[HostPropertiesUpdate]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[UserObjectApplicationDesignLockSet]"));
	}

	private static void UpgradeSchemaToVersion15_0_60_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetUpdatedObjects]"));
	}

	private static void UpgradeSchemaToVersion16_0_0_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.ScalarFunction, SqlString.Constant("[AccessSystem].[GetCircularDependencyRootObjectNameForQuery]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[ObjectsInsert]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[ObjectsUpdate]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetDependentObjects]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetSupportingObjects]"));
	}

	private static void UpgradeSchemaToVersion16_0_1_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetParameterSchema]"));
	}

	private static void UpgradeSchemaToVersion16_0_2_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, RecompileAllDataMacros);
	}

	private static void UpgradeSchemaToVersion16_0_3_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[OfficeAppSettingsUpdate]"));
	}

	private static void UpgradeSchemaToVersion16_0_4_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("IF NOT EXISTS (SELECT * FROM [Information_Schema].[Columns] \r\n\t\t\t\t\t\t\tWHERE [Table_Schema]='AccessSystem' \r\n\t\t\t\t\t\t\t\tAND [Table_Name] = 'Objects' \r\n\t\t\t\t\t\t\t\tAND [Column_Name] = 'IsReadOnly') \r\n\t\t\t\tALTER TABLE [AccessSystem].[Objects] ADD [IsReadOnly] [bit];");
		command.ExecuteNonQueryLogged();
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[ObjectReadOnlyStatusUpdate]"));
	}

	private static void UpgradeSchemaToVersion16_0_5_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, UpdateImages);
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, UpdateSchemaCachesForAllObjects);
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, RecompileAllDataMacros);
	}

	private static void UpgradeSchemaToVersion16_0_6_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, UpdateImagesToInts);
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, UpdateSchemaCachesForAllObjects);
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, RecompileAllDataMacros);
	}

	private static void UpgradeSchemaToVersion16_0_7_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetTableColumns]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[GetEntityTypeMetadata]"));
		command.SetCommandText(SqlString.Constant("SELECT 1 FROM [sys].[schemas] WHERE [name] = 'AccessExternal'"), CommandType.Text);
		bool flag = false;
		using (SqlDataReader sqlDataReader = command.ExecuteReaderLogged())
		{
			if (sqlDataReader.HasRows)
			{
				flag = true;
			}
		}
		if (!flag)
		{
			command.CommandType = CommandType.Text;
			command.CommandText = SqlString.Constant("CREATE SCHEMA [AccessExternal] AUTHORIZATION AccessOwner");
			command.ExecuteNonQueryLogged();
		}
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("\r\n\t\t\tIF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = 'Users' and [schema_id] = SCHEMA_ID('AccessExternal'))\r\n\t\t\tBEGIN\r\n\t\t\t\tCREATE TABLE [AccessExternal].[Users]\r\n\t\t\t\t(\r\n\t\t\t\t\t[ID] nvarchar(255) not null,\r\n\t\t\t\t\t[Department] nvarchar(255),\r\n\t\t\t\t\t[DisplayName] nvarchar(255),\r\n\t\t\t\t\t[Email] as [ID],\r\n\t\t\t\t\t[JobTitle] nvarchar(255),\r\n\t\t\t\t\t[LoginName] nvarchar(255),\r\n\t\t\t\t\t[Mobile] nvarchar(255),\r\n\t\t\t\t\t[PrincipleType] int,\r\n\t\t\t\t\t[SipAddress] nvarchar(255),\r\n\t\t\t\t\t[LastUpdated] [datetime],\r\n\t\t\t\t)\r\n\r\n\t\t\t\tALTER TABLE [AccessExternal].[Users] ADD CONSTRAINT PK_AccessExternal_Users_ID PRIMARY KEY ([ID])\r\n\t\t\tEND");
		command.ExecuteNonQueryLogged();
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Type, SqlString.Constant("[AccessExternal].[User]"));
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("\r\n\t\t\tIF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = 'Documents' and [schema_id] = SCHEMA_ID('AccessExternal'))\r\n\t\t\tBEGIN\r\n\t\t\t\tCREATE TABLE [AccessExternal].[Documents]\r\n\t\t\t\t(\r\n\t\t\t\t\t[ID] nvarchar(255) not null,\r\n\t\t\t\t\t[Title] [nvarchar](100),\r\n\t\t\t\t\t[Properties] [nvarchar](4000),\r\n\t\t\t\t\t[Created] [datetime],\r\n\t\t\t\t\t[LastUpdated] [datetime],\r\n\t\t\t\t\t[Modified] [datetime],\r\n\t\t\t\t\t[FrameUrlPreview] [nvarchar](2048),\r\n\t\t\t\t)\r\n\r\n\t\t\t\tALTER TABLE [AccessExternal].[Documents] ADD CONSTRAINT PK_AccessExternal_Documents_ID PRIMARY KEY ([ID])\r\n\t\t\tEND");
		command.ExecuteNonQueryLogged();
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Type, SqlString.Constant("[AccessExternal].[Document]"));
	}

	private static void UpgradeSchemaToVersion16_0_8_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.TableFunction, SqlString.Constant("[AccessSystem].[GetSupportingObjects]"));
	}

	private static void UpgradeSchemaToVersion16_0_9_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, GrantPermissions);
	}

	private static void UpgradeSchemaToVersion16_0_10_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("\r\n\t\t\tIF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = 'ActionEvents?' and [schema_id] = SCHEMA_ID('Access'))\r\n\t\t\tBEGIN\r\n\t\t\t\tCREATE TABLE [Access].[ActionEvents?](\r\n\t\t\t\t\t[Id] [int] IDENTITY(1,1) NOT NULL,\r\n\t\t\t\t\t[Type] [int] NOT NULL,\r\n\t\t\t\t\t[Status] [int] NOT NULL,\r\n\t\t\t\t\t[CreatedOn] datetime2(3) NOT NULL,\r\n\t\t\t\t\t[CompletedOn] datetime2(3) NULL,\r\n\t\t\t\t\t[LockedAt] datetime2(3) NULL,\r\n\t\t\t\t\t[RetryCount] int NOT NULL,\r\n\t\t\t\t)\r\n\r\n\t\t\t\tALTER TABLE [Access].[ActionEvents?] ADD  CONSTRAINT [PK_ActionEvents?] PRIMARY KEY CLUSTERED ([Id])\r\n\r\n\t\t\t\tALTER TABLE [Access].[ActionEvents?] ADD  CONSTRAINT [DF_ActionEvents?_Type]  DEFAULT ((0)) FOR [Type]\r\n\r\n\t\t\t\tALTER TABLE [Access].[ActionEvents?] ADD  CONSTRAINT [DF_ActionEvents?_Status]  DEFAULT ((0)) FOR [Status]\r\n\r\n\t\t\t\tALTER TABLE [Access].[ActionEvents?] ADD  CONSTRAINT [DF_ActionEvents?_RetryCount]  DEFAULT ((0)) FOR [RetryCount]\r\n\t\t\tEND");
		command.ExecuteNonQueryLogged();
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("\r\n\t\t\tIF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = 'ActionEventArguments?' and [schema_id] = SCHEMA_ID('Access'))\r\n\t\t\tBEGIN\r\n\t\t\t\tCREATE TABLE [Access].[ActionEventArguments?](\r\n\t\t\t\t\t[Id] [int] IDENTITY(1,1) NOT NULL,\r\n\t\t\t\t\t[EventId] [int] NOT NULL,\r\n\t\t\t\t\t[Key] [nvarchar](100) NOT NULL,\r\n\t\t\t\t\t[Value] nvarchar(max) NULL,\r\n\t\t\t\t\t[DataType] int NOT NULL,\r\n\t\t\t\t)\r\n\r\n\t\t\t\tALTER TABLE [Access].[ActionEventArguments?] ADD  CONSTRAINT [PK_ActionEventArguments?] PRIMARY KEY CLUSTERED ([Id])\r\n\r\n\t\t\t\tALTER TABLE [Access].[ActionEventArguments?] ADD  CONSTRAINT [UQ_ActionEventArguments?_EventArgument] UNIQUE ([EventId], [Key])\r\n\r\n\t\t\t\tALTER TABLE [Access].[ActionEventArguments?] ADD CONSTRAINT [FK_ActionEventArguments?_ActionEvents?] FOREIGN KEY (EventId) REFERENCES Access.[ActionEvents?](Id) ON DELETE  CASCADE \r\n\r\n\t\t\t\tALTER TABLE [Access].[ActionEventArguments?] ADD  CONSTRAINT [DF_ActionEventArguments?_DataType]  DEFAULT ((0)) FOR [DataType]\r\n\t\t\tEND");
		command.ExecuteNonQueryLogged();
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.ScalarFunction, SqlString.Constant("[Access].[ExistInvalidEmailAddresses?]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Trigger, SqlString.Constant("[Access].[_dm_ActionEventArguments?_AFTER_INSERT]"));
	}

	private static void UpgradeSchemaToVersion16_0_11_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[GetEntityTypeMetadata]"));
	}

	private static void UpgradeSchemaToVersion16_0_12_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
	}

	private static void UpgradeSchemaToVersion16_0_13_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("\r\n\t\t\tIF EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = 'Users' and [schema_id] = SCHEMA_ID('AccessExternal'))\r\n\t\t\tBEGIN\r\n\t\t\t\tDROP TABLE [AccessExternal].[Users]\r\n\t\t\tEND\r\n\r\n\t\t\tCREATE TABLE [AccessExternal].[Users]\r\n\t\t\t(\r\n\t\t\t\t[ID] nvarchar(255) not null,\r\n\t\t\t\t[Department] nvarchar(255),\r\n\t\t\t\t[DisplayName] nvarchar(255),\r\n\t\t\t\t[Email] nvarchar(255),\r\n\t\t\t\t[JobTitle] nvarchar(255),\r\n\t\t\t\t[LoginName] nvarchar(255),\r\n\t\t\t\t[Mobile] nvarchar(255),\r\n\t\t\t\t[PrincipleType] int,\r\n\t\t\t\t[SipAddress] nvarchar(255),\r\n\t\t\t\t[LastUpdated] [datetime],\r\n\t\t\t)\r\n\r\n\t\t\tALTER TABLE [AccessExternal].[Users] ADD CONSTRAINT PK_AccessExternal_Users_ID PRIMARY KEY ([ID])");
		command.ExecuteNonQueryLogged();
	}

	private static void UpgradeSchemaToVersion16_0_14_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("\r\n\t\t\tIF EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = 'MultipleValueMappingRelationship' and [schema_id] = SCHEMA_ID('AccessSystem'))\r\n\t\t\tBEGIN\r\n\t\t\t\tDROP TABLE [AccessSystem].[MultipleValueMappingRelationship]\r\n\t\t\tEND\r\n\t\t\t\r\n\t\t\tCREATE TABLE [AccessSystem].[MultipleValueMappingRelationship]\r\n\t\t\t(\r\n\t\t\t\t[ObjectId] int NOT NULL,\r\n\t\t\t\t[ColumnName] nvarchar(255) NOT NULL,\r\n\t\t\t\t[TargetSqlObjectId] int NOT NULL,\r\n\t\t\t\t[TargetColumnName] nvarchar(255) NOT NULL,\r\n\t\t\t\t[MappingTableName] nvarchar(255) NOT NULL\r\n\t\t\t)\r\n\t\r\n\t\t\tALTER TABLE [AccessSystem].[MultipleValueMappingRelationship] ADD CONSTRAINT PK_MultipleValueMappingRelationship PRIMARY KEY([ObjectId], [ColumnName])");
		command.ExecuteNonQueryLogged();
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[GetEntityTypeMetadata]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[GetColumnTypeName]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[CreateMultipleValueLookupMapping]"));
	}

	private static void UpgradeSchemaToVersion16_0_16_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[ApplicationDesignLockSet]"));
	}

	private static void UpgradeSchemaToVersion16_0_17_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[OfficeAppSettingsUpdate]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[GetEntityTypeMetadata]"));
	}

	private static void UpgradeSchemaToVersion16_0_18_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		command.SetCommandText(SqlString.Constant("SELECT [AccessSystem].[ObjectSelect].[ObjectName] as TableName, ", "[AccessSystem].[ObjectSelect].[SqlObjectId] as ObjectId ", "FROM  [AccessSystem].[ObjectSelect] ", "WHERE ", "(([AccessSystem].[ObjectSelect].[ObjectTypeNumber] = 100 OR ", "[AccessSystem].[ObjectSelect].[ObjectTypeNumber] = 101) AND ", "[AccessSystem].[ObjectSelect].[TypeDescription] = 'U'); "), CommandType.Text);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		using (SqlDataReader reader = command.ExecuteReaderLogged())
		{
			dataTable.Load(reader);
		}
		foreach (DataRow row in dataTable.Rows)
		{
			string text = (string)row[0];
			string value = row[1].ToString();
			string text2 = "ETag";
			string value2 = "timestamp";
			if (!text.Equals(ApplicationDatabase.TraceTableName, StringComparison.OrdinalIgnoreCase))
			{
				command.SetCommandText(SqlString.Format("ALTER TABLE {0} DISABLE TRIGGER ALL; ", SqlString.QualifiedIdentifier("Access", text)), CommandType.Text);
				command.ExecuteNonQueryLogged();
				command.SetCommandText(SqlString.Format("IF EXISTS (SELECT 1 FROM [sys].[columns] INNER JOIN [sys].[types] ON [sys].[columns].[system_type_id] = [sys].[types].[system_type_id] WHERE [sys].[columns].[name] = {0} AND [sys].[columns].[object_id] = {1} AND [sys].[types].[name] = {2}) BEGIN ALTER TABLE {3} DROP COLUMN {4} END ", SqlString.Value(text2), SqlString.Value(value), SqlString.Value(value2), SqlString.QualifiedIdentifier("Access", text), SqlString.Constant(text2)), CommandType.Text);
				command.ExecuteNonQueryLogged();
				command.SetCommandText(SqlString.Format("IF EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = {0} and [schema_id] = SCHEMA_ID('Access')) BEGIN IF EXISTS (SELECT 1 FROM [sys].[columns] INNER JOIN [sys].[tables] ON [sys].[columns].[object_id] = [sys].[tables].[object_id] WHERE [sys].[columns].[name] = {1} AND [sys].[tables].[name] = {0}) BEGIN ALTER TABLE {2} DROP COLUMN {3} END END ", SqlString.Value(text + "?Images"), SqlString.Value(text2), SqlString.QualifiedIdentifier("Access", text + "?Images"), SqlString.Constant(text2)), CommandType.Text);
				command.ExecuteNonQueryLogged();
				command.SetCommandText(SqlString.Format("ALTER TABLE {0} ENABLE TRIGGER ALL; ", SqlString.QualifiedIdentifier("Access", text)), CommandType.Text);
				command.ExecuteNonQueryLogged();
			}
		}
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, UpdateSchemaCachesForAllObjects);
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, RecompileAllDataMacros);
	}

	private static void UpgradeSchemaToVersion16_0_19_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("\r\n\t\t\tIF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = 'ExternalDataSource' and [schema_id] = SCHEMA_ID('AccessSystem'))\r\n\t\t\tBEGIN\r\n\r\n\t\t\t\tCREATE TABLE [AccessSystem].[ExternalDataSource]\r\n\t\t\t\t(\r\n\t\t\t\t\t[ID] int IDENTITY,\r\n\t\t\t\t\t[SourceName] nvarchar(255) NOT NULL,\r\n\t\t\t\t\t[SourceUri] nvarchar(max) NOT NULL,\r\n\t\t\t\t\t[SourceType] nvarchar(255) NOT NULL,\r\n\t\t\t\t\t[Metadata] nvarchar(max),\r\n\t\t\t\t\t[LastUpdated] [datetime]\r\n\t\t\t\t)\r\n\r\n\t\t\t\tALTER TABLE [AccessSystem].[ExternalDataSource] ADD CONSTRAINT PK_ExternalDataSource PRIMARY KEY([ID])\r\n\t\t\tEND");
		command.ExecuteNonQueryLogged();
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[InsertExternalDataSource]"));
	}

	private static void UpgradeSchemaToVersion16_0_20_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("\r\n\t\t\tIF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = 'ResourceAccessScopeInfo' and [schema_id] = SCHEMA_ID('AccessSystem'))\r\n\t\t\tBEGIN\r\n\t\t\t\tCREATE TABLE [AccessSystem].[ResourceAccessScopeInfo]\r\n\t\t\t\t(\r\n\t\t\t\t\t[ID] int IDENTITY,\r\n\t\t\t\t\t[ResourceAppID] nvarchar(255) NOT NULL,\r\n\t\t\t\t\t[AccessScopeID] nvarchar(255) NOT NULL\r\n\t\t\t\t)\r\n\r\n\t\t\t\tALTER TABLE [AccessSystem].[ResourceAccessScopeInfo] ADD CONSTRAINT PK_ResourceAccessScopeInfo PRIMARY KEY([ID])\r\n\t\t\tEND");
		command.ExecuteNonQueryLogged();
		command.CommandText = SqlString.Constant("\r\n\t\t\tIF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = 'OAuthAccessInfo' and [schema_id] = SCHEMA_ID('AccessSystem'))\r\n\t\t\tBEGIN\r\n\t\t\t\tCREATE TABLE [AccessSystem].[OAuthAccessInfo]\r\n\t\t\t\t(\r\n\t\t\t\t\t[ID] int IDENTITY,\r\n\t\t\t\t\t[UserID] nvarchar(255) NOT NULL,\r\n\t\t\t\t\t[ResourceUrl] nvarchar(max) NOT NULL,\r\n\t\t\t\t\t[TokenID] nvarchar(255),\r\n\t\t\t\t\t[AccessTokenExpiresOn] datetime2,\r\n\t\t\t\t\t[EncryptedAccessToken] nvarchar(max),\r\n\t\t\t\t\t[EncryptedRefreshToken] nvarchar(max)\r\n\t\t\t\t)\r\n\r\n\t\t\t\tALTER TABLE [AccessSystem].[OAuthAccessInfo] ADD CONSTRAINT PK_OAuthAccessInfo PRIMARY KEY([ID])\r\n\t\t\tEND");
		command.ExecuteNonQueryLogged();
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[InsertOneAccessScope]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[DeleteAccessScopes]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[GetAccessScopes]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[UpdateOAuthTokenInfo]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[DeleteOAuthTokenInfo]"));
		ReprovisionEntity(command, deferredActions, ReprovisionableEntitySpecificType.Procedure, SqlString.Constant("[AccessSystem].[GetAccessTokenInfo]"));
	}

	private static void UpgradeSchemaToVersion16_0_21_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, FixupPKInfoForLinkedTables);
		deferredActions.AddDeferredAction(DeferUntil.AfterTransaction, GrantPermissions);
	}

	private static void UpgradeSchemaToVersion16_0_22_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		UpgradeSchemaToVersion16_0_5_0(command, deferredActions);
	}

	private static void UpgradeSchemaToVersion16_0_23_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		UpgradeSchemaToVersion16_0_6_0(command, deferredActions);
	}

	private static void UpgradeSchemaToVersion16_0_24_0(SecureSqlCommand command, DeferredActions deferredActions)
	{
		UpgradeSchemaToVersion16_0_6_0(command, deferredActions);
	}

	private static void GrantPermissions(SecureSqlCommand command, IDatabaseConfiguration databaseConfiguration)
	{
		command.CommandType = CommandType.Text;
		command.CommandText = SqlString.Constant("\r\n\t\t\t\tGRANT EXECUTE ON [AccessSystem].[GetEntityTypeMetadata] TO [Reader];\r\n\r\n\t\t\t\tGRANT EXECUTE ON [AccessSystem].[GetEntityTypeMetadata] TO [Writer];\r\n\r\n\t\t\t\tGRANT\r\n\t\t\t\t\tSELECT,\r\n\t\t\t\t\tVIEW DEFINITION,\r\n\t\t\t\t\tREFERENCES\r\n\t\t\t\tON SCHEMA ::[AccessExternal] TO [Reader];\r\n\r\n\t\t\t\tGRANT\r\n\t\t\t\t\tSELECT, INSERT, UPDATE, DELETE,\r\n\t\t\t\t\tVIEW DEFINITION,\r\n\t\t\t\t\tEXECUTE,\r\n\t\t\t\t\tREFERENCES\r\n\t\t\t\tON SCHEMA ::[AccessExternal] TO [Writer];\r\n\r\n\t\t\t\tGRANT\r\n\t\t\t\t\tSELECT, INSERT, UPDATE, DELETE,\r\n\t\t\t\t\tALTER,\r\n\t\t\t\t\tVIEW DEFINITION,\r\n\t\t\t\t\tEXECUTE,\r\n\t\t\t\t\tREFERENCES\r\n\t\t\t\tON SCHEMA ::[AccessExternal] TO [Author];");
		command.ExecuteNonQuery();
	}

	private static void RecompileAllDataMacros(SecureSqlCommand command, IDatabaseConfiguration config)
	{
		List<SqlString> scriptForDependentDataMacros = DataMacro.GetScriptForDependentDataMacros(null, null, command, isIgnoreRecompilationFailures: true);
		if (scriptForDependentDataMacros.Count <= 0)
		{
			return;
		}
		command.CommandType = CommandType.Text;
		command.Parameters.Clear();
		foreach (SqlString item in scriptForDependentDataMacros)
		{
			try
			{
				command.CommandText = item;
				command.ExecuteNonQueryLogged();
			}
			catch (Exception ex)
			{
				if (ex is SqlException || ex is MacroCompilationException)
				{
					ULS.SendTraceTag(2154889u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActions.UpgradeSchemaToVersion15_0_31_0: Recreating the data macro object threw an exception.{0}.", ex);
					continue;
				}
				ULS.SendTraceTag(2154890u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "SystemSchemaUpgradeActions.UpgradeSchemaToVersion15_0_31_0: Recreating the data macro object threw an unexpected exception {{{0}}}.", ex);
				throw;
			}
		}
	}

	private static void UpdateImages(SecureSqlCommand command, IDatabaseConfiguration config)
	{
		try
		{
			AccessProperties accessProperties = new AccessProperties();
			accessProperties.Image = true;
			Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
			command.SetCommandText(SqlString.Constant("SELECT * ", "FROM [AccessSystem].[ApplicationProperties] ", "WHERE PropertyName = 'NewImageStorage' ", "AND PropertyValue = 'true'"), CommandType.Text);
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			using (SqlDataReader reader = command.ExecuteReaderLogged())
			{
				dataTable.Load(reader);
			}
			if (dataTable.Rows.Count != 0)
			{
				return;
			}
			using SqlTransaction sqlTransaction = command.Connection.BeginTransaction("UpdateImages");
			command.Transaction = sqlTransaction;
			command.SetCommandText(SqlString.Constant("SELECT ", "Images.ImageTable, Images.ImageField, IDs.IDField, Images.ImageTableId ", "FROM ", "(SELECT ", "[AccessSystem].[GetFieldSchemaCache].[ObjectName] as ImageTable, [AccessSystem].[GetFieldSchemaCache].[Name] as ImageField, [AccessSystem].[GetFieldSchemaCache].[ObjectId] as ImageTableId ", "FROM ", "[AccessSystem].[GetFieldSchemaCache], [AccessSystem].[ObjectSelect] ", "WHERE ", "([AccessSystem].[GetFieldSchemaCache].[ObjectId] = [AccessSystem].[ObjectSelect].[ID]) AND ", "(([AccessSystem].[ObjectSelect].[ObjectTypeNumber] = 100 OR ", "[AccessSystem].[ObjectSelect].[ObjectTypeNumber] = 101) AND ", "[AccessSystem].[ObjectSelect].[TypeDescription] = 'U') AND ", "([AccessSystem].[GetFieldSchemaCache].[Type] = 'varbinary')) as Images, ", "(SELECT ", "[AccessSystem].[GetFieldSchemaCache].[ObjectName] as IDTable, [AccessSystem].[GetFieldSchemaCache].[Name] as IDField ", "FROM ", "[AccessSystem].[GetFieldSchemaCache] ", "WHERE ", "IsIdentity = 'true') as IDs ", "WHERE ", "Images.ImageTable = IDs.IDTable"), CommandType.Text);
			DataTable dataTable2 = new DataTable();
			dataTable2.Locale = CultureInfo.InvariantCulture;
			using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "UpdateImagesForAllObjects"))
			{
				monitoredScopeToLogResponseData.AppendNote(command);
				using SqlDataReader reader2 = command.ExecuteReaderLogged();
				dataTable2.Load(reader2);
			}
			foreach (DataRow row in dataTable2.Rows)
			{
				string text = (string)row[0];
				string text2 = (string)row[1];
				string identifier = (string)row[2];
				int num = (int)row[3];
				string imageTableName = ImageDataProvider.GetImageTableName(text);
				string text3 = "?" + text2;
				command.SetCommandText(SqlString.Format("ALTER TABLE {0} DISABLE TRIGGER ALL; ", SqlString.QualifiedIdentifier("Access", text)), CommandType.Text);
				command.ExecuteNonQueryLogged();
				if (!dictionary.ContainsKey(text))
				{
					command.SetCommandText(SqlString.Format("IF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = {0} and [schema_id] = SCHEMA_ID({1})) BEGIN CREATE TABLE {2}([ID] int IDENTITY, [Image] varbinary(MAX), [SrcID] int) ALTER TABLE {2} ADD CONSTRAINT {3} PRIMARY KEY ([ID]) END", SqlString.Value(imageTableName), SqlString.Value("Access"), SqlString.QualifiedIdentifier("Access", imageTableName), SqlString.Identifier(Guid.NewGuid().ToString())), CommandType.Text);
					command.ExecuteNonQueryLogged();
					dictionary[text] = true;
				}
				command.SetCommandText(SqlString.Format("EXEC sp_rename '{0}', {1}, 'COLUMN' ALTER TABLE {2} ADD {3} int", SqlString.QualifiedIdentifier("Access", text, text2), SqlString.Value(text3), SqlString.QualifiedIdentifier("Access", text), SqlString.Identifier(text2)), CommandType.Text);
				command.ExecuteNonQueryLogged();
				command.SetCommandText(SqlString.Format("  DECLARE @MyTableVar table( SrcID int,ImageId int); INSERT {4} (Image, SrcID) OUTPUT INSERTED.SrcID, INSERTED.ID INTO  @MyTableVar (SrcID, ImageId) SELECT {0}, {2} FROM {1} WHERE {0} IS NOT NULL; UPDATE {1} SET {1}.{3} = vatable.ImageId FROM {1} INNER JOIN @MyTableVar as vatable ON {1}.{2} = vatable.SrcID", SqlString.Identifier(text3), SqlString.QualifiedIdentifier("Access", text), SqlString.Identifier(identifier), SqlString.Identifier(text2), SqlString.QualifiedIdentifier("Access", imageTableName)), CommandType.Text);
				command.ExecuteNonQueryLogged();
				command.SetCommandText(SqlString.Format("ALTER TABLE {0} DROP COLUMN {1}", SqlString.QualifiedIdentifier("Access", text), SqlString.Identifier(text3)), CommandType.Text);
				command.ExecuteNonQueryLogged();
				command.SetCommandText(SqlString.Format("ALTER TABLE {0} ENABLE TRIGGER ALL; ", SqlString.QualifiedIdentifier("Access", text)), CommandType.Text);
				command.ExecuteNonQueryLogged();
				command.CommandType = CommandType.StoredProcedure;
				command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ColumnPropertiesUpdate");
				command.Parameters.Add("@objectId", SqlDbType.Int).Value = num;
				command.Parameters.Add("@columnName", SqlDbType.NVarChar, 128).Value = text2;
				command.Parameters.Add("@properties", SqlDbType.NVarChar, -1).Value = accessProperties.GetAccessPropertiesInXml();
				command.Parameters.Add("@extendedAttributes", SqlDbType.NVarChar, -1).Value = DBNull.Value;
				command.Parameters.Add("@defaultValue", SqlDbType.NVarChar, -1).Value = DBNull.Value;
				command.Parameters.Add("@computedValue", SqlDbType.NVarChar, -1).Value = DBNull.Value;
				command.ExecuteNonQueryLogged();
				command.Parameters.Clear();
			}
			command.SetCommandText(SqlString.Constant("SELECT [AccessSystem].[ObjectSelect].[ObjectName]", "FROM  [AccessSystem].[ObjectSelect]", "WHERE ", "(([AccessSystem].[ObjectSelect].[ObjectTypeNumber] = 100 OR ", "[AccessSystem].[ObjectSelect].[ObjectTypeNumber] = 101) AND ", "[AccessSystem].[ObjectSelect].[TypeDescription] = 'U'); "), CommandType.Text);
			DataTable dataTable3 = new DataTable();
			dataTable3.Locale = CultureInfo.InvariantCulture;
			using (SqlDataReader reader3 = command.ExecuteReaderLogged())
			{
				dataTable3.Load(reader3);
			}
			foreach (DataRow row2 in dataTable3.Rows)
			{
				string text4 = (string)row2[0];
				string imageTableName2 = ImageDataProvider.GetImageTableName(text4);
				if (!text4.Equals(ApplicationDatabase.TraceTableName, StringComparison.OrdinalIgnoreCase) && !dictionary.ContainsKey(text4))
				{
					command.SetCommandText(SqlString.Format("IF NOT EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = {0} and [schema_id] = SCHEMA_ID({1})) BEGIN CREATE TABLE {2}([ID] int IDENTITY, [Image] varbinary(MAX), [SrcID] int) ALTER TABLE {2} ADD CONSTRAINT {3} PRIMARY KEY ([ID]) END", SqlString.Value(imageTableName2), SqlString.Value("Access"), SqlString.QualifiedIdentifier("Access", imageTableName2), SqlString.Identifier(Guid.NewGuid().ToString("N"))), CommandType.Text);
					command.ExecuteNonQueryLogged();
					dictionary[text4] = true;
				}
			}
			try
			{
				command.CommandText = SqlString.QualifiedIdentifier("AccessSystem", "ApplicationPropertiesInsert");
				command.CommandType = CommandType.StoredProcedure;
				command.Parameters.Add("@name", SqlDbType.NVarChar, 128).Value = ApplicationProperty.NewImageStorage.ToString();
				command.Parameters.Add("@value", SqlDbType.NVarChar, -1).Value = "true";
				command.ExecuteNonQueryLogged();
				command.Parameters.Clear();
			}
			catch (SqlException ex)
			{
				if (ex.Number != 2627)
				{
					throw;
				}
			}
			sqlTransaction.Commit();
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(4580569u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "Images was not successfully upgraded. Message = '{0}'.", ex2.Message);
			throw;
		}
	}

	private static void UpdateImagesToInts(SecureSqlCommand command, IDatabaseConfiguration config)
	{
		using SqlTransaction sqlTransaction = command.Connection.BeginTransaction("UpdateImagesToInts");
		try
		{
			AccessProperties accessProperties = new AccessProperties();
			accessProperties.Image = true;
			command.Transaction = sqlTransaction;
			SqlString commandText = SqlString.Format("\r\n\t\t\t\tSELECT \r\n\t\t\t\t\tAllUserTables.TableName, \r\n\t\t\t\t\tTablesWithImages.ImageField \r\n\t\t\t\tFROM \r\n\t\t\t\t\t(SELECT DISTINCT \r\n\t\t\t\t\t\t[AccessSystem].[GetFieldSchemaCache].[ObjectName] as TableName\r\n\t\t\t\t\tFROM \r\n\t\t\t\t\t\t[AccessSystem].[GetFieldSchemaCache], [AccessSystem].[ObjectSelect]\r\n\t\t\t\t\tWHERE \r\n\t\t\t\t\t\t([AccessSystem].[GetFieldSchemaCache].[ObjectId] = [AccessSystem].[ObjectSelect].[ID]) \r\n\t\t\t\t\t\tAND ([AccessSystem].[ObjectSelect].[ObjectTypeNumber] = 100 OR [AccessSystem].[ObjectSelect].[ObjectTypeNumber] = 101) \r\n\t\t\t\t\t\tAND [AccessSystem].[ObjectSelect].[TypeDescription] = 'U') \r\n\t\t\t\t\tAllUserTables\r\n\t\t\t\t\t\tLEFT JOIN\r\n\t\t\t\t\t(SELECT \r\n\t\t\t\t\t\t[AccessSystem].[GetFieldSchemaCache].[ObjectName] as ImageTableName, \r\n\t\t\t\t\t\t[AccessSystem].[GetFieldSchemaCache].Name as ImageField\r\n\t\t\t\t\tFROM \r\n\t\t\t\t\t\t[AccessSystem].[GetFieldSchemaCache], [AccessSystem].[ObjectSelect]\r\n\t\t\t\t\tWHERE\r\n\t\t\t\t\t\t([AccessSystem].[GetFieldSchemaCache].[ObjectId] = [AccessSystem].[ObjectSelect].[ID]) \r\n\t\t\t\t\t\tAND ([AccessSystem].[ObjectSelect].[ObjectTypeNumber] = 100 OR [AccessSystem].[ObjectSelect].[ObjectTypeNumber] = 101) \r\n\t\t\t\t\t\tAND [AccessSystem].[ObjectSelect].[TypeDescription] = 'U'\r\n\t\t\t\t\t\tAND [AccessSystem].[GetFieldSchemaCache].[AccessProperties] = {0})\r\n\t\t\t\t\tTablesWithImages\r\n\t\t\t\t\t\tON\r\n\t\t\t\t\tAllUserTables.TableName = TablesWithImages.ImageTableName", SqlString.Value(accessProperties.GetAccessPropertiesInXml()));
			command.SetCommandText(commandText, CommandType.Text);
			DataTable dataTable = new DataTable();
			dataTable.Locale = CultureInfo.InvariantCulture;
			using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "UpdateImagesToInts"))
			{
				monitoredScopeToLogResponseData.AppendNote(command);
				using SqlDataReader reader = command.ExecuteReaderLogged();
				dataTable.Load(reader);
			}
			SqlString sqlCommandTextToUpdateImagesToInts = GetSqlCommandTextToUpdateImagesToInts(dataTable.Rows);
			command.SetCommandText(sqlCommandTextToUpdateImagesToInts, CommandType.Text);
			command.ExecuteNonQueryLogged();
			sqlTransaction.Commit();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7997090u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.High, "Upgrade of Image tables from BigInt to Int failed. Exception = '{0}'.", ex);
			sqlTransaction.Rollback();
			throw;
		}
	}

	private static SqlString GetSqlCommandTextToUpdateImagesToInts(DataRowCollection dataRowCollection)
	{
		List<SqlString> list = new List<SqlString>();
		List<string> list2 = new List<string>();
		foreach (DataRow item in dataRowCollection)
		{
			string text = (string)item[0];
			if (!(item[1] is DBNull))
			{
				list.Add(SqlString.Format("ALTER TABLE {0} ALTER COLUMN {1} INT", SqlString.QualifiedIdentifier("Access", text), SqlString.Identifier((string)item[1])));
			}
			string imageTableName = ImageDataProvider.GetImageTableName(text);
			if (!list2.Contains(imageTableName))
			{
				list2.Add(imageTableName);
			}
		}
		foreach (string item2 in list2)
		{
			list.Add(SqlString.Format("IF EXISTS (SELECT 1 FROM [sys].[tables] WHERE [name] = {0} and [schema_id] = SCHEMA_ID({1})) AND \r\n\t\t\t\t\t\t\t\t\t\t\t\t\t(SELECT DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = {0} AND COLUMN_NAME = {2}) <> 'int'", SqlString.Value(item2), SqlString.Value("Access"), SqlString.Value("ID")));
			list.Add(SqlString.Format("BEGIN "));
			list.Add(GetSqlCommandTextToCopyDataToANewTable(item2));
			list.Add(SqlString.Format("END "));
		}
		if (list.Count > 0)
		{
			return list.Aggregate((SqlString a, SqlString b) => a + SqlString.LineBreak + b);
		}
		return SqlString.Empty;
	}

	private static SqlString GetSqlCommandTextToCopyDataToANewTable(string imageTableName)
	{
		string text = imageTableName + "Temp";
		List<SqlString> list = new List<SqlString>();
		list.Add(SqlString.Format("CREATE TABLE {0} ([ID] int IDENTITY PRIMARY KEY, [Image] varbinary(MAX), [SrcID] int) ", SqlString.QualifiedIdentifier("Access", text)));
		list.Add(SqlString.Format("SET IDENTITY_INSERT {0} ON INSERT INTO {0} (ID, Image, SrcID) SELECT CAST(ID AS int), Image, SrcId FROM {1} SET IDENTITY_INSERT {0} OFF ", SqlString.QualifiedIdentifier("Access", text), SqlString.QualifiedIdentifier("Access", imageTableName)));
		list.Add(SqlString.Format("DROP TABLE {0} ", SqlString.QualifiedIdentifier("Access", imageTableName)));
		list.Add(SqlString.Format("EXECUTE sp_rename {0}, {1}, 'OBJECT' ", SqlString.IdentifierAsValue("Access", text), SqlString.IdentifierAsValue(imageTableName)));
		return list.Aggregate((SqlString a, SqlString b) => a + SqlString.LineBreak + b);
	}

	private static void UpdateSchemaCachesForAllObjects(SecureSqlCommand command, IDatabaseConfiguration config)
	{
		command.SetCommandText(SqlString.Constant("SELECT \r\n\t\t\t\t\t\t\t\t\t\t\t[ObjectName] \r\n\t\t\t\t\t\t\t\t\t\tFROM\r\n\t\t\t\t\t\t\t\t\t\t\t[AccessSystem].[ObjectSelect]\r\n\t\t\t\t\t\t\t\t\t\tWHERE\r\n\t\t\t\t\t\t\t\t\t\t\t[ObjectTypeNumber] = 100 OR \r\n\t\t\t\t\t\t\t\t\t\t\t[ObjectTypeNumber] = 101"), CommandType.Text);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		using (MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.SQLCallFromADS, SqlOperation.ExecuteReader, "UpdateSchemaCachesForAllObjects"))
		{
			monitoredScopeToLogResponseData.AppendNote(command);
			using SqlDataReader reader = command.ExecuteReaderLogged();
			dataTable.Load(reader);
		}
		foreach (DataRow row in dataTable.Rows)
		{
			command.SetCommandText(SqlString.Constant("BEGIN\r\n\tDECLARE @accessObjectId int\r\n\tDECLARE @sqlObjectId int\r\n\tDECLARE @typeDescription nvarchar(2)\r\n\r\n\t/* use the [AccessSystem].[ObjectSelect] table to retrieve object type information so \r\n\t\twe know the object is added through Access Services APIs \r\n\t\tAlso retrieve the orderBy information. This is the built-in orderBy clause\r\n\t\tfor a Query and should be null for Tables.*/\r\n\tSELECT \r\n\t\t@accessObjectId = ID,\r\n\t\t@typeDescription = TypeDescription,\r\n\t\t@sqlObjectId = SqlObjectId\r\n\tFROM \r\n\t\t[AccessSystem].[ObjectSelect]\r\n\tWHERE\r\n\t\t[ObjectName] = @objectName AND\r\n\t\t([ObjectTypeNumber] = 100 OR [ObjectTypeNumber] = 101)\r\n\r\n\tIF @accessObjectId IS NULL OR @sqlObjectId IS NULL\r\n\tBEGIN\r\n\t\tDECLARE @errorMessage nvarchar(max)\r\n\t\tSET @errorMessage = 'The record source ' + @objectName + ' specified on this form does not exist.';\r\n\t\tTHROW 50003, @errorMessage, 1;\r\n\tEND\r\n\r\n\t/* First Delete the existing FieldSchemaCache */\r\n\tDELETE FROM [AccessSystem].[FieldSchemaCache] WHERE \r\n\t\t[ObjectId] = @accessObjectId\r\n\r\n\t/* Get Columns information for Tables */\t\r\n\tIF @typeDescription IN ('U')\r\n\tBEGIN\r\n\t\tINSERT INTO [AccessSystem].[FieldSchemaCache]\r\n\t\t\t([ObjectId], [Name], [Type], [MaxLength], [IsNullable], [IsIdentity],  [Precision], [Scale], [ComputedValue], [DefaultValue], [IsPrimaryKey], [AccessProperties], [ExtendedAttributes])\r\n\t\tSELECT\r\n\t\t\t@accessObjectId AS [ObjectId], [Name], [Type], [MaxLength], [IsNullable], [IsIdentity], [Precision], [Scale], [ComputedValue], [DefaultValue], [IsPrimaryKey], [AccessProperties], [ExtendedAttributes]\r\n\t\tFROM\r\n\t\t\t[AccessSystem].[GetTableColumns](@accessObjectId, @sqlObjectId)\r\n\tEND\r\n\tELSE IF @typeDescription IN ('V', 'TF', 'IF') /* Get Columns information for Queries */\t\r\n\tBEGIN\r\n\t\tINSERT INTO [AccessSystem].[FieldSchemaCache]\r\n\t\t([ObjectId], [Name], [Type], [MaxLength], [IsNullable], [ComputedValue], [Precision], [Scale], [DefaultValue], \r\n\t\t [QueryName], [QueryColumn], [Definition], [SimpleDefinition], [DependentOn], [IsUpdatable], [Key], [FKeyDetails], \r\n\t\t [BaseTable], [BaseColumn], [BaseAlias], [ParentTable], [ParentColumn], [AccessProperties], [ExtendedAttributes])\r\n\t\tSELECT \r\n\t\t\t@accessObjectId AS [ObjectId],\r\n\t\t\tq.[QueryColumn] AS [Name],\r\n\t\t\tt.[name] AS [Type],\r\n\t\t\tc.[max_length] AS [MaxLength],\r\n\t\t\tc.[is_nullable] AS [IsNullable],\r\n\t\t\tac.[ComputedValue] AS [ComputedValue],\r\n\t\t\tc.[precision] AS [Precision],\r\n\t\t\tc.[scale] AS [Scale],\r\n\t\t\tac.[DefaultValue] AS [DefaultValue],\r\n\t\t\tq.[QueryName],\r\n\t\t\tq.[QueryColumn],\r\n\t\t\tq.[Definition],\r\n\t\t\tq.[SimpleDefinition],\r\n\t\t\tq.[DependentOn],\r\n\t\t\t[IsUpdatable] = q.[IsUpdatable]  &  ~c.[is_computed],\r\n\t\t\tq.[Key],\r\n\t\t\tq.[FKeyDetails],\r\n\t\t\tq.[BaseTable],\r\n\t\t\tq.[BaseColumn],\r\n\t\t\tq.[BaseAlias],\r\n\t\t\tq.[ParentTable],\r\n\t\t\tq.[ParentColumn],\r\n\t\t\tac.[Properties] AS [AccessProperties],\r\n\t\t\tac.[ExtendedAttributes] AS [ExtendedAttributes]\r\n\t\tFROM \r\n\t\t\t[AccessSystem].[QueryColumns] AS q\r\n\t\tLEFT OUTER JOIN\r\n\t\t\tsys.columns AS c\r\n\t\tON\r\n\t\t\tc.object_id = OBJECT_ID('Access.' + q.ParentTable)\r\n\t\t\tAND c.Name = q.ParentColumn COLLATE CATALOG_DEFAULT\r\n\t\tINNER JOIN \r\n\t\t\tsys.types AS t \r\n\t\tON \r\n\t\t\tc.user_type_id = t.user_type_id\r\n\t\tLEFT OUTER JOIN\r\n\t\t\t[AccessSystem].[Objects] AS ao\r\n\t\tON\r\n\t\t\tao.[ObjectName] = q.[ParentTable] COLLATE CATALOG_DEFAULT\r\n\t\tLEFT OUTER JOIN\r\n\t\t\t[AccessSystem].[ColumnProperties] AS ac\r\n\t\tON\r\n\t\t\tao.[ID] = ac.[ObjectId]\r\n\t\tAND \r\n\t\t\tac.[ColumnName] =  q.[ParentColumn] COLLATE CATALOG_DEFAULT\r\n\t\tWHERE\r\n\t\t\tq.QueryName = @objectName  COLLATE CATALOG_DEFAULT\r\n\t\t/* Base table of a column can be a table, query or a linked table. If the column is calculated, its base table will be NULL. */\r\n\t\tAND (ao.[ObjectTypeNumber] = 100 OR ao.[ObjectTypeNumber] = 101 OR ao.[ID] IS NULL)\r\n\tEND\r\n\tELSE /* Get Columns information for External Links */\r\n\tBEGIN\r\n\t\tINSERT INTO [AccessSystem].[FieldSchemaCache]\r\n\t\t([ObjectId], [Name], [Type], [MaxLength], [IsNullable], [IsIdentity])\r\n\t\tSELECT\r\n\t\t\t@accessObjectId AS [ObjectId] , \r\n\t\t\tc.[name] AS [Name],\r\n\t\t\tt.[name] AS [Type],\r\n\t\t\tc.[max_length] AS [MaxLength],\r\n\t\t\tc.[is_nullable] AS [IsNullable],\r\n\t\t\tc.[is_identity] AS [IsIdentity]\r\n\t\tFROM \r\n\t\t\tsys.columns AS c\r\n\t\tINNER JOIN \r\n\t\t\tsys.types AS t \r\n\t\tON \r\n\t\t\tc.user_type_id = t.user_type_id\r\n\t\tWHERE \r\n\t\t\tc.object_id = @sqlObjectId\r\n\tEND\r\n\r\n\t/* First Delete the existing RemotingSchemaCache */\r\n\tDELETE FROM [AccessSystem].[RemotingSchemaCache] WHERE \r\n\t\t[ObjectId] = @accessObjectId\r\n\r\n\tDECLARE @objectNames [AccessSystem].[ObjectNameList]\r\n\tINSERT INTO @objectNames (ObjectName, ObjectType) VALUES (@objectName, 100)\r\n\r\n\tINSERT INTO [AccessSystem].[RemotingSchemaCache] \r\n\t\t([ObjectId], [DependentObjectId], [ObjectName], [Definition], [LinkedTable])\r\n\t\tSELECT @accessObjectId AS [ObjectId], [ID], [ObjectName], [Definition], [LinkedTable] \r\n\t\tFROM [AccessSystem].[GetRemotingSchema] (@objectNames)\r\nEND"), CommandType.Text);
			command.Parameters.Add("@objectName", SqlDbType.NVarChar, 128).Value = row["ObjectName"];
			command.ExecuteNonQueryLogged();
			command.Parameters.Clear();
		}
	}

	private static void FixupPKInfoForLinkedTables(SecureSqlCommand command, IDatabaseConfiguration config)
	{
		DataSet dataSet = new DataSet();
		dataSet.Locale = CultureInfo.InvariantCulture;
		command.CommandType = CommandType.Text;
		command.Parameters.Clear();
		command.CommandText = SqlString.Constant("SELECT ObjectName, Definition FROM [AccessSystem].[Objects] WHERE ObjectTypeNumber = 101");
		command.FillLogged(dataSet);
		foreach (DataRow row in dataSet.Tables[0].Rows)
		{
			LinkedTable linkedTable = new LinkedTable();
			linkedTable.Name = (string)row["ObjectName"];
			linkedTable.Definition = (string)row["Definition"];
			linkedTable.CreateFromTableCompiler();
			linkedTable.UpdatePrimaryKeyInformationInCache(null, command);
		}
		dataSet.Dispose();
	}

	public static ReprovisionableEntitySqlType MapEntityTypeToSqlType(ReprovisionableEntitySpecificType type)
	{
		switch (type)
		{
		case ReprovisionableEntitySpecificType.ScalarFunction:
		case ReprovisionableEntitySpecificType.TableFunction:
			return ReprovisionableEntitySqlType.Function;
		default:
			return (ReprovisionableEntitySqlType)Enum.Parse(typeof(ReprovisionableEntitySqlType), type.ToString(), ignoreCase: false);
		}
	}

	private static void ReprovisionEntity(SecureSqlCommand command, DeferredActions deferredActions, ReprovisionableEntitySpecificType type, params SqlString[] names)
	{
		DropEntity(command, type, names);
		foreach (SqlString sqlString in names)
		{
			deferredActions.AddEntityToCreate(sqlString.ToString(), type);
		}
	}

	private static void DropEntity(SecureSqlCommand command, ReprovisionableEntitySpecificType type, params SqlString[] names)
	{
		foreach (SqlString sqlString in names)
		{
			SqlString sqlString2 = SqlString.SafeEnumValueAsConstant(MapEntityTypeToSqlType(type)).ToUpperInvariant();
			if (type == ReprovisionableEntitySpecificType.Type)
			{
				command.CommandText = SqlString.Format("IF TYPE_ID({0}) IS NOT NULL", SqlString.Value(sqlString));
			}
			else
			{
				command.CommandText = SqlString.Format("IF EXISTS(SELECT 1 FROM [sys].[sysobjects] WHERE [id] = object_id({0}) AND OBJECTPROPERTY([id], N'Is{1}') = 1)", SqlString.Value(sqlString), SqlString.SafeEnumValueAsConstant(type));
			}
			command.CommandText += SqlString.Format(" DROP {0} {1}", sqlString2, sqlString);
			command.ExecuteNonQueryLogged();
		}
	}

	private static void RunUpgradeScript(string version, SecureSqlCommand command, Version targetSystemSchemaVersion)
	{
		string text = "-- BEGIN UPGRADE " + version;
		string value = "-- END UPGRADE " + version;
		SqlString sqlString = ServerUpgradeVersionManager.LoadProvisioningResource(targetSystemSchemaVersion, "UpgradeScripts.sql");
		int num = sqlString.IndexOf(text, StringComparison.Ordinal) + text.Length;
		int num2 = sqlString.IndexOf(value, StringComparison.Ordinal) - 1;
		SqlString script = sqlString.Substring(num, num2 - num + 1);
		foreach (SqlString scriptBatch in SqlScriptBatcher.GetScriptBatches(script))
		{
			command.CommandText = scriptBatch;
			command.ExecuteNonQueryLogged();
		}
	}
}
