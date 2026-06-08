using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

public static class UlsLogger<T>
{
	private const int defBuffSize = 80;

	public static void Log(T data, IEnumerable<LogTableSchema<T>> schema)
	{
		if (data == null || schema == null)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder(80);
		foreach (LogTableSchema<T> item in schema)
		{
			if (item != null && !string.IsNullOrEmpty(item.ColumnName) && item.Getter != null)
			{
				stringBuilder.AppendFormat("S:{0}={1};", item.ColumnName, item.Getter(data));
			}
		}
		ULS.SendTraceTag(4859329u, ULSCat.msoulscat_WSS_AuditOptics, ULSTraceLevel.Medium, stringBuilder.ToString());
	}
}
