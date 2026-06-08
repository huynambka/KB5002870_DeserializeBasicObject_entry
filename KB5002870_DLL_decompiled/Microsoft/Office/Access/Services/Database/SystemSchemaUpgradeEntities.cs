using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class SystemSchemaUpgradeEntities
{
	private struct EntityInfo
	{
		public readonly string Name;

		public readonly EntitySqlType Type;

		public EntityInfo(string name, EntitySqlType type)
		{
			Name = name;
			Type = type;
		}
	}

	public enum EntityType
	{
		Procedure,
		ScalarFunction,
		TableFunction,
		Trigger,
		View,
		Type
	}

	public enum EntitySqlType
	{
		Procedure,
		Function,
		Trigger,
		View,
		Type
	}

	private readonly HashSet<EntityInfo> m_entitiesToCreate;

	public SystemSchemaUpgradeEntities()
	{
		m_entitiesToCreate = new HashSet<EntityInfo>();
	}

	public void AddEntityToCreate(string name, EntityType type)
	{
		ULS.SendTraceTag(6350164u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "AddEntityToCreate: Deferring provisioning of {0} entity: '{1}'.", type, name);
		m_entitiesToCreate.Add(new EntityInfo(name, MapEntityTypeToSqlType(type)));
	}

	public void CreateEntities(SecureSqlCommand command, Version targetVersion)
	{
		ULS.SendTraceTag(6350166u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "CreateEntities: Starting.");
		if (m_entitiesToCreate.Count == 0)
		{
			ULS.SendTraceTag(6681616u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "CreateEntities: No entities to create.");
			return;
		}
		SqlString sqlString = ServerUpgradeVersionManager.LoadProvisioningResource(targetVersion, "ProvisionApplication.sql");
		SqlString provisionSqlSecurityScript = ServerUpgradeVersionManager.LoadProvisioningResource(targetVersion, "ProvisionApplicationDBProviderSqlSecurity.sql");
		List<EntityInfo> provisionableEntitiesInOrder = GetProvisionableEntitiesInOrder(sqlString.ToString());
		foreach (EntityInfo item in provisionableEntitiesInOrder)
		{
			if (m_entitiesToCreate.Contains(item))
			{
				ULS.SendTraceTag(6350167u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "CreateEntities: Provisioning deferred {0} object: '{1}'.", item.Type, item.Name);
				ProvisionEntity(command, sqlString, provisionSqlSecurityScript, item.Name, item.Type, alter: false);
			}
		}
		Clear();
		ULS.SendTraceTag(6350168u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Medium, "CreateEntities: Done.");
	}

	public void Clear()
	{
		m_entitiesToCreate.Clear();
	}

	public bool IsEmpty()
	{
		return m_entitiesToCreate.Count == 0;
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
			if (Enum.TryParse<EntitySqlType>(nextWord, ignoreCase: true, out var result))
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

	private static void ProvisionEntity(SecureSqlCommand command, SqlString provisionScript, SqlString provisionSqlSecurityScript, string name, EntitySqlType type, bool alter)
	{
		string text = type.ToString().ToUpperInvariant();
		int num = provisionScript.IndexOf("CREATE " + text + " " + name, StringComparison.OrdinalIgnoreCase);
		if (num >= 0)
		{
			command.CommandText = SqlString.Format(alter ? "ALTER{0}" : "CREATE{0}", SqlString.RegexReplace(provisionScript.Substring(num + 6), "^\\s*(GO\\s*$|CREATE\\s|ALTER\\s)(.|\\n)*", SqlString.Empty, RegexOptions.IgnoreCase | RegexOptions.Multiline));
			command.ExecuteNonQueryLogged();
			SqlString sqlString = SqlString.RegexMatches(provisionSqlSecurityScript, "^\\s*GRANT\\s.*\\sON\\s+(?:.*\\:\\:\\s*)?" + Regex.Escape(name) + "\\s+TO\\s.*\\n", RegexOptions.IgnoreCase | RegexOptions.Multiline);
			if (!SqlString.IsNullOrEmpty(sqlString))
			{
				command.CommandText = sqlString;
				command.ExecuteNonQueryLogged();
			}
		}
	}

	public static EntitySqlType MapEntityTypeToSqlType(EntityType type)
	{
		switch (type)
		{
		case EntityType.ScalarFunction:
		case EntityType.TableFunction:
			return EntitySqlType.Function;
		default:
			return (EntitySqlType)Enum.Parse(typeof(EntitySqlType), type.ToString(), ignoreCase: false);
		}
	}

	internal static void ReprovisionEntity(SecureSqlCommand command, SystemSchemaUpgradeEntities entities, EntityType type, params SqlString[] names)
	{
		DropEntity(command, type, names);
		foreach (SqlString sqlString in names)
		{
			entities.AddEntityToCreate(sqlString.ToString(), type);
		}
	}

	internal static void DropEntity(SecureSqlCommand command, EntityType type, params SqlString[] names)
	{
		foreach (SqlString sqlString in names)
		{
			SqlString sqlString2 = SqlString.SafeEnumValueAsConstant(MapEntityTypeToSqlType(type)).ToUpperInvariant();
			if (type == EntityType.Type)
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
