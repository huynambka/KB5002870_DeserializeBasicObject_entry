using System;
using System.Web.UI;

namespace Microsoft.SharePoint.WebControls;

internal class RegisteredHeadScript
{
	private Control _control;

	private Type _type;

	private string _key;

	private string _script;

	private bool _addScriptTags;

	private string _url;

	internal Control Control => _control;

	internal Type Type => _type;

	internal string Key => _key;

	internal string Script => _script;

	internal bool AddScriptTags => _addScriptTags;

	internal string Url => _url;

	internal RegisteredHeadScript(Control control, Type type, string key, string script)
	{
		_control = control;
		_type = type;
		_key = key;
		_script = script;
		_addScriptTags = true;
		_url = null;
	}
}
