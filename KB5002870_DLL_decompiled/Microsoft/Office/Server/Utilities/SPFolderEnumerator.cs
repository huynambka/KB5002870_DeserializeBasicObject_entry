using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.SharePoint;

namespace Microsoft.Office.Server.Utilities;

internal class SPFolderEnumerator : IEnumerator<SPListItem>, IEnumerator<SPFolder>, IDisposable, IEnumerator
{
	private SPFolderHierarchy m_hierarchy;

	private int m_index = -1;

	object IEnumerator.Current => ((IEnumerator<SPListItem>)this).Current;

	SPFolder IEnumerator<SPFolder>.Current
	{
		get
		{
			if (m_index < m_hierarchy.StartIndex || m_index >= m_hierarchy.EndIndex)
			{
				throw new InvalidOperationException();
			}
			if (m_hierarchy.ThrottledMode)
			{
				return m_hierarchy.ThrottledFolders[m_index];
			}
			return ((IEnumerator<SPListItem>)this).Current.Folder;
		}
	}

	public SPListItem Current
	{
		get
		{
			if (m_index < m_hierarchy.StartIndex || m_index >= m_hierarchy.EndIndex)
			{
				throw new InvalidOperationException();
			}
			return m_hierarchy[m_index];
		}
	}

	public SPFolderEnumerator(SPFolderHierarchy hierarchy)
	{
		if (hierarchy == null)
		{
			throw new ArgumentNullException("hierarchy");
		}
		hierarchy.ThrowIfRecursiveThrottledMode();
		m_hierarchy = hierarchy;
	}

	void IDisposable.Dispose()
	{
	}

	public bool MoveNext()
	{
		checked
		{
			if (m_index < 0)
			{
				m_index = m_hierarchy.StartIndex;
			}
			else
			{
				m_index++;
				if (!m_hierarchy.ThrottledMode && !m_hierarchy.Recursive)
				{
					while (m_index < m_hierarchy.EndIndex && m_hierarchy[m_index].Path.DecodedUrl.LastIndexOf('/') > m_hierarchy.FolderWebRelativePath.DecodedUrl.Length)
					{
						m_index++;
					}
				}
			}
			return m_index < m_hierarchy.EndIndex;
		}
	}

	public void Reset()
	{
		m_index = -1;
	}
}
