using System;
using System.Web.UI;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D2E RID: 7470
	internal class SPHierarchyNode : IHierarchyData, ISPHierarchyData
	{
		// Token: 0x060127AE RID: 75694 RVA: 0x00717EF4 File Offset: 0x007160F4
		internal SPHierarchyNode(SPHierarchyNode parent, SPHierarchyDataSource ds, string path, string url, string name, string type, Guid listId, string imageUrl, int baseType, int serverTemplate, int webTemplate, short webProvisionConfig, short webMeetingCount, bool hasChildren, bool childrenLoaded)
		{
			this.m_parent = parent;
			this.m_ds = ds;
			this.m_path = path;
			this.m_url = url;
			this.m_name = name;
			this.m_type = type;
			this.m_listId = listId;
			this.m_imageUrl = imageUrl;
			this.m_baseType = baseType;
			this.m_serverTemplate = serverTemplate;
			this.m_webTemplate = webTemplate;
			this.m_webProvisionConfig = webProvisionConfig;
			this.m_webMeetingCount = webMeetingCount;
			this.m_hasChildren = hasChildren;
			this.m_childrenLoaded = childrenLoaded;
			this.m_children = new SPHierarchyNodeCollection();
		}

		// Token: 0x060127AF RID: 75695 RVA: 0x00717F87 File Offset: 0x00716187
		public IHierarchicalEnumerable GetChildren()
		{
			if (!this.m_childrenLoaded)
			{
				this.PopulateChildren();
			}
			return this.m_children;
		}

		// Token: 0x170059B5 RID: 22965
		// (get) Token: 0x060127B0 RID: 75696 RVA: 0x00717F9D File Offset: 0x0071619D
		public SPHierarchyNodeCollection Children
		{
			get
			{
				return this.m_children;
			}
		}

		// Token: 0x060127B1 RID: 75697 RVA: 0x00717FA8 File Offset: 0x007161A8
		protected void PopulateChildren()
		{
			SPHierarchyDataView sphierarchyDataView = (SPHierarchyDataView)this.m_ds.GetHierarchicalView(this.m_path);
			this.m_children = (SPHierarchyNodeCollection)sphierarchyDataView.Select();
			this.m_childrenLoaded = true;
		}

		// Token: 0x170059B6 RID: 22966
		// (get) Token: 0x060127B2 RID: 75698 RVA: 0x00717FE4 File Offset: 0x007161E4
		public string Path
		{
			get
			{
				return this.m_path;
			}
		}

		// Token: 0x170059B7 RID: 22967
		// (get) Token: 0x060127B3 RID: 75699 RVA: 0x00717FEC File Offset: 0x007161EC
		public string Type
		{
			get
			{
				return this.m_type;
			}
		}

		// Token: 0x170059B8 RID: 22968
		// (get) Token: 0x060127B4 RID: 75700 RVA: 0x00717FF4 File Offset: 0x007161F4
		public int ListServerTemplate
		{
			get
			{
				return this.m_serverTemplate;
			}
		}

		// Token: 0x170059B9 RID: 22969
		// (get) Token: 0x060127B5 RID: 75701 RVA: 0x00717FFC File Offset: 0x007161FC
		public object Item
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170059BA RID: 22970
		// (get) Token: 0x060127B6 RID: 75702 RVA: 0x00718000 File Offset: 0x00716200
		public string ServerRelativeUrl
		{
			get
			{
				string text = this.m_url;
				if (!text.StartsWith("/"))
				{
					text = "/" + text;
				}
				return text;
			}
		}

		// Token: 0x170059BB RID: 22971
		// (get) Token: 0x060127B7 RID: 75703 RVA: 0x0071802E File Offset: 0x0071622E
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170059BC RID: 22972
		// (get) Token: 0x060127B8 RID: 75704 RVA: 0x00718036 File Offset: 0x00716236
		public string EncodedName
		{
			get
			{
				return SPEncode.HtmlEncode(this.m_name);
			}
		}

		// Token: 0x170059BD RID: 22973
		// (get) Token: 0x060127B9 RID: 75705 RVA: 0x00718044 File Offset: 0x00716244
		public string ImageUrl
		{
			get
			{
				if (this.m_imageUrl == null)
				{
					string text = "/" + SPUtility.ContextLayoutsFolder;
					string type;
					if ((type = this.m_type) != null)
					{
						if (type == "FolderNode")
						{
							this.m_imageUrl = text + "/images/folder.gif";
							goto IL_00BE;
						}
						if (type == "WebNode")
						{
							string text2 = (string)SPUtility.MapWebToIcon(this.m_webTemplate, this.m_webProvisionConfig, (int)this.m_webMeetingCount).First;
							this.m_imageUrl = text + "/images/" + text2;
							goto IL_00BE;
						}
						if (type == "ItemNode")
						{
							this.m_imageUrl = text + "/images/icdoc.png";
							goto IL_00BE;
						}
					}
					this.m_imageUrl = text + "/images/folder.gif";
				}
				IL_00BE:
				return this.m_imageUrl;
			}
		}

		// Token: 0x170059BE RID: 22974
		// (get) Token: 0x060127BA RID: 75706 RVA: 0x00718115 File Offset: 0x00716315
		internal string DataSourceControlName
		{
			get
			{
				return this.m_dsCtlName;
			}
		}

		// Token: 0x060127BB RID: 75707 RVA: 0x00718120 File Offset: 0x00716320
		internal void SetDataSourceCtlForNodeAndChildren(string dsName)
		{
			this.m_dsCtlName = dsName;
			if (this.m_children != null)
			{
				foreach (object obj in this.m_children)
				{
					SPHierarchyNode sphierarchyNode = (SPHierarchyNode)obj;
					sphierarchyNode.SetDataSourceCtlForNodeAndChildren(dsName);
				}
			}
		}

		// Token: 0x170059BF RID: 22975
		// (get) Token: 0x060127BC RID: 75708 RVA: 0x00718188 File Offset: 0x00716388
		public bool IsContextListNode
		{
			get
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext == null)
				{
					return false;
				}
				SPList list = spcontext.List;
				return list != null && !(this.m_listId == Guid.Empty) && list.ID == this.m_listId;
			}
		}

		// Token: 0x170059C0 RID: 22976
		// (get) Token: 0x060127BD RID: 75709 RVA: 0x007181D4 File Offset: 0x007163D4
		public string NavigateUrl
		{
			get
			{
				string text = "javascript:_spNavigateHierarchy(this,";
				text = text + "'" + this.DataSourceControlName + "','";
				text = text + this.Path + "','";
				text += SPHttpUtility.EcmaScriptStringLiteralEncode("/" + this.m_url);
				text += "',";
				text += ((this.m_ds.IsSingleListViewPage && this.IsContextListNode) ? "true" : "false");
				return text + ",'" + this.m_type + "')";
			}
		}

		// Token: 0x170059C1 RID: 22977
		// (get) Token: 0x060127BE RID: 75710 RVA: 0x00718278 File Offset: 0x00716478
		// (set) Token: 0x060127BF RID: 75711 RVA: 0x007182D0 File Offset: 0x007164D0
		public bool HasChildren
		{
			get
			{
				string text;
				uint num;
				Guid guid;
				Guid guid2;
				Guid guid3;
				SPHierarchyDataView.ExtractFieldsFromPath(this.Path, out text, out num, out guid, out guid2, out guid3);
				return (!(this.m_type == "ListNode") || ((num & 8U) != 0U && (this.m_ds.IncludeDiscussionFolders || this.m_serverTemplate != 108))) && this.m_hasChildren;
			}
			internal set
			{
				this.m_hasChildren = value;
			}
		}

		// Token: 0x060127C0 RID: 75712 RVA: 0x007182D9 File Offset: 0x007164D9
		internal void SetParent(SPHierarchyNode parent)
		{
			this.m_parent = parent;
		}

		// Token: 0x060127C1 RID: 75713 RVA: 0x007182E2 File Offset: 0x007164E2
		public IHierarchyData GetParent()
		{
			return this.m_parent;
		}

		// Token: 0x0400C2FD RID: 49917
		internal const string WebTopType = "WebTopNode";

		// Token: 0x0400C2FE RID: 49918
		internal const string WebType = "WebNode";

		// Token: 0x0400C2FF RID: 49919
		internal const string ListTopType = "ListTopNode";

		// Token: 0x0400C300 RID: 49920
		internal const string ListType = "ListNode";

		// Token: 0x0400C301 RID: 49921
		internal const string FolderType = "FolderNode";

		// Token: 0x0400C302 RID: 49922
		internal const string ItemType = "ItemNode";

		// Token: 0x0400C303 RID: 49923
		private SPHierarchyNode m_parent;

		// Token: 0x0400C304 RID: 49924
		private string m_path;

		// Token: 0x0400C305 RID: 49925
		private string m_name;

		// Token: 0x0400C306 RID: 49926
		private string m_url;

		// Token: 0x0400C307 RID: 49927
		private string m_type;

		// Token: 0x0400C308 RID: 49928
		private bool m_hasChildren;

		// Token: 0x0400C309 RID: 49929
		private string m_imageUrl;

		// Token: 0x0400C30A RID: 49930
		private int m_baseType;

		// Token: 0x0400C30B RID: 49931
		private int m_serverTemplate;

		// Token: 0x0400C30C RID: 49932
		private int m_webTemplate;

		// Token: 0x0400C30D RID: 49933
		private short m_webProvisionConfig;

		// Token: 0x0400C30E RID: 49934
		private short m_webMeetingCount;

		// Token: 0x0400C30F RID: 49935
		private Guid m_listId;

		// Token: 0x0400C310 RID: 49936
		private SPHierarchyNodeCollection m_children;

		// Token: 0x0400C311 RID: 49937
		private SPHierarchyDataSource m_ds;

		// Token: 0x0400C312 RID: 49938
		private string m_dsCtlName;

		// Token: 0x0400C313 RID: 49939
		private bool m_childrenLoaded;
	}
}
