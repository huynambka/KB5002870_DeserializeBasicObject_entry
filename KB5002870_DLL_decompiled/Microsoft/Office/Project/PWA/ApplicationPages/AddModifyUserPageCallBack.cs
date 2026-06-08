using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

internal class AddModifyUserPageCallBack : PJServerCallBack
{
	private Guid _resourceUid;

	private ResourceDataSet _resource;

	private ResourceAuthorizationDataSet _user;

	private DateTime _today;

	private string g_BulkEditUids = "";

	private bool _isBulkEdit;

	private bool _create;

	protected override void ProcessRequest()
	{
		_today = PJUtility.GetTodaysLocalDate();
		g_BulkEditUids = GetInputAsString("idBulkEditUids");
		if (string.IsNullOrEmpty(g_BulkEditUids))
		{
			ExtractFormValues();
			PerformPSIAction();
			return;
		}
		_isBulkEdit = true;
		string[] array = g_BulkEditUids.Split(',');
		_resource = new ResourceDataSet();
		_resource.Merge(ReadBulkEditResources(array), preserveChanges: false, MissingSchemaAction.Add);
		CustomFieldDataSet customFieldDataSet = base.PjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByEntity(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId));
		LookupTableDataSet lookupTableDataSetFromResourceCustomFieldDataSet = GetLookupTableDataSetFromResourceCustomFieldDataSet(customFieldDataSet, base.PjContext);
		for (int i = 0; i < array.Length; i++)
		{
			PrepareOneResourceDataSetForBulkEdit(_resource, (CustomFieldDataSet)customFieldDataSet.Copy(), new Guid(array[i]), i == 0);
		}
		PrepareResourcesForShadowInsertion(_resource, lookupTableDataSetFromResourceCustomFieldDataSet);
		PerformPSIAction();
	}

	private ResourceDataSet ReadBulkEditResources(string[] bulkEditUids)
	{
		ResourceDataSet resourceDataSet = new ResourceDataSet();
		Filter filter = new Filter();
		filter.FilterTableName = resourceDataSet.Resources.TableName;
		foreach (DataColumn column in resourceDataSet.Resources.Columns)
		{
			filter.Fields.Add(new Filter.Field(resourceDataSet.Resources.TableName, column.ColumnName));
		}
		foreach (DataColumn column2 in resourceDataSet.ResourceCustomFields.Columns)
		{
			filter.Fields.Add(new Filter.Field(resourceDataSet.ResourceCustomFields.TableName, column2.ColumnName));
		}
		for (int i = 0; i < bulkEditUids.Length; i++)
		{
			Filter.FieldOperator fieldOperator = new Filter.FieldOperator(Filter.FieldOperationType.Equal, "RES_UID", bulkEditUids[i]);
			if (filter.Criteria == null)
			{
				filter.Criteria = fieldOperator;
				continue;
			}
			filter.Criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.Or, filter.Criteria, fieldOperator);
		}
		return base.PjContext.PSI.ResourceWebService.ReadResources(filter.GetXml(), autoCheckOut: false);
	}

	protected void ExtractFormValues()
	{
		try
		{
			string inputAsString = GetInputAsString("idResourceUid");
			string inputAsString2 = GetInputAsString("idResourceXml");
			string inputAsString3 = GetInputAsString("idWindowsAcct");
			string inputAsString4 = GetInputAsString("idPermissionsXml");
			string inputAsString5 = GetInputAsString("idGlobalPermissionsXml");
			string inputAsString6 = GetInputAsString("idResCustomFieldsXml");
			string inputAsString7 = GetInputAsString("idGroups");
			string inputAsString8 = GetInputAsString("idCategories");
			string inputAsString9 = GetInputAsString("idResHireDate");
			string inputAsString10 = GetInputAsString("idResTerminationDate");
			string inputAsString11 = GetInputAsString("idBaseCalendar");
			string inputAsString12 = GetInputAsString("idResHireDateOriginal");
			string inputAsString13 = GetInputAsString("idResTerminationDateOriginal");
			string inputAsString14 = GetInputAsString("idIsAdding");
			bool inputAsBoolean = GetInputAsBoolean("idIgnoreUser");
			string inputAsString15 = GetInputAsString("idResRatesXml");
			string inputAsString16 = GetInputAsString("idResAvailXml");
			string inputAsString17 = GetInputAsString("idStandardRate");
			string inputAsString18 = GetInputAsString("idStandardRateOriginal");
			string inputAsString19 = GetInputAsString("idOvertimeRate");
			string inputAsString20 = GetInputAsString("idOvertimeRateOriginal");
			string inputAsString21 = GetInputAsString("idMaximumUnits");
			string inputAsString22 = GetInputAsString("idMaximumUnitsOriginal");
			string inputAsString23 = GetInputAsString("idCostPerUseValue");
			string inputAsString24 = GetInputAsString("idCostPerUseValueOriginal");
			Guid inputAsGuid = GetInputAsGuid("idAdGuid");
			_create = inputAsString14 == true.ToString();
			_resourceUid = new Guid(inputAsString);
			if (!string.IsNullOrEmpty(inputAsString2))
			{
				_resource = new ResourceDataSet();
				using StringReader reader = new StringReader(inputAsString2);
				_resource.Resources.ReadXml(reader);
			}
			ResourceDataSet.ResourcesRow resourcesRow = _resource.Resources[0];
			if (!string.IsNullOrEmpty(inputAsString3) && !inputAsBoolean)
			{
				PJUtility.SendTraceTag(5771914u, ULSCat.msoulscat_PS_ProjectResource, ULSTraceLevel.Medium, "AddModifyUser picker ResolvedEntities: {0}", PIIUtility.FormatForPIIScrub(inputAsString3));
				_user = new ResourceAuthorizationDataSet();
				ResourceAuthorizationDataSet.ResourcesRow resourcesRow2 = _user.Resources.NewResourcesRow();
				resourcesRow2.RES_UID = _resourceUid;
				resourcesRow2.WRES_ACCOUNT = inputAsString3;
				_resource.Resources.WRES_ACCOUNTColumn.ReadOnly = false;
				resourcesRow.SetWRES_ACCOUNTNull();
				_resource.Resources.WRES_ACCOUNTColumn.ReadOnly = true;
				if (inputAsGuid != Guid.Empty)
				{
					resourcesRow2.WRES_AD_GUID = inputAsGuid;
				}
				_user.Resources.AddResourcesRow(resourcesRow2);
				if (!_create)
				{
					resourcesRow2.AcceptChanges();
					resourcesRow2.SetModified();
				}
			}
			TextConverter textConverter = new TextConverter(base.PjContext);
			string serverCurrency = PJContext.Current.ServerCurrency;
			textConverter.SetCurrency(serverCurrency);
			if (!inputAsString12.Equals(inputAsString9, StringComparison.Ordinal))
			{
				if (!string.IsNullOrEmpty(inputAsString9))
				{
					if (textConverter.Date.TryParse(inputAsString9, MissingTimeAction.None, out var result))
					{
						resourcesRow.RES_HIRE_DATE = result;
					}
					else
					{
						AppendErrorList(2070.ToString(CultureInfo.InvariantCulture));
					}
				}
				else
				{
					resourcesRow.SetRES_HIRE_DATENull();
				}
			}
			if (!inputAsString13.Equals(inputAsString10, StringComparison.Ordinal))
			{
				if (!string.IsNullOrEmpty(inputAsString10))
				{
					if (textConverter.Date.TryParse(inputAsString10, MissingTimeAction.None, out var result2))
					{
						resourcesRow.RES_TERMINATION_DATE = result2;
					}
					else
					{
						AppendErrorList(2071.ToString(CultureInfo.InvariantCulture));
					}
				}
				else
				{
					resourcesRow.SetRES_TERMINATION_DATENull();
				}
			}
			if (!string.IsNullOrEmpty(inputAsString11))
			{
				resourcesRow.BaseCalendarUniqueId = new Guid(inputAsString11);
			}
			RemoveInappropriateResFields(resourcesRow);
			SetBlankFieldsNull(resourcesRow);
			if (!string.IsNullOrEmpty(inputAsString6))
			{
				using StringReader reader2 = new StringReader(inputAsString6);
				_resource.ResourceCustomFields.ReadXml(reader2);
			}
			if (_user != null || !_create)
			{
				_resource.AcceptChanges();
				resourcesRow.RES_NAME = resourcesRow.RES_NAME;
			}
			ResourceDataSet.ResourceCustomFieldsRow[] resourceCustomFieldsRows = resourcesRow.GetResourceCustomFieldsRows();
			ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow = null;
			ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow2 = null;
			ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow3 = null;
			List<ResourceDataSet.ResourceCustomFieldsRow> list = new List<ResourceDataSet.ResourceCustomFieldsRow>();
			ResourceDataSet.ResourceCustomFieldsRow[] array = resourceCustomFieldsRows;
			foreach (ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow4 in array)
			{
				if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.RBS_MD_PROP_UID))
				{
					resourceCustomFieldsRow = resourceCustomFieldsRow4;
				}
				else if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.COST_TYPE_MD_PROP_UID))
				{
					resourceCustomFieldsRow3 = resourceCustomFieldsRow4;
				}
				else if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.TEAM_MD_PROP_UID))
				{
					resourceCustomFieldsRow2 = resourceCustomFieldsRow4;
				}
				else if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID))
				{
					list.Add(resourceCustomFieldsRow4);
				}
			}
			CustomFieldDataSet customFieldDataSet = base.PjContext.PSI.CustomFieldsWebService.ReadCustomFieldsByEntity(new Guid(EntityCollection.Entities.ResourceEntity.UniqueId));
			LookupTableDataSet lookupTableDataSetFromResourceCustomFieldDataSet = GetLookupTableDataSetFromResourceCustomFieldDataSet(customFieldDataSet, base.PjContext);
			AppendErrorList(CustomFieldUtil.ExtractResourceBuiltInCfValue(customFieldDataSet, _resource.ResourceCustomFields, new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow }, CustomFieldType.BuiltInType.Rbs, isBulkEdit: false, resourcesRow.RES_UID, ResTypeHelper.IsBudgetType((Resource.Type)resourcesRow.RES_TYPE), this, serverCurrency, base.PjContext));
			AppendErrorList(CustomFieldUtil.ExtractResourceBuiltInCfValue(customFieldDataSet, _resource.ResourceCustomFields, new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow2 }, CustomFieldType.BuiltInType.TeamMembership, isBulkEdit: false, resourcesRow.RES_UID, ResTypeHelper.IsBudgetType((Resource.Type)resourcesRow.RES_TYPE), this, serverCurrency, base.PjContext));
			AppendErrorList(CustomFieldUtil.ExtractResourceBuiltInCfValue(customFieldDataSet, _resource.ResourceCustomFields, new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow3 }, CustomFieldType.BuiltInType.CostType, isBulkEdit: false, resourcesRow.RES_UID, ResTypeHelper.IsBudgetType((Resource.Type)resourcesRow.RES_TYPE), this, serverCurrency, base.PjContext));
			AppendErrorList(CustomFieldUtil.ExtractResourceBuiltInCfValue(customFieldDataSet, _resource.ResourceCustomFields, list.ToArray(), CustomFieldType.BuiltInType.ResourceDepartments, isBulkEdit: false, resourcesRow.RES_UID, ResTypeHelper.IsBudgetType((Resource.Type)resourcesRow.RES_TYPE), this, serverCurrency, base.PjContext));
			AppendErrorList(CustomFieldUtil.ExtractResourceCustomFields(customFieldDataSet, _resource.ResourceCustomFields, resourceCustomFieldsRows, isBulkEdit: false, resourcesRow.RES_UID, this, serverCurrency, base.PjContext));
			PrepareResourcesForShadowInsertion(_resource, lookupTableDataSetFromResourceCustomFieldDataSet);
			if (_user != null && !string.IsNullOrEmpty(inputAsString4))
			{
				using (StringReader reader3 = new StringReader(inputAsString4))
				{
					_user.CategoryPermissions.ReadXml(reader3);
				}
				using (StringReader reader4 = new StringReader(inputAsString5))
				{
					_user.GlobalPermissions.ReadXml(reader4);
				}
				if (_create)
				{
					foreach (ResourceAuthorizationDataSet.CategoryPermissionsRow categoryPermission in _user.CategoryPermissions)
					{
						categoryPermission.RES_UID = _resourceUid;
					}
					foreach (ResourceAuthorizationDataSet.GlobalPermissionsRow globalPermission in _user.GlobalPermissions)
					{
						globalPermission.RES_UID = _resourceUid;
					}
				}
				_user.AcceptChanges();
			}
			if (ResTypeHelper.GetCoreResType((Resource.Type)resourcesRow.RES_TYPE) == CoreResType.work || ResTypeHelper.GetCoreResType((Resource.Type)resourcesRow.RES_TYPE) == CoreResType.material)
			{
				if (!string.IsNullOrEmpty(inputAsString15))
				{
					using StringReader reader5 = new StringReader(inputAsString15);
					_resource.ResourceRates.ReadXml(reader5);
				}
				ULS.ShipAssertTag(5821646u, ULSCat.msoulscat_PS_ProjectWebAccess, inputAsString17 != null, "stdRate should never be null");
				ULS.ShipAssertTag(5821647u, ULSCat.msoulscat_PS_ProjectWebAccess, inputAsString18 != null, "stdRateOriginal should never be null");
				if (!inputAsString18.Equals(inputAsString17, StringComparison.Ordinal))
				{
					double result3 = 0.0;
					if (string.IsNullOrEmpty(inputAsString17) || (!string.IsNullOrEmpty(inputAsString17) && textConverter.CostRate.TryParse(inputAsString17, out result3)))
					{
						if (result3 * 100.0 < (double)ValidationConst.MinProjectCost || result3 * 100.0 > (double)ValidationConst.MaxProjectCost)
						{
							AppendErrorList(518.ToString(CultureInfo.InvariantCulture));
						}
						else if (_resource.ResourceRates.Count > 0)
						{
							ResourceDataSet.ResourceRatesRow resourceRatesRowForDate = GetResourceRatesRowForDate(_resource.ResourceRates, _today);
							resourceRatesRowForDate.RES_STD_RATE = result3;
						}
						else
						{
							ResourceDataSet.ResourceRatesRow resourceRatesRowForDate = _resource.ResourceRates.NewResourceRatesRow();
							resourceRatesRowForDate.RES_UID = (_create ? _resourceUid : resourcesRow.RES_UID);
							resourceRatesRowForDate.RES_RATE_TABLE = Assignment.MIN_COST_RATETABLE;
							resourceRatesRowForDate.RES_STD_RATE = result3;
							_resource.ResourceRates.AddResourceRatesRow(resourceRatesRowForDate);
						}
					}
					else
					{
						AppendErrorList(518.ToString(CultureInfo.InvariantCulture));
					}
				}
				ULS.ShipAssertTag(5821648u, ULSCat.msoulscat_PS_ProjectWebAccess, inputAsString23 != null, "costPerUse should never be null");
				ULS.ShipAssertTag(5821649u, ULSCat.msoulscat_PS_ProjectWebAccess, inputAsString24 != null, "costPerUseOriginal should never be null");
				if (!inputAsString24.Equals(inputAsString23, StringComparison.Ordinal))
				{
					double result4 = 0.0;
					if (string.IsNullOrEmpty(inputAsString23) || (!string.IsNullOrEmpty(inputAsString23) && textConverter.CostRate.TryParse(inputAsString23, out result4)))
					{
						if (result4 * 100.0 < (double)ValidationConst.MinProjectCost || result4 * 100.0 > (double)ValidationConst.MaxProjectCost)
						{
							AppendErrorList(70.ToString(CultureInfo.InvariantCulture));
						}
						else if (_resource.ResourceRates.Count > 0)
						{
							ResourceDataSet.ResourceRatesRow resourceRatesRowForDate2 = GetResourceRatesRowForDate(_resource.ResourceRates, _today);
							resourceRatesRowForDate2.RES_COST_PER_USE = result4 * 100.0;
						}
						else
						{
							ResourceDataSet.ResourceRatesRow resourceRatesRowForDate2 = _resource.ResourceRates.NewResourceRatesRow();
							resourceRatesRowForDate2.RES_UID = (_create ? _resourceUid : resourcesRow.RES_UID);
							resourceRatesRowForDate2.RES_RATE_TABLE = Assignment.MIN_COST_RATETABLE;
							resourceRatesRowForDate2.RES_COST_PER_USE = result4 * 100.0;
							_resource.ResourceRates.AddResourceRatesRow(resourceRatesRowForDate2);
						}
					}
					else
					{
						AppendErrorList(70.ToString(CultureInfo.InvariantCulture));
					}
				}
			}
			if (ResTypeHelper.GetCoreResType((Resource.Type)resourcesRow.RES_TYPE) == CoreResType.work)
			{
				ULS.ShipAssertTag(5821650u, ULSCat.msoulscat_PS_ProjectWebAccess, inputAsString19 != null, "ovtRate should never be null");
				ULS.ShipAssertTag(5821651u, ULSCat.msoulscat_PS_ProjectWebAccess, inputAsString20 != null, "ovtRateOriginal should never be null");
				if (!inputAsString20.Equals(inputAsString19, StringComparison.Ordinal))
				{
					double result5 = 0.0;
					if (string.IsNullOrEmpty(inputAsString19) || (!string.IsNullOrEmpty(inputAsString19) && textConverter.CostRate.TryParse(inputAsString19, out result5)))
					{
						if (result5 * 100.0 < (double)ValidationConst.MinProjectCost || result5 * 100.0 > (double)ValidationConst.MaxProjectCost)
						{
							AppendErrorList(518.ToString(CultureInfo.InvariantCulture));
						}
						else if (_resource.ResourceRates.Count > 0)
						{
							ResourceDataSet.ResourceRatesRow resourceRatesRowForDate3 = GetResourceRatesRowForDate(_resource.ResourceRates, _today);
							resourceRatesRowForDate3.RES_OVT_RATE = result5;
						}
						else
						{
							ResourceDataSet.ResourceRatesRow resourceRatesRowForDate3 = _resource.ResourceRates.NewResourceRatesRow();
							resourceRatesRowForDate3.RES_UID = (_create ? _resourceUid : resourcesRow.RES_UID);
							resourceRatesRowForDate3.RES_RATE_TABLE = Assignment.MIN_COST_RATETABLE;
							resourceRatesRowForDate3.RES_OVT_RATE = result5;
							_resource.ResourceRates.AddResourceRatesRow(resourceRatesRowForDate3);
						}
					}
					else
					{
						AppendErrorList(518.ToString(CultureInfo.InvariantCulture));
					}
				}
				if (!string.IsNullOrEmpty(inputAsString16))
				{
					using StringReader reader6 = new StringReader(inputAsString16);
					_resource.ResourceAvailabilities.ReadXml(reader6);
					_resource.ResourceAvailabilities.AcceptChanges();
				}
				if (!inputAsString22.Equals(inputAsString21, StringComparison.Ordinal) && !HasAvailabilityContour(_resource.ResourceAvailabilities))
				{
					double result6 = 10000.0;
					if (string.IsNullOrEmpty(inputAsString21) || (!string.IsNullOrEmpty(inputAsString21) && textConverter.Units.TryParse(inputAsString21, out result6)))
					{
						result6 /= 100.0;
						if (result6 < (double)ValidationConst.MinProjectUnits || result6 > (double)ValidationConst.MaxProjectUnits)
						{
							AppendErrorList(73.ToString(CultureInfo.InvariantCulture));
						}
						else if (_resource.ResourceAvailabilities.Count > 0)
						{
							ResourceDataSet.ResourceAvailabilitiesRow resourceAvailabilityRowForDate = GetResourceAvailabilityRowForDate(_resource.ResourceAvailabilities, _today);
							resourceAvailabilityRowForDate.RES_AVAIL_UNITS = result6;
							FixAvailabilityDates(resourceAvailabilityRowForDate, resourcesRow);
						}
						else
						{
							ResourceDataSet.ResourceAvailabilitiesRow resourceAvailabilityRowForDate = _resource.ResourceAvailabilities.NewResourceAvailabilitiesRow();
							resourceAvailabilityRowForDate.RES_UID = (_create ? _resourceUid : resourcesRow.RES_UID);
							resourceAvailabilityRowForDate.RES_AVAIL_UNITS = result6;
							FixAvailabilityDates(resourceAvailabilityRowForDate, resourcesRow);
							_resource.ResourceAvailabilities.AddResourceAvailabilitiesRow(resourceAvailabilityRowForDate);
						}
					}
					else
					{
						AppendErrorList(73.ToString(CultureInfo.InvariantCulture));
					}
				}
			}
			PopulateGroupMemberships(_resourceUid, inputAsString7);
			PopulateCategoryRelations(_resourceUid, inputAsString8);
		}
		catch (Exception ex)
		{
			throw new ArgumentException("Invalid form input: " + ex.Message);
		}
	}

	protected void PrepareOneResourceDataSetForBulkEdit(ResourceDataSet resources, CustomFieldDataSet rescfs, Guid resUid, bool appendErrors)
	{
		try
		{
			ResourceDataSet.ResourcesRow resourcesRow = resources.Resources.FindByRES_UID(resUid);
			resourcesRow.SetModified();
			Guid? inputAsNullableGuid = GetInputAsNullableGuid("idTimeSheetManagerValue");
			if (inputAsNullableGuid.HasValue && !inputAsNullableGuid.Value.Equals(Guid.Empty))
			{
				resourcesRow.RES_TIMESHEET_MGR_UID = inputAsNullableGuid.Value;
			}
			inputAsNullableGuid = GetInputAsNullableGuid("idAssignmentOwnerValue");
			if (inputAsNullableGuid.HasValue && !inputAsNullableGuid.Equals(Guid.Empty))
			{
				resourcesRow.RES_DEF_ASSN_OWNER = inputAsNullableGuid.Value;
			}
			string inputAsString = GetInputAsString("idResourceRequiresEngagements");
			if (!string.IsNullOrEmpty(inputAsString))
			{
				bool flag = bool.Parse(inputAsString);
				if (flag)
				{
					bool flag2 = ResTypeHelper.IsBudgetType((Resource.Type)resourcesRow.RES_TYPE);
					if (ResTypeHelper.GetCoreResType((Resource.Type)resourcesRow.RES_TYPE) != CoreResType.work || flag2)
					{
						flag = false;
					}
				}
				resourcesRow.RES_REQUIRES_ENGAGEMENTS = flag;
			}
			string serverCurrency = PJContext.Current.ServerCurrency;
			ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow = null;
			ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow2 = null;
			ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow3 = null;
			List<ResourceDataSet.ResourceCustomFieldsRow> list = new List<ResourceDataSet.ResourceCustomFieldsRow>();
			ResourceDataSet.ResourceCustomFieldsRow[] resourceCustomFieldsRows = resourcesRow.GetResourceCustomFieldsRows();
			foreach (ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow4 in resourceCustomFieldsRows)
			{
				if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.RBS_MD_PROP_UID))
				{
					resourceCustomFieldsRow = resourceCustomFieldsRow4;
				}
				else if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.COST_TYPE_MD_PROP_UID))
				{
					resourceCustomFieldsRow3 = resourceCustomFieldsRow4;
				}
				else if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.TEAM_MD_PROP_UID))
				{
					resourceCustomFieldsRow2 = resourceCustomFieldsRow4;
				}
				else if (resourceCustomFieldsRow4.MD_PROP_UID.Equals(CustomField.RESOURCE_DEPARTMENT_MD_PROP_UID))
				{
					list.Add(resourceCustomFieldsRow4);
				}
			}
			string text = "";
			text = CustomFieldUtil.ExtractResourceBuiltInCfValue(rescfs, resources.ResourceCustomFields, new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow }, CustomFieldType.BuiltInType.Rbs, isBulkEdit: true, resourcesRow.RES_UID, ResTypeHelper.IsBudgetType((Resource.Type)resourcesRow.RES_TYPE), this, serverCurrency, base.PjContext);
			if (appendErrors)
			{
				AppendErrorList(text);
			}
			text = CustomFieldUtil.ExtractResourceBuiltInCfValue(rescfs, resources.ResourceCustomFields, new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow2 }, CustomFieldType.BuiltInType.TeamMembership, isBulkEdit: true, resourcesRow.RES_UID, ResTypeHelper.IsBudgetType((Resource.Type)resourcesRow.RES_TYPE), this, serverCurrency, base.PjContext);
			if (appendErrors)
			{
				AppendErrorList(text);
			}
			text = CustomFieldUtil.ExtractResourceBuiltInCfValue(rescfs, resources.ResourceCustomFields, new ResourceDataSet.ResourceCustomFieldsRow[1] { resourceCustomFieldsRow3 }, CustomFieldType.BuiltInType.CostType, isBulkEdit: true, resourcesRow.RES_UID, ResTypeHelper.IsBudgetType((Resource.Type)resourcesRow.RES_TYPE), this, serverCurrency, base.PjContext);
			if (appendErrors)
			{
				AppendErrorList(text);
			}
			text = CustomFieldUtil.ExtractResourceBuiltInCfValue(rescfs, resources.ResourceCustomFields, list.ToArray(), CustomFieldType.BuiltInType.ResourceDepartments, isBulkEdit: true, resourcesRow.RES_UID, ResTypeHelper.IsBudgetType((Resource.Type)resourcesRow.RES_TYPE), this, serverCurrency, base.PjContext);
			if (appendErrors)
			{
				AppendErrorList(text);
			}
			text = CustomFieldUtil.ExtractResourceCustomFields(rescfs, resources.ResourceCustomFields, resourcesRow.GetResourceCustomFieldsRows(), isBulkEdit: true, resUid, this, serverCurrency, base.PjContext);
			if (appendErrors)
			{
				AppendErrorList(text);
			}
		}
		catch (Exception ex)
		{
			throw new ArgumentException(ex.Message + "Invalid form input");
		}
	}

	private static void RemoveInappropriateResFields(ResourceDataSet.ResourcesRow row)
	{
		switch (ResTypeHelper.GetCoreResType((Resource.Type)row.RES_TYPE))
		{
		default:
			if (string.IsNullOrEmpty(row.WRES_EMAIL))
			{
				row.SetWRES_EMAILNull();
			}
			row.SetRES_MATERIAL_LABELNull();
			row.SetRES_EXCHANGE_SYNCNull();
			break;
		case CoreResType.material:
			row.SetWRES_EMAILNull();
			if (string.IsNullOrEmpty(row.RES_MATERIAL_LABEL))
			{
				row.SetRES_MATERIAL_LABELNull();
			}
			row.RES_CAN_LEVEL = false;
			row.RES_REQUIRES_ENGAGEMENTS = false;
			row.SetRES_TIMESHEET_MGR_UIDNull();
			row.SetRES_EXCHANGE_SYNCNull();
			row.SetRES_CAL_OOF_EXCHANGE_SYNCNull();
			break;
		case CoreResType.cost:
			row.SetWRES_EMAILNull();
			row.SetRES_MATERIAL_LABELNull();
			row.RES_CAN_LEVEL = false;
			row.RES_REQUIRES_ENGAGEMENTS = false;
			row.SetRES_TIMESHEET_MGR_UIDNull();
			row.SetRES_DEF_ASSN_OWNERNull();
			row.SetRES_EXCHANGE_SYNCNull();
			row.SetRES_CAL_OOF_EXCHANGE_SYNCNull();
			break;
		}
		if (ResTypeHelper.IsGenericType((Resource.Type)row.RES_TYPE))
		{
			row.SetRES_TIMESHEET_MGR_UIDNull();
			row.SetRES_DEF_ASSN_OWNERNull();
		}
		if (ResTypeHelper.IsBudgetType((Resource.Type)row.RES_TYPE))
		{
			row.RES_CAN_LEVEL = false;
			row.RES_REQUIRES_ENGAGEMENTS = false;
			row.SetRES_TIMESHEET_MGR_UIDNull();
			row.SetRES_DEF_ASSN_OWNERNull();
			row.SetRES_HIRE_DATENull();
			row.SetRES_TERMINATION_DATENull();
		}
	}

	private static void SetBlankFieldsNull(ResourceDataSet.ResourcesRow row)
	{
		if (!row.IsRES_CODENull() && string.IsNullOrEmpty(row.RES_CODE))
		{
			row.SetRES_CODENull();
		}
		if (!row.IsRES_GROUPNull() && string.IsNullOrEmpty(row.RES_GROUP))
		{
			row.SetRES_GROUPNull();
		}
		if (!row.IsRES_INITIALSNull() && string.IsNullOrEmpty(row.RES_INITIALS))
		{
			row.SetRES_INITIALSNull();
		}
		if (!row.IsRES_PHONETICSNull() && string.IsNullOrEmpty(row.RES_PHONETICS))
		{
			row.SetRES_PHONETICSNull();
		}
		if (!row.IsRES_EXTERNAL_IDNull() && string.IsNullOrEmpty(row.RES_EXTERNAL_ID))
		{
			row.SetRES_EXTERNAL_IDNull();
		}
		if (!row.IsRES_HYPERLINK_FRIENDLY_NAMENull() && string.IsNullOrEmpty(row.RES_HYPERLINK_FRIENDLY_NAME))
		{
			row.SetRES_HYPERLINK_FRIENDLY_NAMENull();
		}
		if (!row.IsRES_HYPERLINK_ADDRESSNull() && string.IsNullOrEmpty(row.RES_HYPERLINK_ADDRESS))
		{
			row.SetRES_HYPERLINK_ADDRESSNull();
		}
		if (!row.IsRES_COST_CENTERNull() && string.IsNullOrEmpty(row.RES_COST_CENTER))
		{
			row.SetRES_COST_CENTERNull();
		}
		if (!row.IsRES_TIMESHEET_MGR_UIDNull() && row.RES_TIMESHEET_MGR_UID == Guid.Empty)
		{
			row.SetRES_TIMESHEET_MGR_UIDNull();
		}
		if (!row.IsRES_DEF_ASSN_OWNERNull() && row.RES_DEF_ASSN_OWNER == Guid.Empty)
		{
			row.SetRES_DEF_ASSN_OWNERNull();
		}
	}

	public static ResourceDataSet.ResourceAvailabilitiesRow GetResourceAvailabilityRowForDate(ResourceDataSet.ResourceAvailabilitiesDataTable resAvail, DateTime availabilityDate)
	{
		if (resAvail.Count == 1)
		{
			return resAvail[0];
		}
		foreach (ResourceDataSet.ResourceAvailabilitiesRow item in resAvail)
		{
			DateTime dateTime = (item.IsRES_AVAIL_FROMNull() ? ValidationConst.MinProjectDate : item.RES_AVAIL_FROM);
			DateTime dateTime2 = (item.IsRES_AVAIL_TONull() ? ValidationConst.MaxProjectDate : item.RES_AVAIL_TO);
			if (dateTime <= availabilityDate && dateTime2 > availabilityDate)
			{
				return item;
			}
		}
		return resAvail[0];
	}

	public static ResourceDataSet.ResourceRatesRow GetResourceRatesRowForDate(ResourceDataSet.ResourceRatesDataTable resRates, DateTime rateDate)
	{
		if (resRates.Count == 1)
		{
			return resRates[0];
		}
		DataRow[] array = resRates.Select("RES_RATE_TABLE = " + Assignment.MIN_COST_RATETABLE, "RES_RATE_EFFECTIVE_DATE");
		DataRow dataRow = null;
		if (array != null)
		{
			DataRow[] array2 = array;
			foreach (DataRow dataRow2 in array2)
			{
				DateTime dateTime = (dataRow2.IsNull("RES_RATE_EFFECTIVE_DATE") ? ValidationConst.MinProjectDate : ((DateTime)dataRow2["RES_RATE_EFFECTIVE_DATE"]));
				if (rateDate <= dateTime)
				{
					return (dataRow == null) ? ((ResourceDataSet.ResourceRatesRow)array[0]) : ((ResourceDataSet.ResourceRatesRow)dataRow);
				}
				dataRow = dataRow2;
			}
			if (dataRow != null)
			{
				return (ResourceDataSet.ResourceRatesRow)dataRow;
			}
		}
		return resRates[0];
	}

	private static void FixAvailabilityDates(ResourceDataSet.ResourceAvailabilitiesRow availabilityRow, ResourceDataSet.ResourcesRow resourceRow)
	{
		if (!resourceRow.IsRES_HIRE_DATENull() && !availabilityRow.IsRES_AVAIL_FROMNull() && resourceRow.RES_HIRE_DATE > availabilityRow.RES_AVAIL_FROM)
		{
			availabilityRow.RES_AVAIL_FROM = resourceRow.RES_HIRE_DATE;
		}
		if (!resourceRow.IsRES_TERMINATION_DATENull() && !availabilityRow.IsRES_AVAIL_TONull() && resourceRow.RES_TERMINATION_DATE < availabilityRow.RES_AVAIL_TO)
		{
			availabilityRow.RES_AVAIL_TO = resourceRow.RES_TERMINATION_DATE;
		}
	}

	protected void PopulateGroupMemberships(Guid userUid, string users)
	{
		if (!string.IsNullOrEmpty(users))
		{
			string[] array = users.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				ResourceAuthorizationDataSet.GroupMembershipsRow groupMembershipsRow = _user.GroupMemberships.NewGroupMembershipsRow();
				groupMembershipsRow.WSEC_GRP_UID = new Guid(array[i]);
				groupMembershipsRow.RES_UID = userUid;
				_user.GroupMemberships.AddGroupMembershipsRow(groupMembershipsRow);
			}
		}
	}

	protected void PopulateCategoryRelations(Guid userUid, string categories)
	{
		if (!string.IsNullOrEmpty(categories))
		{
			string[] array = categories.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				ResourceAuthorizationDataSet.SecurityPrincipleCategoryRelationsRow securityPrincipleCategoryRelationsRow = _user.SecurityPrincipleCategoryRelations.NewSecurityPrincipleCategoryRelationsRow();
				securityPrincipleCategoryRelationsRow.RES_UID = userUid;
				securityPrincipleCategoryRelationsRow.WSEC_CAT_UID = new Guid(array[i]);
				_user.SecurityPrincipleCategoryRelations.AddSecurityPrincipleCategoryRelationsRow(securityPrincipleCategoryRelationsRow);
			}
		}
	}

	private void PerformPSIAction()
	{
		base.PjContext.TryPSITag(914628u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (_create)
			{
				_resource.Resources[0].AcceptChanges();
				_resource.Resources[0].SetAdded();
			}
			if (_user != null)
			{
				psi.PWAWebService.ResourceUpdateResourceAndAuthorization(_resource, _user, base.HasErrors);
			}
			else
			{
				psi.ResourceWebService.UpdateResources(_resource, base.HasErrors, !base.HasErrors);
			}
		}, delegate(PSI psi, PSClientError err)
		{
			PSErrorInfo[] allErrors = err.GetAllErrors();
			if (_isBulkEdit)
			{
				int num = 0;
				List<PSErrorInfo> list = new List<PSErrorInfo>(allErrors);
				List<string> list2 = new List<string>();
				int num2 = 0;
				while (num2 < list.Count)
				{
					if (list[num2].ErrId == PSErrorID.CustomFieldRequiredValueNotProvided)
					{
						try
						{
							Guid rES_UID = new Guid(err.GetAllErrorsXml().SelectNodes("dataset/table/row")[0].SelectSingleNode("@RES_UID").Value);
							string text = (string)_resource.Resources.FindByRES_UID(rES_UID)["RES_NAME"];
							Guid guid = new Guid(err.GetAllErrorsXml().SelectNodes("dataset/table/row/error")[num].SelectSingleNode("@mdpropuid").Value);
							list2.Add(((int)list[num2].ErrId).ToString(CultureInfo.InvariantCulture));
							list2.Add(string.Concat(guid, "#", text));
							list.Remove(list[num2]);
							num2--;
						}
						catch (FormatException)
						{
						}
					}
					num2++;
					num++;
				}
				AppendErrorList(list2);
			}
			for (int i = 0; i < allErrors.Length; i++)
			{
				AppendErrorList(((int)allErrors[i].ErrId).ToString(CultureInfo.InvariantCulture));
			}
		}, () => false);
	}

	public static bool HasAvailabilityContour(ResourceDataSet.ResourceAvailabilitiesDataTable availTbl)
	{
		if (availTbl.Count > 3)
		{
			return true;
		}
		DataRow[] array = availTbl.Select("RES_AVAIL_UNITS <> 0");
		if (array.Length > 1)
		{
			return true;
		}
		if (array.Length == 1)
		{
			ResourceDataSet.ResourceAvailabilitiesRow resourceAvailabilitiesRow = (ResourceDataSet.ResourceAvailabilitiesRow)array[0];
			DateTime todaysLocalDate = PJUtility.GetTodaysLocalDate();
			if ((!resourceAvailabilitiesRow.IsRES_AVAIL_FROMNull() && resourceAvailabilitiesRow.RES_AVAIL_FROM > todaysLocalDate) || (!resourceAvailabilitiesRow.IsRES_AVAIL_TONull() && resourceAvailabilitiesRow.RES_AVAIL_TO < todaysLocalDate))
			{
				return true;
			}
		}
		return false;
	}

	internal static LookupTableDataSet GetLookupTableDataSetFromResourceCustomFieldDataSet(CustomFieldDataSet rescfs, PJContext pjcontext)
	{
		Guid[] array = (from r in rescfs.CustomFields.OfType<CustomFieldDataSet.CustomFieldsRow>()
			where !r.IsMD_LOOKUP_TABLE_UIDNull()
			select r.MD_LOOKUP_TABLE_UID).ToArray();
		LookupTableDataSet result = null;
		if (array.Length > 0)
		{
			result = pjcontext.PSI.LookupTableWebService.ReadLookupTablesByUids(array, autoCheckOut: false, pjcontext.PageLCID);
		}
		return result;
	}

	private static void PrepareResourcesForShadowInsertion(ResourceDataSet _resource, LookupTableDataSet ltds)
	{
		_resource.Resources.Columns.Add("RES_DELETE_CF_FOR_MODIFIED_RES");
		for (int num = _resource.ResourceCustomFields.Count - 1; num >= 0; num--)
		{
			ResourceDataSet.ResourceCustomFieldsRow resourceCustomFieldsRow = _resource.ResourceCustomFields[num];
			if (resourceCustomFieldsRow.RowState == DataRowState.Deleted || resourceCustomFieldsRow.IsCODE_VALUENull() || ltds.LookupTableTrees.FindByLT_STRUCT_UID(resourceCustomFieldsRow.CODE_VALUE) != null)
			{
				switch (resourceCustomFieldsRow.RowState)
				{
				case DataRowState.Unchanged:
					resourceCustomFieldsRow.SetAdded();
					break;
				case DataRowState.Modified:
					resourceCustomFieldsRow.AcceptChanges();
					resourceCustomFieldsRow.SetAdded();
					break;
				case DataRowState.Deleted:
					resourceCustomFieldsRow.AcceptChanges();
					break;
				default:
					throw new ArgumentException("Invalid RowState detected");
				case DataRowState.Added:
					break;
				}
			}
		}
	}
}
