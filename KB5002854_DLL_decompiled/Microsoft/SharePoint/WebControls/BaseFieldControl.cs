using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class BaseFieldControl : FieldMetadata, IValidator
{
	private readonly Regex NoDataRegex = new Regex("^((<((div)|(span))[^>]*>)|(</((div)|(span))>))*$");

	private bool m_fIsValid = true;

	private string m_errorMessage;

	private string m_inputFieldLabel;

	private bool m_disableInputFieldLabel;

	private string m_strCachedFieldValue;

	private bool m_bIsFieldValueCached;

	private bool m_bCanCache = true;

	private string m_displayTemplateName;

	private ITemplate m_displayTemplate;

	private string m_cssClass = "ms-input";

	private short m_tabIndex;

	private bool m_hasPrecomputedHtml;

	private string m_precomputedHtmlStr;

	public virtual object Value
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool IsValid
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_fIsValid;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_fIsValid = value;
		}
	}

	public string ErrorMessage
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_errorMessage;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_errorMessage = value;
		}
	}

	public virtual string InputFieldLabel
	{
		get
		{
			return m_inputFieldLabel;
		}
		set
		{
			m_inputFieldLabel = value;
		}
	}

	public bool DisableInputFieldLabel
	{
		get
		{
			return m_disableInputFieldLabel;
		}
		set
		{
			m_disableInputFieldLabel = value;
		}
	}

	internal string FieldTitle
	{
		get
		{
			if (Field.Required && Web != null)
			{
				return Field.Title + " " + SPUtility.GetLocalizedString("$Resources:core,RequiredField;", "core", Web.Language);
			}
			return Field.Title;
		}
	}

	protected virtual bool AllowFirstFocus => true;

	protected bool IsFieldValueCached => m_bIsFieldValueCached;

	public virtual bool IsInDesignTimeMode
	{
		get
		{
			if (SPContext.Current != null)
			{
				return SPContext.Current.IsDesignTime;
			}
			return false;
		}
	}

	protected bool IsInInlineEditMode => IsInlineEditMode(this);

	protected bool CanCacheRenderedFieldValue
	{
		get
		{
			return m_bCanCache;
		}
		set
		{
			m_bCanCache = value;
		}
	}

	public virtual object ItemFieldValue
	{
		get
		{
			if (Field == null)
			{
				return null;
			}
			if (base.ControlMode == SPControlMode.New)
			{
				return Field.DefaultValueTyped;
			}
			if (base.ItemContext.ListItemVersion != null)
			{
				try
				{
					return base.ItemContext.ListItemVersion[Field.InternalName];
				}
				catch (ArgumentException)
				{
					return null;
				}
			}
			if (base.Item != null)
			{
				try
				{
					if (base.Item is SPListItem sPListItem && base.ItemId == 0 && !sPListItem.HasExternalDataSource)
					{
						return Field.PreviewValueTyped;
					}
					object obj = base.Item[Field.InternalName];
					if (base.ItemContext != null && base.ItemContext.FormContext != null && base.ItemContext.FormContext.UploadMode)
					{
						if (obj == null)
						{
							return Field.DefaultValueTyped;
						}
						if (Field is SPFieldLookup { AllowMultipleValues: not false })
						{
							if (!Field.HasValue(obj))
							{
								object defaultValueTyped = Field.DefaultValueTyped;
								if (defaultValueTyped != null)
								{
									obj = defaultValueTyped;
								}
							}
							return obj;
						}
					}
					return obj;
				}
				catch (ArgumentException)
				{
					return null;
				}
			}
			return null;
		}
		set
		{
			base.Item[Field.InternalName] = value;
		}
	}

	public virtual object ListItemFieldValue
	{
		get
		{
			return ItemFieldValue;
		}
		set
		{
			ItemFieldValue = value;
		}
	}

	public virtual string DisplayTemplateName
	{
		get
		{
			return m_displayTemplateName;
		}
		set
		{
			m_displayTemplateName = value;
		}
	}

	[TemplateContainer(typeof(FormComponent))]
	public ITemplate DisplayTemplate
	{
		get
		{
			if (m_displayTemplate == null && DisplayTemplateName != null)
			{
				m_displayTemplate = SPControlTemplateManager.GetTemplateByName(DisplayTemplateName);
			}
			return m_displayTemplate;
		}
		set
		{
			m_displayTemplate = value;
		}
	}

	public virtual string CssClass
	{
		get
		{
			return m_cssClass;
		}
		set
		{
			m_cssClass = value;
		}
	}

	public virtual short TabIndex
	{
		get
		{
			return m_tabIndex;
		}
		set
		{
			m_tabIndex = value;
		}
	}

	internal virtual bool CanPrecomputeHtml => true;

	internal bool HasPrecomputedHtml => m_hasPrecomputedHtml;

	internal virtual bool WpcmEnabled => false;

	public override bool ComponentRequiresPostback => true;

	protected virtual SPControlMode PreviousControlMode
	{
		get
		{
			if (ViewState["PreviousControlMode"] == null)
			{
				return SPControlMode.Invalid;
			}
			return (SPControlMode)ViewState["PreviousControlMode"];
		}
	}

	protected virtual bool HasPostBackEditData
	{
		get
		{
			if (SPControlMode.New != PreviousControlMode)
			{
				return SPControlMode.Edit == PreviousControlMode;
			}
			return true;
		}
	}

	public override bool Visible
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (IsFieldValueCached || Field != null)
			{
				return base.BaseVisible;
			}
			return false;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			base.Visible = value;
		}
	}

	internal HttpContext InternalContext => Context;

	internal static bool IsInlineEditMode(Control ctrl)
	{
		while (ctrl != null && !(ctrl is HtmlForm))
		{
			if (ctrl is XsltListViewWebPart xsltListViewWebPart)
			{
				return xsltListViewWebPart.AutoMode;
			}
			ctrl = ctrl.Parent;
		}
		return false;
	}

	internal void EnsureChildControlsInternal()
	{
		EnsureChildControls();
	}

	protected virtual void RegisterFieldControl()
	{
		base.FieldControlCollection.Add(this);
		Page.Validators.Add(this);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (base.ControlMode == SPControlMode.Display && SPContext.Current.FieldControlCacheGetCallback != null)
		{
			m_bIsFieldValueCached = SPContext.Current.FieldControlCacheGetCallback(UniqueID, out m_strCachedFieldValue);
		}
		if (!base.InDesign && ((base.ControlMode == SPControlMode.New && base.List != null && !base.List.DoesUserHavePermissions(SPBasePermissions.AddListItems, checkFolder: true)) || (base.ControlMode == SPControlMode.Edit && ListItem != null && base.ItemId != 0 && !ListItem.DoesUserHavePermissions(SPBasePermissions.EditListItems))))
		{
			SPUtility.HandleAccessDenied(new UnauthorizedAccessException());
		}
		RegisterFieldControl();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		base.OnLoad(e);
		if (base.ControlMode != SPControlMode.Display && Visible)
		{
			if (HasPostBackEditData)
			{
				try
				{
					UpdateFieldValueInItem();
				}
				catch (UnauthorizedAccessException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(959473783u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "BaseFieldControl: Exception thrown while rendering field for field '{0}': of field type {1}. \n{2}\n{3}", Field.Title, Field.FieldTypeDefinition.TypeDisplayName, ex2.Message, ex2.ToString());
					string strMessage = SPResource.GetString("GetFieldValueFromFieldControlFail", Field.Title, Field.FieldTypeDefinition.TypeDisplayName, ex2.Message);
					throw new SPException(strMessage);
				}
			}
			else if (ItemFieldValue != null)
			{
				try
				{
					if (!(this is FormField))
					{
						Value = ItemFieldValue;
					}
				}
				catch (UnauthorizedAccessException)
				{
					throw;
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(959473784u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "BaseFieldControl: Exception thrown while rendering field for field '{0}': of field type {1}. \n{2}\n{3}", Field.Title, Field.FieldTypeDefinition.TypeDisplayName, ex4.Message, ex4.ToString());
					string strMessage2 = SPResource.GetString("SetFieldValueOnFieldControlFail", Field.Title, Field.FieldTypeDefinition.TypeDisplayName, ex4.Message);
					throw new SPException(strMessage2);
				}
			}
		}
		ViewState["PreviousControlMode"] = base.ControlMode;
		if (base.ControlMode != SPControlMode.Edit || ListItem == null)
		{
			return;
		}
		string text = "_ListSchemaVersion_" + base.List.ID.ToString("B");
		string text2 = base.List.Version.ToString(CultureInfo.InvariantCulture);
		if (!Page.IsPostBack)
		{
			SPPageContentManager.RegisterHiddenField(Page, text, text2);
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(Page.Request, text, SPRequestParameterSource.Form);
		if (string.IsNullOrEmpty(value))
		{
			SPPageContentManager.RegisterHiddenField(Page, text, text2);
		}
		else if (value != text2)
		{
			throw new SPException(SPResource.GetString("ListSchemaChangedDuringOperation"));
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		SPFormContext formContext = base.ItemContext.FormContext;
		if (base.ControlMode == SPControlMode.Display || !Visible)
		{
			return;
		}
		if (!Page.IsPostBack && !formContext.DisableInitialFocus)
		{
			if (AllowFirstFocus && !formContext.IsFocusSet)
			{
				Focus();
				formContext.IsFocusSet = true;
			}
			return;
		}
		SPField field = Field;
		string internalName = field.InternalName;
		ICollection<SPListDataValidationException.SPFailure> fieldValidationFailures = formContext.FieldValidationFailures;
		if (fieldValidationFailures != null)
		{
			foreach (SPListDataValidationException.SPFailure item in fieldValidationFailures)
			{
				if (string.CompareOrdinal(internalName, item.Name) == 0)
				{
					ErrorMessage = item.Message;
					IsValid = false;
					break;
				}
			}
		}
		IList<Guid> uniqueFieldsWithDuplicateValues = formContext.UniqueFieldsWithDuplicateValues;
		if (uniqueFieldsWithDuplicateValues != null && uniqueFieldsWithDuplicateValues.Count > 0)
		{
			foreach (Guid item2 in uniqueFieldsWithDuplicateValues)
			{
				if (item2 == field.Id)
				{
					ErrorMessage = SPResource.GetString("HasDuplicatesFormErrorMessage");
					IsValid = false;
				}
			}
		}
		if (!IsValid && !base.InDesign)
		{
			Focus();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override void Focus()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		if (base.ControlMode == SPControlMode.Display && DisplayTemplate != null)
		{
			base.Template = DisplayTemplate;
		}
		if (base.ControlMode != SPControlMode.Display || DisplayTemplate != null)
		{
			base.CreateChildControls();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		try
		{
			bool flag = false;
			bool flag2 = IsEditMode && EnableInputFieldLabels;
			bool flag3 = SPContext.Current != null && SPContext.Current.IsDesignTime;
			if (!DisableInputFieldLabel && (flag2 || flag3))
			{
				flag = true;
				output.Write("<div align=\"" + SPResource.GetString("AlignLeft") + "\" class=\"ms-formfieldcontainer\">");
				output.Write("<div class=\"ms-formfieldlabelcontainer\" nowrap=\"nowrap\"><span class=\"ms-formfieldlabel\" nowrap=\"nowrap\">");
				string text = InputFieldLabel;
				if (string.IsNullOrEmpty(text) && Field != null)
				{
					text = Field.Title;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = base.FieldName;
				}
				if (string.IsNullOrEmpty(text))
				{
					text = SPResource.GetString("MissingFieldName");
				}
				HttpUtility.HtmlEncode(text, output);
				output.Write("</span></div>");
				output.Write("<div class=\"ms-formfieldvaluecontainer\">");
			}
			if (m_hasPrecomputedHtml)
			{
				output.Write(m_precomputedHtmlStr);
			}
			else if (base.ControlMode == SPControlMode.Display)
			{
				if (IsFieldValueCached)
				{
					output.Write(m_strCachedFieldValue);
				}
				else
				{
					HtmlTextWriter output2 = output;
					StringBuilder stringBuilder = new StringBuilder();
					bool flag4 = false;
					if (SPContext.Current.FieldControlCacheSetCallback != null)
					{
						flag4 = true;
						TextWriter writer = new StringWriter(stringBuilder, CultureInfo.InvariantCulture);
						output2 = new HtmlTextWriter(writer);
					}
					RenderFieldForDisplay(output2);
					if (flag4)
					{
						string text2 = stringBuilder.ToString();
						if (m_bCanCache)
						{
							SPContext.Current.FieldControlCacheSetCallback(UniqueID, text2);
						}
						output.Write(text2);
					}
				}
			}
			else
			{
				if (Field == null)
				{
					return;
				}
				output.AddAttribute(HtmlTextWriterAttribute.Dir, SPHttpUtility.HtmlEncode(Field.Direction));
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				RenderFieldForInput(output);
				output.RenderEndTag();
			}
			if (flag)
			{
				output.Write("</div>");
				output.Write("</div>");
			}
		}
		catch (UnauthorizedAccessException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(959473785u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "BaseFieldControl: Exception thrown while rendering field for field '{0}': of field type {1}. \n{2}\n{3}", Field.Title, Field.FieldTypeDefinition.TypeDisplayName, ex2.Message, ex2.ToString());
			string valueToEncode = SPResource.GetString("RenderFieldControlFail", Field.Title, Field.FieldTypeDefinition.TypeDisplayName, ex2.Message);
			output.Write("<span class=\"ms-formvalidation\">");
			output.Write(SPHttpUtility.HtmlEncode(valueToEncode));
			output.Write("</span>");
		}
	}

	protected virtual void RenderFieldForDisplay(HtmlTextWriter output)
	{
		if (Field == null)
		{
			return;
		}
		if (DisplayTemplate != null)
		{
			base.Render(output);
			return;
		}
		if (base.List == null)
		{
			output.Write(Field.GetFieldValueAsHtml(ItemFieldValue));
			return;
		}
		if (base.ItemId == 0)
		{
			SPField field = Field;
			object value = null;
			if (base.List.HasExternalDataSource)
			{
				if (base.Item is SPListItem { BdcEntityInstanceInitializationFailed: var bdcEntityInstanceInitializationFailed } sPListItem)
				{
					if (bdcEntityInstanceInitializationFailed.HasValue && sPListItem.BdcEntityInstanceInitializationFailed.Value)
					{
						throw new SPException(SPResource.GetString("ExternalItemFetchFailed"));
					}
					value = SPExternalList.GetFieldValueForListItem(sPListItem, field, fUTCToLocal: false);
				}
			}
			else
			{
				value = field.PreviewValueTyped;
			}
			string fieldValueAsHtml = field.GetFieldValueAsHtml(value);
			output.Write(fieldValueAsHtml);
			return;
		}
		string bstrUrl = base.PageUri.ToString();
		string text = null;
		string text2 = null;
		string bstrVarValue = (string.IsNullOrEmpty(base.RecurrenceID) ? Convert.ToString(base.ItemId, CultureInfo.InvariantCulture) : base.RecurrenceID);
		int itemVersion = base.ItemContext.ItemVersion;
		if (itemVersion > 0)
		{
			Web.Request.SetVar(bstrUrl, "VersionNo", Convert.ToString(itemVersion, CultureInfo.InvariantCulture));
		}
		else
		{
			_ = (SPListItem)base.Item;
		}
		SPStringCallback sPStringCallback = new SPStringCallback();
		if (SPContext.Current != null && SPContext.Current.IsDesignTime && SPContext.Current.Item != null)
		{
			output.Write(Field.GetFieldValueAsHtml(SPContext.Current.Item[Field.InternalName]));
		}
		else
		{
			if (SPContext.RenderingFromCurrentMetainfo)
			{
				text = GetRenderResultFromPageData();
			}
			else if (base.Item is SPListItem sPListItem2 && sPListItem2.ShouldRetrieveFromPageData(Field, bIgnoreQuery: true))
			{
				text2 = GetRenderResultFromPageData();
				if (sPListItem2.ShouldRetrieveFromPageData(Field, bIgnoreQuery: false))
				{
					text = text2;
				}
			}
			if (text != null)
			{
				output.Write(text);
			}
			else
			{
				try
				{
					if (SPContext.RenderingFromCurrentMetainfo)
					{
						SPContext.RenderingFromCurrentMetainfo = false;
						SPListItem sPListItem3 = base.Item as SPListItem;
						SPListItemCollection listItems = sPListItem3.ListItems;
						if (listItems != null)
						{
							listItems.InvalidateFieldMap();
							listItems.SetOnlyListItemsStateAsDirty();
							if (listItems.Count == 0)
							{
								ULS.SendTraceTag(1651799859u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Delayed field fetch failed: field [{0}] caused extra roundtrip due to unhandled field type [{1}].\r\n{2}", Field.InternalName, Field.Type.ToString(), SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium));
							}
						}
					}
					Web.Request.RenderColumn(bstrUrl, base.List.InternalName, Field.InternalName, DisplaySize, bRenderAsHtml: true, "ID", bstrVarValue, "FreeForm", "TRUE", "DisplayMode", "Display", (ISPDataCallback)(object)sPStringCallback);
				}
				catch
				{
					if (!(base.Item is SPListItem { IsItemFromContext: not false }))
					{
						throw;
					}
				}
				string text3 = null;
				text3 = ((string.IsNullOrEmpty(text2) || !string.IsNullOrEmpty(sPStringCallback.StringResult)) ? sPStringCallback.StringResult : text2);
				if (Field.InternalName == "RequestedForDisplayNameDisp" || Field.InternalName == "RequestedByDisplayNameDisp")
				{
					output.Write(SPHttpUtility.HtmlEncode(text3));
				}
				else
				{
					output.Write(text3);
				}
				if (NoDataRegex.IsMatch(sPStringCallback.StringResult))
				{
					output.Write("&#160;");
				}
			}
		}
		if (itemVersion > 0)
		{
			Web.Request.SetVar(bstrUrl, "VersionNo", null);
		}
	}

	private string GetRenderResultFromPageData()
	{
		string result = null;
		if (SPContext.Current.GetValueFromPageData(Field.InternalName, out var objValue))
		{
			switch (Field.GetTypeOrBaseTypeIfTypeIsInvalid())
			{
			case SPFieldType.Boolean:
				result = RenderBooleanFieldForDisplay(objValue as string);
				break;
			case SPFieldType.Note:
				result = RenderNoteFieldForDisplay(objValue as string);
				break;
			case SPFieldType.DateTime:
				result = RenderDateTimeFieldForDisplay(objValue as string);
				break;
			case SPFieldType.Integer:
			case SPFieldType.Text:
			case SPFieldType.Choice:
			case SPFieldType.Number:
			case SPFieldType.Geolocation:
				result = Field.GetFieldValueAsHtml(objValue);
				break;
			default:
				ULS.SendTraceTag(1651799857u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Verbose, "Performance degradation: field [{0}] caused extra roundtrip due to unhandled field type [{1}].\r\n", Field.InternalName, Field.Type.ToString());
				break;
			}
		}
		return result;
	}

	protected virtual void RenderFieldForInput(HtmlTextWriter output)
	{
		base.Render(output);
		RenderValidationMessage(output);
	}

	protected virtual void RenderValidationMessage(HtmlTextWriter output)
	{
		if (!IsValid)
		{
			if (string.IsNullOrEmpty(ErrorMessage))
			{
				ErrorMessage = SPResource.GetString("InvalidFieldValue");
			}
			output.Write("<span role=\"alert\" class=\"ms-formvalidation\">");
			SPHttpUtility.HtmlEncode(ErrorMessage, output);
			output.Write("</span><br/>");
		}
	}

	internal void PrecomputeHtml(bool display)
	{
		if (!CanPrecomputeHtml)
		{
			throw new InvalidOperationException(SPResource.GetString("PrecomputeFieldNotSupported", Field.Title));
		}
		StringBuilder stringBuilder = new StringBuilder();
		HtmlTextWriter htmlTextWriter = new HtmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		try
		{
			if (display)
			{
				RenderFieldForDisplay(htmlTextWriter);
			}
			else
			{
				RenderFieldForInput(htmlTextWriter);
			}
		}
		catch (UnauthorizedAccessException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(897149752u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Verbose, "BaseFieldControl: Exception thrown while rendering field for field '{0}': of field type {1}. \n{2}\n{3}", Field.Title, Field.FieldTypeDefinition.TypeDisplayName, ex2.Message, ex2.ToString());
			string valueToEncode = SPResource.GetString("RenderFieldControlFail", Field.Title, Field.FieldTypeDefinition.TypeDisplayName, ex2.Message);
			htmlTextWriter.Write("<span class=\"ms-formvalidation\">");
			htmlTextWriter.Write(SPHttpUtility.HtmlEncode(valueToEncode));
			htmlTextWriter.Write("</span>");
		}
		m_hasPrecomputedHtml = true;
		m_precomputedHtmlStr = stringBuilder.ToString();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Validate()
	{
	}

	public virtual void UpdateFieldValueInItem()
	{
		if (!Visible)
		{
			return;
		}
		try
		{
			object value = Value;
			if (Parent is FormField)
			{
				object itemFieldValue = ItemFieldValue;
				if ((itemFieldValue == null && value != null) || (itemFieldValue != null && value == null) || (itemFieldValue != null && !string.Equals(itemFieldValue.ToString(), value.ToString())) || base.ControlMode != SPControlMode.Edit)
				{
					((FormField)Parent).OnValueChanged(EventArgs.Empty);
				}
			}
			ItemFieldValue = value;
		}
		catch (SPFieldValidationException ex)
		{
			IsValid = false;
			ErrorMessage = ex.Message;
		}
	}

	private string RenderBooleanFieldForDisplay(string strBoolean)
	{
		return SPFieldBoolean.GetFieldValueAsHtml(!(strBoolean == "0"));
	}

	private string RenderNoteFieldForDisplay(string strValue)
	{
		if (Field is SPFieldMultiLineText { RichText: not false })
		{
			return strValue;
		}
		return SPHttpUtility.HtmlEncodeAllowSimpleTextFormatting(strValue);
	}

	private string RenderDateTimeFieldForDisplay(string strTime)
	{
		try
		{
			if (string.IsNullOrEmpty(strTime))
			{
				return string.Empty;
			}
			if (Field is SPFieldDateTime && ((SPFieldDateTime)Field).CalendarType != SPCalendarType.None)
			{
				return null;
			}
			strTime = strTime.TrimEnd('Z');
			DateTime date = DateTime.Parse(strTime, DateTimeFormatInfo.InvariantInfo);
			date = Web.RegionalSettings.TimeZone.LocalTimeToUTC(date);
			return Field.GetFieldValueAsHtml(date);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1685075811u, ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium, "Performance degradation: DateTime field [{0}] caused extra roundtrip due to parse failure: {1}.\r\n{2}", Field.InternalName, ex.Message, SPUtility.StackTraceString(ULSCat.msoulscat_WSS_Performance, ULSTraceLevel.Medium));
		}
		return null;
	}
}
