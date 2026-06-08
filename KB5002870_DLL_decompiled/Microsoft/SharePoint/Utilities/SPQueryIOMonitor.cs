using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities;

internal class SPQueryIOMonitor : SPSqlPerformanceMonitor
{
	private const string m_Name = "SQL IO Performance Monitor";

	private const string m_Description = "Monitor the entensive IO operations on the SQL server";

	private uint m_MaxIO;

	public override string Name => "SQL IO Performance Monitor";

	public override string Description => "Monitor the entensive IO operations on the SQL server";

	public override object Value
	{
		get
		{
			GetTopIOQueries();
			return m_MaxIO;
		}
	}

	public override object LastValue => m_MaxIO;

	public override bool ValueIsExcessive
	{
		get
		{
			float num = (float)Value;
			return num > m_MaxValue;
		}
	}

	public override string DiagnosticData
	{
		get
		{
			string result = string.Empty;
			SPSQLQueryIODataProvider diagnosticDataProvider = GetDiagnosticDataProvider<SPSQLQueryIODataProvider>();
			if (diagnosticDataProvider != null)
			{
				result = diagnosticDataProvider.DiagnosticData;
			}
			return result;
		}
	}

	public override string RenderValueForWeb()
	{
		return DiagnosticData;
	}

	public SPQueryIOMonitor(SPDatabase database)
		: base(database)
	{
		AddDiagnosticDataProvider(new SPSQLQueryIODataProvider(database));
	}

	public SPQueryIOMonitor(SPDatabase database, uint min, uint max)
		: base(database, min, max)
	{
		AddDiagnosticDataProvider(new SPSQLQueryIODataProvider(database));
	}

	private void GetTopIOQueries()
	{
		SPSQLQueryIODataProvider diagnosticDataProvider = GetDiagnosticDataProvider<SPSQLQueryIODataProvider>();
		if (diagnosticDataProvider == null)
		{
			return;
		}
		List<Dictionary<string, object>> list = diagnosticDataProvider.Collect(0u, (uint)m_MaxValue, DateTime.Now.Subtract(TimeSpan.FromMinutes(5.0)));
		if (list.Count > 0)
		{
			object obj = list[0]["Total IO"];
			if (obj != null)
			{
				m_MaxIO = (uint)obj;
			}
		}
	}
}
