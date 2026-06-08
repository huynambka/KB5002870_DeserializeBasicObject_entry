using System;
using System.Text;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FBA RID: 8122
	public static class AuditOpticsUtils
	{
		// Token: 0x060140B3 RID: 82099 RVA: 0x007C3A80 File Offset: 0x007C1C80
		public static string Format<T>(T[] vals) where T : struct, IComparable, IFormattable, IConvertible
		{
			return AuditOpticsUtils.Format<T>(vals, 80);
		}

		// Token: 0x060140B4 RID: 82100 RVA: 0x007C3A8C File Offset: 0x007C1C8C
		public static string Format<T>(T[] vals, int bufferSize) where T : struct, IComparable, IFormattable, IConvertible
		{
			StringBuilder stringBuilder = new StringBuilder(bufferSize);
			if (vals != null)
			{
				bool flag = false;
				foreach (T t in vals)
				{
					if (flag)
					{
						stringBuilder.Append(",");
					}
					else
					{
						flag = true;
					}
					stringBuilder.Append(t.ToString());
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060140B5 RID: 82101 RVA: 0x007C3AEF File Offset: 0x007C1CEF
		public static string Format(bool val)
		{
			if (!val)
			{
				return "0";
			}
			return "1";
		}
	}
}
