using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Search.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class PrioritizedLocationPicker : Control, INamingContainer
{
	private ushort _MaxLocations = 10;

	private ushort _DefaultEmptyLocations = 2;

	private string _LocationPriorityList;

	private string _NoneLabel = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_NoneDropDownListOption_Label);

	private string _RemoveLabel = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_RemoveButton_Label);

	private string _AddLabel = WebPartPlatform.Current.GetLocResourceString(LocStringId.SearchResults_AddButton_Label);

	private List<CheckBox> _CheckBoxArrayList = new List<CheckBox>();

	private List<DropDownList> _DropDownArrayList = new List<DropDownList>();

	private List<HtmlGenericControl> _SelctorRowDivsArrayList = new List<HtmlGenericControl>();

	private HtmlGenericControl _RemoveButton;

	private HtmlGenericControl _AddButton;

	private int _LastVisibleLocationRow;

	public ushort MaximumLocations
	{
		get
		{
			return _MaxLocations;
		}
		set
		{
			_MaxLocations = value;
		}
	}

	public string LocationPriorityList
	{
		get
		{
			return _LocationPriorityList;
		}
		set
		{
			_LocationPriorityList = value;
		}
	}

	protected override void CreateChildControls()
	{
		if (SearchContext.Current == null)
		{
			ULS.SendTraceTag(1684943984u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "PrioritizedLocationPicker: SearchContext.Current is null. Not creating any child controls.");
			return;
		}
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		CreateLocationRows(htmlGenericControl);
		CreateButtons(htmlGenericControl);
		Controls.Add(htmlGenericControl);
		foreach (CheckBox checkBoxArray in _CheckBoxArrayList)
		{
			checkBoxArray.Attributes["onClick"] = "javascript:UpdateCheckedCheckBoxes(this,'" + SPHttpUtility.EcmaScriptStringLiteralEncode(_RemoveButton.ClientID) + "');";
		}
		_RemoveButton.Attributes["onClick"] = "javascript:Remove(this,'" + SPHttpUtility.EcmaScriptStringLiteralEncode(_AddButton.ClientID) + "');";
		base.CreateChildControls();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (!Page.IsPostBack)
		{
			return;
		}
		string text = string.Empty;
		foreach (DropDownList dropDownArray in _DropDownArrayList)
		{
			if (dropDownArray == null)
			{
				ULS.SendTraceTag(1684943985u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "PrioritizedLocationPicker: locDropDown is null. Skipping the drop down list.");
			}
			else if (dropDownArray.SelectedIndex > 0)
			{
				string selectedValue = dropDownArray.SelectedValue;
				if (string.IsNullOrEmpty(selectedValue))
				{
					ULS.SendTraceTag(1684943986u, ULSCat.msoulscat_SEARCH_Query, ULSTraceLevel.High, "PrioritizedLocationPicker: Selected value for location drop down in null or empty. Skipping storing the value for this drop down list.");
				}
				else
				{
					text = ((!string.IsNullOrEmpty(text)) ? (text + ";" + selectedValue) : selectedValue);
				}
			}
		}
		_LocationPriorityList = text;
	}

	protected override void OnPreRender(EventArgs e)
	{
		EnsureChildControls();
		if (!Page.ClientScript.IsStartupScriptRegistered(typeof(PrioritizedLocationPicker), "PrioritizedLocationPickerScripts"))
		{
			Page.ClientScript.RegisterStartupScript(typeof(PrioritizedLocationPicker), "PrioritizedLocationPickerScripts", GetScripts());
		}
		base.OnPreRender(e);
	}

	private void CreateButtons(Control Parent)
	{
		_RemoveButton = new HtmlGenericControl("input");
		_RemoveButton.Attributes["type"] = "button";
		_RemoveButton.Attributes["class"] = "ms-buttonheightwidth";
		_RemoveButton.Attributes["value"] = HttpEncodingUtility.HtmlAttributeEncode(_RemoveLabel);
		_RemoveButton.Disabled = true;
		Parent.Controls.Add(_RemoveButton);
		Parent.Controls.Add(new LiteralControl("<IMG SRC=\"/_layouts/images/blank.gif\" width=\"50px\" height=1 alt=\"\">"));
		_AddButton = new HtmlGenericControl("input");
		_AddButton.Attributes["type"] = "button";
		_AddButton.Attributes["class"] = "ms-buttonheightwidth";
		_AddButton.Attributes["value"] = HttpEncodingUtility.HtmlAttributeEncode(_AddLabel);
		_AddButton.Attributes["onClick"] = "javascript:Add(this);";
		Parent.Controls.Add(_AddButton);
	}

	private void CreateLocationRows(Control Parent)
	{
		LocationConfigurationCollection locationConfigurations = LocationCacheManager.GetLocationCache((SearchServiceApplicationProxy)SearchServiceApplicationProxy.GetProxy(SPServiceContext.Current), forceRefresh: false).LocationConfigurations;
		if (string.IsNullOrEmpty(LocationPriorityList))
		{
			AddDefaultLocationRows(locationConfigurations, Parent);
			return;
		}
		string[] array = LocationPriorityList.Split(new string[1] { ";" }, StringSplitOptions.RemoveEmptyEntries);
		if (array == null || array.Length <= 0)
		{
			AddDefaultLocationRows(locationConfigurations, Parent);
			return;
		}
		int i = 0;
		string[] array2 = array;
		foreach (string selctedLocationInternalName in array2)
		{
			AddLocationSelectorRow(Parent, locationConfigurations, i + 1 + ".", _NoneLabel, selctedLocationInternalName, IsHidden: false);
			_LastVisibleLocationRow = i;
			i++;
		}
		for (; i < _MaxLocations; i++)
		{
			int num = i + 1;
			bool isHidden = true;
			if (i < _DefaultEmptyLocations)
			{
				isHidden = false;
				_LastVisibleLocationRow = i;
			}
			AddLocationSelectorRow(Parent, locationConfigurations, num + ".", _NoneLabel, null, isHidden);
		}
	}

	private void AddDefaultLocationRows(LocationConfigurationCollection LocationConfigurations, Control Parent)
	{
		if (LocationConfigurations == null)
		{
			throw new ArgumentNullException("LocationConfigurations");
		}
		for (int i = 0; i < _DefaultEmptyLocations; i++)
		{
			AddLocationSelectorRow(Parent, LocationConfigurations, i + 1 + ".", _NoneLabel, null, IsHidden: false);
			_LastVisibleLocationRow = i;
		}
	}

	private void AddLocationSelectorRow(Control Parent, LocationConfigurationCollection LocationConfigurations, string CheckBoxLabel, string DDListNoneSelectionLabel, string SelctedLocationInternalName, bool IsHidden)
	{
		if (Parent == null)
		{
			throw new ArgumentNullException("Parent");
		}
		if (LocationConfigurations == null)
		{
			throw new ArgumentNullException("LocationConfigurations");
		}
		HtmlGenericControl htmlGenericControl = new HtmlGenericControl("div");
		if (IsHidden)
		{
			htmlGenericControl.Style.Add("display", "none");
		}
		CheckBox checkBox = new CheckBox();
		checkBox.AutoPostBack = false;
		checkBox.Attributes["style"] = "padding-right: 5px;";
		if (!string.IsNullOrEmpty(CheckBoxLabel))
		{
			checkBox.Text = SPHttpUtility.HtmlEncode(CheckBoxLabel);
		}
		else
		{
			checkBox.Text = string.Empty;
		}
		htmlGenericControl.Controls.Add(checkBox);
		_CheckBoxArrayList.Add(checkBox);
		DropDownList dropDownList = new DropDownList();
		int num = 0;
		int selectedIndex = -1;
		if (!string.IsNullOrEmpty(DDListNoneSelectionLabel))
		{
			ListItem item = new ListItem(DDListNoneSelectionLabel, "None");
			dropDownList.Items.Add(item);
			selectedIndex = 0;
			num++;
		}
		foreach (LocationConfiguration LocationConfiguration in LocationConfigurations)
		{
			try
			{
				ListItem item2 = new ListItem(LocationConfiguration.Name, LocationConfiguration.InternalName);
				dropDownList.Items.Add(item2);
				if (!string.IsNullOrEmpty(SelctedLocationInternalName) && LocationConfiguration.InternalName.Equals(SelctedLocationInternalName, StringComparison.Ordinal))
				{
					selectedIndex = num;
				}
				num++;
			}
			catch (UnauthorizedAccessException)
			{
			}
		}
		dropDownList.SelectedIndex = selectedIndex;
		htmlGenericControl.Controls.Add(dropDownList);
		_DropDownArrayList.Add(dropDownList);
		Parent.Controls.Add(htmlGenericControl);
		_SelctorRowDivsArrayList.Add(htmlGenericControl);
	}

	private string GetScripts()
	{
		if (_CheckBoxArrayList == null || _CheckBoxArrayList.Count <= 0 || _DropDownArrayList == null || _DropDownArrayList.Count <= 0 || _SelctorRowDivsArrayList == null || _SelctorRowDivsArrayList.Count <= 0)
		{
			return string.Empty;
		}
		if (_SelctorRowDivsArrayList.Count != _CheckBoxArrayList.Count || _SelctorRowDivsArrayList.Count != _DropDownArrayList.Count)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n<script type=\"text/javascript\" language=\"javascript\">\r\nvar arrDivIds = new Array();var arrCBIds = new Array();var arrDDLIds = new Array(); var checkedCheckBoxes = 0;var lastVisibleRowIdx = 1;");
		for (int i = 0; i < _SelctorRowDivsArrayList.Count; i++)
		{
			stringBuilder.Append("arrDivIds[" + i + "] = '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(_SelctorRowDivsArrayList[i].ClientID));
			stringBuilder.Append("';");
			stringBuilder.Append("arrCBIds[" + i + "] = '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(_CheckBoxArrayList[i].ClientID));
			stringBuilder.Append("';");
			stringBuilder.Append("arrDDLIds[" + i + "] = '");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(_DropDownArrayList[i].ClientID));
			stringBuilder.Append("';");
		}
		stringBuilder.Append("\r\nfunction UpdateCheckedCheckBoxes(chkBox, removeBtnId)\r\n{\r\n  if(chkBox == null)\r\n    return;\r\n  if(chkBox.checked)\r\n  {\r\n    checkedCheckBoxes++;\r\n  }\r\n  else\r\n  {\r\n    checkedCheckBoxes--;\r\n  }\r\n  if(checkedCheckBoxes <= 0)\r\n  {\r\n    checkedCheckBoxes = 0;\r\n    SetDisabledProperty(removeBtnId, true);\r\n  }\r\n  else\r\n  {\r\n    SetDisabledProperty(removeBtnId, false);\r\n  }\r\n}\r\nfunction Add(button)\r\n{\r\n  if (lastVisibleRowIdx == arrDivIds.length - 1)\r\n     button.disabled = true;\r\n  lastVisibleRowIdx++;\r\n  SetDisplayValue(arrDivIds[lastVisibleRowIdx], 'block');\r\n  if (lastVisibleRowIdx == arrDivIds.length - 1)\r\n     button.disabled = true;\r\n  \r\n}\r\nfunction Remove(button, addBtnId)\r\n{\r\n  var firstCheckedIdx = -1;\r\n  var totalChecked = 0;\r\n  var totalVisible = 0;\r\n  for(i = 0; i < arrCBIds.length; i++)\r\n  {\r\n     if(IsChecked(arrCBIds[i]))\r\n     {\r\n       if(firstCheckedIdx == -1)\r\n          firstCheckedIdx = i;\r\n\r\n       totalChecked++;\r\n     }\r\n     if(IsVisible(arrDivIds[i]))\r\n     {\r\n       totalVisible++;\r\n     }\r\n  }\r\n  if (totalChecked <= 0 || firstCheckedIdx <0)\r\n     button.disabled = true;\r\n\r\n  var lastCopiedLocation = firstCheckedIdx;\r\n  lastVisibleRowIdx = firstCheckedIdx - 1;\r\n  for(to = firstCheckedIdx; to < arrCBIds.length; to++)\r\n  {\r\n     SetddlSelectedIndex(arrDDLIds[to], 0);\r\n     SetCheckedValue(arrCBIds[to], false);\r\n     var from = FindNextLocationToCopyFrom(lastCopiedLocation + 1, totalVisible- 1);\r\n     if(from == -1)\r\n     {\r\n       break;\r\n     }\r\n     var valueToCopy = GetddlSelectedIndex(arrDDLIds[from]);\r\n     if (valueToCopy == -1)\r\n       continue;\r\n     SetddlSelectedIndex(arrDDLIds[to],valueToCopy);\r\n     lastVisibleRowIdx = to;\r\n     lastCopiedLocation = from;\r\n  }\r\n  HideExtraRows(lastVisibleRowIdx + 1);\r\n  checkedCheckBoxes = 0;\r\n  SetDisabledProperty(addBtnId, false);\r\n  button.disabled = true;\r\n}\r\nfunction HideExtraRows(startIdx)\r\n{\r\n  for(i=startIdx; i<arrDDLIds.length; i++)\r\n  {\r\n    SetddlSelectedIndex(arrDDLIds[i], 0);\r\n    SetCheckedValue(arrCBIds[i], false);\r\n    SetDisplayValue(arrDivIds[i], 'none');\r\n  }\r\n}\r\nfunction FindNextLocationToCopyFrom(start, end)\r\n{\r\n  if(start > end)\r\n    return -1;\r\n  for(j=start; j<=end; j++)\r\n  {\r\n    if(!IsChecked(arrCBIds[j]))\r\n    {\r\n       return j;\r\n    }\r\n  }\r\n  return -1;\r\n}\r\nfunction GetddlSelectedIndex(ddlId)\r\n{\r\n  if (ddlId == null)\r\n    return -1;\r\n  var ctrl = document.getElementById(ddlId);\r\n  if (ctrl == null)\r\n    return -1;\r\n  return ctrl.selectedIndex;\r\n}\r\nfunction SetddlSelectedIndex(ddlId, index)\r\n{\r\n  if (ddlId == null)\r\n    return;\r\n  var ctrl = document.getElementById(ddlId);\r\n  if (ctrl == null)\r\n    return;\r\n  ctrl.selectedIndex = index;\r\n}\r\nfunction SetCheckedValue(cbId, value)\r\n{\r\n  if (cbId == null)\r\n    return;\r\n  var ctrl = document.getElementById(cbId);\r\n  if (ctrl == null)\r\n    return;\r\n  ctrl.checked = value;\r\n}\r\nfunction IsChecked(cbId)\r\n{\r\n  if (cbId == null)\r\n    return false;\r\n  var ctrl = document.getElementById(cbId);\r\n  if (ctrl == null)\r\n    return false;\r\n  return ctrl.checked;\r\n}\r\nfunction IsVisible(divId)\r\n{\r\n  if (divId == null)\r\n    return false;\r\n  var ctrl = document.getElementById(divId);\r\n  if (ctrl == null)\r\n    return false;\r\n  if (ctrl.style.display == 'none')\r\n    return false;\r\n\r\n  return true;\r\n}\r\nfunction SetDisplayValue(divId, val)\r\n{\r\n  if (divId == null)\r\n    return;\r\n  var ctrl = document.getElementById(divId);\r\n  if (ctrl == null)\r\n    return;\r\n  ctrl.style.display = val;\r\n}\r\n");
		stringBuilder.Append("</script>");
		return stringBuilder.ToString();
	}
}
