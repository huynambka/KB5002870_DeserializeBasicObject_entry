using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Caching;
using System.Web.Hosting;
using System.Web.UI;
using System.Web.UI.Design;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.XPath;
using System.Xml.Xsl;
using Microsoft.BusinessData.Infrastructure;
using Microsoft.BusinessData.Infrastructure.SecureStore;
using Microsoft.BusinessData.Runtime;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Dsp;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;
using Microsoft.SharePoint.WorkflowUtil;
using Microsoft.Web.Design.Server;
using Microsoft.Xslt;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D24 RID: 11556
	[ParseChildren(true)]
	[XmlRoot(Namespace = "http://schemas.microsoft.com/WebPart/v2/DataView")]
	[SupportsAttributeMarkup(true)]
	[Designer(typeof(DataFormWebPartDesigner))]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class DataFormWebPart : BaseXsltDataWebPart, IDesignTimeHtmlProvider, IPostBackEventHandler, IWebPartRow, ICallbackEventHandler, IConnectionData, IListWebPart
	{
		// Token: 0x14000089 RID: 137
		// (add) Token: 0x0601BFD8 RID: 114648 RVA: 0x00981B80 File Offset: 0x0097FD80
		// (remove) Token: 0x0601BFD9 RID: 114649 RVA: 0x00981BB8 File Offset: 0x0097FDB8
		protected event RowCallback DeferredRowDelegates;

		// Token: 0x170091E6 RID: 37350
		// (get) Token: 0x0601BFDB RID: 114651 RVA: 0x00981CFF File Offset: 0x0097FEFF
		internal HttpContext CurrentContext
		{
			get
			{
				return this.Context;
			}
		}

		// Token: 0x0601BFDC RID: 114652 RVA: 0x00981D08 File Offset: 0x0097FF08
		internal void InitializeFormUrl()
		{
			if (this.formUrlInitialized)
			{
				return;
			}
			if (this.ListItem != null)
			{
				this.formUrlInitialized = true;
				foreach (object obj in this.ListItem.Fields)
				{
					SPField spfield = (SPField)obj;
					if (spfield is SPFieldLookup)
					{
						SPFieldLookup spfieldLookup = (SPFieldLookup)spfield;
						string lookupList = spfieldLookup.LookupList;
						if (base.IsGuid(lookupList) && base.FormUrl[lookupList] == null)
						{
							SPList splist = base.Web.Lists[new Guid(lookupList)];
							base.FormUrl[lookupList] = base.Web.Url + "/" + splist.Forms[PAGETYPE.PAGE_DISPLAYFORM].Url;
						}
					}
				}
			}
		}

		// Token: 0x170091E7 RID: 37351
		// (get) Token: 0x0601BFDD RID: 114653 RVA: 0x00981E00 File Offset: 0x00980000
		internal SPListItem ListItem
		{
			get
			{
				try
				{
					if (this._dataNavigator != null && this._dataNavigator is TabularListNavigator)
					{
						TabularListNavigator tabularListNavigator = this._dataNavigator as TabularListNavigator;
						if (tabularListNavigator.DataIterator != null)
						{
							SPDataSourceViewResultItem spdataSourceViewResultItem = tabularListNavigator.DataIterator.Current as SPDataSourceViewResultItem;
							if (spdataSourceViewResultItem != null)
							{
								return spdataSourceViewResultItem.ResultItem as SPListItem;
							}
						}
					}
				}
				catch
				{
				}
				return null;
			}
		}

		// Token: 0x170091E8 RID: 37352
		// (get) Token: 0x0601BFDE RID: 114654 RVA: 0x00981E70 File Offset: 0x00980070
		internal virtual Guid ViewID
		{
			get
			{
				return base.StorageKey;
			}
		}

		// Token: 0x0601BFDF RID: 114655 RVA: 0x00981E78 File Offset: 0x00980078
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected internal override bool RequiresWebPartClientScript()
		{
			return false;
		}

		// Token: 0x170091E9 RID: 37353
		// (get) Token: 0x0601BFE0 RID: 114656 RVA: 0x00981E7B File Offset: 0x0098007B
		// (set) Token: 0x0601BFE1 RID: 114657 RVA: 0x00981E91 File Offset: 0x00980091
		internal override SPList SPList
		{
			get
			{
				if (this._splist == null)
				{
					this.EnsureList();
				}
				return this._splist;
			}
			set
			{
				this._splist = value;
				if (value != null)
				{
					this.ListName = this._splist.InternalName;
				}
			}
		}

		// Token: 0x170091EA RID: 37354
		// (get) Token: 0x0601BFE2 RID: 114658 RVA: 0x00981EAE File Offset: 0x009800AE
		// (set) Token: 0x0601BFE3 RID: 114659 RVA: 0x00981EB6 File Offset: 0x009800B6
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared, true)]
		public bool EnableOriginalValue { get; set; }

		// Token: 0x0601BFE4 RID: 114660 RVA: 0x00981EBF File Offset: 0x009800BF
		internal bool NeedUTCDateTime(SPList list)
		{
			return this.EnableOriginalValue || list.BaseTemplate == SPListTemplateType.Posts || list.BaseTemplate == SPListTemplateType.Categories || list.BaseTemplate == SPListTemplateType.Comments || list.BaseTemplate == SPListTemplateType.Circulation;
		}

		// Token: 0x170091EB RID: 37355
		// (get) Token: 0x0601BFE6 RID: 114662 RVA: 0x00981F0D File Offset: 0x0098010D
		// (set) Token: 0x0601BFE5 RID: 114661 RVA: 0x00981EFF File Offset: 0x009800FF
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public string DisplayName
		{
			get
			{
				return Utility.GetMemberString(this._displayname);
			}
			set
			{
				Utility.SetMemberString(ref this._displayname, value);
			}
		}

		// Token: 0x170091EC RID: 37356
		// (get) Token: 0x0601BFE8 RID: 114664 RVA: 0x00981F28 File Offset: 0x00980128
		// (set) Token: 0x0601BFE7 RID: 114663 RVA: 0x00981F1A File Offset: 0x0098011A
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared)]
		public string ViewFlag
		{
			get
			{
				return Utility.ConvertFromSPViewFlags(((IListWebPart)this).ViewFlags);
			}
			set
			{
				((IListWebPart)this).ViewFlags = Utility.ConvertToSPViewFlags(value);
			}
		}

		// Token: 0x170091ED RID: 37357
		// (get) Token: 0x0601BFEA RID: 114666 RVA: 0x00981F43 File Offset: 0x00980143
		// (set) Token: 0x0601BFE9 RID: 114665 RVA: 0x00981F35 File Offset: 0x00980135
		[Browsable(false)]
		[Personalizable(PersonalizationScope.Shared)]
		public string ViewContentTypeId
		{
			get
			{
				return Utility.GetMemberString(this._viewContentTypeId);
			}
			set
			{
				Utility.SetMemberString(ref this._viewContentTypeId, value);
			}
		}

		// Token: 0x170091EE RID: 37358
		// (get) Token: 0x0601BFEC RID: 114668 RVA: 0x00981F5E File Offset: 0x0098015E
		// (set) Token: 0x0601BFEB RID: 114667 RVA: 0x00981F50 File Offset: 0x00980150
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared)]
		public string Default
		{
			get
			{
				return Utility.GetMemberString(this._default);
			}
			set
			{
				Utility.SetMemberString(ref this._default, value);
			}
		}

		// Token: 0x170091EF RID: 37359
		// (get) Token: 0x0601BFED RID: 114669 RVA: 0x00981F6B File Offset: 0x0098016B
		// (set) Token: 0x0601BFEE RID: 114670 RVA: 0x00981F73 File Offset: 0x00980173
		[Personalizable(PersonalizationScope.Shared)]
		[DefaultValue("")]
		[WebBrowsable(false)]
		public string ListUrl
		{
			get
			{
				return this._listUrl;
			}
			set
			{
				this._listUrl = value;
			}
		}

		// Token: 0x170091F0 RID: 37360
		// (get) Token: 0x0601BFEF RID: 114671 RVA: 0x00981F7C File Offset: 0x0098017C
		// (set) Token: 0x0601BFF0 RID: 114672 RVA: 0x00981F84 File Offset: 0x00980184
		[DefaultValue("")]
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public string ListDisplayName
		{
			get
			{
				return this._listDisplayName;
			}
			set
			{
				this._listDisplayName = value;
			}
		}

		// Token: 0x170091F1 RID: 37361
		// (get) Token: 0x0601BFF1 RID: 114673 RVA: 0x00981F8D File Offset: 0x0098018D
		// (set) Token: 0x0601BFF2 RID: 114674 RVA: 0x00981F98 File Offset: 0x00980198
		[Personalizable(PersonalizationScope.Shared)]
		[DefaultValue("")]
		[WebBrowsable(false)]
		public virtual string ListName
		{
			get
			{
				return this._listName;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					this._listName = string.Empty;
					this._listId = Guid.Empty;
					return;
				}
				Guid empty = Guid.Empty;
				if (!Microsoft.SharePoint.Utilities.SPUtility.TryParseGuid(value, out empty))
				{
					throw new DataFormWebPartException(WebPartPageResource.GetString("ListIdMustBeValidGuidFormat"));
				}
				this._listId = empty;
				this._listName = empty.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170091F2 RID: 37362
		// (get) Token: 0x0601BFF3 RID: 114675 RVA: 0x00982008 File Offset: 0x00980208
		// (set) Token: 0x0601BFF4 RID: 114676 RVA: 0x009820B8 File Offset: 0x009802B8
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		public Guid ListId
		{
			get
			{
				this.EnsureList();
				if (this._listId == Guid.Empty && this._splist != null && (SPContext.Current == null || !SPContext.Current.IsDesignTime))
				{
					this.ListName = this._splist.ID.ToString("B");
					if (this.ViewId == 0 && this.ViewFlags == SPViewFlags.None)
					{
						if (this._splist.DefaultView != null)
						{
							this.ViewId = Convert.ToInt32(this._splist.DefaultView.BaseViewID, CultureInfo.InvariantCulture);
						}
						this.ViewFlags = SPViewFlags.Html | SPViewFlags.TabularView;
					}
				}
				return this._listId;
			}
			set
			{
				if (value == Guid.Empty)
				{
					this._listId = Guid.Empty;
					this._listName = string.Empty;
					return;
				}
				this._listId = value;
				this._listName = value.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x170091F3 RID: 37363
		// (get) Token: 0x0601BFF6 RID: 114678 RVA: 0x00982115 File Offset: 0x00980315
		// (set) Token: 0x0601BFF5 RID: 114677 RVA: 0x0098210C File Offset: 0x0098030C
		[DefaultValue(0)]
		[WebBrowsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int ViewId
		{
			get
			{
				return this._viewid;
			}
			set
			{
				this._viewid = value;
			}
		}

		// Token: 0x170091F4 RID: 37364
		// (get) Token: 0x0601BFF8 RID: 114680 RVA: 0x00982126 File Offset: 0x00980326
		// (set) Token: 0x0601BFF7 RID: 114679 RVA: 0x0098211D File Offset: 0x0098031D
		[DefaultValue(SPViewFlags.Unknown)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared)]
		public SPViewFlags ViewFlags
		{
			get
			{
				return this._viewflags;
			}
			set
			{
				this._viewflags = value;
			}
		}

		// Token: 0x170091F5 RID: 37365
		// (get) Token: 0x0601BFF9 RID: 114681 RVA: 0x0098212E File Offset: 0x0098032E
		// (set) Token: 0x0601BFFA RID: 114682 RVA: 0x00982136 File Offset: 0x00980336
		[Personalizable(PersonalizationScope.Shared)]
		[DefaultValue(PAGETYPE.PAGE_NORMALVIEW)]
		[WebBrowsable(false)]
		public PAGETYPE PageType
		{
			get
			{
				return this._pagetype;
			}
			set
			{
				this._pagetype = value;
			}
		}

		// Token: 0x170091F6 RID: 37366
		// (get) Token: 0x0601BFFB RID: 114683 RVA: 0x00982140 File Offset: 0x00980340
		// (set) Token: 0x0601BFFC RID: 114684 RVA: 0x00982188 File Offset: 0x00980388
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebPartStorage(Storage.None)]
		public virtual IDataSource DataSource
		{
			get
			{
				if (this._dataSource == null)
				{
					this.ConnectToDataSourceControl();
				}
				if (this._dataSourceFromControl)
				{
					Control control = this._dataSource as Control;
					if (control != null && control.Parent == null)
					{
						this.AddDataSourceControls();
					}
				}
				return this._dataSource;
			}
			set
			{
				if (this._dataSourceFromControl)
				{
					this._dataSource.DataSourceChanged -= this.OnDataSourceChanged;
				}
				if (this._dataSource != null)
				{
					if (this._dataSource is IHierarchicalDataSource)
					{
						UpdateableHierarchicalView updateableHierarchicalView = ((IHierarchicalDataSource)this._dataSource).GetHierarchicalView(string.Empty) as UpdateableHierarchicalView;
						if (updateableHierarchicalView != null)
						{
							updateableHierarchicalView.UpdateableHierarchicalViewChanged -= this.OnDataSourceViewChanged;
						}
					}
					DataSourceView dataSourceView = this._dataSource.GetView(string.Empty);
					if (dataSourceView != null)
					{
						dataSourceView.DataSourceViewChanged -= this.OnDataSourceViewChanged;
					}
				}
				this._dataSourceFromControl = false;
				this._connected = value != null;
				this._dataSource = value;
			}
		}

		// Token: 0x170091F7 RID: 37367
		// (get) Token: 0x0601BFFD RID: 114685 RVA: 0x0098223C File Offset: 0x0098043C
		// (set) Token: 0x0601BFFE RID: 114686 RVA: 0x00982484 File Offset: 0x00980684
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared, true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[RequiresDesignerPermission]
		public string DataSourcesString
		{
			get
			{
				if (this._dataSourcesString.Length == 0 && this.DataSources.Count > 0)
				{
					IDesignerHost designerHost = null;
					if (this.Page != null && this.Page.Site != null)
					{
						designerHost = this.Page.Site.GetService(typeof(IDesignerHost)) as IDesignerHost;
					}
					StringBuilder stringBuilder = new StringBuilder();
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					string text = string.Empty;
					try
					{
						if (this.Page != null && !base.DesignMode)
						{
							text = SPAlternateUrl.GetOriginalUriFromRequest(this.Page.Request).ToString();
						}
					}
					catch (HttpException)
					{
					}
					foreach (object obj in this.DataSources)
					{
						Control control = (Control)obj;
						string text2;
						if (designerHost != null)
						{
							text2 = ControlPersister.PersistControl(control, designerHost);
						}
						else
						{
							if (base.Web == null)
							{
								throw new Exception("DataSourceString property cannot be created without IDesignerHost or Page or Web");
							}
							text2 = WebControlMarkupService.GeneratePersistenceHtml(control, text, base.Web.Url);
						}
						Type type = control.GetType();
						Type typeFromHandle = typeof(WebControl);
						if (type.Namespace != typeFromHandle.Namespace || type.Assembly != typeFromHandle.Assembly)
						{
							int num = text2.IndexOf('<') + 1;
							int num2 = text2.IndexOf(':', num);
							stringBuilder.Append(this.GenerateRegisterDirective(text2.Substring(num, num2 - num), type, dictionary));
						}
						int num3 = text2.IndexOf("DataFormParameter");
						if (num3 != -1)
						{
							Type typeFromHandle2 = typeof(DataFormParameter);
							int num4 = num3 - 1;
							int num5 = num4 - 1;
							while (text2[num5 - 1] != '<')
							{
								num5--;
							}
							stringBuilder.Append(this.GenerateRegisterDirective(text2.Substring(num5, num4 - num5), typeFromHandle2, dictionary));
						}
						stringBuilder.Append(text2);
					}
					this._dataSourcesString = stringBuilder.ToString();
				}
				return this._dataSourcesString;
			}
			set
			{
				if (this._dataSourcesString.Length > 0 && this._dataSourcesString != value)
				{
					this.DfwpCacheInvalidate(Storage.Shared, "DfwpDataSourcesCache", false);
				}
				this._dataSourcesString = value;
			}
		}

		// Token: 0x0601BFFF RID: 114687 RVA: 0x009824B8 File Offset: 0x009806B8
		private string GenerateRegisterDirective(string tagPrefix, Type type, Dictionary<string, object> registerDirectives)
		{
			string text = string.Empty;
			string text2 = (tagPrefix + type.Namespace + type.Assembly.FullName).ToLower(CultureInfo.InvariantCulture);
			if (!registerDirectives.ContainsKey(text2))
			{
				registerDirectives.Add(text2, null);
				text = "<%@ Register TagPrefix=\"";
				text += tagPrefix;
				text += "\" Namespace=\"";
				text += type.Namespace;
				text += "\" Assembly=\"";
				text += type.Assembly.FullName;
				text += "\" %>";
			}
			return text;
		}

		// Token: 0x170091F8 RID: 37368
		// (get) Token: 0x0601C000 RID: 114688 RVA: 0x00982550 File Offset: 0x00980750
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Browsable(false)]
		[WebPartStorage(Storage.None)]
		public virtual DataSourceCollection DataSources
		{
			get
			{
				if (this._dataSources == null)
				{
					this._dataSources = new DataSourceCollection();
				}
				if (this._dataSources.Count == 0 && this._dataSourcesString.Length > 0 && this.Page != null)
				{
					DataSourceCollection dataSourceCollection = (this.ShouldCacheDataSource ? ((DataSourceCollection)this.DfwpCacheRead(Storage.Shared, "DfwpDataSourcesCache", false)) : null);
					if (dataSourceCollection != null)
					{
						for (int i = 0; i < dataSourceCollection.Count; i++)
						{
							ICloneable cloneable = dataSourceCollection[i] as ICloneable;
							if (cloneable == null)
							{
								this._dataSources.Clear();
								dataSourceCollection = null;
								break;
							}
							object obj = cloneable.Clone();
							if (!(obj is IDataSource))
							{
								this._dataSources.Clear();
								dataSourceCollection = null;
								break;
							}
							this._dataSources.Add((IDataSource)obj);
						}
					}
					if (dataSourceCollection == null)
					{
						if (base.Web != null)
						{
							EditingPageParser.VerifyControlOnSafeList(this._dataSourcesString.Trim(), null, base.Web, true, false);
						}
						bool flag = false;
						if (this.Page.AppRelativeVirtualPath == null)
						{
							this.Page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
						}
						string text = this._dataSourcesString.Trim();
						Control control;
						using (new AllowUnsafeControlsOverride())
						{
							control = this.Page.ParseControl(text, false);
						}
						foreach (object obj2 in control.Controls)
						{
							Control control2 = (Control)obj2;
							if (control2 is IDataSource)
							{
								this._dataSources.Add((IDataSource)control2);
							}
							if (!(control2 is ICloneable))
							{
								flag = true;
							}
						}
						if (this.ShouldCacheDataSource && !flag)
						{
							this.DfwpCacheWrite(Storage.Shared, "DfwpDataSourcesCache", false, this._dataSources, this.CacheXslTimeOut);
						}
					}
				}
				return this._dataSources;
			}
		}

		// Token: 0x170091F9 RID: 37369
		// (get) Token: 0x0601C001 RID: 114689 RVA: 0x00982748 File Offset: 0x00980948
		// (set) Token: 0x0601C002 RID: 114690 RVA: 0x00982750 File Offset: 0x00980950
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared, true)]
		public int PageSize
		{
			get
			{
				return this._pageSize;
			}
			set
			{
				this._pageSize = value;
			}
		}

		// Token: 0x170091FA RID: 37370
		// (get) Token: 0x0601C003 RID: 114691 RVA: 0x00982759 File Offset: 0x00980959
		// (set) Token: 0x0601C004 RID: 114692 RVA: 0x00982761 File Offset: 0x00980961
		[Personalizable(PersonalizationScope.Shared, true)]
		[WebBrowsable(false)]
		public bool UseSQLDataSourcePaging
		{
			get
			{
				return this._useSQLDataSourcePaging;
			}
			set
			{
				this._useSQLDataSourcePaging = value;
			}
		}

		// Token: 0x170091FB RID: 37371
		// (get) Token: 0x0601C005 RID: 114693 RVA: 0x0098276A File Offset: 0x0098096A
		// (set) Token: 0x0601C006 RID: 114694 RVA: 0x00982772 File Offset: 0x00980972
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared, true)]
		public string DataSourceID
		{
			get
			{
				return this._dataSourceID;
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (value != null && value.CompareTo(this._dataSourceID) != 0)
				{
					this._dataSourceID = value;
					this._requiresDataBinding = true;
					this._connected = false;
					this._partContent = string.Empty;
				}
			}
		}

		// Token: 0x170091FC RID: 37372
		// (get) Token: 0x0601C007 RID: 114695 RVA: 0x009827AF File Offset: 0x009809AF
		// (set) Token: 0x0601C008 RID: 114696 RVA: 0x009827B7 File Offset: 0x009809B7
		[Personalizable(PersonalizationScope.Shared, true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[Resources("DataViewWebPartSampleDataLiteral", "Miscellaneous", "DataViewWebPartSampleDataDescription")]
		[WebBrowsable(true)]
		public string SampleData
		{
			get
			{
				return this._sampleData;
			}
			set
			{
				this._sampleData = value;
				if (!string.IsNullOrEmpty(this._sampleData) && this._sampleData.StartsWith("\r\n"))
				{
					this._sampleData = this._sampleData.Substring(2);
				}
			}
		}

		// Token: 0x170091FD RID: 37373
		// (get) Token: 0x0601C009 RID: 114697 RVA: 0x009827F1 File Offset: 0x009809F1
		// (set) Token: 0x0601C00A RID: 114698 RVA: 0x009827F9 File Offset: 0x009809F9
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared, true)]
		public bool ShowWithSampleData
		{
			get
			{
				return this._showWithSampleData;
			}
			set
			{
				this._showWithSampleData = value;
			}
		}

		// Token: 0x170091FE RID: 37374
		// (get) Token: 0x0601C00B RID: 114699 RVA: 0x00982802 File Offset: 0x00980A02
		// (set) Token: 0x0601C00C RID: 114700 RVA: 0x0098280C File Offset: 0x00980A0C
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[RequiresDesignerPermission]
		[Personalizable(PersonalizationScope.Shared)]
		[Resources("XslLiteral", "Miscellaneous", "Xsl")]
		[WebBrowsable(false)]
		public virtual string Xsl
		{
			get
			{
				return this._xsl;
			}
			set
			{
				if (this._xsl != null && this._xsl != value && (value == null || value.Trim() != this._xsl.Trim()))
				{
					this.ResetXslCache();
				}
				Utility.SetMemberString(ref this._xsl, value);
			}
		}

		// Token: 0x0601C00D RID: 114701 RVA: 0x0098285C File Offset: 0x00980A5C
		protected void ResetXslCache()
		{
			this._cachedXSL = null;
			this._customizedXsl = null;
			if (base.IsDesignTime)
			{
				return;
			}
			if (this.Page == null)
			{
				if (base.Web != null && base.Web.Site != null)
				{
					MemoryPartCache.ClearCachedData(HttpContext.Current, base.Web.Site.ID, this);
				}
				return;
			}
			this.DfwpCacheInvalidate(Storage.Shared, "DfwpXslFilesHashCache", true);
			if (this.XslLink != null && this.XslLink.Length > 0)
			{
				this.DfwpCacheInvalidate(Storage.Shared, this.GetXSLLinkKey(this.XslLink), true);
				return;
			}
			this.DfwpCacheInvalidate(Storage.Shared, "DfwpXslCache", false);
		}

		// Token: 0x170091FF RID: 37375
		// (get) Token: 0x0601C00E RID: 114702 RVA: 0x00982900 File Offset: 0x00980B00
		// (set) Token: 0x0601C00F RID: 114703 RVA: 0x0098293F File Offset: 0x00980B3F
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[WebBrowsable(false)]
		[Personalizable(PersonalizationScope.Shared, true)]
		public string DataFields
		{
			get
			{
				XmlTextReader xmlTextReader = new XmlTextReader(new StringReader("<data>" + Utility.GetMemberString(this._datafields) + "</data>"));
				xmlTextReader.MoveToContent();
				return xmlTextReader.ReadString();
			}
			set
			{
				Utility.SetMemberString(ref this._datafields, value);
			}
		}

		// Token: 0x17009200 RID: 37376
		// (get) Token: 0x0601C010 RID: 114704 RVA: 0x0098294D File Offset: 0x00980B4D
		[Browsable(false)]
		public string FilterField
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17009201 RID: 37377
		// (get) Token: 0x0601C011 RID: 114705 RVA: 0x00982950 File Offset: 0x00980B50
		[Browsable(false)]
		public string FilterValue
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17009202 RID: 37378
		// (get) Token: 0x0601C012 RID: 114706 RVA: 0x00982953 File Offset: 0x00980B53
		// (set) Token: 0x0601C013 RID: 114707 RVA: 0x0098295B File Offset: 0x00980B5B
		[WebBrowsable(true)]
		[Resources("DataFormWebPartAsyncRefresh", "DataFormWebPartAJAXOptions", "DataFormWebPartAsyncRefreshDescription")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Personalizable(PersonalizationScope.Shared)]
		public virtual bool AsyncRefresh
		{
			get
			{
				return this._asyncRefresh;
			}
			set
			{
				this._asyncRefresh = value;
				if (!this._asyncRefresh)
				{
					this._manualRefresh = false;
				}
			}
		}

		// Token: 0x17009203 RID: 37379
		// (get) Token: 0x0601C014 RID: 114708 RVA: 0x00982973 File Offset: 0x00980B73
		// (set) Token: 0x0601C015 RID: 114709 RVA: 0x0098297B File Offset: 0x00980B7B
		[PersistenceMode(PersistenceMode.Attribute)]
		[WebBrowsable(true)]
		[Resources("DataFormWebPartManualRefresh", "DataFormWebPartAJAXOptions", "DataFormWebPartManualRefreshDescription")]
		[Personalizable(PersonalizationScope.Shared)]
		public virtual bool ManualRefresh
		{
			get
			{
				return this._manualRefresh;
			}
			set
			{
				this._manualRefresh = value;
				if (this._manualRefresh)
				{
					this._asyncRefresh = true;
				}
			}
		}

		// Token: 0x17009204 RID: 37380
		// (get) Token: 0x0601C016 RID: 114710 RVA: 0x00982993 File Offset: 0x00980B93
		// (set) Token: 0x0601C017 RID: 114711 RVA: 0x009829B8 File Offset: 0x00980BB8
		[Resources("DataFormWebPartAutoRefresh", "DataFormWebPartAJAXOptions", "DataFormWebPartAutoRefreshDescription")]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(true)]
		public virtual bool AutoRefresh
		{
			get
			{
				return this._autoRefresh && (SPWebService.ContentService == null || SPWebService.ContentService.DFWPAutoRefreshEnabled);
			}
			set
			{
				this._autoRefresh = value;
				if (this._autoRefresh)
				{
					this._asyncRefresh = true;
				}
			}
		}

		// Token: 0x17009205 RID: 37381
		// (get) Token: 0x0601C018 RID: 114712 RVA: 0x009829D0 File Offset: 0x00980BD0
		// (set) Token: 0x0601C019 RID: 114713 RVA: 0x009829D8 File Offset: 0x00980BD8
		[Resources("DataFormWebPartAutoRefreshInterval", "DataFormWebPartAJAXOptions", "DataFormWebPartAutoRefreshIntervalDescription")]
		[WebBrowsable(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[PersistenceMode(PersistenceMode.Attribute)]
		public virtual int AutoRefreshInterval
		{
			get
			{
				return this._autoRefreshInterval;
			}
			set
			{
				if (value >= 15)
				{
					this._autoRefreshInterval = value;
					return;
				}
				throw new NotSupportedException();
			}
		}

		// Token: 0x17009206 RID: 37382
		// (get) Token: 0x0601C01A RID: 114714 RVA: 0x009829EC File Offset: 0x00980BEC
		// (set) Token: 0x0601C01B RID: 114715 RVA: 0x009829F4 File Offset: 0x00980BF4
		internal bool EditMode
		{
			get
			{
				return this._editMode;
			}
			set
			{
				this._editMode = value;
			}
		}

		// Token: 0x17009207 RID: 37383
		// (get) Token: 0x0601C01C RID: 114716 RVA: 0x009829FD File Offset: 0x00980BFD
		public override bool IsPrivilegedUser
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009208 RID: 37384
		// (get) Token: 0x0601C01D RID: 114717 RVA: 0x00982A00 File Offset: 0x00980C00
		// (set) Token: 0x0601C01E RID: 114718 RVA: 0x00982A08 File Offset: 0x00980C08
		[Personalizable(PersonalizationScope.Shared)]
		[Resources("DataViewWebPartNoDefaultStyleLiteral", "Miscellaneous", "DataViewWebPartNoDefaultStyleDescription")]
		[WebBrowsable(false)]
		public virtual string NoDefaultStyle
		{
			get
			{
				return this._noDefaultStyle;
			}
			set
			{
				Utility.SetMemberString(ref this._noDefaultStyle, value);
				base.UseDefaultStyles = 0 != string.Compare(this._noDefaultStyle, "TRUE", StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x17009209 RID: 37385
		// (get) Token: 0x0601C01F RID: 114719 RVA: 0x00982A33 File Offset: 0x00980C33
		// (set) Token: 0x0601C020 RID: 114720 RVA: 0x00982A3B File Offset: 0x00980C3B
		[DefaultValue("")]
		[Personalizable(PersonalizationScope.Shared)]
		[WebBrowsable(false)]
		[Resources("DataViewWebPartParameterBindingsLiteral", "Miscellaneous", "DataViewWebPartParameterBindingsDescription")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		public virtual string ParameterBindings
		{
			get
			{
				return this._paramBindings;
			}
			set
			{
				Utility.SetMemberString(ref this._paramBindings, value);
				this._bParameterBindingResolved = false;
			}
		}

		// Token: 0x1700920A RID: 37386
		// (get) Token: 0x0601C021 RID: 114721 RVA: 0x00982A50 File Offset: 0x00980C50
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ParameterNameValueHashtable ParameterValues
		{
			get
			{
				if ((ParameterNameValueHashtable)this.ViewState["ParamValues"] == null)
				{
					this.ViewState["ParamValues"] = new ParameterNameValueHashtable();
				}
				return (ParameterNameValueHashtable)this.ViewState["ParamValues"];
			}
		}

		// Token: 0x1700920B RID: 37387
		// (get) Token: 0x0601C022 RID: 114722 RVA: 0x00982AA0 File Offset: 0x00980CA0
		// (set) Token: 0x0601C023 RID: 114723 RVA: 0x00982AB7 File Offset: 0x00980CB7
		[WebPartStorage(Storage.None)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public string NoFilterField
		{
			get
			{
				return (string)this.ViewState["NoFilterField"];
			}
			set
			{
				this.ViewState["NoFilterField"] = value;
			}
		}

		// Token: 0x1700920C RID: 37388
		// (get) Token: 0x0601C024 RID: 114724 RVA: 0x00982ACC File Offset: 0x00980CCC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public ParameterNameValueHashtable FilterValues
		{
			get
			{
				ParameterNameValueHashtable parameterNameValueHashtable = new ParameterNameValueHashtable();
				foreach (string text in this.FilterOperations.Keys)
				{
					parameterNameValueHashtable.Set(text, this.FilterOperations[text].FilterValue);
				}
				return parameterNameValueHashtable;
			}
		}

		// Token: 0x1700920D RID: 37389
		// (get) Token: 0x0601C025 RID: 114725 RVA: 0x00982B3C File Offset: 0x00980D3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[WebPartStorage(Storage.None)]
		public Dictionary<string, FilterOperation> FilterOperations
		{
			get
			{
				if ((Dictionary<string, FilterOperation>)this.ViewState["FilterOperations"] == null)
				{
					this.ViewState["FilterOperations"] = new Dictionary<string, FilterOperation>();
				}
				return (Dictionary<string, FilterOperation>)this.ViewState["FilterOperations"];
			}
		}

		// Token: 0x1700920E RID: 37390
		// (get) Token: 0x0601C026 RID: 114726 RVA: 0x00982B8C File Offset: 0x00980D8C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[WebPartStorage(Storage.None)]
		public Dictionary<string, string> ConnectionFilters
		{
			get
			{
				if ((Dictionary<string, string>)this.ViewState["CoonnectionDictionary"] == null)
				{
					this.ViewState["CoonnectionDictionary"] = new Dictionary<string, string>();
				}
				return (Dictionary<string, string>)this.ViewState["CoonnectionDictionary"];
			}
		}

		// Token: 0x1700920F RID: 37391
		// (get) Token: 0x0601C027 RID: 114727 RVA: 0x00982BDC File Offset: 0x00980DDC
		internal Dictionary<string, FilterOperation> SavedFilterOperations
		{
			get
			{
				if (this.savedFilterOperations == null)
				{
					this.savedFilterOperations = new Dictionary<string, FilterOperation>();
				}
				return this.savedFilterOperations;
			}
		}

		// Token: 0x17009210 RID: 37392
		// (get) Token: 0x0601C028 RID: 114728 RVA: 0x00982BF7 File Offset: 0x00980DF7
		// (set) Token: 0x0601C029 RID: 114729 RVA: 0x00982BFF File Offset: 0x00980DFF
		[WebBrowsable(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[HtmlDesigner("", HtmlEditorBuilderType = "file")]
		[Resources("DataViewWebPartXslLinkLiteral", "Miscellaneous", "DataFormWebPartXslLinkDescription")]
		[ManagedLink(Fixup = true)]
		[RequiresDesignerPermission]
		public string XslLink
		{
			get
			{
				return this._xslLink;
			}
			set
			{
				Utility.SetMemberString(ref this._xslLink, value);
				this._cachedXSL = null;
				this._customizedXsl = null;
				this._bypassXSLCache = false;
			}
		}

		// Token: 0x17009211 RID: 37393
		// (get) Token: 0x0601C02A RID: 114730 RVA: 0x00982C22 File Offset: 0x00980E22
		// (set) Token: 0x0601C02B RID: 114731 RVA: 0x00982C2A File Offset: 0x00980E2A
		[DefaultValue(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Resources("DataViewWebPartCacheXslStorageLiteral", "Miscellaneous", "DataViewWebPartCacheXslStorageDescription")]
		[WebBrowsable(true)]
		public bool CacheXslStorage
		{
			get
			{
				return this._cacheXslStorage;
			}
			set
			{
				this._cacheXslStorage = value;
				this._cacheDataSource = value;
			}
		}

		// Token: 0x17009212 RID: 37394
		// (get) Token: 0x0601C02C RID: 114732 RVA: 0x00982C3A File Offset: 0x00980E3A
		// (set) Token: 0x0601C02D RID: 114733 RVA: 0x00982C51 File Offset: 0x00980E51
		[WebBrowsable(true)]
		[Personalizable(PersonalizationScope.Shared)]
		[Resources("DataFormWebPartXSLTCacheTimeoutLiteral", "Miscellaneous", "DataFormWebPartXSLTCacheTimeoutDescription")]
		[DefaultValue(86400)]
		public int CacheXslTimeOut
		{
			get
			{
				if (this._cacheXslTimeOut > 0)
				{
					return this._cacheXslTimeOut;
				}
				return 86400;
			}
			set
			{
				this._cacheXslTimeOut = value;
			}
		}

		// Token: 0x17009213 RID: 37395
		// (get) Token: 0x0601C02F RID: 114735 RVA: 0x00982C63 File Offset: 0x00980E63
		// (set) Token: 0x0601C02E RID: 114734 RVA: 0x00982C5A File Offset: 0x00980E5A
		[Personalizable(PersonalizationScope.Shared)]
		[Resources("DataFormWebPartFireInitialRowLiteral", "Miscellaneous", "DataFormWebPartFireInitialRowDescription")]
		[WebBrowsable(true)]
		[DefaultValue(true)]
		public bool FireInitialRow
		{
			get
			{
				return this._fireInitialRow;
			}
			set
			{
				this._fireInitialRow = value;
			}
		}

		// Token: 0x17009214 RID: 37396
		// (get) Token: 0x0601C030 RID: 114736 RVA: 0x00982C6B File Offset: 0x00980E6B
		// (set) Token: 0x0601C031 RID: 114737 RVA: 0x00982C73 File Offset: 0x00980E73
		private string DscText
		{
			get
			{
				return this._dscText;
			}
			set
			{
				if (value == null || this._dscText == null)
				{
					this._dscText = value;
				}
			}
		}

		// Token: 0x17009215 RID: 37397
		// (get) Token: 0x0601C032 RID: 114738 RVA: 0x00982C87 File Offset: 0x00980E87
		// (set) Token: 0x0601C033 RID: 114739 RVA: 0x00982C90 File Offset: 0x00980E90
		private ParameterCollection SqlSelectParameters
		{
			get
			{
				return this._sqlSelectParameters;
			}
			set
			{
				if (value == null)
				{
					this._sqlSelectParameters = null;
					return;
				}
				if (this._sqlSelectParameters == null)
				{
					this._sqlSelectParameters = new ParameterCollection();
					foreach (object obj in value)
					{
						Parameter parameter = (Parameter)obj;
						this._sqlSelectParameters.Add(parameter);
					}
				}
			}
		}

		// Token: 0x17009216 RID: 37398
		// (get) Token: 0x0601C034 RID: 114740 RVA: 0x00982D08 File Offset: 0x00980F08
		internal string WebPartHashKey
		{
			get
			{
				if (this._webPartHashKey == null)
				{
					string text = null;
					if (base.WebPartManager != null)
					{
						text = base.WebPartManager.RequestedFileHash;
					}
					else if (HttpContext.Current != null)
					{
						SPRequestModuleData requestData = SPRequestModuleData.GetRequestData(HttpContext.Current, false);
						if (requestData != null && requestData.RequestedFile != null)
						{
							text = requestData.RequestedFile.GetVirtualPathProviderFileHash(HttpContext.Current, requestData);
						}
					}
					this._webPartHashKey = ((text != null) ? (text + this.UniqueID) : string.Empty);
				}
				return this._webPartHashKey;
			}
		}

		// Token: 0x17009217 RID: 37399
		// (get) Token: 0x0601C035 RID: 114741 RVA: 0x00982D87 File Offset: 0x00980F87
		// (set) Token: 0x0601C036 RID: 114742 RVA: 0x00982D8F File Offset: 0x00980F8F
		private bool RequiresDataBinding
		{
			get
			{
				return this._requiresDataBinding;
			}
			set
			{
				this._requiresDataBinding = value;
			}
		}

		// Token: 0x17009218 RID: 37400
		// (get) Token: 0x0601C037 RID: 114743 RVA: 0x00982D98 File Offset: 0x00980F98
		private static Regex RunatChecker
		{
			get
			{
				if (DataFormWebPart._runatCheck == null)
				{
					DataFormWebPart._runatCheck = new Regex("runat=\"server\"", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);
				}
				return DataFormWebPart._runatCheck;
			}
		}

		// Token: 0x17009219 RID: 37401
		// (get) Token: 0x0601C038 RID: 114744 RVA: 0x00982DBC File Offset: 0x00980FBC
		protected internal virtual bool ShouldCacheTransform
		{
			get
			{
				return !this._bypassXSLCache && !DataFormWebPart.XSL_DEBUGGING_ENABLED && this._cacheXslStorage && (this.IsGhosted || SPFileLevel.Published == this._fileLevel || this._fileLevel == (SPFileLevel)0 || !string.IsNullOrEmpty(this.XslLink));
			}
		}

		// Token: 0x1700921A RID: 37402
		// (get) Token: 0x0601C039 RID: 114745 RVA: 0x00982E0B File Offset: 0x0098100B
		protected virtual bool ShouldCacheDataSource
		{
			get
			{
				return this._cacheDataSource;
			}
		}

		// Token: 0x1700921B RID: 37403
		// (get) Token: 0x0601C03A RID: 114746 RVA: 0x00982E14 File Offset: 0x00981014
		internal virtual string XslText
		{
			get
			{
				if (this._cachedXSL != null)
				{
					return this._cachedXSL;
				}
				if (this.XslLink != null)
				{
					int num = this.XslLink.ToLower(CultureInfo.InvariantCulture).IndexOf("/_layouts/");
					if (num >= 0)
					{
						Uri uri = new Uri(Microsoft.SharePoint.Utilities.SPUtility.GetGenericSetupPathBase());
						string text = HostingEnvironment.MapPath(this.XslLink);
						Uri uri2 = new Uri(text);
						if (uri.IsBaseOf(uri2))
						{
							using (StreamReader streamReader = new StreamReader(text))
							{
								this._cachedXSL = streamReader.ReadToEnd();
								goto IL_00EE;
							}
						}
						throw new InvalidOperationException();
					}
					base.TryToGetFileAndTimeLevelFromDatabase((this.Page == null || Utility.CheckForCustomToolpane(this.Page)) ? new Uri(new Uri(base.Web.Url), this.XslLink) : base.GetFullURLPath(this.XslLink), out this._cachedXSL, out this._xslLinkTime, out this._xslFileLevel);
				}
				else
				{
					this._cachedXSL = this.Xsl;
				}
				IL_00EE:
				return this._cachedXSL;
			}
		}

		// Token: 0x1700921C RID: 37404
		// (get) Token: 0x0601C03B RID: 114747 RVA: 0x00982F28 File Offset: 0x00981128
		// (set) Token: 0x0601C03C RID: 114748 RVA: 0x00982F43 File Offset: 0x00981143
		private OrderedDictionary DataBindingsById
		{
			get
			{
				if (this._dataBindingsById == null)
				{
					this._dataBindingsById = new OrderedDictionary();
				}
				return this._dataBindingsById;
			}
			set
			{
				this._dataBindingsById = value;
			}
		}

		// Token: 0x1700921D RID: 37405
		// (get) Token: 0x0601C03D RID: 114749 RVA: 0x00982F4C File Offset: 0x0098114C
		// (set) Token: 0x0601C03E RID: 114750 RVA: 0x00982F67 File Offset: 0x00981167
		private OrderedDictionary DataBindingsByKey
		{
			get
			{
				if (this._dataBindingsByKey == null)
				{
					this._dataBindingsByKey = new OrderedDictionary();
				}
				return this._dataBindingsByKey;
			}
			set
			{
				this._dataBindingsByKey = value;
			}
		}

		// Token: 0x1700921E RID: 37406
		// (get) Token: 0x0601C03F RID: 114751 RVA: 0x00982F70 File Offset: 0x00981170
		private OrderedDictionary ChangedKeys
		{
			get
			{
				if (this._changedKeys == null)
				{
					this._changedKeys = new OrderedDictionary();
				}
				return this._changedKeys;
			}
		}

		// Token: 0x1700921F RID: 37407
		// (get) Token: 0x0601C040 RID: 114752 RVA: 0x00982F8B File Offset: 0x0098118B
		private List<DataFormWebPart.DataBindingInfo> InsertBindings
		{
			get
			{
				if (this._insertBindings == null)
				{
					this._insertBindings = new List<DataFormWebPart.DataBindingInfo>();
				}
				return this._insertBindings;
			}
		}

		// Token: 0x17009220 RID: 37408
		// (get) Token: 0x0601C041 RID: 114753 RVA: 0x00982FA6 File Offset: 0x009811A6
		private Dictionary<string, object> OriginalValues
		{
			get
			{
				if (this.ViewState["OriginalValues"] == null)
				{
					this.ViewState["OriginalValues"] = new Dictionary<string, object>();
				}
				return (Dictionary<string, object>)this.ViewState["OriginalValues"];
			}
		}

		// Token: 0x17009221 RID: 37409
		// (get) Token: 0x0601C042 RID: 114754 RVA: 0x00982FE4 File Offset: 0x009811E4
		internal Dictionary<string, SPContext> FormContexts
		{
			get
			{
				if (this._formContexts == null)
				{
					this._formContexts = new Dictionary<string, SPContext>();
				}
				return this._formContexts;
			}
		}

		// Token: 0x17009222 RID: 37410
		// (get) Token: 0x0601C043 RID: 114755 RVA: 0x00982FFF File Offset: 0x009811FF
		// (set) Token: 0x0601C044 RID: 114756 RVA: 0x00983007 File Offset: 0x00981207
		private bool InsertFieldChanged
		{
			get
			{
				return this._insertFieldChanged;
			}
			set
			{
				this._insertFieldChanged = value;
			}
		}

		// Token: 0x17009223 RID: 37411
		// (get) Token: 0x0601C045 RID: 114757 RVA: 0x00983010 File Offset: 0x00981210
		private bool UsingHierarchicalDataSource
		{
			get
			{
				return this.DataSource is IHierarchicalDataSource;
			}
		}

		// Token: 0x17009224 RID: 37412
		// (get) Token: 0x0601C046 RID: 114758 RVA: 0x00983020 File Offset: 0x00981220
		protected ArrayList IntermediateFormActions
		{
			get
			{
				if (this.ViewState["IntermediateFormActions"] == null)
				{
					this.ViewState["IntermediateFormActions"] = new ArrayList();
				}
				return (ArrayList)this.ViewState["IntermediateFormActions"];
			}
		}

		// Token: 0x17009225 RID: 37413
		// (get) Token: 0x0601C047 RID: 114759 RVA: 0x00983060 File Offset: 0x00981260
		private XmlNamespaceManager NamespaceManager
		{
			get
			{
				if (this._namespaceManager == null)
				{
					this._namespaceManager = new XmlNamespaceManager(new NameTable());
					XmlDocument xmlDocument = new XmlDocument();
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.XslText)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlDocument.Load(xmlTextReader);
					}
					XPathNavigator xpathNavigator = xmlDocument.DocumentElement.CreateNavigator();
					if (xpathNavigator.MoveToFirstNamespace(XPathNamespaceScope.All))
					{
						do
						{
							this._namespaceManager.AddNamespace(xpathNavigator.LocalName, xpathNavigator.Value);
						}
						while (xpathNavigator.MoveToNextNamespace(XPathNamespaceScope.All));
					}
				}
				return this._namespaceManager;
			}
		}

		// Token: 0x17009226 RID: 37414
		// (get) Token: 0x0601C048 RID: 114760 RVA: 0x00983104 File Offset: 0x00981304
		private bool ValidatorsAreValid
		{
			get
			{
				if (this._validatorsAreValid != null)
				{
					return this._validatorsAreValid.Value;
				}
				this._validatorsAreValid = new bool?(true);
				foreach (object obj in this.Validators)
				{
					IValidator validator = (IValidator)obj;
					validator.Validate();
					if (this._validatorsAreValid.Value && !validator.IsValid)
					{
						this._validatorsAreValid = new bool?(false);
					}
				}
				return this._validatorsAreValid.Value;
			}
		}

		// Token: 0x17009227 RID: 37415
		// (get) Token: 0x0601C049 RID: 114761 RVA: 0x009831B0 File Offset: 0x009813B0
		// (set) Token: 0x0601C04A RID: 114762 RVA: 0x009831CB File Offset: 0x009813CB
		private ValidatorCollection Validators
		{
			get
			{
				if (this._validators == null)
				{
					this._validators = new ValidatorCollection();
				}
				return this._validators;
			}
			set
			{
				this._validators = value;
			}
		}

		// Token: 0x17009228 RID: 37416
		// (get) Token: 0x0601C04C RID: 114764 RVA: 0x009831E4 File Offset: 0x009813E4
		// (set) Token: 0x0601C04B RID: 114763 RVA: 0x009831D4 File Offset: 0x009813D4
		[Personalizable(PersonalizationScope.Shared)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue("")]
		public virtual string XmlDefinition
		{
			get
			{
				return this._schemaXml;
			}
			set
			{
				this._schemaXml = value;
				this._viewXml = null;
			}
		}

		// Token: 0x17009229 RID: 37417
		// (get) Token: 0x0601C04E RID: 114766 RVA: 0x009831F5 File Offset: 0x009813F5
		// (set) Token: 0x0601C04D RID: 114765 RVA: 0x009831EC File Offset: 0x009813EC
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[DefaultValue("")]
		[Personalizable(PersonalizationScope.Shared)]
		public string XmlDefinitionLink
		{
			get
			{
				return this._xmlDefinitionLink;
			}
			set
			{
				this._xmlDefinitionLink = value;
			}
		}

		// Token: 0x1700922A RID: 37418
		// (get) Token: 0x0601C04F RID: 114767 RVA: 0x00983200 File Offset: 0x00981400
		internal virtual XmlNode ListViewXmlDom
		{
			get
			{
				if (this._viewXml == null)
				{
					string text = null;
					if (!string.IsNullOrEmpty(this.XmlDefinition))
					{
						text = this.XmlDefinition;
					}
					else if (!string.IsNullOrEmpty(this.XmlDefinitionLink))
					{
						DateTime dateTime;
						byte b;
						base.TryToGetFileAndTimeLevelFromDatabase(new Uri(new Uri(base.Web.Url), this.XmlDefinitionLink), out text, out dateTime, out b);
					}
					else if (this.view != null)
					{
						text = this.view.ListViewXml;
					}
					else if (this.SPList != null && this.SPList.DefaultView != null)
					{
						if (this.SPList.BaseTemplate == SPListTemplateType.Events && this.SPList.Views.Count > 0)
						{
							text = this.SPList.Views[0].ListViewXml;
						}
						else
						{
							text = this.SPList.DefaultView.ListViewXml;
						}
					}
					if (!string.IsNullOrEmpty(text))
					{
						try
						{
							XmlDocument xmlDocument = new XmlDocument();
							using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
							{
								xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
								xmlDocument.Load(xmlTextReader);
							}
							this._viewXml = xmlDocument.DocumentElement;
						}
						catch (Exception ex)
						{
							throw new DataFormWebPartException(WebPartPageResource.GetString("InvalidXml"), ex);
						}
					}
				}
				return this._viewXml;
			}
		}

		// Token: 0x0601C050 RID: 114768 RVA: 0x00983360 File Offset: 0x00981560
		private void ResetPagingParams()
		{
			this.ParameterValues.Set(DataFormWebPart.DVT_FIRSTROW, "1");
			this.ParameterValues.Collection.Remove(DataFormWebPart.DVT_NEXTPAGEDATA);
			this.ParameterValues.Collection.Remove(DataFormWebPart.DVT_PREVPAGEDATA);
			this.ParameterValues.Collection.Remove(DataFormWebPart.DVT_STARTPOSITION);
		}

		// Token: 0x0601C051 RID: 114769 RVA: 0x009833C4 File Offset: 0x009815C4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void RaisePostBackEvent(string eventArgument)
		{
			this._deferParamBinding = false;
			bool flag = false;
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			if (contextWeb != null)
			{
				try
				{
					flag = contextWeb.Request.ValidateFormDigest(SPAlternateUrl.GetOriginalUriFromRequest(this.Context.Request).ToString(), null);
				}
				catch (Exception)
				{
				}
			}
			if (!flag)
			{
				return;
			}
			if (eventArgument != null && eventArgument.IndexOf("NotUTF8") == -1 && string.Compare(this.Context.Request.Browser.Browser, "Firefox", true, CultureInfo.InvariantCulture) != 0 && string.Compare(this.Context.Request.Browser.Browser, "Netscape", true, CultureInfo.InvariantCulture) != 0)
			{
				eventArgument = this.UTF8toUnicode(eventArgument);
			}
			this.PreprocessPostBackEvent(ref eventArgument);
			string[] array = null;
			string text = null;
			string text2 = null;
			if (eventArgument != null)
			{
				array = eventArgument.Split(new char[] { ';' });
			}
			for (int i = 0; i < array.Length; i++)
			{
				string text3 = array[i];
				string text4;
				if (text != null && text2 != null)
				{
					if (i == array.Length - 1)
					{
						text = text + ';' + text3.Substring(0, text3.Length - 1);
					}
					else
					{
						text = text + ';' + text3;
					}
					if (!this.FilterOperations.ContainsKey(text2))
					{
						this.FilterOperations[text2] = new FilterOperation();
					}
					this.FilterOperations[text2].FilterValue = text;
				}
				else if (this.DoesPostbackEqualEvent(text3, "__connect", true, out text4))
				{
					this._nameValuesFromClick.Clear();
					this._receivedConsumers.Clear();
					string text5 = base.RecordConnectCommand(text4, true);
					this._viewClicked = true;
					this.RemoveUnneededProviderConnections(text5);
				}
				else if (this.DoesPostbackEqualEvent(text3, "__update", false, out text4))
				{
					if (!this.ValidatorsAreValid)
					{
						this.ClearNonFormFieldControlValues();
						return;
					}
					this.PerformUpdate();
					this.ForceTransformRerun();
				}
				else if (this.DoesPostbackEqualEvent(text3, "__insert", false, out text4))
				{
					if (!this.ValidatorsAreValid)
					{
						this.ClearNonFormFieldControlValues();
						return;
					}
					this.PerformInsertCore();
				}
				else if (this.DoesPostbackEqualEvent(text3, "__commit", false, out text4))
				{
					if (!this.ValidatorsAreValid)
					{
						this.ClearNonFormFieldControlValues();
						return;
					}
					this.HandleOnSave(this, EventArgs.Empty);
					this.ForceTransformRerun();
				}
				else if (this.DoesPostbackEqualEvent(text3, "__cancel", false, out text4))
				{
					this.PerformCancel();
				}
				else if (this.DoesPostbackEqualEvent(text3, "__refresh", false, out text4))
				{
					this.ForceTransformRerun();
				}
				else if (string.Compare(text3, 0, "__filter", 0, 8, StringComparison.Ordinal) == 0)
				{
					string text6 = text3.Substring(10, text3.Length - 11);
					int num = text6.IndexOf('=');
					if (num != -1)
					{
						string text7 = text6.Substring(0, num);
						if (text7.Length > 0)
						{
							string text8 = text6.Substring(num + 1, text6.Length - num - 1);
							string text9 = (text7.StartsWith("@") ? text7.Substring(1) : text7);
							if (text8 == "##dvt_all##")
							{
								this.FilterOperations.Remove(text7);
								this.ParameterValues.Set(text9 + DataFormWebPart.EXCLUDESUFFIX, "1");
								this.NoFilterField = text9;
							}
							else
							{
								text = this.P2PConnDecode(text8, true);
								text2 = text7;
								if (!this.FilterOperations.ContainsKey(text2))
								{
									this.FilterOperations[text2] = new FilterOperation();
								}
								this.FilterOperations[text2].FilterValue = text;
								this.ParameterValues.Collection.Remove(text9 + DataFormWebPart.EXCLUDESUFFIX);
								if (!string.IsNullOrEmpty(this.NoFilterField))
								{
									this.NoFilterField = null;
								}
								text += text3[text3.Length - 1];
							}
							this.ResetPagingParams();
							this.ForceTransformRerun();
						}
					}
				}
				else if (this.DoesPostbackEqualEvent(text3, "__delete", true, out text4))
				{
					int num2 = text4.IndexOf('=');
					if (num2 != -1 && num2 < text4.Length - 1)
					{
						string text10 = text4.Substring(0, num2);
						string text11 = text4.Substring(num2 + 1);
						this.PerformDeleteSingleRecord(text10, text11);
						this.ChangedKeys.Clear();
						this.InsertBindings.Clear();
					}
				}
				else if (this.DoesPostbackEqualEvent(text3, "__redirectsource", false, out text4))
				{
					this.PerformRedirectSource();
				}
				else if (this.DoesPostbackEqualEvent(text3, "__redirectToList", true, out text4))
				{
					SPList splist = null;
					if (string.IsNullOrEmpty(text4))
					{
						this.PerformRedirect(base.Web.Url);
					}
					try
					{
						Guid guid = new Guid(text4);
						splist = base.Web.Lists[guid];
					}
					catch
					{
					}
					if (splist == null)
					{
						splist = base.Web.Lists[text4];
					}
					if (splist != null)
					{
						string text12 = base.Web.Site.MakeFullUrl(splist.DefaultViewUrl);
						this.PerformRedirect(text12);
					}
				}
				else if (this.DoesPostbackEqualEvent(text3, "__redirect", true, out text4))
				{
					this.PerformRedirect(text4);
				}
				else if (this.DoesPostbackEqualEvent(text3, "__workflowStart", true, out text4))
				{
					string[] array2 = text4.Split(new char[] { ',' });
					if (array2.Length == 4)
					{
						string text13 = array2[0];
						string text14 = array2[1];
						string text15 = array2[2];
						string text16 = array2[3];
						text13 = text13.Trim();
						text14 = text14.Trim();
						text15 = text15.Trim();
						text16 = text16.Trim();
						string[] array3 = text16.Split(new char[] { '*' });
						Hashtable hashtable = new Hashtable();
						try
						{
							for (int j = 0; j < array3.Length; j++)
							{
								string[] array4 = array3[j].Split(new char[] { '=' });
								if (array4.Length == 2)
								{
									string text17 = array4[0];
									string text18 = array4[1];
									string text19;
									if (text18.StartsWith("/"))
									{
										this.EnsureDataBound();
										XPathNavigator xpathNavigator = this._dataNavigator.SelectSingleNode(text18);
										text19 = xpathNavigator.Value;
									}
									else if (text18.StartsWith("{"))
									{
										string text20 = text18.Substring(1, text18.Length - 2);
										Control control = this.FindControl(text20);
										object formControlValue = this.GetFormControlValue(control);
										text19 = ((formControlValue != null) ? formControlValue.ToString() : string.Empty);
									}
									else
									{
										text19 = text18;
									}
									hashtable[text17] = text19;
								}
							}
						}
						catch
						{
							throw new ApplicationException("Could not alter one of the parameters from inParameters.");
						}
						SPList splist2 = null;
						if (!string.IsNullOrEmpty(text13))
						{
							try
							{
								Guid guid2 = new Guid(text13);
								splist2 = base.Web.Lists[guid2];
							}
							catch (FormatException)
							{
								splist2 = base.Web.Lists[text13];
							}
						}
						SPListItem splistItem = null;
						if (!string.IsNullOrEmpty(text14))
						{
							if (string.Compare(text14, "new", StringComparison.OrdinalIgnoreCase) == 0)
							{
								splistItem = splist2.AddItem();
								splistItem.Update();
							}
							else
							{
								splistItem = splist2.GetItemById(Convert.ToInt32(text14, CultureInfo.InvariantCulture));
							}
						}
						if (splist2 != null && splist2.BaseType == SPBaseType.DocumentLibrary)
						{
							string text21 = (string)splistItem["Name"];
							int num3 = text21.LastIndexOf('.');
							if (num3 > 0)
							{
								text21 = text21.Substring(0, num3);
							}
						}
						else if (splistItem != null)
						{
							string text21 = (string)splistItem["Title"];
						}
						Guid guid3 = new Guid(text15);
						SPWorkflowAssociation spworkflowAssociation;
						if (splist2 != null)
						{
							spworkflowAssociation = splist2.WorkflowAssociations.GetAssociationByBaseID(guid3);
						}
						else
						{
							spworkflowAssociation = base.Web.WorkflowAssociations.GetAssociationByBaseID(guid3);
						}
						SPWorkflowManager workflowManager = SPControl.GetContextSite(this.Context).WorkflowManager;
						if (splistItem != null)
						{
							workflowManager.StartWorkflow(splistItem, spworkflowAssociation, Microsoft.SharePoint.WorkflowUtil.XmlUtil.HashtableToXmlDoEncode(hashtable));
						}
						else
						{
							workflowManager.StartWorkflow(null, spworkflowAssociation, Microsoft.SharePoint.WorkflowUtil.XmlUtil.HashtableToXmlDoEncode(hashtable), SPWorkflowRunOptions.Synchronous);
						}
					}
				}
				else if (this.DoesPostbackEqualEvent(text3, "__workflowTaskComplete", true, out text4))
				{
					string[] array5 = text4.Split(new char[] { '*' });
					if (array5.Length == 2)
					{
						string text22 = array5[0];
						string text23 = array5[1];
						text22 = text22.Trim();
						text23 = text23.Trim();
						Guid guid4 = new Guid(text23);
						SPList splist3 = base.Web.Lists[guid4];
						if (splist3 == null)
						{
							throw new ApplicationException("todoListId");
						}
						SPListItem itemById = splist3.GetItemById(Convert.ToInt32(text22, CultureInfo.InvariantCulture));
						if (itemById == null)
						{
							throw new ArgumentException("todoId");
						}
						string internalName = itemById.Fields[SPBuiltInFieldId.FormData].InternalName;
						string text24 = null;
						if (itemById[SPBuiltInFieldId.FormData] != null)
						{
							text24 = itemById[SPBuiltInFieldId.FormData].ToString();
						}
						string text25 = "Completed";
						DataFormWebPart.FlatIntermediateFormAction flatIntermediateFormAction = null;
						foreach (object obj in this.IntermediateFormActions)
						{
							DataFormWebPart.FlatIntermediateFormAction flatIntermediateFormAction2 = (DataFormWebPart.FlatIntermediateFormAction)obj;
							if (flatIntermediateFormAction2.Keys.Contains("ID") && flatIntermediateFormAction2.Keys["ID"] != null && flatIntermediateFormAction2.Keys["ID"].ToString() == text22)
							{
								flatIntermediateFormAction = flatIntermediateFormAction2;
							}
						}
						if (flatIntermediateFormAction != null)
						{
							if (flatIntermediateFormAction.NewValues.Contains(internalName))
							{
								flatIntermediateFormAction.NewValues[internalName] = text25;
							}
							else
							{
								flatIntermediateFormAction.NewValues[internalName] = text25;
								flatIntermediateFormAction.OldValues[internalName] = text24;
							}
						}
						else
						{
							itemById[SPBuiltInFieldId.FormData] = text25;
							itemById.Update();
						}
					}
				}
				else if (!this.PreprocessSinglePostBackEvent(text3))
				{
					int num4 = text3.IndexOf('=');
					if (num4 != -1)
					{
						string text26 = text3.Substring(0, num4);
						if (text26.Length > 0)
						{
							string text27 = text3.Substring(num4 + 2, text3.Length - num4 - 3);
							if (this._postbackParams == null)
							{
								this._postbackParams = new ParameterNameValueHashtable();
							}
							this._postbackParams.Set(text26, text27);
							if (text26 == "dvt_sortfield")
							{
								this.ResetPagingParams();
							}
							this.ForceTransformRerun();
						}
					}
				}
			}
			this.EnsureChildControlForPostBack();
			this.CleanUpDataSource();
		}

		// Token: 0x0601C052 RID: 114770 RVA: 0x00983E84 File Offset: 0x00982084
		public virtual void CleanUpDataSource()
		{
		}

		// Token: 0x0601C053 RID: 114771 RVA: 0x00983E86 File Offset: 0x00982086
		internal virtual void EnsureChildControlForPostBack()
		{
			this.EnsureChildControls();
		}

		// Token: 0x0601C054 RID: 114772 RVA: 0x00983E8E File Offset: 0x0098208E
		protected virtual bool PreprocessSinglePostBackEvent(string command)
		{
			return false;
		}

		// Token: 0x0601C055 RID: 114773 RVA: 0x00983E94 File Offset: 0x00982094
		protected internal bool DoesPostbackEqualEvent(string postbackValue, string eventName, bool checkForEqualsBracket, out string modifiedCommandStr)
		{
			if (checkForEqualsBracket)
			{
				eventName += "={";
			}
			int length = eventName.Length;
			modifiedCommandStr = string.Empty;
			bool flag = string.Compare(postbackValue, 0, eventName, 0, length, StringComparison.Ordinal) == 0;
			if (checkForEqualsBracket && flag)
			{
				modifiedCommandStr = postbackValue.Substring(length, postbackValue.Length - (length + 1));
			}
			return flag;
		}

		// Token: 0x0601C056 RID: 114774 RVA: 0x00983EEA File Offset: 0x009820EA
		protected virtual void PreprocessPostBackEvent(ref string eventArg)
		{
		}

		// Token: 0x0601C057 RID: 114775 RVA: 0x00983EEC File Offset: 0x009820EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override ToolPart[] GetToolParts()
		{
			WebPartToolPart webPartToolPart = new WebPartToolPart();
			CustomPropertyToolPart customPropertyToolPart = new CustomPropertyToolPart();
			if (((base.WebPartManager != null && base.WebPartManager.CustomizationMode) || Utility.CheckForCustomToolpane(this.Page) || SPWebPartManager.GetSPWebPartType(this) == WebPartType.OnlyForMe) && (base.WebPartManager == null || (base.WebPartManager != null && base.WebPartManager.IsAllowedToScript(this))))
			{
				return new ToolPart[]
				{
					new DataFormToolPart(this.ShouldToolPartShowXslEditor, this.ShouldToolPartShowDataSourceID, this.ShouldToolPartShowParameterBindings),
					webPartToolPart,
					customPropertyToolPart
				};
			}
			webPartToolPart.Expand(WebPartToolPart.Categories.Appearance);
			return new ToolPart[] { webPartToolPart };
		}

		// Token: 0x1700922B RID: 37419
		// (get) Token: 0x0601C058 RID: 114776 RVA: 0x00983F8C File Offset: 0x0098218C
		protected virtual bool ShouldToolPartShowXslEditor
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700922C RID: 37420
		// (get) Token: 0x0601C059 RID: 114777 RVA: 0x00983F8F File Offset: 0x0098218F
		protected virtual bool ShouldToolPartShowDataSourceID
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700922D RID: 37421
		// (get) Token: 0x0601C05A RID: 114778 RVA: 0x00983F92 File Offset: 0x00982192
		protected virtual bool ShouldToolPartShowParameterBindings
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601C05B RID: 114779 RVA: 0x00983F98 File Offset: 0x00982198
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual string GetDesignTimeHtml()
		{
			if (this.AllowXSLTEditing)
			{
				return WebPartPageResource.GetString("DataFormWebPartNoDesignTimeHtml");
			}
			this.EnsureChildControls();
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
			this.RenderControl(htmlTextWriter);
			htmlTextWriter.Close();
			return stringWriter.ToString();
		}

		// Token: 0x0601C05C RID: 114780 RVA: 0x00983FE4 File Offset: 0x009821E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string LoadResource(string id)
		{
			string @string = WebPartPageResource.GetString(id);
			if (@string != null)
			{
				return @string;
			}
			return id;
		}

		// Token: 0x1700922E RID: 37422
		// (get) Token: 0x0601C05D RID: 114781 RVA: 0x00983FFE File Offset: 0x009821FE
		public virtual bool AllowXSLTEditing
		{
			get
			{
				return base.IsDesignTime;
			}
		}

		// Token: 0x0601C05E RID: 114782 RVA: 0x00984006 File Offset: 0x00982206
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			this.RenderChildren(output);
		}

		// Token: 0x1700922F RID: 37423
		// (get) Token: 0x0601C05F RID: 114783 RVA: 0x0098400F File Offset: 0x0098220F
		internal virtual bool UseSchemaXmlToolbar
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009230 RID: 37424
		// (get) Token: 0x0601C060 RID: 114784 RVA: 0x00984012 File Offset: 0x00982212
		internal virtual ViewToolBar ToolbarControl
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17009231 RID: 37425
		// (get) Token: 0x0601C061 RID: 114785 RVA: 0x00984015 File Offset: 0x00982215
		// (set) Token: 0x0601C062 RID: 114786 RVA: 0x0098402A File Offset: 0x0098222A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebBrowsable(false)]
		public virtual bool CanHaveServerControls
		{
			get
			{
				return this.canHaveServerControls || !this.IsGhosted;
			}
			set
			{
				this.canHaveServerControls = value;
			}
		}

		// Token: 0x17009232 RID: 37426
		// (get) Token: 0x0601C063 RID: 114787 RVA: 0x00984033 File Offset: 0x00982233
		internal SPWeb CurrentWeb
		{
			get
			{
				if (this.SPList != null)
				{
					return this.SPList.ParentWeb;
				}
				return base.Web;
			}
		}

		// Token: 0x17009233 RID: 37427
		// (get) Token: 0x0601C064 RID: 114788 RVA: 0x0098404F File Offset: 0x0098224F
		private bool IsForm
		{
			get
			{
				return this._pagetype >= PAGETYPE.PAGE_DISPLAYFORM;
			}
		}

		// Token: 0x0601C065 RID: 114789 RVA: 0x00984060 File Offset: 0x00982260
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			if (!this.Visible)
			{
				return;
			}
			if (!this.AreAllConsumerInterfacesFulfilled())
			{
				this._deferredXSLTBecauseOfConnections = true;
				return;
			}
			if ((base.DesignMode && this.AllowXSLTEditing) || this._forAJAXDropDown)
			{
				return;
			}
			if (this.IsMondoCAMLWebPart() && !base.DesignMode && !string.IsNullOrEmpty(this.ListName) && !this.IsForm)
			{
				SPContext context = SPContext.GetContext(this.Context, base.StorageKey, new Guid(this.ListName), this.CurrentWeb);
				if (context != null)
				{
					SPViewContext viewContext = context.ViewContext;
					if (this is BaseXsltListWebPart)
					{
						BaseXsltListWebPart baseXsltListWebPart = this as BaseXsltListWebPart;
						if (baseXsltListWebPart.view != null)
						{
							viewContext.View = baseXsltListWebPart.view;
						}
					}
					if (viewContext != null && base.RenderMode != RenderMode.Design && base.RenderMode != RenderMode.Preview)
					{
						viewContext.RedirectIfNecessary();
					}
				}
			}
			if (this._dataSources != null && this._dataSources.Count > 0 && base.Web != null)
			{
				string dataSourcesString = this.DataSourcesString;
				if (!string.IsNullOrEmpty(dataSourcesString))
				{
					EditingPageParser.VerifyControlOnSafeList(dataSourcesString, null, base.Web, true, false);
				}
			}
			base.CreateChildControls();
			this.AddDataSourceControls();
			UpdatePanel updatePanel = null;
			if (this.AsyncRefresh)
			{
				this.CreateAsyncPostBackControls(ref updatePanel);
				this.AddAutoRefreshTimer(updatePanel);
			}
			if (base.DesignMode || !this.InitialAsyncDataFetch || this.Page == null || this.Page.IsCallback)
			{
				this.EnsureDataBound();
			}
			else
			{
				this._asyncDelayed = true;
				if (this.SPList != null && this.SPList.HasExternalDataSource)
				{
					this.deferXsltTransform = false;
					this.EnsureDataBound();
				}
				string text = Utility.MakeLayoutsRootServerRelative("images/gears_an.gif");
				string @string = WebPartPageResource.GetString("DataFormWebPartRefreshing");
				this._partContent = this._partContent + "<div id=\"" + this.dfwpWPDiv + "\" style=\"padding-top:5px;\">";
				string partContent = this._partContent;
				this._partContent = string.Concat(new string[] { partContent, "<center><img src='", text, "' alt='", @string, "' style='border-width:0px;' /></center>" });
				this._partContent += "</div>";
			}
			this.EditMode = false;
			if (this._partContent != null)
			{
				if (this.IsForm && this.DataSource is SPDataSource && base.PageComponent != null && this.ItemContext != null)
				{
					this.ItemContext.CurrentPageComponent = base.PageComponent;
				}
				bool flag = this.view != null && base.PageComponent != null;
				if ((this.IsGhosted || flag) && !this.UseSchemaXmlToolbar && this.ToolbarControl != null)
				{
					if (base.PageComponent != null)
					{
						this.ToolbarControl.RenderContext.CurrentPageComponent = base.PageComponent;
					}
					if ((this.view == null || !this.view.IsGroupRender) && (!this._asyncDelayed || flag))
					{
						if (this.AsyncRefresh && updatePanel != null)
						{
							updatePanel.ContentTemplateContainer.Controls.Add(this.ToolbarControl);
						}
						else
						{
							this.Controls.Add(this.ToolbarControl);
						}
					}
				}
				else
				{
					this.CanHaveServerControls = true;
				}
				if (this.CanHaveServerControls && DataFormWebPart.RunatChecker.IsMatch(this._partContent))
				{
					if (this._assemblyReferences != null && this._partContent != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						for (int i = 0; i < this._assemblyReferences.Length; i++)
						{
							stringBuilder.Append(this._assemblyReferences[i]);
						}
						stringBuilder.Append(this._partContent);
						this._partContent = stringBuilder.ToString();
					}
					if (base.Web != null)
					{
						EditingPageParser.VerifyControlOnSafeList(this._partContent, null, base.Web, true, false);
					}
					if (this.Page.AppRelativeVirtualPath == null)
					{
						this.Page.AppRelativeVirtualPath = SPRequestModuleData.specialVirtualPathForParseControl;
					}
					Control control;
					using (new AllowUnsafeControlsOverride())
					{
						control = this.Page.ParseControl(this._partContent, false);
					}
					SPDataSource spdataSource = this.DataSource as SPDataSource;
					bool flag2 = false;
					if (this.view != null && !string.IsNullOrEmpty(this.view.InlineEdit))
					{
						flag2 = this.view.InlineEdit.Equals("true", StringComparison.OrdinalIgnoreCase);
					}
					SPContext spcontext = null;
					if (spdataSource != null && base.Web != null && (spdataSource.DataSourceMode == SPDataSourceMode.ListItem || (spdataSource.DataSourceMode == SPDataSourceMode.List && flag2)))
					{
						string text3;
						if (spdataSource.DataSourceMode == SPDataSourceMode.List)
						{
							string text2 = (string)this.ParameterValues.Collection["dvt_form_key"];
							text3 = text2;
						}
						else
						{
							text3 = spdataSource.ListItemID.ToString(CultureInfo.InvariantCulture);
						}
						if (text3 != null)
						{
							if (this.FormContexts.ContainsKey(text3))
							{
								spcontext = this.FormContexts[text3];
							}
							else
							{
								spcontext = SPContext.GetContext(this.Context, text3, ((IListWebPart)this).ListId, this.CurrentWeb);
								this.FormContexts[text3] = spcontext;
							}
						}
					}
					foreach (object obj in control.Controls)
					{
						Control control2 = (Control)obj;
						this.RecursivelyAddFormFieldContext(control2, spcontext);
					}
					if (spcontext != null && spdataSource != null)
					{
						spdataSource.ItemContext = spcontext;
					}
					if (this.AsyncRefresh && updatePanel != null)
					{
						updatePanel.ContentTemplateContainer.Controls.Add(control);
					}
					else
					{
						this.AddParsedSubObject(control);
					}
					using (IEnumerator enumerator2 = control.Controls.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							Control control3 = (Control)obj2;
							this.RecursivelyProcessChildFormControls(control3);
						}
						goto IL_0651;
					}
				}
				if (this.AsyncRefresh && updatePanel != null)
				{
					if (this._listView != null)
					{
						updatePanel.ContentTemplateContainer.Controls.Add(this._listView);
					}
					else
					{
						Literal literal = new Literal();
						literal.Text = this._partContent;
						updatePanel.ContentTemplateContainer.Controls.Add(literal);
					}
				}
				else if (this._listView != null)
				{
					this.AddParsedSubObject(this._listView);
				}
				else
				{
					this.AddParsedSubObject(new Literal
					{
						Text = this._partContent
					});
				}
				IL_0651:
				this.RemoveViewStateIfEmpty("ParamValues");
				this.RemoveViewStateIfEmpty("FilterOperations");
				this.RemoveViewStateIfEmpty("IntermediateFormActions");
				this.RemoveViewStateIfEmpty("OriginalValues");
				this._partContent = null;
				this._listView = null;
			}
			this._asyncDelayed = false;
		}

		// Token: 0x0601C066 RID: 114790 RVA: 0x00984728 File Offset: 0x00982928
		internal void CreateAsyncPostBackControls(ref UpdatePanel updatePanel)
		{
			updatePanel = new UpdatePanel();
			updatePanel.ID = "updatePanel" + this.ClientID;
			updatePanel.UpdateMode = UpdatePanelUpdateMode.Conditional;
			this.Controls.Add(updatePanel);
			this.PostBackObject = new DataFormWebPart.PostbackTarget();
			updatePanel.ContentTemplateContainer.Controls.Add(this._postBackTarget);
		}

		// Token: 0x0601C067 RID: 114791 RVA: 0x0098478C File Offset: 0x0098298C
		internal void AddAutoRefreshTimer(UpdatePanel updatePanel)
		{
			if (updatePanel != null && this.AutoRefresh && !this.EditMode)
			{
				global::System.Web.UI.Timer timer = new global::System.Web.UI.Timer();
				timer.Interval = this.AutoRefreshInterval * 1000;
				updatePanel.ContentTemplateContainer.Controls.Add(timer);
				timer.ID = "timer" + this.UniqueID;
			}
		}

		// Token: 0x17009234 RID: 37428
		// (get) Token: 0x0601C068 RID: 114792 RVA: 0x009847EB File Offset: 0x009829EB
		// (set) Token: 0x0601C069 RID: 114793 RVA: 0x009847F3 File Offset: 0x009829F3
		internal DataFormWebPart.PostbackTarget PostBackObject
		{
			get
			{
				return this._postBackTarget;
			}
			set
			{
				this._postBackTarget = value;
			}
		}

		// Token: 0x0601C06A RID: 114794 RVA: 0x009847FC File Offset: 0x009829FC
		private void RemoveViewStateIfEmpty(string viewStateKey)
		{
			object obj = this.ViewState[viewStateKey];
			if (obj == null)
			{
				return;
			}
			ParameterNameValueHashtable parameterNameValueHashtable = obj as ParameterNameValueHashtable;
			if (parameterNameValueHashtable != null)
			{
				if (parameterNameValueHashtable.Collection.Count == 0)
				{
					this.ViewState.Remove(viewStateKey);
				}
				return;
			}
			ArrayList arrayList = obj as ArrayList;
			if (arrayList != null)
			{
				if (arrayList.Count == 0)
				{
					this.ViewState.Remove(viewStateKey);
				}
				return;
			}
			Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
			if (dictionary != null && dictionary.Count == 0)
			{
				this.ViewState.Remove(viewStateKey);
			}
		}

		// Token: 0x0601C06B RID: 114795 RVA: 0x0098487C File Offset: 0x00982A7C
		protected virtual void AddDataSourceControls()
		{
			foreach (object obj in this.DataSources)
			{
				Control control = (Control)obj;
				this.Controls.Add(control);
				SPDataSource spdataSource = control as SPDataSource;
				if (spdataSource != null)
				{
					SPDataSourceView spdataSourceView = spdataSource.GetView();
					if (spdataSourceView != null)
					{
						spdataSourceView.dfwp = this;
					}
				}
			}
		}

		// Token: 0x17009235 RID: 37429
		// (get) Token: 0x0601C06C RID: 114796 RVA: 0x009848F8 File Offset: 0x00982AF8
		// (set) Token: 0x0601C06D RID: 114797 RVA: 0x00984900 File Offset: 0x00982B00
		[Resources("DataFormWebPartAsyncDataFetch", "DataFormWebPartAJAXOptions", "DataFormWebPartAsyncDataFetchDescription")]
		[Personalizable(PersonalizationScope.Shared)]
		[PersistenceMode(PersistenceMode.Attribute)]
		[WebBrowsable(true)]
		public virtual bool InitialAsyncDataFetch
		{
			get
			{
				return this._asyncDataFetch;
			}
			set
			{
				this._asyncDataFetch = value;
			}
		}

		// Token: 0x0601C06E RID: 114798 RVA: 0x0098490C File Offset: 0x00982B0C
		protected internal virtual void RegisterFilterCallback()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("\r\n                            function DoCallBack(filterText)\r\n                            {");
			stringBuilder.Append(this.Page.ClientScript.GetCallbackEventReference(this, "filterText", "UpdateFilterCallback", "0", "CallBackError", true));
			stringBuilder.Append("\r\n                            }\r\n                            function CallBackError(result, clientsideString)\r\n                            {                \r\n                            }\r\n                        ");
			SPPageContentManager.RegisterClientScriptBlock(this.Page, this.Page.GetType(), "dataFormWebPartClientCallBackScript", stringBuilder.ToString());
		}

		// Token: 0x17009236 RID: 37430
		// (get) Token: 0x0601C06F RID: 114799 RVA: 0x00984988 File Offset: 0x00982B88
		// (set) Token: 0x0601C070 RID: 114800 RVA: 0x00984A1E File Offset: 0x00982C1E
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[WebPartStorage(Storage.None)]
		[Browsable(false)]
		public SPContext ItemContext
		{
			get
			{
				SPControlMode spcontrolMode = ListFormWebPart.PageTypeToControlMode(((IListWebPart)this).PageType);
				if (this._itemContext == null && spcontrolMode != SPControlMode.Invalid && this.Context != null && this.DataSource != null)
				{
					this._itemContext = SPContext.GetContext(this.Context, (spcontrolMode == SPControlMode.New) ? 0 : ((SPDataSource)this.DataSource).ListItemID, this.SPList.ID, base.Web);
					this._itemContext.FormContext.FormMode = spcontrolMode;
					this._itemContext.FormContext.SetFormMode(spcontrolMode, true);
				}
				return this._itemContext;
			}
			set
			{
				this._itemContext = value;
			}
		}

		// Token: 0x0601C071 RID: 114801 RVA: 0x00984A27 File Offset: 0x00982C27
		internal override SPWebPartPageComponent CreateWebPartPageComponent()
		{
			if (this.IsForm)
			{
				return new SPListFormWebPartPageComponent(SPRibbon.GetWebPartPageComponentId(this), this);
			}
			return base.CreateWebPartPageComponent();
		}

		// Token: 0x0601C072 RID: 114802 RVA: 0x00984A44 File Offset: 0x00982C44
		internal bool ShowRibbon()
		{
			return base.Web.UIVersion > 3 && this.IsForm && this.DataSource is SPDataSource && this.ItemContext != null && !this.ItemContext.InSavePostBack && this.ItemContext.FormContext != null && this.ItemContext.FormContext.Form != null;
		}

		// Token: 0x0601C073 RID: 114803 RVA: 0x00984AAC File Offset: 0x00982CAC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			this._onLoadFired = true;
			this.RegisterFilterCallback();
			if (this.InitialAsyncDataFetch)
			{
				this.dfwpWPQual = "DFWP_" + this.ClientID;
				this.dfwpWPDiv = "DFWPDiv_" + this.ClientID;
				this.sCallBackFunctionInvocation = this.Page.ClientScript.GetCallbackEventReference(this, "arg", this.dfwpWPQual + "_DFWPClientCallBack", "'" + this.dfwpWPDiv + "'", "OnError", true);
				SPPageContentManager.RegisterStartupScript(this, typeof(DataFormWebPart), this.dfwpWPQual + "_DFWPClientCallBack", this.GetScriptForFetchDataCallBack());
				SPPageContentManager.RegisterStartupScript(this, typeof(DataFormWebPart), "OnError", this.GetScriptForOnDataFetchError());
			}
			base.OnLoad(e);
			this.Page.PreRenderComplete += this.TrimFormRibbons;
			if (this.Page.IsPostBack)
			{
				string text = (string)this.ViewState["PreviousConnectionNameFromClick"];
				if (text != null && text.Length > 0)
				{
					this.RemoveUnneededProviderConnections(text);
				}
			}
		}

		// Token: 0x0601C074 RID: 114804 RVA: 0x00984BDC File Offset: 0x00982DDC
		private string GetScriptForFetchDataCallBack()
		{
			return string.Concat(new string[]
			{
				"                 \r\n                        function ", this.dfwpWPQual, "_pageReady()\r\n                        {\r\n                             if (typeof(EscapeFormAction) == \"function\")\r\n                                EscapeFormAction();\r\n                             var arg='__fetchData'; \r\n                             if(document.getElementById('", this.dfwpWPDiv, "') != null)\r\n                             {\r\n                                 ", this.sCallBackFunctionInvocation, ";\r\n                             }\r\n                        \r\n                        }                             \r\n\r\n                        function ", this.dfwpWPQual, "_DFWPClientCallBack(htmlToRender, context) \r\n                        {\r\n                            var displayDiv = document.getElementById('", this.dfwpWPDiv,
				"');\r\n                            if(displayDiv != null)\r\n                            {\r\n                                displayDiv.innerHTML=htmlToRender;\r\n                            }\r\n                            if (typeof(RefreshInplViewState) == \"function\")\r\n                                RefreshInplViewState();\r\n                        }                        \r\n\r\n                        ", this.dfwpWPQual, "_pageReady();"
			});
		}

		// Token: 0x0601C075 RID: 114805 RVA: 0x00984C6C File Offset: 0x00982E6C
		private string GetScriptForOnDataFetchError()
		{
			string text = this.FormatErrorMessage(WebPartPageResource.GetString("DataViewBadXslXmlText"));
			return "\r\n                function OnError(message, context) \r\n                {\r\n                    var webpartDiv = document.getElementById(context);\r\n                    webpartDiv.innerHTML = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(text) + "'; \r\n                }";
		}

		// Token: 0x0601C076 RID: 114806 RVA: 0x00984CA4 File Offset: 0x00982EA4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (base.WebPartManager == null)
			{
				ScriptBuilder scriptBuilder = new ScriptBuilder(false);
				HtcMenuClientFiles.RegisterScript(this.Page);
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(SPWebPartManager), "OpenWebPartMenu", scriptBuilder.ScriptText);
			}
			if (this._postbackParams != null && this._postbackParams.Collection["dvt_inlineedit"] != null)
			{
				SPPageContentManager.RegisterStartupScript(this, typeof(DataFormWebPart), "dvt_inlineedit", "_inlineEditString = '" + this._postbackParams.Collection["dvt_inlineedit"] + "';");
			}
			ScriptLink.RegisterOnDemand(this.Page, "sp.js", false);
			ScriptLink.RegisterOnDemand(this.Page, "sp.runtime.js", false);
			ScriptLink.RegisterOnDemand(this.Page, "datepicker.js", false);
			string text = "onLoadEventHandlerForDFWP";
			if (this.AsyncRefresh && !SPPageContentManager.IsClientScriptBlockRegistered(this.Page, text))
			{
				ScriptLink.RegisterCore(this.Page, true);
				ScriptBuilder scriptBuilder2 = new ScriptBuilder(false);
				scriptBuilder2.DeferScript = false;
				scriptBuilder2.AddVariable("onLoadEvent", "window.onload");
				ScriptBuilder.ScriptFunction scriptFunction = scriptBuilder2.AddFunction(text);
				scriptFunction.AddStatement("if(onLoadEvent)  { onLoadEvent(); }");
				scriptFunction.AddStatement("if (typeof(_spBodyOnLoadWrapper) != 'undefined' && typeof(_spBodyOnLoadCalled) != 'undefined' && !_spBodyOnLoadCalled) _spBodyOnLoadWrapper();");
				scriptBuilder2.AddStatement("window.onload = " + text + ";");
				SPPageContentManager.RegisterStartupScript(this, typeof(DataFormWebPart), text, scriptBuilder2.ScriptText);
			}
			text = "initPageRequestManagerForDFWP";
			if (this.AsyncRefresh && !SPPageContentManager.IsClientScriptBlockRegistered(this.Page, text))
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("_spBodyOnLoadFunctionNames.push('");
				stringBuilder.Append(text);
				stringBuilder.Append("');\n");
				SPPageContentManager.RegisterClientScriptBlock(this.Page, typeof(DataFormWebPart), text, stringBuilder.ToString());
			}
			if (this.RequiresDataBinding)
			{
				this.EnsureChildControls();
			}
			base.OnPreRender(e);
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (current != null && this.ShowRibbon())
			{
				current.CommandUIVisible = true;
				current.EnableVisibilityContext("WSSNonSpecialFormVisibilityContext");
				current.Minimized = false;
				if (this.PageType == PAGETYPE.PAGE_DISPLAYFORM)
				{
					current.MakeTabAvailable("Ribbon.ListForm.Display", "WSSNonSpecialFormVisibilityContext");
					current.InitialTabId = "Ribbon.ListForm.Display";
				}
				else
				{
					current.MakeTabAvailable("Ribbon.ListForm.Edit", "WSSNonSpecialFormVisibilityContext");
					current.InitialTabId = "Ribbon.ListForm.Edit";
				}
				current.ServerRendered = true;
				current.Minimized = false;
				current.TrimById("Ribbon.FormatText.PageState");
				string text2 = "\r\n                    var topBar = document.getElementById(\"listFormToolBarTop\");\r\n                    if (topBar != null)\r\n                        topBar.style.display = \"none\";";
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(ListFormWebPart), "toolbarbuttons", text2);
				ScriptLink.RegisterOnDemand(this.Page, "SP.js", false);
				ScriptLink.RegisterOnDemand(this.Page, "core.js", Microsoft.SharePoint.Utilities.SPUtility.ContextCompatibilityLevel < 15);
				ScriptLink.RegisterOnDemand(this.Page, "inplview.js", false);
			}
		}

		// Token: 0x17009237 RID: 37431
		// (get) Token: 0x0601C078 RID: 114808 RVA: 0x00984F9C File Offset: 0x0098319C
		// (set) Token: 0x0601C077 RID: 114807 RVA: 0x00984F7D File Offset: 0x0098317D
		[ReadOnly(false)]
		[Resources("ShowToolbarWithRibbon", "", "ShowToolbarWithRibbon")]
		[DefaultValue(false)]
		[WebPartStorage(Storage.Shared)]
		[Browsable(true)]
		public bool ShowToolbarWithRibbon
		{
			get
			{
				return this.ItemContext != null && !this.ItemContext.InSavePostBack && base.Web.UIVersion > 3 && this.showToolbarWithRibbon;
			}
			set
			{
				if (base.Web.UIVersion <= 3)
				{
					this.showToolbarWithRibbon = false;
					return;
				}
				this.showToolbarWithRibbon = value;
			}
		}

		// Token: 0x17009238 RID: 37432
		// (get) Token: 0x0601C07A RID: 114810 RVA: 0x00984FD7 File Offset: 0x009831D7
		// (set) Token: 0x0601C079 RID: 114809 RVA: 0x00984FC9 File Offset: 0x009831C9
		[WebPartStorage(Storage.Shared)]
		[DefaultValue("")]
		[Browsable(false)]
		public string Toolbar
		{
			get
			{
				return Utility.GetMemberString(this.toolbar);
			}
			set
			{
				Utility.SetMemberString(ref this.toolbar, value);
			}
		}

		// Token: 0x17009239 RID: 37433
		// (get) Token: 0x0601C07B RID: 114811 RVA: 0x00984FE4 File Offset: 0x009831E4
		internal NameValueCollection ToolbarTrimmedRibbonIds
		{
			get
			{
				if (this.toolbarTrimmedRibbonIds == null)
				{
					this.toolbarTrimmedRibbonIds = new NameValueCollection();
					int num = FormToolBar.ribbonIdCmds.Length;
					for (int i = 0; i < num; i++)
					{
						this.toolbarTrimmedRibbonIds.Add(FormToolBar.ribbonIdCmds[i][0], FormToolBar.ribbonIdCmds[i][1]);
					}
				}
				return this.toolbarTrimmedRibbonIds;
			}
		}

		// Token: 0x0601C07C RID: 114812 RVA: 0x0098503C File Offset: 0x0098323C
		private void TrimFormRibbons(object sender, EventArgs e)
		{
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (current != null && this.toolbarTrimmedRibbonIds != null)
			{
				foreach (object obj in this.toolbarTrimmedRibbonIds)
				{
					string text = (string)obj;
					current.TrimById(text);
				}
			}
		}

		// Token: 0x0601C07D RID: 114813 RVA: 0x009850AC File Offset: 0x009832AC
		protected void ForceTransformRerun()
		{
			base.ChildControlsCreated = false;
			this.RequiresDataBinding = true;
			if (!this._viewClicked)
			{
				this._receivedConsumers.Clear();
				this._nameValuesFromClick.Clear();
			}
		}

		// Token: 0x0601C07E RID: 114814 RVA: 0x009850DC File Offset: 0x009832DC
		private void ClearFormMetaData()
		{
			this.DataBindingsById = null;
			this.DataBindingsByKey = null;
			this._validatorsAreValid = null;
			this.Validators = null;
			foreach (SPContext spcontext in this.FormContexts.Values)
			{
				spcontext.ResetItem();
			}
			if (this._onLoadFired)
			{
				this.ViewState.Remove("OriginalValues");
			}
		}

		// Token: 0x0601C07F RID: 114815 RVA: 0x0098516C File Offset: 0x0098336C
		public override void AddDataBinding(string op, string controlId, string propertyName, string eventName, string keyField, string keyValue, string dataField)
		{
			DataFormWebPart.DataBindingInfo dataBindingInfo = new DataFormWebPart.DataBindingInfo(op, propertyName, eventName, keyField, keyValue, dataField);
			this.DataBindingsById.Add(controlId, dataBindingInfo);
			switch (dataBindingInfo.Op)
			{
			case DataFormWebPart.OpType._opUpdate:
				if (keyValue != null && !string.IsNullOrEmpty(eventName))
				{
					List<DataFormWebPart.DataBindingInfo> list = this.DataBindingsByKey[keyValue] as List<DataFormWebPart.DataBindingInfo>;
					if (list == null)
					{
						list = new List<DataFormWebPart.DataBindingInfo>();
						this.DataBindingsByKey.Add(keyValue, list);
					}
					list.Add(dataBindingInfo);
					return;
				}
				break;
			case DataFormWebPart.OpType._opInsert:
				if (!string.IsNullOrEmpty(eventName))
				{
					this.InsertBindings.Add(dataBindingInfo);
				}
				break;
			case DataFormWebPart.OpType._opDelete:
				break;
			default:
				return;
			}
		}

		// Token: 0x0601C080 RID: 114816 RVA: 0x00985204 File Offset: 0x00983404
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void DataBind()
		{
			using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "DataBinding DataFormWebPart ({0})", new object[] { WebPart.GetEffectiveTitleUnencoded(this) }), TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPSqlQueryCounter(),
				new SPRequestUsageCounter()
			}))
			{
				if (!this.AreAllConsumerInterfacesFulfilled())
				{
					this._deferredXSLTBecauseOfConnections = true;
				}
				else if (this.RequiresDataBinding)
				{
					this.PerformSelect();
				}
			}
		}

		// Token: 0x0601C081 RID: 114817 RVA: 0x0098528C File Offset: 0x0098348C
		public void ForceDataBind()
		{
			this.ForceDataBind(this.deferXsltTransform);
		}

		// Token: 0x0601C082 RID: 114818 RVA: 0x0098529A File Offset: 0x0098349A
		public void ForceDataBind(bool bDefer)
		{
			this.calledForceDataBind = true;
			this.ForceTransformRerun();
			this.deferXsltTransform = bDefer;
			this.DataBind();
			this.deferXsltTransform = true;
			this.EnsureChildControls();
		}

		// Token: 0x0601C083 RID: 114819 RVA: 0x009852C3 File Offset: 0x009834C3
		private void EnsureDataBound()
		{
			if (this.RequiresDataBinding)
			{
				this.DataBind();
			}
		}

		// Token: 0x0601C084 RID: 114820 RVA: 0x009852D3 File Offset: 0x009834D3
		private void PerformSelect()
		{
			this.OnDataBinding(EventArgs.Empty);
			this.SetDataSourceProperties();
			this.PrepareAndPerformTransform(this.deferXsltTransform);
			this.RequiresDataBinding = false;
			this.OnDataBound(EventArgs.Empty);
		}

		// Token: 0x0601C085 RID: 114821 RVA: 0x00985304 File Offset: 0x00983504
		protected virtual bool PopulateFileHashDetails(Hashtable fileHashTable)
		{
			if (fileHashTable == null)
			{
				return false;
			}
			if (this._xslFileHashUptodate)
			{
				return true;
			}
			Hashtable hashtable = new Hashtable();
			DataFormWebPart.fileHashLock.AcquireReaderLock(-1);
			try
			{
				IDictionaryEnumerator dictionaryEnumerator = fileHashTable.GetEnumerator();
				while (dictionaryEnumerator.MoveNext())
				{
					string text = dictionaryEnumerator.Key as string;
					if (text == null)
					{
						return false;
					}
					string text2 = null;
					DateTime dateTime;
					byte b;
					if (!base.TryToGetFileAndTimeLevelFromDatabase(new Uri(text, UriKind.Absolute), out text2, out dateTime, out b))
					{
						return false;
					}
					hashtable[text] = new Pair(dateTime, b);
				}
			}
			finally
			{
				DataFormWebPart.fileHashLock.ReleaseReaderLock();
			}
			DataFormWebPart.fileHashLock.AcquireWriterLock(-1);
			try
			{
				IDictionaryEnumerator dictionaryEnumerator = hashtable.GetEnumerator();
				while (dictionaryEnumerator.MoveNext())
				{
					fileHashTable[dictionaryEnumerator.Key] = dictionaryEnumerator.Value;
				}
			}
			finally
			{
				DataFormWebPart.fileHashLock.ReleaseWriterLock();
			}
			return true;
		}

		// Token: 0x0601C086 RID: 114822 RVA: 0x009853F8 File Offset: 0x009835F8
		internal virtual string GetXSLLinkKey(string xslLink)
		{
			return "DfwpXslCache" + base.GetFullURLPath(xslLink);
		}

		// Token: 0x0601C087 RID: 114823 RVA: 0x0098540B File Offset: 0x0098360B
		protected virtual bool HandleRuntimeException(Exception ex)
		{
			return false;
		}

		// Token: 0x0601C088 RID: 114824 RVA: 0x0098540E File Offset: 0x0098360E
		protected virtual bool HandleXslException(Exception ex)
		{
			return false;
		}

		// Token: 0x0601C089 RID: 114825 RVA: 0x00985411 File Offset: 0x00983611
		protected virtual bool HandleGeneralException(Exception e, out string msg)
		{
			return DataFormWebPart.HandleGeneralExceptionInner(base.Web, this.SPList, e, out msg);
		}

		// Token: 0x0601C08A RID: 114826 RVA: 0x00985428 File Offset: 0x00983628
		internal static bool HandleGeneralExceptionInner(SPWeb web, SPList list, Exception e, out string msg)
		{
			Exception ex = e;
			msg = string.Empty;
			ULS.SendTraceTag(943284529U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { "Error while executing web part: " + e.ToString() });
			while (ex != null)
			{
				if (ex is NeedSsoCredentialsException)
				{
					msg = DataViewWebPart.RenderSsoNeedsCredentialsUI(((NeedSsoCredentialsException)ex).GetCredsUrl);
					break;
				}
				if (ex is NeedHybridSsoCredentialsException)
				{
					msg = DataViewWebPart.RenderHybridSsoNeedsCredentialsUI(((NeedHybridSsoCredentialsException)ex).GetCredsUrl);
					break;
				}
				if (ex is UnauthorizedAccessException || ex is SecureStoreCredentialsNotFoundException)
				{
					msg = SPResource.GetString("RequestAccessMessage1", new object[0]);
					break;
				}
				if (ex is ExceededLimitException)
				{
					SPTenantLogUtility.WriteLogEntry(1001, 1, ex.Message);
					msg = SPHttpUtility.HtmlEncode(ex.Message);
					msg = msg + "<br/><br/>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid", new object[0]) + ULS.CorrelationGetVisibleID().ToString()) + "<br/>";
					break;
				}
				if (ex is BdcException)
				{
					SPTenantLogUtility.WriteLogEntry(1001, 1, ex.Message);
				}
				else
				{
					if (ex is SecureStoreTargetApplicationNotFoundException)
					{
						msg = SPHttpUtility.HtmlEncode(ex.Message);
						msg = msg + "<br/><br/>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid", new object[0]) + ULS.CorrelationGetVisibleID().ToString()) + "<br/>";
						break;
					}
					if (ex is SPQueryThrottledException)
					{
						msg = Microsoft.SharePoint.Utilities.SPUtility.ThrottleErrorMessage(web, list, (SPQueryThrottledException)ex);
						break;
					}
					if (ex is SPException)
					{
						msg = SPHttpUtility.HtmlEncode(ex.Message);
						msg = msg + "<br/><br/>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid", new object[0]) + ULS.CorrelationGetVisibleID().ToString()) + "<br/>";
						break;
					}
				}
				ex = ex.InnerException;
			}
			return !string.IsNullOrEmpty(msg);
		}

		// Token: 0x0601C08B RID: 114827 RVA: 0x00985644 File Offset: 0x00983844
		private string DfwpCacheProcessKey(Storage storage, string key)
		{
			string text = key;
			if (storage != Storage.Shared)
			{
				if (!SPUtilityInternal.IsUserAuthenticated || base.Web == null || base.Web.CurrentUser == null)
				{
					return null;
				}
				text = key + "_" + base.Web.CurrentUser.Name;
			}
			return text;
		}

		// Token: 0x0601C08C RID: 114828 RVA: 0x00985694 File Offset: 0x00983894
		protected virtual object DfwpCacheRead(Storage storage, string key, bool forceSharedAppCache)
		{
			if (forceSharedAppCache)
			{
				string text;
				if ((text = this.DfwpCacheProcessKey(storage, key)) == null)
				{
					return null;
				}
				return HttpContext.Current.Cache.Get(text);
			}
			else if (Utility.IsLayoutsRequest() && this.Page != null)
			{
				string text2;
				if ((text2 = this.DfwpCacheProcessKey(storage, key)) == null)
				{
					return null;
				}
				return HttpContext.Current.Cache.Get(this.Page.GetType().GetHashCode() + this.UniqueID + text2);
			}
			else
			{
				if (base.WebPartManager != null && base.CacheType == CacheType.CacheObject)
				{
					return base.PartCacheRead(storage, key);
				}
				if (this.WebPartHashKey.Length <= 0)
				{
					return null;
				}
				string text3;
				if ((text3 = this.DfwpCacheProcessKey(storage, key)) == null)
				{
					return null;
				}
				return HttpContext.Current.Cache.Get(this.WebPartHashKey + text3);
			}
		}

		// Token: 0x0601C08D RID: 114829 RVA: 0x00985764 File Offset: 0x00983964
		internal DateTime GetCacheExpirationDateTime(TimeSpan delay)
		{
			DateTime dateTime;
			try
			{
				dateTime = DateTime.Now + delay;
			}
			catch (OverflowException)
			{
				dateTime = DateTime.MaxValue;
			}
			catch (ArgumentOutOfRangeException)
			{
				dateTime = DateTime.MaxValue;
			}
			return dateTime;
		}

		// Token: 0x0601C08E RID: 114830 RVA: 0x009857B0 File Offset: 0x009839B0
		protected virtual void DfwpCacheWrite(Storage storage, string key, bool forceSharedAppCache, object value, int timeoutSecs)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds((double)timeoutSecs);
			DateTime cacheExpirationDateTime = this.GetCacheExpirationDateTime(timeSpan);
			if (forceSharedAppCache)
			{
				string text;
				if ((text = this.DfwpCacheProcessKey(storage, key)) == null)
				{
					return;
				}
				HttpContext.Current.Cache.Insert(text, value, null, cacheExpirationDateTime, Cache.NoSlidingExpiration);
				return;
			}
			else if (Utility.IsLayoutsRequest() && this.Page != null)
			{
				string text2;
				if ((text2 = this.DfwpCacheProcessKey(storage, key)) == null)
				{
					return;
				}
				HttpContext.Current.Cache.Insert(this.Page.GetType().GetHashCode() + this.UniqueID + text2, value, null, cacheExpirationDateTime, Cache.NoSlidingExpiration);
				return;
			}
			else
			{
				if (base.WebPartManager != null && base.CacheType == CacheType.CacheObject)
				{
					base.PartCacheWrite(storage, key, value, timeSpan);
					return;
				}
				if (this.WebPartHashKey.Length > 0)
				{
					string text3;
					if ((text3 = this.DfwpCacheProcessKey(storage, key)) == null)
					{
						return;
					}
					HttpContext.Current.Cache.Insert(this.WebPartHashKey + text3, value, null, cacheExpirationDateTime, Cache.NoSlidingExpiration);
				}
				return;
			}
		}

		// Token: 0x0601C08F RID: 114831 RVA: 0x009858AC File Offset: 0x00983AAC
		private void DfwpCacheInvalidate(Storage storage, string key, bool forceSharedAppCache)
		{
			base.PartCacheInvalidate(storage, key);
			if (forceSharedAppCache)
			{
				string text;
				if ((text = this.DfwpCacheProcessKey(storage, key)) == null)
				{
					return;
				}
				HttpContext.Current.Cache.Remove(text);
				return;
			}
			else
			{
				if (!Utility.IsLayoutsRequest() || this.Page == null)
				{
					if (this.WebPartHashKey.Length > 0)
					{
						string text2;
						if ((text2 = this.DfwpCacheProcessKey(storage, key)) == null)
						{
							return;
						}
						HttpContext.Current.Cache.Remove(this.WebPartHashKey + text2);
					}
					return;
				}
				string text3;
				if ((text3 = this.DfwpCacheProcessKey(storage, key)) == null)
				{
					return;
				}
				HttpContext.Current.Cache.Remove(this.Page.GetType().GetHashCode() + this.UniqueID + text3);
				return;
			}
		}

		// Token: 0x1700923A RID: 37434
		// (get) Token: 0x0601C090 RID: 114832 RVA: 0x00985968 File Offset: 0x00983B68
		public Exception WebPartException
		{
			get
			{
				return this.webPartException;
			}
		}

		// Token: 0x0601C091 RID: 114833 RVA: 0x00985970 File Offset: 0x00983B70
		internal void PrepareTransform()
		{
			this.webPartException = null;
			this.ClearFormMetaData();
			this.ResolveParameterBindingsToParameterValues(false);
			this.ResolveQueryStringsToParameterValues();
			this.ResolveParameterValuesToQueryCPBs();
			this.PostProcessCPBs();
			if (!this.HasSqlDistinctStatement())
			{
				this.SetSqlFilterClause((string)this.ParameterValues.Collection["dvt_filterfield"], (string)this.ParameterValues.Collection["dvt_filterval"]);
				string text = (string)this.ParameterValues.Collection["dvt_groupfield"];
				string text2 = (string)this.ParameterValues.Collection["dvt_sortfield"];
				this.SetAdHocSortClause(text, (string)this.ParameterValues.Collection["dvt_groupdir"]);
				if (string.Compare(text, text2, true, CultureInfo.InvariantCulture) != 0)
				{
					this.SetAdHocSortClause(text2, (string)this.ParameterValues.Collection["dvt_sortdir"]);
				}
			}
			this.ApplyFilters();
		}

		// Token: 0x0601C092 RID: 114834 RVA: 0x00985A75 File Offset: 0x00983C75
		internal void PrepareAndPerformTransform()
		{
			this.PrepareAndPerformTransform(false);
		}

		// Token: 0x1700923B RID: 37435
		// (get) Token: 0x0601C093 RID: 114835 RVA: 0x00985A7E File Offset: 0x00983C7E
		internal ArgumentClassWrapper Arc
		{
			get
			{
				return this.m_arc;
			}
		}

		// Token: 0x0601C094 RID: 114836 RVA: 0x00985A88 File Offset: 0x00983C88
		internal void PrepareAndPerformTransform(bool bDeferExecuteTransform)
		{
			this.PrepareTransform();
			this.ApplyPagingParams();
			if (this._useSQLDataSourcePaging && this._pageSize > 0)
			{
				this.SetSqlPaging((string)this.ParameterValues.Collection[DataFormWebPart.DVT_FIRSTROW], this._pageSize);
			}
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					try
					{
						if (this.IntermediateFormActions.Count > 0)
						{
							this._dataNavigator = (this.UsingHierarchicalDataSource ? this.GetModifiedHierarchicalDataXPathNavigator(string.Empty) : this.GetModifiedFlatDataXPathNavigator());
						}
						else
						{
							this._dataNavigator = this.GetXPathNavigator(string.Empty);
						}
					}
					catch (Exception ex)
					{
						if (!this.HandleRuntimeException(ex))
						{
							throw;
						}
					}
					this.PostQueryPagingProcess();
					try
					{
						XslCompiledTransform xslCompiledTransform = this.GetXslCompiledTransform();
						ULS.SendTraceTag(6624014U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "DataFormWebPart.PrepareAndPerformTransform: Finished performing GetXslCompiledTransform method.");
						this.m_arc = new ArgumentClassWrapper();
						this.m_arc.SetXmlMode();
						this.m_arc = this.ResolveParameterValuesToXsl(this.m_arc);
						this.ModifyXsltArgumentList(this.m_arc);
						XsltArgumentList xmlArguments = this.m_arc.GetXmlArguments();
						XsltListViewWebPart xsltListViewWebPart = this as XsltListViewWebPart;
						bool flag = xsltListViewWebPart != null && xsltListViewWebPart.IsModernUI;
						if (this._dataNavigator != null && !flag)
						{
							using (new SPMonitoredScope("DataFormWebPart.PrepareAndPerformTransform: Executing method ExecuteTransform.", 100U, new ISPScopedPerformanceMonitor[0]))
							{
								this.ExecuteTransform(xslCompiledTransform, xmlArguments, bDeferExecuteTransform);
							}
						}
					}
					catch (Exception ex2)
					{
						if (!this.HandleXslException(ex2))
						{
							throw;
						}
					}
				}
				catch (Exception ex3)
				{
					this.webPartException = ex3;
					string text;
					if (!this.HandleGeneralException(ex3, out text))
					{
						text = this.FormatErrorMessage(WebPartPageResource.GetString("DataViewBadXslXmlText"));
						text = text + "<br/><br/>" + SPHttpUtility.HtmlEncode(SPResource.GetString("ErrorPageRequestGuid", new object[0]) + ULS.CorrelationGetVisibleID().ToString()) + "<br/>";
					}
					this._partContent = text;
					int num = 1;
					for (Exception ex4 = ex3.InnerException; ex4 != null; ex4 = ex4.InnerException)
					{
						ULS.SendTraceTag(943284530U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.High, "{0}", new object[] { string.Concat(new object[]
						{
							"InnerException ",
							num,
							": ",
							ex4.ToString()
						}) });
						num++;
					}
				}
			}
			if (this.DeferredRowDelegates != null && this._rowProviderConnectedCount > 0)
			{
				if (!this._viewClicked)
				{
					this.DisableCrossPageConnectionAboutToBeFired();
				}
				this.DeferredRowDelegates(this.RowData);
				this._rowNotReady = false;
			}
			this.RevertFromEarlyFilters();
			this._bParameterBindingResolved = false;
		}

		// Token: 0x0601C095 RID: 114837 RVA: 0x00985DB4 File Offset: 0x00983FB4
		internal void ExpandXmlDefinition()
		{
			try
			{
				ArgumentClassWrapper argumentClassWrapper = new ArgumentClassWrapper();
				argumentClassWrapper.SetXmlMode();
				argumentClassWrapper = this.ResolveParameterValuesToXsl(argumentClassWrapper);
				this.ModifyXsltArgumentList(argumentClassWrapper);
			}
			catch (Exception ex)
			{
				if (!this.HandleRuntimeException(ex))
				{
					Exception ex2 = ex;
					while (ex2 != null && ex2.InnerException != null)
					{
						ex2 = ex2.InnerException;
					}
					this._partContent = this.FormatErrorMessage(WebPartPageResource.GetString("DataViewBadXslXmlText"));
					int num = 1;
					for (Exception ex3 = ex.InnerException; ex3 != null; ex3 = ex3.InnerException)
					{
						ULS.SendTraceTag(1919645025U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Monitorable, "{0}", new object[] { string.Concat(new object[]
						{
							"InnerException ",
							num,
							": ",
							ex3.ToString()
						}) });
						num++;
					}
				}
			}
		}

		// Token: 0x0601C096 RID: 114838 RVA: 0x00985EA4 File Offset: 0x009840A4
		internal void DebugLoadXslCompiledTransform(XslCompiledTransform xslCompiledTransform, WSSXmlUrlResolver someXmlResolver)
		{
			using (SecurityContext.RevertToSelf())
			{
				if (File.Exists("c:\\temp\\myxsl.xsl"))
				{
					File.Delete("c:\\temp\\myxsl.xsl");
				}
				StreamWriter streamWriter = File.CreateText("c:\\temp\\myxsl.xsl");
				streamWriter.Write(this.XslText);
				streamWriter.Close();
				XmlTextReader xmlTextReader = new XmlTextReader("c:\\\\temp\\\\myxsl.xsl");
				try
				{
					xslCompiledTransform.Load(xmlTextReader, XsltSettings.Default, someXmlResolver);
				}
				finally
				{
					xmlTextReader.Close();
				}
			}
		}

		// Token: 0x0601C097 RID: 114839 RVA: 0x00985F34 File Offset: 0x00984134
		internal virtual XslCompiledTransform LoadXslCompiledTransform(WSSXmlUrlResolver someXmlResolver)
		{
			XslCompiledTransform xslCompiledTransform = new XslCompiledTransform(DataFormWebPart.XSL_DEBUGGING_ENABLED);
			if (!DataFormWebPart.XSL_DEBUGGING_ENABLED)
			{
				try
				{
					if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AllowFasterXsltCompilation) && this.CustomizedXsl != null)
					{
						BaseXsltInfo baseXsltInfo = DataFormWebPart.GetBaseXsltInfo(this.SharedXsl, this.SharedXslHashKey);
						STransform stransform = baseXsltInfo.DeserializeCustomXsl(this.CustomizedXsl);
						return stransform.GetCompiledTransform();
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(7098379U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Unexpected, "Exception while getting CustomXsl: {0}", new object[] { ex });
				}
				xslCompiledTransform.Load(new XmlTextReader(new StringReader(this.XslText))
				{
					DtdProcessing = DtdProcessing.Prohibit
				}, XsltSettings.Default, someXmlResolver);
				return xslCompiledTransform;
			}
			this.DebugLoadXslCompiledTransform(xslCompiledTransform, someXmlResolver);
			return xslCompiledTransform;
		}

		// Token: 0x0601C098 RID: 114840 RVA: 0x00986008 File Offset: 0x00984208
		internal static BaseXsltInfo GetBaseXsltInfo(string xsl, string xslHashKey)
		{
			if (!DataFormWebPart._baseXsltInfo.ContainsKey(xslHashKey))
			{
				lock (DataFormWebPart.g_Lock)
				{
					if (!DataFormWebPart._baseXsltInfo.ContainsKey(xslHashKey))
					{
						CloneableHashTable cloneableHashTable = new CloneableHashTable();
						XmlResolver xmlResolver = new WSSXmlUrlResolver(null, cloneableHashTable, true);
						STransform stransform = STransform.CreateBaseTransform(new XmlTextReader(new StringReader(xsl))
						{
							DtdProcessing = DtdProcessing.Prohibit
						}, XsltSettings.Default, xmlResolver, DataFormWebPart.BaseGuid);
						BaseXsltInfo baseXsltInfo = new BaseXsltInfo();
						baseXsltInfo.baseXslt = stransform;
						STransformResolver stransformResolver = new STransformResolver();
						stransformResolver.AddTransform(stransform);
						baseXsltInfo.delterFormatter = new BinaryFormatter(null, new StreamingContext(StreamingContextStates.All, stransformResolver));
						DataFormWebPart._baseXsltInfo[xslHashKey] = baseXsltInfo;
					}
				}
			}
			return DataFormWebPart._baseXsltInfo[xslHashKey];
		}

		// Token: 0x1700923C RID: 37436
		// (get) Token: 0x0601C099 RID: 114841 RVA: 0x009860E8 File Offset: 0x009842E8
		internal virtual byte[] CustomizedXsl
		{
			get
			{
				if (this.IsGhosted)
				{
					return null;
				}
				if (this._customizedXsl == null)
				{
					string text;
					this.FetchCustomizedXsl(out this._customizedXsl, out text);
					if (this._customizedXsl != null && !string.IsNullOrEmpty(text))
					{
						this._hashTable.CreateHashTable(text);
					}
				}
				if (this._customizedXsl == null)
				{
					BaseXsltInfo baseXsltInfo = DataFormWebPart.GetBaseXsltInfo(this.SharedXsl, this.SharedXslHashKey);
					DeltaCompilationResult deltaCompilationResult = DataFormWebPart.GenerateCustomizedXsl(this.XslText, baseXsltInfo, base.Web.Url, this.GetKnownXsl());
					if (deltaCompilationResult != null)
					{
						this._customizedXsl = deltaCompilationResult._customXslBinary;
						this._hashTable = new CloneableHashTable();
						this._hashTable.CreateHashTable(deltaCompilationResult._hashKey);
						this.SaveCustomizedXsl(this._customizedXsl, deltaCompilationResult._hashKey);
					}
				}
				return this._customizedXsl;
			}
		}

		// Token: 0x1700923D RID: 37437
		// (get) Token: 0x0601C09A RID: 114842 RVA: 0x009861AC File Offset: 0x009843AC
		public virtual string SharedXsl
		{
			get
			{
				return DataFormWebPart.s_EmptyStyleSheet;
			}
		}

		// Token: 0x1700923E RID: 37438
		// (get) Token: 0x0601C09B RID: 114843 RVA: 0x009861B3 File Offset: 0x009843B3
		public virtual string SharedXslHashKey
		{
			get
			{
				return DataFormWebPart.s_EmptyStyleSheetHashKey;
			}
		}

		// Token: 0x0601C09C RID: 114844 RVA: 0x009861BA File Offset: 0x009843BA
		public virtual void FetchCustomizedXsl(out byte[] customizedXsl, out string hashKey)
		{
			customizedXsl = null;
			hashKey = string.Empty;
		}

		// Token: 0x0601C09D RID: 114845 RVA: 0x009861C6 File Offset: 0x009843C6
		public virtual void SaveCustomizedXsl(byte[] customizedXsl, string hashKey)
		{
		}

		// Token: 0x0601C09E RID: 114846 RVA: 0x009861C8 File Offset: 0x009843C8
		internal static string ApplyXslTransform(XPathNavigator dataNavigator, XslCompiledTransform xslCompiledTransform, XsltArgumentList xmlArguments)
		{
			string text = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (StreamReader streamReader = new StreamReader(memoryStream, true))
				{
					XmlWriterSettings xmlWriterSettings = xslCompiledTransform.OutputSettings.Clone();
					xmlWriterSettings.CheckCharacters = false;
					if (DataFormWebPart.doNotEscapeUriAttributesSetter != null)
					{
						DataFormWebPart.doNotEscapeUriAttributesSetter(xmlWriterSettings, true);
					}
					xslCompiledTransform.Transform(dataNavigator, xmlArguments, XmlWriter.Create(memoryStream, xmlWriterSettings), null);
					memoryStream.Seek(0L, SeekOrigin.Begin);
					text = streamReader.ReadToEnd();
				}
			}
			return text;
		}

		// Token: 0x0601C09F RID: 114847 RVA: 0x00986264 File Offset: 0x00984464
		internal static DeltaCompilationResult GenerateCustomizedXsl(string xsl, BaseXsltInfo baseXsltInfo, string webUrl, Dictionary<string, Tuple<string, DateTime, byte>> dict = null)
		{
			if (baseXsltInfo != null)
			{
				ULS.SendTraceTag(6873571U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Entering into app domain call for generating XSL");
				DeltaCompilationResult deltaCompilationResult = AppDomainHelper.DoSerializeEx(baseXsltInfo.baseXslt, webUrl, xsl, dict, string.Empty, string.Empty, string.Empty, new GenerateCustomXslEx(DataFormWebPart.CustomizedXslWorker));
				ULS.SendTraceTag(6873600U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Returned from app domain call for generating XSL");
				return deltaCompilationResult;
			}
			return null;
		}

		// Token: 0x0601C0A0 RID: 114848 RVA: 0x009862D0 File Offset: 0x009844D0
		private static DeltaCompilationResult CustomizedXslWorker(STransform baseXslt, string webUrl, string Xsl, string baseViewID, string templateType, string viewStyleID)
		{
			DeltaCompilationResult deltaCompilationResult = null;
			if (baseXslt != null)
			{
				CloneableHashTable cloneableHashTable = new CloneableHashTable();
				using (WSSXmlUrlResolver wssxmlUrlResolver = new WSSXmlUrlResolver(null, cloneableHashTable))
				{
					wssxmlUrlResolver._webUrl = webUrl;
					STransform stransform;
					using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(Xsl)))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						stransform = STransform.CreateDeltaTransform(baseViewID, templateType, viewStyleID, xmlTextReader, XsltSettings.Default, wssxmlUrlResolver, baseXslt);
					}
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					MemoryStream memoryStream = new MemoryStream();
					byte[] array = null;
					using (new BinaryReader(memoryStream))
					{
						binaryFormatter.Serialize(memoryStream, stransform);
						memoryStream.Seek(0L, SeekOrigin.Begin);
						array = new byte[memoryStream.Length];
						memoryStream.Read(array, 0, array.Length);
					}
					deltaCompilationResult = new DeltaCompilationResult(array, cloneableHashTable.GetHashKey());
				}
			}
			return deltaCompilationResult;
		}

		// Token: 0x0601C0A1 RID: 114849 RVA: 0x009863D0 File Offset: 0x009845D0
		private XslCompiledTransform GetXslCompiledTransform()
		{
			XslCompiledTransform xslCompiledTransform = null;
			XsltCacheEntry xsltCacheEntry = null;
			string text = string.Empty;
			if (this.ShouldCacheTransform)
			{
				CloneableHashTable cloneableHashTable = (CloneableHashTable)this.DfwpCacheRead(Storage.Shared, "DfwpXslFilesHashCache", false);
				if (cloneableHashTable != null && this.PopulateFileHashDetails(cloneableHashTable))
				{
					text = cloneableHashTable.GetHashKey();
					string text2;
					if (this.XslLink != null && this.XslLink.Length > 0)
					{
						text2 = this.GetXSLLinkKey(this.XslLink) + text;
						xsltCacheEntry = (XsltCacheEntry)this.DfwpCacheRead(Storage.Shared, text2, true);
					}
					else
					{
						text2 = "DfwpXslCache" + text;
						xsltCacheEntry = (XsltCacheEntry)this.DfwpCacheRead(Storage.Shared, text2, false);
					}
					if (xsltCacheEntry != null)
					{
						xslCompiledTransform = xsltCacheEntry._xslCompiledTransform;
						ULS.SendTraceTag(7098380U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Xslt cache read hit with cache Hashkey: {0}", new object[] { text2 });
					}
					else
					{
						ULS.SendTraceTag(7098381U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Xslt cache read miss with cache Hashkey: {0}", new object[] { text2 });
					}
				}
			}
			if (DataFormWebPart.XSL_DEBUGGING_ENABLED || xslCompiledTransform == null || xsltCacheEntry == null)
			{
				this._hashTable = new CloneableHashTable();
				WSSXmlUrlResolver wssxmlUrlResolver = new WSSXmlUrlResolver(this, this._hashTable);
				xslCompiledTransform = this.LoadXslCompiledTransform(wssxmlUrlResolver);
				if (this.ShouldCacheTransform)
				{
					if (this.XslLink != null && this.XslLink.Length > 0 && this.XslLink.ToLower(CultureInfo.InvariantCulture).IndexOf("/_layouts/") < 0)
					{
						this._hashTable[base.GetFullURLPath(this.XslLink).AbsoluteUri] = new Pair(this._xslLinkTime, this._xslFileLevel);
					}
					xsltCacheEntry = new XsltCacheEntry(xslCompiledTransform, this._hashTable);
					this.DfwpCacheWrite(Storage.Shared, "DfwpXslFilesHashCache", false, this._hashTable, this.CacheXslTimeOut);
					this._xslFileHashUptodate = true;
					if (this.PopulateFileHashDetails(this._hashTable))
					{
						text = this._hashTable.GetHashKey();
						string text3;
						if (this.XslLink != null && this.XslLink.Length > 0)
						{
							text3 = this.GetXSLLinkKey(this.XslLink) + text;
							this.DfwpCacheWrite(Storage.Shared, text3, true, xsltCacheEntry, this.CacheXslTimeOut);
						}
						else
						{
							text3 = "DfwpXslCache" + text;
							this.DfwpCacheWrite(Storage.Shared, text3, false, xsltCacheEntry, this.CacheXslTimeOut);
						}
						ULS.SendTraceTag(7098382U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "Xslt cache Write with cache Hashkey: {0}", new object[] { text3 });
					}
					this._xslFileHashUptodate = false;
				}
			}
			return xslCompiledTransform;
		}

		// Token: 0x0601C0A2 RID: 114850 RVA: 0x0098664C File Offset: 0x0098484C
		private static Action<XmlWriterSettings, bool> GetDoNotEscapeAttributesSetter()
		{
			PropertyInfo property = typeof(XmlWriterSettings).GetProperty("DoNotEscapeUriAttributes", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (property != null)
			{
				MethodInfo methodInfo = property.GetSetMethod(false);
				if (methodInfo == null)
				{
					methodInfo = property.GetSetMethod(true);
				}
				if (methodInfo != null)
				{
					return (Action<XmlWriterSettings, bool>)Delegate.CreateDelegate(typeof(Action<XmlWriterSettings, bool>), methodInfo);
				}
			}
			return null;
		}

		// Token: 0x0601C0A3 RID: 114851 RVA: 0x009866B4 File Offset: 0x009848B4
		private void ExecuteTransform(XslCompiledTransform xslCompiledTransform, XsltArgumentList xmlArguments, bool bDeferExecuteTransform)
		{
			if (bDeferExecuteTransform && !this.CanHaveServerControls)
			{
				this._listView = new ListViewRenderer(xslCompiledTransform, xmlArguments, this._dataNavigator);
				this._partContent = string.Empty;
				return;
			}
			XPathNavigator dataNavigator = this._dataNavigator;
			this._partContent = DataFormWebPart.ApplyXslTransform(dataNavigator, xslCompiledTransform, xmlArguments);
		}

		// Token: 0x1700923F RID: 37439
		// (get) Token: 0x0601C0A4 RID: 114852 RVA: 0x00986700 File Offset: 0x00984900
		internal XPathNavigator EmptyXPathNavigator
		{
			get
			{
				if (this.emptyXmlDoc == null)
				{
					using (SPInitializeOnceLock.AcquireWriterLock())
					{
						if (this.emptyXmlDoc == null)
						{
							this.emptyXmlDoc = new XmlDocument();
							this.emptyXmlDoc.LoadXml("<dsQueryResponse><Rows/></dsQueryResponse>");
						}
					}
				}
				return this.emptyXmlDoc.CreateNavigator();
			}
		}

		// Token: 0x0601C0A5 RID: 114853 RVA: 0x00986768 File Offset: 0x00984968
		protected internal virtual void EnsureList()
		{
			if (this._splist != null)
			{
				return;
			}
			SPWeb spweb = base.Web;
			if (this.webId != Guid.Empty && this.webId != base.Web.ID && string.IsNullOrEmpty(this.ListName))
			{
				spweb = spweb.Site.OpenWeb(this.webId);
				this.curWeb = spweb;
			}
			if (this.Context != null && spweb == null)
			{
				spweb = SPControl.GetContextWeb(this.Context);
			}
			if (spweb == null || (string.IsNullOrEmpty(this.ListName) && string.IsNullOrEmpty(this.ListUrl) && string.IsNullOrEmpty(this.ListDisplayName) && (SPContext.Current == null || SPContext.Current.List == null)))
			{
				return;
			}
			using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
			{
				try
				{
					if (string.IsNullOrEmpty(this.ListName))
					{
						this._splist = Microsoft.SharePoint.Utilities.SPUtility.GetSPListFromName((HttpContext.Current == null) ? null : SPContext.GetContext(HttpContext.Current), spweb, this.webId, this.ListName, this.ListUrl, this.ListDisplayName);
					}
					else
					{
						this._splist = spweb.Lists.ItemByInternalName(this.webId, this.ListName);
					}
					if (!base.DesignMode && this._splist != null && string.IsNullOrEmpty(this.ListName))
					{
						this.ListName = this._splist.ID.ToString("B");
					}
				}
				catch (UnauthorizedAccessException)
				{
				}
				catch (ArgumentException)
				{
					try
					{
						SPListCollection splistCollection = new SPListCollection(base.Web);
						if (!string.IsNullOrEmpty(this.ListName))
						{
							this._splist = splistCollection.ItemByInternalName(this.ListName);
						}
						else if (!string.IsNullOrEmpty(this.ListDisplayName))
						{
							this._splist = splistCollection[this.ListDisplayName];
						}
					}
					catch (UnauthorizedAccessException)
					{
					}
				}
			}
		}

		// Token: 0x0601C0A6 RID: 114854 RVA: 0x00986968 File Offset: 0x00984B68
		protected virtual XPathNavigator GetXPathNavigator(string viewPath)
		{
			if (this._connected || this.ConnectToDataSourceControl())
			{
				return SingleDataSource.GetXPathNavigator(this.DataSource, this.DataSource is SqlDataSource && this._forAJAXDropDown);
			}
			if (this.DataSourceID == null || this.DataSourceID.Length == 0)
			{
				return this.EmptyXPathNavigator;
			}
			return null;
		}

		// Token: 0x0601C0A7 RID: 114855 RVA: 0x009869C4 File Offset: 0x00984BC4
		protected virtual bool ConnectToDataSourceControl()
		{
			if (this._dataSource != null && this._dataSourceFromControl)
			{
				this._dataSource.DataSourceChanged -= this.OnDataSourceChanged;
				if (this._dataSource is IHierarchicalDataSource)
				{
					UpdateableHierarchicalView updateableHierarchicalView = ((IHierarchicalDataSource)this._dataSource).GetHierarchicalView(string.Empty) as UpdateableHierarchicalView;
					if (updateableHierarchicalView != null)
					{
						updateableHierarchicalView.UpdateableHierarchicalViewChanged -= this.OnDataSourceViewChanged;
					}
				}
				DataSourceView dataSourceView = this._dataSource.GetView(string.Empty);
				if (dataSourceView != null)
				{
					dataSourceView.DataSourceViewChanged -= this.OnDataSourceViewChanged;
				}
			}
			this._connected = false;
			this._dataSource = null;
			this._dataSource = this.GetDataSource();
			if (this._dataSource != null)
			{
				this._connected = true;
				this._dataSourceFromControl = true;
				this._dataSource.DataSourceChanged += this.OnDataSourceChanged;
				if (this._dataSource is IHierarchicalDataSource)
				{
					UpdateableHierarchicalView updateableHierarchicalView2 = ((IHierarchicalDataSource)this._dataSource).GetHierarchicalView(string.Empty) as UpdateableHierarchicalView;
					if (updateableHierarchicalView2 != null)
					{
						updateableHierarchicalView2.UpdateableHierarchicalViewChanged += this.OnDataSourceViewChanged;
					}
				}
				DataSourceView dataSourceView2 = this._dataSource.GetView(string.Empty);
				if (dataSourceView2 != null)
				{
					dataSourceView2.DataSourceViewChanged += this.OnDataSourceViewChanged;
				}
				return true;
			}
			return false;
		}

		// Token: 0x0601C0A8 RID: 114856 RVA: 0x00986B10 File Offset: 0x00984D10
		public virtual IDataSource GetDataSource()
		{
			IDataSource dataSource = null;
			if (this.DataSourceID.Length != 0)
			{
				Control control = null;
				foreach (object obj in this.DataSources)
				{
					Control control2 = (Control)obj;
					if (control2.ID == this.DataSourceID)
					{
						control = control2;
						break;
					}
				}
				if (control == null)
				{
					control = DataFormWebPart.FindControlInNamingContainerStack(this, this.DataSourceID);
				}
				if (control == null)
				{
					if (this.Page is WebPartPage)
					{
						throw new Exception("Control with ID \"" + this.DataSourceID + "\" cannot be found.");
					}
				}
				else
				{
					dataSource = control as IDataSource;
					if (dataSource == null && this.Page is WebPartPage)
					{
						throw new Exception("Control with ID \"" + this.DataSourceID + "\" is not an IDataSource.");
					}
				}
			}
			else if (this.DataSources.Count > 0)
			{
				dataSource = this.DataSources[0];
			}
			if (this._splist == null && dataSource is SPDataSource)
			{
				SPDataSource spdataSource = dataSource as SPDataSource;
				this._splist = spdataSource.List;
				if (this._splist != null)
				{
					this.ListName = this._splist.InternalName;
				}
			}
			return dataSource;
		}

		// Token: 0x0601C0A9 RID: 114857 RVA: 0x00986C5C File Offset: 0x00984E5C
		private void OnDataPropertyChanged()
		{
			this.RequiresDataBinding = true;
			this._connected = false;
		}

		// Token: 0x0601C0AA RID: 114858 RVA: 0x00986C6C File Offset: 0x00984E6C
		private void OnDataSourceChanged(object sender, EventArgs e)
		{
			this.RequiresDataBinding = true;
		}

		// Token: 0x0601C0AB RID: 114859 RVA: 0x00986C75 File Offset: 0x00984E75
		private void OnDataSourceViewChanged(object sender, EventArgs e)
		{
			this.ForceTransformRerun();
		}

		// Token: 0x0601C0AC RID: 114860 RVA: 0x00986C80 File Offset: 0x00984E80
		private void OnDataBound(EventArgs e)
		{
			EventHandler eventHandler = base.Events[DataFormWebPart.EventDataBound] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0601C0AD RID: 114861 RVA: 0x00986CAE File Offset: 0x00984EAE
		private void PerformUpdate()
		{
			if (this.UsingHierarchicalDataSource)
			{
				this.HierarchicalUpdate();
				return;
			}
			this.FlatUpdate();
		}

		// Token: 0x0601C0AE RID: 114862 RVA: 0x00986CC5 File Offset: 0x00984EC5
		private void PerformInsertCore()
		{
			if (this.UsingHierarchicalDataSource)
			{
				this.HierarchicalInsertCore();
				return;
			}
			this.FlatInsertCore();
		}

		// Token: 0x0601C0AF RID: 114863 RVA: 0x00986CDC File Offset: 0x00984EDC
		private void HierarchicalUpdate()
		{
			if (this.ChangedKeys.Count > 0)
			{
				OrderedDictionary orderedDictionary = new OrderedDictionary();
				foreach (object obj in this.ChangedKeys.Keys)
				{
					string text = (string)obj;
					List<DataFormWebPart.DataBindingInfo> list = this.DataBindingsByKey[text] as List<DataFormWebPart.DataBindingInfo>;
					foreach (DataFormWebPart.DataBindingInfo dataBindingInfo in list)
					{
						string text2 = (dataBindingInfo.DataField.StartsWith("/") ? dataBindingInfo.DataField : (text + "/" + dataBindingInfo.DataField));
						object obj2 = (dataBindingInfo.HasNewValue ? dataBindingInfo.NewValue : dataBindingInfo.OrigValue);
						orderedDictionary[text2] = obj2;
					}
				}
				this.IntermediateFormActions.Add(new DataFormWebPart.HierarchicalIntermediateFormAction(DataFormWebPart.OpType._opUpdate, orderedDictionary));
				this.ChangedKeys.Clear();
			}
			if (this.InsertFieldChanged)
			{
				this.HierarchicalInsert();
			}
		}

		// Token: 0x0601C0B0 RID: 114864 RVA: 0x00986E1C File Offset: 0x0098501C
		private void HierarchicalInsert()
		{
			if (this.InsertBindings.Count > 0)
			{
				this.HierarchicalInsertCore();
			}
		}

		// Token: 0x0601C0B1 RID: 114865 RVA: 0x00986E34 File Offset: 0x00985034
		private void HierarchicalInsertCore()
		{
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			string text = null;
			foreach (DataFormWebPart.DataBindingInfo dataBindingInfo in this.InsertBindings)
			{
				string keyValue = dataBindingInfo.KeyValue;
				int num = keyValue.IndexOf("[new]");
				if (num != -1)
				{
					string text2 = keyValue.Substring(0, num);
					if (text != text2)
					{
						text = text2;
						orderedDictionary.Add(text, string.Empty);
					}
					string text3 = text + "/" + dataBindingInfo.DataField;
					object obj = (dataBindingInfo.HasNewValue ? dataBindingInfo.NewValue : dataBindingInfo.OrigValue);
					orderedDictionary[text3] = obj;
				}
			}
			this.IntermediateFormActions.Add(new DataFormWebPart.HierarchicalIntermediateFormAction(DataFormWebPart.OpType._opInsert, orderedDictionary));
			this.InsertBindings.Clear();
		}

		// Token: 0x0601C0B2 RID: 114866 RVA: 0x00986F1C File Offset: 0x0098511C
		private void FlatUpdate()
		{
			if (this.ChangedKeys.Count > 0)
			{
				foreach (object obj in this.ChangedKeys.Keys)
				{
					string text = (string)obj;
					OrderedDictionary orderedDictionary = new OrderedDictionary();
					OrderedDictionary orderedDictionary2 = new OrderedDictionary();
					OrderedDictionary orderedDictionary3 = new OrderedDictionary();
					List<DataFormWebPart.DataBindingInfo> list = this.DataBindingsByKey[text] as List<DataFormWebPart.DataBindingInfo>;
					foreach (DataFormWebPart.DataBindingInfo dataBindingInfo in list)
					{
						if (dataBindingInfo.HasNewValue || this.SPList == null || !(this.DataSource is SPDataSource))
						{
							if (orderedDictionary.Count == 0)
							{
								string[] array = dataBindingInfo.KeyField.Split(new char[] { ',' });
								string[] array2 = dataBindingInfo.KeyValue.Split(new char[] { ',' });
								for (int i = 0; i < array.Length; i++)
								{
									string text2 = this.UnEscapeDelims(array[i]);
									string text3 = this.UnEscapeDelims(array2[i]);
									orderedDictionary[text2] = text3;
								}
							}
							string text4 = dataBindingInfo.DataField;
							object obj2 = (dataBindingInfo.HasNewValue ? dataBindingInfo.NewValue : dataBindingInfo.OrigValue);
							if (text4.StartsWith("@"))
							{
								text4 = text4.Substring(1);
							}
							if (!orderedDictionary.Contains(text4))
							{
								DateTime dateTime;
								if (this.DateTimeFieldNeedsFixup(text4, obj2) && DateTime.TryParse(obj2.ToString(), DateTimeFormatInfo.CurrentInfo, DateTimeStyles.None, out dateTime))
								{
									obj2 = dateTime;
								}
								orderedDictionary2[text4] = obj2;
								orderedDictionary3[text4] = dataBindingInfo.OrigValue;
							}
						}
					}
					this.IntermediateFormActions.Add(new DataFormWebPart.FlatIntermediateFormAction(DataFormWebPart.OpType._opUpdate, orderedDictionary, orderedDictionary2, orderedDictionary3));
				}
				this.ChangedKeys.Clear();
			}
			if (this.InsertFieldChanged)
			{
				this.FlatInsert();
			}
		}

		// Token: 0x0601C0B3 RID: 114867 RVA: 0x00987164 File Offset: 0x00985364
		private void FlatInsert()
		{
			if (this.InsertBindings.Count > 0)
			{
				this.FlatInsertCore();
			}
		}

		// Token: 0x0601C0B4 RID: 114868 RVA: 0x0098717C File Offset: 0x0098537C
		private void FlatInsertCore()
		{
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			foreach (DataFormWebPart.DataBindingInfo dataBindingInfo in this.InsertBindings)
			{
				string text = dataBindingInfo.DataField;
				object obj = (dataBindingInfo.HasNewValue ? dataBindingInfo.NewValue : dataBindingInfo.OrigValue);
				if (text.StartsWith("@"))
				{
					text = text.Substring(1);
				}
				DateTime dateTime;
				if (this.DateTimeFieldNeedsFixup(text, obj) && DateTime.TryParse(obj.ToString(), DateTimeFormatInfo.CurrentInfo, DateTimeStyles.None, out dateTime))
				{
					obj = dateTime;
				}
				orderedDictionary[text] = obj;
			}
			this.IntermediateFormActions.Add(new DataFormWebPart.FlatIntermediateFormAction(DataFormWebPart.OpType._opInsert, null, orderedDictionary, null));
			this.InsertBindings.Clear();
		}

		// Token: 0x0601C0B5 RID: 114869 RVA: 0x00987254 File Offset: 0x00985454
		private bool CheckValidationException(Exception ex)
		{
			SPListDataValidationException ex2 = ex as SPListDataValidationException;
			if (ex2 != null && this.ItemContext != null)
			{
				SPFormContext formContext = this.ItemContext.FormContext;
				formContext.FieldValidationFailures = ex2.FieldFailures;
				formContext.ItemValidationFailure = ex2.ItemFailure;
				return true;
			}
			SPDuplicateValuesFoundException ex3 = ex as SPDuplicateValuesFoundException;
			if (ex3 != null && this.ItemContext != null)
			{
				this.ItemContext.FormContext.UniqueFieldsWithDuplicateValues = ex3.UniqueFieldsWithDuplicateValues;
				return true;
			}
			return false;
		}

		// Token: 0x0601C0B6 RID: 114870 RVA: 0x009872C4 File Offset: 0x009854C4
		private bool UpdateCallback(int affectedRecords, Exception ex)
		{
			if (this.CheckValidationException(ex))
			{
				return true;
			}
			if (ex is SPException || ex is SPFieldValidationException)
			{
				throw ex;
			}
			if (ex is InvalidOperationException)
			{
				throw new DataFormWebPartException(WebPartPageResource.GetString("DataFormWebPartConflictDetected"), ex);
			}
			if (ex != null)
			{
				string text;
				if (!this.HandleGeneralException(ex, out text))
				{
					text = WebPartPageResource.GetString("DataFormWebPartUpdateFailed");
					text = text + " " + ULS.CorrelationGetVisibleID().ToString();
				}
				throw new DataFormWebPartException(text, ex);
			}
			return true;
		}

		// Token: 0x0601C0B7 RID: 114871 RVA: 0x00987348 File Offset: 0x00985548
		private bool InsertCallback(int affectedRecords, Exception ex)
		{
			if (this.CheckValidationException(ex))
			{
				return true;
			}
			if (ex is SPException)
			{
				throw ex;
			}
			if (ex is InvalidOperationException)
			{
				throw new DataFormWebPartException(WebPartPageResource.GetString("DataFormWebPartConflictDetected"), ex);
			}
			if (ex != null)
			{
				string text;
				if (!this.HandleGeneralException(ex, out text))
				{
					text = WebPartPageResource.GetString("DataFormWebPartInsertFailed");
					text = text + " " + ULS.CorrelationGetVisibleID().ToString();
				}
				throw new DataFormWebPartException(text, ex);
			}
			return true;
		}

		// Token: 0x0601C0B8 RID: 114872 RVA: 0x009873C4 File Offset: 0x009855C4
		private void PerformDeleteSingleRecord(string keyField, string keyValue)
		{
			if (this.UsingHierarchicalDataSource)
			{
				this.HierarchicalDeleteSingleRecord(keyField, keyValue);
			}
			else
			{
				this.FlatDeleteSingleRecord(keyField, keyValue);
			}
			this.ForceTransformRerun();
		}

		// Token: 0x0601C0B9 RID: 114873 RVA: 0x009873E8 File Offset: 0x009855E8
		private void HierarchicalDeleteSingleRecord(string keyField, string keyValue)
		{
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			orderedDictionary[keyValue] = null;
			this.IntermediateFormActions.Add(new DataFormWebPart.HierarchicalIntermediateFormAction(DataFormWebPart.OpType._opDelete, orderedDictionary));
		}

		// Token: 0x0601C0BA RID: 114874 RVA: 0x00987418 File Offset: 0x00985618
		private void FlatDeleteSingleRecord(string keyField, string keyValue)
		{
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			string[] array = keyField.Split(new char[] { ',' });
			string[] array2 = keyValue.Split(new char[] { ',' });
			for (int i = 0; i < array.Length; i++)
			{
				string text = this.UnEscapeDelims(array[i]);
				string text2 = this.UnEscapeDelims(array2[i]);
				if (text.Length > 0)
				{
					orderedDictionary[text] = text2;
				}
			}
			if (orderedDictionary.Count > 0)
			{
				this.IntermediateFormActions.Add(new DataFormWebPart.FlatIntermediateFormAction(DataFormWebPart.OpType._opDelete, orderedDictionary, null, null));
			}
		}

		// Token: 0x0601C0BB RID: 114875 RVA: 0x009874B0 File Offset: 0x009856B0
		private bool DeleteSingleRecordCallback(int affectedRecords, Exception ex)
		{
			if (ex is SPException)
			{
				throw ex;
			}
			if (ex is InvalidOperationException)
			{
				throw new DataFormWebPartException(WebPartPageResource.GetString("DataFormWebPartConflictDetected"), ex);
			}
			if (ex != null)
			{
				string text;
				if (!this.HandleGeneralException(ex, out text))
				{
					text = WebPartPageResource.GetString("DataFormWebPartDeleteFailed");
					text = text + " " + ULS.CorrelationGetVisibleID().ToString();
				}
				throw new DataFormWebPartException(text, ex);
			}
			return true;
		}

		// Token: 0x0601C0BC RID: 114876 RVA: 0x00987521 File Offset: 0x00985721
		private void PerformCommit()
		{
			if (this.UsingHierarchicalDataSource)
			{
				this.HierarchicalCommit();
				return;
			}
			this.FlatCommit();
		}

		// Token: 0x0601C0BD RID: 114877 RVA: 0x00987538 File Offset: 0x00985738
		private void CleanFormStates()
		{
			this.ClearFormParameters();
			this.IntermediateFormActions.Clear();
		}

		// Token: 0x0601C0BE RID: 114878 RVA: 0x0098754B File Offset: 0x0098574B
		private void PerformCancel()
		{
			this.CleanFormStates();
			this.ForceTransformRerun();
		}

		// Token: 0x0601C0BF RID: 114879 RVA: 0x0098755C File Offset: 0x0098575C
		private void HierarchicalCommit()
		{
			UpdateableHierarchicalView updateableHierarchicalView = ((IHierarchicalDataSource)this.DataSource).GetHierarchicalView(string.Empty) as UpdateableHierarchicalView;
			if (updateableHierarchicalView == null)
			{
				throw new NotSupportedException();
			}
			try
			{
				foreach (object obj in this.IntermediateFormActions)
				{
					DataFormWebPart.HierarchicalIntermediateFormAction hierarchicalIntermediateFormAction = (DataFormWebPart.HierarchicalIntermediateFormAction)obj;
					switch (hierarchicalIntermediateFormAction.Op)
					{
					case DataFormWebPart.OpType._opUpdate:
						updateableHierarchicalView.Update(hierarchicalIntermediateFormAction.KeysValues, this.NamespaceManager);
						break;
					case DataFormWebPart.OpType._opInsert:
						updateableHierarchicalView.Insert(hierarchicalIntermediateFormAction.KeysValues, this.NamespaceManager);
						break;
					case DataFormWebPart.OpType._opDelete:
						updateableHierarchicalView.Delete(hierarchicalIntermediateFormAction.KeysValues, this.NamespaceManager);
						break;
					}
				}
			}
			catch (InvalidOperationException ex)
			{
				throw new DataFormWebPartException(WebPartPageResource.GetString("DataFormWebPartConflictDetected"), ex);
			}
			this.IntermediateFormActions.Clear();
		}

		// Token: 0x0601C0C0 RID: 114880 RVA: 0x00987658 File Offset: 0x00985858
		private void FlatCommit()
		{
			DataSourceView dataSourceView = this.DataSource.GetView(string.Empty);
			if (dataSourceView != null)
			{
				foreach (object obj in this.IntermediateFormActions)
				{
					DataFormWebPart.FlatIntermediateFormAction flatIntermediateFormAction = (DataFormWebPart.FlatIntermediateFormAction)obj;
					switch (flatIntermediateFormAction.Op)
					{
					case DataFormWebPart.OpType._opUpdate:
						dataSourceView.Update(flatIntermediateFormAction.Keys, flatIntermediateFormAction.NewValues, flatIntermediateFormAction.OldValues, new DataSourceViewOperationCallback(this.UpdateCallback));
						break;
					case DataFormWebPart.OpType._opInsert:
						dataSourceView.Insert(flatIntermediateFormAction.NewValues, new DataSourceViewOperationCallback(this.InsertCallback));
						break;
					case DataFormWebPart.OpType._opDelete:
						dataSourceView.Delete(flatIntermediateFormAction.Keys, flatIntermediateFormAction.Keys, new DataSourceViewOperationCallback(this.DeleteSingleRecordCallback));
						break;
					}
				}
				this.IntermediateFormActions.Clear();
			}
		}

		// Token: 0x0601C0C1 RID: 114881 RVA: 0x00987750 File Offset: 0x00985950
		private bool HasSqlDistinctStatement()
		{
			SqlDataSource sqlDataSource = this.DataSource as SqlDataSource;
			if (sqlDataSource == null)
			{
				return false;
			}
			string selectCommand = sqlDataSource.SelectCommand;
			return selectCommand.IndexOf("DISTINCT") != -1;
		}

		// Token: 0x0601C0C2 RID: 114882 RVA: 0x00987788 File Offset: 0x00985988
		private void SetSqlFilterParam(ref Parameter param, string paramName, string paramValue)
		{
			SqlDataSource sqlDataSource = this.DataSource as SqlDataSource;
			Regex regex = new Regex("[^a-zA-Z0-9_]");
			paramName = regex.Replace(paramName, "");
			foreach (object obj in sqlDataSource.SelectParameters)
			{
				Parameter parameter = (Parameter)obj;
				if (parameter.Name == paramName)
				{
					param = parameter;
					break;
				}
			}
			if (param == null && paramValue != null)
			{
				param = new Parameter();
				param.Name = paramName;
				param.DefaultValue = paramValue;
				this.SqlSelectParameters = sqlDataSource.SelectParameters;
				sqlDataSource.SelectParameters.Add(param);
			}
			if (paramValue == "##dvt_all##")
			{
				paramValue = null;
				sqlDataSource.SelectParameters.Remove(param);
				param = null;
			}
			if (!string.IsNullOrEmpty(paramValue) && param != null)
			{
				param.DefaultValue = paramValue;
			}
		}

		// Token: 0x0601C0C3 RID: 114883 RVA: 0x00987884 File Offset: 0x00985A84
		private void SetSqlFilterClause(string filterField, string filterValue)
		{
			SqlDataSource sqlDataSource = this.DataSource as SqlDataSource;
			if (sqlDataSource == null || string.IsNullOrEmpty(filterField) || filterValue == null)
			{
				return;
			}
			Parameter parameter = null;
			this.SetSqlFilterParam(ref parameter, "FilterParam_" + filterValue, filterValue);
			if (filterField != null && filterField.Length > 0 && filterField[0] == '@')
			{
				filterField = filterField.Substring(1);
			}
			XmlDocument xmlDocument = null;
			if (!SqlMethods.SqlQueryToXml(sqlDataSource.SelectCommand, out xmlDocument))
			{
				return;
			}
			if (!SqlMethods.SetWhere(xmlDocument, SqlMethods.BuildSimpleWhereString(filterField, parameter)))
			{
				return;
			}
			string text;
			if (SqlMethods.XmlToSqlQuery(xmlDocument, out text))
			{
				this.DscText = sqlDataSource.SelectCommand;
				sqlDataSource.SelectCommand = text;
			}
		}

		// Token: 0x0601C0C4 RID: 114884 RVA: 0x00987924 File Offset: 0x00985B24
		private void SetAdHocSortClause(string sortField, string sortDir)
		{
			if (string.IsNullOrEmpty(sortField))
			{
				return;
			}
			if (this.DataSource is SPDataSource)
			{
				string text = string.Empty;
				SPDataSource spdataSource = this.DataSource as SPDataSource;
				if (spdataSource != null)
				{
					text = spdataSource.SelectCommand;
				}
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlElement xmlElement = DataFormWebPart.SetAdHocSortClauseForSPDataSource(sortField, sortDir, text);
				this.DscText = text;
				if (spdataSource != null)
				{
					spdataSource.SelectCommand = xmlElement.OuterXml;
				}
				this.ForceTransformRerun();
				return;
			}
			if (this.DataSource is SqlDataSource)
			{
				SqlDataSource sqlDataSource = this.DataSource as SqlDataSource;
				if (sortField != null && sortField.Length > 0 && sortField[0] == '@')
				{
					sortField = sortField.Substring(1);
				}
				XmlDocument xmlDocument2 = null;
				if (!SqlMethods.SqlQueryToXml(sqlDataSource.SelectCommand, out xmlDocument2))
				{
					return;
				}
				if (!SqlMethods.SetOrderBy(xmlDocument2, SqlMethods.BuildSimpleOrderByString(sortField, sortDir)))
				{
					return;
				}
				if (!SqlMethods.Canonicalize(xmlDocument2))
				{
					return;
				}
				string text2;
				if (SqlMethods.XmlToSqlQuery(xmlDocument2, out text2))
				{
					this.DscText = sqlDataSource.SelectCommand;
					sqlDataSource.SelectCommand = text2;
				}
			}
		}

		// Token: 0x0601C0C5 RID: 114885 RVA: 0x00987A54 File Offset: 0x00985C54
		internal static XmlElement SetAdHocSortClauseForSPDataSource(string sortField, string sortDir, string selectCommand)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(selectCommand)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			XmlElement documentElement = xmlDocument.DocumentElement;
			XmlNode xmlNode = documentElement.SelectSingleNode("Query", xmlNamespaceManager);
			if (xmlNode == null)
			{
				xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "", "Query", "");
				xmlNode = documentElement.AppendChild(xmlNode);
			}
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("OrderBy", xmlNamespaceManager);
			if (xmlNode2 == null)
			{
				xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "", "OrderBy", "");
				xmlNode2 = xmlNode.AppendChild(xmlNode2);
			}
			XmlNode xmlNode3 = xmlNode2.SelectSingleNode("FieldRef", xmlNamespaceManager);
			if (xmlNode3 == null || xmlNode3.Attributes["Name"] == null || xmlNode3.Attributes["Name"].Value != sortField)
			{
				xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "", "FieldRef", "");
				xmlNode3 = xmlNode2.InsertBefore(xmlNode3, xmlNode2.FirstChild);
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Name");
				xmlAttribute.Value = sortField;
				xmlNode3.Attributes.SetNamedItem(xmlAttribute);
			}
			XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Ascending");
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			if (string.IsNullOrEmpty(sortDir) || (sortDir.ToLower(currentCulture) != "descending" && sortDir.ToLower(currentCulture) != "false"))
			{
				xmlAttribute2.Value = "TRUE";
			}
			else
			{
				xmlAttribute2.Value = "FALSE";
			}
			xmlNode3.Attributes.SetNamedItem(xmlAttribute2);
			return documentElement;
		}

		// Token: 0x0601C0C6 RID: 114886 RVA: 0x00987C20 File Offset: 0x00985E20
		private void SetSqlPaging(string strStartRow, int iPageSize)
		{
			string text;
			if (DataFormWebPart.SetSqlPaging(this.DataSource as SqlDataSource, strStartRow, iPageSize, out text))
			{
				this.DscText = text;
			}
		}

		// Token: 0x0601C0C7 RID: 114887 RVA: 0x00987C4C File Offset: 0x00985E4C
		internal static bool SetSqlPaging(SqlDataSource sqlDs, string strStartRow, int iPageSize, out string oldSelectCommand)
		{
			oldSelectCommand = string.Empty;
			if (sqlDs == null)
			{
				return false;
			}
			XmlDocument xmlDocument = null;
			if (!SqlMethods.SqlQueryToXml(sqlDs.SelectCommand, out xmlDocument))
			{
				return false;
			}
			if (!SqlMethods.IsSelectStatement(xmlDocument) || SqlMethods.HasTopStatement(xmlDocument))
			{
				return false;
			}
			int num = 1;
			if (!string.IsNullOrEmpty(strStartRow))
			{
				num = int.Parse(strStartRow, CultureInfo.InvariantCulture);
			}
			if (!SqlMethods.SetTop(xmlDocument, SqlMethods.BuildSimpleTopString(num + iPageSize, false, false)))
			{
				return false;
			}
			string text;
			if (SqlMethods.XmlToSqlQuery(xmlDocument, out text))
			{
				oldSelectCommand = sqlDs.SelectCommand;
				sqlDs.SelectCommand = text;
				return true;
			}
			return false;
		}

		// Token: 0x0601C0C8 RID: 114888 RVA: 0x00987CD0 File Offset: 0x00985ED0
		private XPathNavigator GetModifiedHierarchicalDataXPathNavigator(string viewPath)
		{
			XmlDocument xmlDocument = (XmlDocument)SingleDataSource.GetXMLDom(this.DataSource, ResultContentType.DataOnly).Clone();
			foreach (object obj in this.IntermediateFormActions)
			{
				DataFormWebPart.HierarchicalIntermediateFormAction hierarchicalIntermediateFormAction = (DataFormWebPart.HierarchicalIntermediateFormAction)obj;
				switch (hierarchicalIntermediateFormAction.Op)
				{
				case DataFormWebPart.OpType._opUpdate:
					BaseXmlDataSource.UpdateOnXmlDocument(xmlDocument, hierarchicalIntermediateFormAction.KeysValues, this.NamespaceManager);
					break;
				case DataFormWebPart.OpType._opInsert:
					BaseXmlDataSource.InsertOnXmlDocument(xmlDocument, hierarchicalIntermediateFormAction.KeysValues, this.NamespaceManager);
					break;
				case DataFormWebPart.OpType._opDelete:
					BaseXmlDataSource.DeleteOnXmlDocument(xmlDocument, hierarchicalIntermediateFormAction.KeysValues, this.NamespaceManager);
					break;
				}
			}
			return xmlDocument.CreateNavigator();
		}

		// Token: 0x0601C0C9 RID: 114889 RVA: 0x00987D98 File Offset: 0x00985F98
		private XPathNavigator GetModifiedFlatDataXPathNavigator()
		{
			XmlDocument xmldom = SingleDataSource.GetXMLDom(this.DataSource, ResultContentType.DataOnly);
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			foreach (object obj in this.IntermediateFormActions)
			{
				DataFormWebPart.FlatIntermediateFormAction flatIntermediateFormAction = (DataFormWebPart.FlatIntermediateFormAction)obj;
				switch (flatIntermediateFormAction.Op)
				{
				case DataFormWebPart.OpType._opUpdate:
				{
					StringBuilder stringBuilder = new StringBuilder();
					foreach (object obj2 in flatIntermediateFormAction.Keys)
					{
						DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append(" and ");
						}
						stringBuilder.Append('@');
						stringBuilder.Append(dictionaryEntry.Key);
						stringBuilder.Append("='");
						stringBuilder.Append(dictionaryEntry.Value);
						stringBuilder.Append('\'');
					}
					foreach (object obj3 in flatIntermediateFormAction.NewValues)
					{
						DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj3;
						StringBuilder stringBuilder2 = new StringBuilder("/dsQueryResponse/*/Row");
						stringBuilder2.Append('[');
						stringBuilder2.Append(stringBuilder);
						stringBuilder2.Append("]/@");
						stringBuilder2.Append(dictionaryEntry2.Key);
						orderedDictionary.Add(stringBuilder2.ToString(), dictionaryEntry2.Value);
					}
					BaseXmlDataSource.UpdateOnXmlDocument(xmldom, orderedDictionary, this.NamespaceManager);
					break;
				}
				case DataFormWebPart.OpType._opInsert:
					orderedDictionary.Add("/dsQueryResponse/*/Row", string.Empty);
					foreach (object obj4 in flatIntermediateFormAction.NewValues)
					{
						DictionaryEntry dictionaryEntry3 = (DictionaryEntry)obj4;
						StringBuilder stringBuilder3 = new StringBuilder("/dsQueryResponse/*/Row");
						stringBuilder3.Append("/@");
						stringBuilder3.Append(dictionaryEntry3.Key);
						orderedDictionary.Add(stringBuilder3.ToString(), dictionaryEntry3.Value);
					}
					BaseXmlDataSource.InsertOnXmlDocument(xmldom, orderedDictionary, this.NamespaceManager);
					break;
				case DataFormWebPart.OpType._opDelete:
				{
					StringBuilder stringBuilder4 = new StringBuilder();
					foreach (object obj5 in flatIntermediateFormAction.Keys)
					{
						DictionaryEntry dictionaryEntry4 = (DictionaryEntry)obj5;
						if (stringBuilder4.Length > 0)
						{
							stringBuilder4.Append(" and ");
						}
						stringBuilder4.Append('@');
						stringBuilder4.Append(dictionaryEntry4.Key);
						stringBuilder4.Append("='");
						stringBuilder4.Append(dictionaryEntry4.Value);
						stringBuilder4.Append('\'');
					}
					StringBuilder stringBuilder5 = new StringBuilder("/dsQueryResponse/*/Row");
					stringBuilder5.Append('[');
					stringBuilder5.Append(stringBuilder4);
					stringBuilder5.Append(']');
					orderedDictionary.Add(stringBuilder5.ToString(), null);
					BaseXmlDataSource.DeleteOnXmlDocument(xmldom, orderedDictionary, this.NamespaceManager);
					break;
				}
				}
				orderedDictionary.Clear();
			}
			return xmldom.CreateNavigator();
		}

		// Token: 0x0601C0CA RID: 114890 RVA: 0x0098814C File Offset: 0x0098634C
		private void ClearFormParameters()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.ParameterValues.Collection)
			{
				string text = ((DictionaryEntry)obj).Key as string;
				if (text.IndexOf("_form_") != -1)
				{
					arrayList.Add(text);
				}
			}
			foreach (object obj2 in arrayList)
			{
				string text2 = (string)obj2;
				this.ParameterValues.Collection.Remove(text2);
			}
		}

		// Token: 0x0601C0CB RID: 114891 RVA: 0x00988228 File Offset: 0x00986428
		private void PerformRedirectSource()
		{
			if (SPContext.Current != null && SPContext.Current.IsPopUI)
			{
				this.SendResponseForPopUI();
				return;
			}
			string value = SPRequestParameterUtility.GetValue<string>(this.Page.Request, "Source");
			if (value != null && value.Length > 0)
			{
				Microsoft.SharePoint.Utilities.SPUtility.Redirect(string.Empty, SPRedirectFlags.UseSource, this.Context);
			}
		}

		// Token: 0x0601C0CC RID: 114892 RVA: 0x00988284 File Offset: 0x00986484
		private void SendResponseForPopUI()
		{
			this.Context.Response.Write("<script type='text/javascript'>window.frameElement.commitPopup();</script>");
			this.Context.Response.Flush();
			this.Context.Response.End();
		}

		// Token: 0x0601C0CD RID: 114893 RVA: 0x009882BC File Offset: 0x009864BC
		private void PerformRedirect(string commandSubString)
		{
			if (!base.DesignMode)
			{
				Uri uri = new Uri(SPAlternateUrl.ContextUri, this.UnEscapeDelims(commandSubString));
				Microsoft.SharePoint.Utilities.SPUtility.Redirect(uri.AbsoluteUri, SPRedirectFlags.Trusted | SPRedirectFlags.DoNotEncodeUrl, this.Context);
			}
		}

		// Token: 0x0601C0CE RID: 114894 RVA: 0x009882F8 File Offset: 0x009864F8
		private void RecursivelyProcessChildFormControls(Control control)
		{
			if ((control is IPostBackDataHandler || control is FormField) && control.ID != null && this.DataBindingsById.Contains(control.ID))
			{
				DataFormWebPart.DataBindingInfo dataBindingInfo = this.DataBindingsById[control.ID] as DataFormWebPart.DataBindingInfo;
				if (!this._onLoadFired)
				{
					if (this.OriginalValues.ContainsKey(control.ID))
					{
						this.AddFormControlEventHandler(control, dataBindingInfo.EventName);
						object obj = this.OriginalValues[control.ID];
						dataBindingInfo.OrigValue = obj;
					}
				}
				else
				{
					object obj2;
					if (control is FormField)
					{
						obj2 = ((FormField)control).ItemFieldValue;
						if (obj2 != null && !DataFormWebPart.IsSimpleType(obj2.GetType()))
						{
							obj2 = obj2.ToString();
						}
					}
					else
					{
						obj2 = this.GetFormControlValue(control, dataBindingInfo.PropertyName);
					}
					this.OriginalValues[control.ID] = obj2;
				}
			}
			if (control is IValidator)
			{
				this.Validators.Add((IValidator)control);
			}
			if (control is FormField)
			{
				BaseFieldControl childControl = ((FormField)control).ChildControl;
				if (childControl != null)
				{
					if (childControl != null)
					{
						this.Validators.Add(childControl);
					}
					childControl.EnsureChildControlsInternal();
					foreach (object obj3 in childControl.TemplateContainer.Controls)
					{
						Control control2 = (Control)obj3;
						if (control2 is IValidator)
						{
							this.Validators.Add((IValidator)control2);
						}
					}
				}
			}
			if (!(control is SPControl))
			{
				foreach (object obj4 in control.Controls)
				{
					Control control3 = (Control)obj4;
					this.RecursivelyProcessChildFormControls(control3);
				}
			}
		}

		// Token: 0x0601C0CF RID: 114895 RVA: 0x009884F0 File Offset: 0x009866F0
		internal void RecursivelyAddFormFieldContext(Control control, SPContext itemContext)
		{
			if (!(control is FormField))
			{
				if (control is FormComponent)
				{
					this.EditMode = true;
					FormComponent formComponent = control as FormComponent;
					SPDataSource spdataSource = this.DataSource as SPDataSource;
					if (spdataSource != null)
					{
						formComponent.ListId = ((IListWebPart)this).ListId;
					}
					if (itemContext != null)
					{
						formComponent.ItemContext = itemContext;
						formComponent.RenderContext = itemContext;
					}
					if (formComponent.ItemContext != null)
					{
						formComponent.ItemContext.FormContext.OnSaveHandler = new EventHandler(this.HandleOnSave);
						return;
					}
				}
				else if (control is ToolBarMenuButton)
				{
					ToolBarMenuButton toolBarMenuButton = control as ToolBarMenuButton;
					SPDataSource spdataSource2 = this.DataSource as SPDataSource;
					if (spdataSource2 != null)
					{
						itemContext = SPContext.GetContext(this.Context, this.ViewID, ((IListWebPart)this).ListId, this.CurrentWeb);
						itemContext.IsInsideDataView = true;
					}
					if (itemContext == null)
					{
						return;
					}
					toolBarMenuButton.RenderContext = itemContext;
					return;
				}
				else if (control is FormToolBar)
				{
					if (itemContext != null)
					{
						FormToolBar formToolBar = control as FormToolBar;
						itemContext.FormContext.FormMode = formToolBar.ControlMode;
						formToolBar.ItemContext = itemContext;
						return;
					}
				}
				else if (control is AttachmentUpload)
				{
					this.EditMode = true;
					if (itemContext != null)
					{
						AttachmentUpload attachmentUpload = control as AttachmentUpload;
						attachmentUpload.ItemContext = itemContext;
						return;
					}
				}
				else
				{
					foreach (object obj in control.Controls)
					{
						Control control2 = (Control)obj;
						this.RecursivelyAddFormFieldContext(control2, itemContext);
					}
				}
				return;
			}
			this.EditMode = true;
			FormField formField = control as FormField;
			if (itemContext == null)
			{
				SPDataSource spdataSource3 = this.DataSource as SPDataSource;
				if (spdataSource3 != null)
				{
					if (this.FormContexts.ContainsKey(formField.ItemIdAsString))
					{
						itemContext = this.FormContexts[formField.ItemIdAsString];
					}
					else
					{
						itemContext = SPContext.GetContext(this.Context, formField.ItemIdAsString, ((IListWebPart)this).ListId, this.CurrentWeb);
						this.FormContexts[formField.ItemIdAsString] = itemContext;
					}
				}
			}
			if (itemContext == null)
			{
				return;
			}
			if (itemContext.FormContext.FormMode == SPControlMode.Invalid)
			{
				itemContext.FormContext.FormMode = formField.ControlMode;
			}
			if (itemContext.FormContext.OnSaveHandler == null)
			{
				itemContext.FormContext.OnSaveHandler = new EventHandler(this.HandleOnSave);
			}
			formField.ItemContext = itemContext;
		}

		// Token: 0x0601C0D0 RID: 114896 RVA: 0x00988738 File Offset: 0x00986938
		internal void HandleOnSave(object sender, EventArgs e)
		{
			this.PerformUpdate();
			this.PerformCommit();
			this.CleanFormStates();
		}

		// Token: 0x0601C0D1 RID: 114897 RVA: 0x0098874C File Offset: 0x0098694C
		internal void HandleChangedField(object sender, EventArgs e)
		{
			Control control = sender as Control;
			if (control != null)
			{
				while (control.ID == null)
				{
					control = control.Parent;
				}
				DataFormWebPart.DataBindingInfo dataBindingInfo = this.DataBindingsById[control.ID] as DataFormWebPart.DataBindingInfo;
				if (dataBindingInfo == null)
				{
					return;
				}
				if (dataBindingInfo.HasNewValue)
				{
					return;
				}
				object formControlValue = this.GetFormControlValue(control, dataBindingInfo.PropertyName);
				if (((formControlValue == null && dataBindingInfo.OrigValue == null) || (formControlValue != null && formControlValue.Equals(dataBindingInfo.OrigValue)) || (formControlValue != null && dataBindingInfo.OrigValue != null && string.Equals(formControlValue.ToString(), dataBindingInfo.OrigValue.ToString()))) && (!(sender is BaseFieldControl) || ((BaseFieldControl)sender).ControlMode == SPControlMode.Edit))
				{
					return;
				}
				dataBindingInfo.NewValue = formControlValue;
				dataBindingInfo.HasNewValue = true;
				switch (dataBindingInfo.Op)
				{
				case DataFormWebPart.OpType._opUpdate:
					if (!this.ChangedKeys.Contains(dataBindingInfo.KeyValue))
					{
						this.ChangedKeys.Add(dataBindingInfo.KeyValue, null);
						return;
					}
					break;
				case DataFormWebPart.OpType._opInsert:
					this.InsertFieldChanged = true;
					return;
				case DataFormWebPart.OpType._opDelete:
					break;
				default:
					return;
				}
			}
			else
			{
				Triplet triplet = sender as Triplet;
				if (triplet != null)
				{
					string text = (((SPControlMode)triplet.First == SPControlMode.Edit) ? "u" : "i");
					Pair pair = triplet.Third as Pair;
					if (pair != null)
					{
						DataFormWebPart.DataBindingInfo dataBindingInfo2 = new DataFormWebPart.DataBindingInfo(text, string.Empty, string.Empty, string.Empty, pair.First as string, (string)triplet.Second);
						dataBindingInfo2.NewValue = pair.Second as string;
						dataBindingInfo2.OrigValue = null;
						dataBindingInfo2.HasNewValue = true;
						if (dataBindingInfo2.Op == DataFormWebPart.OpType._opUpdate)
						{
							if (dataBindingInfo2.KeyValue != null)
							{
								List<DataFormWebPart.DataBindingInfo> list = this.DataBindingsByKey[dataBindingInfo2.KeyValue] as List<DataFormWebPart.DataBindingInfo>;
								if (list == null)
								{
									list = new List<DataFormWebPart.DataBindingInfo>();
									this.DataBindingsByKey.Add(dataBindingInfo2.KeyValue, list);
								}
								list.Add(dataBindingInfo2);
								return;
							}
						}
						else if (dataBindingInfo2.Op == DataFormWebPart.OpType._opInsert)
						{
							this.InsertFieldChanged = true;
							this.InsertBindings.Add(dataBindingInfo2);
						}
					}
				}
			}
		}

		// Token: 0x0601C0D2 RID: 114898 RVA: 0x0098895C File Offset: 0x00986B5C
		private object GetFormControlValue(Control control)
		{
			DataFormWebPart.DataBindingInfo dataBindingInfo = this.DataBindingsById[control.ID] as DataFormWebPart.DataBindingInfo;
			if (dataBindingInfo != null)
			{
				return this.GetFormControlValue(control, dataBindingInfo.PropertyName);
			}
			return null;
		}

		// Token: 0x0601C0D3 RID: 114899 RVA: 0x00988994 File Offset: 0x00986B94
		private object GetFormControlValue(Control control, string propertyName)
		{
			if (control is FormField)
			{
				return ((FormField)control).Value;
			}
			if (propertyName != null)
			{
				PropertyInfo property = control.GetType().GetProperty(propertyName);
				if (property != null)
				{
					MethodInfo getMethod = property.GetGetMethod();
					if (getMethod != null)
					{
						return getMethod.Invoke(control, null);
					}
				}
			}
			return null;
		}

		// Token: 0x0601C0D4 RID: 114900 RVA: 0x009889E8 File Offset: 0x00986BE8
		private void ClearNonFormFieldControlValues()
		{
			foreach (object obj in this.DataBindingsById.Keys)
			{
				Control control = this.FindControl((string)obj);
				if (control != null && !(control is FormField))
				{
					try
					{
						this.SetFormControlValue(control, null);
					}
					catch (ArgumentException)
					{
					}
				}
			}
		}

		// Token: 0x0601C0D5 RID: 114901 RVA: 0x00988A6C File Offset: 0x00986C6C
		private void SetFormControlValue(Control control, object propertyValue)
		{
			DataFormWebPart.DataBindingInfo dataBindingInfo = this.DataBindingsById[control.ID] as DataFormWebPart.DataBindingInfo;
			if (dataBindingInfo != null)
			{
				this.SetFormControlValue(control, dataBindingInfo.PropertyName, propertyValue);
			}
		}

		// Token: 0x0601C0D6 RID: 114902 RVA: 0x00988AA4 File Offset: 0x00986CA4
		private void SetFormControlValue(Control control, string propertyName, object propertyValue)
		{
			FormField formField = control as FormField;
			if (formField != null)
			{
				formField.Value = propertyValue;
				return;
			}
			if (propertyName != null)
			{
				PropertyInfo property = control.GetType().GetProperty(propertyName);
				if (property != null)
				{
					MethodInfo setMethod = property.GetSetMethod();
					if (setMethod != null)
					{
						setMethod.Invoke(control, new object[] { propertyValue });
					}
				}
			}
		}

		// Token: 0x0601C0D7 RID: 114903 RVA: 0x00988B00 File Offset: 0x00986D00
		private void AddFormControlEventHandler(Control control, string eventName)
		{
			if (control is FormField)
			{
				((FormField)control).ValueChanged += this.HandleChangedField;
				return;
			}
			if (eventName != null)
			{
				EventInfo @event = control.GetType().GetEvent(eventName);
				if (@event != null)
				{
					MethodInfo addMethod = @event.GetAddMethod();
					if (addMethod != null)
					{
						object[] array = new object[]
						{
							new EventHandler(this.HandleChangedField)
						};
						addMethod.Invoke(control, array);
					}
				}
			}
		}

		// Token: 0x0601C0D8 RID: 114904 RVA: 0x00988B78 File Offset: 0x00986D78
		private string UnEscapeDelims(string str)
		{
			StringBuilder stringBuilder = new StringBuilder(str);
			stringBuilder.Replace("_x002C_", ",");
			stringBuilder.Replace("_x003D_", "=");
			stringBuilder.Replace("_x003B_", ";");
			stringBuilder.Replace("_x0027_", "'");
			stringBuilder.Replace("_x007B_", "{");
			stringBuilder.Replace("_x007D_", "}");
			stringBuilder.Replace("_x0022_", "\"");
			return stringBuilder.ToString();
		}

		// Token: 0x0601C0D9 RID: 114905 RVA: 0x00988C0C File Offset: 0x00986E0C
		private bool DateTimeFieldNeedsFixup(string fieldname, object fieldValue)
		{
			if (this.SPList != null && this.DataSource is SPDataSource && !string.IsNullOrEmpty(fieldname) && fieldValue != null)
			{
				SPField field = this.SPList.Fields.GetField(fieldname);
				if (field != null && field.FieldValueType == typeof(DateTime) && fieldValue.GetType() == typeof(string))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601C0DA RID: 114906 RVA: 0x00988C7F File Offset: 0x00986E7F
		private string P2PConnDecode(string encoded)
		{
			return this.P2PConnDecode(encoded, false);
		}

		// Token: 0x0601C0DB RID: 114907 RVA: 0x00988C8C File Offset: 0x00986E8C
		private string P2PConnDecode(string encoded, bool expanded)
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < encoded.Length; i++)
			{
				if (encoded[i] == '&' && i + 2 < encoded.Length)
				{
					string text;
					switch (text = encoded.Substring(i, 3))
					{
					case "&27":
						stringBuilder.Append('\'');
						i += 2;
						goto IL_01BB;
					case "&3B":
						stringBuilder.Append(';');
						i += 2;
						goto IL_01BB;
					case "&2A":
						stringBuilder.Append('*');
						i += 2;
						goto IL_01BB;
					case "&23":
						stringBuilder.Append('#');
						i += 2;
						goto IL_01BB;
					case "&5C":
						stringBuilder.Append('\\');
						i += 2;
						goto IL_01BB;
					case "&26":
						stringBuilder.Append('&');
						i += 2;
						goto IL_01BB;
					case "&22":
						if (expanded)
						{
							stringBuilder.Append('"');
							i += 2;
							goto IL_01BB;
						}
						goto IL_01BB;
					case "&3C":
						if (expanded)
						{
							stringBuilder.Append("<");
							i += 2;
							goto IL_01BB;
						}
						goto IL_01BB;
					case "&3E":
						if (expanded)
						{
							stringBuilder.Append(">");
							i += 2;
							goto IL_01BB;
						}
						goto IL_01BB;
					}
					stringBuilder.Append(encoded[i]);
				}
				else
				{
					stringBuilder.Append(encoded[i]);
				}
				IL_01BB:;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601C0DC RID: 114908 RVA: 0x00988E6A File Offset: 0x0098706A
		protected virtual Dictionary<string, Tuple<string, DateTime, byte>> GetKnownXsl()
		{
			return null;
		}

		// Token: 0x0601C0DD RID: 114909 RVA: 0x00988E70 File Offset: 0x00987070
		protected virtual void ModifyXsltArgumentList(ArgumentClassWrapper argList)
		{
			if (!string.IsNullOrEmpty(this.XmlDefinition) || !string.IsNullOrEmpty(this.XmlDefinitionLink))
			{
				argList.AddParameter("XmlDefinition", string.Empty, this.ListViewXmlDom);
			}
			base.RegisterPageManager(argList.XslArguments);
			base.RegisterPageManager(argList.XmlArguments);
		}

		// Token: 0x17009240 RID: 37440
		// (get) Token: 0x0601C0DE RID: 114910 RVA: 0x00988EC8 File Offset: 0x009870C8
		internal virtual DataFormDdwRuntime RunTime
		{
			get
			{
				if (this._runtime == null)
				{
					this._runtime = new DataFormDdwRuntime();
					this._runtime.Wp = this;
					this._runtime.RecordFirstGenConnect = this.FireInitialRow;
				}
				else
				{
					this._runtime.InternalCounter = 0U;
					this._runtime.RangeExceeded = false;
				}
				return this._runtime;
			}
		}

		// Token: 0x0601C0DF RID: 114911 RVA: 0x00988F28 File Offset: 0x00987128
		protected internal ArgumentClassWrapper ResolveParameterValuesToXsl(ArgumentClassWrapper argList)
		{
			DataFormDdwRuntime runTime = this.RunTime;
			if (this.IsMondoCAMLWebPart())
			{
				if (!this.IsGhosted && this.SPList != null)
				{
					if (this.SPList.Forms[PAGETYPE.PAGE_NEWFORM] != null)
					{
						base.FormUrl["newform"] = this.SPList.Forms[PAGETYPE.PAGE_NEWFORM].Url;
					}
					if (this.SPList.Forms[PAGETYPE.PAGE_EDITFORM] != null)
					{
						base.FormUrl["editform"] = this.SPList.Forms[PAGETYPE.PAGE_EDITFORM].Url;
					}
					if (this.SPList.Forms[PAGETYPE.PAGE_DISPLAYFORM] != null)
					{
						base.FormUrl["displayform"] = this.SPList.Forms[PAGETYPE.PAGE_DISPLAYFORM].Url;
					}
				}
				base.ResolveMondoCAMLParamValues(argList.GetXmlArguments(), runTime);
			}
			argList.AddExtensionObject("http://schemas.microsoft.com/WebParts/v2/DataView/runtime", runTime);
			if (this.ParameterValues.Collection.Count == 0)
			{
				return argList;
			}
			if (this.ParameterValues.Collection["dvt_filterval"] != null && this.ParameterValues.GetAt("dvt_filterval") == "##dvt_all##")
			{
				this.ParameterValues.Collection.Remove("dvt_filterval");
				if (this.ParameterValues.Collection["dvt_filterfield"] != null)
				{
					this.ParameterValues.Collection.Remove("dvt_filterfield");
				}
			}
			if (this.ParameterValues.Collection["dvt_curselkey"] != null && this.ParameterValues.GetAt("dvt_curselkey") == "##init##" && !this.FireInitialRow)
			{
				this.ParameterValues.Set("dvt_curselkey", string.Empty);
			}
			foreach (object obj in this.ParameterValues.Collection)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				string text2 = (string)dictionaryEntry.Value;
				if (text2 != null)
				{
					argList.AddParameter(text, string.Empty, text2);
				}
			}
			if (argList.GetParameter("dvt_filterfields", string.Empty) == null)
			{
				argList.AddParameter("dvt_filterfields", string.Empty, this.FilterFields);
			}
			if (argList.GetParameter("dvt_partguid", string.Empty) == null && !string.IsNullOrEmpty(this.UniqueID))
			{
				argList.AddParameter("dvt_partguid", string.Empty, this.UniqueID);
			}
			return argList;
		}

		// Token: 0x17009241 RID: 37441
		// (get) Token: 0x0601C0E0 RID: 114912 RVA: 0x009891D8 File Offset: 0x009873D8
		internal string FilterFields
		{
			get
			{
				string text = string.Empty;
				if (this.FilterOperations.Count > 0)
				{
					text = ";";
					foreach (string text2 in this.FilterOperations.Keys)
					{
						text = text + text2 + ";";
					}
				}
				return text;
			}
		}

		// Token: 0x0601C0E1 RID: 114913 RVA: 0x00989254 File Offset: 0x00987454
		protected virtual void PostProcessCPBs()
		{
		}

		// Token: 0x0601C0E2 RID: 114914 RVA: 0x00989258 File Offset: 0x00987458
		private void ResolveParameterValuesToQueryCPBs()
		{
			if (this.ParameterValues.Collection["dvt_filterfield"] != null && this.ParameterValues.Collection["dvt_adhocmode"] != null && this.ParameterValues.GetAt("dvt_adhocmode") == "false()")
			{
				this.ResetPagingParams();
				this.ParameterValues.Collection.Remove("dvt_adhocmode");
			}
		}

		// Token: 0x0601C0E3 RID: 114915 RVA: 0x009892CA File Offset: 0x009874CA
		internal virtual void ResolveQueryStringsToParameterValues()
		{
		}

		// Token: 0x0601C0E4 RID: 114916 RVA: 0x009892CC File Offset: 0x009874CC
		private void OnPageLoadComplete(object sender, EventArgs e)
		{
			if (this._deferParamBinding)
			{
				this._deferParamBinding = false;
				this.InvalidateView();
			}
		}

		// Token: 0x0601C0E5 RID: 114917 RVA: 0x009892E4 File Offset: 0x009874E4
		internal void ResolveParameterBindingsToParameterValues(bool isDataSourceBinding = false)
		{
			if (this._bParameterBindingResolved || string.IsNullOrEmpty(this.ParameterBindings))
			{
				return;
			}
			this._bParameterBindingResolved = true;
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(DataFormWebPart.STARTPARAMBINDINGS + this.ParameterBindings + DataFormWebPart.ENDPARAMBINDINGS));
			try
			{
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.LocalName == "ParameterBinding")
					{
						string text = null;
						string text2 = null;
						string text3 = string.Empty;
						if (xmlTextReader.MoveToAttribute("Name"))
						{
							text = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("DefaultValue"))
						{
							text2 = xmlTextReader.Value;
						}
						else if (xmlTextReader.MoveToAttribute("Default"))
						{
							text2 = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("Location"))
						{
							text3 = xmlTextReader.Value;
						}
						string[] array = text3.Split(new char[] { ';' });
						foreach (string text4 in array)
						{
							if (isDataSourceBinding && string.Compare(text4, 0, "QueryString", 0, 11, StringComparison.Ordinal) != 0)
							{
								if (text != null && text2 != null && this.ParameterValues.Collection[text] == null)
								{
									this.ParameterValues.Set(text, text2);
								}
							}
							else if (string.Compare(text4, 0, "Postback", 0, 8, StringComparison.Ordinal) == 0)
							{
								string text5 = null;
								if (this._postbackParams != null)
								{
									text5 = this._postbackParams.GetAt(text);
								}
								if (text5 != null)
								{
									if (text == "dvt_filterval" && text5 == "##dvt_empty##")
									{
										text5 = string.Empty;
									}
									else if (text == "dvt_filterval")
									{
										text5 = this.P2PConnDecode(text5);
									}
									if ((text == "dvt_sorttype" || text == "dvt_groupsorttype") && text5 != "number")
									{
										text5 = "text";
									}
									if (text == "dvt_sortdir")
									{
										char[] array3 = new char[] { '\'' };
										text5 = text5.Trim(array3);
									}
									this.ParameterValues.Set(text, text5);
									break;
								}
							}
							else if (string.Compare(text4, 0, "Connection", 0, 8, StringComparison.Ordinal) != 0)
							{
								if (string.Compare(text4, 0, "Resource", 0, 8, StringComparison.Ordinal) == 0)
								{
									if (this.ParameterValues.Collection[text] == null)
									{
										string text6 = text4.Substring(9, text4.Length - 10);
										int num = text6.IndexOf(',');
										if (num < 0)
										{
											if (this.Page != null && !string.IsNullOrEmpty(this.Page.AppRelativeVirtualPath))
											{
												this.ParameterValues.Set(text, (string)HttpContext.GetLocalResourceObject(this.Page.AppRelativeVirtualPath, text6, null));
											}
										}
										else
										{
											string text7 = text6.Substring(0, num);
											string text8 = text6.Substring(num + 1);
											if (string.Compare(text7, "core", StringComparison.OrdinalIgnoreCase) == 0)
											{
												this.ParameterValues.Set(text, Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString("$Resources:" + text6, "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
											}
											else if (string.Compare(text7, "spscore", StringComparison.OrdinalIgnoreCase) == 0)
											{
												this.ParameterValues.Set(text, Microsoft.SharePoint.Utilities.SPUtility.GetLocalizedString("$Resources:" + text6, "spscore", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
											}
											else
											{
												string text9 = (string)HttpContext.GetGlobalResourceObject(text7, text8, CultureInfo.CurrentUICulture);
												int num2 = (string.IsNullOrEmpty(text9) ? 0 : text9.IndexOf("<ListProperty Select=\"Title\" HTMLEncode=\"TRUE\" />", StringComparison.Ordinal));
												if (num2 > 0 && this.SPList != null)
												{
													string text10 = text9.Substring(0, num2) + this.SPList.Title + text9.Substring(num2 + "<ListProperty Select=\"Title\" HTMLEncode=\"TRUE\" />".Length);
													text9 = text10;
												}
												this.ParameterValues.Set(text, text9);
											}
										}
									}
								}
								else if (string.Compare(text4, 0, "CAMLVariable", 0, 12, StringComparison.Ordinal) == 0)
								{
									if (text == "Today")
									{
										this.ParameterValues.Set(text, DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
										break;
									}
									if (text == "UserID" && base.Web != null)
									{
										if (SPUtilityInternal.IsUserAuthenticated)
										{
											this.ParameterValues.Set(text, (base.Web.CurrentUser == null) ? "" : base.Web.CurrentUser.Name);
											break;
										}
										break;
									}
								}
								else if (string.Compare(text4, 0, "WPVariable", 0, 10, StringComparison.Ordinal) == 0)
								{
									string text11 = text4.Substring(11, text4.Length - 12);
									string text12 = base.ReplaceTokens(text11);
									if (text12 != null && text12 != text11)
									{
										this.ParameterValues.Set(text, text12);
										break;
									}
								}
								else if (string.Compare(text4, 0, "QueryString", 0, 11, StringComparison.Ordinal) == 0)
								{
									string text13 = text4.Substring(12, text4.Length - 13);
									string text14 = null;
									if (!base.IsDesignTime)
									{
										if (this.Page != null)
										{
											text14 = SPRequestParameterUtility.GetValue<string>(this.Page.Request, text13);
										}
										else if (this.Context != null)
										{
											text14 = SPRequestParameterUtility.GetValue<string>(this.Context.Request, text13);
										}
									}
									if (text14 != null)
									{
										this.ParameterValues.Set(text, text14);
										break;
									}
								}
								else if (string.Compare(text4, 0, "Form", 0, 4, StringComparison.Ordinal) == 0)
								{
									string text15 = text4.Substring(5, text4.Length - 6);
									string text16 = ((this.Page == null) ? null : SPRequestParameterUtility.GetValue<string>(this.Page.Request, text15, SPRequestParameterSource.Form));
									if (text16 != null)
									{
										this.ParameterValues.Set(text, text16);
										break;
									}
								}
								else
								{
									if (string.Compare(text4, 0, "WPProperty", 0, 10, StringComparison.Ordinal) == 0)
									{
										try
										{
											string text17 = text4.Substring(11, text4.Length - 12);
											Type type = base.GetType();
											string text18 = type.InvokeMember(text17, BindingFlags.Instance | BindingFlags.Public | BindingFlags.GetProperty, null, this, null).ToString();
											string text19 = string.Format(CultureInfo.InvariantCulture, "Microsoft.SharePoint.Portal.WebControls.RSSAggregatorWebPart, Microsoft.SharePoint.Portal, Version={0}, Culture=neutral, PublicKeyToken={1}", new object[]
											{
												SPConstant.WSSCurrentStartBuildVersion.ToString(),
												"71e9bce111e9429c"
											});
											if (text18 != null && ((text17 == "FeedUrl" && type.AssemblyQualifiedName == text19) || Microsoft.SharePoint.Utilities.SPUtility.IsAllowedWPProperty(type.AssemblyQualifiedName, text17)))
											{
												this.ParameterValues.Set(text, text18);
												break;
											}
											ULS.SendTraceTag(8741659U, ULSCat.msoulscat_WSS_WebParts, ULSTraceLevel.Medium, "WPProperty has been blocked for security reason. blocked AssemblyQualifiedName is {0} | blocked property name is {1}", new object[] { type.AssemblyQualifiedName, text17 });
											goto IL_0866;
										}
										catch (Exception)
										{
											goto IL_0866;
										}
									}
									if (string.Compare(text4, 0, "Control", 0, 7, StringComparison.Ordinal) == 0)
									{
										int num3 = text4.IndexOf(',');
										string text20;
										string text21;
										if (num3 >= 0)
										{
											text20 = text4.Substring(8, num3 - 8);
											text21 = text4.Substring(num3 + 1, text4.Length - num3 - 2);
											text21 = text21.Trim();
										}
										else
										{
											text20 = text4.Substring(8, text4.Length - 9);
											text21 = "Text";
										}
										Control control = DataFormWebPart.FindControlInNamingContainerStack((base.Zone != null) ? base.Zone : this, text20);
										if (control == null)
										{
											SPWebPartManager webPartManager = base.WebPartManager;
											if (webPartManager != null)
											{
												foreach (object obj in webPartManager.WebParts)
												{
													WebPart webPart = (WebPart)obj;
													WikiContentWebpart wikiContentWebpart = webPart as WikiContentWebpart;
													if (wikiContentWebpart != null)
													{
														control = wikiContentWebpart.FindControl(text20);
														if (control != null)
														{
															break;
														}
													}
												}
											}
										}
										if (control != null)
										{
											if (this.Page != null && this.Page.IsPostBack && !this._onLoadFired)
											{
												this.Page.LoadComplete += this.OnPageLoadComplete;
												this._deferParamBinding = true;
											}
											else
											{
												Type type2 = control.GetType();
												PropertyInfo[] properties = type2.GetProperties();
												foreach (PropertyInfo propertyInfo in properties)
												{
													if (string.Equals(propertyInfo.Name, text21, StringComparison.InvariantCultureIgnoreCase) && propertyInfo.CanRead)
													{
														object value = propertyInfo.GetValue(control, null);
														if (value != null)
														{
															this.ParameterValues.Set(text, value.ToString());
															break;
														}
													}
												}
											}
										}
									}
								}
							}
							IL_0866:;
						}
						if (text != null && text2 != null && this.ParameterValues.Collection[text] == null)
						{
							this.ParameterValues.Set(text, text2);
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0601C0E6 RID: 114918 RVA: 0x00989BEC File Offset: 0x00987DEC
		[SPConnectionProvider("DataFormWebPartRowProviderConnectionPointDisplayName", "DFWP Row Provider ID", typeof(DataFormProviderConnectionPoint), AllowsMultipleConnections = true)]
		public IWebPartRow GetProviderInterface()
		{
			this._rowProviderConnectedCount++;
			this.EnsureNecessaryFields();
			return this;
		}

		// Token: 0x0601C0E7 RID: 114919 RVA: 0x00989C03 File Offset: 0x00987E03
		internal virtual void EnsureNecessaryFields()
		{
		}

		// Token: 0x0601C0E8 RID: 114920 RVA: 0x00989C05 File Offset: 0x00987E05
		public virtual bool ShouldProvideRows()
		{
			return true;
		}

		// Token: 0x17009242 RID: 37442
		// (get) Token: 0x0601C0E9 RID: 114921 RVA: 0x00989C08 File Offset: 0x00987E08
		PropertyDescriptorCollection IWebPartRow.Schema
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.Schema;
			}
		}

		// Token: 0x0601C0EA RID: 114922 RVA: 0x00989C10 File Offset: 0x00987E10
		internal PropertyDescriptorCollection GetSchema(DataRowView view)
		{
			PropertyDescriptorCollection propertyDescriptorCollection = null;
			try
			{
				propertyDescriptorCollection = TypeDescriptor.GetProperties(view);
			}
			catch (Exception)
			{
				return new PropertyDescriptorCollection(null);
			}
			PropertyDescriptorCollection propertyDescriptorCollection2 = new PropertyDescriptorCollection(null);
			foreach (object obj in propertyDescriptorCollection)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				DataFormFieldInfo dataFormFieldInfo = (DataFormFieldInfo)this.XPathToFieldInfoMapFromDataFields[propertyDescriptor.Name];
				if (dataFormFieldInfo != null)
				{
					string fieldDisplayName = dataFormFieldInfo.FieldDisplayName;
					if (!string.IsNullOrEmpty(fieldDisplayName))
					{
						propertyDescriptorCollection2.Add(new SPPropertyDescriptor(propertyDescriptor, fieldDisplayName, dataFormFieldInfo.IsFieldLookup));
					}
				}
			}
			return propertyDescriptorCollection2;
		}

		// Token: 0x17009243 RID: 37443
		// (get) Token: 0x0601C0EB RID: 114923 RVA: 0x00989CD4 File Offset: 0x00987ED4
		protected PropertyDescriptorCollection Schema
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				if (this._rowSchema == null)
				{
					this._rowSchema = this.GetSchema((DataRowView)this.RowData);
				}
				return this._rowSchema;
			}
		}

		// Token: 0x17009244 RID: 37444
		// (get) Token: 0x0601C0EC RID: 114924 RVA: 0x00989CFC File Offset: 0x00987EFC
		private object RowData
		{
			get
			{
				if (this._rowData != null && this._rowData.DefaultView.Count > 0 && this._rowData.DefaultView[0] != null)
				{
					return this._rowData.DefaultView[0];
				}
				if (!this._viewClicked && this.ViewState["PreviousNameValuesFromClick"] != null)
				{
					string text = (string)this.ViewState["PreviousNameValuesFromClick"];
					if (text.Length > 0)
					{
						this._nameValuesFromClick.Clear();
						this.RecordNameValuesFromClick(text);
					}
				}
				return this.ConnectionProviderDataTable.DefaultView[0];
			}
		}

		// Token: 0x17009245 RID: 37445
		// (get) Token: 0x0601C0ED RID: 114925 RVA: 0x00989DA8 File Offset: 0x00987FA8
		internal virtual DataTable ConnectionProviderDataTable
		{
			get
			{
				if (this._rowData != null)
				{
					return this._rowData;
				}
				this._rowData = new DataTable();
				this._rowData.Locale = CultureInfo.InvariantCulture;
				IDictionaryEnumerator enumerator = this.XPathToFieldInfoMapFromDataFields.GetEnumerator();
				while (enumerator.MoveNext())
				{
					this._rowData.Columns.Add(new DataColumn((string)enumerator.Key, typeof(string)));
				}
				DataRow dataRow = this._rowData.NewRow();
				enumerator.Reset();
				while (enumerator.MoveNext())
				{
					dataRow[(string)enumerator.Key] = this._nameValuesFromClick[(string)enumerator.Key];
				}
				this._rowData.Rows.Add(dataRow);
				return this._rowData;
			}
		}

		// Token: 0x0601C0EE RID: 114926 RVA: 0x00989E79 File Offset: 0x00988079
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IWebPartRow.GetRowData(RowCallback callback)
		{
			this.GetRowData(callback);
		}

		// Token: 0x0601C0EF RID: 114927 RVA: 0x00989E84 File Offset: 0x00988084
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected void GetRowData(RowCallback callback)
		{
			if (!base.ChildControlsCreated && string.IsNullOrEmpty(this._partContent) && this._rowProviderConnectedCount > 0 && !this._viewClicked && (this.FireInitialRow || this is BaseXsltListWebPart))
			{
				this.DeferredRowDelegates += callback;
				this._rowNotReady = true;
				return;
			}
			if (!this._viewClicked && this.IsCrossPageConnectionAboutToBeFired())
			{
				return;
			}
			callback(this.RowData);
		}

		// Token: 0x0601C0F0 RID: 114928 RVA: 0x00989EF3 File Offset: 0x009880F3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		bool IConnectionData.GetRequiresData()
		{
			return this._rowNotReady;
		}

		// Token: 0x0601C0F1 RID: 114929 RVA: 0x00989EFB File Offset: 0x009880FB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void IConnectionData.GetData()
		{
			if (this.AreAllConsumerInterfacesFulfilled() && this.DeferredRowDelegates != null)
			{
				this.EnsureChildControls();
			}
		}

		// Token: 0x0601C0F2 RID: 114930 RVA: 0x00989F14 File Offset: 0x00988114
		protected bool IsCrossPageConnectionAboutToBeFired()
		{
			IDictionaryEnumerator enumerator = this._receivedConsumers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SPWebPartConnection spwebPartConnectionByID = this.GetSPWebPartConnectionByID((string)enumerator.Key);
				if (spwebPartConnectionByID != null && spwebPartConnectionByID.IsCrossPage)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0601C0F3 RID: 114931 RVA: 0x00989F58 File Offset: 0x00988158
		protected void DisableCrossPageConnectionAboutToBeFired()
		{
			IDictionaryEnumerator enumerator = this._receivedConsumers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				SPWebPartConnection spwebPartConnectionByID = this.GetSPWebPartConnectionByID((string)enumerator.Key);
				if (spwebPartConnectionByID != null && spwebPartConnectionByID.IsCrossPage)
				{
					spwebPartConnectionByID.IsEnabled = false;
				}
			}
		}

		// Token: 0x0601C0F4 RID: 114932 RVA: 0x00989FA0 File Offset: 0x009881A0
		protected SPWebPartConnection GetSPWebPartConnectionByID(string connectionID)
		{
			SPWebPartManager webPartManager = base.WebPartManager;
			if (webPartManager == null || string.IsNullOrEmpty(connectionID))
			{
				return null;
			}
			for (int i = 0; i < webPartManager.SPWebPartConnections.Count; i++)
			{
				SPWebPartConnection spwebPartConnection = webPartManager.SPWebPartConnections[i];
				if (spwebPartConnection.ConsumerID.Equals(connectionID) && (spwebPartConnection.ConsumerID.Equals(this.ID) || spwebPartConnection.ProviderID.Equals(this.ID)))
				{
					return spwebPartConnection;
				}
			}
			return null;
		}

		// Token: 0x0601C0F5 RID: 114933 RVA: 0x0098A01B File Offset: 0x0098821B
		[SPConnectionConsumer("DataFormWebPartParamConsumerConnectionPointDisplayName", "DFWP Parameter Consumer ID", typeof(DataFormConsumerConnectionPoint), AllowsMultipleConnections = true)]
		public void SetConnectedParametersProvider(IWebPartParameters provider)
		{
			this._connectedParametersProviders.Add(provider);
			if (provider != null)
			{
				provider.SetConsumerSchema(this.ParametersPropertyDescriptorCollection);
				provider.GetParametersData(new ParametersCallback(this.GetParametersData));
			}
		}

		// Token: 0x0601C0F6 RID: 114934 RVA: 0x0098A04A File Offset: 0x0098824A
		public virtual bool ShouldConsumeParameters()
		{
			return true;
		}

		// Token: 0x0601C0F7 RID: 114935 RVA: 0x0098A04D File Offset: 0x0098824D
		public void GetParametersData(IDictionary parametersData)
		{
			this._receivedParametersData.Add(parametersData);
			if (this.AreAllConsumerInterfacesFulfilled())
			{
				this.ApplyReceivedConsumerData();
			}
		}

		// Token: 0x17009246 RID: 37446
		// (get) Token: 0x0601C0F8 RID: 114936 RVA: 0x0098A06C File Offset: 0x0098826C
		protected PropertyDescriptorCollection ParametersPropertyDescriptorCollection
		{
			get
			{
				if (this._parametersSchema != null)
				{
					return this._parametersSchema;
				}
				ArrayList paramBindingsForP2PDesignTime = this.GetParamBindingsForP2PDesignTime();
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				if (paramBindingsForP2PDesignTime != null && paramBindingsForP2PDesignTime.Count > 0)
				{
					for (int i = 0; i < paramBindingsForP2PDesignTime.Count; i++)
					{
						DataColumn dataColumn = new DataColumn();
						dataColumn.ColumnName = (string)paramBindingsForP2PDesignTime[i];
						try
						{
							dataTable.Columns.Add(dataColumn);
						}
						catch (DuplicateNameException)
						{
						}
					}
				}
				DataRow dataRow = dataTable.NewRow();
				dataTable.Rows.Add(dataRow);
				try
				{
					this._parametersSchema = TypeDescriptor.GetProperties(dataTable.DefaultView[0]);
				}
				catch (Exception)
				{
					this._parametersSchema = new PropertyDescriptorCollection(null);
				}
				return this._parametersSchema;
			}
		}

		// Token: 0x0601C0F9 RID: 114937 RVA: 0x0098A148 File Offset: 0x00988348
		protected void ApplyReceivedParametersData()
		{
			foreach (IDictionary dictionary in this._receivedParametersData)
			{
				if (dictionary != null)
				{
					foreach (object obj in dictionary.Keys)
					{
						string text = (string)obj;
						if (dictionary[text] != null)
						{
							string text2 = dictionary[text].ToString();
							if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
							{
								this.ParameterValues.Set(text, text2);
								if (string.Compare(text, "ListItemId", StringComparison.OrdinalIgnoreCase) == 0)
								{
									SPDataSource spdataSource = this.DataSource as SPDataSource;
									if (spdataSource != null)
									{
										spdataSource.ResetListItemID();
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0601C0FA RID: 114938 RVA: 0x0098A240 File Offset: 0x00988440
		[SPConnectionConsumer("DataFormWebPartFilterConsumerConnectionPointDisplayName", "DFWP Filter Consumer ID", typeof(DataFormConsumerConnectionPoint), AllowsMultipleConnections = true)]
		public void SetConnectedFilterProvider(IWebPartParameters provider)
		{
			this._connectedFilterProviders.Add(provider);
			if (provider != null)
			{
				provider.SetConsumerSchema(this.FilterPropertyDescriptorCollection);
				provider.GetParametersData(new ParametersCallback(this.GetFilterData));
			}
		}

		// Token: 0x0601C0FB RID: 114939 RVA: 0x0098A26F File Offset: 0x0098846F
		public void GetFilterData(IDictionary parametersData)
		{
			this._receivedFilterData.Add(parametersData);
			if (this.AreAllConsumerInterfacesFulfilled())
			{
				this.ApplyReceivedConsumerData();
			}
		}

		// Token: 0x0601C0FC RID: 114940 RVA: 0x0098A28B File Offset: 0x0098848B
		protected void ApplyReceivedConsumerData()
		{
			this.ApplyReceivedParametersData();
			this.ApplyReceivedFilterData();
			this.ForceTransformRerun();
			if (this._deferredXSLTBecauseOfConnections)
			{
				this.EnsureChildControls();
			}
		}

		// Token: 0x0601C0FD RID: 114941 RVA: 0x0098A2AD File Offset: 0x009884AD
		protected bool AreAllConsumerInterfacesFulfilled()
		{
			return this._connectedParametersProviders.Count == this._receivedParametersData.Count && this._connectedFilterProviders.Count == this._receivedFilterData.Count;
		}

		// Token: 0x17009247 RID: 37447
		// (get) Token: 0x0601C0FE RID: 114942 RVA: 0x0098A2E4 File Offset: 0x009884E4
		protected PropertyDescriptorCollection FilterPropertyDescriptorCollection
		{
			get
			{
				if (this._filterSchema != null)
				{
					return this._filterSchema;
				}
				Hashtable xpathToFieldInfoMapFromDataFields = this.XPathToFieldInfoMapFromDataFields;
				PropertyDescriptorCollection propertyDescriptorCollection = null;
				DataTable dataTable = new DataTable();
				dataTable.Locale = CultureInfo.InvariantCulture;
				if (this.SPList != null)
				{
					SPFieldCollection fields = this.SPList.Fields;
					foreach (object obj in fields)
					{
						SPField spfield = (SPField)obj;
						SPFieldLookup spfieldLookup = spfield as SPFieldLookup;
						if (spfieldLookup != null && Microsoft.SharePoint.Utilities.SPUtility.DoesFieldSupportIsRelationship(spfieldLookup) && !xpathToFieldInfoMapFromDataFields.ContainsKey(spfieldLookup.InternalName))
						{
							xpathToFieldInfoMapFromDataFields.Add(spfieldLookup.InternalName, new DataFormFieldInfo(spfieldLookup.Title, true));
						}
					}
				}
				if (xpathToFieldInfoMapFromDataFields != null && xpathToFieldInfoMapFromDataFields.Count > 0)
				{
					IDictionaryEnumerator enumerator2 = xpathToFieldInfoMapFromDataFields.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						if (base.IsDesignTime && this.DataSource is SPDataSource)
						{
							try
							{
								string text = (string)enumerator2.Key;
								if (text.Length > 0 && text[0] == '@')
								{
									text = text.Substring(1);
								}
								SPField spfield2 = ((this.SPList != null) ? this.SPList.Fields.GetFieldByInternalName(text) : null);
								if (spfield2 != null && (spfield2.Type == SPFieldType.Note || spfield2.Type == SPFieldType.MultiChoice || spfield2.Type == SPFieldType.GridChoice))
								{
									continue;
								}
							}
							catch (Exception)
							{
								continue;
							}
						}
						dataTable.Columns.Add(new DataColumn((string)enumerator2.Key, typeof(string)));
					}
				}
				dataTable.Rows.Add(dataTable.NewRow());
				try
				{
					propertyDescriptorCollection = TypeDescriptor.GetProperties(dataTable.DefaultView[0]);
				}
				catch (Exception)
				{
					return new PropertyDescriptorCollection(null);
				}
				this._filterSchema = new PropertyDescriptorCollection(null);
				foreach (object obj2 in propertyDescriptorCollection)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj2;
					DataFormFieldInfo dataFormFieldInfo = (DataFormFieldInfo)this.XPathToFieldInfoMapFromDataFields[propertyDescriptor.Name];
					if (dataFormFieldInfo == null)
					{
						this._filterSchema.Add(propertyDescriptor);
					}
					else
					{
						string fieldDisplayName = dataFormFieldInfo.FieldDisplayName;
						if (string.IsNullOrEmpty(fieldDisplayName))
						{
							this._filterSchema.Add(propertyDescriptor);
						}
						else
						{
							this._filterSchema.Add(new SPPropertyDescriptor(propertyDescriptor, fieldDisplayName, dataFormFieldInfo.IsFieldLookup));
						}
					}
				}
				return this._filterSchema;
			}
		}

		// Token: 0x0601C0FF RID: 114943 RVA: 0x0098A5AC File Offset: 0x009887AC
		protected void ApplyReceivedFilterData()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (IDictionary dictionary2 in this._receivedFilterData)
			{
				if (dictionary2 != null)
				{
					foreach (object obj in dictionary2.Keys)
					{
						string text = (string)obj;
						if (dictionary2[text] != null)
						{
							string text2 = text;
							string text3 = dictionary2[text2].ToString();
							if (this.SPList != null && !string.IsNullOrEmpty(text2) && text2[0] == '@')
							{
								text2 = text2.Substring(1);
							}
							if (!string.IsNullOrEmpty(text) && text3 != null)
							{
								if (!this.FilterOperations.ContainsKey(text))
								{
									this.FilterOperations[text] = new FilterOperation();
								}
								this.FilterOperations[text].IsFromQueryString = true;
								this.FilterOperations[text].IsFromConnection = true;
								SPConnectionParametersDictionary spconnectionParametersDictionary = dictionary2 as SPConnectionParametersDictionary;
								if (spconnectionParametersDictionary != null && spconnectionParametersDictionary.ValueAttributes.Contains(text) && ((SPConnectionValueInformation)spconnectionParametersDictionary.ValueAttributes[text]).IsValueLookupId)
								{
									this.FilterOperations[text].IsFieldLookupId = true;
								}
								this.FilterOperations[text].FilterValue = text3;
								if (!this.SavedFilterOperations.ContainsKey(text))
								{
									this.SavedFilterOperations[text] = this.FilterOperations[text];
								}
								dictionary.Add(text2, text3);
							}
						}
					}
				}
			}
			bool flag = false;
			if (dictionary.Count != this.ConnectionFilters.Count)
			{
				flag = true;
			}
			else
			{
				IDictionaryEnumerator dictionaryEnumerator = dictionary.GetEnumerator();
				while (dictionaryEnumerator.MoveNext())
				{
					if (!this.ConnectionFilters.ContainsKey((string)dictionaryEnumerator.Key) || !string.Equals(this.ConnectionFilters[(string)dictionaryEnumerator.Key], (string)dictionaryEnumerator.Value, StringComparison.Ordinal))
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				this.ResetPagingParams();
				this.ConnectionFilters.Clear();
				IDictionaryEnumerator dictionaryEnumerator2 = dictionary.GetEnumerator();
				while (dictionaryEnumerator2.MoveNext())
				{
					this.ConnectionFilters.Add((string)dictionaryEnumerator2.Key, (string)dictionaryEnumerator2.Value);
				}
			}
		}

		// Token: 0x0601C100 RID: 114944 RVA: 0x0098A858 File Offset: 0x00988A58
		private ArrayList GetParamBindingsForP2PDesignTime()
		{
			if (string.IsNullOrEmpty(this.ParameterBindings))
			{
				return null;
			}
			XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(DataFormWebPart.STARTPARAMBINDINGS + this.ParameterBindings + DataFormWebPart.ENDPARAMBINDINGS));
			ArrayList arrayList = new ArrayList();
			try
			{
				while (xmlTextReader.Read())
				{
					if (xmlTextReader.LocalName == "ParameterBinding")
					{
						string text = null;
						string text2 = null;
						if (xmlTextReader.MoveToAttribute("Name"))
						{
							text = xmlTextReader.Value;
						}
						if (xmlTextReader.MoveToAttribute("Location"))
						{
							text2 = xmlTextReader.Value;
						}
						if (text != null && text.Length > 0 && !text.StartsWith("dvt_") && (text2 == null || (text2.IndexOf("CAMLVariable") == -1 && text2.IndexOf("Resource(") == -1 && text2.IndexOf("WPProperty[") == -1)))
						{
							arrayList.Add(text);
						}
					}
				}
			}
			catch (Exception)
			{
			}
			return arrayList;
		}

		// Token: 0x0601C101 RID: 114945 RVA: 0x0098A94C File Offset: 0x00988B4C
		internal override void RecordNameValuesFromClick(string nameValuesString)
		{
			string[] array = nameValuesString.Split(new char[] { '#' });
			if (array.Length == 0)
			{
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				int num = array[i].IndexOf('=');
				if (num == -1)
				{
					return;
				}
				string text = array[i].Substring(0, num);
				string text2 = array[i].Substring(num + 1);
				text2 = this.P2PConnDecode(text2);
				text2 = text2.Trim();
				if (text.Length > 0 && this._nameValuesFromClick[text] == null)
				{
					this._nameValuesFromClick[text] = text2;
				}
			}
			this._rowData = null;
		}

		// Token: 0x0601C102 RID: 114946 RVA: 0x0098A9EC File Offset: 0x00988BEC
		private void RemoveUnneededProviderConnections(string connectionIds)
		{
			string[] array = connectionIds.Split(new char[] { '#' });
			if (array.Length == 0 || this.Page == null)
			{
				return;
			}
			SPWebPartManager webPartManager = base.WebPartManager;
			if (webPartManager == null)
			{
				return;
			}
			for (int i = 0; i < webPartManager.SPWebPartConnections.Count; i++)
			{
				SPWebPartConnection spwebPartConnection = webPartManager.SPWebPartConnections[i];
				if (spwebPartConnection.Provider == this && spwebPartConnection.Consumer != null)
				{
					bool flag = false;
					for (int j = 0; j < array.Length; j++)
					{
						if (array[j].Length > 0 && spwebPartConnection.ConsumerID.Equals(array[j]))
						{
							flag = true;
							break;
						}
					}
					spwebPartConnection.IsEnabled = flag;
				}
			}
		}

		// Token: 0x0601C103 RID: 114947 RVA: 0x0098AA9C File Offset: 0x00988C9C
		protected override void InvalidateConnecteeViewState(Hashtable mapAlreadySeen)
		{
			if (mapAlreadySeen != null && mapAlreadySeen.ContainsKey(this.ID))
			{
				return;
			}
			this.ViewState["PreviousConnectionNameFromClick"] = null;
			this.ViewState["PreviousNameValuesFromClick"] = null;
			if (mapAlreadySeen == null)
			{
				mapAlreadySeen = new Hashtable();
			}
			mapAlreadySeen.Add(this.ID, null);
			SPWebPartManager webPartManager = base.WebPartManager;
			if (webPartManager == null)
			{
				return;
			}
			for (int i = 0; i < webPartManager.SPWebPartConnections.Count; i++)
			{
				SPWebPartConnection spwebPartConnection = webPartManager.SPWebPartConnections[i];
				if (spwebPartConnection.Provider == this && spwebPartConnection.Consumer != null && !spwebPartConnection.IsCrossPage)
				{
					DataFormWebPart dataFormWebPart = webPartManager.FindWebPartByEitherID(spwebPartConnection.ConsumerID) as DataFormWebPart;
					if (dataFormWebPart != null)
					{
						dataFormWebPart.InvalidateConnecteeViewState(mapAlreadySeen);
						dataFormWebPart.ResetPagingParams();
					}
				}
			}
		}

		// Token: 0x17009248 RID: 37448
		// (get) Token: 0x0601C104 RID: 114948 RVA: 0x0098AB60 File Offset: 0x00988D60
		internal virtual Hashtable XPathToFieldInfoMapFromDataFields
		{
			get
			{
				if (this._fieldNameXPaths.Count > 0)
				{
					return this._fieldNameXPaths;
				}
				string[] array = this.DataFields.Trim().Split(new char[] { ';' });
				if (array.Length > 0)
				{
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split(new char[] { ',' });
						if (array2.Length != 0 && array2.Length <= 2 && array2[0].Length != 0)
						{
							if (array2.Length == 1)
							{
								this._fieldNameXPaths[array2[0]] = new DataFormFieldInfo(array2[0]);
							}
							else if (array2[1].Length != 0)
							{
								array2[1] = array2[1].Replace("%3B", ";");
								array2[1] = array2[1].Replace("%2C", ",");
								this._fieldNameXPaths[array2[0]] = new DataFormFieldInfo(array2[1]);
							}
						}
					}
				}
				return this._fieldNameXPaths;
			}
		}

		// Token: 0x0601C105 RID: 114949 RVA: 0x0098AC5C File Offset: 0x00988E5C
		private bool GetNodeRowsVariable(out XmlDocument domXsl, out XmlNode nodeRowsVariable)
		{
			domXsl = new XmlDocument();
			nodeRowsVariable = null;
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(this.XslText)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				domXsl.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(domXsl.NameTable);
			xmlNamespaceManager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
			XmlElement documentElement = domXsl.DocumentElement;
			XmlNode xmlNode = documentElement.SelectSingleNode("xsl:template[@match='/']//xsl:call-template", xmlNamespaceManager);
			if (xmlNode == null || xmlNode.Attributes["name"] == null)
			{
				return false;
			}
			string value = xmlNode.Attributes["name"].Value;
			if (value.Length == 0)
			{
				return false;
			}
			string text = "xsl:template[@name='{0}']//xsl:variable[@name='Rows']";
			text = string.Format(CultureInfo.InvariantCulture, text, new object[] { value });
			nodeRowsVariable = documentElement.SelectSingleNode(text, xmlNamespaceManager);
			return nodeRowsVariable != null && nodeRowsVariable.Attributes["select"] != null;
		}

		// Token: 0x0601C106 RID: 114950 RVA: 0x0098AD64 File Offset: 0x00988F64
		private bool ApplyFiltersToXSL(Dictionary<string, FilterOperation> filterOps)
		{
			XmlDocument xmlDocument;
			XmlNode xmlNode;
			if (!this.GetNodeRowsVariable(out xmlDocument, out xmlNode))
			{
				return false;
			}
			if (xmlNode == null || xmlNode.Attributes["select"] == null)
			{
				return false;
			}
			string text = xmlNode.Attributes["select"].Value;
			if (text.Length == 0 || filterOps.Count == 0)
			{
				return false;
			}
			foreach (string text2 in filterOps.Keys)
			{
				string text3 = "[{0} = '{1}']";
				string text4 = text2;
				if (string.IsNullOrEmpty(text4) || !filterOps.ContainsKey(text2))
				{
					throw new Exception();
				}
				FilterOperation filterOperation = filterOps[text2];
				string text5 = filterOperation.FilterValue;
				if (text5.IndexOf('\'') != -1)
				{
					text3 = "[{0} = {1}]";
					text5 = text5.Replace("'", "&#8242;");
					text5 = string.Format(CultureInfo.InvariantCulture, "translate('{0}', '{1}', ${2})", new object[] { text5, "&#8242;", "dvt_apos" });
				}
				text3 = string.Format(CultureInfo.InvariantCulture, text3, new object[] { text4, text5 });
				text += text3;
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("select");
				xmlAttribute.Value = text;
				xmlNode.Attributes.SetNamedItem(xmlAttribute);
			}
			this._cachedXSL = xmlDocument.OuterXml;
			this._customizedXsl = null;
			return true;
		}

		// Token: 0x0601C107 RID: 114951 RVA: 0x0098AEF8 File Offset: 0x009890F8
		internal static string EscapeEncode(string szData)
		{
			return DataFormWebPart.EscapeEncode(szData, true);
		}

		// Token: 0x0601C108 RID: 114952 RVA: 0x0098AF04 File Offset: 0x00989104
		internal static string EscapeEncode(string szData, bool expanded)
		{
			StringBuilder stringBuilder = new StringBuilder(szData);
			stringBuilder.Replace("&#39;", "&27");
			stringBuilder.Replace("&#59;", "&3B");
			stringBuilder.Replace("&#42;", "&2A");
			stringBuilder.Replace("&#35;", "&23");
			stringBuilder.Replace("&#92;", "&5C");
			stringBuilder.Replace("&#38;", "&26");
			stringBuilder.Replace("&lt;", "&3C");
			stringBuilder.Replace("&gt;", "&3E");
			stringBuilder.Replace("&quot;", "&22");
			if (expanded)
			{
				stringBuilder.Replace("\\", "&5c");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601C109 RID: 114953 RVA: 0x0098AFCC File Offset: 0x009891CC
		internal static string EscapeEncodeDisplayName(string szData)
		{
			StringBuilder stringBuilder = new StringBuilder(szData);
			stringBuilder.Replace("&#39;", "'");
			stringBuilder.Replace("&#59;", ";");
			stringBuilder.Replace("&#42;", "*");
			stringBuilder.Replace("&#35;", "#");
			stringBuilder.Replace("&#92;", "\\");
			stringBuilder.Replace("&#38;", "&");
			stringBuilder.Replace("&lt;", "<");
			stringBuilder.Replace("&gt;", ">");
			stringBuilder.Replace("&quot;", "\"");
			stringBuilder.Replace("&amp;", "&");
			return stringBuilder.ToString();
		}

		// Token: 0x0601C10A RID: 114954 RVA: 0x0098B090 File Offset: 0x00989290
		private void RevertFromEarlyFilters()
		{
			if (this.DscText == null)
			{
				return;
			}
			if (this.DataSource is SPDataSource)
			{
				SPDataSource spdataSource = this.DataSource as SPDataSource;
				spdataSource.SelectCommand = this.DscText;
			}
			else if (this.DataSource is SqlDataSource)
			{
				SqlDataSource sqlDataSource = this.DataSource as SqlDataSource;
				sqlDataSource.SelectCommand = this.DscText;
				if (this.SqlSelectParameters != null)
				{
					sqlDataSource.SelectParameters.Clear();
					foreach (object obj in this.SqlSelectParameters)
					{
						Parameter parameter = (Parameter)obj;
						sqlDataSource.SelectParameters.Add(parameter);
					}
					this.SqlSelectParameters = null;
				}
			}
			else
			{
				this._cachedXSL = this.DscText;
				this._customizedXsl = null;
			}
			this.DscText = null;
		}

		// Token: 0x0601C10B RID: 114955 RVA: 0x0098B180 File Offset: 0x00989380
		private void ApplyDistinctFilterForCallback(string fieldName)
		{
			try
			{
				if (this.DataSource is SqlDataSource)
				{
					SqlDataSource sqlDataSource = this.DataSource as SqlDataSource;
					XmlDocument xmlDocument = null;
					if (SqlMethods.SqlQueryToXml(sqlDataSource.SelectCommand, out xmlDocument))
					{
						if (SqlMethods.SetDistinct(xmlDocument, fieldName))
						{
							string text;
							if (SqlMethods.XmlToSqlQuery(xmlDocument, out text))
							{
								sqlDataSource.SelectCommand = text;
							}
						}
					}
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0601C10C RID: 114956 RVA: 0x0098B1EC File Offset: 0x009893EC
		internal virtual void ApplyPagingParams()
		{
			try
			{
				this.pageParam = null;
				if (this.DataSource is SPDataSource)
				{
					ParameterCollection parameterCollection = null;
					SPDataSource spdataSource = this.DataSource as SPDataSource;
					if (spdataSource != null)
					{
						parameterCollection = spdataSource.SelectParameters;
					}
					foreach (object obj in parameterCollection)
					{
						Parameter parameter = (Parameter)obj;
						if (parameter.Name.ToLower(Thread.CurrentThread.CurrentCulture) == "startrowindex")
						{
							if (this.ParameterValues.Collection[DataFormWebPart.DVT_FIRSTROW] != null)
							{
								parameter.DefaultValue = (string)this.ParameterValues.Collection[DataFormWebPart.DVT_FIRSTROW];
							}
							else
							{
								parameter.DefaultValue = "0";
							}
						}
						else if (parameter.Name.ToLower(Thread.CurrentThread.CurrentCulture) == "nextpagedata")
						{
							this.pageParam = parameter;
							string text = (string)this.ParameterValues.Collection[DataFormWebPart.DVT_STARTPOSITION];
							string text2 = (string)this.ParameterValues.Collection[DataFormWebPart.DVT_FIRSTROW];
							if (string.IsNullOrEmpty(text))
							{
								this.pageParam.DefaultValue = "1";
							}
							else
							{
								this.pageParam.DefaultValue = string.Format(CultureInfo.InvariantCulture, "{0}&PageFirstRow={1}", new object[] { text, text2 });
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x17009249 RID: 37449
		// (get) Token: 0x0601C10D RID: 114957 RVA: 0x0098B3B8 File Offset: 0x009895B8
		// (set) Token: 0x0601C10E RID: 114958 RVA: 0x0098B41B File Offset: 0x0098961B
		internal string RootFolder
		{
			get
			{
				if (this._rootFolder == null)
				{
					if (this._rootFolder == null && !string.IsNullOrEmpty(this.ParameterValues.GetAt("RootFolder")))
					{
						this._rootFolder = this.ParameterValues.GetAt("RootFolder");
					}
					if (this._rootFolder == null)
					{
						this._rootFolder = string.Empty;
					}
				}
				return this._rootFolder;
			}
			set
			{
				this._rootFolder = value;
			}
		}

		// Token: 0x1700924A RID: 37450
		// (get) Token: 0x0601C10F RID: 114959 RVA: 0x0098B424 File Offset: 0x00989624
		internal SPResourcePath RootFolderPath
		{
			get
			{
				if (SPKillSwitch.IsActivated(DataFormWebPart.s_guidUseSPResourcePath, "09/08/2016", "DataFormWebPart.UseSPResourcePath"))
				{
					return SPResourcePath.FromNonCanonicalUrl(this.RootFolder);
				}
				return SPResourcePath.FromDecodedUrlUnsafe(this.RootFolder, false);
			}
		}

		// Token: 0x0601C110 RID: 114960 RVA: 0x0098B454 File Offset: 0x00989654
		private void AddFilterLinkParam(StringBuilder sb, string paramName)
		{
			if (!string.IsNullOrEmpty(this.ParameterValues.GetAt(paramName)))
			{
				sb.Append(paramName);
				sb.Append('=');
				sb.Append(SPEncode.UrlEncode(this.ParameterValues.GetAt(paramName)));
				sb.Append('&');
			}
		}

		// Token: 0x1700924B RID: 37451
		// (get) Token: 0x0601C112 RID: 114962 RVA: 0x0098B4AF File Offset: 0x009896AF
		// (set) Token: 0x0601C111 RID: 114961 RVA: 0x0098B4A6 File Offset: 0x009896A6
		internal uint GroupLimit { get; set; }

		// Token: 0x0601C113 RID: 114963 RVA: 0x0098B4B8 File Offset: 0x009896B8
		internal void PostQueryPagingProcess()
		{
			if (this.pageParam != null)
			{
				bool flag = this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.PictureLibrary && base.Web.UIVersion < 15;
				int? num = null;
				if (this.SPList != null && this.SPList.BaseTemplate == SPListTemplateType.Comments && base.Web.UIVersion < 15 && SPRequestParameterUtility.IsNotNull(this.Context.Request))
				{
					num = SPRequestParameterUtility.TryGetValue<int?>(this.Context.Request, "ID", SPRequestParameterSource.QueryStringValues);
				}
				if (!string.IsNullOrEmpty(this.pageParam.DefaultValue))
				{
					string text = this.pageParam.DefaultValue;
					if (flag)
					{
						text = SPEncode.UrlEncode(text);
					}
					else if (num != null)
					{
						text = text + "&ID=" + SPHttpUtility.UrlKeyValueEncode(num.Value);
					}
					this.ParameterValues.Set(DataFormWebPart.DVT_NEXTPAGEDATA, text);
				}
				else
				{
					this.ParameterValues.Collection.Remove(DataFormWebPart.DVT_NEXTPAGEDATA);
				}
				if (this.prevPageParam != null && !string.IsNullOrEmpty(this.prevPageParam.DefaultValue))
				{
					string text2 = this.prevPageParam.DefaultValue;
					uint num2 = 0U;
					if (this.GroupLimit > 0U && this.view != null && !this.view.IsGroupRender)
					{
						num2 = this.GroupLimit;
					}
					else if (this.view != null)
					{
						num2 = this.view.RowLimit;
					}
					if (SPRequestParameterUtility.IsNotNull(this.Context.Request))
					{
						int? num3 = SPRequestParameterUtility.TryGetValue<int?>(this.Context.Request, "PageFirstRow", SPRequestParameterSource.QueryStringValues);
						if (this.view != null && num3 != null && (long)num3.Value <= (long)((ulong)(num2 + 1U)))
						{
							string[] array = text2.Split(new char[] { '&' });
							for (int i = 0; i < array.Length; i++)
							{
								if (array[i].StartsWith("pagedprev=", StringComparison.OrdinalIgnoreCase) || array[i].StartsWith("paged=", StringComparison.OrdinalIgnoreCase) || array[i].StartsWith("p_id=", StringComparison.OrdinalIgnoreCase))
								{
									array[i] = string.Empty;
								}
							}
							text2 = string.Join("&", array);
						}
					}
					if (flag)
					{
						text2 = SPEncode.UrlEncode(text2);
					}
					else if (num != null)
					{
						text2 = text2 + "&ID=" + SPHttpUtility.UrlKeyValueEncode(num.Value);
					}
					this.ParameterValues.Set(DataFormWebPart.DVT_PREVPAGEDATA, text2);
				}
				else
				{
					this.ParameterValues.Collection.Remove(DataFormWebPart.DVT_PREVPAGEDATA);
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('?');
			if (!string.IsNullOrEmpty(this.RootFolder))
			{
				stringBuilder.Append("RootFolder");
				stringBuilder.Append('=');
				stringBuilder.Append(SPEncode.UrlEncode(this.RootFolder));
				stringBuilder.Append('&');
			}
			if (this.FilterOperations.Count > 0)
			{
				string text3 = FilterOperation.EncodeAsQstring(this.FilterOperations, false);
				if (!string.IsNullOrEmpty(text3))
				{
					stringBuilder.Append(text3);
					stringBuilder.Append('&');
				}
			}
			if (!string.IsNullOrEmpty(this.ParameterValues.GetAt("dvt_sortfield")))
			{
				stringBuilder.Append("SortField");
				stringBuilder.Append('=');
				stringBuilder.Append(SPEncode.UrlEncode(this.ParameterValues.GetAt("dvt_sortfield")));
				stringBuilder.Append('&');
			}
			if (!string.IsNullOrEmpty(this.ParameterValues.GetAt("dvt_sortdir")))
			{
				stringBuilder.Append("SortDir");
				stringBuilder.Append('=');
				if (string.Compare(this.ParameterValues.GetAt("dvt_sortdir"), "ascending", StringComparison.OrdinalIgnoreCase) == 0)
				{
					stringBuilder.Append("Asc");
				}
				else
				{
					stringBuilder.Append("Desc");
				}
				stringBuilder.Append('&');
			}
			if (this.ParameterValues.Collection.ContainsKey(DataFormWebPart.DVT_FIRSTROW) && this.ParameterValues.Collection.ContainsKey(DataFormWebPart.DVT_STARTPOSITION))
			{
				stringBuilder.Append(this.ParameterValues.Collection[DataFormWebPart.DVT_STARTPOSITION]);
				stringBuilder.Append("&PageFirstRow=");
				stringBuilder.Append(this.ParameterValues.Collection[DataFormWebPart.DVT_FIRSTROW] + "&");
			}
			this.AddFilterLinkParam(stringBuilder, "FolderCTID");
			this.AddFilterLinkParam(stringBuilder, "PageView");
			this.AddFilterLinkParam(stringBuilder, "ShowWebPart");
			this.AddFilterLinkParam(stringBuilder, "ShowInGrid");
			this.AddFilterLinkParam(stringBuilder, "MembershipGroupId");
			this.ParameterValues.Set(DataFormWebPart.DVT_FILTERLINK, stringBuilder.ToString());
		}

		// Token: 0x0601C114 RID: 114964 RVA: 0x0098B97C File Offset: 0x00989B7C
		internal string ApplyFilterToSelectCommand(string selectCommand)
		{
			Dictionary<string, FilterOperation> filterOperations = this.FilterOperations;
			bool flag = this.calledForceDataBind;
			string adhocFilterName = this._adhocFilterName;
			SPList splist = this.SPList;
			return DataFormWebPart.ApplyFilterToSelectCommandHelper(selectCommand, filterOperations, flag, adhocFilterName, splist);
		}

		// Token: 0x0601C115 RID: 114965 RVA: 0x0098B9B0 File Offset: 0x00989BB0
		internal static string ApplyFilterToSelectCommandHelper(string selectCommand, Dictionary<string, FilterOperation> fos, bool bCalledForceDataBind, string adhocFilterName, SPList list)
		{
			if (fos.Count == 0)
			{
				return selectCommand;
			}
			if (bCalledForceDataBind)
			{
				return selectCommand;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(selectCommand)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
			XmlElement documentElement = xmlDocument.DocumentElement;
			XmlNode xmlNode = documentElement.SelectSingleNode("Query", xmlNamespaceManager);
			if (xmlNode == null)
			{
				xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "", "Query", "");
				xmlNode = documentElement.AppendChild(xmlNode);
			}
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("Where", xmlNamespaceManager);
			if (xmlNode2 == null)
			{
				xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Where", "");
				xmlNode2 = xmlNode.AppendChild(xmlNode2);
			}
			foreach (string text in fos.Keys)
			{
				string text2 = text;
				if (!string.IsNullOrEmpty(text2) && fos.ContainsKey(text2) && !(adhocFilterName == text2))
				{
					FilterOperation filterOperation = fos[text2];
					if (!filterOperation.IsMultipleFilter)
					{
						string text3 = filterOperation.FilterValue;
						bool isFieldLookupId = filterOperation.IsFieldLookupId;
						string text4 = (filterOperation.IsFieldLookupId ? "Integer" : null);
						string text5 = (string.IsNullOrEmpty(filterOperation.OperationType) ? "Eq" : filterOperation.OperationType);
						if (text5 == "In")
						{
							text5 = "Eq";
						}
						if (text2.Length > 0 && text2[0] == '@')
						{
							text2 = text2.Substring(1);
						}
						if (!(adhocFilterName == text2))
						{
							DataFormWebPart.GetValueStringAndFieldType(list, text2, filterOperation, ref text3, ref text4, false);
							XmlNode xmlNode3;
							if (xmlNode2.FirstChild != null)
							{
								xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "", "And", "");
								xmlNode3 = xmlNode2.AppendChild(xmlNode3);
								xmlNode3.AppendChild(xmlNode2.FirstChild);
							}
							else
							{
								xmlNode3 = xmlNode2;
							}
							if (string.IsNullOrEmpty(text3))
							{
								XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "", "IsNull", "");
								xmlNode4 = xmlNode3.AppendChild(xmlNode4);
								XmlNode xmlNode5 = xmlDocument.CreateNode(XmlNodeType.Element, "", "FieldRef", "");
								xmlNode5 = xmlNode4.AppendChild(xmlNode5);
								XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Name");
								xmlAttribute.Value = text2;
								xmlNode5.Attributes.SetNamedItem(xmlAttribute);
							}
							else
							{
								XmlNode xmlNode6 = xmlDocument.CreateNode(XmlNodeType.Element, "", text5, "");
								xmlNode6 = xmlNode3.AppendChild(xmlNode6);
								XmlNode xmlNode7 = xmlDocument.CreateNode(XmlNodeType.Element, "", "FieldRef", "");
								xmlNode7 = xmlNode6.AppendChild(xmlNode7);
								XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Name");
								xmlAttribute2.Value = text2;
								xmlNode7.Attributes.SetNamedItem(xmlAttribute2);
								if (isFieldLookupId)
								{
									XmlAttribute xmlAttribute3 = xmlDocument.CreateAttribute("LookupId");
									xmlAttribute3.Value = "TRUE";
									xmlNode7.Attributes.SetNamedItem(xmlAttribute3);
								}
								XmlNode xmlNode8 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Value", "");
								xmlNode8 = xmlNode6.AppendChild(xmlNode8);
								xmlAttribute2 = xmlDocument.CreateAttribute("Type");
								xmlAttribute2.Value = text4;
								xmlNode8.Attributes.SetNamedItem(xmlAttribute2);
								text3 = text3.Replace("&5c", "\\");
								XmlNode xmlNode9 = xmlDocument.CreateTextNode(text3);
								xmlNode8.AppendChild(xmlNode9);
							}
						}
					}
				}
			}
			return documentElement.OuterXml;
		}

		// Token: 0x0601C116 RID: 114966 RVA: 0x0098BD7C File Offset: 0x00989F7C
		private static string GetCalculatedFieldFilterValueAndType(string valueString, ref string fieldType)
		{
			int num = valueString.IndexOf('_');
			if (num > 0)
			{
				string text = valueString.Substring(0, num);
				ushort num2;
				if (ushort.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out num2) && (int)num2 < DataFormWebPart.VariantTypeToFieldType.Length)
				{
					fieldType = DataFormWebPart.VariantTypeToFieldType[(int)num2];
				}
				return valueString.Substring(num + 1);
			}
			return valueString;
		}

		// Token: 0x0601C117 RID: 114967 RVA: 0x0098BDD0 File Offset: 0x00989FD0
		internal static void GetValueStringAndFieldType(SPList list, string fieldXpath, FilterOperation op, ref string valueString, ref string fieldType, bool bMultiFilter = false)
		{
			if (list != null)
			{
				SPField fieldByInternalName = list.Fields.GetFieldByInternalName(fieldXpath, false);
				SPFieldCalculated spfieldCalculated = fieldByInternalName as SPFieldCalculated;
				if (spfieldCalculated != null)
				{
					if (bMultiFilter)
					{
						List<string> list2 = SPFieldMultiColumnValue.ParseMultiColumnValue(valueString, SPGlobal.DelimiterType.Internal, true);
						List<string> list3 = new List<string>();
						foreach (string text in list2)
						{
							list3.Add(DataFormWebPart.GetCalculatedFieldFilterValueAndType(text, ref fieldType));
						}
						valueString = Microsoft.SharePoint.Utilities.SPUtility.ConvertMultiColumnValueToString(list3, false);
					}
					else
					{
						valueString = DataFormWebPart.GetCalculatedFieldFilterValueAndType(valueString, ref fieldType);
					}
				}
				if (fieldType == null)
				{
					SPFieldDecimal spfieldDecimal = fieldByInternalName as SPFieldDecimal;
					if (fieldByInternalName != null && (fieldByInternalName.Type != SPFieldType.Invalid || spfieldDecimal != null))
					{
						if (spfieldCalculated != null)
						{
							fieldType = spfieldCalculated.OutputType.ToString();
						}
						else
						{
							fieldType = fieldByInternalName.TypeAsString;
						}
						if (fieldByInternalName.IsDateTimeField)
						{
							DateTime dateTime;
							if (DateTime.TryParse(valueString, op.IsFromConnection ? CultureInfo.CurrentCulture : CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime))
							{
								valueString = dateTime.ToString("yyyy-MM-ddTHH:mm:ssZ", DateTimeFormatInfo.InvariantInfo);
								return;
							}
						}
						else if (spfieldDecimal != null)
						{
							decimal num;
							if (decimal.TryParse(valueString, NumberStyles.Number, op.IsFromConnection ? CultureInfo.InvariantCulture : CultureInfo.CurrentCulture, out num))
							{
								valueString = num.ToString(CultureInfo.InvariantCulture);
							}
							fieldType = "Text";
							return;
						}
					}
					else
					{
						fieldType = "Text";
					}
				}
			}
		}

		// Token: 0x0601C118 RID: 114968 RVA: 0x0098BF38 File Offset: 0x0098A138
		private void ApplyFilters()
		{
			if (this.FilterOperations != null && this.FilterOperations.Count > 0)
			{
				try
				{
					if (this.DataSource is SPDataSource)
					{
						string text = string.Empty;
						SPDataSource spdataSource = this.DataSource as SPDataSource;
						if (spdataSource != null)
						{
							text = spdataSource.SelectCommand;
						}
						string text2 = this.ApplyFilterToSelectCommand(text);
						this.DscText = text;
						if (spdataSource != null)
						{
							spdataSource.SelectCommand = text2;
						}
						this.ForceTransformRerun();
					}
					else if (this.DataSource is SqlDataSource)
					{
						SqlDataSource sqlDataSource = this.DataSource as SqlDataSource;
						XmlDocument xmlDocument = null;
						if (SqlMethods.SqlQueryToXml(sqlDataSource.SelectCommand, out xmlDocument))
						{
							foreach (string text3 in this.FilterOperations.Keys)
							{
								string text4 = text3;
								if (string.IsNullOrEmpty(text4) || !this.FilterOperations.ContainsKey(text4))
								{
									throw new Exception();
								}
								FilterOperation filterOperation = this.FilterOperations[text4];
								string filterValue = filterOperation.FilterValue;
								if (text4.Length > 0 && text4[0] == '@')
								{
									text4 = text4.Substring(1);
								}
								Parameter parameter = null;
								this.SetSqlFilterParam(ref parameter, "FilterParam_" + filterValue, filterValue);
								SqlMethods.SetWhere(xmlDocument, SqlMethods.BuildSimpleWhereString(text4, parameter));
							}
							string text5;
							if (SqlMethods.XmlToSqlQuery(xmlDocument, out text5))
							{
								this.DscText = sqlDataSource.SelectCommand;
								sqlDataSource.SelectCommand = text5;
								this.ForceTransformRerun();
							}
						}
					}
					else
					{
						this.DscText = this.XslText;
						if (this.ApplyFiltersToXSL(this.FilterOperations))
						{
							this.ForceTransformRerun();
							this._bypassXSLCache = true;
						}
						else
						{
							this.DscText = null;
						}
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x0601C119 RID: 114969 RVA: 0x0098C134 File Offset: 0x0098A334
		private string FormatErrorMessage(string originalError)
		{
			return string.Format(CultureInfo.InvariantCulture, "<div class=\"{0}\">{1}</div>", new string[] { this.ErrorMessageClass, originalError });
		}

		// Token: 0x1700924C RID: 37452
		// (get) Token: 0x0601C11A RID: 114970 RVA: 0x0098C167 File Offset: 0x0098A367
		protected virtual string ErrorMessageClass
		{
			get
			{
				return "ms-vb";
			}
		}

		// Token: 0x0601C11B RID: 114971 RVA: 0x0098C170 File Offset: 0x0098A370
		public static ArrayList GetSchema(PagedDataSource dataSource)
		{
			if (dataSource == null)
			{
				return null;
			}
			ArrayList arrayList = new ArrayList();
			PropertyDescriptorCollection propertyDescriptorCollection = ((ITypedList)dataSource).GetItemProperties(new PropertyDescriptor[0]);
			if (propertyDescriptorCollection == null)
			{
				Type type = null;
				object obj = null;
				IEnumerable dataSource2 = dataSource.DataSource;
				Type type2 = dataSource2.GetType();
				PropertyInfo property = type2.GetProperty("Item", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public, null, null, new Type[] { typeof(int) }, null);
				if (property != null)
				{
					type = property.PropertyType;
				}
				if (type == null || type == typeof(object))
				{
					IEnumerator enumerator = dataSource.GetEnumerator();
					if (enumerator.MoveNext())
					{
						obj = enumerator.Current;
					}
					if (obj != null)
					{
						type = obj.GetType();
					}
				}
				if (obj is SPDataSourceViewResultItem)
				{
					SPDataSourceViewResultItem spdataSourceViewResultItem = obj as SPDataSourceViewResultItem;
					if (spdataSourceViewResultItem != null && spdataSourceViewResultItem.ResultItem != null && spdataSourceViewResultItem.ResultItem is SPListItem)
					{
						propertyDescriptorCollection = spdataSourceViewResultItem.GetPropertyCollection();
						SPListItem splistItem = spdataSourceViewResultItem.ResultItem as SPListItem;
						foreach (object obj2 in propertyDescriptorCollection)
						{
							PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj2;
							Type propertyType = propertyDescriptor.PropertyType;
							SPDataSourceViewPropertyDescriptor spdataSourceViewPropertyDescriptor = propertyDescriptor as SPDataSourceViewPropertyDescriptor;
							if (spdataSourceViewPropertyDescriptor != null && !spdataSourceViewPropertyDescriptor.IsSystemProperty)
							{
								SPField field = splistItem.Fields.GetField(propertyDescriptor.Name);
								Type type3;
								if (field.Type == SPFieldType.Calculated && ((SPFieldCalculated)field).OutputType == SPFieldType.DateTime)
								{
									type3 = typeof(DateTime);
								}
								else
								{
									type3 = propertyType;
								}
								if (field is SPFieldLookup && field.ReadOnlyField && !((SPFieldLookup)field).IsDependentLookup)
								{
									((SPFieldLookup)field).HasPrefix = false;
								}
								SchemaFieldInfo schemaFieldInfo = new SchemaFieldInfo(propertyDescriptor.Name, type3);
								arrayList.Add(schemaFieldInfo);
							}
						}
						return arrayList;
					}
				}
				if (obj != null && obj is ICustomTypeDescriptor)
				{
					propertyDescriptorCollection = TypeDescriptor.GetProperties(obj);
				}
				else if (type != null)
				{
					propertyDescriptorCollection = TypeDescriptor.GetProperties(type);
				}
			}
			if (propertyDescriptorCollection != null && propertyDescriptorCollection.Count != 0)
			{
				foreach (object obj3 in propertyDescriptorCollection)
				{
					PropertyDescriptor propertyDescriptor2 = (PropertyDescriptor)obj3;
					Type propertyType2 = propertyDescriptor2.PropertyType;
					SchemaFieldInfo schemaFieldInfo2 = new SchemaFieldInfo(propertyDescriptor2.Name, propertyType2);
					arrayList.Add(schemaFieldInfo2);
				}
			}
			return arrayList;
		}

		// Token: 0x0601C11C RID: 114972 RVA: 0x0098C40C File Offset: 0x0098A60C
		internal static OrderedDictionary GetSchema(SPFieldCollection fields, SPListItem listItem, PropertyDescriptorCollection propDescs, List<Pair> aggregateList, ref string groupName, ref string groupName2, ref SchemaFieldInfo groupInfo1, ref SchemaFieldInfo groupInfo2, BaseXsltListWebPart webpart, bool bUseServerDataFormat, SPList list, bool bHasExternalDataSource)
		{
			bool flag = true;
			OrderedDictionary orderedDictionary = new OrderedDictionary();
			XsltListViewWebPart xsltListViewWebPart = webpart as XsltListViewWebPart;
			bool flag2 = xsltListViewWebPart != null && xsltListViewWebPart.ClientRender;
			bool flag3 = xsltListViewWebPart != null && xsltListViewWebPart.ClientRender && xsltListViewWebPart.HasCustomFormatter;
			foreach (object obj in propDescs)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				SPDataSourceViewPropertyDescriptor spdataSourceViewPropertyDescriptor = propertyDescriptor as SPDataSourceViewPropertyDescriptor;
				if (spdataSourceViewPropertyDescriptor != null && !spdataSourceViewPropertyDescriptor.IsSystemProperty)
				{
					Type propertyType = propertyDescriptor.PropertyType;
					SPField fieldByInternalName = fields.GetFieldByInternalName(propertyDescriptor.Name);
					Type type;
					if (fieldByInternalName.Type == SPFieldType.Calculated && ((SPFieldCalculated)fieldByInternalName).OutputType == SPFieldType.DateTime)
					{
						type = typeof(DateTime);
					}
					else
					{
						type = propertyType;
					}
					SchemaFieldInfo schemaFieldInfo = new SchemaFieldInfo(propertyDescriptor.Name, type);
					schemaFieldInfo.spField = fieldByInternalName;
					bool flag4 = false;
					schemaFieldInfo.fieldIndex = listItem.GetColumnNumber(fieldByInternalName.InternalName, false);
					if (schemaFieldInfo.fieldIndex < 0 && (!bHasExternalDataSource || !fieldByInternalName.InternalName.StartsWith("bdil", StringComparison.Ordinal)))
					{
						schemaFieldInfo.fieldIndex = listItem.GetColumnNumber(fieldByInternalName.InternalName + "#original", false);
						if (schemaFieldInfo.fieldIndex < 0)
						{
							continue;
						}
						flag4 = true;
					}
					schemaFieldInfo.schemaIndex = orderedDictionary.Count;
					schemaFieldInfo.ComputeFieldValueType(list, listItem, bUseServerDataFormat, flag2, webpart);
					if (webpart == null || !webpart.expandForClient || !SPDataSourceView.IsFieldExcluded(fieldByInternalName, false))
					{
						orderedDictionary.Add(propertyDescriptor.Name, schemaFieldInfo);
					}
					else
					{
						bool flag5 = false;
						for (int i = 1; i < SingleDataSource.exceptionFieldArray.Length; i++)
						{
							if (SingleDataSource.exceptionFieldArray[i] == fieldByInternalName.InternalName)
							{
								flag5 = true;
								break;
							}
						}
						if (flag5)
						{
							orderedDictionary.Add(propertyDescriptor.Name, schemaFieldInfo);
						}
					}
					if (flag)
					{
						bool flag6 = fieldByInternalName is SPFieldNumber && (fieldByInternalName.Type == SPFieldType.Number || fieldByInternalName.Type == SPFieldType.Integer);
						bool flag7 = fieldByInternalName is SPFieldCurrency && fieldByInternalName.Type == SPFieldType.Currency;
						if (!bHasExternalDataSource)
						{
							if (fieldByInternalName.LimitLength || (list.BaseTemplate == SPListTemplateType.PictureLibrary && (fieldByInternalName.InternalName == "Title" || fieldByInternalName.InternalName == "Description") && fieldByInternalName.InternalName != groupName && fieldByInternalName.InternalName != groupName2))
							{
								SchemaFieldInfo schemaFieldInfo2 = schemaFieldInfo.Clone();
								schemaFieldInfo2.bDotField = true;
								schemaFieldInfo2.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "urlencoded";
								schemaFieldInfo2.fieldRenderer = new SPEncodeFieldRenderWorker();
								orderedDictionary.Add(schemaFieldInfo2.fieldName, schemaFieldInfo2);
							}
							SPFieldUser spfieldUser = fieldByInternalName as SPFieldUser;
							if (spfieldUser != null)
							{
								if (webpart != null && webpart.view != null && webpart.view.StyleWithVanillaUserField && (xsltListViewWebPart == null || !xsltListViewWebPart.IsModernUI))
								{
									schemaFieldInfo.virtualField = VirtualFieldType.UserVanilla;
								}
								if (!flag2)
								{
									SchemaFieldInfo schemaFieldInfo3 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "id", schemaFieldInfo.fieldType);
									schemaFieldInfo3.virtualField = VirtualFieldType.UserID;
									schemaFieldInfo3.spField = fieldByInternalName;
									schemaFieldInfo3.fieldIndex = schemaFieldInfo.fieldIndex;
									schemaFieldInfo3.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo3.fieldRenderer = new SPUserFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo3.fieldName, schemaFieldInfo3);
									SchemaFieldInfo schemaFieldInfo4 = schemaFieldInfo3.Clone();
									schemaFieldInfo4.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "title";
									schemaFieldInfo4.virtualField = VirtualFieldType.UserTitle;
									schemaFieldInfo4.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo4.fieldRenderer = new SPUserFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo4.fieldName, schemaFieldInfo4);
									SchemaFieldInfo schemaFieldInfo5 = schemaFieldInfo3.Clone();
									schemaFieldInfo5.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "span";
									schemaFieldInfo5.virtualField = VirtualFieldType.UserVanilla;
									schemaFieldInfo5.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo5.fieldRenderer = new SPUserFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo5.fieldName, schemaFieldInfo5);
									SchemaFieldInfo schemaFieldInfo6 = schemaFieldInfo3.Clone();
									schemaFieldInfo6.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "email";
									schemaFieldInfo6.virtualField = VirtualFieldType.UserEmail;
									schemaFieldInfo6.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo6.fieldRenderer = new SPUserFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo6.fieldName, schemaFieldInfo6);
									SchemaFieldInfo schemaFieldInfo7 = schemaFieldInfo3.Clone();
									schemaFieldInfo7.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "sip";
									schemaFieldInfo7.virtualField = VirtualFieldType.UserSip;
									schemaFieldInfo7.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo7.fieldRenderer = new SPUserFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo7.fieldName, schemaFieldInfo7);
									SchemaFieldInfo schemaFieldInfo8 = schemaFieldInfo3.Clone();
									schemaFieldInfo8.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "jobTitle";
									schemaFieldInfo8.virtualField = VirtualFieldType.JobTitle;
									schemaFieldInfo8.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo8.fieldRenderer = new SPUserFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo8.fieldName, schemaFieldInfo8);
									SchemaFieldInfo schemaFieldInfo9 = schemaFieldInfo3.Clone();
									schemaFieldInfo9.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "department";
									schemaFieldInfo9.virtualField = VirtualFieldType.Department;
									schemaFieldInfo9.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo9.fieldRenderer = new SPUserFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo9.fieldName, schemaFieldInfo9);
									SchemaFieldInfo schemaFieldInfo10 = schemaFieldInfo3.Clone();
									schemaFieldInfo10.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "picture";
									schemaFieldInfo10.virtualField = VirtualFieldType.UserPicture;
									schemaFieldInfo10.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo10.fieldRenderer = new SPUserFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo10.fieldName, schemaFieldInfo10);
								}
								else if (flag2 && (schemaFieldInfo.fieldName == groupName || schemaFieldInfo.fieldName == groupName2))
								{
									SchemaFieldInfo schemaFieldInfo11 = schemaFieldInfo.Clone();
									schemaFieldInfo11.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "span";
									schemaFieldInfo11.virtualField = VirtualFieldType.UserVanilla;
									schemaFieldInfo11.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo11.fieldRenderer = new SPUserFieldRenderWorker(true);
									orderedDictionary.Add(schemaFieldInfo11.fieldName, schemaFieldInfo11);
								}
							}
							else if (fieldByInternalName is SPFieldUrl)
							{
								int columnNumber = listItem.GetColumnNumber(fieldByInternalName.InternalName + "#desc", false);
								if (columnNumber >= 0)
								{
									SchemaFieldInfo schemaFieldInfo12 = schemaFieldInfo.Clone();
									schemaFieldInfo12.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "desc";
									schemaFieldInfo12.fieldIndex = columnNumber;
									schemaFieldInfo12.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo12.fieldRenderer = new SPFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo12.fieldName, schemaFieldInfo12);
								}
							}
							else if (fieldByInternalName is SPFieldDateTime)
							{
								if (((flag4 | (!SPKillSwitch.IsActivated(DataFormWebPart.s_guidSendModfiiedOriginalKillSwitch, "10/24/2017", "DataFormWebPart.SendOringalValueToClient") && xsltListViewWebPart != null && xsltListViewWebPart.IsModernUI && xsltListViewWebPart.RenderListDataParameters != null && !xsltListViewWebPart.RenderListDataParameters.DatesInUtc && fieldByInternalName.InternalName == "Modified")) || flag3) && schemaFieldInfo.fieldRenderer is SPDateTimeFieldRenderWorker)
								{
									SPDateTimeFieldRenderWorker spdateTimeFieldRenderWorker = schemaFieldInfo.fieldRenderer as SPDateTimeFieldRenderWorker;
									if (SPKillSwitch.IsActivated(DataFormWebPart.s_guidSendModfiiedOriginalKillSwitch, "10/24/2017", "DataFormWebPart.SendOringalValueToClient") || fieldByInternalName.InternalName != "Modified")
									{
										spdateTimeFieldRenderWorker.m_originalValue = true;
									}
									if (((SPFieldDateTime)schemaFieldInfo.spField).DisplayFormat == SPDateTimeFieldFormatType.DateOnly)
									{
										schemaFieldInfo.virtualField = VirtualFieldType.DateOnly;
									}
									SchemaFieldInfo schemaFieldInfo13 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator, schemaFieldInfo.fieldType);
									schemaFieldInfo13.spField = fieldByInternalName;
									schemaFieldInfo13.fieldIndex = schemaFieldInfo.fieldIndex;
									schemaFieldInfo13.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo13.fieldRenderer = new SPFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo13.fieldName, schemaFieldInfo13);
								}
								if (webpart != null && webpart.NeedUTCDateTime(list))
								{
									SchemaFieldInfo schemaFieldInfo14 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "DateOnly", schemaFieldInfo.fieldType);
									schemaFieldInfo14.virtualField = VirtualFieldType.DateOnly;
									schemaFieldInfo14.spField = fieldByInternalName;
									schemaFieldInfo14.fieldIndex = schemaFieldInfo.fieldIndex;
									schemaFieldInfo14.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo14.fieldRenderer = schemaFieldInfo.fieldRenderer;
									orderedDictionary.Add(schemaFieldInfo14.fieldName, schemaFieldInfo14);
									SchemaFieldInfo schemaFieldInfo15 = schemaFieldInfo14.Clone();
									schemaFieldInfo15.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "TimeOnly";
									schemaFieldInfo15.virtualField = VirtualFieldType.TimeOnly;
									schemaFieldInfo15.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo15.fieldRenderer = schemaFieldInfo.fieldRenderer;
									orderedDictionary.Add(schemaFieldInfo15.fieldName, schemaFieldInfo15);
									SchemaFieldInfo schemaFieldInfo16 = schemaFieldInfo14.Clone();
									schemaFieldInfo16.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "ISO8601";
									schemaFieldInfo16.virtualField = VirtualFieldType.ISO8601;
									schemaFieldInfo16.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo16.fieldRenderer = schemaFieldInfo.fieldRenderer;
									orderedDictionary.Add(schemaFieldInfo16.fieldName, schemaFieldInfo16);
									SchemaFieldInfo schemaFieldInfo17 = schemaFieldInfo14.Clone();
									schemaFieldInfo17.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "MonthDayOnly";
									schemaFieldInfo17.virtualField = VirtualFieldType.MonthDayOnly;
									schemaFieldInfo17.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo17.fieldRenderer = schemaFieldInfo.fieldRenderer;
									orderedDictionary.Add(schemaFieldInfo17.fieldName, schemaFieldInfo17);
									SchemaFieldInfo schemaFieldInfo18 = schemaFieldInfo14.Clone();
									schemaFieldInfo18.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "MonthYearOnly";
									schemaFieldInfo18.virtualField = VirtualFieldType.MonthYearOnly;
									schemaFieldInfo18.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo18.fieldRenderer = schemaFieldInfo.fieldRenderer;
									orderedDictionary.Add(schemaFieldInfo18.fieldName, schemaFieldInfo18);
									SchemaFieldInfo schemaFieldInfo19 = schemaFieldInfo14.Clone();
									schemaFieldInfo19.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "LongDate";
									schemaFieldInfo19.virtualField = VirtualFieldType.LongDate;
									schemaFieldInfo19.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo19.fieldRenderer = schemaFieldInfo.fieldRenderer;
									orderedDictionary.Add(schemaFieldInfo19.fieldName, schemaFieldInfo19);
								}
								if (flag2)
								{
									SchemaFieldInfo schemaFieldInfo20 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "FriendlyDisplay", schemaFieldInfo.fieldType);
									schemaFieldInfo20.virtualField = VirtualFieldType.FriendlyDisplay;
									schemaFieldInfo20.spField = fieldByInternalName;
									schemaFieldInfo20.fieldIndex = schemaFieldInfo.fieldIndex;
									schemaFieldInfo20.schemaIndex = orderedDictionary.Count;
									if (!SPKillSwitch.IsActivated(DataFormWebPart.s_guidUseRightFieldRenderer, "10/30/2016", "DataFormWebPart.UseRightDateTimeRender"))
									{
										schemaFieldInfo20.fieldRenderer = new SPDateTimeFieldRenderWorker(webpart);
									}
									else
									{
										schemaFieldInfo20.fieldRenderer = schemaFieldInfo.fieldRenderer;
									}
									orderedDictionary.Add(schemaFieldInfo20.fieldName, schemaFieldInfo20);
								}
							}
							else if (fieldByInternalName is SPFieldBoolean)
							{
								SchemaFieldInfo schemaFieldInfo21 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "value", schemaFieldInfo.fieldType);
								schemaFieldInfo21.spField = fieldByInternalName;
								schemaFieldInfo21.fieldIndex = schemaFieldInfo.fieldIndex;
								schemaFieldInfo21.schemaIndex = orderedDictionary.Count;
								schemaFieldInfo21.fieldRenderer = new SPFieldRenderWorker();
								orderedDictionary.Add(schemaFieldInfo21.fieldName, schemaFieldInfo21);
							}
							else if ((fieldByInternalName is SPFieldLookup && !fieldByInternalName.ReadOnlyField && !flag2) || fieldByInternalName is SPFieldModStat || ((flag6 || flag7) && (!SPKillSwitch.IsActivated(DataFormWebPart.s_guidSendOriginalValueKillSwitch, "05/04/2017", "DataFormWebPart.SendOringalValueToClient") || xsltListViewWebPart == null || !xsltListViewWebPart.IsModernUI)))
							{
								SchemaFieldInfo schemaFieldInfo22 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator, schemaFieldInfo.fieldType);
								schemaFieldInfo22.virtualField = VirtualFieldType.OriginalValue;
								schemaFieldInfo22.spField = fieldByInternalName;
								schemaFieldInfo22.fieldIndex = schemaFieldInfo.fieldIndex;
								schemaFieldInfo22.schemaIndex = orderedDictionary.Count;
								schemaFieldInfo22.fieldRenderer = new SPFieldRenderWorker();
								orderedDictionary.Add(schemaFieldInfo22.fieldName, schemaFieldInfo22);
							}
							if (fieldByInternalName.InternalName == "Created_x0020_Date")
							{
								if (flag2 && !webpart.hasCreateDateField)
								{
									orderedDictionary.RemoveAt(orderedDictionary.Count - 1);
								}
								if (!SPKillSwitch.IsActivated(DataFormWebPart.s_guidUseSPResourcePath, "09/08/2016", "DataFormWebPart.UseSPResourcePath") || xsltListViewWebPart == null || !xsltListViewWebPart.IsModernUI)
								{
									SchemaFieldInfo schemaFieldInfo23 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "ifnew", schemaFieldInfo.fieldType);
									schemaFieldInfo23.virtualField = VirtualFieldType.IfNew;
									schemaFieldInfo23.spField = fieldByInternalName;
									schemaFieldInfo23.fieldIndex = schemaFieldInfo.fieldIndex;
									schemaFieldInfo23.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo23.fieldRenderer = new SPIfNewFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo23.fieldName, schemaFieldInfo23);
								}
							}
							else if (fieldByInternalName.InternalName == "File_x0020_Type")
							{
								int columnNumber2 = listItem.GetColumnNumber("HTML_x0020_File_x0020_Type", false);
								SchemaFieldInfo schemaFieldInfo24 = new SchemaFieldInfo("HTML_x0020_File_x0020_Type.File_x0020_Type.mapall", typeof(string));
								schemaFieldInfo24.virtualField = VirtualFieldType.MapToAll;
								schemaFieldInfo24.schemaIndex = orderedDictionary.Count;
								schemaFieldInfo24.fieldIndex2 = schemaFieldInfo.fieldIndex;
								schemaFieldInfo24.fieldIndex = columnNumber2;
								schemaFieldInfo24.fieldRenderer = new SPMapFieldRenderWorker(webpart)
								{
									fieldIndexFSObjType = listItem.GetColumnNumber("FSObjType", false)
								};
								if (!flag2 || webpart.ecbmode)
								{
									orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
								}
								else
								{
									schemaFieldInfo24.fieldName = "File_x0020_Type.mapapp";
									schemaFieldInfo24.virtualField = VirtualFieldType.MapToApp;
									orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
								}
								SchemaFieldInfo schemaFieldInfo25 = schemaFieldInfo24.Clone();
								schemaFieldInfo25.fieldName = "HTML_x0020_File_x0020_Type.File_x0020_Type.mapcon";
								schemaFieldInfo25.virtualField = VirtualFieldType.MapToControl;
								schemaFieldInfo25.fieldRenderer = schemaFieldInfo24.fieldRenderer;
								schemaFieldInfo25.schemaIndex = orderedDictionary.Count;
								orderedDictionary.Add(schemaFieldInfo25.fieldName, schemaFieldInfo25);
								SchemaFieldInfo schemaFieldInfo26 = schemaFieldInfo24.Clone();
								schemaFieldInfo26.fieldName = "HTML_x0020_File_x0020_Type.File_x0020_Type.mapico";
								schemaFieldInfo26.virtualField = VirtualFieldType.MapToIcon;
								schemaFieldInfo26.schemaIndex = orderedDictionary.Count;
								schemaFieldInfo26.fieldRenderer = schemaFieldInfo24.fieldRenderer;
								orderedDictionary.Add(schemaFieldInfo26.fieldName, schemaFieldInfo26);
								if (list is SPDocumentLibrary)
								{
									schemaFieldInfo24 = new SchemaFieldInfo("serverurl.progid", typeof(string));
									schemaFieldInfo24.fieldIndex2 = columnNumber2;
									schemaFieldInfo24.fieldIndex = listItem.GetColumnNumber("FileRef", false);
									schemaFieldInfo24.fieldIndex3 = listItem.GetColumnNumber("UniqueId", false);
									schemaFieldInfo24.fieldIndex4 = listItem.GetColumnNumber("ProgId", false);
									schemaFieldInfo24.fieldIndex5 = listItem.GetColumnNumber("NoExecute", false);
									schemaFieldInfo24.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo24.fieldRenderer = new ServerUrlFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
									schemaFieldInfo24 = new SchemaFieldInfo("ServerRedirectedEmbedUrl", typeof(string));
									schemaFieldInfo24.fieldIndex2 = columnNumber2;
									schemaFieldInfo24.fieldIndex = listItem.GetColumnNumber("FileRef", false);
									schemaFieldInfo24.fieldIndex3 = listItem.GetColumnNumber("UniqueId", false);
									schemaFieldInfo24.fieldIndex4 = listItem.GetColumnNumber("ProgId", false);
									schemaFieldInfo24.fieldIndex5 = listItem.GetColumnNumber("NoExecute", false);
									schemaFieldInfo24.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo24.fieldRenderer = new ServerRedirectedEmbedUrlFieldRenderWorker();
									orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
									schemaFieldInfo24 = new SchemaFieldInfo("File_x0020_Type.progid", typeof(string));
									schemaFieldInfo24.virtualField = VirtualFieldType.ProgID;
									schemaFieldInfo24.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo24.fieldIndex = schemaFieldInfo.fieldIndex;
									schemaFieldInfo24.fieldRenderer = new SPProgIDFieldRenderWorker(webpart);
									orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
									schemaFieldInfo24 = new SchemaFieldInfo("File_x0020_Type.url", typeof(string));
									schemaFieldInfo24.virtualField = VirtualFieldType.HandleUrl;
									schemaFieldInfo24.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo24.fieldIndex = schemaFieldInfo.fieldIndex;
									schemaFieldInfo24.fieldRenderer = new SPHandleUrlFieldRenderWorker(webpart);
									orderedDictionary.Add(schemaFieldInfo24.fieldName, schemaFieldInfo24);
								}
							}
							else if (fieldByInternalName.InternalName == "IconOverlay")
							{
								if (list is SPDocumentLibrary)
								{
									SchemaFieldInfo schemaFieldInfo27 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "mapico", typeof(string));
									schemaFieldInfo27.virtualField = VirtualFieldType.MapToIcon;
									schemaFieldInfo27.schemaIndex = orderedDictionary.Count;
									schemaFieldInfo27.fieldIndex = schemaFieldInfo.fieldIndex;
									schemaFieldInfo27.fieldRenderer = new SPMapFieldOverrideRenderWorker(webpart);
									orderedDictionary.Add(schemaFieldInfo27.fieldName, schemaFieldInfo27);
									SchemaFieldInfo schemaFieldInfo28 = schemaFieldInfo27.Clone();
									schemaFieldInfo28.fieldName = schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "mapoly";
									schemaFieldInfo28.virtualField = VirtualFieldType.MapToOverlay;
									schemaFieldInfo28.fieldRenderer = schemaFieldInfo27.fieldRenderer;
									schemaFieldInfo28.schemaIndex = orderedDictionary.Count;
									orderedDictionary.Add(schemaFieldInfo28.fieldName, schemaFieldInfo28);
								}
							}
							else if (fieldByInternalName.InternalName == "FileLeafRef" && !flag2)
							{
								SchemaFieldInfo schemaFieldInfo29 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "Name", schemaFieldInfo.fieldType);
								schemaFieldInfo29.spField = fieldByInternalName;
								schemaFieldInfo29.fieldIndex = schemaFieldInfo.fieldIndex;
								schemaFieldInfo29.schemaIndex = orderedDictionary.Count;
								schemaFieldInfo29.fieldRenderer = new SPFileNameRenderWorker();
								orderedDictionary.Add(schemaFieldInfo29.fieldName, schemaFieldInfo29);
								schemaFieldInfo29 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "Suffix", schemaFieldInfo.fieldType);
								schemaFieldInfo29.spField = fieldByInternalName;
								schemaFieldInfo29.fieldIndex = schemaFieldInfo.fieldIndex;
								schemaFieldInfo29.schemaIndex = orderedDictionary.Count;
								schemaFieldInfo29.fieldRenderer = new SPFileSuffixRenderWorker();
								orderedDictionary.Add(schemaFieldInfo29.fieldName, schemaFieldInfo29);
							}
							else if (fieldByInternalName.InternalName == "FileRef" && !flag2)
							{
								SchemaFieldInfo schemaFieldInfo30 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "urlencode", schemaFieldInfo.fieldType);
								schemaFieldInfo30.spField = fieldByInternalName;
								schemaFieldInfo30.fieldIndex = schemaFieldInfo.fieldIndex;
								schemaFieldInfo30.schemaIndex = orderedDictionary.Count;
								schemaFieldInfo30.fieldRenderer = new SPUrlEncodeRenderWorker();
								orderedDictionary.Add(schemaFieldInfo30.fieldName, schemaFieldInfo30);
								schemaFieldInfo30 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "urlencodeasurl", schemaFieldInfo.fieldType);
								schemaFieldInfo30.spField = fieldByInternalName;
								schemaFieldInfo30.fieldIndex = schemaFieldInfo.fieldIndex;
								schemaFieldInfo30.schemaIndex = orderedDictionary.Count;
								schemaFieldInfo30.fieldRenderer = new SPUrlEncodeAsUrlRenderWorker();
								orderedDictionary.Add(schemaFieldInfo30.fieldName, schemaFieldInfo30);
								schemaFieldInfo30 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "urlencoding", schemaFieldInfo.fieldType);
								schemaFieldInfo30.spField = fieldByInternalName;
								schemaFieldInfo30.fieldIndex = schemaFieldInfo.fieldIndex;
								schemaFieldInfo30.schemaIndex = orderedDictionary.Count;
								schemaFieldInfo30.fieldRenderer = new SPUrlEncodeAsUrlFlightRenderWorker();
								orderedDictionary.Add(schemaFieldInfo30.fieldName, schemaFieldInfo30);
								schemaFieldInfo30 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator + "scriptencodeasurl", schemaFieldInfo.fieldType);
								schemaFieldInfo30.spField = fieldByInternalName;
								schemaFieldInfo30.fieldIndex = schemaFieldInfo.fieldIndex;
								schemaFieldInfo30.schemaIndex = orderedDictionary.Count;
								schemaFieldInfo30.fieldRenderer = new SPUrlScriptEncodeAsUrlRenderWorker();
								orderedDictionary.Add(schemaFieldInfo30.fieldName, schemaFieldInfo30);
							}
						}
						else if (flag6 || flag7)
						{
							SchemaFieldInfo schemaFieldInfo31 = new SchemaFieldInfo(schemaFieldInfo.fieldName + DataFormWebPart.FieldNameSeparator, schemaFieldInfo.fieldType);
							schemaFieldInfo31.virtualField = VirtualFieldType.OriginalValue;
							schemaFieldInfo31.spField = fieldByInternalName;
							schemaFieldInfo31.fieldIndex = schemaFieldInfo.fieldIndex;
							schemaFieldInfo31.schemaIndex = orderedDictionary.Count;
							schemaFieldInfo31.fieldRenderer = new SPFieldRenderWorker();
							orderedDictionary.Add(schemaFieldInfo31.fieldName, schemaFieldInfo31);
						}
					}
				}
			}
			if (list is SPDocumentLibrary && (webpart == null || (!webpart.expandForClient && !flag2)))
			{
				SchemaFieldInfo schemaFieldInfo32 = new SchemaFieldInfo("ecb.dispex", typeof(string));
				schemaFieldInfo32.virtualField = VirtualFieldType.ECB;
				schemaFieldInfo32.schemaIndex = orderedDictionary.Count;
				schemaFieldInfo32.fieldRenderer = new SPECBFieldRenderWorker();
				orderedDictionary.Add(schemaFieldInfo32.fieldName, schemaFieldInfo32);
			}
			DataFormWebPart.AddInGroupAttribute(fields, listItem, ref groupName, ref groupInfo1, orderedDictionary, false, null, bHasExternalDataSource, webpart);
			if (!(groupName == groupName2) || string.IsNullOrEmpty(groupName))
			{
				DataFormWebPart.AddInGroupAttribute(fields, listItem, ref groupName2, ref groupInfo2, orderedDictionary, true, groupName, bHasExternalDataSource, webpart);
			}
			if (aggregateList != null && aggregateList.Count > 0)
			{
				foreach (Pair pair in aggregateList)
				{
					Type type2 = typeof(object);
					string text = (string)pair.First;
					string text2 = null;
					SPField fieldByInternalName2 = fields.GetFieldByInternalName(text, false);
					SchemaFieldInfo schemaFieldInfo33;
					SchemaFieldInfo schemaFieldInfo34;
					if (!list.HasExternalDataSource)
					{
						if (fieldByInternalName2 != null && !string.IsNullOrEmpty(fieldByInternalName2.DisplayNameSrcField))
						{
							text2 = fieldByInternalName2.DisplayNameSrcField;
						}
						schemaFieldInfo33 = new SchemaFieldInfo(text + DataFormWebPart.FieldNameSeparator + pair.Second, type2);
						schemaFieldInfo33.realFieldName = text2;
						schemaFieldInfo34 = (SchemaFieldInfo)orderedDictionary[string.IsNullOrEmpty(text2) ? text : text2];
						int columnNumber3 = listItem.GetColumnNumber(DataFormWebPart.AGGREGATEPREFIX + text + "#0", false);
						if (columnNumber3 >= 0)
						{
							schemaFieldInfo33.fieldIndex = columnNumber3;
							schemaFieldInfo33.fieldRenderer = new SPAggValueFieldRenderWorker();
							if (list.BaseTemplate == SPListTemplateType.DiscussionBoard && webpart.view != null && webpart.view.IncludeRootFolder && listItem.ListItems.m_coll2 != null && listItem.ListItems.m_coll2.Count > 0)
							{
								if ((string)pair.Second == "COUNT")
								{
									((SPAggValueFieldRenderWorker)schemaFieldInfo33.fieldRenderer).m_queryType = SPAggValueFieldRenderWorker.MultiQueryType.Count;
								}
								else
								{
									((SPAggValueFieldRenderWorker)schemaFieldInfo33.fieldRenderer).m_queryType = SPAggValueFieldRenderWorker.MultiQueryType.Other;
								}
							}
						}
						else
						{
							schemaFieldInfo33.fieldIndex = listItem.GetColumnNumber(string.IsNullOrEmpty(text2) ? text : text2, false);
							schemaFieldInfo33.fieldRenderer = new SPAggregateFieldRenderWorker();
						}
					}
					else
					{
						text2 = text;
						schemaFieldInfo33 = new SchemaFieldInfo(text + DataFormWebPart.FieldNameSeparator + pair.Second, type2);
						schemaFieldInfo34 = (SchemaFieldInfo)orderedDictionary[text];
						schemaFieldInfo33.fieldRenderer = new SPAggregateFieldRenderWorker();
					}
					if (schemaFieldInfo34 != null)
					{
						type2 = schemaFieldInfo34.fieldType;
					}
					schemaFieldInfo33.virtualField = VirtualFieldType.Aggregate;
					schemaFieldInfo33.spField = fieldByInternalName2;
					schemaFieldInfo33.schemaIndex = orderedDictionary.Count;
					orderedDictionary.Add(schemaFieldInfo33.fieldName, schemaFieldInfo33);
					if (!string.IsNullOrEmpty(groupName))
					{
						DataFormWebPart.CreateGroupFieldInfo(listItem, text, (string)pair.Second, type2, text2, orderedDictionary, fieldByInternalName2, schemaFieldInfo33, "agg", "#1", VirtualFieldType.Group, null);
					}
					if (!string.IsNullOrEmpty(groupName2))
					{
						DataFormWebPart.CreateGroupFieldInfo(listItem, text, (string)pair.Second, type2, text2, orderedDictionary, fieldByInternalName2, schemaFieldInfo33, "agg2", "#2", VirtualFieldType.Group2, groupName);
					}
				}
			}
			if (xsltListViewWebPart != null && xsltListViewWebPart.RenderListDataParameters != null && SPContext.Current != null && xsltListViewWebPart.RenderListDataParameters.RenderOptions.HasFlag(SPRenderListDataOptions.FileSystemItemId))
			{
				SchemaFieldInfo schemaFieldInfo35 = new SchemaFieldInfo("name.FileSystemItemId", typeof(string));
				schemaFieldInfo35.virtualField = VirtualFieldType.None;
				schemaFieldInfo35.fieldIndex = listItem.GetColumnNumber("UniqueId", false);
				schemaFieldInfo35.schemaIndex = orderedDictionary.Count;
				schemaFieldInfo35.fieldRenderer = new FileSystemItemIdRenderWorker(SPContext.Current.Site.ID, SPContext.Current.Web.ID);
				orderedDictionary.Add(schemaFieldInfo35.fieldName, schemaFieldInfo35);
			}
			bool flag8 = true;
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ListDataRenderOptionChange))
			{
				flag8 = xsltListViewWebPart != null && xsltListViewWebPart.RenderListDataParameters != null && xsltListViewWebPart.RenderListDataParameters.RenderOptions.HasFlag(SPRenderListDataOptions.EnableMediaTAUrls);
			}
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.MediaTAForThumbnailGetList) && webpart != null && webpart.SPList != null && webpart.SPList.BaseType == SPBaseType.DocumentLibrary && flag8)
			{
				MediaTAUrlFieldRenderWorker mediaTAUrlFieldRenderWorker = new MediaTAUrlFieldRenderWorker(SPContext.Current, listItem);
				SchemaFieldInfo schemaFieldInfo36 = new SchemaFieldInfo(".spItemUrl", typeof(string));
				schemaFieldInfo36.fieldIndex = listItem.GetColumnNumber("UniqueId", false);
				schemaFieldInfo36.fieldIndex2 = listItem.GetColumnNumber("File_x0020_Type", false);
				schemaFieldInfo36.fieldIndex3 = listItem.GetColumnNumber("_Level", false);
				schemaFieldInfo36.schemaIndex = orderedDictionary.Count;
				schemaFieldInfo36.fieldRenderer = mediaTAUrlFieldRenderWorker;
				orderedDictionary.Add(schemaFieldInfo36.fieldName, schemaFieldInfo36);
				SchemaFieldInfo schemaFieldInfo37 = schemaFieldInfo36.Clone();
				schemaFieldInfo37.fieldName = ".fileType";
				schemaFieldInfo37.schemaIndex = orderedDictionary.Count;
				orderedDictionary.Add(schemaFieldInfo37.fieldName, schemaFieldInfo37);
				SchemaFieldInfo schemaFieldInfo38 = schemaFieldInfo36.Clone();
				schemaFieldInfo38.fieldName = ".hasThumbnail";
				schemaFieldInfo38.schemaIndex = orderedDictionary.Count;
				orderedDictionary.Add(schemaFieldInfo38.fieldName, schemaFieldInfo38);
				SchemaFieldInfo schemaFieldInfo39 = schemaFieldInfo36.Clone();
				schemaFieldInfo39.fieldName = ".hasVideoManifest";
				schemaFieldInfo39.schemaIndex = orderedDictionary.Count;
				orderedDictionary.Add(schemaFieldInfo39.fieldName, schemaFieldInfo39);
				SchemaFieldInfo schemaFieldInfo40 = schemaFieldInfo36.Clone();
				schemaFieldInfo40.fieldName = ".hasPdf";
				schemaFieldInfo40.schemaIndex = orderedDictionary.Count;
				orderedDictionary.Add(schemaFieldInfo40.fieldName, schemaFieldInfo40);
				SchemaFieldInfo schemaFieldInfo41 = schemaFieldInfo36.Clone();
				schemaFieldInfo41.fieldName = ".hasOfficePreview";
				schemaFieldInfo41.schemaIndex = orderedDictionary.Count;
				orderedDictionary.Add(schemaFieldInfo41.fieldName, schemaFieldInfo41);
				SchemaFieldInfo schemaFieldInfo42 = schemaFieldInfo36.Clone();
				schemaFieldInfo42.fieldName = ".hasBxf";
				schemaFieldInfo42.schemaIndex = orderedDictionary.Count;
				orderedDictionary.Add(schemaFieldInfo42.fieldName, schemaFieldInfo42);
				SchemaFieldInfo schemaFieldInfo43 = schemaFieldInfo36.Clone();
				schemaFieldInfo43.fieldName = ".hasGlb";
				schemaFieldInfo43.schemaIndex = orderedDictionary.Count;
				orderedDictionary.Add(schemaFieldInfo43.fieldName, schemaFieldInfo43);
				SchemaFieldInfo schemaFieldInfo44 = schemaFieldInfo36.Clone();
				schemaFieldInfo44.fieldName = ".hasHtml";
				schemaFieldInfo44.schemaIndex = orderedDictionary.Count;
				orderedDictionary.Add(schemaFieldInfo44.fieldName, schemaFieldInfo44);
				SchemaFieldInfo schemaFieldInfo45 = schemaFieldInfo36.Clone();
				schemaFieldInfo45.fieldIndex4 = listItem.GetColumnNumber("ContentVersion", false);
				schemaFieldInfo45.fieldName = ".ctag";
				schemaFieldInfo45.schemaIndex = orderedDictionary.Count;
				orderedDictionary.Add(schemaFieldInfo45.fieldName, schemaFieldInfo45);
			}
			return orderedDictionary;
		}

		// Token: 0x0601C11D RID: 114973 RVA: 0x0098DFE0 File Offset: 0x0098C1E0
		private static void CreateGroupFieldInfo(SPListItem listItem, string fieldName, string operationName, Type fieldType, string realFieldName, OrderedDictionary generatedFields, SPField field, SchemaFieldInfo fieldInfo, string groupName, string groupID, VirtualFieldType virtualFieldType, string groupName1)
		{
			SchemaFieldInfo schemaFieldInfo = new SchemaFieldInfo(string.Concat(new object[]
			{
				fieldName,
				DataFormWebPart.FieldNameSeparator,
				operationName,
				DataFormWebPart.FieldNameSeparator,
				groupName
			}), fieldType);
			if (!generatedFields.Contains(schemaFieldInfo.fieldName))
			{
				schemaFieldInfo.realFieldName = realFieldName;
				schemaFieldInfo.spField = field;
				schemaFieldInfo.virtualField = virtualFieldType;
				schemaFieldInfo.schemaIndex = generatedFields.Count;
				int columnNumber = listItem.GetColumnNumber(DataFormWebPart.AGGREGATEPREFIX + fieldName + groupID, false);
				if (columnNumber >= 0)
				{
					schemaFieldInfo.fieldIndex = columnNumber;
					schemaFieldInfo.fieldRenderer = new SPAggValueFieldRenderWorker();
				}
				else
				{
					schemaFieldInfo.fieldIndex = fieldInfo.fieldIndex;
					schemaFieldInfo.fieldRenderer = new SPAggregateFieldRenderWorker
					{
						GroupName1 = groupName1
					};
				}
				generatedFields.Add(schemaFieldInfo.fieldName, schemaFieldInfo);
			}
		}

		// Token: 0x0601C11E RID: 114974 RVA: 0x0098E0BC File Offset: 0x0098C2BC
		private static void AddInGroupAttribute(SPFieldCollection fields, SPListItem listItem, ref string groupName, ref SchemaFieldInfo groupInfo, OrderedDictionary generatedFields, bool group2, string groupName1, bool bHasExternalDataSource, BaseXsltListWebPart webpart)
		{
			if (string.IsNullOrEmpty(groupName))
			{
				return;
			}
			SPField fieldByInternalName = fields.GetFieldByInternalName(groupName, false);
			if (fieldByInternalName == null)
			{
				return;
			}
			SchemaFieldInfo schemaFieldInfo = new SchemaFieldInfo(groupName + DataFormWebPart.FieldNameSeparator + (group2 ? "COUNT.group2" : "COUNT.group"), typeof(decimal));
			schemaFieldInfo.spField = fieldByInternalName;
			string text = null;
			int num = -1;
			int columnNumber = listItem.GetColumnNumber(DataFormWebPart.COUNTPREFIX + (group2 ? "2" : "1"), false);
			if (columnNumber >= 0)
			{
				num = columnNumber;
				schemaFieldInfo.fieldRenderer = new SPFieldRenderWorker();
			}
			else
			{
				if (fieldByInternalName.Type != SPFieldType.Computed || fieldByInternalName.HasFieldReferences)
				{
					num = listItem.GetColumnNumber(fieldByInternalName.InternalName, false);
				}
				schemaFieldInfo.fieldRenderer = new SPAggregateFieldRenderWorker
				{
					_grouping = true
				};
				if (group2)
				{
					((SPAggregateFieldRenderWorker)schemaFieldInfo.fieldRenderer).GroupName1 = groupName1;
				}
				if (fieldByInternalName != null)
				{
					if (bHasExternalDataSource)
					{
						schemaFieldInfo.realFieldName = fieldByInternalName.InternalName;
					}
					else if (!string.IsNullOrEmpty(fieldByInternalName.DisplayNameSrcField))
					{
						text = fieldByInternalName.DisplayNameSrcField;
						schemaFieldInfo.realFieldName = text;
					}
				}
			}
			int num2 = listItem.GetColumnNumber(DataFormWebPart.GROUPCOLPREFIX + (group2 ? "2" : "1"), false);
			bool flag = false;
			if (num2 < 0)
			{
				flag = true;
				if (fieldByInternalName != null && fieldByInternalName.Type == SPFieldType.User)
				{
					num2 = listItem.GetColumnNumber(groupName + " Title", false);
				}
				if (num2 < 0)
				{
					num2 = listItem.GetColumnNumber(groupName, false);
				}
				if (!SPKillSwitch.IsActivated(DataFormWebPart.s_guidRenderUrlEncodedKillSwitch, "03/14/2018", "DataFormWebPart.RenderUrlEncoded") && num2 < 0 && fieldByInternalName != null && fieldByInternalName.FieldReferences != null && fieldByInternalName.FieldReferences.Length > 0)
				{
					num2 = listItem.GetColumnNumber(fieldByInternalName.FieldReferences[0], false);
				}
			}
			if (num2 >= 0)
			{
				SchemaFieldInfo schemaFieldInfo2 = new SchemaFieldInfo(groupName + DataFormWebPart.FieldNameSeparator + "urlencoded", typeof(object));
				schemaFieldInfo2.fieldIndex = num2;
				schemaFieldInfo2.schemaIndex = generatedFields.Count;
				schemaFieldInfo2.fieldRenderer = new SPUrlEncodeFieldRenderWorker(webpart);
				schemaFieldInfo2.spField = fieldByInternalName;
				schemaFieldInfo2.bMayContainLookupId = flag;
				schemaFieldInfo2.bDotField = true;
				if (group2)
				{
					schemaFieldInfo2.fieldIndex2 = listItem.GetColumnNumber(DataFormWebPart.GROUPCOLPREFIX + "1", false);
					SPField fieldByInternalName2 = fields.GetFieldByInternalName(groupName1, false);
					schemaFieldInfo2.spfield2 = fieldByInternalName2;
					if (schemaFieldInfo2.fieldIndex2 < 0 && groupName1 != null)
					{
						if (fieldByInternalName2 != null && fieldByInternalName2.Type == SPFieldType.User)
						{
							schemaFieldInfo2.fieldIndex2 = listItem.GetColumnNumber(groupName1 + " Title", false);
						}
						if (schemaFieldInfo2.fieldIndex2 < 0)
						{
							schemaFieldInfo2.fieldIndex2 = listItem.GetColumnNumber(groupName1, false);
						}
					}
				}
				else
				{
					schemaFieldInfo2.fieldIndex2 = -1;
				}
				generatedFields.Add(schemaFieldInfo2.fieldName, schemaFieldInfo2);
			}
			schemaFieldInfo.virtualField = (group2 ? VirtualFieldType.Group2 : VirtualFieldType.Group);
			schemaFieldInfo.fieldIndex = num;
			schemaFieldInfo.schemaIndex = generatedFields.Count;
			generatedFields.Add(schemaFieldInfo.fieldName, schemaFieldInfo);
			SchemaFieldInfo schemaFieldInfo3 = new SchemaFieldInfo(groupName + DataFormWebPart.FieldNameSeparator + "newgroup", typeof(decimal));
			schemaFieldInfo3.realFieldName = text;
			schemaFieldInfo3.spField = fieldByInternalName;
			schemaFieldInfo3.virtualField = VirtualFieldType.NewGroup;
			schemaFieldInfo3.fieldRenderer = new SPNewGroupFieldRenderWorker();
			schemaFieldInfo3.fieldIndex = num;
			schemaFieldInfo3.fieldType = fieldByInternalName.FieldValueType;
			int num3 = listItem.GetColumnNumber(DataFormWebPart.NEWGROUPPREFIX + (group2 ? "2" : "1"), false);
			if (num3 < 0)
			{
				num3 = listItem.GetColumnNumber(groupName, false);
			}
			else
			{
				schemaFieldInfo3.realFieldName = DataFormWebPart.NEWGROUPPREFIX + (group2 ? "2" : "1");
			}
			if (num3 >= 0)
			{
				groupInfo = schemaFieldInfo3;
				schemaFieldInfo3.fieldIndex = num3;
			}
			schemaFieldInfo3.schemaIndex = generatedFields.Count;
			generatedFields.Add(schemaFieldInfo3.fieldName, schemaFieldInfo3);
			if (!string.IsNullOrEmpty(text))
			{
				groupName = text;
			}
			SchemaFieldInfo schemaFieldInfo4 = new SchemaFieldInfo(groupName + DataFormWebPart.FieldNameSeparator + (group2 ? "groupindex2" : "groupindex"), typeof(decimal));
			schemaFieldInfo4.realFieldName = text;
			schemaFieldInfo4.spField = fieldByInternalName;
			schemaFieldInfo4.virtualField = (group2 ? VirtualFieldType.GroupIndex2 : VirtualFieldType.GroupIndex);
			schemaFieldInfo4.fieldIndex = num;
			if (group2)
			{
				schemaFieldInfo4.fieldRenderer = new SPGroupIndex2FieldRenderWorker();
			}
			else
			{
				schemaFieldInfo4.fieldRenderer = new SPGroupIndexFieldRenderWorker();
			}
			schemaFieldInfo4.schemaIndex = generatedFields.Count;
			generatedFields.Add(schemaFieldInfo4.fieldName, schemaFieldInfo4);
			if (fieldByInternalName.IsDateTimeField)
			{
				SchemaFieldInfo schemaFieldInfo5 = new SchemaFieldInfo(groupName + DataFormWebPart.FieldNameSeparator + "groupdisp", typeof(string));
				schemaFieldInfo5.spField = fieldByInternalName;
				schemaFieldInfo5.fieldIndex = listItem.GetColumnNumber(fieldByInternalName.InternalName, false);
				if (schemaFieldInfo5.fieldIndex < 0)
				{
					schemaFieldInfo5.fieldIndex = listItem.GetColumnNumber(fieldByInternalName.InternalName + "#original", false);
				}
				schemaFieldInfo5.fieldRenderer = new SPDateTimeFieldRenderWorker(webpart);
				XsltListViewWebPart xsltListViewWebPart = webpart as XsltListViewWebPart;
				schemaFieldInfo5.bGroupDisp = xsltListViewWebPart != null && xsltListViewWebPart.ModernGroupInUTC;
				bool flag2 = true;
				bool flag3 = false;
				SPFieldDateTime spfieldDateTime = fieldByInternalName as SPFieldDateTime;
				if (spfieldDateTime != null)
				{
					flag3 = SPRelativeDateTime.isFriendlyDateTimeEnabled(spfieldDateTime);
					if (flag && !bHasExternalDataSource)
					{
						flag2 = spfieldDateTime.DisplayFormat == SPDateTimeFieldFormatType.DateOnly;
					}
				}
				if (!flag2 || flag3)
				{
					schemaFieldInfo5.virtualField = VirtualFieldType.DateOnly;
				}
				schemaFieldInfo5.schemaIndex = generatedFields.Count;
				generatedFields.Add(schemaFieldInfo5.fieldName, schemaFieldInfo5);
			}
		}

		// Token: 0x0601C11F RID: 114975 RVA: 0x0098E640 File Offset: 0x0098C840
		internal static bool IsSimpleType(Type type)
		{
			return type == null || type.IsPrimitive || type == typeof(SPFieldUrlValue) || type == typeof(string) || type == typeof(DateTime) || type == typeof(decimal) || type == typeof(Guid);
		}

		// Token: 0x0601C120 RID: 114976 RVA: 0x0098E6B8 File Offset: 0x0098C8B8
		internal static XmlDocument GetHierarchicalDocument(IHierarchicalDataSource ds)
		{
			BaseXmlDataSource baseXmlDataSource = ds as BaseXmlDataSource;
			if (baseXmlDataSource == null || !string.IsNullOrEmpty(baseXmlDataSource.XPath))
			{
				return DataFormWebPart.HierarchicalViewToXmlDocument(ds.GetHierarchicalView(string.Empty));
			}
			return baseXmlDataSource.GetXmlDocument();
		}

		// Token: 0x0601C121 RID: 114977 RVA: 0x0098E6F3 File Offset: 0x0098C8F3
		internal static XPathNavigator GetHierarchicalXPathNavigator(IHierarchicalDataSource ds)
		{
			return DataFormWebPart.GetHierarchicalDocument(ds).CreateNavigator();
		}

		// Token: 0x0601C122 RID: 114978 RVA: 0x0098E700 File Offset: 0x0098C900
		internal static XmlDocument HierarchicalViewToXmlDocument(HierarchicalDataSourceView hierView)
		{
			IHierarchicalEnumerable hierarchicalEnumerable = hierView.Select();
			List<XmlNode> list = null;
			XmlDocument xmlDocument = null;
			if (hierarchicalEnumerable is XmlHierarchicalEnumerable)
			{
				list = new List<XmlNode>();
				foreach (object obj in hierarchicalEnumerable)
				{
					IHierarchyData hierarchyData = (IHierarchyData)obj;
					XmlNode xmlNode = (XmlNode)hierarchyData.Item;
					if (xmlNode.OwnerDocument != null && xmlNode == xmlNode.OwnerDocument.DocumentElement)
					{
						return xmlNode.OwnerDocument;
					}
					if (xmlDocument == null)
					{
						xmlDocument = xmlNode.OwnerDocument;
					}
					list.Add(xmlNode);
				}
				xmlDocument.LoadXml("<dataRoot />");
				for (int i = 0; i < list.Count; i++)
				{
					xmlDocument.DocumentElement.AppendChild(list[i]);
				}
				return xmlDocument;
			}
			Hashtable hashtable = new Hashtable();
			xmlDocument = new XmlDocument();
			list = DataFormWebPart.HierarchicalDataToXmlHelper(hierarchicalEnumerable, xmlDocument, hashtable);
			if (list.Count == 1)
			{
				xmlDocument.AppendChild(list[0]);
			}
			else
			{
				xmlDocument.LoadXml("<dataRoot />");
				for (int j = 0; j < list.Count; j++)
				{
					xmlDocument.DocumentElement.AppendChild(list[j]);
				}
			}
			return xmlDocument;
		}

		// Token: 0x0601C123 RID: 114979 RVA: 0x0098E858 File Offset: 0x0098CA58
		private static List<XmlNode> HierarchicalDataToXmlHelper(IHierarchicalEnumerable hierData, XmlDocument parentDoc, Hashtable nameTable)
		{
			IEnumerator enumerator = hierData.GetEnumerator();
			List<XmlNode> list = new List<XmlNode>();
			Hashtable hashtable = nameTable;
			bool flag = false;
			while (enumerator.MoveNext())
			{
				if (flag)
				{
					hashtable = nameTable;
					flag = false;
				}
				IHierarchyData hierarchyData = hierData.GetHierarchyData(enumerator.Current);
				INavigateUIData navigateUIData = hierarchyData as INavigateUIData;
				PropertyDescriptor defaultProperty = TypeDescriptor.GetDefaultProperty(hierarchyData);
				string text;
				if (defaultProperty != null)
				{
					text = defaultProperty.GetValue(hierarchyData).ToString();
				}
				else
				{
					if (navigateUIData == null)
					{
						continue;
					}
					text = "NavigateUIData";
				}
				int num = text.IndexOf(':');
				string text2 = string.Empty;
				string text3 = text;
				string text4 = string.Empty;
				if (num > -1)
				{
					text2 = text.Substring(0, num);
					text3 = text.Substring(num + 1);
				}
				PropertyDescriptorCollection propertyDescriptorCollection = TypeDescriptor.GetProperties(hierarchyData);
				for (int i = 0; i < propertyDescriptorCollection.Count; i++)
				{
					PropertyDescriptor propertyDescriptor = propertyDescriptorCollection[i];
					string text5 = propertyDescriptor.Name;
					num = text5.IndexOf(':');
					string text6 = string.Empty;
					if (num > -1)
					{
						text6 = text5.Substring(num + 1);
						text5 = text5.Substring(0, num);
					}
					if (string.Compare(text5, "xmlns", StringComparison.Ordinal) == 0)
					{
						string text7 = propertyDescriptor.GetValue(hierarchyData).ToString();
						if (!hashtable.Contains(text6) || !(text7 == (string)hashtable[text6]))
						{
							if (!flag)
							{
								hashtable = (Hashtable)nameTable.Clone();
								flag = true;
							}
							if (hashtable.Contains(text6))
							{
								hashtable.Remove(text6);
							}
							hashtable.Add(text6, text7);
						}
					}
				}
				text4 = (string)hashtable[text2];
				if (text3.Length != 0)
				{
					XmlNode xmlNode;
					if (text3.Substring(0, 1) == "#")
					{
						xmlNode = parentDoc.CreateNode(XmlNodeType.CDATA, text2, text3, text4);
						for (int j = 0; j < propertyDescriptorCollection.Count; j++)
						{
							PropertyDescriptor propertyDescriptor2 = propertyDescriptorCollection[j];
							if (propertyDescriptor2.Name.Length >= 6 && propertyDescriptor2.Name.Substring(0, 6) == "#Value")
							{
								xmlNode.Value = propertyDescriptor2.GetValue(hierarchyData).ToString();
							}
						}
					}
					else
					{
						xmlNode = parentDoc.CreateNode(XmlNodeType.Element, text2, text3, text4);
						XmlElement xmlElement = (XmlElement)xmlNode;
						ISPHierarchyData isphierarchyData = hierarchyData as ISPHierarchyData;
						if (isphierarchyData != null)
						{
							isphierarchyData.AddAttributes(parentDoc, ref xmlElement);
						}
						else if (navigateUIData != null)
						{
							if (navigateUIData.Name != null)
							{
								XmlAttribute xmlAttribute = parentDoc.CreateNode(XmlNodeType.Attribute, "Name", null) as XmlAttribute;
								xmlAttribute.Value = navigateUIData.Name;
								xmlElement.SetAttributeNode(xmlAttribute);
							}
							if (navigateUIData.Value != null)
							{
								XmlAttribute xmlAttribute = parentDoc.CreateNode(XmlNodeType.Attribute, "Value", null) as XmlAttribute;
								xmlAttribute.Value = navigateUIData.Value;
								xmlElement.SetAttributeNode(xmlAttribute);
							}
							if (navigateUIData.NavigateUrl != null)
							{
								XmlAttribute xmlAttribute = parentDoc.CreateNode(XmlNodeType.Attribute, "NavigateUrl", null) as XmlAttribute;
								xmlAttribute.Value = navigateUIData.NavigateUrl;
								xmlElement.SetAttributeNode(xmlAttribute);
							}
							if (navigateUIData.Description != null)
							{
								XmlAttribute xmlAttribute = parentDoc.CreateNode(XmlNodeType.Attribute, "Description", null) as XmlAttribute;
								xmlAttribute.Value = navigateUIData.Description;
								xmlElement.SetAttributeNode(xmlAttribute);
							}
						}
						else
						{
							propertyDescriptorCollection = TypeDescriptor.GetProperties(hierarchyData);
							for (int k = 0; k < propertyDescriptorCollection.Count; k++)
							{
								PropertyDescriptor propertyDescriptor3 = propertyDescriptorCollection[k];
								if (propertyDescriptor3.Name.Length >= 5 && propertyDescriptor3.Name.Substring(0, 5) == "#Text")
								{
									XmlNode xmlNode2 = parentDoc.CreateNode(XmlNodeType.Text, propertyDescriptor3.Name, null);
									xmlNode2.Value = propertyDescriptor3.GetValue(hierarchyData).ToString();
									xmlNode.AppendChild(xmlNode2);
								}
								else if (propertyDescriptor3.Name.Length >= 1 && !(propertyDescriptor3.Name.Substring(0, 1) == "#"))
								{
									string text8 = propertyDescriptor3.Name;
									num = text8.IndexOf(':');
									string text9 = string.Empty;
									if (num > -1)
									{
										text9 = text8.Substring(0, num);
										text8 = text8.Substring(num + 1);
									}
									if ((text9.Length <= 0 || !(text9 == "xmlns")) && (text9.Length != 0 || !(text8 == "xmlns")))
									{
										string text10 = (string)hashtable[text9];
										XmlAttribute xmlAttribute2 = parentDoc.CreateNode(XmlNodeType.Attribute, text9, text8, text10) as XmlAttribute;
										xmlAttribute2.Value = propertyDescriptor3.GetValue(hierarchyData).ToString();
										xmlElement.SetAttributeNode(xmlAttribute2);
									}
								}
							}
						}
					}
					if (hierarchyData.HasChildren)
					{
						List<XmlNode> list2 = DataFormWebPart.HierarchicalDataToXmlHelper(hierarchyData.GetChildren(), parentDoc, hashtable);
						for (int l = 0; l < list2.Count; l++)
						{
							xmlNode.AppendChild(list2[l]);
						}
					}
					list.Add(xmlNode);
				}
			}
			return list;
		}

		// Token: 0x0601C124 RID: 114980 RVA: 0x0098ED58 File Offset: 0x0098CF58
		private string UTF8toUnicode(string utf8String)
		{
			string empty = string.Empty;
			if (utf8String.Length == 0)
			{
				return empty;
			}
			byte[] array = new byte[utf8String.Length];
			for (int i = 0; i < utf8String.Length; i++)
			{
				array[i] = (byte)utf8String[i];
			}
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			return utf8Encoding.GetString(array);
		}

		// Token: 0x0601C125 RID: 114981 RVA: 0x0098EDAC File Offset: 0x0098CFAC
		public static XPathNavigator ConstructXPathNavigator(IEnumerable dataEnumeration, ArrayList attributes, string dataCollectionName, string dataItemName)
		{
			return new TabularListNavigator(dataEnumeration, attributes, dataCollectionName, dataItemName);
		}

		// Token: 0x0601C126 RID: 114982 RVA: 0x0098EDC4 File Offset: 0x0098CFC4
		public static Control FindControlInNamingContainerStack(Control control, string controlId)
		{
			if (control == null || string.IsNullOrEmpty(controlId))
			{
				return null;
			}
			Control control2 = null;
			for (Control control3 = ((control is INamingContainer) ? control : control.NamingContainer); control3 != null; control3 = control3.NamingContainer)
			{
				control2 = control3.FindControl(controlId);
				if (control2 != null)
				{
					break;
				}
			}
			return control2;
		}

		// Token: 0x0601C127 RID: 114983 RVA: 0x0098EE0A File Offset: 0x0098D00A
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual void RaiseCallbackEvent(string eventArgument)
		{
			this.eventArgument = eventArgument;
		}

		// Token: 0x0601C128 RID: 114984 RVA: 0x0098EE13 File Offset: 0x0098D013
		protected virtual void SetDataSourceProperties()
		{
		}

		// Token: 0x0601C129 RID: 114985 RVA: 0x0098EE18 File Offset: 0x0098D018
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public virtual string GetCallbackResult()
		{
			if (string.Compare(this.eventArgument, 0, "__filter", 0, 8, StringComparison.Ordinal) == 0)
			{
				string text = this.eventArgument.Substring(10, this.eventArgument.Length - 11);
				return this.DoCallBackFilters(text);
			}
			if (string.Compare(this.eventArgument, 0, "__fetchData", 0, 8, StringComparison.Ordinal) == 0)
			{
				StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
				HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
				this.AsyncRefresh = false;
				this.InitialAsyncDataFetch = false;
				this.EnsureChildControls();
				this.RenderControl(htmlTextWriter);
				return stringWriter.ToString();
			}
			return string.Empty;
		}

		// Token: 0x0601C12A RID: 114986 RVA: 0x0098EEB0 File Offset: 0x0098D0B0
		public void InvalidateView()
		{
			this.ForceTransformRerun();
			this.EnsureChildControls();
		}

		// Token: 0x0601C12B RID: 114987 RVA: 0x0098EEC0 File Offset: 0x0098D0C0
		internal static string UpdateRootFolderQuery(string queryString, SPResourcePath rootFolder)
		{
			if (!SPResourcePath.IsNullOrEmpty(rootFolder))
			{
				int num = queryString.IndexOf("<Where>", StringComparison.OrdinalIgnoreCase);
				int num2 = queryString.IndexOf("</Where>", StringComparison.OrdinalIgnoreCase);
				if (num2 > num && num >= 0)
				{
					queryString = queryString.Substring(0, num) + queryString.Substring(num2 + "</Where>".Length);
				}
				queryString = queryString + "<Where><Eq><FieldRef Name=\"FileRef\"/><Value Type=\"Text\">" + rootFolder.DecodedUrl + "</Value></Eq></Where>";
			}
			return queryString;
		}

		// Token: 0x0601C12C RID: 114988 RVA: 0x0098EF34 File Offset: 0x0098D134
		private string DoCallBackFilters(string filterStr)
		{
			char c = ' ';
			string text = string.Empty;
			string text2 = string.Empty;
			int num = filterStr.LastIndexOf(c);
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			int num2 = currentCulture.LCID;
			this._forAJAXDropDown = true;
			string text3 = null;
			if (num > 0)
			{
				text3 = filterStr.Substring(num + 1, filterStr.Length - num - 1);
				if (this.UniqueID != text3)
				{
					Control control = null;
					Control control2 = this.Parent;
					while (control2 != null)
					{
						control = control2.FindControl(text3);
						if (control == null)
						{
							control2 = control2.NamingContainer;
						}
						else
						{
							IL_0095:
							while (control != null && control != this && !(control is DataFormWebPart))
							{
								control = control.Parent;
							}
							if (control != this && control != null)
							{
								DataFormWebPart dataFormWebPart = control as DataFormWebPart;
								dataFormWebPart.RaiseCallbackEvent("__filter={" + filterStr + "}");
								return dataFormWebPart.GetCallbackResult();
							}
							goto IL_00D8;
						}
					}
					goto IL_0095;
				}
				IL_00D8:
				filterStr = filterStr.Substring(0, num);
			}
			num = filterStr.LastIndexOf(c);
			if (num > 0)
			{
				text2 = filterStr.Substring(num + 1, filterStr.Length - num - 1);
				if (text2.IndexOf(':') > 0)
				{
					text2 = text2.Substring(text2.IndexOf(':') + 1);
				}
				int num3;
				if ((num3 = text2.IndexOf(';')) > 0)
				{
					try
					{
						num2 = Convert.ToInt32(text2.Substring(num3 + 1), CultureInfo.InvariantCulture);
					}
					catch (FormatException)
					{
					}
					catch (OverflowException)
					{
					}
					if (num2 <= 0)
					{
						num2 = currentCulture.LCID;
					}
					text2 = text2.Substring(0, num3);
				}
				text2 = text2.ToLower(currentCulture);
				if (text2 == "int" || text2 == "float" || text2 == "double")
				{
					text2 = "number";
				}
				filterStr = filterStr.Substring(0, num);
			}
			num = filterStr.LastIndexOf(c);
			if (num > 0)
			{
				text = filterStr.Substring(num + 1, filterStr.Length - num - 1);
				filterStr = filterStr.Substring(0, num);
			}
			string text4 = string.Empty;
			bool flag = this.FilterOperations.ContainsKey(text);
			bool flag2 = text2.ToLower(currentCulture) == "datetime";
			string text5 = text;
			if (text5.StartsWith("@"))
			{
				text5 = text5.Substring(1);
			}
			this._adhocFilterName = text5;
			SPDataSource spdataSource = this.DataSource as SPDataSource;
			if (this.DscText == null)
			{
				if (spdataSource != null)
				{
					this.ApplyFilters();
				}
				this.ApplyDistinctFilterForCallback(text);
			}
			if (spdataSource != null)
			{
				string text6 = string.Empty;
				string selectCommand = spdataSource.SelectCommand;
				try
				{
					DataFormDdwRuntime dataFormDdwRuntime = new DataFormDdwRuntime();
					dataFormDdwRuntime.Wp = this;
					SPQuery spquery = new SPQuery();
					string text7 = DataFormWebPart.GetFilterQuery(this, selectCommand);
					string text8 = "1";
					string text9 = string.Empty;
					if (spdataSource.List.HasExternalDataSource)
					{
						text8 = int.MaxValue.ToString(CultureInfo.InvariantCulture);
						text9 = this.view.Method;
						text7 = text7 + "<OrderBy><FieldRef Name=\"" + text5 + "\"/></OrderBy>";
					}
					string text10;
					if (spdataSource != null && spdataSource.IncludeRootFolder)
					{
						text10 = "<View IncludeRootFolder=\"TRUE\">";
					}
					else
					{
						text10 = "<View>";
					}
					string text11 = text10;
					text10 = string.Concat(new string[]
					{
						text11,
						"<Query>",
						text7,
						"</Query><ViewFields><FieldRef Name='",
						SPHttpUtility.HtmlEncode(text5),
						"'/></ViewFields><RowLimit> ",
						text8,
						"</RowLimit><ViewHeader><Fields><Field/></Fields></ViewHeader><ViewBody/><ViewFooter/><ViewEmpty><Fields><Field/></Fields></ViewEmpty>",
						text9,
						"</View>"
					});
					spquery.ViewXml = text10;
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<SELECT>");
					this.AddOptionTag(stringBuilder, dataFormDdwRuntime, text3, text, flag);
					string text12 = string.Empty;
					string text13 = string.Empty;
					if (spdataSource.List != null && spdataSource.List.HasExternalDataSource)
					{
						stringBuilder.Append(SPExternalList.RenderFilterOptions(spquery, base.Web, this.SPList, text, dataFormDdwRuntime, text3, false));
					}
					else
					{
						base.Web.Request.SetVar(base.Web.Url, "Filter", "1");
						base.Web.Request.SetVar(base.Web.Url, "FilterOnly", "1");
						text6 = this.SPList.RenderAsHtml(spquery);
						int num4 = -1;
						int i = text6.IndexOf("</OPTION", num4 + 1);
						if (i == -1)
						{
							return string.Empty;
						}
						for (i = text6.IndexOf("<OPTION", i + 1); i >= 0; i = text6.IndexOf("<OPTION", i + 1))
						{
							int num5 = text6.IndexOf('"', i);
							int num6 = text6.IndexOf('"', num5 + 1);
							if (num5 > 0 && num6 > num5)
							{
								text12 = text6.Substring(num5 + 1, num6 - num5 - 1);
							}
							num5 = text6.IndexOf('>', num6 + 1);
							num6 = text6.IndexOf('<', num5);
							if (num6 > num5 && num5 > 0)
							{
								text13 = text6.Substring(num5 + 1, num6 - num5 - 1);
							}
							if (text5 == "_ModerationStatus")
							{
								text12 = text13;
							}
							DataFormWebPart.AddOptionTag(stringBuilder, dataFormDdwRuntime, text3, text, flag, text13, text12, false);
						}
					}
					stringBuilder.Append("</SELECT>");
					return stringBuilder.ToString();
				}
				catch (Exception)
				{
				}
			}
			if (string.IsNullOrEmpty(text4))
			{
				XmlDocument xmlDocument;
				XmlNode xmlNode;
				if (!this.GetNodeRowsVariable(out xmlDocument, out xmlNode))
				{
					return "";
				}
				if (xmlNode == null || xmlNode.Attributes["select"] == null)
				{
					return "";
				}
				text4 = xmlNode.Attributes["select"].Value;
				if (string.IsNullOrEmpty(text))
				{
					num = text4.LastIndexOf('/');
					if (num > 0)
					{
						text = text4.Substring(num + 1, text4.Length - num - 1);
					}
				}
			}
			string text14 = text;
			if (flag2)
			{
				text14 = "ddwrt:DateTimeTick(" + text + ")";
			}
			this._cachedXSL = string.Format(CultureInfo.InvariantCulture, DataFormWebPart.wzDoCallBackFiltersXSL, new object[]
			{
				text2,
				text,
				flag ? "1" : "",
				num2,
				text4,
				text14
			}) + DataFormWebPart.wzDoCallBackFiltersXSL2;
			this._customizedXsl = null;
			this._bypassXSLCache = true;
			this.SetDataSourceProperties();
			this.PrepareAndPerformTransform();
			this._forAJAXDropDown = false;
			return DataFormWebPart.EscapeEncode(this._partContent, false);
		}

		// Token: 0x0601C12D RID: 114989 RVA: 0x0098F5E0 File Offset: 0x0098D7E0
		internal static string GetFilterQuery(DataFormWebPart webPart, string selectCommand)
		{
			string text = string.Empty;
			int num = selectCommand.IndexOf(DataFormWebPart.RequiredWherePrefix, StringComparison.OrdinalIgnoreCase);
			int num2 = selectCommand.IndexOf(DataFormWebPart.RequiredWhereSuffix, StringComparison.OrdinalIgnoreCase);
			if (num >= 0 && num2 > num)
			{
				text = selectCommand.Substring(num, num2 - num + DataFormWebPart.RequiredWhereSuffix.Length);
			}
			webPart.ResolveParameterBindingsToParameterValues(false);
			SortedList<string, object> sortedList = new SortedList<string, object>();
			foreach (object obj in webPart.ParameterValues.Collection)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				sortedList.Add((string)dictionaryEntry.Key, dictionaryEntry.Value);
			}
			text = SPDataSourceView.ReplaceCAMLParametersWithValues(sortedList, text, webPart);
			return text;
		}

		// Token: 0x0601C12E RID: 114990 RVA: 0x0098F6B4 File Offset: 0x0098D8B4
		internal void AddOptionTag(StringBuilder sb, DataFormDdwRuntime runtime, string guidStr, string fieldName, bool filterInUse)
		{
			string text = "NotUTF8;__filter={" + DataFormWebPart.EscapeEncode(fieldName) + "=##dvt_all##}";
			sb.Append("<OPTION href=\"");
			if (!string.IsNullOrEmpty(guidStr) && guidStr != this.UniqueID)
			{
				sb.Append("__doPostBack('");
				sb.Append(guidStr);
				sb.Append("','");
				sb.Append(text);
				sb.Append("')");
			}
			else
			{
				sb.Append(runtime.GenFireServerEvent(text));
			}
			sb.Append("\">");
			if (filterInUse)
			{
				sb.Append("1");
			}
			sb.Append("</OPTION>");
		}

		// Token: 0x0601C12F RID: 114991 RVA: 0x0098F768 File Offset: 0x0098D968
		internal static void AddOptionTag(StringBuilder sb, DataFormDdwRuntime runtime, string guidStr, string fieldName, bool filterInUse, string fieldValue, string hrefValue, bool clientRender)
		{
			if (!string.IsNullOrEmpty(fieldValue))
			{
				sb.Append("<OPTION");
				if (!clientRender)
				{
					string text = string.Concat(new string[]
					{
						"NotUTF8;__filter={",
						DataFormWebPart.EscapeEncode(fieldName),
						"=",
						DataFormWebPart.EscapeEncode(hrefValue),
						"}"
					});
					sb.Append(" href=\"");
					if (!string.IsNullOrEmpty(guidStr) && guidStr != runtime.wp.UniqueID)
					{
						sb.Append("__doPostBack('");
						sb.Append(guidStr);
						sb.Append("','");
						sb.Append(text);
						sb.Append("')");
					}
					else
					{
						sb.Append(runtime.GenFireServerEvent(text));
					}
					sb.Append("\"");
				}
				else
				{
					sb.Append(" value=\"");
					sb.Append(DataFormWebPart.EscapeEncodeDisplayName(fieldValue));
					sb.Append("\"");
				}
				if (filterInUse && ((DataFormWebPart)runtime.wp).FilterOperations.ContainsKey(fieldName) && string.Compare(hrefValue, ((DataFormWebPart)runtime.wp).FilterOperations[fieldName].FilterValue, StringComparison.Ordinal) == 0)
				{
					sb.Append(" selected");
				}
				sb.Append(">");
				sb.Append(DataFormWebPart.EscapeEncodeDisplayName(fieldValue));
				sb.Append("</OPTION>");
			}
		}

		// Token: 0x04017629 RID: 95785
		internal const string FilterConsumerInterfaceId = "DFWP Filter Consumer ID";

		// Token: 0x0401762A RID: 95786
		internal const string RowProviderInterfaceId = "DFWP Row Provider ID";

		// Token: 0x0401762B RID: 95787
		internal const string ParamsInConsumerInterfaceId = "DFWP Parameter Consumer ID";

		// Token: 0x0401762C RID: 95788
		internal const string ErrorMessageCssClass = "ms-vb";

		// Token: 0x0401762D RID: 95789
		internal const string DVTSORTFIELD = "dvt_sortfield";

		// Token: 0x0401762E RID: 95790
		internal const string DVT_SORTDIR = "dvt_sortdir";

		// Token: 0x0401762F RID: 95791
		internal const string DVT_SORTQUERYSTRING = "dvt_sortquerystring";

		// Token: 0x04017630 RID: 95792
		internal const string ROOTFOLDER = "RootFolder";

		// Token: 0x04017631 RID: 95793
		internal const string FOLDERCTID = "FolderCTID";

		// Token: 0x04017632 RID: 95794
		internal const string PAGEVIEW = "PageView";

		// Token: 0x04017633 RID: 95795
		internal const string SHOWWEBPART = "ShowWebPart";

		// Token: 0x04017634 RID: 95796
		internal const string SHOWINGRID = "ShowInGrid";

		// Token: 0x04017635 RID: 95797
		internal const string MEMBERSHIPGRROUPID = "MembershipGroupId";

		// Token: 0x04017636 RID: 95798
		private const string ParamValuesLookupString = "ParamValues";

		// Token: 0x04017637 RID: 95799
		private const string NoFilterFieldString = "NoFilterField";

		// Token: 0x04017638 RID: 95800
		private const string FilterOperationsLookupString = "FilterOperations";

		// Token: 0x04017639 RID: 95801
		private const string ConnectionDictionaryString = "CoonnectionDictionary";

		// Token: 0x0401763A RID: 95802
		private const string IntermediateFormActionsString = "IntermediateFormActions";

		// Token: 0x0401763B RID: 95803
		private const string OriginalValuesString = "OriginalValues";

		// Token: 0x0401763C RID: 95804
		private const string LastRefreshTimeString = "LastRefreshTime";

		// Token: 0x0401763D RID: 95805
		private const string NewHierarchicalInsertContextToken = "[new]";

		// Token: 0x0401763E RID: 95806
		private const string FlatDataRowXPath = "/dsQueryResponse/*/Row";

		// Token: 0x0401763F RID: 95807
		private const int DayInSeconds = 86400;

		// Token: 0x04017640 RID: 95808
		private const string FormParamString = "_form_";

		// Token: 0x04017641 RID: 95809
		private const string OpStringUpdate = "u";

		// Token: 0x04017642 RID: 95810
		private const string OpStringInsert = "i";

		// Token: 0x04017643 RID: 95811
		private const string OpStringDelete = "d";

		// Token: 0x04017644 RID: 95812
		internal const string ORIGINALDATETIMESUFFIC = "#original";

		// Token: 0x04017645 RID: 95813
		private Guid _listId = Guid.Empty;

		// Token: 0x04017646 RID: 95814
		private int _viewid;

		// Token: 0x04017647 RID: 95815
		private PAGETYPE _pagetype = PAGETYPE.PAGE_NORMALVIEW;

		// Token: 0x04017648 RID: 95816
		private CloneableHashTable _hashTable = new CloneableHashTable();

		// Token: 0x04017649 RID: 95817
		private NameValueCollection toolbarTrimmedRibbonIds;

		// Token: 0x0401764A RID: 95818
		internal SPView view;

		// Token: 0x0401764B RID: 95819
		private static readonly object EventDataBound = new object();

		// Token: 0x0401764C RID: 95820
		internal static readonly char FieldNameSeparator = '.';

		// Token: 0x0401764D RID: 95821
		private static Regex _runatCheck;

		// Token: 0x0401764E RID: 95822
		internal string _partContent;

		// Token: 0x0401764F RID: 95823
		internal ListViewRenderer _listView;

		// Token: 0x04017650 RID: 95824
		private static string[] VariantTypeToFieldType = new string[]
		{
			SPFieldType.Text.ToString(),
			SPFieldType.Text.ToString(),
			SPFieldType.Text.ToString(),
			SPFieldType.Text.ToString(),
			SPFieldType.Text.ToString(),
			SPFieldType.Number.ToString(),
			SPFieldType.Text.ToString(),
			SPFieldType.DateTime.ToString(),
			SPFieldType.Text.ToString(),
			SPFieldType.Text.ToString(),
			SPFieldType.Error.ToString(),
			SPFieldType.Boolean.ToString()
		};

		// Token: 0x04017651 RID: 95825
		protected string[] _assemblyReferences = new string[] { "<%@ Register TagPrefix=\"SharePoint\" Namespace=\"Microsoft.Sharepoint.WebControls\" Assembly=\"Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>", "<%@ Register TagPrefix=\"GroupBoard\" Namespace=\"Microsoft.SharePoint.Applications.GroupBoard.WebControls\" Assembly=\"Microsoft.SharePoint, Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c\" %>" };

		// Token: 0x04017652 RID: 95826
		internal static bool XSL_DEBUGGING_ENABLED;

		// Token: 0x04017653 RID: 95827
		protected string _xsl;

		// Token: 0x04017654 RID: 95828
		private string _xslLink;

		// Token: 0x04017655 RID: 95829
		private string _adhocFilterName;

		// Token: 0x04017656 RID: 95830
		internal string _cachedXSL;

		// Token: 0x04017657 RID: 95831
		internal string _paramBindings = string.Empty;

		// Token: 0x04017658 RID: 95832
		internal string _noDefaultStyle = string.Empty;

		// Token: 0x04017659 RID: 95833
		internal ParameterNameValueHashtable _postbackParams;

		// Token: 0x0401765A RID: 95834
		private string _dscText;

		// Token: 0x0401765B RID: 95835
		private string _datafields;

		// Token: 0x0401765C RID: 95836
		private bool _cacheXslStorage = true;

		// Token: 0x0401765D RID: 95837
		private bool _cacheDataSource;

		// Token: 0x0401765E RID: 95838
		internal byte[] _customizedXsl;

		// Token: 0x0401765F RID: 95839
		private int _cacheXslTimeOut;

		// Token: 0x04017660 RID: 95840
		private DateTime _xslLinkTime;

		// Token: 0x04017661 RID: 95841
		private byte _xslFileLevel;

		// Token: 0x04017662 RID: 95842
		private bool _xslFileHashUptodate;

		// Token: 0x04017663 RID: 95843
		private string _webPartHashKey;

		// Token: 0x04017664 RID: 95844
		private bool _useSQLDataSourcePaging = true;

		// Token: 0x04017665 RID: 95845
		private int _pageSize = -1;

		// Token: 0x04017666 RID: 95846
		private string _dataSourceID = string.Empty;

		// Token: 0x04017667 RID: 95847
		internal IDataSource _dataSource;

		// Token: 0x04017668 RID: 95848
		private string _dataSourcesString = string.Empty;

		// Token: 0x04017669 RID: 95849
		private DataSourceCollection _dataSources;

		// Token: 0x0401766A RID: 95850
		private bool _requiresDataBinding = true;

		// Token: 0x0401766B RID: 95851
		private bool _connected;

		// Token: 0x0401766C RID: 95852
		private string _sampleData;

		// Token: 0x0401766D RID: 95853
		private bool _showWithSampleData;

		// Token: 0x0401766E RID: 95854
		private string _viewContentTypeId;

		// Token: 0x0401766F RID: 95855
		internal XPathNavigator _dataNavigator;

		// Token: 0x04017670 RID: 95856
		private bool _asyncRefresh;

		// Token: 0x04017671 RID: 95857
		private bool _manualRefresh;

		// Token: 0x04017672 RID: 95858
		private bool _autoRefresh;

		// Token: 0x04017673 RID: 95859
		private int _autoRefreshInterval = 60;

		// Token: 0x04017674 RID: 95860
		private bool _editMode;

		// Token: 0x04017675 RID: 95861
		protected Hashtable _nameValuesFromClick = new Hashtable();

		// Token: 0x04017676 RID: 95862
		protected Hashtable _fieldNameXPaths = new Hashtable();

		// Token: 0x04017677 RID: 95863
		protected DataTable _rowData;

		// Token: 0x04017678 RID: 95864
		protected int _rowProviderConnectedCount;

		// Token: 0x04017679 RID: 95865
		protected bool _fireInitialRow = true;

		// Token: 0x0401767B RID: 95867
		private PropertyDescriptorCollection _rowSchema;

		// Token: 0x0401767C RID: 95868
		protected Collection<IWebPartParameters> _connectedFilterProviders = new Collection<IWebPartParameters>();

		// Token: 0x0401767D RID: 95869
		protected Collection<IDictionary> _receivedFilterData = new Collection<IDictionary>();

		// Token: 0x0401767E RID: 95870
		private PropertyDescriptorCollection _filterSchema;

		// Token: 0x0401767F RID: 95871
		protected Collection<IWebPartParameters> _connectedParametersProviders = new Collection<IWebPartParameters>();

		// Token: 0x04017680 RID: 95872
		protected Collection<IDictionary> _receivedParametersData = new Collection<IDictionary>();

		// Token: 0x04017681 RID: 95873
		private PropertyDescriptorCollection _parametersSchema;

		// Token: 0x04017682 RID: 95874
		protected bool _viewClicked;

		// Token: 0x04017683 RID: 95875
		protected bool _deferredXSLTBecauseOfConnections;

		// Token: 0x04017684 RID: 95876
		protected bool _onLoadFired;

		// Token: 0x04017685 RID: 95877
		protected bool _deferParamBinding;

		// Token: 0x04017686 RID: 95878
		private bool _rowNotReady;

		// Token: 0x04017687 RID: 95879
		private bool _dataSourceFromControl;

		// Token: 0x04017688 RID: 95880
		protected bool _bypassXSLCache;

		// Token: 0x04017689 RID: 95881
		private bool _forAJAXDropDown;

		// Token: 0x0401768A RID: 95882
		private OrderedDictionary _dataBindingsById;

		// Token: 0x0401768B RID: 95883
		private OrderedDictionary _dataBindingsByKey;

		// Token: 0x0401768C RID: 95884
		private OrderedDictionary _changedKeys;

		// Token: 0x0401768D RID: 95885
		private List<DataFormWebPart.DataBindingInfo> _insertBindings;

		// Token: 0x0401768E RID: 95886
		private Dictionary<string, SPContext> _formContexts;

		// Token: 0x0401768F RID: 95887
		private bool _insertFieldChanged;

		// Token: 0x04017690 RID: 95888
		private XmlNamespaceManager _namespaceManager;

		// Token: 0x04017691 RID: 95889
		private bool? _validatorsAreValid;

		// Token: 0x04017692 RID: 95890
		private ValidatorCollection _validators;

		// Token: 0x04017693 RID: 95891
		private bool formUrlInitialized;

		// Token: 0x04017694 RID: 95892
		internal SPList _splist;

		// Token: 0x04017695 RID: 95893
		private string _listUrl;

		// Token: 0x04017696 RID: 95894
		private string _listDisplayName;

		// Token: 0x04017697 RID: 95895
		private Dictionary<string, FilterOperation> savedFilterOperations;

		// Token: 0x04017698 RID: 95896
		private ParameterCollection _sqlSelectParameters;

		// Token: 0x04017699 RID: 95897
		private string _schemaXml = string.Empty;

		// Token: 0x0401769A RID: 95898
		private string _xmlDefinitionLink = string.Empty;

		// Token: 0x0401769B RID: 95899
		internal bool xmlDefinitionUpdated;

		// Token: 0x0401769C RID: 95900
		internal XmlNode _viewXml;

		// Token: 0x0401769D RID: 95901
		public static readonly string EXCLUDESUFFIX = ".no";

		// Token: 0x0401769E RID: 95902
		private bool canHaveServerControls;

		// Token: 0x0401769F RID: 95903
		private DataFormWebPart.PostbackTarget _postBackTarget;

		// Token: 0x040176A0 RID: 95904
		internal bool _asyncDataFetch;

		// Token: 0x040176A1 RID: 95905
		internal bool _asyncDelayed;

		// Token: 0x040176A2 RID: 95906
		internal string dfwpWPQual;

		// Token: 0x040176A3 RID: 95907
		private string dfwpWPDiv;

		// Token: 0x040176A4 RID: 95908
		private string sCallBackFunctionInvocation;

		// Token: 0x040176A5 RID: 95909
		private SPContext _itemContext;

		// Token: 0x040176A6 RID: 95910
		private bool showToolbarWithRibbon;

		// Token: 0x040176A7 RID: 95911
		private string toolbar;

		// Token: 0x040176A8 RID: 95912
		private bool calledForceDataBind;

		// Token: 0x040176A9 RID: 95913
		private bool deferXsltTransform = true;

		// Token: 0x040176AA RID: 95914
		internal static ReaderWriterLock fileHashLock = new ReaderWriterLock();

		// Token: 0x040176AB RID: 95915
		private Exception webPartException;

		// Token: 0x040176AC RID: 95916
		private ArgumentClassWrapper m_arc;

		// Token: 0x040176AD RID: 95917
		internal static string s_EmptyStyleSheet = "<xsl:stylesheet xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" version=\"1.0\"/>";

		// Token: 0x040176AE RID: 95918
		internal static string s_EmptyStyleSheetHashKey = "1";

		// Token: 0x040176AF RID: 95919
		internal static Guid BaseGuid = new Guid("0806B39C-31BA-11DC-BB0E-B8E555D89593");

		// Token: 0x040176B0 RID: 95920
		internal static Dictionary<string, BaseXsltInfo> _baseXsltInfo = new Dictionary<string, BaseXsltInfo>();

		// Token: 0x040176B1 RID: 95921
		internal static object g_Lock = new object();

		// Token: 0x040176B2 RID: 95922
		internal static readonly Action<XmlWriterSettings, bool> doNotEscapeUriAttributesSetter = DataFormWebPart.GetDoNotEscapeAttributesSetter();

		// Token: 0x040176B3 RID: 95923
		private XmlDocument emptyXmlDoc;

		// Token: 0x040176B4 RID: 95924
		protected Guid webId = Guid.Empty;

		// Token: 0x040176B5 RID: 95925
		internal SPWeb curWeb;

		// Token: 0x040176B6 RID: 95926
		internal DataFormDdwRuntime _runtime;

		// Token: 0x040176B7 RID: 95927
		internal static readonly string DVT_FIRSTROW = "dvt_firstrow";

		// Token: 0x040176B8 RID: 95928
		internal static readonly string DVT_NEXTPAGEDATA = "dvt_nextpagedata";

		// Token: 0x040176B9 RID: 95929
		internal static readonly string DVT_PREVPAGEDATA = "dvt_prevpagedata";

		// Token: 0x040176BA RID: 95930
		internal static readonly string DVT_STARTPOSITION = "dvt_startposition";

		// Token: 0x040176BB RID: 95931
		internal static readonly string DVT_FILTERLINK = "FilterLink";

		// Token: 0x040176BC RID: 95932
		internal static readonly string DVT_ROWCOUNT = "dvt_RowCount";

		// Token: 0x040176BD RID: 95933
		internal static readonly string AGGREGATEPREFIX = "__Aggr#";

		// Token: 0x040176BE RID: 95934
		internal static readonly string COUNTPREFIX = "__Count#";

		// Token: 0x040176BF RID: 95935
		internal static readonly string NEWGROUPPREFIX = "__AggrNewID#";

		// Token: 0x040176C0 RID: 95936
		internal static readonly string GROUPCOLPREFIX = "__GroupCol#";

		// Token: 0x040176C1 RID: 95937
		internal static readonly string STARTPARAMBINDINGS = "<ParameterBindings>";

		// Token: 0x040176C2 RID: 95938
		internal static readonly string ENDPARAMBINDINGS = "</ParameterBindings>";

		// Token: 0x040176C3 RID: 95939
		private bool _bParameterBindingResolved;

		// Token: 0x040176C4 RID: 95940
		internal Parameter pageParam;

		// Token: 0x040176C5 RID: 95941
		internal Parameter prevPageParam;

		// Token: 0x040176C6 RID: 95942
		internal Parameter rowCountParam;

		// Token: 0x040176C7 RID: 95943
		internal string _rootFolder;

		// Token: 0x040176C8 RID: 95944
		private static Guid s_guidUseSPResourcePath = new Guid("{157fd504-0037-4801-a752-c4911ffd83c1}");

		// Token: 0x040176C9 RID: 95945
		private static Guid s_guidUseRightFieldRenderer = new Guid("{07524F75-4F6A-4C52-B11B-5AD0B06CD3B2}");

		// Token: 0x040176CA RID: 95946
		private static Guid s_guidReturnIfNewField = new Guid("{82CD0591-CB1E-4A97-8BC6-75E2AD605D14}");

		// Token: 0x040176CB RID: 95947
		internal static Guid s_guidSendOriginalValueKillSwitch = new Guid("{8C22AEAE-E33E-4411-A0FF-B669DC2E8E04}");

		// Token: 0x040176CC RID: 95948
		private static Guid s_guidSendModfiiedOriginalKillSwitch = new Guid("{B28D1976-5963-45D5-BBB8-9904DA6D7592}");

		// Token: 0x040176CD RID: 95949
		private static Guid s_guidRenderUrlEncodedKillSwitch = new Guid("{169C6155-22D7-48A5-9368-977E0B0B9A69}");

		// Token: 0x040176CE RID: 95950
		protected string eventArgument;

		// Token: 0x040176CF RID: 95951
		internal static readonly string RequiredWherePrefix = "<where>";

		// Token: 0x040176D0 RID: 95952
		internal static readonly string RequiredWhereSuffix = "</where>";

		// Token: 0x040176D1 RID: 95953
		private static readonly string wzDoCallBackFiltersXSL = "\r\n            <xsl:stylesheet version=\"1.0\" xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\"\r\n                            xmlns:ddwrt=\"http://schemas.microsoft.com/WebParts/v2/DataView/runtime\"\r\n                            xmlns:msxsl=\"urn:schemas-microsoft-com:xslt\" >\r\n                <xsl:output method=\"html\" indent=\"no\"/>\r\n                <xsl:param name=\"dvt_apos\">'</xsl:param>\r\n                <xsl:param name=\"fieldtype\">{0}</xsl:param>\r\n                <xsl:param name=\"fieldname\">{1}</xsl:param>\r\n                <xsl:param name=\"allfields\">{2}</xsl:param>\r\n                <xsl:param name=\"LCID\">{3}</xsl:param>\r\n\r\n                <xsl:template match=\"/\">\r\n                    <xsl:variable name=\"Rows\" select=\"{4}\"/>\r\n                    <xsl:variable name=\"sorttype\">\r\n                        <xsl:choose>\r\n                            <xsl:when test=\"starts-with($fieldtype,'number')\">number</xsl:when>\r\n                            <xsl:otherwise>text</xsl:otherwise>\r\n                        </xsl:choose>\r\n                    </xsl:variable>\r\n                <xsl:variable name=\"dvt_Rows\">\r\n                    <xsl:for-each select=\"$Rows\">\r\n                        <xsl:sort select=\"{5}\" order=\"ascending\" data-type=\"{{$sorttype}}\"/>\r\n                        <xsl:copy-of select=\".\" />\r\n                    </xsl:for-each>\r\n                </xsl:variable>";

		// Token: 0x040176D2 RID: 95954
		private static readonly string wzDoCallBackFiltersXSL2 = "\r\n                    <SELECT>\r\n                    <OPTION>\r\n                    <xsl:attribute name=\"href\">javascript: <xsl:value-of select=\"ddwrt:GenFireServerEvent(concat('NotUTF8;__filter={',ddwrt:ConnEncode($fieldname),'=##dvt_all##}'))\" /></xsl:attribute><xsl:value-of select='$allfields'/></OPTION>\r\n                    <xsl:choose>\r\n                        <xsl:when test=\"starts-with($fieldname, '@')\">\r\n                            <xsl:variable name=\"dvt_FieldNameNoAtSign\" select=\"substring-after($fieldname, '@')\" />\r\n                            <xsl:for-each select=\"msxsl:node-set($dvt_Rows)/*[not(@*[name()=$dvt_FieldNameNoAtSign]=preceding-sibling::*[1]/@*[name()=$dvt_FieldNameNoAtSign])]/@*[name()=$dvt_FieldNameNoAtSign]\">\r\n                                <xsl:call-template name=\"dvt_row\"/>\r\n                            </xsl:for-each>\r\n                        </xsl:when>\r\n                        <xsl:when test=\"$fieldname = '.'\">\r\n                            <xsl:for-each select=\"msxsl:node-set($dvt_Rows)/*[not(.=preceding-sibling::*[1])]\">\r\n                                <xsl:call-template name=\"dvt_row\"/>\r\n                            </xsl:for-each>\r\n                        </xsl:when>\r\n                        <xsl:otherwise>\r\n                            <xsl:for-each select=\"msxsl:node-set($dvt_Rows)/*[not(*[name()=$fieldname]=preceding-sibling::*[1]/*[name()=$fieldname])]/*[name()=$fieldname]\">\r\n                                <xsl:call-template name=\"dvt_row\"/>\r\n                            </xsl:for-each> \r\n                        </xsl:otherwise>\r\n                    </xsl:choose>\r\n                    </SELECT>\r\n                </xsl:template>\r\n                <xsl:template name=\"dvt_row\">\r\n                    <OPTION>\r\n                        <xsl:attribute name=\"href\">javascript: <xsl:value-of select=\"ddwrt:GenFireServerEvent(concat('NotUTF8;__filter={',ddwrt:ConnEncode($fieldname),'=',ddwrt:ConnEncode(string(.)),'}'))\" />\r\n                        </xsl:attribute>\r\n\r\n                        <xsl:choose>\r\n                            <xsl:when test=\"starts-with($fieldtype,'date')\">\r\n                                <xsl:value-of select=\"ddwrt:FormatDate(string(.),number($LCID),5)\"/>\r\n                            </xsl:when>\r\n                            <xsl:otherwise>\r\n                                <xsl:value-of disable-output-escaping=\"yes\" select=\".\"/>\r\n                            </xsl:otherwise>\r\n                        </xsl:choose>\r\n                    </OPTION>\r\n                </xsl:template>\r\n            </xsl:stylesheet>";

		// Token: 0x02002D25 RID: 11557
		private class DataBindingInfo
		{
			// Token: 0x1700924D RID: 37453
			// (get) Token: 0x0601C131 RID: 114993 RVA: 0x0098FB08 File Offset: 0x0098DD08
			public string PropertyName
			{
				get
				{
					return this._propertyName;
				}
			}

			// Token: 0x1700924E RID: 37454
			// (get) Token: 0x0601C132 RID: 114994 RVA: 0x0098FB10 File Offset: 0x0098DD10
			public string EventName
			{
				get
				{
					return this._eventName;
				}
			}

			// Token: 0x1700924F RID: 37455
			// (get) Token: 0x0601C133 RID: 114995 RVA: 0x0098FB18 File Offset: 0x0098DD18
			public string KeyField
			{
				get
				{
					return this._keyField;
				}
			}

			// Token: 0x17009250 RID: 37456
			// (get) Token: 0x0601C134 RID: 114996 RVA: 0x0098FB20 File Offset: 0x0098DD20
			public string KeyValue
			{
				get
				{
					return this._keyValue;
				}
			}

			// Token: 0x17009251 RID: 37457
			// (get) Token: 0x0601C135 RID: 114997 RVA: 0x0098FB28 File Offset: 0x0098DD28
			public string DataField
			{
				get
				{
					return this._dataField;
				}
			}

			// Token: 0x17009252 RID: 37458
			// (get) Token: 0x0601C136 RID: 114998 RVA: 0x0098FB30 File Offset: 0x0098DD30
			// (set) Token: 0x0601C137 RID: 114999 RVA: 0x0098FB38 File Offset: 0x0098DD38
			public object OrigValue
			{
				get
				{
					return this._origValue;
				}
				set
				{
					this._origValue = value;
				}
			}

			// Token: 0x17009253 RID: 37459
			// (get) Token: 0x0601C138 RID: 115000 RVA: 0x0098FB41 File Offset: 0x0098DD41
			// (set) Token: 0x0601C139 RID: 115001 RVA: 0x0098FB49 File Offset: 0x0098DD49
			public object NewValue
			{
				get
				{
					return this._newValue;
				}
				set
				{
					this._newValue = value;
				}
			}

			// Token: 0x17009254 RID: 37460
			// (get) Token: 0x0601C13A RID: 115002 RVA: 0x0098FB52 File Offset: 0x0098DD52
			// (set) Token: 0x0601C13B RID: 115003 RVA: 0x0098FB5A File Offset: 0x0098DD5A
			public bool HasNewValue
			{
				get
				{
					return this._hasNewValue;
				}
				set
				{
					this._hasNewValue = value;
				}
			}

			// Token: 0x17009255 RID: 37461
			// (get) Token: 0x0601C13C RID: 115004 RVA: 0x0098FB63 File Offset: 0x0098DD63
			public DataFormWebPart.OpType Op
			{
				get
				{
					return this._opType;
				}
			}

			// Token: 0x0601C13D RID: 115005 RVA: 0x0098FB6C File Offset: 0x0098DD6C
			public DataBindingInfo(string op, string propertyName, string eventName, string keyField, string keyValue, string dataField)
			{
				this._propertyName = propertyName;
				this._eventName = eventName;
				this._keyField = keyField;
				this._keyValue = keyValue;
				this._dataField = dataField;
				if (op == "u")
				{
					this._opType = DataFormWebPart.OpType._opUpdate;
					return;
				}
				if (op == "i")
				{
					this._opType = DataFormWebPart.OpType._opInsert;
					return;
				}
				if (op == "d")
				{
					this._opType = DataFormWebPart.OpType._opDelete;
				}
			}

			// Token: 0x040176D5 RID: 95957
			private string _propertyName;

			// Token: 0x040176D6 RID: 95958
			private string _eventName;

			// Token: 0x040176D7 RID: 95959
			private string _keyField;

			// Token: 0x040176D8 RID: 95960
			private string _keyValue;

			// Token: 0x040176D9 RID: 95961
			private string _dataField;

			// Token: 0x040176DA RID: 95962
			private object _origValue;

			// Token: 0x040176DB RID: 95963
			private object _newValue;

			// Token: 0x040176DC RID: 95964
			private bool _hasNewValue;

			// Token: 0x040176DD RID: 95965
			private DataFormWebPart.OpType _opType;
		}

		// Token: 0x02002D26 RID: 11558
		[Serializable]
		private class HierarchicalIntermediateFormAction
		{
			// Token: 0x17009256 RID: 37462
			// (get) Token: 0x0601C13E RID: 115006 RVA: 0x0098FBE3 File Offset: 0x0098DDE3
			public DataFormWebPart.OpType Op
			{
				get
				{
					return this._opType;
				}
			}

			// Token: 0x17009257 RID: 37463
			// (get) Token: 0x0601C13F RID: 115007 RVA: 0x0098FBEB File Offset: 0x0098DDEB
			public OrderedDictionary KeysValues
			{
				get
				{
					return this._keysValues;
				}
			}

			// Token: 0x0601C140 RID: 115008 RVA: 0x0098FBF3 File Offset: 0x0098DDF3
			public HierarchicalIntermediateFormAction(DataFormWebPart.OpType op, OrderedDictionary keysValues)
			{
				this._opType = op;
				this._keysValues = keysValues;
			}

			// Token: 0x040176DE RID: 95966
			private DataFormWebPart.OpType _opType;

			// Token: 0x040176DF RID: 95967
			private OrderedDictionary _keysValues;
		}

		// Token: 0x02002D27 RID: 11559
		[Serializable]
		internal class FlatIntermediateFormAction
		{
			// Token: 0x17009258 RID: 37464
			// (get) Token: 0x0601C141 RID: 115009 RVA: 0x0098FC09 File Offset: 0x0098DE09
			public DataFormWebPart.OpType Op
			{
				get
				{
					return this._opType;
				}
			}

			// Token: 0x17009259 RID: 37465
			// (get) Token: 0x0601C142 RID: 115010 RVA: 0x0098FC11 File Offset: 0x0098DE11
			public OrderedDictionary Keys
			{
				get
				{
					return this._keys;
				}
			}

			// Token: 0x1700925A RID: 37466
			// (get) Token: 0x0601C143 RID: 115011 RVA: 0x0098FC19 File Offset: 0x0098DE19
			public OrderedDictionary NewValues
			{
				get
				{
					return this._newValues;
				}
			}

			// Token: 0x1700925B RID: 37467
			// (get) Token: 0x0601C144 RID: 115012 RVA: 0x0098FC21 File Offset: 0x0098DE21
			public OrderedDictionary OldValues
			{
				get
				{
					return this._oldValues;
				}
			}

			// Token: 0x0601C145 RID: 115013 RVA: 0x0098FC29 File Offset: 0x0098DE29
			public FlatIntermediateFormAction(DataFormWebPart.OpType op, OrderedDictionary keys, OrderedDictionary newValues, OrderedDictionary oldValues)
			{
				this._opType = op;
				this._keys = keys;
				this._newValues = newValues;
				this._oldValues = oldValues;
			}

			// Token: 0x040176E0 RID: 95968
			private DataFormWebPart.OpType _opType;

			// Token: 0x040176E1 RID: 95969
			private OrderedDictionary _keys;

			// Token: 0x040176E2 RID: 95970
			private OrderedDictionary _newValues;

			// Token: 0x040176E3 RID: 95971
			private OrderedDictionary _oldValues;
		}

		// Token: 0x02002D28 RID: 11560
		internal enum OpType
		{
			// Token: 0x040176E5 RID: 95973
			_opUpdate,
			// Token: 0x040176E6 RID: 95974
			_opInsert,
			// Token: 0x040176E7 RID: 95975
			_opDelete
		}

		// Token: 0x02002D29 RID: 11561
		internal class PostbackTarget : Control, IPostBackEventHandler
		{
			// Token: 0x1700925C RID: 37468
			// (get) Token: 0x0601C146 RID: 115014 RVA: 0x0098FC4E File Offset: 0x0098DE4E
			// (set) Token: 0x0601C147 RID: 115015 RVA: 0x0098FC56 File Offset: 0x0098DE56
			internal UpdateProgress UpdateProgress
			{
				get
				{
					return this._updateProgress;
				}
				set
				{
					this._updateProgress = value;
				}
			}

			// Token: 0x0601C148 RID: 115016 RVA: 0x0098FC60 File Offset: 0x0098DE60
			public void RaisePostBackEvent(string eventArgument)
			{
				Control control = this;
				while (control != null && !(control is DataFormWebPart))
				{
					control = control.Parent;
				}
				if (control != null && control is DataFormWebPart)
				{
					((DataFormWebPart)control).RaisePostBackEvent(eventArgument);
				}
			}

			// Token: 0x0601C149 RID: 115017 RVA: 0x0098FC9C File Offset: 0x0098DE9C
			protected override void Render(HtmlTextWriter writer)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.ClientID);
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
				writer.AddAttribute(HtmlTextWriterAttribute.Value, (this.UpdateProgress == null) ? "" : this.UpdateProgress.ClientID);
				writer.RenderBeginTag(HtmlTextWriterTag.Input);
				writer.RenderEndTag();
			}

			// Token: 0x040176E8 RID: 95976
			private UpdateProgress _updateProgress;
		}
	}
}
