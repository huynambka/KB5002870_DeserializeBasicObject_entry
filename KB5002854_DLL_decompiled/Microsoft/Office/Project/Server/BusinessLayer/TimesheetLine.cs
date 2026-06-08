using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class TimesheetLine : TimesheetLineData
{
	private Dictionary<DateTime, Actuals> _actuals = new Dictionary<DateTime, Actuals>();

	private List<TimesheetCustomField> _customFields = new List<TimesheetCustomField>();

	public Timesheet ParentTimesheet { get; private set; }

	public TimesheetLineData OriginalValues { get; private set; }

	public Actuals this[DateTime date]
	{
		get
		{
			date = date.Date;
			Actuals value = null;
			if (!_actuals.TryGetValue(date, out value))
			{
				value = ParentTimesheet.AddNewActuals(this, date);
				_actuals.Add(date, value);
			}
			return value;
		}
	}

	public bool IsRegularAssignmentLine
	{
		get
		{
			if (base.ValidationType == TimesheetEnum.ValidationType.Verified)
			{
				return ParentTimesheet.GetLineClass(base.ClassUid).ClassType == TimesheetEnum.LineClassType.Regular;
			}
			return false;
		}
	}

	public ReadOnlyCollection<TimesheetCustomField> CustomFields => _customFields.AsReadOnly();

	public ReadOnlyCollection<Actuals> Actuals => _actuals.Values.ToList().AsReadOnly();

	internal TimesheetLine(TimesheetDataSet.LinesRow lineRow, IEnumerable<Actuals> actuals, IEnumerable<TimesheetCustomField> customFields, Timesheet parentTimesheet)
		: base(lineRow, DataRowVersion.Current)
	{
		Action<Actuals> fn = delegate(Actuals actual)
		{
			actual.ParentLine = this;
			_actuals.Add(actual.StartDate, actual);
		};
		actuals.Apply(fn);
		_customFields.AddRange(customFields);
		ParentTimesheet = parentTimesheet;
		OriginalValues = new TimesheetLineData(lineRow, DataRowVersion.Original);
	}

	public void AddCustomField(TimesheetCustomField customField)
	{
		customField.TimesheetLineUid = LineUid;
		_customFields.Add(customField);
	}

	public bool ClearBillableActuals(ISet<Guid> userImported)
	{
		bool hadActuals = false;
		_actuals.Values.Apply(delegate(Actuals actuals)
		{
			if (userImported.Contains(actuals.ParentLine.AssignmentUid.Value))
			{
				if (actuals.ActualWork > 0m || actuals.OvertimeWork > 0m)
				{
					hadActuals = true;
				}
				actuals.ActualWork = 0m;
				actuals.OvertimeWork = 0m;
			}
			actuals.Planned = 0m;
		});
		return hadActuals;
	}

	public void DeleteActualsForDate(DateTime startDate)
	{
		if (_actuals.TryGetValue(startDate.Date, out var value))
		{
			_actuals.Remove(startDate.Date);
			value.Delete();
		}
	}

	public void DeleteCustomField(Guid mdPropUid)
	{
		TimesheetCustomField timesheetCustomField = _customFields.FirstOrDefault((TimesheetCustomField cf) => cf.MdPropUid == mdPropUid);
		if (timesheetCustomField != null)
		{
			_customFields.Remove(timesheetCustomField);
			timesheetCustomField.Delete();
		}
	}

	internal void RevertUnchangedData()
	{
		_actuals.Values.Apply(delegate(Actuals actuals)
		{
			actuals.RevertUnchangedData();
		});
		_customFields.Apply(delegate(TimesheetCustomField customField)
		{
			customField.RevertUnchangedData();
		});
	}
}
