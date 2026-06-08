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

namespace Microsoft.SharePoint.WebPartPages;

internal abstract class PropertySheetRow : TableRow
{
	internal delegate void UpdatePropertyRowDelegate(ref bool succeeded);

	internal class PropertySheetRowStateHiddenField : HiddenField
	{
		private PropertySheetRow m_propertySheetRow;

		internal PropertySheetRowStateHiddenField(PropertySheetRow propertySheetRow)
		{
			m_propertySheetRow = propertySheetRow;
		}

		protected override void OnPreRender(EventArgs e)
		{
			if (m_propertySheetRow.Enabled)
			{
				Value = (m_propertySheetRow.WasNull ? "1" : "0");
			}
			base.OnPreRender(e);
		}

		protected override bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey];
			if (!string.IsNullOrEmpty(text))
			{
				m_propertySheetRow.SetEnabled(val: true);
				m_propertySheetRow.WasNull = (("1" == text) ? true : false);
			}
			return false;
		}

		protected override void RaisePostDataChangedEvent()
		{
		}

		protected override void Render(HtmlTextWriter writer)
		{
			if (m_propertySheetRow.Enabled)
			{
				base.Render(writer);
			}
		}
	}

	private const string DividerHtml = "<div style='width:100%' class='UserDottedLine'></div>";

	private const int EditWidth = 176;

	private bool isUrlLink;

	public SPEditorPartProperty Property;

	public WebControl Editor;

	private BuilderButton builder;

	private LabelTagControl labelTag;

	protected bool labelOnRight;

	public bool ShowDivider = true;

	private string _labelTagText;

	private string _labelTagTitle;

	private string errorMessage;

	private TableCell containerCell;

	private HtmlGenericControl errorDivContainer;

	private bool m_wasNull;

	private string m_builderUrl;

	private string m_builderType;

	private string m_builderArguments;

	private string m_DialogFeatures;

	public string LabelText
	{
		get
		{
			if (_labelTagText == null)
			{
				return Property.DisplayName;
			}
			return _labelTagText;
		}
		set
		{
			if (labelTag != null)
			{
				labelTag.Text = value;
			}
			_labelTagText = value;
		}
	}

	public string TooltipText
	{
		set
		{
			if (labelTag != null)
			{
				labelTag.Title = value;
			}
			_labelTagTitle = value;
		}
	}

	public override bool Enabled
	{
		get
		{
			return base.Enabled;
		}
		set
		{
			SetEnabled(value);
		}
	}

	protected bool WasNull
	{
		get
		{
			return m_wasNull;
		}
		set
		{
			m_wasNull = value;
		}
	}

	public bool SetUrlLink
	{
		get
		{
			return isUrlLink;
		}
		set
		{
			isUrlLink = value;
		}
	}

	protected virtual bool HasBuilder
	{
		get
		{
			if (!string.IsNullOrEmpty(BuilderUrl))
			{
				return BuilderUrl != "MSO_NoBuilder";
			}
			return false;
		}
	}

	protected string BuilderUrl
	{
		get
		{
			return m_builderUrl;
		}
		set
		{
			m_builderUrl = value;
		}
	}

	protected string BuilderType
	{
		get
		{
			return m_builderType;
		}
		set
		{
			m_builderType = value;
		}
	}

	protected string BuilderArguments
	{
		get
		{
			return m_builderArguments;
		}
		set
		{
			m_builderArguments = value;
		}
	}

	protected string DialogFeatures
	{
		get
		{
			return m_DialogFeatures;
		}
		set
		{
			m_DialogFeatures = value;
		}
	}

	public static PropertySheetRow CreatePropertyRow(SPEditorPartProperty psp)
	{
		PropertySheetRow result = null;
		if (psp is SPEditorPartBoolProperty)
		{
			result = new BoolPropertyRow((SPEditorPartBoolProperty)psp);
		}
		else if (psp is SPEditorPartChoiceProperty)
		{
			result = new EnumPropertyRow((SPEditorPartChoiceProperty)psp);
		}
		else if (psp is SPEditorPartNumericProperty)
		{
			result = new NumericPropertyRow((SPEditorPartNumericProperty)psp);
		}
		else if (psp is SPEditorPartDateTimeProperty)
		{
			result = new DateTimePropertyRow((SPEditorPartDateTimeProperty)psp);
		}
		else if (psp is SPEditorPartCharProperty)
		{
			result = new CharPropertyRow((SPEditorPartCharProperty)psp);
		}
		else if (psp is SPEditorPartStringProperty)
		{
			result = new StringPropertyRow((SPEditorPartStringProperty)psp);
		}
		return result;
	}

	private void SetEnabled(bool val)
	{
		base.Enabled = val;
		if (Editor != null)
		{
			Editor.Enabled = base.Enabled;
		}
	}

	protected PropertySheetRow(SPEditorPartProperty psp)
	{
		Property = psp;
		LabelText = null;
		TooltipText = null;
		SetEnabled(val: false);
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		EnsureChildControls();
	}

	protected sealed override void CreateChildControls()
	{
		containerCell = new TableCell();
		HtmlGenericControl htmlGenericControl = null;
		HtmlGenericControl htmlGenericControl2 = null;
		HtmlGenericControl htmlGenericControl3 = new HtmlGenericControl("div");
		htmlGenericControl3.Attributes["class"] = "UserSectionHead";
		bool flag = HasBuilder && (Utility.BrowserIsIE50OrAbove(Context.Request.Browser) || Utility.BrowserIsFF20OrAbove(Context.Request.Browser) || Utility.BrowserIsChrome17OrAbove(Context.Request.Browser));
		PropertySheetRowStateHiddenField propertySheetRowStateHiddenField = new PropertySheetRowStateHiddenField(this);
		propertySheetRowStateHiddenField.ID = Property.Name + "_ROWSTATE";
		containerCell.Controls.Add(propertySheetRowStateHiddenField);
		Editor = CreateEditor();
		Editor.ID = Property.Name + "_EDITOR";
		if (isUrlLink)
		{
			Editor.Style["direction"] = "ltr";
		}
		Editor.Enabled = Enabled;
		labelTag = new LabelTagControl(Editor, LabelText);
		labelTag.Title = ((_labelTagTitle != null) ? _labelTagTitle : Property.Description);
		if (labelOnRight)
		{
			htmlGenericControl3.Controls.Add(Editor);
			htmlGenericControl3.Controls.Add(new LiteralControl("&#160;&#160;"));
			htmlGenericControl2 = htmlGenericControl3;
			errorDivContainer = htmlGenericControl3;
		}
		else
		{
			htmlGenericControl = new HtmlGenericControl("div");
			HtmlGenericControl htmlGenericControl4 = new HtmlGenericControl("div");
			HtmlGenericControl htmlGenericControl5;
			if (Utility.PlatformIsMac(Context.Request.Browser))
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
			htmlGenericControl5.Controls.Add(Editor);
			htmlGenericControl2 = htmlGenericControl5;
			errorDivContainer = htmlGenericControl4;
		}
		htmlGenericControl3.Controls.Add(labelTag);
		if (flag)
		{
			builder = new BuilderButton(BuilderButton.DynamicBuilderButtons(Context.Request.Browser));
			builder.ID = Property.Name + "_BUILDER";
			htmlGenericControl2.Controls.Add(new LiteralControl("&#160;"));
			htmlGenericControl2.Controls.Add(builder);
		}
		else
		{
			builder = null;
		}
		containerCell.Controls.Add(htmlGenericControl3);
		if (htmlGenericControl != null)
		{
			containerCell.Controls.Add(htmlGenericControl);
		}
		Cells.Add(containerCell);
		base.ChildControlsCreated = true;
	}

	private void AddFocusHandlers()
	{
		if (builder != null)
		{
			builder.EventHandler = BuilderFunctionCall();
		}
		if (!BuilderButton.DynamicBuilderButtons(Context.Request.Browser))
		{
			return;
		}
		string value = BuilderButton.GetHidePrevBuilderFunctionCall();
		string text = "";
		if (builder != null)
		{
			text = text + "MSOTlPn_prevBuilder=" + builder.ClientID + ";";
			value = BuilderButton.GetBuilderVisibilityFunctionCall(builder.ClientID);
		}
		else if (Editor.Attributes["onclick"] == null)
		{
			Editor.Attributes["onclick"] = value;
		}
		if (Utility.BrowserIsIE60OrAbove(Context.Request.Browser))
		{
			Editor.Attributes["onfocusin"] = value;
			if (text.Length > 0)
			{
				Editor.Attributes["ondeactivate"] = text;
			}
		}
		else
		{
			Editor.Attributes["onfocus"] = value;
		}
	}

	protected internal virtual void SetBuilderData(System.Web.UI.WebControls.WebParts.WebPart targetPart, ExtendedPropertyInfo propInfo)
	{
		if (targetPart != null && propInfo != null)
		{
			BuilderUrl = PropertySheetProperty.GetBuilderUrl(targetPart, propInfo);
			if (BuilderUrl.Length != 0 && BuilderUrl != "MSO_NoBuilder")
			{
				DialogFeatures = propInfo.DialogFeatures;
				BuilderArguments = propInfo.BuilderArguments;
				BuilderType = propInfo.BuilderType;
			}
		}
	}

	protected virtual string BuilderFunctionCall()
	{
		if (BuilderUrl.Length != 0 && BuilderUrl != "MSO_NoBuilder")
		{
			string builderUrl = BuilderUrl;
			return BuilderButton.GetBuilderFunctionCall(builderUrl, Editor.ClientID, DialogFeatures);
		}
		return "";
	}

	public void Commit()
	{
		if (!Enabled)
		{
			return;
		}
		Table table = (Table)Parent;
		PropertyGridTable propertyGridTable = (PropertyGridTable)table.Parent;
		errorMessage = null;
		try
		{
			SPEditorPartPropertyApplyChangesEventArgs applyEventArgs = ControlToProperty();
			Property.OnApplyChanges(applyEventArgs);
		}
		catch (Exception ex)
		{
			if (ex.InnerException is SecurityException || ex.InnerException is PolicyException)
			{
				throw ex.InnerException;
			}
			if (ex is TargetInvocationException && ex.InnerException != null)
			{
				errorMessage = ((ex.InnerException is WebPartPageUserException) ? ex.InnerException.Message : WebPartPageResource.GetString("GenericErrorText"));
			}
			else
			{
				errorMessage = ((ex is WebPartPageUserException) ? ex.Message : WebPartPageResource.GetString("GenericErrorText"));
			}
			propertyGridTable.EnsureExpanded();
			throw;
		}
	}

	internal void UpdateUI(ref bool succeeded)
	{
		if (!CheckedPropertyToControl())
		{
			succeeded = false;
		}
	}

	protected override void Render(HtmlTextWriter output)
	{
		AddFocusHandlers();
		if (errorDivContainer != null && !string.IsNullOrEmpty(errorMessage))
		{
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
			htmlGenericControl.Attributes["class"] = "ms-ToolPaneError";
			htmlGenericControl.ID = Property.Name + "_ERROR";
			htmlGenericControl.Controls.Add(new LiteralControl(string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(WebPartPageResource.GetString("PropertyErrorRow")), new object[2]
			{
				SPHttpUtility.HtmlEncode(LabelText),
				SPHttpUtility.HtmlEncode(errorMessage)
			})));
			errorDivContainer.Controls.Add(htmlGenericControl);
		}
		if (containerCell != null && ShowDivider)
		{
			containerCell.Controls.Add(new LiteralControl(SPHttpUtility.NoEncode("<div style='width:100%' class='UserDottedLine'></div>")));
		}
		base.Render(output);
	}

	protected TextBox CreateTextBoxEditor()
	{
		TextBox textBox = new TextBox();
		textBox.CssClass = "UserInput";
		textBox.Width = 176;
		textBox.Width = Unit.Pixel(Utility.IsToolPaneMaximized(Page) ? (176 + Utility.ChangeInToolPaneWidthWhenMaximized) : 176);
		textBox.Attributes.Add(Utility.ToolpaneWidenAttribute, "true");
		return textBox;
	}

	protected abstract WebControl CreateEditor();

	protected abstract SPEditorPartPropertyApplyChangesEventArgs ControlToProperty();

	private bool CheckedPropertyToControl()
	{
		try
		{
			if (Editor != null)
			{
				SPEditorPartPropertySyncChangesEventArgs e = Property.CreateSPEditorPartPropertySyncChangesEventArgs();
				Property.OnSyncChanges(e);
				PropertyToControl(e);
				Enabled = e.Enabled;
			}
		}
		catch (Exception innerException)
		{
			Enabled = false;
			while (innerException.InnerException != null)
			{
				innerException = innerException.InnerException;
				if (innerException is WebPartPageUserException)
				{
					break;
				}
			}
			errorMessage = ((innerException is WebPartPageUserException) ? innerException.Message : WebPartPageResource.GetString("GenericPropertyError"));
			return false;
		}
		return true;
	}

	protected abstract void PropertyToControl(SPEditorPartPropertySyncChangesEventArgs SPEditorPartPropertySyncChangesEventArgs);
}
