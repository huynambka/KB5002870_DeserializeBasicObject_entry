using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002404 RID: 9220
	internal static class FilterConversions
	{
		// Token: 0x06016AA6 RID: 92838 RVA: 0x008A8AD8 File Offset: 0x008A6CD8
		public static string DateToString(DateTime date)
		{
			string text = ((date.TimeOfDay.Ticks == 0L) ? "yyyy-MM-dd" : "yyyy-MM-dd HH\\:mm\\:ss");
			return date.ToString(text, CultureInfo.InvariantCulture);
		}

		// Token: 0x06016AA7 RID: 92839 RVA: 0x008A8B14 File Offset: 0x008A6D14
		public static DateTime StringToDate(string s)
		{
			DateTime maxValue;
			if (!DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out maxValue))
			{
				maxValue = DateTime.MaxValue;
			}
			return maxValue;
		}
	}
}
