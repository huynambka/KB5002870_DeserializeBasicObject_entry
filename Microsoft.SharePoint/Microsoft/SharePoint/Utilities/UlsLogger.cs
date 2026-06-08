using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FB9 RID: 8121
	public static class UlsLogger<T>
	{
		// Token: 0x060140B2 RID: 82098 RVA: 0x007C39DC File Offset: 0x007C1BDC
		public static void Log(T data, IEnumerable<LogTableSchema<T>> schema)
		{
			if (data == null || schema == null)
			{
				return;
			}
			StringBuilder stringBuilder = new StringBuilder(80);
			foreach (LogTableSchema<T> logTableSchema in schema)
			{
				if (logTableSchema != null && !string.IsNullOrEmpty(logTableSchema.ColumnName) && logTableSchema.Getter != null)
				{
					stringBuilder.AppendFormat("S:{0}={1};", logTableSchema.ColumnName, logTableSchema.Getter(data));
				}
			}
			ULS.SendTraceTag(4859329U, ULSCat.msoulscat_WSS_AuditOptics, ULSTraceLevel.Medium, stringBuilder.ToString());
		}

		// Token: 0x0400D1CD RID: 53709
		private const int defBuffSize = 80;
	}
}
