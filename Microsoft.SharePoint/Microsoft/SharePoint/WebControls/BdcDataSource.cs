using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023FF RID: 9215
	[PersistChildren(false)]
	[ParseChildren(true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class BdcDataSource : DataSourceControl, INamingContainer, ISampleData
	{
		// Token: 0x06016A06 RID: 92678 RVA: 0x008A6466 File Offset: 0x008A4666
		public BdcDataSource()
		{
		}

		// Token: 0x06016A07 RID: 92679 RVA: 0x008A646E File Offset: 0x008A466E
		public BdcDataSource(BdcDataSourceMode mode, string metadataFile, string lobSystemInstanceName, string entityNamespace, string entityName, string associationName, object[] itemIDs)
		{
			this.Mode = mode;
			this.MetadataFile = metadataFile;
			this.LobSystemInstanceName = lobSystemInstanceName;
			this.EntityNamespace = entityNamespace;
			this.EntityName = entityName;
			this.AssociationName = associationName;
			this.ItemIDs = itemIDs;
		}

		// Token: 0x06016A08 RID: 92680 RVA: 0x008A64AC File Offset: 0x008A46AC
		public BdcDataSource(SPList list, string strFinderName, string strViewXml)
		{
			this.List = list;
			SPListDataSource dataSource = list.DataSource;
			this.MetadataFile = dataSource.GetProperty("Service");
			this.EntityName = dataSource.GetProperty("Entity");
			this.EntityNamespace = dataSource.GetProperty("EntityNamespace");
			this.SpecificFinderName = dataSource.GetProperty("SpecificFinder");
			this.LobSystemInstanceName = dataSource.GetProperty("LobSystemInstance");
			this.FinderName = strFinderName;
			this.SelectCommand = strViewXml;
			this.InsertCommand = strViewXml;
			this.UpdateCommand = strViewXml;
			this.DeleteCommand = strViewXml;
		}

		// Token: 0x17006C66 RID: 27750
		// (get) Token: 0x06016A09 RID: 92681 RVA: 0x008A6545 File Offset: 0x008A4745
		// (set) Token: 0x06016A0A RID: 92682 RVA: 0x008A6552 File Offset: 0x008A4752
		[DefaultValue("")]
		public string MetadataFile
		{
			get
			{
				return this.GetView().MetadataFile;
			}
			set
			{
				this.GetView().MetadataFile = value;
			}
		}

		// Token: 0x17006C67 RID: 27751
		// (get) Token: 0x06016A0B RID: 92683 RVA: 0x008A6560 File Offset: 0x008A4760
		// (set) Token: 0x06016A0C RID: 92684 RVA: 0x008A656D File Offset: 0x008A476D
		[DefaultValue("")]
		public string LobSystemInstanceName
		{
			get
			{
				return this.GetView().LobSystemInstanceName;
			}
			set
			{
				this.GetView().LobSystemInstanceName = value;
			}
		}

		// Token: 0x17006C68 RID: 27752
		// (get) Token: 0x06016A0D RID: 92685 RVA: 0x008A657B File Offset: 0x008A477B
		// (set) Token: 0x06016A0E RID: 92686 RVA: 0x008A6588 File Offset: 0x008A4788
		[DefaultValue("")]
		public string EntityNamespace
		{
			get
			{
				return this.GetView().EntityNamespace;
			}
			set
			{
				this.GetView().EntityNamespace = value;
			}
		}

		// Token: 0x17006C69 RID: 27753
		// (get) Token: 0x06016A0F RID: 92687 RVA: 0x008A6596 File Offset: 0x008A4796
		// (set) Token: 0x06016A10 RID: 92688 RVA: 0x008A65A3 File Offset: 0x008A47A3
		[DefaultValue("")]
		public string EntityName
		{
			get
			{
				return this.GetView().EntityName;
			}
			set
			{
				this.GetView().EntityName = value;
			}
		}

		// Token: 0x17006C6A RID: 27754
		// (get) Token: 0x06016A11 RID: 92689 RVA: 0x008A65B1 File Offset: 0x008A47B1
		// (set) Token: 0x06016A12 RID: 92690 RVA: 0x008A65BE File Offset: 0x008A47BE
		[DefaultValue(0)]
		public long EntityId
		{
			get
			{
				return this.GetView().EntityId;
			}
			set
			{
				this.GetView().EntityId = value;
			}
		}

		// Token: 0x17006C6B RID: 27755
		// (get) Token: 0x06016A13 RID: 92691 RVA: 0x008A65CC File Offset: 0x008A47CC
		// (set) Token: 0x06016A14 RID: 92692 RVA: 0x008A65D9 File Offset: 0x008A47D9
		[DefaultValue("")]
		public string AssociationName
		{
			get
			{
				return this.GetView().AssociationName;
			}
			set
			{
				this.GetView().AssociationName = value;
			}
		}

		// Token: 0x17006C6C RID: 27756
		// (get) Token: 0x06016A15 RID: 92693 RVA: 0x008A65E7 File Offset: 0x008A47E7
		// (set) Token: 0x06016A16 RID: 92694 RVA: 0x008A65F4 File Offset: 0x008A47F4
		[DefaultValue(null)]
		public object[] ItemIDs
		{
			get
			{
				return this.GetView().ItemIDs;
			}
			set
			{
				this.GetView().ItemIDs = value;
			}
		}

		// Token: 0x17006C6D RID: 27757
		// (get) Token: 0x06016A17 RID: 92695 RVA: 0x008A6602 File Offset: 0x008A4802
		// (set) Token: 0x06016A18 RID: 92696 RVA: 0x008A660F File Offset: 0x008A480F
		[DefaultValue("")]
		public string SpecificFinderName
		{
			get
			{
				return this.GetView().SpecificFinderName;
			}
			set
			{
				this.GetView().SpecificFinderName = value;
			}
		}

		// Token: 0x17006C6E RID: 27758
		// (get) Token: 0x06016A19 RID: 92697 RVA: 0x008A661D File Offset: 0x008A481D
		// (set) Token: 0x06016A1A RID: 92698 RVA: 0x008A662A File Offset: 0x008A482A
		[DefaultValue("")]
		public string FinderName
		{
			get
			{
				return this.GetView().FinderName;
			}
			set
			{
				this.GetView().FinderName = value;
			}
		}

		// Token: 0x17006C6F RID: 27759
		// (get) Token: 0x06016A1B RID: 92699 RVA: 0x008A6638 File Offset: 0x008A4838
		// (set) Token: 0x06016A1C RID: 92700 RVA: 0x008A6645 File Offset: 0x008A4845
		[DefaultValue(0)]
		public int MaxRows
		{
			get
			{
				return this.GetView().MaxRows;
			}
			set
			{
				this.GetView().MaxRows = value;
			}
		}

		// Token: 0x17006C70 RID: 27760
		// (get) Token: 0x06016A1D RID: 92701 RVA: 0x008A6653 File Offset: 0x008A4853
		// (set) Token: 0x06016A1E RID: 92702 RVA: 0x008A6660 File Offset: 0x008A4860
		[DefaultValue(BdcDataSourceMode.List)]
		public BdcDataSourceMode Mode
		{
			get
			{
				return this.GetView().Mode;
			}
			set
			{
				this.GetView().Mode = value;
			}
		}

		// Token: 0x17006C71 RID: 27761
		// (get) Token: 0x06016A1F RID: 92703 RVA: 0x008A666E File Offset: 0x008A486E
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(null)]
		public ParameterCollection SelectParameters
		{
			get
			{
				return this.GetView().SelectParameters;
			}
		}

		// Token: 0x17006C72 RID: 27762
		// (get) Token: 0x06016A20 RID: 92704 RVA: 0x008A667B File Offset: 0x008A487B
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(null)]
		public ParameterCollection FilterParameters
		{
			get
			{
				return this.GetView().FilterParameters;
			}
		}

		// Token: 0x17006C73 RID: 27763
		// (get) Token: 0x06016A21 RID: 92705 RVA: 0x008A6688 File Offset: 0x008A4888
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public ParameterCollection SourceEntityParameters
		{
			get
			{
				return this.GetView().SourceEntityParameters;
			}
		}

		// Token: 0x17006C74 RID: 27764
		// (get) Token: 0x06016A22 RID: 92706 RVA: 0x008A6695 File Offset: 0x008A4895
		// (set) Token: 0x06016A23 RID: 92707 RVA: 0x008A66A2 File Offset: 0x008A48A2
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue(null)]
		public string Sort
		{
			get
			{
				return this.GetView().Sort;
			}
			set
			{
				this.GetView().Sort = value;
			}
		}

		// Token: 0x17006C75 RID: 27765
		// (get) Token: 0x06016A24 RID: 92708 RVA: 0x008A66B0 File Offset: 0x008A48B0
		// (set) Token: 0x06016A25 RID: 92709 RVA: 0x008A66BD File Offset: 0x008A48BD
		[DefaultValue(false)]
		public bool Enabled
		{
			get
			{
				return this.GetView().Enabled;
			}
			set
			{
				this.GetView().Enabled = value;
			}
		}

		// Token: 0x17006C76 RID: 27766
		// (get) Token: 0x06016A26 RID: 92710 RVA: 0x008A66CB File Offset: 0x008A48CB
		// (set) Token: 0x06016A27 RID: 92711 RVA: 0x008A66D8 File Offset: 0x008A48D8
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

		// Token: 0x17006C77 RID: 27767
		// (get) Token: 0x06016A28 RID: 92712 RVA: 0x008A66E6 File Offset: 0x008A48E6
		public bool ReturnedAnyData
		{
			get
			{
				return this.GetView().ReturnedAnyData;
			}
		}

		// Token: 0x17006C78 RID: 27768
		// (get) Token: 0x06016A29 RID: 92713 RVA: 0x008A66F3 File Offset: 0x008A48F3
		// (set) Token: 0x06016A2A RID: 92714 RVA: 0x008A6700 File Offset: 0x008A4900
		[DefaultValue("")]
		public string SelectCommand
		{
			get
			{
				return this.GetView().SelectCommand;
			}
			set
			{
				this.GetView().SelectCommand = value;
			}
		}

		// Token: 0x17006C79 RID: 27769
		// (get) Token: 0x06016A2B RID: 92715 RVA: 0x008A670E File Offset: 0x008A490E
		// (set) Token: 0x06016A2C RID: 92716 RVA: 0x008A671B File Offset: 0x008A491B
		[DefaultValue("")]
		public string InsertCommand
		{
			get
			{
				return this.GetView().InsertCommand;
			}
			set
			{
				this.GetView().InsertCommand = value;
			}
		}

		// Token: 0x17006C7A RID: 27770
		// (get) Token: 0x06016A2D RID: 92717 RVA: 0x008A6729 File Offset: 0x008A4929
		// (set) Token: 0x06016A2E RID: 92718 RVA: 0x008A6736 File Offset: 0x008A4936
		[DefaultValue("")]
		public string UpdateCommand
		{
			get
			{
				return this.GetView().UpdateCommand;
			}
			set
			{
				this.GetView().UpdateCommand = value;
			}
		}

		// Token: 0x17006C7B RID: 27771
		// (get) Token: 0x06016A2F RID: 92719 RVA: 0x008A6744 File Offset: 0x008A4944
		// (set) Token: 0x06016A30 RID: 92720 RVA: 0x008A6751 File Offset: 0x008A4951
		[DefaultValue("")]
		public string DeleteCommand
		{
			get
			{
				return this.GetView().DeleteCommand;
			}
			set
			{
				this.GetView().DeleteCommand = value;
			}
		}

		// Token: 0x17006C7C RID: 27772
		// (get) Token: 0x06016A31 RID: 92721 RVA: 0x008A675F File Offset: 0x008A495F
		// (set) Token: 0x06016A32 RID: 92722 RVA: 0x008A678A File Offset: 0x008A498A
		[DefaultValue(null)]
		public SPList List
		{
			[MethodImpl(MethodImplOptions.NoInlining)]
			get
			{
				if (!SPUtility.SafeForDataBinding(Assembly.GetCallingAssembly(), base.GetType().Assembly, "List"))
				{
					return null;
				}
				return this.GetView().List;
			}
			set
			{
				this.GetView().List = value;
			}
		}

		// Token: 0x17006C7D RID: 27773
		// (get) Token: 0x06016A33 RID: 92723 RVA: 0x008A6798 File Offset: 0x008A4998
		public ICollection<IEntityInstance> ParentEntityInstances
		{
			get
			{
				return this.GetView().ParentEntityInstances;
			}
		}

		// Token: 0x06016A34 RID: 92724 RVA: 0x008A67A5 File Offset: 0x008A49A5
		public void OpenConnection()
		{
			this.GetView().OpenConnection();
			this.connectionExplicitlyOpened = true;
		}

		// Token: 0x06016A35 RID: 92725 RVA: 0x008A67B9 File Offset: 0x008A49B9
		public void CloseConnection()
		{
			if (this.connectionExplicitlyOpened)
			{
				this.GetView().CloseConnection();
			}
		}

		// Token: 0x06016A36 RID: 92726 RVA: 0x008A67CE File Offset: 0x008A49CE
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.GetView().Select(arguments);
		}

		// Token: 0x06016A37 RID: 92727 RVA: 0x008A67DC File Offset: 0x008A49DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.LoadComplete += this.LoadCompleteEventHandler;
		}

		// Token: 0x06016A38 RID: 92728 RVA: 0x008A67FC File Offset: 0x008A49FC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnUnload(EventArgs e)
		{
			this.CloseConnection();
			base.OnUnload(e);
		}

		// Token: 0x06016A39 RID: 92729 RVA: 0x008A680C File Offset: 0x008A4A0C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override DataSourceView GetView(string viewName)
		{
			if (!string.IsNullOrEmpty(viewName))
			{
				bool flag = false;
				ICollection viewNames = this.GetViewNames();
				foreach (object obj in viewNames)
				{
					string text = (string)obj;
					if (text == viewName)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					throw new ArgumentException(SPResource.GetString("BDCDataSourceViewNotValid", new object[0]), "viewName");
				}
			}
			return this.GetView();
		}

		// Token: 0x06016A3A RID: 92730 RVA: 0x008A68A4 File Offset: 0x008A4AA4
		internal BdcDataSourceView GetView()
		{
			if (this._view == null)
			{
				this._view = new BdcDataSourceView(this, string.Empty, this.Context);
			}
			return this._view;
		}

		// Token: 0x06016A3B RID: 92731 RVA: 0x008A68CC File Offset: 0x008A4ACC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override ICollection GetViewNames()
		{
			switch (this.Mode)
			{
			case BdcDataSourceMode.List:
				return new string[] { this.FinderName };
			case BdcDataSourceMode.Item:
				return new string[] { this.SpecificFinderName };
			case BdcDataSourceMode.AssociationList:
				return new string[] { this.SpecificFinderName };
			default:
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("BDCUnknownDataMode", new object[0]), new object[] { this.Mode }));
			}
		}

		// Token: 0x06016A3C RID: 92732 RVA: 0x008A6964 File Offset: 0x008A4B64
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadViewState(object savedState)
		{
			Triplet triplet = (Triplet)savedState;
			if (savedState == null)
			{
				base.LoadViewState(null);
				return;
			}
			base.LoadViewState(triplet.First);
			if (triplet.Second != null)
			{
				((IStateManager)this.GetView()).LoadViewState(triplet.Second);
			}
		}

		// Token: 0x06016A3D RID: 92733 RVA: 0x008A69A8 File Offset: 0x008A4BA8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void TrackViewState()
		{
			base.TrackViewState();
			if (this._view != null)
			{
				((IStateManager)this._view).TrackViewState();
			}
		}

		// Token: 0x06016A3E RID: 92734 RVA: 0x008A69C4 File Offset: 0x008A4BC4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SaveViewState()
		{
			Triplet triplet = new Triplet();
			triplet.First = base.SaveViewState();
			if (this._view != null)
			{
				triplet.Second = ((IStateManager)this._view).SaveViewState();
			}
			if (triplet.First == null && triplet.Second == null)
			{
				return null;
			}
			return triplet;
		}

		// Token: 0x06016A3F RID: 92735 RVA: 0x008A6A0F File Offset: 0x008A4C0F
		private void LoadCompleteEventHandler(object sender, EventArgs e)
		{
			this.SelectParameters.UpdateValues(this.Context, this);
		}

		// Token: 0x0400E7D4 RID: 59348
		private BdcDataSourceView _view;

		// Token: 0x0400E7D5 RID: 59349
		private bool connectionExplicitlyOpened;
	}
}
