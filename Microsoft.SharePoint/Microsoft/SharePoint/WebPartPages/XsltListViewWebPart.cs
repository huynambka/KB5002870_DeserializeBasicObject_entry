using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Meetings;
using Microsoft.SharePoint.PageInstrumentation;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebControls.SharePointJsApiUtils.SPGantt;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002FE7 RID: 12263
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class XsltListViewWebPart : BaseXsltListWebPart, IWebPartTable, ISupportIndexing, IWebPartToolPaneCustomProperties
	{
		// Token: 0x0601DAC2 RID: 121538 RVA: 0x00A3BD94 File Offset: 0x00A39F94
		public XsltListViewWebPart()
		{
			this.defaultXSLName = "main.xsl";
			this._asyncDataFetch = true;
		}

		// Token: 0x0601DAC3 RID: 121539 RVA: 0x00A3BDEE File Offset: 0x00A39FEE
		internal static XsltListViewWebPart GetDefaultControl()
		{
			if (XsltListViewWebPart.s_default == null)
			{
				XsltListViewWebPart.s_default = Activator.CreateInstance(typeof(XsltListViewWebPart)) as XsltListViewWebPart;
			}
			return XsltListViewWebPart.s_default;
		}

		// Token: 0x0601DAC4 RID: 121540 RVA: 0x00A3BE18 File Offset: 0x00A3A018
		bool ISupportIndexing.IsSafeForIndexing()
		{
			return this.SPList != null && !this.SPList.HasUniqueScopes && SPContext.Current != null && SPContext.Current.ContextPageInfo != null && SPContext.Current.ContextPageInfo.DocScopeId.Equals(this.SPList.SecurableObjectImpl.ScopeId) && this.SPList.ReadSecurity == 1;
		}

		// Token: 0x1700987D RID: 39037
		// (get) Token: 0x0601DAC5 RID: 121541 RVA: 0x00A3BE8B File Offset: 0x00A3A08B
		PropertyDescriptorCollection IWebPartTable.Schema
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this._tableSchema == null && this.DataTable != null)
				{
					this._tableSchema = base.GetSchema(this.DataTable.DefaultView[0]);
				}
				return this._tableSchema;
			}
		}

		// Token: 0x1700987E RID: 39038
		// (get) Token: 0x0601DAC6 RID: 121542 RVA: 0x00A3BEC0 File Offset: 0x00A3A0C0
		private CSRViewSelectorMenuPivotControl ViewSelectorPivot
		{
			get
			{
				if (this.m_viewSelectorPivot == null)
				{
					this.m_viewSelectorPivot = new CSRViewSelectorMenuPivotControl();
					this.m_viewSelectorPivot.List = this.SPList;
				}
				return this.m_viewSelectorPivot;
			}
		}

		// Token: 0x0601DAC7 RID: 121543 RVA: 0x00A3BEEC File Offset: 0x00A3A0EC
		[SPConnectionProvider("XlvTableConnectionPointDisplayName", "TableProvider", typeof(XlvProviderConnectionPoint), AllowsMultipleConnections = true)]
		public IWebPartTable ConnectionInterface()
		{
			return this;
		}

		// Token: 0x1700987F RID: 39039
		// (get) Token: 0x0601DAC8 RID: 121544 RVA: 0x00A3BEF0 File Offset: 0x00A3A0F0
		// (set) Token: 0x0601DAC9 RID: 121545 RVA: 0x00A3BF49 File Offset: 0x00A3A149
		[Personalizable(PersonalizationScope.Shared, true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public bool DisableViewSelectorMenu
		{
			get
			{
				if (this.disableViewSelectorMenu != null)
				{
					return this.disableViewSelectorMenu.Value;
				}
				if (this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.Survey)
				{
					return true;
				}
				if (this.HideOneDriveViewSelector)
				{
					return true;
				}
				this._showControlDivDefault = true;
				return !this.ShowControlDiv;
			}
			set
			{
				this.disableViewSelectorMenu = new bool?(value);
			}
		}

		// Token: 0x17009880 RID: 39040
		// (get) Token: 0x0601DACA RID: 121546 RVA: 0x00A3BF57 File Offset: 0x00A3A157
		// (set) Token: 0x0601DACB RID: 121547 RVA: 0x00A3BF5F File Offset: 0x00A3A15F
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.User)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Browsable(false)]
		public bool ShowTimelineIfAvailable
		{
			get
			{
				return this._showOnTimelineIfAvailable;
			}
			set
			{
				this._showOnTimelineIfAvailable = value;
			}
		}

		// Token: 0x0601DACC RID: 121548 RVA: 0x00A3BF68 File Offset: 0x00A3A168
		public string GetTimelineViewName()
		{
			if (string.IsNullOrEmpty(this._timelineViewName))
			{
				this._timelineViewName = TimelineControl.GetTimelineViewName(this.SPList);
			}
			return this._timelineViewName;
		}

		// Token: 0x0601DACD RID: 121549 RVA: 0x00A3BF8E File Offset: 0x00A3A18E
		public void SaveTimelineViewName(string value)
		{
			if (this.GetTimelineViewName() != value)
			{
				TimelineControl.SaveTimelineViewName(this.SPList, value);
				this._timelineViewName = value;
			}
		}

		// Token: 0x17009881 RID: 39041
		// (get) Token: 0x0601DACE RID: 121550 RVA: 0x00A3BFB4 File Offset: 0x00A3A1B4
		private bool HideOneDriveViewSelector
		{
			get
			{
				return this.SPList != null && SPContext.Current != null && SPContext.Current.ListId == this.SPList.ID && this.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MoveSearchToLeftNav) && this.view != null && this.view.Views.Count <= 1;
			}
		}

		// Token: 0x17009882 RID: 39042
		// (get) Token: 0x0601DACF RID: 121551 RVA: 0x00A3C030 File Offset: 0x00A3A230
		private bool HideOneDriveInplaceSearch
		{
			get
			{
				return this.SPList != null && SPContext.Current != null && SPContext.Current.ListId == this.SPList.ID && this.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MoveSearchToLeftNav) && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShowOneDriveInplaceSearch);
			}
		}

		// Token: 0x17009883 RID: 39043
		// (get) Token: 0x0601DAD0 RID: 121552 RVA: 0x00A3C09C File Offset: 0x00A3A29C
		private bool ShowControlDiv
		{
			get
			{
				if (this.SPList == null || SPContext.Current == null || SPContext.Current.ListId == Guid.Empty)
				{
					return !this._bDefaultControl || (!SPRequestModule.IsCsomRestRequest(HttpContext.Current) && HttpContext.Current != null) || this._showControlDivDefault;
				}
				return (SPContext.Current.ListId == this.SPList.ID || this.m_hasEffectiveList) && (!this._bDefaultControl || !this._bInsideWikiPage) && this.SPList.BaseTemplate != SPListTemplateType.Survey && (this.SPList.BaseTemplate != SPListTemplateType.WebPageLibrary || base.WebPartManager == null || base.WebPartManager.Page == null || !(base.WebPartManager.Page is WikiEditPage));
			}
		}

		// Token: 0x17009884 RID: 39044
		// (get) Token: 0x0601DAD1 RID: 121553 RVA: 0x00A3C174 File Offset: 0x00A3A374
		// (set) Token: 0x0601DAD2 RID: 121554 RVA: 0x00A3C1CB File Offset: 0x00A3A3CB
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Personalizable(PersonalizationScope.Shared, true)]
		public bool DisableSaveAsNewViewButton
		{
			get
			{
				if (this.SPList != null && this.SPList.HasExternalDataSource)
				{
					return true;
				}
				if (this.HideOneDriveViewSelector)
				{
					return true;
				}
				if (this.disableSaveAsNewViewButton != null)
				{
					return this.disableSaveAsNewViewButton.Value;
				}
				this._showControlDivDefault = true;
				return !this.ShowControlDiv;
			}
			set
			{
				this.disableSaveAsNewViewButton = new bool?(value);
			}
		}

		// Token: 0x17009885 RID: 39045
		// (get) Token: 0x0601DAD3 RID: 121555 RVA: 0x00A3C1D9 File Offset: 0x00A3A3D9
		// (set) Token: 0x0601DAD4 RID: 121556 RVA: 0x00A3C1E0 File Offset: 0x00A3A3E0
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public new string ViewFlag
		{
			get
			{
				return string.Empty;
			}
			set
			{
			}
		}

		// Token: 0x17009886 RID: 39046
		// (get) Token: 0x0601DAD5 RID: 121557 RVA: 0x00A3C1E2 File Offset: 0x00A3A3E2
		// (set) Token: 0x0601DAD6 RID: 121558 RVA: 0x00A3C1EA File Offset: 0x00A3A3EA
		public bool ViewSelectorFetchAsync { get; set; }

		// Token: 0x17009887 RID: 39047
		// (get) Token: 0x0601DAD7 RID: 121559 RVA: 0x00A3C1F4 File Offset: 0x00A3A3F4
		internal bool UseFullPivotViewSelector
		{
			get
			{
				return !this.ViewSelectorFetchAsync && this.Page != null && this.Page is WebPartPage && SPContext.Current != null && this.SPList != null && SPContext.Current.ListId == this.SPList.ID;
			}
		}

		// Token: 0x17009888 RID: 39048
		// (get) Token: 0x0601DAD8 RID: 121560 RVA: 0x00A3C24C File Offset: 0x00A3A44C
		// (set) Token: 0x0601DAD9 RID: 121561 RVA: 0x00A3C2B7 File Offset: 0x00A3A4B7
		[Personalizable(PersonalizationScope.Shared, false)]
		[PersistenceMode(PersistenceMode.Attribute)]
		public bool InplaceSearchEnabled
		{
			get
			{
				if (this.SPList != null && this.SPList.Hidden)
				{
					return false;
				}
				if (this.SPList != null && this.SPList.HasExternalDataSource)
				{
					return false;
				}
				if (this.HideOneDriveInplaceSearch)
				{
					return false;
				}
				if (this.inplaceSearchEnabled != null)
				{
					return this.inplaceSearchEnabled.Value;
				}
				this._showControlDivDefault = false;
				return this.ShowControlDiv;
			}
			set
			{
				this.inplaceSearchEnabled = new bool?(value);
			}
		}

		// Token: 0x17009889 RID: 39049
		// (get) Token: 0x0601DADA RID: 121562 RVA: 0x00A3C2C5 File Offset: 0x00A3A4C5
		// (set) Token: 0x0601DADB RID: 121563 RVA: 0x00A3C2CD File Offset: 0x00A3A4CD
		[Personalizable(PersonalizationScope.Shared, true)]
		[PersistenceMode(PersistenceMode.Attribute)]
		public bool ServerRender { get; set; }

		// Token: 0x0601DADC RID: 121564 RVA: 0x00A3C2D8 File Offset: 0x00A3A4D8
		List<SPEditorPartProperty> IWebPartToolPaneCustomProperties.GetToolPaneCustomProperties(bool excludeSharedProperties)
		{
			CustomWebpartPropertyHelper customWebpartPropertyHelper = new CustomWebpartPropertyHelper(this, XsltListViewWebPart.customXlvProps, this.ClientRender);
			return customWebpartPropertyHelper.GetToolPaneCustomProperties(excludeSharedProperties);
		}

		// Token: 0x1700988A RID: 39050
		// (get) Token: 0x0601DADE RID: 121566 RVA: 0x00A3C307 File Offset: 0x00A3A507
		// (set) Token: 0x0601DADD RID: 121565 RVA: 0x00A3C2FE File Offset: 0x00A3A4FE
		internal uint RealRowLimit { get; set; }

		// Token: 0x1700988B RID: 39051
		// (get) Token: 0x0601DADF RID: 121567 RVA: 0x00A3C30F File Offset: 0x00A3A50F
		// (set) Token: 0x0601DAE0 RID: 121568 RVA: 0x00A3C317 File Offset: 0x00A3A517
		internal bool RenderDataFromDataSource { get; set; }

		// Token: 0x1700988C RID: 39052
		// (get) Token: 0x0601DAE1 RID: 121569 RVA: 0x00A3C320 File Offset: 0x00A3A520
		internal bool ShouldRenderAsParentHierarchy
		{
			get
			{
				if (this._shouldRenderAsParentHierarchy == null)
				{
					if (!this.ClientRender || this.DoesViewDoGrouping() || (long)this.SPList.ItemCount >= (long)((ulong)base.Web.Site.WebApplication.LargeListThrottleSettings.MaximumResultSet))
					{
						this._shouldRenderAsParentHierarchy = new bool?(false);
					}
					else
					{
						SPDataSource spdataSource = this.GetDataSource() as SPDataSource;
						SPDataSourceView spdataSourceView = ((spdataSource != null) ? spdataSource.GetView() : null);
						if (spdataSourceView != null && spdataSourceView.SelectParametersDictionary.ContainsKey(SPInlineSearch.SearchIDsParameter))
						{
							this._shouldRenderAsParentHierarchy = new bool?(false);
						}
						else
						{
							if (this._hierarchyFields == null)
							{
								this._hierarchyFields = HierarchyIntrinsicFields.GetIntrinsicFieldsFromView(this.view);
							}
							this._shouldRenderAsParentHierarchy = new bool?(!string.IsNullOrEmpty(this._hierarchyFields.ParentID) && !string.IsNullOrEmpty(this._hierarchyFields.Order));
						}
					}
				}
				return this._shouldRenderAsParentHierarchy.Value;
			}
		}

		// Token: 0x0601DAE2 RID: 121570 RVA: 0x00A3C41A File Offset: 0x00A3A61A
		internal void OverrideShouldRenderAsParentHierarchy(bool val)
		{
			this._shouldRenderAsParentHierarchy = new bool?(val);
		}

		// Token: 0x1700988D RID: 39053
		// (get) Token: 0x0601DAE3 RID: 121571 RVA: 0x00A3C428 File Offset: 0x00A3A628
		// (set) Token: 0x0601DAE4 RID: 121572 RVA: 0x00A3C55D File Offset: 0x00A3A75D
		public bool ClientRender
		{
			get
			{
				if (this._bClientRender == null)
				{
					if (this.ServerRender || this.ecbmode || this.renderForRenderListData || !this.IsGhosted || base.Web == null || base.Web.UIVersion < 15 || this.SPList == null || this.view == null || (this.view != null && !string.IsNullOrEmpty(this.view.InlineEdit)) || (this.SPList != null && this.SPList.HasExternalDataSource && this.view != null && !SPExternalList.IsClientRenderingSupported(this.view, this.ListViewXmlDom)) || (!base.DesignMode && this.Context != null && this.Context.Request != null && SPUtility.IsSearchCrawlerRequest(this.Context.Request)))
					{
						this._bClientRender = new bool?(false);
					}
					else if (this.RenderDataFromDataSource || this.IsClientRenderEnabledForView())
					{
						this._bClientRender = new bool?(true);
					}
					else
					{
						this._bClientRender = new bool?(false);
					}
				}
				return this._bClientRender.Value;
			}
			set
			{
			}
		}

		// Token: 0x0601DAE5 RID: 121573 RVA: 0x00A3C560 File Offset: 0x00A3A760
		private bool DoesViewDoGrouping()
		{
			if (this._viewGrouped == null)
			{
				this._viewGrouped = new bool?(false);
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<Query>" + this.view.Query + "</Query>")))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					while (xmlTextReader.Read())
					{
						if (xmlTextReader.LocalName.Equals("GroupBy", StringComparison.OrdinalIgnoreCase))
						{
							this._viewGrouped = new bool?(true);
							break;
						}
					}
				}
			}
			return this._viewGrouped.Value;
		}

		// Token: 0x0601DAE6 RID: 121574 RVA: 0x00A3C604 File Offset: 0x00A3A804
		private bool IsClientRenderEnabledForView()
		{
			bool flag = false;
			if (!string.IsNullOrEmpty(base.JSLink) || (this.view != null && !string.IsNullOrEmpty(this.view.JSLink) && (this.view.BaseViewID != "0" || this.view.JSLink != "clienttemplates.js") && string.IsNullOrEmpty(this.view.StyleID)))
			{
				flag = true;
			}
			else if (this.view != null && string.Equals(this.view.StyleID, "6"))
			{
				flag = true;
			}
			if (this.view != null && this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.Events && this.view.RecurrenceRowset)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0601DAE7 RID: 121575 RVA: 0x00A3C6CE File Offset: 0x00A3A8CE
		public void ResetClientRender()
		{
			this._bClientRender = null;
		}

		// Token: 0x0601DAE8 RID: 121576 RVA: 0x00A3C6DC File Offset: 0x00A3A8DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IWebPartTable.GetTableData(TableCallback callback)
		{
			callback((this.DataTable != null) ? this.DataTable.DefaultView : null);
		}

		// Token: 0x1700988E RID: 39054
		// (get) Token: 0x0601DAE9 RID: 121577 RVA: 0x00A3C6FC File Offset: 0x00A3A8FC
		private DataTable DataTable
		{
			get
			{
				if (this._dataTable == null)
				{
					this.EnsureList();
					if (this.SPList != null && base.Web != null)
					{
						SPQuery spquery = new SPQuery();
						spquery.IncludeMandatoryColumns = false;
						string originalString = SPAlternateUrl.ContextUri.OriginalString;
						IDictionaryEnumerator enumerator = base.ParameterValues.Collection.GetEnumerator();
						while (enumerator.MoveNext())
						{
							base.Web.Request.SetVar(originalString, (string)enumerator.Key, (string)enumerator.Value);
						}
						if (!string.IsNullOrEmpty(base.RootFolder))
						{
							base.Web.Request.SetVar(originalString, "RootFolder", base.RootFolder);
						}
						this.ResolveQueryStringsToParameterValues();
						int num = 1;
						foreach (string text in base.FilterOperations.Keys)
						{
							base.Web.Request.SetVar(originalString, "FilterField" + Convert.ToInt32(num), text);
							base.Web.Request.SetVar(originalString, "FilterValue" + Convert.ToInt32(num), base.FilterOperations[text].FilterValue);
							num++;
						}
						spquery.ViewXml = this.ListViewXmlDom.OuterXml;
						SPListItemCollection items = this.SPList.GetItems(spquery, null);
						this._dataTable = items.GetDataTable();
						if (this._dataTable == null && this.ListViewXmlDom != null)
						{
							XmlNodeList xmlNodeList = this.ListViewXmlDom.SelectNodes("ViewFields/FieldRef");
							this._dataTable = new DataTable(this.SPList.Title);
							this._dataTable.Locale = CultureInfo.CurrentCulture;
							foreach (object obj in xmlNodeList)
							{
								XmlNode xmlNode = (XmlNode)obj;
								string value = xmlNode.Attributes["Name"].Value;
								SPField fieldByInternalName = this.SPList.Fields.GetFieldByInternalName(value, false);
								if (fieldByInternalName != null)
								{
									this._dataTable.Columns.Add(fieldByInternalName.InternalName, Type.GetType(items.ComputeFieldTypeString(fieldByInternalName, false, false, false)));
								}
							}
						}
					}
				}
				return this._dataTable;
			}
		}

		// Token: 0x1700988F RID: 39055
		// (get) Token: 0x0601DAEA RID: 121578 RVA: 0x00A3C988 File Offset: 0x00A3AB88
		// (set) Token: 0x0601DAEB RID: 121579 RVA: 0x00A3C9B1 File Offset: 0x00A3ABB1
		[DefaultValue(true)]
		[Resources("DataFormWebPartAsyncDataFetch", "DataFormWebPartAJAXOptions", "DataFormWebPartAsyncDataFetchDescription")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(true)]
		public override bool InitialAsyncDataFetch
		{
			get
			{
				return this._bDefaultControl || (this.SPList != null && this.SPList.HasExternalDataSource && base.InitialAsyncDataFetch);
			}
			set
			{
				this._asyncDataFetch = value;
			}
		}

		// Token: 0x17009890 RID: 39056
		// (get) Token: 0x0601DAED RID: 121581 RVA: 0x00A3C9C3 File Offset: 0x00A3ABC3
		// (set) Token: 0x0601DAEC RID: 121580 RVA: 0x00A3C9BA File Offset: 0x00A3ABBA
		[WebPartStorage(Storage.None)]
		[WebBrowsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool HasOverrideSelectCommand
		{
			get
			{
				return this._hasOverrideSelectCommand;
			}
			set
			{
				this._hasOverrideSelectCommand = value;
			}
		}

		// Token: 0x17009891 RID: 39057
		// (get) Token: 0x0601DAEF RID: 121583 RVA: 0x00A3C9D4 File Offset: 0x00A3ABD4
		// (set) Token: 0x0601DAEE RID: 121582 RVA: 0x00A3C9CB File Offset: 0x00A3ABCB
		[WebBrowsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebPartStorage(Storage.None)]
		public bool AddServerFilterOperationHash
		{
			get
			{
				return this._addServerFilterOperationHash;
			}
			set
			{
				this._addServerFilterOperationHash = value;
			}
		}

		// Token: 0x17009892 RID: 39058
		// (get) Token: 0x0601DAF1 RID: 121585 RVA: 0x00A3CA1D File Offset: 0x00A3AC1D
		// (set) Token: 0x0601DAF0 RID: 121584 RVA: 0x00A3C9DC File Offset: 0x00A3ABDC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebBrowsable(false)]
		[WebPartStorage(Storage.None)]
		public string AdditionalQueryString
		{
			get
			{
				return this._additionalQueryString;
			}
			set
			{
				this._additionalQueryString = value;
				if (!string.IsNullOrEmpty(this._additionalQueryString))
				{
					char[] array = new char[] { '&' };
					this._additionalQueryString = this._additionalQueryString.Trim(array);
				}
			}
		}

		// Token: 0x17009893 RID: 39059
		// (get) Token: 0x0601DAF3 RID: 121587 RVA: 0x00A3CA2E File Offset: 0x00A3AC2E
		// (set) Token: 0x0601DAF2 RID: 121586 RVA: 0x00A3CA25 File Offset: 0x00A3AC25
		[WebPartStorage(Storage.None)]
		[WebBrowsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool DisableColumnFiltering
		{
			get
			{
				return this._disableColumnFiltering;
			}
			set
			{
				this._disableColumnFiltering = value;
			}
		}

		// Token: 0x17009894 RID: 39060
		// (get) Token: 0x0601DAF4 RID: 121588 RVA: 0x00A3CA36 File Offset: 0x00A3AC36
		public IDictionary<Guid, string> DisabledColumnFilters
		{
			get
			{
				if (this.m_dictDisabledColumnFilters == null)
				{
					this.m_dictDisabledColumnFilters = new Dictionary<Guid, string>();
				}
				return this.m_dictDisabledColumnFilters;
			}
		}

		// Token: 0x17009895 RID: 39061
		// (get) Token: 0x0601DAF5 RID: 121589 RVA: 0x00A3CA54 File Offset: 0x00A3AC54
		// (set) Token: 0x0601DAF6 RID: 121590 RVA: 0x00A3CB29 File Offset: 0x00A3AD29
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue("")]
		[Personalizable(PersonalizationScope.Shared)]
		[Resources("DataViewWebPartParameterBindingsLiteral", "Miscellaneous", "DataViewWebPartParameterBindingsDescription")]
		[WebBrowsable(false)]
		public override string ParameterBindings
		{
			get
			{
				if (string.IsNullOrEmpty(this._paramBindings))
				{
					if (!base.IsClientRender)
					{
						base.EnsureView();
					}
					this._paramBindings = XsltListViewWebPart.defaultParameterBinding;
					string text = null;
					if (this.view != null)
					{
						text = this.view.ParameterBindings;
					}
					if (!string.IsNullOrEmpty(text))
					{
						this._paramBindings += text;
					}
					else
					{
						this._paramBindings += XsltListViewWebPart.defaultParameterBinding2;
					}
					if (this.view != null && this.view.BaseViewID == "14")
					{
						this._paramBindings += XsltListViewWebPart.defaultDocDetailParameterBinding;
					}
					if (this.view == null)
					{
						string paramBindings = this._paramBindings;
						this._paramBindings = string.Empty;
						return paramBindings;
					}
				}
				return this._paramBindings;
			}
			set
			{
				base.ParameterBindings = value;
			}
		}

		// Token: 0x17009896 RID: 39062
		// (get) Token: 0x0601DAF8 RID: 121592 RVA: 0x00A3CB40 File Offset: 0x00A3AD40
		// (set) Token: 0x0601DAF7 RID: 121591 RVA: 0x00A3CB32 File Offset: 0x00A3AD32
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Browsable(false)]
		[DefaultValue("")]
		[Personalizable(PersonalizationScope.Shared)]
		public string SelectParameters
		{
			get
			{
				return Utility.GetMemberString(this._selectParameters);
			}
			set
			{
				Utility.SetMemberString(ref this._selectParameters, value);
			}
		}

		// Token: 0x17009897 RID: 39063
		// (get) Token: 0x0601DAF9 RID: 121593 RVA: 0x00A3CB4D File Offset: 0x00A3AD4D
		// (set) Token: 0x0601DAFA RID: 121594 RVA: 0x00A3CB55 File Offset: 0x00A3AD55
		[WebBrowsable(false)]
		[DefaultValue(SPDataSourceMode.List)]
		[Personalizable(PersonalizationScope.Shared)]
		public SPDataSourceMode DataSourceMode
		{
			get
			{
				return this._dataSourceMode;
			}
			set
			{
				this._dataSourceMode = value;
			}
		}

		// Token: 0x0601DAFB RID: 121595 RVA: 0x00A3CB5E File Offset: 0x00A3AD5E
		private bool IsV15SearchRequestForDiscussions()
		{
			return SPUtility.IsSearchCrawlerRequest(this.Context.Request) && SPUtility.IsCompatibilityLevel15Up && this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.DiscussionBoard;
		}

		// Token: 0x0601DAFC RID: 121596 RVA: 0x00A3CB92 File Offset: 0x00A3AD92
		internal override void OutputECB(HtmlTextWriter output)
		{
			if (this.SPList != null && base.Web != null && !this.ClientRender && !this.IsV15SearchRequestForDiscussions())
			{
				output.Write(SPCustomActionElement.RenderECBItemsAsHtml(base.Web, this.SPList));
			}
		}

		// Token: 0x0601DAFD RID: 121597 RVA: 0x00A3CBCB File Offset: 0x00A3ADCB
		public override void CleanUpDataSource()
		{
			this._dataSource = null;
			this._singleDataSource = null;
		}

		// Token: 0x0601DAFE RID: 121598 RVA: 0x00A3CBDC File Offset: 0x00A3ADDC
		private void FillInFieldsDictionary(XmlNode viewField, SPList list, Dictionary<string, int> fieldsDictionary, Dictionary<string, bool> computerdFieldsDictionary)
		{
			if (viewField == null || viewField.Attributes["Name"] == null)
			{
				return;
			}
			string value = viewField.Attributes["Name"].Value;
			int num = 0;
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(value, false);
			if (fieldByInternalName == null)
			{
				return;
			}
			if (fieldByInternalName.InternalName == "Created_x0020_Date")
			{
				this.hasCreateDateField = true;
			}
			if (this.IsModernUI && !string.IsNullOrEmpty(fieldByInternalName.CustomFormatter))
			{
				base.HasCustomFormatter = true;
			}
			if (!string.IsNullOrEmpty(fieldByInternalName.JSLink))
			{
				this.fieldJSLinkUrls.Add(fieldByInternalName.JSLink);
			}
			SPFieldMultiLineText spfieldMultiLineText = fieldByInternalName as SPFieldMultiLineText;
			if (spfieldMultiLineText != null && spfieldMultiLineText.RichText)
			{
				this.hasAdvancedField = true;
				if (this.Page != null && (this.AllowGridMode || list.BaseTemplate == SPListTemplateType.DiscussionBoard) && spfieldMultiLineText.RichTextMode == SPRichTextMode.FullHtml)
				{
					ScriptLink.RegisterOnDemand(this.Page, "SP.UI.Rte.js", false);
					ScriptLink.RegisterDemandDependency(this, this.Page, "spgantt.js", "SP.UI.Rte.js");
					SPRibbon current = SPRibbon.GetCurrent(this.Page);
					if (current != null)
					{
						if (SPPageStateControl.GetCurrent(this.Page) == null)
						{
							current.MakeRTETabsAvailable();
						}
						current.CommandUIVisible = true;
					}
					SPUtility.SetRteRenderingFlag();
				}
			}
			if (fieldByInternalName.Type == SPFieldType.Invalid)
			{
				this.hasAdvancedField = true;
			}
			if (fieldByInternalName.ServerRender)
			{
				this.ServerRender = true;
			}
			SPFieldLookup spfieldLookup = fieldByInternalName as SPFieldLookup;
			if (spfieldLookup != null)
			{
				this.hasAdvancedField = true;
				if (this.ClientRender)
				{
					spfieldLookup.IsClientRender = true;
				}
				if (spfieldLookup != null && spfieldLookup.HasPrefix && spfieldLookup.IsDependentLookup)
				{
					spfieldLookup.RenderAsText = true;
				}
			}
			if (fieldByInternalName.Type == SPFieldType.Computed && (fieldByInternalName.InternalName == "ContentType" || fieldByInternalName.InternalName == "PrincipalCount"))
			{
				if (!fieldsDictionary.ContainsKey(fieldByInternalName.InternalName))
				{
					fieldsDictionary.Add(fieldByInternalName.InternalName, num);
				}
			}
			else if (fieldByInternalName.Type == SPFieldType.DateTime && !fieldByInternalName.HasExternalDataSource && string.Equals(fieldByInternalName.GetFieldAttributeValue("Format", 16), "original", StringComparison.OrdinalIgnoreCase))
			{
				num = 2;
			}
			else if (fieldByInternalName.Type == SPFieldType.Text)
			{
				if (fieldsDictionary.ContainsKey(fieldByInternalName.InternalName) && fieldsDictionary[fieldByInternalName.InternalName] == 0)
				{
					fieldsDictionary.Remove(fieldByInternalName.InternalName);
					fieldsDictionary.Add(fieldByInternalName.InternalName, 1);
				}
				num = 1;
			}
			else if (!SPKillSwitch.IsActivated(XsltListViewWebPart.UseLookupIDInQueryKillSwitch, "03/12/2018", "UseLookupIDInQuery") && viewField.Attributes["LookupId"] != null && !string.IsNullOrEmpty(viewField.Attributes["LookupId"].Value))
			{
				num = 3;
			}
			if (fieldByInternalName.Type == SPFieldType.Invalid && fieldByInternalName.TypeAsString == "BusinessData")
			{
				fieldsDictionary[fieldByInternalName.RelatedField] = 0;
				ScriptLink.Register(this.Page, "wssactionmenu.js", false);
				ScriptLink.Register(this.Page, "wsshtmlmenus.js", false);
			}
			base.FillInFieldsDictionary(fieldsDictionary, computerdFieldsDictionary, fieldByInternalName, num);
		}

		// Token: 0x17009898 RID: 39064
		// (get) Token: 0x0601DAFF RID: 121599 RVA: 0x00A3CED7 File Offset: 0x00A3B0D7
		internal bool GroupCollapse
		{
			get
			{
				return this.groupNode != null;
			}
		}

		// Token: 0x17009899 RID: 39065
		// (get) Token: 0x0601DB00 RID: 121600 RVA: 0x00A3CEE5 File Offset: 0x00A3B0E5
		// (set) Token: 0x0601DB01 RID: 121601 RVA: 0x00A3CEED File Offset: 0x00A3B0ED
		internal bool hasGeolocationField { get; set; }

		// Token: 0x1700989A RID: 39066
		// (get) Token: 0x0601DB02 RID: 121602 RVA: 0x00A3CEF6 File Offset: 0x00A3B0F6
		// (set) Token: 0x0601DB03 RID: 121603 RVA: 0x00A3CEFE File Offset: 0x00A3B0FE
		internal bool HasBusinessDataField { get; set; }

		// Token: 0x1700989B RID: 39067
		// (get) Token: 0x0601DB04 RID: 121604 RVA: 0x00A3CF07 File Offset: 0x00A3B107
		// (set) Token: 0x0601DB05 RID: 121605 RVA: 0x00A3CF0F File Offset: 0x00A3B10F
		internal bool RequireFileRefField { get; set; }

		// Token: 0x1700989C RID: 39068
		// (get) Token: 0x0601DB06 RID: 121606 RVA: 0x00A3CF18 File Offset: 0x00A3B118
		// (set) Token: 0x0601DB07 RID: 121607 RVA: 0x00A3CF20 File Offset: 0x00A3B120
		internal bool AddRequiredFields { get; set; }

		// Token: 0x1700989D RID: 39069
		// (get) Token: 0x0601DB08 RID: 121608 RVA: 0x00A3CF29 File Offset: 0x00A3B129
		internal bool IsModernUI
		{
			get
			{
				return this.RequireFileRefField;
			}
		}

		// Token: 0x1700989E RID: 39070
		// (get) Token: 0x0601DB09 RID: 121609 RVA: 0x00A3CF31 File Offset: 0x00A3B131
		internal bool ModernGroupInUTC
		{
			get
			{
				return this.IsModernUI && base.HasGroupBy && !this.GroupCollapse;
			}
		}

		// Token: 0x1700989F RID: 39071
		// (get) Token: 0x0601DB0A RID: 121610 RVA: 0x00A3CF4E File Offset: 0x00A3B14E
		internal bool DatesInUTC
		{
			get
			{
				return (base.RenderListDataParameters != null && base.RenderListDataParameters.DatesInUtc) || this.ModernGroupInUTC || base.HasCustomFormatter || base.NeedUTCDateTime(this.SPList);
			}
		}

		// Token: 0x170098A0 RID: 39072
		// (get) Token: 0x0601DB0B RID: 121611 RVA: 0x00A3CF83 File Offset: 0x00A3B183
		// (set) Token: 0x0601DB0C RID: 121612 RVA: 0x00A3CF8B File Offset: 0x00A3B18B
		internal bool hasPublishingfield { get; set; }

		// Token: 0x170098A1 RID: 39073
		// (get) Token: 0x0601DB0D RID: 121613 RVA: 0x00A3CF94 File Offset: 0x00A3B194
		// (set) Token: 0x0601DB0E RID: 121614 RVA: 0x00A3CF9C File Offset: 0x00A3B19C
		internal bool HasTaskOutcomeField { get; set; }

		// Token: 0x170098A2 RID: 39074
		// (get) Token: 0x0601DB0F RID: 121615 RVA: 0x00A3CFA5 File Offset: 0x00A3B1A5
		// (set) Token: 0x0601DB10 RID: 121616 RVA: 0x00A3CFAD File Offset: 0x00A3B1AD
		internal bool HasJSLink { get; set; }

		// Token: 0x170098A3 RID: 39075
		// (get) Token: 0x0601DB11 RID: 121617 RVA: 0x00A3CFB6 File Offset: 0x00A3B1B6
		// (set) Token: 0x0601DB12 RID: 121618 RVA: 0x00A3CFBE File Offset: 0x00A3B1BE
		internal Guid[] FieldClientSideComponentIds { get; set; }

		// Token: 0x170098A4 RID: 39076
		// (get) Token: 0x0601DB13 RID: 121619 RVA: 0x00A3CFC7 File Offset: 0x00A3B1C7
		// (set) Token: 0x0601DB14 RID: 121620 RVA: 0x00A3CFCF File Offset: 0x00A3B1CF
		internal Guid[] CustomActionClientSideComponentIds { get; set; }

		// Token: 0x0601DB15 RID: 121621 RVA: 0x00A3CFD8 File Offset: 0x00A3B1D8
		internal bool RegsterFieldJSLink()
		{
			this.HasJSLink = false;
			HashSet<Guid> hashSet = new HashSet<Guid>();
			bool flag = !SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant") && ((SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.FieldCustomizerInListNext)) || SPClientSideFrameworkFlights.IsTenantDevSite());
			for (int i = 0; i < this.view.ViewFields.Count; i++)
			{
				string text = this.view.ViewFields[i];
				SPField fieldByInternalName = this.SPList.Fields.GetFieldByInternalName(text, false);
				if (SPKillSwitch.IsActivated(XsltListViewWebPart.c_nullFieldReferenceKillSwitchId, "5/23/2017", "Null reference check for field variable") || fieldByInternalName != null)
				{
					if (fieldByInternalName != null && !string.IsNullOrEmpty(fieldByInternalName.JSLink) && fieldByInternalName.JSLink != "clienttemplates.js" && fieldByInternalName.JSLink != "sp.ui.reputation.js" && !fieldByInternalName.IsTaxField)
					{
						this.HasJSLink = true;
					}
					if (fieldByInternalName is SPBusinessDataField)
					{
						this.HasBusinessDataField = true;
					}
					else if (fieldByInternalName is SPFieldGeolocation)
					{
						this.hasGeolocationField = true;
					}
					else if (fieldByInternalName != null && !string.IsNullOrEmpty(fieldByInternalName.TypeAsString) && fieldByInternalName.TypeAsString.Equals("OutcomeChoice", StringComparison.OrdinalIgnoreCase))
					{
						this.HasTaskOutcomeField = true;
					}
					else if (!SPKillSwitch.IsActivated(new Guid("5CE44F89-565E-4E4A-9B59-EC58876BF557"), "10/26/2016", "check publishing fields for SPlistNext") && fieldByInternalName != null && !string.IsNullOrEmpty(fieldByInternalName.TypeAsString) && Array.IndexOf<string>(XsltListViewWebPart.c_precludedFieldType, fieldByInternalName.TypeAsString.ToLowerInvariant()) >= 0)
					{
						this.hasPublishingfield = true;
					}
					if (flag)
					{
						Guid clientSideComponentId = fieldByInternalName.ClientSideComponentId;
						if (clientSideComponentId != Guid.Empty)
						{
							hashSet.Add(clientSideComponentId);
						}
					}
				}
			}
			if (flag)
			{
				this.FieldClientSideComponentIds = hashSet.ToArray<Guid>();
			}
			return this.HasJSLink;
		}

		// Token: 0x0601DB16 RID: 121622 RVA: 0x00A3D1B4 File Offset: 0x00A3B3B4
		internal Guid[] GetListClientSideExtensionCustomActions()
		{
			if (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideExtensionTenantCheckKillSwitch, "05/17/2017", "Enable client side extensions via dev tenant") || ((SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.CustomActionsInListNext)) && !SPClientSideFrameworkFlights.IsTenantDevSite()))
			{
				return null;
			}
			Guid[] array;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("GetListClientSideExtensionCustomActions", TaggingUtilities.ReserveTag(22098016U), TaggingUtilities.ReserveTag(22098017U), TaggingUtilities.ReserveTag(22098018U), SPLogType.Engagement, null))
			{
				using (new SPMonitoredScope("XSLTListViewWebPart.GetListClientSideExtensionCustomActions", TraceSeverity.High, new ISPScopedPerformanceMonitor[]
				{
					new SPExecutionTimeCounter(),
					new SPSqlQueryCounter()
				}))
				{
					try
					{
						HashSet<Guid> hashSet = new HashSet<Guid>();
						SPCustomActionElementCollection clientSideExtensionCustomActions = this.SPList.GetClientSideExtensionCustomActions(null);
						foreach (SPCustomActionElement spcustomActionElement in clientSideExtensionCustomActions)
						{
							Guid clientSideComponentId = spcustomActionElement.ClientSideComponentId;
							if (clientSideComponentId != Guid.Empty)
							{
								hashSet.Add(clientSideComponentId);
							}
						}
						spreliabilityMonitor.Success(null);
						array = hashSet.ToArray<Guid>();
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(22098019U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.High, "XSLTListViewWebPart.GetListCustomActions exception: {0}", new object[] { ex });
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(22098048U), ex, null);
						array = null;
					}
				}
			}
			return array;
		}

		// Token: 0x0601DB17 RID: 121623 RVA: 0x00A3D348 File Offset: 0x00A3B548
		public override IDataSource GetDataSource()
		{
			if (this._dataSource != null)
			{
				return this._dataSource;
			}
			if (!base.DesignMode && this.SPList != null && this.SPList.ItemCount == 0 && this.view != null && this.view.BaseViewID == "0" && (this.SPList.BaseTemplate == SPListTemplateType.Announcements || this.SPList.BaseTemplate == SPListTemplateType.Events || this.SPList.BaseTemplate == SPListTemplateType.Links))
			{
				return null;
			}
			this._dataSource = base.GetDataSource();
			if (this._dataSource == null && this.SPList != null)
			{
				SPDataSource spdataSource = new SPDataSource(this.SPList)
				{
					DataSourceMode = SPDataSourceMode.List,
					UseServerDataFormat = true
				};
				this._dataSource = spdataSource;
				if (this.view != null && this.view.IncludeRootFolder)
				{
					spdataSource.IncludeRootFolder = true;
				}
				if (this.ListViewXmlDom != null)
				{
					XmlNodeList xmlNodeList = this.ListViewXmlDom.SelectNodes("Query//GetVar[@Scope='Request']");
					if (xmlNodeList != null)
					{
						foreach (object obj in xmlNodeList)
						{
							XmlNode xmlNode = (XmlNode)obj;
							string value = xmlNode.Attributes["Name"].Value;
							XmlText xmlText = this.ListViewXmlDom.OwnerDocument.CreateTextNode("{" + value + "}");
							XmlNode parentNode = xmlNode.ParentNode;
							parentNode.ReplaceChild(xmlText, xmlNode);
							QueryStringParameter queryStringParameter = new QueryStringParameter
							{
								Name = value,
								QueryStringField = value,
								DefaultValue = string.Empty
							};
							spdataSource.SelectParameters.Add(queryStringParameter);
							if (this._queryStringParamers == null)
							{
								this._queryStringParamers = new List<QueryStringParameter>();
							}
							this._queryStringParamers.Add(queryStringParameter);
						}
					}
					XmlNode xmlNode2 = null;
					XmlNode xmlNode3 = null;
					XmlNode xmlNode4 = null;
					XmlNode xmlNode5 = null;
					XmlNode xmlNode6 = null;
					XmlNode xmlNode7 = null;
					foreach (object obj2 in this.ListViewXmlDom.ChildNodes)
					{
						XmlNode xmlNode8 = (XmlNode)obj2;
						string name;
						if ((name = xmlNode8.Name) != null)
						{
							if (!(name == "Query"))
							{
								if (!(name == "ViewFields"))
								{
									if (!(name == "RowLimit"))
									{
										if (!(name == "Method"))
										{
											if (!(name == "Joins"))
											{
												if (name == "ProjectedFields")
												{
													xmlNode7 = xmlNode8;
												}
											}
											else
											{
												xmlNode6 = xmlNode8;
											}
										}
										else
										{
											xmlNode3 = xmlNode8;
										}
									}
									else
									{
										xmlNode5 = xmlNode8;
									}
								}
								else
								{
									xmlNode4 = xmlNode8;
								}
							}
							else
							{
								xmlNode2 = xmlNode8;
							}
						}
					}
					if (xmlNode7 != null)
					{
						spdataSource.List.projectFieldsString = xmlNode7.InnerXml;
						if (xmlNode6 != null)
						{
							spdataSource.List.joinsString = xmlNode6.InnerXml;
						}
					}
					if (this.ListViewXmlDom.Attributes["RecurrenceRowset"] != null && this.ListViewXmlDom.Attributes["RecurrenceRowset"].Value == "TRUE")
					{
						spdataSource.RecurrenceRowset = true;
					}
					if (this.ListViewXmlDom.Attributes["Scope"] != null)
					{
						spdataSource.Scope = SPView.ConvertStringToViewScope(this.ListViewXmlDom.Attributes["Scope"].Value);
						this._dataSourceOriginalViewScope = spdataSource.Scope;
					}
					spdataSource.DataSourceMode = this._dataSourceMode;
					if (this.Page != null && !string.IsNullOrEmpty(this.SelectParameters))
					{
						string text = "<SharePoint:SPDataSource runat=\"server\"><SelectParameters>{0}</SelectParameters></SharePoint:SPDataSource>";
						text = string.Format(CultureInfo.InvariantCulture, text, new object[] { this.SelectParameters });
						text = this._assemblyReferences[0] + text;
						Control control;
						using (new AllowUnsafeControlsOverride())
						{
							control = this.Page.ParseControl(text, false);
						}
						foreach (object obj3 in control.Controls)
						{
							Control control2 = (Control)obj3;
							SPDataSource spdataSource2 = control2 as SPDataSource;
							if (spdataSource2 != null)
							{
								using (IEnumerator enumerator4 = spdataSource2.SelectParameters.GetEnumerator())
								{
									while (enumerator4.MoveNext())
									{
										object obj4 = enumerator4.Current;
										Parameter parameter = (Parameter)obj4;
										spdataSource.SelectParameters.Add(parameter);
									}
									break;
								}
							}
						}
					}
					string text2 = ((xmlNode5 != null) ? xmlNode5.InnerText : string.Empty);
					if (this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && this.View != null && this.View.BaseViewID != null && this.View.BaseViewID.Equals("51", StringComparison.OrdinalIgnoreCase) && text2 != null && text2.Equals("10", StringComparison.OrdinalIgnoreCase))
					{
						if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharedFoldersView) || !string.IsNullOrWhiteSpace(this.GetRootFolder()))
						{
							text2 = "30";
							this.RealRowLimit = 30U;
						}
					}
					else if (this.m_hasEffectiveList)
					{
						text2 = "30";
						this.RealRowLimit = 30U;
					}
					if (this.expandForClient)
					{
						if (xmlNode5 != null)
						{
							int num = Convert.ToInt32(text2, CultureInfo.InvariantCulture);
							if (num > 5)
							{
								text2 = "5";
							}
						}
						else
						{
							text2 = "5";
						}
					}
					if (string.IsNullOrEmpty(text2) && this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.Survey && this.view != null && this.view.BaseViewID == "3")
					{
						text2 = "1";
					}
					if (!string.IsNullOrEmpty(text2))
					{
						base.AddDataSourceParameters(spdataSource.SelectParameters, "MaximumRows", text2);
					}
					if (xmlNode5 != null)
					{
						if (this.SPList.BaseTemplate == SPListTemplateType.Events && this.view != null && this.view.BaseViewID == "0")
						{
							base.AddDataSourceParameters(spdataSource.SelectParameters, "nextpagedata", "0");
						}
						else if (xmlNode5.Attributes["Paged"] != null)
						{
							this.pageParam = base.AddDataSourceParameters(spdataSource.SelectParameters, "nextpagedata", "0");
							this.prevPageParam = base.AddDataSourceParameters(spdataSource.SelectParameters, "prevpagedata", "0");
							base.AddDataSourceParameters(spdataSource.SelectParameters, "StartRowIndex", "0");
							this.rowCountParam = base.AddDataSourceParameters(spdataSource.SelectParameters, DataFormWebPart.DVT_ROWCOUNT, "0");
						}
					}
					if (string.IsNullOrEmpty(base.RootFolder))
					{
						XmlNode xmlNode9 = this.ListViewXmlDom.SelectSingleNode("RootFolder");
						if (xmlNode9 != null)
						{
							base.RootFolder = xmlNode9.InnerText;
						}
					}
					Parameter parameter2 = base.AddDataSourceParameters(spdataSource.SelectParameters, "RootFolder", base.RootFolder);
					if (SPMeeting.IsMeetingWorkspaceWeb(base.Web))
					{
						string originalString = SPAlternateUrl.ContextUri.OriginalString;
						base.Web.MeetingInformation.InitInstanceInfo();
						if (SPContext.Current != null && SPContext.Current.ViewContext != null)
						{
							this._rootFolder = SPContext.Current.ViewContext.RootFolder;
						}
						string text3 = string.Empty;
						if (this.Context != null && this.Context.Request != null)
						{
							string value2 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "View", SPRequestParameterSource.QueryStringValues);
							if (value2 != null)
							{
								text3 = value2;
							}
						}
						if (string.IsNullOrEmpty(this._rootFolder) || !base.IsForCurrentView(text3))
						{
							string text4 = ((!base.DesignMode && this.Context.Request != null) ? SPRequestParameterUtility.GetValue<string>(this.Context.Request, "InstanceID") : null);
							if (base.ParameterValues != null && base.ParameterValues.Collection != null && !string.IsNullOrEmpty(base.ParameterValues.Collection["RootFolder"] as string))
							{
								this._rootFolder = base.ParameterValues.Collection["RootFolder"] as string;
							}
							else
							{
								this._rootFolder = base.Web.MeetingInformation.GetListViewRootFolder(this.ListName, null, text4);
							}
							if (!string.IsNullOrEmpty(this._rootFolder))
							{
								this._rootFolderSetByMeetingInfo = true;
							}
						}
						if (!string.IsNullOrEmpty(this._rootFolder))
						{
							parameter2.DefaultValue = this._rootFolder;
							if (HttpContext.Current != null)
							{
								HttpContext.Current.Items["mws-rootfolder-" + this.SPList.ID.ToString("D")] = this._rootFolder;
							}
						}
						if (!base.DesignMode && this.Context.Request != null)
						{
							string[] values = this.Context.Request.QueryString.GetValues("InstanceID");
							if (values != null && text3 != null && text3 == base.ViewGuid && values.Length == 1 && !string.IsNullOrEmpty(values[0]) && SPUtility.StsCompareStrings(values[0], "ALL"))
							{
								spdataSource.GetView().MeetingInstanceId = new int?(-1);
							}
						}
					}
					if (xmlNode4 == null && this.IsModernUI)
					{
						foreach (object obj5 in this.SPList.Fields)
						{
							SPField spfield = (SPField)obj5;
							if (!string.IsNullOrEmpty(spfield.CustomFormatter))
							{
								base.HasCustomFormatter = true;
								break;
							}
						}
					}
					if (spdataSource.DataSourceMode == SPDataSourceMode.CrossList)
					{
						spdataSource.SelectCommand = this.ListViewXmlDom.OuterXml;
					}
					else if (xmlNode2 != null || xmlNode3 != null || xmlNode4 != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append("<View>");
						if (xmlNode4 != null)
						{
							Dictionary<string, int> dictionary = new Dictionary<string, int>();
							Dictionary<string, bool> dictionary2 = new Dictionary<string, bool>();
							if (!this.SPList.HasExternalDataSource)
							{
								dictionary.Add("ID", 0);
								dictionary.Add("PermMask", 0);
								dictionary.Add("FSObjType", 0);
								if (this.SPList is SPDocumentLibrary)
								{
									dictionary.Add("HTML_x0020_File_x0020_Type", 0);
									dictionary.Add("UniqueId", 0);
									dictionary.Add("ProgId", 0);
									if (this.SPList.Fields.GetFieldByInternalName("NoExecute", false) != null)
									{
										dictionary.Add("NoExecute", 0);
									}
								}
								if (this.ClientRender && this.SPList.ContentTypesEnabled)
								{
									dictionary.Add("ContentType", 0);
								}
								if (!SPKillSwitch.IsActivated(XsltListViewWebPart.s_guidAddRequiredFields, "01/15/2018", "Add Required Fields") && this.IsModernUI)
								{
									dictionary.Add("ContentTypeId", 0);
								}
								if (this.SPList.BaseTemplate == SPListTemplateType.DiscussionBoard)
								{
									dictionary.Add("FileLeafRef", 0);
									dictionary.Add("DiscussionTitleLookup", 0);
								}
								if (this.RequireFileRefField)
								{
									dictionary.Add("FileRef", 0);
									if (this.SPList.EnableModeration)
									{
										dictionary.Add("_ModerationStatus", 0);
									}
									if ((this.SPList.EnableMinorVersions || this.SPList.BaseTemplate == SPListTemplateType.WebPageLibrary) && !dictionary.ContainsKey("_UIVersion"))
									{
										dictionary.Add("_UIVersion", 0);
									}
									dictionary.Add("ItemChildCount", 0);
									dictionary.Add("FolderChildCount", 0);
									if (this.SPList.Fields.GetFieldByInternalName("SMTotalSize", false) != null)
									{
										dictionary.Add("SMTotalSize", 0);
									}
									if (!SPKillSwitch.IsActivated(XsltListViewWebPart.s_returnFileSizeKillSwitch, "5/11/2017", "Return file size") && this.SPList.Fields.GetFieldByInternalName("File_x0020_Size", false) != null)
									{
										dictionary.Add("File_x0020_Size", 0);
									}
									if (this.SPList.Fields.GetFieldByInternalName("MediaServiceFastMetadata", false) != null)
									{
										dictionary.Add("MediaServiceFastMetadata", 0);
									}
								}
							}
							else
							{
								dictionary.Add("BdcIdentity", 0);
							}
							foreach (object obj6 in xmlNode4.ChildNodes)
							{
								XmlNode xmlNode10 = (XmlNode)obj6;
								this.FillInFieldsDictionary(xmlNode10, spdataSource.List, dictionary, dictionary2);
								if (xmlNode10.Attributes["Name"].Value == "Title")
								{
									this.hasTitleField = true;
								}
							}
							if (this.SPList.BaseTemplate == SPListTemplateType.Posts && !dictionary.ContainsKey("_ModerationStatus"))
							{
								dictionary.Add("_ModerationStatus", 0);
							}
							if (!this.ecbmode)
							{
								XmlNodeList xmlNodeList2 = this.ListViewXmlDom.SelectNodes("Query/GroupBy/FieldRef");
								if (xmlNodeList2.Count > 0)
								{
									base.HasGroupBy = true;
									this.AddNodesToFieldsDictionary(xmlNodeList2, dictionary, dictionary2, true);
								}
								this.AddNodesToFieldsDictionary(this.ListViewXmlDom.SelectNodes("Query/OrderBy/FieldRef | Query/Where//FieldRef"), dictionary, dictionary2, false);
								if (!string.IsNullOrEmpty(base.GroupName) && !dictionary.ContainsKey(base.GroupName))
								{
									dictionary.Add(base.GroupName, 0);
								}
							}
							if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive))
							{
								if (this.SPList.Fields.ContainsField("_mpSPSiteId"))
								{
									dictionary.Add("_mpSPSiteId", 0);
								}
								if (this.SPList.Fields.ContainsField("_mpSPWebId"))
								{
									dictionary.Add("_mpSPWebId", 0);
								}
								if (this.SPList.Fields.ContainsField("_mpItemUniqueId"))
								{
									dictionary.Add("_mpItemUniqueId", 0);
								}
							}
							if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NewECBExperience) && SPContext.Current.Web != null && SPContext.Current.Web.Site != null)
							{
								SPFeature spfeature = SPContext.Current.Web.Site.Features[XsltListViewWebPart.s_guidDocIdFeatureGuid];
								if (spfeature != null && this.SPList.Fields.ContainsField("_dlc_DocIdUrl") && !dictionary.ContainsKey("_dlc_DocIdUrl"))
								{
									dictionary.Add("_dlc_DocIdUrl", 0);
								}
							}
							if (!SPKillSwitch.IsActivated(XsltListViewWebPart.s_guidAddSizeFieldKillSwitch, "04/15/2018", "Add Required Fields") && this.SPList is SPDocumentLibrary && this.IsModernUI && this.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && !dictionary.ContainsKey("FileSizeDisplay"))
							{
								dictionary.Add("FileSizeDisplay", 0);
							}
							if (this.IsModernUI && this.SPList is SPDocumentLibrary && this.SPList.Fields.ContainsField("_StubFile") && !dictionary.ContainsKey("_StubFile"))
							{
								dictionary.Add("_StubFile", 0);
							}
							if (SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.TenantTagPolicyEnabled && this.SPList is SPDocumentLibrary && this.SPList.Fields.ContainsField("_ComplianceTag") && !dictionary.ContainsKey("_ComplianceTag"))
							{
								dictionary.Add("_ComplianceTag", 0);
							}
							if (this.SPList is SPDocumentLibrary && this.SPList.Fields.ContainsField("ContentVersion") && !dictionary.ContainsKey("ContentVersion"))
							{
								dictionary.Add("ContentVersion", 0);
							}
							if (!SPKillSwitch.IsActivated(XsltListViewWebPart.s_guidAddVirusStatusField, "8/5/2017", "OneDriveWeb_MediaTA") && this.SPList is SPDocumentLibrary && this.SPList.Fields.ContainsField("_VirusStatus") && !dictionary.ContainsKey("_VirusStatus"))
							{
								dictionary.Add("_VirusStatus", 0);
							}
							if (!SPKillSwitch.IsActivated(XsltListViewWebPart.s_guidAddRequiredFields, "9/15/2017", "Add Required Fields") && this.AddRequiredFields && this.SPList != null && !this.SPList.HasExternalDataSource && this.SPList.Fields.FieldsSafeArray != null)
							{
								IList<SPContentType> defaultContentTypeOrder = this.SPList.DefaultContentTypeOrder;
								foreach (SPContentType spcontentType in defaultContentTypeOrder)
								{
									foreach (object obj7 in spcontentType.FieldLinks)
									{
										SPFieldLink spfieldLink = (SPFieldLink)obj7;
										string name2 = spfieldLink.Name;
										if (spfieldLink.Required && !(name2 == "Title") && !(name2 == "FileLeafRef"))
										{
											SPField fieldById = this.SPList.Fields.GetFieldById(spfieldLink.Id, false);
											if (fieldById != null && !dictionary.ContainsKey(fieldById.InternalName))
											{
												dictionary.Add(fieldById.InternalName, (fieldById is SPFieldLookup) ? 3 : 0);
											}
											else if (fieldById == null)
											{
												ULS.SendTraceTag(25970180U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Failed to get SPField for contentType: {0}. FieldLink: {1}", new object[] { spcontentType.Name, name2 });
											}
										}
									}
								}
							}
							if (!this.expandForClient)
							{
								stringBuilder.Append("<ViewFields>");
								foreach (string text5 in dictionary.Keys)
								{
									stringBuilder.Append("<FieldRef Name=\"");
									stringBuilder.Append(text5);
									if (dictionary[text5] == 1)
									{
										if (this.SPList.BaseTemplate == (SPListTemplateType)550 && (text5 == "Url" || text5 == "ParentUrl" || text5 == "IconUrl"))
										{
											stringBuilder.Append("\"/>");
										}
										else if (this.SPList.BaseTemplate == SPListTemplateType.Categories && text5 == "Title")
										{
											this.hasTitleField = false;
											stringBuilder.Append("\"/>");
										}
										else if (this.SPList.BaseTemplate == SPListTemplateType.Posts && text5 == "Title")
										{
											this.hasTitleField = false;
											stringBuilder.Append("\"/>");
										}
										else
										{
											stringBuilder.Append("\" AutoHyperLink=\"TRUE\"/>");
										}
									}
									else if (dictionary[text5] == 2)
									{
										stringBuilder.Append("\" Format=\"original\"/>");
									}
									else if (this.view != null && this.view.BaseViewID == "0" && ((this.SPList.BaseTemplate == SPListTemplateType.Announcements && text5 == "Body") || (this.SPList.BaseTemplate == SPListTemplateType.Events && text5 == "Description")))
									{
										stringBuilder.Append("\" Len=\"250\" MoreText=\"...\"/>");
										SPField fieldByInternalName = this.SPList.Fields.GetFieldByInternalName(text5, false);
										if (fieldByInternalName != null)
										{
											fieldByInternalName.LimitLength = true;
										}
									}
									else if (!SPKillSwitch.IsActivated(XsltListViewWebPart.UseLookupIDInQueryKillSwitch, "03/12/2018", "UseLookupIDInQuery") && dictionary[text5] == 3)
									{
										stringBuilder.Append("\" LookupId=\"True\"/>");
									}
									else
									{
										stringBuilder.Append("\"/>");
									}
								}
								stringBuilder.Append("</ViewFields>");
							}
						}
						this.ResolveAutoMode();
						if (xmlNode2 != null)
						{
							this.groupNode = xmlNode2.SelectSingleNode("GroupBy[@Collapse='TRUE']");
							SPWebPartManager webPartManager = base.WebPartManager;
							if (this.groupNode != null && webPartManager != null)
							{
								for (int i = 0; i < webPartManager.SPWebPartConnections.Count; i++)
								{
									SPWebPartConnection spwebPartConnection = webPartManager.SPWebPartConnections[i];
									if (spwebPartConnection.Provider == this)
									{
										XmlAttribute xmlAttribute = this.groupNode.OwnerDocument.CreateAttribute("Collapse");
										xmlAttribute.Value = "FALSE";
										this.groupNode.Attributes.SetNamedItem(xmlAttribute);
										this.groupNode = null;
										break;
									}
								}
							}
							if (this.groupNode != null)
							{
								if (!SPKillSwitch.IsActivated(XsltListViewWebPart.s_guidExpandGroupWithRenderOption, "1/12/2017", "ExpandGroupWithRenderOption"))
								{
									this.ExpandFilteredByGroup();
								}
								if (this.groupNode.Attributes["GroupLimit"] != null)
								{
									base.GroupLimit = Convert.ToUInt32(this.groupNode.Attributes["GroupLimit"].Value, CultureInfo.InvariantCulture);
								}
								if ((this.SPList == null || !this.SPList.HasExternalDataSource) && this.groupNode.Attributes["GroupLimit"] != null && (this.view == null || !this.view.IsGroupRender))
								{
									this.RealRowLimit = Convert.ToUInt32(this.groupNode.Attributes["GroupLimit"].Value, CultureInfo.InvariantCulture);
								}
								if (this.view != null && !this.expandForClient && !this.NoAJAX && !base.AutoMode)
								{
									if (this.view.IsGroupRender)
									{
										string value3 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "groupString");
										if (!string.IsNullOrEmpty(value3))
										{
											string originalString2 = SPAlternateUrl.ContextUri.OriginalString;
											base.Web.Request.SetVar(originalString2, "GroupString", value3);
											base.Web.Request.SetVar(originalString2, "ClientCallback", BaseXsltListWebPart.XslOneString);
										}
									}
								}
								else
								{
									string originalString3 = SPAlternateUrl.ContextUri.OriginalString;
									base.Web.Request.SetVar(originalString3, "IsGroupRender", BaseXsltListWebPart.XslOneString);
								}
							}
							stringBuilder.Append(xmlNode2.OuterXml);
							if (this.view != null && this.view.IsGroupRender)
							{
								if (this.groupNode != null)
								{
									xmlNode2.RemoveChild(this.groupNode);
								}
								XmlNode xmlNode11 = this.ListViewXmlDom.SelectSingleNode("Aggregations");
								if (xmlNode11 != null)
								{
									this.ListViewXmlDom.RemoveChild(xmlNode11);
								}
							}
						}
						if (xmlNode3 != null)
						{
							stringBuilder.Append(xmlNode3.OuterXml);
						}
						if (xmlNode7 != null)
						{
							stringBuilder.Append(xmlNode7.OuterXml);
						}
						if (xmlNode6 != null)
						{
							stringBuilder.Append(xmlNode6.OuterXml);
						}
						stringBuilder.Append("</View>");
						spdataSource.SelectCommand = stringBuilder.ToString();
					}
				}
			}
			return this._dataSource;
		}

		// Token: 0x0601DB18 RID: 121624 RVA: 0x00A3EACC File Offset: 0x00A3CCCC
		private void ExpandFilteredByGroup()
		{
			if (this.groupNode == null)
			{
				return;
			}
			this.ResolveQueryStringsToParameterValues();
			if (base.FilterOperations.Count == 0)
			{
				return;
			}
			string text = string.Empty;
			string text2 = string.Empty;
			XmlNode xmlNode = this.groupNode.FirstChild;
			if (xmlNode != null && xmlNode.Attributes["Name"] != null)
			{
				text = xmlNode.Attributes["Name"].Value;
			}
			xmlNode = xmlNode.NextSibling;
			if (xmlNode != null && xmlNode.Attributes["Name"] != null)
			{
				text2 = xmlNode.Attributes["Name"].Value;
			}
			bool flag = false;
			bool flag2 = false;
			foreach (string text3 in base.FilterOperations.Keys)
			{
				if (text3 == text)
				{
					flag = true;
				}
				else if (text3 == text2)
				{
					flag2 = true;
				}
			}
			if ((flag && string.IsNullOrEmpty(text2)) || (flag && flag2))
			{
				XmlAttribute xmlAttribute = this.groupNode.Attributes["Collapse"];
				xmlAttribute.Value = "FALSE";
			}
		}

		// Token: 0x0601DB19 RID: 121625 RVA: 0x00A3EC08 File Offset: 0x00A3CE08
		internal void RegisterWebPartForLogging()
		{
			if (PageImpressionManager.IsLoggingEnabled())
			{
				PageImpressionManager current = PageImpressionManager.GetCurrent(this.Page);
				this.RegisterWebPartForLogging(current);
			}
		}

		// Token: 0x0601DB1A RID: 121626 RVA: 0x00A3EC2F File Offset: 0x00A3CE2F
		internal void RegisterWebPartForLogging(PageImpressionManager piMgr)
		{
			if (piMgr != null)
			{
				this._loggingWebPart = piMgr.AddWebPart(this);
			}
		}

		// Token: 0x0601DB1B RID: 121627 RVA: 0x00A3EC44 File Offset: 0x00A3CE44
		internal PageImpressionList AddPageImpressionList()
		{
			if (this._loggingWebPart != null)
			{
				PageImpressionList pageImpressionList = this._loggingWebPart.AddList(this.SPList.ID, false);
				if (pageImpressionList != null)
				{
					pageImpressionList.ListType = Enum.GetName(typeof(SPListTemplateType), this.SPList.BaseTemplate);
					if (!string.IsNullOrEmpty(base.ParameterValues.GetAt("dvt_sortfield")))
					{
						pageImpressionList.SortField = base.ParameterValues.GetAt("dvt_sortfield");
					}
					if (!string.IsNullOrEmpty(base.ParameterValues.GetAt("dvt_sortdir")))
					{
						pageImpressionList.SortDirection = base.ParameterValues.GetAt("dvt_sortdir");
					}
					if (!string.IsNullOrEmpty(this._firstRow))
					{
						pageImpressionList.FirstItemIndex = int.Parse(this._firstRow, NumberFormatInfo.InvariantInfo) - 1;
					}
					else
					{
						pageImpressionList.FirstItemIndex = this._pageFirstRow;
					}
					if (this.view != null)
					{
						pageImpressionList.ViewId = this.view.ID;
					}
				}
				return pageImpressionList;
			}
			return null;
		}

		// Token: 0x0601DB1C RID: 121628 RVA: 0x00A3ED48 File Offset: 0x00A3CF48
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			Dictionary<string, object> dictionary = null;
			if (this.View != null && this.SPList != null)
			{
				dictionary = new Dictionary<string, object>();
				dictionary.Add("ListID", this.SPList.ID);
				dictionary.Add("ViewID", this.View.ID);
				dictionary.Add("DefaultView", this.View.DefaultView);
				dictionary.Add("PersonalView", this.View.PersonalView);
				dictionary.Add("Flags", this.View.Flags);
				dictionary.Add("JSLink", this.View.JSLink);
				dictionary.Add("ListBaseTemplate", this.TemplateType);
			}
			if (this.TemplateType == "100")
			{
				SPReliabilityMonitorBase.WriteUsageTag(19776588U, "CustomList ListView rendered", null, default(Guid), dictionary, null);
			}
			else if (this.TemplateType == "101")
			{
				SPReliabilityMonitorBase.WriteUsageTag(19776589U, "DocumentLibrary ListView rendered", null, default(Guid), dictionary, null);
			}
			else
			{
				SPReliabilityMonitorBase.WriteUsageTag(8258703U, "ListView rendered", null, default(Guid), dictionary, null);
			}
			if (this.IsSingleListView)
			{
				this.SingleListViewRender(output);
				return;
			}
			if (this.IsODNextListView)
			{
				this.ODNextListViewRender(output);
				return;
			}
			if (!this.ShouldShowRibbon)
			{
				SPListViewWebPartPageComponent splistViewWebPartPageComponent = this.ToolbarControl.RenderContext.CurrentPageComponent as SPListViewWebPartPageComponent;
				if (splistViewWebPartPageComponent != null)
				{
					StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
					HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
					splistViewWebPartPageComponent.RenderToolbarData(htmlTextWriter, splistViewWebPartPageComponent.FunctionName, false, this);
					ScriptManager.RegisterStartupScript(this.Page, typeof(SPToolbarRibbonAdapter), splistViewWebPartPageComponent.FunctionName, stringWriter.ToString(), true);
				}
			}
			if (this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && this.View != null && this.View.BaseViewID != null && this.View.BaseViewID.Equals("55", StringComparison.OrdinalIgnoreCase) && this.Hidden)
			{
				SPReliabilityMonitorBase.WriteStartTag(5269200U, "Skip rendering of hidden Shared Folders XSLTListView webpart", null, default(Guid), SPLogType.Engagement, null, null);
				return;
			}
			if (this.SPList != null)
			{
				if (base.WebPartException == null)
				{
					if (this.ClientRender)
					{
						if (this.View != null && this.View.ViewSupportsTimeline && this.ShowTimelineIfAvailable)
						{
							this.SPList.FetchPropertyBagForListView = true;
						}
						string text = base.StorageKey.ToString("D").ToLowerInvariant().Trim(new char[] { '{', '}' });
						StringWriter stringWriter2 = new StringWriter(CultureInfo.InvariantCulture);
						HtmlTextWriter htmlTextWriter2 = new HtmlTextWriter(stringWriter2);
						htmlTextWriter2.Write("var ");
						htmlTextWriter2.Write(this.ClientRenderListDataVar);
						htmlTextWriter2.Write(" = ");
						if (!this.SPList.HasExternalDataSource || (this.SPList.HasExternalDataSource && this.Page != null && this.Page.IsCallback))
						{
							this.SPList.RenderListData(this, this.view, htmlTextWriter2);
						}
						else
						{
							htmlTextWriter2.Write("{ \"Row\" : [] }");
						}
						htmlTextWriter2.Write(";");
						if (base.Arc != null)
						{
							htmlTextWriter2.Write("var ");
							htmlTextWriter2.Write(this.ClientRenderSchemaDataVar);
							htmlTextWriter2.Write(" = ");
							this.SPList.RenderListSchema(this, this.view, htmlTextWriter2);
							htmlTextWriter2.Write(";");
						}
						SPPageContentManager.RegisterStartupScript(this.Page, typeof(XsltListViewWebPart), text, stringWriter2.ToString());
					}
					if (base.Web != null && base.Web.UIVersion >= 15 && this.view != null && this.AllowGridMode)
					{
						SPPageContentManager.RegisterStartupScript(this.Page, this.Page.GetType(), this.ClientID + "_JsGridInitScript", this.InitScript);
						if (this.InGridMode)
						{
							SPPageContentManager.RegisterStartupScript(this.Page, this.Page.GetType(), this.ClientID + "_JsGridStartUpScript", this.StartupScript);
						}
					}
				}
				base.RenderChildren(output);
				this.OutputECB(output);
				if (this.SPList.BaseTemplate != SPListTemplateType.DiscussionBoard || this.View == null || !(this.View.BaseViewID == "2"))
				{
					goto IL_0524;
				}
				string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "RootFolder");
				if (string.IsNullOrEmpty(value))
				{
					goto IL_0524;
				}
				string text2 = (text2 = SPUrlUtility.CombineUrl(base.Web.Site.ServerUrl, value));
				try
				{
					SPAnalyticsUsageEntry.LogAnalyticsEvent(1, text2, base.Web.Site);
					goto IL_0524;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2363423U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Failed to log Discussion List Flat View visit to: {0}. Exception: {1}", new object[] { text2, ex });
					goto IL_0524;
				}
			}
			output.Write(SPResource.GetString(CultureInfo.InvariantCulture, "RequestAccessMessage1", new object[0]));
			IL_0524:
			if (this.curWeb != null)
			{
				this.curWeb.Close();
			}
		}

		// Token: 0x0601DB1D RID: 121629 RVA: 0x00A3F29C File Offset: 0x00A3D49C
		private void AddNodesToFieldsDictionary(XmlNodeList fieldRefs, Dictionary<string, int> fieldsDictionary, Dictionary<string, bool> computerdFieldsDictionary, bool handleFieldRef)
		{
			if (fieldRefs != null && fieldRefs.Count > 0)
			{
				foreach (object obj in fieldRefs)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (handleFieldRef)
					{
						string text = xmlNode.Attributes["Name"].Value;
						if (text == "Title")
						{
							this.hasTitleField = true;
						}
						this.FillInFieldsDictionary(xmlNode, this.SPList, fieldsDictionary, computerdFieldsDictionary);
					}
					else if (xmlNode != null && xmlNode.Attributes["Name"] != null)
					{
						string text = xmlNode.Attributes["Name"].Value;
						if (!fieldsDictionary.ContainsKey(text))
						{
							fieldsDictionary.Add(text, 0);
						}
					}
				}
			}
		}

		// Token: 0x0601DB1E RID: 121630 RVA: 0x00A3F380 File Offset: 0x00A3D580
		internal void AddInFieldSchema(XmlNodeList fieldRefNodes, SPList list)
		{
			bool flag = false;
			XmlNode xmlNode = null;
			bool flag2 = false;
			bool flag3 = false;
			foreach (object obj in fieldRefNodes)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				string value = xmlNode2.Attributes["Name"].Value;
				SPField fieldByInternalName = list.Fields.GetFieldByInternalName(value, false);
				if (fieldByInternalName != null)
				{
					fieldByInternalName.IsXLVWPGroupRendering = this.GroupCollapse && this.view != null && !this.view.IsGroupRender;
					fieldByInternalName.AnnotateField(xmlNode2);
					SPFieldUser spfieldUser = fieldByInternalName as SPFieldUser;
					if (spfieldUser != null)
					{
						if (spfieldUser.DefaultRender)
						{
							SPField.AddAttributeNode(xmlNode2, "ImnHeader", "TRUE");
						}
						if (this.ClientRender)
						{
							if (this.viewUserField == null)
							{
								this.viewUserField = spfieldUser;
							}
							if (spfieldUser.DefaultRender)
							{
								SPField.AddAttributeNode(xmlNode2, "DefaultRender", BaseXsltListWebPart.XslOneString);
							}
							if (spfieldUser.PictureOnly)
							{
								SPField.AddAttributeNode(xmlNode2, "ImnHeader", "TRUE");
								SPField.AddAttributeNode(xmlNode2, "PictureOnly", BaseXsltListWebPart.XslOneString);
							}
							if (spfieldUser.WithPicture)
							{
								SPField.AddAttributeNode(xmlNode2, "WithPicture", BaseXsltListWebPart.XslOneString);
							}
							if (spfieldUser.WithPictureDetail)
							{
								SPField.AddAttributeNode(xmlNode2, "ImnHeader", "TRUE");
								SPField.AddAttributeNode(xmlNode2, "WithPictureDetail", BaseXsltListWebPart.XslOneString);
								if (SPUtility.IsCompatibilityLevel15Up)
								{
									spfieldUser.PictureSize = SPFieldUser.UserPictureSize.Size_36px;
								}
							}
							if (spfieldUser.HasUserLink)
							{
								SPField.AddAttributeNode(xmlNode2, "HasUserLink", BaseXsltListWebPart.XslOneString);
							}
							if (spfieldUser.AllowMultipleValues)
							{
								SPField.AddAttributeNode(xmlNode2, "AllowMultipleValues", BaseXsltListWebPart.XslOneString);
							}
							if (spfieldUser.CustomDetail != null)
							{
								SPField.AddAttributeNode(xmlNode2, "CustomDetail", spfieldUser.CustomDetail);
							}
							if (spfieldUser.RenderCallback != null)
							{
								SPField.AddAttributeNode(xmlNode2, "RenderCallback", spfieldUser.RenderCallback);
							}
							if (spfieldUser.PictureSize != SPFieldUser.UserPictureSize.None)
							{
								SPField.AddAttributeNode(xmlNode2, "PictureSize", spfieldUser.PictureSize.ToString());
							}
						}
					}
					if (fieldByInternalName is SPFieldCalculated)
					{
						string fieldAttributeValue = fieldByInternalName.GetFieldAttributeValue("ResultType", 25);
						bool flag4 = !SPKillSwitch.IsActivated(XsltListViewWebPart.s_gEncodeCalculatedField, "3/25/2017", "EncodeCalculatedField") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EncodeCalculateField) && !list.ParentWeb.Site.WebApplication.AllowCustomMarkupInCalculatedField && list.ParentWeb.Site.WebApplication.CustomMarkupInCalculatedFieldDisabled;
						if (flag4 && (fieldAttributeValue == "Number" || fieldAttributeValue == "Currency"))
						{
							SPField.AddAttributeNode(xmlNode2, "Type", "Text");
						}
						else
						{
							SPField.AddAttributeNode(xmlNode2, "Type", fieldAttributeValue);
						}
						SPField.AddAttributeNode(xmlNode2, "ResultType", fieldAttributeValue);
					}
					else
					{
						SPField.AddAttributeNode(xmlNode2, "Type", fieldByInternalName.TypeAsKnownString);
					}
					if (fieldByInternalName is SPFieldLookup && fieldByInternalName.IsDateTimeField)
					{
						SPField.AddAttributeNode(xmlNode2, "ResultType", "DateTime");
					}
					if (fieldByInternalName is SPFieldGeolocation)
					{
						string bingMapsKey = SPFieldGeolocation.GetBingMapsKey(list.ParentWeb);
						SPField.AddAttributeNode(xmlNode2, "BingMapsKey", bingMapsKey);
						if (SPFieldGeolocation.IsBingMapBlockedInCurrentRegion())
						{
							SPField.AddAttributeNode(xmlNode2, "IsBingMapBlockedInCurrentRegion", "TRUE");
						}
						else
						{
							SPField.AddAttributeNode(xmlNode2, "IsBingMapBlockedInCurrentRegion", "FALSE");
						}
					}
					if (list.BaseTemplate == SPListTemplateType.DiscussionBoard && fieldByInternalName.Type == SPFieldType.Computed && (value == "Threading" || value == "BodyAndMore"))
					{
						SPField fieldByInternalName2 = list.Fields.GetFieldByInternalName("Body", false);
						SPFieldMultiLineText spfieldMultiLineText = fieldByInternalName2 as SPFieldMultiLineText;
						if (spfieldMultiLineText != null && spfieldMultiLineText.RichText)
						{
							SPField.AddAttributeNode(xmlNode2, "RichText", "TRUE");
						}
					}
					if (this.expandForClient && !list.HasExternalDataSource)
					{
						SPFieldType type = fieldByInternalName.Type;
						if (fieldByInternalName.Hidden || (fieldByInternalName.ShowInViewForms == false || (type == SPFieldType.Computed && !fieldByInternalName.Sortable)) || (type == SPFieldType.Lookup && fieldByInternalName is SPFieldLookup && (fieldByInternalName as SPFieldLookup).CountRelated) || (!list.EnableAttachments && SPFieldType.Attachments == type) || (fieldByInternalName is SPFieldLookup && (fieldByInternalName as SPFieldLookup).AllowMultipleValues) || fieldByInternalName is SPFieldCalculated || fieldByInternalName is SPFieldMultiLineText || fieldByInternalName is SPFieldMultiColumn || type == SPFieldType.MultiChoice || type == SPFieldType.GridChoice)
						{
							SPField.AddAttributeNode(xmlNode2, "NoAggregate", "TRUE");
						}
					}
					if (fieldByInternalName.Type == SPFieldType.Text && !list.HasExternalDataSource && !fieldByInternalName.ReadOnlyField && !fieldByInternalName.Hidden && ((list.BaseTemplate != SPListTemplateType.Posts && list.BaseTemplate != SPListTemplateType.Categories) || !(value == "Title")))
					{
						SPField.AddAttributeNode(xmlNode2, "AutoHyperLink", "TRUE");
					}
					if (!fieldByInternalName.Filterable || this.DisableColumnFiltering || this.DisabledColumnFilters.ContainsKey(fieldByInternalName.Id))
					{
						SPField.AddAttributeNode(xmlNode2, XsltListViewWebPart.filterable, "FALSE");
						if (this.DisabledColumnFilters.ContainsKey(fieldByInternalName.Id))
						{
							SPField.AddAttributeNode(xmlNode2, "FilterDisableMessage", this.DisabledColumnFilters[fieldByInternalName.Id]);
						}
					}
					if (fieldByInternalName.IsTaxField)
					{
						this.disableSaveAsNewViewButton = new bool?(true);
					}
					if (xmlNode2.Attributes["CalloutMenu"] != null && string.Compare(xmlNode2.Attributes["CalloutMenu"].Value, "TRUE", StringComparison.OrdinalIgnoreCase) == 0)
					{
						this.bCalloutMenuSet = true;
					}
					if ((this.ClientRender || this.renderForRenderListData) && fieldByInternalName.Type == SPFieldType.Invalid && string.IsNullOrEmpty(fieldByInternalName.JSLink) && !(fieldByInternalName is SPBusinessDataField))
					{
						SPField.AddAttributeNode(xmlNode2, "XSLRender", BaseXsltListWebPart.XslOneString);
						flag3 = true;
					}
					if (fieldByInternalName.ListItemMenu)
					{
						SPField.AddAttributeNode(xmlNode2, this.ClientRender ? "listItemMenu" : "ListItemMenu", "TRUE");
						flag = true;
						if (this.ListAutomaticallyGetsCallout && (this.Context == null || this.Context.Request == null || !SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "CalloutMenu", "false", StringComparison.OrdinalIgnoreCase)))
						{
							SPField.AddAttributeNode(xmlNode2, "CalloutMenu", "TRUE");
							this.bCalloutMenuSet = true;
						}
						else if (this.Context != null && this.Context.Request != null && SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "CalloutMenu", "true", StringComparison.OrdinalIgnoreCase))
						{
							SPField.AddAttributeNode(xmlNode2, "CalloutMenu", "TRUE");
							this.bCalloutMenuSet = true;
						}
					}
					if (fieldByInternalName.LinkToItem)
					{
						SPField.AddAttributeNode(xmlNode2, (this.ClientRender && !flag3) ? "linkToItem" : "LinkToItem", "TRUE");
					}
					if (fieldByInternalName.CalloutMenu)
					{
						SPField.AddAttributeNode(xmlNode2, "CalloutMenu", "TRUE");
						this.bCalloutMenuSet = true;
					}
					if (xmlNode == null)
					{
						xmlNode = xmlNode2;
						flag2 = flag3;
					}
					this.AddInFieldSchemaForIPE(list, xmlNode2, fieldByInternalName);
					SPField.AddAttributeNode(xmlNode2, "ClientSideComponentId", fieldByInternalName.ClientSideComponentId.ToString());
					SPField.AddAttributeNode(xmlNode2, "ClientSideComponentProperties", fieldByInternalName.ClientSideComponentProperties);
					if (!SPKillSwitch.IsActivated(XsltListViewWebPart.s_gPinnedToFiltersPaneAttrKillswitch, "01/19/2017", "PinnedToFiltersPaneAttrKillswitch"))
					{
						SPField.AddAttributeNode(xmlNode2, "PinnedToFiltersPane", fieldByInternalName.PinnedToFiltersPane ? "TRUE" : "FALSE");
					}
					if (!SPKillSwitch.IsActivated(XsltListViewWebPart.s_gShowInFiltersPaneKillswitch, "03/30/2017", "ShowInFiltersPaneKillswitch"))
					{
						SPField.AddAttributeNode(xmlNode2, "ShowInFiltersPane", fieldByInternalName.ShowInFiltersPane.ToString());
					}
					string text = fieldByInternalName.CustomFormatter;
					if (string.IsNullOrEmpty(text) && (fieldByInternalName.InternalName == "LinkTitle" || fieldByInternalName.InternalName == "LinkTitleNoMenu"))
					{
						SPField fieldByInternalName3 = list.Fields.GetFieldByInternalName("Title", false);
						if (fieldByInternalName3 != null)
						{
							text = fieldByInternalName3.CustomFormatter;
						}
					}
					SPField.AddAttributeNode(xmlNode2, "CustomFormatter", text);
				}
			}
			if (list.HasExternalDataSource && !flag && xmlNode != null)
			{
				SPField.AddAttributeNode(xmlNode, this.ClientRender ? "listItemMenu" : "ListItemMenu", "TRUE");
				SPField.AddAttributeNode(xmlNode, (this.ClientRender && !flag2) ? "linkToItem" : "LinkToItem", "TRUE");
			}
		}

		// Token: 0x170098A5 RID: 39077
		// (get) Token: 0x0601DB1F RID: 121631 RVA: 0x00A3FC28 File Offset: 0x00A3DE28
		private bool ListAutomaticallyGetsCallout
		{
			get
			{
				return base.Web.UIVersion >= 15 && this.SPList != null && (this.SPList is SPDocumentLibrary || this.SPList.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy);
			}
		}

		// Token: 0x0601DB20 RID: 121632 RVA: 0x00A3FC64 File Offset: 0x00A3DE64
		private void AddInFieldSchemaForIPE(SPList list, XmlNode fieldRefNode, SPField field)
		{
			SPField spfield = field;
			if ((field.ListItemMenu || field.CalloutMenu || field.Type == SPFieldType.Computed) && !string.IsNullOrEmpty(field.DisplayNameSrcField))
			{
				spfield = list.Fields.GetFieldByInternalName(field.DisplayNameSrcField, false);
			}
			if (fieldRefNode.Attributes["AllowGridEditing"] == null)
			{
				SPField.AddAttributeNode(fieldRefNode, "AllowGridEditing", SPGridSerializerGenerator.IsReadOnlyField(spfield) ? "FALSE" : "TRUE");
			}
		}

		// Token: 0x0601DB21 RID: 121633 RVA: 0x00A3FCE0 File Offset: 0x00A3DEE0
		internal void PreProcessCachedXSL(string mainXslFolderPath, XmlDocument xmlDocument, XmlNamespaceManager mgr, string prefix, int compatibilityLevel)
		{
			try
			{
				using (SecurityContext.RevertToSelf())
				{
					DirectoryInfo directoryInfo = new DirectoryInfo(mainXslFolderPath);
					string text = prefix + "*.xsl";
					string text2 = prefix + ".xsl";
					FileInfo[] files = directoryInfo.GetFiles(text);
					XmlNode xmlNode = null;
					XmlNodeList xmlNodeList = xmlDocument.SelectNodes("/xsl:stylesheet/xsl:import | /xsl:stylesheet/xsl:include", mgr);
					XmlNode xmlNode2;
					if (xmlNodeList != null && xmlNodeList.Count > 0)
					{
						xmlNode = xmlNodeList[xmlNodeList.Count - 1];
						xmlNode2 = xmlNode.ParentNode;
					}
					else
					{
						xmlNode2 = xmlDocument.SelectSingleNode("/xsl:stylesheet", mgr);
					}
					foreach (FileInfo fileInfo in files)
					{
						if (!string.Equals(fileInfo.Name, text2, StringComparison.OrdinalIgnoreCase))
						{
							XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "xsl", "include", "http://www.w3.org/1999/XSL/Transform");
							XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("href");
							xmlAttribute.Value = "/" + SPUtility.GetLayoutsFolder(compatibilityLevel) + "/xsl/" + fileInfo.Name;
							xmlNode3.Attributes.SetNamedItem(xmlAttribute);
							xmlNode2.InsertAfter(xmlNode3, xmlNode);
						}
					}
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x0601DB22 RID: 121634 RVA: 0x00A3FE48 File Offset: 0x00A3E048
		internal static string GetFilteredViewXml(SPList list, SPView view, string strViewXml)
		{
			XsltListViewWebPart xsltListViewWebPart = new XsltListViewWebPart();
			xsltListViewWebPart.view = view;
			xsltListViewWebPart.StorageKeyInternal = view.ID;
			xsltListViewWebPart.ListName = list.InternalName;
			xsltListViewWebPart.SPList = list;
			xsltListViewWebPart.XmlDefinition = strViewXml;
			IDataSource dataSource = xsltListViewWebPart.GetDataSource();
			SPDataSource spdataSource = dataSource as SPDataSource;
			if (spdataSource == null)
			{
				return strViewXml;
			}
			xsltListViewWebPart.ecbmode = false;
			xsltListViewWebPart.PrepareTransform();
			return spdataSource.SelectCommand;
		}

		// Token: 0x170098A6 RID: 39078
		// (get) Token: 0x0601DB23 RID: 121635 RVA: 0x00A3FEB0 File Offset: 0x00A3E0B0
		// (set) Token: 0x0601DB24 RID: 121636 RVA: 0x00A3FF3E File Offset: 0x00A3E13E
		internal bool InGridMode
		{
			get
			{
				if (this._bInGridMode == null)
				{
					if ((base.ViewFlags & SPViewFlags.Grid) != SPViewFlags.None)
					{
						this._bInGridMode = new bool?(true);
					}
					else
					{
						this._bInGridMode = new bool?(this.Context != null && this.Context.Request != null && SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "ShowInGrid", "True", StringComparison.Ordinal));
					}
				}
				bool value = this._bInGridMode.Value;
				return this._bInGridMode.Value;
			}
			set
			{
				this._bInGridMode = new bool?(value);
			}
		}

		// Token: 0x170098A7 RID: 39079
		// (get) Token: 0x0601DB25 RID: 121637 RVA: 0x00A3FF4C File Offset: 0x00A3E14C
		internal bool AllowGridMode
		{
			get
			{
				return SPUtility.ContextCompatibilityLevel > 14 && this.ClientRender && this.SPList != null && this.view != null && base.Web != null && base.Web == this.SPList.ParentWeb && !this.SPList.DisableGridEditing && !(this.Page is WebPartMobilePage) && this.view.TabularView && !this.view.IsGroupByView && this.SPList.BaseTemplate != SPListTemplateType.Survey && !this.SPList.HasExternalDataSource && this.SPList.DoesUserHavePermissions(SPBasePermissions.EditListItems);
			}
		}

		// Token: 0x170098A8 RID: 39080
		// (get) Token: 0x0601DB26 RID: 121638 RVA: 0x00A40000 File Offset: 0x00A3E200
		internal bool InGridFullRender
		{
			get
			{
				return this.InGridMode && this.Context.Request != null && SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "Cmd", "Grid", StringComparison.Ordinal) && !SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "GridMode", "SchemaOnly", StringComparison.Ordinal);
			}
		}

		// Token: 0x0601DB27 RID: 121639 RVA: 0x00A40060 File Offset: 0x00A3E260
		private void InitializeForGridView()
		{
			if (this.viewSchemaXML == null)
			{
				if (this.ViewState["RootFolder"] != null)
				{
					this.rootFolder = (string)this.ViewState["RootFolder"];
				}
				else
				{
					string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "RootFolder", SPRequestParameterSource.QueryStringValues);
					if (value != null)
					{
						this.rootFolder = value;
					}
				}
				if (this.view != null)
				{
					this.viewSchemaXML = this.view.SchemaXml;
					this.viewType = ViewType.Grid;
					SPContext context = SPContext.GetContext(this.Context, this.view.ID, this.SPList.ID, base.Web);
					context.ViewContext.ViewType = this.viewType;
					context.ViewContext.RedirectIfNecessary();
				}
			}
		}

		// Token: 0x0601DB28 RID: 121640 RVA: 0x00A4012C File Offset: 0x00A3E32C
		private string GetListItemsAsXml()
		{
			SPList splist = this.SPList;
			if (splist == null || this.view == null)
			{
				return null;
			}
			SPQuery spquery = new SPQuery();
			StringReader stringReader = new StringReader(this.viewSchemaXML);
			XmlTextReader xmlTextReader = new XmlTextReader(stringReader);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.Significant;
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
			spquery.Query = this.view.Query;
			spquery.Joins = this.view.Joins;
			spquery.ProjectedFields = this.view.ProjectedFields;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.IsStartElement() && xmlTextReader.Name == "View" && xmlTextReader.HasAttributes)
				{
					while (xmlTextReader.MoveToNextAttribute())
					{
						xmlTextWriter.WriteAttributeString(xmlTextReader.Name, xmlTextReader.Value);
					}
				}
			}
			spquery.IncludeMandatoryColumns = true;
			SPViewFieldCollection viewFields = this.view.ViewFields;
			if (!viewFields.Exists("ContentTypeId"))
			{
				viewFields.Add("ContentTypeId");
			}
			spquery.ViewFields = this.view.ViewFields.SchemaXml;
			spquery.ViewAttributes = stringBuilder.ToString();
			if (splist != null)
			{
				SPFolder spfolder = null;
				if (this.rootFolder != null && this.rootFolder.Length != 0)
				{
					spfolder = base.Web.GetFolder(SPResourcePath.FromDecodedUrlUnsafe(this.rootFolder, false));
					if (spfolder != null && !splist.SubsumedByListRootFolder(this.rootFolder))
					{
						spfolder = null;
						this.rootFolder = null;
					}
				}
				spquery.Folder = spfolder;
			}
			if (this.view == null || this.view.Paged)
			{
				spquery.RowLimit = 100U;
			}
			else
			{
				spquery.RowLimit = this.view.RowLimit;
			}
			if (xmlTextReader != null)
			{
				xmlTextReader.Close();
			}
			return splist.GetItems(spquery).Xml;
		}

		// Token: 0x0601DB29 RID: 121641 RVA: 0x00A40304 File Offset: 0x00A3E504
		private void EnsureGridInitGenerator()
		{
			if (this._gridInitGenerator == null)
			{
				base.EnsureView();
				this._gridInitGenerator = new SPGridInitGenerator(this.SPList, this.view, base.Web, true)
				{
					HierarchyFields = (this.ShouldRenderAsParentHierarchy ? this._hierarchyFields : null)
				};
			}
		}

		// Token: 0x170098A9 RID: 39081
		// (get) Token: 0x0601DB2A RID: 121642 RVA: 0x00A40356 File Offset: 0x00A3E556
		public SPView View
		{
			get
			{
				if (this.view == null)
				{
					base.EnsureView();
				}
				return this.view;
			}
		}

		// Token: 0x0601DB2B RID: 121643 RVA: 0x00A4036C File Offset: 0x00A3E56C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (this.IsSingleListView || this.IsODNextListView)
			{
				return;
			}
			base.EnsureView();
			if (this.ClientRender && this.SPList.HasExternalDataSource && this.Page != null && !this.Page.IsCallback)
			{
				this.InitialAsyncDataFetch = false;
				this._asyncDelayed = true;
			}
			if (this.AllowGridMode)
			{
				this.EnsureGridInitGenerator();
				this.Controls.Add(this._gridInitGenerator.Control);
			}
			if (SPUtility.ContextCompatibilityLevel == 14 && this.InGridMode)
			{
				SPContext context = SPContext.GetContext(this.Context, this.view.ID, this.SPList.ID, base.Web);
				if (this.Page != null && this.Page.Request != null)
				{
					string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "RootFolder", SPRequestParameterSource.QueryStringValues);
					if (value != null)
					{
						this.rootFolder = value;
					}
				}
				context.ViewContext.ViewType = ViewType.Grid;
				if (this.ToolbarControl != null)
				{
					this.Controls.Add(this.ToolbarControl);
				}
				this.InitializeForGridView();
				string text = "<p class=\"ms-descriptiontext\">" + string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorMsgInsideObjectTag")), new object[] { "<a onclick=\"javascript:GCNavigateToNonGridPage(); javascript:return false;\" href=\"?ShowInGrid=False\" target=_self>" + SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("ErrorMsgInsideObjectTagLink")) + "</a>" }) + "</p>";
				StringBuilder stringBuilder = new StringBuilder();
				StringBuilder stringBuilder2 = new StringBuilder();
				stringBuilder2.Append(SPHttpUtility.NoEncode(ListViewWebPart.layoutTop));
				string text2 = "STSListControl" + base.Qualifier;
				stringBuilder.Append("<object id=\"");
				stringBuilder.Append(SPHttpUtility.NoEncode(text2));
				stringBuilder.Append("\" name=\"");
				stringBuilder.Append(SPHttpUtility.NoEncode(text2));
				stringBuilder.Append("\" classid=CLSID:");
				stringBuilder.Append(SPHttpUtility.NoEncode(Utility.ConfigSettings.DatasheetControlGuid));
				stringBuilder.Append(" class=\"ms-dlgDisable\"");
				if (base.Height.Length != 0)
				{
					stringBuilder.Append(" style=\"HEIGHT: " + SPHttpUtility.HtmlEncode(base.Height) + "\"");
				}
				stringBuilder.Append(" width=\"99%\" tabindex=\"1\">");
				stringBuilder.Append("<param name=\"ListName\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(this.ListName));
				stringBuilder.Append("\">");
				if (!string.IsNullOrEmpty(this.rootFolder))
				{
					stringBuilder.Append("<param name=\"RootFolder\" value=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(this.rootFolder));
					stringBuilder.Append("\">");
				}
				stringBuilder.Append("<param name=\"ViewGuid\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(base.ViewGuid));
				stringBuilder.Append("\">");
				stringBuilder.Append("<param name=\"ListWeb\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(base.Web.Url));
				stringBuilder.Append("/_vti_bin");
				stringBuilder.Append("\">");
				stringBuilder.Append("<param name=\"ListData\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(this.GetListItemsAsXml()));
				stringBuilder.Append("\">");
				stringBuilder.Append("<param name=\"ViewSchema\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(this.viewSchemaXML));
				stringBuilder.Append("\">");
				stringBuilder.Append("<param name=\"ListSchema\" value=\"");
				stringBuilder.Append(SPHttpUtility.HtmlEncode(this.SPList.SchemaXmlInCurrentUICulture));
				stringBuilder.Append("\">");
				stringBuilder.Append("<param name=\"ControlName\" value=\"");
				stringBuilder.Append(SPHttpUtility.NoEncode(text2));
				stringBuilder.Append("\">");
				stringBuilder.Append(SPHttpUtility.NoEncode(text));
				stringBuilder.Append("</OBJECT>");
				stringBuilder2.Append("<script>\nRenderActiveX(\"");
				stringBuilder2.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(stringBuilder.ToString()));
				stringBuilder2.Append("\");\n</script>\n");
				stringBuilder2.Append(SPHttpUtility.NoEncode(ListViewWebPart.layoutBottom));
				StringBuilder stringBuilder3 = new StringBuilder(ListViewWebPart.toolbarMethods);
				stringBuilder3.Append(ListViewWebPart.resizeMethods);
				stringBuilder3.Replace("|1", text2);
				stringBuilder3.Replace("|2", base.Web.Url);
				stringBuilder3.Replace("_WPQ_", base.Qualifier);
				if (this.Page != null && !SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(BaseXsltListWebPart), "toolbarHtml"))
				{
					SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(BaseXsltListWebPart), "toolbarHtml", stringBuilder3.ToString());
				}
				if (this.Page != null && !SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(BaseXsltListWebPart), ListViewWebPart.gridSentinelKey))
				{
					SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(BaseXsltListWebPart), ListViewWebPart.gridSentinelKey, ListViewWebPart.gridSentinelScript);
				}
				if (!this.UseSchemaXmlToolbar)
				{
					if (base.PageComponent != null)
					{
						this.ToolbarControl.RenderContext.CurrentPageComponent = base.PageComponent;
					}
					this.Controls.Add(this.ToolbarControl);
				}
				this.AddParsedSubObject(new Literal
				{
					Text = stringBuilder2.ToString()
				});
				return;
			}
			XsltListViewWebPart.AddProjectSiteHeader(this.SPList, this.Controls);
			if (this.View != null && this.View.ViewSupportsTimeline && this.ShowTimelineIfAvailable)
			{
				TimelineControl timelineControl = new TimelineControl();
				timelineControl.MinHeight = 110;
				int minHeight = timelineControl.MinHeight;
				this.Controls.Add(timelineControl);
				timelineControl.AddScriptBlockToPage(timelineControl.GenerateStandardListDatasource(this.SPList, this.GetTimelineViewName(), ref minHeight));
				timelineControl.Style[HtmlTextWriterStyle.Display] = "block";
				timelineControl.Style[HtmlTextWriterStyle.MarginBottom] = "8px";
				timelineControl.Style[HtmlTextWriterStyle.Height] = minHeight + "px";
			}
			if (this.ClientRender && !this.DisableViewSelectorMenu)
			{
				this.Controls.Add(this.ViewSelectorPivot);
			}
			base.CreateChildControls();
		}

		// Token: 0x0601DB2C RID: 121644 RVA: 0x00A40988 File Offset: 0x00A3EB88
		internal static void AddProjectSiteHeader(SPList list, ControlCollection controls)
		{
			if (list != null && list.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy && list.ReadOnlyUI)
			{
				controls.AddAt(0, new DelegateControl
				{
					ControlId = "TasksWithTimelineAndHierarchyHeader"
				});
			}
		}

		// Token: 0x170098AA RID: 39082
		// (get) Token: 0x0601DB2D RID: 121645 RVA: 0x00A409C8 File Offset: 0x00A3EBC8
		private string InitScript
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "g_spPreFetchKeys.push('spgantt.js'); ExecuteOrDelayUntilScriptLoaded(function() {{ g_SPGridInitInfo['{5}'] = new SPGridInitInfo('{0}', {1}, {2}, {3}, '{4}'); }}, 'inplview.js');", new object[]
				{
					this.JSControllerInstanceName,
					(this.GridDataSerializer != null) ? ("\"" + JsonUtility.JsonEncode(Serializer.Shared.SerializeToJson(this.GridDataSerializer)) + "\"") : "null",
					(this.JsInitObject != null) ? Serializer.Shared.SerializeToJson(this.JsInitObject) : "null",
					"false",
					(this.DataSourceItemCollection == null || this.DataSourceItemCollection.ListItemCollectionPosition == null) ? string.Empty : this.DataSourceItemCollection.ListItemCollectionPosition.PagingInfo,
					(this.view != null) ? this.view.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture) : string.Empty
				});
			}
		}

		// Token: 0x170098AB RID: 39083
		// (get) Token: 0x0601DB2E RID: 121646 RVA: 0x00A40AB8 File Offset: 0x00A3ECB8
		private string StartupScript
		{
			get
			{
				return string.Format(CultureInfo.InvariantCulture, "SP.UI.Workspace.add_resized(function(){{\r\n                        SP.UI.Workspace.remove_resized(arguments.callee);\r\n                        EnsureScriptParams(\r\n                            'inplview',\r\n                            'InitGridFromView',\r\n                            '{0}');\r\n                    }});", new object[] { (this.view != null) ? this.view.ID.ToString("B").ToUpper(CultureInfo.InvariantCulture) : string.Empty });
			}
		}

		// Token: 0x170098AC RID: 39084
		// (get) Token: 0x0601DB2F RID: 121647 RVA: 0x00A40B10 File Offset: 0x00A3ED10
		// (set) Token: 0x0601DB30 RID: 121648 RVA: 0x00A40B18 File Offset: 0x00A3ED18
		public object JsInitObject { get; set; }

		// Token: 0x170098AD RID: 39085
		// (get) Token: 0x0601DB31 RID: 121649 RVA: 0x00A40B21 File Offset: 0x00A3ED21
		// (set) Token: 0x0601DB32 RID: 121650 RVA: 0x00A40B47 File Offset: 0x00A3ED47
		private string JSControllerInstanceName
		{
			get
			{
				if (!string.IsNullOrEmpty(this._jsControllerInstanceName))
				{
					return this._jsControllerInstanceName;
				}
				return this.ClientID + "_JSGridController";
			}
			set
			{
				this._jsControllerInstanceName = value;
			}
		}

		// Token: 0x170098AE RID: 39086
		// (get) Token: 0x0601DB33 RID: 121651 RVA: 0x00A40B50 File Offset: 0x00A3ED50
		// (set) Token: 0x0601DB34 RID: 121652 RVA: 0x00A40B58 File Offset: 0x00A3ED58
		internal GridSerializer GridDataSerializer
		{
			get
			{
				return this.m_gridDataSerializer;
			}
			set
			{
				this.m_gridDataSerializer = value;
			}
		}

		// Token: 0x0601DB35 RID: 121653 RVA: 0x00A40B64 File Offset: 0x00A3ED64
		private void SetGridFilterState(SPGridSerializerGenerator SPGridSerializerGenerator)
		{
			int num = 1;
			foreach (string text in base.FilterOperations.Keys)
			{
				SPGridSerializerGenerator.FilterState[text] = base.FilterOperations[text].FilterValue;
				num++;
			}
		}

		// Token: 0x0601DB36 RID: 121654 RVA: 0x00A40BD8 File Offset: 0x00A3EDD8
		internal void EnsureJSonObject()
		{
			if (this.JsInitObject != null && this.m_gridDataSerializer != null)
			{
				return;
			}
			base.EnsureView();
			SPListItemCollection splistItemCollection = null;
			SPListNavigator splistNavigator = base.SingleDataSource.GetXPathNavigator() as SPListNavigator;
			if (splistNavigator != null)
			{
				splistItemCollection = splistNavigator.ListItems;
			}
			if (splistItemCollection != null)
			{
				this.m_gridSerializerGen = new SPGridSerializerGenerator(this.SPList, this.view, base.Web, true);
				if (this.ShouldRenderAsParentHierarchy)
				{
					this.m_gridSerializerGen.EnableHierarchy(this._hierarchyFields);
				}
				this.DataSourceItemCollection = splistItemCollection;
				this.m_gridSerializerGen.DataSourceItemCollection = this.DataSourceItemCollection;
				if (this.InGridFullRender)
				{
					this.m_gridSerializerGen.DataSource = (this._dataTable = this.DataSourceItemCollection.GetDataTableCore(DataTableFetchOptions.ForGridSerializer));
				}
				else if (this.ShouldRenderAsParentHierarchy)
				{
					this.m_gridSerializerGen.DataSource = (this._dataTable = this.DataSourceItemCollection.GetDataTableCore(DataTableFetchOptions.ForHierarchyInformation));
				}
				this.SetGridFilterState(this.m_gridSerializerGen);
				this.EnsureGridInitGenerator();
				Dictionary<string, object> dictionary = new Dictionary<string, object>
				{
					{
						"siteUrl",
						this._web.Url
					},
					{
						"viewCounter",
						XsltListViewWebPart._viewCounter
					},
					{ "spGrid", true },
					{ "showAddColumn", true },
					{ "bHidableColumns", false },
					{ "bMovableColumns", false }
				};
				if (this.DataSourceItemCollection != null)
				{
					dictionary["viewRowLimit"] = this.DataSourceItemCollection.Count;
					dictionary["totalItemCount"] = this.DataSourceItemCollection.Count;
				}
				this._gridInitGenerator.AdditionalInitProperties = dictionary;
				this.JsInitObject = this._gridInitGenerator.GetInitObject(base.Qualifier);
				if (base.Qualifier != null)
				{
					this._jsControllerInstanceName = this._gridInitGenerator.GetInstanceName(base.Qualifier);
				}
				this.m_gridDataSerializer = this.m_gridSerializerGen.CreateGridSerializer();
			}
		}

		// Token: 0x0601DB37 RID: 121655 RVA: 0x00A40DE0 File Offset: 0x00A3EFE0
		private void RegisterDelegateControlAdapter(string delegateControlId)
		{
			DelegateControl delegateControl = new DelegateControl();
			delegateControl.ControlId = delegateControlId;
			try
			{
				delegateControl.CreateChildControlsInternal();
				delegateControl.CallFormInitForChildren(new KeyValuePair<object, object>(this, base.Web.Site));
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(803164U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "Error when creating delegate control: " + ex.ToString());
			}
		}

		// Token: 0x0601DB38 RID: 121656 RVA: 0x00A40E54 File Offset: 0x00A3F054
		private void RegisterSearchAdapter()
		{
			this.RegisterDelegateControlAdapter(SPDataSourceView.searchControlId);
		}

		// Token: 0x0601DB39 RID: 121657 RVA: 0x00A40E61 File Offset: 0x00A3F061
		private void RegisterCalloutViewCount()
		{
			this.RegisterDelegateControlAdapter("CalloutUsage");
		}

		// Token: 0x170098AF RID: 39087
		// (get) Token: 0x0601DB3A RID: 121658 RVA: 0x00A40E70 File Offset: 0x00A3F070
		private bool IsSingleListView
		{
			get
			{
				if (!this.isSLVInited)
				{
					bool flag = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SingleListView);
					bool flag2 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeRibbonOneDrive);
					bool flag3 = SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AjaxFolderNav);
					bool flag4 = this.SPList != null && this.SPList.ParentWeb.WebTemplateId == 21 && this.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && this.View != null && (this.View.BaseViewID == null || this.View.BaseViewID.Equals("51", StringComparison.OrdinalIgnoreCase));
					bool flag5 = SPContext.Current != null && SPContext.Current.HasRemoteContext && SPContext.Current.Web != null && SPContext.Current.Web.WebTemplateId == 21;
					bool flag6 = !this.ShouldShowRibbon;
					this.isSingleListView = flag && flag2 && flag3 && (flag4 || flag5) && flag6;
					this.isSLVInited = true;
				}
				return this.isSingleListView;
			}
		}

		// Token: 0x0601DB3B RID: 121659 RVA: 0x00A40FA0 File Offset: 0x00A3F1A0
		private void SingleListViewPreRender()
		{
			if (this.SPList is SPDocumentLibrary)
			{
				CssRegistration.Register(this, "QCB.css", false, null);
			}
			ScriptLink.RegisterOnDemand(this.Page, "listview.js", false);
			ScriptLink.RegisterOnDemand(this.Page, "callout.js", false);
			ScriptLink.RegisterOnDemand(this.Page, "filePreview.js", false);
			this.RegisterDragDrop();
			this.RegisterMoveCopy();
			this.RegisterDlp();
			this.HandleRibbonVisibility();
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				ScriptLink.RegisterOnDemand(this.Page, "createsharedfolderdialog.js", false);
			}
			if (SPUtility.IsCompatibilityLevel15Up && this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
			{
				ScriptLink.RegisterOnDemand(this.Page, "mydocs.js", false);
			}
			SPRenderListDataParameters sprenderListDataParameters = new SPRenderListDataParameters();
			sprenderListDataParameters.RenderOptions = SPRenderListDataOptions.ContextInfo | SPRenderListDataOptions.ListData | SPRenderListDataOptions.ListSchema;
			SPRenderListDataOverrideParameters sprenderListDataOverrideParameters = new SPRenderListDataOverrideParameters();
			sprenderListDataOverrideParameters.View = this.View.ID.ToString();
			Stream stream = this.SPList.RenderListDataAsStream(sprenderListDataParameters, sprenderListDataOverrideParameters);
			StreamReader streamReader = new StreamReader(stream);
			string text = streamReader.ReadToEnd();
			string text2 = "if (typeof(_spPageContextInfo) != 'undefined') { _spPageContextInfo['isSLV'] = true; }";
			SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "IsSLV", text2);
			string text3 = string.Concat(new string[]
			{
				"\r\n                function RenderSLV()\r\n                {\r\n                    var wpq = '",
				SPHttpUtility.EcmaScriptStringLiteralEncode(base.Qualifier),
				"';\r\n                    var listData = JSON.parse('",
				SPHttpUtility.EcmaScriptStringLiteralEncode(text),
				"');\r\n                    var container = document.getElementById('SLVContainer_' + wpq);\r\n                    SingleListView.RenderListView(container, listData, wpq);\r\n                }\r\n                EnsureScriptFunc('listview.js', 'ListView', RenderSLV);\r\n            "
			});
			SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), "InitializeListViewRendering", text3);
		}

		// Token: 0x0601DB3C RID: 121660 RVA: 0x00A41129 File Offset: 0x00A3F329
		private void SingleListViewRender(HtmlTextWriter output)
		{
			output.AddAttribute("id", "SLVContainer_" + base.Qualifier);
			output.RenderBeginTag("div");
			output.RenderEndTag();
		}

		// Token: 0x170098B0 RID: 39088
		// (get) Token: 0x0601DB3D RID: 121661 RVA: 0x00A41158 File Offset: 0x00A3F358
		private bool IsODNextListView
		{
			get
			{
				bool flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.OneDriveNextListEverywhere, null);
				if (flag && SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "IsNext", SPRequestParameterSource.QueryString))
				{
					flag = SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "IsNext", SPRequestParameterSource.QueryString);
				}
				return flag;
			}
		}

		// Token: 0x0601DB3E RID: 121662 RVA: 0x00A411A4 File Offset: 0x00A3F3A4
		private void RegisterODNextListView()
		{
			this.odNextListViewContainerId = "ODNListView_" + base.Qualifier;
			string text = string.Format(CultureInfo.InvariantCulture, "\r\n                ModuleLink.loadManifest('ODBOneDriveControls', function() {{\r\n                  require(['local/ODBOneDriveControls'], function(odbOneDriveControls) {{\r\n                    odbOneDriveControls.instantiateListControl(document.getElementById('{0}'), '{1}', '{2}');\r\n                  }});\r\n                }});\r\n            ", new object[]
			{
				SPEncode.ScriptEncode(this.odNextListViewContainerId),
				SPEncode.ScriptEncode(base.ListUrlDirForContextInfo),
				SPEncode.ScriptEncode(this.View.ID.ToString())
			});
			SPPageContentManager.RegisterStartupScript(this.Page, this.Page.GetType(), "RegisterODNListView", text);
		}

		// Token: 0x0601DB3F RID: 121663 RVA: 0x00A41238 File Offset: 0x00A3F438
		private void ODNextListViewRender(HtmlTextWriter output)
		{
			output.AddAttribute("id", this.odNextListViewContainerId);
			output.RenderBeginTag("div");
			output.RenderEndTag();
		}

		// Token: 0x0601DB40 RID: 121664 RVA: 0x00A4125C File Offset: 0x00A3F45C
		protected override void OnInit(EventArgs e)
		{
			this.RegisterWebPartForLogging();
			base.OnInit(e);
		}

		// Token: 0x0601DB41 RID: 121665 RVA: 0x00A4126C File Offset: 0x00A3F46C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.IsODNextListView)
			{
				this.RegisterODNextListView();
				return;
			}
			base.OnPreRender(e);
			if (this.SPList != null && this.SPList.ID == SPContext.Current.ListId && this.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && this.Page != null && SPRibbon.GetCurrent(this.Page) != null)
			{
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeRibbonOneDrive))
				{
					SPReliabilityMonitorBase.WriteUsageTag(6902685U, "Deribboning flight is on.", null, default(Guid), null, null);
				}
				else
				{
					SPReliabilityMonitorBase.WriteUsageTag(6902686U, "Deribboning flight is off.", null, default(Guid), null, null);
				}
			}
			if (this.IsSingleListView)
			{
				this.SingleListViewPreRender();
				return;
			}
			this.EnsureChildControls();
			if (base.WebPartException != null)
			{
				return;
			}
			if (this.AllowGridMode)
			{
				bool flag = !SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized", SPRequestParameterSource.QueryString);
				if (!SPKillSwitch.IsActivated(XsltListViewWebPart.KillSwitchDelayedLoadJSGridCssRef, "09/16/2017", "KillSwitchDelayedLoadJSGridCssRef"))
				{
					flag = flag && !this.InGridMode;
				}
				CssRegistration.Register(this, JSGrid.CssRef, true, flag);
				ScriptLink.RegisterOnDemand(this.Page, "SPGantt.js", false);
				ScriptLink.RegisterOnDemand(this.Page, "datepicker.js", false);
				if (SPUtility.IsCompatibilityLevel15Up)
				{
					ScriptLink.RegisterOnDemand(this.Page, "clientforms.js", false);
					ScriptLink.RegisterOnDemand(this.Page, "clienttemplates.js", false);
					ScriptLink.RegisterOnDemand(this.Page, "clientpeoplepicker.js", false);
					ScriptLink.RegisterOnDemand(this.Page, "autofill.js", false);
				}
				ScriptLink.RegisterOnDemand(this.Page, "SP.UI.ComboBox.js", false);
				ScriptLink.RegisterOnDemand(this.Page, "SP.js", false);
				ScriptLink.RegisterOnDemand(this.Page, "SP.Runtime.js", false);
			}
			if (this.AllowGridMode || this.ShouldRenderAsParentHierarchy)
			{
				this.EnsureJSonObject();
			}
			JsApiManager.RegisterJsApiScript(this.Page, this.Context);
			if (this.InGridMode)
			{
				JsApiManager.RegisterApiOfType(ClientApi.SPGantt, this.Page);
			}
			if (base.PageComponent != null)
			{
				SPRibbon current = SPRibbon.GetCurrent(this.Page);
				if (current != null)
				{
					current.MakeListViewTabsAvailable(this.SPList, this.View);
					current.TrimById("Ribbon.List.GanttView");
					if (SPUtility.IsCompatibilityLevel15Up)
					{
						current.TrimById("Ribbon.Library.Datasheet");
						current.TrimById("Ribbon.List.Datasheet");
					}
					if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessFormsOverSPLists))
					{
						current.TrimById("Ribbon.List.CustomizeList.Controls.CustomizeFormInAccessButton");
					}
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AccessDeprecateIPFS) && base.Web.SiteSubscriptionSettingsCache.IsEnabled && base.Web.SiteSubscriptionSettingsCache.InfoPathFormBrowserDisabled)
					{
						current.TrimById("Ribbon.List.CustomizeList.Controls.btnCustomizeList2");
					}
					if (!this.ShouldRenderAsParentHierarchy)
					{
						current.TrimHierarchyControls();
					}
					if (this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.TasksWithTimelineAndHierarchy)
					{
						ScriptLink.RegisterOnDemand(this.Page, "SP.UI.Timeline.js", false);
						ScriptLink.RegisterOnDemand(this.Page, "hierarchytaskslist.js", false);
					}
				}
			}
			ScriptLink.RegisterOnDemand(this.Page, "SP.js", false);
			ScriptLink.RegisterOnDemand(this.Page, "core.js", SPUtility.ContextCompatibilityLevel < 15);
			ScriptLink.RegisterOnDemand(this.Page, "inplview.js", false);
			if (SPUtility.IsCompatibilityLevel15Up)
			{
				ScriptLink.RegisterOnDemand(this.Page, "createsharedfolderdialog.js", false);
			}
			if (this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.PictureLibrary && base.Web.UIVersion < 15)
			{
				ScriptLink.Register(this.Page, "imglib.js", true, false);
			}
			this.RegisterDragDrop();
			if (this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.AccessRequest)
			{
				SPRibbon current2 = SPRibbon.GetCurrent(this.Page);
				if (current2 != null)
				{
					if (!base.Web.DoesUserHavePermissions(SPBasePermissions.ManagePermissions))
					{
						current2.TrimById("Ribbon.AccessRequestsContextualGroup");
					}
					current2.TrimById("Ribbon.WebPartPage");
				}
			}
			if (this.FRegisterScriptBlock() && this.Page != null && !SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(XsltListViewWebPart), ListViewWebPart.strDocConvScriptBlockName))
			{
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(XsltListViewWebPart), ListViewWebPart.strDocConvScriptBlockName, ListViewWebPart.GenerateDocConvScriptBlock(base.Web, this.SPList));
			}
			if (base.AutoMode || (base.SingleDataSource != null && base.SingleDataSource._viewStyleId == "20"))
			{
				CssRegistration.Register(this, "forms.css");
			}
			if (base.AutoMode)
			{
				ScriptLink.Register(this, this.Page, "form.js", SPUtility.ContextCompatibilityLevel < 15);
				ScriptLink.Register(this, this.Page, "entityeditor.js", false);
			}
			if (this.ClientRender)
			{
				ScriptLink.Register(this, this.Page, "clienttemplates.js", false, false);
				ScriptLink.RegisterOnDemand(this.Page, "callout.js", false);
				this.RegisterSuiteExtensionsFile();
				foreach (object obj in this.fieldJSLinkUrls)
				{
					string text = (string)obj;
					ScriptLink.RegisterEachJSLink(this, this.Page, text);
				}
				if (!string.IsNullOrEmpty(base.JSLink))
				{
					ScriptLink.RegisterEachJSLink(this, this.Page, base.JSLink);
				}
				else if (this.view != null && !string.IsNullOrEmpty(this.view.JSLink))
				{
					ScriptLink.RegisterEachJSLink(this, this.Page, this.view.JSLink);
				}
				string text2 = "g_spPreFetchKeys.push('sharing.js');";
				if (this.bCalloutMenuSet)
				{
					text2 += "g_spPreFetchKeys.push('callout.js');";
					ScriptLink.RegisterOnDemand(this.Page, "filePreview.js", false);
				}
				SPPageContentManager.RegisterStartupScript(this.Page, this.Page.GetType(), this.ClientID + "_JsPrefetchScript", text2);
				if (this.InplaceSearchEnabled)
				{
					this.RegisterDelegateControlAdapter(SPDataSourceView.searchControlId);
				}
				if (string.Compare(this.SPList.TemplateFeatureId.ToString(), "0AC11793-9C2F-4CAC-8F22-33F93FAC18F2", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.RegisterDelegateControlAdapter(SPDataSourceView.AutoHostedBillingResourceBarControlId);
				}
				this.RegisterCalloutViewCount();
				if (SPContext.Current != null && (this.SPList is SPDocumentLibrary || this.SPList.BaseTemplate == SPListTemplateType.GenericList) && SPUtility.IsCompatibilityLevel15Up && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocumentLibraryQCB))
				{
					CssRegistration.Register(this, "QCB.css", false, null);
					this.HandleRibbonVisibility();
				}
				else if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized", SPRequestParameterSource.QueryString))
				{
					this.HandleRibbonVisibility();
				}
				this.RegisterMoveCopy();
				this.RegisterDlp();
			}
			if (SPUtility.IsCompatibilityLevel15Up && this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary)
			{
				ScriptLink.RegisterOnDemand(this.Page, "mydocs.js", false);
			}
			this.RegisterSuiteExtensionsFile();
			if (base.WebPartManager != null && base.WebPartManager.WebParts.Count > 1)
			{
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("WebPart Count", base.WebPartManager.WebParts.Count);
				SPReliabilityMonitorBase.WriteUsageTag(9027788U, "OneDrive custom webpart counts", null, default(Guid), dictionary, null);
			}
			if (SPUtility.IsCompatibilityLevel15Up && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive) && this.SPList != null && this.SPList is SPDocumentLibrary)
			{
				ScriptLink.RegisterOnDemand(this.Page, "mountpoint.js", false);
			}
			if (SPContext.Current != null && this.IsDeribboned)
			{
				this.RegisterSyncButtonPopupScript();
			}
		}

		// Token: 0x0601DB42 RID: 121666 RVA: 0x00A41A04 File Offset: 0x00A3FC04
		private void RegisterSyncButtonPopupScript()
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocumentLibraryQCB))
			{
				ScriptLink.RegisterOnDemand(this.Page, "offline.js", false);
				string text = "\r\n                var g_syncButtonUsePopup = {0};\r\n                ";
				SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), this.ClientID, string.Format(CultureInfo.InvariantCulture, text, new object[] { (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SyncOfflinePopup)) ? "true" : "false" }));
			}
		}

		// Token: 0x0601DB43 RID: 121667 RVA: 0x00A41A8E File Offset: 0x00A3FC8E
		private void RegisterSuiteExtensionsFile()
		{
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.FileExtensionControls, null) && SPGlobal.IsSPO && SPUtility.IsCompatibilityLevel15Up && this.SPList.BaseType == SPBaseType.DocumentLibrary)
			{
				ScriptLink.RegisterOnDemand(this.Page, "online/scripts/SuiteExtensions.js", false);
			}
		}

		// Token: 0x170098B1 RID: 39089
		// (get) Token: 0x0601DB44 RID: 121668 RVA: 0x00A41ACA File Offset: 0x00A3FCCA
		// (set) Token: 0x0601DB45 RID: 121669 RVA: 0x00A41AD2 File Offset: 0x00A3FCD2
		private bool IsDeribboned { get; set; }

		// Token: 0x0601DB46 RID: 121670 RVA: 0x00A41ADC File Offset: 0x00A3FCDC
		private void HandleRibbonVisibility()
		{
			if (!this.IsRibbonVisibilityRelevant())
			{
				return;
			}
			bool flag = false;
			this.IsDeribboned = true;
			if (!this.ShouldShowRibbon)
			{
				SPRibbon current = SPRibbon.GetCurrent(this.Page);
				if (current != null)
				{
					SPReliabilityMonitorBase.WriteUsageTag(6902687U, "Hiding ribbon.", null, default(Guid), null, null);
					ULS.SendTraceTag(6157143U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Hiding ribbon.");
					current.Visible = false;
					current.HideRibbonRow(this.Page);
					flag = true;
				}
			}
			else
			{
				SPReliabilityMonitorBase.WriteUsageTag(6902688U, "Showing ribbon.", null, default(Guid), null, null);
				ULS.SendTraceTag(6157146U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Showing ribbon.");
				this.IsDeribboned = false;
			}
			SPPageContentManager.RegisterStartupScript(this.Page, this.Page.GetType(), "PageIsDeRibboned", string.Format(CultureInfo.InvariantCulture, "var g_pageIsDeRibboned = {0};", new object[] { flag ? "true" : "false" }));
			this.AddShowHideRibbonButtonToSiteActions(flag);
		}

		// Token: 0x0601DB47 RID: 121671 RVA: 0x00A41BE4 File Offset: 0x00A3FDE4
		private bool IsRibbonVisibilityRelevant()
		{
			return (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeRibbonOneDrive) && this.SPList != null && this.SPList.ID == SPContext.Current.ListId && this.SPList.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary && this.Page != null && SPRibbon.GetCurrent(this.Page) != null) || SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "Minimized", SPRequestParameterSource.QueryString);
		}

		// Token: 0x0601DB48 RID: 121672 RVA: 0x00A41C64 File Offset: 0x00A3FE64
		private void RegisterDragDrop()
		{
			if (base.Web.UIVersion >= 15 && this.SPList is SPDocumentLibrary && this.SPList.BaseTemplate != SPListTemplateType.WebPageLibrary && !(this.Page is WebPartMobilePage) && (!this.IsFilePickerModeEnabled || !this.IsFilePickerMode))
			{
				ScriptLink.RegisterOnDemand(this.Page, "DragDrop.js", false);
				ScriptManager.RegisterStartupScript(this.Page, this.Page.GetType(), this.ClientID + "_JsDragUploadInitScript", this.DragUploadInitScript, true);
			}
		}

		// Token: 0x0601DB49 RID: 121673 RVA: 0x00A41CF8 File Offset: 0x00A3FEF8
		private void RegisterMoveCopy()
		{
			if (SPContext.Current != null && this.SPList is SPDocumentLibrary && SPUtility.IsCompatibilityLevel15Up && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DocumentLibraryMoveCopy))
			{
				ULS.SendTraceTag(6899296U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Verbose, "Registering CSS for Move/Copy Feature");
				CssRegistration.Register(this, "movecopy.css", false, true);
				ScriptLink.RegisterOnDemand(this.Page, "movecopy.js", false);
			}
		}

		// Token: 0x0601DB4A RID: 121674 RVA: 0x00A41D68 File Offset: 0x00A3FF68
		private void RegisterDlp()
		{
			if (SPUtility.IsCompatibilityLevel15Up && this.SPList is SPDocumentLibrary && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DLPPolicyTipDialog))
			{
				ScriptLink.RegisterOnDemand(this.Page, "dlp.js", false);
				ScriptLink.RegisterOnDemand(this.Page, "SP.DateTimeUtil.js", false);
			}
		}

		// Token: 0x0601DB4B RID: 121675 RVA: 0x00A41DBC File Offset: 0x00A3FFBC
		private void AddShowHideRibbonButtonToSiteActions(bool ribbonIsHidden)
		{
			SiteActions current = SiteActions.GetCurrent(this.Page);
			if (current != null)
			{
				current.AddMenuItem("MenuItem_" + (ribbonIsHidden ? "Show" : "Hide") + "Ribbon", WebPartPageResource.GetString(ribbonIsHidden ? "siteactions_showribbon" : "siteactions_hideribbon"), SPUtility.GetImageUrlWithRevision(SPUtility.MakeLayoutsUrl("images/" + (ribbonIsHidden ? "ribbonshowhh.png" : "ribbonhidehh.png"), null, false)), WebPartPageResource.GetString(ribbonIsHidden ? "siteactions_showribbondescription" : "siteactions_hideribbondescription"), null, "STSNavigate(StURLSetVar2(ajaxNavigate.get_href(), 'ShowRibbon', '" + (ribbonIsHidden ? "true" : "false") + "'));");
			}
		}

		// Token: 0x170098B2 RID: 39090
		// (get) Token: 0x0601DB4C RID: 121676 RVA: 0x00A41E6C File Offset: 0x00A4006C
		private bool ShouldShowRibbon
		{
			get
			{
				if (!this.IsRibbonVisibilityRelevant())
				{
					return true;
				}
				if (SPRequestParameterUtility.HasParameter(HttpContext.Current.Request, "ShowRibbon", SPRequestParameterSource.QueryString))
				{
					bool value = SPRequestParameterUtility.GetValue<bool>(HttpContext.Current.Request, "ShowRibbon", SPRequestParameterSource.QueryString);
					if (value)
					{
						SPReliabilityMonitorBase.WriteUsageTag(6157144U, "User requested to show the ribbon", null, default(Guid), null, null);
					}
					else
					{
						SPReliabilityMonitorBase.WriteUsageTag(6157145U, "User requested to hide the ribbon", null, default(Guid), null, null);
					}
					string text = (value ? "1" : "0");
					HttpCookieCollection cookies = HttpContext.Current.Response.Cookies;
					HttpCookie httpCookie = cookies[XsltListViewWebPart.ShowRibbonCookieName];
					httpCookie.Value = text;
					httpCookie.Expires = DateTime.Now.AddYears(1);
					return value;
				}
				HttpCookie httpCookie2 = HttpContext.Current.Request.Cookies[XsltListViewWebPart.ShowRibbonCookieName];
				return httpCookie2 != null && httpCookie2.Value == "1";
			}
		}

		// Token: 0x170098B3 RID: 39091
		// (get) Token: 0x0601DB4D RID: 121677 RVA: 0x00A41F6F File Offset: 0x00A4016F
		// (set) Token: 0x0601DB4E RID: 121678 RVA: 0x00A41F77 File Offset: 0x00A40177
		internal SPListItemCollection DataSourceItemCollection { get; set; }

		// Token: 0x0601DB4F RID: 121679 RVA: 0x00A41F80 File Offset: 0x00A40180
		private bool FRegisterScriptBlock()
		{
			this.EnsureList();
			return this._splist != null && base.Web != null && this._splist.BaseType == SPBaseType.DocumentLibrary && base.Web.Site.WebApplication.DocumentConversionsEnabled;
		}

		// Token: 0x0601DB50 RID: 121680 RVA: 0x00A41FC0 File Offset: 0x00A401C0
		internal void ResolveAutoMode()
		{
			if (!base.AutoMode)
			{
				if (this.view != null)
				{
					base.AutoMode = !string.IsNullOrEmpty(this.view.InlineEdit);
				}
				else if (this.ListViewXmlDom != null)
				{
					XmlNode xmlNode = this.ListViewXmlDom.SelectSingleNode("InlineEdit");
					base.AutoMode = xmlNode != null;
				}
			}
			if (this.InlineEdit)
			{
				base.ParameterValues.Set("InlineEdit", BaseXsltListWebPart.XslOneString);
				if (this._postbackParams != null)
				{
					string at = this._postbackParams.GetAt("dvt_form_key");
					if (at != null)
					{
						base.ParameterValues.Set("dvt_form_key", at);
					}
				}
				this.AsyncRefresh = this.CanAsyncRefresh;
			}
		}

		// Token: 0x170098B4 RID: 39092
		// (get) Token: 0x0601DB51 RID: 121681 RVA: 0x00A42078 File Offset: 0x00A40278
		internal bool InlineEdit
		{
			get
			{
				if (base.AutoMode && (this.view == null || !this.view.IsGroupRender))
				{
					XmlNode xmlNode = this.ListViewXmlDom.SelectSingleNode("ViewStyle");
					if (xmlNode == null || xmlNode.Attributes["ID"] == null || string.IsNullOrEmpty(xmlNode.Attributes["ID"].Value))
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x0601DB52 RID: 121682 RVA: 0x00A420E7 File Offset: 0x00A402E7
		protected internal override void RegisterFilterCallback()
		{
			this.ResolveAutoMode();
			if (this.NoAJAX)
			{
				base.RegisterFilterCallback();
			}
		}

		// Token: 0x170098B5 RID: 39093
		// (get) Token: 0x0601DB53 RID: 121683 RVA: 0x00A420FD File Offset: 0x00A402FD
		internal bool CanAsyncRefresh
		{
			get
			{
				return !this.hasAdvancedField;
			}
		}

		// Token: 0x170098B6 RID: 39094
		// (get) Token: 0x0601DB54 RID: 121684 RVA: 0x00A42108 File Offset: 0x00A40308
		private bool NoAJAX
		{
			get
			{
				return (this.SPList != null && this.SPList.HasExternalDataSource && !this.ClientRender) || this.view == null || this.AsyncRefresh || (this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.PictureLibrary && base.Web.UIVersion < 15);
			}
		}

		// Token: 0x0601DB55 RID: 121685 RVA: 0x00A4216C File Offset: 0x00A4036C
		internal override void ApplyPagingParams()
		{
			if (this.NoAJAX)
			{
				base.ApplyPagingParams();
			}
		}

		// Token: 0x0601DB56 RID: 121686 RVA: 0x00A4217C File Offset: 0x00A4037C
		internal void AddInTypeInfoIntoViewXml(XmlNode viewXml)
		{
			IDataSource dataSource = this.GetDataSource();
			if (dataSource != null)
			{
				this.AddInFieldSchema(viewXml.SelectNodes("ViewFields/FieldRef"), this.SPList);
				this.AddInFieldSchema(viewXml.SelectNodes("Query/GroupBy/FieldRef"), this.SPList);
				this.AddInFieldSchema(viewXml.SelectNodes("Query/Where/*/FieldRef"), this.SPList);
				if (!string.IsNullOrEmpty(base.GroupName))
				{
					this.AddInFieldSchema(viewXml.SelectNodes("Query/OrderBy/FieldRef[@Name='" + base.GroupName + "']"), this.SPList);
				}
				if (this._rowProviderConnectedCount > 0 && this.SPList.HasExternalDataSource)
				{
					XmlNode xmlNode = viewXml.SelectSingleNode("ViewFields");
					XmlNode xmlNode2 = viewXml.OwnerDocument.CreateElement("FieldRef");
					SPField.AddAttributeNode(xmlNode2, "Name", "SelectTitle");
					SPField.AddAttributeNode(xmlNode2, "DisplayName", "");
					SPField.AddAttributeNode(xmlNode2, "ID", "b1f7969b-ea65-42e1-8b54-b588292635f2");
					SPField.AddAttributeNode(xmlNode2, "Type", "Computed");
					SPField.AddAttributeNode(xmlNode2, "FieldType", "Computed");
					SPField.AddAttributeNode(xmlNode2, "ReadOnly", "TRUE");
					SPField.AddAttributeNode(xmlNode2, "Hidden", "TRUE");
					SPField.AddAttributeNode(xmlNode2, "CanToggleHidden", "TRUE");
					SPField.AddAttributeNode(xmlNode2, "Sortable", "FALSE");
					SPField.AddAttributeNode(xmlNode2, "Filterable", "FALSE");
					xmlNode.InsertBefore(xmlNode2, xmlNode.FirstChild);
				}
			}
		}

		// Token: 0x0601DB57 RID: 121687 RVA: 0x00A422F8 File Offset: 0x00A404F8
		internal void SetShowWebPart(out StringBuilder sb)
		{
			sb = null;
			if (base.ParameterValues.Collection["PageView"] != null)
			{
				sb = new StringBuilder();
				sb.Append("&PageView=");
				sb.Append(SPEncode.UrlEncode((string)base.ParameterValues.Collection["PageView"]));
			}
			if (base.ParameterValues.Collection["ShowWebPart"] != null)
			{
				if (sb == null)
				{
					sb = new StringBuilder();
				}
				sb.Append("&ShowWebPart=");
				sb.Append(SPEncode.UrlEncode((string)base.ParameterValues.Collection["ShowWebPart"]));
			}
		}

		// Token: 0x170098B7 RID: 39095
		// (get) Token: 0x0601DB58 RID: 121688 RVA: 0x00A423B0 File Offset: 0x00A405B0
		internal string CurrentFilterOperationsQString
		{
			get
			{
				string text = string.Empty;
				if (base.FilterOperations.Count > 0 || !string.IsNullOrEmpty(this.AdditionalQueryString))
				{
					text = FilterOperation.EncodeAsQstring(base.FilterOperations, false);
					if (string.IsNullOrEmpty(text))
					{
						text = this.AdditionalQueryString;
					}
					else
					{
						text = text + "&" + this.AdditionalQueryString;
					}
				}
				return text;
			}
		}

		// Token: 0x170098B8 RID: 39096
		// (get) Token: 0x0601DB59 RID: 121689 RVA: 0x00A42410 File Offset: 0x00A40610
		internal string CurrentMultiFilterQString
		{
			get
			{
				string text = string.Empty;
				if (base.FilterOperations.Count > 0)
				{
					text = FilterOperation.EncodeAsQstring(base.FilterOperations, true);
				}
				return text;
			}
		}

		// Token: 0x170098B9 RID: 39097
		// (get) Token: 0x0601DB5A RID: 121690 RVA: 0x00A4243F File Offset: 0x00A4063F
		private string ClientRenderContainerId
		{
			get
			{
				return base.Qualifier;
			}
		}

		// Token: 0x170098BA RID: 39098
		// (get) Token: 0x0601DB5B RID: 121691 RVA: 0x00A42447 File Offset: 0x00A40647
		private string ClientRenderSchemaDataVar
		{
			get
			{
				return base.Qualifier + "SchemaData";
			}
		}

		// Token: 0x170098BB RID: 39099
		// (get) Token: 0x0601DB5C RID: 121692 RVA: 0x00A42459 File Offset: 0x00A40659
		private string ClientRenderListDataVar
		{
			get
			{
				return base.Qualifier + "ListData";
			}
		}

		// Token: 0x170098BC RID: 39100
		// (get) Token: 0x0601DB5D RID: 121693 RVA: 0x00A4246C File Offset: 0x00A4066C
		internal string TemplateType
		{
			get
			{
				return Convert.ToInt32(this.SPList.BaseTemplate, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170098BD RID: 39101
		// (get) Token: 0x0601DB5E RID: 121694 RVA: 0x00A424A0 File Offset: 0x00A406A0
		internal string OfficialFileNames
		{
			get
			{
				string text;
				OfficialFile.GetOfficialFileNames(base.Web.Site.WebApplication, out text);
				return SPHttpUtility.EcmaScriptStringLiteralEncode(text);
			}
		}

		// Token: 0x170098BE RID: 39102
		// (get) Token: 0x0601DB5F RID: 121695 RVA: 0x00A424CC File Offset: 0x00A406CC
		internal int ViewCounter
		{
			get
			{
				if (this.m_viewCounter == null)
				{
					if (this.AsyncRefresh || (this.Page != null && this.Page.IsPostBack))
					{
						if ((this.Page != null && !this.Page.IsPostBack) || this.ViewState["_viewCounter"] == null)
						{
							this.m_viewCounter = new int?((this._viewCount >= 0) ? this._viewCount : XsltListViewWebPart._viewCounter);
							this.ViewState["_viewCounter"] = ((this._viewCount >= 0) ? this._viewCount : XsltListViewWebPart._viewCounter);
							XsltListViewWebPart._viewCounter++;
						}
						else
						{
							this.m_viewCounter = new int?((int)this.ViewState["_viewCounter"]);
						}
					}
					else
					{
						this.m_viewCounter = new int?((this._viewCount >= 0) ? this._viewCount : XsltListViewWebPart._viewCounter);
						this.ViewState["_viewCounter"] = ((this._viewCount >= 0) ? this._viewCount : XsltListViewWebPart._viewCounter);
						XsltListViewWebPart._viewCounter++;
					}
				}
				return this.m_viewCounter.Value;
			}
		}

		// Token: 0x170098BF RID: 39103
		// (get) Token: 0x0601DB60 RID: 121696 RVA: 0x00A42614 File Offset: 0x00A40814
		internal int RegionalSettingsTimeZoneBias
		{
			get
			{
				SPRegionalSettings spregionalSettings;
				if (SPContext.Current != null)
				{
					spregionalSettings = SPContext.Current.RegionalSettings;
				}
				else if (base.Web.CurrentUser != null && base.Web.CurrentUser.RegionalSettings != null)
				{
					spregionalSettings = base.Web.CurrentUser.RegionalSettings;
				}
				else
				{
					spregionalSettings = base.Web.RegionalSettings;
				}
				return spregionalSettings.TimeZone.Information.Bias;
			}
		}

		// Token: 0x170098C0 RID: 39104
		// (get) Token: 0x0601DB61 RID: 121697 RVA: 0x00A42686 File Offset: 0x00A40886
		private XsltListViewWebPart.NewWOPIDocumentInfo WOPIInfo
		{
			get
			{
				if (this.m_WOPIInfo == null)
				{
					this.m_WOPIInfo = new XsltListViewWebPart.NewWOPIDocumentInfo(this.SPList, base.Web, base.RootFolder, this.m_hasEffectiveList ? this.m_realWeb : null);
				}
				return this.m_WOPIInfo;
			}
		}

		// Token: 0x170098C1 RID: 39105
		// (get) Token: 0x0601DB62 RID: 121698 RVA: 0x00A426C4 File Offset: 0x00A408C4
		internal bool NewWOPIDocumentEnabled
		{
			get
			{
				return this.WOPIInfo.NewWOPIDocumentEnabled;
			}
		}

		// Token: 0x170098C2 RID: 39106
		// (get) Token: 0x0601DB63 RID: 121699 RVA: 0x00A426D1 File Offset: 0x00A408D1
		internal string NewWOPIDocumentUrl
		{
			get
			{
				return this.WOPIInfo.NewWOPIDocumentUrl;
			}
		}

		// Token: 0x170098C3 RID: 39107
		// (get) Token: 0x0601DB64 RID: 121700 RVA: 0x00A426DE File Offset: 0x00A408DE
		internal XsltListViewWebPart.WOPIDocumentTypes NewWOPIDocumentTypes
		{
			get
			{
				return this.WOPIInfo.NewWOPIDocumentTypes;
			}
		}

		// Token: 0x170098C4 RID: 39108
		// (get) Token: 0x0601DB65 RID: 121701 RVA: 0x00A426EC File Offset: 0x00A408EC
		internal bool CanShareLinkForNewDocument
		{
			get
			{
				if (this.SPList.DoesUserHavePermissions(SPBasePermissions.EditListItems))
				{
					using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ManagePermissions | SPBasePermissions.EnumeratePermissions))
					{
						return this.SPList.CanManageSharingLinkForNewDocument(true, !string.IsNullOrWhiteSpace(base.RootFolder));
					}
					return false;
				}
				return false;
			}
		}

		// Token: 0x0601DB66 RID: 121702 RVA: 0x00A42754 File Offset: 0x00A40954
		protected override void ModifyXsltArgumentList(ArgumentClassWrapper argList)
		{
			if (this.ListViewXmlDom == null || this.SPList == null)
			{
				return;
			}
			argList.AddParameter("ClientRender", string.Empty, this.ClientRender ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			argList.AddParameter("ForRenderListData", string.Empty, this.renderForRenderListData ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			if (this.ClientRender && !string.IsNullOrEmpty(base.Qualifier))
			{
				argList.AddParameter("ContainerId", string.Empty, this.ClientRenderContainerId);
				argList.AddParameter("ListData", string.Empty, this.ClientRenderListDataVar);
				argList.AddParameter("SchemaData", string.Empty, this.ClientRenderSchemaDataVar);
			}
			XmlNode listViewXmlDom = this.ListViewXmlDom;
			if (this.IsGhosted && !this.UseSchemaXmlToolbar && this.ToolbarControl != null)
			{
				argList.AddParameter("IsGhosted", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			argList.AddParameter("ViewCounter", string.Empty, this.ViewCounter);
			XmlNode xmlNode = listViewXmlDom.SelectSingleNode("List");
			if (xmlNode != null)
			{
				listViewXmlDom.RemoveChild(xmlNode);
			}
			xmlNode = listViewXmlDom.OwnerDocument.CreateElement("List");
			xmlNode = listViewXmlDom.AppendChild(xmlNode);
			SPField.AddAttributeNode(xmlNode, "Direction", this.SPList.Direction);
			SPField.AddAttributeNode(xmlNode, "TemplateType", this.TemplateType);
			SPField.AddAttributeNode(xmlNode, "title", this.SPList.Title);
			SPField.AddAttributeNode(xmlNode, "description", this.SPList.Description);
			SPField.AddAttributeNode(xmlNode, "basetype", Convert.ToInt32(this.SPList.BaseType, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
			if (this.view == null || this.view.BaseViewID == "0")
			{
				string text = 0.ToString(CultureInfo.InvariantCulture);
				string text2 = string.Concat(new string[]
				{
					base.Web.Url,
					"/",
					SPUtility.GetLayoutsFolder(base.Web),
					"/listform.aspx?ListId=",
					SPHttpUtility.UrlKeyValueEncode(this.SPList.InternalName),
					"&PageType=",
					text
				});
				SPField.AddAttributeNode(xmlNode, "defaultviewurl", SPHttpUtility.UrlPathEncodeEx(text2, true));
			}
			SPField.AddAttributeNode(xmlNode, "RootFolder", SPEncode.UrlEncode(base.RootFolder));
			SPField.AddAttributeNode(xmlNode, "version", this.SPList.Version.ToString(CultureInfo.InvariantCulture));
			SPField.AddAttributeNode(xmlNode, "name", this.SPList.InternalName);
			int lcid = Thread.CurrentThread.CurrentUICulture.LCID;
			this.AddInTypeInfoIntoViewXml(listViewXmlDom);
			int num = 0;
			int num2 = 0;
			if (this.rowCountParam != null && !string.IsNullOrEmpty(this.rowCountParam.DefaultValue))
			{
				num = Convert.ToInt32(this.rowCountParam.DefaultValue, CultureInfo.InvariantCulture);
			}
			if (num <= 0 && this._dataNavigator is SPListNavigator)
			{
				num = ((SPListNavigator)this._dataNavigator).RowCount;
				if (this.SPList.BaseTemplate == SPListTemplateType.DiscussionBoard && this.view != null && this.view.IncludeRootFolder)
				{
					num--;
				}
			}
			if (num2 == 0 && this.view != null && this.view.BaseViewID == "0")
			{
				XmlNode xmlNode2 = listViewXmlDom.SelectSingleNode("RowLimit");
				if (xmlNode2 != null && !int.TryParse(xmlNode2.InnerText, out num2))
				{
					num2 = 0;
				}
			}
			argList.AddParameter(DataFormWebPart.DVT_ROWCOUNT, string.Empty, num);
			XmlNode namedItem = listViewXmlDom.Attributes.GetNamedItem("BaseViewID");
			if (((this.ClientRender && (this.view == null || this.view.JSLink == "clienttemplates.js")) || (this._singleDataSource != null && !string.IsNullOrEmpty(this._singleDataSource._viewStyleId))) && namedItem != null && namedItem.Value == "0")
			{
				namedItem.Value = "1";
			}
			if (this.view != null)
			{
				if (this.view.TabularView && this.view.BaseViewID != "0")
				{
					argList.AddParameter("TabularView", string.Empty, BaseXsltListWebPart.XslOneString);
				}
				else
				{
					argList.AddParameter("TabularView", string.Empty, BaseXsltListWebPart.XslZeroString);
				}
			}
			else
			{
				XmlNode namedItem2 = listViewXmlDom.Attributes.GetNamedItem("TabularView");
				if (namedItem2 != null && string.Compare(namedItem2.Value, "FALSE", StringComparison.OrdinalIgnoreCase) == 0)
				{
					argList.AddParameter("TabularView", string.Empty, BaseXsltListWebPart.XslZeroString);
				}
				else if (namedItem != null && namedItem.Value == "0")
				{
					argList.AddParameter("TabularView", string.Empty, BaseXsltListWebPart.XslZeroString);
				}
				else
				{
					argList.AddParameter("TabularView", string.Empty, BaseXsltListWebPart.XslOneString);
				}
			}
			argList.AddParameter("NavigateForFormsPages", string.Empty, this.SPList.NavigateForFormsPages ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			argList.AddParameter("AllowGridMode", string.Empty, this.AllowGridMode ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			argList.AddParameter("InGridMode", string.Empty, this.InGridMode ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			argList.AddParameter("InGridFullRender", string.Empty, this.InGridFullRender ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			argList.AddParameter("BasePermissions", string.Empty, this.BasePermissionsForContextInfo);
			SPUser currentUser = base.Web.CurrentUser;
			argList.AddParameter("CurrentUserIsSiteAdmin", string.Empty, (currentUser != null && currentUser.IsSiteAdmin) ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			argList.AddParameter("IsAppWeb", string.Empty, base.Web.IsAppWeb ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			if (!this.GroupCollapse)
			{
				argList.AddParameter("NoGroupCollapse", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			if (this.view != null)
			{
				string text3;
				if (this.SPList.DefaultItemOpen == DefaultItemOpen.Browser)
				{
					text3 = BaseXsltListWebPart.XslOneString;
				}
				else
				{
					text3 = BaseXsltListWebPart.XslZeroString;
				}
				SPField.AddAttributeNode(xmlNode, "itemcount", this.SPList.ItemCount.ToString(CultureInfo.InvariantCulture));
				if (this.view.BaseViewID != "0")
				{
					SPField.AddAttributeNode(xmlNode, "moderatedlist", this.SPList.EnableModeration ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
					SPField.AddAttributeNode(xmlNode, "SendToLocationName", SPHttpUtility.EcmaScriptStringLiteralEncode(this.SPList.SendToLocationName));
					SPField.AddAttributeNode(xmlNode, "SendToLocationUrl", SPHttpUtility.EcmaScriptStringLiteralEncode(this.SPList.SendToLocationUrl));
					SPField.AddAttributeNode(xmlNode, "WriteSecurity", this.SPList.WriteSecurity.ToString(CultureInfo.InvariantCulture));
					SPField.AddAttributeNode(xmlNode, "EnableMinorVersions", this.SPList.EnableMinorVersions ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
					SPField.AddAttributeNode(xmlNode, "VersioningEnabled", this.SPList.EnableVersioning ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
					SPField.AddAttributeNode(xmlNode, "ForceCheckout", this.SPList.ForceCheckout ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
					SPField.AddAttributeNode(xmlNode, "WorkflowsAssociated", this.SPList.WorkflowsAssociated ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
					if (this._singleDataSource != null && SPView.IsViewIdFreeForm(this._singleDataSource._viewStyleId))
					{
						argList.AddParameter("FreeForm", string.Empty, 1);
					}
				}
				else if (num2 > 0)
				{
					argList.AddParameter("RowLimit", string.Empty, num2);
				}
				SPField.AddAttributeNode(xmlNode, "DefaultItemOpen", text3);
				if (this.SPList.IrmEnabled && (SPUtility.ContextCompatibilityLevel < 15 || SPWOPIHost.IsWacDisabledDueToIrm(this.SPList)))
				{
					SPField.AddAttributeNode(xmlNode, "IRMEnabled", BaseXsltListWebPart.XslOneString);
				}
			}
			if (this.SPList.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems))
			{
				argList.AddParameter("ListRight_AddListItems", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			if (this.ClientRender && !this.DisableViewSelectorMenu)
			{
				if (this.UseFullPivotViewSelector)
				{
					argList.AddParameter("RenderViewSelectorPivotMenu", string.Empty, "True");
					JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
					string text4 = javaScriptSerializer.Serialize(this.ViewSelectorPivot.ViewPivotOptions);
					argList.AddParameter("ViewSelectorPivotMenuOptions", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(text4));
				}
				else
				{
					argList.AddParameter("RenderViewSelectorPivotMenuAsync", string.Empty, "True");
				}
			}
			if (this.ClientRender && !this.DisableSaveAsNewViewButton)
			{
				argList.AddParameter("RenderSaveAsNewViewButton", string.Empty, "True");
			}
			if (this.SPList.HasExternalDataSource)
			{
				argList.AddParameter("ExternalDataListPermissions", string.Empty, "0x" + ((ulong)this.SPList.EffectiveBasePermissionsForUI).ToString("x"));
				if (this._dataNavigator is SPListNavigator)
				{
					argList.AddParameter("RowTotalCount", string.Empty, ((SPListNavigator)this._dataNavigator).RowCount);
				}
			}
			argList.AddParameter("NoAJAX", string.Empty, this.NoAJAX ? BaseXsltListWebPart.XslOneString : "");
			argList.AddParameter("HasTitleField", string.Empty, this.hasTitleField ? BaseXsltListWebPart.XslOneString : "");
			if (this.view != null && this.view.BaseViewID == "3" && this.TemplateType == "102")
			{
				argList.AddParameter("NoCTX", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			if (this.ecbmode)
			{
				argList.AddParameter("EcbMode", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			argList.AddParameter("MasterVersion", string.Empty, base.Web.UIVersion);
			if (this.SPList.HasRelatedCascadeLists == true)
			{
				argList.AddParameter("HasRelatedCascadeLists", string.Empty, 1);
			}
			if (this.view != null && this.view.IsGroupRender)
			{
				argList.AddParameter("GroupingRender", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			if (!this.IsModernUI)
			{
				SPField.AddAttributeNode(xmlNode, "RecycleBinEnabled", base.Web.Site.WebApplication.RecycleBinEnabled ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				SPField.AddAttributeNode(xmlNode, "ExternalDataList", this.SPList.HasExternalDataSource ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				SPField.AddAttributeNode(xmlNode, "OfficialFileName", SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.WebApplication.OfficialFileName));
				SPField.AddAttributeNode(xmlNode, "OfficialFileNames", this.OfficialFileNames);
				SPField.AddAttributeNode(xmlNode, "PortalUrl", base.Web.Site.PortalUrl);
			}
			if (this.SPList.EnableSyndication)
			{
				SPField.AddAttributeNode(xmlNode, "EnableSyndication", BaseXsltListWebPart.XslOneString);
			}
			if (SPPageManager.BrowserAlertsEnabled())
			{
				argList.AddParameter("EnableAlert", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			if (this.SPList is SPDocumentLibrary)
			{
				SPDocumentLibrary spdocumentLibrary = (SPDocumentLibrary)this.SPList;
				SPField.AddAttributeNode(xmlNode, "templateurl", base.Web.Url + "/" + spdocumentLibrary.DocumentTemplateUrl);
				argList.AddParameter("IsDocLib", string.Empty, BaseXsltListWebPart.XslOneString);
				SPField.AddAttributeNode(xmlNode, "webimagewidth", spdocumentLibrary.WebImageWidth.ToString(CultureInfo.InvariantCulture));
				SPField.AddAttributeNode(xmlNode, "webimageheight", spdocumentLibrary.WebImageHeight.ToString(CultureInfo.InvariantCulture));
				SPField.AddAttributeNode(xmlNode, "thumbnailsize", spdocumentLibrary.ThumbnailSize.ToString(CultureInfo.InvariantCulture));
				if (base.Web.DocumentLibraryCalloutOfficeWebAppPreviewersDisabled)
				{
					argList.AddParameter("DocumentLibraryCalloutOfficeWebAppPreviewersDisabled", string.Empty, 1);
				}
			}
			if (this.SPList.BaseType == SPBaseType.Survey)
			{
				SPField.AddAttributeNode(xmlNode, "created", SPFieldDateTime.GetFieldValueAsHtml(this.SPList.Created, base.Web, SPDateFormat.DateTime).Trim());
			}
			SPField.AddAttributeNode(xmlNode, "enablecontenttypes", this.SPList.ContentTypesEnabled ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			IDataSource dataSource = this.GetDataSource();
			if (num == 0 && dataSource != null && base.FilterOperations.Count > 0)
			{
				argList.AddParameter("dvt_HasFilter", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			string currentFilterOperationsQString = this.CurrentFilterOperationsQString;
			if (!string.IsNullOrEmpty(currentFilterOperationsQString))
			{
				argList.AddParameter("OverrideFilterQstring", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(currentFilterOperationsQString));
			}
			if (this.AddServerFilterOperationHash)
			{
				argList.AddParameter("AddServerFilterOperationHash", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			if (this.Page != null && this.Page.IsPostBack)
			{
				argList.AddParameter("IsPostBack", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			if (this.ManualRefresh && argList.GetParameter("ManualRefresh", string.Empty) == null)
			{
				argList.AddParameter("ManualRefresh", string.Empty, "True");
			}
			if (this._asyncDelayed)
			{
				if (!this.ClientRender)
				{
					argList.AddParameter("RenderCTXOnly", string.Empty, "True");
				}
				else
				{
					argList.AddParameter("AsyncDataLoad", string.Empty, BaseXsltListWebPart.XslOneString);
				}
			}
			if (this.AsyncRefresh && base.PostBackObject != null && base.PostBackObject.UniqueID != null)
			{
				argList.AddParameter("WebPartClientID", string.Empty, base.PostBackObject.UniqueID);
			}
			else if (this.UniqueID != null)
			{
				argList.AddParameter("WebPartClientID", string.Empty, this.UniqueID);
			}
			argList.AddParameter("LCID", string.Empty, lcid.ToString(CultureInfo.InvariantCulture));
			if (num > 0)
			{
				argList.AddParameter("NewGifAltString", string.Empty, HttpContext.GetGlobalResourceObject("wss", "new_gif_alttext", CultureInfo.CurrentUICulture));
			}
			SPListDataSource dataSource2 = this.SPList.DataSource;
			if (dataSource2 != null)
			{
				argList.AddParameter("EntityName", string.Empty, dataSource2.GetProperty("Entity"));
				argList.AddParameter("EntityNamespace", string.Empty, dataSource2.GetProperty("EntityNamespace"));
				argList.AddParameter("SpecificFinderName", string.Empty, dataSource2.GetProperty("SpecificFinder"));
				argList.AddParameter("LobSystemInstanceName", string.Empty, dataSource2.GetProperty("LobSystemInstance"));
			}
			argList.AddParameter("XmlDefinition", string.Empty, listViewXmlDom);
			if (this.Context.Request != null && SPRequestParameterUtility.QueryStringEquals(this.Context.Request, "Filter", "1", StringComparison.Ordinal))
			{
				argList.AddParameter("Filter", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			if (this.Context != null && this.Context.Request != null)
			{
				StringBuilder stringBuilder = null;
				StringBuilder stringBuilder2 = null;
				if (this.view != null)
				{
					stringBuilder = new StringBuilder();
					stringBuilder.Append("View=");
					stringBuilder.Append(this.view.ID.ToString("B"));
					stringBuilder.Append('&');
				}
				string text5 = string.Empty;
				if (!string.IsNullOrEmpty(base.RootFolder))
				{
					text5 = string.Format(CultureInfo.InvariantCulture, "{0}={1}&", new object[]
					{
						"RootFolder",
						SPHttpUtility.UrlKeyValueEncode(base.RootFolder)
					});
				}
				if (!string.IsNullOrEmpty(text5))
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder();
					}
					stringBuilder.Append(text5);
				}
				if (!this.DisableViewSelectorMenu)
				{
					stringBuilder2 = new StringBuilder();
					if (!string.IsNullOrEmpty(text5))
					{
						stringBuilder2.Append(text5);
					}
					if (SPContext.Current != null && SPContext.Current.ViewContext != null && !string.IsNullOrEmpty(text5) && this.SPList.ContentTypesEnabled)
					{
						stringBuilder2.Append("FolderCTID");
						stringBuilder2.Append('=');
						stringBuilder2.Append(SPContext.Current.ViewContext.FolderContentTypeId.ToString());
					}
				}
				if (stringBuilder != null)
				{
					argList.AddParameter("RootFolderParam", string.Empty, stringBuilder.ToString());
				}
				if (stringBuilder2 != null)
				{
					argList.AddParameter("ViewSelector_ViewParameters", string.Empty, stringBuilder2.ToString());
				}
			}
			if (this.Context != null && this.Context.Request != null)
			{
				StringBuilder stringBuilder3 = null;
				if (!string.IsNullOrEmpty(currentFilterOperationsQString))
				{
					if (stringBuilder3 == null)
					{
						stringBuilder3 = new StringBuilder();
					}
					stringBuilder3.Append(currentFilterOperationsQString + "&");
				}
				if (stringBuilder3 != null)
				{
					argList.AddParameter("FieldSortParam", string.Empty, stringBuilder3.ToString());
				}
				stringBuilder3 = null;
				if (!string.IsNullOrEmpty(base.ParameterValues.GetAt("dvt_sortfield")))
				{
					stringBuilder3 = new StringBuilder();
					stringBuilder3.Append("SortField");
					stringBuilder3.Append('=');
					stringBuilder3.Append(SPEncode.UrlEncode(base.ParameterValues.GetAt("dvt_sortfield")));
					stringBuilder3.Append('&');
				}
				if (!string.IsNullOrEmpty(base.ParameterValues.GetAt("dvt_sortdir")))
				{
					if (stringBuilder3 == null)
					{
						stringBuilder3 = new StringBuilder();
					}
					stringBuilder3.Append("SortDir");
					stringBuilder3.Append('=');
					if (string.Compare(base.ParameterValues.GetAt("dvt_sortdir"), "ascending", StringComparison.OrdinalIgnoreCase) == 0)
					{
						stringBuilder3.Append("Asc");
					}
					else
					{
						stringBuilder3.Append("Desc");
					}
					stringBuilder3.Append('&');
				}
				if (stringBuilder3 != null)
				{
					argList.AddParameter("SortQueryString", string.Empty, stringBuilder3.ToString());
				}
				this.SetShowWebPart(out stringBuilder3);
				if (stringBuilder3 != null)
				{
					argList.AddParameter("ShowWebPart", string.Empty, stringBuilder3.ToString());
				}
			}
			SPDataSource spdataSource = dataSource as SPDataSource;
			if (spdataSource != null)
			{
				if (this.HasOverrideSelectCommand)
				{
					argList.AddParameter("OverrideSelectCommand", string.Empty, SPHttpUtility.EcmaScriptStringLiteralEncode(spdataSource.SelectCommand));
				}
				if (spdataSource.Scope != this._dataSourceOriginalViewScope)
				{
					this.OverrideScope = SPHttpUtility.EcmaScriptStringLiteralEncode(spdataSource.Scope.ToString());
					argList.AddParameter("OverrideScope", string.Empty, this.OverrideScope);
				}
			}
			if (this.m_realWeb != null)
			{
				argList.AddParameter("RealHttpRoot", string.Empty, SPHttpUtility.UrlPathEncodeEx(this.m_realWeb.Url, true));
			}
			bool flag = SPContext.Current != null && SPContext.Current.Site != null && SPUtility.IsNoScriptEnabled(SPContext.Current.Site);
			argList.AddParameter("NoScriptEnabled", string.Empty, flag ? 1 : 0);
			if (this.IsFilePickerModeEnabled && this.IsFilePickerMode)
			{
				argList.AddParameter("QCBDisabled", string.Empty, 1);
			}
			if (this.viewUserField != null)
			{
				string text6 = base.Web.GetServerRelativeUrlFromUrl(SPUtility.GetLayoutsFolder(base.Web) + "/userdisp.aspx");
				text6 = SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(text6, false));
				argList.AddParameter("UserDispUrl", string.Empty, text6);
				argList.AddParameter("EffectivePresenceEnabled", string.Empty, this.viewUserField.EffectivePresenceEnabled ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
				argList.AddParameter("PresenceAlt", string.Empty, SPUtility.GetLocalizedString("$Resources:core,userinfo_schema_nopresenceinfo;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
				if (this.view != null && (this.view.StyleWithVanillaUserField || (this.view.BaseViewID == "0" && !(this.SPList is SPDocumentLibrary))))
				{
					argList.AddParameter("UserVanilla", string.Empty, BaseXsltListWebPart.XslOneString);
				}
			}
			if (!string.IsNullOrEmpty(this._firstRow))
			{
				argList.AddParameter(DataFormWebPart.DVT_FIRSTROW, string.Empty, this._firstRow);
			}
			argList.AddParameter("RegionalSettingsTimeZoneBias", string.Empty, this.RegionalSettingsTimeZoneBias);
			argList.AddParameter("NewWOPIDocumentEnabled", string.Empty, this.NewWOPIDocumentEnabled ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			if (this.NewWOPIDocumentEnabled && !string.IsNullOrEmpty(this.NewWOPIDocumentUrl))
			{
				argList.AddParameter("NewWOPIDocumentUrl", string.Empty, this.NewWOPIDocumentUrl);
			}
			argList.AddParameter("CanShareLinkForNewDocument", string.Empty, this.CanShareLinkForNewDocument ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			if (!SPKillSwitch.IsActivated(XsltListViewWebPart.KillSwitchVisioEditLicense, "08/10/2017", "KillSwitchVisioEditLicense") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck))
			{
				argList.AddParameter("NewWOPIDocumentTypes", string.Empty, (int)this.NewWOPIDocumentTypes);
				argList.AddParameter("VisioDrawingCreationEnabled", string.Empty, ((this.NewWOPIDocumentTypes & XsltListViewWebPart.WOPIDocumentTypes.Visio) != XsltListViewWebPart.WOPIDocumentTypes.None) ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			}
			else if (!SPKillSwitch.IsActivated(XsltListViewWebPart.KillSwitchVisioEditFakeLicense, "06/18/2017", "KillSwitchVisioEditFakeLicense"))
			{
				bool flag2 = base.Web.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled || (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation));
				argList.AddParameter("VisioDrawingCreationEnabled", string.Empty, flag2 ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			}
			if (this.view != null)
			{
				if (this.IsMapView)
				{
					argList.AddParameter("IsMapView", string.Empty, BaseXsltListWebPart.XslOneString);
				}
				else
				{
					argList.AddParameter("IsMapView", string.Empty, BaseXsltListWebPart.XslZeroString);
				}
			}
			argList.AddParameter("AllowCreateFolder", string.Empty, this.SPList.EnableFolderCreation ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
			if (this.IsV15SearchRequestForDiscussions())
			{
				argList.AddParameter("HideListViewHeader", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			if (XsltListViewWebPart.UserHasFolderAddListItemPermission(this.SPList, base.RootFolder))
			{
				argList.AddParameter("FolderRight_AddListItems", string.Empty, BaseXsltListWebPart.XslOneString);
			}
			argList.AddParameter("SiteTemplateId", string.Empty, base.Web.WebTemplateId.ToString(CultureInfo.InvariantCulture));
			if (this.m_realWeb != null)
			{
				argList.AddParameter("RealSiteTemplateId", string.Empty, this.m_realWeb.WebTemplateId.ToString(CultureInfo.InvariantCulture));
			}
			argList.AddParameter("ExcludeFromOfflineClient", string.Empty, (this.SPList.EffectiveExcludeFromOfflineClient || base.Web.EffectiveExcludeFromOfflineClient) ? BaseXsltListWebPart.XslOneString : BaseXsltListWebPart.XslZeroString);
		}

		// Token: 0x0601DB67 RID: 121703 RVA: 0x00A43E50 File Offset: 0x00A42050
		internal static bool UserHasFolderAddListItemPermission(SPList list, string rootfolder)
		{
			bool flag = false;
			SPContext spcontext = ((SPContext.Current != null && SPContext.Current.HasRemoteContext) ? SPContext.Current.GetRemoteContext() : SPContext.Current);
			if ((spcontext != null && (rootfolder.Equals(spcontext.QueryStringRootFolderUrl) || (list.FetchedInfoForCurrentFolder && spcontext.QueryStringRootFolderUrl == string.Empty && (SPKillSwitch.IsActivated(XsltListViewWebPart.s_guidCheckIDQueryString, "9/28/2017", "Check id querystring") || string.IsNullOrEmpty(spcontext.QueryStringIdUrl))))) || (rootfolder.Equals("*") && spcontext.QueryStringRootFolderUrl.Equals("")))
			{
				if (list.DoesUserHavePermissionsForUI(SPBasePermissions.AddListItems, true))
				{
					flag = true;
				}
			}
			else
			{
				SPFolder spfolder;
				if (!SPKillSwitch.IsActivated(XsltListViewWebPart.DecodedUrlKillSwitch, "8/28/2016", "Use decoded Url"))
				{
					SPResourcePath spresourcePath = (string.IsNullOrEmpty(rootfolder) ? list.RootFolderPath : SPResourcePath.FromDecodedUrl(rootfolder));
					spfolder = new SPFolder(list.ParentWeb, spresourcePath, true, Guid.Empty);
				}
				else
				{
					string text = (string.IsNullOrEmpty(rootfolder) ? list.RootFolderUrl : rootfolder);
					spfolder = new SPFolder(list.ParentWeb, text, true);
				}
				if (spfolder.CheckPermissions(SPBasePermissions.AddListItems))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x170098C5 RID: 39109
		// (get) Token: 0x0601DB68 RID: 121704 RVA: 0x00A43F71 File Offset: 0x00A42171
		internal bool IsMapView
		{
			get
			{
				return this.view.JSLink == "mapviewtemplate.js";
			}
		}

		// Token: 0x170098C6 RID: 39110
		// (get) Token: 0x0601DB69 RID: 121705 RVA: 0x00A43F88 File Offset: 0x00A42188
		// (set) Token: 0x0601DB6A RID: 121706 RVA: 0x00A43F90 File Offset: 0x00A42190
		internal string OverrideScope
		{
			get
			{
				return this._overrideScope;
			}
			private set
			{
				this._overrideScope = value;
			}
		}

		// Token: 0x0601DB6B RID: 121707 RVA: 0x00A43F99 File Offset: 0x00A42199
		internal static void SetManifest(out string manifestName, out string scenarioName)
		{
			manifestName = "SPList";
			scenarioName = "SPList";
		}

		// Token: 0x0601DB6C RID: 121708 RVA: 0x00A43FA9 File Offset: 0x00A421A9
		internal bool ShouldRenderNewExperience(out string manifestName, out string scenarioName, out SPFile.ListPageRenderType renderType)
		{
			return this.ShouldRenderNewExperience(out manifestName, out scenarioName, out renderType, null);
		}

		// Token: 0x0601DB6D RID: 121709 RVA: 0x00A43FB8 File Offset: 0x00A421B8
		internal bool ShouldRenderNewExperience(out string manifestName, out string scenarioName, out SPFile.ListPageRenderType renderType, SPList list)
		{
			Dictionary<string, object> dictionary = null;
			if (!SPKillSwitch.IsActivated(XsltListViewWebPart.ClassicVsModern, "12/12/2016", "Instrumentation for classic versus modern") && list == null)
			{
				dictionary = new Dictionary<string, object>();
				if (this._splist != null)
				{
					dictionary.Add("ListTemplate", this._splist.BaseTemplate.ToString());
					dictionary.Add("WebTemplateId", this._splist.ParentWeb.WebTemplateId.ToString());
				}
				else
				{
					dictionary.Add("ListTemplate", "na");
					dictionary.Add("WebTemplateId", "na");
				}
			}
			renderType = SPFile.ListPageRenderType.Undefined;
			XsltListViewWebPart.SetManifest(out manifestName, out scenarioName);
			if (!SPKillSwitch.IsActivated(XsltListViewWebPart.ForceRenderNewExperienceKillSwitch, "5/15/2017", "Force render new experience") && HttpContext.Current != null && HttpContext.Current.Request != null)
			{
				bool flag = !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, XsltListViewWebPart.ForceRenderNewExperienceQueryStringParameterKey));
				if (flag)
				{
					return true;
				}
			}
			if ((!string.IsNullOrEmpty(base.JSLink) && base.JSLink != "clienttemplates.js") || (!string.IsNullOrEmpty(base.XslLink) && base.XslLink != "main.xsl") || !string.IsNullOrEmpty(this.Xsl))
			{
				string text = base.JSLink;
				string text2;
				if (string.IsNullOrEmpty(text))
				{
					text = base.XslLink;
					renderType = SPFile.ListPageRenderType.XslLinkCustomization;
					text2 = "ListView_XSLCustomized";
				}
				else
				{
					text2 = "ListView_JSLinkCustomized";
					renderType = SPFile.ListPageRenderType.JSLinkCustomization;
				}
				SPReliabilityMonitorBase.WriteUsageTag(18490560U, "SPListNext - OFF because XLV has JSLink or XSL/XSLLink " + text, null, default(Guid), null, null);
				ULS.SendTraceTag(18113482U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because XLV has JSLink or XSL/XSLLink, {0}", new object[] { text });
				if (dictionary != null)
				{
					dictionary.Add("Reason", text2);
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return false;
			}
			if (base.Web.FileType == SPTemplateFileType.WikiPage)
			{
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListView_IsWikipage");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				renderType = SPFile.ListPageRenderType.WikiPage;
				return false;
			}
			if (list == null && SPContext.Current != null)
			{
				list = SPContext.Current.List;
			}
			if (this.SPList == null || SPContext.Current == null || (list != null && this.SPList.ID != list.ID) || this.View == null)
			{
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListView_NotSupportedByPage");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				renderType = SPFile.ListPageRenderType.NoSPList;
				return false;
			}
			if (!SPKillSwitch.IsActivated(XsltListViewWebPart.CheckUnghostedKillSwitch, "03/16/2018", "Check ghosted view") && this.SPList != null && (this.SPList.BaseTemplate == (SPListTemplateType)850 || this.SPList.BaseTemplate == (SPListTemplateType)851) && !base.Web.IsGhosted)
			{
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListView_PageUnghosted");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				renderType = SPFile.ListPageRenderType.IsUnghosted;
				return false;
			}
			if (!SPKillSwitch.IsActivated(XsltListViewWebPart.DisableNewExperienceInDialogKillSwitch, "10/6/2016", "Block new client view experience in dialog"))
			{
				string value = SPRequestParameterUtility.GetValue<string>(this.Context.Request, "IsDlg");
				if (!string.IsNullOrEmpty(value) && value.StartsWith("1", StringComparison.Ordinal))
				{
					if (dictionary != null)
					{
						dictionary.Add("Reason", "ListView_BlockInDialog");
						dictionary.Add("IsModern", false);
						SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
					}
					return false;
				}
			}
			if (this.HasJSLink)
			{
				SPReliabilityMonitorBase.WriteUsageTag(18675098U, "SPListNext - OFF because XLV has JSLink in one of the field definitions.", null, default(Guid), null, null);
				ULS.SendTraceTag(18675099U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because XLV has JSLink in one of the fields definitions");
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListView_HasJSLinkInLink");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				renderType = SPFile.ListPageRenderType.JSLinkCustomization;
				return false;
			}
			if (this.HasBusinessDataField)
			{
				SPReliabilityMonitorBase.WriteUsageTag(18490561U, "SPListNext - OFF because view has BusinesssData Field", null, default(Guid), null, null);
				ULS.SendTraceTag(18113483U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because view has BusinesssData Field");
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListView_HasBizDataField");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				renderType = SPFile.ListPageRenderType.HasBusinessDataField;
				return false;
			}
			if (this.HasTaskOutcomeField)
			{
				SPReliabilityMonitorBase.WriteUsageTag(19511325U, "SPListNext - OFF because viwe has TaskOutcome Field", null, default(Guid), null, null);
				ULS.SendTraceTag(19511326U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because view has TaskOutcome Field");
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListView_HasTaskOutcomeField");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				renderType = SPFile.ListPageRenderType.HasTaskOutcomeField;
				return false;
			}
			if (this.hasPublishingfield)
			{
				SPReliabilityMonitorBase.WriteUsageTag(20489792U, "SPListNext - OFF because viwe has Publishing Field", null, default(Guid), null, null);
				ULS.SendTraceTag(20489793U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because viwe has Publishing Field");
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListView_HasPublishingField");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				renderType = SPFile.ListPageRenderType.HasPublishingfield;
				return false;
			}
			if (this.hasGeolocationField)
			{
				SPReliabilityMonitorBase.WriteUsageTag(18638805U, "SPListNext - OFF because viwe has GeoLocation Field", null, default(Guid), null, null);
				ULS.SendTraceTag(18638806U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because viwe has Geolocation Field");
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListView_HasGeolocationField");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				renderType = SPFile.ListPageRenderType.HasGeolocationField;
				return false;
			}
			if (SPContext.Current != null && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DeferredListData) && !string.IsNullOrEmpty(this.SPList.ParentWeb.ContentTypeOrder))
			{
				SPReliabilityMonitorBase.WriteUsageTag(18675100U, "SPListNext - OFF because current folder has ContendtType Order customization.", null, default(Guid), null, null);
				ULS.SendTraceTag(18675101U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because current folder has ContendtType Order customization.");
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListView_HasContentTypeOrderCustomization");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				return false;
			}
			if (((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPListPublishingNav) && !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SPListPublishingNav)) || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.RenderMetadataNavInFiltersPane)) && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.Features[XsltListViewWebPart.s_guidMetadataNavFeatureGuid] != null)
			{
				SPReliabilityMonitorBase.WriteUsageTag(19214798U, "SPListNext - OFF because Web MetadataNav feature is on.", null, default(Guid), null, null);
				ULS.SendTraceTag(19214799U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPListNext - OFF because Web MetadataNav feature is on.");
				if (dictionary != null)
				{
					dictionary.Add("Reason", "ListView_WebMetadataNavOn");
					dictionary.Add("IsModern", false);
					SPUserEngagement.WriteLog("RenderModernOrCLassic", dictionary);
				}
				renderType = SPFile.ListPageRenderType.HasMetadataNavFeature;
				return false;
			}
			return this.View.ShouldRenderNewExperience(out renderType, dictionary != null);
		}

		// Token: 0x170098C7 RID: 39111
		// (get) Token: 0x0601DB6E RID: 121710 RVA: 0x00A446F0 File Offset: 0x00A428F0
		internal string BasePermissionsForContextInfo
		{
			get
			{
				return SPUtility.BasePermissionsToJson(this.SPList.EffectiveBasePermissionsForUI, new Tuple<string, SPBasePermissions>[]
				{
					new Tuple<string, SPBasePermissions>("ManageLists", SPBasePermissions.ManageLists),
					new Tuple<string, SPBasePermissions>("ManagePersonalViews", SPBasePermissions.ManagePersonalViews),
					new Tuple<string, SPBasePermissions>("OpenItems", SPBasePermissions.OpenItems),
					new Tuple<string, SPBasePermissions>("UseClientIntegration", SPBasePermissions.UseClientIntegration)
				});
			}
		}

		// Token: 0x0601DB6F RID: 121711 RVA: 0x00A44761 File Offset: 0x00A42961
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x0601DB70 RID: 121712 RVA: 0x00A44764 File Offset: 0x00A42964
		internal override SPWebPartPageComponent CreateWebPartPageComponent()
		{
			return new SPListViewWebPartPageComponent(SPRibbon.GetWebPartPageComponentId(this), this);
		}

		// Token: 0x0601DB71 RID: 121713 RVA: 0x00A44774 File Offset: 0x00A42974
		internal override void EnsureNecessaryFields()
		{
			if (this.view != null)
			{
				try
				{
					if (this.view.ViewFields.Exists("SelectTitle"))
					{
						return;
					}
					this.view.ViewFields.Add("SelectTitle", true);
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.view.ListViewXml)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					this._viewXml = xmlDocument.FirstChild;
					this.view.ViewFields.Delete("SelectTitle");
					goto IL_0143;
				}
				catch (Exception)
				{
					ULS.SendTraceTag(1664580145U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { "Error ensuring necessary fields for connection of web part: " + base.StorageKey });
					goto IL_0143;
				}
			}
			if (this.ListViewXmlDom != null)
			{
				XmlNode xmlNode = this.ListViewXmlDom.SelectSingleNode("/View/ViewFields");
				XmlNode xmlNode2 = this.ListViewXmlDom.OwnerDocument.CreateElement("FieldRef");
				XmlAttribute xmlAttribute = this.ListViewXmlDom.OwnerDocument.CreateAttribute("Name");
				xmlAttribute.Value = "SelectTitle";
				xmlNode2.Attributes.SetNamedItem(xmlAttribute);
				xmlNode.InsertBefore(xmlNode2, xmlNode.FirstChild);
			}
			IL_0143:
			base.ForceTransformRerun();
		}

		// Token: 0x0601DB72 RID: 121714 RVA: 0x00A448E8 File Offset: 0x00A42AE8
		public override string[] GetThemedImages()
		{
			return new string[]
			{
				"attach16.png", "commentcollapse12.png", "commentexpand12.png", "ecbarw.png", "ecbbutton.png", "ecbbuttonrtl.png", "CommunitiesGiftedBadge.16x16x32.png", "DisabledDeleteFilterGlyph.png", "DeleteFilterGlyph.png", "Like.11x11x32.png",
				"LikeFull.11x11x32.png", "mtgicnhd.gif", "mtgicon.gif", "PopularityBar.png", "PopularityBarShadow.png", "RatingsLargeStarFilled.png", "RatingsSmallStarEmpty.png", "RatingsSmallStarFilled.png", "RatingsSmallStarLeftHalfFilled.png", "RatingsSmallStarRightHalfFilled.png",
				"RatingsSmallStarHoveroverEmpty.png", "RatingsSmallStarHoveroverFilled.png"
			};
		}

		// Token: 0x0601DB73 RID: 121715 RVA: 0x00A449BC File Offset: 0x00A42BBC
		public override string[] GetThemedLocalizedImages()
		{
			return new string[] { "SortDownGlyph.png", "SortUpGlyph.png" };
		}

		// Token: 0x170098C8 RID: 39112
		// (get) Token: 0x0601DB74 RID: 121716 RVA: 0x00A449E4 File Offset: 0x00A42BE4
		private string DragUploadInitScript
		{
			get
			{
				string text = "if(typeof g_spPreFetchKeys != 'undefined'){{ g_spPreFetchKeys.push('DragDrop.js'); _spBodyOnLoadFunctionNames.push('WPQRegisterDragDropUpload'); g_spDragDropUpload['{0}'] = new SPDragUploadInfo('{0}','{1}','{2}','{3}','{4}', {5}, {6}, null, null, null, null);}}";
				SPFolder spfolder;
				if (!SPKillSwitch.IsActivated(XsltListViewWebPart.DecodedUrlKillSwitch, "8/28/2016", "Use decoded Url"))
				{
					SPResourcePath spresourcePath = (string.IsNullOrEmpty(base.RootFolder) ? this.SPList.RootFolderPath : SPResourcePath.FromDecodedUrl(base.RootFolder));
					spfolder = new SPFolder(this.SPList.ParentWeb, spresourcePath, true, Guid.Empty);
				}
				else
				{
					string text2 = (string.IsNullOrEmpty(base.RootFolder) ? this.SPList.RootFolderUrl : base.RootFolder);
					spfolder = new SPFolder(this.SPList.ParentWeb, text2, true);
				}
				string text3 = "";
				if (spfolder != null)
				{
					string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(spfolder.Path);
					text3 = (decodedUrlOrDefault.StartsWith("/", StringComparison.OrdinalIgnoreCase) ? decodedUrlOrDefault : ("/" + decodedUrlOrDefault));
				}
				return string.Format(CultureInfo.InvariantCulture, text, new object[]
				{
					"WebPart" + base.Qualifier,
					SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.Site.ServerUrl),
					(string.Compare(base.Web.ServerRelativeUrl, "/", StringComparison.OrdinalIgnoreCase) == 0) ? "" : SPHttpUtility.EcmaScriptStringLiteralEncode(base.Web.ServerRelativeUrl),
					this.ListName,
					SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
					"false",
					"false"
				});
			}
		}

		// Token: 0x170098C9 RID: 39113
		// (get) Token: 0x0601DB75 RID: 121717 RVA: 0x00A44B55 File Offset: 0x00A42D55
		// (set) Token: 0x0601DB76 RID: 121718 RVA: 0x00A44B5D File Offset: 0x00A42D5D
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared, false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public bool HasClientDataSource
		{
			get
			{
				return this._hasClientDataSource;
			}
			set
			{
				this._hasClientDataSource = value;
			}
		}

		// Token: 0x170098CA RID: 39114
		// (get) Token: 0x0601DB77 RID: 121719 RVA: 0x00A44B66 File Offset: 0x00A42D66
		// (set) Token: 0x0601DB78 RID: 121720 RVA: 0x00A44B6E File Offset: 0x00A42D6E
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebBrowsable(false)]
		public bool IsFilePickerMode { get; set; }

		// Token: 0x170098CB RID: 39115
		// (get) Token: 0x0601DB79 RID: 121721 RVA: 0x00A44B77 File Offset: 0x00A42D77
		private bool IsFilePickerModeEnabled
		{
			get
			{
				if (SPContext.Current == null)
				{
					return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.ListViewFilePickerMode);
				}
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListViewFilePickerMode);
			}
		}

		// Token: 0x0601DB7A RID: 121722 RVA: 0x00A44B9C File Offset: 0x00A42D9C
		private string GetRootFolder()
		{
			if (!string.IsNullOrWhiteSpace(base.RootFolder))
			{
				return base.RootFolder;
			}
			if (SPContext.Current != null && !string.IsNullOrWhiteSpace(SPContext.Current.QueryStringRootFolderUrl))
			{
				return SPContext.Current.QueryStringRootFolderUrl;
			}
			if (!string.IsNullOrWhiteSpace(SPRequestParameterUtility.GetValue<string>(this.Context.Request, "InplRootFolder", SPRequestParameterSource.Form)))
			{
				return SPRequestParameterUtility.GetValue<string>(this.Context.Request, "InplRootFolder", SPRequestParameterSource.Form);
			}
			return string.Empty;
		}

		// Token: 0x04018E20 RID: 101920
		private const string AutoModeString = "InlineEdit";

		// Token: 0x04018E21 RID: 101921
		private const string formKey = "dvt_form_key";

		// Token: 0x04018E22 RID: 101922
		private const string TitleName = "Title";

		// Token: 0x04018E23 RID: 101923
		private const string IsNextParameterName = "IsNext";

		// Token: 0x04018E24 RID: 101924
		private const string c_ShowRibbonParameterName = "ShowRibbon";

		// Token: 0x04018E25 RID: 101925
		internal const string c_MinimizePage = "Minimized";

		// Token: 0x04018E26 RID: 101926
		internal const string c_ExplorerWindowUrl = "ExplorerWindowUrl";

		// Token: 0x04018E27 RID: 101927
		internal const string c_FilePickerQueryParam = "p";

		// Token: 0x04018E28 RID: 101928
		private bool _hasOverrideSelectCommand;

		// Token: 0x04018E29 RID: 101929
		private bool _addServerFilterOperationHash;

		// Token: 0x04018E2A RID: 101930
		private string _additionalQueryString;

		// Token: 0x04018E2B RID: 101931
		private bool _disableColumnFiltering;

		// Token: 0x04018E2C RID: 101932
		private PropertyDescriptorCollection _tableSchema;

		// Token: 0x04018E2D RID: 101933
		private DataTable _dataTable;

		// Token: 0x04018E2E RID: 101934
		internal ArrayList fieldJSLinkUrls = new ArrayList();

		// Token: 0x04018E2F RID: 101935
		private SPGridInitGenerator _gridInitGenerator;

		// Token: 0x04018E30 RID: 101936
		internal bool renderForRenderListData;

		// Token: 0x04018E31 RID: 101937
		internal HierarchyIntrinsicFields _hierarchyFields;

		// Token: 0x04018E32 RID: 101938
		internal bool _bDefaultControl;

		// Token: 0x04018E33 RID: 101939
		internal bool _bInsideWikiPage;

		// Token: 0x04018E34 RID: 101940
		private bool? inplaceSearchEnabled;

		// Token: 0x04018E35 RID: 101941
		private bool? disableViewSelectorMenu;

		// Token: 0x04018E36 RID: 101942
		private bool? disableSaveAsNewViewButton;

		// Token: 0x04018E37 RID: 101943
		private bool _showOnTimelineIfAvailable = true;

		// Token: 0x04018E38 RID: 101944
		private string _timelineViewName;

		// Token: 0x04018E39 RID: 101945
		internal static Guid s_guidDocIdFeatureGuid = new Guid("{B50E3104-6812-424f-A011-CC90E6327318}");

		// Token: 0x04018E3A RID: 101946
		internal static Guid s_guidMetadataNavFeatureGuid = new Guid("7201d6a4-a5d3-49a1-8c19-19c4bac6e668");

		// Token: 0x04018E3B RID: 101947
		internal static Guid s_guidCMSNavigationFeatureGuid = new Guid("89E0306D-453B-4ec5-8D68-42067CDBF98E");

		// Token: 0x04018E3C RID: 101948
		private PageImpressionWebPart _loggingWebPart;

		// Token: 0x04018E3D RID: 101949
		private static XsltListViewWebPart s_default;

		// Token: 0x04018E3E RID: 101950
		private CSRViewSelectorMenuPivotControl m_viewSelectorPivot;

		// Token: 0x04018E3F RID: 101951
		private bool _showControlDivDefault;

		// Token: 0x04018E40 RID: 101952
		private static List<CustomWebPartProperty> customXlvProps = new List<CustomWebPartProperty>
		{
			new CustomWebPartProperty
			{
				PropertyName = "ServerRender",
				PropertyDescription = "ServerRenderDescription",
				Catetory = "Miscellaneous",
				RequiresDesignerPermission = false,
				IsCSROnly = false,
				V14Hidden = true
			},
			new CustomWebPartProperty
			{
				PropertyName = "DisableViewSelectorMenu",
				PropertyDescription = "DisableViewSelectorMenu",
				Catetory = "Miscellaneous",
				RequiresDesignerPermission = false,
				IsCSROnly = true
			},
			new CustomWebPartProperty
			{
				PropertyName = "DisableSaveAsNewViewButton",
				PropertyDescription = "DisableSaveAsNewViewButton",
				Catetory = "Miscellaneous",
				RequiresDesignerPermission = false,
				IsCSROnly = true
			},
			new CustomWebPartProperty
			{
				PropertyName = "InplaceSearchEnabled",
				PropertyDescription = "InplaceSearchEnabled",
				Catetory = "Miscellaneous",
				RequiresDesignerPermission = false,
				IsCSROnly = true
			},
			new CustomWebPartProperty
			{
				PropertyName = "JSLink",
				PropertyDescription = "JSLinkDescription",
				Catetory = "Miscellaneous",
				RequiresDesignerPermission = true,
				propertyType = SPClientWebPartElement.ClientWebPartPropertyType.String,
				V14Hidden = true
			}
		};

		// Token: 0x04018E41 RID: 101953
		private bool? _shouldRenderAsParentHierarchy;

		// Token: 0x04018E42 RID: 101954
		internal bool? _bClientRender;

		// Token: 0x04018E43 RID: 101955
		private bool? _viewGrouped = null;

		// Token: 0x04018E44 RID: 101956
		private IDictionary<Guid, string> m_dictDisabledColumnFilters;

		// Token: 0x04018E45 RID: 101957
		private static readonly string defaultParameterBinding = "  <ParameterBinding Name=\"dvt_sortdir\" Location=\"Postback;Connection\"/>\r\n            <ParameterBinding Name=\"dvt_sortfield\" Location=\"Postback;Connection\"/>\r\n            <ParameterBinding Name=\"dvt_startposition\" Location=\"Postback\" DefaultValue=\"\"/>\r\n            <ParameterBinding Name=\"dvt_firstrow\" Location=\"Postback;Connection\"/>\r\n            <ParameterBinding Name=\"OpenMenuKeyAccessible\" Location=\"Resource(wss,OpenMenuKeyAccessible)\" />\r\n            <ParameterBinding Name=\"open_menu\" Location=\"Resource(wss,open_menu)\" />\r\n            <ParameterBinding Name=\"select_deselect_all\" Location=\"Resource(wss,select_deselect_all)\" />\r\n            <ParameterBinding Name=\"idPresEnabled\" Location=\"Resource(wss,idPresEnabled)\" />";

		// Token: 0x04018E46 RID: 101958
		private static readonly string defaultParameterBinding2 = " <ParameterBinding Name=\"NoAnnouncements\" Location=\"Resource(wss,noXinviewofY_LIST)\" />\r\n           <ParameterBinding Name=\"NoAnnouncementsHowTo\" Location=\"Resource(core,noXinviewofY_DEFAULT)\" />\r\n           <ParameterBinding Name=\"AddNewAnnouncement\" Location=\"Resource(wss,addnewitem)\" />\r\n           <ParameterBinding Name=\"MoreAnnouncements\" Location=\"Resource(wss,moreItemsParen)\" />";

		// Token: 0x04018E47 RID: 101959
		private static readonly string defaultDocDetailParameterBinding = "  <ParameterBinding Name=\"Modified_By\" Location=\"Resource(wss,Modified_By)\" />\r\n            <ParameterBinding Name=\"Modified\" Location=\"Resource(wss,Modified)\" />";

		// Token: 0x04018E48 RID: 101960
		private SPDataSourceMode _dataSourceMode;

		// Token: 0x04018E49 RID: 101961
		private SPViewScope _dataSourceOriginalViewScope;

		// Token: 0x04018E4A RID: 101962
		private string _selectParameters;

		// Token: 0x04018E4B RID: 101963
		private XmlNode groupNode;

		// Token: 0x04018E4C RID: 101964
		internal static string StartupJSLinkScript = "var SPClientTemplates={};\r\nSPClientTemplates.TemplateManager={};\r\nSPClientTemplates.TemplateManager.c_templateOverrides = {};\r\nSPClientTemplates.TemplateManager.RegisterTemplateOverrides = function(override)\r\n{\r\n        if (override && override.Templates && override.Templates.Fields) {\r\n            for(var key in override.Templates.Fields) {\r\n                SPClientTemplates.TemplateManager.c_templateOverrides[key] = override.Templates.Fields[key];\r\n            }\r\n        }\r\n};";

		// Token: 0x04018E4D RID: 101965
		private static string[] c_precludedFieldType = new string[] { "image", "html", "summarylinks" };

		// Token: 0x04018E4E RID: 101966
		private static Guid c_nullFieldReferenceKillSwitchId = new Guid("{1E35CC07-611C-4926-9334-D59295A90624}");

		// Token: 0x04018E4F RID: 101967
		internal static readonly string sortable = "Sortable";

		// Token: 0x04018E50 RID: 101968
		internal static readonly string filterable = "Filterable";

		// Token: 0x04018E51 RID: 101969
		private SPFieldUser viewUserField;

		// Token: 0x04018E52 RID: 101970
		private bool bCalloutMenuSet;

		// Token: 0x04018E53 RID: 101971
		private static Guid s_gPinnedToFiltersPaneAttrKillswitch = new Guid("{BB7D0852-30FA-4C3E-80CE-A7EA5A960C8F}");

		// Token: 0x04018E54 RID: 101972
		private static Guid s_gEncodeCalculatedField = new Guid("{E67C60E3-956B-43D7-96AA-7D0F53358400}");

		// Token: 0x04018E55 RID: 101973
		private static Guid s_gShowInFiltersPaneKillswitch = new Guid("{2FAAE3EC-1873-4BE7-985F-E696F9EB6714}");

		// Token: 0x04018E56 RID: 101974
		[ThreadStatic]
		internal static int _viewCounter;

		// Token: 0x04018E57 RID: 101975
		private bool? _bInGridMode;

		// Token: 0x04018E58 RID: 101976
		private string rootFolder;

		// Token: 0x04018E59 RID: 101977
		private string viewSchemaXML;

		// Token: 0x04018E5A RID: 101978
		private string _jsControllerInstanceName;

		// Token: 0x04018E5B RID: 101979
		private GridSerializer m_gridDataSerializer;

		// Token: 0x04018E5C RID: 101980
		private SPGridSerializerGenerator m_gridSerializerGen;

		// Token: 0x04018E5D RID: 101981
		private bool isSLVInited;

		// Token: 0x04018E5E RID: 101982
		private bool isSingleListView;

		// Token: 0x04018E5F RID: 101983
		private string odNextListViewContainerId = "";

		// Token: 0x04018E60 RID: 101984
		private static Guid KillSwitchDelayedLoadJSGridCssRef = new Guid("9A751857-2C66-4335-885D-2D0436272125");

		// Token: 0x04018E61 RID: 101985
		internal static readonly string ShowRibbonCookieName = "XSLTListViewWebPartShowRibbon";

		// Token: 0x04018E62 RID: 101986
		private bool hasAdvancedField;

		// Token: 0x04018E63 RID: 101987
		internal bool hasTitleField;

		// Token: 0x04018E64 RID: 101988
		private int? m_viewCounter = null;

		// Token: 0x04018E65 RID: 101989
		private XsltListViewWebPart.NewWOPIDocumentInfo m_WOPIInfo;

		// Token: 0x04018E66 RID: 101990
		private static readonly Guid KillSwitchVisioEditLicense = new Guid("75D2F2A7-BAAA-4FE4-A315-D9C10A9F33AE");

		// Token: 0x04018E67 RID: 101991
		private static readonly Guid KillSwitchVisioEditFakeLicense = new Guid("BDE14C63-89F3-40C1-80AA-136EF1076BE6");

		// Token: 0x04018E68 RID: 101992
		private string _overrideScope;

		// Token: 0x04018E69 RID: 101993
		internal static readonly Guid DecodedUrlKillSwitch = new Guid("17917D2C-CD30-4101-A3BA-2F1BE9E43F5E");

		// Token: 0x04018E6A RID: 101994
		private static Guid s_guidExpandGroupWithRenderOption = new Guid("52A96703-889E-42FB-AE6A-0E5BF9A46959");

		// Token: 0x04018E6B RID: 101995
		private static readonly Guid s_returnFileSizeKillSwitch = new Guid("975DA8CE-2718-4349-B367-AD62507ECF58");

		// Token: 0x04018E6C RID: 101996
		internal static Guid s_guidLogListView = new Guid("3061D208-CA1D-476C-9B67-32FA26C80583");

		// Token: 0x04018E6D RID: 101997
		private static Guid s_guidAddVirusStatusField = new Guid("D0C19CCC-0B38-4181-A887-D17BA8B87E1F");

		// Token: 0x04018E6E RID: 101998
		private static Guid s_guidAddRequiredFields = new Guid("562315A8-5ABE-4C80-A451-338CCE0C435A");

		// Token: 0x04018E6F RID: 101999
		private static Guid s_guidCheckIDQueryString = new Guid("6B0D3B18-3E3A-48FF-98B2-DAEC8876CE78");

		// Token: 0x04018E70 RID: 102000
		private static Guid s_guidAddSizeFieldKillSwitch = new Guid("60F51AC6-A7BC-4FE2-929F-D07414C67A31");

		// Token: 0x04018E71 RID: 102001
		private static readonly Guid DisableNewExperienceInDialogKillSwitch = new Guid("DD563A26-EF5E-4A9A-8A38-98F286DADFB0");

		// Token: 0x04018E72 RID: 102002
		private static readonly Guid ClassicVsModern = new Guid("e8eaacc2-89bf-4f85-919d-059ad3f0eb0b");

		// Token: 0x04018E73 RID: 102003
		private static readonly Guid ForceRenderNewExperienceKillSwitch = new Guid("2D687343-FFD2-4069-9FDA-F0C4E0B0442F");

		// Token: 0x04018E74 RID: 102004
		private static readonly string ForceRenderNewExperienceQueryStringParameterKey = "TryNewFeature";

		// Token: 0x04018E75 RID: 102005
		private static readonly Guid CheckUnghostedKillSwitch = new Guid("477507A5-2C17-4AE0-9572-B383ED66CEC8");

		// Token: 0x04018E76 RID: 102006
		private static readonly Guid UseLookupIDInQueryKillSwitch = new Guid("CA1CF838-5077-489B-8E6F-9409614806D9");

		// Token: 0x04018E77 RID: 102007
		private bool _hasClientDataSource;

		// Token: 0x02002FE8 RID: 12264
		[Flags]
		internal enum WOPIDocumentTypes
		{
			// Token: 0x04018E8A RID: 102026
			None = 0,
			// Token: 0x04018E8B RID: 102027
			Invalid = 1,
			// Token: 0x04018E8C RID: 102028
			Word = 2,
			// Token: 0x04018E8D RID: 102029
			Excel = 4,
			// Token: 0x04018E8E RID: 102030
			PowerPoint = 8,
			// Token: 0x04018E8F RID: 102031
			OneNote = 16,
			// Token: 0x04018E90 RID: 102032
			ExcelForm = 32,
			// Token: 0x04018E91 RID: 102033
			Folder = 64,
			// Token: 0x04018E92 RID: 102034
			SuiteExtensionApp = 128,
			// Token: 0x04018E93 RID: 102035
			Visio = 256
		}

		// Token: 0x02002FE9 RID: 12265
		internal class NewWOPIDocumentInfo
		{
			// Token: 0x170098CC RID: 39116
			// (get) Token: 0x0601DB7C RID: 121724 RVA: 0x00A44F51 File Offset: 0x00A43151
			// (set) Token: 0x0601DB7D RID: 121725 RVA: 0x00A44F59 File Offset: 0x00A43159
			internal bool NewWOPIDocumentEnabled { get; private set; }

			// Token: 0x170098CD RID: 39117
			// (get) Token: 0x0601DB7E RID: 121726 RVA: 0x00A44F62 File Offset: 0x00A43162
			// (set) Token: 0x0601DB7F RID: 121727 RVA: 0x00A44F6A File Offset: 0x00A4316A
			internal string NewWOPIDocumentUrl { get; private set; }

			// Token: 0x170098CE RID: 39118
			// (get) Token: 0x0601DB80 RID: 121728 RVA: 0x00A44F73 File Offset: 0x00A43173
			// (set) Token: 0x0601DB81 RID: 121729 RVA: 0x00A44F7B File Offset: 0x00A4317B
			internal XsltListViewWebPart.WOPIDocumentTypes NewWOPIDocumentTypes { get; private set; }

			// Token: 0x0601DB82 RID: 121730 RVA: 0x00A44F84 File Offset: 0x00A43184
			internal NewWOPIDocumentInfo(SPList list, SPWeb web, string rootFolder, SPWeb realWeb)
			{
				this.NewWOPIDocumentEnabled = false;
				bool flag = web.Site.WebApplication.IsUserLicensedForEntity("OfficeWebAppsEdit");
				if (!SPKillSwitch.IsActivated(XsltListViewWebPart.NewWOPIDocumentInfo.KillSwitchVisioEditLicense, "08/10/2017", "KillSwitchVisioEditLicense") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioEditLicenseCheck))
				{
					this.NewWOPIDocumentTypes = (flag ? (XsltListViewWebPart.WOPIDocumentTypes.Word | XsltListViewWebPart.WOPIDocumentTypes.Excel | XsltListViewWebPart.WOPIDocumentTypes.PowerPoint | XsltListViewWebPart.WOPIDocumentTypes.OneNote | XsltListViewWebPart.WOPIDocumentTypes.ExcelForm) : XsltListViewWebPart.WOPIDocumentTypes.None);
					if (!SPKillSwitch.IsActivated(XsltListViewWebPart.NewWOPIDocumentInfo.KillSwitchEnforceVisioEditLicense, "12/28/2017", "KillSwitchEnforceVisioEditLicense") && SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.EnforceVisioEditLicenseCheck))
					{
						if (web.Site.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit"))
						{
							flag = true;
							this.NewWOPIDocumentTypes |= XsltListViewWebPart.WOPIDocumentTypes.Visio;
						}
					}
					else if (web.SiteSubscriptionSettingsCache.PreviewFeaturesEnabled || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.VisioDrawingCreation) || web.Site.WebApplication.IsUserLicensedForEntity("VisioOnlineEdit"))
					{
						flag = true;
						this.NewWOPIDocumentTypes |= XsltListViewWebPart.WOPIDocumentTypes.Visio;
					}
				}
				if (list is SPDocumentLibrary && list.BaseTemplate != SPListTemplateType.WebPageLibrary && list.TemplateFeatureId != GuidConstants.CorporateCatalogFeatureID && list.TemplateFeatureId != GuidConstants.OfficeExtensionCatalogFeatureID && !(list is SPPictureLibrary) && (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.NewDocumentTemplate) || !list.ContentTypesEnabled) && list.BaseTemplate != SPListTemplateType.ThemeCatalog && flag && XsltListViewWebPart.UserHasFolderAddListItemPermission(list, rootFolder) && SPWOPIHost.IsWOPIEnabled(list, SPWOPIAction.EditNew))
				{
					string text = SPWOPIHost.GetWOPIRedirectUrl("dotx", "", SPTypeOfRedirect.GetCreateRedirect);
					string text2;
					if (realWeb != null && SPContext.Current != null && SPContext.Current.HasRemoteContext)
					{
						text2 = realWeb.Url;
					}
					else
					{
						text2 = list.ParentWebUrl;
					}
					if (!string.IsNullOrEmpty(text2) && text2 != "/")
					{
						text = text2 + text;
					}
					if (!string.IsNullOrEmpty(text))
					{
						int num = text.IndexOf("id=", StringComparison.OrdinalIgnoreCase);
						string text3 = text;
						if (num != -1)
						{
							text3 = text.Substring(0, num);
						}
						StringBuilder stringBuilder = new StringBuilder();
						stringBuilder.Append(text3);
						if (!text3.EndsWith("?", StringComparison.OrdinalIgnoreCase))
						{
							stringBuilder.Append("?");
						}
						string text4 = (string.IsNullOrEmpty(rootFolder) ? list.RootFolderUrl : rootFolder);
						if (!string.IsNullOrEmpty(text4))
						{
							stringBuilder.Append("SaveLocation");
							stringBuilder.Append("=");
							stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(text4));
							stringBuilder.Append("&");
							stringBuilder.Append("DefaultItemOpen=1");
							if (realWeb != null && SPContext.Current != null && SPContext.Current.HasRemoteContext)
							{
								string remoteListQueryStringParameters = SPUtility.GetRemoteListQueryStringParameters(false, false);
								if (remoteListQueryStringParameters != null)
								{
									stringBuilder.Append(remoteListQueryStringParameters);
								}
							}
							this.NewWOPIDocumentEnabled = true;
							this.NewWOPIDocumentUrl = SPHttpUtility.UrlPathEncode(stringBuilder.ToString(), false);
						}
					}
				}
			}

			// Token: 0x04018E94 RID: 102036
			private static readonly Guid KillSwitchVisioEditLicense = new Guid("75d2f2a7-baaa-4fe4-a315-d9c10a9f33ae");

			// Token: 0x04018E95 RID: 102037
			private static readonly Guid KillSwitchEnforceVisioEditLicense = new Guid("aec820b0-20a9-4be2-abf8-106d4b42db09");
		}
	}
}
