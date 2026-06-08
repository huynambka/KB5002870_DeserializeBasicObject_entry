using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Powerpoint.Core.Interface;

[Serializable]
public abstract class OutBaseRenderParams
{
	private List<ResourceIdToFilePath> m_idToPathList;

	public IList<ResourceIdToFilePath> IdToPathList
	{
		get
		{
			return m_idToPathList;
		}
		set
		{
			if (value != null)
			{
				m_idToPathList = new List<ResourceIdToFilePath>(value);
				return;
			}
			throw new ArgumentNullException("value");
		}
	}
}
