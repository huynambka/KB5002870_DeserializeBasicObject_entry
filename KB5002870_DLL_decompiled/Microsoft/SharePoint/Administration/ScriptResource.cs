using System.Collections.Generic;
using System.Text;

namespace Microsoft.SharePoint.Administration;

internal sealed class ScriptResource
{
	public string Name { get; set; }

	public string Path { get; set; }

	public bool Localized { get; set; }

	public string Hash { get; set; }

	public IDictionary<string, string> LocalizedHashes { get; set; }

	internal string GetScriptPath(string culture)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		string value = Hash;
		if (Localized && !string.IsNullOrEmpty(culture))
		{
			stringBuilder.Append(culture);
			stringBuilder.Append("/");
			if (LocalizedHashes != null)
			{
				LocalizedHashes.TryGetValue(culture, out value);
			}
		}
		if (!string.IsNullOrEmpty(value))
		{
			stringBuilder.Append(Name);
			stringBuilder.Append("-");
			stringBuilder.Append(value);
			stringBuilder.Append(".js");
		}
		else
		{
			stringBuilder.Append(Path);
		}
		return stringBuilder.ToString().ToLowerInvariant();
	}
}
