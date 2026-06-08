using System.Web.UI;

namespace Microsoft.Office.Server.Search.WebControls;

internal class ScriptWebPartScriptBehaviorDescriptor : ScriptBehaviorDescriptor
{
	public ScriptWebPartScriptBehaviorDescriptor(string type, string elementID)
		: base(type, elementID)
	{
	}

	public string GetBehaviorScript()
	{
		return GetScript();
	}
}
