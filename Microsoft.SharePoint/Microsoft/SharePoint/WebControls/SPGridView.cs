using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002380 RID: 9088
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class SPGridView : GridView, ICallbackEventHandler, IPostBackEventHandler
	{
		// Token: 0x17006A10 RID: 27152
		// (get) Token: 0x06016384 RID: 91012 RVA: 0x00883CFC File Offset: 0x00881EFC
		// (set) Token: 0x06016385 RID: 91013 RVA: 0x00883D25 File Offset: 0x00881F25
		[Category("Behavior")]
		[DefaultValue(false)]
		public bool AllowFiltering
		{
			get
			{
				object obj = this.ViewState["AllowFiltering"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AllowFiltering"] = value;
			}
		}

		// Token: 0x17006A11 RID: 27153
		// (get) Token: 0x06016386 RID: 91014 RVA: 0x00883D3D File Offset: 0x00881F3D
		// (set) Token: 0x06016387 RID: 91015 RVA: 0x00883D54 File Offset: 0x00881F54
		[DefaultValue(false)]
		[Category("Behavior")]
		public string FilterDataFields
		{
			get
			{
				return this.ViewState["FilterDataFields"] as string;
			}
			set
			{
				this.ViewState["FilterDataFields"] = value;
			}
		}

		// Token: 0x17006A12 RID: 27154
		// (get) Token: 0x06016388 RID: 91016 RVA: 0x00883D68 File Offset: 0x00881F68
		// (set) Token: 0x06016389 RID: 91017 RVA: 0x00883D91 File Offset: 0x00881F91
		[DefaultValue(false)]
		[Category("Behavior")]
		public bool FilteringIsCaseSensitive
		{
			get
			{
				object obj = this.ViewState["FilteringIsCaseSensitive"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["FilteringIsCaseSensitive"] = value;
			}
		}

		// Token: 0x17006A13 RID: 27155
		// (get) Token: 0x0601638A RID: 91018 RVA: 0x00883DA9 File Offset: 0x00881FA9
		// (set) Token: 0x0601638B RID: 91019 RVA: 0x00883DC0 File Offset: 0x00881FC0
		[Category("Behavior")]
		[DefaultValue("")]
		public string FilteredDataSourcePropertyName
		{
			get
			{
				return this.ViewState["FilteredPropertyName"] as string;
			}
			set
			{
				this.ViewState["FilteredPropertyName"] = value;
			}
		}

		// Token: 0x17006A14 RID: 27156
		// (get) Token: 0x0601638C RID: 91020 RVA: 0x00883DD4 File Offset: 0x00881FD4
		// (set) Token: 0x0601638D RID: 91021 RVA: 0x00883E01 File Offset: 0x00882001
		[Category("Behavior")]
		[DefaultValue("{0}")]
		public string FilteredDataSourcePropertyFormat
		{
			get
			{
				string text = this.ViewState["FilteredDataSourcePropertyFormat"] as string;
				if (text != null)
				{
					return text;
				}
				return "{0}";
			}
			set
			{
				this.ViewState["FilteredDataSourcePropertyFormat"] = value;
			}
		}

		// Token: 0x17006A15 RID: 27157
		// (get) Token: 0x0601638E RID: 91022 RVA: 0x00883E14 File Offset: 0x00882014
		public string FilterFieldName
		{
			get
			{
				string text = this.ViewState["FilterFieldName"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
		}

		// Token: 0x0601638F RID: 91023 RVA: 0x00883E41 File Offset: 0x00882041
		private void SetFilterFieldName(string value)
		{
			this.ViewState["FilterFieldName"] = value;
		}

		// Token: 0x17006A16 RID: 27158
		// (get) Token: 0x06016390 RID: 91024 RVA: 0x00883E54 File Offset: 0x00882054
		public string FilterFieldValue
		{
			get
			{
				string text = this.ViewState["FilterFieldValue"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
		}

		// Token: 0x06016391 RID: 91025 RVA: 0x00883E81 File Offset: 0x00882081
		private void SetFilterFieldValue(string value)
		{
			this.ViewState["FilterFieldValue"] = value;
		}

		// Token: 0x17006A17 RID: 27159
		// (get) Token: 0x06016392 RID: 91026 RVA: 0x00883E94 File Offset: 0x00882094
		// (set) Token: 0x06016393 RID: 91027 RVA: 0x00883EBD File Offset: 0x008820BD
		[DefaultValue(false)]
		[Category("Behavior")]
		public bool AllowGrouping
		{
			get
			{
				object obj = this.ViewState["AllowGrouping"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AllowGrouping"] = value;
			}
		}

		// Token: 0x17006A18 RID: 27160
		// (get) Token: 0x06016394 RID: 91028 RVA: 0x00883ED8 File Offset: 0x008820D8
		// (set) Token: 0x06016395 RID: 91029 RVA: 0x00883F01 File Offset: 0x00882101
		[DefaultValue(false)]
		[Category("Behavior")]
		public bool AllowGroupCollapse
		{
			get
			{
				object obj = this.ViewState["AllowGroupCollapse"];
				return obj != null && (bool)obj;
			}
			set
			{
				this.ViewState["AllowGroupCollapse"] = value;
			}
		}

		// Token: 0x17006A19 RID: 27161
		// (get) Token: 0x06016396 RID: 91030 RVA: 0x00883F19 File Offset: 0x00882119
		// (set) Token: 0x06016397 RID: 91031 RVA: 0x00883F30 File Offset: 0x00882130
		public string GroupField
		{
			get
			{
				return this.ViewState["GroupField"] as string;
			}
			set
			{
				this.ViewState["GroupField"] = value;
			}
		}

		// Token: 0x17006A1A RID: 27162
		// (get) Token: 0x06016398 RID: 91032 RVA: 0x00883F43 File Offset: 0x00882143
		// (set) Token: 0x06016399 RID: 91033 RVA: 0x00883F5A File Offset: 0x0088215A
		public string GroupDisplayTextField
		{
			get
			{
				return this.ViewState["GroupDisplayTextField"] as string;
			}
			set
			{
				this.ViewState["GroupDisplayTextField"] = value;
			}
		}

		// Token: 0x17006A1B RID: 27163
		// (get) Token: 0x0601639A RID: 91034 RVA: 0x00883F70 File Offset: 0x00882170
		// (set) Token: 0x0601639B RID: 91035 RVA: 0x00883F99 File Offset: 0x00882199
		[Category("Behavior")]
		[DefaultValue(true)]
		public bool DisplayGroupFieldName
		{
			get
			{
				object obj = this.ViewState["DisplayGroupFieldName"];
				return obj == null || (bool)obj;
			}
			set
			{
				this.ViewState["DisplayGroupFieldName"] = value;
			}
		}

		// Token: 0x17006A1C RID: 27164
		// (get) Token: 0x0601639C RID: 91036 RVA: 0x00883FB1 File Offset: 0x008821B1
		// (set) Token: 0x0601639D RID: 91037 RVA: 0x00883FC8 File Offset: 0x008821C8
		public string GroupFieldDisplayName
		{
			get
			{
				return this.ViewState["GroupFieldDisplayName"] as string;
			}
			set
			{
				this.ViewState["GroupFieldDisplayName"] = value;
			}
		}

		// Token: 0x17006A1D RID: 27165
		// (get) Token: 0x0601639E RID: 91038 RVA: 0x00883FDB File Offset: 0x008821DB
		// (set) Token: 0x0601639F RID: 91039 RVA: 0x00883FF2 File Offset: 0x008821F2
		public string GroupImageUrlField
		{
			get
			{
				return this.ViewState["GroupImageUrlField"] as string;
			}
			set
			{
				this.ViewState["GroupImageUrlField"] = value;
			}
		}

		// Token: 0x17006A1E RID: 27166
		// (get) Token: 0x060163A0 RID: 91040 RVA: 0x00884005 File Offset: 0x00882205
		// (set) Token: 0x060163A1 RID: 91041 RVA: 0x0088401C File Offset: 0x0088221C
		public string GroupImageDescriptionField
		{
			get
			{
				return this.ViewState["GroupImageDescriptionField"] as string;
			}
			set
			{
				this.ViewState["GroupImageDescriptionField"] = value;
			}
		}

		// Token: 0x17006A1F RID: 27167
		// (get) Token: 0x060163A2 RID: 91042 RVA: 0x0088402F File Offset: 0x0088222F
		// (set) Token: 0x060163A3 RID: 91043 RVA: 0x00884046 File Offset: 0x00882246
		public string GroupDescriptionField
		{
			get
			{
				return this.ViewState["GroupDescriptionField"] as string;
			}
			set
			{
				this.ViewState["GroupDescriptionField"] = value;
			}
		}

		// Token: 0x17006A20 RID: 27168
		// (get) Token: 0x060163A4 RID: 91044 RVA: 0x00884059 File Offset: 0x00882259
		// (set) Token: 0x060163A5 RID: 91045 RVA: 0x00884070 File Offset: 0x00882270
		public string GroupColumnHeaderCssClass
		{
			get
			{
				return this.ViewState["GroupColumnHeaderCssClass"] as string;
			}
			set
			{
				this.ViewState["GroupColumnHeaderCssClass"] = value;
			}
		}

		// Token: 0x17006A21 RID: 27169
		// (get) Token: 0x060163A6 RID: 91046 RVA: 0x00884083 File Offset: 0x00882283
		// (set) Token: 0x060163A7 RID: 91047 RVA: 0x0088408B File Offset: 0x0088228B
		public SPMenuField GroupMenu
		{
			get
			{
				return this.groupMenu;
			}
			set
			{
				this.groupMenu = value;
			}
		}

		// Token: 0x17006A22 RID: 27170
		// (get) Token: 0x060163A8 RID: 91048 RVA: 0x00884094 File Offset: 0x00882294
		public int LowestDataItemIndex
		{
			get
			{
				return this.m_LowestDataItemIndex;
			}
		}

		// Token: 0x17006A23 RID: 27171
		// (get) Token: 0x060163A9 RID: 91049 RVA: 0x0088409C File Offset: 0x0088229C
		public int HighestDataItemIndex
		{
			get
			{
				return this.m_HighestDataItemIndex;
			}
		}

		// Token: 0x17006A24 RID: 27172
		// (get) Token: 0x060163AA RID: 91050 RVA: 0x008840A4 File Offset: 0x008822A4
		// (set) Token: 0x060163AB RID: 91051 RVA: 0x008840AC File Offset: 0x008822AC
		public bool DataBoundHasBeenRaised
		{
			get
			{
				return this.dataBoundHasBeenRaised;
			}
			set
			{
				this.dataBoundHasBeenRaised = value;
			}
		}

		// Token: 0x17006A25 RID: 27173
		// (get) Token: 0x060163AC RID: 91052 RVA: 0x008840B5 File Offset: 0x008822B5
		public string SortDirectionImageUrl
		{
			get
			{
				if (string.IsNullOrEmpty(this.SortExpression))
				{
					return string.Empty;
				}
				if (this.SortDirection == SortDirection.Ascending)
				{
					return SPGridView.SortAscendingImageUrl;
				}
				return SPGridView.SortDescendingImageUrl;
			}
		}

		// Token: 0x17006A26 RID: 27174
		// (get) Token: 0x060163AD RID: 91053 RVA: 0x008840DD File Offset: 0x008822DD
		// (set) Token: 0x060163AE RID: 91054 RVA: 0x008840E5 File Offset: 0x008822E5
		internal bool FirstHeaderRowHasBeenRendered
		{
			get
			{
				return this.firstHeaderRowHasBeenRendered;
			}
			set
			{
				this.firstHeaderRowHasBeenRendered = value;
			}
		}

		// Token: 0x17006A27 RID: 27175
		// (get) Token: 0x060163AF RID: 91055 RVA: 0x008840EE File Offset: 0x008822EE
		// (set) Token: 0x060163B0 RID: 91056 RVA: 0x00884119 File Offset: 0x00882319
		public int PreviousPageIndex
		{
			get
			{
				if (this.ViewState["PreviousPageIndex"] == null)
				{
					return -1;
				}
				return (int)this.ViewState["PreviousPageIndex"];
			}
			internal set
			{
				this.ViewState["PreviousPageIndex"] = value;
			}
		}

		// Token: 0x17006A28 RID: 27176
		// (get) Token: 0x060163B2 RID: 91058 RVA: 0x008841BD File Offset: 0x008823BD
		// (set) Token: 0x060163B1 RID: 91057 RVA: 0x00884134 File Offset: 0x00882334
		public override int PageIndex
		{
			get
			{
				return base.PageIndex;
			}
			set
			{
				int pageIndex = this.PageIndex;
				DataKeyArray dataKeys = this.DataKeys;
				base.PageIndex = value;
				if (pageIndex != this.PageIndex)
				{
					this.PreviousPageIndex = pageIndex;
					if (dataKeys == null || dataKeys.Count <= 0)
					{
						this.PreviousPageFirstRowDataKey = null;
						this.PreviousPageLastRowDataKey = null;
					}
					else
					{
						this.PreviousPageFirstRowDataKey = (string)dataKeys[0].Value;
						this.PreviousPageLastRowDataKey = (string)dataKeys[dataKeys.Count - 1].Value;
					}
					this.CalculateIndexOfItemsToShow();
				}
			}
		}

		// Token: 0x17006A29 RID: 27177
		// (get) Token: 0x060163B3 RID: 91059 RVA: 0x008841C8 File Offset: 0x008823C8
		// (set) Token: 0x060163B4 RID: 91060 RVA: 0x008841F5 File Offset: 0x008823F5
		public string PreviousPageFirstRowDataKey
		{
			get
			{
				string text = this.ViewState["PreviousPageFirstRowDataKey"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			internal set
			{
				this.ViewState["PreviousPageFirstRowDataKey"] = value;
			}
		}

		// Token: 0x17006A2A RID: 27178
		// (get) Token: 0x060163B5 RID: 91061 RVA: 0x00884208 File Offset: 0x00882408
		// (set) Token: 0x060163B6 RID: 91062 RVA: 0x00884235 File Offset: 0x00882435
		public string PreviousPageLastRowDataKey
		{
			get
			{
				string text = this.ViewState["PreviousPageLastRowDataKey"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			internal set
			{
				this.ViewState["PreviousPageLastRowDataKey"] = value;
			}
		}

		// Token: 0x060163B7 RID: 91063 RVA: 0x00884248 File Offset: 0x00882448
		public SPGridView()
		{
			this.EmptyDataText = SPHttpUtility.HtmlEncode(SPResource.GetString("SMGenericEmptyMessage", new object[0]));
			base.AlternatingRowStyle.CssClass = "ms-alternating";
			this.GridLines = GridLines.None;
		}

		// Token: 0x060163B8 RID: 91064 RVA: 0x008842A8 File Offset: 0x008824A8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void LoadControlState(object savedState)
		{
			object[] array = (object[])savedState;
			base.LoadControlState(array[0]);
			this.m_LowestDataItemIndex = (int)array[1];
			this.m_HighestDataItemIndex = (int)array[2];
		}

		// Token: 0x060163B9 RID: 91065 RVA: 0x008842E4 File Offset: 0x008824E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override object SaveControlState()
		{
			return new object[]
			{
				base.SaveControlState(),
				this.m_LowestDataItemIndex,
				this.m_HighestDataItemIndex
			};
		}

		// Token: 0x060163BA RID: 91066 RVA: 0x00884320 File Offset: 0x00882520
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override int CreateChildControls(IEnumerable dataSource, bool dataBinding)
		{
			int num = base.CreateChildControls(dataSource, dataBinding);
			int i = -1;
			bool flag = false;
			if (num > 0 && this.AllowSorting && !string.IsNullOrEmpty(this.SortExpression))
			{
				for (i = 0; i < this.Columns.Count; i++)
				{
					DataControlField dataControlField = this.Columns[i];
					if (dataControlField != null && !string.IsNullOrEmpty(dataControlField.SortExpression) && dataControlField.SortExpression.ToLower(CultureInfo.CurrentCulture) == this.SortExpression.ToLower(CultureInfo.CurrentCulture))
					{
						break;
					}
				}
				if (i == this.Columns.Count)
				{
					i = -1;
				}
			}
			if (this.AllowFiltering && !string.IsNullOrEmpty(this.FilterDataFields))
			{
				bool flag2 = true;
				base.Attributes.Add("callbackEventReference", SPHttpUtility.NoEncode(this.Page.ClientScript.GetCallbackEventReference(this, "'__SPGridView__;__CALLBACKARGUMENT__'", "SPGridView_FilterCallbackHandler", "'__CALLBACKCONTEXT__'", "SPGridView_FilterCallbackErrorHandler", flag2)));
				base.Attributes.Add("postbackEventReference", SPHttpUtility.NoEncode(this.Page.ClientScript.GetPostBackEventReference(this, "__SPGridView__;__Filter__;__POSTBACKARGUMENT__")));
				string[] array = this.FilterDataFields.Split(new char[] { ',' });
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = array[j].Trim();
				}
				int num2 = 0;
				int num3 = 0;
				if (this.AllowGrouping)
				{
					num2 = 1;
					num3 = -1;
				}
				for (int k = num2; k < Math.Min(this.Columns.Count, array.Length - num3); k++)
				{
					DataControlField dataControlField2 = this.Columns[k];
					string text = array[k + num3];
					if (dataControlField2 != null && !string.IsNullOrEmpty(text))
					{
						if (this.FindControl("SPGridViewFilterMenuTemplate") == null)
						{
							MenuTemplate menuTemplate = new MenuTemplate();
							menuTemplate.ID = "SPGridViewFilterMenuTemplate";
							menuTemplate.CompactMode = true;
							this.Controls.Add(menuTemplate);
							menuTemplate.Controls.Add(new MenuItemTemplate(SPResource.GetString("VersionsSortAscending", new object[0]), string.Concat(new string[]
							{
								"/",
								SPUtility.ContextLayoutsFolder,
								"/",
								Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
								"/images/sortazlang.gif"
							}), this.Page.ClientScript.GetPostBackEventReference(this, "__SPGridView__;__Sort__;ASC;%FIELDNAME%")));
							menuTemplate.Controls.Add(new MenuItemTemplate(SPResource.GetString("VersionsSortDescending", new object[0]), string.Concat(new string[]
							{
								"/",
								SPUtility.ContextLayoutsFolder,
								"/",
								Thread.CurrentThread.CurrentUICulture.LCID.ToString(CultureInfo.InvariantCulture),
								"/images/sortzalang.gif"
							}), this.Page.ClientScript.GetPostBackEventReference(this, "__SPGridView__;__Sort__;DESC;%FIELDNAME%")));
							menuTemplate.Controls.Add(new MenuSeparatorTemplate());
							MenuItemTemplate menuItemTemplate = new MenuItemTemplate(SPResource.GetString("ClearFilterFromField", new object[] { "%FIELDDISPLAYNAME%" }), "/" + SPUtility.ContextLayoutsFolder + "/images/filteroffdisabled.gif", this.Page.ClientScript.GetPostBackEventReference(this, "__SPGridView__;__Filter__;__ClearFilter__"));
							menuItemTemplate.Attributes["clearFilterItem"] = "true";
							menuTemplate.Controls.Add(menuItemTemplate);
						}
						if (this.HeaderRow != null)
						{
							Menu menu = new Menu(dataControlField2.HeaderText);
							DataControlFieldHeaderCell dataControlFieldHeaderCell = (DataControlFieldHeaderCell)this.HeaderRow.Cells[k];
							for (int l = 0; l < dataControlFieldHeaderCell.Controls.Count; l++)
							{
								Control control = dataControlFieldHeaderCell.Controls[l];
								dataControlFieldHeaderCell.Controls.Remove(control);
								menu.Controls.Add(control);
							}
							dataControlFieldHeaderCell.Controls.Add(menu);
							dataControlFieldHeaderCell.CssClass = "ms-vh2";
							menu.SuppressBubbleIfPostback = true;
							menu.CancelOnclickEvent = false;
							menu.UseMaximumWidth = true;
							menu.TemplateId = "SPGridViewFilterMenuTemplate";
							menu.ID = SPUtility.GetUniqueControlId("SPGridViewMenu");
							menu.TokenNamesAndValues.Add("FIELDDISPLAYNAME", SPHttpUtility.NoEncode(dataControlField2.HeaderText));
							menu.TokenNamesAndValues.Add("FIELDNAME", SPHttpUtility.NoEncode(text));
							menu.ClientOnClickPreMenuOpen = string.Concat(new string[]
							{
								"SPGridView_FilterPreMenuOpen('",
								SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
								"', '%TEMPLATECLIENTID%', '%MENUCLIENTID%', '",
								SPHttpUtility.EcmaScriptStringLiteralEncode(text),
								"', event); "
							});
							if (i == k + num3)
							{
								menu.RightImageUrl = this.SortDirectionImageUrl;
								menu.ImageTextSpacing = new Unit("2px", CultureInfo.InvariantCulture);
								flag = true;
							}
						}
					}
				}
			}
			if (i >= 0 && i < this.Columns.Count && !flag)
			{
				DataControlFieldHeaderCell dataControlFieldHeaderCell2 = (DataControlFieldHeaderCell)this.HeaderRow.Cells[i];
				Image image = new Image();
				image.ImageUrl = this.SortDirectionImageUrl;
				image.Style[HtmlTextWriterStyle.MarginLeft] = "2px";
				dataControlFieldHeaderCell2.Controls.Add(image);
			}
			return num;
		}

		// Token: 0x060163BB RID: 91067 RVA: 0x00884898 File Offset: 0x00882A98
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs args)
		{
			this.Page.RegisterRequiresControlState(this);
			base.OnInit(args);
			this.PagerTemplate = new TemplateBuilder();
			if (this.AutoGenerateColumns)
			{
				throw new InvalidOperationException(SPResource.GetString("AutoGenerateColumnsIsNotAllowed", new object[0]));
			}
			this.CssClass = "ms-listviewtable";
			this.BorderStyle = BorderStyle.None;
			this.GridLines = GridLines.None;
			this.Width = new Unit(100.0, UnitType.Percentage);
			if (base.SelectedRowStyle.CssClass.Length <= 0)
			{
				base.SelectedRowStyle.CssClass = "ms-selectednav";
				base.SelectedRowStyle.Font.Bold = true;
			}
		}

		// Token: 0x060163BC RID: 91068 RVA: 0x00884943 File Offset: 0x00882B43
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs args)
		{
			base.OnLoad(args);
			ScriptLink.Register(this, this.Page, "spgridview.js", false);
		}

		// Token: 0x060163BD RID: 91069 RVA: 0x0088495E File Offset: 0x00882B5E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			this.Render(writer, !base.DesignMode);
		}

		// Token: 0x060163BE RID: 91070 RVA: 0x00884970 File Offset: 0x00882B70
		private void Render(HtmlTextWriter writer, bool renderPanel)
		{
			if (this.Page != null)
			{
				this.Page.VerifyRenderingInServerForm(this);
			}
			this.PrepareControlHierarchy();
			if (renderPanel)
			{
				string clientID = this.ClientID;
				if (clientID == null)
				{
					throw new HttpException(SPHttpUtility.HtmlEncode(SPResource.GetString("SPGridViewMustHaveClientId", new object[0])));
				}
				StringBuilder stringBuilder = new StringBuilder("__gv", clientID.Length + 9);
				stringBuilder.Append(clientID);
				stringBuilder.Append("__div");
				writer.AddAttribute(HtmlTextWriterAttribute.Id, SPHttpUtility.HtmlEncode(stringBuilder.ToString()), false);
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
			}
			this.RenderContents(writer);
			if (renderPanel)
			{
				writer.RenderEndTag();
			}
		}

		// Token: 0x060163BF RID: 91071 RVA: 0x00884A13 File Offset: 0x00882C13
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override GridViewRow CreateRow(int rowIndex, int dataSourceIndex, DataControlRowType rowType, DataControlRowState rowState)
		{
			return new SPGridViewRow(rowIndex, dataSourceIndex, rowType, rowState, this, null);
		}

		// Token: 0x060163C0 RID: 91072 RVA: 0x00884A24 File Offset: 0x00882C24
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnRowCreated(GridViewRowEventArgs args)
		{
			base.OnRowCreated(args);
			if (args.Row.RowType == DataControlRowType.Header)
			{
				args.Row.CssClass = "ms-viewheadertr";
			}
			else if (args.Row.RowType == DataControlRowType.DataRow)
			{
				if (this.AllowGrouping)
				{
					object obj = DataBinder.GetPropertyValue(args.Row.DataItem, this.GroupField);
					string text = string.Empty;
					if (obj != null)
					{
						text = obj.ToString();
					}
					string text2 = text;
					string text3 = this.GroupField;
					if (!string.IsNullOrEmpty(this.GroupDisplayTextField))
					{
						obj = DataBinder.GetPropertyValue(args.Row.DataItem, this.GroupDisplayTextField);
						if (obj != null)
						{
							text2 = obj.ToString();
						}
						else
						{
							text2 = string.Empty;
						}
						text3 = this.GroupDisplayTextField;
					}
					if (this.previousGroupFieldValue == null || text != this.previousGroupFieldValue)
					{
						SPGridViewRow spgridViewRow = args.Row as SPGridViewRow;
						if (spgridViewRow != null)
						{
							if (this.DisplayGroupFieldName)
							{
								if (!string.IsNullOrEmpty(this.GroupFieldDisplayName))
								{
									spgridViewRow.HeaderText = SPHttpUtility.NoEncode(this.GroupFieldDisplayName);
								}
								else
								{
									spgridViewRow.HeaderText = SPHttpUtility.NoEncode(text3);
								}
								SPGridViewRow spgridViewRow2 = spgridViewRow;
								spgridViewRow2.HeaderText = spgridViewRow2.HeaderText + " : " + SPHttpUtility.NoEncode(text2);
							}
							else
							{
								spgridViewRow.HeaderText = SPHttpUtility.NoEncode(text2);
							}
							if (!string.IsNullOrEmpty(this.GroupImageUrlField))
							{
								obj = DataBinder.GetPropertyValue(args.Row.DataItem, this.GroupImageUrlField);
								spgridViewRow.HeaderImageUrl = ((obj != null) ? obj.ToString() : string.Empty);
							}
							if (!string.IsNullOrEmpty(this.GroupImageDescriptionField))
							{
								obj = DataBinder.GetPropertyValue(args.Row.DataItem, this.GroupImageDescriptionField);
								spgridViewRow.HeaderImageDescription = ((obj != null) ? obj.ToString() : string.Empty);
							}
							if (!string.IsNullOrEmpty(this.GroupDescriptionField))
							{
								obj = DataBinder.GetPropertyValue(args.Row.DataItem, this.GroupDescriptionField);
								spgridViewRow.HeaderDescription = ((obj != null) ? obj.ToString() : string.Empty);
							}
							this.previousGroupFieldValue = text;
						}
					}
					TableCell tableCell = args.Row.Cells[0];
					Menu menu = tableCell.Controls[0] as Menu;
					if (menu != null)
					{
						menu.Visible = false;
					}
					Literal literal = new Literal();
					literal.Text = "<img src='/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif' width='20' height='1' alt='' />";
					tableCell.Controls.Add(literal);
					tableCell.Width = new Unit("20px", CultureInfo.InvariantCulture);
				}
				else if (this.groupColumnWasAdded)
				{
					args.Row.Cells.RemoveAt(0);
				}
			}
			ULS.SendTraceTag(943224693U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPGridView.OnRowCreated() - Row.RowType={0}, .RowState={1}, .RowIndex={2}, .DataItemIndex={3}", new object[]
			{
				args.Row.RowType.ToString(),
				args.Row.RowState.ToString(),
				args.Row.RowIndex.ToString(CultureInfo.InvariantCulture),
				args.Row.DataItemIndex.ToString(CultureInfo.InvariantCulture)
			});
		}

		// Token: 0x060163C1 RID: 91073 RVA: 0x00884D4C File Offset: 0x00882F4C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnDataBinding(EventArgs arguments)
		{
			base.OnDataBinding(arguments);
			if (this.AllowGrouping && !this.groupColumnWasAdded)
			{
				this.groupColumnWasAdded = true;
				this.Columns.Insert(0, this.GroupMenu);
				if (!string.IsNullOrEmpty(this.GroupColumnHeaderCssClass))
				{
					this.Columns[0].HeaderStyle.CssClass = this.GroupColumnHeaderCssClass;
				}
				base.RequiresDataBinding = false;
			}
			foreach (object obj in this.Columns)
			{
				DataControlField dataControlField = (DataControlField)obj;
				if (string.IsNullOrEmpty(dataControlField.ItemStyle.CssClass))
				{
					dataControlField.ItemStyle.CssClass = "ms-vb2";
				}
				if (string.IsNullOrEmpty(dataControlField.HeaderStyle.CssClass))
				{
					dataControlField.HeaderStyle.CssClass = "ms-vh2";
				}
				ULS.SendTraceTag(943224694U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "SPGridView.OnDataBinding() - Column \"{0}\", type = {0}", new object[]
				{
					dataControlField.HeaderText,
					dataControlField.GetType().ToString()
				});
			}
			base.EmptyDataRowStyle.CssClass = "ms-vb2";
		}

		// Token: 0x060163C2 RID: 91074 RVA: 0x00884E90 File Offset: 0x00883090
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnDataBound(EventArgs args)
		{
			this.DataBoundHasBeenRaised = true;
			this.CalculateIndexOfItemsToShow();
			base.OnDataBound(args);
			ULS.SendTraceTag(943224695U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "{0}", new object[] { "SPGridView.OnDataBound() - DataBound event has been raised" });
		}

		// Token: 0x060163C3 RID: 91075 RVA: 0x00884ED8 File Offset: 0x008830D8
		private void CalculateIndexOfItemsToShow()
		{
			if (this.Rows.Count > 0)
			{
				this.m_LowestDataItemIndex = this.PageIndex * this.PageSize;
				this.m_HighestDataItemIndex = this.m_LowestDataItemIndex + this.Rows.Count - 1;
				return;
			}
			this.m_LowestDataItemIndex = -1;
			this.m_LowestDataItemIndex = -1;
		}

		// Token: 0x060163C4 RID: 91076 RVA: 0x00884F2F File Offset: 0x0088312F
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RaiseCallbackEvent(string eventArgument)
		{
			this._eventArgument = eventArgument;
		}

		// Token: 0x060163C5 RID: 91077 RVA: 0x00884F38 File Offset: 0x00883138
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override string GetCallbackResult()
		{
			return this.InvokeCallbackEvent(this._eventArgument);
		}

		// Token: 0x060163C6 RID: 91078 RVA: 0x00884F48 File Offset: 0x00883148
		protected string InvokeCallbackEvent(string eventArgument)
		{
			string valueAfterPrefix = SPStringUtility.GetValueAfterPrefix(eventArgument, "__SPGridView__;");
			if (valueAfterPrefix == null)
			{
				base.RaiseCallbackEvent(eventArgument);
				return base.GetCallbackResult();
			}
			this.callbackFilterDataFieldName = valueAfterPrefix;
			if (string.IsNullOrEmpty(this.callbackFilterDataFieldName))
			{
				return "SPGridView's RaiseCallbackEvent method was passed an empty data field name.";
			}
			DataSourceView data = this.GetData();
			DataSourceSelectArguments dataSourceSelectArguments = new DataSourceSelectArguments();
			dataSourceSelectArguments.MaximumRows = 0;
			dataSourceSelectArguments.RetrieveTotalRowCount = false;
			dataSourceSelectArguments.StartRowIndex = 0;
			this.callbackFilterResults = null;
			data.Select(dataSourceSelectArguments, new DataSourceViewSelectCallback(this.OnDataSourceViewSelectCallback));
			return this.callbackFilterResults;
		}

		// Token: 0x17006A2B RID: 27179
		// (get) Token: 0x060163C7 RID: 91079 RVA: 0x00884FCE File Offset: 0x008831CE
		internal DataSourceView DataSourceView
		{
			get
			{
				return this.GetData();
			}
		}

		// Token: 0x060163C8 RID: 91080 RVA: 0x00884FD8 File Offset: 0x008831D8
		private void OnDataSourceViewSelectCallback(IEnumerable data)
		{
			SortedList<string, string> sortedList = new SortedList<string, string>();
			foreach (object obj in data)
			{
				DataBinder.GetPropertyValue(obj, this.callbackFilterDataFieldName);
				string propertyValue = DataBoundFieldHelpers.GetPropertyValue(obj, this.callbackFilterDataFieldName, null, false, false);
				if (!sortedList.ContainsKey(propertyValue))
				{
					sortedList.Add(propertyValue, propertyValue);
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, string> keyValuePair in sortedList)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(";");
				}
				stringBuilder.Append(keyValuePair.Value.Replace("%", "%25").Replace(";", "%3b"));
			}
			this.callbackFilterResults = stringBuilder.ToString();
		}

		// Token: 0x060163C9 RID: 91081 RVA: 0x008850C4 File Offset: 0x008832C4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RaisePostBackEvent(string eventArgument)
		{
			this.RaisePostBackEventInternal(eventArgument);
		}

		// Token: 0x060163CA RID: 91082 RVA: 0x008850D0 File Offset: 0x008832D0
		protected void RaisePostBackEventInternal(string eventArgument)
		{
			string valueAfterPrefix = SPStringUtility.GetValueAfterPrefix(eventArgument, "__SPGridView__;");
			if (valueAfterPrefix == null)
			{
				base.RaisePostBackEvent(eventArgument);
				return;
			}
			string text = SPStringUtility.GetValueAfterPrefix(valueAfterPrefix, "__Sort__;");
			if (text != null)
			{
				this.DoSortPostBackEventProcessing(text);
				return;
			}
			text = SPStringUtility.GetValueAfterPrefix(valueAfterPrefix, "__Filter__;");
			if (text != null)
			{
				this.DoFilterPostBackEventProcessing(text);
			}
		}

		// Token: 0x060163CB RID: 91083 RVA: 0x00885124 File Offset: 0x00883324
		protected void DoSortPostBackEventProcessing(string sortData)
		{
			SortDirection sortDirection = SortDirection.Ascending;
			string text = SPStringUtility.GetValueAfterPrefix(sortData, "ASC;");
			if (text != null)
			{
				sortDirection = SortDirection.Ascending;
			}
			else
			{
				text = SPStringUtility.GetValueAfterPrefix(sortData, "DESC;");
				if (text != null)
				{
					sortDirection = SortDirection.Descending;
				}
			}
			if (string.IsNullOrEmpty(text))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, SPResource.GetString("InvalidSPGridViewCallbackParameterExceptionMessage", new object[0]), new object[] { sortData }));
			}
			this.Sort(text, sortDirection);
		}

		// Token: 0x060163CC RID: 91084 RVA: 0x00885194 File Offset: 0x00883394
		protected void DoFilterPostBackEventProcessing(string filterData)
		{
			string text;
			if (filterData == "__ClearFilter__")
			{
				text = string.Empty;
				this.SetFilterFieldName(string.Empty);
				this.SetFilterFieldValue(string.Empty);
			}
			else
			{
				string[] array = filterData.Split(new char[] { ';' });
				string text2 = array[0];
				string text3 = array[1].Replace("%3b", ";").Replace("%25", "%");
				if (string.IsNullOrEmpty(text2))
				{
					return;
				}
				this.SetFilterFieldName(text2);
				this.SetFilterFieldValue(text3);
				text = string.Format(CultureInfo.CurrentUICulture, this.FilteredDataSourcePropertyFormat, new object[] { text3, text2 });
			}
			base.Attributes.Add("filterFieldName", this.FilterFieldName);
			base.Attributes.Add("filterFieldValue", this.FilterFieldValue);
			DataSourceControl dataSourceControl = Menu.FindControlByWalking(this.NamingContainer, this.DataSourceID) as DataSourceControl;
			if (dataSourceControl == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, "ERROR: Couldn't find the specified data source control: {0}", new object[] { this.DataSourceID }));
			}
			PropertyInfo[] properties = dataSourceControl.GetType().GetProperties();
			if (!string.IsNullOrEmpty(this.FilteredDataSourcePropertyName))
			{
				PropertyInfo propertyInfo = DataBoundFieldHelpers.GetPropertyInfo(properties, this.FilteredDataSourcePropertyName);
				if (propertyInfo == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentUICulture, "ERROR: The data source does not contain a property with the name specified by the FilteredDataSourcePropertyName property: {0}", new object[] { this.FilteredDataSourcePropertyName }));
				}
				propertyInfo.SetValue(dataSourceControl, text, null);
			}
			base.RequiresDataBinding = true;
		}

		// Token: 0x0400E39C RID: 58268
		public const string CallbackArgumentPrefix = "__SPGridView__;";

		// Token: 0x0400E39D RID: 58269
		public const string PostbackArgumentPrefix = "__SPGridView__;";

		// Token: 0x0400E39E RID: 58270
		public const string PostbackSortCommand = "__Sort__;";

		// Token: 0x0400E39F RID: 58271
		public const string PostbackSortCommandAscending = "ASC;";

		// Token: 0x0400E3A0 RID: 58272
		public const string PostbackSortCommandDescending = "DESC;";

		// Token: 0x0400E3A1 RID: 58273
		public const string PostbackFilterCommand = "__Filter__;";

		// Token: 0x0400E3A2 RID: 58274
		public const string PostbackFilterCommandClear = "__ClearFilter__";

		// Token: 0x0400E3A3 RID: 58275
		private const string FilterMenuTemplateId = "SPGridViewFilterMenuTemplate";

		// Token: 0x0400E3A4 RID: 58276
		private static readonly string SortAscendingImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/sortup.gif";

		// Token: 0x0400E3A5 RID: 58277
		private static readonly string SortDescendingImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/sortdown.gif";

		// Token: 0x0400E3A6 RID: 58278
		private string previousGroupFieldValue;

		// Token: 0x0400E3A7 RID: 58279
		private SPMenuField groupMenu = new SPMenuField();

		// Token: 0x0400E3A8 RID: 58280
		private bool groupColumnWasAdded;

		// Token: 0x0400E3A9 RID: 58281
		protected int m_LowestDataItemIndex = -1;

		// Token: 0x0400E3AA RID: 58282
		protected int m_HighestDataItemIndex = -1;

		// Token: 0x0400E3AB RID: 58283
		private bool dataBoundHasBeenRaised;

		// Token: 0x0400E3AC RID: 58284
		private bool firstHeaderRowHasBeenRendered;

		// Token: 0x0400E3AD RID: 58285
		private string _eventArgument;

		// Token: 0x0400E3AE RID: 58286
		private string callbackFilterDataFieldName;

		// Token: 0x0400E3AF RID: 58287
		private string callbackFilterResults;
	}
}
