using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Mobile.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileTasks : SPMobileComponent
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (Page is SPMobilePage sPMobilePage)
		{
			sPMobilePage.ActivateScriptOnDemandSupport();
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		int result = 0;
		if (int.TryParse(SPMobileUtility.GetParentIdQueryString(), out result))
		{
			AddParentLink(List.GetItemById(result));
		}
		string script = "\r\n                    function mobileTaskCompleteUpdate()\r\n                    {\r\n                        var fieldToReference = 'PercentComplete';\r\n\r\n                        ExecuteOrDelayUntilScriptLoaded(\r\n                            function()\r\n                            {\r\n                                ToggleComplete = function(checkbox, taskId)\r\n                                {\r\n                                    function OnServerCallCompleted(serverSender, serverEvt)\r\n                                    {\r\n                                        checkbox.disabled = false; \r\n                                    }\r\n\r\n                                    var currentWeb = SP.ClientContext.get_current().get_web();\r\n                                    var targetList = currentWeb.get_lists().getById(new SP.Guid('" + List.ID.ToString() + "'));\r\n                                    var item = targetList.getItemById(taskId);\r\n                                    item.retrieve();\r\n\r\n                                    SP.ClientContext.get_current().executeQueryAsync(\r\n                                        function (sender, e)\r\n                                        {\r\n                                            if (item.get_item(fieldToReference) != 1)\r\n                                            {\r\n                                                item.set_item(fieldToReference, 1);\r\n                                            }\r\n                                            else\r\n                                            {\r\n                                                item.set_item(fieldToReference, 0);\r\n                                            }\r\n                                            item.update();\r\n\r\n                                            SP.ClientContext.get_current().executeQueryAsync(OnServerCallCompleted, OnServerCallCompleted);\r\n                                        },\r\n                                        OnServerCallCompleted\r\n                                    );\r\n                                    checkbox.disabled = true;\r\n                                }\r\n                            },\r\n                            'sp.js'\r\n                        );\r\n                        EnsureScriptFunc('sp.js', null, null);\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('mobileTaskCompleteUpdate');\r\n                ";
		SPPageContentManager.RegisterStartupScript(Page, GetType(), "mobileTaskCompleteUpdate", script);
	}

	private void AddParentLink(SPListItem task)
	{
		if (task != null)
		{
			string title = task.Title;
			string text = (string)task["ParentID"];
			string value;
			if (!string.IsNullOrEmpty(text))
			{
				SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(text);
				SPListItem itemById = List.GetItemById(Convert.ToInt32(sPFieldLookupValue.LookupValue, CultureInfo.InvariantCulture));
				value = SPMobileUtility.UpdateQueryVariable(SPAlternateUrl.ContextUri, "ParentId", itemById.ID.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				value = SPMobileUtility.UpdateQueryVariable(SPAlternateUrl.ContextUri, "ParentId", "");
			}
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("a");
			htmlGenericControl.InnerText = title;
			htmlGenericControl.Attributes.Add("href", value);
			htmlGenericControl.Attributes.Add("class", "ms-rteThemeForeColor-5-0");
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.Display, "block");
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.FontSize, "20px");
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginLeft, "5px");
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginRight, "5px");
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginBottom, "20px");
			htmlGenericControl.Style.Add(HtmlTextWriterStyle.TextOverflow, "ellipsis");
			Controls.Add(htmlGenericControl);
		}
	}
}
