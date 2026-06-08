using System.Resources;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Conversion;

public sealed class ResourceCache
{
	private ResourceManager _mgr;

	public ResourceCache(ResourceManager resMgr)
	{
		_mgr = resMgr;
	}

	public string GetString(string key, ITextConvCultureProvider cultureProvider)
	{
		return _mgr.GetString(key, cultureProvider.LanguageCulture);
	}
}
