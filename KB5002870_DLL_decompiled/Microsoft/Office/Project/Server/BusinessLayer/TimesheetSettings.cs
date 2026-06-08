using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetSettings
{
	private Dictionary<Guid, TimesheetLineClass> _lineClasses;

	private TimesheetAdminSettings _adminSettings;

	internal ReadOnlyCollection<TimesheetLineClass> LineClasses
	{
		get
		{
			if (_lineClasses == null)
			{
				throw new InvalidOperationException("LineClasses was requested, but not specified to be retrieved at initialization");
			}
			return _lineClasses.Values.ToList().AsReadOnly();
		}
	}

	internal TimesheetAdminSettings AdminSettings
	{
		get
		{
			if (_adminSettings == null)
			{
				throw new InvalidOperationException("AdminSettings was requested, but not specified to be retrieved at initialization");
			}
			return _adminSettings;
		}
	}

	internal HashSet<Guid> TimesheetManagers { get; private set; }

	internal bool CurrentUserHasLineApprovalAuthority { get; private set; }

	private TimesheetLineClassDataSet.LineClassesDataTable ConvertToTypedLineClassDataTable(DataTable untypedTable)
	{
		TimesheetLineClassDataSet.LineClassesDataTable lineClasses = new TimesheetLineClassDataSet.LineClassesDataTable();
		untypedTable?.Rows.OfType<DataRow>().Apply(delegate(DataRow row)
		{
			lineClasses.ImportRow(row);
		});
		return lineClasses;
	}

	internal TimesheetSettings(DataSet settingsData)
	{
		if (settingsData.Tables["Admin"] != null)
		{
			_adminSettings = new TimesheetAdminSettings(settingsData.Tables["Admin"]);
		}
		if (settingsData.Tables["LineClass"] != null)
		{
			_lineClasses = new Dictionary<Guid, TimesheetLineClass>();
			ConvertToTypedLineClassDataTable(settingsData.Tables["LineClass"]).OfType<TimesheetLineClassDataSet.LineClassesRow>().Apply(delegate(TimesheetLineClassDataSet.LineClassesRow lineClassesRow)
			{
				_lineClasses.Add(lineClassesRow.TS_LINE_CLASS_UID, new TimesheetLineClass(lineClassesRow));
			});
		}
		if (settingsData.Tables["LineApprovalAuthority"] != null && settingsData.Tables["LineApprovalAuthority"].Rows.Count == 1)
		{
			DataRow row = settingsData.Tables["LineApprovalAuthority"].Rows[0];
			CurrentUserHasLineApprovalAuthority = row.Field<int>("Authorized") > 0;
		}
		if (settingsData.Tables["Managers"] != null)
		{
			TimesheetManagers = (from row2 in settingsData.Tables["Managers"].Rows.OfType<DataRow>()
				where row2.Field<int>("RES_IS_ACTIVE") > 0
				select row2.Field<Guid>("RES_UID")).ToSet();
		}
	}

	internal TimesheetLineClass GetLineClassByUid(Guid lineClassUid)
	{
		_lineClasses.TryGetValue(lineClassUid, out var value);
		if (value == null)
		{
			throw new ArgumentException("Line class does not exist with requested uid: " + lineClassUid);
		}
		return value;
	}
}
