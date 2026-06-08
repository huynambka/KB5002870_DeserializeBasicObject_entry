using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Security;
using System.Security.Policy;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D65 RID: 11621
	internal abstract class PropertySheetRow : TableRow
	{
		// Token: 0x0601C2B5 RID: 115381 RVA: 0x00999C34 File Offset: 0x00997E34
		public static PropertySheetRow CreatePropertyRow(SPEditorPartProperty psp)
		{
			PropertySheetRow propertySheetRow = null;
			if (psp is SPEditorPartBoolProperty)
			{
				propertySheetRow = new BoolPropertyRow((SPEditorPartBoolProperty)psp);
			}
			else if (psp is SPEditorPartChoiceProperty)
			{
				propertySheetRow = new EnumPropertyRow((SPEditorPartChoiceProperty)psp);
			}
			else if (psp is SPEditorPartNumericProperty)
			{
				propertySheetRow = new NumericPropertyRow((SPEditorPartNumericProperty)psp);
			}
			else if (psp is SPEditorPartDateTimeProperty)
			{
				propertySheetRow = new DateTimePropertyRow((SPEditorPartDateTimeProperty)psp);
			}
			else if (psp is SPEditorPartCharProperty)
			{
				propertySheetRow = new CharPropertyRow((SPEditorPartCharProperty)psp);
			}
			else if (psp is SPEditorPartStringProperty)
			{
				propertySheetRow = new StringPropertyRow((SPEditorPartStringProperty)psp);
			}
			return propertySheetRow;
		}

		// Token: 0x170092B5 RID: 37557
		// (get) Token: 0x0601C2B6 RID: 115382 RVA: 0x00999CC6 File Offset: 0x00997EC6
		// (set) Token: 0x0601C2B7 RID: 115383 RVA: 0x00999CE2 File Offset: 0x00997EE2
		public string LabelText
		{
			get
			{
				if (this._labelTagText == null)
				{
					return this.Property.DisplayName;
				}
				return this._labelTagText;
			}
			set
			{
				if (this.labelTag != null)
				{
					this.labelTag.Text = value;
				}
				this._labelTagText = value;
			}
		}

		// Token: 0x170092B6 RID: 37558
		// (set) Token: 0x0601C2B8 RID: 115384 RVA: 0x00999CFF File Offset: 0x00997EFF
		public string TooltipText
		{
			set
			{
				if (this.labelTag != null)
				{
					this.labelTag.Title = value;
				}
				this._labelTagTitle = value;
			}
		}

		// Token: 0x170092B7 RID: 37559
		// (get) Token: 0x0601C2B9 RID: 115385 RVA: 0x00999D1C File Offset: 0x00997F1C
		// (set) Token: 0x0601C2BA RID: 115386 RVA: 0x00999D24 File Offset: 0x00997F24
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				this.SetEnabled(value);
			}
		}

		// Token: 0x0601C2BB RID: 115387 RVA: 0x00999D2D File Offset: 0x00997F2D
		private void SetEnabled(bool val)
		{
			base.Enabled = val;
			if (this.Editor != null)
			{
				this.Editor.Enabled = base.Enabled;
			}
		}

		// Token: 0x170092B8 RID: 37560
		// (get) Token: 0x0601C2BC RID: 115388 RVA: 0x00999D4F File Offset: 0x00997F4F
		// (set) Token: 0x0601C2BD RID: 115389 RVA: 0x00999D57 File Offset: 0x00997F57
		protected bool WasNull
		{
			get
			{
				return this.m_wasNull;
			}
			set
			{
				this.m_wasNull = value;
			}
		}

		// Token: 0x170092B9 RID: 37561
		// (get) Token: 0x0601C2BE RID: 115390 RVA: 0x00999D60 File Offset: 0x00997F60
		// (set) Token: 0x0601C2BF RID: 115391 RVA: 0x00999D68 File Offset: 0x00997F68
		public bool SetUrlLink
		{
			get
			{
				return this.isUrlLink;
			}
			set
			{
				this.isUrlLink = value;
			}
		}

		// Token: 0x170092BA RID: 37562
		// (get) Token: 0x0601C2C0 RID: 115392 RVA: 0x00999D71 File Offset: 0x00997F71
		protected virtual bool HasBuilder
		{
			get
			{
				return !string.IsNullOrEmpty(this.BuilderUrl) && this.BuilderUrl != "MSO_NoBuilder";
			}
		}

		// Token: 0x170092BB RID: 37563
		// (get) Token: 0x0601C2C1 RID: 115393 RVA: 0x00999D92 File Offset: 0x00997F92
		// (set) Token: 0x0601C2C2 RID: 115394 RVA: 0x00999D9A File Offset: 0x00997F9A
		protected string BuilderUrl
		{
			get
			{
				return this.m_builderUrl;
			}
			set
			{
				this.m_builderUrl = value;
			}
		}

		// Token: 0x170092BC RID: 37564
		// (get) Token: 0x0601C2C3 RID: 115395 RVA: 0x00999DA3 File Offset: 0x00997FA3
		// (set) Token: 0x0601C2C4 RID: 115396 RVA: 0x00999DAB File Offset: 0x00997FAB
		protected string BuilderType
		{
			get
			{
				return this.m_builderType;
			}
			set
			{
				this.m_builderType = value;
			}
		}

		// Token: 0x170092BD RID: 37565
		// (get) Token: 0x0601C2C5 RID: 115397 RVA: 0x00999DB4 File Offset: 0x00997FB4
		// (set) Token: 0x0601C2C6 RID: 115398 RVA: 0x00999DBC File Offset: 0x00997FBC
		protected string BuilderArguments
		{
			get
			{
				return this.m_builderArguments;
			}
			set
			{
				this.m_builderArguments = value;
			}
		}

		// Token: 0x170092BE RID: 37566
		// (get) Token: 0x0601C2C7 RID: 115399 RVA: 0x00999DC5 File Offset: 0x00997FC5
		// (set) Token: 0x0601C2C8 RID: 115400 RVA: 0x00999DCD File Offset: 0x00997FCD
		protected string DialogFeatures
		{
			get
			{
				return this.m_DialogFeatures;
			}
			set
			{
				this.m_DialogFeatures = value;
			}
		}

		// Token: 0x0601C2C9 RID: 115401 RVA: 0x00999DD6 File Offset: 0x00997FD6
		protected PropertySheetRow(SPEditorPartProperty psp)
		{
			this.Property = psp;
			this.LabelText = null;
			this.TooltipText = null;
			this.SetEnabled(false);
		}

		// Token: 0x0601C2CA RID: 115402 RVA: 0x00999E01 File Offset: 0x00998001
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.EnsureChildControls();
		}

		// Token: 0x0601C2CB RID: 115403 RVA: 0x00999E10 File Offset: 0x00998010
		protected sealed override void CreateChildControls()
		{
			this.containerCell = new TableCell();
			HtmlGenericControl htmlGenericControl = null;
			HtmlGenericControl htmlGenericControl2 = new HtmlGenericControl("div");
			htmlGenericControl2.Attributes["class"] = "UserSectionHead";
			bool flag = this.HasBuilder && (Utility.BrowserIsIE50OrAbove(this.Context.Request.Browser) || Utility.BrowserIsFF20OrAbove(this.Context.Request.Browser) || Utility.BrowserIsChrome17OrAbove(this.Context.Request.Browser));
			PropertySheetRow.PropertySheetRowStateHiddenField propertySheetRowStateHiddenField = new PropertySheetRow.PropertySheetRowStateHiddenField(this);
			propertySheetRowStateHiddenField.ID = this.Property.Name + "_ROWSTATE";
			this.containerCell.Controls.Add(propertySheetRowStateHiddenField);
			this.Editor = this.CreateEditor();
			this.Editor.ID = this.Property.Name + "_EDITOR";
			if (this.isUrlLink)
			{
				this.Editor.Style["direction"] = "ltr";
			}
			this.Editor.Enabled = this.Enabled;
			this.labelTag = new LabelTagControl(this.Editor, this.LabelText);
			this.labelTag.Title = ((this._labelTagTitle != null) ? this._labelTagTitle : this.Property.Description);
			HtmlGenericControl htmlGenericControl3;
			if (this.labelOnRight)
			{
				htmlGenericControl2.Controls.Add(this.Editor);
				htmlGenericControl2.Controls.Add(new LiteralControl("&#160;&#160;"));
				htmlGenericControl3 = htmlGenericControl2;
				this.errorDivContainer = htmlGenericControl2;
			}
			else
			{
				htmlGenericControl = new HtmlGenericControl("div");
				HtmlGenericControl htmlGenericControl4 = new HtmlGenericControl("div");
				HtmlGenericControl htmlGenericControl5;
				if (Utility.PlatformIsMac(this.Context.Request.Browser))
				{
					htmlGenericControl5 = new HtmlGenericControl("div");
					htmlGenericControl5.Attributes["nowrap"] = "true";
				}
				else
				{
					htmlGenericControl5 = new HtmlGenericControl("nobr");
				}
				htmlGenericControl.Attributes["class"] = "UserSectionBody";
				htmlGenericControl4.Attributes["class"] = "UserControlGroup";
				htmlGenericControl.Controls.Add(htmlGenericControl4);
				htmlGenericControl4.Controls.Add(htmlGenericControl5);
				htmlGenericControl5.Controls.Add(this.Editor);
				htmlGenericControl3 = htmlGenericControl5;
				this.errorDivContainer = htmlGenericControl4;
			}
			htmlGenericControl2.Controls.Add(this.labelTag);
			if (flag)
			{
				this.builder = new BuilderButton(BuilderButton.DynamicBuilderButtons(this.Context.Request.Browser));
				this.builder.ID = this.Property.Name + "_BUILDER";
				htmlGenericControl3.Controls.Add(new LiteralControl("&#160;"));
				htmlGenericControl3.Controls.Add(this.builder);
			}
			else
			{
				this.builder = null;
			}
			this.containerCell.Controls.Add(htmlGenericControl2);
			if (htmlGenericControl != null)
			{
				this.containerCell.Controls.Add(htmlGenericControl);
			}
			this.Cells.Add(this.containerCell);
			base.ChildControlsCreated = true;
		}

		// Token: 0x0601C2CC RID: 115404 RVA: 0x0099A130 File Offset: 0x00998330
		private void AddFocusHandlers()
		{
			if (this.builder != null)
			{
				this.builder.EventHandler = this.BuilderFunctionCall();
			}
			if (BuilderButton.DynamicBuilderButtons(this.Context.Request.Browser))
			{
				string text = BuilderButton.GetHidePrevBuilderFunctionCall();
				string text2 = "";
				if (this.builder != null)
				{
					text2 = text2 + "MSOTlPn_prevBuilder=" + this.builder.ClientID + ";";
					text = BuilderButton.GetBuilderVisibilityFunctionCall(this.builder.ClientID);
				}
				else if (this.Editor.Attributes["onclick"] == null)
				{
					this.Editor.Attributes["onclick"] = text;
				}
				if (Utility.BrowserIsIE60OrAbove(this.Context.Request.Browser))
				{
					this.Editor.Attributes["onfocusin"] = text;
					if (text2.Length > 0)
					{
						this.Editor.Attributes["ondeactivate"] = text2;
						return;
					}
				}
				else
				{
					this.Editor.Attributes["onfocus"] = text;
				}
			}
		}

		// Token: 0x0601C2CD RID: 115405 RVA: 0x0099A244 File Offset: 0x00998444
		protected internal virtual void SetBuilderData(WebPart targetPart, ExtendedPropertyInfo propInfo)
		{
			if (targetPart != null && propInfo != null)
			{
				this.BuilderUrl = PropertySheetProperty.GetBuilderUrl(targetPart, propInfo);
				if (this.BuilderUrl.Length != 0 && this.BuilderUrl != "MSO_NoBuilder")
				{
					this.DialogFeatures = propInfo.DialogFeatures;
					this.BuilderArguments = propInfo.BuilderArguments;
					this.BuilderType = propInfo.BuilderType;
				}
			}
		}

		// Token: 0x0601C2CE RID: 115406 RVA: 0x0099A2A8 File Offset: 0x009984A8
		protected virtual string BuilderFunctionCall()
		{
			if (this.BuilderUrl.Length != 0 && this.BuilderUrl != "MSO_NoBuilder")
			{
				string builderUrl = this.BuilderUrl;
				return BuilderButton.GetBuilderFunctionCall(builderUrl, this.Editor.ClientID, this.DialogFeatures);
			}
			return "";
		}

		// Token: 0x0601C2CF RID: 115407 RVA: 0x0099A2FC File Offset: 0x009984FC
		public void Commit()
		{
			if (!this.Enabled)
			{
				return;
			}
			Table table = (Table)this.Parent;
			PropertyGridTable propertyGridTable = (PropertyGridTable)table.Parent;
			this.errorMessage = null;
			try
			{
				SPEditorPartPropertyApplyChangesEventArgs e = this.ControlToProperty();
				this.Property.OnApplyChanges(e);
			}
			catch (Exception ex)
			{
				if (ex.InnerException is SecurityException || ex.InnerException is PolicyException)
				{
					throw ex.InnerException;
				}
				if (ex is TargetInvocationException && ex.InnerException != null)
				{
					this.errorMessage = ((ex.InnerException is WebPartPageUserException) ? ex.InnerException.Message : WebPartPageResource.GetString("GenericErrorText"));
				}
				else
				{
					this.errorMessage = ((ex is WebPartPageUserException) ? ex.Message : WebPartPageResource.GetString("GenericErrorText"));
				}
				propertyGridTable.EnsureExpanded();
				throw;
			}
		}

		// Token: 0x0601C2D0 RID: 115408 RVA: 0x0099A3E0 File Offset: 0x009985E0
		internal void UpdateUI(ref bool succeeded)
		{
			if (!this.CheckedPropertyToControl())
			{
				succeeded = false;
			}
		}

		// Token: 0x0601C2D1 RID: 115409 RVA: 0x0099A3F0 File Offset: 0x009985F0
		protected override void Render(HtmlTextWriter output)
		{
			this.AddFocusHandlers();
			if (this.errorDivContainer != null && !string.IsNullOrEmpty(this.errorMessage))
			{
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
				htmlGenericControl.Attributes["class"] = "ms-ToolPaneError";
				htmlGenericControl.ID = this.Property.Name + "_ERROR";
				htmlGenericControl.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PropertyErrorRow")), new object[]
				{
					SPHttpUtility.HtmlEncode(this.LabelText),
					SPHttpUtility.HtmlEncode(this.errorMessage)
				})));
				this.errorDivContainer.Controls.Add(htmlGenericControl);
			}
			if (this.containerCell != null && this.ShowDivider)
			{
				this.containerCell.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("<div style='width:100%' class='UserDottedLine'></div>")));
			}
			base.Render(output);
		}

		// Token: 0x0601C2D2 RID: 115410 RVA: 0x0099A4F0 File Offset: 0x009986F0
		protected TextBox CreateTextBoxEditor()
		{
			TextBox textBox = new TextBox();
			textBox.CssClass = "UserInput";
			textBox.Width = 176;
			textBox.Width = Unit.Pixel(Utility.IsToolPaneMaximized(this.Page) ? (176 + Utility.ChangeInToolPaneWidthWhenMaximized) : 176);
			textBox.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
			return textBox;
		}

		// Token: 0x0601C2D3 RID: 115411
		protected abstract WebControl CreateEditor();

		// Token: 0x0601C2D4 RID: 115412
		protected abstract SPEditorPartPropertyApplyChangesEventArgs ControlToProperty();

		// Token: 0x0601C2D5 RID: 115413 RVA: 0x0099A560 File Offset: 0x00998760
		private bool CheckedPropertyToControl()
		{
			try
			{
				if (this.Editor != null)
				{
					SPEditorPartPropertySyncChangesEventArgs e = this.Property.CreateSPEditorPartPropertySyncChangesEventArgs();
					this.Property.OnSyncChanges(e);
					this.PropertyToControl(e);
					this.Enabled = e.Enabled;
				}
			}
			catch (Exception innerException)
			{
				this.Enabled = false;
				while (innerException.InnerException != null)
				{
					innerException = innerException.InnerException;
					if (innerException is WebPartPageUserException)
					{
						break;
					}
				}
				this.errorMessage = ((innerException is WebPartPageUserException) ? innerException.Message : WebPartPageResource.GetString("GenericPropertyError"));
				return false;
			}
			return true;
		}

		// Token: 0x0601C2D6 RID: 115414
		protected abstract void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs);

		// Token: 0x040177C4 RID: 96196
		private const string DividerHtml = "<div style='width:100%' class='UserDottedLine'></div>";

		// Token: 0x040177C5 RID: 96197
		private const int EditWidth = 176;

		// Token: 0x040177C6 RID: 96198
		private bool isUrlLink;

		// Token: 0x040177C7 RID: 96199
		public SPEditorPartProperty Property;

		// Token: 0x040177C8 RID: 96200
		public WebControl Editor;

		// Token: 0x040177C9 RID: 96201
		private BuilderButton builder;

		// Token: 0x040177CA RID: 96202
		private LabelTagControl labelTag;

		// Token: 0x040177CB RID: 96203
		protected bool labelOnRight;

		// Token: 0x040177CC RID: 96204
		public bool ShowDivider = true;

		// Token: 0x040177CD RID: 96205
		private string _labelTagText;

		// Token: 0x040177CE RID: 96206
		private string _labelTagTitle;

		// Token: 0x040177CF RID: 96207
		private string errorMessage;

		// Token: 0x040177D0 RID: 96208
		private TableCell containerCell;

		// Token: 0x040177D1 RID: 96209
		private HtmlGenericControl errorDivContainer;

		// Token: 0x040177D2 RID: 96210
		private bool m_wasNull;

		// Token: 0x040177D3 RID: 96211
		private string m_builderUrl;

		// Token: 0x040177D4 RID: 96212
		private string m_builderType;

		// Token: 0x040177D5 RID: 96213
		private string m_builderArguments;

		// Token: 0x040177D6 RID: 96214
		private string m_DialogFeatures;

		// Token: 0x02002D66 RID: 11622
		// (Invoke) Token: 0x0601C2D8 RID: 115416
		internal delegate void UpdatePropertyRowDelegate(ref bool succeeded);

		// Token: 0x02002D67 RID: 11623
		internal class PropertySheetRowStateHiddenField : HiddenField
		{
			// Token: 0x0601C2DB RID: 115419 RVA: 0x0099A5FC File Offset: 0x009987FC
			internal PropertySheetRowStateHiddenField(PropertySheetRow propertySheetRow)
			{
				this.m_propertySheetRow = propertySheetRow;
			}

			// Token: 0x0601C2DC RID: 115420 RVA: 0x0099A60B File Offset: 0x0099880B
			protected override void OnPreRender(EventArgs e)
			{
				if (this.m_propertySheetRow.Enabled)
				{
					this.Value = (this.m_propertySheetRow.WasNull ? "1" : "0");
				}
				base.OnPreRender(e);
			}

			// Token: 0x0601C2DD RID: 115421 RVA: 0x0099A640 File Offset: 0x00998840
			protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
			{
				string text = postCollection[postDataKey];
				if (!string.IsNullOrEmpty(text))
				{
					this.m_propertySheetRow.SetEnabled(true);
					this.m_propertySheetRow.WasNull = "1" == text;
				}
				return false;
			}

			// Token: 0x0601C2DE RID: 115422 RVA: 0x0099A686 File Offset: 0x00998886
			protected override void RaisePostDataChangedEvent()
			{
			}

			// Token: 0x0601C2DF RID: 115423 RVA: 0x0099A688 File Offset: 0x00998888
			protected override void Render(HtmlTextWriter writer)
			{
				if (this.m_propertySheetRow.Enabled)
				{
					base.Render(writer);
				}
			}

			// Token: 0x040177D7 RID: 96215
			private PropertySheetRow m_propertySheetRow;
		}
	}
}
