using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.DocumentManagement.MetadataNavigation;

internal sealed class ViewSettingsCollection : KeyedCollection<string, NodeViewSettings>
{
	private MetadataNavigationHierarchy m_hierarchy;

	private bool ensuredFolderUrls;

	internal MetadataNavigationHierarchy Hierarchy => m_hierarchy;

	internal bool IsRootLocation => Hierarchy == null;

	internal bool IsFolderHierarchy
	{
		get
		{
			if (Hierarchy != null)
			{
				return Hierarchy.IsFolderHierarchy;
			}
			return false;
		}
	}

	internal ViewSettingsCollection(MetadataNavigationItem mdnItem)
	{
		m_hierarchy = mdnItem as MetadataNavigationHierarchy;
	}

	internal ViewSettingsCollection()
	{
	}

	internal NodeViewSettings LookupNodeSettings(string uniqueNodeId)
	{
		if (Contains(uniqueNodeId))
		{
			return base[uniqueNodeId];
		}
		return null;
	}

	private void EnsureFolderUrls(SPList list)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		if (!IsFolderHierarchy || ensuredFolderUrls)
		{
			return;
		}
		ensuredFolderUrls = true;
		if (base.Count == 0)
		{
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "PLV CAML for list {0}", new object[1] { list.Title }), 100u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter() });
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			Dictionary<int, NodeViewSettings> dictionary = new Dictionary<int, NodeViewSettings>();
			using (IEnumerator<NodeViewSettings> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					NodeViewSettings current = enumerator.Current;
					if (!dictionary.ContainsKey(current.FolderId))
					{
						stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "<Value Type=\"Integer\">{0}</Value>", new object[1] { current.FolderId });
						dictionary.Add(current.FolderId, current);
					}
				}
			}
			string format = "<Where>\r\n<In>\r\n    <FieldRef Name=\"ID\"/>\r\n    <Values>{0}</Values>\r\n</In>\r\n</Where>";
			SPQuery val2 = new SPQuery();
			val2.Query = string.Format(CultureInfo.InvariantCulture, format, new object[1] { stringBuilder });
			val2.ViewFields = "<FieldRef Name=\"ID\"/>";
			val2.ViewAttributes = "Scope=\"RecursiveAll\" ";
			val2.RowLimit = (uint)base.Count;
			SPListItemCollection val3 = list.GetItems(val2);
			if (val3 == null)
			{
				return;
			}
			foreach (SPListItem item in (SPBaseCollection)val3)
			{
				SPListItem val4 = item;
				int iD = ((SPItem)val4).ID;
				if (dictionary.ContainsKey(((SPItem)val4).ID))
				{
					NodeViewSettings nodeViewSettings = dictionary[iD];
					nodeViewSettings.FolderUrl = val4.Url;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal NodeViewSettings LookupFolderNodeSettings(SPList list, string folderUrl)
	{
		NodeViewSettings result = null;
		EnsureFolderUrls(list);
		Dictionary<string, Guid> dictionary = new Dictionary<string, Guid>();
		using (IEnumerator<NodeViewSettings> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				NodeViewSettings current = enumerator.Current;
				if (current.FolderId == 0)
				{
					result = current;
				}
				if (!string.IsNullOrEmpty(current.FolderUrl) && !string.IsNullOrEmpty(current.UniqueNodeId))
				{
					Guid guid = StringUtility.ParseGuid(current.UniqueNodeId);
					if (guid != Guid.Empty)
					{
						dictionary.Add(current.FolderUrl.ToUpperInvariant(), guid);
					}
				}
			}
		}
		List<string> list2 = new List<string>(dictionary.Keys);
		list2.Sort();
		string text = UrlUtility.EnsureTrailingSlash(list.ParentWeb.ServerRelativeUrl);
		if (folderUrl.StartsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			folderUrl = folderUrl.Substring(text.Length);
		}
		int num = list2.BinarySearch(folderUrl.ToUpperInvariant());
		if (num >= 0)
		{
			goto IL_0107;
		}
		num = ~num - 1;
		if (num >= 0)
		{
			string value = list2[num] + "/";
			if (folderUrl.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				goto IL_0107;
			}
		}
		goto IL_012c;
		IL_0107:
		result = base[dictionary[list2[num]].ToString()];
		goto IL_012c;
		IL_012c:
		return result;
	}

	protected override string GetKeyForItem(NodeViewSettings nodeViewSettings)
	{
		if (nodeViewSettings != null)
		{
			return nodeViewSettings.UniqueNodeId;
		}
		return string.Empty;
	}
}
