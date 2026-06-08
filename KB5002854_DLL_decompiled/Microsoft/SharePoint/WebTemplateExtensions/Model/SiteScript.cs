using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities.WebTemplateExtensions;

namespace Microsoft.SharePoint.WebTemplateExtensions.Model;

internal class SiteScript
{
	public IReadOnlyList<ScriptAction> actions;

	public IDictionary<Guid, string> bindata;

	public SiteScriptMetadata metadata;

	public int version;
}
