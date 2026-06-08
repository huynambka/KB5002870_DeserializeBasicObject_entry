using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPAlternateStreamProviderKey : SPAutoSerializingObject
{
	internal class SPAlternateStreamProviderKeyComparer : IEqualityComparer<SPAlternateStreamProviderKey>
	{
		public bool Equals(SPAlternateStreamProviderKey key1, SPAlternateStreamProviderKey key2)
		{
			StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
			if (ordinalIgnoreCase.Equals(key1.StreamType, key2.StreamType))
			{
				return ordinalIgnoreCase.Equals(key1.Extension, key2.Extension);
			}
			return false;
		}

		public int GetHashCode(SPAlternateStreamProviderKey key)
		{
			StringComparer ordinalIgnoreCase = StringComparer.OrdinalIgnoreCase;
			return ordinalIgnoreCase.GetHashCode(key.Extension) ^ ordinalIgnoreCase.GetHashCode(key.StreamType);
		}
	}

	[Persisted]
	private string m_extension;

	[Persisted]
	private string m_streamType;

	public string Extension => m_extension;

	public string StreamType => m_streamType;

	public SPAlternateStreamProviderKey()
	{
	}

	public SPAlternateStreamProviderKey(string extension, string streamType)
	{
		m_extension = extension;
		m_streamType = streamType;
	}
}
