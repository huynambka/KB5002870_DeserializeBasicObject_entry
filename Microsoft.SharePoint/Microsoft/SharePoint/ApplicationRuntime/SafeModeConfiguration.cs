using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FC6 RID: 4038
	internal class SafeModeConfiguration
	{
		// Token: 0x0600A3D9 RID: 41945 RVA: 0x00422D3C File Offset: 0x00420F3C
		internal SafeModeConfiguration()
		{
		}

		// Token: 0x0600A3DA RID: 41946 RVA: 0x00422D60 File Offset: 0x00420F60
		internal void AddAllowedItem(string allowedItemName, string allowedItemType, string allowedItemAssembly)
		{
			if (!SafeModeSettings.SupportedAllowedItemNames.Contains(allowedItemName) || (string.IsNullOrEmpty(allowedItemType) && string.IsNullOrEmpty(allowedItemAssembly)) || (!string.IsNullOrEmpty(allowedItemType) && !string.IsNullOrEmpty(allowedItemAssembly)))
			{
				return;
			}
			try
			{
				Type type = null;
				Assembly assembly = null;
				if (!string.IsNullOrEmpty(allowedItemType))
				{
					type = Type.GetType(allowedItemType);
				}
				else
				{
					assembly = Assembly.Load(allowedItemAssembly);
				}
				if (this.m_allowedListItems == null)
				{
					this.m_allowedListItems = new Dictionary<string, HashSet<object>>();
				}
				HashSet<object> hashSet = null;
				if (!this.m_allowedListItems.TryGetValue(allowedItemName, out hashSet))
				{
					hashSet = new HashSet<object>();
					this.m_allowedListItems.Add(allowedItemName, hashSet);
				}
				if (type != null)
				{
					hashSet.Add(type);
				}
				else
				{
					hashSet.Add(assembly);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24686922U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Error happened when adding AddAllowedItem. detail={0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0600A3DB RID: 41947 RVA: 0x00422E4C File Offset: 0x0042104C
		internal void AddAllowedWPProperty(AllowedWPPropertyNode allowPropertyNode)
		{
			if (allowPropertyNode == null)
			{
				return;
			}
			try
			{
				if (this.m_allowedWPPropertyList == null)
				{
					this.m_allowedWPPropertyList = new List<AllowedWPPropertyNode>();
				}
				this.m_allowedWPPropertyList.Add(allowPropertyNode);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Error happened when adding allow property node, detail={0}", new object[] { ex.Message });
			}
		}

		// Token: 0x0600A3DC RID: 41948 RVA: 0x00422EB4 File Offset: 0x004210B4
		internal void AddAllowConvertType(string allowConvertType)
		{
			if (string.IsNullOrEmpty(allowConvertType))
			{
				return;
			}
			try
			{
				Type type = Type.GetType(allowConvertType);
				if (this.m_allowedConvertTypeList == null)
				{
					this.m_allowedConvertTypeList = new HashSet<Type>();
				}
				this.m_allowedConvertTypeList.Add(type);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(24686922U, ULSCat.msoulscat_WSS_Runtime, ULSTraceLevel.High, "Error happened when adding allow convert type={0}. detail={1}", new object[] { allowConvertType, ex.Message });
			}
		}

		// Token: 0x0600A3DD RID: 41949 RVA: 0x00422F34 File Offset: 0x00421134
		internal void AddAllowedAccessSensitivePropertiesAssembly(string allowAccessSensitivePropertiesAssembly)
		{
			if (string.IsNullOrEmpty(allowAccessSensitivePropertiesAssembly))
			{
				return;
			}
			try
			{
				Assembly assembly = Assembly.Load(allowAccessSensitivePropertiesAssembly);
				if (this.m_allowedAccessSensitivePropertiesAssemblyList == null)
				{
					this.m_allowedAccessSensitivePropertiesAssemblyList = new HashSet<Assembly>();
				}
				this.m_allowedAccessSensitivePropertiesAssemblyList.Add(assembly);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600A3DE RID: 41950 RVA: 0x00422F88 File Offset: 0x00421188
		internal void AddPageParserPathNode(PageParserPathNode pageParserPathNode)
		{
			if (this.m_pageParserPathDirectoryRootNode == null)
			{
				this.m_pageParserPathDirectoryRootNode = PageParserPathDirectoryNode.CreateRootNode();
			}
			bool flag = false;
			string text = string.Empty;
			string text2 = string.Empty;
			bool flag2 = !string.IsNullOrEmpty(pageParserPathNode.VirtualPath);
			if (flag2)
			{
				text = DirectoryNode.ToAbsolute(pageParserPathNode.VirtualPath);
				if (!string.IsNullOrEmpty(text))
				{
					text = text.Trim();
				}
				if (!DirectoryNode.IsValidPath(text, PathType.Virtual, out flag))
				{
					throw new WebPartPageUserException(SPResource.GetString("SafModeBadAttributeVirtualPath", new object[] { "PageParserPath", "VirtualPath", pageParserPathNode.VirtualPath }));
				}
			}
			if (!string.IsNullOrEmpty(pageParserPathNode.PhysicalPath))
			{
				text2 = pageParserPathNode.PhysicalPath.Trim();
				if (!DirectoryNode.IsValidPath(text2, PathType.Physical, out flag))
				{
					throw new WebPartPageUserException(SPResource.GetString("SafModeBadAttributeVirtualPath", new object[] { "PageParserPath", "PhysicalPath", pageParserPathNode.PhysicalPath }));
				}
				text2 = DirectoryNode.NormalizePhysicalPath(text2);
			}
			if (pageParserPathNode.IncludeSubFoldersAttributeSet && !flag)
			{
				throw new WebPartPageUserException(SPResource.GetString("SafeModeBadAttributeVirtualPathIncludeSubFoldersCombo", new object[] { "PageParserPath", "IncludeSubFolders", "VirtualPath" }));
			}
			if (!this.m_pageParserPathDirectoryRootNode.AddPath(flag2 ? text : text2, flag2 ? PathType.Virtual : PathType.Physical, pageParserPathNode.IncludeSubFolders, new PageParserSettings(pageParserPathNode)))
			{
				throw new WebPartPageUserException(SPResource.GetString("SafeModeBadAttributeDuplicateVirtualPath", new object[] { "PageParserPath", "VirtualPath", pageParserPathNode.VirtualPath }));
			}
		}

		// Token: 0x170031EF RID: 12783
		// (get) Token: 0x0600A3DF RID: 41951 RVA: 0x00423122 File Offset: 0x00421322
		internal HashSet<Assembly> AllowedAccessSensitivePropertiesAssemblyList
		{
			get
			{
				return this.m_allowedAccessSensitivePropertiesAssemblyList;
			}
		}

		// Token: 0x170031F0 RID: 12784
		// (get) Token: 0x0600A3E0 RID: 41952 RVA: 0x0042312A File Offset: 0x0042132A
		internal Dictionary<string, HashSet<object>> AllowedListItems
		{
			get
			{
				return this.m_allowedListItems;
			}
		}

		// Token: 0x170031F1 RID: 12785
		// (get) Token: 0x0600A3E1 RID: 41953 RVA: 0x00423132 File Offset: 0x00421332
		internal HashSet<Type> AllowedConvertTypeList
		{
			get
			{
				return this.m_allowedConvertTypeList;
			}
		}

		// Token: 0x170031F2 RID: 12786
		// (get) Token: 0x0600A3E2 RID: 41954 RVA: 0x0042313A File Offset: 0x0042133A
		internal List<AllowedWPPropertyNode> AllowedWPPropertyList
		{
			get
			{
				return this.m_allowedWPPropertyList;
			}
		}

		// Token: 0x170031F3 RID: 12787
		// (get) Token: 0x0600A3E3 RID: 41955 RVA: 0x00423142 File Offset: 0x00421342
		internal PageParserPathDirectoryNode PageParserPathDirectoryRootNode
		{
			get
			{
				return this.m_pageParserPathDirectoryRootNode;
			}
		}

		// Token: 0x170031F4 RID: 12788
		// (get) Token: 0x0600A3E4 RID: 41956 RVA: 0x0042314A File Offset: 0x0042134A
		// (set) Token: 0x0600A3E5 RID: 41957 RVA: 0x00423152 File Offset: 0x00421352
		internal bool AllowPageLevelTrace
		{
			get
			{
				return this.m_allowPageLevelTrace;
			}
			set
			{
				this.m_allowPageLevelTrace = value;
			}
		}

		// Token: 0x170031F5 RID: 12789
		// (get) Token: 0x0600A3E6 RID: 41958 RVA: 0x0042315B File Offset: 0x0042135B
		// (set) Token: 0x0600A3E7 RID: 41959 RVA: 0x00423163 File Offset: 0x00421363
		internal int MaxControls
		{
			get
			{
				return this.m_maxControls;
			}
			set
			{
				this.m_maxControls = value;
			}
		}

		// Token: 0x170031F6 RID: 12790
		// (get) Token: 0x0600A3E8 RID: 41960 RVA: 0x0042316C File Offset: 0x0042136C
		// (set) Token: 0x0600A3E9 RID: 41961 RVA: 0x00423174 File Offset: 0x00421374
		internal int DirectFileDependencies
		{
			get
			{
				return this.m_directFileDependencies;
			}
			set
			{
				this.m_directFileDependencies = value;
			}
		}

		// Token: 0x170031F7 RID: 12791
		// (get) Token: 0x0600A3EA RID: 41962 RVA: 0x0042317D File Offset: 0x0042137D
		// (set) Token: 0x0600A3EB RID: 41963 RVA: 0x00423185 File Offset: 0x00421385
		internal int TotalFileDependencies
		{
			get
			{
				return this.m_totalFileDependencies;
			}
			set
			{
				this.m_totalFileDependencies = value;
			}
		}

		// Token: 0x170031F8 RID: 12792
		// (get) Token: 0x0600A3EC RID: 41964 RVA: 0x0042318E File Offset: 0x0042138E
		// (set) Token: 0x0600A3ED RID: 41965 RVA: 0x00423196 File Offset: 0x00421396
		internal bool ControlCompatMode
		{
			get
			{
				return this.m_controlCompatMode;
			}
			set
			{
				this.m_controlCompatMode = value;
			}
		}

		// Token: 0x170031F9 RID: 12793
		// (get) Token: 0x0600A3EE RID: 41966 RVA: 0x0042319F File Offset: 0x0042139F
		// (set) Token: 0x0600A3EF RID: 41967 RVA: 0x004231A7 File Offset: 0x004213A7
		internal bool CallStack
		{
			get
			{
				return this.m_callStack;
			}
			set
			{
				this.m_callStack = value;
			}
		}

		// Token: 0x04005E18 RID: 24088
		internal PageParserPathDirectoryNode m_pageParserPathDirectoryRootNode;

		// Token: 0x04005E19 RID: 24089
		internal HashSet<Type> m_allowedConvertTypeList;

		// Token: 0x04005E1A RID: 24090
		internal List<AllowedWPPropertyNode> m_allowedWPPropertyList;

		// Token: 0x04005E1B RID: 24091
		internal HashSet<Assembly> m_allowedAccessSensitivePropertiesAssemblyList;

		// Token: 0x04005E1C RID: 24092
		internal Dictionary<string, HashSet<object>> m_allowedListItems;

		// Token: 0x04005E1D RID: 24093
		private bool m_allowPageLevelTrace;

		// Token: 0x04005E1E RID: 24094
		private int m_maxControls = 200;

		// Token: 0x04005E1F RID: 24095
		private int m_directFileDependencies = 10;

		// Token: 0x04005E20 RID: 24096
		private int m_totalFileDependencies = 50;

		// Token: 0x04005E21 RID: 24097
		private bool m_controlCompatMode;

		// Token: 0x04005E22 RID: 24098
		private bool m_callStack;
	}
}
