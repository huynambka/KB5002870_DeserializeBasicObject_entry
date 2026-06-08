using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Xml;
using Microsoft.Office.Project.Conversion;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public abstract class XmlGridColumn : DataGridColumn, ISerializable, IDisposable
{
	public delegate void XmlGridColumnEvent(XmlGridColumn sender, XmlGridColumnEventArgs args);

	public delegate bool IsEditableFunction(XmlGridColumn sender, XmlGridRow row);

	protected static string[] UNIT_LABELS = new string[10] { "", "px", "pt", "pc", "in", "mm", "cm", "%", "em", "ex" };

	private static readonly object _OnBeforeInitCell = new object();

	private static readonly object _OnAfterInitCell = new object();

	protected string _id;

	private int _pageLCID;

	private string _serverCurrency;

	private PJLanguageDirection _languageDirection;

	private int _languageCulture;

	private int _localeCulture;

	private ValidationRules _validationRules;

	protected string _datasrc;

	protected string _tooltip;

	protected string _headertooltip;

	protected string _type;

	protected bool _wraptext;

	protected bool _editable;

	protected bool _supereditable;

	protected bool _changeable;

	protected byte _clientvalidation;

	protected Hashtable _translationmap;

	protected object _defaultvalue;

	protected string _contextMenuID;

	protected string _pagedropdowntemplate;

	protected EventHandlerList Events;

	protected TextConverter _TextConv;

	protected IsEditableFunction _iscelleditable;

	protected Dictionary<string, object> _properties;

	private bool _retainRTL;

	private PropertyDescriptor boundFieldDesc;

	private bool boundFieldDescValid;

	protected abstract bool SupportsContextMenu { get; }

	public string ID
	{
		get
		{
			return _id;
		}
		set
		{
			_id = value;
		}
	}

	public string DataSrc
	{
		get
		{
			return _datasrc;
		}
		set
		{
			_datasrc = value;
		}
	}

	public string Tooltip
	{
		get
		{
			return _tooltip;
		}
		set
		{
			_tooltip = value;
		}
	}

	public string HeaderTooltip
	{
		get
		{
			return _headertooltip;
		}
		set
		{
			_headertooltip = value;
		}
	}

	public string Type => _type;

	public bool WrapText
	{
		get
		{
			return _wraptext;
		}
		set
		{
			_wraptext = value;
		}
	}

	protected int PageLCID => _pageLCID;

	protected string ServerCurrency => _serverCurrency;

	protected PJLanguageDirection LanguageDirection => _languageDirection;

	protected int LanguageCulture => _languageCulture;

	protected int LocaleCulture => _localeCulture;

	public bool Editable
	{
		get
		{
			return _editable;
		}
		set
		{
			_editable = value;
			if (_editable)
			{
				_changeable = true;
			}
		}
	}

	public bool Changeable
	{
		get
		{
			return _changeable;
		}
		set
		{
			_changeable = value;
		}
	}

	public bool SuperEditable
	{
		get
		{
			return _supereditable;
		}
		set
		{
			_supereditable = value;
		}
	}

	public byte ClientValidation => _clientvalidation;

	public object DefaultValue
	{
		get
		{
			return _defaultvalue;
		}
		set
		{
			_defaultvalue = value;
		}
	}

	public string ContextMenuID
	{
		get
		{
			return _contextMenuID;
		}
		set
		{
			_contextMenuID = value;
		}
	}

	public string PageDropdownTemplate
	{
		get
		{
			return _pagedropdowntemplate;
		}
		set
		{
			_pagedropdowntemplate = value;
		}
	}

	public XmlGrid Grid => base.Owner as XmlGrid;

	public TextConverter TextConv => _TextConv;

	public ValidationRules ValidationRules => _validationRules;

	public IsEditableFunction IsCellEditable
	{
		get
		{
			return _iscelleditable;
		}
		set
		{
			_iscelleditable = value;
		}
	}

	public bool RetainLTR
	{
		get
		{
			return _retainRTL;
		}
		set
		{
			_retainRTL = value;
		}
	}

	public event XmlGridColumnEvent OnBeforeInitCell
	{
		add
		{
			Events.AddHandler(_OnBeforeInitCell, value);
		}
		remove
		{
			Events.RemoveHandler(_OnBeforeInitCell, value);
		}
	}

	public event XmlGridColumnEvent OnAfterInitCell
	{
		add
		{
			Events.AddHandler(_OnAfterInitCell, value);
		}
		remove
		{
			Events.RemoveHandler(_OnAfterInitCell, value);
		}
	}

	void IDisposable.Dispose()
	{
		if (Events != null)
		{
			Events.Dispose();
		}
	}

	public virtual void WriteDefaultValueXml(XmlTextWriter writer)
	{
		if (writer == null)
		{
			throw new ArgumentException();
		}
		writer.WriteStartElement("Default");
		writer.WriteAttributeString("Type", _type);
		writer.WriteAttributeString("Editable", _editable.ToString());
		writer.WriteAttributeString("Changeable", _changeable.ToString());
		writer.WriteCData(DoTranslationMap(_defaultvalue).ToString());
		writer.WriteEndElement();
	}

	public virtual string GetRawText(XmlGridRow row)
	{
		if (DataSrc != null)
		{
			if (row == null)
			{
				throw new ArgumentException();
			}
			return DoTranslationMap(row[DataSrc]).ToString();
		}
		return string.Empty;
	}

	public XmlGridColumn(string type, string id, string title, string datasrc, bool editable, bool isFiller, PJContext pjContext)
	{
		_validationRules = new ValidationRules(new StandaloneTextConvCultureProvider(pjContext.LanguageCulture.LCID, pjContext.LocaleCulture.LCID));
		Events = new EventHandlerList();
		_id = id;
		_type = type;
		HeaderText = title;
		_headertooltip = null;
		_datasrc = datasrc;
		_editable = editable;
		SortExpression = _datasrc;
		_contextMenuID = string.Empty;
		_pagedropdowntemplate = null;
		_iscelleditable = GetCellEditable;
		_properties = null;
		_pageLCID = pjContext.PageLCID;
		_serverCurrency = pjContext.ServerCurrency;
		_languageDirection = pjContext.LanguageDirection;
		_languageCulture = pjContext.LanguageCulture.LCID;
		_localeCulture = pjContext.LocaleCulture.LCID;
		_TextConv = NewTextConverter(_languageCulture, _localeCulture);
		_changeable = editable;
		if (isFiller)
		{
			HeaderStyle.Width = Unit.Percentage(100.0);
		}
	}

	protected XmlGridColumn(SerializationInfo info, StreamingContext context)
	{
		Events = new EventHandlerList();
		_id = info.GetString("ID");
		_datasrc = info.GetString("DataSrc");
		_tooltip = info.GetString("Tooltip");
		_headertooltip = info.GetString("HeaderTooltip");
		_type = info.GetString("Type");
		_wraptext = info.GetBoolean("WrapText");
		_editable = info.GetBoolean("Editable");
		_changeable = info.GetBoolean("Changeable");
		_supereditable = info.GetBoolean("SuperEditable");
		_clientvalidation = info.GetByte("ClientValidation");
		_defaultvalue = info.GetValue("DefaultValue", typeof(object));
		_contextMenuID = info.GetString("ContextMenuID");
		_pagedropdowntemplate = info.GetString("PageDropdownTemplate");
		try
		{
			_pageLCID = info.GetInt32("PageLCID");
		}
		catch (Exception arg)
		{
			_pageLCID = 1033;
			ULS.SendTraceTag(5837641u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Monitorable, $"XmlGridColumn PageLCID deserialization failure: {arg}");
		}
		try
		{
			_serverCurrency = info.GetString("ServerCurrency");
		}
		catch (Exception arg2)
		{
			_serverCurrency = "USD";
			ULS.SendTraceTag(5837642u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Monitorable, $"XmlGridColumn ServerCurrency deserialization failure: {arg2}");
		}
		try
		{
			_languageDirection = new PJLanguageDirection(info.GetBoolean("LanguageDirection"));
		}
		catch (Exception arg3)
		{
			_languageDirection = new PJLanguageDirection(isRightToLeft: false);
			ULS.SendTraceTag(5837643u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Monitorable, $"XmlGridColumn LanguageDirection deserialization failure: {arg3}");
		}
		try
		{
			_languageCulture = info.GetInt32("LanguageCulture");
		}
		catch (Exception arg4)
		{
			_languageCulture = 1033;
			ULS.SendTraceTag(5837644u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Monitorable, $"XmlGridColumn LanguageCulture deserialization failure: {arg4}");
		}
		try
		{
			_localeCulture = info.GetInt32("LocaleCulture");
		}
		catch (Exception arg5)
		{
			_localeCulture = 1033;
			ULS.SendTraceTag(5837645u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Monitorable, $"XmlGridColumn LocaleCulture deserialization failure: {arg5}");
		}
		HeaderText = info.GetString("HeaderText");
		HeaderImageUrl = info.GetString("HeaderImageUrl");
		SortExpression = info.GetString("SortExpression");
		_validationRules = (ValidationRules)info.GetValue("ValidationRules", typeof(ValidationRules));
		_translationmap = (Hashtable)info.GetValue("TranslationMap", typeof(Hashtable));
		_iscelleditable = GetCellEditable;
		_properties = (Dictionary<string, object>)info.GetValue("Properties", typeof(Dictionary<string, object>));
		_TextConv = NewTextConverter(_languageCulture, _localeCulture);
	}

	protected static bool GetCellEditable(XmlGridColumn sender, XmlGridRow row)
	{
		if (!sender.Editable || row.ReadOnly)
		{
			return sender.SuperEditable;
		}
		return true;
	}

	private static TextConverter NewTextConverter(int languageLCID, int localeLCID)
	{
		TextConverter textConverter = new TextConverter(new StandaloneTextConvCultureProvider(languageLCID, localeLCID));
		textConverter.Date.RoundToMinute = false;
		textConverter.Units.ApplyUnitsMultiplierOnParse = false;
		return textConverter;
	}

	public void AddTranslation(object key, object value)
	{
		if (_translationmap == null)
		{
			_translationmap = new Hashtable();
		}
		_translationmap.Add(key, value);
	}

	public void ClearTranslations()
	{
		if (_translationmap != null)
		{
			_translationmap.Clear();
		}
	}

	public void AddProperty(string key, object value)
	{
		if (_properties == null)
		{
			_properties = new Dictionary<string, object>();
		}
		_properties.Add(key, value);
	}

	public object GetProperty(string key)
	{
		if (_properties != null && _properties.ContainsKey(key))
		{
			return _properties[key];
		}
		return null;
	}

	private object DoTranslationMap(object dataValue)
	{
		if (dataValue == null || (dataValue is string && (string)dataValue == string.Empty))
		{
			return string.Empty;
		}
		object value = dataValue;
		if (!Editable && _translationmap != null)
		{
			if (_translationmap[dataValue] != null)
			{
				value = _translationmap[dataValue];
			}
			else if (_translationmap["*"] != null)
			{
				value = _translationmap["*"];
			}
		}
		return FormatDataValue(value);
	}

	protected string ParseTemplate(DataGridItem item, string template)
	{
		if (template == null)
		{
			return string.Empty;
		}
		try
		{
			return PJUtility.FormatString(template, ((XmlGridRow)item.DataItem).GetColArray());
		}
		catch (FormatException)
		{
			return string.Empty;
		}
	}

	public virtual object ValidateInput(string value)
	{
		return value;
	}

	protected virtual object FormatDataValue(object value)
	{
		return value.ToString();
	}

	public override void Initialize()
	{
		base.Initialize();
		boundFieldDesc = null;
		boundFieldDescValid = false;
	}

	public override void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
	{
		if (cell == null || cell.Attributes == null)
		{
			throw new ArgumentException();
		}
		cell.EnableViewState = false;
		switch (itemType)
		{
		case ListItemType.Header:
		{
			cell.Attributes.Add("Type", _type);
			cell.Attributes.Add("ColID", _id);
			cell.Attributes.Add("nowrap", "true");
			bool flag = Grid.AllowSorting && SortExpression != null && SortExpression != string.Empty;
			HyperLink hyperLink = new HyperLink();
			hyperLink.CssClass = "XmlGridSortLink";
			hyperLink.Attributes.Add("tabIndex", "0");
			hyperLink.Attributes.Add("id", _id);
			hyperLink.Attributes.Add("onfocus", "try { window.sessionStorage.setItem('lastfocused', this.id) } catch(e) {}");
			if (_headertooltip != null)
			{
				cell.ToolTip = _headertooltip;
			}
			else if (flag && HeaderText != string.Empty)
			{
				cell.ToolTip = PJUtility.GetLocalizedString("WEBCONTROLS_XMLGRIDCOLUMN_SORTBY_ALT", HeaderText);
			}
			Guid guid = new Guid("D4C36E33-7DA9-469F-8A71-3E998BF66283");
			if (flag)
			{
				if (!SPKillSwitch.IsActivated(guid, "4/15/2018", "XMLColumnHeaderRole"))
				{
					hyperLink.NavigateUrl = Grid.Page.ClientScript.GetPostBackClientHyperlink(Grid, "Sort " + ID);
					hyperLink.Attributes.Add("role", "button");
					hyperLink.Attributes.Add("onkeypress", "if (event.keyCode == 32) this.click()");
				}
				else
				{
					hyperLink.NavigateUrl = Grid.Page.ClientScript.GetPostBackClientHyperlink(Grid, "Sort " + ID);
				}
			}
			WebControl webControl = new WebControl(HtmlTextWriterTag.Nobr);
			if (HeaderImageUrl.Length > 0)
			{
				Image image = new Image();
				image.ImageUrl = HeaderImageUrl;
				webControl.Controls.Add(image);
			}
			webControl.Controls.Add(new LiteralControl(HeaderText));
			XmlGridSortColumn sortcol = default(XmlGridSortColumn);
			if (Grid != null && Grid.GridStructure.IsSortedBy(this, ref sortcol))
			{
				HtmlImage htmlImage = new HtmlImage();
				if (sortcol.order == ListSortDirection.Ascending)
				{
					htmlImage.Src = PJUtility.PWAImagePath("UpArrow.gif");
					htmlImage.Alt = PJUtility.GetLocalizedString("CUSTFLD_LOOKUPTBL_SORTDESCENDING");
				}
				else
				{
					htmlImage.Src = PJUtility.PWAImagePath("DownArrow.gif");
					htmlImage.Alt = PJUtility.GetLocalizedString("CUSTFLD_LOOKUPTBL_SORTASCENDING");
				}
				webControl.Controls.Add(htmlImage);
			}
			hyperLink.Controls.Add(webControl);
			cell.Controls.Add(hyperLink);
			break;
		}
		case ListItemType.Item:
		case ListItemType.AlternatingItem:
			cell.DataBinding += OnDataBindColumn;
			break;
		case ListItemType.Footer:
			break;
		}
	}

	protected bool FireBeforeInitCellEvent(XmlGridRow row, TableCell cell, object value)
	{
		XmlGridColumnEvent xmlGridColumnEvent = (XmlGridColumnEvent)Events[_OnBeforeInitCell];
		if (xmlGridColumnEvent != null)
		{
			XmlGridColumnEventArgs e = new XmlGridColumnEventArgs(row, cell, value.ToString(), PageLCID);
			xmlGridColumnEvent(this, e);
			return e.Cancel;
		}
		return false;
	}

	protected void FireAfterInitCellEvent(XmlGridRow row, TableCell cell, object value)
	{
		XmlGridColumnEvent xmlGridColumnEvent = (XmlGridColumnEvent)Events[_OnAfterInitCell];
		if (xmlGridColumnEvent != null)
		{
			XmlGridColumnEventArgs args = new XmlGridColumnEventArgs(row, cell, value.ToString(), PageLCID);
			xmlGridColumnEvent(this, args);
		}
	}

	protected virtual void CreateChildControl(TableCell boundControl, object dataValue)
	{
		XmlGridRow xmlGridRow = (XmlGridRow)((DataGridItem)boundControl.NamingContainer).DataItem;
		bool flag = xmlGridRow.GridData.GridStructure.GroupDisplayColumn == ID && xmlGridRow.IsGroupHeader;
		HtmlAnchor htmlAnchor = new HtmlAnchor();
		boundControl.Controls.Add(htmlAnchor);
		htmlAnchor.InnerText = dataValue.ToString();
		htmlAnchor.Attributes.Add("tabIndex", "0");
		htmlAnchor.Style.Add(HtmlTextWriterStyle.Height, "100%");
		htmlAnchor.EnableViewState = false;
		if (RetainLTR)
		{
			htmlAnchor.Attributes.Add("dir", "ltr");
		}
		if (flag)
		{
			HtmlImage htmlImage = new HtmlImage();
			if (xmlGridRow.GridData.GridStructure.CollapseGroups)
			{
				htmlImage.Src = PJUtility.PWAImagePath("whiteplus.gif");
				htmlImage.Alt = PJUtility.GetLocalizedString("CUSTFLD_LOOKUPTBL_EXPAND_ALT");
			}
			else
			{
				htmlImage.Src = PJUtility.PWAImagePath("whiteminus.gif");
				htmlImage.Alt = PJUtility.GetLocalizedString("CUSTFLD_LOOKUPTBL_COLLAPSE_ALT");
			}
			boundControl.Attributes.Add("GroupDisplay", "1");
			htmlImage.Attributes.Add("class", "XmlGridGroupIcon");
			htmlAnchor.Controls.AddAt(0, htmlImage);
		}
		else if (Editable)
		{
			htmlAnchor.Style.Add("width", "100%");
		}
		if (Type != "Link")
		{
			htmlAnchor.Attributes.Add("class", "XmlGridNonLinkCell");
		}
		if (xmlGridRow.GridData.GridStructure.GroupDisplayColumn == ID && xmlGridRow.GroupOffset > 0)
		{
			Unit groupIndentMargin = xmlGridRow.GridData.GridStructure.GroupIndentMargin;
			string value = ((double)(int)xmlGridRow.GroupOffset * groupIndentMargin.Value).ToString(CultureInfo.InvariantCulture) + UNIT_LABELS[(int)groupIndentMargin.Type];
			boundControl.Style.Add("padding-" + _languageDirection.left, value);
		}
		if (_iscelleditable(this, xmlGridRow))
		{
			htmlAnchor.Attributes.Add("contentEditable", "true");
		}
		if (WrapText)
		{
			boundControl.Attributes.Add("class", "XmlGridWrappedCell");
		}
		htmlAnchor.Title = ParseTemplate((DataGridItem)boundControl.NamingContainer, Tooltip);
		if (SupportsContextMenu && _contextMenuID.Length > 0)
		{
			htmlAnchor.Style.Remove("width");
			boundControl.Attributes.Add("ContextMenuID", _contextMenuID);
			HtmlImage htmlImage2 = new HtmlImage();
			htmlImage2.Attributes.Add("class", "XmlGridContextMenuImage");
			htmlImage2.Src = PJUtility.WSSImagePath("menudark.gif");
			htmlImage2.Alt = PJUtility.GetLocalizedString("SHARED_CONTEXT_MENU_MENUDARK_IMG_ALT");
			boundControl.Controls.Add(htmlImage2);
		}
	}

	private void OnDataBindColumn(object sender, EventArgs e)
	{
		TableCell tableCell = (TableCell)sender;
		DataGridItem dataGridItem = (DataGridItem)tableCell.NamingContainer;
		object dataItem = dataGridItem.DataItem;
		if (_datasrc == null)
		{
			CreateChildControl(tableCell, string.Empty);
			return;
		}
		if (!boundFieldDescValid)
		{
			boundFieldDesc = TypeDescriptor.GetProperties(dataItem).Find(_datasrc, ignoreCase: true);
			if (boundFieldDesc == null)
			{
				throw new ArgumentException(PJUtility.FormatString("DataSet Field \"{0}\" not found.", _datasrc));
			}
			boundFieldDescValid = true;
		}
		object dataValue = dataItem;
		XmlGridRow xmlGridRow = (XmlGridRow)dataGridItem.DataItem;
		if (boundFieldDesc != null)
		{
			dataValue = boundFieldDesc.GetValue(dataItem);
		}
		object dataValue2;
		if (xmlGridRow.IsGroupHeader && Grid.GridStructure.GroupDisplayColumn == ID)
		{
			dataValue2 = DoTranslationMap(xmlGridRow.GroupData);
		}
		else if (xmlGridRow.GetColumnError(_datasrc) != null)
		{
			XmlGridError columnError = xmlGridRow.GetColumnError(_datasrc);
			tableCell.Style.Add("border", "1px dotted #FF0000");
			tableCell.Attributes.Add("ErrMsg", columnError.ErrMsg);
			dataValue2 = columnError.BadValue;
		}
		else
		{
			dataValue2 = DoTranslationMap(dataValue);
		}
		CreateChildControl(tableCell, dataValue2);
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentException();
		}
		info.AddValue("ID", _id);
		info.AddValue("DataSrc", _datasrc);
		info.AddValue("Tooltip", _tooltip);
		info.AddValue("HeaderTooltip", _headertooltip);
		info.AddValue("Type", _type);
		info.AddValue("WrapText", _wraptext);
		info.AddValue("Editable", _editable);
		info.AddValue("Changeable", _changeable);
		info.AddValue("SuperEditable", _supereditable);
		info.AddValue("ClientValidation", _clientvalidation);
		info.AddValue("DefaultValue", _defaultvalue);
		info.AddValue("ContextMenuID", _contextMenuID);
		info.AddValue("PageDropdownTemplate", _pagedropdowntemplate);
		info.AddValue("ValidationRules", ValidationRules);
		info.AddValue("HeaderText", HeaderText);
		info.AddValue("HeaderImageUrl", HeaderImageUrl);
		info.AddValue("SortExpression", SortExpression);
		info.AddValue("TranslationMap", _translationmap);
		info.AddValue("Properties", _properties);
		info.AddValue("PageLCID", _pageLCID);
		info.AddValue("ServerCurrency", _serverCurrency);
		info.AddValue("LanguageDirection", _languageDirection.Dir.Equals("rtl"));
		info.AddValue("LanguageCulture", _languageCulture);
		info.AddValue("LocaleCulture", _localeCulture);
	}
}
