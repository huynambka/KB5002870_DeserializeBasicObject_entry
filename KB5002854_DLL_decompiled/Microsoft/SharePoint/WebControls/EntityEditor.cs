using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class EntityEditor : WebControl, IValidator, INamingContainer, ICallbackEventHandler, IPostBackDataHandler
{
	internal const string SkipCallbackScriptRegistration = "EntityEditor_SkipCallbackScriptRegistration";

	private const string m_DownLevelId = "downlevelTextBox";

	private const string m_ErrorLabelId = "errorLabel";

	private const string m_UpLevelId = "upLevelDiv";

	private const string m_HiddenId = "hiddenSpanData";

	private const string HiddenEntityKeyId = "HiddenEntityKey";

	private const string HiddenEntityDisplayTextId = "HiddenEntityDisplayText";

	private const string OuterTableId = "OuterTable";

	protected const string CheckNamesId = "checkNames";

	protected const string BrowseButtonId = "browse";

	private const string IsIE5PlusId = "_PICKER_IS_IE5_PLUS_";

	private const string m_UpStyle = "word-wrap: break-word;overflow-x: hidden;";

	private const string m_UpStyleOld = "word-wrap: break-word;overflow-x: hidden; background-color: window; color: windowtext;";

	private const string m_MultiSelectStyle = "overflow-y: auto;";

	protected const string innerCellId = "containerCell";

	private const string strTabIndex = "__TABINDEX__";

	private const string strIsChanged = "ISCHANGED";

	private const string strMaximumHeight = "MAXHEIGHT";

	private const string strRows = "ROWS";

	private const string strMultiSelect = "MULTISELECT";

	private const string strCustomProperty = "CUSTOMPROPERTY";

	private const string strTitle = "TITLE";

	private const string strEntitySeparator = "ENTITYSEPARATOR";

	private const string strAllowTypeIn = "ALLOWTYPEIN";

	private const string strAfterCallbackClientScript = "AFTERCALLBACKCLIENTSCRIPT";

	private const string strDoEncodeErrorMessage = "DOENCODEERRORMESSAGE";

	private const bool defaultDoEncodeErrorMessage = true;

	private const string strCannotBeBlankErrorMessage = "CANNOTBEBLANKERRORMESSAGE";

	private const string strIsValid = "ISVALID";

	private string inputArgument;

	protected Table TableLayout;

	protected Label ErrorLabel;

	protected PlaceHolder ErrorPlaceHolder;

	private bool showDataValidationErrorBorder;

	private bool preferContentEditableDiv;

	private string m_strErrorMessage = string.Empty;

	private bool m_Validated;

	private Hashtable m_entityHash = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

	private ArrayList m_listOrder = new ArrayList();

	private Hashtable m_entityHashTemp = new Hashtable(StringComparer.CurrentCultureIgnoreCase);

	private ArrayList m_listOrderTemp = new ArrayList();

	private ArrayList m_listRevalidation = new ArrayList();

	private string onValueChangedClientScript = string.Empty;

	private TextBox m_DownLevelTextBox;

	private HtmlGenericControl m_UpLevelDiv;

	protected HtmlInputHidden HiddenSpanData;

	private HtmlInputHidden HiddenOriginalEntities;

	private HtmlInputHidden HiddenEntityKey;

	private HtmlInputHidden HiddenEntityDisplayText;

	private PickerDialog DialogControl;

	protected short InternalTabIndex;

	private bool autoPostBack;

	private static char[] ms_EntitySeparatorCharArray = new char[8] { ';', '；', '﹔', '︔', '⍮', '⁏', '፤', '؛' };

	protected TextBox DownLevelTextBox
	{
		get
		{
			return m_DownLevelTextBox;
		}
		set
		{
			m_DownLevelTextBox = value;
		}
	}

	protected HtmlGenericControl UpLevelDiv
	{
		get
		{
			return m_UpLevelDiv;
		}
		set
		{
			m_UpLevelDiv = value;
		}
	}

	public string OnValueChangedClientScript
	{
		get
		{
			return onValueChangedClientScript;
		}
		set
		{
			onValueChangedClientScript = value;
		}
	}

	public PickerDialog PickerDialog
	{
		get
		{
			return DialogControl;
		}
		set
		{
			DialogControl = value;
		}
	}

	protected bool Validated => m_Validated;

	public override short TabIndex
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return -1;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			InternalTabIndex = value;
		}
	}

	public bool IsChanged
	{
		get
		{
			if (ViewState["ISCHANGED"] == null)
			{
				return false;
			}
			return (bool)ViewState["ISCHANGED"];
		}
		set
		{
			ViewState["ISCHANGED"] = value;
		}
	}

	public bool AllowEmpty
	{
		get
		{
			object obj = ViewState["AllowEmpty"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["AllowEmpty"] = value;
		}
	}

	public bool ValidatorEnabled
	{
		get
		{
			if (ViewState["ValidatorEnabled"] == null)
			{
				ViewState["ValidatorEnabled"] = false;
				return false;
			}
			return (bool)ViewState["ValidatorEnabled"];
		}
		set
		{
			ViewState["ValidatorEnabled"] = value;
		}
	}

	public bool AutoPostBack
	{
		get
		{
			return autoPostBack;
		}
		set
		{
			autoPostBack = value;
		}
	}

	public int MaximumHeight
	{
		get
		{
			int num = ((ViewState["MAXHEIGHT"] != null) ? ((int)ViewState["MAXHEIGHT"]) : 3);
			if (num < Rows)
			{
				return Rows;
			}
			return num;
		}
		set
		{
			ViewState["MAXHEIGHT"] = value;
		}
	}

	protected virtual int DefaultRows => 1;

	public int Rows
	{
		get
		{
			object obj = ViewState["ROWS"];
			if (obj == null)
			{
				return DefaultRows;
			}
			return (int)obj;
		}
		set
		{
			ViewState["ROWS"] = value;
		}
	}

	public bool MultiSelect
	{
		get
		{
			if (ViewState["MULTISELECT"] == null)
			{
				return true;
			}
			return (bool)ViewState["MULTISELECT"];
		}
		set
		{
			ViewState["MULTISELECT"] = value;
		}
	}

	public bool ShowEntityDisplayTextInTextBox
	{
		get
		{
			if (MultiSelect)
			{
				return false;
			}
			object obj = ViewState["ShowEntityDisplayTextInTextBox"];
			if (obj == null)
			{
				return false;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["ShowEntityDisplayTextInTextBox"] = value;
		}
	}

	protected virtual int DefaultMaximumEntities => -1;

	public int MaximumEntities
	{
		get
		{
			object obj = ViewState["MaximumEntities"];
			if (obj == null)
			{
				return DefaultMaximumEntities;
			}
			return (int)obj;
		}
		set
		{
			ViewState["MaximumEntities"] = value;
		}
	}

	public string CustomProperty
	{
		get
		{
			if (ViewState["CUSTOMPROPERTY"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["CUSTOMPROPERTY"];
		}
		set
		{
			ViewState["CUSTOMPROPERTY"] = value;
		}
	}

	public string Title
	{
		get
		{
			if (ViewState["TITLE"] == null)
			{
				return SPResource.GetString("PickerDefaultTitle");
			}
			return (string)ViewState["TITLE"];
		}
		set
		{
			ViewState["TITLE"] = value;
		}
	}

	public bool ShowDataValidationErrorBorder
	{
		get
		{
			return showDataValidationErrorBorder;
		}
		set
		{
			showDataValidationErrorBorder = value;
		}
	}

	public virtual bool PreferContentEditableDiv
	{
		get
		{
			return preferContentEditableDiv;
		}
		set
		{
			preferContentEditableDiv = value;
		}
	}

	[Obsolete("Use EntitySeparators instead.")]
	public char EntitySeparator
	{
		get
		{
			char[] entitySeparators = EntitySeparators;
			return entitySeparators[0];
		}
		set
		{
			EntitySeparators = new char[1] { value };
		}
	}

	public char[] EntitySeparators
	{
		get
		{
			if (ViewState["ENTITYSEPARATOR"] is char[] result)
			{
				return result;
			}
			return GetStandardEntitySeparatorCharArray();
		}
		set
		{
			if (value == null || value.Length == 0)
			{
				throw new ArgumentNullException("value");
			}
			ViewState["ENTITYSEPARATOR"] = value;
		}
	}

	public bool AllowTypeIn
	{
		get
		{
			if (ViewState["ALLOWTYPEIN"] == null)
			{
				return true;
			}
			return (bool)ViewState["ALLOWTYPEIN"];
		}
		set
		{
			ViewState["ALLOWTYPEIN"] = value;
		}
	}

	public string AfterCallbackClientScript
	{
		get
		{
			if (ViewState["AFTERCALLBACKCLIENTSCRIPT"] == null)
			{
				return string.Empty;
			}
			return (string)ViewState["AFTERCALLBACKCLIENTSCRIPT"];
		}
		set
		{
			ViewState["AFTERCALLBACKCLIENTSCRIPT"] = value;
		}
	}

	public ArrayList Entities => m_listOrder;

	public ArrayList ResolvedEntities
	{
		get
		{
			if (Entities.Count == 0 && m_listOrderTemp.Count != 0)
			{
				Validate();
			}
			ArrayList arrayList = new ArrayList();
			foreach (PickerEntity entity in Entities)
			{
				if (entity.IsResolved)
				{
					arrayList.Add(entity);
				}
			}
			return arrayList;
		}
	}

	public bool DoEncodeErrorMessage
	{
		get
		{
			object obj = ViewState["DOENCODEERRORMESSAGE"];
			if (obj == null)
			{
				return true;
			}
			return (bool)obj;
		}
		set
		{
			ViewState["DOENCODEERRORMESSAGE"] = value;
		}
	}

	public string CannotBeBlankErrorMessage
	{
		get
		{
			object obj = ViewState["CANNOTBEBLANKERRORMESSAGE"];
			if (obj == null)
			{
				return string.Empty;
			}
			return obj.ToString();
		}
		set
		{
			ViewState["CANNOTBEBLANKERRORMESSAGE"] = value;
		}
	}

	public string ErrorMessage
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return m_strErrorMessage;
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			m_strErrorMessage = value;
		}
	}

	public bool IsValid
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (ViewState["ISVALID"] == null)
			{
				return true;
			}
			return (bool)ViewState["ISVALID"];
		}
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		set
		{
			ViewState["ISVALID"] = value;
		}
	}

	protected bool UseContentEditableControl
	{
		get
		{
			bool flag = false;
			if (Context != null && Context.Request != null && SPUtility.IsAccessibilityMode(Context.Request))
			{
				flag = true;
			}
			if (IsIE55Plus())
			{
				return !flag;
			}
			return false;
		}
	}

	public EntityEditor()
	{
		PreferContentEditableDiv = IsV4Plus();
	}

	public static char[] GetStandardEntitySeparatorCharArray()
	{
		return ms_EntitySeparatorCharArray;
	}

	public void UpdateEntities(ArrayList list)
	{
		m_listOrderTemp.Clear();
		m_entityHashTemp.Clear();
		if (list != null)
		{
			foreach (PickerEntity item in list)
			{
				if (item != null)
				{
					string value = StrEatUpNbsp(item.Key.Trim());
					if (!string.IsNullOrEmpty(value) && !m_entityHashTemp.ContainsKey(item.Key))
					{
						m_entityHashTemp.Add(item.Key, item);
						m_listOrderTemp.Add(item);
					}
				}
			}
		}
		m_Validated = false;
		Validate();
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void Validate()
	{
		if (m_Validated)
		{
			return;
		}
		IsValid = true;
		m_entityHash = m_entityHashTemp;
		m_listOrder = m_listOrderTemp;
		m_Validated = true;
		if (!Visible)
		{
			return;
		}
		if (MaximumEntities > 0 && m_listOrder.Count > MaximumEntities)
		{
			IsValid = false;
			ErrorMessage = SPResource.GetString("PickerSelectTooMany", MaximumEntities);
			return;
		}
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (PickerEntity entity in Entities)
		{
			PickerEntity pickerEntity2 = entity;
			try
			{
				using (new SPMonitoredScope("Validate a person or entity", 250u))
				{
					pickerEntity2 = ValidateEntity(entity);
					if (m_listRevalidation.Contains(entity) && !pickerEntity2.IsResolved)
					{
						PickerEntity[] array = ResolveErrorBySearch(pickerEntity2.Key);
						if (array != null)
						{
							for (int i = 0; i < array.Length; i++)
							{
								if (string.Compare(entity.Key, array[i].Key, StringComparison.OrdinalIgnoreCase) == 0)
								{
									pickerEntity2 = array[i];
									pickerEntity2.IsResolved = true;
									break;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926048823u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Error validating entity {0}: {1}.", entity.Key, ex);
			}
			if (hashtable.ContainsKey(pickerEntity2.Key))
			{
				continue;
			}
			if (!pickerEntity2.IsResolved)
			{
				IsValid = false;
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(pickerEntity2.Key);
			}
			hashtable.Add(pickerEntity2.Key, pickerEntity2);
			arrayList.Add(pickerEntity2);
		}
		if (!IsValid)
		{
			ErrorMessage = SPResource.GetString("PickerDefaultInvalid");
		}
		if (IsValid && Entities.Count == 0 && !AllowEmpty)
		{
			IsValid = false;
			ErrorMessage = SPResource.GetString("MissingRequiredField");
		}
		m_listOrder = arrayList;
		m_entityHash = hashtable;
		if (!MultiSelect && Entities.Count > 1)
		{
			IsValid = false;
			ErrorMessage = SPResource.GetString("PickerSingleSelectTooMany");
		}
	}

	public virtual PickerEntity ValidateEntity(PickerEntity needsValidation)
	{
		return needsValidation;
	}

	protected virtual PickerEntity[] ResolveErrorBySearch(string unresolvedText)
	{
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void RaisePostDataChangedEvent()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual bool LoadPostData(string postDataKey, NameValueCollection values)
	{
		EnsureChildControls();
		string text = StrEatUpNbsp(HiddenSpanData.Value);
		IsChanged = ParseSpanData(text);
		if (!string.IsNullOrEmpty(text))
		{
			foreach (PickerEntity item in m_listOrderTemp)
			{
				if (item.IsResolved)
				{
					m_listRevalidation.Add(item);
				}
				item.IsResolved = false;
			}
			Validate();
			m_listRevalidation.Clear();
			bool result = false;
			if (!string.IsNullOrEmpty(postDataKey) && postDataKey.Equals("EntityEditor_SkipCallbackScriptRegistration", StringComparison.OrdinalIgnoreCase) && values != null && !string.IsNullOrEmpty(values[postDataKey]))
			{
				string value = values[postDataKey];
				if (!bool.TryParse(value, out result))
				{
					result = false;
				}
			}
			if (!result)
			{
				RegisterEntityCallbackScript();
			}
		}
		return IsChanged;
	}

	public static string StrEatUpNbsp(string strIn)
	{
		if (!string.IsNullOrEmpty(strIn))
		{
			string text = strIn.Replace("&nbsp;", "");
			text = text.Replace("&#160;", "");
			text = text.Replace("&nbsp,", "");
			text = text.Replace("&#160,", "");
			text = text.Replace("&nbsp", "");
			return text.Replace("&#160", "");
		}
		return strIn;
	}

	private bool ParseSpanData(string spans)
	{
		XmlSerializer xmlSerializer = new XmlSerializer(typeof(DictionaryEntry[]));
		string text = string.Empty;
		m_entityHash.Clear();
		m_listOrder.Clear();
		bool result = false;
		int num = 0;
		int num2 = spans.IndexOf("<SPAN", StringComparison.InvariantCultureIgnoreCase);
		while (num2 > -1)
		{
			text = text + EntitySeparator + SPHttpUtility.HtmlDecode(spans.Substring(num, num2 - num).Trim());
			int num3 = spans.IndexOf("<DIV", num2, StringComparison.InvariantCultureIgnoreCase);
			if (num3 != -1)
			{
				string input = spans.Substring(num3);
				string attribute = GetAttribute("key", input);
				string attribute2 = GetAttribute("displaytext", input);
				string attribute3 = GetAttribute("description", input);
				bool isResolved = bool.Parse(GetAttribute("isresolved", input));
				PickerEntity pickerEntity = new PickerEntity();
				pickerEntity.Key = SPHttpUtility.HtmlDecode(attribute);
				pickerEntity.DisplayText = SPHttpUtility.HtmlDecode(attribute2);
				pickerEntity.Description = SPHttpUtility.HtmlDecode(attribute3);
				pickerEntity.IsResolved = isResolved;
				int startIndex = spans.IndexOf("</SPAN>", num2, StringComparison.InvariantCultureIgnoreCase) + 7;
				startIndex = spans.IndexOf("</SPAN>", startIndex, StringComparison.InvariantCultureIgnoreCase) + 7;
				pickerEntity.EntityData.Clear();
				int num4 = spans.IndexOf("<DIV", num3 + 4, StringComparison.InvariantCultureIgnoreCase);
				if (num4 < startIndex && num4 > -1)
				{
					string text2 = SPHttpUtility.HtmlDecode(GetAttribute("data", spans.Substring(num4)));
					if (text2.Length != 0)
					{
						XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(text2));
						xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
						DictionaryEntry[] array = (DictionaryEntry[])xmlSerializer.Deserialize(xmlTextReader);
						DictionaryEntry[] array2 = array;
						for (int i = 0; i < array2.Length; i++)
						{
							DictionaryEntry dictionaryEntry = array2[i];
							pickerEntity.EntityData[dictionaryEntry.Key] = dictionaryEntry.Value;
						}
					}
				}
				if (!m_entityHash.ContainsKey(pickerEntity.Key))
				{
					OnEntityDeserialized(pickerEntity);
					m_entityHash.Add(pickerEntity.Key, pickerEntity);
					object obj = text;
					text = string.Concat(obj, EntitySeparator, pickerEntity.Key, EntitySeparator);
				}
				num = startIndex;
				num2 = spans.IndexOf("<SPAN", startIndex, StringComparison.InvariantCultureIgnoreCase);
				continue;
			}
			ULS.SendTraceTag(1731748216u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Entity Editor: The following input to be resolved is not in the expected format: {0}", spans);
			m_entityHashTemp.Clear();
			m_listOrderTemp.Clear();
			m_Validated = false;
			return true;
		}
		text += SPHttpUtility.HtmlDecode(spans.Substring(num).Trim());
		string[] array3;
		if (PreferContentEditableDiv)
		{
			if (string.IsNullOrEmpty(HiddenSpanData.Value))
			{
				UpLevelDiv.InnerHtml = string.Empty;
			}
			array3 = text.Split(EntitySeparators, StringSplitOptions.RemoveEmptyEntries);
		}
		else if (UseContentEditableControl)
		{
			if (string.IsNullOrEmpty(HiddenSpanData.Value))
			{
				UpLevelDiv.InnerHtml = string.Empty;
			}
			array3 = text.Split(EntitySeparators, StringSplitOptions.RemoveEmptyEntries);
		}
		else
		{
			string text3 = spans;
			if (ShowEntityDisplayTextInTextBox && !string.IsNullOrEmpty(HiddenEntityDisplayText.Value) && !string.IsNullOrEmpty(HiddenEntityKey.Value))
			{
				text3 = spans.Replace(HiddenEntityDisplayText.Value, HiddenEntityKey.Value);
			}
			array3 = text3.Split(EntitySeparators, StringSplitOptions.RemoveEmptyEntries);
		}
		List<PickerEntity> list = PickerEntity.ParseEntitiesFromXml(HiddenOriginalEntities.Value);
		Dictionary<string, PickerEntity> dictionary = new Dictionary<string, PickerEntity>();
		foreach (PickerEntity item in list)
		{
			OnEntityDeserialized(item);
			dictionary[item.Key] = item;
		}
		Hashtable hashtable = new Hashtable();
		ArrayList arrayList = new ArrayList();
		string[] array4 = array3;
		foreach (string text4 in array4)
		{
			string strIn = text4.Trim();
			strIn = SPUtility.TrimControls(strIn);
			if (strIn.Length > 0 && !hashtable.ContainsKey(strIn))
			{
				if (!dictionary.ContainsKey(strIn))
				{
					result = true;
				}
				if (!m_entityHash.ContainsKey(strIn) && dictionary.ContainsKey(strIn))
				{
					m_entityHash.Add(strIn, dictionary[strIn]);
				}
				if (!m_entityHash.ContainsKey(strIn))
				{
					PickerEntity pickerEntity2 = new PickerEntity();
					pickerEntity2.Key = strIn;
					pickerEntity2.DisplayText = strIn;
					pickerEntity2.IsResolved = false;
					hashtable.Add(pickerEntity2.Key, pickerEntity2);
					arrayList.Add(pickerEntity2);
				}
				else
				{
					hashtable.Add(strIn, m_entityHash[strIn]);
					arrayList.Add(m_entityHash[strIn]);
				}
			}
		}
		if (dictionary.Count != hashtable.Count)
		{
			result = true;
		}
		m_entityHashTemp = hashtable;
		m_listOrderTemp = arrayList;
		m_Validated = false;
		return result;
	}

	private static string GetAttribute(string key, string input)
	{
		int num = input.IndexOf(key + "=");
		if (num == -1)
		{
			return string.Empty;
		}
		string text = input.Substring(num + key.Length + 1, 1);
		int num2 = -1;
		if (text != "'" && text != "\"")
		{
			text = " ";
			num += key.Length + 1;
			num2 = input.IndexOfAny(new char[2] { ' ', '/' }, num);
		}
		else
		{
			num += key.Length + 2;
			num2 = input.IndexOf(text, num);
		}
		return input.Substring(num, num2 - num);
	}

	private void RegisterEntityCallbackScript()
	{
		string text = string.Empty;
		if (Page.ClientScript.IsStartupScriptRegistered(GetType(), ClientID + "_setInitialData"))
		{
			text = "_" + SPUtility.GetNewIdPrefix(Context);
		}
		SPPageContentManager.RegisterStartupScript(this, GetType(), ClientID + text + "_setInitialData", "var currentEntityEditorXml='" + SPHttpUtility.EcmaScriptStringLiteralEncode(GenerateCallbackData(Entities, append: false)) + "';\r\nvar currentEntityEditorContextId='" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "';\r\nEnsureScriptParams('entityeditor.js', 'EntityEditorCallback', currentEntityEditorXml, currentEntityEditorContextId, true);");
	}

	protected virtual string GenerateErrorScript(PickerEntity errorEntity, PickerEntity[] matches)
	{
		return string.Empty;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		TableLayout = new Table();
		TableLayout.ID = "OuterTable";
		TableLayout.CellPadding = 0;
		TableLayout.CellSpacing = 0;
		HiddenSpanData = new HtmlInputHidden();
		HiddenSpanData.ID = "hiddenSpanData";
		Controls.Add(HiddenSpanData);
		HiddenOriginalEntities = new HtmlInputHidden();
		HiddenOriginalEntities.ID = "OriginalEntities";
		Controls.Add(HiddenOriginalEntities);
		HiddenEntityKey = new HtmlInputHidden();
		HiddenEntityKey.ID = "HiddenEntityKey";
		Controls.Add(HiddenEntityKey);
		HiddenEntityDisplayText = new HtmlInputHidden();
		HiddenEntityDisplayText.ID = "HiddenEntityDisplayText";
		Controls.Add(HiddenEntityDisplayText);
		TableRow tableRow = new TableRow();
		TableLayout.Rows.Add(tableRow);
		TableCell tableCell = new TableCell();
		tableCell.Attributes.Add("valign", "top");
		tableRow.Cells.Add(tableCell);
		Table table = new Table();
		table.Style.Add("table-layout", "fixed");
		table.Attributes.Add("cellpadding", "0");
		table.Attributes.Add("cellspacing", "0");
		table.Width = Unit.Percentage(100.0);
		tableCell.Controls.Add(table);
		TableRow tableRow2 = new TableRow();
		TableCell tableCell2 = new TableCell();
		tableCell2.ID = "containerCell";
		table.Rows.Add(tableRow2);
		tableRow2.Cells.Add(tableCell2);
		UpLevelDiv = new HtmlGenericControl("div");
		UpLevelDiv.ID = "upLevelDiv";
		UpLevelDiv.Attributes.Add("name", "upLevelDiv");
		UpLevelDiv.Attributes.Add("class", "ms-inputuserfield ms-inputBox");
		UpLevelDiv.Attributes.Add("tabindex", InternalTabIndex.ToString(CultureInfo.InvariantCulture));
		tableCell2.Controls.Add(UpLevelDiv);
		DownLevelTextBox = new TextBox();
		DownLevelTextBox.ID = "downlevelTextBox";
		DownLevelTextBox.CssClass = "ms-inputuserfield ms-inputBox";
		DownLevelTextBox.TextMode = TextBoxMode.MultiLine;
		DownLevelTextBox.Attributes.Add("style", "wordwrap: break-word;");
		DownLevelTextBox.TabIndex = InternalTabIndex;
		tableCell2.Controls.Add(DownLevelTextBox);
		tableRow = new TableRow();
		TableLayout.Rows.Add(tableRow);
		TableCell tableCell3 = new TableCell();
		ErrorPlaceHolder = new PlaceHolder();
		ErrorLabel = new Label();
		ErrorLabel.ID = "errorLabel";
		ErrorLabel.CssClass = "ms-error";
		ErrorPlaceHolder.Controls.Add(ErrorLabel);
		tableCell3.Controls.Add(ErrorPlaceHolder);
		tableRow.Cells.Add(tableCell3);
		Controls.Add(TableLayout);
	}

	public bool IsIE55Plus()
	{
		return IsIE55Plus(Context);
	}

	internal static bool IsIE55Plus(HttpContext context)
	{
		if (context != null)
		{
			if (context.Request == null)
			{
				return true;
			}
			HttpBrowserCapabilities browser = context.Request.Browser;
			if (browser == null)
			{
				return true;
			}
			if ((browser.Type.IndexOf("IE") >= 0 || browser.Type.IndexOf("InternetExplorer", StringComparison.OrdinalIgnoreCase) >= 0) && browser.Win32 && (browser.MajorVersion >= 6 || (browser.MajorVersion >= 5 && browser.MinorVersion >= 0.5)))
			{
				return true;
			}
		}
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (ValidatorEnabled)
		{
			Page.Validators.Add(this);
		}
		base.Load += Page_Load;
	}

	private void Page_Load(object sender, EventArgs e)
	{
		if (!Page.IsPostBack)
		{
			IsChanged = false;
		}
	}

	private bool IsV4Plus()
	{
		return SPContext.Current.Web.UIVersion > 3;
	}

	protected virtual void OnEntityDeserialized(PickerEntity pe)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		Page.RegisterRequiresPostBack(this);
		ScriptLink.Register(this, Page, "entityeditor.js", localizable: false);
		RegisterScriptsAndVariables();
		if (Page.IsPostBack && m_Validated)
		{
			if (UseContentEditableControl || PreferContentEditableDiv)
			{
				UpLevelDiv.InnerHtml = string.Empty;
			}
			else
			{
				DownLevelTextBox.Text = string.Empty;
			}
			if (!IsValid)
			{
				SetFocus();
			}
		}
		HiddenOriginalEntities.Value = PickerEntity.ConvertEntitiesToXmlData(Entities);
		if (!MultiSelect && Entities.Count > 0 && ((PickerEntity)Entities[0]).IsResolved)
		{
			PickerEntity pickerEntity = (PickerEntity)Entities[0];
			HiddenEntityKey.Value = pickerEntity.Key;
			HiddenEntityDisplayText.Value = pickerEntity.DisplayText;
		}
		DownLevelTextBox.Attributes.Add("onkeydown", "return onKeyDownRw('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "', " + SPHttpUtility.EcmaScriptStringLiteralEncode(MaximumHeight.ToString(CultureInfo.InvariantCulture)) + ", " + AllowTypeIn.ToString().ToLower(CultureInfo.InvariantCulture) + ", event);");
		DownLevelTextBox.Attributes.Add("onkeyup", "return onKeyUpRw('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "');");
		DownLevelTextBox.Attributes.Add("title", Title);
		DownLevelTextBox.Width = Unit.Percentage(100.0);
		DownLevelTextBox.Rows = Rows;
		DownLevelTextBox.TabIndex = InternalTabIndex;
		string text = "if(typeof(ExternalCustomControlCallback)=='function'){ if(ShouldCallCustomCallBack('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "',event)){if(!ValidatePickerControl('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "')){ShowValidationError();return false;}else {ExternalCustomControlCallback('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "');}}}";
		DownLevelTextBox.Attributes.Add("onblur", text + " Sys.UI.DomElement.removeCssClass(this, 'ms-inputBoxActive');");
		DownLevelTextBox.Attributes.Add("onfocus", string.Format(CultureInfo.InvariantCulture, "StoreOldValue('{0}'); saveOldEntities('{0}'); Sys.UI.DomElement.addCssClass(this, 'ms-inputBoxActive');", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) }));
		DownLevelTextBox.Attributes.Add("onchange", "updateControlValue('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "');");
		string text2 = (SPUtility.IsCompatibilityLevel15Up ? "word-wrap: break-word;overflow-x: hidden;" : "word-wrap: break-word;overflow-x: hidden; background-color: window; color: windowtext;");
		if (MultiSelect)
		{
			text2 += "overflow-y: auto;";
		}
		UpLevelDiv.Attributes.Add("style", text2);
		UpLevelDiv.Attributes.Add("role", "textbox");
		UpLevelDiv.Attributes.Add("aria-haspopup", "true");
		UpLevelDiv.Attributes.Add("aria-multiline", "true");
		UpLevelDiv.Attributes.Add("onclick", "onClickRw(true, true,event,'" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "');");
		UpLevelDiv.Attributes.Add("onDragStart", "canEvt(event);");
		UpLevelDiv.Attributes.Add("onkeydown", "return onKeyDownRw('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "', " + SPHttpUtility.EcmaScriptStringLiteralEncode(MaximumHeight.ToString(CultureInfo.InvariantCulture)) + ", " + AllowTypeIn.ToString().ToLower(CultureInfo.InvariantCulture) + ", event);");
		UpLevelDiv.Attributes.Add("onkeyup", "return onKeyUpRw('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "');");
		UpLevelDiv.Attributes.Add("onCopy", "docopy('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "',event);");
		UpLevelDiv.Attributes.Add("onPaste", "dopaste('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "',event);");
		UpLevelDiv.Attributes.Add("onchange", "updateControlValue('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "');");
		UpLevelDiv.Attributes.Add("title", Title);
		UpLevelDiv.Attributes.Add("rows", Rows.ToString(CultureInfo.InvariantCulture));
		UpLevelDiv.Attributes.Add("spellcheck", "false");
		if (PreferContentEditableDiv)
		{
			if (Enabled && (DialogControl == null || DialogControl.MultiSelect))
			{
				UpLevelDiv.Attributes.Add("contentEditable", "true");
			}
			else
			{
				UpLevelDiv.Attributes.Remove("contentEditable");
			}
			if (UseContentEditableControl)
			{
				UpLevelDiv.Attributes.Add("onfocusin", string.Format(CultureInfo.InvariantCulture, "StoreOldValue('{0}'); saveOldEntities('{0}'); Sys.UI.DomElement.addCssClass(this, 'ms-inputBoxActive');", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) }));
				UpLevelDiv.Attributes.Add("onfocusout", text + " Sys.UI.DomElement.removeCssClass(this, 'ms-inputBoxActive');");
				UpLevelDiv.Attributes.Add("tabindex", InternalTabIndex.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				UpLevelDiv.Attributes.Add("onblur", text + " Sys.UI.DomElement.removeCssClass(this, 'ms-inputBoxActive');");
				UpLevelDiv.Attributes.Add("onfocus", string.Format(CultureInfo.InvariantCulture, "StoreOldValue('{0}'); saveOldEntities('{0}'); Sys.UI.DomElement.addCssClass(this, 'ms-inputBoxActive');", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) }));
				UpLevelDiv.Attributes.Add("tabindex", "0");
			}
			DownLevelTextBox.Attributes.Add("style", "display: none;position: absolute; ");
		}
		else if (UseContentEditableControl)
		{
			if (Enabled && (DialogControl == null || DialogControl.MultiSelect))
			{
				UpLevelDiv.Attributes.Add("contentEditable", "true");
			}
			else
			{
				UpLevelDiv.Attributes.Remove("contentEditable");
			}
			UpLevelDiv.Attributes.Add("onfocusin", string.Format(CultureInfo.InvariantCulture, "StoreOldValue('{0}'); saveOldEntities('{0}'); Sys.UI.DomElement.addCssClass(this, 'ms-inputBoxActive');", new object[1] { SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) }));
			UpLevelDiv.Attributes.Add("onfocusout", text + " Sys.UI.DomElement.removeCssClass(this, 'ms-inputBoxActive');");
			UpLevelDiv.Attributes.Add("tabindex", InternalTabIndex.ToString(CultureInfo.InvariantCulture));
			DownLevelTextBox.Attributes.Add("style", "display: none;position: absolute; ");
		}
		else
		{
			UpLevelDiv.Attributes.Add("style", "display: none;position: absolute; ");
		}
		SetCustomAttributes();
		RegisterCustomScripts();
		TableLayout.Width = Width;
		TableLayout.CssClass = CssClass;
	}

	private void RegisterScriptsAndVariables()
	{
		if ((Page.IsPostBack && m_Validated) || !Page.IsPostBack)
		{
			RegisterEntityCallbackScript();
		}
		SPPageContentManager.RegisterStartupScript(this, GetType(), ClientID + "_firstLoadResize", "PickerAdjustHeight('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "', " + MaximumHeight.ToString(CultureInfo.InvariantCulture) + ");");
		SPPageContentManager.RegisterClientScriptBlock(this, GetType(), "errorMessage", "var EntityEditor_ItemTooLong = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("ItemNameTooLong")) + "';");
		SPPageContentManager.RegisterClientScriptBlock(this, GetType(), "searching", "var L_PleaseWait_TEXT = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(SPResource.GetString("pickerDlgShowWait")) + "';");
		if (!SPPageContentManager.IsClientScriptBlockRegistered(Page, typeof(EntityEditor), "_PICKER_IS_IE5_PLUS_"))
		{
			SPPageContentManager.RegisterClientScriptBlock(this, typeof(EntityEditor), "_PICKER_IS_IE5_PLUS_", "var EntityEditor_UseContentEditableControl = " + (UseContentEditableControl ? "true;" : "false;"));
		}
		ScriptManager.RegisterOnSubmitStatement(this, typeof(EntityEditor), "__EDITOR_SUBMIT__" + ClientID, "copyUplevelToHidden('" + SPHttpUtility.EcmaScriptStringLiteralEncode(ClientID) + "');");
	}

	private void SetCustomAttributes()
	{
		base.Attributes.Add("preferContentEditableDiv", PreferContentEditableDiv ? "true" : "false");
		UpLevelDiv.Attributes.Add("preferContentEditableDiv", PreferContentEditableDiv ? "true" : "false");
		DownLevelTextBox.Attributes.Add("renderAsContentEditableDiv", PreferContentEditableDiv ? "true" : "false");
		base.Attributes.Add("allowTypeIn", AllowTypeIn ? "true" : "false");
		base.Attributes.Add("editorOldValue", "");
		base.Attributes.Add("inValidate", "false");
		base.Attributes.Add("value", (Entities.Count == 0) ? string.Empty : "true");
		if (AllowEmpty)
		{
			base.Attributes.Add("allowEmpty", "1");
		}
		base.Attributes.Add("ShowEntityDisplayTextInTextBox", ShowEntityDisplayTextInTextBox ? "1" : "0");
		base.Attributes.Add("EEAfterCallbackClientScript", AfterCallbackClientScript);
		base.Attributes.Add("showDataValidationErrorBorder", ShowDataValidationErrorBorder ? "true" : "false");
		DownLevelTextBox.AutoPostBack = autoPostBack;
		DownLevelTextBox.Attributes.Add("AutoPostBack", autoPostBack ? "1" : "0");
		UpLevelDiv.Attributes.Add("AutoPostBack", autoPostBack ? "1" : "0");
	}

	private void RegisterCustomScripts()
	{
		if (!string.IsNullOrEmpty(OnValueChangedClientScript))
		{
			DownLevelTextBox.Attributes.Add("onchange", OnValueChangedClientScript);
			DownLevelTextBox.Attributes.Add("onvaluesetfrompicker", OnValueChangedClientScript);
			UpLevelDiv.Attributes.Add("onchange", OnValueChangedClientScript);
			UpLevelDiv.Attributes.Add("onvaluesetfrompicker", OnValueChangedClientScript);
		}
	}

	internal string GenerateCallbackData(ArrayList entities, bool append)
	{
		return GenerateCallbackData(entities, ErrorMessage, DoEncodeErrorMessage, EntitySeparator, MaximumHeight, append);
	}

	internal static string GenerateCallbackData(ArrayList entities, string errorMessage, bool doEncodeErrorMessage, char entitySeparator, int maximumHeight, bool append)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.InvariantCulture));
		xmlTextWriter.WriteStartElement("Entities");
		xmlTextWriter.WriteAttributeString("Append", append.ToString());
		xmlTextWriter.WriteAttributeString("Error", errorMessage);
		xmlTextWriter.WriteAttributeString("DoEncodeErrorMessage", doEncodeErrorMessage.ToString());
		if (entitySeparator != 0)
		{
			xmlTextWriter.WriteAttributeString("Separator", entitySeparator.ToString());
		}
		xmlTextWriter.WriteAttributeString("MaxHeight", maximumHeight.ToString(CultureInfo.InvariantCulture));
		foreach (PickerEntity entity in entities)
		{
			xmlTextWriter.WriteRaw(entity.ToXmlData());
		}
		xmlTextWriter.WriteEndElement();
		xmlTextWriter.Close();
		return stringBuilder.ToString();
	}

	public void SetFocus()
	{
		string text = "<script type=\"text/javascript\">";
		text = ((!UseContentEditableControl && !PreferContentEditableDiv) ? (text + "var obj=document.getElementById(getSubControlID('" + ClientID + "', 'downlevelTextBox'));") : (text + "var obj=document.getElementById(getSubControlID('" + ClientID + "', 'upLevelDiv'));"));
		text += "if (obj!=null) \r\n                         { \r\n                            try \r\n                            {\r\n                                obj.focus(); \r\n                            } \r\n                            catch(e) \r\n                            {\r\n                            } \r\n                        }</script>";
		ScriptManager.RegisterStartupScript(this, GetType(), "__SetEditorFocus__", text, addScriptTags: false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void RaiseCallbackEvent(string eventArgument)
	{
		inputArgument = eventArgument;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public string GetCallbackResult()
	{
		return InvokeCallbackEvent(inputArgument);
	}

	private string InvokeCallbackEvent(string eventArgument)
	{
		EnsureChildControls();
		string spans = StrEatUpNbsp(eventArgument);
		ParseSpanData(spans);
		Validate();
		return GenerateCallbackData(Entities, append: false);
	}
}
