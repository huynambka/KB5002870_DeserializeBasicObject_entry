using System.Collections.Generic;

namespace Microsoft.SharePoint.Utilities;

internal class ImageRules
{
	public string url;

	public List<ThemingAnnotations.RecolorImageAttribute> operations;

	public ImageRules(string url, List<ThemingAnnotations.RecolorImageAttribute> operations)
	{
		this.url = url;
		this.operations = operations;
	}
}
