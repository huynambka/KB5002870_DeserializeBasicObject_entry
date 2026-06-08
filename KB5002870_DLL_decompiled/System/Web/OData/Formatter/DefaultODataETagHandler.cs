using System.Collections.Generic;
using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Web.Http;
using System.Web.OData.Builder.Conventions;
using Microsoft.OData;

namespace System.Web.OData.Formatter;

internal class DefaultODataETagHandler : IETagHandler
{
	private const string NullLiteralInETag = "null";

	private const char Separator = ',';

	public EntityTagHeaderValue CreateETag(IDictionary<string, object> properties)
	{
		if (properties == null)
		{
			throw Error.ArgumentNull("properties");
		}
		if (properties.Count == 0)
		{
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('"');
		bool flag = true;
		foreach (object value2 in properties.Values)
		{
			if (flag)
			{
				flag = false;
			}
			else
			{
				stringBuilder.Append(',');
			}
			string s = ((value2 == null) ? "null" : ConventionsHelpers.GetUriRepresentationForValue(value2));
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			string value = Convert.ToBase64String(bytes);
			stringBuilder.Append(value);
		}
		stringBuilder.Append('"');
		string tag = stringBuilder.ToString();
		return new EntityTagHeaderValue(tag, isWeak: true);
	}

	public IDictionary<string, object> ParseETag(EntityTagHeaderValue etagHeaderValue)
	{
		if (etagHeaderValue == null)
		{
			throw Error.ArgumentNull("etagHeaderValue");
		}
		string text = etagHeaderValue.Tag.Trim('"');
		string[] array = text.Split(',');
		IDictionary<string, object> dictionary = new Dictionary<string, object>();
		for (int i = 0; i < array.Length; i++)
		{
			string s = array[i];
			byte[] bytes = Convert.FromBase64String(s);
			string text2 = Encoding.UTF8.GetString(bytes);
			object obj = ODataUriUtils.ConvertFromUriLiteral(text2, (ODataVersion)0);
			if (obj is ODataNullValue)
			{
				obj = null;
			}
			dictionary.Add(i.ToString(CultureInfo.InvariantCulture), obj);
		}
		return dictionary;
	}
}
