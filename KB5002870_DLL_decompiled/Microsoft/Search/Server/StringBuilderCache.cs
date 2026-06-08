using System;
using System.Collections;
using System.Text;

namespace Microsoft.Search.Server;

[Obsolete("Do not use this relic from the SPS 2003 code base")]
internal class StringBuilderCache
{
	private ArrayList m_rgStringBuilderBuffer;

	internal StringBuilderCache()
	{
		m_rgStringBuilderBuffer = new ArrayList();
	}

	internal StringBuilder AcquireStringBuilder(int size)
	{
		if (m_rgStringBuilderBuffer.Count == 0)
		{
			return new StringBuilder(size);
		}
		StringBuilder stringBuilder = m_rgStringBuilderBuffer[m_rgStringBuilderBuffer.Count - 1] as StringBuilder;
		m_rgStringBuilderBuffer.RemoveAt(m_rgStringBuilderBuffer.Count - 1);
		stringBuilder.Length = 0;
		return stringBuilder;
	}

	internal string ReleaseStringBuilder(StringBuilder sbReleased)
	{
		m_rgStringBuilderBuffer.Add(sbReleased);
		return sbReleased.ToString();
	}
}
