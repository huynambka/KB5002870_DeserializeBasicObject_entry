using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.Fields;

internal class Serializer
{
	private static readonly char[] ConstNameValuePairDelimiters = new char[1] { '&' };

	private static readonly char[] ConstNameAndValueDelimiters = new char[1] { '=' };

	internal static void DeserializePackedAttributeString(string packedAttributeString, ref Dictionary<string, string> packedAttributesDictionary)
	{
		if (packedAttributesDictionary == null)
		{
			packedAttributesDictionary = new Dictionary<string, string>();
		}
		if (string.IsNullOrEmpty(packedAttributeString))
		{
			return;
		}
		string[] array = packedAttributeString.Split(ConstNameValuePairDelimiters);
		int num = 0;
		string[] array2 = array;
		foreach (string text in array2)
		{
			num = checked(num + 1);
			string[] array3 = text.Split(ConstNameAndValueDelimiters);
			if (array3.Length == 2 && !string.IsNullOrEmpty(array3[0]))
			{
				packedAttributesDictionary[array3[0].ToUpperInvariant()] = HttpUtility.UrlDecode(array3[1]);
			}
		}
	}

	internal static string SerializePackedAttributeHashTable(Dictionary<string, string> packedAttributes)
	{
		Dictionary<string, string>.Enumerator enumerator = packedAttributes.GetEnumerator();
		StringBuilder stringBuilder = new StringBuilder(string.Empty);
		while (enumerator.MoveNext())
		{
			if (!string.IsNullOrEmpty(enumerator.Current.Key))
			{
				string text = SPEncode.UrlEncode(enumerator.Current.Value);
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", enumerator.Current.Key, ConstNameAndValueDelimiters[0], text, ConstNameValuePairDelimiters[0]);
			}
		}
		string text2 = stringBuilder.ToString();
		if (text2 == null)
		{
			text2 = string.Empty;
		}
		return text2;
	}

	public static int Int32FromString(string attributeValue)
	{
		int result = 0;
		if (!int.TryParse(attributeValue, out result))
		{
			result = 0;
		}
		return result;
	}

	public static string Int32ToString(int value, int minimumValue)
	{
		string result = string.Empty;
		if (value >= minimumValue)
		{
			result = value.ToString(CultureInfo.InvariantCulture);
		}
		return result;
	}
}
