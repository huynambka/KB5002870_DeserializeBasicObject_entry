using Newtonsoft.Json.Linq;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.SharePoint.Signals.Model;

internal abstract class JsonConvertible
{
	protected internal virtual JObject GetJson()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		return new JObject();
	}

	public sealed override string ToString()
	{
		return ((object)GetJson()).ToString();
	}

	protected static JValue CreateStringValueSafely(string value)
	{
		if (value == null)
		{
			return JValue.CreateNull();
		}
		return JValue.CreateString(value);
	}
}
