using System.Data;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetAdminSettings
{
	private DataRow Settings { get; set; }

	public bool SingleEntryModeEnabled => Settings.Field<bool>("WADMIN_TS_TIED_MODE");

	public bool PMCoordinationEnabled => Settings.Field<bool>("WADMIN_TS_PROJECT_MANAGER_COORDINATION");

	public bool PMCoordinationApprovalRequired => Settings.Field<bool>("WADMIN_TS_PROJECT_MANAGER_APPROVAL");

	public TimesheetEnum.PreloadType PreloadType => (TimesheetEnum.PreloadType)Settings.Field<byte>("WADMIN_TS_CREATE_MODE_ENUM");

	public bool AllowProjectLevel => Settings.Field<bool>("WADMIN_TS_ALLOW_PROJECT_LEVEL");

	public bool AllowPersonalTasks => Settings.Field<bool?>("WADMIN_TS_IS_UNVERS_TASK_ALLOWED") ?? false;

	public bool AuditEnabled => Settings.Field<bool?>("WADMIN_TS_IS_AUDIT_ENABLED") ?? false;

	public bool FutureReportingEnabled => Settings.Field<bool?>("WADMIN_TS_IS_FUTURE_REP_ALLOWED") ?? false;

	public bool ImportAllLineClasses => Settings.Field<bool?>("WADMIN_STAT_IMPORT_LINE_CLASSES") ?? false;

	public string ServerCurrency => Settings.Field<string>("WADMIN_SERVER_CURRENCY");

	public decimal HoursPerDay => Settings.Field<decimal>("WADMIN_TS_HOURS_PER_DAY");

	public decimal HoursPerWeek => Settings.Field<decimal>("WADMIN_TS_HOURS_PER_WEEK");

	public decimal MaxHoursPerDay => Settings.Field<decimal>("WADMIN_TS_MAX_HR_PER_DAY");

	public decimal MaxHoursPerTimesheet => Settings.Field<decimal>("WADMIN_TS_MAX_HR_PER_TS");

	public decimal MinHoursPerTimesheet => Settings.Field<decimal>("WADMIN_TS_MIN_HR_PER_TS");

	public WorkFormatType ReportingUnits
	{
		get
		{
			byte? b = Settings.Field<byte?>("WADMIN_TS_REPORT_UNIT_ENUM");
			if (((int?)b).HasValue)
			{
				byte? b2 = b;
				if (b2.GetValueOrDefault() != 0 || !b2.HasValue)
				{
					return WorkFormatType.Days;
				}
			}
			return WorkFormatType.Hours;
		}
	}

	public bool FixedApprovalRouting => Settings.Field<bool?>("WADMIN_TS_FIXED_APPROVAL_ROUTING") ?? false;

	public TimesheetAdminSettings(DataTable settings)
	{
		if (settings != null && settings.Rows.Count > 0)
		{
			Settings = settings.Rows[0];
		}
	}

	public TimesheetAdminSettings(WebAdminDataSet.WebAdminDataTable settings)
	{
		if (settings != null && settings.Rows.Count > 0)
		{
			Settings = settings[0];
		}
	}
}
