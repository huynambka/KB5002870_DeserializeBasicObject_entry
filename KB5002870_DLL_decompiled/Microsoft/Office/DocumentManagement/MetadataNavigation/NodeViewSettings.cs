using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal sealed class NodeViewSettings : KeyedCollection<Guid, ConfiguredView>
{
	private string m_uniqueNodeId;

	private ViewSettingsCollection m_vsc;

	internal static Guid HierarchyRootNodeId = new Guid("{797DDB84-2A11-464d-9F70-609427BC2651}");

	internal ViewSettingsCollection ParentCollection => m_vsc;

	internal string UniqueNodeId => m_uniqueNodeId;

	internal int FolderId { get; set; }

	internal string FolderUrl { get; set; }

	internal Guid DefaultViewId
	{
		get
		{
			int num = int.MaxValue;
			Guid result = Guid.Empty;
			using IEnumerator<ConfiguredView> enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				ConfiguredView current = enumerator.Current;
				if (current.Index >= 0 && current.Index < num)
				{
					num = current.Index;
					result = current.ViewId;
				}
			}
			return result;
		}
	}

	protected override Guid GetKeyForItem(ConfiguredView configuredView)
	{
		return configuredView?.ViewId ?? Guid.Empty;
	}

	internal NodeViewSettings(ViewSettingsCollection vsc, string uniqueNodeId, int folderId)
	{
		if (vsc.IsRootLocation || (folderId == 0 && vsc.IsFolderHierarchy))
		{
			m_uniqueNodeId = string.Empty;
		}
		else
		{
			m_uniqueNodeId = uniqueNodeId;
		}
		m_vsc = vsc;
		FolderId = (vsc.IsFolderHierarchy ? folderId : 0);
	}

	internal void EnsureViewSelected(ConfiguredView cv)
	{
		if (Contains(cv.ViewId))
		{
			cv = base[cv.ViewId];
		}
		else
		{
			Add(cv);
		}
		if (cv.Index >= 0)
		{
			return;
		}
		int num = -1;
		using (IEnumerator<ConfiguredView> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ConfiguredView current = enumerator.Current;
				if (current.Index > num)
				{
					num = current.Index;
				}
			}
		}
		num++;
		cv.Index = num;
	}
}
