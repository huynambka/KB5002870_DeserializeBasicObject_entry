using System;
using System.Collections;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Errors;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class Metadata
{
	internal class PropertyDBInfo
	{
		private DbType _dbType;

		private string _colType;

		private bool _isImage;

		private bool _isNText;

		private bool _isNullable;

		private object _defaultValue = DBNull.Value;

		internal DbType DbType => _dbType;

		internal string ColType => _colType;

		internal bool IsImage => _isImage;

		internal bool IsNText => _isNText;

		internal bool IsNullable => _isNullable;

		internal object DefaultValue => _defaultValue;

		internal PropertyDBInfo(string colType, bool isNullable)
			: this(colType, isNullable, DBNull.Value)
		{
		}

		internal PropertyDBInfo(string colType, bool isNullable, object defaultValue)
		{
			_colType = colType.ToLower(CultureInfo.InvariantCulture);
			_dbType = GetDbType(_colType);
			_isImage = "image" == _colType;
			_isNText = 0 == string.Compare("ntext", _colType, StringComparison.OrdinalIgnoreCase);
			_isNullable = isNullable;
			if (DBNull.Value != defaultValue && IsNumericType(_dbType))
			{
				_defaultValue = GetDefaultValue(_dbType, defaultValue);
			}
		}

		public override string ToString()
		{
			return string.Concat("PropertyDBInfo(", _dbType, ",", _colType, ",", _isImage, ",", _isNText, ",", _isNullable, ",", _defaultValue, ")");
		}

		private static object GetDefaultValue(DbType dbType, object defaultValue)
		{
			string text = defaultValue as string;
			if (text != null)
			{
				if (text.StartsWith("(", StringComparison.Ordinal))
				{
					text = text.Substring(1, text.Length - 2);
				}
				return dbType switch
				{
					DbType.Boolean => System.Convert.ToBoolean(int.Parse(text)), 
					DbType.Byte => byte.Parse(text), 
					DbType.Decimal => decimal.Parse(text), 
					DbType.Int16 => short.Parse(text), 
					DbType.Int32 => int.Parse(text), 
					_ => throw new Exception("Unsupported dbtype: " + dbType), 
				};
			}
			return defaultValue;
		}

		private static bool IsNumericType(DbType dbType)
		{
			switch (dbType)
			{
			case DbType.Byte:
			case DbType.Boolean:
			case DbType.Decimal:
			case DbType.Double:
			case DbType.Int16:
			case DbType.Int32:
			case DbType.Int64:
			case DbType.SByte:
			case DbType.UInt16:
			case DbType.UInt32:
			case DbType.UInt64:
				return true;
			default:
				return false;
			}
		}

		private static DbType GetDbType(string dataType)
		{
			switch (dataType)
			{
			case "bit":
				return DbType.Boolean;
			case "char":
				return DbType.AnsiStringFixedLength;
			case "datetime":
				return DbType.DateTime;
			case "decimal":
				return DbType.Decimal;
			case "decimal(25,6)":
				return DbType.Decimal;
			case "image":
				return DbType.Binary;
			case "int":
				return DbType.Int32;
			case "nchar":
				return DbType.StringFixedLength;
			case "ntext":
				return DbType.String;
			case "smallint":
				return DbType.Int16;
			case "sql_variant":
				return DbType.Object;
			case "text":
				return DbType.AnsiString;
			case "tinyint":
				return DbType.Byte;
			case "uniqueidentifier":
				return DbType.Guid;
			default:
				if (dataType.StartsWith("char", StringComparison.Ordinal))
				{
					return DbType.AnsiStringFixedLength;
				}
				if (dataType.StartsWith("decimal", StringComparison.Ordinal))
				{
					return DbType.Decimal;
				}
				if (dataType.StartsWith("nchar", StringComparison.Ordinal))
				{
					return DbType.StringFixedLength;
				}
				if (dataType.StartsWith("nvarchar", StringComparison.Ordinal))
				{
					return DbType.String;
				}
				if (dataType.StartsWith("varbinary", StringComparison.Ordinal))
				{
					return DbType.Binary;
				}
				if (dataType.StartsWith("varchar", StringComparison.Ordinal))
				{
					return DbType.AnsiString;
				}
				throw new Exception("Unknown datatype: " + dataType);
			}
		}
	}

	private const string ColumnFilterExpr = "TABLE_NAME = '{0}' AND COLUMN_NAME = '{1}'";

	private const string IS_COL_NULLABLE = "IS_COL_NULLABLE";

	private const string DATA_TYPE = "DATA_TYPE";

	private const string COLUMN_DEFAULT = "COLUMN_DEFAULT";

	private static object lockObject = new object();

	private static Hashtable _propToPropDBInfoMap;

	private static Hashtable _containerInfos;

	private static bool _isInitialized;

	internal static void initialize(IPlatformContext context)
	{
		if (_isInitialized)
		{
			return;
		}
		lock (lockObject)
		{
			if (!_isInitialized)
			{
				CreateContainerInfo(context);
				CreatePropertyDBInfo(context);
				_isInitialized = true;
			}
		}
	}

	private static void CreatePropertyDBInfo(IPlatformContext context)
	{
		_propToPropDBInfoMap = new Hashtable();
		DataSet dataSet = null;
		dataSet = context.Dal.Working.WinProj.ReadColumnTypes();
		DataTable table = dataSet.Tables[0];
		foreach (Entity entity in EntityCollection.Entities)
		{
			foreach (Property property in entity.Properties)
			{
				ProcessForDBInfoMap(property, table, context.Dal);
			}
		}
		AddCustomFieldPropertyInfo(table, context.Dal);
		AddLookupTablePropertyInfo(table, context.Dal);
		AddLookupTableMaskPropertyInfo(table, context.Dal);
		AddEntSummAssnPropertyInfo();
		AddFrontEndTablePropertyInfo(table, context.Dal);
		AddAssignmentPropertyInfo();
		AddProjectPropertyInfo();
		AddResourcePropertyInfo();
		if (WinProj.TaskBoardSupportEnabled(context))
		{
			AddBackendContainerPropertyInfo();
		}
	}

	private static void AddFrontEndTablePropertyInfo(DataTable table, IProjectServerSqlSessionProvider provider)
	{
		foreach (ContainerID value in Enum.GetValues(typeof(FrontEndContainerID)))
		{
			FrontEndContainerInfo frontEndContainerInfo = (FrontEndContainerInfo)GetContainerInfo(value);
			Property property = frontEndContainerInfo.GetProperty(frontEndContainerInfo.GuidPid);
			if (!ContainsPropertyDbInfo(property))
			{
				ProcessForDBInfoMap(property, table, provider);
			}
			property = frontEndContainerInfo.GetProperty(frontEndContainerInfo.NamePid);
			if (!ContainsPropertyDbInfo(property))
			{
				ProcessForDBInfoMap(property, table, provider);
			}
			property = frontEndContainerInfo.GetProperty(frontEndContainerInfo.BinDataPid);
			if (!ContainsPropertyDbInfo(property))
			{
				ProcessForDBInfoMap(property, table, provider);
			}
			property = frontEndContainerInfo.GetProperty(frontEndContainerInfo.EntityTypePid);
			if (!ContainsPropertyDbInfo(property))
			{
				ProcessForDBInfoMap(property, table, provider);
			}
			if (ContainerID.Drawing == value)
			{
				property = frontEndContainerInfo.GetProperty(792723466);
				if (!ContainsPropertyDbInfo(property))
				{
					ProcessForDBInfoMap(property, table, provider);
				}
			}
			if (ContainerID.View == value && frontEndContainerInfo is ViewFrontEndContainerInfo viewFrontEndContainerInfo)
			{
				property = viewFrontEndContainerInfo.GetProperty(ViewFrontEndContainerInfo.PropertiesXmlPid);
				if (!ContainsPropertyDbInfo(property))
				{
					ProcessForDBInfoMap(property, table, provider);
				}
			}
		}
	}

	private static void AddEntSummAssnPropertyInfo()
	{
		_propToPropDBInfoMap.Add(EntityCollection.Entities.AssignmentEntity.GetProperty(255852692), new PropertyDBInfo("nvarchar(255)", isNullable: true));
		_propToPropDBInfoMap.Add(EntityCollection.Entities.AssignmentEntity.GetProperty(255853088), new PropertyDBInfo("uniqueidentifier", isNullable: false));
	}

	private static void AddAssignmentPropertyInfo()
	{
		_propToPropDBInfoMap.Add(EntityCollection.Entities.AssignmentEntity.GetProperty(255853210), new PropertyDBInfo("nvarchar(255)", isNullable: true));
		_propToPropDBInfoMap.Add(EntityCollection.Entities.AssignmentEntity.GetProperty(255853212), new PropertyDBInfo("nvarchar(255)", isNullable: true));
	}

	private static void AddProjectPropertyInfo()
	{
		_propToPropDBInfoMap.Add(EntityCollection.Entities.ProjectEntity.GetProperty(37753779), new PropertyDBInfo("nchar(1)", isNullable: true));
	}

	private static void AddResourcePropertyInfo()
	{
		_propToPropDBInfoMap.Add(EntityCollection.Entities.ResourceEntity.GetProperty(205521636), new PropertyDBInfo("nvarchar(255)", isNullable: true));
	}

	private static void AddBackendContainerPropertyInfo()
	{
		_propToPropDBInfoMap.Add(EntityCollection.Entities.SprintEntity.GetProperty(1044381698), new PropertyDBInfo("uniqueidentifier", isNullable: false));
		_propToPropDBInfoMap.Add(EntityCollection.Entities.SprintEntity.GetProperty(1044381710), new PropertyDBInfo("varbinary(max)", isNullable: false));
		_propToPropDBInfoMap.Add(EntityCollection.Entities.BoardColumnEntity.GetProperty(1010827266), new PropertyDBInfo("uniqueidentifier", isNullable: false));
		_propToPropDBInfoMap.Add(EntityCollection.Entities.BoardColumnEntity.GetProperty(1010827274), new PropertyDBInfo("varbinary(max)", isNullable: false));
	}

	private static void AddCustomFieldPropertyInfo(DataTable table, IProjectServerSqlSessionProvider provider)
	{
		ProcessForDBInfoMap(CustomFieldContainerInfo.DefaultValueProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.EntityTypeProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.FormulaProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.GuidProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.IsRequiredProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.LookupTableGuidProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.MaxValuesProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.AliasNameProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.PidProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.PropTypeProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.AutoRolldownToAssnProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.GraphicalIndicatorProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.SummaryGraphicalIndicatorProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.ProjectSummaryGraphicalIndicatorProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.GraphicalIndicatorTooltipProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.SecondaryGuidProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.SecondaryPidProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.SummaryRollupProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.UseForMatchingProperty, table, provider);
		ProcessForDBInfoMap(CustomFieldContainerInfo.AllowOnlyLeafLTValuesProperty, table, provider);
		_propToPropDBInfoMap.Add(CustomFieldContainerInfo.CopyOnReassignmentProperty, new PropertyDBInfo("bit", isNullable: false));
		_propToPropDBInfoMap.Add(CustomFieldContainerInfo.ContainerTypeProperty, new PropertyDBInfo("smallint", isNullable: false));
		_propToPropDBInfoMap.Add(CustomFieldContainerInfo.DepartmentGuidProperty, new PropertyDBInfo("uniqueidentifier", isNullable: true));
	}

	private static void AddLookupTablePropertyInfo(DataTable table, IProjectServerSqlSessionProvider provider)
	{
		ProcessForDBInfoMap(LookupTableContainerInfo.FillAllLevelsProperty, table, provider);
		ProcessForDBInfoMap(LookupTableContainerInfo.GuidProperty, table, provider);
		ProcessForDBInfoMap(LookupTableContainerInfo.PrimaryLCIDProperty, table, provider);
		ProcessForDBInfoMap(LookupTableContainerInfo.SortOrderProperty, table, provider);
		ProcessForDBInfoMap(LookupTableContainerInfo.AllowCodesProperty, table, provider);
		ProcessForDBInfoMap(LookupTableContainerInfo.AllowLeafProperty, table, provider);
	}

	private static void AddLookupTableMaskPropertyInfo(DataTable table, IProjectServerSqlSessionProvider provider)
	{
		ProcessForDBInfoMap(LookupTableMaskContainerInfo.MaskLengthProperty, table, provider);
		ProcessForDBInfoMap(LookupTableMaskContainerInfo.MaskLevelProperty, table, provider);
		ProcessForDBInfoMap(LookupTableMaskContainerInfo.MaskSeparatorProperty, table, provider);
		ProcessForDBInfoMap(LookupTableMaskContainerInfo.MaskTypeProperty, table, provider);
	}

	private static void ProcessForDBInfoMap(Property p, DataTable table, IProjectServerSqlSessionProvider provider)
	{
		if (p.TableName == null || p.DatabaseColumnName == null)
		{
			return;
		}
		string filterExpression = $"TABLE_NAME = '{p.TableName}' AND COLUMN_NAME = '{p.DatabaseColumnName}'";
		DataRow[] array = table.Select(filterExpression);
		if (array.Length > 1)
		{
			throw new ArgumentException("Multiple rows found for property " + p.TableName + ":" + p.DatabaseColumnName);
		}
		if (array.Length == 0)
		{
			IWinProjProjectData winProjProjectData = WinProjProjectDataFactory.GetWinProjProjectData(new System.Version(14, 0));
			if (winProjProjectData.GetBaselinePropertyPid(provider, p.DatabaseColumnName) != -1)
			{
				ContainerID containerIdFromBaselineTableName = GetContainerIdFromBaselineTableName(p.TableName);
				Property prototypeBaselineProperty = winProjProjectData.GetPrototypeBaselineProperty(provider, containerIdFromBaselineTableName, p.WinprojPid);
				if (string.Compare(prototypeBaselineProperty.DatabaseColumnName + "_0", p.DatabaseColumnName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					filterExpression = $"TABLE_NAME = '{prototypeBaselineProperty.TableName}' AND COLUMN_NAME = '{prototypeBaselineProperty.DatabaseColumnName}'";
					array = table.Select(filterExpression);
					p = prototypeBaselineProperty;
					if (array.Length > 1)
					{
						throw new ArgumentException("Multiple rows found for property " + p.TableName + ":" + p.DatabaseColumnName);
					}
				}
			}
		}
		if (array.Length == 1)
		{
			DataRow dataRow = array[0];
			string text = (string)dataRow["DATA_TYPE"];
			bool flag = (bool)dataRow["IS_COL_NULLABLE"];
			object obj = null;
			if (string.Compare(p.TableName, "MSP_TASK_BASELINES", StringComparison.OrdinalIgnoreCase) == 0)
			{
				obj = TaskBaselineColumns.GetDefaultValue(p.DatabaseColumnName);
			}
			else if (string.Compare(p.TableName, "MSP_PROJECT_RESOURCE_BASELINES", StringComparison.OrdinalIgnoreCase) == 0)
			{
				obj = ResourceBaselineColumns.GetDefaultValue(p.DatabaseColumnName);
			}
			else if (string.Compare(p.TableName, "MSP_ASSIGNMENT_BASELINES", StringComparison.OrdinalIgnoreCase) == 0)
			{
				obj = AssignmentBaselineColumns.GetDefaultValue(p.DatabaseColumnName);
			}
			if (obj == null && !dataRow.IsNull("COLUMN_DEFAULT"))
			{
				obj = dataRow["COLUMN_DEFAULT"];
			}
			PropertyDBInfo propertyDBInfo = new PropertyDBInfo(text, flag, obj);
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose))
			{
				PSError pSError = new PSError();
				pSError.SendTraceTag(1768322921u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, string.Concat("Initialized db info for ", p.ToString(), " with (", text, ",", flag, ",", obj, ") as ", propertyDBInfo.ToString()));
			}
			_propToPropDBInfoMap.Add(p, propertyDBInfo);
		}
		else if (p is WinProjProperty && ((WinProjProperty)p).DefaultValue != null)
		{
			string databaseColumnType = p.DatabaseColumnType;
			bool flag2 = false;
			PropertyDBInfo propertyDBInfo2 = new PropertyDBInfo(databaseColumnType, flag2, ((WinProjProperty)p).DefaultValue);
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose))
			{
				PSError pSError2 = new PSError();
				pSError2.SendTraceTag(1680893818u, ULSCat.msoulscat_PS_ActiveCache, ULSTraceLevel.Verbose, string.Concat("Initialized db info for ", p.ToString(), " with (", databaseColumnType, ",", flag2, ",", ((WinProjProperty)p).DefaultValue, ") as ", propertyDBInfo2.ToString()));
			}
			_propToPropDBInfoMap.Add(p, propertyDBInfo2);
		}
	}

	private static void CreateContainerInfo(IPlatformContext context)
	{
		_containerInfos = new Hashtable(23);
		ContainerInfo value = new BackEndContainerInfo(ContainerID.Calendar, WinProjConsts.CalendarEntityTypeGuid, context);
		_containerInfos.Add(0, value);
		value = new BackEndContainerInfo(ContainerID.Project, WinProjConsts.ProjectEntityTypeGuid, context);
		_containerInfos.Add(1, value);
		value = new BackEndContainerInfo(ContainerID.Task, WinProjConsts.TaskEntityTypeGuid, context);
		_containerInfos.Add(2, value);
		value = new BackEndContainerInfo(ContainerID.Resource, WinProjConsts.ResourceEntityTypeGuid, context);
		_containerInfos.Add(3, value);
		value = new BackEndContainerInfo(ContainerID.Assignment, WinProjConsts.AssignmentEntityTypeGuid, context);
		_containerInfos.Add(4, value);
		value = new BackEndContainerInfo(ContainerID.Link, WinProjConsts.LinkEntityTypeGuid, context);
		_containerInfos.Add(5, value);
		value = new BackEndContainerInfo(ContainerID.LookupTableStructure, WinProjConsts.LookupTableStructureEntityTypeGuid, context);
		_containerInfos.Add(6, value);
		value = new FrontEndContainerInfo(ContainerID.EditDB, 641728512, 641728574, WinProjConsts.EditDBEntityTypeGuid, context);
		_containerInfos.Add(7, value);
		value = new FrontEndContainerInfo(ContainerID.Map, 557842432, 557842464, WinProjConsts.MapEntityTypeGuid, context);
		_containerInfos.Add(8, value);
		value = new FrontEndContainerInfo(ContainerID.UDM, 658505728, 658505738, WinProjConsts.UDMEntityTypeGuid, context);
		_containerInfos.Add(9, value);
		value = new FrontEndContainerInfo(ContainerID.VBA, 725614592, 725614606, WinProjConsts.VBAEntityTypeGuid, context);
		_containerInfos.Add(10, value);
		value = new FrontEndContainerInfo(ContainerID.Table, 541065216, 541065226, WinProjConsts.TableEntityTypeGuid, context);
		_containerInfos.Add(11, value);
		value = new ViewFrontEndContainerInfo(ContainerID.View, 574619648, 574619691, WinProjConsts.ViewEntityTypeGuid, context);
		_containerInfos.Add(12, value);
		value = new FrontEndContainerInfo(ContainerID.Filter, 541065216, 541065226, WinProjConsts.FilterEntityTypeGuid, context);
		_containerInfos.Add(13, value);
		value = new FrontEndContainerInfo(ContainerID.Report, 591396864, 591396879, WinProjConsts.ReportEntityTypeGuid, context);
		_containerInfos.Add(14, value);
		value = new FrontEndContainerInfo(ContainerID.Group, 759169024, 759169034, WinProjConsts.GroupEntityTypeGuid, context);
		_containerInfos.Add(15, value);
		value = new FrontEndContainerInfo(ContainerID.Commandbar, 692060160, 692060177, WinProjConsts.CommandBarEntityTypeGuid, context);
		_containerInfos.Add(16, value);
		value = new FrontEndContainerInfo(ContainerID.Drawing, 792723456, 792723463, WinProjConsts.DrawingEntityTypeGuid, context);
		_containerInfos.Add(23, value);
		value = new BackEndContainerInfo(ContainerID.EnterpriseCalendar, WinProjConsts.EntCalendarEntityTypeGuid, context);
		_containerInfos.Add(17, value);
		value = new BackEndContainerInfo(ContainerID.EnterpriseResource, WinProjConsts.EntResourceEntityTypeGuid, context);
		_containerInfos.Add(18, value);
		value = new BackEndContainerInfo(ContainerID.EnterpriseAssignment, WinProjConsts.EntAssignmentEntityTypeGuid, context);
		_containerInfos.Add(19, value);
		value = new CustomFieldContainerInfo(WinProjConsts.CustomFieldEntityTypeGuid, context);
		_containerInfos.Add(20, value);
		value = new LookupTableContainerInfo(WinProjConsts.LookupTableEntityTypeGuid, context);
		_containerInfos.Add(21, value);
		value = new LookupTableMaskContainerInfo(WinProjConsts.LookupTableMaskEntityTypeGuid, context);
		_containerInfos.Add(22, value);
		if (WinProj.TaskBoardSupportEnabled(context))
		{
			value = new BackEndContainerInfo(ContainerID.Sprint, WinProjConsts.SprintEntityTypeGuid, context);
			_containerInfos.Add(24, value);
			value = new BackEndContainerInfo(ContainerID.BoardColumn, WinProjConsts.BoardColumnEntityTypeGuid, context);
			_containerInfos.Add(25, value);
		}
	}

	private static bool ContainsPropertyDbInfo(Property prop)
	{
		return _propToPropDBInfoMap.Contains(prop);
	}

	private static PropertyDBInfo GetPropertyDbInfo(Property prop)
	{
		return (PropertyDBInfo)_propToPropDBInfoMap[prop];
	}

	internal static ContainerInfo GetContainerInfo(int containerID)
	{
		return (ContainerInfo)_containerInfos[containerID];
	}

	internal static ContainerInfo GetContainerInfo(ushort containerID)
	{
		return GetContainerInfo((int)containerID);
	}

	internal static ContainerInfo GetContainerInfo(ContainerID containerID)
	{
		return GetContainerInfo((int)containerID);
	}

	internal static DbType GetDbType(Property prop)
	{
		if (ContainsPropertyDbInfo(prop))
		{
			PropertyDBInfo propertyDbInfo = GetPropertyDbInfo(prop);
			return propertyDbInfo.DbType;
		}
		throw new Exception($"No such property:({prop.TableName},{prop.DatabaseColumnName},{prop.WinprojPid})");
	}

	internal static DbType GetSerializedDbType(Property prop)
	{
		if (prop.WinprojPid == 188744978)
		{
			return DbType.Int32;
		}
		return GetDbType(prop);
	}

	internal static string GetColType(Property prop)
	{
		if (ContainsPropertyDbInfo(prop))
		{
			PropertyDBInfo propertyDbInfo = GetPropertyDbInfo(prop);
			return propertyDbInfo.ColType;
		}
		throw new Exception($"No such property:({prop.TableName},{prop.DatabaseColumnName},{prop.WinprojPid})");
	}

	internal static object GetColDefaultValue(Property prop)
	{
		if (ContainsPropertyDbInfo(prop))
		{
			PropertyDBInfo propertyDbInfo = GetPropertyDbInfo(prop);
			return propertyDbInfo.DefaultValue;
		}
		throw new Exception($"No such property:({prop.TableName},{prop.DatabaseColumnName},{prop.WinprojPid})");
	}

	internal static bool IsImage(Property prop)
	{
		if (ContainsPropertyDbInfo(prop))
		{
			PropertyDBInfo propertyDbInfo = GetPropertyDbInfo(prop);
			return propertyDbInfo.IsImage;
		}
		throw new Exception($"No such property:({prop.TableName},{prop.DatabaseColumnName},{prop.WinprojPid})");
	}

	internal static bool IsNullable(Property prop)
	{
		if (ContainsPropertyDbInfo(prop))
		{
			PropertyDBInfo propertyDbInfo = GetPropertyDbInfo(prop);
			return propertyDbInfo.IsNullable;
		}
		throw new Exception($"No such property:({prop.TableName},{prop.DatabaseColumnName},{prop.WinprojPid})");
	}

	internal static string GetPrimaryTableName(ContainerID cntrId)
	{
		switch (cntrId)
		{
		case ContainerID.Calendar:
			return "MSP_PROJECT_CALENDARS";
		case ContainerID.Project:
			return "MSP_PROJECTS";
		case ContainerID.Resource:
			return "MSP_PROJECT_RESOURCES";
		case ContainerID.Task:
			return "MSP_TASKS";
		case ContainerID.Assignment:
			return "MSP_ASSIGNMENTS";
		case ContainerID.Link:
			return "MSP_LINKS";
		case ContainerID.EnterpriseCalendar:
			return "MSP_CALENDARS";
		case ContainerID.EnterpriseResource:
			return "MSP_RESOURCES";
		case ContainerID.EnterpriseAssignment:
			return "MSP_ASSN_ENTERPRISE";
		case ContainerID.CustomField:
			return "MSP_PROJECT_CUSTOM_FIELDS";
		case ContainerID.LookupTable:
			return "MSP_PROJECT_LOOKUP_TABLES";
		case ContainerID.LookupTableMask:
			return "MSP_PROJECT_LOOKUP_TABLE_MASKS";
		case ContainerID.LookupTableStructure:
			return "MSP_PROJECT_LOOKUP_TABLE_STRUCTURES";
		case ContainerID.EditDB:
		case ContainerID.Map:
		case ContainerID.UDM:
		case ContainerID.VBA:
		case ContainerID.Table:
		case ContainerID.View:
		case ContainerID.Filter:
		case ContainerID.Report:
		case ContainerID.Group:
		case ContainerID.Commandbar:
		case ContainerID.Drawing:
			return "MSP_PROJECT_FRONT_END";
		default:
			throw new Exception("Cannot get primary table name for unknown container " + cntrId);
		}
	}

	internal static ContainerID GetContainerIdFromBaselineTableName(string baselineTable)
	{
		return baselineTable switch
		{
			"MSP_ASSIGNMENT_BASELINES" => ContainerID.Assignment, 
			"MSP_PROJECT_RESOURCE_BASELINES" => ContainerID.Resource, 
			"MSP_TASK_BASELINES" => ContainerID.Task, 
			_ => throw new ArgumentException("Cannot get container for baseline table name " + baselineTable), 
		};
	}

	internal static string GetBaselineShadowTableName(ContainerID cntrId)
	{
		return cntrId switch
		{
			ContainerID.Assignment => "MSP_ASSIGNMENT_BASELINES_SHADOW", 
			ContainerID.Resource => "MSP_PROJECT_RESOURCE_BASELINES_SHADOW", 
			ContainerID.Task => "MSP_TASK_BASELINES_SHADOW", 
			_ => throw new Exception("Cannot get baseline shadow table name for container " + cntrId), 
		};
	}

	internal static string GetBaselineNumberColumnName(ContainerID cntrId)
	{
		return cntrId switch
		{
			ContainerID.Assignment => "AB_BASE_NUM", 
			ContainerID.Resource => "RB_BASE_NUM", 
			ContainerID.Task => "TB_BASE_NUM", 
			_ => throw new Exception("Cannot get baseline number column name for container " + cntrId), 
		};
	}

	internal static string GetCreateOrUpdateBaselineSPName(ContainerID cntrId)
	{
		return cntrId switch
		{
			ContainerID.Assignment => "MSP_WINPROJ_CREATE_OR_UPDATE_ASSIGNMENT_BASELINE", 
			ContainerID.Resource => "MSP_WINPROJ_CREATE_OR_UPDATE_RESOURCE_BASELINE", 
			ContainerID.Task => "MSP_WINPROJ_CREATE_OR_UPDATE_TASK_BASELINE", 
			_ => throw new Exception("Cannot get baseline sp name for container " + cntrId), 
		};
	}

	internal static string GetDeleteBaselineSPName(ContainerID cntrId)
	{
		return cntrId switch
		{
			ContainerID.Assignment => "MSP_WINPROJ_DELETE_ASSIGNMENT_BASELINE", 
			ContainerID.Resource => "MSP_WINPROJ_DELETE_RESOURCE_BASELINE", 
			ContainerID.Task => "MSP_WINPROJ_DELETE_TASK_BASELINE", 
			_ => throw new Exception("Cannot get baseline sp name for container " + cntrId), 
		};
	}

	internal static bool IsBaselineTable(string tableName)
	{
		if (!("MSP_ASSIGNMENT_BASELINES" == tableName) && !("MSP_PROJECT_RESOURCE_BASELINES" == tableName))
		{
			return "MSP_TASK_BASELINES" == tableName;
		}
		return true;
	}

	internal static bool IsBaselineShadowTable(string tableName)
	{
		if (!("MSP_ASSIGNMENT_BASELINES_SHADOW" == tableName) && !("MSP_PROJECT_RESOURCE_BASELINES_SHADOW" == tableName))
		{
			return "MSP_TASK_BASELINES_SHADOW" == tableName;
		}
		return true;
	}

	internal static string GetDeleteEntityCustomFieldValuesForPropSPName(ContainerID cntrId)
	{
		return cntrId switch
		{
			ContainerID.Assignment => "MSP_WINPROJ_DELETE_CUSTOM_FIELD_VALUES_FOR_ASSIGNMENT_AND_PROP", 
			ContainerID.Resource => "MSP_WINPROJ_DELETE_CUSTOM_FIELD_VALUES_FOR_PROJECT_RESOURCE_AND_PROP", 
			ContainerID.Task => "MSP_WINPROJ_DELETE_CUSTOM_FIELD_VALUES_FOR_TASK_AND_PROP", 
			ContainerID.Project => "MSP_WINPROJ_DELETE_CUSTOM_FIELD_VALUES_FOR_PROJECT_AND_PROP", 
			_ => throw new Exception("Cannot get custom field values sp name for container " + cntrId), 
		};
	}

	internal static string GetCreateEntityCustomFieldValueSPName(ContainerID cntrId)
	{
		return cntrId switch
		{
			ContainerID.Assignment => "MSP_WINPROJ_CREATE_ASSIGNMENT_CUSTOM_FIELD_VALUE", 
			ContainerID.Resource => "MSP_WINPROJ_CREATE_PROJECT_RESOURCE_CUSTOM_FIELD_VALUE", 
			ContainerID.Task => "MSP_WINPROJ_CREATE_TASK_CUSTOM_FIELD_VALUE", 
			ContainerID.Project => "MSP_WINPROJ_CREATE_PROJECT_CUSTOM_FIELD_VALUE", 
			_ => throw new Exception("Cannot get custom field values sp name for container " + cntrId), 
		};
	}

	internal static string GetUpdateMultiValueCustomFieldValuesSPName(ContainerID cntrId)
	{
		return cntrId switch
		{
			ContainerID.Project => "MSP_WINPROJ_UPDATE_PROJECT_MULTIVALUE_CUSTOM_FIELD_VALUES", 
			ContainerID.Resource => "MSP_WINPROJ_UPDATE_PROJECT_RESOURCE_MULTIVALUE_CUSTOM_FIELD_VALUES", 
			_ => throw new ArgumentException("Cannot get multi value custom field update sp name for container " + cntrId), 
		};
	}

	internal static string GetCreateOrUpdateEntityCustomFieldValueSPName(ContainerID cntrId)
	{
		return cntrId switch
		{
			ContainerID.Assignment => "MSP_WINPROJ_CREATE_OR_UPDATE_ASSIGNMENT_CUSTOM_FIELD_VALUE", 
			ContainerID.Resource => "MSP_WINPROJ_CREATE_OR_UPDATE_PROJECT_RESOURCE_CUSTOM_FIELD_VALUE", 
			ContainerID.Task => "MSP_WINPROJ_CREATE_OR_UPDATE_TASK_CUSTOM_FIELD_VALUE", 
			ContainerID.Project => "MSP_WINPROJ_CREATE_OR_UPDATE_PROJECT_CUSTOM_FIELD_VALUE", 
			_ => throw new Exception("Cannot get custom field values sp name for container " + cntrId), 
		};
	}

	internal static bool IsCustomFieldValuesTable(string tableName)
	{
		if (!("MSP_ASSN_CUSTOM_FIELD_VALUES" == tableName) && !("MSP_PROJ_RES_CUSTOM_FIELD_VALUES" == tableName) && !("MSP_TASK_CUSTOM_FIELD_VALUES" == tableName) && !("MSP_PROJ_CUSTOM_FIELD_VALUES" == tableName))
		{
			return "MSP_RES_CUSTOM_FIELD_VALUES" == tableName;
		}
		return true;
	}

	internal static bool IsCustomFieldValuesShadowTable(string tableName)
	{
		if (!("MSP_ASSN_CUSTOM_FIELD_VALUES_SHADOW" == tableName) && !("MSP_PROJ_RES_CUSTOM_FIELD_VALUES_SHADOW" == tableName) && !("MSP_TASK_CUSTOM_FIELD_VALUES_SHADOW" == tableName) && !("MSP_PROJ_CUSTOM_FIELD_VALUES_SHADOW" == tableName))
		{
			return "MSP_RES_CUSTOM_FIELD_VALUES_SHADOW" == tableName;
		}
		return true;
	}
}
