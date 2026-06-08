using System.Collections.Generic;
using Microsoft.SharePoint.WebTemplateExtensions.Actions;
using Newtonsoft.Json.Linq;

namespace Microsoft.SharePoint.WebTemplateExtensions.Model;

internal class ScriptAction
{
	public string verb;

	public IScriptActionHandler actionHandler;

	public ICollection<string> stages;

	public IDictionary<string, JToken> additionalData;
}
