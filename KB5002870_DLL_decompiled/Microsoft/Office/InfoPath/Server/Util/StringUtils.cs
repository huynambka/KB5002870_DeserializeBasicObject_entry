using System.Text;
using Microsoft.Office.InfoPath.Server.Resources;

namespace Microsoft.Office.InfoPath.Server.Util;

internal sealed class StringUtils
{
	internal sealed class DelayedExpansionStringId
	{
		private InfoPathResourceManager.Ids _stringId;

		internal DelayedExpansionStringId(InfoPathResourceManager.Ids stringId)
		{
			_stringId = stringId;
		}

		public override string ToString()
		{
			return InfoPathResourceManager.GetString(_stringId);
		}
	}

	internal static string ConvertToManagedFormatString(string oldFormatString)
	{
		if (oldFormatString == null)
		{
			return null;
		}
		if (oldFormatString.IndexOf('\\') != -1)
		{
			oldFormatString = oldFormatString.Replace("\\r", "\r");
			oldFormatString = oldFormatString.Replace("\\n", "\n");
		}
		int num = oldFormatString.IndexOf('%');
		if (num == -1)
		{
			return oldFormatString;
		}
		int num2 = 0;
		StringBuilder stringBuilder = new StringBuilder(oldFormatString.Length);
		while (num2 < oldFormatString.Length)
		{
			stringBuilder.Append(oldFormatString, num2, num - num2);
			if (uint.TryParse(oldFormatString.Substring(num + 1, 1), out var result))
			{
				stringBuilder.Append("{");
				stringBuilder.Append(result - 1);
				stringBuilder.Append("}");
				num2 = num + 5;
			}
			else if (oldFormatString[num + 1] == '%')
			{
				stringBuilder.Append("%");
				num2 = num + 2;
			}
			else
			{
				num2 = num + 1;
			}
			if (num2 >= oldFormatString.Length)
			{
				break;
			}
			num = oldFormatString.IndexOf('%', num2);
			if (num == -1)
			{
				stringBuilder.Append(oldFormatString, num2, oldFormatString.Length - num2);
				break;
			}
		}
		return stringBuilder.ToString();
	}
}
