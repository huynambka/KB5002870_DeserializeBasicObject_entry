using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Project.Server.BusinessLayer.Formula;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Utility.JsGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class EngineUtil
{
	internal class EntityTypeInfo
	{
		public Entity Entity { get; set; }

		public string TableName { get; set; }

		public string BaselineTable { get; set; }

		public string IndexColumn { get; set; }

		public Guid EntityGuid { get; set; }

		public ProjectTableType TableType { get; set; }

		public PCSTableType PCSTableType { get; set; }
	}

	private static Dictionary<EntityType, EntityTypeInfo> entityTypeInfoMap = new Dictionary<EntityType, EntityTypeInfo>
	{
		{
			EntityType.Assignment,
			new EntityTypeInfo
			{
				Entity = EntityCollection.Entities.AssignmentEntity,
				TableName = "MSP_ASSIGNMENTS",
				BaselineTable = "MSP_ASSIGNMENT_BASELINES",
				IndexColumn = "ASSN_UID",
				EntityGuid = EntityCollection.Entities.AssignmentEntity.Uid,
				TableType = ProjectTableType.Assignment,
				PCSTableType = PCSTableType.AssignmentTable
			}
		},
		{
			EntityType.Resource,
			new EntityTypeInfo
			{
				Entity = EntityCollection.Entities.ResourceEntity,
				TableName = "MSP_PROJECT_RESOURCES",
				BaselineTable = "MSP_PROJECT_RESOURCE_BASELINES",
				IndexColumn = "RES_UID",
				EntityGuid = EntityCollection.Entities.ResourceEntity.Uid,
				TableType = ProjectTableType.Resource,
				PCSTableType = PCSTableType.ResourceTable
			}
		},
		{
			EntityType.Task,
			new EntityTypeInfo
			{
				Entity = EntityCollection.Entities.TaskEntity,
				TableName = "MSP_TASKS",
				BaselineTable = "MSP_TASK_BASELINES",
				IndexColumn = "TASK_UID",
				EntityGuid = EntityCollection.Entities.TaskEntity.Uid,
				TableType = ProjectTableType.Task,
				PCSTableType = PCSTableType.TaskTable
			}
		},
		{
			EntityType.Constraint,
			new EntityTypeInfo
			{
				Entity = EntityCollection.Entities.ConstraintEntity,
				TableName = "MSP_LINKS",
				BaselineTable = string.Empty,
				IndexColumn = "LINK_UID",
				EntityGuid = EntityCollection.Entities.ConstraintEntity.Uid,
				TableType = ProjectTableType.Constraint,
				PCSTableType = PCSTableType.DependencyTable
			}
		},
		{
			EntityType.Project,
			new EntityTypeInfo
			{
				Entity = EntityCollection.Entities.ProjectEntity,
				TableName = "MSP_PROJECTS",
				BaselineTable = string.Empty,
				IndexColumn = "PROJ_UID",
				EntityGuid = EntityCollection.Entities.ProjectEntity.Uid,
				TableType = ProjectTableType.Project,
				PCSTableType = PCSTableType.ProjectTable
			}
		}
	};

	private static Dictionary<Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType> rollUpTypeMap = new Dictionary<Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType>
	{
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.And,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.And
		},
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Average,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.Average
		},
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.AverageFirstSubLevel,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.AverageFirstSubLevel
		},
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.CountAll,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.CountAll
		},
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.CountFirstSublevel,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.CountFirstSublevel
		},
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.CountNonSummary,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.CountNonSummary
		},
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Formula,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.Formula
		},
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Maximum,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.Maximum
		},
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Minimum,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.Minimum
		},
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.None,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.None
		},
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Or,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.Or
		},
		{
			Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType.Sum,
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType.Sum
		}
	};

	internal static Entity GetEntityFromEntityType(EntityType entityType)
	{
		if (entityTypeInfoMap.TryGetValue(entityType, out var value))
		{
			return value.Entity;
		}
		ULS.SendTraceTag(1975835u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Invalid EntityType: " + entityType);
		throw new ArgumentException("Invalid EntityType: " + entityType, "entityType");
	}

	internal static string GetTableNameFromEntityType(EntityType entityType)
	{
		if (entityTypeInfoMap.TryGetValue(entityType, out var value))
		{
			return value.TableName;
		}
		ULS.SendTraceTag(1975836u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Invalid EntityType: " + entityType);
		throw new ArgumentException("Invalid EntityType: " + entityType, "entityType");
	}

	internal static string GetBaselineTableNameFromEntityType(EntityType entityType)
	{
		if (entityTypeInfoMap.TryGetValue(entityType, out var value))
		{
			return value.BaselineTable;
		}
		ULS.SendTraceTag(1975837u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Invalid EntityType: " + entityType);
		throw new ArgumentException("Invalid EntityType: " + entityType, "entityType");
	}

	internal static string GetIndexColumnFromEntityType(EntityType entityType)
	{
		if (entityTypeInfoMap.TryGetValue(entityType, out var value))
		{
			return value.IndexColumn;
		}
		ULS.SendTraceTag(1975838u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Invalid EntityType: " + entityType);
		throw new ArgumentException("Invalid EntityType: " + entityType, "entityType");
	}

	internal static ProjectTableType GetTableTypeFromEntityType(EntityType entityType)
	{
		if (entityTypeInfoMap.TryGetValue(entityType, out var value))
		{
			return value.TableType;
		}
		ULS.SendTraceTag(1975839u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Invalid EntityType: " + entityType);
		throw new ArgumentException("Invalid EntityType: " + entityType, "entityType");
	}

	internal static PCSTableType GetPCSTableTypeFromEntityType(EntityType entityType)
	{
		if (entityTypeInfoMap.TryGetValue(entityType, out var value))
		{
			return value.PCSTableType;
		}
		ULS.SendTraceTag(2392350u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Invalid EntityType: " + entityType);
		throw new ArgumentException("Invalid EntityType: " + entityType, "entityType");
	}

	internal static EntityType GetEntityTypeFromTableType(ProjectTableType tableType)
	{
		foreach (KeyValuePair<EntityType, EntityTypeInfo> item in entityTypeInfoMap)
		{
			if (item.Value.TableType == tableType)
			{
				return item.Key;
			}
		}
		ULS.SendTraceTag(1975840u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Invalid TableType: " + tableType);
		throw new ArgumentException("Invalid TableType: " + tableType, "tableType");
	}

	internal static EntityType GetEntityTypeFromEntityGuid(Guid entityUid)
	{
		foreach (KeyValuePair<EntityType, EntityTypeInfo> item in entityTypeInfoMap)
		{
			if (item.Value.EntityGuid == entityUid)
			{
				return item.Key;
			}
		}
		ULS.SendTraceTag(1975841u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Invalid EntityGuid: " + entityUid.ToString(string.Empty, CultureInfo.InvariantCulture));
		throw new ArgumentException("Invalid EntityGuid: " + entityUid.ToString(string.Empty, CultureInfo.InvariantCulture), "entityUid");
	}

	internal static Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType GetPcsRollUpType(Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType rollupType)
	{
		if (rollUpTypeMap.TryGetValue(rollupType, out var value))
		{
			return value;
		}
		ULS.SendTraceTag(1975842u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Invalid RollupType: " + rollupType);
		throw new ArgumentException("Invalid RollupType: " + rollupType, "rollupType");
	}

	internal static Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType GetServerRollUpType(Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType rollupType)
	{
		foreach (KeyValuePair<Microsoft.Office.Project.Server.BusinessLayer.Formula.RollupType, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.RollupType> item in rollUpTypeMap)
		{
			if (item.Value == rollupType)
			{
				return item.Key;
			}
		}
		ULS.SendTraceTag(1975843u, ULSCat.msoulscat_PS_ProjectCalcService, ULSTraceLevel.Monitorable, "Invalid RollupType: " + rollupType);
		throw new ArgumentException("Invalid RollupType: " + rollupType, "rollupType");
	}
}
