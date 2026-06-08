using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Navigation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002335 RID: 9013
	[ParseChildren(ChildrenAsProperties = true)]
	[NonVisualControl]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPHierarchyDataSourceControl : HierarchicalDataSourceControl, IHierarchicalDataSource
	{
		// Token: 0x17006971 RID: 26993
		// (get) Token: 0x060161C0 RID: 90560 RVA: 0x0087564B File Offset: 0x0087384B
		// (set) Token: 0x060161C1 RID: 90561 RVA: 0x00875654 File Offset: 0x00873854
		public SPWeb Web
		{
			get
			{
				return this.m_web;
			}
			set
			{
				if (value == null)
				{
					throw new SPException(SPResource.GetString("HierarchyControlNeedsSPWeb", new object[0]));
				}
				this.m_web = value;
				SPWeb spweb = null;
				if (this.Context != null)
				{
					spweb = SPControl.GetContextWeb(this.Context);
				}
				if (spweb != null && value != null && spweb.ID == value.ID)
				{
					this.m_webIsContextWeb = true;
					return;
				}
				this.m_webIsContextWeb = false;
			}
		}

		// Token: 0x060161C2 RID: 90562 RVA: 0x008756C0 File Offset: 0x008738C0
		public SPHierarchyDataSourceControl()
		{
			if (this.Context == null)
			{
				throw new SPException(SPResource.GetString("HierarchyControlNeedsSPWeb", new object[0]));
			}
			this.m_web = SPControl.GetContextWeb(this.Context);
			this.m_webIsContextWeb = true;
		}

		// Token: 0x060161C3 RID: 90563 RVA: 0x0087572E File Offset: 0x0087392E
		public SPHierarchyDataSourceControl(SPWeb web)
		{
			this.Web = web;
		}

		// Token: 0x060161C4 RID: 90564 RVA: 0x00875764 File Offset: 0x00873964
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			string text = "_spNavigateHierarchy";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(SPHierarchyDataSourceControl), text))
			{
				string text2 = string.Empty;
				if (this.m_webIsContextWeb)
				{
					text2 = this.m_web.GetServerRelativeUrlFromUrl(SPUtility.GetPageUrlPath(HttpContext.Current));
				}
				else
				{
					text2 = this.m_web.Url;
				}
				string text3 = string.Concat(new string[]
				{
					"\r\nfunction _spNavigateHierarchy(nodeDiv, dataSourceId, dataPath, url, listInContext, type) {\r\n\r\n    CoreInvoke('ProcessDefaultNavigateHierarchy', nodeDiv, dataSourceId, dataPath, url, listInContext, type, document.forms.",
					this.Page.Form.ClientID,
					", \"",
					SPEncode.ScriptEncode(this.ConstructSamePageQueryString()),
					"\", \"",
					SPEncode.ScriptEncode(text2),
					"\");\r\n\r\n}\r\n"
				});
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SPHierarchyDataSourceControl), text, text3);
			}
			base.OnLoad(e);
		}

		// Token: 0x060161C5 RID: 90565 RVA: 0x0087583C File Offset: 0x00873A3C
		private string ConstructSamePageQueryString()
		{
			HttpRequest request = HttpContext.Current.Request;
			string value = SPRequestParameterUtility.GetValue<string>(request, "View");
			string value2 = SPRequestParameterUtility.GetValue<string>(request, "Filter");
			string value3 = SPRequestParameterUtility.GetValue<string>(request, "ShowInGrid");
			string value4 = SPRequestParameterUtility.GetValue<string>(request, "FilterValue");
			string value5 = SPRequestParameterUtility.GetValue<string>(request, "FilterField");
			string value6 = SPRequestParameterUtility.GetValue<string>(request, "SortField");
			string value7 = SPRequestParameterUtility.GetValue<string>(request, "SortDir");
			string text = "";
			if (value != null)
			{
				text = text + "&View=" + SPHttpUtility.UrlKeyValueEncode(value);
			}
			if (value2 != null)
			{
				text = text + "&Filter=" + SPHttpUtility.UrlKeyValueEncode(value2);
			}
			if (value3 != null)
			{
				text = text + "&ShowInGrid=" + SPHttpUtility.UrlKeyValueEncode(value3);
			}
			if (value5 != null)
			{
				text = text + "&FilterField=" + SPHttpUtility.UrlKeyValueEncode(value5);
			}
			if (value4 != null)
			{
				text = text + "&FilterValue=" + SPHttpUtility.UrlKeyValueEncode(value4);
			}
			if (value6 != null)
			{
				text = text + "&SortField=" + SPHttpUtility.UrlKeyValueEncode(value6);
			}
			if (value7 != null)
			{
				text = text + "&SortDir=" + SPHttpUtility.UrlKeyValueEncode(value7);
			}
			return text;
		}

		// Token: 0x060161C6 RID: 90566 RVA: 0x00875954 File Offset: 0x00873B54
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override HierarchicalDataSourceView GetHierarchicalView(string viewName)
		{
			this.DataSource.Filter = this.m_filter;
			SPHierarchyDataView sphierarchyDataView = (SPHierarchyDataView)this.DataSource.GetHierarchicalView(viewName);
			sphierarchyDataView.DataSourceControlName = this.ID;
			return sphierarchyDataView;
		}

		// Token: 0x060161C7 RID: 90567 RVA: 0x00875991 File Offset: 0x00873B91
		public HierarchicalDataSourceView GetHierarchicalViewPublic(string viewName)
		{
			return this.GetHierarchicalView(viewName);
		}

		// Token: 0x17006972 RID: 26994
		// (get) Token: 0x060161C8 RID: 90568 RVA: 0x0087599C File Offset: 0x00873B9C
		internal SPHierarchyDataSource DataSource
		{
			get
			{
				if (this.m_ds == null)
				{
					this.m_ds = new SPHierarchyDataSource(this.m_web, this.m_rootWebId, this.m_rootListId, this.m_rootContextObject, this.m_filter);
					this.m_ds.IncludeDiscussionFolders = this.m_discFold;
					SPWebPartManager spwebPartManager = null;
					if (this.Page != null)
					{
						spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.Page);
					}
					if (spwebPartManager != null && spwebPartManager.WebParts != null && spwebPartManager.WebParts.Count > 0)
					{
						int num = 0;
						foreach (object obj in spwebPartManager.WebParts)
						{
							if (obj is ListViewWebPart || obj is XsltListViewWebPart)
							{
								num++;
							}
						}
						if (num == 1)
						{
							this.m_ds.IsSingleListViewPage = true;
						}
					}
					if (SPContext.Current != null && SPContext.Current.List != null && (this.IncludeDiscussionFolders || SPContext.Current.List.BaseTemplate != SPListTemplateType.DiscussionBoard))
					{
						string text = SPContext.Current.RootFolderUrl;
						if (!string.IsNullOrEmpty(text))
						{
							text = this.m_web.GetServerRelativeUrlFromUrl(text);
							text = text.TrimStart(new char[] { '/' });
							int num2 = text.LastIndexOf('/');
							if (num2 != -1)
							{
								text = text.Substring(0, num2);
							}
							if (!string.IsNullOrEmpty(text) && this.m_webIsContextWeb && this.m_web.ServerRelativeUrl.TrimStart(new char[] { '/' }).Length < text.Length)
							{
								this.m_ds.ExpandFolderUrl = text;
							}
						}
					}
				}
				return this.m_ds;
			}
		}

		// Token: 0x17006973 RID: 26995
		// (get) Token: 0x060161C9 RID: 90569 RVA: 0x00875B68 File Offset: 0x00873D68
		// (set) Token: 0x060161CA RID: 90570 RVA: 0x00875B7B File Offset: 0x00873D7B
		public string RootWebId
		{
			get
			{
				return this.m_rootWebId.ToString();
			}
			set
			{
				this.m_rootWebId = new Guid(value);
			}
		}

		// Token: 0x17006974 RID: 26996
		// (get) Token: 0x060161CB RID: 90571 RVA: 0x00875B89 File Offset: 0x00873D89
		// (set) Token: 0x060161CC RID: 90572 RVA: 0x00875B9C File Offset: 0x00873D9C
		public string RootListId
		{
			get
			{
				return this.m_rootListId.ToString();
			}
			set
			{
				this.m_rootListId = new Guid(value);
			}
		}

		// Token: 0x17006975 RID: 26997
		// (get) Token: 0x060161CD RID: 90573 RVA: 0x00875BAA File Offset: 0x00873DAA
		// (set) Token: 0x060161CE RID: 90574 RVA: 0x00875BB2 File Offset: 0x00873DB2
		public string RootContextObject
		{
			get
			{
				return this.m_rootContextObject;
			}
			set
			{
				this.m_rootContextObject = value;
			}
		}

		// Token: 0x17006976 RID: 26998
		// (get) Token: 0x060161CF RID: 90575 RVA: 0x00875BBB File Offset: 0x00873DBB
		// (set) Token: 0x060161D0 RID: 90576 RVA: 0x00875BC8 File Offset: 0x00873DC8
		public bool ShowWebChildren
		{
			get
			{
				return 0U < (this.m_filter & 2U);
			}
			set
			{
				this.m_filter = (value ? (this.m_filter | 2U) : (this.m_filter & 4294967293U));
			}
		}

		// Token: 0x17006977 RID: 26999
		// (get) Token: 0x060161D1 RID: 90577 RVA: 0x00875BE6 File Offset: 0x00873DE6
		// (set) Token: 0x060161D2 RID: 90578 RVA: 0x00875BF4 File Offset: 0x00873DF4
		public bool ShowDocLibChildren
		{
			get
			{
				return 0U < (this.m_filter & 16U);
			}
			set
			{
				this.m_filter = (value ? (this.m_filter | 16U) : (this.m_filter & 4294967279U));
			}
		}

		// Token: 0x17006978 RID: 27000
		// (get) Token: 0x060161D3 RID: 90579 RVA: 0x00875C13 File Offset: 0x00873E13
		// (set) Token: 0x060161D4 RID: 90580 RVA: 0x00875C20 File Offset: 0x00873E20
		public bool ShowListChildren
		{
			get
			{
				return 0U < (this.m_filter & 4U);
			}
			set
			{
				this.m_filter = (value ? (this.m_filter | 4U) : (this.m_filter & 4294967291U));
			}
		}

		// Token: 0x17006979 RID: 27001
		// (get) Token: 0x060161D5 RID: 90581 RVA: 0x00875C3E File Offset: 0x00873E3E
		// (set) Token: 0x060161D6 RID: 90582 RVA: 0x00875C4B File Offset: 0x00873E4B
		public bool ShowFolderChildren
		{
			get
			{
				return 0U < (this.m_filter & 8U);
			}
			set
			{
				this.m_filter = (value ? (this.m_filter | 8U) : (this.m_filter & 4294967287U));
			}
		}

		// Token: 0x1700697A RID: 27002
		// (get) Token: 0x060161D7 RID: 90583 RVA: 0x00875C69 File Offset: 0x00873E69
		// (set) Token: 0x060161D8 RID: 90584 RVA: 0x00875C71 File Offset: 0x00873E71
		public bool IncludeDiscussionFolders
		{
			get
			{
				return this.m_discFold;
			}
			set
			{
				this.m_discFold = value;
			}
		}

		// Token: 0x14000056 RID: 86
		// (add) Token: 0x060161D9 RID: 90585 RVA: 0x00875C7A File Offset: 0x00873E7A
		// (remove) Token: 0x060161DA RID: 90586 RVA: 0x00875C83 File Offset: 0x00873E83
		private event EventHandler DataSourceChanged
		{
			add
			{
				this.DataSourceChanged += value;
			}
			remove
			{
				this.DataSourceChanged -= value;
			}
		}

		// Token: 0x0400E2D5 RID: 58069
		private SPWeb m_web;

		// Token: 0x0400E2D6 RID: 58070
		private bool m_webIsContextWeb;

		// Token: 0x0400E2D7 RID: 58071
		private Guid m_rootListId = Guid.Empty;

		// Token: 0x0400E2D8 RID: 58072
		private Guid m_rootWebId = Guid.Empty;

		// Token: 0x0400E2D9 RID: 58073
		private string m_rootContextObject;

		// Token: 0x0400E2DA RID: 58074
		private uint m_filter = 30U;

		// Token: 0x0400E2DB RID: 58075
		private bool m_discFold = true;

		// Token: 0x0400E2DC RID: 58076
		private SPHierarchyDataSource m_ds;
	}
}
