using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Tasks;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;

namespace Microsoft.Office.Project.PWA.StatusingLib;

internal class XmlGridAssnPeriodDataBinding : XmlGridBinding
{
	private AssnCntr assnCntr;

	private AssnNode assnNode;

	private TaskNode taskNode;

	private RscConst.RscType resType;

	private DateTime dtStart;

	private DateTime dtEnd;

	private TimeSpan tsInterval;

	private List<DateTime> dates;

	private Dictionary<string, XmlGridError> actualerr;

	private Dictionary<string, XmlGridError> overtimeerr;

	private XmlGridRow rowplanned;

	private XmlGridRow rowwork;

	private XmlGridRow rowovertime;

	public List<DateTime> Dates => dates;

	public XmlGridAssnPeriodDataBinding(AssnCntr assncntr, AssnNode assnnode, TaskNode tasknode, RscConst.RscType restype, XmlGridStructure gridstruct, DateTime start, DateTime end, TimeSpan interval)
		: base(gridstruct)
	{
		assnCntr = assncntr;
		assnNode = assnnode;
		taskNode = tasknode;
		resType = restype;
		dtStart = start;
		dtEnd = end;
		tsInterval = interval;
		actualerr = new Dictionary<string, XmlGridError>();
		overtimeerr = new Dictionary<string, XmlGridError>();
		rowplanned = new XmlGridRow(this, 0, 0, isHeader: false, isReadonly: true, null);
		rowwork = new XmlGridRow(this, 1, 0, isHeader: false, isReadonly: false, null);
		rowovertime = new XmlGridRow(this, 2, 0, isHeader: false, isReadonly: false, null);
		GenerateProps();
	}

	private void GenerateProps()
	{
		_propDescCol = new PropertyDescriptorCollection(new XmlGridPropertyDescriptor[0]);
		_propDescCol.Add(new XmlGridPropertyDescriptor(new DataColumn("Key")));
		new TextConverter(PJContext.Current);
		dates = new List<DateTime>();
		DateTime dateTime = dtStart;
		while (dateTime <= dtEnd)
		{
			DateTime dateTime2 = dateTime + tsInterval;
			DataColumn dataColumn = new DataColumn(dateTime.ToString("d", CultureInfo.InvariantCulture), DbType.Double.GetType());
			_propDescCol.Add(new XmlGridPropertyDescriptor(dataColumn));
			dates.Add(dateTime);
			dateTime = dateTime2;
		}
	}

	public override void CreateGridRows()
	{
		rows = new XmlGridRowCollection();
		rowplanned["Key"] = 0;
		rowwork["Key"] = 1;
		rowovertime["Key"] = 2;
		foreach (DateTime date in dates)
		{
			DateTime dtFinish = date + tsInterval;
			object value;
			object value2;
			object value3;
			if (resType == RscConst.RscType.s_rid_cost)
			{
				value = assnCntr.GetPeriodCost(assnNode, date, dtFinish);
				value2 = assnCntr.GetPeriodActualCost(assnNode, date, dtFinish);
				value3 = assnCntr.GetPeriodActualOvtCost(assnNode, date, dtFinish);
			}
			else
			{
				value = assnCntr.GetPeriodWork(assnNode, date, dtFinish);
				value2 = assnCntr.GetPeriodActualWork(assnNode, date, dtFinish);
				value3 = assnCntr.GetPeriodActualOvtWork(assnNode, date, dtFinish);
			}
			rowplanned.AddColumn(date.ToString("d", CultureInfo.InvariantCulture), value);
			rowwork.AddColumn(date.ToString("d", CultureInfo.InvariantCulture), value2);
			rowovertime.AddColumn(date.ToString("d", CultureInfo.InvariantCulture), value3);
			rowplanned.AddColumn(date.ToString("d", CultureInfo.InvariantCulture), value);
			rowwork.AddColumn(date.ToString("d", CultureInfo.InvariantCulture), value2);
			rowovertime.AddColumn(date.ToString("d", CultureInfo.InvariantCulture), value3);
		}
		rows.Add("0", rowplanned);
		rows.Add("1", rowwork);
		rows.Add("2", rowovertime);
	}

	public override void UpdateRow(string rowid, string colid, object value)
	{
		DateTime dateTime = DateTime.Parse(colid, CultureInfo.InvariantCulture);
		DateTime dateTime2 = dateTime + tsInterval;
		uint pid = 0u;
		if (rowid == "1")
		{
			pid = ((resType != RscConst.RscType.s_rid_cost) ? 251658250u : 251658263u);
		}
		if (rowid == "2")
		{
			pid = ((resType != RscConst.RscType.s_rid_cost) ? 251658251u : 251658264u);
		}
		assnCntr.SetPeriodData(assnNode.guid, pid, dateTime, dateTime2, value, fRollup: false, fDisableSlowTaskRecompution: false);
	}

	public override void SetDataError(string rowid, string colid, string badvalue, string errmsg)
	{
		if (rowid == "1")
		{
			XmlGridError xmlGridError = new XmlGridError(badvalue, errmsg);
			actualerr.Add(colid, xmlGridError);
			rowwork.SetColumnError(colid, xmlGridError);
		}
		if (rowid == "2")
		{
			XmlGridError xmlGridError2 = new XmlGridError(badvalue, errmsg);
			overtimeerr.Add(colid, xmlGridError2);
			rowovertime.SetColumnError(colid, xmlGridError2);
		}
	}

	public override XmlGridError GetDataError(string rowid, string colid)
	{
		if (rowid == "1")
		{
			return actualerr[colid];
		}
		if (rowid == "2")
		{
			return overtimeerr[colid];
		}
		return null;
	}

	public override void ClearDataError(string rowid, string colid)
	{
		if (rowid == "1" && actualerr.ContainsKey(colid))
		{
			actualerr.Remove(colid);
		}
		if (rowid == "2" && overtimeerr.ContainsKey(colid))
		{
			overtimeerr.Remove(colid);
		}
	}

	public override void DeleteRow(string rowid)
	{
		throw new StatusingException("Cannot delete a row from a timephased grid.");
	}

	public override string NewRow()
	{
		throw new StatusingException("Cannot add a row to a timephased grid.");
	}
}
