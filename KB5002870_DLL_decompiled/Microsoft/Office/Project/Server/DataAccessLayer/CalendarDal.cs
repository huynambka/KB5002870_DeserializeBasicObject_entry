using System;
using System.Data;
using System.Data.SqlClient;
using Microsoft.Office.Project.Server.DataAccessLayer.Generated;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.DataAccessLayer;

internal class CalendarDal : CalendarDalBase
{
	private static TableInfo _currentRevisionCounter = new TableInfo("MSP_CALENDARS", new string[4] { "CAL_UID", "CAL_CURRENT_REV_COUNTER", "CAL_CURRENT_REV_RANK", "MOD_REV_COUNTER" }, new string[1] { "CAL_UID" }, hasShadowTable: false, hasTimestamps: true);

	internal CalendarDal(DAL dal, DataStoreEnum store)
		: base(dal, store)
	{
	}

	private DataSet AcquireNextCalendarRevisionCounter(string calendars)
	{
		SqlParameter sqlParameter = DAL.SubDal.CreateStoredProcedureParameter("@cal_uids", calendars, DbType.String, ParameterDirection.Input);
		return ExecuteStoredProcedureDataSet("MSP_COUNTER_AcquireNextCalendarRevisionCounter", sqlParameter);
	}

	public DataSet AcquireNextCalendarRevisionCounter(Guid[] calendars)
	{
		string[] array = PSDBUtility.GuidArrayToCommaDelimitedStringArray(calendars);
		DataSet dataSet = null;
		string[] array2 = array;
		foreach (string calendars2 in array2)
		{
			if (dataSet == null)
			{
				dataSet = AcquireNextCalendarRevisionCounter(calendars2);
			}
			else
			{
				dataSet.Merge(AcquireNextCalendarRevisionCounter(calendars2));
			}
		}
		return dataSet;
	}

	public void WriteCurrentRevisionCounter(DataTable currentRevisionCounterTable)
	{
		if (currentRevisionCounterTable.Rows.Count > 0)
		{
			for (int i = 0; i < currentRevisionCounterTable.Rows.Count; i++)
			{
				currentRevisionCounterTable.Rows[i].AcceptChanges();
				currentRevisionCounterTable.Rows[i].SetModified();
			}
			UpdateDataTableIgnoreNullValues(_currentRevisionCounter, currentRevisionCounterTable, DataRowState.Modified);
		}
	}
}
