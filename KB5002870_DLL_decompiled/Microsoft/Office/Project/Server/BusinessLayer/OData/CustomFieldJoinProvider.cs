using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal class CustomFieldJoinProvider
{
	private const string AssignmentODataResID = "ODATA_RESOURCE_Assignment";

	private Dictionary<string, SqlJoinReference> columnPoolJoinReferencesCache = new Dictionary<string, SqlJoinReference>();

	private ReferencesBuilder refBuilder;

	private CultureInfo cultureInfo;

	protected CustomFieldJoinProvider(ReferencesBuilder refBuilder, CultureInfo cultureInfo)
	{
		this.refBuilder = refBuilder;
		this.cultureInfo = cultureInfo;
	}

	public static CustomFieldJoinProvider GetInstance(ReferencesBuilder refBuilder, CultureInfo cultureInfo)
	{
		return new CustomFieldJoinProvider(refBuilder, cultureInfo);
	}

	internal IEnumerable<SqlJoinReference> GetJoinsPath(SqlTableReferenceForCustomField tableRef)
	{
		CfInfo customFieldInfo = tableRef.CustomFieldInfo;
		if (customFieldInfo == null)
		{
			throw new ArgumentException("tableRef does not have the CustomFieldInfo member correctly set");
		}
		if (!customFieldInfo.IsMultiValue)
		{
			return BuildJoinReferenceForScalarCustomField(customFieldInfo);
		}
		return BuildJoinReferenceForMultiValueCustomField(customFieldInfo);
	}

	private IEnumerable<SqlJoinReference> BuildJoinReferenceForScalarCustomField(CfInfo cfInfo)
	{
		if (cfInfo.IsMultiValue)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid argument: The specified custom field is multi-value enabled: {0}", new object[1] { cfInfo.Name }));
		}
		yield return BuildJoinReferenceForColumnPool(cfInfo.ColumnPoolTableName, cfInfo.EntityTypeUid);
		if (HasPrimaryCustomField(cfInfo))
		{
			yield return BuildJoinReferenceForParentColumnPool(cfInfo.PrimaryCustomField.ColumnPoolTableName, cfInfo.PrimaryCustomField.EntityTypeUid);
		}
		if (cfInfo.LookupTableUid.HasValue)
		{
			yield return BuildJoinReferenceForLookupTableMembers(cfInfo);
			if (HasPrimaryCustomField(cfInfo))
			{
				yield return BuildJoinReferenceForLookupTableMembers(cfInfo.PrimaryCustomField);
			}
		}
	}

	private IEnumerable<SqlJoinReference> BuildJoinReferenceForMultiValueCustomField(CfInfo cfInfo)
	{
		if (!cfInfo.IsMultiValue)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid argument: The specified custom field is not multi-value enabled: {0}", new object[1] { cfInfo.Name }));
		}
		if (!cfInfo.LookupTableUid.HasValue)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid argument: The specified custom field is not using a lookup table: {0}", new object[1] { cfInfo.Name }));
		}
		yield return BuildJoinReferenceForValuesAssociationTable(cfInfo);
		yield return BuildJoinReferenceForLookupTableMembers(cfInfo);
	}

	private SqlJoinReference BuildJoinReferenceForColumnPool(string columnPoolTableName, Guid entityTypeGuid)
	{
		if (refBuilder.CustomFieldJoinColumnReference == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Custom Field Join Column is missing for entity '{0}'", new object[1] { refBuilder.EntityName }));
		}
		if (!columnPoolJoinReferencesCache.TryGetValue(columnPoolTableName, out var value))
		{
			if (!CustomFieldBelongsToEntity(refBuilder.EntityName, entityTypeGuid, cultureInfo))
			{
				return BuildJoinReferenceForParentColumnPool(columnPoolTableName, entityTypeGuid);
			}
			SqlColumnReferenceBase sqlColumnReferenceBase = refBuilder.BuildSqlColumnReference("EntityUID", columnPoolTableName, null);
			SqlConditionPart onClause = refBuilder.BuildCustomOnClause("{0} = {1}", refBuilder.CustomFieldJoinColumnReference, sqlColumnReferenceBase);
			value = refBuilder.BuildJoin(sqlColumnReferenceBase.GetAllReferencedTables().First(), JoinType.LEFT_JOIN, onClause);
			columnPoolJoinReferencesCache.Add(columnPoolTableName, value);
		}
		return value;
	}

	private SqlJoinReference BuildJoinReferenceForParentColumnPool(string columnPoolTableName, Guid entityTypeGuid)
	{
		if (!columnPoolJoinReferencesCache.TryGetValue(columnPoolTableName, out var value))
		{
			SqlColumnReferenceBase sqlColumnReferenceBase = refBuilder.BuildSqlColumnReference("EntityUID", columnPoolTableName, null);
			SqlColumnReferenceBase sqlColumnReferenceBase2;
			if (entityTypeGuid == new Guid(EntityCollection.Entities.TaskEntity.UniqueId))
			{
				sqlColumnReferenceBase2 = refBuilder.BuildSqlColumnReference("TaskUID", refBuilder.MainSqlTable);
			}
			else
			{
				if (!(entityTypeGuid == new Guid(EntityCollection.Entities.ResourceEntity.UniqueId)))
				{
					throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Unknown/Unhandled Primary Custom Field Type. Primary Custom Field Entity Type {0}", new object[1] { entityTypeGuid }));
				}
				sqlColumnReferenceBase2 = refBuilder.BuildSqlColumnReference("ResourceUID", refBuilder.MainSqlTable);
			}
			SqlConditionPart onClause = refBuilder.BuildCustomOnClause("{0} = {1}", sqlColumnReferenceBase2, sqlColumnReferenceBase);
			value = refBuilder.BuildJoin(sqlColumnReferenceBase.GetAllReferencedTables().First(), JoinType.LEFT_JOIN, onClause);
			columnPoolJoinReferencesCache.Add(columnPoolTableName, value);
		}
		return value;
	}

	private SqlJoinReference BuildJoinReferenceForLookupTableMembers(CfInfo cfInfo)
	{
		if (!cfInfo.LookupTableUid.HasValue)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "Invalid argument: The specified custom field is not using a lookup table: {0}", new object[1] { cfInfo.Name }));
		}
		SqlColumnReferenceBase sqlColumnReferenceBase = refBuilder.BuildSqlColumnReference("MemberUID", cfInfo.ValueTableName, cfInfo.ValueTableAlias);
		SqlColumnReferenceBase sqlColumnReferenceBase2 = refBuilder.BuildSqlColumnReference("LookupTableUID", cfInfo.ValueTableName, cfInfo.ValueTableAlias);
		SqlColumnReferenceBase sqlColumnReferenceBase3 = ((!cfInfo.IsMultiValue) ? refBuilder.BuildSqlColumnReference(cfInfo.ColumnPoolColumnName, cfInfo.ColumnPoolTableName, null) : refBuilder.BuildSqlColumnReference("LookupMemberUID", cfInfo.AssociationTableName, cfInfo.AssociationTableAlias));
		string conditionTemplate = string.Format(CultureInfo.InvariantCulture, "{{0}} = '{0}' AND {{1}} = {{2}}", new object[1] { cfInfo.LookupTableUid });
		SqlConditionPart onClause = refBuilder.BuildCustomOnClause(conditionTemplate, sqlColumnReferenceBase2, sqlColumnReferenceBase, sqlColumnReferenceBase3);
		return SqlJoinReference.GetInstance(sqlColumnReferenceBase.GetAllReferencedTables().First(), JoinType.LEFT_JOIN, onClause);
	}

	private SqlJoinReference BuildJoinReferenceForValuesAssociationTable(CfInfo cfInfo)
	{
		SqlColumnReferenceBase sqlColumnReferenceBase = refBuilder.BuildSqlColumnReference("CustomFieldTypeUID", cfInfo.AssociationTableName, cfInfo.AssociationTableAlias);
		SqlColumnReferenceBase sqlColumnReferenceBase2 = refBuilder.BuildSqlColumnReference("EntityUID", cfInfo.AssociationTableName, cfInfo.AssociationTableAlias);
		string conditionTemplate = string.Format(CultureInfo.InvariantCulture, "{{0}} = '{0}' AND {{1}} = {{2}}", new object[1] { cfInfo.CustomFieldUID });
		SqlConditionPart onClause = refBuilder.BuildCustomOnClause(conditionTemplate, sqlColumnReferenceBase, refBuilder.KeyColumnsReference.LastOrDefault(), sqlColumnReferenceBase2);
		return SqlJoinReference.GetInstance(sqlColumnReferenceBase2.GetAllReferencedTables().First(), JoinType.LEFT_JOIN, onClause);
	}

	public static bool HasPrimaryCustomField(CfInfo cf)
	{
		if (!cf.IsMultiValue && cf.PrimaryCustomField != null && cf.AssignmentRollDown && cf.EntityTypeUid == new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId))
		{
			return true;
		}
		return false;
	}

	public static bool CustomFieldBelongsToEntity(string entityName, Guid entityUid, CultureInfo cultureInfo)
	{
		IOdataResourceManager instance = OdataResourceManager.Instance;
		string resourceIdForString = instance.GetResourceIdForString(entityName, cultureInfo);
		if (string.Compare(resourceIdForString, "ODATA_RESOURCE_Assignment", StringComparison.OrdinalIgnoreCase) == 0 && entityUid != new Guid(EntityCollection.Entities.AssignmentEntity.UniqueId))
		{
			return false;
		}
		return true;
	}
}
