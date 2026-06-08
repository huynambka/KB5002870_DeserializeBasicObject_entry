using System;

namespace Microsoft.Office.Server.Search.Connector.BDC;

internal class QualifiedName
{
	private string @namespace;

	private string name;

	internal string Name => name;

	internal string Namespace => @namespace;

	internal QualifiedName(string name, string @namespace)
	{
		Util.EnsureNotNullOrEmpty("name", name);
		Util.EnsureNotNull("namespace", @namespace);
		this.name = name;
		this.@namespace = @namespace;
	}

	internal static bool Equals(QualifiedName qn1, QualifiedName qn2)
	{
		if (qn1 != null && qn2 != null)
		{
			if (string.Equals(qn1.Name, qn2.Name, StringComparison.Ordinal))
			{
				return string.Equals(qn1.Namespace, qn2.Namespace, StringComparison.Ordinal);
			}
			return false;
		}
		return false;
	}
}
