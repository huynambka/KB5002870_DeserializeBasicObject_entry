using System.Reflection;
using System.Resources;

namespace Microsoft.Office.TranslationServices.Parsing;

internal class ParserResourceHelper
{
	private static ResourceManager sm_resources = null;

	public static string GetString(string name)
	{
		if (sm_resources == null)
		{
			string text = "Microsoft.Office.TranslationServices.intl";
			string assemblyString = text + ", Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
			sm_resources = new ResourceManager(text, Assembly.Load(assemblyString));
		}
		return sm_resources.GetString(name);
	}
}
