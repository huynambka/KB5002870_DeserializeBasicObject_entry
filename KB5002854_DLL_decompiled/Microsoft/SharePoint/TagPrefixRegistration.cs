using System;

namespace Microsoft.SharePoint;

[Serializable]
internal sealed class TagPrefixRegistration
{
	public string TagPrefix { get; set; }

	public string Namespace { get; set; }

	public string Assembly { get; set; }
}
