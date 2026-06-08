using System.Collections.Generic;

namespace Microsoft.SharePoint.WebControls;

internal sealed class ModuleLinkCacheValue
{
	public string RequireJsConfigScriptBlock { get; set; }

	public string LoaderContextScriptBlock { get; set; }

	public List<string> ParallelDownloadScripts { get; set; }

	public string RequirePath { get; set; }

	public string ModuleNameMappingJSONString { get; set; }
}
