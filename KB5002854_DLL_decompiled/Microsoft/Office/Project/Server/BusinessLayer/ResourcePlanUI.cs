using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal sealed class ResourcePlanUI : BusinessObject
{
	private class RowUpdateLoc : IJsonSerializable
	{
		public string start { get; set; }

		public string end { get; set; }

		public string work { get; set; }

		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, (object)this);
		}
	}

	internal const string intervalPrefix = "Interval";

	public ResourcePlanUI(IPlatformContext context)
		: base(context)
	{
	}

	private bool IsResPlanStale(Guid ProjUid)
	{
		DateTime currentDateTime = PlatformContextUtility.GetCurrentDateTime(_context);
		DateTime toDate = currentDateTime + new TimeSpan(1, 0, 0, 0);
		DateTime fromDate = currentDateTime - new TimeSpan(7, 0, 0, 0);
		QueueConstants.QueueMsgType[] messageTypes = new QueueConstants.QueueMsgType[3]
		{
			QueueConstants.QueueMsgType.ResourcePlanSave,
			QueueConstants.QueueMsgType.ResourcePlanDelete,
			QueueConstants.QueueMsgType.ResourcePlanCheckIn
		};
		QueueConstants.JobState[] jobCompletionStates = new QueueConstants.JobState[2]
		{
			QueueConstants.JobState.ReadyForProcessing,
			QueueConstants.JobState.Processing
		};
		QueueSystem queueSystem = new QueueSystem(_context);
		QueueStatusDataSet queueStatusDataSet = queueSystem.ReadProjectJobStatus(new Guid[1] { ProjUid }, messageTypes, jobCompletionStates, fromDate, toDate, -1, includeWaitTime: false, QueueConstants.SortColumn.QueueEntryTime, QueueConstants.SortOrder.Descending);
		return queueStatusDataSet.Status.Rows.Count > 0;
	}

	public bool WaitForAndCheckOutResourcePlan(Guid ProjUid)
	{
		if (IsResPlanStale(ProjUid))
		{
			return false;
		}
		ResourcePlan resourcePlan = new ResourcePlan(_context);
		resourcePlan.CheckOutResourcePlans(new Guid[1] { ProjUid });
		return true;
	}

	private void AddExtraColumns(GridSerializer serializer, ResourcePlanQueryInfo qinfo)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		IEnumerable<GridColumn> gridColumns = serializer.GridColumns;
		GridColumn[] array = (GridColumn[])(object)new GridColumn[3];
		GridColumn val = new GridColumn();
		val.FieldKey = "ASSN_START_DATE";
		((BaseGridColumn)val).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_START_DATE_COLUMN_CAPTION");
		val.IsVisible = true;
		((BaseGridColumn)val).Width = 70;
		array[0] = val;
		GridColumn val2 = new GridColumn();
		val2.FieldKey = "ASSN_FINISH_DATE";
		((BaseGridColumn)val2).Name = PSResourceManager.PSI.GetString("STATUS_APPROVAL_FINISH_DATE_COLUMN_CAPTION");
		val2.IsVisible = true;
		((BaseGridColumn)val2).Width = 70;
		array[1] = val2;
		GridColumn val3 = new GridColumn();
		val3.FieldKey = "ASSN_WORK";
		((BaseGridColumn)val3).Name = PSResourceManager.PSI.GetString("TIMESHEET_LINE_TOTAL_ROW_HEADER");
		val3.IsVisible = true;
		((BaseGridColumn)val3).Width = 70;
		array[2] = val3;
		serializer.GridColumns = gridColumns.Concat(array);
		serializer.GridFields.Where((GridField f) => f.PropertyTypeId == ConversionType.StartDate.ToString() || f.PropertyTypeId == ConversionType.FinishDate.ToString()).Apply(delegate(GridField f)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			f.Localizer = (ValueLocalizer)((DataRow row, object toConvert) => (row.IsNull("ASSN_WORK") || (decimal)row["ASSN_WORK"] <= 0m) ? string.Empty : qinfo.GetTextConvForRecord(row).Date.ToString(toConvert, DateFormatType.ShortDate));
			f.SerializeLocalizedValue = true;
		});
		serializer.GridFields.Where((GridField f) => f.FieldKey == "ASSN_WORK").Apply(delegate(GridField f)
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected O, but got Unknown
			f.Localizer = (ValueLocalizer)((DataRow row, object toConvert) => qinfo.GetTextConvForRecord(row).ToString(ConversionType.Work, toConvert));
			f.SerializeLocalizedValue = true;
		});
	}

	public string GetResourcePlansForGridJson(JsGridSerializerArguments gridSerializerArgs, Guid viewUid, Guid projUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits)
	{
		DateTime? dateTime = JsonUtility.DeserializeDateTime(dateRangeFrom);
		DateTime? dateTime2 = JsonUtility.DeserializeDateTime(dateRangeTo);
		if (dateTime.HasValue && dateTime2.HasValue)
		{
			dateTime = dateTime.Value.Date;
			dateTime2 = dateTime2.Value.Date.AddDays(1.0);
			if (dateTime > dateTime2)
			{
				_context.Error.AddGeneralErrorTag(83539u, ULSCat.msoulscat_PS_ProjectStatus, "GetResourcePlansForGridJson: Start date cannot occur after finish date.", PSErrorID.GeneralStartDateGTorEQFinishDate);
				return string.Empty;
			}
		}
		else
		{
			dateTime = PlatformContextUtility.GetTodaysDate(_context);
			dateTime2 = dateTime.Value.AddDays(7.0);
		}
		ViewManager viewManager = new ViewManager();
		viewManager.ViewType = ViewConstants.ViewType.RESPLAN;
		PWAViewReportsDataSet viewReportDS = new View(_context).ReadViewWithRetry(ViewConstants.ViewType.RESPLAN, ref viewUid);
		if (!viewManager.InitViewReportInfo(viewReportDS, viewUid, _context.LCID, normalizeCustomFieldNames: true))
		{
			_context.Error.AddGeneralErrorTag(83540u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Failed to Read View", PSErrorID.GeneralInvalidObject);
			return string.Empty;
		}
		Filter filter = viewManager.CreateFilterObject();
		ViewPropertyGroup viewPropertyGroup = new ViewPropertyGroup();
		PropertyManager propertyManager = new PropertyManager();
		propertyManager.Init(viewManager, viewPropertyGroup, new Admin(_context), viewUid.ToString(string.Empty, CultureInfo.InvariantCulture), clearPersistedProperties: false);
		ResourcePlanQueryInfo resourcePlanQueryInfo = new ResourcePlanQueryInfo(_context, filter, projUid, (Microsoft.Office.Project.Server.Library.ResourcePlan.WorkUnits)scaleUnits, dateTime.Value, dateTime2.Value, (RscConst.RateScale)dateRangeUnits);
		if (gridSerializerArgs.SortColumnNames == null && !string.IsNullOrEmpty(viewPropertyGroup.SortBy))
		{
			gridSerializerArgs.SortColumnNames = new string[1] { viewPropertyGroup.SortBy };
			gridSerializerArgs.SortColumnOrders = new bool[1] { viewPropertyGroup.SortByOrder > 0 };
		}
		gridSerializerArgs.SerializeStyles = true;
		gridSerializerArgs.SerializeLookupTableInfo = true;
		ProjectGridSerializerPopulator projectGridSerializerPopulator = new ProjectGridSerializerPopulator(resourcePlanQueryInfo, viewPropertyGroup, gridSerializerArgs);
		projectGridSerializerPopulator.PopulateSerializer();
		GridSerializer serializer = projectGridSerializerPopulator.Serializer;
		serializer.GridColumns = SerializerHelpers.GetGridColumns(resourcePlanQueryInfo, viewPropertyGroup.Fields);
		AddExtraColumns(serializer, resourcePlanQueryInfo);
		SerializerHelpers.UpdateFields(serializer.GridFieldMap, viewPropertyGroup.Fields);
		serializer.EnablePivotedGridPane(resourcePlanQueryInfo.TimephasedColumns);
		serializer.AdditionalParams["PropertyManager"] = propertyManager;
		resourcePlanQueryInfo.GetUtilizationData(out var utilization, out var utilizationDate, out var serializedUtilizationDate);
		serializer.AdditionalParams["Utilization"] = utilization;
		serializer.AdditionalParams["UtilizationDate"] = serializedUtilizationDate;
		TextConverter textConverter = new TextConverter(_context);
		serializer.AdditionalParams["LocalizedFromDate"] = textConverter.Date.ToString(dateTime, DateFormatType.ShortDate);
		serializer.AdditionalParams["LocalizedToDate"] = textConverter.Date.ToString(dateTime2.Value.Date.AddDays(-1.0), DateFormatType.ShortDate);
		serializer.AdditionalParams["LocalizedUtilizationDate"] = (utilizationDate.HasValue ? textConverter.Date.ToString(utilizationDate.Value, DateFormatType.ShortDate) : string.Empty);
		return Serializer.Shared.SerializeToJson((object)serializer);
	}

	private ResourcePlanDataSet ReadDataSetForSave(ResourcePlan rpbo, Guid ProjUid, Guid viewUid, DateTime dateRangeFrom, DateTime dateRangeTo, RscConst.RateScale dateRangeUnits, bool isFTE)
	{
		ViewManager viewManager = new ViewManager();
		viewManager.ViewType = ViewConstants.ViewType.RESPLAN;
		if (!viewManager.InitViewReportInfo(new View(_context).ReadView(viewUid), viewUid, _context.LCID, normalizeCustomFieldNames: true))
		{
			_context.Error.AddGeneralErrorTag(83541u, ULSCat.msoulscat_PS_PortfolioStrategyPlanner, "Failed to Read View", PSErrorID.GeneralInvalidObject);
			return null;
		}
		Filter filter = viewManager.CreateFilterObject();
		filter.Fields.Add(new Filter.Field(FilterDal.ResourcePlanResourceViewQuery.ViewName, "ASSN_START_DATE"));
		filter.Fields.Add(new Filter.Field(FilterDal.ResourcePlanResourceViewQuery.ViewName, "ASSN_FINISH_DATE"));
		filter.Fields.Add(new Filter.Field(FilterDal.ResourcePlanResourceViewQuery.ViewName, "ASSN_WORK"));
		return rpbo.ReadResourcePlan(filter.GetXml(), ProjUid, dateRangeFrom, dateRangeTo, (short)dateRangeUnits, isFTE, autoCheckOut: false);
	}

	private static bool CheckIsCustomFieldRequired(DataTable cfValues, CustomFieldDataSet.CustomFieldsRow cfDef, object cfValue)
	{
		if (!cfDef.IsMD_PROP_IS_REQUIREDNull() && cfDef.MD_PROP_IS_REQUIRED && cfValue == null)
		{
			if (!cfDef.IsMD_PROP_DEPARTMENT_UIDNull())
			{
				return !DepartmentExistsInResourceCFs(cfValues, cfDef.MD_PROP_DEPARTMENT_UID);
			}
			return false;
		}
		return true;
	}

	private static bool DepartmentExistsInResourceCFs(DataTable cfValues, Guid departmentUid)
	{
		foreach (DataRow row in cfValues.Rows)
		{
			if ((Guid)row["MD_PROP_UID"] == CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID && (Guid)row["CODE_VALUE"] == departmentUid)
			{
				return true;
			}
		}
		return false;
	}

	private void ExtractCustomFields(List<Tuple<Guid, Guid, Prop>> cfChanges, ResourcePlanDataSet resPlanDS, Guid ProjUid)
	{
		CustomFields customFields = new CustomFields(_context);
		CustomFieldDataSet customFieldDataSet = customFields.ReadCustomFields(string.Empty, autoCheckOut: false);
		LookupTable lookupTable = new LookupTable(_context);
		List<Guid> list = new List<Guid>();
		foreach (Tuple<Guid, Guid, Prop> cfChange in cfChanges)
		{
			Guid item = cfChange.Item2;
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldDataSet.CustomFields.FindByMD_PROP_UID(item);
			if (customFieldsRow != null && !customFieldsRow.IsMD_LOOKUP_TABLE_UIDNull())
			{
				list.Add(customFieldsRow.MD_LOOKUP_TABLE_UID);
			}
		}
		LookupTableDataSet lookupTableDataSet = null;
		if (list.Count > 0)
		{
			lookupTableDataSet = lookupTable.ReadLookupTablesByUids(list.ToArray(), autoCheckOut: false, _context.LCID);
		}
		DataView dataView = resPlanDS.PlanAssignmentCustomFields.AsDataView();
		dataView.Sort = "ASSN_UID,MD_PROP_UID";
		foreach (Tuple<Guid, Guid, Prop> cfChange2 in cfChanges)
		{
			Guid item2 = cfChange2.Item1;
			Guid item3 = cfChange2.Item2;
			Prop item4 = cfChange2.Item3;
			object obj = (item4.HasDataValue ? item4.DataValue : null);
			string s = (item4.HasLocalizedValue ? item4.LocalizedValue : string.Empty);
			CustomFieldDataSet.CustomFieldsRow customFieldsRow2 = customFieldDataSet.CustomFields.FindByMD_PROP_UID(item3);
			if (!CheckIsCustomFieldRequired(customFieldDataSet.CustomFields, customFieldsRow2, obj))
			{
				continue;
			}
			if (customFieldsRow2.IsMD_LOOKUP_TABLE_UIDNull())
			{
				int num = dataView.Find(new object[2] { item2, customFieldsRow2.MD_PROP_UID_SECONDARY });
				ResourcePlanDataSet.PlanAssignmentCustomFieldsRow planAssignmentCustomFieldsRow = null;
				if (num >= 0)
				{
					planAssignmentCustomFieldsRow = (ResourcePlanDataSet.PlanAssignmentCustomFieldsRow)dataView[num].Row;
				}
				else if (obj != null)
				{
					planAssignmentCustomFieldsRow = resPlanDS.PlanAssignmentCustomFields.NewPlanAssignmentCustomFieldsRow();
					planAssignmentCustomFieldsRow.MD_PROP_UID = customFieldsRow2.MD_PROP_UID_SECONDARY;
					planAssignmentCustomFieldsRow.FIELD_TYPE_ENUM = customFieldsRow2.MD_PROP_TYPE_ENUM;
					planAssignmentCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
					planAssignmentCustomFieldsRow.PROJ_UID = ProjUid;
					planAssignmentCustomFieldsRow.ASSN_UID = item2;
					resPlanDS.PlanAssignmentCustomFields.AddPlanAssignmentCustomFieldsRow(planAssignmentCustomFieldsRow);
				}
				if (obj != null && planAssignmentCustomFieldsRow != null)
				{
					TextConverter textConverter = new TextConverter(_context);
					switch ((CustomField.Type)planAssignmentCustomFieldsRow.FIELD_TYPE_ENUM)
					{
					case CustomField.Type.TEXT:
					{
						string text = (string)obj;
						if (planAssignmentCustomFieldsRow.IsTEXT_VALUENull() || planAssignmentCustomFieldsRow.TEXT_VALUE != text)
						{
							planAssignmentCustomFieldsRow.TEXT_VALUE = text;
						}
						break;
					}
					case CustomField.Type.NUMBER:
						if (obj is double)
						{
							decimal num3 = System.Convert.ToDecimal(obj);
							if (planAssignmentCustomFieldsRow.IsNUM_VALUENull() || planAssignmentCustomFieldsRow.NUM_VALUE != num3)
							{
								planAssignmentCustomFieldsRow.NUM_VALUE = num3;
							}
						}
						break;
					case CustomField.Type.DURATION:
					{
						if (textConverter.Duration.TryParse(s, out var result, out var _, out var type) && !((double)result < -1.0 * ValidationConst.MaxProjectDuration) && !((double)result > ValidationConst.MaxProjectDuration) && (planAssignmentCustomFieldsRow.IsDUR_VALUENull() || planAssignmentCustomFieldsRow.DUR_VALUE != result || planAssignmentCustomFieldsRow.IsDUR_FMTNull() || planAssignmentCustomFieldsRow.DUR_FMT != (byte)type))
						{
							planAssignmentCustomFieldsRow.DUR_VALUE = result;
							planAssignmentCustomFieldsRow.DUR_FMT = (byte)type;
						}
						break;
					}
					case CustomField.Type.COST:
						if (obj is double || obj is decimal)
						{
							decimal num2 = System.Convert.ToDecimal(obj);
							if (!(num2 < ValidationConst.MinProjectCost) && !(num2 > ValidationConst.MaxProjectCost) && (planAssignmentCustomFieldsRow.IsNUM_VALUENull() || planAssignmentCustomFieldsRow.NUM_VALUE != num2))
							{
								planAssignmentCustomFieldsRow.NUM_VALUE = num2;
							}
						}
						break;
					case CustomField.Type.DATE:
						if (obj is DateTime && !((DateTime)obj < ValidationConst.MinProjectDate) && !((DateTime)obj > ValidationConst.MaxProjectDate) && (planAssignmentCustomFieldsRow.IsDATE_VALUENull() || planAssignmentCustomFieldsRow.DATE_VALUE != (DateTime)obj))
						{
							planAssignmentCustomFieldsRow.DATE_VALUE = (DateTime)obj;
						}
						break;
					case CustomField.Type.FLAG:
						if (obj is bool && (planAssignmentCustomFieldsRow.IsFLAG_VALUENull() || planAssignmentCustomFieldsRow.FLAG_VALUE != (bool)obj))
						{
							planAssignmentCustomFieldsRow.FLAG_VALUE = (bool)obj;
						}
						break;
					}
				}
				else
				{
					planAssignmentCustomFieldsRow?.Delete();
				}
				continue;
			}
			HashSet<Guid> hashSet;
			if (obj == null)
			{
				hashSet = new HashSet<Guid>();
			}
			else if (obj is List<Guid>)
			{
				hashSet = new HashSet<Guid>((List<Guid>)obj);
			}
			else
			{
				HashSet<Guid> hashSet2 = new HashSet<Guid>();
				hashSet2.Add((Guid)obj);
				hashSet = hashSet2;
			}
			List<Guid> list2 = new List<Guid>();
			List<Guid> list3 = new List<Guid>();
			DataRowView[] array = dataView.FindRows(new object[2] { item2, customFieldsRow2.MD_PROP_UID_SECONDARY });
			if (array != null)
			{
				DataRowView[] array2 = array;
				foreach (DataRowView dataRowView in array2)
				{
					ResourcePlanDataSet.PlanAssignmentCustomFieldsRow planAssignmentCustomFieldsRow2 = (ResourcePlanDataSet.PlanAssignmentCustomFieldsRow)dataRowView.Row;
					if (!hashSet.Contains(planAssignmentCustomFieldsRow2.CODE_VALUE))
					{
						list2.Add(planAssignmentCustomFieldsRow2.CODE_VALUE);
						planAssignmentCustomFieldsRow2.Delete();
					}
					else
					{
						list3.Add(planAssignmentCustomFieldsRow2.CODE_VALUE);
					}
				}
			}
			if (obj == null)
			{
				continue;
			}
			foreach (Guid item5 in hashSet)
			{
				if (!list3.Contains(item5) && !list2.Contains(item5) && lookupTableDataSet != null && lookupTableDataSet.LookupTableTrees.FindByLT_STRUCT_UID(item5) != null)
				{
					ResourcePlanDataSet.PlanAssignmentCustomFieldsRow planAssignmentCustomFieldsRow3 = resPlanDS.PlanAssignmentCustomFields.NewPlanAssignmentCustomFieldsRow();
					planAssignmentCustomFieldsRow3.MD_PROP_UID = customFieldsRow2.MD_PROP_UID_SECONDARY;
					planAssignmentCustomFieldsRow3.FIELD_TYPE_ENUM = customFieldsRow2.MD_PROP_TYPE_ENUM;
					planAssignmentCustomFieldsRow3.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
					planAssignmentCustomFieldsRow3.CODE_VALUE = item5;
					planAssignmentCustomFieldsRow3.PROJ_UID = ProjUid;
					planAssignmentCustomFieldsRow3.ASSN_UID = item2;
					resPlanDS.PlanAssignmentCustomFields.AddPlanAssignmentCustomFieldsRow(planAssignmentCustomFieldsRow3);
				}
			}
		}
	}

	private bool UpdateDataSet(ResourcePlanDataSet resPlanDS, NormalizedGridChangeList changes, Guid ProjUid, ResourcePlanConst.UtilizationType utilization, DateTime? utilizationDate, TextConverter tc, bool isFTE)
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Invalid comparison between Unknown and I4
		ResourcePlanDataSet.UtilizationRow utilizationRow = (ResourcePlanDataSet.UtilizationRow)resPlanDS.Utilization.Rows[0];
		utilizationRow.RESPLAN_UTILIZATION_TYPE = (int)utilization;
		if (utilization == ResourcePlanConst.UtilizationType.s_utilization_from_both && utilizationDate.HasValue)
		{
			utilizationRow.RESPLAN_UTILIZATION_DATE = utilizationDate.Value;
		}
		else
		{
			utilizationRow.SetRESPLAN_UTILIZATION_DATENull();
		}
		List<Tuple<Guid, Guid, Prop>> list = new List<Tuple<Guid, Guid, Prop>>();
		DataView dataView = resPlanDS.PlanResources.AsDataView();
		dataView.Sort = "ASSN_UID";
		foreach (Change change in changes)
		{
			foreach (Update update in change.Updates)
			{
				if ((int)update.Type != 2)
				{
					_context.Error.AddGeneralErrorTag(83542u, ULSCat.msoulscat_PS_ProjectStatus, "Only updates to resource plans are allowed.", PSErrorID.GeneralInvalidOperation);
					return false;
				}
				PropUpdate val = (PropUpdate)(object)((update is PropUpdate) ? update : null);
				string fieldKey = val.FieldKey;
				Guid guid = (Guid)((Update)val).RecordKey;
				int num = dataView.Find(guid);
				if (num >= 0 && val.NewProp.HasDataValue)
				{
					Guid result;
					if (fieldKey.StartsWith("Interval", StringComparison.Ordinal))
					{
						int ordinal = resPlanDS.PlanResources.Columns[fieldKey].Ordinal;
						ResourcePlanDataSet.PlanResourcesRow planResourcesRow = (ResourcePlanDataSet.PlanResourcesRow)dataView[num].Row;
						planResourcesRow[ordinal] = val.NewProp.DataValue;
					}
					else if (fieldKey == "ASSN_BOOKING_TYPE")
					{
						ResourcePlanDataSet.PlanResourcesRow planResourcesRow = (ResourcePlanDataSet.PlanResourcesRow)dataView[num].Row;
						planResourcesRow.ASSN_BOOKING_TYPE = System.Convert.ToByte(val.NewProp.DataValue);
					}
					else if (Guid.TryParse(fieldKey, out result))
					{
						list.Add(new Tuple<Guid, Guid, Prop>(guid, result, val.NewProp));
					}
				}
			}
		}
		if (list.Count > 0)
		{
			ExtractCustomFields(list, resPlanDS, ProjUid);
		}
		return true;
	}

	public string SaveResourcePlans(string ChangesJson, Guid ProjUid, Guid ViewUid, int Utilization, string UtilizationDate, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits, bool publish)
	{
		DateTime? dateTime = JsonUtility.DeserializeDateTime(dateRangeFrom);
		DateTime? dateTime2 = JsonUtility.DeserializeDateTime(dateRangeTo);
		DateTime? utilizationDate = JsonUtility.DeserializeDateTime(UtilizationDate);
		if (dateTime.HasValue && dateTime2.HasValue)
		{
			dateTime = dateTime.Value.Date;
			dateTime2 = dateTime2.Value.Date;
			if (dateTime > dateTime2)
			{
				_context.Error.AddGeneralErrorTag(83543u, ULSCat.msoulscat_PS_ProjectStatus, "SaveResourcePlans: Start date cannot occur after finish date.", PSErrorID.GeneralStartDateGTorEQFinishDate);
				return string.Empty;
			}
			if (Utilization == 2 && !utilizationDate.HasValue)
			{
				_context.Error.AddGeneralErrorTag(83545u, ULSCat.msoulscat_PS_ProjectStatus, "SaveResourcePlans: Invalid project plan utilization date.", PSErrorID.GeneralDateNotValid);
				return string.Empty;
			}
			TextConverter textConverter = ResourcePlanQueryInfo.MakeTextConverter(_context, ProjUid, (Microsoft.Office.Project.Server.Library.ResourcePlan.WorkUnits)scaleUnits);
			if (textConverter == null)
			{
				_context.Error.AddGeneralErrorTag(598475u, ULSCat.msoulscat_PS_ProjectStatus, "SaveResourcePlans: Error in creating TextConverter", PSErrorID.ResourcePlanSaveFailure);
				return string.Empty;
			}
			NormalizedGridChangeList normalizedGridChangeList = new NormalizedGridChangeList(_context, ViewConstants.ViewType.RESPLAN, textConverter);
			normalizedGridChangeList.PopulateFromJson(ChangesJson, delegate(object recordKey, string fieldKey)
			{
				if (!fieldKey.StartsWith("Interval", StringComparison.Ordinal))
				{
					return (ConversionType?)null;
				}
				return (scaleUnits == 2) ? new ConversionType?(ConversionType.Number) : new ConversionType?(ConversionType.Work);
			});
			bool flag = scaleUnits == 2;
			ResourcePlan resourcePlan = new ResourcePlan(_context);
			ResourcePlanDataSet resourcePlanDataSet = ReadDataSetForSave(resourcePlan, ProjUid, ViewUid, dateTime.Value, dateTime2.Value, (RscConst.RateScale)dateRangeUnits, flag);
			if (resourcePlanDataSet == null)
			{
				return string.Empty;
			}
			if (!UpdateDataSet(resourcePlanDataSet, normalizedGridChangeList, ProjUid, (ResourcePlanConst.UtilizationType)Utilization, utilizationDate, textConverter, flag))
			{
				return string.Empty;
			}
			Guid guid;
			Guid jobUid = (guid = PSUtility.NewSequentialUid());
			resourcePlan.QueueUpdateResourcePlan(ProjUid, resourcePlanDataSet, flag, autoCheckIn: false, jobUid);
			if (publish)
			{
				guid = PSUtility.NewSequentialUid();
				resourcePlan.QueuePublishResourcePlan(ProjUid, guid);
			}
			Dictionary<string, object> dictionary = new Dictionary<string, object>(2);
			dictionary.Add("SaveJobUid", guid);
			Dictionary<string, object> toSerialize = dictionary;
			return SerializerHelpers.SerializeWithoutCompressedGuids(toSerialize);
		}
		_context.Error.AddGeneralErrorTag(83544u, ULSCat.msoulscat_PS_ProjectStatus, "SaveResourcePlans: Invalid date(s).", PSErrorID.GeneralDateNotValid);
		return string.Empty;
	}

	public string ReadResourcePlansCalcData(Guid ProjUid, Guid ViewUid, string dateRangeFrom, string dateRangeTo, int scaleUnits, int dateRangeUnits)
	{
		DateTime? dateTime = JsonUtility.DeserializeDateTime(dateRangeFrom);
		DateTime? dateTime2 = JsonUtility.DeserializeDateTime(dateRangeTo);
		if (dateTime.HasValue && dateTime2.HasValue)
		{
			dateTime = dateTime.Value.Date;
			dateTime2 = dateTime2.Value.Date;
			if (dateTime > dateTime2)
			{
				_context.Error.AddGeneralErrorTag(603555u, ULSCat.msoulscat_PS_ProjectStatus, "ReadResourcePlansCalcData: Start date cannot occur after finish date.", PSErrorID.GeneralStartDateGTorEQFinishDate);
				return string.Empty;
			}
			bool isFTE = scaleUnits == 2;
			ResourcePlan rpbo = new ResourcePlan(_context);
			ResourcePlanDataSet resourcePlanDataSet = ReadDataSetForSave(rpbo, ProjUid, ViewUid, dateTime.Value, dateTime2.Value, (RscConst.RateScale)dateRangeUnits, isFTE);
			TextConverter textConverter = ResourcePlanQueryInfo.MakeTextConverter(_context, ProjUid, (Microsoft.Office.Project.Server.Library.ResourcePlan.WorkUnits)scaleUnits);
			Dictionary<Guid, RowUpdateLoc> dictionary = new Dictionary<Guid, RowUpdateLoc>(resourcePlanDataSet.PlanResources.Count);
			foreach (ResourcePlanDataSet.PlanResourcesRow row in resourcePlanDataSet.PlanResources.Rows)
			{
				dictionary.Add(row.ASSN_UID, new RowUpdateLoc
				{
					start = (row.IsASSN_WORKNull() ? string.Empty : textConverter.Date.ToString(row.ASSN_START_DATE, DateFormatType.ShortDate)),
					end = (row.IsASSN_WORKNull() ? string.Empty : textConverter.Date.ToString(row.ASSN_FINISH_DATE, DateFormatType.ShortDate)),
					work = textConverter.ToString(ConversionType.Work, row.ASSN_WORK)
				});
			}
			Dictionary<string, object> dictionary2 = new Dictionary<string, object>(1);
			dictionary2.Add("RowUpdates", dictionary);
			return SerializerHelpers.SerializeWithoutCompressedGuids(dictionary2);
		}
		_context.Error.AddGeneralErrorTag(603584u, ULSCat.msoulscat_PS_ProjectStatus, "ReadResourcePlansCalcData: Invalid date(s).", PSErrorID.GeneralDateNotValid);
		return string.Empty;
	}
}
