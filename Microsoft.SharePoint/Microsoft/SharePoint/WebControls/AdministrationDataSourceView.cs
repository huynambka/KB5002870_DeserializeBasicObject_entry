using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002269 RID: 8809
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class AdministrationDataSourceView : DataSourceView, IStateManager
	{
		// Token: 0x0601595F RID: 88415 RVA: 0x0084876C File Offset: 0x0084696C
		protected AdministrationDataSourceView(DataSourceControl owner, string viewName, HttpContext context)
			: base(owner, viewName)
		{
			this.m_owner = owner;
			this.m_context = context;
		}

		// Token: 0x1700668B RID: 26251
		// (get) Token: 0x06015960 RID: 88416 RVA: 0x00848784 File Offset: 0x00846984
		protected HttpContext Context
		{
			get
			{
				return this.m_context;
			}
		}

		// Token: 0x1700668C RID: 26252
		// (get) Token: 0x06015961 RID: 88417 RVA: 0x0084878C File Offset: 0x0084698C
		protected DataSourceControl Owner
		{
			get
			{
				return this.m_owner;
			}
		}

		// Token: 0x1700668D RID: 26253
		// (get) Token: 0x06015962 RID: 88418 RVA: 0x00848794 File Offset: 0x00846994
		public ParameterCollection SelectParameters
		{
			get
			{
				if (this.m_selectParameters == null)
				{
					this.m_selectParameters = new ParameterCollection();
					this.m_selectParameters.ParametersChanged += this.SelectParametersChangedEventHandler;
					if (this.m_tracking)
					{
						((IStateManager)this.m_selectParameters).TrackViewState();
					}
				}
				return this.m_selectParameters;
			}
		}

		// Token: 0x1700668E RID: 26254
		// (get) Token: 0x06015963 RID: 88419 RVA: 0x008487E4 File Offset: 0x008469E4
		protected StateBag ViewState
		{
			get
			{
				if (this.m_viewState == null)
				{
					this.m_viewState = new StateBag();
					if (this.m_tracking)
					{
						((IStateManager)this.m_viewState).TrackViewState();
					}
				}
				return this.m_viewState;
			}
		}

		// Token: 0x1700668F RID: 26255
		// (get) Token: 0x06015964 RID: 88420 RVA: 0x00848812 File Offset: 0x00846A12
		public bool IsTrackingViewState
		{
			get
			{
				return this.m_tracking;
			}
		}

		// Token: 0x17006690 RID: 26256
		// (get) Token: 0x06015965 RID: 88421 RVA: 0x0084881A File Offset: 0x00846A1A
		public override bool CanSort
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006691 RID: 26257
		// (get) Token: 0x06015966 RID: 88422 RVA: 0x0084881D File Offset: 0x00846A1D
		public override bool CanPage
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006692 RID: 26258
		// (get) Token: 0x06015967 RID: 88423 RVA: 0x00848820 File Offset: 0x00846A20
		public override bool CanRetrieveTotalRowCount
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006693 RID: 26259
		// (get) Token: 0x06015968 RID: 88424 RVA: 0x00848823 File Offset: 0x00846A23
		public override bool CanDelete
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006694 RID: 26260
		// (get) Token: 0x06015969 RID: 88425 RVA: 0x00848826 File Offset: 0x00846A26
		public override bool CanInsert
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006695 RID: 26261
		// (get) Token: 0x0601596A RID: 88426 RVA: 0x00848829 File Offset: 0x00846A29
		public override bool CanUpdate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601596B RID: 88427 RVA: 0x0084882C File Offset: 0x00846A2C
		protected virtual void ParseParameters(IDictionary parameterValues)
		{
		}

		// Token: 0x0601596C RID: 88428 RVA: 0x00848830 File Offset: 0x00846A30
		protected static T GetFarmObject<T>(IDictionary parameterValues, string parameterName) where T : SPPersistedObject
		{
			string text = (string)parameterValues[parameterName];
			try
			{
				return SPFarm.Local.GetObject(new Guid(text)) as T;
			}
			catch
			{
			}
			return default(T);
		}

		// Token: 0x0601596D RID: 88429 RVA: 0x00848888 File Offset: 0x00846A88
		protected static Guid GetIdAsGuid(IDictionary parameterValues, string parameterName)
		{
			string text = (string)parameterValues[parameterName];
			if (!string.IsNullOrEmpty(text))
			{
				return new Guid(text);
			}
			return Guid.Empty;
		}

		// Token: 0x0601596E RID: 88430 RVA: 0x008488B6 File Offset: 0x00846AB6
		private void SelectParametersChangedEventHandler(object o, EventArgs e)
		{
			this.OnDataSourceViewChanged(EventArgs.Empty);
		}

		// Token: 0x0601596F RID: 88431 RVA: 0x008488C4 File Offset: 0x00846AC4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			if (this.SelectParameters.Count > 0)
			{
				IDictionary values = this.SelectParameters.GetValues(this.Context, this.Owner);
				this.ParseParameters(values);
			}
			IEnumerable enumerable = this.Select(arguments);
			if (this.CanRetrieveTotalRowCount && arguments.RetrieveTotalRowCount)
			{
				arguments.TotalRowCount = this.TotalRowCount;
			}
			return enumerable;
		}

		// Token: 0x17006696 RID: 26262
		// (get) Token: 0x06015970 RID: 88432 RVA: 0x00848923 File Offset: 0x00846B23
		protected virtual int TotalRowCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06015971 RID: 88433
		protected abstract IEnumerable Select(DataSourceSelectArguments arguments);

		// Token: 0x06015972 RID: 88434 RVA: 0x00848926 File Offset: 0x00846B26
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void TrackViewState()
		{
			this.m_tracking = true;
			if (this.m_viewState != null)
			{
				((IStateManager)this.m_viewState).TrackViewState();
			}
			if (this.m_selectParameters != null)
			{
				((IStateManager)this.m_selectParameters).TrackViewState();
			}
		}

		// Token: 0x06015973 RID: 88435 RVA: 0x00848958 File Offset: 0x00846B58
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void LoadViewState(object savedState)
		{
			if (savedState == null)
			{
				return;
			}
			object[] array = (object[])savedState;
			if (array[0] != null)
			{
				((IStateManager)this.ViewState).LoadViewState(array[0]);
			}
			if (array[1] != null)
			{
				((IStateManager)this.SelectParameters).LoadViewState(array[1]);
			}
		}

		// Token: 0x06015974 RID: 88436 RVA: 0x00848998 File Offset: 0x00846B98
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public object SaveViewState()
		{
			object[] array = new object[]
			{
				(this.m_viewState != null) ? ((IStateManager)this.m_viewState).SaveViewState() : null,
				(this.m_selectParameters != null) ? ((IStateManager)this.m_selectParameters).SaveViewState() : null
			};
			if (array[0] == null && array[1] == null)
			{
				return null;
			}
			return array;
		}

		// Token: 0x0400DF1E RID: 57118
		private bool m_tracking;

		// Token: 0x0400DF1F RID: 57119
		private StateBag m_viewState;

		// Token: 0x0400DF20 RID: 57120
		private ParameterCollection m_selectParameters;

		// Token: 0x0400DF21 RID: 57121
		private HttpContext m_context;

		// Token: 0x0400DF22 RID: 57122
		private DataSourceControl m_owner;
	}
}
