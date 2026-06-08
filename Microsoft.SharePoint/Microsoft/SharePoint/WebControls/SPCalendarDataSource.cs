using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023BA RID: 9146
	[ParseChildren(ChildrenAsProperties = true)]
	[PersistChildren(false)]
	[NonVisualControl]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPCalendarDataSource : Control, IDataSource
	{
		// Token: 0x06016737 RID: 91959 RVA: 0x00895D6B File Offset: 0x00893F6B
		public SPList GetList()
		{
			this.EnsureList();
			return this.m_currentList;
		}

		// Token: 0x17006B93 RID: 27539
		// (get) Token: 0x06016738 RID: 91960 RVA: 0x00895D79 File Offset: 0x00893F79
		// (set) Token: 0x06016739 RID: 91961 RVA: 0x00895DA5 File Offset: 0x00893FA5
		public SPList List
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), base.GetType().Assembly, "List"))
				{
					return null;
				}
				this.EnsureList();
				return this.m_currentList;
			}
			set
			{
				this.m_currentList = value;
			}
		}

		// Token: 0x0601673A RID: 91962 RVA: 0x00895DAE File Offset: 0x00893FAE
		public SPView GetView()
		{
			this.EnsureView();
			return this.m_currentView;
		}

		// Token: 0x17006B94 RID: 27540
		// (get) Token: 0x0601673B RID: 91963 RVA: 0x00895DBC File Offset: 0x00893FBC
		// (set) Token: 0x0601673C RID: 91964 RVA: 0x00895DE8 File Offset: 0x00893FE8
		public SPView View
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), base.GetType().Assembly, "View"))
				{
					return null;
				}
				this.EnsureView();
				return this.m_currentView;
			}
			set
			{
				this.m_currentView = value;
			}
		}

		// Token: 0x17006B95 RID: 27541
		// (get) Token: 0x0601673D RID: 91965 RVA: 0x00895DF1 File Offset: 0x00893FF1
		// (set) Token: 0x0601673E RID: 91966 RVA: 0x00895E28 File Offset: 0x00894028
		public string SelectedDate
		{
			get
			{
				if (this.m_selectedDate == null)
				{
					this.EnsureView();
					this.m_selectedDate = SPUtility.GetSelectedDate(this.Context.Request, this.m_currentList.ParentWeb);
				}
				return this.m_selectedDate;
			}
			set
			{
				this.m_selectedDate = value;
			}
		}

		// Token: 0x17006B96 RID: 27542
		// (get) Token: 0x0601673F RID: 91967 RVA: 0x00895E31 File Offset: 0x00894031
		// (set) Token: 0x06016740 RID: 91968 RVA: 0x00895E5D File Offset: 0x0089405D
		public string ViewType
		{
			get
			{
				if (this.m_viewType == null)
				{
					this.EnsureView();
					this.m_viewType = SPUtility.GetViewType(this.Context.Request);
				}
				return this.m_viewType;
			}
			set
			{
				this.m_viewType = value;
			}
		}

		// Token: 0x17006B97 RID: 27543
		// (get) Token: 0x06016741 RID: 91969 RVA: 0x00895E66 File Offset: 0x00894066
		// (set) Token: 0x06016742 RID: 91970 RVA: 0x00895E86 File Offset: 0x00894086
		public string Url
		{
			get
			{
				if (this.m_currentUrl == null)
				{
					this.m_currentUrl = SPAlternateUrl.ContextUri.ToString();
				}
				return this.m_currentUrl;
			}
			set
			{
				if (SPUrlUtility.IsUrlRelative(value.ToString()))
				{
					this.m_currentUrl = value;
					return;
				}
				throw new ArgumentException(SPResource.GetString("UrlIsNotSafe", new object[0]));
			}
		}

		// Token: 0x06016743 RID: 91971 RVA: 0x00895EB4 File Offset: 0x008940B4
		private void EnsureList()
		{
			if (this.m_currentList != null)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			try
			{
				try
				{
					if (!string.IsNullOrEmpty(this.m_currentUrl))
					{
						this.m_currentView = contextWeb.GetViewFromUrl(this.m_currentUrl);
					}
				}
				catch
				{
				}
				if (this.m_currentView == null)
				{
					this.m_currentView = contextWeb.GetViewFromUrl(SPAlternateUrl.ContextUri.ToString());
				}
				this.m_currentList = this.m_currentView.ParentList;
			}
			catch
			{
			}
		}

		// Token: 0x06016744 RID: 91972 RVA: 0x00895F4C File Offset: 0x0089414C
		private void EnsureView()
		{
			if (this.m_currentView != null)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			try
			{
				this.m_currentView = contextWeb.GetViewFromUrl(SPAlternateUrl.ContextUri.ToString());
			}
			catch
			{
			}
		}

		// Token: 0x06016745 RID: 91973 RVA: 0x00895F9C File Offset: 0x0089419C
		private CalendarSourceView internalGetView(string viewName)
		{
			if (this.m_view == null)
			{
				this.m_view = new CalendarSourceView(this, (this.m_currentViewGuid == null) ? "" : viewName);
			}
			return this.m_view;
		}

		// Token: 0x06016746 RID: 91974 RVA: 0x00895FC8 File Offset: 0x008941C8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected DataSourceView GetView(string viewName)
		{
			return this.internalGetView(viewName);
		}

		// Token: 0x06016747 RID: 91975 RVA: 0x00895FD4 File Offset: 0x008941D4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected ICollection GetViewNames()
		{
			return new string[] { this.internalGetView(null).Name };
		}

		// Token: 0x1400005E RID: 94
		// (add) Token: 0x06016748 RID: 91976 RVA: 0x00895FF8 File Offset: 0x008941F8
		// (remove) Token: 0x06016749 RID: 91977 RVA: 0x0089600B File Offset: 0x0089420B
		internal event EventHandler DataSourceChangedInternal
		{
			add
			{
				base.Events.AddHandler(SPCalendarDataSource.EventDataSourceChangedInternal, value);
			}
			remove
			{
				base.Events.RemoveHandler(SPCalendarDataSource.EventDataSourceChangedInternal, value);
			}
		}

		// Token: 0x0601674A RID: 91978 RVA: 0x00896020 File Offset: 0x00894220
		private void OnDataSourceChanged(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[SPCalendarDataSource.EventDataSourceChanged];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0601674B RID: 91979 RVA: 0x00896050 File Offset: 0x00894250
		private void OnDataSourceChangedInternal(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[SPCalendarDataSource.EventDataSourceChangedInternal];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0601674C RID: 91980 RVA: 0x0089607E File Offset: 0x0089427E
		protected virtual void RaiseDataSourceChangedEvent(EventArgs e)
		{
			this.OnDataSourceChangedInternal(e);
			this.OnDataSourceChanged(e);
		}

		// Token: 0x1400005F RID: 95
		// (add) Token: 0x0601674D RID: 91981 RVA: 0x0089608E File Offset: 0x0089428E
		// (remove) Token: 0x0601674E RID: 91982 RVA: 0x008960A1 File Offset: 0x008942A1
		event EventHandler IDataSource.DataSourceChanged
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			add
			{
				base.Events.AddHandler(SPCalendarDataSource.EventDataSourceChanged, value);
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			remove
			{
				base.Events.RemoveHandler(SPCalendarDataSource.EventDataSourceChanged, value);
			}
		}

		// Token: 0x0601674F RID: 91983 RVA: 0x008960B4 File Offset: 0x008942B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		DataSourceView IDataSource.GetView(string viewName)
		{
			return this.GetView(viewName);
		}

		// Token: 0x06016750 RID: 91984 RVA: 0x008960BD File Offset: 0x008942BD
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		ICollection IDataSource.GetViewNames()
		{
			return this.GetViewNames();
		}

		// Token: 0x0400E5B0 RID: 58800
		private const string DefaultViewName = "";

		// Token: 0x0400E5B1 RID: 58801
		private static readonly object EventDataSourceChanged = new object();

		// Token: 0x0400E5B2 RID: 58802
		private static readonly object EventDataSourceChangedInternal = new object();

		// Token: 0x0400E5B3 RID: 58803
		private string m_currentViewGuid = "";

		// Token: 0x0400E5B4 RID: 58804
		private SPList m_currentList;

		// Token: 0x0400E5B5 RID: 58805
		private SPView m_currentView;

		// Token: 0x0400E5B6 RID: 58806
		private string m_selectedDate;

		// Token: 0x0400E5B7 RID: 58807
		private string m_viewType;

		// Token: 0x0400E5B8 RID: 58808
		private CalendarSourceView m_view;

		// Token: 0x0400E5B9 RID: 58809
		private string m_currentUrl;
	}
}
