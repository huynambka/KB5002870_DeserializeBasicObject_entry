using System;

namespace Microsoft.Web.Design;

[Serializable]
internal class ThemeData
{
	private string[] _cssFiles;

	private string _name;

	private string _path;

	private string _themeDefinition;

	public string[] CssFiles => _cssFiles;

	public string Name => _name;

	public string Path => _path;

	public string ThemeDefinition => _themeDefinition;

	internal ThemeData(string name, string path, string definition, string[] cssFiles)
	{
		_name = name;
		_path = path;
		_themeDefinition = definition;
		_cssFiles = cssFiles;
	}
}
