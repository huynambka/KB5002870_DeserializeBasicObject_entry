using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023E8 RID: 9192
	[ParseChildren(ChildrenAsProperties = true)]
	[PersistChildren(false)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPWorkflowDataSource : DataSourceControl, IDataSource, IDisposable
	{
		// Token: 0x06016939 RID: 92473 RVA: 0x008A1C65 File Offset: 0x0089FE65
		public SPWorkflowDataSource()
		{
			this._dataView = new SPWorkflowDataSourceView(this);
		}

		// Token: 0x17006C3C RID: 27708
		// (get) Token: 0x0601693A RID: 92474 RVA: 0x008A1C79 File Offset: 0x0089FE79
		// (set) Token: 0x0601693B RID: 92475 RVA: 0x008A1C86 File Offset: 0x0089FE86
		public string BaseTemplateId
		{
			get
			{
				return this._dataView.BaseTemplateId;
			}
			set
			{
				this._dataView.BaseTemplateId = value;
			}
		}

		// Token: 0x17006C3D RID: 27709
		// (get) Token: 0x0601693C RID: 92476 RVA: 0x008A1C94 File Offset: 0x0089FE94
		// (set) Token: 0x0601693D RID: 92477 RVA: 0x008A1CA1 File Offset: 0x0089FEA1
		public string AssociatedTemplateId
		{
			get
			{
				return this._dataView.AssociatedTemplateId;
			}
			set
			{
				this._dataView.AssociatedTemplateId = value;
			}
		}

		// Token: 0x17006C3E RID: 27710
		// (get) Token: 0x0601693E RID: 92478 RVA: 0x008A1CAF File Offset: 0x0089FEAF
		// (set) Token: 0x0601693F RID: 92479 RVA: 0x008A1CBC File Offset: 0x0089FEBC
		public string ListId
		{
			get
			{
				return this._dataView.ListId;
			}
			set
			{
				this._dataView.ListId = value;
			}
		}

		// Token: 0x17006C3F RID: 27711
		// (get) Token: 0x06016940 RID: 92480 RVA: 0x008A1CCA File Offset: 0x0089FECA
		// (set) Token: 0x06016941 RID: 92481 RVA: 0x008A1CD7 File Offset: 0x0089FED7
		public int ItemId
		{
			get
			{
				return this._dataView.ItemId;
			}
			set
			{
				this._dataView.ItemId = value;
			}
		}

		// Token: 0x17006C40 RID: 27712
		// (get) Token: 0x06016942 RID: 92482 RVA: 0x008A1CE5 File Offset: 0x0089FEE5
		// (set) Token: 0x06016943 RID: 92483 RVA: 0x008A1CF2 File Offset: 0x0089FEF2
		public string FieldXml
		{
			get
			{
				return this._dataView.FieldXml;
			}
			set
			{
				this._dataView.FieldXml = value;
			}
		}

		// Token: 0x17006C41 RID: 27713
		// (get) Token: 0x06016944 RID: 92484 RVA: 0x008A1D00 File Offset: 0x0089FF00
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection SelectParameters
		{
			get
			{
				return this._dataView.SelectParameters;
			}
		}

		// Token: 0x17006C42 RID: 27714
		// (get) Token: 0x06016945 RID: 92485 RVA: 0x008A1D0D File Offset: 0x0089FF0D
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection InsertParameters
		{
			get
			{
				return this._dataView.InsertParameters;
			}
		}

		// Token: 0x06016946 RID: 92486 RVA: 0x008A1D1A File Offset: 0x0089FF1A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override DataSourceView GetView(string viewName)
		{
			return this._dataView;
		}

		// Token: 0x06016947 RID: 92487 RVA: 0x008A1D24 File Offset: 0x0089FF24
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override ICollection GetViewNames()
		{
			if (this._viewNames == null)
			{
				this._viewNames = new string[] { "DefaultView" };
			}
			return this._viewNames;
		}

		// Token: 0x06016948 RID: 92488 RVA: 0x008A1D55 File Offset: 0x0089FF55
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IDisposable.Dispose()
		{
			if (this._dataView != null)
			{
				this._dataView.Dispose();
			}
			base.Dispose();
		}

		// Token: 0x0400E6CD RID: 59085
		private const string DefaultViewName = "DefaultView";

		// Token: 0x0400E6CE RID: 59086
		private SPWorkflowDataSourceView _dataView;

		// Token: 0x0400E6CF RID: 59087
		private string[] _viewNames;
	}
}
