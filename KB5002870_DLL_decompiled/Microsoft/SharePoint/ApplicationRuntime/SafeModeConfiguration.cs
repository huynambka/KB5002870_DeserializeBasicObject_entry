using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SafeModeConfiguration
{
	internal PageParserPathDirectoryNode m_pageParserPathDirectoryRootNode;

	internal HashSet<Type> m_allowedConvertTypeList;

	internal List<AllowedWPPropertyNode> m_allowedWPPropertyList;

	internal HashSet<Assembly> m_allowedAccessSensitivePropertiesAssemblyList;

	internal Dictionary<string, HashSet<object>> m_allowedListItems;

	private bool m_allowPageLevelTrace;

	private int m_maxControls = 200;

	private int m_directFileDependencies = 10;

	private int m_totalFileDependencies = 50;

	private bool m_controlCompatMode;

	private bool m_callStack;

	internal HashSet<Assembly> AllowedAccessSensitivePropertiesAssemblyList => m_allowedAccessSensitivePropertiesAssemblyList;

	internal Dictionary<string, HashSet<object>> AllowedListItems => m_allowedListItems;

	internal HashSet<Type> AllowedConvertTypeList => m_allowedConvertTypeList;

	internal List<AllowedWPPropertyNode> AllowedWPPropertyList => m_allowedWPPropertyList;

	internal PageParserPathDirectoryNode PageParserPathDirectoryRootNode => m_pageParserPathDirectoryRootNode;

	internal bool AllowPageLevelTrace
	{
		get
		{
			return m_allowPageLevelTrace;
		}
		set
		{
			m_allowPageLevelTrace = value;
		}
	}

	internal int MaxControls
	{
		get
		{
			return m_maxControls;
		}
		set
		{
			m_maxControls = value;
		}
	}

	internal int DirectFileDependencies
	{
		get
		{
			return m_directFileDependencies;
		}
		set
		{
			m_directFileDependencies = value;
		}
	}

	internal int TotalFileDependencies
	{
		get
		{
			return m_totalFileDependencies;
		}
		set
		{
			m_totalFileDependencies = value;
		}
	}

	internal bool ControlCompatMode
	{
		get
		{
			return m_controlCompatMode;
		}
		set
		{
			m_controlCompatMode = value;
		}
	}

	internal bool CallStack
	{
		get
		{
			return m_callStack;
		}
		set
		{
			m_callStack = value;
		}
	}

	internal SafeModeConfiguration()
	{
	}

	internal void AddAllowedItem(string allowedItemName, string allowedItemType, string allowedItemAssembly)
	{
		if (!SafeModeSettings.SupportedAllowedItemNames.Contains(allowedItemName) || (string.IsNullOrEmpty(allowedItemType) && string.IsNullOrEmpty(allowedItemAssembly)) || (!string.IsNullOrEmpty(allowedItemType) && !string.IsNullOrEmpty(allowedItemAssembly)))
		{
			return;
		}
		try
		{
			Type type = null;
			Assembly item = null;
			if (!string.IsNullOrEmpty(allowedItemType))
			{
				type = Type.GetType(allowedItemType);
			}
			else
			{
				item = Assembly.Load(allowedItemAssembly);
			}
			if (m_allowedListItems == null)
			{
				m_allowedListItems = new Dictionary<string, HashSet<object>>();
			}
			HashSet<object> value = null;
			if (!m_allowedListItems.TryGetValue(allowedItemName, out value))
			{
				value = new HashSet<object>();
				m_allowedListItems.Add(allowedItemName, value);
			}
			if (type != null)
			{
				value.Add(type);
			}
			else
			{
				value.Add(item);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24686922u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Error happened when adding AddAllowedItem. detail={0}", ex.Message);
		}
	}

	internal void AddAllowedWPProperty(AllowedWPPropertyNode allowPropertyNode)
	{
		if (allowPropertyNode == null)
		{
			return;
		}
		try
		{
			if (m_allowedWPPropertyList == null)
			{
				m_allowedWPPropertyList = new List<AllowedWPPropertyNode>();
			}
			m_allowedWPPropertyList.Add(allowPropertyNode);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Error happened when adding allow property node, detail={0}", ex.Message);
		}
	}

	internal void AddAllowConvertType(string allowConvertType)
	{
		if (string.IsNullOrEmpty(allowConvertType))
		{
			return;
		}
		try
		{
			Type type = Type.GetType(allowConvertType);
			if (m_allowedConvertTypeList == null)
			{
				m_allowedConvertTypeList = new HashSet<Type>();
			}
			m_allowedConvertTypeList.Add(type);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24686922u, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Error happened when adding allow convert type={0}. detail={1}", allowConvertType, ex.Message);
		}
	}

	internal void AddAllowedAccessSensitivePropertiesAssembly(string allowAccessSensitivePropertiesAssembly)
	{
		if (string.IsNullOrEmpty(allowAccessSensitivePropertiesAssembly))
		{
			return;
		}
		try
		{
			Assembly item = Assembly.Load(allowAccessSensitivePropertiesAssembly);
			if (m_allowedAccessSensitivePropertiesAssemblyList == null)
			{
				m_allowedAccessSensitivePropertiesAssemblyList = new HashSet<Assembly>();
			}
			m_allowedAccessSensitivePropertiesAssemblyList.Add(item);
		}
		catch (Exception)
		{
		}
	}

	internal void AddPageParserPathNode(PageParserPathNode pageParserPathNode)
	{
		if (m_pageParserPathDirectoryRootNode == null)
		{
			m_pageParserPathDirectoryRootNode = PageParserPathDirectoryNode.CreateRootNode();
		}
		bool isWildCardMatch = false;
		string text = string.Empty;
		string text2 = string.Empty;
		bool flag = !string.IsNullOrEmpty(pageParserPathNode.VirtualPath);
		if (flag)
		{
			text = DirectoryNode.ToAbsolute(pageParserPathNode.VirtualPath);
			if (!string.IsNullOrEmpty(text))
			{
				text = text.Trim();
			}
			if (!DirectoryNode.IsValidPath(text, PathType.Virtual, out isWildCardMatch))
			{
				throw new WebPartPageUserException(SPResource.GetString("SafModeBadAttributeVirtualPath", "PageParserPath", "VirtualPath", pageParserPathNode.VirtualPath));
			}
		}
		if (!string.IsNullOrEmpty(pageParserPathNode.PhysicalPath))
		{
			text2 = pageParserPathNode.PhysicalPath.Trim();
			if (!DirectoryNode.IsValidPath(text2, PathType.Physical, out isWildCardMatch))
			{
				throw new WebPartPageUserException(SPResource.GetString("SafModeBadAttributeVirtualPath", "PageParserPath", "PhysicalPath", pageParserPathNode.PhysicalPath));
			}
			text2 = DirectoryNode.NormalizePhysicalPath(text2);
		}
		if (pageParserPathNode.IncludeSubFoldersAttributeSet && !isWildCardMatch)
		{
			throw new WebPartPageUserException(SPResource.GetString("SafeModeBadAttributeVirtualPathIncludeSubFoldersCombo", "PageParserPath", "IncludeSubFolders", "VirtualPath"));
		}
		if (!m_pageParserPathDirectoryRootNode.AddPath(flag ? text : text2, (!flag) ? PathType.Physical : PathType.Virtual, pageParserPathNode.IncludeSubFolders, new PageParserSettings(pageParserPathNode)))
		{
			throw new WebPartPageUserException(SPResource.GetString("SafeModeBadAttributeDuplicateVirtualPath", "PageParserPath", "VirtualPath", pageParserPathNode.VirtualPath));
		}
	}
}
