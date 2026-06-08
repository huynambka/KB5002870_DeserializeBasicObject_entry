using System;
using System.Collections.Generic;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Internal.Charting.Data;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
[Serializable]
public class ChartDataBindingCollection : List<DataBinding>
{
	public DataBinding GetWebPartTableDataBinding()
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DataBinding current = enumerator.Current;
				if (current.DataSource is DataSourceWebPartTable)
				{
					return current;
				}
			}
		}
		return null;
	}

	public DataBinding GetWebListDataBinding()
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DataBinding current = enumerator.Current;
				if (current.DataSource is DataSourceWebList)
				{
					return current;
				}
			}
		}
		return null;
	}

	public DataBinding GetExcelServiceDataBinding()
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DataBinding current = enumerator.Current;
				if (current.DataSource is DataSourceExcelService)
				{
					return current;
				}
			}
		}
		return null;
	}
}
