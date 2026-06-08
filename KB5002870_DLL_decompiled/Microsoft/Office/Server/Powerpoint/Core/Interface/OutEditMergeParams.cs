using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[Serializable]
public sealed class OutEditMergeParams : OutBaseRenderParams
{
	private byte[] m_xmlBytes;

	public byte[] XmlBytes
	{
		get
		{
			return m_xmlBytes;
		}
		set
		{
			if (value != null)
			{
				m_xmlBytes = value;
				return;
			}
			throw new ArgumentNullException("value");
		}
	}
}
