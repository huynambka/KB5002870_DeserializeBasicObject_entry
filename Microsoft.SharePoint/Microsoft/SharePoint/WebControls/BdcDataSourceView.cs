using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Runtime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002403 RID: 9219
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class BdcDataSourceView : DataSourceView, IStateManager
	{
		// Token: 0x06016A43 RID: 92739 RVA: 0x008A6A4A File Offset: 0x008A4C4A
		public BdcDataSourceView(BdcDataSource owner, string name, HttpContext context)
			: base(owner, name)
		{
			this.enabled = true;
			this.associatedDataSource = owner;
			this.httpContext = context;
		}

		// Token: 0x17006C7F RID: 27775
		// (get) Token: 0x06016A44 RID: 92740 RVA: 0x008A6A6C File Offset: 0x008A4C6C
		private ILobSystemInstance LobSystem
		{
			get
			{
				if (this.associatedLobSystemInstance == null)
				{
					this.CheckEntityProperties();
					IEntity entity = this.GetEntity(this.EntityName);
					if (entity == null)
					{
						throw new InvalidOperationException(SPResource.GetString("BDCDataSourceEntityInValid", new object[0]));
					}
					ILobSystem lobSystem = entity.GetLobSystem();
					INamedLobSystemInstanceDictionary lobSystemInstances = lobSystem.GetLobSystemInstances();
					if (lobSystemInstances != null)
					{
						this.associatedLobSystemInstance = lobSystemInstances[this.LobSystemInstanceName];
					}
				}
				return this.associatedLobSystemInstance;
			}
		}

		// Token: 0x17006C80 RID: 27776
		// (get) Token: 0x06016A45 RID: 92741 RVA: 0x008A6AD8 File Offset: 0x008A4CD8
		// (set) Token: 0x06016A46 RID: 92742 RVA: 0x008A6B05 File Offset: 0x008A4D05
		public string MetadataFile
		{
			get
			{
				object obj = this.ViewState["MetadataFile"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["MetadataFile"] = value;
			}
		}

		// Token: 0x17006C81 RID: 27777
		// (get) Token: 0x06016A47 RID: 92743 RVA: 0x008A6B18 File Offset: 0x008A4D18
		// (set) Token: 0x06016A48 RID: 92744 RVA: 0x008A6B45 File Offset: 0x008A4D45
		public string LobSystemInstanceName
		{
			get
			{
				object obj = this.ViewState["LobSystemInstanceName"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["LobSystemInstanceName"] = value;
			}
		}

		// Token: 0x17006C82 RID: 27778
		// (get) Token: 0x06016A49 RID: 92745 RVA: 0x008A6B58 File Offset: 0x008A4D58
		// (set) Token: 0x06016A4A RID: 92746 RVA: 0x008A6B85 File Offset: 0x008A4D85
		public string EntityNamespace
		{
			get
			{
				object obj = this.ViewState["EntityNamespace"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["EntityNamespace"] = value;
			}
		}

		// Token: 0x17006C83 RID: 27779
		// (get) Token: 0x06016A4B RID: 92747 RVA: 0x008A6B98 File Offset: 0x008A4D98
		// (set) Token: 0x06016A4C RID: 92748 RVA: 0x008A6BC5 File Offset: 0x008A4DC5
		public string EntityName
		{
			get
			{
				object obj = this.ViewState["Entity"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["Entity"] = value;
			}
		}

		// Token: 0x17006C84 RID: 27780
		// (get) Token: 0x06016A4D RID: 92749 RVA: 0x008A6BD8 File Offset: 0x008A4DD8
		// (set) Token: 0x06016A4E RID: 92750 RVA: 0x008A6C02 File Offset: 0x008A4E02
		public long EntityId
		{
			get
			{
				object obj = this.ViewState["EntityId"];
				if (obj == null)
				{
					return 0L;
				}
				return (long)obj;
			}
			set
			{
				this.ViewState["EntityId"] = value;
			}
		}

		// Token: 0x17006C85 RID: 27781
		// (get) Token: 0x06016A4F RID: 92751 RVA: 0x008A6C1C File Offset: 0x008A4E1C
		// (set) Token: 0x06016A50 RID: 92752 RVA: 0x008A6C49 File Offset: 0x008A4E49
		public string FinderName
		{
			get
			{
				object obj = this.ViewState["FinderName"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["FinderName"] = value;
			}
		}

		// Token: 0x17006C86 RID: 27782
		// (get) Token: 0x06016A51 RID: 92753 RVA: 0x008A6C5C File Offset: 0x008A4E5C
		// (set) Token: 0x06016A52 RID: 92754 RVA: 0x008A6C89 File Offset: 0x008A4E89
		public string SpecificFinderName
		{
			get
			{
				object obj = this.ViewState["SpecificFinderName"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["SpecificFinderName"] = value;
			}
		}

		// Token: 0x17006C87 RID: 27783
		// (get) Token: 0x06016A53 RID: 92755 RVA: 0x008A6C9C File Offset: 0x008A4E9C
		// (set) Token: 0x06016A54 RID: 92756 RVA: 0x008A6CC9 File Offset: 0x008A4EC9
		public string AssociationName
		{
			get
			{
				object obj = this.ViewState["Association"];
				if (obj == null)
				{
					return string.Empty;
				}
				return (string)obj;
			}
			set
			{
				this.ViewState["Association"] = value;
			}
		}

		// Token: 0x17006C88 RID: 27784
		// (get) Token: 0x06016A55 RID: 92757 RVA: 0x008A6CDC File Offset: 0x008A4EDC
		// (set) Token: 0x06016A56 RID: 92758 RVA: 0x008A6CF3 File Offset: 0x008A4EF3
		public object[] ItemIDs
		{
			get
			{
				return (object[])this.ViewState["ItemID"];
			}
			set
			{
				this.ViewState["ItemID"] = value;
			}
		}

		// Token: 0x17006C89 RID: 27785
		// (get) Token: 0x06016A57 RID: 92759 RVA: 0x008A6D08 File Offset: 0x008A4F08
		// (set) Token: 0x06016A58 RID: 92760 RVA: 0x008A6D31 File Offset: 0x008A4F31
		public int MaxRows
		{
			get
			{
				object obj = this.ViewState["MaxRows"];
				if (obj != null)
				{
					return (int)obj;
				}
				return 0;
			}
			set
			{
				this.ViewState["MaxRows"] = value;
			}
		}

		// Token: 0x17006C8A RID: 27786
		// (get) Token: 0x06016A59 RID: 92761 RVA: 0x008A6D4C File Offset: 0x008A4F4C
		// (set) Token: 0x06016A5A RID: 92762 RVA: 0x008A6D75 File Offset: 0x008A4F75
		public BdcDataSourceMode Mode
		{
			get
			{
				object obj = this.ViewState["Mode"];
				if (obj != null)
				{
					return (BdcDataSourceMode)obj;
				}
				return BdcDataSourceMode.List;
			}
			set
			{
				this.ViewState["Mode"] = value;
			}
		}

		// Token: 0x17006C8B RID: 27787
		// (get) Token: 0x06016A5B RID: 92763 RVA: 0x008A6D8D File Offset: 0x008A4F8D
		// (set) Token: 0x06016A5C RID: 92764 RVA: 0x008A6D95 File Offset: 0x008A4F95
		public bool Enabled
		{
			get
			{
				return this.enabled;
			}
			set
			{
				this.enabled = value;
			}
		}

		// Token: 0x17006C8C RID: 27788
		// (get) Token: 0x06016A5D RID: 92765 RVA: 0x008A6D9E File Offset: 0x008A4F9E
		// (set) Token: 0x06016A5E RID: 92766 RVA: 0x008A6DA6 File Offset: 0x008A4FA6
		public bool ShowSampleData
		{
			get
			{
				return this.showSampleData;
			}
			set
			{
				this.showSampleData = value;
			}
		}

		// Token: 0x17006C8D RID: 27789
		// (get) Token: 0x06016A5F RID: 92767 RVA: 0x008A6DAF File Offset: 0x008A4FAF
		public bool ReturnedAnyData
		{
			get
			{
				return this.returnedAnyData;
			}
		}

		// Token: 0x17006C8E RID: 27790
		// (get) Token: 0x06016A60 RID: 92768 RVA: 0x008A6DB7 File Offset: 0x008A4FB7
		public ICollection<IEntityInstance> ParentEntityInstances
		{
			get
			{
				if (this.parentEntityInstances == null)
				{
					this.parentEntityInstances = new Microsoft.BusinessData.Runtime.EntityInstanceCollection();
				}
				return this.parentEntityInstances;
			}
		}

		// Token: 0x17006C8F RID: 27791
		// (get) Token: 0x06016A61 RID: 92769 RVA: 0x008A6DD4 File Offset: 0x008A4FD4
		public ParameterCollection SelectParameters
		{
			get
			{
				if (this.selectParameters == null)
				{
					this.selectParameters = new ParameterCollection();
					this.selectParameters.ParametersChanged += this.SelectParametersChangedEventHandler;
					if (this.trackingViewState)
					{
						((IStateManager)this.selectParameters).TrackViewState();
					}
				}
				return this.selectParameters;
			}
		}

		// Token: 0x17006C90 RID: 27792
		// (get) Token: 0x06016A62 RID: 92770 RVA: 0x008A6E24 File Offset: 0x008A5024
		public ParameterCollection FilterParameters
		{
			get
			{
				if (this.filterParameters == null)
				{
					this.filterParameters = new ParameterCollection();
					this.filterParameters.ParametersChanged += this.SelectParametersChangedEventHandler;
					if (this.trackingViewState)
					{
						((IStateManager)this.filterParameters).TrackViewState();
					}
				}
				return this.filterParameters;
			}
		}

		// Token: 0x17006C91 RID: 27793
		// (get) Token: 0x06016A63 RID: 92771 RVA: 0x008A6E74 File Offset: 0x008A5074
		public ParameterCollection SourceEntityParameters
		{
			get
			{
				if (this.sourceEntityParameters == null)
				{
					this.sourceEntityParameters = new ParameterCollection();
					this.sourceEntityParameters.ParametersChanged += this.SelectParametersChangedEventHandler;
					if (this.trackingViewState)
					{
						((IStateManager)this.sourceEntityParameters).TrackViewState();
					}
				}
				return this.sourceEntityParameters;
			}
		}

		// Token: 0x17006C92 RID: 27794
		// (get) Token: 0x06016A64 RID: 92772 RVA: 0x008A6EC4 File Offset: 0x008A50C4
		// (set) Token: 0x06016A65 RID: 92773 RVA: 0x008A6ECC File Offset: 0x008A50CC
		public string Sort
		{
			get
			{
				return this.sortExpression;
			}
			set
			{
				this.sortExpression = value;
			}
		}

		// Token: 0x17006C93 RID: 27795
		// (get) Token: 0x06016A66 RID: 92774 RVA: 0x008A6ED5 File Offset: 0x008A50D5
		public override bool CanDelete
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006C94 RID: 27796
		// (get) Token: 0x06016A67 RID: 92775 RVA: 0x008A6ED8 File Offset: 0x008A50D8
		public override bool CanInsert
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006C95 RID: 27797
		// (get) Token: 0x06016A68 RID: 92776 RVA: 0x008A6EDB File Offset: 0x008A50DB
		public override bool CanUpdate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006C96 RID: 27798
		// (get) Token: 0x06016A69 RID: 92777 RVA: 0x008A6EDE File Offset: 0x008A50DE
		public override bool CanPage
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006C97 RID: 27799
		// (get) Token: 0x06016A6A RID: 92778 RVA: 0x008A6EE1 File Offset: 0x008A50E1
		public override bool CanSort
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17006C98 RID: 27800
		// (get) Token: 0x06016A6B RID: 92779 RVA: 0x008A6EE4 File Offset: 0x008A50E4
		private StateBag ViewState
		{
			get
			{
				if (this.stateBag == null)
				{
					this.stateBag = new StateBag();
					if (this.trackingViewState)
					{
						((IStateManager)this.stateBag).TrackViewState();
					}
				}
				return this.stateBag;
			}
		}

		// Token: 0x17006C99 RID: 27801
		// (get) Token: 0x06016A6C RID: 92780 RVA: 0x008A6F12 File Offset: 0x008A5112
		// (set) Token: 0x06016A6D RID: 92781 RVA: 0x008A6F1A File Offset: 0x008A511A
		public string SelectCommand
		{
			get
			{
				return this.selectCommand;
			}
			set
			{
				this.selectCommand = value;
			}
		}

		// Token: 0x17006C9A RID: 27802
		// (get) Token: 0x06016A6E RID: 92782 RVA: 0x008A6F23 File Offset: 0x008A5123
		// (set) Token: 0x06016A6F RID: 92783 RVA: 0x008A6F2B File Offset: 0x008A512B
		public string InsertCommand
		{
			get
			{
				return this.insertCommand;
			}
			set
			{
				this.insertCommand = value;
			}
		}

		// Token: 0x17006C9B RID: 27803
		// (get) Token: 0x06016A70 RID: 92784 RVA: 0x008A6F34 File Offset: 0x008A5134
		// (set) Token: 0x06016A71 RID: 92785 RVA: 0x008A6F3C File Offset: 0x008A513C
		public string UpdateCommand
		{
			get
			{
				return this.updateCommand;
			}
			set
			{
				this.updateCommand = value;
			}
		}

		// Token: 0x17006C9C RID: 27804
		// (get) Token: 0x06016A72 RID: 92786 RVA: 0x008A6F45 File Offset: 0x008A5145
		// (set) Token: 0x06016A73 RID: 92787 RVA: 0x008A6F4D File Offset: 0x008A514D
		public string DeleteCommand
		{
			get
			{
				return this.deleteCommand;
			}
			set
			{
				this.deleteCommand = value;
			}
		}

		// Token: 0x17006C9D RID: 27805
		// (get) Token: 0x06016A74 RID: 92788 RVA: 0x008A6F56 File Offset: 0x008A5156
		// (set) Token: 0x06016A75 RID: 92789 RVA: 0x008A6F5E File Offset: 0x008A515E
		public SPList List
		{
			get
			{
				return this._list;
			}
			set
			{
				this._list = value;
			}
		}

		// Token: 0x17006C9E RID: 27806
		// (get) Token: 0x06016A76 RID: 92790 RVA: 0x008A6F67 File Offset: 0x008A5167
		public IDataSource DataSource
		{
			get
			{
				return this.associatedDataSource;
			}
		}

		// Token: 0x06016A77 RID: 92791 RVA: 0x008A6F6F File Offset: 0x008A516F
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.ExecuteSelect(arguments);
		}

		// Token: 0x06016A78 RID: 92792 RVA: 0x008A6F78 File Offset: 0x008A5178
		public void OpenConnection()
		{
			if (this.LobSystem.CurrentConnection == null)
			{
				this.LobSystem.OpenConnection();
			}
		}

		// Token: 0x06016A79 RID: 92793 RVA: 0x008A6F92 File Offset: 0x008A5192
		public void CloseConnection()
		{
			if (this.LobSystem.CurrentConnection != null)
			{
				this.LobSystem.CloseConnection();
			}
		}

		// Token: 0x17006C9F RID: 27807
		// (get) Token: 0x06016A7A RID: 92794 RVA: 0x008A6FAC File Offset: 0x008A51AC
		private bool IsTrackingViewState
		{
			get
			{
				return this.trackingViewState;
			}
		}

		// Token: 0x06016A7B RID: 92795 RVA: 0x008A6FB4 File Offset: 0x008A51B4
		private void TrackViewState()
		{
			this.trackingViewState = true;
			if (this.stateBag != null)
			{
				((IStateManager)this.stateBag).TrackViewState();
			}
			if (this.selectParameters != null)
			{
				((IStateManager)this.selectParameters).TrackViewState();
			}
		}

		// Token: 0x06016A7C RID: 92796 RVA: 0x008A6FE4 File Offset: 0x008A51E4
		private object SaveViewState()
		{
			object[] array = new object[] { (this.stateBag != null) ? ((IStateManager)this.stateBag).SaveViewState() : null };
			if (array[0] == null)
			{
				return null;
			}
			return array;
		}

		// Token: 0x06016A7D RID: 92797 RVA: 0x008A701C File Offset: 0x008A521C
		private void LoadViewState(object savedState)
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
		}

		// Token: 0x06016A7E RID: 92798 RVA: 0x008A7048 File Offset: 0x008A5248
		protected override int ExecuteInsert(IDictionary values)
		{
			if (this.IsModeCUDIncompatible())
			{
				return 0;
			}
			this.CheckRequiredParameters(this.Mode);
			IEntity entity = this.GetEntity(this.EntityName);
			if (entity == null)
			{
				throw new InvalidOperationException(SPResource.GetString("BDCDataSourceEntityInValid", new object[0]));
			}
			IView specificFinderView = entity.GetSpecificFinderView(this.SpecificFinderName);
			if (specificFinderView != null)
			{
				IFieldValueDictionary defaultValues = specificFinderView.GetDefaultValues();
				BdcClientUtil.FillValues(specificFinderView, defaultValues, values);
				entity.CreateWithFields(defaultValues, this.LobSystem);
				return 1;
			}
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceSystemInstanceNameInValid", new object[0]));
		}

		// Token: 0x06016A7F RID: 92799 RVA: 0x008A70D8 File Offset: 0x008A52D8
		protected override IEnumerable ExecuteSelect(DataSourceSelectArguments arguments)
		{
			if (!this.Enabled && !this.ShowSampleData)
			{
				return null;
			}
			this.CheckRequiredParameters(this.Mode);
			IEntity entity = this.GetEntity(this.EntityName);
			return this.GetEntityInstances(entity, this.Mode);
		}

		// Token: 0x06016A80 RID: 92800 RVA: 0x008A7120 File Offset: 0x008A5320
		protected override int ExecuteUpdate(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			if (this.IsModeCUDIncompatible())
			{
				return 0;
			}
			this.CheckRequiredParameters(this.Mode);
			IEntityInstance temporaryEntityInstance = this.GetTemporaryEntityInstance(keys);
			if (temporaryEntityInstance != null)
			{
				BdcClientUtil.FillValues(temporaryEntityInstance.ViewDefinition, temporaryEntityInstance, values);
				temporaryEntityInstance.Update();
				return 1;
			}
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewCannotFindInstanceToUpdate", new object[0]));
		}

		// Token: 0x06016A81 RID: 92801 RVA: 0x008A717C File Offset: 0x008A537C
		protected override int ExecuteDelete(IDictionary keys, IDictionary oldValues)
		{
			if (this.IsModeCUDIncompatible())
			{
				return 0;
			}
			this.CheckRequiredParameters(this.Mode);
			IEntityInstance temporaryEntityInstance = this.GetTemporaryEntityInstance(keys);
			if (temporaryEntityInstance != null)
			{
				temporaryEntityInstance.Delete();
				return 1;
			}
			throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewCannotFindInstanceToDelete", new object[0]));
		}

		// Token: 0x06016A82 RID: 92802 RVA: 0x008A71C9 File Offset: 0x008A53C9
		private bool IsModeCUDIncompatible()
		{
			if (!this.Enabled || this.ShowSampleData)
			{
				return true;
			}
			if (this.Mode != BdcDataSourceMode.Item && this.Mode != BdcDataSourceMode.List)
			{
				throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewCreateUpdateDeleteModeIncompatibility", new object[0]));
			}
			return false;
		}

		// Token: 0x06016A83 RID: 92803 RVA: 0x008A7208 File Offset: 0x008A5408
		private IEntityInstance GetTemporaryEntityInstance(IDictionary keys)
		{
			IEntity entity = this.GetEntity(this.EntityName);
			IEntityInstance entityInstance;
			if (this.ItemIDs != null && this.ItemIDs.Length > 0)
			{
				entityInstance = this.FindOne(entity, this.ItemIDs);
			}
			else
			{
				if (keys == null || keys.Values == null || keys.Values.Count <= 0)
				{
					return null;
				}
				ICollection values = keys.Values;
				object[] array = new object[values.Count];
				keys.Values.CopyTo(array, 0);
				entityInstance = this.FindOne(entity, array);
			}
			return entityInstance;
		}

		// Token: 0x06016A84 RID: 92804 RVA: 0x008A7290 File Offset: 0x008A5490
		private IEntity GetEntity(string entity)
		{
			IEntity entity2 = null;
			IMetadataCatalog metadataCatalog = BdcClientUtil.MetadataCatalog;
			if (this.EntityId > 0L)
			{
				DatabaseBackedMetadataCatalog databaseBackedMetadataCatalog = metadataCatalog as DatabaseBackedMetadataCatalog;
				IEntity entity3 = null;
				try
				{
					entity3 = databaseBackedMetadataCatalog.GetById((uint)this.EntityId, typeof(IEntity)) as IEntity;
				}
				catch (MetadataObjectNotFoundException ex)
				{
					ULS.SendTraceTag(1717909873U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Monitorable, "IEntity could not  be retrieved using the MetadataObjectId. EntityId: " + this.EntityId.ToString(CultureInfo.InvariantCulture) + ". Error: " + ex.ToString());
				}
				if (entity3 != null && entity3.Namespace == this.EntityNamespace && entity3.Name == entity)
				{
					entity2 = entity3;
				}
			}
			if (entity2 == null)
			{
				entity2 = BdcClientUtil.MetadataCatalog.GetEntity(this.EntityNamespace, entity);
			}
			return entity2;
		}

		// Token: 0x06016A85 RID: 92805 RVA: 0x008A7368 File Offset: 0x008A5568
		private void SelectParametersChangedEventHandler(object o, EventArgs e)
		{
			this.OnDataSourceViewChanged(EventArgs.Empty);
		}

		// Token: 0x06016A86 RID: 92806 RVA: 0x008A7378 File Offset: 0x008A5578
		private void CheckRequiredParameters(BdcDataSourceMode effectiveMode)
		{
			switch (effectiveMode)
			{
			case BdcDataSourceMode.List:
				this.CheckListParameters();
				return;
			case BdcDataSourceMode.Item:
				this.CheckItemParameters();
				return;
			case BdcDataSourceMode.AssociationList:
				this.CheckAssociationParameters();
				return;
			default:
				return;
			}
		}

		// Token: 0x06016A87 RID: 92807 RVA: 0x008A73AE File Offset: 0x008A55AE
		private void CheckListParameters()
		{
			this.CheckEntityProperties();
			this.CheckMaxRowsProperty();
			if (!this.ShowSampleData)
			{
				this.CheckFinderProperty();
			}
		}

		// Token: 0x06016A88 RID: 92808 RVA: 0x008A73CA File Offset: 0x008A55CA
		private void CheckItemParameters()
		{
			this.CheckEntityProperties();
			if (!this.ShowSampleData)
			{
				this.CheckItemIdProperty();
				this.CheckSpecificFinderProperty();
			}
		}

		// Token: 0x06016A89 RID: 92809 RVA: 0x008A73E6 File Offset: 0x008A55E6
		private void CheckAssociationParameters()
		{
			this.CheckEntityProperties();
			if (!this.ShowSampleData)
			{
				this.CheckAssociationProperty();
			}
			this.CheckMaxRowsProperty();
		}

		// Token: 0x06016A8A RID: 92810 RVA: 0x008A7402 File Offset: 0x008A5602
		private void CheckMaxRowsProperty()
		{
			if (this.MaxRows != 0 && this.MaxRows < 1)
			{
				throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewMaxRowOutOfRange", new object[0]));
			}
		}

		// Token: 0x06016A8B RID: 92811 RVA: 0x008A742B File Offset: 0x008A562B
		private void CheckFinderProperty()
		{
			if (string.IsNullOrEmpty(this.FinderName))
			{
				throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewNullOrEmptyFinderName", new object[0]));
			}
		}

		// Token: 0x06016A8C RID: 92812 RVA: 0x008A7450 File Offset: 0x008A5650
		private void CheckSpecificFinderProperty()
		{
			if (string.IsNullOrEmpty(this.SpecificFinderName))
			{
				throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewNullOrEmptySpecificFinderName", new object[0]));
			}
		}

		// Token: 0x06016A8D RID: 92813 RVA: 0x008A7478 File Offset: 0x008A5678
		private void CheckEntityProperties()
		{
			if (string.IsNullOrEmpty(this.EntityNamespace))
			{
				throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewEntityNamespaceInValid", new object[0]));
			}
			if (string.IsNullOrEmpty(this.EntityName))
			{
				throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewEntityNameInValid", new object[0]));
			}
			if (string.IsNullOrEmpty(this.LobSystemInstanceName))
			{
				throw new InvalidOperationException(SPResource.GetString("BDCDataSourceSystemInstanceNameInValid", new object[0]));
			}
		}

		// Token: 0x06016A8E RID: 92814 RVA: 0x008A74EE File Offset: 0x008A56EE
		private void CheckItemIdProperty()
		{
			if (this.ItemIDs == null && this.ParentEntityInstances.Count == 0)
			{
				throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewItemIdInvalid", new object[0]));
			}
		}

		// Token: 0x06016A8F RID: 92815 RVA: 0x008A751B File Offset: 0x008A571B
		private void CheckAssociationProperty()
		{
			if (string.IsNullOrEmpty(this.AssociationName))
			{
				throw new InvalidOperationException(SPResource.GetString("BDCDataSourceViewAssociationNameInvalid", new object[0]));
			}
		}

		// Token: 0x06016A90 RID: 92816 RVA: 0x008A7540 File Offset: 0x008A5740
		private IEnumerable GetEntityInstances(IEntity entity, BdcDataSourceMode effectiveMode)
		{
			switch (effectiveMode)
			{
			case BdcDataSourceMode.List:
				return this.GetList(entity);
			case BdcDataSourceMode.Item:
				return this.GetItem(entity);
			case BdcDataSourceMode.AssociationList:
				return this.GetAssociationList(entity);
			default:
				return null;
			}
		}

		// Token: 0x06016A91 RID: 92817 RVA: 0x008A757C File Offset: 0x008A577C
		private void SetFilters(IFilterCollection filterCollection)
		{
			Dictionary<string, IFilter> dictionary = new Dictionary<string, IFilter>(filterCollection.Count);
			foreach (IFilter filter in filterCollection)
			{
				dictionary.Add(filter.FilterDescriptor.Name, filter);
			}
			List<BusinessDataParameter> list = new List<BusinessDataParameter>();
			foreach (object obj in this.SelectParameters)
			{
				Parameter parameter = (Parameter)obj;
				IFilter filter2;
				if (dictionary.TryGetValue(parameter.Name, out filter2))
				{
					BusinessDataParameter businessDataParameter = parameter as BusinessDataParameter;
					if (businessDataParameter == null)
					{
						businessDataParameter = new BusinessDataParameter();
						businessDataParameter.Name = parameter.Name;
						businessDataParameter.DefaultValue = parameter.DefaultValue;
						businessDataParameter.Operator = FilterOperator.Equals;
					}
					else if (filter2 is WildcardFilter)
					{
						string text = businessDataParameter.DefaultValue;
						switch (businessDataParameter.Operator)
						{
						case FilterOperator.StartsWith:
							text += "*";
							break;
						case FilterOperator.Contains:
							text = "*" + text + "*";
							break;
						case FilterOperator.EndsWith:
							text = "*" + text;
							break;
						}
						businessDataParameter.DefaultValue = text;
					}
					list.Add(businessDataParameter);
				}
			}
			foreach (BusinessDataParameter businessDataParameter2 in list)
			{
				IUserInputFilter userInputFilter = (IUserInputFilter)dictionary[businessDataParameter2.Name];
				WildcardFilter wildcardFilter = userInputFilter as WildcardFilter;
				if (wildcardFilter != null)
				{
					wildcardFilter.SystemIndependentValue = businessDataParameter2.DefaultValue;
				}
				else
				{
					ComparisonFilter comparisonFilter = userInputFilter as ComparisonFilter;
					if (comparisonFilter != null)
					{
						Type valueType = comparisonFilter.GetValueType();
						try
						{
							comparisonFilter.Value = BdcClientUtil.ChangeType(businessDataParameter2.DefaultValue, valueType, CultureInfo.CurrentCulture);
							continue;
						}
						catch (InvalidCastException ex)
						{
							this.LogInvalidQueryValue(ex, userInputFilter, valueType, businessDataParameter2.DefaultValue);
							continue;
						}
						catch (FormatException ex2)
						{
							this.LogInvalidQueryValue(ex2, userInputFilter, valueType, businessDataParameter2.DefaultValue);
							continue;
						}
						catch (OverflowException ex3)
						{
							this.LogInvalidQueryValue(ex3, userInputFilter, valueType, businessDataParameter2.DefaultValue);
							continue;
						}
					}
					EqualsFilter equalsFilter = userInputFilter as EqualsFilter;
					if (equalsFilter != null)
					{
						Type valueType2 = equalsFilter.GetValueType();
						try
						{
							equalsFilter.Value = BdcClientUtil.ChangeType(businessDataParameter2.DefaultValue, valueType2, CultureInfo.CurrentCulture);
						}
						catch (InvalidCastException ex4)
						{
							this.LogInvalidQueryValue(ex4, userInputFilter, valueType2, businessDataParameter2.DefaultValue);
						}
						catch (FormatException ex5)
						{
							this.LogInvalidQueryValue(ex5, userInputFilter, valueType2, businessDataParameter2.DefaultValue);
						}
						catch (OverflowException ex6)
						{
							this.LogInvalidQueryValue(ex6, userInputFilter, valueType2, businessDataParameter2.DefaultValue);
						}
					}
				}
			}
			int maxRows = this.MaxRows;
			if (maxRows != 0)
			{
				foreach (IFilter filter3 in filterCollection)
				{
					LimitFilter limitFilter = filter3 as LimitFilter;
					if (limitFilter != null)
					{
						limitFilter.Value = (uint)Math.Min(Math.Max(0, maxRows), 200);
					}
				}
			}
		}

		// Token: 0x06016A92 RID: 92818 RVA: 0x008A7988 File Offset: 0x008A5B88
		private void LogInvalidQueryValue(Exception ex, IFilter filter, Type filterValueType, string filterValue)
		{
			ULS.SendTraceTag(2002937209U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, string.Concat(new string[]
			{
				"Unable to convert query value '",
				filterValue,
				"' to type ",
				filterValueType.FullName,
				" for the '",
				filter.FilterDescriptor.Name,
				"' filter of the '",
				this.EntityName,
				"' entity.",
				(ex == null) ? "" : (" Exception was: " + ex.ToString())
			}));
		}

		// Token: 0x06016A93 RID: 92819 RVA: 0x008A7A20 File Offset: 0x008A5C20
		private IEnumerable GetList(IEntity entity)
		{
			IEnumerable enumerable = null;
			ULS.SendTraceTag(2002937444U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Entering BDCDataSourceView::GetList");
			if (this.ShowSampleData && (this.SelectParameters.Count == 0 || this.HasComplexFieldsWithoutRenderers(entity)))
			{
				return this.GetSampleData(entity, 20);
			}
			string text = this.FinderName;
			if (string.IsNullOrEmpty(text))
			{
				text = BdcClientUtil.GetDefaultMethod(entity, MethodInstanceType.Finder).Name;
			}
			IMethodInstance methodInstance = entity.GetMethodInstances()[text];
			IFilterCollection filters = methodInstance.GetFilters();
			this.SetFilters(filters);
			IEntityInstanceEnumerator entityInstanceEnumerator = null;
			try
			{
				entityInstanceEnumerator = entity.FindFiltered(filters, text, this.LobSystem);
				enumerable = this.GetDataView(entityInstanceEnumerator);
			}
			finally
			{
				if (entityInstanceEnumerator != null)
				{
					entityInstanceEnumerator.Close();
				}
			}
			ULS.SendTraceTag(2002937702U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Leaving BDCDataSourceView::GetList");
			return enumerable;
		}

		// Token: 0x06016A94 RID: 92820 RVA: 0x008A7AF8 File Offset: 0x008A5CF8
		private IEnumerable GetSampleData(IEntity entity, int numberOfRows)
		{
			DataTable dataTable = new DataTable(entity.Name);
			dataTable.Locale = CultureInfo.CurrentCulture;
			IView bdcView = this.GetBdcView(entity);
			foreach (IField field in bdcView.Fields)
			{
				Type type = BdcDataSourceView.GetFieldType(field);
				if (type.IsGenericType && !type.ContainsGenericParameters)
				{
					Type genericTypeDefinition = type.GetGenericTypeDefinition();
					if (genericTypeDefinition == typeof(Nullable<>))
					{
						type = type.GetGenericArguments()[0];
					}
				}
				if (BdcDataSourceView.IsComplexType(type))
				{
					type = typeof(string);
				}
				dataTable.Columns.Add(field.Name, type);
			}
			for (int i = 0; i < numberOfRows; i++)
			{
				DataRow dataRow = dataTable.NewRow();
				foreach (object obj in dataTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					switch (Type.GetTypeCode(dataColumn.DataType))
					{
					case TypeCode.Boolean:
						dataRow[dataColumn] = i % 2 == 0;
						continue;
					case TypeCode.SByte:
					case TypeCode.Byte:
					case TypeCode.Int16:
					case TypeCode.UInt16:
					case TypeCode.Int32:
					case TypeCode.UInt32:
					case TypeCode.Int64:
					case TypeCode.UInt64:
						dataRow[dataColumn] = i % 128;
						continue;
					case TypeCode.Single:
					case TypeCode.Double:
						dataRow[dataColumn] = 1.2345 * (double)i;
						continue;
					case TypeCode.Decimal:
						dataRow[dataColumn] = 1.01m * i;
						continue;
					case TypeCode.DateTime:
						dataRow[dataColumn] = DateTime.Now;
						continue;
					case TypeCode.String:
					{
						IField field2 = null;
						string text = dataColumn.ColumnName;
						foreach (IField field3 in bdcView.Fields)
						{
							if (string.Equals(field3.Name, dataColumn.ColumnName, StringComparison.Ordinal))
							{
								field2 = field3;
								break;
							}
						}
						if (field2 != null)
						{
							text = BdcClientUtil.GetLocalizedName(field2);
						}
						dataRow[dataColumn] = text + " " + i.ToString(CultureInfo.CurrentUICulture);
						continue;
					}
					}
					if (dataColumn.DataType == typeof(Guid))
					{
						dataRow[dataColumn] = Guid.NewGuid();
					}
					else
					{
						dataRow[dataColumn] = DBNull.Value;
					}
				}
				dataTable.Rows.Add(dataRow);
			}
			return new DataView(dataTable);
		}

		// Token: 0x06016A95 RID: 92821 RVA: 0x008A7E30 File Offset: 0x008A6030
		private IEntityInstance FindOne(IEntity entity, object[] userValues)
		{
			string text = this.SpecificFinderName;
			if (string.IsNullOrEmpty(text))
			{
				text = BdcClientUtil.GetDefaultMethod(entity, MethodInstanceType.SpecificFinder).Name;
			}
			return BdcClientUtil.FindEntity(entity, text, userValues, this.LobSystem);
		}

		// Token: 0x06016A96 RID: 92822 RVA: 0x008A7E68 File Offset: 0x008A6068
		private IEnumerable GetItem(IEntity entity)
		{
			IEnumerable enumerable = null;
			if (this.ShowSampleData && ((this.ParentEntityInstances.Count == 0 && this.ItemIDs == null) || this.HasComplexFieldsWithoutRenderers(entity)))
			{
				enumerable = this.GetSampleData(entity, 1);
			}
			else
			{
				IEntityInstance entityInstance;
				if (this.ParentEntityInstances.Count == 1)
				{
					entityInstance = this.parentEntityInstances[0];
				}
				else
				{
					entityInstance = this.FindOne(entity, this.ItemIDs);
				}
				if (entityInstance != null)
				{
					if (!string.IsNullOrEmpty(this.SpecificFinderName) && entityInstance.ViewDefinition.Name != this.SpecificFinderName)
					{
						entityInstance = entityInstance.SwitchView(this.SpecificFinderName);
					}
					DataTable entityAsFormattedDataTable = entityInstance.EntityAsFormattedDataTable;
					ULS.SendTraceTag(2002937709U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "BDCDataSourceView::GetItem returning a table with rowcount = " + entityAsFormattedDataTable.Rows.Count);
					enumerable = new DataView(entityAsFormattedDataTable);
				}
			}
			return enumerable;
		}

		// Token: 0x06016A97 RID: 92823 RVA: 0x008A7F48 File Offset: 0x008A6148
		private IEnumerable GetAssociationList(IEntity entity)
		{
			IEnumerable enumerable = null;
			IAssociation association = null;
			if (string.IsNullOrEmpty(this.AssociationName))
			{
				association = BdcClientUtil.GetDefaultAssociation(entity);
			}
			else
			{
				association = entity.GetDestinationAssociations()[this.AssociationName];
			}
			if (this.ShowSampleData)
			{
				return this.GetSampleData(entity, 20);
			}
			if (this.ParentEntityInstances.Count == 0)
			{
				INamedEntityDictionary namedEntityDictionary = this.LobSystem.GetEntities()[this.EntityNamespace];
				IOrderedDictionary values = this.SourceEntityParameters.GetValues(this.httpContext, this.associatedDataSource);
				foreach (object obj in values)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					string[] array = new string[] { dictionaryEntry.Value.ToString() };
					IEntityInstance entityInstance = this.FindOne(namedEntityDictionary[dictionaryEntry.Key.ToString()], array);
					this.ParentEntityInstances.Add(entityInstance);
				}
			}
			IFilterCollection filters = association.GetFilters();
			this.SetFilters(filters);
			IEntityInstanceEnumerator entityInstanceEnumerator = null;
			try
			{
				entityInstanceEnumerator = entity.FindAssociated(this.parentEntityInstances, association, filters, this.LobSystem);
				enumerable = this.GetDataView(entityInstanceEnumerator);
			}
			finally
			{
				if (entityInstanceEnumerator != null)
				{
					entityInstanceEnumerator.Close();
				}
			}
			return enumerable;
		}

		// Token: 0x06016A98 RID: 92824 RVA: 0x008A80B0 File Offset: 0x008A62B0
		private IEnumerable GetDataView(IEntityInstanceEnumerator entityInstanceDataReader)
		{
			DataTable dataTable = null;
			DataView dataView = null;
			if (entityInstanceDataReader != null)
			{
				EntityDataTableAdapter entityDataTableAdapter = new EntityDataTableAdapter(entityInstanceDataReader, true);
				dataTable = entityDataTableAdapter.EntitiesAsDataTable;
				SPContext spcontext = SPContext.Current;
				if (spcontext != null)
				{
					SPWeb web = spcontext.Web;
					if (web != null)
					{
						CultureInfo cultureInfo = null;
						SPRegionalSettings regionalSettings = web.RegionalSettings;
						if (regionalSettings != null)
						{
							try
							{
								cultureInfo = CultureInfo.GetCultureInfo((int)regionalSettings.CollationLCID);
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1664514409U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Invalid SPWeb culture settings. Error was: {0}", new object[] { ex.ToString() });
							}
						}
						if (cultureInfo == null)
						{
							cultureInfo = web.Locale;
						}
						if (cultureInfo != null)
						{
							dataTable.Locale = cultureInfo;
						}
					}
				}
				dataView = new DataView(dataTable);
				dataView.RowFilter = this.GetFilterExpression(dataView.Table);
				if (string.IsNullOrEmpty(this.Sort))
				{
					goto IL_011E;
				}
				try
				{
					dataView.Sort = this.Sort;
					goto IL_011E;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(2002937720U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "Invalid sorting expression '{0}'. Error was: {1}", new object[]
					{
						this.Sort,
						ex2.ToString()
					});
					goto IL_011E;
				}
			}
			dataView = new DataView(new DataTable
			{
				Locale = CultureInfo.InvariantCulture
			});
			IL_011E:
			ULS.SendTraceTag(2002937721U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "BDCDataSourceView::GetDataView returning a table with rowcount = " + dataView.Table.Rows.Count);
			this.returnedAnyData = dataView.Table.Rows.Count > 0;
			return dataView;
		}

		// Token: 0x06016A99 RID: 92825 RVA: 0x008A8244 File Offset: 0x008A6444
		private void LogInvalidFilterValue(Exception ex, DataColumn column, string filterValue)
		{
			ULS.SendTraceTag(2002937957U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Concat(new string[]
			{
				"Unable to convert filter value '",
				filterValue,
				"' to type ",
				column.DataType.FullName,
				" for the '",
				column.ColumnName,
				"' field of the '",
				this.EntityName,
				"' entity.",
				(ex == null) ? "" : (" Exception was: " + ex.ToString())
			}));
		}

		// Token: 0x06016A9A RID: 92826 RVA: 0x008A82DC File Offset: 0x008A64DC
		private IView GetBdcView(IEntity entity)
		{
			IView view;
			switch (this.Mode)
			{
			case BdcDataSourceMode.List:
				if (string.IsNullOrEmpty(this.FinderName))
				{
					IMethodInstance defaultMethod = BdcClientUtil.GetDefaultMethod(entity, MethodInstanceType.Finder);
					view = entity.GetFinderView(defaultMethod.Name);
				}
				else
				{
					view = entity.GetFinderView(this.FinderName);
				}
				break;
			case BdcDataSourceMode.Item:
				if (string.IsNullOrEmpty(this.SpecificFinderName))
				{
					view = entity.GetDefaultSpecificFinderView();
				}
				else
				{
					view = entity.GetSpecificFinderView(this.SpecificFinderName);
				}
				break;
			case BdcDataSourceMode.AssociationList:
			{
				IAssociation association;
				if (string.IsNullOrEmpty(this.AssociationName))
				{
					association = BdcClientUtil.GetDefaultAssociation(entity);
				}
				else
				{
					INamedAssociationDictionary destinationAssociations = entity.GetDestinationAssociations();
					association = destinationAssociations[this.AssociationName];
				}
				view = entity.GetAssociationView(association);
				break;
			}
			default:
				throw new InvalidOperationException("Unknown data mode: " + this.Mode);
			}
			return view;
		}

		// Token: 0x06016A9B RID: 92827 RVA: 0x008A83B8 File Offset: 0x008A65B8
		private bool HasComplexFieldsWithoutRenderers(IEntity entity)
		{
			foreach (IField field in this.GetBdcView(entity).Fields)
			{
				if (BdcDataSourceView.IsComplexType(BdcDataSourceView.GetFieldType(field)) && !BdcClientUtil.HasRenderer(field))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06016A9C RID: 92828 RVA: 0x008A8420 File Offset: 0x008A6620
		private static Type GetFieldType(IField field)
		{
			return field.TypeDescriptor.GetParameter().TypeReflector.GetDotNetType(field.TypeDescriptor);
		}

		// Token: 0x06016A9D RID: 92829 RVA: 0x008A8440 File Offset: 0x008A6640
		private static bool IsComplexType(Type type)
		{
			TypeCode typeCode = Type.GetTypeCode(type);
			if (typeCode == TypeCode.Object)
			{
				return type != typeof(Guid) && type != typeof(byte[]);
			}
			return typeCode == TypeCode.Empty;
		}

		// Token: 0x17006CA0 RID: 27808
		// (get) Token: 0x06016A9E RID: 92830 RVA: 0x008A8481 File Offset: 0x008A6681
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this.IsTrackingViewState;
			}
		}

		// Token: 0x06016A9F RID: 92831 RVA: 0x008A8489 File Offset: 0x008A6689
		void IStateManager.LoadViewState(object savedState)
		{
			this.LoadViewState(savedState);
		}

		// Token: 0x06016AA0 RID: 92832 RVA: 0x008A8492 File Offset: 0x008A6692
		object IStateManager.SaveViewState()
		{
			return this.SaveViewState();
		}

		// Token: 0x06016AA1 RID: 92833 RVA: 0x008A849A File Offset: 0x008A669A
		void IStateManager.TrackViewState()
		{
			this.TrackViewState();
		}

		// Token: 0x06016AA2 RID: 92834 RVA: 0x008A84A4 File Offset: 0x008A66A4
		private string GetFilterExpression(DataTable table)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this.FilterParameters)
			{
				Parameter parameter = (Parameter)obj;
				DataColumn dataColumn = table.Columns[parameter.Name];
				if (dataColumn != null)
				{
					BusinessDataParameter businessDataParameter = parameter as BusinessDataParameter;
					FilterOperator filterOperator = ((businessDataParameter == null) ? FilterOperator.Equals : businessDataParameter.Operator);
					if (stringBuilder.Length != 0)
					{
						stringBuilder.Append(" AND ");
					}
					string text = BdcDataSourceView.EscapeFilterColumnName(parameter.Name);
					string text2 = parameter.DefaultValue;
					DateTime dateTime;
					if (text2 == null)
					{
						switch (filterOperator)
						{
						case FilterOperator.Equals:
						case FilterOperator.LessEq:
							stringBuilder.Append(text).Append(" IS NULL");
							break;
						case FilterOperator.NotEquals:
						case FilterOperator.Greater:
							stringBuilder.Append(text).Append(" IS NOT NULL");
							break;
						case FilterOperator.Less:
							return "0=1";
						}
					}
					else if ((filterOperator == FilterOperator.Equals || filterOperator == FilterOperator.NotEquals) && dataColumn.DataType == typeof(DateTime) && DateTime.TryParse(text2, DateTimeFormatInfo.CurrentInfo, DateTimeStyles.None, out dateTime))
					{
						TimeSpan timeOfDay = dateTime.TimeOfDay;
						DateTime dateTime2;
						if (timeOfDay.Seconds != 0 || timeOfDay.Milliseconds != 0)
						{
							dateTime2 = dateTime.AddSeconds(1.0);
						}
						else if (timeOfDay.Ticks != 0L)
						{
							dateTime2 = dateTime.AddMinutes(1.0);
						}
						else
						{
							dateTime2 = dateTime.AddDays(1.0);
						}
						if (filterOperator == FilterOperator.Equals)
						{
							stringBuilder.Append(text).Append(">='").Append(FilterConversions.DateToString(dateTime))
								.Append("' AND ")
								.Append(text)
								.Append("<'")
								.Append(FilterConversions.DateToString(dateTime2))
								.Append('\'');
						}
						else
						{
							stringBuilder.Append('(').Append(text).Append("<'")
								.Append(FilterConversions.DateToString(dateTime))
								.Append("' OR ")
								.Append(text)
								.Append(">='")
								.Append(FilterConversions.DateToString(dateTime2))
								.Append("')");
						}
					}
					else
					{
						if (filterOperator == FilterOperator.Contains || filterOperator == FilterOperator.EndsWith || filterOperator == FilterOperator.StartsWith)
						{
							if (dataColumn.DataType != typeof(string))
							{
								continue;
							}
						}
						try
						{
							switch (Type.GetTypeCode(dataColumn.DataType))
							{
							case TypeCode.Object:
								if (dataColumn.DataType == typeof(Guid))
								{
									text2 = "'" + new Guid(text2).ToString("D") + "'";
									goto IL_0420;
								}
								break;
							case TypeCode.Boolean:
								text2 = (Convert.ToBoolean(text2, CultureInfo.CurrentCulture) ? "0" : "1");
								goto IL_0420;
							case TypeCode.Char:
								if (text2.Length == 1)
								{
									text2 = ((int)text2[0]).ToString(CultureInfo.InvariantCulture);
									goto IL_0420;
								}
								this.LogInvalidFilterValue(null, dataColumn, text2);
								return "0=1";
							case TypeCode.SByte:
							case TypeCode.Byte:
							case TypeCode.Int16:
							case TypeCode.UInt16:
							case TypeCode.Int32:
							case TypeCode.UInt32:
							case TypeCode.Int64:
							case TypeCode.UInt64:
							case TypeCode.Single:
							case TypeCode.Double:
							case TypeCode.Decimal:
							{
								object obj2 = Convert.ChangeType(text2, dataColumn.DataType, CultureInfo.CurrentCulture);
								text2 = Convert.ToString(obj2, CultureInfo.InvariantCulture);
								goto IL_0420;
							}
							case TypeCode.DateTime:
							{
								DateTime dateTime3 = Convert.ToDateTime(text2, CultureInfo.CurrentCulture);
								text2 = "'" + FilterConversions.DateToString(dateTime3) + "'";
								goto IL_0420;
							}
							case TypeCode.String:
								text2 = BdcDataSourceView.EscapeFilterExpressionLiteral(text2);
								if (filterOperator == FilterOperator.Contains)
								{
									text2 = "%" + text2 + "%";
								}
								else if (filterOperator == FilterOperator.StartsWith)
								{
									text2 += "%";
								}
								else if (filterOperator == FilterOperator.EndsWith)
								{
									text2 = "%" + text2;
								}
								text2 = "'" + text2 + "'";
								goto IL_0420;
							}
							continue;
							IL_0420:;
						}
						catch (InvalidCastException ex)
						{
							this.LogInvalidFilterValue(ex, dataColumn, text2);
							return "0=1";
						}
						catch (FormatException ex2)
						{
							this.LogInvalidFilterValue(ex2, dataColumn, text2);
							return "0=1";
						}
						catch (OverflowException ex3)
						{
							this.LogInvalidFilterValue(ex3, dataColumn, text2);
							return "0=1";
						}
						stringBuilder.Append(text).Append(BdcDataSourceView.FilterOperatorString(filterOperator)).Append(text2);
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06016AA3 RID: 92835 RVA: 0x008A89C4 File Offset: 0x008A6BC4
		private static string EscapeFilterColumnName(string str)
		{
			return "[" + str.Replace("]", "\\]") + "]";
		}

		// Token: 0x06016AA4 RID: 92836 RVA: 0x008A89E8 File Offset: 0x008A6BE8
		private static string EscapeFilterExpressionLiteral(string str)
		{
			StringBuilder stringBuilder = new StringBuilder(str.Length);
			foreach (char c in str)
			{
				if (c == '\'' || c == '%' || c == '*' || c == '[' || c == ']')
				{
					stringBuilder.Append('[').Append(c).Append(']');
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06016AA5 RID: 92837 RVA: 0x008A8A5C File Offset: 0x008A6C5C
		private static string FilterOperatorString(FilterOperator op)
		{
			switch (op)
			{
			case FilterOperator.Equals:
				return "=";
			case FilterOperator.StartsWith:
			case FilterOperator.Contains:
			case FilterOperator.EndsWith:
				return " LIKE ";
			case FilterOperator.NotEquals:
				return "<>";
			case FilterOperator.Less:
				return "<";
			case FilterOperator.LessEq:
				return "<=";
			case FilterOperator.Greater:
				return ">";
			case FilterOperator.GreaterEq:
				return ">=";
			default:
				throw new ArgumentException("No such filter operator: " + op);
			}
		}

		// Token: 0x0400E7EB RID: 59371
		private const int MaxSampleRows = 20;

		// Token: 0x0400E7EC RID: 59372
		private const string BDFilterNameParameter = "BDFilterName";

		// Token: 0x0400E7ED RID: 59373
		private const string BDFilterValueParameter = "BDFilterValue";

		// Token: 0x0400E7EE RID: 59374
		private BdcDataSource associatedDataSource;

		// Token: 0x0400E7EF RID: 59375
		private HttpContext httpContext;

		// Token: 0x0400E7F0 RID: 59376
		private bool trackingViewState;

		// Token: 0x0400E7F1 RID: 59377
		private ParameterCollection selectParameters;

		// Token: 0x0400E7F2 RID: 59378
		private ParameterCollection filterParameters;

		// Token: 0x0400E7F3 RID: 59379
		private ParameterCollection sourceEntityParameters;

		// Token: 0x0400E7F4 RID: 59380
		private string sortExpression;

		// Token: 0x0400E7F5 RID: 59381
		private StateBag stateBag;

		// Token: 0x0400E7F6 RID: 59382
		private ILobSystemInstance associatedLobSystemInstance;

		// Token: 0x0400E7F7 RID: 59383
		private bool enabled;

		// Token: 0x0400E7F8 RID: 59384
		private bool showSampleData;

		// Token: 0x0400E7F9 RID: 59385
		private bool returnedAnyData;

		// Token: 0x0400E7FA RID: 59386
		private Microsoft.BusinessData.Runtime.EntityInstanceCollection parentEntityInstances;

		// Token: 0x0400E7FB RID: 59387
		private string selectCommand;

		// Token: 0x0400E7FC RID: 59388
		private string insertCommand;

		// Token: 0x0400E7FD RID: 59389
		private string updateCommand;

		// Token: 0x0400E7FE RID: 59390
		private string deleteCommand;

		// Token: 0x0400E7FF RID: 59391
		private SPList _list;
	}
}
