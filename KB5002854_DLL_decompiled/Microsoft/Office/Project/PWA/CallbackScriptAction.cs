using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class CallbackScriptAction : ICallbackAction
{
	private string script;

	public CallbackScriptAction(string script)
	{
		this.script = script;
	}

	public string GetScript()
	{
		return script;
	}
}
