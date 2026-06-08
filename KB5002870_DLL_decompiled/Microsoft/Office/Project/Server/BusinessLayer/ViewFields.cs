using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.Server.Utility.JsGrid;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal static class ViewFields
{
	private static readonly HashSet<string> _guidFields = new HashSet<string>(new string[5] { "TASK_UID", "ASSN_UID", "RES_UID", "PROJ_UID", "CUSTOM_FIELD_UID" });

	private static readonly IDictionary<ViewConstants.ViewType, PWAViewType> _viewTypePwaViewTypeMap = new Dictionary<ViewConstants.ViewType, PWAViewType>
	{
		{
			ViewConstants.ViewType.MYWORK,
			PWAViewType.MyWork
		},
		{
			ViewConstants.ViewType.PORTFOLIO,
			PWAViewType.ProjectCenter
		},
		{
			ViewConstants.ViewType.PROJECT,
			PWAViewType.ProjectDrilldown
		},
		{
			ViewConstants.ViewType.RESCENTER,
			PWAViewType.ResourceCenter
		},
		{
			ViewConstants.ViewType.RESOURCEASSN,
			PWAViewType.ResourceAssignment
		},
		{
			ViewConstants.ViewType.RESPLAN,
			PWAViewType.ResourcePlan
		},
		{
			ViewConstants.ViewType.TIMESHEET,
			PWAViewType.Timesheet
		},
		{
			ViewConstants.ViewType.ANALYSIS,
			PWAViewType.ProjectCenter
		},
		{
			ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION,
			PWAViewType.ProjectCenter
		},
		{
			ViewConstants.ViewType.RESTEAM,
			PWAViewType.ResourceAssignment
		},
		{
			ViewConstants.ViewType.ENGAGEMENT,
			PWAViewType.Engagement
		},
		{
			ViewConstants.ViewType.PROJECTENGAGEMENT,
			PWAViewType.ProjectEngagement
		}
	};

	private static PWAViewType? GetPWAViewTypeForViewType(ViewConstants.ViewType viewType, Guid? tableUid)
	{
		if (!tableUid.HasValue)
		{
			if (!_viewTypePwaViewTypeMap.ContainsKey(viewType))
			{
				return null;
			}
			return _viewTypePwaViewTypeMap[viewType];
		}
		if (viewType == ViewConstants.ViewType.PROJECT)
		{
			return (tableUid == ViewConstants.ViewResourceTableUid) ? PWAViewType.ProjectDrilldownResource : ((tableUid == ViewConstants.ViewTaskTableUid) ? PWAViewType.ProjectDrilldownTask : ((tableUid == ViewConstants.ViewAssignmentTableUid) ? PWAViewType.ProjectDrilldownAssignment : PWAViewType.ProjectDrilldown));
		}
		return null;
	}

	private static ViewField GetFieldBySqlName(IPlatformContext context, string sqlName, PWAViewType? viewType)
	{
		StaticViewFieldsCache staticFields = new StaticViewFieldsCache(context);
		IEnumerable<ViewField> source = ((!viewType.HasValue) ? (from field in staticFields.GetFieldsWithSqlName(sqlName)
			select new StaticViewField(field, context)) : (from field in staticFields.GetFieldsWithSqlName(sqlName)
			where staticFields[viewType.Value, field.Uid] != null
			select new StaticViewField(field, context)));
		if (!source.Any() && PSUtility.TryParseGuid(sqlName, out var guid))
		{
			source = ((!viewType.HasValue) ? (from field in staticFields.GetFieldsWithSqlName(string.Empty)
				where field.Uid == guid
				select new StaticViewField(field, context)) : (from field in staticFields.GetFieldsWithSqlName(string.Empty)
				where field.Uid == guid && staticFields[viewType.Value, field.Uid] != null
				select new StaticViewField(field, context)));
			if (!source.Any())
			{
				IViewFieldCache<EnterpriseCustomViewField> customFields = new EnterpriseCustomFieldCache(context).Value;
				source = ((!viewType.HasValue) ? customFields.GetFieldsWithSqlName(sqlName) : (from field in customFields.GetFieldsWithSqlName(sqlName)
					where customFields[viewType.Value, field.Uid] != null
					select field));
			}
		}
		return source.FirstOrDefault();
	}

	public static EnterpriseCustomViewField GetEnterpriseViewFieldByMdPropUid(this IPlatformContext context, Guid mdPropUid)
	{
		IViewFieldCache<EnterpriseCustomViewField> value = new EnterpriseCustomFieldCache(context).Value;
		return value[mdPropUid];
	}

	public static ViewFieldsDataSet GetViewFieldsDataSetForView(this IPlatformContext context, ViewConstants.ViewType viewType, Guid? viewTableUid)
	{
		return ConvertToViewFieldsDataSet(context.GetViewFieldsForView(viewType, viewTableUid));
	}

	public static ViewFieldsDataSet GetViewFieldsDataSetForView(this IPlatformContext context, ViewConstants.ViewType viewType)
	{
		return ConvertToViewFieldsDataSet(context.GetViewFieldsForView(viewType));
	}

	public static ViewFieldList GetViewFieldsForView(this IPlatformContext context, ViewConstants.ViewType viewType)
	{
		return context.GetViewFieldsForView(viewType, null);
	}

	public static ViewFieldList GetViewFieldsForView(this IPlatformContext context, ViewConstants.ViewType viewType, Guid? viewTableUid)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("GetViewFieldsForView", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
		try
		{
			ViewFieldList result = new ViewFieldList();
			if (viewType == ViewConstants.ViewType.RESPLAN && Engagement.IsResourceEngagementsFeatureEnabled(context))
			{
				context.Error.AddGeneralErrorTag(8754368u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Attempt to read fields for PWA view of unsupported resource plan feature.", PSErrorID.ResourcePlanFeatureNotSupported);
			}
			else
			{
				PWAViewType? pWAViewTypeForViewType = GetPWAViewTypeForViewType(viewType, viewTableUid);
				if (pWAViewTypeForViewType.HasValue)
				{
					StaticViewFieldsCache staticViewFieldsCache = new StaticViewFieldsCache(context);
					IViewFieldCache<EnterpriseCustomViewField> value = new EnterpriseCustomFieldCache(context).Value;
					IComparer<string> comparer = new PJLocalStringComparer(context);
					IEnumerable<ViewField> first = from field in staticViewFieldsCache.GetAllFieldsForViewType(pWAViewTypeForViewType.Value)
						select new StaticViewField(field, context);
					IEnumerable<ViewField> allFieldsForViewType = value.GetAllFieldsForViewType(pWAViewTypeForViewType.Value);
					result = new ViewFieldList(first.Union(allFieldsForViewType).OrderBy((ViewField item) => item.ConvString, comparer));
				}
			}
			return result;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static Guid[] GetViewRequiredFieldUidsForView(this IPlatformContext context, ViewConstants.ViewType viewType, TableConstants.TableType tableType, Guid viewUid)
	{
		List<Guid> list = new List<Guid>();
		switch (viewType)
		{
		case ViewConstants.ViewType.MYWORK:
			if (viewUid != ViewConstants.MyWorkDetailsViewUID)
			{
				list.Add(new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}"));
			}
			break;
		case ViewConstants.ViewType.TIMESHEET:
			list.Add(ViewConstants.TimeViewTaskNameUID);
			list.Add(ViewConstants.TimeViewProjectNameUID);
			break;
		case ViewConstants.ViewType.PROJECT:
			switch (tableType)
			{
			case TableConstants.TableType.TASKTABLE:
				list.Add(new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}"));
				list.Add(new Guid("{3317C796-5FA1-4231-9212-A4C90A2CE05F}"));
				list.Add(new Guid("{39BBFF4F-B576-4E78-A3F2-A1C03F9C9AC9}"));
				break;
			case TableConstants.TableType.RESOURCETABLE:
				list.Add(new Guid("{F1317C4D-F1DE-422d-BD41-3443FC701329}"));
				list.Add(new Guid("{71540659-3299-4CDB-8A78-F6507550E4AD}"));
				break;
			case TableConstants.TableType.ASSNTABLE:
				list.Add(new Guid("{4416BE74-1D09-4D29-A3C6-C3DF35D26FB7}"));
				list.Add(new Guid("{E7DFA981-BC7F-4794-8916-A44DED42AD5B}"));
				list.Add(new Guid("{64C7217E-A6D9-4429-B3DE-CA8A66B3216A}"));
				break;
			}
			break;
		case ViewConstants.ViewType.PORTFOLIO:
			list.Add(new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}"));
			break;
		case ViewConstants.ViewType.RESCENTER:
		case ViewConstants.ViewType.BUILDTEAM:
			list.Add(new Guid("{71540659-3299-4CDB-8A78-F6507550E4AD}"));
			break;
		case ViewConstants.ViewType.RESOURCEASSN:
			list.Add(new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}"));
			list.Add(new Guid("{E7DFA981-BC7F-4794-8916-A44DED42AD5B}"));
			list.Add(new Guid("{64C7217E-A6D9-4429-B3DE-CA8A66B3216A}"));
			break;
		case ViewConstants.ViewType.RESTEAM:
			list.Add(new Guid("{E24F29B2-34A8-455D-9F27-CE7E1F3F929B}"));
			break;
		case ViewConstants.ViewType.RESPLAN:
			if (Engagement.IsResourceEngagementsFeatureEnabled(context))
			{
				context.Error.AddGeneralErrorTag(8754369u, ULSCat.msoulscat_PS_ProjectServerGeneral, "Attempt to read fields for PWA view of unsupported resource plan feature.", PSErrorID.ResourcePlanFeatureNotSupported);
				return new Guid[0];
			}
			list.Add(new Guid("{71540659-3299-4CDB-8A78-F6507550E4AD}"));
			list.Add(ViewConstants.MyWorkDetailASSN_BOOKING_TYPE);
			break;
		case ViewConstants.ViewType.ANALYSIS:
		case ViewConstants.ViewType.ANALYSIS_PROJECT_SELECTION:
			list.Add(new Guid("{8452F6A8-BC6C-4367-8836-A6AE55BBDDA4}"));
			break;
		case ViewConstants.ViewType.ENGAGEMENT:
		case ViewConstants.ViewType.PROJECTENGAGEMENT:
			list.Add(ViewConstants.EngagementResName);
			list.Add(ViewConstants.EngagementState);
			break;
		}
		return list.ToArray();
	}

	public static ViewFieldsDataSet ConvertToViewFieldsDataSet(ViewFieldList viewFields)
	{
		ViewFieldsDataSet viewFieldsDataSet = new ViewFieldsDataSet();
		foreach (ViewField viewField in viewFields)
		{
			ViewFieldsDataSet.ViewFieldsRow viewFieldsRow = viewFieldsDataSet.ViewFields.NewViewFieldsRow();
			viewField.PopulateDataRow(viewFieldsRow);
			viewFieldsDataSet.ViewFields.Rows.Add(viewFieldsRow);
		}
		return viewFieldsDataSet;
	}

	public static EnterpriseCustomViewField GetCustomField(this IPlatformContext context, string sqlName)
	{
		return GetFieldBySqlName(context, sqlName, null) as EnterpriseCustomViewField;
	}

	public static ConversionType? GetFieldConversionType(this IPlatformContext context, string sqlName, ViewConstants.ViewType viewType)
	{
		ConversionType? result = null;
		if (context.TryGetFieldConversionType(sqlName, viewType, out var convType))
		{
			result = convType;
		}
		return result;
	}

	public static bool TryGetFieldConversionType(this IPlatformContext context, string sqlName, ViewConstants.ViewType viewType, out ConversionType convType)
	{
		bool result = false;
		if (_guidFields.Contains(sqlName))
		{
			result = true;
			convType = ConversionType.Guid;
		}
		else
		{
			convType = ConversionType.Invalid;
			PWAViewType? pWAViewTypeForViewType = GetPWAViewTypeForViewType(viewType, null);
			if (pWAViewTypeForViewType.HasValue)
			{
				ViewField fieldBySqlName = GetFieldBySqlName(context, sqlName, pWAViewTypeForViewType.Value);
				if (fieldBySqlName != null && fieldBySqlName.ConvType.HasValue)
				{
					result = true;
					convType = fieldBySqlName.ConvType.Value;
				}
			}
		}
		return result;
	}

	public static bool IsFieldInView(this IPlatformContext context, string sqlName, ViewConstants.ViewType viewType)
	{
		PWAViewType? pWAViewTypeForViewType = GetPWAViewTypeForViewType(viewType, null);
		bool result = false;
		if (pWAViewTypeForViewType.HasValue)
		{
			result = GetFieldBySqlName(context, sqlName, pWAViewTypeForViewType) != null;
		}
		return result;
	}
}
