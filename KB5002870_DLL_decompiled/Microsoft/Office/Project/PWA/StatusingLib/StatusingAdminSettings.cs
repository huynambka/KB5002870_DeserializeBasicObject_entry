using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.StatusingLib;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class StatusingAdminSettings
{
	private StatusingSettingsDataSet _ds;

	private StatusingSettingsDataSet.StatusingSettingsRow _settings;

	private bool _editMode;

	private bool _fDirty;

	private byte _defaultTrackingMethod;

	private bool _isTrackingMethodLocked;

	private bool _useProtectActuals;

	private bool _allowFreeformPeriods;

	private int _nearFuturePeriods;

	private StatusingReportingPeriod _reportingPeriodType;

	private StatusingReportingDisplay _reportingDisplayPeriod;

	private DayOfWeek _firstDayOfWeek;

	private bool _timesheetTiedMode;

	private bool _importLineClasses;

	private bool _teamTaskMultipleAssignment;

	private PJContext _pjContext;

	public byte DefaultTrackingMethod
	{
		get
		{
			return _defaultTrackingMethod;
		}
		set
		{
			if (_editMode && !_timesheetTiedMode)
			{
				_fDirty = true;
				_settings.WADMIN_DEFAULT_TRACKING_METHOD = (_defaultTrackingMethod = value);
			}
		}
	}

	public bool IsTrackingMethodLocked
	{
		get
		{
			return _isTrackingMethodLocked;
		}
		set
		{
			if (_editMode && !_timesheetTiedMode)
			{
				_fDirty = true;
				_settings.WADMIN_IS_TRACKING_METHOD_LOCKED = (_isTrackingMethodLocked = value);
			}
		}
	}

	public bool UseProtectActuals
	{
		get
		{
			return _useProtectActuals;
		}
		set
		{
			if (_editMode)
			{
				_fDirty = true;
				_settings.WADMIN_PROTECT_ACTUALS = (byte)((_useProtectActuals = value) ? 1u : 0u);
			}
		}
	}

	public int NearFuturePeriods
	{
		get
		{
			return _nearFuturePeriods;
		}
		set
		{
			if (_editMode && value > 0 && value <= 9999)
			{
				_fDirty = true;
				_settings.WADMIN_STAT_LOOK_AHEAD_PERIODS = (_nearFuturePeriods = value);
			}
		}
	}

	public StatusingReportingPeriod ReportingPeriodType
	{
		get
		{
			return _reportingPeriodType;
		}
		set
		{
			if (_editMode)
			{
				_fDirty = true;
				_settings.WADMIN_STAT_PERIOD_TYPE = (byte)(_reportingPeriodType = value);
			}
		}
	}

	public StatusingReportingDisplay ReportingDisplayPeriod
	{
		get
		{
			return _reportingDisplayPeriod;
		}
		set
		{
			if (_editMode)
			{
				_fDirty = true;
				_settings.WADMIN_TS_DEF_ENTRY_MODE_ENUM = (byte)(_reportingDisplayPeriod = value);
			}
		}
	}

	public DayOfWeek FirstDayOfWeek
	{
		get
		{
			return _firstDayOfWeek;
		}
		set
		{
			if (_editMode)
			{
				_fDirty = true;
				_settings.WADMIN_WEEK_START_ON_ENUM = (byte)(_firstDayOfWeek = value);
			}
		}
	}

	public bool TimesheetTiedMode => _timesheetTiedMode;

	public bool ImportLineClasses
	{
		get
		{
			return _importLineClasses;
		}
		set
		{
			if (_editMode)
			{
				_fDirty = true;
				_settings["WADMIN_STAT_IMPORT_LINE_CLASSES"] = (_importLineClasses = value);
			}
		}
	}

	public bool AllowFreeformPeriods
	{
		get
		{
			return _allowFreeformPeriods;
		}
		set
		{
			if (_editMode)
			{
				_fDirty = true;
				_settings["WADMIN_STAT_ALLOW_FREEFORM_PERIODS"] = (_allowFreeformPeriods = value);
			}
		}
	}

	public bool TeamTaskMultipleAssignment
	{
		get
		{
			return _teamTaskMultipleAssignment;
		}
		set
		{
			if (_editMode)
			{
				_fDirty = true;
				_settings.WADMIN_TEAMTASK_MULTIASSIGN = value;
			}
		}
	}

	internal StatusingAdminSettings(PJContext pjContext)
	{
		if (pjContext == null)
		{
			throw new ArgumentNullException("pjContext");
		}
		_ds = pjContext.PSI.AdminWebService.ReadStatusingSettings();
		_pjContext = pjContext;
		_settings = _ds.StatusingSettings[0];
		_defaultTrackingMethod = _settings.WADMIN_DEFAULT_TRACKING_METHOD;
		_isTrackingMethodLocked = _settings.WADMIN_IS_TRACKING_METHOD_LOCKED;
		_useProtectActuals = _settings.WADMIN_PROTECT_ACTUALS == 1;
		_nearFuturePeriods = _settings.WADMIN_STAT_LOOK_AHEAD_PERIODS;
		_allowFreeformPeriods = _settings.WADMIN_STAT_ALLOW_FREEFORM_PERIODS;
		_reportingPeriodType = (StatusingReportingPeriod)Enum.ToObject(typeof(StatusingReportingPeriod), _settings.WADMIN_STAT_PERIOD_TYPE);
		_reportingDisplayPeriod = (StatusingReportingDisplay)Enum.ToObject(typeof(StatusingReportingDisplay), _settings.WADMIN_TS_DEF_ENTRY_MODE_ENUM);
		_firstDayOfWeek = (DayOfWeek)Enum.ToObject(typeof(DayOfWeek), _settings.WADMIN_WEEK_START_ON_ENUM);
		_timesheetTiedMode = !_settings.IsWADMIN_TS_TIED_MODENull() && _settings.WADMIN_TS_TIED_MODE;
		_importLineClasses = !_settings.IsNull("WADMIN_STAT_IMPORT_LINE_CLASSES") && (bool)_settings["WADMIN_STAT_IMPORT_LINE_CLASSES"];
		_teamTaskMultipleAssignment = _settings.WADMIN_TEAMTASK_MULTIASSIGN;
	}

	public void ChangeSettings()
	{
		_editMode = true;
	}

	public void SaveSettings()
	{
		if (!_editMode)
		{
			throw new StatusingException("Statusing Admin: Attempting to call StatusingAdminSettings::SaveSettings() when object is not currently in edit mode.  Please call ChangeSettings() before making changes.");
		}
		if (_fDirty)
		{
			_pjContext.PSI.AdminWebService.UpdateStatusingSettings((StatusingSettingsDataSet)_ds.GetChanges());
			_ds.AcceptChanges();
		}
	}
}
