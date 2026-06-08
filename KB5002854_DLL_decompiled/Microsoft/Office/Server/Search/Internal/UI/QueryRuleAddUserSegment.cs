using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Query.Pipeline;
using Microsoft.Office.Server.Search.Query.Rules;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Search.Internal.UI;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class QueryRuleAddUserSegment : SearchObjectAdminPageBase
{
	protected TextBox titleTextBox;

	protected LinkButton addUserSegmentTerm;

	protected System.Web.UI.WebControls.Label pageLevelError;

	protected RadioButton newUserSegment;

	protected RadioButton existingUserSegment;

	protected Button cmdOK;

	protected Button btnCancel;

	protected Table userSegmentTermsTable;

	protected Literal pageHeader;

	protected Literal pageTitle;

	protected HtmlGenericControl AddNewUserSegment;

	protected HtmlGenericControl UseExistingUserSegment;

	protected HtmlGenericControl chooseForm;

	protected InputFormRequiredFieldValidator valTitle;

	protected TextBox filterTextBox;

	protected ListBox existingUserSegments;

	protected HiddenField fltResultsHidden;

	protected HiddenField userSegmentTermsHidden;

	protected HiddenField userSegmentHidden;

	private QueryRuleManager queryRuleManager;

	private UserSegmentCollection srcRuleSegments;

	public QueryRuleManager QueryRuleManager
	{
		get
		{
			if (queryRuleManager == null)
			{
				if (_PageLevel == SearchObjectLevel.Ssa)
				{
					queryRuleManager = new QueryRuleManager(_SearchApplication as SearchServiceApplication);
				}
				else
				{
					queryRuleManager = new QueryRuleManager(_SearchApplication as SearchServiceApplicationProxy);
				}
			}
			return queryRuleManager;
		}
		set
		{
			queryRuleManager = value;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		pageLevelError.Text = string.Empty;
		string value = ((Page)(object)this).Request.Params["edit"];
		string text = ((Page)(object)this).Request.Params["sourceRuleId"];
		Guid result = Guid.Empty;
		if (!string.IsNullOrEmpty(text) && !Guid.TryParse(text, out result))
		{
			throw new InvalidOperationException();
		}
		if (!string.IsNullOrEmpty(value))
		{
			List<UserSegmentTermData> list = new List<UserSegmentTermData>();
			TaxonomySession taxonomySession = new TaxonomySession(((UnsecuredLayoutsPageBase)this).Site);
			if (result != Guid.Empty)
			{
				QueryRuleCollection queryRules = QueryRuleManager.GetQueryRules(new SearchObjectFilter(_PageOwner));
				if (queryRules != null && queryRules.Contains(result))
				{
					QueryRule queryRule = queryRules[result];
					srcRuleSegments = QueryRuleManager.GetUserSegments(new SearchObjectFilter(queryRule.Owner));
				}
			}
			if (!((Page)(object)this).IsPostBack)
			{
				string input = ((Page)(object)this).Request.Params["usersegmentid"];
				if (Guid.TryParse(input, out var result2))
				{
					UserSegmentCollection userSegments = QueryRuleManager.GetUserSegments(new SearchObjectFilter(_PageOwner));
					UserSegment userSegment = null;
					if (!userSegments.Contains(result2) && srcRuleSegments != null)
					{
						UserSegment userSegment2 = null;
						if (srcRuleSegments.Contains(result2))
						{
							userSegment2 = srcRuleSegments[result2];
							if (userSegments.Contains(userSegment2.DisplayName))
							{
								userSegment2 = userSegments[userSegment2.DisplayName];
							}
							userSegment = userSegment2;
						}
					}
					if (userSegment == null && userSegments.Contains(result2))
					{
						userSegment = userSegments[result2];
					}
					titleTextBox.Text = userSegment.DisplayName;
					foreach (Guid term2 in userSegment.Terms)
					{
						string id = term2.ToString();
						string text2 = term2.ToString();
						Term term = taxonomySession.GetTerm(term2);
						if (term != null)
						{
							text2 = term.Name;
						}
						else
						{
							text2 = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.UserSegment_TermDoesNotExist));
							pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.UserSegment_TermDoesNotExistErrorMessage));
						}
						list.Add(new UserSegmentTermData
						{
							Id = id,
							Name = text2
						});
					}
					userSegmentTermsHidden.Value = list.ToArray().ToJson();
					userSegmentHidden.Value = userSegment.Id.ToString();
				}
			}
			else
			{
				UserSegmentTermData[] array = JsonSerializer.FromJson<UserSegmentTermData[]>(userSegmentTermsHidden.Value);
				if (array != null)
				{
					list = array.ToList();
				}
			}
			PopulateUserSegmentTerms(list);
		}
		else if (!((Page)(object)this).IsPostBack)
		{
			UserSegmentCollection userSegments2 = QueryRuleManager.GetUserSegments(new SearchObjectFilter(_PageOwner));
			if (userSegments2.Count > 0)
			{
				chooseForm.Style.Add("display", "block");
			}
			existingUserSegments.Items.Clear();
			foreach (UserSegment item in userSegments2)
			{
				existingUserSegments.Items.Add(new ListItem(item.DisplayName, item.Id.ToString()));
			}
			UserSegmentTermData[] array2 = JsonSerializer.FromJson<UserSegmentTermData[]>(userSegmentTermsHidden.Value);
			if (array2 != null)
			{
				List<UserSegmentTermData> list2 = array2.ToList();
				if (list2.Count > 0)
				{
					PopulateUserSegmentTerms(list2);
				}
			}
		}
		pageTitle.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.AddUserSegment_PageTitle_Text));
		pageHeader.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.AddUserSegment_PageTitle_Text));
		if (((Page)(object)this).IsPostBack && existingUserSegment.Checked)
		{
			((WebControl)(object)valTitle).Enabled = false;
		}
		if (!((Page)(object)this).IsPostBack)
		{
			titleTextBox.Focus();
		}
		RegisterScripts();
	}

	protected void OnClickOK(object sender, EventArgs e)
	{
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		SearchObjectFilter filter = new SearchObjectFilter(_PageOwner);
		UserSegmentCollection userSegments = QueryRuleManager.GetUserSegments(filter);
		UserSegment userSegment = null;
		Guid sourceSegmentId = Guid.Empty;
		if (existingUserSegment.Checked)
		{
			ListItem selectedItem = existingUserSegments.SelectedItem;
			if (selectedItem == null)
			{
				pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.UserSegment_NoUserSegmentSelectedError));
				return;
			}
			if (Guid.TryParse(selectedItem.Value, out var result))
			{
				userSegment = userSegments[result];
			}
		}
		else
		{
			string text = titleTextBox.Text;
			string value = ((Page)(object)this).Request.Params["edit"];
			string value2 = userSegmentTermsHidden.Value;
			if (string.IsNullOrEmpty(value2))
			{
				pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.UserSegment_NoTermsError));
				return;
			}
			UserSegmentTermData[] array = JsonSerializer.FromJson<UserSegmentTermData[]>(value2);
			if (array.Length == 0)
			{
				pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.UserSegment_NoTermsError));
				return;
			}
			if (!string.IsNullOrEmpty(value))
			{
				if (Guid.TryParse(userSegmentHidden.Value, out var result2))
				{
					if (userSegments.Contains(result2))
					{
						userSegment = userSegments[result2];
					}
					if (userSegment == null)
					{
						UserSegment userSegment2 = null;
						if (srcRuleSegments.Contains(result2))
						{
							userSegment2 = srcRuleSegments[result2];
							sourceSegmentId = result2;
						}
						if (userSegment2 != null && userSegments.Contains(userSegment2.DisplayName))
						{
							userSegment = userSegments[userSegment2.DisplayName];
						}
						else
						{
							if (string.IsNullOrWhiteSpace(text))
							{
								pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.UserSegment_TitleEmptyError));
								return;
							}
							if (userSegments.Contains(text))
							{
								pageLevelError.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.UserSegment_AlreadyExistsError), new object[1] { text }));
								return;
							}
							userSegment = userSegments.CreateUserSegment(text, "", deleteIfUnused: true);
						}
					}
				}
			}
			else
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.UserSegment_TitleEmptyError));
					return;
				}
				if (userSegments.Contains(text))
				{
					pageLevelError.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.UserSegment_AlreadyExistsError), new object[1] { text }));
					return;
				}
				try
				{
					userSegment = userSegments.CreateUserSegment(text, "", deleteIfUnused: true);
				}
				catch (SearchObjectDuplicateNameException)
				{
					pageLevelError.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.UserSegment_AlreadyExistsError), new object[1] { text }));
					return;
				}
				catch (ArgumentException)
				{
					pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.UserSegment_TitleToLongError));
					return;
				}
			}
			if (userSegment != null)
			{
				if (!userSegment.DisplayName.Equals(text, StringComparison.CurrentCulture))
				{
					try
					{
						userSegment.DisplayName = text;
					}
					catch (ArgumentOutOfRangeException)
					{
						pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.UserSegment_TitleToLongError));
						return;
					}
				}
				if (array.Length > 0)
				{
					List<Guid> list = new List<Guid>();
					List<Guid> list2 = new List<Guid>();
					UserSegmentTermData[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						UserSegmentTermData userSegmentTermData = array2[i];
						if (Guid.TryParse(userSegmentTermData.Id, out var result3))
						{
							if (!userSegment.Terms.Contains(result3))
							{
								userSegment.Terms.Add(result3);
							}
							list.Add(result3);
						}
					}
					foreach (Guid term in userSegment.Terms)
					{
						if (!list.Contains(term))
						{
							list2.Add(term);
						}
					}
					foreach (Guid item in list2)
					{
						userSegment.Terms.Remove(item);
					}
					try
					{
						userSegment.Update();
					}
					catch (SearchObjectDuplicateNameException)
					{
						pageLevelError.Text = SPHttpUtility.HtmlEncode(string.Format(CultureInfo.CurrentUICulture, StringResourceManager.GetString(LocStringId.UserSegment_AlreadyExistsError), new object[1] { text }));
						return;
					}
					catch (ArgumentException)
					{
						pageLevelError.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.UserSegment_TitleToLongError));
						return;
					}
				}
			}
		}
		if (userSegment != null)
		{
			ReturnUserSegment(userSegment, sourceSegmentId);
		}
	}

	protected void OnClickSearch(object sender, EventArgs e)
	{
		AddNewUserSegment.Attributes.Add("style", "display:none");
		UseExistingUserSegment.Attributes.Add("style", "display:block");
		fltResultsHidden.Value = SPHttpUtility.HtmlEncode("1");
		FillUserSegments(filterTextBox.Text);
	}

	private void FillUserSegments(string filter)
	{
		existingUserSegments.Items.Clear();
		existingUserSegments.SelectedIndex = -1;
		UserSegmentCollection userSegments = QueryRuleManager.GetUserSegments(new SearchObjectFilter(_PageOwner));
		foreach (UserSegment item2 in userSegments)
		{
			if (string.IsNullOrEmpty(filter) || item2.DisplayName.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				ListItem item = new ListItem(item2.DisplayName, item2.Id.ToString());
				existingUserSegments.Items.Add(item);
			}
		}
	}

	private void ReturnUserSegment(UserSegment userSegment, Guid sourceSegmentId)
	{
		if (SPContext.Current.IsPopUI)
		{
			ScriptManager.RegisterStartupScript((Page)(object)this, ((object)this).GetType(), "__OKBUTTON__", "<script type='text/javascript'> \r\n                        var ret = new Array();\r\n                        ret['DisplayName'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(userSegment.DisplayName) + "';ret['sourceControl'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Page)(object)this).Request.Params["sourceControl"]) + "'; ret['userSegmentId'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(userSegment.Id.ToString()) + "'; ret['srcUserSegmentId'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((sourceSegmentId != Guid.Empty) ? sourceSegmentId.ToString() : "") + "'; ret['persistId'] = '" + SPHttpUtility.EcmaScriptStringLiteralEncode(((Page)(object)this).Request.Params["persistId"]) + "';\r\n                        window.frameElement.commonModalDialogClose(1, ret);\r\n                    </script>", addScriptTags: false);
		}
	}

	private void RegisterScripts()
	{
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "Srch.Resources.resx", false, true);
		addUserSegmentTerm.Attributes.Add("onclick", "OnAddUserSegmentTerm('" + SPHttpUtility.EcmaScriptStringLiteralEncode(userSegmentTermsTable.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(userSegmentTermsHidden.ClientID) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(SearchObjectAdminPageBase.LevelParameterValues[_PageLevel ?? SearchObjectLevel.Ssa]) + "','" + SPHttpUtility.EcmaScriptStringLiteralEncode(base.SearchApplicationId.ToString()) + "'); return false;");
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("\r\n                <script type='text/javascript'>\r\n\r\n                if (_spBodyOnLoadFunctionNames != null)\r\n                {\r\n                    _spBodyOnLoadFunctionNames.push('EnsureSection');\r\n                }\r\n\r\n                function EnsureSection()\r\n                {\r\n                    var existingRadioButton = document.getElementById('" + existingUserSegment.ClientID + "');\r\n                    if (existingRadioButton && existingRadioButton.checked == true)\r\n                    {\r\n                        ChangeSection('SelectExistingUserSegment');\r\n                    } else {\r\n                        ChangeSection('AddUserSegment');\r\n                    }\r\n\r\n                }\r\n\r\n\r\n                function ClearErrorMessage()\r\n                {\r\n                    var errorMessage = document.getElementById('" + pageLevelError.ClientID + "');\r\n                    if (errorMessage) \r\n                    {\r\n                        errorMessage.innerHTML = '';\r\n                    }\r\n                }\r\n\r\n                function RemoveFromUITable(tableId, itemId)\r\n                {\r\n                    // get table page table\r\n                    var dataTable = document.getElementById(tableId);\r\n\r\n                    // get row where itemId exist in the 0 column\r\n                    var rownum = GetRowByHiddenId(dataTable, itemId);\r\n\r\n                    if (rownum >= 0)\r\n                    {\r\n                        dataTable.deleteRow(rownum);\r\n                    }\r\n\r\n                    return dataTable.rows.length;\r\n                }\r\n\r\n                function RemoveFromPersistedData(controlId, itemId)\r\n                {\r\n                    // get control where persited data are located\r\n                    var dataCtrl = document.getElementById(controlId);\r\n\r\n                    // parse persisted data\r\n                    EnsureScript('SP.js', TypeofFullName('SP.js'), null);\r\n                    var data = SP.ClientContext.get_current().parseObjectFromJsonString(dataCtrl.value, true);\r\n                    for (var i = 0; i < data.length; i++)\r\n                    {\r\n                        // find object with Id field equal to itemId\r\n                        if (data[i].Id == itemId)\r\n                        {\r\n                            data.splice(i, 1);\r\n\r\n                            // serialize data back\r\n                            dataCtrl.value = Sys.Serialization.JavaScriptSerializer.serialize(data)\r\n                            break;\r\n                        }\r\n                    }\r\n                }\r\n\r\n                function OnRemoveIdName(tableId, itemId, persistControlId, focusCtrlId)\r\n                {\r\n                    // remove from table of names\r\n                    RemoveFromUITable(tableId, itemId)\r\n\r\n                    // persist data\r\n                    RemoveFromPersistedData(persistControlId, itemId)\r\n\r\n                    // set focus\r\n                    if (focusCtrlId)\r\n                    {\r\n                        var ctrl = document.getElementById(focusCtrlId);\r\n                        if (ctrl != undefined)\r\n                        {\r\n                            ctrl.focus();\r\n                        }\r\n                    }\r\n                }\r\n\r\n\r\n            // return row index of a table which has a customId set in row 0\r\n                function GetRowByHiddenId(table, customId)\r\n                {\r\n                    // search for corresponding source\r\n                    for (var row = 0; row < table.rows.length; row++)\r\n                    {\r\n                        var curRow = table.rows[row];\r\n                        if (curRow.cells.length > 0)\r\n                        {\r\n                            var curCell = curRow.cells[0];\r\n                            if (curCell.childNodes[0].nodeValue == customId)\r\n                            {\r\n                                return row;\r\n                            }\r\n                        }\r\n                    }\r\n\r\n                    return -1;\r\n                }\r\n            \r\n                function AddIdNameItem(tableId, name, id, persistId, addLinkId)\r\n                {\r\n                // get table of current source.\r\n                var table = document.getElementById(tableId);\r\n\r\n                var rownum = GetRowByHiddenId(table, id);\r\n\r\n                if (rownum >= 0)\r\n                {\r\n                    // entry with same id is already in the table\r\n                    return;\r\n                }\r\n\r\n                // add info to persistent data so it is not lost on postback\r\n                var persist = document.getElementById(persistId);\r\n                var data = SP.ClientContext.get_current().parseObjectFromJsonString(persist.value, true);\r\n                var newItem = new Object();\r\n                newItem.Id = id;\r\n                newItem.Name = name;\r\n\r\n                if (data == null)\r\n                {\r\n                    data = new Array();\r\n                }\r\n\r\n                data[data.length] = newItem;\r\n\r\n                persist.value = Sys.Serialization.JavaScriptSerializer.serialize(data);\r\n\r\n                tr=document.createElement('tr');\r\n\r\n                tdName=document.createElement('td');\r\n                \r\n                nameTxt=document.createTextNode(name);\r\n                tdName.appendChild(nameTxt);");
		stringBuilder.Append("\r\n                        tdRemove=document.createElement('td');\r\n                        remove=document.createElement('A');\r\n                        remove.innerHTML='");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Remove_Link)));
		stringBuilder.Append("';\r\n                        remove.setAttribute('onclick', 'OnRemoveIdName(\\'' + tableId + '\\', \\'' + id + '\\', \\'' + persistId + '\\', \\'' + addLinkId + '\\'); return false;');\r\n                        remove.href='#';\r\n                        tdRemove.appendChild(remove);\r\n\r\n                        tdId=document.createElement('td');\r\n                        tdId.style.display='none';\r\n                        idTxt=document.createTextNode(id);\r\n                        tdId.appendChild(idTxt);\r\n\r\n                        tr.appendChild(tdId);\r\n                        tr.appendChild(tdName);\r\n                        tr.appendChild(tdRemove);\r\n                        ");
		stringBuilder.Append("\r\n                    table.appendChild(tr);\r\n                    }\r\n                    </script>");
		((Control)(object)this).Page.ClientScript.RegisterClientScriptBlock(((object)this).GetType(), "__AddUserSegmentScripts__", stringBuilder.ToString());
	}

	private void PopulateUserSegmentTerms(List<UserSegmentTermData> list)
	{
		foreach (UserSegmentTermData item in list)
		{
			TableRow tableRow = new TableRow();
			TableCell tableCell = new TableCell();
			tableCell.Text = SPHttpUtility.NoEncode(item.Id);
			tableCell.Style["display"] = "none";
			tableRow.Cells.Add(tableCell);
			string name = item.Name;
			TableCell tableCell2 = new TableCell();
			tableCell2.Text = SPHttpUtility.HtmlEncode(name);
			tableRow.Cells.Add(tableCell2);
			TableCell tableCell3 = new TableCell();
			LinkButton linkButton = new LinkButton();
			string value = string.Format(CultureInfo.InvariantCulture, "OnRemoveIdName('{0}','{1}','{2}','{3}'); return false;", SPHttpUtility.EcmaScriptStringLiteralEncode(userSegmentTermsTable.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(item.Id), SPHttpUtility.EcmaScriptStringLiteralEncode(userSegmentTermsHidden.ClientID), SPHttpUtility.EcmaScriptStringLiteralEncode(addUserSegmentTerm.ClientID));
			linkButton.Attributes.Add("onclick", value);
			linkButton.Text = SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.EditQueryRule_Remove_Link));
			tableCell3.Controls.Add(linkButton);
			tableRow.Cells.Add(tableCell3);
			userSegmentTermsTable.Rows.Add(tableRow);
		}
	}
}
