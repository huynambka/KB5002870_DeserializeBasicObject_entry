using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class TeamTasksQueryInfo : FilterDalQueryInfo
{
	private Statusing _statusing;

	private TextConverter _textConv;

	private static List<FieldDataElement> _requiredAssignmentFields;

	public static readonly TeamTasksQueryInfoMissingFields _missingFields = new TeamTasksQueryInfoMissingFields();

	private static Dictionary<string, string> _tableNamesMap;

	private IDictionary<ImportantColumn, string> _importantColumnMap;

	public override string SQLName => "MSP_ASSIGNMENTS_SAVED";

	public override IList<FieldDataElement> RequiredFields
	{
		get
		{
			if (_requiredAssignmentFields == null)
			{
				List<FieldDataElement> list = new List<FieldDataElement>();
				list.Add(new FieldDataElement(Name, "TASK_UID", sendLocalized: false, ConversionType.Guid));
				list.Add(new FieldDataElement(Name, "TASK_NAME", sendLocalized: true, ConversionType.String));
				list.Add(new FieldDataElement(Name, "PROJ_UID", sendLocalized: false, ConversionType.Guid));
				list.Add(new FieldDataElement(Name, "PROJ_NAME", sendLocalized: true, ConversionType.String));
				list.Add(new FieldDataElement(Name, "ASSN_UID", sendLocalized: false, ConversionType.Guid));
				list.Add(new FieldDataElement(Name, "RES_UID", sendLocalized: false, ConversionType.Guid));
				list.Add(new FieldDataElement(Name, "RES_NAME", sendLocalized: true, ConversionType.String));
				list.Add(new FieldDataElement(Name, "ASSN_START_DATE", sendLocalized: false, ConversionType.Date));
				list.Add(new FieldDataElement(Name, "ASSN_FINISH_DATE", sendLocalized: false, ConversionType.Date));
				list.Add(new FieldDataElement(Name, "ASSN_PCT_WORK_COMPLETE", sendLocalized: false, ConversionType.Percent));
				list.Add(new FieldDataElement(Name, "RES_IS_TEAM", sendLocalized: false, ConversionType.YesNo));
				list.Add(new FieldDataElement(Name, "TASK_PUBLISHED_UID", sendLocalized: false, ConversionType.Guid));
				_requiredAssignmentFields = list;
			}
			return _requiredAssignmentFields;
		}
	}

	public override FilterDalQueryInfoMissingFields MissingFields => _missingFields;

	protected override Guid? FilterCategoryPermission => null;

	protected override IEnumerable<Guid> FilterObjects => null;

	protected override FilterDal.SelectQuery[] QueryTemplates => new FilterDal.SelectQuery[2]
	{
		FilterDal.AssignmentsViewQuery.CreateInstance(base.Store, base.Context.Dal),
		FilterDal.AssignmentCustomFieldsViewQuery.CreateInstance(base.Store, useSavedStore: true, base.Context.Dal)
	};

	protected override Dictionary<string, string> TableNamesMap
	{
		get
		{
			if (_tableNamesMap == null)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("ResourceAssignment", FilterDal.AssignmentsViewQuery.ViewName);
				dictionary.Add("ResourceAssignmentCustomFields", FilterDal.AssignmentCustomFieldsViewQuery.ViewName);
				_tableNamesMap = dictionary;
			}
			return _tableNamesMap;
		}
	}

	protected override FilterDal.JoinClause[] Joins => null;

	public override bool UseSecondaryCustomFieldUid => true;

	public override string Name => "ResourceAssignment";

	public override IDictionary<ImportantColumn, string> ImportantColumnNames
	{
		get
		{
			if (_importantColumnMap == null)
			{
				_importantColumnMap = new Dictionary<ImportantColumn, string>
				{
					{
						ImportantColumn.Key,
						"ASSN_UID"
					},
					{
						ImportantColumn.OutlineText,
						"TASK_NAME"
					},
					{
						ImportantColumn.Start,
						"ASSN_START_DATE"
					},
					{
						ImportantColumn.Finish,
						"ASSN_FINISH_DATE"
					}
				};
			}
			return _importantColumnMap;
		}
	}

	public override bool HierarchyEnabled => false;

	public override bool GanttEnabled => false;

	public override bool LinksEnabled => false;

	public override FieldOrderCollection DefaultSort => new FieldOrderCollection((IEnumerable<string>)new string[1] { "TASK_NAME" });

	public override string CustomFieldTableName => "ResourceAssignmentCustomFields";

	public TeamTasksQueryInfo(IPlatformContext context, Statusing bo, TextConverter textConv, Filter filter)
		: base(context, filter)
	{
		_statusing = bo;
		_textConv = textConv;
		_textConv.Cost.MultiplierEnabled = false;
	}

	protected override DataSet InstantiateDataSet()
	{
		return new ResourceAssignmentDataSet();
	}

	protected override Filter.FieldCollection GetFieldsForQuery(Filter.FieldCollection filterFields)
	{
		filterFields = base.GetFieldsForQuery(filterFields);
		Filter.FieldBase fieldBase = filterFields.Where((Filter.FieldBase field) => string.Equals(field.FieldName, "AssignmentProcessStatus", StringComparison.OrdinalIgnoreCase)).FirstOrDefault();
		if (fieldBase != null)
		{
			filterFields.Remove(fieldBase);
		}
		return filterFields;
	}

	public override TextConverter GetTextConvForRecord(DataRow row)
	{
		return _textConv;
	}

	public override ConversionType GetConversionType(string fieldName)
	{
		ConversionType? fieldConversionType = base.Context.GetFieldConversionType(fieldName, ViewConstants.ViewType.RESTEAM);
		if (!fieldConversionType.HasValue)
		{
			return ConversionType.String;
		}
		return fieldConversionType.Value;
	}

	public override CustomFieldDefinitionCollection LoadCustomFieldDefinitions(IEnumerable<Guid> mdPropUids)
	{
		return new CustomFieldUtility(base.Context, base.Store).LoadCustomFieldDefinitionsForProjects(base.ProjectUids, mdPropUids);
	}

	public override DataSet Query()
	{
		ResourceAssignmentDataSet resourceAssignmentDataSet = base.Query() as ResourceAssignmentDataSet;
		resourceAssignmentDataSet.ResourceAssignment.Columns.Add("AssignmentProcessStatus", typeof(string));
		DelegationDataSet delegationDataSet = base.Context.Dal.Operational.Statusing.ReadAssignmentsForDelegation(base.Context.ResId, 2, Guid.Empty);
		HashSet<Guid> tasksToRemove = new HashSet<Guid>();
		HashSet<Guid> taskUids = (from dr in resourceAssignmentDataSet.ResourceAssignment.Rows.OfType<DataRow>()
			select dr.GetValue<Guid>("TASK_PUBLISHED_UID")).Distinct().ToSet();
		HashSet<Guid> hashSet = new HashSet<Guid>();
		hashSet.Add(base.Context.ResId);
		DataSet resourcesAssignmentsForTasks = base.Context.Dal.Operational.Statusing.GetResourcesAssignmentsForTasks(taskUids, hashSet);
		foreach (DataRow row in resourcesAssignmentsForTasks.Tables[0].Rows)
		{
			tasksToRemove.Add(row.GetValue<Guid>("TASK_PUBLISHED_UID"));
		}
		Guid[] assignableUids = (from dr in delegationDataSet.DelegatableAssignments.OfType<DelegationDataSet.DelegatableAssignmentsRow>()
			select dr.ASSN_UID).Distinct().ToArray();
		(from dr in resourceAssignmentDataSet.ResourceAssignment.OfType<ResourceAssignmentDataSet.ResourceAssignmentRow>()
			where !assignableUids.Contains(dr.ASSN_UID) || dr.RES_UID == base.Context.ResId || tasksToRemove.Contains(dr.GetValue<Guid>("TASK_PUBLISHED_UID"))
			select dr).Apply(delegate(ResourceAssignmentDataSet.ResourceAssignmentRow dr)
		{
			dr.Delete();
		});
		resourceAssignmentDataSet.AcceptChanges();
		base.ProjectUids = new HashSet<Guid>(from dr in resourceAssignmentDataSet.Tables[Name].Rows.OfType<DataRow>()
			select (Guid)dr["PROJ_UID"]);
		ConversionTypeManager.ConvertCostColumns(resourceAssignmentDataSet.ResourceAssignment, toInternal: false, base.Context, ViewType);
		ConversionTypeManager.ConvertCustomFieldCosts(resourceAssignmentDataSet.ResourceAssignmentCustomFields, toInternal: false);
		return resourceAssignmentDataSet;
	}
}
