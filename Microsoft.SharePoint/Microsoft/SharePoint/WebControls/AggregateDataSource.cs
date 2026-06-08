using System;
using System.Collections;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.Web.Design.Server;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002D0D RID: 11533
	[ParseChildren(true)]
	[ProxyDesigner("Microsoft.Web.Design.Remote.FpHierarchicalDataSourceProxyDesigner, Microsoft.Web.Design.Client, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c")]
	[PersistChildren(false)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class AggregateDataSource : HierarchicalDataSourceControl, IDataSource, ISampleData
	{
		// Token: 0x1700916B RID: 37227
		// (get) Token: 0x0601BE3D RID: 114237 RVA: 0x00979F99 File Offset: 0x00978199
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		public DataSourceCollection Sources
		{
			get
			{
				return this.GetView().Sources;
			}
		}

		// Token: 0x1700916C RID: 37228
		// (get) Token: 0x0601BE3E RID: 114238 RVA: 0x00979FA6 File Offset: 0x009781A6
		// (set) Token: 0x0601BE3F RID: 114239 RVA: 0x00979FB3 File Offset: 0x009781B3
		[WebBrowsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Personalizable(PersonalizationScope.Shared, true)]
		public string DataSourcesString
		{
			get
			{
				return this.GetView().DataSourcesString;
			}
			set
			{
				this.GetView().DataSourcesString = value;
			}
		}

		// Token: 0x1700916D RID: 37229
		// (get) Token: 0x0601BE40 RID: 114240 RVA: 0x00979FC1 File Offset: 0x009781C1
		// (set) Token: 0x0601BE41 RID: 114241 RVA: 0x00979FCE File Offset: 0x009781CE
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public string Aggregate
		{
			get
			{
				return this.GetView().Aggregate;
			}
			set
			{
				this.GetView().Aggregate = value;
			}
		}

		// Token: 0x1700916E RID: 37230
		// (get) Token: 0x0601BE42 RID: 114242 RVA: 0x00979FDC File Offset: 0x009781DC
		// (set) Token: 0x0601BE43 RID: 114243 RVA: 0x00979FE9 File Offset: 0x009781E9
		[DefaultValue("false")]
		public string IsSynchronous
		{
			get
			{
				return this.GetView().IsSynchronous;
			}
			set
			{
				this.GetView().IsSynchronous = value;
			}
		}

		// Token: 0x1700916F RID: 37231
		// (get) Token: 0x0601BE44 RID: 114244 RVA: 0x00979FF7 File Offset: 0x009781F7
		public bool HasSeparateRoot
		{
			get
			{
				return this.GetView().HasSeparateRoot;
			}
		}

		// Token: 0x17009170 RID: 37232
		// (get) Token: 0x0601BE45 RID: 114245 RVA: 0x0097A004 File Offset: 0x00978204
		// (set) Token: 0x0601BE46 RID: 114246 RVA: 0x0097A011 File Offset: 0x00978211
		[DefaultValue("false")]
		public string SeparateRoot
		{
			get
			{
				return this.GetView().SeparateRoot;
			}
			set
			{
				this.GetView().SeparateRoot = value;
			}
		}

		// Token: 0x17009171 RID: 37233
		// (get) Token: 0x0601BE47 RID: 114247 RVA: 0x0097A01F File Offset: 0x0097821F
		// (set) Token: 0x0601BE48 RID: 114248 RVA: 0x0097A02C File Offset: 0x0097822C
		[DefaultValue("dsQueryResponse")]
		public string RootName
		{
			get
			{
				return this.GetView().RootName;
			}
			set
			{
				this.GetView().RootName = value;
			}
		}

		// Token: 0x17009172 RID: 37234
		// (get) Token: 0x0601BE49 RID: 114249 RVA: 0x0097A03A File Offset: 0x0097823A
		// (set) Token: 0x0601BE4A RID: 114250 RVA: 0x0097A047 File Offset: 0x00978247
		[DefaultValue("Rows")]
		public string RowsName
		{
			get
			{
				return this.GetView().RowsName;
			}
			set
			{
				this.GetView().RowsName = value;
			}
		}

		// Token: 0x17009173 RID: 37235
		// (get) Token: 0x0601BE4B RID: 114251 RVA: 0x0097A055 File Offset: 0x00978255
		// (set) Token: 0x0601BE4C RID: 114252 RVA: 0x0097A062 File Offset: 0x00978262
		[DefaultValue(false)]
		public bool ShowSampleData
		{
			get
			{
				return this.GetView().ShowSampleData;
			}
			set
			{
				this.GetView().ShowSampleData = value;
			}
		}

		// Token: 0x0601BE4D RID: 114253 RVA: 0x0097A070 File Offset: 0x00978270
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override ControlCollection CreateControlCollection()
		{
			return new ControlCollection(this);
		}

		// Token: 0x0601BE4E RID: 114254 RVA: 0x0097A078 File Offset: 0x00978278
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public AggregateDataSourceView GetView()
		{
			if (this._view == null)
			{
				this._view = this.CreateDataSourceView("DefaultView");
				if (base.IsTrackingViewState)
				{
					((IStateManager)this._view).TrackViewState();
				}
			}
			return this._view;
		}

		// Token: 0x0601BE4F RID: 114255 RVA: 0x0097A0B1 File Offset: 0x009782B1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override HierarchicalDataSourceView GetHierarchicalView(string viewPath)
		{
			return this.GetView();
		}

		// Token: 0x0601BE50 RID: 114256 RVA: 0x0097A0B9 File Offset: 0x009782B9
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		DataSourceView IDataSource.GetView(string viewName)
		{
			return null;
		}

		// Token: 0x0601BE51 RID: 114257 RVA: 0x0097A0BC File Offset: 0x009782BC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		ICollection IDataSource.GetViewNames()
		{
			return null;
		}

		// Token: 0x14000088 RID: 136
		// (add) Token: 0x0601BE52 RID: 114258 RVA: 0x0097A0BF File Offset: 0x009782BF
		// (remove) Token: 0x0601BE53 RID: 114259 RVA: 0x0097A0C8 File Offset: 0x009782C8
		event EventHandler IDataSource.DataSourceChanged
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			add
			{
				((IHierarchicalDataSource)this).DataSourceChanged += value;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			remove
			{
				((IHierarchicalDataSource)this).DataSourceChanged -= value;
			}
		}

		// Token: 0x0601BE54 RID: 114260 RVA: 0x0097A0D1 File Offset: 0x009782D1
		protected virtual AggregateDataSourceView CreateDataSourceView(string viewName)
		{
			return new AggregateDataSourceView(this, this.Context);
		}

		// Token: 0x0401756B RID: 95595
		private const string DefaultViewName = "DefaultView";

		// Token: 0x0401756C RID: 95596
		private AggregateDataSourceView _view;
	}
}
