using System.Collections.Generic;

namespace Microsoft.Office.Web.Common.WebService;

public class ShellServiceInformation : AShellServiceInformation, IWireDeserializable
{
	private const string KeyCssUrl = "CssUrl";

	private const string KeyJsUrl = "JsUrl";

	private const string KeyNavBarDataJson = "NavBarDataJson";

	public string CssUrl { get; set; }

	public string JsUrl { get; set; }

	public string NavBarDataJson { get; set; }

	public override void Serialize(IWireSerializer serializer)
	{
		serializer.AddValue("CssUrl", CssUrl);
		serializer.AddValue("JsUrl", JsUrl);
		serializer.AddValue("NavBarDataJson", NavBarDataJson);
	}

	public void Deserialize(WireDeserializer deserializer)
	{
		using IEnumerator<string> enumerator = deserializer.GetKeys().GetEnumerator();
		while (enumerator.MoveNext())
		{
			switch (enumerator.Current)
			{
			case "CssUrl":
				CssUrl = deserializer.GetString();
				break;
			case "JsUrl":
				JsUrl = deserializer.GetString();
				break;
			case "NavBarDataJson":
				NavBarDataJson = deserializer.GetString();
				break;
			}
		}
	}
}
