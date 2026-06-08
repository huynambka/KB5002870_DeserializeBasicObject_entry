using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ApplicationPages.Calendar;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.JSGrid;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002399 RID: 9113
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPDataSourceView : DataSourceView
	{
		// Token: 0x17006AC8 RID: 27336
		// (get) Token: 0x06016562 RID: 91490 RVA: 0x0088B4A8 File Offset: 0x008896A8
		protected IDataSource DataSourceOwner
		{
			get
			{
				return this.dataSourceOwner;
			}
		}

		// Token: 0x17006AC9 RID: 27337
		// (get) Token: 0x06016563 RID: 91491 RVA: 0x0088B4B0 File Offset: 0x008896B0
		// (set) Token: 0x06016564 RID: 91492 RVA: 0x0088B4B8 File Offset: 0x008896B8
		public SPDataSourceMode DataSourceMode
		{
			get
			{
				return this.dataSourceMode;
			}
			set
			{
				this.dataSourceMode = value;
			}
		}

		// Token: 0x17006ACA RID: 27338
		// (get) Token: 0x06016565 RID: 91493 RVA: 0x0088B4C1 File Offset: 0x008896C1
		// (set) Token: 0x06016566 RID: 91494 RVA: 0x0088B4C9 File Offset: 0x008896C9
		internal bool DataViewRender { get; set; }

		// Token: 0x17006ACB RID: 27339
		// (get) Token: 0x06016567 RID: 91495 RVA: 0x0088B4D2 File Offset: 0x008896D2
		// (set) Token: 0x06016568 RID: 91496 RVA: 0x0088B4DA File Offset: 0x008896DA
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

		// Token: 0x17006ACC RID: 27340
		// (get) Token: 0x06016569 RID: 91497 RVA: 0x0088B4E3 File Offset: 0x008896E3
		// (set) Token: 0x0601656A RID: 91498 RVA: 0x0088B4EB File Offset: 0x008896EB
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

		// Token: 0x17006ACD RID: 27341
		// (get) Token: 0x0601656B RID: 91499 RVA: 0x0088B4F4 File Offset: 0x008896F4
		// (set) Token: 0x0601656C RID: 91500 RVA: 0x0088B4FC File Offset: 0x008896FC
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

		// Token: 0x17006ACE RID: 27342
		// (get) Token: 0x0601656D RID: 91501 RVA: 0x0088B505 File Offset: 0x00889705
		// (set) Token: 0x0601656E RID: 91502 RVA: 0x0088B50D File Offset: 0x0088970D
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

		// Token: 0x17006ACF RID: 27343
		// (get) Token: 0x0601656F RID: 91503 RVA: 0x0088B516 File Offset: 0x00889716
		public ParameterCollection SelectParameters
		{
			get
			{
				if (this.selectParameters == null)
				{
					this.selectParameters = new ParameterCollection();
				}
				return this.selectParameters;
			}
		}

		// Token: 0x17006AD0 RID: 27344
		// (get) Token: 0x06016570 RID: 91504 RVA: 0x0088B531 File Offset: 0x00889731
		[DefaultValue(null)]
		public ParameterCollection UpdateParameters
		{
			get
			{
				if (this.updateParameters == null)
				{
					this.updateParameters = new ParameterCollection();
				}
				return this.updateParameters;
			}
		}

		// Token: 0x17006AD1 RID: 27345
		// (get) Token: 0x06016571 RID: 91505 RVA: 0x0088B54C File Offset: 0x0088974C
		[DefaultValue(null)]
		public ParameterCollection DeleteParameters
		{
			get
			{
				if (this.deleteParameters == null)
				{
					this.deleteParameters = new ParameterCollection();
				}
				return this.deleteParameters;
			}
		}

		// Token: 0x17006AD2 RID: 27346
		// (get) Token: 0x06016572 RID: 91506 RVA: 0x0088B567 File Offset: 0x00889767
		[DefaultValue(null)]
		public ParameterCollection InsertParameters
		{
			get
			{
				if (this.insertParameters == null)
				{
					this.insertParameters = new ParameterCollection();
				}
				return this.insertParameters;
			}
		}

		// Token: 0x17006AD3 RID: 27347
		// (get) Token: 0x06016573 RID: 91507 RVA: 0x0088B582 File Offset: 0x00889782
		public Dictionary<string, string> SelectParametersDictionary
		{
			get
			{
				if (this.selectParametersDictionary == null)
				{
					this.selectParametersDictionary = this.CreateParameterDictionary(this.SelectParameters);
				}
				return this.selectParametersDictionary;
			}
		}

		// Token: 0x17006AD4 RID: 27348
		// (get) Token: 0x06016574 RID: 91508 RVA: 0x0088B5A4 File Offset: 0x008897A4
		public Dictionary<string, string> UpdateParametersDictionary
		{
			get
			{
				if (this.updateParametersDictionary == null)
				{
					this.updateParametersDictionary = this.CreateParameterDictionary(this.UpdateParameters);
				}
				return this.updateParametersDictionary;
			}
		}

		// Token: 0x17006AD5 RID: 27349
		// (get) Token: 0x06016575 RID: 91509 RVA: 0x0088B5C6 File Offset: 0x008897C6
		public Dictionary<string, string> InsertParametersDictionary
		{
			get
			{
				if (this.insertParametersDictionary == null)
				{
					this.insertParametersDictionary = this.CreateParameterDictionary(this.InsertParameters);
				}
				return this.insertParametersDictionary;
			}
		}

		// Token: 0x17006AD6 RID: 27350
		// (get) Token: 0x06016576 RID: 91510 RVA: 0x0088B5E8 File Offset: 0x008897E8
		public Dictionary<string, string> DeleteParametersDictionary
		{
			get
			{
				if (this.deleteParametersDictionary == null)
				{
					this.deleteParametersDictionary = this.CreateParameterDictionary(this.DeleteParameters);
				}
				return this.deleteParametersDictionary;
			}
		}

		// Token: 0x17006AD7 RID: 27351
		// (get) Token: 0x06016577 RID: 91511 RVA: 0x0088B60A File Offset: 0x0088980A
		public override bool CanDelete
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x17006AD8 RID: 27352
		// (get) Token: 0x06016578 RID: 91512 RVA: 0x0088B60D File Offset: 0x0088980D
		public override bool CanInsert
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x17006AD9 RID: 27353
		// (get) Token: 0x06016579 RID: 91513 RVA: 0x0088B610 File Offset: 0x00889810
		public override bool CanSort
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x17006ADA RID: 27354
		// (get) Token: 0x0601657A RID: 91514 RVA: 0x0088B613 File Offset: 0x00889813
		public override bool CanPage
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x17006ADB RID: 27355
		// (get) Token: 0x0601657B RID: 91515 RVA: 0x0088B616 File Offset: 0x00889816
		public override bool CanRetrieveTotalRowCount
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x17006ADC RID: 27356
		// (get) Token: 0x0601657C RID: 91516 RVA: 0x0088B619 File Offset: 0x00889819
		public override bool CanUpdate
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return true;
			}
		}

		// Token: 0x17006ADD RID: 27357
		// (get) Token: 0x0601657D RID: 91517 RVA: 0x0088B61C File Offset: 0x0088981C
		public Guid ListGuid
		{
			get
			{
				Guid guid = Guid.Empty;
				if (this.curList != null)
				{
					return this.curList.ID;
				}
				this.selectParametersDictionary = null;
				SPWeb spweb = null;
				SPList splist;
				SPListItem splistItem;
				if (this.GetListAndListItemFromParameters(this.SelectParametersDictionary, out spweb, out splist, out splistItem, false) && splist != null)
				{
					guid = splist.ID;
				}
				if (spweb != null)
				{
					spweb.Close();
				}
				return guid;
			}
		}

		// Token: 0x17006ADE RID: 27358
		// (get) Token: 0x0601657E RID: 91518 RVA: 0x0088B675 File Offset: 0x00889875
		internal int ListItemCount
		{
			get
			{
				return this.totalNumberOfRows;
			}
		}

		// Token: 0x17006ADF RID: 27359
		// (get) Token: 0x0601657F RID: 91519 RVA: 0x0088B680 File Offset: 0x00889880
		internal SPListItem ListItem
		{
			get
			{
				this.selectParametersDictionary = null;
				SPWeb spweb = null;
				SPList splist;
				SPListItem splistItem;
				if (this.GetListAndListItemFromParameters(this.SelectParametersDictionary, out spweb, out splist, out splistItem, true) && splistItem != null)
				{
					this.curListItem = splistItem;
					return splistItem;
				}
				splistItem = null;
				SPQuery spquery = new SPQuery();
				string text = "";
				string text2 = "";
				string text3 = "";
				string text4 = "";
				string text5 = "";
				string empty = string.Empty;
				string empty2 = string.Empty;
				uint num = 0U;
				string[] array = null;
				SortedList<string, object> sortedList = new SortedList<string, object>();
				DataSourceSelectArguments dataSourceSelectArguments = new DataSourceSelectArguments();
				this.GetQueryAndFieldStringFromSelectCommand(out text2, out text3, out text, out text4, out text5, out array, out num, out empty, out empty2, sortedList, dataSourceSelectArguments, null);
				spquery.RowLimit = 1U;
				spquery.Query = text2;
				spquery.Method = text3;
				SPListItemCollection items = splist.GetItems(spquery);
				if (splist.HasExternalDataSource || items.Count > 0)
				{
					splistItem = (SPListItem)items.ItemAtIndex(0);
				}
				this._listItemId = ((splistItem != null) ? splistItem.ID : 0);
				if (spweb != null)
				{
					spweb.Close();
				}
				this.curListItem = splistItem;
				return splistItem;
			}
		}

		// Token: 0x17006AE0 RID: 27360
		// (get) Token: 0x06016580 RID: 91520 RVA: 0x0088B785 File Offset: 0x00889985
		// (set) Token: 0x06016581 RID: 91521 RVA: 0x0088B78D File Offset: 0x0088998D
		internal SPListItemCollection ListItems
		{
			get
			{
				return this.curListItems;
			}
			set
			{
				this.curListItems = value;
			}
		}

		// Token: 0x17006AE1 RID: 27361
		// (set) Token: 0x06016582 RID: 91522 RVA: 0x0088B796 File Offset: 0x00889996
		internal SPContext ItemContext
		{
			set
			{
				this.curItemContext = value;
				if (this.curListItem == null && this.curItemContext.ListItem != null)
				{
					this.curListItem = this.curItemContext.ListItem;
				}
			}
		}

		// Token: 0x17006AE2 RID: 27362
		// (get) Token: 0x06016583 RID: 91523 RVA: 0x0088B7C8 File Offset: 0x008899C8
		internal int ListItemID
		{
			get
			{
				if (this._listItemId == -1)
				{
					if (this.DataSourceMode != SPDataSourceMode.ListItem)
					{
						this._listItemId = 0;
					}
					else
					{
						this.selectParametersDictionary = null;
						SPWeb spweb = null;
						SPList splist;
						SPListItem splistItem;
						if (this.GetListAndListItemFromParameters(this.SelectParametersDictionary, out spweb, out splist, out splistItem, true) && splistItem != null)
						{
							this._listItemId = splistItem.ID;
						}
						else
						{
							splistItem = null;
							SPQuery spquery = new SPQuery();
							spquery.RowLimit = 1U;
							SPListItemCollection items = splist.GetItems(spquery);
							if (!splist.HasExternalDataSource && items.Count > 0)
							{
								splistItem = items[0];
							}
							this._listItemId = ((splistItem != null) ? splistItem.ID : 0);
						}
						if (spweb != null)
						{
							spweb.Close();
						}
					}
				}
				return this._listItemId;
			}
		}

		// Token: 0x06016584 RID: 91524 RVA: 0x0088B876 File Offset: 0x00889A76
		internal void ResetListItemID()
		{
			this._listItemId = -1;
			this.curListItem = null;
		}

		// Token: 0x17006AE3 RID: 27363
		// (get) Token: 0x06016585 RID: 91525 RVA: 0x0088B888 File Offset: 0x00889A88
		public string WebURL
		{
			get
			{
				this.selectParametersDictionary = null;
				Guid guid;
				string text;
				Guid guid2;
				string text2;
				Guid guid3;
				string text3;
				Guid guid4;
				SPResourcePath spresourcePath;
				SortedList<string, object> sortedList;
				this.GetContextInfoFromParameter(this.SelectParametersDictionary, out guid, out text, out guid2, out text2, out guid3, out text3, out guid4, out spresourcePath, out sortedList);
				return text;
			}
		}

		// Token: 0x17006AE4 RID: 27364
		// (get) Token: 0x06016586 RID: 91526 RVA: 0x0088B8BC File Offset: 0x00889ABC
		public SPWeb Web
		{
			get
			{
				this.selectParametersDictionary = null;
				Guid guid;
				string text;
				Guid guid2;
				string text2;
				Guid guid3;
				string text3;
				Guid guid4;
				SPResourcePath spresourcePath;
				SortedList<string, object> sortedList;
				this.GetContextInfoFromParameter(this.SelectParametersDictionary, out guid, out text, out guid2, out text2, out guid3, out text3, out guid4, out spresourcePath, out sortedList);
				SPContext context = SPContext.GetContext(HttpContext.Current);
				if (this.curWeb != null && (context == null || this.curWeb != context.Web))
				{
					this.curWeb.Close();
				}
				this.curWeb = this.GetWeb(context, guid, text);
				return this.curWeb;
			}
		}

		// Token: 0x17006AE5 RID: 27365
		// (get) Token: 0x06016587 RID: 91527 RVA: 0x0088B936 File Offset: 0x00889B36
		// (set) Token: 0x06016588 RID: 91528 RVA: 0x0088B93E File Offset: 0x00889B3E
		[DefaultValue(false)]
		public bool UseInternalName
		{
			get
			{
				return this.useInternalName;
			}
			set
			{
				this.useInternalName = value;
			}
		}

		// Token: 0x17006AE6 RID: 27366
		// (get) Token: 0x06016589 RID: 91529 RVA: 0x0088B947 File Offset: 0x00889B47
		// (set) Token: 0x0601658A RID: 91530 RVA: 0x0088B94F File Offset: 0x00889B4F
		[DefaultValue(false)]
		public bool UseServerDataFormat
		{
			get
			{
				return this.useServerDataFormat;
			}
			set
			{
				this.useServerDataFormat = value;
			}
		}

		// Token: 0x17006AE7 RID: 27367
		// (get) Token: 0x0601658B RID: 91531 RVA: 0x0088B958 File Offset: 0x00889B58
		internal bool IsResultItemSchemaHomogeneous
		{
			get
			{
				return this.DataSourceMode == SPDataSourceMode.List || this.DataSourceMode == SPDataSourceMode.ListItem || this.DataSourceMode == SPDataSourceMode.ListOfLists || this.DataSourceMode == SPDataSourceMode.Webs;
			}
		}

		// Token: 0x17006AE8 RID: 27368
		// (get) Token: 0x0601658C RID: 91532 RVA: 0x0088B980 File Offset: 0x00889B80
		// (set) Token: 0x0601658D RID: 91533 RVA: 0x0088B988 File Offset: 0x00889B88
		internal PropertyDescriptorCollection PropertyDescriptorCache
		{
			get
			{
				return this.propertyDescriptorCache;
			}
			set
			{
				if (!this.IsResultItemSchemaHomogeneous)
				{
					throw new InvalidOperationException(SPResource.GetString("CannotCacheSchemaWhenHeterogeneous", new object[0]));
				}
				this.propertyDescriptorCache = value;
			}
		}

		// Token: 0x17006AE9 RID: 27369
		// (get) Token: 0x0601658E RID: 91534 RVA: 0x0088B9AF File Offset: 0x00889BAF
		// (set) Token: 0x0601658F RID: 91535 RVA: 0x0088B9B7 File Offset: 0x00889BB7
		[DefaultValue(false)]
		public bool IncludeHidden
		{
			get
			{
				return this.includeHidden;
			}
			set
			{
				this.includeHidden = value;
			}
		}

		// Token: 0x17006AEA RID: 27370
		// (get) Token: 0x06016590 RID: 91536 RVA: 0x0088B9C0 File Offset: 0x00889BC0
		// (set) Token: 0x06016591 RID: 91537 RVA: 0x0088B9C8 File Offset: 0x00889BC8
		[DefaultValue(false)]
		public bool RecurrenceRowset
		{
			get
			{
				return this.recurrenceRowset;
			}
			set
			{
				this.recurrenceRowset = value;
			}
		}

		// Token: 0x17006AEB RID: 27371
		// (get) Token: 0x06016592 RID: 91538 RVA: 0x0088B9D1 File Offset: 0x00889BD1
		// (set) Token: 0x06016593 RID: 91539 RVA: 0x0088B9D9 File Offset: 0x00889BD9
		[DefaultValue(SPViewScope.Default)]
		public SPViewScope Scope
		{
			get
			{
				return this.scope;
			}
			set
			{
				this.scope = value;
			}
		}

		// Token: 0x17006AEC RID: 27372
		// (get) Token: 0x06016594 RID: 91540 RVA: 0x0088B9E2 File Offset: 0x00889BE2
		// (set) Token: 0x06016595 RID: 91541 RVA: 0x0088B9EA File Offset: 0x00889BEA
		[DefaultValue(false)]
		public bool IncludeRootFolder
		{
			get
			{
				return this.includeRootFolder;
			}
			set
			{
				this.includeRootFolder = value;
			}
		}

		// Token: 0x17006AED RID: 27373
		// (get) Token: 0x06016596 RID: 91542 RVA: 0x0088B9F4 File Offset: 0x00889BF4
		// (set) Token: 0x06016597 RID: 91543 RVA: 0x0088BA88 File Offset: 0x00889C88
		public SPList List
		{
			get
			{
				if (this.curList == null && HttpContext.Current != null)
				{
					SPContext context = SPContext.GetContext(HttpContext.Current);
					Guid guid;
					string text;
					Guid guid2;
					string text2;
					Guid guid3;
					string text3;
					Guid guid4;
					SPResourcePath spresourcePath;
					SortedList<string, object> sortedList;
					this.GetContextInfoFromParameter(this.SelectParametersDictionary, out guid, out text, out guid2, out text2, out guid3, out text3, out guid4, out spresourcePath, out sortedList);
					if (this.curWeb != null && (context == null || this.curWeb != context.Web))
					{
						this.curWeb.Close();
					}
					this.curWeb = this.GetWeb(context, guid, text);
					this.curList = this.GetList(context, this.curWeb, guid2, text2);
				}
				return this.curList;
			}
			set
			{
				this.curList = value;
			}
		}

		// Token: 0x06016598 RID: 91544 RVA: 0x0088BA91 File Offset: 0x00889C91
		public SPDataSourceView(IDataSource dataSourceOwner, string viewName)
			: base(dataSourceOwner, viewName)
		{
			this.dataSourceOwner = dataSourceOwner;
		}

		// Token: 0x17006AEE RID: 27374
		// (get) Token: 0x06016599 RID: 91545 RVA: 0x0088BAB4 File Offset: 0x00889CB4
		// (set) Token: 0x0601659A RID: 91546 RVA: 0x0088BABC File Offset: 0x00889CBC
		internal int? MeetingInstanceId
		{
			get
			{
				return this.meetingInstanceId;
			}
			set
			{
				this.meetingInstanceId = value;
			}
		}

		// Token: 0x0601659B RID: 91547 RVA: 0x0088BAC5 File Offset: 0x00889CC5
		public IEnumerable Select(DataSourceSelectArguments arguments)
		{
			return this.ExecuteSelect(arguments);
		}

		// Token: 0x17006AEF RID: 27375
		// (get) Token: 0x0601659D RID: 91549 RVA: 0x0088BAD7 File Offset: 0x00889CD7
		// (set) Token: 0x0601659C RID: 91548 RVA: 0x0088BACE File Offset: 0x00889CCE
		internal DelegateControl SearchAdapter
		{
			get
			{
				return this.searchAdapter;
			}
			set
			{
				this.searchAdapter = value;
			}
		}

		// Token: 0x0601659E RID: 91550 RVA: 0x0088BAE0 File Offset: 0x00889CE0
		private static string ReadInnerXmlHelper(string element)
		{
			string text = null;
			using (StringReader stringReader = new StringReader(element))
			{
				using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlTextReader.Read();
					text = xmlTextReader.ReadInnerXml();
				}
			}
			return text;
		}

		// Token: 0x0601659F RID: 91551 RVA: 0x0088BB48 File Offset: 0x00889D48
		private static string InsertIntoClause(string fullQuery, string newClause)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			if (!string.IsNullOrWhiteSpace(fullQuery))
			{
				string text = string.Format(CultureInfo.InvariantCulture, "<{0}>{1}</{0}>", new object[] { "A12CEDD8-0048-4D87-B5B9-959E7794DB60", fullQuery });
				using (StringReader stringReader = new StringReader(text))
				{
					using (XmlTextReader xmlTextReader = new XmlTextReader(stringReader))
					{
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						xmlTextReader.Read();
						xmlTextReader.Read();
						bool flag2 = false;
						while (!flag2)
						{
							if (xmlTextReader.NodeType == XmlNodeType.Element && string.Equals(SPDataSourceView.whereClause, xmlTextReader.LocalName, StringComparison.OrdinalIgnoreCase))
							{
								string localName = xmlTextReader.LocalName;
								string text2 = string.Format(CultureInfo.InvariantCulture, "</{0}", new object[] { localName });
								bool isEmptyElement = xmlTextReader.IsEmptyElement;
								string text3 = xmlTextReader.ReadOuterXml();
								if (!isEmptyElement)
								{
									string text4 = SPDataSourceView.ReadInnerXmlHelper(text3);
									string text5 = text3.Substring(0, text3.LastIndexOf(text2, StringComparison.OrdinalIgnoreCase));
									int num = text5.Length - text4.Length;
									stringBuilder.Append(text3.Substring(0, num));
									stringBuilder.Append("<And>");
									stringBuilder.Append(text4);
									stringBuilder.Append(newClause);
									stringBuilder.Append("</And>");
									stringBuilder.Append(text3.Substring(num + text4.Length));
								}
								else
								{
									int num2 = text3.LastIndexOf(text2, StringComparison.OrdinalIgnoreCase);
									if (num2 != -1)
									{
										stringBuilder.AppendFormat("{0}{1}{2}", stringBuilder.Append(text3.Substring(0, num2)), newClause, text3.Substring(num2));
									}
									else
									{
										num2 = text3.LastIndexOf("/>", StringComparison.OrdinalIgnoreCase);
										stringBuilder.AppendFormat("{0}>{1}{2}", stringBuilder.Append(text3.Substring(0, num2)), newClause, text2);
									}
								}
								flag = true;
							}
							else
							{
								stringBuilder.Append(xmlTextReader.ReadOuterXml());
							}
							if (xmlTextReader.LocalName == "A12CEDD8-0048-4D87-B5B9-959E7794DB60" || xmlTextReader.EOF)
							{
								flag2 = true;
							}
						}
					}
				}
			}
			if (!flag)
			{
				stringBuilder.AppendFormat("<Where>{0}</Where>", newClause);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060165A0 RID: 91552 RVA: 0x0088BDAC File Offset: 0x00889FAC
		private void GetSearchIDs(ref SPDataSourceView.InlineSearchState iss)
		{
			DelegateControl delegateControl = new DelegateControl();
			delegateControl.ControlId = SPDataSourceView.searchControlId;
			delegateControl.CreateChildControlsInternal();
			delegateControl.CallFormSaveForChildren(this);
			string text;
			if (this.SelectParametersDictionary.TryGetValue(SPInlineSearch.SearchIDsParameter, out text))
			{
				iss.RawIDs = text;
				return;
			}
			iss.RawIDs = null;
		}

		// Token: 0x060165A1 RID: 91553 RVA: 0x0088BDFC File Offset: 0x00889FFC
		private SPViewScope ModifyScope(SPQuery query, ref SPDataSourceView.InlineSearchState iss)
		{
			SPViewScope spviewScope = this.Scope;
			string rawIDs = iss.RawIDs;
			if (!string.IsNullOrWhiteSpace(rawIDs))
			{
				if (iss.ShouldUpscope)
				{
					iss.SearchAttempt = SPDataSourceView.SearchAttempt.Upscoped;
				}
				bool flag = string.Equals(rawIDs, SPInlineSearch.NoResults, StringComparison.OrdinalIgnoreCase);
				if (iss.SearchAttempt == SPDataSourceView.SearchAttempt.None)
				{
					iss.SearchAttempt = SPDataSourceView.SearchAttempt.RecursiveView;
				}
				if (!flag && (iss.SearchAttempt == SPDataSourceView.SearchAttempt.Upscoped || iss.SearchAttempt == SPDataSourceView.SearchAttempt.RecursiveView))
				{
					spviewScope = SPViewScope.RecursiveAll;
					if (iss.SearchAttempt == SPDataSourceView.SearchAttempt.Upscoped)
					{
						query.Folder = null;
					}
				}
			}
			return spviewScope;
		}

		// Token: 0x060165A2 RID: 91554 RVA: 0x0088BE7C File Offset: 0x0088A07C
		private SPViewScope ModifyScopeForInlineSearch(SPQuery query, ref SPDataSourceView.InlineSearchState iss)
		{
			SPViewScope spviewScope = this.Scope;
			try
			{
				if (iss.SearchAttempt != SPDataSourceView.SearchAttempt.ForceNoResults)
				{
					spviewScope = this.ModifyScope(query, ref iss);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(889243U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "Error when updating query for search: " + ex.ToString());
			}
			return spviewScope;
		}

		// Token: 0x060165A3 RID: 91555 RVA: 0x0088BEDC File Offset: 0x0088A0DC
		private static bool FieldSkippedForMultFilter(SPField field)
		{
			Guid guid = new Guid("{23F27201-BEE3-471e-B2E7-B64FD8B7CA38}");
			Guid guid2 = new Guid("333B1BC2-0532-4872-96F1-BBBDEAD35A56");
			return (field.TypeAsString == "TaxonomyFieldType" || field.TypeAsString == "TaxonomyFieldTypeMulti") && field.Id != guid && field.Id != guid2;
		}

		// Token: 0x060165A4 RID: 91556 RVA: 0x0088BF41 File Offset: 0x0088A141
		internal static XmlElement ModifyQueryForMultipleFilters(SPList list, string query, Dictionary<string, FilterOperation> fos)
		{
			return SPDataSourceView.ModifyQueryForMultipleFilters(list, query, fos, false);
		}

		// Token: 0x060165A5 RID: 91557 RVA: 0x0088BF4C File Offset: 0x0088A14C
		internal static XmlElement ModifyQueryForMultipleFilters(SPList list, string query, Dictionary<string, FilterOperation> fos, bool allowMultipleValueFilterForTaxonomyFields)
		{
			bool flag = false;
			int num = 0;
			foreach (string text in fos.Keys)
			{
				SPField field = list.Fields.GetField(text);
				if (allowMultipleValueFilterForTaxonomyFields || !SPDataSourceView.FieldSkippedForMultFilter(field))
				{
					num++;
					FilterOperation filterOperation = fos[text];
					if (filterOperation.IsMultipleFilter)
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				return null;
			}
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(query)))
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
			bool flag2 = num > 1;
			XmlNode xmlNode3 = xmlNode2.FirstChild;
			if (xmlNode3 != null)
			{
				XmlNode xmlNode4 = xmlNode3;
				xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "", "And", "");
				xmlNode4 = xmlNode3.AppendChild(xmlNode4);
				flag2 = true;
			}
			else
			{
				xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "", "And", "");
			}
			foreach (string text2 in fos.Keys)
			{
				FilterOperation filterOperation2 = fos[text2];
				string filterValue = filterOperation2.FilterValue;
				string text3 = (filterOperation2.IsFieldLookupId ? "Integer" : null);
				bool isMultipleFilter = filterOperation2.IsMultipleFilter;
				SPField field2 = list.Fields.GetField(text2);
				if (allowMultipleValueFilterForTaxonomyFields || !SPDataSourceView.FieldSkippedForMultFilter(field2))
				{
					string text4 = text2;
					if (!list.HasExternalDataSource)
					{
						text4 = ((field2.DisplayNameSrcField == null) ? text2 : field2.DisplayNameSrcField);
					}
					DataFormWebPart.GetValueStringAndFieldType(list, text4, filterOperation2, ref filterValue, ref text3, isMultipleFilter);
					if (xmlNode3.ChildNodes.Count == 2)
					{
						XmlNode xmlNode5 = xmlNode3;
						xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "", "And", "");
						xmlNode5 = xmlNode3.AppendChild(xmlNode5);
					}
					XmlNode xmlNode6 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Or", "");
					if (!isMultipleFilter)
					{
						xmlNode6 = xmlNode3;
					}
					List<string> list2 = SPFieldMultiColumnValue.ParseMultiColumnValue(filterValue, SPGlobal.DelimiterType.Internal, true);
					if (list2.Count == 0 && string.IsNullOrEmpty(filterValue))
					{
						list2.Add(filterValue);
					}
					foreach (string text5 in list2)
					{
						if (xmlNode6.ChildNodes.Count == 2)
						{
							XmlNode xmlNode7 = xmlNode6;
							xmlNode6 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Or", "");
							xmlNode7 = xmlNode6.AppendChild(xmlNode7);
						}
						if (string.IsNullOrEmpty(text5))
						{
							XmlNode xmlNode8 = xmlDocument.CreateNode(XmlNodeType.Element, "", "IsNull", "");
							xmlNode8 = xmlNode6.AppendChild(xmlNode8);
							XmlNode xmlNode9 = xmlDocument.CreateNode(XmlNodeType.Element, "", "FieldRef", "");
							xmlNode9 = xmlNode8.AppendChild(xmlNode9);
							XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("Name");
							xmlAttribute.Value = text4;
							xmlNode9.Attributes.SetNamedItem(xmlAttribute);
						}
						else
						{
							XmlNode xmlNode10 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Eq", "");
							xmlNode10 = xmlNode6.AppendChild(xmlNode10);
							XmlNode xmlNode11 = xmlDocument.CreateNode(XmlNodeType.Element, "", "FieldRef", "");
							xmlNode11 = xmlNode10.AppendChild(xmlNode11);
							XmlAttribute xmlAttribute2 = xmlDocument.CreateAttribute("Name");
							xmlAttribute2.Value = text4;
							xmlNode11.Attributes.SetNamedItem(xmlAttribute2);
							XmlNode xmlNode12 = xmlDocument.CreateNode(XmlNodeType.Element, "", "Value", "");
							xmlNode12 = xmlNode10.AppendChild(xmlNode12);
							xmlAttribute2 = xmlDocument.CreateAttribute("Type");
							xmlAttribute2.Value = text3;
							xmlNode12.Attributes.SetNamedItem(xmlAttribute2);
							XmlNode xmlNode13 = xmlDocument.CreateTextNode(text5);
							xmlNode13 = xmlNode12.AppendChild(xmlNode13);
						}
					}
					if (isMultipleFilter && !flag2)
					{
						xmlNode3 = xmlNode6;
					}
					else if (isMultipleFilter && flag2)
					{
						xmlNode6 = xmlNode3.AppendChild(xmlNode6);
						flag2 = true;
					}
				}
			}
			xmlNode3 = xmlNode2.AppendChild(xmlNode3);
			return documentElement;
		}

		// Token: 0x060165A6 RID: 91558 RVA: 0x0088C458 File Offset: 0x0088A658
		private void ModifyQueryForInlineSearch(SPQuery query, ref SPDataSourceView.InlineSearchState iss)
		{
			iss.FirstID = null;
			iss.LastID = null;
			iss.MoreItemsAvailable = false;
			iss.PagedSearchIDs = null;
			iss.SearchIDs = null;
			bool flag = false;
			if (iss.SearchAttempt != SPDataSourceView.SearchAttempt.None)
			{
				StringBuilder stringBuilder = new StringBuilder();
				ULS.SendTraceTag(7968608U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SearchQuery return RawIDs is " + iss.RawIDs);
				if (iss.SearchAttempt == SPDataSourceView.SearchAttempt.ForceNoResults || string.CompareOrdinal(iss.RawIDs, SPInlineSearch.NoResults) == 0)
				{
					stringBuilder.Append("<Eq><FieldRef Name=\"ID\" /><Value Type=\"Counter\">-1</Value></Eq>");
				}
				else if (!string.IsNullOrEmpty(iss.RawIDs))
				{
					iss.SearchIDs = new List<string>(iss.RawIDs.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries));
					if (iss.SearchIDs.Count > 0)
					{
						int num = 0;
						int num2 = iss.SearchIDs.Count - 1;
						HttpContext httpContext = HttpContext.Current;
						if (httpContext != null)
						{
							flag = SPRequestParameterUtility.HasParameter(httpContext.Request, "PagedPrev");
						}
						if (iss.SearchAttempt == SPDataSourceView.SearchAttempt.Upscoped)
						{
							SPListItemCollectionPosition listItemCollectionPosition = query.ListItemCollectionPosition;
							if (listItemCollectionPosition != null)
							{
								ListDictionary pagingDict = listItemCollectionPosition.PagingDict;
								if (pagingDict != null && pagingDict.Contains("p_ID"))
								{
									string text = pagingDict["p_ID"] as string;
									if (!string.IsNullOrWhiteSpace(text) && !string.Equals(text, "0", StringComparison.Ordinal))
									{
										int num3 = 0;
										foreach (string text2 in iss.SearchIDs)
										{
											if (string.Equals(text2, text, StringComparison.Ordinal))
											{
												num = num3 + (flag ? 0 : 1);
												break;
											}
											num3++;
										}
										if (num > iss.SearchIDs.Count)
										{
											num = 0;
										}
									}
								}
							}
							if (!flag)
							{
								num2 = (int)Math.Min((long)num + (long)((ulong)query.RowLimit) - 1L, (long)(iss.SearchIDs.Count - 1));
							}
							else
							{
								num2 = Math.Max(num - 1, 0);
								num = (int)Math.Max(0L, (long)num2 - (long)((ulong)query.RowLimit) + 1L);
							}
							if (num2 < num)
							{
								num2 = ((num == int.MaxValue) ? num : (num + 1));
							}
						}
						int num4 = -1;
						int num5 = -1;
						stringBuilder.Append("<In><FieldRef Name=\"ID\" /><Values>");
						iss.PagedSearchIDs = new List<string>(num2 - num + 1);
						for (int i = num; i <= num2; i++)
						{
							string text3 = iss.SearchIDs[i];
							int num6;
							if (int.TryParse(text3, out num6))
							{
								stringBuilder.AppendFormat("<Value Type=\"Counter\">{0}</Value>", text3);
								if (num6 < num4 || num4 == -1)
								{
									num4 = num6;
								}
								if (num6 > num5 || num5 == -1)
								{
									num5 = num6;
								}
								iss.PagedSearchIDs.Add(text3);
							}
							else
							{
								num6 = 0;
							}
						}
						stringBuilder.Append("</Values></In>");
						if (iss.SearchAttempt == SPDataSourceView.SearchAttempt.Upscoped)
						{
							string text4 = null;
							if (!flag && num4 != -1)
							{
								iss.MoreItemsAvailable = num2 != iss.SearchIDs.Count - 1;
								text4 = "Paged=TRUE&p_ID=" + (num4 - 1).ToString(CultureInfo.InvariantCulture);
							}
							else if (flag && num5 != -1)
							{
								iss.MoreItemsAvailable = num != iss.SearchIDs.Count - 1;
								text4 = "Paged=TRUE&p_SortBehavior=0&p_ID=" + (num5 + 1).ToString(CultureInfo.InvariantCulture);
							}
							if (text4 != null)
							{
								query.ListItemCollectionPosition = new SPListItemCollectionPosition(text4);
							}
							iss.FirstID = iss.SearchIDs[num];
							iss.LastID = iss.SearchIDs[num2];
						}
					}
				}
				string text5 = stringBuilder.ToString();
				string query2 = query.Query;
				string text6 = query2;
				if (!string.IsNullOrEmpty(text5))
				{
					text6 = SPDataSourceView.InsertIntoClause(query2, text5);
				}
				if (text6 != query2)
				{
					ULS.SendTraceTag(7968609U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "Updating List Query For List search. New Query is " + text6);
					query.Query = text6;
				}
			}
		}

		// Token: 0x060165A7 RID: 91559 RVA: 0x0088C874 File Offset: 0x0088AA74
		internal IEnumerable ExecuteSelect(DataSourceSelectArguments selectArguments, string aggregateString, bool wantReturn, BaseXsltListWebPart webpart, out SPListItem listItem, out SPListItemCollection listItems, out string[] fieldList)
		{
			listItem = null;
			listItems = null;
			fieldList = null;
			SPDataSourceView.InlineSearchState inlineSearchState = new SPDataSourceView.InlineSearchState();
			inlineSearchState.SearchAttempt = SPDataSourceView.SearchAttempt.None;
			string text = "";
			SPContext context = SPContext.GetContext(HttpContext.Current);
			SPList splist = null;
			SPWeb spweb = null;
			this.selectParametersDictionary = null;
			Guid guid;
			string text2;
			Guid guid2;
			string text3;
			Guid guid3;
			string text4;
			Guid guid4;
			SPResourcePath spresourcePath;
			SortedList<string, object> sortedList;
			this.GetContextInfoFromParameter(this.SelectParametersDictionary, out guid, out text2, out guid2, out text3, out guid3, out text4, out guid4, out spresourcePath, out sortedList);
			try
			{
				if (this.DataSourceMode == SPDataSourceMode.List)
				{
					spweb = this.GetWeb(context, guid, text2);
					if (this.curList == null)
					{
						this.curList = this.GetList(context, spweb, guid2, text3);
					}
					splist = this.curList;
					SPFolder spfolder = null;
					if (guid4 != Guid.Empty)
					{
						spfolder = splist.Folders[guid4].Folder;
					}
					else if (!SPResourcePath.IsNullOrEmpty(spresourcePath))
					{
						spfolder = new SPFolder(spweb, spresourcePath, true, Guid.Empty);
					}
					if (spfolder != null && spfolder.ParentWeb != null && !string.IsNullOrEmpty(spfolder.ParentWeb.Url))
					{
						text = SPUrlUtility.CombineUrl(spfolder.ParentWeb.Url, spfolder.Url);
						this.selectParametersDictionary.Add(SPInlineSearch.FolderUrl, text);
					}
				}
			}
			catch (Exception)
			{
			}
			this.GetSearchIDs(ref inlineSearchState);
			string text5;
			if (this.SelectParametersDictionary.TryGetValue(SPInlineSearch.IsUpscoped, out text5))
			{
				inlineSearchState.ShouldUpscope = string.Equals("true", text5, StringComparison.OrdinalIgnoreCase);
			}
			XsltListViewWebPart xsltListViewWebPart = webpart as XsltListViewWebPart;
			bool flag = xsltListViewWebPart != null && xsltListViewWebPart.ShouldRenderAsParentHierarchy;
			HierarchyIntrinsicFields hierarchyIntrinsicFields = ((xsltListViewWebPart == null) ? null : xsltListViewWebPart._hierarchyFields);
			if (flag && this.SelectParametersDictionary.ContainsKey(SPInlineSearch.SearchIDsParameter))
			{
				flag = false;
				xsltListViewWebPart.OverrideShouldRenderAsParentHierarchy(false);
			}
			EventArgs e = new EventArgs();
			((SPDataSource)this.DataSourceOwner).OnSelecting(e);
			this.propertyDescriptorCache = null;
			Parameter parameter = null;
			Parameter parameter2 = null;
			Parameter parameter3 = null;
			string text6 = null;
			uint num = 0U;
			if (selectArguments.StartRowIndex == 0 && selectArguments.MaximumRows == 0 && this.DataSourceMode == SPDataSourceMode.List)
			{
				int num2;
				int maxValue;
				this.GetPagingInfoFromSelectParameter(out num2, out maxValue, out text6, out parameter, out parameter2, out parameter3);
				if (parameter != null && text6 != null)
				{
					int? num3 = null;
					if (HttpContext.Current != null && HttpContext.Current.Request != null)
					{
						num3 = SPRequestParameterUtility.GetValue<int?>(HttpContext.Current.Request, "FirstRow");
					}
					if (!flag && num3 != null && num3.Value > 0)
					{
						num2 = 0;
						maxValue = int.MaxValue;
					}
					else
					{
						num2 = ((num2 <= 0) ? 0 : (num2 - 1));
					}
					selectArguments.StartRowIndex = num2;
					selectArguments.MaximumRows = maxValue;
				}
				else if (maxValue > 0)
				{
					num = Convert.ToUInt32(maxValue);
				}
			}
			if (flag)
			{
				selectArguments.StartRowIndex = 0;
				selectArguments.MaximumRows = int.MaxValue;
			}
			StringBuilder stringBuilder = new StringBuilder(1024);
			stringBuilder.Append(selectArguments.MaximumRows.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append('_');
			stringBuilder.Append(selectArguments.RetrieveTotalRowCount.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append('_');
			if (!string.IsNullOrEmpty(selectArguments.SortExpression))
			{
				stringBuilder.Append(selectArguments.SortExpression);
			}
			stringBuilder.Append('_');
			stringBuilder.Append(selectArguments.StartRowIndex.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append('_');
			stringBuilder.Append(selectArguments.TotalRowCount.ToString(CultureInfo.InvariantCulture));
			this.selectParametersDictionary = null;
			this.GetContextInfoFromParameter(this.SelectParametersDictionary, out guid, out text2, out guid2, out text3, out guid3, out text4, out guid4, out spresourcePath, out sortedList);
			if (!string.IsNullOrEmpty(text))
			{
				this.selectParametersDictionary.Add(SPInlineSearch.FolderUrl, text);
			}
			stringBuilder.Append('_');
			stringBuilder.Append(guid.ToString());
			stringBuilder.Append('_');
			if (!string.IsNullOrEmpty(text2))
			{
				stringBuilder.Append(text2);
			}
			stringBuilder.Append('_');
			stringBuilder.Append(guid2.ToString());
			stringBuilder.Append('_');
			if (!string.IsNullOrEmpty(text3))
			{
				stringBuilder.Append(text3);
			}
			stringBuilder.Append('_');
			stringBuilder.Append(guid3.ToString());
			stringBuilder.Append('_');
			stringBuilder.Append(text4);
			stringBuilder.Append('_');
			stringBuilder.Append(guid4.ToString());
			stringBuilder.Append('_');
			if (!string.IsNullOrEmpty(this.SelectCommand))
			{
				stringBuilder.Append(this.SelectCommand);
			}
			stringBuilder.Append('_');
			foreach (KeyValuePair<string, object> keyValuePair in sortedList)
			{
				if (keyValuePair.Value != null)
				{
					stringBuilder.Append('_');
					stringBuilder.Append(keyValuePair.Value.ToString());
				}
			}
			string text7 = stringBuilder.ToString();
			string text8 = text7 + "_TotalRowCount";
			string text9 = text7 + "_PageParam";
			if (this.previousSelectResults[text7] != null && wantReturn)
			{
				IEnumerable enumerable = (IEnumerable)this.previousSelectResults[text7];
				if (selectArguments.RetrieveTotalRowCount)
				{
					selectArguments.TotalRowCount = (int)this.previousSelectResults[text8];
				}
				if (parameter != null)
				{
					parameter.DefaultValue = (string)this.previousSelectResults[text9];
				}
				return enumerable;
			}
			IEnumerable enumerable2 = null;
			try
			{
				spweb = this.GetWeb(context, guid, text2);
				this.totalNumberOfRows = 0;
				string text10 = "";
				string text11 = "";
				string text12 = "";
				string text13 = "";
				string text14 = "";
				string empty = string.Empty;
				string empty2 = string.Empty;
				uint num4 = 0U;
				bool flag2 = xsltListViewWebPart != null && xsltListViewWebPart.InGridFullRender;
				bool flag3 = false;
				if (xsltListViewWebPart != null && xsltListViewWebPart.DatesInUTC)
				{
					flag3 = true;
				}
				switch (this.DataSourceMode)
				{
				case SPDataSourceMode.List:
					inlineSearchState.DoneSearching = false;
					while (!inlineSearchState.DoneSearching)
					{
						if (SPDataSourceView.DebugDelay != 0)
						{
							Thread.Sleep(SPDataSourceView.DebugDelay);
						}
						inlineSearchState.DoneSearching = true;
						inlineSearchState.SearchIDs = null;
						inlineSearchState.PagedSearchIDs = null;
						try
						{
							SPQuery spquery = new SPQuery();
							if (!wantReturn && spweb != null && spweb.Exists)
							{
								spquery.ViewFieldsOnly = true;
								if (flag2)
								{
									spquery.DatesInUtc = true;
									spquery.HasViewFields = true;
								}
								else
								{
									spquery.RenderForDataView = true;
									if (flag3)
									{
										spquery.DatesInUtc = true;
									}
									spquery.UseServerDataFormat = this.UseServerDataFormat;
								}
							}
							this.GetQueryAndFieldStringFromSelectCommand(out text11, out text12, out text10, out text13, out text14, out fieldList, out num4, out empty, out empty2, sortedList, selectArguments, webpart);
							if (this.curList == null)
							{
								this.curList = this.GetList(context, spweb, guid2, text3);
							}
							splist = this.curList;
							spquery.Query = text11;
							spquery.Method = text12;
							spquery.ExpandUserField = true;
							if (!string.IsNullOrEmpty(text10))
							{
								spquery.ViewFields = text10;
							}
							if (!string.IsNullOrEmpty(aggregateString))
							{
								spquery.Aggregate = aggregateString;
							}
							if (guid4 != Guid.Empty)
							{
								spquery.Folder = splist.Folders[guid4].Folder;
							}
							else if (!SPResourcePath.IsNullOrEmpty(spresourcePath))
							{
								spquery.Folder = new SPFolder(spweb, spresourcePath, true, Guid.Empty);
							}
							if (this.MeetingInstanceId != null)
							{
								spquery.MeetingInstanceId = this.MeetingInstanceId.Value;
							}
							if (!string.IsNullOrEmpty(empty))
							{
								spquery.Joins = empty;
							}
							if (!string.IsNullOrEmpty(empty2))
							{
								spquery.ProjectedFields = empty2;
							}
							inlineSearchState.NewScope = this.ModifyScopeForInlineSearch(spquery, ref inlineSearchState);
							if (inlineSearchState.NewScope != SPViewScope.Default)
							{
								spquery.ViewAttributes = "Scope=\"" + inlineSearchState.NewScope.ToString() + "\"";
							}
							bool flag4 = false;
							if (this.IncludeRootFolder)
							{
								if (this.List != null && this.List.BaseTemplate == SPListTemplateType.DiscussionBoard && !SPResourcePath.IsNullOrEmpty(spresourcePath))
								{
									flag4 = true;
									SPDataSourceView.RemoveOverrideFromQuery(spquery);
								}
								else
								{
									SPQuery spquery2 = spquery;
									spquery2.ViewAttributes += " IncludeRootFolder=\"TRUE\"";
								}
							}
							if (this.RecurrenceRowset)
							{
								spquery.ExpandRecurrence = true;
							}
							if (!string.IsNullOrEmpty(text10))
							{
								spquery.ViewFields = text10;
							}
							if (parameter != null && text6 != null)
							{
								spquery.RowLimit = Convert.ToUInt32(selectArguments.MaximumRows);
								SPListItemCollectionPosition splistItemCollectionPosition = new SPListItemCollectionPosition(text6);
								spquery.ListItemCollectionPosition = splistItemCollectionPosition;
							}
							else if (num4 > 0U)
							{
								spquery.RowLimit = num4;
							}
							else if (num > 0U)
							{
								spquery.RowLimit = num;
							}
							if (webpart != null && webpart.RenderListDataParameters != null)
							{
								if (!string.IsNullOrWhiteSpace(webpart.RenderListDataParameters.Paging))
								{
									spquery.ListItemCollectionPosition = new SPListItemCollectionPosition(webpart.RenderListDataParameters.Paging);
								}
								if (!string.IsNullOrWhiteSpace(webpart.RenderListDataParameters.FolderServerRelativeUrl))
								{
									spquery.Folder = splist.ParentWeb.GetFolder(SPResourcePath.FromDecodedUrlUnsafe(webpart.RenderListDataParameters.FolderServerRelativeUrl, false));
								}
							}
							if (webpart != null && webpart.RenderListDataParameters != null && (webpart.RenderListDataParameters.RenderOptions & SPRenderListDataOptions.DisableAutoHyperlink) == SPRenderListDataOptions.DisableAutoHyperlink)
							{
								spquery.AutoHyperlink = false;
							}
							else
							{
								spquery.AutoHyperlink = true;
							}
							if (sortedList.ContainsKey("ItemIdQuery"))
							{
								spquery.ItemIdQuery = true;
							}
							inlineSearchState.FirstID = null;
							inlineSearchState.LastID = null;
							inlineSearchState.MoreItemsAvailable = false;
							if (webpart != null)
							{
								XmlElement xmlElement = SPDataSourceView.ModifyQueryForMultipleFilters(splist, "<View><Query>" + spquery.Query + "</Query></View>", webpart.FilterOperations, webpart.RenderListDataParameters != null && webpart.RenderListDataParameters.AllowMultipleValueFilterForTaxonomyFields);
								if (xmlElement != null)
								{
									spquery.Query = xmlElement.FirstChild.InnerXml;
								}
								if (xsltListViewWebPart != null)
								{
									if (xsltListViewWebPart.IsModernUI)
									{
										spquery.AllowIncrementalResults = true;
									}
									spquery.EnableDynamicFieldIndexing = !flag;
								}
							}
							this.ModifyQueryForInlineSearch(spquery, ref inlineSearchState);
							if (flag)
							{
								QueryViewFieldsHandler queryViewFieldsHandler = new QueryViewFieldsHandler(spquery.ViewFields);
								if (!string.IsNullOrEmpty(spquery.Query))
								{
									XDocument xdocument = XDocument.Parse("<Query>" + spquery.Query + "</Query>");
									queryViewFieldsHandler.ViewFieldNames.AddRange(from xattr in xdocument.Descendants("OrderBy").Descendants<XElement>("FieldRef").Attributes("Name")
										select xattr.Value);
									xdocument.Descendants("Where").Remove<XElement>();
									bool flag5 = xsltListViewWebPart.FilterOperations.Values.Any<FilterOperation>((FilterOperation filterOperation) => filterOperation.IsFieldLookupId);
									if (xsltListViewWebPart == null || (xsltListViewWebPart.ConnectionFilters.Count == 0 && !flag5))
									{
										spquery.Query = xdocument.ToString();
									}
								}
								queryViewFieldsHandler.ViewFieldNames.AddRange(new string[] { "ID", hierarchyIntrinsicFields.ParentID, hierarchyIntrinsicFields.Order });
								spquery.ViewFields = queryViewFieldsHandler.ComplementViewFields();
								spquery.RowLimit = 2147483647U;
								spweb.Request.SetVar(SPAlternateUrl.ContextUri.ToString(), "IgnoreQString", "True");
							}
							listItems = splist.GetItems(spquery);
							this.List.queryForHierarchy = spquery;
							if (parameter != null && text6 != null)
							{
								if (wantReturn)
								{
									enumerable2 = this.ConvertToIEnumerableWrappers(listItems, fieldList);
								}
								else
								{
									num4 = (uint)listItems.Count;
								}
								if (inlineSearchState.SearchAttempt == SPDataSourceView.SearchAttempt.Upscoped && listItems != null && inlineSearchState.PagedSearchIDs != null)
								{
									listItems.RequestedSearchIDs = inlineSearchState.PagedSearchIDs;
									listItems.UpdateListItemPosition(inlineSearchState.FirstID, inlineSearchState.MoreItemsAvailable ? inlineSearchState.LastID : null);
								}
								if (listItems.ListItemCollectionPosition != null)
								{
									parameter.DefaultValue = listItems.ListItemCollectionPosition.PagingInfo;
								}
								else
								{
									parameter.DefaultValue = string.Empty;
								}
								this.previousSelectResults[text9] = parameter.DefaultValue;
								if (parameter2 != null)
								{
									if (listItems.PreviousPage != null)
									{
										parameter2.DefaultValue = listItems.PreviousPage.PagingInfo;
									}
									else
									{
										parameter2.DefaultValue = string.Empty;
									}
								}
								if (parameter3 != null)
								{
									parameter3.DefaultValue = listItems.RowCount;
								}
							}
							else
							{
								if (wantReturn)
								{
									enumerable2 = this.ConvertToIEnumerableWrappers(listItems, selectArguments.StartRowIndex, selectArguments.MaximumRows, fieldList);
								}
								if (selectArguments.RetrieveTotalRowCount)
								{
									this.totalNumberOfRows = listItems.Count;
								}
							}
							if (flag4)
							{
								SPQuery spquery3 = new SPQuery(spquery);
								string query = spquery.Query;
								spquery3.Query = DataFormWebPart.UpdateRootFolderQuery(query, spresourcePath);
								spquery3.Folder = null;
								spquery3.ListItemCollectionPosition = null;
								spquery3.RowLimit = 1U;
								spquery3.QueryOpt = SPQuery.SPQueryOpt.FileRef;
								listItems = new SPListItemCollection(splist.GetItems(spquery3), listItems);
							}
							this.ListItems = listItems;
						}
						catch (SPQueryThrottledException)
						{
							if (SPRequestModule.IsCsomRestRequest(HttpContext.Current) && webpart.HasGroupBy)
							{
								HttpResponse response = HttpContext.Current.Response;
								response.AddHeader("SPGroupThrottle", "1");
							}
							switch (inlineSearchState.SearchAttempt)
							{
							case SPDataSourceView.SearchAttempt.None:
								throw;
							case SPDataSourceView.SearchAttempt.Upscoped:
							case SPDataSourceView.SearchAttempt.RespectView:
								inlineSearchState.SearchAttempt = SPDataSourceView.SearchAttempt.ForceNoResults;
								inlineSearchState.DoneSearching = false;
								break;
							case SPDataSourceView.SearchAttempt.RecursiveView:
								inlineSearchState.SearchAttempt = SPDataSourceView.SearchAttempt.RespectView;
								inlineSearchState.DoneSearching = false;
								break;
							default:
								throw;
							}
						}
					}
					break;
				case SPDataSourceMode.ListOfLists:
				{
					SPListCollection lists = spweb.Lists;
					enumerable2 = this.ConvertToIEnumerableWrappers(lists, selectArguments.StartRowIndex, selectArguments.MaximumRows);
					this.totalNumberOfRows = lists.Count;
					break;
				}
				case SPDataSourceMode.CrossList:
				{
					SPSiteDataQuery spsiteDataQuery = new SPSiteDataQuery();
					this.GetQueryAndFieldStringFromSelectCommand(out text11, out text12, out text10, out text13, out text14, out fieldList, out num4, out empty, out empty2, sortedList, selectArguments, webpart);
					if (!string.IsNullOrEmpty(text11))
					{
						spsiteDataQuery.Query = text11;
					}
					if (!string.IsNullOrEmpty(text13))
					{
						spsiteDataQuery.Lists = text13;
					}
					if (!string.IsNullOrEmpty(text14))
					{
						spsiteDataQuery.Webs = text14;
					}
					if (!string.IsNullOrEmpty(text10))
					{
						spsiteDataQuery.ViewFields = text10;
					}
					if (num4 > 0U)
					{
						spsiteDataQuery.RowLimit = num4;
					}
					enumerable2 = spweb.GetSiteData(spsiteDataQuery).DefaultView;
					break;
				}
				case SPDataSourceMode.Webs:
				{
					SPWebCollection subwebsForCurrentUser = spweb.GetSubwebsForCurrentUser();
					enumerable2 = this.ConvertToIEnumerableWrappers(subwebsForCurrentUser, selectArguments.StartRowIndex, selectArguments.MaximumRows);
					this.totalNumberOfRows = subwebsForCurrentUser.Count;
					break;
				}
				case SPDataSourceMode.ListItem:
					listItem = null;
					try
					{
						if (this.curList == null)
						{
							this.curList = this.GetList(context, spweb, guid2, text3);
						}
						splist = this.curList;
						if (guid3 != Guid.Empty)
						{
							listItem = splist.GetItemByUniqueId(guid3);
						}
						else
						{
							if (!string.IsNullOrEmpty(text4) && text4 != 0.ToString(CultureInfo.InvariantCulture))
							{
								try
								{
									if (splist.HasExternalDataSource)
									{
										if (context.ListItem != null && context.ListItem.ParentList.ID == splist.ID && (string)context.ListItem["BdcIdentity"] == text4)
										{
											listItem = context.ListItem;
										}
										else
										{
											SPListItemCollection items = this.List.GetItems(SPQuery.TrivialQueryExternalList);
											listItem = splist.DataSource.GetListItemByBdcIdentity(items, text4);
										}
									}
									else
									{
										int num5;
										if (!int.TryParse(text4, NumberStyles.Number, CultureInfo.InvariantCulture, out num5))
										{
											num5 = 0;
										}
										if (num5 > 0)
										{
											listItem = splist.GetItemById(num5.ToString(CultureInfo.InvariantCulture), num5, null, false, null, false, new bool?(true), this.DataViewRender);
										}
									}
									goto IL_0F71;
								}
								catch (ArgumentException)
								{
									goto IL_0F71;
								}
							}
							if ((string.IsNullOrEmpty(text4) || text4 == 0.ToString(CultureInfo.InvariantCulture)) && context.ListItem != null && splist.ID == context.ListItem.ParentList.ID && ((context.ListItem.HasExternalDataSource && context.ListItem["BdcIdentity"] != null) || context.ListItem.ID != 0 || context.FormContext.FormMode == SPControlMode.New))
							{
								listItem = context.ListItem;
							}
							else if (this.dfwp != null && this.dfwp.PageType == PAGETYPE.PAGE_NEWFORM)
							{
								listItem = splist.AddItem();
							}
						}
						IL_0F71:
						if (listItem == null)
						{
							this.GetQueryAndFieldStringFromSelectCommand(out text11, out text12, out text10, out text13, out text14, out fieldList, out num4, out empty, out empty2, sortedList, selectArguments, webpart);
							SPQuery spquery4 = new SPQuery();
							spquery4.Query = text11;
							spquery4.Method = text12;
							spquery4.ExpandUserField = true;
							spquery4.Joins = empty;
							spquery4.ProjectedFields = empty2;
							spquery4.RowLimit = 1U;
							if (!string.IsNullOrEmpty(text10))
							{
								spquery4.ViewFields = text10;
							}
							SPListItemCollection items2 = splist.GetItems(spquery4);
							if (splist.HasExternalDataSource || items2.Count > 0)
							{
								listItem = (SPListItem)items2.ItemAtIndex(0);
							}
						}
					}
					catch (Exception ex)
					{
						listItem = null;
						throw new InvalidOperationException(SPResource.GetString("FailedToBindToListItem", new object[0]), ex);
					}
					enumerable2 = this.ConvertToIEnumerableWrappers(listItem);
					if (listItem != null)
					{
						listItems = listItem.ListItems;
					}
					break;
				}
				if (selectArguments.RetrieveTotalRowCount)
				{
					selectArguments.TotalRowCount = this.totalNumberOfRows;
					this.previousSelectResults[text8] = this.totalNumberOfRows;
				}
				this.previousSelectResults[text7] = enumerable2;
			}
			finally
			{
				if (!this.bWebFromList && spweb != null && spweb != context.Web)
				{
					spweb.Close();
				}
				if (this.curWeb != null && this.curWeb != context.Web)
				{
					this.curWeb.Close();
					this.curWeb = null;
				}
			}
			return enumerable2;
		}

		// Token: 0x060165A8 RID: 91560 RVA: 0x0088DADC File Offset: 0x0088BCDC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override IEnumerable ExecuteSelect(DataSourceSelectArguments selectArguments)
		{
			SPListItem splistItem = null;
			SPListItemCollection splistItemCollection = null;
			string[] array = null;
			return this.ExecuteSelect(selectArguments, null, true, null, out splistItem, out splistItemCollection, out array);
		}

		// Token: 0x060165A9 RID: 91561 RVA: 0x0088DB00 File Offset: 0x0088BD00
		protected bool GetQueryAndFieldStringFromSelectCommand(out string formattedQuery, out string formattedViewFields, out string formattedList, out string formattedWeb, out string[] fieldList, out uint nRowLimit, SortedList<string, object> queryParameters, DataSourceSelectArguments selectArguments)
		{
			string text;
			string text2;
			string text3;
			return this.GetQueryAndFieldStringFromSelectCommand(out formattedQuery, out text, out formattedViewFields, out formattedList, out formattedWeb, out fieldList, out nRowLimit, out text2, out text3, queryParameters, selectArguments, null);
		}

		// Token: 0x060165AA RID: 91562 RVA: 0x0088DB28 File Offset: 0x0088BD28
		private bool GetQueryAndFieldStringFromSelectCommand(out string formattedQuery, out string formattedMethod, out string formattedViewFields, out string formattedList, out string formattedWeb, out string[] fieldList, out uint nRowLimit, out string joins, out string projectedFields, SortedList<string, object> queryParameters, DataSourceSelectArguments selectArguments, BaseXsltListWebPart webpart)
		{
			formattedMethod = string.Empty;
			formattedViewFields = string.Empty;
			formattedQuery = string.Empty;
			formattedList = string.Empty;
			formattedWeb = string.Empty;
			joins = string.Empty;
			projectedFields = string.Empty;
			nRowLimit = 0U;
			fieldList = null;
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			string text = SPDataSourceView.ReplaceCAMLParametersWithValues(queryParameters, this.SelectCommand, webpart);
			string text2 = SPDataSourceView.GenerateOrderBy(selectArguments, currentCulture);
			if (!string.IsNullOrEmpty(text))
			{
				string text3 = text.ToLower(currentCulture);
				formattedQuery = SPDataSourceView.GenerateFormattedQuery(text2, text, text3);
				formattedMethod = SPDataSourceView.GenerateFormattedMethod(text);
				this.IncludeHidden = SPDataSourceView.GenerateFormattedView(text, text3, out formattedViewFields, out fieldList);
				formattedList = SPDataSourceView.GenerateFormattedList(text, text3);
				formattedWeb = SPDataSourceView.GenerateFormattedWeb(text, text3);
				nRowLimit = SPDataSourceView.GenerateRowLimit(text, text3);
				joins = SPDataSourceView.GenerateFormattedValues(text, text3, "joins", true);
				projectedFields = SPDataSourceView.GenerateFormattedValues(text, text3, "projectedfields", true);
			}
			else if (!string.IsNullOrEmpty(text2))
			{
				formattedQuery += "<OrderBy>";
				formattedQuery += text2;
				formattedQuery += "</OrderBy>";
			}
			return true;
		}

		// Token: 0x060165AB RID: 91563 RVA: 0x0088DC38 File Offset: 0x0088BE38
		internal static string GenerateOrderBy(DataSourceSelectArguments selectArguments, CultureInfo cultureToUse)
		{
			string text = selectArguments.SortExpression.Trim();
			StringBuilder stringBuilder = new StringBuilder();
			if (!string.IsNullOrEmpty(text))
			{
				string text2 = text;
				bool flag = true;
				string text3 = " DESC";
				if (text.Length > text3.Length && text.Substring(text.Length - text3.Length).ToUpper(cultureToUse) == " DESC")
				{
					flag = false;
					text2 = text.Substring(0, text.Length - text3.Length);
				}
				stringBuilder.Append("<FieldRef Name=\"");
				stringBuilder.Append(SPEncode.HtmlEncode(text2));
				stringBuilder.Append("\" Ascending=\"");
				stringBuilder.Append(flag.ToString().ToUpper(cultureToUse));
				stringBuilder.Append("\"></FieldRef>");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060165AC RID: 91564 RVA: 0x0088DD08 File Offset: 0x0088BF08
		internal static uint GenerateRowLimit(string formattedView, string formattedViewLower)
		{
			uint num = 0U;
			string text = "<rowlimit>";
			string text2 = "</rowlimit>";
			int num2 = formattedViewLower.IndexOf(text);
			int num3 = formattedViewLower.IndexOf(text2);
			if (num2 >= 0 && num3 > num2)
			{
				num = Convert.ToUInt32(formattedView.Substring(num2 + text.Length, num3 - num2 - text.Length), CultureInfo.InvariantCulture);
			}
			return num;
		}

		// Token: 0x060165AD RID: 91565 RVA: 0x0088DD62 File Offset: 0x0088BF62
		internal static string GenerateFormattedWeb(string formattedView, string formattedViewLower)
		{
			return SPDataSourceView.GenerateFormattedValues(formattedView, formattedViewLower, "webs");
		}

		// Token: 0x060165AE RID: 91566 RVA: 0x0088DD70 File Offset: 0x0088BF70
		internal static string GenerateFormattedList(string formattedView, string formattedViewLower)
		{
			return SPDataSourceView.GenerateFormattedValues(formattedView, formattedViewLower, "lists");
		}

		// Token: 0x060165AF RID: 91567 RVA: 0x0088DD7E File Offset: 0x0088BF7E
		internal static string GenerateFormattedValues(string formattedValue, string formattedValueLower, string lookupString)
		{
			return SPDataSourceView.GenerateFormattedValues(formattedValue, formattedValueLower, lookupString, false);
		}

		// Token: 0x060165B0 RID: 91568 RVA: 0x0088DD8C File Offset: 0x0088BF8C
		internal static string GenerateFormattedValues(string formattedValue, string formattedValueLower, string lookupString, bool inner)
		{
			string text = "<" + lookupString;
			string text2 = "</" + lookupString + ">";
			int num = formattedValueLower.IndexOf(text);
			int num2 = formattedValueLower.IndexOf(text2);
			if (num < 0 || num2 <= num)
			{
				return string.Empty;
			}
			if (inner)
			{
				return formattedValue.Substring(num + text.Length + 1, num2 - num - text.Length - 1);
			}
			return formattedValue.Substring(num, num2 - num + text2.Length);
		}

		// Token: 0x060165B1 RID: 91569 RVA: 0x0088DE08 File Offset: 0x0088C008
		internal static string GenerateFormattedQuery(string orderByClauseWithoutOuterElements, string formattedView, string formattedViewLower)
		{
			string text = string.Empty;
			string text2 = "<query>";
			string text3 = "</query>";
			int num = formattedViewLower.IndexOf(text2);
			int num2 = formattedViewLower.IndexOf(text3);
			if (num < 0 || num2 <= num)
			{
				return string.Empty;
			}
			text = formattedView.Substring(num + text2.Length, num2 - num - text2.Length);
			if (string.IsNullOrEmpty(orderByClauseWithoutOuterElements))
			{
				return text;
			}
			int num3 = text.IndexOf("</OrderBy>", StringComparison.InvariantCultureIgnoreCase);
			StringBuilder stringBuilder;
			if (num3 < 0)
			{
				stringBuilder = new StringBuilder(text);
				stringBuilder.Append("<OrderBy>");
				stringBuilder.Append(orderByClauseWithoutOuterElements);
				stringBuilder.Append("</OrderBy>");
			}
			else
			{
				stringBuilder = new StringBuilder();
				stringBuilder.Append(text.Substring(0, num3));
				stringBuilder.Append(orderByClauseWithoutOuterElements);
				stringBuilder.Append(text.Substring(num3));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060165B2 RID: 91570 RVA: 0x0088DEEC File Offset: 0x0088C0EC
		internal static string GenerateFormattedMethod(string formattedView)
		{
			string text = "<Method";
			string text2 = "</Method>";
			int num = formattedView.IndexOf(text, StringComparison.Ordinal);
			if (num >= 0)
			{
				int num2 = formattedView.IndexOf(text2, num + text.Length, StringComparison.Ordinal);
				if (num2 >= 0)
				{
					return formattedView.Substring(num, num2 - num + text2.Length);
				}
				string text3 = "/>";
				int num3 = formattedView.IndexOf(text3, num + text.Length, StringComparison.Ordinal);
				if (num3 >= 0)
				{
					return formattedView.Substring(num, num3 - num + text3.Length);
				}
			}
			return string.Empty;
		}

		// Token: 0x060165B3 RID: 91571 RVA: 0x0088DF74 File Offset: 0x0088C174
		internal static bool GenerateFormattedView(string formattedView, string formattedViewLower, out string formattedViewFields, out string[] fieldList)
		{
			bool flag = false;
			formattedViewFields = string.Empty;
			fieldList = null;
			string text = "<viewfields>";
			string text2 = "</viewfields>";
			int num = formattedViewLower.IndexOf(text);
			int num2 = formattedViewLower.IndexOf(text2);
			if (num >= 0 && num2 > num)
			{
				formattedViewFields = formattedView.Substring(num + text.Length, num2 - num - text.Length);
				string text3 = "<viewfields>";
				text3 += formattedViewFields;
				text3 += "</viewfields>";
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text3)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				XmlNodeList childNodes = xmlDocument.FirstChild.ChildNodes;
				fieldList = new string[childNodes.Count];
				for (int i = 0; i < childNodes.Count; i++)
				{
					fieldList[i] = ((XmlElement)childNodes[i]).GetAttribute("Name");
				}
				flag = true;
			}
			return flag;
		}

		// Token: 0x060165B4 RID: 91572 RVA: 0x0088E08C File Offset: 0x0088C28C
		internal static string ReplaceCAMLParametersWithValues(SortedList<string, object> queryParameters, string query, DataFormWebPart webpart)
		{
			if (string.IsNullOrEmpty(query))
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(query.Trim());
			foreach (KeyValuePair<string, object> keyValuePair in queryParameters)
			{
				stringBuilder.Replace(string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[] { keyValuePair.Key }), (keyValuePair.Value != null) ? keyValuePair.Value.ToString() : string.Empty);
			}
			if (webpart != null)
			{
				if (webpart.SPList != null && webpart.SPList.HasExternalDataSource)
				{
					stringBuilder.Replace("<Today/>", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
					stringBuilder.Replace("<Today />", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture));
					string text = string.Empty;
					if (webpart.ParameterValues.Collection.ContainsKey("UserID"))
					{
						text = webpart.ParameterValues.Collection["UserID"].ToString();
					}
					else if (SPUtilityInternal.IsUserAuthenticated)
					{
						text = ((webpart.Web.CurrentUser == null) ? string.Empty : webpart.Web.CurrentUser.Name);
					}
					stringBuilder.Replace("<UserID/>", text);
				}
				foreach (object obj in webpart.ParameterValues.Collection)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					stringBuilder.Replace(string.Format(CultureInfo.InvariantCulture, "{{{0}}}", new object[] { dictionaryEntry.Key }), (dictionaryEntry.Value != null) ? dictionaryEntry.Value.ToString() : string.Empty);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060165B5 RID: 91573 RVA: 0x0088E2AC File Offset: 0x0088C4AC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override int ExecuteDelete(IDictionary keys, IDictionary values)
		{
			if (!this.CanDelete)
			{
				throw new NotSupportedException();
			}
			SPWeb spweb = null;
			SPList splist;
			SPListItem itemById;
			bool listAndListItemFromParameters = this.GetListAndListItemFromParameters(this.DeleteParametersDictionary, out spweb, out splist, out itemById, false);
			using (spweb)
			{
				if (!listAndListItemFromParameters)
				{
					return 0;
				}
				if (splist == null)
				{
					return 0;
				}
				if (itemById == null)
				{
					int num = -1;
					using (IDictionaryEnumerator enumerator = keys.GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
							num = Convert.ToInt32(dictionaryEntry.Value, CultureInfo.InvariantCulture);
						}
					}
					if (num < 0)
					{
						return 0;
					}
					itemById = splist.GetItemById(num);
				}
				if (itemById == null)
				{
					return 0;
				}
				itemById.Recycle();
				this.previousSelectResults.Clear();
				this.OnDataSourceViewChanged(EventArgs.Empty);
			}
			return 1;
		}

		// Token: 0x060165B6 RID: 91574 RVA: 0x0088E3B0 File Offset: 0x0088C5B0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override int ExecuteInsert(IDictionary values)
		{
			if (!this.CanInsert)
			{
				throw new NotSupportedException();
			}
			SPWeb spweb = null;
			SPList splist;
			SPListItem splistItem;
			if (!this.GetListAndListItemFromParameters(this.InsertParametersDictionary, out spweb, out splist, out splistItem, false))
			{
				if (spweb != null)
				{
					spweb.Close();
				}
				return 0;
			}
			SPListItem splistItem2;
			if (this.curItemContext != null)
			{
				splistItem2 = (SPListItem)this.curItemContext.Item;
			}
			else
			{
				splistItem2 = splist.AddItem();
			}
			this.CanonicalizeInput(values);
			foreach (object obj in values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (this.curItemContext == null || !this.curItemContext.SetFields.Contains(dictionaryEntry.Key.ToString()))
				{
					splistItem2[dictionaryEntry.Key.ToString()] = dictionaryEntry.Value;
				}
			}
			splistItem2.Update();
			this.previousSelectResults.Clear();
			if (spweb != null)
			{
				spweb.Close();
			}
			this.OnDataSourceViewChanged(EventArgs.Empty);
			if (this.curItemContext != null)
			{
				SaveButton.HandleNonFatalError(this.curItemContext);
			}
			return 1;
		}

		// Token: 0x060165B7 RID: 91575 RVA: 0x0088E4D8 File Offset: 0x0088C6D8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override int ExecuteUpdate(IDictionary keys, IDictionary values, IDictionary oldValues)
		{
			if (!this.CanUpdate)
			{
				throw new NotSupportedException();
			}
			SPWeb spweb = null;
			SPList splist;
			SPListItem itemById;
			bool listAndListItemFromParameters = this.GetListAndListItemFromParameters(this.UpdateParametersDictionary, out spweb, out splist, out itemById, false);
			using (spweb)
			{
				if (!listAndListItemFromParameters)
				{
					return 0;
				}
				if (splist == null)
				{
					return 0;
				}
				if (itemById == null)
				{
					int num = -1;
					using (IDictionaryEnumerator enumerator = keys.GetEnumerator())
					{
						if (enumerator.MoveNext())
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
							num = Convert.ToInt32(dictionaryEntry.Value, CultureInfo.InvariantCulture);
						}
					}
					if (num < 0)
					{
						return 0;
					}
					itemById = splist.GetItemById(num);
				}
				if (itemById == null)
				{
					return 0;
				}
				this.CanonicalizeInput(values);
				foreach (object obj in values)
				{
					DictionaryEntry dictionaryEntry2 = (DictionaryEntry)obj;
					object obj2 = itemById[dictionaryEntry2.Key.ToString()];
					object obj3 = oldValues[dictionaryEntry2.Key.ToString()];
					if (obj2 == null || string.IsNullOrEmpty(obj2.ToString()))
					{
					}
					if (obj3 == null || string.IsNullOrEmpty(obj3.ToString()))
					{
					}
					itemById[dictionaryEntry2.Key.ToString()] = dictionaryEntry2.Value;
				}
				itemById.Update();
				if (this.curItemContext != null && this.curItemContext.FormContext.UploadMode && SPUtility.IsCheckedOut(itemById))
				{
					itemById.File.CheckIn(string.Empty);
				}
				this.previousSelectResults.Clear();
				this.OnDataSourceViewChanged(EventArgs.Empty);
				if (this.curItemContext != null)
				{
					SaveButton.HandleNonFatalError(this.curItemContext);
				}
			}
			return 1;
		}

		// Token: 0x060165B8 RID: 91576 RVA: 0x0088E704 File Offset: 0x0088C904
		private void CanonicalizeInput(IDictionary values)
		{
			List<object> list = new List<object>();
			foreach (object obj in values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (dictionaryEntry.Key.ToString() == "ID" || dictionaryEntry.Key.ToString() == "ContentType" || dictionaryEntry.Key.ToString() == "Attachments")
				{
					list.Add(dictionaryEntry.Key);
				}
			}
			foreach (object obj2 in list)
			{
				values.Remove(obj2);
			}
		}

		// Token: 0x060165B9 RID: 91577 RVA: 0x0088E7F0 File Offset: 0x0088C9F0
		private SPWeb GetWeb(SPContext context, Guid webId, string webUrl)
		{
			SPWeb spweb = null;
			try
			{
				if (this.curList != null)
				{
					this.bWebFromList = true;
					spweb = this.curList.Lists.Web;
				}
				else if (webId != Guid.Empty && webId != context.Web.ID)
				{
					spweb = context.Site.OpenWeb(webId);
				}
				else if (!string.IsNullOrEmpty(webUrl) && webUrl != context.Web.Url)
				{
					if (webUrl.ToLower(Thread.CurrentThread.CurrentCulture) == SPDataSourceView.siteCollectionSymbol)
					{
						spweb = context.Site.RootWeb;
					}
					else
					{
						spweb = context.Site.OpenWeb(webUrl);
					}
				}
				else
				{
					spweb = context.Web;
				}
			}
			catch (Exception ex)
			{
				spweb = null;
				throw new InvalidOperationException(SPResource.GetString("FailedToBindToWeb", new object[0]), ex);
			}
			return spweb;
		}

		// Token: 0x060165BA RID: 91578 RVA: 0x0088E8DC File Offset: 0x0088CADC
		private SPList GetList(SPContext context, SPWeb web, Guid listId, string listName)
		{
			SPList splist = null;
			try
			{
				if (listId != Guid.Empty)
				{
					if (context != null && context.ListId == listId)
					{
						splist = context.List;
					}
					if (splist == null)
					{
						splist = web.Lists[listId];
					}
				}
				else if (!string.IsNullOrEmpty(listName))
				{
					splist = web.Lists[listName];
				}
				else
				{
					splist = context.List;
				}
			}
			catch (Exception ex)
			{
				splist = null;
				throw new InvalidOperationException(SPResource.GetString("FailedToBindToList", new object[0]), ex);
			}
			return splist;
		}

		// Token: 0x060165BB RID: 91579 RVA: 0x0088E970 File Offset: 0x0088CB70
		private IEnumerable ConvertToIEnumerableWrappers(SPBaseCollection items, int firstRow, int rowCount)
		{
			return this.ConvertToIEnumerableWrappers(items, firstRow, rowCount, null);
		}

		// Token: 0x060165BC RID: 91580 RVA: 0x0088E97C File Offset: 0x0088CB7C
		private IEnumerable ConvertToIEnumerableWrappers(SPBaseCollection items, string[] fieldList)
		{
			int count = items.Count;
			SPDataSourceViewResultItem[] array = new SPDataSourceViewResultItem[count];
			int num = 0;
			for (int i = 0; i < count; i++)
			{
				array[num++] = new SPDataSourceViewResultItem(this, items.ItemAtIndex(i), fieldList, this.UseInternalName, this.IncludeHidden);
			}
			return array;
		}

		// Token: 0x060165BD RID: 91581 RVA: 0x0088E9CC File Offset: 0x0088CBCC
		private IEnumerable ConvertToIEnumerableWrappers(SPBaseCollection items, int firstRow, int rowCount, string[] fieldList)
		{
			int count = items.Count;
			if (firstRow < 0)
			{
				firstRow = 0;
			}
			if (rowCount <= 0)
			{
				rowCount = count;
			}
			int num = firstRow + rowCount - 1;
			if (num >= count)
			{
				num = count - 1;
				rowCount = num - firstRow + 1;
			}
			SPDataSourceViewResultItem[] array = new SPDataSourceViewResultItem[rowCount];
			int num2 = 0;
			for (int i = firstRow; i <= num; i++)
			{
				array[num2++] = new SPDataSourceViewResultItem(this, items.ItemAtIndex(i), fieldList, this.UseInternalName, this.IncludeHidden);
			}
			return array;
		}

		// Token: 0x060165BE RID: 91582 RVA: 0x0088EA44 File Offset: 0x0088CC44
		private IEnumerable ConvertToIEnumerableWrappers(SPListItem listItem)
		{
			if (listItem == null)
			{
				return new SPDataSourceViewResultItem[0];
			}
			SPContentTypeCollection contentTypes = listItem.ParentList.ContentTypes;
			object obj = null;
			if (!this.curList.HasExternalDataSource)
			{
				obj = listItem["ContentTypeId"];
			}
			SPContentType spcontentType;
			if (obj == null)
			{
				spcontentType = contentTypes[0];
			}
			else
			{
				SPContentTypeId spcontentTypeId = (SPContentTypeId)obj;
				spcontentType = contentTypes[spcontentTypeId];
				if (spcontentType == null)
				{
					spcontentType = contentTypes[0];
				}
			}
			string[] array = null;
			if (spcontentType != null)
			{
				array = new string[spcontentType.Fields.Count];
				for (int i = 0; i < spcontentType.Fields.Count; i++)
				{
					if (this.IncludeHidden || !SPDataSourceView.IsFieldExcluded(spcontentType.Fields[i]))
					{
						array[i] = (this.UseInternalName ? spcontentType.Fields[i].InternalName : spcontentType.Fields[i].Title);
					}
				}
			}
			if (Array.IndexOf<string>(array, "ID") == -1 && this.curList != null && !this.curList.HasExternalDataSource)
			{
				string[] array2 = new string[array.Length + 1];
				array2[0] = "ID";
				array.CopyTo(array2, 1);
				array = array2;
			}
			return new SPDataSourceViewResultItem[]
			{
				new SPDataSourceViewResultItem(this, listItem, array, this.UseInternalName, this.IncludeHidden)
			};
		}

		// Token: 0x060165BF RID: 91583 RVA: 0x0088EB9C File Offset: 0x0088CD9C
		private static bool IsFieldExcluded(string fieldName)
		{
			string[] array = new string[] { "Last_x0020_Modified", "Created_x0020_Date", "UniqueId", "ScopeId", "ProgId" };
			foreach (string text in array)
			{
				if (text == fieldName)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060165C0 RID: 91584 RVA: 0x0088EC08 File Offset: 0x0088CE08
		internal static bool IsFieldExcluded(SPField field, bool bCheckDesignTime)
		{
			if (bCheckDesignTime && SPContext.Current != null && !SPContext.Current.IsDesignTime)
			{
				return false;
			}
			if (field.Fields.List.HasExternalDataSource)
			{
				return field.InternalName.StartsWith("bdilid_", StringComparison.Ordinal);
			}
			return (field.Hidden && ((field.Type != SPFieldType.Lookup && field.Type != SPFieldType.File) || SPDataSourceView.IsFieldExcluded(field.InternalName))) || (field.Type == SPFieldType.Computed && field.FieldReferences == null);
		}

		// Token: 0x060165C1 RID: 91585 RVA: 0x0088EC90 File Offset: 0x0088CE90
		internal static bool IsFieldExcluded(SPField field)
		{
			return SPDataSourceView.IsFieldExcluded(field, true);
		}

		// Token: 0x060165C2 RID: 91586 RVA: 0x0088EC9C File Offset: 0x0088CE9C
		private bool GetListAndListItemFromParameters(Dictionary<string, string> parametersDictionary, out SPWeb createdWeb, out SPList list, out SPListItem listItem, bool bDefaultToContext)
		{
			listItem = null;
			createdWeb = null;
			listItem = null;
			Guid guid;
			string text;
			Guid guid2;
			string text2;
			Guid guid3;
			string text3;
			Guid guid4;
			SPResourcePath spresourcePath;
			SortedList<string, object> sortedList;
			this.GetContextInfoFromParameter(parametersDictionary, out guid, out text, out guid2, out text2, out guid3, out text3, out guid4, out spresourcePath, out sortedList);
			SPContext context = SPContext.GetContext(HttpContext.Current);
			if (this.curList != null)
			{
				list = this.curList;
			}
			else
			{
				SPWeb web = this.GetWeb(context, guid, text);
				list = this.GetList(context, web, guid2, text2);
				if (web != null && web != context.Web)
				{
					createdWeb = web;
				}
			}
			if (this.curListItem != null)
			{
				listItem = this.curListItem;
			}
			else
			{
				try
				{
					if (guid3 != Guid.Empty)
					{
						listItem = list.GetItemByUniqueId(guid3);
					}
					else if (!string.IsNullOrEmpty(text3) && text3 != 0.ToString(CultureInfo.InvariantCulture))
					{
						if (list.HasExternalDataSource)
						{
							if (context.ListItem != null && context.ListItem.ParentList.ID == list.ID && (string)context.ListItem["BdcIdentity"] == text3)
							{
								listItem = context.ListItem;
							}
							else
							{
								SPListItemCollection items = this.List.GetItems(SPQuery.TrivialQueryExternalList);
								listItem = list.DataSource.GetListItemByBdcIdentity(items, text3);
							}
						}
						else
						{
							int num;
							if (!int.TryParse(text3, NumberStyles.Number, CultureInfo.InvariantCulture, out num))
							{
								num = 0;
							}
							if (num > 0)
							{
								listItem = list.GetItemById(num);
							}
						}
					}
					else if (bDefaultToContext && (string.IsNullOrEmpty(text3) || text3 == 0.ToString(CultureInfo.InvariantCulture)))
					{
						listItem = context.ListItem;
					}
				}
				catch (ArgumentException)
				{
				}
			}
			return true;
		}

		// Token: 0x060165C3 RID: 91587 RVA: 0x0088EE70 File Offset: 0x0088D070
		private void GetContextInfoFromParameter(Dictionary<string, string> parametersDictionary, out Guid webId, out string webUrl, out Guid listId, out string listName, out Guid listItemGuid, out string listItemId, out Guid folderId, out SPResourcePath rootFolder, out SortedList<string, object> queryParameters)
		{
			webId = Guid.Empty;
			webUrl = null;
			listId = Guid.Empty;
			listName = null;
			listItemGuid = Guid.Empty;
			listItemId = null;
			folderId = Guid.Empty;
			rootFolder = null;
			queryParameters = new SortedList<string, object>();
			if (parametersDictionary.Count > 0)
			{
				foreach (KeyValuePair<string, string> keyValuePair in parametersDictionary)
				{
					string text = keyValuePair.Key.ToString().ToLower(CultureInfo.InvariantCulture);
					string text2 = string.Empty;
					if (keyValuePair.Value != null)
					{
						text2 = keyValuePair.Value.ToString();
					}
					string text3;
					if ((text3 = text) != null)
					{
						if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6015ef4-1 == null)
						{
							<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6015ef4-1 = new Dictionary<string, int>(8)
							{
								{ "webid", 0 },
								{ "weburl", 1 },
								{ "rootfolder", 2 },
								{ "listid", 3 },
								{ "listname", 4 },
								{ "listitemguid", 5 },
								{ "listitemid", 6 },
								{ "folderid", 7 }
							};
						}
						int num;
						if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6015ef4-1.TryGetValue(text3, out num))
						{
							switch (num)
							{
							case 0:
								try
								{
									if (!string.IsNullOrEmpty(text2))
									{
										if (text2.ToLowerInvariant() == "rootweb")
										{
											webId = SPContext.Current.Site.RootWeb.ID;
										}
										else
										{
											webId = new Guid(text2);
										}
									}
									continue;
								}
								catch (FormatException)
								{
									webId = Guid.Empty;
									continue;
								}
								break;
							case 1:
								break;
							case 2:
								if (keyValuePair.Value != null)
								{
									rootFolder = SPResourcePath.FromNonCanonicalDecodedUrl(keyValuePair.Value.ToString());
									continue;
								}
								continue;
							case 3:
								try
								{
									if (!string.IsNullOrEmpty(text2))
									{
										listId = new Guid(text2);
									}
									continue;
								}
								catch (FormatException)
								{
									listId = Guid.Empty;
									continue;
								}
								goto IL_0235;
							case 4:
								goto IL_0235;
							case 5:
								try
								{
									if (!string.IsNullOrEmpty(text2))
									{
										listItemGuid = new Guid(text2);
									}
									continue;
								}
								catch (FormatException)
								{
									listItemGuid = Guid.Empty;
									continue;
								}
								goto IL_0272;
							case 6:
								goto IL_0272;
							case 7:
								try
								{
									if (!string.IsNullOrEmpty(text2))
									{
										folderId = new Guid(text2);
									}
									continue;
								}
								catch (FormatException)
								{
									folderId = Guid.Empty;
									continue;
								}
								goto IL_02CE;
							default:
								goto IL_02CE;
							}
							if (string.IsNullOrEmpty(keyValuePair.Value.ToString()))
							{
								webUrl = string.Empty;
								continue;
							}
							webUrl = keyValuePair.Value.ToString();
							continue;
							IL_0235:
							listName = keyValuePair.Value.ToString();
							continue;
							IL_0272:
							int num2 = text2.IndexOf('.');
							if (num2 > 0)
							{
								text2 = text2.Substring(0, num2);
							}
							listItemId = 0.ToString(CultureInfo.InvariantCulture);
							if (!string.IsNullOrEmpty(text2))
							{
								listItemId = text2;
								continue;
							}
							continue;
						}
					}
					IL_02CE:
					queryParameters.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}

		// Token: 0x060165C4 RID: 91588 RVA: 0x0088F1FC File Offset: 0x0088D3FC
		private void GetPagingInfoFromSelectParameter(out int startRow, out int maxRows, out string currentPage, out Parameter pageParam, out Parameter prevPageParam, out Parameter rowCountParam)
		{
			startRow = (maxRows = 0);
			currentPage = null;
			pageParam = null;
			prevPageParam = null;
			rowCountParam = null;
			foreach (object obj in this.SelectParameters)
			{
				Parameter parameter = (Parameter)obj;
				string text = parameter.Name.ToLower(CultureInfo.InvariantCulture);
				string defaultValue = parameter.DefaultValue;
				string text2;
				if ((text2 = text) != null)
				{
					if (!(text2 == "startrowindex"))
					{
						if (!(text2 == "maximumrows"))
						{
							if (text2 == "nextpagedata")
							{
								goto IL_00E5;
							}
							if (text2 == "prevpagedata")
							{
								prevPageParam = parameter;
								continue;
							}
							if (!(text2 == "dvt_rowcount"))
							{
								continue;
							}
							rowCountParam = parameter;
							continue;
						}
					}
					else
					{
						try
						{
							if (!string.IsNullOrEmpty(defaultValue))
							{
								startRow = int.Parse(defaultValue, CultureInfo.InvariantCulture);
							}
							continue;
						}
						catch (OverflowException)
						{
							startRow = 0;
							continue;
						}
						catch (FormatException)
						{
							startRow = 0;
							continue;
						}
					}
					try
					{
						if (!string.IsNullOrEmpty(defaultValue))
						{
							maxRows = int.Parse(defaultValue, CultureInfo.InvariantCulture);
						}
						continue;
					}
					catch (OverflowException)
					{
						maxRows = 0;
						continue;
					}
					catch (FormatException)
					{
						maxRows = 0;
						continue;
					}
					IL_00E5:
					pageParam = parameter;
					currentPage = defaultValue;
					if (currentPage == null)
					{
						currentPage = string.Empty;
					}
				}
			}
		}

		// Token: 0x060165C5 RID: 91589 RVA: 0x0088F370 File Offset: 0x0088D570
		private static void RemoveOverrideFromQuery(SPQuery query)
		{
			int num = query.Query.IndexOf(" Override", StringComparison.OrdinalIgnoreCase);
			if (num != -1)
			{
				int num2 = query.Query.IndexOf('"', num);
				if (num2 != -1 && num2 + 1 < query.Query.Length)
				{
					num2 = query.Query.IndexOf('"', num2 + 1);
					if (num2 != -1)
					{
						query.Query = query.Query.Remove(num, num2 - num + 1);
					}
				}
			}
		}

		// Token: 0x060165C6 RID: 91590 RVA: 0x0088F3E4 File Offset: 0x0088D5E4
		private Dictionary<string, string> CreateParameterDictionary(ParameterCollection parameters)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			IOrderedDictionary values = parameters.GetValues(HttpContext.Current, (DataSourceControl)this.dataSourceOwner);
			foreach (object obj in values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				dictionary.Add(dictionaryEntry.Key.ToString(), (dictionaryEntry.Value == null) ? null : dictionaryEntry.Value.ToString());
			}
			return dictionary;
		}

		// Token: 0x0400E41D RID: 58397
		private string selectCommand;

		// Token: 0x0400E41E RID: 58398
		private string insertCommand;

		// Token: 0x0400E41F RID: 58399
		private string deleteCommand;

		// Token: 0x0400E420 RID: 58400
		private string updateCommand;

		// Token: 0x0400E421 RID: 58401
		private ParameterCollection deleteParameters;

		// Token: 0x0400E422 RID: 58402
		private ParameterCollection insertParameters;

		// Token: 0x0400E423 RID: 58403
		private ParameterCollection selectParameters;

		// Token: 0x0400E424 RID: 58404
		private ParameterCollection updateParameters;

		// Token: 0x0400E425 RID: 58405
		private SPList curList;

		// Token: 0x0400E426 RID: 58406
		private SPWeb curWeb;

		// Token: 0x0400E427 RID: 58407
		private SPListItem curListItem;

		// Token: 0x0400E428 RID: 58408
		private SPListItemCollection curListItems;

		// Token: 0x0400E429 RID: 58409
		private SPContext curItemContext;

		// Token: 0x0400E42A RID: 58410
		internal DataFormWebPart dfwp;

		// Token: 0x0400E42B RID: 58411
		internal static readonly string siteCollectionSymbol = "{sitecollectionroot}";

		// Token: 0x0400E42C RID: 58412
		internal static readonly string AutoHostedBillingResourceBarControlId = "AutohostedLicensingListHeaderControl";

		// Token: 0x0400E42D RID: 58413
		internal static readonly string searchControlId = "ListSearchInputBox";

		// Token: 0x0400E42E RID: 58414
		internal static readonly string whereClause = "WHERE";

		// Token: 0x0400E42F RID: 58415
		private static int DebugDelay = 0;

		// Token: 0x0400E430 RID: 58416
		private IDataSource dataSourceOwner;

		// Token: 0x0400E431 RID: 58417
		private SPDataSourceMode dataSourceMode;

		// Token: 0x0400E432 RID: 58418
		private Dictionary<string, string> selectParametersDictionary;

		// Token: 0x0400E433 RID: 58419
		private Dictionary<string, string> updateParametersDictionary;

		// Token: 0x0400E434 RID: 58420
		private Dictionary<string, string> insertParametersDictionary;

		// Token: 0x0400E435 RID: 58421
		private Dictionary<string, string> deleteParametersDictionary;

		// Token: 0x0400E436 RID: 58422
		private int _listItemId = -1;

		// Token: 0x0400E437 RID: 58423
		private bool useInternalName;

		// Token: 0x0400E438 RID: 58424
		private bool useServerDataFormat;

		// Token: 0x0400E439 RID: 58425
		private PropertyDescriptorCollection propertyDescriptorCache;

		// Token: 0x0400E43A RID: 58426
		private bool includeHidden;

		// Token: 0x0400E43B RID: 58427
		private bool recurrenceRowset;

		// Token: 0x0400E43C RID: 58428
		private SPViewScope scope;

		// Token: 0x0400E43D RID: 58429
		private bool includeRootFolder;

		// Token: 0x0400E43E RID: 58430
		private int? meetingInstanceId;

		// Token: 0x0400E43F RID: 58431
		private DelegateControl searchAdapter;

		// Token: 0x0400E440 RID: 58432
		private int totalNumberOfRows;

		// Token: 0x0400E441 RID: 58433
		private Hashtable previousSelectResults = new Hashtable();

		// Token: 0x0400E442 RID: 58434
		private bool bWebFromList;

		// Token: 0x0200239A RID: 9114
		private enum SearchAttempt
		{
			// Token: 0x0400E447 RID: 58439
			None,
			// Token: 0x0400E448 RID: 58440
			Upscoped,
			// Token: 0x0400E449 RID: 58441
			RecursiveView,
			// Token: 0x0400E44A RID: 58442
			RespectView,
			// Token: 0x0400E44B RID: 58443
			ForceNoResults
		}

		// Token: 0x0200239B RID: 9115
		private class InlineSearchState
		{
			// Token: 0x060165CA RID: 91594 RVA: 0x0088F4AC File Offset: 0x0088D6AC
			internal InlineSearchState()
			{
			}

			// Token: 0x0400E44C RID: 58444
			internal SPDataSourceView.SearchAttempt SearchAttempt;

			// Token: 0x0400E44D RID: 58445
			internal bool DoneSearching;

			// Token: 0x0400E44E RID: 58446
			internal string RawIDs;

			// Token: 0x0400E44F RID: 58447
			internal List<string> SearchIDs;

			// Token: 0x0400E450 RID: 58448
			internal List<string> PagedSearchIDs;

			// Token: 0x0400E451 RID: 58449
			internal string FirstID;

			// Token: 0x0400E452 RID: 58450
			internal string LastID;

			// Token: 0x0400E453 RID: 58451
			internal SPViewScope NewScope;

			// Token: 0x0400E454 RID: 58452
			internal bool MoreItemsAvailable;

			// Token: 0x0400E455 RID: 58453
			internal bool ShouldUpscope;
		}
	}
}
