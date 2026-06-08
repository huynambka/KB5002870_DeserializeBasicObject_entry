using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SchemaDatabase : ISchemaDatabase
{
	internal struct SchemaHighLevelInfo
	{
		public DateTime lastCatChange;

		public DateTime lastCPDelete;

		public DateTime lastCPAddsBenignModified;

		public DateTime lastManagedProp;

		public DateTime lastGlobalProps;

		public DateTime lastManagedPropDeleted;

		public DateTime lastForceIndexConfigUpdate;

		public int forceChangeSchemaVersion;
	}

	private struct MappingsInSchema
	{
		public int SchemaId { get; set; }

		public List<Mapping> Mappings { get; set; }
	}

	private struct AliasesInSchema
	{
		public int SchemaId { get; set; }

		public List<string> Aliases { get; set; }
	}

	private struct GetSchemaIdBySiteCollectionIdReturnValue
	{
		public int ReturnValue { get; set; }

		public int TenantSchemaId { get; set; }

		public Guid TenantId { get; set; }
	}

	private string databaseConnectionString;

	private IDbSession sqlSessionConfig;

	private bool accessControlEnabled;

	private bool? supportSchemaSpecificManagedPropertiesOnly;

	private bool ShouldDoAccessFiltering
	{
		get
		{
			if (!accessControlEnabled)
			{
				return false;
			}
			using (SqlCommand command = new SqlCommand("select * from dbo.sysobjects where id = object_id(N'[dbo].[proc_MSS_GrantAccessToCrawledPropertyForTenant]') and OBJECTPROPERTY(id, N'IsProcedure') = 1"))
			{
				using IDataReader dataReader = SqlConfig.ExecuteReader(command);
				if (dataReader.Read())
				{
					return true;
				}
			}
			return false;
		}
	}

	private bool SupportSchemaCustomizationsInNestedSchemas
	{
		get
		{
			using (SqlCommand command = new SqlCommand("select * from dbo.sysobjects where id = object_id(N'[dbo].[proc_MSS_GetManagedPropertyAliasesForSchemaAndParents]') and OBJECTPROPERTY(id, N'IsProcedure') = 1"))
			{
				using IDataReader dataReader = SqlConfig.ExecuteReader(command);
				if (dataReader.Read())
				{
					return true;
				}
			}
			return false;
		}
	}

	private bool SupportSchemaSpecificManagedPropertiesOnly
	{
		get
		{
			if (!supportSchemaSpecificManagedPropertiesOnly.HasValue)
			{
				using SqlCommand command = new SqlCommand("select * from dbo.sysobjects where id = object_id(N'[dbo].[proc_MSS_GetManagedPropertiesEx]') and OBJECTPROPERTY(id, N'IsProcedure') = 1");
				using IDataReader dataReader = SqlConfig.ExecuteReader(command);
				supportSchemaSpecificManagedPropertiesOnly = dataReader.Read();
			}
			return supportSchemaSpecificManagedPropertiesOnly.Value;
		}
	}

	public IDbSession SqlConfig
	{
		get
		{
			if (sqlSessionConfig == null)
			{
				sqlSessionConfig = new FailoverSqlSession(databaseConnectionString);
			}
			return sqlSessionConfig;
		}
		set
		{
			sqlSessionConfig = value;
		}
	}

	private static T WrapFunction<T>(string functionName, Func<T> wrappedFunction)
	{
		try
		{
			return wrappedFunction();
		}
		catch (ArgumentOutOfRangeException ex)
		{
			ULS.SendTraceTag(1966681u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception in {0}: {1}\n{2}", functionName, ex.Message, ex.StackTrace);
			throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Database_UnknownError)));
		}
		catch (SqlException ex2)
		{
			ULS.SendTraceTag(1966682u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "Exception in {0}: {1}\n{2}", functionName, ex2.Message, ex2.StackTrace);
			throw new DatabaseException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Database_UnknownError)), ex2.Number);
		}
	}

	private static void WrapAction(string actionName, Action wrappedAction)
	{
		WrapFunction(actionName, delegate
		{
			wrappedAction();
			return 0;
		});
	}

	private static ManagedProperty CreateManagedPropertyFromRow(Schema schema, IDataRecord record)
	{
		ManagedProperty managedProperty = new ManagedProperty(schema, (int)record["SchemaId"], (string)record["FriendlyName"], (ManagedDataType)record["ManagedType"]);
		object obj = record["PropertyDescription"];
		if (obj != DBNull.Value)
		{
			managedProperty.description = (string)obj;
		}
		managedProperty.pid = (int)record["PID"];
		managedProperty.searchable = (bool)record["FullTextQueriable"];
		managedProperty.retrievable = (bool)record["Retrievable"];
		managedProperty.queryable = (bool)record["Queryable"];
		managedProperty.enabledForScoping = (bool)record["Scoped"];
		managedProperty.respectPriority = (bool)record["RespectPriority"];
		managedProperty.removeDuplicates = (bool)record["RemoveDuplicates"];
		managedProperty.noDelete = (bool)record["NoDelete"];
		managedProperty.noMap = (bool)record["NoMap"];
		managedProperty.isReadOnly = (bool)record["IsReadOnly"];
		managedProperty.hasMultipleValues = (bool)record["HasMultipleValues"];
		managedProperty.noWordBreaker = (bool)record["NoWordBreaker"];
		managedProperty.isNameNormalized = (bool)record["NameNormalized"];
		managedProperty.mapped = (bool)record["Mapped"];
		managedProperty.nicknameExpansion = (bool)record["NicknameExpansion"];
		managedProperty.maxIndexedStringChars = (int)record["MaxIndexedStringLength"];
		managedProperty.maxRetrievedChars = (int)record["MaxRetrievalLength"];
		managedProperty.decimalPlaces = (int)record["DecimalPlaces"];
		managedProperty.overrideHasMultipleValues = (bool)record["OverrideHasMultipleValues"];
		managedProperty.pronunciation = (bool)record["Pronunciation"];
		managedProperty.refinable = (bool)record["Refinable"];
		managedProperty.sortable = (bool)record["Sortable"];
		managedProperty.context = (short)record["Context"];
		managedProperty.includeInAlertSignature = (bool)record["IncludeInAlertSignature"];
		managedProperty.safeForAnonymous = (bool)record["SafeForAnonymous"];
		managedProperty.expandSegments = (bool)record["ExpandSegments"];
		managedProperty.languageNeutralWordBreaker = (bool)record["LanguageNeutralWordBreaker"];
		managedProperty.tokenNormalization = (bool)record["TokenNormalization"];
		managedProperty.maxNumberOfValues = (int)record["MaxNumberOfValues"];
		managedProperty.resultFallback = (int)record["ResultFallback"];
		managedProperty.hasOverride = (bool)record["HasOverride"];
		managedProperty.aliasesOverridden = (bool)record["AliasesOverridden"];
		managedProperty.mappingsOverridden = (bool)record["MappingsOverridden"];
		managedProperty.urlNormalization = (bool)record["URLNormalization"];
		managedProperty.sortableType = (SortableType)record["SortableType"];
		managedProperty.entityExtractorBitMap = (int)record["EntityExtractorBitMap"];
		managedProperty.entityExtractorBitMapMask = (int)record["EntityExtractorBitMapMask"];
		managedProperty.indexOptions = (int)record["IndexOptions"];
		managedProperty.hidden = (bool)record["Hidden"];
		if (managedProperty.refinable)
		{
			managedProperty.refinerConfiguration = new RefinerConfiguration((RefinerType)record["RefinerType"], (RefinerAnchoring)record["RefinerAnchoring"], (int)record["RefinerCutoffMaxBuckets"], (int)record["RefinerDivisor"], (int)record["RefinerIntervals"], (int)record["RefinerResolution"], managedProperty);
		}
		object obj2 = record["FullTextIndex"];
		if (obj2 != DBNull.Value)
		{
			managedProperty.fullTextIndex = (string)obj2;
		}
		object obj3 = record["UpdateGroup"];
		if (obj3 != DBNull.Value)
		{
			managedProperty.updateGroup = (string)obj3;
		}
		object obj4 = record["ExtraProperties"];
		if (obj4 != DBNull.Value)
		{
			managedProperty.extraProperties = (string)obj4;
		}
		managedProperty.MarkAsBacked();
		return managedProperty;
	}

	private static Category CreateCategoryFromRow(Schema schema, IDataRecord record)
	{
		Category category = new Category(schema, (string)record["CategoryName"], (Guid)record["Propset"]);
		category.discoverNewProperties = (bool)record["DiscoverNewProperties"];
		category.mapToContents = (bool)record["MapToContents"];
		category.fullTextQueriable = (bool)record["FullTextQueriable"];
		category.retrievable = (bool)record["Retrievable"];
		category.scoped = (bool)record["Scoped"];
		category.queryable = (bool)record["Queryable"];
		category.matchExistingManagedProperty = (bool)record["MatchExistingManagedProperty"];
		if (record["MatchIgnorePrefix"] != DBNull.Value)
		{
			category.matchIgnorePrefix = (string)record["MatchIgnorePrefix"];
		}
		if (record["MatchIgnoreSuffix"] != DBNull.Value)
		{
			category.matchIgnoreSuffix = (string)record["MatchIgnoreSuffix"];
		}
		category.maxIndexedStringLength = (int)record["MaxIndexedStringLength"];
		category.maxNonIndexedStringLength = (int)record["MaxNonIndexedStringLength"];
		category.multipleValues = (bool)record["MultipleValues"];
		category.MarkAsBacked();
		return category;
	}

	private static CrawledProperty CreateCrawledPropertyFromRow(Schema schema, IDataRecord record)
	{
		CrawledProperty crawledProperty = new CrawledProperty(schema, (string)record["PropertyName"], (bool)record["PropertyNameIsEnum"], (int)record["SchemaId"], (string)record["CategoryName"], (Guid)record["Propset"]);
		crawledProperty.crawledPropertyId = (int)record["CrawledPropertyId"];
		crawledProperty.isMappedToContents = (bool)record["IsMappedToContent"];
		crawledProperty.MarkAsBacked();
		return crawledProperty;
	}

	internal SchemaDatabase(string databaseConnectionString)
	{
		this.databaseConnectionString = databaseConnectionString;
	}

	public void EnablePropertyAccessControl()
	{
		accessControlEnabled = true;
	}

	public void ForceIndexConfigUpdate()
	{
		WrapAction("ForceIndexConfigUpdate", PrivateForceIndexConfigUpdate);
	}

	private void PrivateForceIndexConfigUpdate()
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_ForceIndexConfigUpdate");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public IDictionary<string, ManagedProperty> GetManagedProperties(Schema schema)
	{
		return WrapFunction("GetManagedProperties", () => PrivateGetManagedProperties(schema));
	}

	private IDictionary<string, ManagedProperty> PrivateGetManagedProperties(Schema schema)
	{
		IDictionary<string, ManagedProperty> dictionary = null;
		string text = ((SupportSchemaSpecificManagedPropertiesOnly && schema.SchemaSpecificManagedPropertiesOnly) ? "dbo.proc_MSS_GetManagedPropertiesEx" : "dbo.proc_MSS_GetManagedProperties");
		text = (ShouldDoAccessFiltering ? "dbo.proc_MSS_GetManagedPropertiesWithAccessControl" : text);
		SqlCommand sqlCommand = new SqlCommand(text);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ldate", SqlDbType.DateTime).Value = null;
		sqlCommand.Parameters.Add("@GetAll", SqlDbType.Bit).Value = (schema.IncludeHiddenProperties ? 1 : 0);
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = ((ShouldDoAccessFiltering && schema.IsTenantWithoutModifications) ? (-1) : schema.GetSchemaIdForRead());
		if (SupportSchemaSpecificManagedPropertiesOnly && schema.SchemaSpecificManagedPropertiesOnly)
		{
			sqlCommand.Parameters.Add("@NoDefaultSchema", SqlDbType.Bit).Value = 1;
		}
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		try
		{
			dictionary = ManagedPropertyCollection.CreateManagedPropertiesMap(schema.ManagedPropertiesFirstLevelCount, StringComparer.OrdinalIgnoreCase);
			while (dataReader.Read())
			{
				ManagedProperty managedProperty = CreateManagedPropertyFromRow(schema, dataReader);
				if (dictionary.TryGetValue(managedProperty.name, out var value))
				{
					if (value.schemaId == 0 || managedProperty.schemaId == schema.GetSchemaIdForRead())
					{
						dictionary[managedProperty.name] = managedProperty;
					}
				}
				else
				{
					dictionary.Add(managedProperty.name, managedProperty);
				}
			}
			return dictionary;
		}
		finally
		{
			dataReader.Close();
		}
	}

	public void AddManagedProperty(ManagedProperty managedProperty)
	{
		WrapAction("AddManagedProperty", delegate
		{
			PrivateAddManagedProperty(managedProperty);
		});
	}

	private void PrivateAddManagedProperty(ManagedProperty managedProperty)
	{
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddManagedPropertyEx"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
			sqlCommand.Parameters["@PID"].Direction = ParameterDirection.InputOutput;
			sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = managedProperty.name;
			sqlCommand.Parameters.Add("@PropertyDescription", SqlDbType.NVarChar).Value = managedProperty.name;
			sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = managedProperty.schemaId;
			sqlCommand.Parameters.Add("@ManagedType", SqlDbType.Int).Value = managedProperty.managedType;
			sqlCommand.Parameters.Add("@FullTextQueriable", SqlDbType.Bit).Value = managedProperty.searchable;
			sqlCommand.Parameters.Add("@Retrievable", SqlDbType.Bit).Value = managedProperty.retrievable;
			sqlCommand.Parameters.Add("@Queryable", SqlDbType.Bit).Value = managedProperty.queryable;
			sqlCommand.Parameters.Add("@Scoped", SqlDbType.Bit).Value = managedProperty.enabledForScoping;
			sqlCommand.Parameters.Add("@RespectPriority", SqlDbType.Bit).Value = managedProperty.respectPriority;
			sqlCommand.Parameters.Add("@RemoveDuplicates", SqlDbType.Bit).Value = managedProperty.removeDuplicates;
			sqlCommand.Parameters.Add("@MaxIndexedStringLength", SqlDbType.Int).Value = managedProperty.maxIndexedStringChars;
			sqlCommand.Parameters.Add("@MaxRetrievalLength", SqlDbType.Int).Value = managedProperty.maxRetrievedChars;
			sqlCommand.Parameters.Add("@DecimalPlaces", SqlDbType.TinyInt).Value = (byte)managedProperty.decimalPlaces;
			sqlCommand.Parameters.Add("@Pronunciation", SqlDbType.Bit).Value = managedProperty.pronunciation;
			sqlCommand.Parameters.Add("@NicknameExpansion", SqlDbType.Bit).Value = managedProperty.nicknameExpansion;
			sqlCommand.Parameters.Add("@Refinable", SqlDbType.Bit).Value = managedProperty.refinable;
			sqlCommand.Parameters.Add("@Sortable", SqlDbType.Bit).Value = managedProperty.sortable;
			sqlCommand.Parameters.Add("@SortableType", SqlDbType.Int).Value = managedProperty.sortableType;
			sqlCommand.Parameters.Add("@Context", SqlDbType.SmallInt).Value = managedProperty.context;
			sqlCommand.Parameters.Add("@UpdateGroup", SqlDbType.NVarChar).Value = managedProperty.updateGroup;
			sqlCommand.Parameters.Add("@ExtraProperties", SqlDbType.NVarChar).Value = managedProperty.extraProperties;
			sqlCommand.Parameters.Add("@TokenNormalization", SqlDbType.Bit).Value = managedProperty.tokenNormalization;
			sqlCommand.Parameters.Add("@MaxNumberOfValues", SqlDbType.Int).Value = managedProperty.maxNumberOfValues;
			sqlCommand.Parameters.Add("@ResultFallback", SqlDbType.Int).Value = managedProperty.resultFallback;
			sqlCommand.Parameters.Add("@URLNormalization", SqlDbType.Bit).Value = managedProperty.urlNormalization;
			sqlCommand.Parameters.Add("@FullTextIndex", SqlDbType.NVarChar).Value = managedProperty.fullTextIndex;
			sqlCommand.Parameters.Add("@NoWordBreaker", SqlDbType.Bit).Value = managedProperty.noWordBreaker;
			sqlCommand.Parameters.Add("@EntityExtractorBitMap", SqlDbType.Int).Value = managedProperty.entityExtractorBitMap;
			sqlCommand.Parameters.Add("@IndexOptions", SqlDbType.Int).Value = managedProperty.indexOptions;
			SqlConfig.ExecuteNonQuery(sqlCommand);
			managedProperty.pid = (int)sqlCommand.Parameters["@PID"].Value;
		}
		if (managedProperty.refinable)
		{
			using (SqlCommand sqlCommand2 = new SqlCommand("dbo.proc_MSS_SetManagedPropertyRefinerConfig"))
			{
				sqlCommand2.CommandType = CommandType.StoredProcedure;
				sqlCommand2.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
				sqlCommand2.Parameters.Add("@RefinerType", SqlDbType.Int).Value = (int)managedProperty.RefinerConfiguration.Type;
				sqlCommand2.Parameters.Add("@RefinerAnchoring", SqlDbType.Int).Value = (int)managedProperty.RefinerConfiguration.Anchoring;
				sqlCommand2.Parameters.Add("@RefinerCutoffMaxBuckets", SqlDbType.Int).Value = managedProperty.RefinerConfiguration.CutoffMaxBuckets;
				sqlCommand2.Parameters.Add("@RefinerDivisor", SqlDbType.Int).Value = managedProperty.RefinerConfiguration.Divisor;
				sqlCommand2.Parameters.Add("@RefinerIntervals", SqlDbType.Int).Value = managedProperty.RefinerConfiguration.Intervals;
				sqlCommand2.Parameters.Add("@RefinerResolution", SqlDbType.Int).Value = managedProperty.RefinerConfiguration.Resolution;
				SqlConfig.ExecuteNonQuery(sqlCommand2);
			}
		}
	}

	public void DropManagedProperty(ManagedProperty managedProperty)
	{
		WrapAction("DropManagedProperty", delegate
		{
			PrivateDropManagedProperty(managedProperty);
		});
	}

	private void PrivateDropManagedProperty(ManagedProperty managedProperty)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteManagedProperty");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
		sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int);
		sqlCommand.Parameters["@RetVal"].Direction = ParameterDirection.ReturnValue;
		SqlConfig.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@RetVal"].Value;
		if (num != 0)
		{
			throw new CouldNotModifySchemaException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ManagedProperty_DeleteUnknownError), new object[2] { managedProperty.name, num }));
		}
	}

	public void UpdateManagedProperty(ManagedProperty managedProperty)
	{
		WrapAction("UpdateManagedProperty", delegate
		{
			PrivateUpdateManagedProperty(managedProperty);
		});
	}

	private void PrivateUpdateManagedProperty(ManagedProperty managedProperty)
	{
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetManagedPropertyAllOM"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.PID;
			sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = managedProperty.name;
			sqlCommand.Parameters.Add("@PropertyDescription", SqlDbType.NVarChar).Value = managedProperty.description;
			sqlCommand.Parameters.Add("@ManagedType", SqlDbType.Int).Value = managedProperty.managedType;
			sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = managedProperty.Schema.GetSchemaIdForWrite();
			sqlCommand.Parameters.Add("@FullTextQueriable", SqlDbType.Bit).Value = managedProperty.searchable;
			sqlCommand.Parameters.Add("@Retrievable", SqlDbType.Bit).Value = managedProperty.retrievable;
			sqlCommand.Parameters.Add("@Queryable", SqlDbType.Bit).Value = managedProperty.queryable;
			sqlCommand.Parameters.Add("@Scoped", SqlDbType.Bit).Value = managedProperty.enabledForScoping;
			sqlCommand.Parameters.Add("@RespectPriority", SqlDbType.Bit).Value = managedProperty.respectPriority;
			sqlCommand.Parameters.Add("@RemoveDuplicates", SqlDbType.Bit).Value = managedProperty.removeDuplicates;
			sqlCommand.Parameters.Add("@MaxIndexedStringLength", SqlDbType.Int).Value = managedProperty.maxIndexedStringChars;
			sqlCommand.Parameters.Add("@MaxRetrievalLength", SqlDbType.Int).Value = managedProperty.maxRetrievedChars;
			sqlCommand.Parameters.Add("@DecimalPlaces", SqlDbType.TinyInt).Value = (byte)managedProperty.decimalPlaces;
			sqlCommand.Parameters.Add("@Pronunciation", SqlDbType.Bit).Value = managedProperty.pronunciation;
			sqlCommand.Parameters.Add("@NicknameExpansion", SqlDbType.Bit).Value = managedProperty.nicknameExpansion;
			sqlCommand.Parameters.Add("@Refinable", SqlDbType.Bit).Value = managedProperty.refinable;
			sqlCommand.Parameters.Add("@Sortable", SqlDbType.Bit).Value = managedProperty.sortable;
			sqlCommand.Parameters.Add("@SortableType", SqlDbType.Int).Value = managedProperty.sortableType;
			sqlCommand.Parameters.Add("@Context", SqlDbType.SmallInt).Value = managedProperty.context;
			sqlCommand.Parameters.Add("@UpdateGroup", SqlDbType.NVarChar).Value = managedProperty.updateGroup;
			sqlCommand.Parameters.Add("@ExtraProperties", SqlDbType.NVarChar).Value = managedProperty.extraProperties;
			sqlCommand.Parameters.Add("@TokenNormalization", SqlDbType.Bit).Value = managedProperty.tokenNormalization;
			sqlCommand.Parameters.Add("@MaxNumberOfValues", SqlDbType.Int).Value = managedProperty.maxNumberOfValues;
			sqlCommand.Parameters.Add("@ResultFallback", SqlDbType.Int).Value = managedProperty.resultFallback;
			sqlCommand.Parameters.Add("@URLNormalization", SqlDbType.Bit).Value = managedProperty.urlNormalization;
			sqlCommand.Parameters.Add("@FullTextIndex", SqlDbType.NVarChar).Value = managedProperty.fullTextIndex;
			sqlCommand.Parameters.Add("@NoWordBreaker", SqlDbType.Bit).Value = managedProperty.noWordBreaker;
			sqlCommand.Parameters.Add("@EntityExtractorBitMap", SqlDbType.Int).Value = managedProperty.entityExtractorBitMap;
			sqlCommand.Parameters.Add("@IndexOptions", SqlDbType.Int).Value = managedProperty.indexOptions;
			SqlConfig.ExecuteNonQuery(sqlCommand);
		}
		if (managedProperty.refinable)
		{
			using SqlCommand sqlCommand2 = new SqlCommand("dbo.proc_MSS_SetManagedPropertyRefinerConfig");
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			sqlCommand2.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
			sqlCommand2.Parameters.Add("@RefinerType", SqlDbType.Int).Value = (int)managedProperty.RefinerConfiguration.Type;
			sqlCommand2.Parameters.Add("@RefinerAnchoring", SqlDbType.Int).Value = (int)managedProperty.RefinerConfiguration.Anchoring;
			sqlCommand2.Parameters.Add("@RefinerCutoffMaxBuckets", SqlDbType.Int).Value = managedProperty.RefinerConfiguration.CutoffMaxBuckets;
			sqlCommand2.Parameters.Add("@RefinerDivisor", SqlDbType.Int).Value = managedProperty.RefinerConfiguration.Divisor;
			sqlCommand2.Parameters.Add("@RefinerIntervals", SqlDbType.Int).Value = managedProperty.RefinerConfiguration.Intervals;
			sqlCommand2.Parameters.Add("@RefinerResolution", SqlDbType.Int).Value = managedProperty.RefinerConfiguration.Resolution;
			SqlConfig.ExecuteNonQuery(sqlCommand2);
		}
		using (SqlCommand sqlCommand3 = new SqlCommand("dbo.proc_MSS_SetManagedPropertyHasMultipleValues"))
		{
			sqlCommand3.CommandType = CommandType.StoredProcedure;
			sqlCommand3.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
			sqlCommand3.Parameters.Add("@HasMultipleValues", SqlDbType.Bit).Value = managedProperty.HasMultipleValues;
			sqlCommand3.Parameters.Add("@OverrideHasMultipleValues", SqlDbType.Bit).Value = managedProperty.OverrideValueOfHasMultipleValues;
			SqlConfig.ExecuteNonQuery(sqlCommand3);
		}
		using (SqlCommand sqlCommand4 = new SqlCommand("dbo.proc_MSS_SetManagedPropertyNameNormalized"))
		{
			sqlCommand4.CommandType = CommandType.StoredProcedure;
			sqlCommand4.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
			sqlCommand4.Parameters.Add("@NameNormalized", SqlDbType.Bit).Value = managedProperty.NameNormalized;
			SqlConfig.ExecuteNonQuery(sqlCommand4);
		}
		using (SqlCommand sqlCommand5 = new SqlCommand("dbo.proc_MSS_SetManagedPropertyIncludeInAlertSignature"))
		{
			sqlCommand5.CommandType = CommandType.StoredProcedure;
			sqlCommand5.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
			sqlCommand5.Parameters.Add("@IncludeInAlertSignature", SqlDbType.Bit).Value = managedProperty.IncludeInAlertSignature;
			SqlConfig.ExecuteNonQuery(sqlCommand5);
		}
		using (SqlCommand sqlCommand6 = new SqlCommand("dbo.proc_MSS_SetManagedPropertySafeForAnonymous"))
		{
			sqlCommand6.CommandType = CommandType.StoredProcedure;
			sqlCommand6.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
			sqlCommand6.Parameters.Add("@SafeForAnonymous", SqlDbType.Bit).Value = managedProperty.SafeForAnonymous;
			SqlConfig.ExecuteNonQuery(sqlCommand6);
		}
		using (SqlCommand sqlCommand7 = new SqlCommand("dbo.proc_MSS_SetManagedPropertyLanguageNeutralWBExpandSegments"))
		{
			sqlCommand7.CommandType = CommandType.StoredProcedure;
			sqlCommand7.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
			sqlCommand7.Parameters.Add("@ExpandSegments", SqlDbType.Bit).Value = managedProperty.ExpandSegments;
			sqlCommand7.Parameters.Add("@LanguageNeutralWordBreaker", SqlDbType.Bit).Value = managedProperty.LanguageNeutralWordBreaker;
			SqlConfig.ExecuteNonQuery(sqlCommand7);
		}
		using SqlCommand sqlCommand8 = new SqlCommand("dbo.proc_MSS_SetSchemaMapped");
		sqlCommand8.CommandType = CommandType.StoredProcedure;
		sqlCommand8.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
		sqlCommand8.Parameters.Add("@Mapped", SqlDbType.Bit).Value = managedProperty.UseAAMMapping;
		SqlConfig.ExecuteNonQuery(sqlCommand8);
	}

	public void UpdateManagedPropertyOverride(ManagedProperty managedProperty)
	{
		WrapAction("UpdateManagedpropertyOverride", delegate
		{
			PrivateUpdateManagedPropertyOverride(managedProperty);
		});
	}

	private void PrivateUpdateManagedPropertyOverride(ManagedProperty managedProperty)
	{
		int schemaIdForWrite = managedProperty.Schema.GetSchemaIdForWrite();
		string cmdText = "\r\n                IF (EXISTS(SELECT * FROM dbo.MSSManagedPropOverrides WHERE PID = @PID AND SchemaId = @SchemaId))\r\n                    BEGIN\r\n                        exec dbo.proc_MSS_UpdateManagedPropertyOverride @PID, @SchemaId, @Normalization, @AliasesOverridden, @MappingsOverridden, @EntityExtractorBitMapMask, @EntityExtractorBitMap, @ExtraProperties;\r\n                    END\r\n                ELSE\r\n                    BEGIN\r\n                        exec dbo.proc_MSS_AddManagedPropertyOverride @PID, @SchemaId, @Normalization, @AliasesOverridden, @MappingsOverridden, @EntityExtractorBitMapMask, @EntityExtractorBitMap, @ExtraProperties;\r\n                    END";
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.PID;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaIdForWrite;
		sqlCommand.Parameters.Add("@ExtraProperties", SqlDbType.NVarChar).Value = ((object)managedProperty.extraProperties) ?? ((object)DBNull.Value);
		sqlCommand.Parameters.Add("@Normalization", SqlDbType.Bit).Value = managedProperty.tokenNormalization;
		sqlCommand.Parameters.Add("@AliasesOverridden", SqlDbType.Bit).Value = managedProperty.aliasesOverridden;
		sqlCommand.Parameters.Add("@MappingsOverridden", SqlDbType.Bit).Value = managedProperty.mappingsOverridden;
		sqlCommand.Parameters.Add("@EntityExtractorBitMapMask", SqlDbType.Int).Value = managedProperty.entityExtractorBitMapMask;
		sqlCommand.Parameters.Add("@EntityExtractorBitMap", SqlDbType.Int).Value = managedProperty.entityExtractorBitMap;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public Dictionary<string, Category> GetCategories(Schema schema)
	{
		return WrapFunction("GetCategories", () => PrivateGetCategories(schema));
	}

	private Dictionary<string, Category> PrivateGetCategories(Schema schema)
	{
		Dictionary<string, Category> dictionary = new Dictionary<string, Category>(StringComparer.OrdinalIgnoreCase);
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetCrawledPropertyCategories");
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schema.GetSchemaIdForRead();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		try
		{
			while (dataReader.Read())
			{
				string key = (string)dataReader["CategoryName"];
				if (dictionary.ContainsKey(key))
				{
					Category category = dictionary[key];
					category.AddPropset((Guid)dataReader["Propset"]);
				}
				else
				{
					Category category2 = CreateCategoryFromRow(schema, dataReader);
					dictionary.Add(category2.name, category2);
				}
			}
			return dictionary;
		}
		finally
		{
			dataReader.Close();
		}
	}

	public Dictionary<Guid, Category> GetPropsets(Schema schema)
	{
		return WrapFunction("GetPropsets", () => PrivateGetPropsets(schema));
	}

	private Dictionary<Guid, Category> PrivateGetPropsets(Schema schema)
	{
		Dictionary<Guid, Category> dictionary = new Dictionary<Guid, Category>();
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetCrawledPropertyCategories");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		try
		{
			while (dataReader.Read())
			{
				Guid key = (Guid)dataReader["Propset"];
				dictionary[key] = CreateCategoryFromRow(schema, dataReader);
			}
			return dictionary;
		}
		finally
		{
			dataReader.Close();
		}
	}

	public void AddCategory(string name, Guid propset)
	{
		WrapAction("AddCategory", delegate
		{
			PrivateAddCategory(name, propset);
		});
	}

	private void PrivateAddCategory(string name, Guid propset)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddCrawledPropertyCategoryFromOM");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@CategoryName", SqlDbType.NVarChar).Value = name;
		sqlCommand.Parameters.Add("@Propset", SqlDbType.UniqueIdentifier).Value = propset;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public void DropCategory(Category category)
	{
		WrapAction("DropCategory", delegate
		{
			PrivateDropCategory(category);
		});
	}

	private void PrivateDropCategory(Category category)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteCrawledCategoryByName");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlParameter sqlParameter = sqlCommand.Parameters.Add("RETURN_VALUE", SqlDbType.Int);
		sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = category.name;
		sqlParameter.Direction = ParameterDirection.ReturnValue;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public void UpdateCategory(Category category)
	{
		WrapAction("UpdateCategory", delegate
		{
			PrivateUpdateCategory(category);
		});
	}

	private void PrivateUpdateCategory(Category category)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetCrawledCategoryPropertiesAllOM");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@ReturnValue", SqlDbType.Int);
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = category.name;
		sqlCommand.Parameters.Add("@NewName", SqlDbType.NVarChar).Value = category.newName;
		sqlCommand.Parameters.Add("@DiscoverNewProperties", SqlDbType.Bit).Value = category.discoverNewProperties;
		sqlCommand.Parameters.Add("@MapToContents", SqlDbType.Bit).Value = category.mapToContents;
		sqlCommand.Parameters.Add("@FullTextQueriable", SqlDbType.Bit).Value = category.fullTextQueriable;
		sqlCommand.Parameters.Add("@Retrievable", SqlDbType.Bit).Value = category.retrievable;
		sqlCommand.Parameters.Add("@Scoped", SqlDbType.Bit).Value = category.scoped;
		sqlCommand.Parameters.Add("@Queryable", SqlDbType.Bit).Value = category.queryable;
		sqlCommand.Parameters.Add("@MultipleValues", SqlDbType.Bit).Value = category.multipleValues;
		sqlCommand.Parameters.Add("@MatchExistingManagedProperty", SqlDbType.Bit).Value = category.matchExistingManagedProperty;
		if (string.IsNullOrEmpty(category.matchIgnorePrefix))
		{
			sqlCommand.Parameters.Add("@MatchIgnorePrefix", SqlDbType.NVarChar).Value = "";
		}
		else
		{
			sqlCommand.Parameters.Add("@MatchIgnorePrefix", SqlDbType.NVarChar).Value = category.matchIgnorePrefix;
		}
		if (string.IsNullOrEmpty(category.matchIgnoreSuffix))
		{
			sqlCommand.Parameters.Add("@MatchIgnoreSuffix", SqlDbType.NVarChar).Value = "";
		}
		else
		{
			sqlCommand.Parameters.Add("@MatchIgnoreSuffix", SqlDbType.NVarChar).Value = category.matchIgnoreSuffix;
		}
		sqlCommand.Parameters.Add("@MaxIndexedStringLength", SqlDbType.Int).Value = category.maxIndexedStringLength;
		sqlCommand.Parameters.Add("@MaxNonIndexedStringLength", SqlDbType.Int).Value = category.maxNonIndexedStringLength;
		SqlConfig.ExecuteNonQuery(sqlCommand);
		int num = (int)sqlCommand.Parameters["@ReturnValue"].Value;
		if (num == 1)
		{
			throw new CouldNotModifySchemaException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.Category_UpdateUnknownError), new object[2] { category.newName, num }));
		}
	}

	public int GetCrawledPropertyCount(List<Guid> propsets, Schema schema)
	{
		return WrapFunction("GetCrawledPropertyCount", () => PrivateGetCrawledPropertyCount(propsets, schema));
	}

	private int PrivateGetCrawledPropertyCount(List<Guid> propsets, Schema schema)
	{
		bool shouldDoAccessFiltering = ShouldDoAccessFiltering;
		if (shouldDoAccessFiltering && schema.IsTenantWithoutModifications)
		{
			return 0;
		}
		int num = 0;
		SqlCommand sqlCommand = new SqlCommand(shouldDoAccessFiltering ? "dbo.proc_MSS_GetCrawledPropertyCountWithAccessControl" : "dbo.proc_MSS_GetCrawledPropertyCount");
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schema.GetSchemaIdForRead();
		sqlCommand.Parameters.Add("@Propset", SqlDbType.UniqueIdentifier);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		foreach (Guid propset in propsets)
		{
			sqlCommand.Parameters["@Propset"].Value = propset;
			using IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
			if (dataReader.Read())
			{
				int @int = dataReader.GetInt32(0);
				num += @int;
			}
		}
		return num;
	}

	public IEnumerable QueryCrawledProperties(Schema schema, string categoryName, string filter, int cMaxProps, Guid lastPropset, string lastPropertyName, bool forward)
	{
		return WrapFunction("QueryCrawledProperties", () => PrivateQueryCrawledProperties(schema, categoryName, filter, cMaxProps, lastPropset, lastPropertyName, forward));
	}

	private IEnumerable PrivateQueryCrawledProperties(Schema schema, string categoryName, string filter, int cMaxProps, Guid lastPropset, string lastPropertyName, bool forward)
	{
		bool shouldDoAccessFiltering = ShouldDoAccessFiltering;
		bool flag = shouldDoAccessFiltering && schema.IsTenantWithoutModifications;
		string cmdText;
		if (!flag)
		{
			cmdText = ((!shouldDoAccessFiltering) ? "dbo.proc_MSS_GetCrawledPropertiesForOM" : "dbo.proc_MSS_GetCrawledPropertiesForOMWithAccessControl");
		}
		else
		{
			if (!SqlConfig.HasStoredProcedure("proc_MSS_GetOOTBCrawledPropertiesForOM"))
			{
				return new List<CrawledProperty>();
			}
			cmdText = "dbo.proc_MSS_GetOOTBCrawledPropertiesForOM";
		}
		SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlCommand sqlCommand2 = sqlCommand;
		if (!flag)
		{
			sqlCommand2.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schema.GetSchemaIdForRead();
		}
		sqlCommand2.Parameters.Add("@CategoryName", SqlDbType.NVarChar).Value = categoryName;
		if (string.IsNullOrEmpty(filter))
		{
			sqlCommand2.Parameters.Add("@Filter", SqlDbType.NVarChar).Value = "%%";
		}
		else
		{
			string text = "%";
			if (filter.EndsWith(text) || filter.StartsWith(text))
			{
				sqlCommand2.Parameters.Add("@Filter", SqlDbType.NVarChar).Value = SearchAdminUtils.GetSanitizedStringForSql(filter);
			}
			else
			{
				string value = text + SearchAdminUtils.GetSanitizedStringForSql(filter) + text;
				sqlCommand2.Parameters.Add("@Filter", SqlDbType.NVarChar).Value = value;
			}
		}
		int num = cMaxProps;
		if (schema.GetSchemaIdForRead() > 0)
		{
			num = ((!schema.IsSiteCollection) ? (num * 2) : (num * 3));
		}
		sqlCommand2.Parameters.Add("@MaxProps", SqlDbType.Int).Value = num;
		sqlCommand2.Parameters.Add("@LastPropset", SqlDbType.UniqueIdentifier).Value = lastPropset;
		if (string.IsNullOrEmpty(lastPropertyName))
		{
			sqlCommand2.Parameters.Add("@LastPropertyName", SqlDbType.NVarChar).Value = string.Empty;
		}
		else
		{
			sqlCommand2.Parameters.Add("@LastPropertyName", SqlDbType.NVarChar).Value = lastPropertyName;
		}
		sqlCommand2.Parameters.Add("@ForwardDirection", SqlDbType.Bit).Value = forward;
		List<CrawledProperty> list = new List<CrawledProperty>();
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand2);
		try
		{
			CrawledProperty crawledProperty = null;
			while (dataReader.Read() && list.Count < cMaxProps)
			{
				CrawledProperty crawledProperty2 = CreateCrawledPropertyFromRow(schema, dataReader);
				if (crawledProperty == null)
				{
					crawledProperty = crawledProperty2;
				}
				else if (crawledProperty.Name.Equals(crawledProperty2.Name) && crawledProperty.Propset.Equals(crawledProperty2.Propset))
				{
					if (crawledProperty.SchemaId < crawledProperty2.SchemaId)
					{
						crawledProperty = crawledProperty2;
					}
				}
				else
				{
					list.Add(crawledProperty);
					crawledProperty = crawledProperty2;
				}
			}
			if (crawledProperty != null && list.Count < cMaxProps)
			{
				list.Add(crawledProperty);
			}
		}
		finally
		{
			dataReader.Close();
		}
		return list;
	}

	public IEnumerable<CrawledProperty> GetAllCrawledProperties(Schema schema, string categoryName)
	{
		return WrapFunction("GetAllCrawledProperties", () => PrivateGetAllCrawledProperties(schema, categoryName));
	}

	private IEnumerable<CrawledProperty> PrivateGetAllCrawledProperties(Schema schema, string categoryName)
	{
		bool shouldDoAccessFiltering = ShouldDoAccessFiltering;
		bool flag = shouldDoAccessFiltering && schema.IsTenantWithoutModifications;
		string cmdText;
		if (!flag)
		{
			cmdText = ((!shouldDoAccessFiltering) ? "dbo.proc_MSS_GetCrawledPropertiesAllForCategory" : "dbo.proc_MSS_GetCrawledPropertiesAllForCategoryWithAccessControl");
		}
		else
		{
			if (!SqlConfig.HasStoredProcedure("proc_MSS_GetOOTBCrawledPropertiesAllForCategory"))
			{
				return new List<CrawledProperty>();
			}
			cmdText = "dbo.proc_MSS_GetOOTBCrawledPropertiesAllForCategory";
		}
		SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlCommand sqlCommand2 = sqlCommand;
		sqlCommand2.Parameters.Add("@CategoryName", SqlDbType.NVarChar).Value = categoryName;
		if (!flag)
		{
			sqlCommand2.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schema.GetSchemaIdForRead();
		}
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand2);
		List<CrawledProperty> list = new List<CrawledProperty>();
		try
		{
			while (dataReader.Read())
			{
				CrawledProperty item = CreateCrawledPropertyFromRow(schema, dataReader);
				list.Add(item);
			}
			return list;
		}
		finally
		{
			dataReader.Close();
		}
	}

	public IEnumerable<CrawledProperty> GetLocallyReferencedGlobalCrawledProperties(Schema schema)
	{
		return WrapFunction("GetLocallyReferencedGlobalCrawledProperties", () => PrivateGetLocallyReferencedGlobalCrawledProperties(schema));
	}

	private IEnumerable<CrawledProperty> PrivateGetLocallyReferencedGlobalCrawledProperties(Schema schema)
	{
		List<CrawledProperty> list = new List<CrawledProperty>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetLocallyReferencedGlobalCrawledProperties");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		try
		{
			while (dataReader.Read())
			{
				CrawledProperty item = CreateCrawledPropertyFromRow(schema, dataReader);
				list.Add(item);
			}
			return list;
		}
		finally
		{
			dataReader.Close();
		}
	}

	public IEnumerable GetUnmappedCrawledProperties(Schema schema, string categoryName)
	{
		return WrapFunction("GetUnmappedCrawledProperties", () => PrivateGetUnmappedCrawledProperties(schema, categoryName));
	}

	private IEnumerable PrivateGetUnmappedCrawledProperties(Schema schema, string categoryName)
	{
		if (schema.IsTenantWithoutModifications)
		{
			return new List<CrawledProperty>();
		}
		SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetCrawledPropertiesUnmappedForCategory");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		SqlCommand sqlCommand2 = sqlCommand;
		sqlCommand2.Parameters.Add("@CategoryName", SqlDbType.NVarChar).Value = categoryName;
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand2);
		List<CrawledProperty> list = new List<CrawledProperty>();
		try
		{
			while (dataReader.Read())
			{
				CrawledProperty item = CreateCrawledPropertyFromRow(schema, dataReader);
				list.Add(item);
			}
			return list;
		}
		finally
		{
			dataReader.Close();
		}
	}

	public void DeleteUnmappedCrawledProperties(Category category)
	{
		WrapAction("DeleteUnmappedCrawledProperties", delegate
		{
			PrivateDeleteUnmappedCrawledProperties(category);
		});
	}

	private void PrivateDeleteUnmappedCrawledProperties(Category category)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteCrawledPropertiesUnmappedForCategory");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@CategoryName", SqlDbType.NVarChar).Value = category.name;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = category.Parent.GetSchemaIdForWrite();
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public CrawledProperty GetCrawledProperty(Schema schema, Guid propset, string name)
	{
		return WrapFunction("GetCrawledProperty", () => PrivateGetCrawledProperty(schema, propset, name));
	}

	private CrawledProperty PrivateGetCrawledProperty(Schema schema, Guid propset, string name)
	{
		bool shouldDoAccessFiltering = ShouldDoAccessFiltering;
		bool flag = shouldDoAccessFiltering && schema.IsTenantWithoutModifications;
		string cmdText;
		if (!flag)
		{
			cmdText = ((!shouldDoAccessFiltering) ? "dbo.proc_MSS_GetCrawledProperty" : "dbo.proc_MSS_GetCrawledPropertyWithAccessControl");
		}
		else
		{
			if (!SqlConfig.HasStoredProcedure("proc_MSS_GetOOTBCrawledProperty"))
			{
				throw new ObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
				{
					StringResourceManager.GetString(LocStringId.CrawledProperty_Name),
					name
				}));
			}
			cmdText = "dbo.proc_MSS_GetOOTBCrawledProperty";
		}
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@Propset", SqlDbType.UniqueIdentifier).Value = propset;
		sqlCommand.Parameters.Add("@PropertyName", SqlDbType.NVarChar).Value = name;
		if (!flag)
		{
			sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schema.GetSchemaIdForRead();
		}
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		try
		{
			if (dataReader.Read())
			{
				return CreateCrawledPropertyFromRow(schema, dataReader);
			}
			throw new ObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.CrawledProperty_Name),
				name
			}));
		}
		finally
		{
			dataReader.Close();
		}
	}

	public void AddCrawledProperty(CrawledProperty crawledProperty)
	{
		WrapAction("AddCrawledProperty", delegate
		{
			PrivateAddCrawledProperty(crawledProperty);
		});
	}

	private void PrivateAddCrawledProperty(CrawledProperty crawledProperty)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddCrawledProperty");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@Propset", SqlDbType.UniqueIdentifier).Value = crawledProperty.propset;
		sqlCommand.Parameters.Add("@PropertyName", SqlDbType.NVarChar).Value = crawledProperty.name;
		sqlCommand.Parameters.Add("@PropertyNameIsEnum", SqlDbType.Bit).Value = crawledProperty.isNameEnum;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = crawledProperty.Parent.GetSchemaIdForWrite();
		sqlCommand.Parameters.Add("@IsMappedToContent", SqlDbType.Bit).Value = crawledProperty.isMappedToContents;
		sqlCommand.Parameters.Add("@URI", SqlDbType.NVarChar).Value = "";
		sqlCommand.Parameters.Add("@CrawledPropertyId", SqlDbType.Int);
		sqlCommand.Parameters["@CrawledPropertyId"].Direction = ParameterDirection.Output;
		SqlConfig.ExecuteNonQuery(sqlCommand);
		crawledProperty.crawledPropertyId = (int)sqlCommand.Parameters["@CrawledPropertyId"].Value;
	}

	public void UpdateCrawledProperty(CrawledProperty crawledProperty)
	{
		WrapAction("UpdateCrawledProperty", delegate
		{
			PrivateUpdateCrawledProperty(crawledProperty);
		});
	}

	private void PrivateUpdateCrawledProperty(CrawledProperty crawledProperty)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetCrawledPropertyMapToContent");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@crawledPropId", SqlDbType.Int).Value = crawledProperty.crawledPropertyId;
		sqlCommand.Parameters.Add("@IsMappedToContent", SqlDbType.Bit).Value = crawledProperty.isMappedToContents;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public void SetHasMultipleValues(ManagedProperty managedProperty, bool hasMultipleValues)
	{
		WrapAction("SetHasMultipleValues", delegate
		{
			PrivateSetHasMultipleValues(managedProperty, hasMultipleValues);
		});
	}

	private void PrivateSetHasMultipleValues(ManagedProperty managedProperty, bool hasMultipleValues)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetManagedPropertyHasMultipleValues");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
		sqlCommand.Parameters.Add("@HasMultipleValues", SqlDbType.Bit).Value = hasMultipleValues;
		sqlCommand.Parameters.Add("@OverrideHasMultipleValues", SqlDbType.Bit).Value = managedProperty.overrideHasMultipleValues;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public List<ManagedProperty> GetMappingsForCrawledProperty(Schema schema, CrawledProperty crawledProperty)
	{
		return WrapFunction("GetMappingsForCrawledProperty", () => PrivateGetMappingsForCrawledProperty(schema, crawledProperty));
	}

	private List<ManagedProperty> PrivateGetMappingsForCrawledProperty(Schema schema, CrawledProperty crawledProperty)
	{
		if (!SupportSchemaCustomizationsInNestedSchemas)
		{
			return PrivateGetMappingsForCrawledPropertyBackCompat(schema, crawledProperty);
		}
		List<int> list = new List<int>();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetMappingsForCrawledPropertyInSchemaAndParents"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@CrawledPropertyId", SqlDbType.Int).Value = crawledProperty.crawledPropertyId;
			sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schema.GetSchemaIdForRead();
			PopulateCollectionFromQuery(list, sqlCommand);
		}
		List<ManagedProperty> list2 = new List<ManagedProperty>();
		foreach (int item in list)
		{
			List<CrawledProperty> source = PrivateGetMappedCrawledProperties(item, schema, 100);
			if (source.Any((CrawledProperty property) => property.crawledPropertyId == crawledProperty.crawledPropertyId) && schema.AllManagedProperties.Contains(item))
			{
				list2.Add(schema.AllManagedProperties[item]);
			}
		}
		return list2;
	}

	private List<ManagedProperty> PrivateGetMappingsForCrawledPropertyBackCompat(Schema schema, CrawledProperty crawledProperty)
	{
		bool shouldDoAccessFiltering = ShouldDoAccessFiltering;
		if (shouldDoAccessFiltering && schema.IsTenantWithoutModifications)
		{
			return new List<ManagedProperty>();
		}
		List<ManagedProperty> list = new List<ManagedProperty>();
		SqlCommand sqlCommand = new SqlCommand(shouldDoAccessFiltering ? "dbo.proc_MSS_GetMappingsForCrawledPropertyWithAccessControl" : "dbo.proc_MSS_GetMappingsForCrawledProperty");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@CrawledPropertyId", SqlDbType.Int).Value = crawledProperty.crawledPropertyId;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schema.GetSchemaIdForRead();
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		try
		{
			while (dataReader.Read())
			{
				string name = (string)dataReader["FriendlyName"];
				if (schema.AllManagedProperties.Contains(name))
				{
					ManagedProperty managedProperty = schema.AllManagedProperties[(string)dataReader["FriendlyName"]];
					if (managedProperty != null)
					{
						list.Add(managedProperty);
					}
				}
			}
			return list;
		}
		finally
		{
			dataReader.Close();
		}
	}

	public List<CrawledProperty> GetMappedCrawledProperties(ManagedProperty managedProperty, int resultsCount)
	{
		return WrapFunction("GetMappedCrawledProperties", () => PrivateGetMappedCrawledProperties(managedProperty, resultsCount));
	}

	private List<CrawledProperty> PrivateGetMappedCrawledProperties(ManagedProperty managedProperty, int resultsCount)
	{
		return PrivateGetMappedCrawledProperties(managedProperty.pid, managedProperty.Schema, resultsCount);
	}

	private List<CrawledProperty> PrivateGetMappedCrawledProperties(int pid, Schema schema, int resultsCount)
	{
		bool shouldDoAccessFiltering = ShouldDoAccessFiltering;
		bool flag = shouldDoAccessFiltering && schema.IsTenantWithoutModifications;
		List<CrawledProperty> list = new List<CrawledProperty>();
		string cmdText;
		if (!flag)
		{
			cmdText = ((!shouldDoAccessFiltering) ? "dbo.proc_MSS_GetMappedCrawledProperties" : "dbo.proc_MSS_GetMappedCrawledPropertiesWithAccessControl");
		}
		else
		{
			if (!SqlConfig.HasStoredProcedure("proc_MSS_GetMappedOOTBCrawledProperties"))
			{
				return new List<CrawledProperty>();
			}
			cmdText = "dbo.proc_MSS_GetMappedOOTBCrawledProperties";
		}
		using SqlCommand sqlCommand = new SqlCommand(cmdText);
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@pid", SqlDbType.Int).Value = pid;
		if (!flag)
		{
			sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schema.GetSchemaIdForRead();
		}
		sqlCommand.Parameters.Add("@resultsCount", SqlDbType.Int).Value = resultsCount;
		using IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		while (dataReader.Read())
		{
			CrawledProperty item = CreateCrawledPropertyFromRow(schema, dataReader);
			list.Add(item);
		}
		return list;
	}

	public MappingCollection GetMappings(ManagedProperty managedProperty)
	{
		return WrapFunction("GetMappings", () => PrivateGetMappings(managedProperty));
	}

	private MappingCollection PrivateGetMappings(ManagedProperty managedProperty)
	{
		MappingCollection mappingCollection = new MappingCollection();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetMappingsForManagedProperty"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@pid", SqlDbType.Int).Value = managedProperty.pid;
			sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = managedProperty.Schema.GetSchemaIdForRead();
			IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
			try
			{
				while (dataReader.Read())
				{
					mappingCollection.Add(new Mapping
					{
						CrawledPropset = (Guid)dataReader["Propset"],
						CrawledPropertyName = (string)dataReader["PropertyName"],
						ManagedPid = managedProperty.pid,
						SchemaId = (int)dataReader["SchemaId"],
						MappingOrder = (int)dataReader["MappingOrder"]
					});
				}
			}
			finally
			{
				dataReader.Close();
			}
		}
		mappingCollection.parent = managedProperty;
		return mappingCollection;
	}

	public List<Mapping> GetMappings(int schemaId)
	{
		return WrapFunction("GetMappings", () => PrivateGetMappings(schemaId));
	}

	private List<Mapping> PrivateGetMappings(int schemaId)
	{
		if (!SupportSchemaCustomizationsInNestedSchemas)
		{
			return PrivateGetMappingsBackCompat(schemaId);
		}
		Dictionary<int, MappingsInSchema> dictionary = new Dictionary<int, MappingsInSchema>();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetPropertyMappingsForSchemaAndParents"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
			using IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
			while (dataReader.Read())
			{
				int num = (int)dataReader["PID"];
				int num2 = (int)dataReader["SchemaId"];
				Mapping mapping = null;
				if (dataReader["PropertyName"] != DBNull.Value)
				{
					Mapping mapping2 = new Mapping();
					mapping2.CrawledPropset = (Guid)dataReader["Propset"];
					mapping2.CrawledPropertyName = (string)dataReader["PropertyName"];
					mapping2.ManagedPid = num;
					mapping2.SchemaId = num2;
					mapping2.MappingOrder = (int)dataReader["MappingOrder"];
					mapping = mapping2;
				}
				if (!dictionary.TryGetValue(num, out var value) || value.SchemaId < num2)
				{
					value = (dictionary[num] = new MappingsInSchema
					{
						Mappings = new List<Mapping>(),
						SchemaId = num2
					});
				}
				if (mapping != null)
				{
					value.Mappings.Add(mapping);
				}
			}
		}
		return dictionary.SelectMany((KeyValuePair<int, MappingsInSchema> keyValuePair) => keyValuePair.Value.Mappings).ToList();
	}

	private List<Mapping> PrivateGetMappingsBackCompat(int schemaId)
	{
		List<Mapping> list = new List<Mapping>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetPropertyMappings");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		try
		{
			while (dataReader.Read())
			{
				list.Add(new Mapping
				{
					CrawledPropset = (Guid)dataReader["Propset"],
					CrawledPropertyName = (string)dataReader["PropertyName"],
					ManagedPid = (int)dataReader["PID"],
					SchemaId = (int)dataReader["SchemaId"],
					MappingOrder = (int)dataReader["MappingOrder"]
				});
			}
			return list;
		}
		finally
		{
			dataReader.Close();
		}
	}

	public void SetMappingsPending(ManagedProperty managedProperty, MappingCollection mappings, int schemaId)
	{
		WrapAction("SetMappingsPending", delegate
		{
			PrivateSetMappingsPending(managedProperty, mappings, schemaId);
		});
	}

	private void PrivateSetMappingsPending(ManagedProperty managedProperty, MappingCollection mappings, int schemaId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddMappingToPendingTable");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int);
		sqlCommand.Parameters.Add("@CrawledPropset", SqlDbType.UniqueIdentifier);
		sqlCommand.Parameters.Add("@CrawledPropertyName", SqlDbType.NVarChar);
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int);
		foreach (Mapping mapping in mappings)
		{
			if (managedProperty.pid != mapping.ManagedPid)
			{
				throw new InvalidMappingException(StringResourceManager.GetString(LocStringId.MismatchedMappingMessage));
			}
			sqlCommand.Parameters["@PID"].Value = mapping.ManagedPid;
			sqlCommand.Parameters["@CrawledPropset"].Value = mapping.CrawledPropset;
			sqlCommand.Parameters["@CrawledPropertyName"].Value = mapping.CrawledPropertyName;
			sqlCommand.Parameters["@SchemaId"].Value = schemaId;
			SqlConfig.ExecuteNonQuery(sqlCommand);
		}
	}

	public void SetMappingsCommit(ManagedProperty managedProperty, int schemaId)
	{
		WrapAction("SetMappingsCommit", delegate
		{
			PrivateSetMappingsCommit(managedProperty, schemaId);
		});
	}

	private void PrivateSetMappingsCommit(ManagedProperty managedProperty, int schemaId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_SetPendingMappings");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public void DeleteAllPendingMappingsForManagedProperty(ManagedProperty managedProperty, int schemaId)
	{
		WrapAction("DeleteAllPendingMappingsForManagedProperty", delegate
		{
			PrivateDeleteAllPendingMappingsForManagedProperty(managedProperty, schemaId);
		});
	}

	private void PrivateDeleteAllPendingMappingsForManagedProperty(ManagedProperty managedProperty, int schemaId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeletePropertyMappingsPendingForManagedProperty");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public void DeleteAllMappingsForManagedProperty(ManagedProperty managedProperty, int schemaId)
	{
		WrapAction("DeleteAllMappingsForManagedProperty", delegate
		{
			PrivateDeleteAllMappingsForManagedProperty(managedProperty, schemaId);
		});
	}

	private void PrivateDeleteAllMappingsForManagedProperty(ManagedProperty managedProperty, int schemaId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeletePropertyMappingsForManagedProperty");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = managedProperty.pid;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public void AddAlias(int pid, string aliasName, int schemaId)
	{
		WrapAction("AddAlias", delegate
		{
			PrivateAddAlias(pid, aliasName, schemaId);
		});
	}

	private void PrivateAddAlias(int pid, string aliasName, int schemaId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_AddManagedPropertyAlias");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = pid;
		sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar).Value = aliasName;
		bool flag = true;
		sqlCommand.Parameters.Add("@UpdateManagedProperty", SqlDbType.Bit).Value = flag;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public void DeleteAlias(int pid, string aliasName, int schemaId)
	{
		WrapAction("DeleteAlias", delegate
		{
			PrivateDeleteAlias(pid, aliasName, schemaId);
		});
	}

	private void PrivateDeleteAlias(int pid, string aliasName, int schemaId)
	{
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_DeleteManagedPropertyAlias");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = pid;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		sqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = aliasName;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	public string[] GetAliases(int pid, int schemaId)
	{
		return WrapFunction("GetAliases", () => PrivateGetAliases(pid, schemaId));
	}

	private string[] PrivateGetAliases(int pid, int schemaId)
	{
		List<string> list = new List<string>();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetManagedPropertyAliasesByPid"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@pid", SqlDbType.Int).Value = pid;
			sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
			PopulateCollectionFromQuery(list, sqlCommand);
		}
		return list.ToArray();
	}

	public List<ManagedPropertyAlias> GetAllAliases(int schemaId)
	{
		return WrapFunction("GetAllAliases", () => PrivateGetAllAliases(schemaId));
	}

	private List<ManagedPropertyAlias> PrivateGetAllAliases(int schemaId)
	{
		if (!SupportSchemaCustomizationsInNestedSchemas)
		{
			return PrivateGetAllAliasesBackCompat(schemaId);
		}
		Dictionary<int, AliasesInSchema> dictionary = new Dictionary<int, AliasesInSchema>();
		using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetManagedPropertyAliasesForSchemaAndParents"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
			using IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
			while (dataReader.Read())
			{
				int key = (int)dataReader[0];
				string text = ((dataReader[1] != DBNull.Value) ? ((string)dataReader[1]) : null);
				int num = (int)dataReader[2];
				if (!dictionary.TryGetValue(key, out var value) || value.SchemaId < num)
				{
					value = (dictionary[key] = new AliasesInSchema
					{
						Aliases = new List<string>(),
						SchemaId = num
					});
				}
				if (text != null)
				{
					value.Aliases.Add(text);
				}
			}
		}
		List<ManagedPropertyAlias> list = new List<ManagedPropertyAlias>();
		foreach (KeyValuePair<int, AliasesInSchema> item in dictionary)
		{
			int pid = item.Key;
			int schema = item.Value.SchemaId;
			list.AddRange(item.Value.Aliases.Select((string alias) => new ManagedPropertyAlias
			{
				Name = alias,
				ManagedPropertyPID = pid,
				SchemaId = schema
			}));
		}
		return list;
	}

	private List<ManagedPropertyAlias> PrivateGetAllAliasesBackCompat(int schemaId)
	{
		List<ManagedPropertyAlias> list = new List<ManagedPropertyAlias>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetManagedPropertyAliases");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@LastModified", SqlDbType.DateTime).Value = new DateTime(2000, 1, 1, 1, 1, 0);
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		try
		{
			while (dataReader.Read())
			{
				list.Add(new ManagedPropertyAlias
				{
					Name = (string)dataReader[1],
					ManagedPropertyPID = (int)dataReader[0],
					SchemaId = (int)dataReader[2]
				});
			}
			return list;
		}
		finally
		{
			dataReader.Close();
		}
	}

	public List<ManagedPropertyOverride> GetOverrides()
	{
		return WrapFunction("GetOverrides", PrivateGetOverrides);
	}

	private List<ManagedPropertyOverride> PrivateGetOverrides()
	{
		List<ManagedPropertyOverride> list = new List<ManagedPropertyOverride>();
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_GetManagedPropertyOverrides");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		try
		{
			while (dataReader.Read())
			{
				ManagedPropertyOverride managedPropertyOverride = new ManagedPropertyOverride();
				managedPropertyOverride.ManagedPropertyPid = (int)dataReader["PID"];
				managedPropertyOverride.MappingsOverridden = (bool)dataReader["MappingsOverridden"];
				managedPropertyOverride.AliasesOverridden = (bool)dataReader["AliasesOverridden"];
				managedPropertyOverride.TokenNormalization = (bool)dataReader["Normalization"];
				managedPropertyOverride.EntityExtractorBitMap = (int)dataReader["EntityExtractorBitMap"];
				ManagedPropertyOverride managedPropertyOverride2 = managedPropertyOverride;
				object obj = dataReader["ExtraProperties"];
				if (obj != DBNull.Value)
				{
					managedPropertyOverride2.ExtraProperties = (string)obj;
				}
				if (dataReader["SiteCollectionId"] != DBNull.Value)
				{
					managedPropertyOverride2.SchemaId = GetSchemaIdBySiteCollectionId((Guid)dataReader["SiteCollectionId"], out var _, out var _);
				}
				else
				{
					managedPropertyOverride2.SchemaId = GetSchemaIdByTenantId((Guid)dataReader["TenantId"]);
				}
				list.Add(managedPropertyOverride2);
			}
			return list;
		}
		finally
		{
			dataReader.Close();
		}
	}

	public bool ContainsAlias(int pid, string aliasName, int schemaId)
	{
		return WrapFunction("ContainsAlias", () => PrivateContainsAlias(pid, aliasName, schemaId));
	}

	private bool PrivateContainsAlias(int pid, string aliasName, int schemaId)
	{
		bool flag = false;
		using SqlCommand sqlCommand = new SqlCommand("dbo.proc_MSS_ContainsManagedPropertyAlias");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = pid;
		sqlCommand.Parameters.Add("@Alias", SqlDbType.NVarChar).Value = aliasName;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		sqlCommand.Parameters.Add("@Found", SqlDbType.Bit);
		sqlCommand.Parameters["@Found"].Direction = ParameterDirection.Output;
		SqlConfig.ExecuteNonQuery(sqlCommand);
		return (bool)sqlCommand.Parameters["@Found"].Value;
	}

	public int AddSiteCollection(Guid siteCollectionId, Guid ownerTenantId)
	{
		return WrapFunction("AddSiteCollection", () => PrivateAddSiteCollection(siteCollectionId, ownerTenantId));
	}

	private int PrivateAddSiteCollection(Guid siteCollectionId, Guid ownerTenantId)
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_CreateSchemaForSiteCollection");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = siteCollectionId;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = ownerTenantId;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
		SqlConfig.ExecuteNonQuery(sqlCommand);
		if ((int)sqlCommand.Parameters["@RetVal"].Value != 0)
		{
			throw new CouldNotModifySchemaException(StringResourceManager.GetString(LocStringId.AddSiteCollection_Exception));
		}
		return (int)sqlCommand.Parameters["@SchemaId"].Value;
	}

	public int GetSchemaIdBySiteCollectionId(Guid siteCollectionId, out int tenantSchemaId, out Guid tenantId)
	{
		GetSchemaIdBySiteCollectionIdReturnValue getSchemaIdBySiteCollectionIdReturnValue = WrapFunction("GetSchemaIdBySiteCollectionId", () => PrivateGetSchemaIdBySiteCollectionId(siteCollectionId));
		tenantSchemaId = getSchemaIdBySiteCollectionIdReturnValue.TenantSchemaId;
		tenantId = getSchemaIdBySiteCollectionIdReturnValue.TenantId;
		return getSchemaIdBySiteCollectionIdReturnValue.ReturnValue;
	}

	private GetSchemaIdBySiteCollectionIdReturnValue PrivateGetSchemaIdBySiteCollectionId(Guid siteCollectionId)
	{
		GetSchemaIdBySiteCollectionIdReturnValue result = default(GetSchemaIdBySiteCollectionIdReturnValue);
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetSchemaIdBySiteCollection");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@SiteCollectionId", SqlDbType.UniqueIdentifier).Value = siteCollectionId;
		using IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		bool flag = dataReader.Read();
		result.TenantSchemaId = -1;
		result.TenantId = Guid.Empty;
		if (flag)
		{
			if (dataReader["OwnerSchemaId"] != DBNull.Value)
			{
				result.TenantSchemaId = (int)dataReader["OwnerSchemaId"];
			}
			if (dataReader["TenantId"] != DBNull.Value)
			{
				result.TenantId = (Guid)dataReader["TenantId"];
			}
			result.ReturnValue = (int)dataReader["SchemaId"];
			return result;
		}
		result.ReturnValue = -1;
		return result;
	}

	public int AddTenant(Guid tenantId)
	{
		return WrapFunction("AddTenant", () => PrivateAddTenant(tenantId));
	}

	private int PrivateAddTenant(Guid tenantId)
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_CreateSchemaForTenant");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
		SqlConfig.ExecuteNonQuery(sqlCommand);
		if ((int)sqlCommand.Parameters["@RetVal"].Value != 0)
		{
			throw new CouldNotModifySchemaException(StringResourceManager.GetString(LocStringId.AddTenant_Exception));
		}
		return (int)sqlCommand.Parameters["@SchemaId"].Value;
	}

	public int GetSchemaIdByTenantId(Guid tenantId)
	{
		return WrapFunction("GetSchemaIdByTenantId", () => PrivateGetSchemaIdByTenantId(tenantId));
	}

	private int PrivateGetSchemaIdByTenantId(Guid tenantId)
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetSchemaIdByTenant");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@TenantId", SqlDbType.UniqueIdentifier).Value = tenantId;
		using IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		if (dataReader.Read())
		{
			return (int)dataReader["SchemaId"];
		}
		return -1;
	}

	public HashSet<int> GetChildSchemaIds(int schemaId)
	{
		return WrapFunction("GetChildSchemaIds", () => PrivateGetChildSchemaIds(schemaId));
	}

	private HashSet<int> PrivateGetChildSchemaIds(int schemaId)
	{
		HashSet<int> hashSet = new HashSet<int>();
		using SqlCommand sqlCommand = new SqlCommand("SELECT sc.SchemaId AS ChildSchemaId FROM dbo.MSSTenant t INNER JOIN dbo.MSSSiteCollection sc ON t.TenantId = sc.TenantId WHERE t.SchemaId=@schemaId");
		sqlCommand.Parameters.AddWithValue("@schemaId", schemaId);
		using IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		while (dataReader.Read())
		{
			hashSet.Add((int)dataReader["ChildSchemaId"]);
		}
		return hashSet;
	}

	public HashSet<Guid> GetChildSiteCollectionIds(int schemaId)
	{
		return WrapFunction("GetChildSiteCollectionIds", () => PrivateGetChildSiteCollectionIds(schemaId));
	}

	private HashSet<Guid> PrivateGetChildSiteCollectionIds(int schemaId)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		using SqlCommand sqlCommand = new SqlCommand("SELECT sc.SiteCollectionId AS ChildSiteCollectionId FROM dbo.MSSTenant t INNER JOIN dbo.MSSSiteCollection sc ON t.TenantId = sc.TenantId WHERE t.SchemaId=@schemaId");
		sqlCommand.Parameters.AddWithValue("@schemaId", schemaId);
		using IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
		while (dataReader.Read())
		{
			hashSet.Add((Guid)dataReader["ChildSiteCollectionId"]);
		}
		return hashSet;
	}

	public SchemaHighLevelInfo GetSchemaHighLevelInfo()
	{
		return WrapFunction("GetSchemaHighLevelInfo", PrivateGetSchemaHighLevelInfo);
	}

	private SchemaHighLevelInfo PrivateGetSchemaHighLevelInfo()
	{
		SchemaHighLevelInfo result = default(SchemaHighLevelInfo);
		using (SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetSchemaHighLevelInfo"))
		{
			sqlCommand.CommandType = CommandType.StoredProcedure;
			using IDataReader dataReader = SqlConfig.ExecuteReader(sqlCommand);
			if (dataReader.Read())
			{
				result.lastCatChange = (DateTime)dataReader["LastCatChange"];
				result.lastCPDelete = (DateTime)dataReader["LastCPDelete"];
				result.lastCPAddsBenignModified = (DateTime)dataReader["LastCPAddsBenignModified"];
				result.lastManagedProp = (DateTime)dataReader["LastManagedProp"];
				result.lastGlobalProps = (DateTime)dataReader["LastGlobalProps"];
				result.lastManagedPropDeleted = (DateTime)dataReader["LastManagedPropDeleted"];
				result.lastForceIndexConfigUpdate = (DateTime)dataReader["LastForceIndexConfigUpdate"];
				result.forceChangeSchemaVersion = (int)dataReader["ForceChangeSchemaVersion"];
			}
			else
			{
				result.lastCatChange = DateTime.MinValue;
				result.lastCPDelete = DateTime.MinValue;
				result.lastCPAddsBenignModified = DateTime.MinValue;
				result.lastManagedProp = DateTime.MinValue;
				result.lastGlobalProps = DateTime.MinValue;
				result.lastManagedPropDeleted = DateTime.MinValue;
				result.lastForceIndexConfigUpdate = DateTime.MinValue;
				result.forceChangeSchemaVersion = 0;
			}
		}
		return result;
	}

	public void DeleteSchema(Schema schema)
	{
		WrapAction("DeleteSchema", delegate
		{
			PrivateDeleteSchema(schema);
		});
	}

	public bool GrantAccessToCrawledPropertyForTenant(int schemaId, int crawledPropertyId)
	{
		return WrapFunction("GrantAccessToCrawledPropertyForTenant", () => PrivateGrantAccessToCrawledPropertyForTenant(schemaId, crawledPropertyId));
	}

	private bool PrivateGrantAccessToCrawledPropertyForTenant(int schemaId, int crawledPropertyId)
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GrantAccessToCrawledPropertyForTenant");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@CrawledPropertyId", SqlDbType.Int).Value = crawledPropertyId;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
		SqlConfig.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@RetVal"].Value != 0;
	}

	public bool GrantAccessToManagedPropertyForTenant(int schemaId, int pid)
	{
		return WrapFunction("GrantAccessToManagedPropertyForTenant", () => PrivateGrantAccessToManagedPropertyForTenant(schemaId, pid));
	}

	private bool PrivateGrantAccessToManagedPropertyForTenant(int schemaId, int pid)
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GrantAccessToManagedPropertyForTenant");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = pid;
		sqlCommand.Parameters.Add("@SchemaId", SqlDbType.Int).Value = schemaId;
		sqlCommand.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
		SqlConfig.ExecuteNonQuery(sqlCommand);
		return (int)sqlCommand.Parameters["@RetVal"].Value != 0;
	}

	private void PrivateDeleteSchema(Schema schema)
	{
		if (schema.IsCentralAdmin)
		{
			throw new CouldNotModifySchemaException(StringResourceManager.GetString(LocStringId.CannotDeleteMasterSchema_Exception));
		}
		if (schema.IsSchemaWithoutModifications)
		{
			return;
		}
		List<int> list = new List<int>();
		if (schema.IsTenant && !schema.IsSiteCollection)
		{
			using SqlCommand sqlCommand = new SqlCommand("proc_MSS_GetSiteCollectionSchemasForTenant");
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.Parameters.Add("@TenantSchemaId", SqlDbType.Int).Value = schema.GetSchemaIdForRead();
			PopulateCollectionFromQuery(list, sqlCommand);
		}
		list.Add(schema.GetSchemaIdForRead());
		foreach (int item in list)
		{
			using SqlCommand sqlCommand2 = new SqlCommand("proc_MSS_DeleteSchema");
			sqlCommand2.CommandType = CommandType.StoredProcedure;
			sqlCommand2.Parameters.Add("@SchemaId", SqlDbType.Int).Value = item;
			sqlCommand2.Parameters.Add("@RetVal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;
			SqlConfig.ExecuteNonQuery(sqlCommand2);
			int num = (int)sqlCommand2.Parameters["@RetVal"].Value;
			if (num != 0)
			{
				throw new CouldNotModifySchemaException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.DeleteSchema_Exception), new object[1] { num }));
			}
		}
	}

	public void SetManagedPropertyInternal(int pid, bool noDelete, bool noMap, bool hidden, bool isReadOnly)
	{
		WrapAction("SetManagedPropertyInternal", delegate
		{
			PrivateSetManagedPropertyInternal(pid, noDelete, noMap, hidden, isReadOnly);
		});
	}

	private void PrivateSetManagedPropertyInternal(int pid, bool noDelete, bool noMap, bool hidden, bool isReadOnly)
	{
		using SqlCommand sqlCommand = new SqlCommand("proc_MSS_SetManagedPropertyInternalProperty");
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.Parameters.Add("@PID", SqlDbType.Int).Value = pid;
		sqlCommand.Parameters.Add("@NoDelete", SqlDbType.Bit).Value = noDelete;
		sqlCommand.Parameters.Add("@NoMap", SqlDbType.Bit).Value = noMap;
		sqlCommand.Parameters.Add("@Hidden", SqlDbType.Bit).Value = hidden;
		sqlCommand.Parameters.Add("@IsReadOnly", SqlDbType.Bit).Value = isReadOnly;
		SqlConfig.ExecuteNonQuery(sqlCommand);
	}

	private void PopulateCollectionFromQuery<T>(ICollection<T> collection, SqlCommand command)
	{
		using IDataReader dataReader = SqlConfig.ExecuteReader(command);
		while (dataReader.Read())
		{
			collection.Add((T)dataReader[0]);
		}
	}
}
