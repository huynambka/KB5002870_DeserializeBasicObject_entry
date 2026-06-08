using System;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[CLSCompliant(false)]
[Serializable]
public sealed class ResourceIdToFilePath
{
	private uint m_resourceId;

	private string m_filePath;

	public uint ResourceId
	{
		get
		{
			return m_resourceId;
		}
		set
		{
			m_resourceId = value;
		}
	}

	public string FilePath
	{
		get
		{
			return m_filePath;
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				m_filePath = value;
				return;
			}
			throw new ArgumentNullException("value");
		}
	}

	public ResourceIdToFilePath(uint resourceId, string filePath)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			throw new ArgumentNullException("filePath");
		}
		m_resourceId = resourceId;
		m_filePath = filePath;
	}
}
