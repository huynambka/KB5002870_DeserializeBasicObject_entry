using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class SPMimeMappingKey : SPAutoSerializingObject
{
	private static IEqualityComparer<string> s_comparerExtension = StringComparer.OrdinalIgnoreCase;

	private static IEqualityComparer<string> s_comparerProgId = StringComparer.Ordinal;

	[Persisted]
	private string m_extension;

	[Persisted]
	private string m_progId;

	internal string Extension => m_extension;

	internal string ProgId => m_progId;

	public SPMimeMappingKey()
	{
	}

	internal SPMimeMappingKey(string extension, string progId)
	{
		m_extension = extension;
		m_progId = progId;
	}

	public override bool Equals(object other)
	{
		if (other is SPMimeMappingKey sPMimeMappingKey && s_comparerExtension.Equals(Extension, sPMimeMappingKey.Extension))
		{
			return s_comparerProgId.Equals(ProgId, sPMimeMappingKey.ProgId);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return s_comparerExtension.GetHashCode(Extension) ^ s_comparerProgId.GetHashCode(ProgId);
	}
}
