using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D62 RID: 3426
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class EntityEditorWithPicker : EntityEditor
	{
		// Token: 0x17002C31 RID: 11313
		// (get) Token: 0x06009341 RID: 37697 RVA: 0x003F43F8 File Offset: 0x003F25F8
		// (set) Token: 0x06009342 RID: 37698 RVA: 0x003F440F File Offset: 0x003F260F
		public Type PickerDialogType
		{
			get
			{
				return (Type)this.ViewState["PICKERDIALOGTYPE"];
			}
			set
			{
				this.ViewState["PICKERDIALOGTYPE"] = value;
			}
		}

		// Token: 0x17002C32 RID: 11314
		// (get) Token: 0x06009343 RID: 37699 RVA: 0x003F4424 File Offset: 0x003F2624
		// (set) Token: 0x06009344 RID: 37700 RVA: 0x003F4451 File Offset: 0x003F2651
		public virtual string DialogTitle
		{
			get
			{
				string text = this.ViewState["DialogTitle"] as string;
				if (text != null)
				{
					return text;
				}
				return string.Empty;
			}
			set
			{
				this.ViewState["DialogTitle"] = value;
			}
		}

		// Token: 0x17002C33 RID: 11315
		// (get) Token: 0x06009345 RID: 37701 RVA: 0x003F4464 File Offset: 0x003F2664
		// (set) Token: 0x06009346 RID: 37702 RVA: 0x003F447B File Offset: 0x003F267B
		public virtual string DialogImage
		{
			get
			{
				return (string)this.ViewState["DialogImage"];
			}
			set
			{
				this.ViewState["DialogImage"] = value;
			}
		}

		// Token: 0x17002C34 RID: 11316
		// (get) Token: 0x06009347 RID: 37703 RVA: 0x003F4490 File Offset: 0x003F2690
		// (set) Token: 0x06009348 RID: 37704 RVA: 0x003F44E0 File Offset: 0x003F26E0
		public virtual int DialogWidth
		{
			get
			{
				object obj = this.ViewState["DialogWidth"];
				if (obj != null)
				{
					return (int)obj;
				}
				string @string = SPResource.GetString("PickerDialogWidth", new object[0]);
				int num = 0;
				if (int.TryParse(@string, out num) && num > 0)
				{
					return num;
				}
				return 450;
			}
			set
			{
				this.ViewState["DialogWidth"] = value;
			}
		}

		// Token: 0x17002C35 RID: 11317
		// (get) Token: 0x06009349 RID: 37705 RVA: 0x003F44F8 File Offset: 0x003F26F8
		// (set) Token: 0x0600934A RID: 37706 RVA: 0x003F4548 File Offset: 0x003F2748
		public virtual int DialogHeight
		{
			get
			{
				object obj = this.ViewState["DialogHeight"];
				if (obj != null)
				{
					return (int)obj;
				}
				string @string = SPResource.GetString("PickerDialogHeight", new object[0]);
				int num = 0;
				if (int.TryParse(@string, out num) && num > 0)
				{
					return num;
				}
				return 500;
			}
			set
			{
				this.ViewState["DialogHeight"] = value;
			}
		}

		// Token: 0x17002C36 RID: 11318
		// (get) Token: 0x0600934B RID: 37707 RVA: 0x003F4560 File Offset: 0x003F2760
		protected virtual string DefaultCheckButtonImageName
		{
			get
			{
				return "/" + SPUtility.ContextLayoutsFolder + "/images/checkitems.gif";
			}
		}

		// Token: 0x17002C37 RID: 11319
		// (get) Token: 0x0600934C RID: 37708 RVA: 0x003F4576 File Offset: 0x003F2776
		// (set) Token: 0x0600934D RID: 37709 RVA: 0x003F45A6 File Offset: 0x003F27A6
		public string CheckButtonImageName
		{
			get
			{
				if (this.ViewState["CHECKBUTTONIMAGENAME"] == null)
				{
					return this.DefaultCheckButtonImageName;
				}
				return (string)this.ViewState["CHECKBUTTONIMAGENAME"];
			}
			set
			{
				this.ViewState["CHECKBUTTONIMAGENAME"] = value;
			}
		}

		// Token: 0x17002C38 RID: 11320
		// (get) Token: 0x0600934E RID: 37710 RVA: 0x003F45B9 File Offset: 0x003F27B9
		// (set) Token: 0x0600934F RID: 37711 RVA: 0x003F45E8 File Offset: 0x003F27E8
		public virtual string BrowseButtonImageName
		{
			get
			{
				if (this.ViewState["BrowseButtonImageName"] == null)
				{
					return string.Empty;
				}
				return (string)this.ViewState["BrowseButtonImageName"];
			}
			set
			{
				this.ViewState["BrowseButtonImageName"] = value;
			}
		}

		// Token: 0x17002C39 RID: 11321
		// (get) Token: 0x06009350 RID: 37712 RVA: 0x003F45FB File Offset: 0x003F27FB
		// (set) Token: 0x06009351 RID: 37713 RVA: 0x003F462A File Offset: 0x003F282A
		public virtual string DisabledBrowseButtonImageName
		{
			get
			{
				if (this.ViewState["DisabledBrowseButtonImageName"] == null)
				{
					return string.Empty;
				}
				return (string)this.ViewState["DisabledBrowseButtonImageName"];
			}
			set
			{
				this.ViewState["DisabledBrowseButtonImageName"] = value;
			}
		}

		// Token: 0x17002C3A RID: 11322
		// (get) Token: 0x06009352 RID: 37714 RVA: 0x003F463D File Offset: 0x003F283D
		// (set) Token: 0x06009353 RID: 37715 RVA: 0x003F466C File Offset: 0x003F286C
		public virtual string DisabledCheckNamesButtonImageName
		{
			get
			{
				if (this.ViewState["DisabledCheckNamesButtonImageName"] == null)
				{
					return string.Empty;
				}
				return (string)this.ViewState["DisabledCheckNamesButtonImageName"];
			}
			set
			{
				this.ViewState["DisabledCheckNamesButtonImageName"] = value;
			}
		}

		// Token: 0x17002C3B RID: 11323
		// (get) Token: 0x06009354 RID: 37716 RVA: 0x003F467F File Offset: 0x003F287F
		// (set) Token: 0x06009355 RID: 37717 RVA: 0x003F46AE File Offset: 0x003F28AE
		public virtual string BrowseButtonToolTip
		{
			get
			{
				if (this.ViewState["BrowseButtonToolTip"] == null)
				{
					return string.Empty;
				}
				return (string)this.ViewState["BrowseButtonToolTip"];
			}
			set
			{
				this.ViewState["BrowseButtonToolTip"] = value;
			}
		}

		// Token: 0x17002C3C RID: 11324
		// (get) Token: 0x06009356 RID: 37718 RVA: 0x003F46C1 File Offset: 0x003F28C1
		// (set) Token: 0x06009357 RID: 37719 RVA: 0x003F46FB File Offset: 0x003F28FB
		public virtual string CreateButtonText
		{
			get
			{
				if (this.ViewState["CREATEBUTTONTEXT"] == null)
				{
					return SPResource.GetString("PickerDialogCreateButton", new object[0]);
				}
				return (string)this.ViewState["CREATEBUTTONTEXT"];
			}
			set
			{
				this.ViewState["CREATEBUTTONTEXT"] = value;
			}
		}

		// Token: 0x17002C3D RID: 11325
		// (get) Token: 0x06009358 RID: 37720 RVA: 0x003F470E File Offset: 0x003F290E
		// (set) Token: 0x06009359 RID: 37721 RVA: 0x003F4725 File Offset: 0x003F2925
		public virtual string CreateButtonOnClientClick
		{
			get
			{
				return (string)this.ViewState["CREATEBUTTONONCLIENTCLICK"];
			}
			set
			{
				this.ViewState["CREATEBUTTONONCLIENTCLICK"] = value;
			}
		}

		// Token: 0x17002C3E RID: 11326
		// (get) Token: 0x0600935A RID: 37722 RVA: 0x003F4738 File Offset: 0x003F2938
		public virtual string NoMatchesText
		{
			get
			{
				return this.NoMatches;
			}
		}

		// Token: 0x17002C3F RID: 11327
		// (get) Token: 0x0600935B RID: 37723 RVA: 0x003F4740 File Offset: 0x003F2940
		public virtual string MoreItemsText
		{
			get
			{
				return this.MoreItems;
			}
		}

		// Token: 0x17002C40 RID: 11328
		// (get) Token: 0x0600935C RID: 37724 RVA: 0x003F4748 File Offset: 0x003F2948
		// (set) Token: 0x0600935D RID: 37725 RVA: 0x003F4782 File Offset: 0x003F2982
		public virtual string PickerDialogToolTip
		{
			get
			{
				if (this.ViewState["PICKERDIALOGTOOLTIP"] == null)
				{
					return SPResource.GetString("PeopleEditorTitle", new object[0]);
				}
				return (string)this.ViewState["PICKERDIALOGTOOLTIP"];
			}
			set
			{
				this.ViewState["PICKERDIALOGTOOLTIP"] = value;
			}
		}

		// Token: 0x17002C41 RID: 11329
		// (get) Token: 0x0600935E RID: 37726 RVA: 0x003F4795 File Offset: 0x003F2995
		// (set) Token: 0x0600935F RID: 37727 RVA: 0x003F47C5 File Offset: 0x003F29C5
		public virtual string CheckItemToolTip
		{
			get
			{
				if (this.ViewState["CHECKITEM"] == null)
				{
					return this.CheckItemText;
				}
				return (string)this.ViewState["CHECKITEM"];
			}
			set
			{
				this.ViewState["CHECKITEM"] = value;
			}
		}

		// Token: 0x17002C42 RID: 11330
		// (get) Token: 0x06009360 RID: 37728 RVA: 0x003F47D8 File Offset: 0x003F29D8
		// (set) Token: 0x06009361 RID: 37729 RVA: 0x003F4803 File Offset: 0x003F2A03
		public bool ShowButtons
		{
			get
			{
				return this.ViewState["SHOWBUTTONS"] == null || (bool)this.ViewState["SHOWBUTTONS"];
			}
			set
			{
				this.ViewState["SHOWBUTTONS"] = value;
			}
		}

		// Token: 0x17002C43 RID: 11331
		// (get) Token: 0x06009362 RID: 37730 RVA: 0x003F481C File Offset: 0x003F2A1C
		// (set) Token: 0x06009363 RID: 37731 RVA: 0x003F4849 File Offset: 0x003F2A49
		public string InputDescription
		{
			get
			{
				string text = this.ViewState["InputDescription"] as string;
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["InputDescription"] = value;
			}
		}

		// Token: 0x17002C44 RID: 11332
		// (get) Token: 0x06009364 RID: 37732 RVA: 0x003F485C File Offset: 0x003F2A5C
		// (set) Token: 0x06009365 RID: 37733 RVA: 0x003F4887 File Offset: 0x003F2A87
		public bool EnableBrowse
		{
			get
			{
				return this.ViewState["EnableBrowse"] == null || (bool)this.ViewState["EnableBrowse"];
			}
			set
			{
				this.ViewState["EnableBrowse"] = value;
			}
		}

		// Token: 0x17002C45 RID: 11333
		// (get) Token: 0x06009366 RID: 37734 RVA: 0x003F48A0 File Offset: 0x003F2AA0
		// (set) Token: 0x06009367 RID: 37735 RVA: 0x003F48CE File Offset: 0x003F2ACE
		public bool PlaceButtonsUnderEntityEditor
		{
			get
			{
				object obj = this.ViewState["BUTTONPOSITION"];
				if (obj == null)
				{
					return this.DefaultPlaceButtonsUnderEntityEditor;
				}
				return (bool)obj;
			}
			set
			{
				this.ViewState["BUTTONPOSITION"] = value;
			}
		}

		// Token: 0x17002C46 RID: 11334
		// (get) Token: 0x06009368 RID: 37736 RVA: 0x003F48E6 File Offset: 0x003F2AE6
		protected virtual bool DefaultPlaceButtonsUnderEntityEditor
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002C47 RID: 11335
		// (get) Token: 0x06009369 RID: 37737 RVA: 0x003F48EC File Offset: 0x003F2AEC
		// (set) Token: 0x0600936A RID: 37738 RVA: 0x003F491A File Offset: 0x003F2B1A
		public bool ShowErrorPlaceHolder
		{
			get
			{
				object obj = this.ViewState["SHOWERRORPLACEHOLDER"];
				if (obj == null)
				{
					return this.defaultShowErrorPlaceHolder;
				}
				return (bool)obj;
			}
			set
			{
				this.ViewState["SHOWERRORPLACEHOLDER"] = value;
			}
		}

		// Token: 0x17002C48 RID: 11336
		// (get) Token: 0x0600936B RID: 37739 RVA: 0x003F4934 File Offset: 0x003F2B34
		// (set) Token: 0x0600936C RID: 37740 RVA: 0x003F4962 File Offset: 0x003F2B62
		public bool DoPostBackOnResolve
		{
			get
			{
				object obj = this.ViewState["DOPOSTBACKONRESOLVE"];
				if (obj == null)
				{
					return this.defaultDoPostBackOnResolve;
				}
				return (bool)obj;
			}
			set
			{
				this.ViewState["DOPOSTBACKONRESOLVE"] = value;
			}
		}

		// Token: 0x17002C49 RID: 11337
		// (get) Token: 0x0600936D RID: 37741 RVA: 0x003F497A File Offset: 0x003F2B7A
		internal bool IsBrowseButtonEnabled
		{
			get
			{
				return this.Browse != null && this.Browse.Enabled;
			}
		}

		// Token: 0x17002C4A RID: 11338
		// (get) Token: 0x0600936E RID: 37742 RVA: 0x003F4991 File Offset: 0x003F2B91
		internal string BrowseButtonAbsoluteId
		{
			get
			{
				if (this.Browse != null)
				{
					return this.Browse.ClientID;
				}
				return string.Empty;
			}
		}

		// Token: 0x0600936F RID: 37743 RVA: 0x003F49AC File Offset: 0x003F2BAC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			base.CreateChildControls();
			TableCell tableCell = new TableCell();
			tableCell.Attributes.Add("nowrap", "true");
			tableCell.VerticalAlign = VerticalAlign.Top;
			this.CheckNames = new HyperLink();
			this.CheckNames.ID = "checkNames";
			tableCell.Style.Add("padding-left", "5px");
			tableCell.Style.Add("float", "right");
			tableCell.Controls.Add(this.CheckNames);
			tableCell.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode(SPResource.GetString("PickerSpace", new object[0]))));
			this.Browse = new HyperLink();
			this.Browse.ID = "browse";
			tableCell.Controls.Add(this.Browse);
			this.CreateButtonSeparator = new LiteralControl(SPHttpUtility.NoEncode(SPResource.GetString("PickerSpace", new object[0])));
			tableCell.Controls.Add(this.CreateButtonSeparator);
			this.CreateButton = new HtmlInputButton();
			this.CreateButton.Attributes.Add("accesskey", SPResource.GetString("PickerDialogCreateButtonAccessKey", new object[0]));
			this.CreateButton.ID = "CreateItem";
			this.CreateButton.Attributes.Add("class", "ms-buttonheightwidth");
			this.CreateButton.CausesValidation = false;
			this.CreateButton.Attributes.Add("tabindex", this.InternalTabIndex.ToString(CultureInfo.InvariantCulture));
			tableCell.Controls.Add(this.CreateButton);
			TableCell tableCell2 = new TableCell();
			this.LabelInputDescription = new Label();
			this.LabelInputDescription.Font.Size = FontUnit.Point(8);
			tableCell2.Controls.Add(this.LabelInputDescription);
			if (this.PlaceButtonsUnderEntityEditor)
			{
				if (this.ShowButtons)
				{
					tableCell2.VerticalAlign = VerticalAlign.Top;
					tableCell.VerticalAlign = VerticalAlign.Top;
					Table table = new Table();
					table.CellPadding = 0;
					table.CellSpacing = 0;
					table.Width = Unit.Percentage(100.0);
					TableRow tableRow = new TableRow();
					tableCell2.Width = Unit.Percentage(88.0);
					tableRow.Cells.Add(tableCell2);
					tableRow.Cells.Add(tableCell);
					table.Rows.Add(tableRow);
					TableRow tableRow2 = new TableRow();
					TableCell tableCell3 = new TableCell();
					tableCell3.Controls.Add(table);
					tableRow2.Cells.Add(tableCell3);
					tableRow2.Style.Add(HtmlTextWriterStyle.PaddingTop, "2");
					this.TableLayout.Rows.Add(tableRow2);
					return;
				}
			}
			else
			{
				TableRow tableRow3 = this.TableLayout.Rows[0];
				if (this.ShowButtons)
				{
					tableRow3.Cells[0].Width = Unit.Percentage(88.0);
				}
				tableRow3.VerticalAlign = VerticalAlign.Bottom;
				if (this.ShowButtons)
				{
					tableRow3.Cells.Add(tableCell);
					tableCell.HorizontalAlign = HorizontalAlign.Center;
				}
				if (!string.IsNullOrEmpty(base.CannotBeBlankErrorMessage))
				{
					TableCell tableCell4 = new TableCell();
					tableCell4.ID = "asterixCell";
					tableCell4.HorizontalAlign = HorizontalAlign.Right;
					tableCell4.VerticalAlign = VerticalAlign.Top;
					tableCell4.Attributes.Add("nowrap", "true");
					tableCell4.Style.Add("padding-left", "2px");
					HtmlGenericControl htmlGenericControl = new HtmlGenericControl("span");
					htmlGenericControl.Attributes.Add("display", "inline");
					htmlGenericControl.Attributes.Add("position", "absolute");
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append("<div style=\"display: inline-block; vertical-align:top;overflow: hidden; width: 9px; position: relative;height: 10px\"> ");
					stringBuilder.Append("<img style=\"left: -46px; position: absolute; top: -10px\" alt=\"\" src=\"/");
					stringBuilder.Append(SPUtility.ContextLayoutsFolder);
					stringBuilder.Append("/inc/MergedImage1.gif\"/></div>");
					htmlGenericControl.InnerHtml = stringBuilder.ToString();
					tableCell4.Controls.Add(htmlGenericControl);
					tableRow3.Cells.Add(tableCell4);
					if (this.PreferContentEditableDiv)
					{
						base.UpLevelDiv.Attributes.Add("isBlankRuleSet", "true");
					}
					else if (base.UseContentEditableControl)
					{
						base.UpLevelDiv.Attributes.Add("isBlankRuleSet", "true");
					}
					else
					{
						base.DownLevelTextBox.Attributes.Add("isBlankRuleSet", "true");
					}
				}
				tableRow3 = this.TableLayout.Rows[1];
				if (this.ShowButtons)
				{
					tableRow3.Cells[0].ColumnSpan = 3;
				}
				tableRow3 = new TableRow();
				tableRow3.Cells.Add(tableCell2);
				if (this.ShowButtons)
				{
					tableCell2.ColumnSpan = 3;
				}
				this.TableLayout.Rows.Add(tableRow3);
				this.InputDescriptionContainer = tableRow3;
			}
		}

		// Token: 0x06009370 RID: 37744 RVA: 0x003F4E98 File Offset: 0x003F3098
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override void Validate()
		{
			if (base.Validated)
			{
				return;
			}
			SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
			base.Validate();
			Table table = new Table();
			table.CellPadding = 0;
			table.CellSpacing = 0;
			table.CssClass = "ms-error";
			if (base.IsIE55Plus() || !this.ShowErrorPlaceHolder)
			{
				table.Visible = false;
			}
			if (this.ErrorPlaceHolder != null)
			{
				this.ErrorPlaceHolder.Controls.Add(table);
			}
			foreach (object obj in base.Entities)
			{
				PickerEntity pickerEntity = (PickerEntity)obj;
				if (!pickerEntity.IsResolved)
				{
					if (this.ErrorPlaceHolder != null)
					{
						TableRow tableRow = new TableRow();
						TableCell tableCell = new TableCell();
						tableRow.Controls.Add(tableCell);
						Image image = new Image();
						image.ImageUrl = contextWeb.Url + "/" + SPUtility.ContextLayoutsFolder + "/images/crit_16.gif";
						tableCell.Controls.Add(image);
						tableCell = new TableCell();
						tableRow.Controls.Add(tableCell);
						tableCell.CssClass = "ms-error";
						Literal literal = new Literal();
						literal.Text = string.Concat(new string[]
						{
							"<span style='color:red;'>",
							SPHttpUtility.HtmlEncode(pickerEntity.Key),
							": ",
							SPHttpUtility.HtmlEncode(pickerEntity.Description),
							"</span>"
						});
						tableCell.Controls.Add(literal);
						table.Controls.Add(tableRow);
					}
					PickerEntity[] array = this.ResolveErrorBySearch(pickerEntity.Key);
					ArrayList arrayList = new ArrayList();
					if (array != null)
					{
						for (int i = 0; i < array.Length; i++)
						{
							arrayList.Add(array[i]);
							if (arrayList.Count == 10)
							{
								break;
							}
						}
					}
					pickerEntity.MultipleMatches.Clear();
					pickerEntity.MultipleMatches.AddRange(arrayList);
				}
			}
			if (base.IsValid)
			{
				base.ErrorMessage = string.Empty;
			}
		}

		// Token: 0x06009371 RID: 37745 RVA: 0x003F50D4 File Offset: 0x003F32D4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.Attributes["NoMatchesText"] = this.NoMatchesText;
			base.Attributes["MoreItemsText"] = this.MoreItemsText;
			base.Attributes["RemoveText"] = SPResource.GetString("PickerDialogRemove", new object[0]);
			this.EnsureChildControls();
			this.CheckNames.NavigateUrl = "javascript:";
			this.CheckNames.ToolTip = this.CheckItemToolTip;
			this.CheckNames.Text = this.CheckItemToolTip;
			this.CheckNames.ImageUrl = this.CheckButtonImageName;
			this.CheckNames.Visible = this.ShowButtons;
			this.CheckNames.TabIndex = this.InternalTabIndex;
			this.CheckNames.TabIndex = this.InternalTabIndex;
			this.CheckNames.Enabled = this.Enabled;
			if (this.CheckNames.Enabled)
			{
				this.CheckNames.Attributes["onclick"] = string.Concat(new string[]
				{
					" if(!ValidatePickerControl('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
					"')){ ShowValidationError(); return false;} var arg=getUplevel('",
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
					"'); var ctx='",
					SPHttpUtility.EcmaScriptStringLiteralEncode(this.ClientID),
					"';EntityEditorSetWaitCursor(ctx);",
					this.Page.ClientScript.GetCallbackEventReference(this, "arg", "EntityEditorHandleCheckNameResult", "ctx", "EntityEditorHandleCheckNameError", true),
					this.DoPostBackOnResolve ? ";schedulePostBack()" : "",
					";return false;"
				});
			}
			else
			{
				this.CheckNames.Attributes["onclick"] = "return false;";
			}
			if (!this.Enabled)
			{
				this.CreateButton.Attributes.Add("disabled", "disabled");
				this.CheckNames.ImageUrl = (string.IsNullOrEmpty(this.DisabledCheckNamesButtonImageName) ? this.DefaultDisabledCheckNamesImageName : this.DisabledCheckNamesButtonImageName);
			}
			else
			{
				this.CreateButton.Attributes.Remove("disabled");
			}
			this.Browse.Enabled = this.Enabled && this.EnableBrowse;
			if (!SPPageContentManager.IsClientScriptBlockRegistered(this.Page, typeof(EntityEditorWithPicker), "__Dialog__" + this.ClientID))
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				string serverRelativeUrl = contextWeb.ServerRelativeUrl;
				SPPageContentManager.RegisterClientScriptBlock(this, typeof(EntityEditorWithPicker), "__Dialog__" + this.ClientID, "\r\n                    " + PickerDialog.PickerActivateScript(this, serverRelativeUrl, this.DialogTitle, this.DialogImage));
			}
			ScriptLink.RegisterCore(this.Page, true);
			HtcMenuClientFiles.RegisterScript(this.Page);
			ScriptLink.RegisterScriptAfterUI(this, this.Page, "ie55up.js", SPUtility.ContextCompatibilityLevel < 15);
			PickerDialog.RegisterPickerReturnValueHiddenFields(this.Page);
			this.Browse.ToolTip = (string.IsNullOrEmpty(this.BrowseButtonToolTip) ? SPResource.GetString("PickerDialogBrowseButtonToolTip", new object[0]) : this.BrowseButtonToolTip);
			this.Browse.Text = this.Browse.ToolTip;
			if (this.Browse.Enabled)
			{
				this.Browse.NavigateUrl = "javascript:";
				this.Browse.Attributes["onclick"] = "__Dialog__" + this.ClientID + "(); return false;";
				this.Browse.ImageUrl = (string.IsNullOrEmpty(this.BrowseButtonImageName) ? this.DefaultBrowseButtonImageName : this.BrowseButtonImageName);
			}
			else
			{
				this.Browse.ImageUrl = (string.IsNullOrEmpty(this.DisabledBrowseButtonImageName) ? this.DefaultDisabledBrowseButtonImageName : this.DisabledBrowseButtonImageName);
				this.Browse.Attributes["onclick"] = "return false;";
			}
			this.Browse.TabIndex = this.InternalTabIndex;
			this.CheckNames.Visible = this.ShowButtons;
			this.Browse.Visible = this.ShowButtons;
			this.CreateButton.Value = this.CreateButtonText;
			if (!string.IsNullOrEmpty(this.CreateButtonOnClientClick))
			{
				this.CreateButton.Attributes.Add("onclick", this.CreateButtonOnClientClick);
			}
			this.CreateButton.Visible = this.ShowButtons && !string.IsNullOrEmpty(this.CreateButtonOnClientClick);
			this.CreateButtonSeparator.Visible = this.CreateButton.Visible;
			if (!base.IsValid)
			{
				this.ErrorLabel.Text = (base.DoEncodeErrorMessage ? SPHttpUtility.HtmlEncode(base.ErrorMessage) : SPHttpUtility.NoEncode(base.ErrorMessage));
				this.ErrorLabel.Visible = true;
			}
			if (base.AllowTypeIn && !string.IsNullOrEmpty(this.InputDescription))
			{
				this.LabelInputDescription.Text = SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(this.InputDescription);
			}
			else if (this.InputDescriptionContainer != null)
			{
				this.InputDescriptionContainer.Visible = false;
			}
			base.OnPreRender(e);
		}

		// Token: 0x040051EC RID: 20972
		private const string strPickerDialogType = "PICKERDIALOGTYPE";

		// Token: 0x040051ED RID: 20973
		private const int DefaultDialogWidth = 450;

		// Token: 0x040051EE RID: 20974
		private const int DefaultDialogHeight = 500;

		// Token: 0x040051EF RID: 20975
		private const string strCheckButtonImageName = "CHECKBUTTONIMAGENAME";

		// Token: 0x040051F0 RID: 20976
		private const string strCreateButtonText = "CREATEBUTTONTEXT";

		// Token: 0x040051F1 RID: 20977
		private const string strCreateButtonOnClientClick = "CREATEBUTTONONCLIENTCLICK";

		// Token: 0x040051F2 RID: 20978
		private const string strPickerDialogToolTip = "PICKERDIALOGTOOLTIP";

		// Token: 0x040051F3 RID: 20979
		private const string strCheckItemToolTip = "CHECKITEM";

		// Token: 0x040051F4 RID: 20980
		private const string strShowButtons = "SHOWBUTTONS";

		// Token: 0x040051F5 RID: 20981
		private const string strEnableBrowse = "EnableBrowse";

		// Token: 0x040051F6 RID: 20982
		private const string strPlaceButtonsUnderEntityEditor = "BUTTONPOSITION";

		// Token: 0x040051F7 RID: 20983
		private const string strShowErrorPlaceHolder = "SHOWERRORPLACEHOLDER";

		// Token: 0x040051F8 RID: 20984
		private const string strDoPostBackOnResolve = "DOPOSTBACKONRESOLVE";

		// Token: 0x040051F9 RID: 20985
		private HyperLink CheckNames;

		// Token: 0x040051FA RID: 20986
		private HyperLink Browse;

		// Token: 0x040051FB RID: 20987
		private HtmlInputButton CreateButton;

		// Token: 0x040051FC RID: 20988
		private LiteralControl CreateButtonSeparator;

		// Token: 0x040051FD RID: 20989
		private Label LabelInputDescription;

		// Token: 0x040051FE RID: 20990
		private Control InputDescriptionContainer;

		// Token: 0x040051FF RID: 20991
		private string NoMatches = SPResource.GetString("PickerDialogNoMatchingNames", new object[0]);

		// Token: 0x04005200 RID: 20992
		private string MoreItems = SPResource.GetString("PickerDialogMoreNames", new object[0]);

		// Token: 0x04005201 RID: 20993
		private string CheckItemText = SPResource.GetString("PeoplePickerCheckNamesToolTip", new object[0]);

		// Token: 0x04005202 RID: 20994
		private string DefaultDisabledCheckNamesImageName = "/" + SPUtility.ContextLayoutsFolder + "/images/disacnbk.gif";

		// Token: 0x04005203 RID: 20995
		private string DefaultBrowseButtonImageName = "/" + SPUtility.ContextLayoutsFolder + "/images/addressbook.gif";

		// Token: 0x04005204 RID: 20996
		private string DefaultDisabledBrowseButtonImageName = "/" + SPUtility.ContextLayoutsFolder + "/images/disadrbk.gif";

		// Token: 0x04005205 RID: 20997
		private bool defaultShowErrorPlaceHolder = true;

		// Token: 0x04005206 RID: 20998
		private bool defaultDoPostBackOnResolve;
	}
}
