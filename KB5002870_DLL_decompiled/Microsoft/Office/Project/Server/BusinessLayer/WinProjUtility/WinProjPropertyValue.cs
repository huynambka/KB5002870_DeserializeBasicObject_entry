using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class WinProjPropertyValue
{
	private const short WinProjNullTaskType = 0;

	internal static object ToWinProj(int pid, IProjectServerDataReader dr, object[] values, Dictionary<int, int> ordinals, ContainerInfo cntrInfo, Dictionary<ContainerID, Dictionary<Guid, Dictionary<int, object>>> extraPropValues, Dictionary<Guid, int> listItemMappings)
	{
		switch (pid)
		{
		case 37753779:
		case 255853088:
		case 255853210:
			return values[ordinals[pid]];
		case 205521582:
			if (DBNull.Value == values[ordinals[205521194]])
			{
				return false;
			}
			return IsGenericResource((short)values[ordinals[205521194]]);
		case 205521194:
			if (DBNull.Value == values[ordinals[205521194]])
			{
				return true;
			}
			return IsWorkResource((short)values[ordinals[205521194]]);
		case 205521631:
			if (DBNull.Value == values[ordinals[205521194]])
			{
				return false;
			}
			return IsCostResource((short)values[ordinals[205521194]]);
		case 205521592:
			if (DBNull.Value == values[ordinals[205521194]])
			{
				return false;
			}
			return !IsActiveResource((short)values[ordinals[205521194]]);
		case 205521200:
			if (DBNull.Value == values[ordinals[205521194]])
			{
				return false;
			}
			return IsSummaryResource((short)values[ordinals[205521194]]);
		case 205521648:
			if (DBNull.Value == values[ordinals[205521194]])
			{
				return false;
			}
			return IsBudgetResource((short)values[ordinals[205521194]]);
		case 188743808:
		{
			if (DBNull.Value == values[ordinals[188743808]])
			{
				return (short)0;
			}
			short num5 = (short)values[ordinals[188743808]];
			if (1000 == num5)
			{
				num5 = 0;
			}
			return num5;
		}
		case 188744831:
		{
			int num3 = ordinals[188744831];
			int num4 = ordinals[188744823];
			object obj3 = values[num3];
			object obj4 = values[num4];
			if (obj3.Equals(obj4))
			{
				return DBNull.Value;
			}
			return values[ordinals[188744831]];
		}
		case 188743813:
		{
			int num = ordinals[188744831];
			int num2 = ordinals[188744823];
			object obj = values[num];
			object obj2 = values[num2];
			return obj.Equals(obj2);
		}
		case 13107:
			if (ContainerID.CustomField == cntrInfo.ContainerID)
			{
				Guid guid2 = (Guid)values[ordinals[pid]];
				if (WinProjConsts.AssignmentEntityTypeGuid == guid2)
				{
					return (short)4;
				}
				if (WinProjConsts.ResourceEntityTypeGuid == guid2 || WinProjConsts.EntResourceEntityTypeGuid == guid2)
				{
					return (short)3;
				}
				if (WinProjConsts.ProjectEntityTypeGuid == guid2)
				{
					return (short)1;
				}
				if (WinProjConsts.TaskEntityTypeGuid == guid2)
				{
					return (short)2;
				}
				throw new Exception($"Unsupported entity type {guid2}");
			}
			throw new Exception($"Pid {pid} does not need special handling");
		case 188744978:
		{
			int ordinal = dr.GetOrdinal("WSS_LISTITEM_UID");
			Guid? guid = dr.GetValue(ordinal) as Guid?;
			if (guid.HasValue && listItemMappings.TryGetValue(guid.Value, out var value))
			{
				return value;
			}
			return -1;
		}
		default:
			throw new Exception($"Pid {pid} does not need special handling");
		}
	}

	internal static void FromWinProj(WinProjTraceContext wpTraceContext, int pid, object propValue, Row row, ContainerInfo cntrInfo, Dictionary<int, Guid> listItemMappings)
	{
		try
		{
			switch (pid)
			{
			case 205521200:
				if ((bool)propValue)
				{
					Column column3 = null;
					short num = -4;
					Property property2 = EntityCollection.Entities.ResourceEntity.GetProperty(205521194);
					if (row.HasColumn("RES_TYPE"))
					{
						column3 = row.GetColumn("RES_TYPE");
						column3.Value = num;
					}
					else
					{
						column3 = new Column(property2.DatabaseColumnName, property2.ParameterName, Metadata.GetDbType(property2), Metadata.GetColType(property2), num);
						row.AddColumn(column3);
					}
					if (wpTraceContext.ShouldTraceVerboseEx)
					{
						wpTraceContext.Context.Error.SendTraceTag(959800182u, wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, wpTraceContext.GetTraceMessage(string.Concat("Prop: ", property2, ", value = ", num)));
					}
				}
				break;
			case 205521194:
			case 205521582:
			case 205521592:
			case 205521631:
			case 205521648:
			{
				bool isMaterial = false;
				bool isGeneric = false;
				bool isCost = false;
				bool isActive = false;
				bool isBudget = false;
				short num2 = 0;
				if (row.HasColumn("RES_TYPE"))
				{
					Column column4 = row.GetColumn("RES_TYPE");
					if (IsSummaryResource((short)column4.Value))
					{
						break;
					}
					row.RemoveColumn("RES_TYPE");
					num2 = (short)column4.Value;
					isMaterial = IsMaterialResource(num2);
					isGeneric = IsGenericResource(num2);
					isCost = IsCostResource(num2);
					isActive = IsActiveResource(num2);
					isBudget = IsBudgetResource(num2);
				}
				switch (pid)
				{
				case 205521582:
					isGeneric = (bool)propValue;
					break;
				case 205521194:
					isMaterial = !(bool)propValue;
					break;
				case 205521631:
					isCost = (bool)propValue;
					break;
				case 205521648:
					isBudget = (bool)propValue;
					break;
				default:
					isActive = !(bool)propValue;
					break;
				}
				num2 = GetResourceType(isMaterial, isCost, isGeneric, isActive, isBudget);
				Property property5 = EntityCollection.Entities.ResourceEntity.GetProperty(205521194);
				Column col3 = new Column(property5.DatabaseColumnName, property5.ParameterName, Metadata.GetDbType(property5), Metadata.GetColType(property5), num2);
				row.AddColumn(col3);
				if (wpTraceContext.ShouldTraceVerboseEx)
				{
					wpTraceContext.Context.Error.SendTraceTag(959800183u, wpTraceContext.TraceCategory, ULSTraceLevel.VerboseEx, wpTraceContext.GetTraceMessage(string.Concat("Prop: ", property5, ", value = ", num2)));
				}
				break;
			}
			case 188743808:
			{
				Property property4 = EntityCollection.Entities.TaskEntity.GetProperty(188743808);
				Column col2 = new Column(property4.DatabaseColumnName, property4.ParameterName, Metadata.GetDbType(property4), Metadata.GetColType(property4), propValue);
				row.AddColumn(col2);
				break;
			}
			case 188744831:
				if (!row.HasColumn("TASK_PARENT_UID"))
				{
					Property property3 = EntityCollection.Entities.TaskEntity.GetProperty(188744831);
					Column col = new Column(property3.DatabaseColumnName, property3.ParameterName, Metadata.GetDbType(property3), Metadata.GetColType(property3), propValue);
					row.AddColumn(col);
				}
				break;
			case 188743813:
				if ((bool)propValue)
				{
					Column column5 = row.GetColumn("TASK_PARENT_UID");
					if (column5 == null)
					{
						Property property6 = EntityCollection.Entities.TaskEntity.GetProperty(188744831);
						column5 = new Column(property6.DatabaseColumnName, property6.ParameterName, Metadata.GetDbType(property6), Metadata.GetColType(property6), propValue);
						row.AddColumn(column5);
					}
					column5.Value = row.Guid;
				}
				break;
			case 13107:
				if (ContainerID.CustomField == cntrInfo.ContainerID)
				{
					ContainerID containerID = (ContainerID)(short)propValue;
					ContainerInfo containerInfo = Metadata.GetContainerInfo(containerID);
					Guid entityTypeGuid = containerInfo.EntityTypeGuid;
					if (wpTraceContext.ShouldTraceVerbose)
					{
						wpTraceContext.Context.Error.SendTraceTag(959800184u, wpTraceContext.TraceCategory, ULSTraceLevel.Verbose, wpTraceContext.GetTraceMessage("entityTypeGuid = " + entityTypeGuid));
					}
					Property entityTypeProperty = CustomFieldContainerInfo.EntityTypeProperty;
					Column col4 = new Column(entityTypeProperty.DatabaseColumnName, entityTypeProperty.ParameterName, Metadata.GetDbType(entityTypeProperty), Metadata.GetColType(entityTypeProperty), entityTypeGuid);
					row.AddColumn(col4);
					break;
				}
				throw new Exception($"Pid {pid} does not need special handling");
			case 188744978:
			{
				if (propValue != null && propValue != DBNull.Value && listItemMappings.TryGetValue((int)propValue, out var value))
				{
					Column column2 = row.GetColumn("WSS_LISTITEM_UID");
					if (column2 == null)
					{
						Property property = EntityCollection.Entities.TaskEntity.GetProperty(188744978);
						column2 = new Column(property.DatabaseColumnName, property.ParameterName, Metadata.GetDbType(property), Metadata.GetColType(property), value);
						row.AddColumn(column2);
					}
					else
					{
						column2.Value = value;
					}
				}
				break;
			}
			default:
				throw new Exception($"Pid {pid} does not need special handling");
			case 37753779:
			case 255853088:
			case 255853210:
				break;
			}
		}
		catch (Exception ex)
		{
			wpTraceContext.Context.Error.SendTraceTag(24756963u, wpTraceContext.TraceCategory, ULSTraceLevel.High, "Exception parsing pid [{0}] with value [{1}] for container [{2}] Exception {3}", pid, PIIUtility.FormatForPIIScrub(propValue), cntrInfo.ContainerID, ex);
			throw;
		}
	}

	internal static bool IsSummaryResource(short resType)
	{
		return -4 == resType;
	}

	internal static bool IsMaterialResource(short resType)
	{
		resType = GetActiveResource(resType);
		switch ((Microsoft.Office.Project.Server.Library.Resource.Type)resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.MaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericMaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetMaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetMaterialResource:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsWorkResource(short resType)
	{
		resType = GetActiveResource(resType);
		switch ((Microsoft.Office.Project.Server.Library.Resource.Type)resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.WorkResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.CAN_LOG_IN_MAXIMUM:
		case Microsoft.Office.Project.Server.Library.Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetWorkResource:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsCostResource(short resType)
	{
		resType = GetActiveResource(resType);
		switch ((Microsoft.Office.Project.Server.Library.Resource.Type)resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.CostResources:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericCostResources:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetCostResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetCostResource:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsGenericResource(short resType)
	{
		resType = GetActiveResource(resType);
		switch ((Microsoft.Office.Project.Server.Library.Resource.Type)resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.CAN_LOG_IN_MAXIMUM:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericMaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericCostResources:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetWorkResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetCostResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetMaterialResource:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsBudgetResource(short resType)
	{
		resType = GetActiveResource(resType);
		switch ((Microsoft.Office.Project.Server.Library.Resource.Type)resType)
		{
		case Microsoft.Office.Project.Server.Library.Resource.Type.IS_NONBUDGET_TYPE_MAXIMUM:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetCostResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.BudgetMaterialResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetWorkResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetCostResource:
		case Microsoft.Office.Project.Server.Library.Resource.Type.GenericBudgetMaterialResource:
			return true;
		default:
			return false;
		}
	}

	internal static bool IsActiveResource(short resType)
	{
		return resType < 100;
	}

	internal static short GetActiveResource(short resType)
	{
		short num = resType;
		if (!IsActiveResource(resType))
		{
			num -= 100;
		}
		return num;
	}

	internal static short GetResourceType(bool isMaterial, bool isCost, bool isGeneric, bool isActive, bool isBudget)
	{
		short num = 0;
		num = (short)(isCost ? ((!isGeneric) ? (isBudget ? 51 : 25) : (isBudget ? 54 : 26)) : (isMaterial ? ((!isGeneric) ? (isBudget ? 52 : 21) : (isBudget ? 55 : 22)) : ((!isGeneric) ? (isBudget ? 50 : 2) : (isBudget ? 53 : 20))));
		if (!isActive)
		{
			num += 100;
		}
		return num;
	}

	internal static bool NeedsSpecialHandling(int winprojPid, IProjectServerSqlSessionProvider provider, ContainerInfo cntrInfo)
	{
		switch (winprojPid)
		{
		case 37753779:
		case 188743808:
		case 188743813:
		case 188744831:
		case 188744978:
		case 205521194:
		case 205521200:
		case 205521582:
		case 205521592:
		case 205521631:
		case 205521648:
		case 255853088:
		case 255853210:
			return true;
		case 13107:
			return ContainerID.CustomField == cntrInfo.ContainerID;
		default:
		{
			IWinProjProjectData winProjProjectData = WinProjUtility.GetWinProjProjectData(new System.Version(14, 0));
			if (!string.IsNullOrEmpty(winProjProjectData.GetBaselinePropertySqlName(provider, winprojPid)))
			{
				return true;
			}
			return false;
		}
		}
	}

	internal static void AddToOrdinals(int winprojPid, ContainerInfo cntrInfo, IProjectServerDataReader dr, IProjectServerSqlSessionProvider provider, Dictionary<int, int> ordinals)
	{
		switch (winprojPid)
		{
		case 255853088:
			ordinals.Add(winprojPid, dr.GetOrdinal("PROJ_UID"));
			return;
		case 255853210:
			ordinals.Add(winprojPid, dr.GetOrdinal("RES_NAME"));
			return;
		case 37753779:
			ordinals.Add(winprojPid, dr.GetOrdinal("PROJ_ENT_LIST_SEPARATOR"));
			return;
		case 205521194:
		case 205521200:
		case 205521582:
		case 205521592:
		case 205521631:
		case 205521648:
			if (!ordinals.ContainsKey(205521194))
			{
				ordinals.Add(205521194, dr.GetOrdinal("RES_TYPE"));
			}
			return;
		case 188743808:
			ordinals.Add(188743808, dr.GetOrdinal("TASK_TYPE"));
			return;
		case 188744831:
			ordinals.Add(188744831, dr.GetOrdinal("TASK_PARENT_UID"));
			return;
		case 13107:
			if (ContainerID.CustomField == cntrInfo.ContainerID)
			{
				ordinals.Add(winprojPid, dr.GetOrdinal("MD_ENT_TYPE_UID"));
			}
			return;
		case 188743813:
		case 188744978:
			return;
		}
		IWinProjProjectData winProjProjectData = WinProjUtility.GetWinProjProjectData(new System.Version(14, 0));
		if (winProjProjectData.IsBaselineProperty(provider, cntrInfo.ContainerID, winprojPid))
		{
			string baselinePropertySqlName = winProjProjectData.GetBaselinePropertySqlName(provider, winprojPid);
			int num = baselinePropertySqlName.LastIndexOf('_');
			if (num == -1)
			{
				throw new ArgumentException("Invalid column name for baseline property in WinProjProjectData");
			}
			baselinePropertySqlName = baselinePropertySqlName.Substring(0, num);
			ordinals.Add(winprojPid, dr.GetOrdinal(baselinePropertySqlName));
			return;
		}
		throw new Exception($"Pid {winprojPid} does not need special handling");
	}
}
