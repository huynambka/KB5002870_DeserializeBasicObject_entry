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

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x0200257F RID: 9599
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileTasks : SPMobileComponent
	{
		// Token: 0x06017808 RID: 96264 RVA: 0x008F45EC File Offset: 0x008F27EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			SPMobilePage spmobilePage = this.Page as SPMobilePage;
			if (spmobilePage != null)
			{
				spmobilePage.ActivateScriptOnDemandSupport();
			}
		}

		// Token: 0x06017809 RID: 96265 RVA: 0x008F4618 File Offset: 0x008F2818
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			int num = 0;
			if (int.TryParse(SPMobileUtility.GetParentIdQueryString(), out num))
			{
				this.AddParentLink(this.List.GetItemById(num));
			}
			string text = "\r\n                    function mobileTaskCompleteUpdate()\r\n                    {\r\n                        var fieldToReference = 'PercentComplete';\r\n\r\n                        ExecuteOrDelayUntilScriptLoaded(\r\n                            function()\r\n                            {\r\n                                ToggleComplete = function(checkbox, taskId)\r\n                                {\r\n                                    function OnServerCallCompleted(serverSender, serverEvt)\r\n                                    {\r\n                                        checkbox.disabled = false; \r\n                                    }\r\n\r\n                                    var currentWeb = SP.ClientContext.get_current().get_web();\r\n                                    var targetList = currentWeb.get_lists().getById(new SP.Guid('" + this.List.ID.ToString() + "'));\r\n                                    var item = targetList.getItemById(taskId);\r\n                                    item.retrieve();\r\n\r\n                                    SP.ClientContext.get_current().executeQueryAsync(\r\n                                        function (sender, e)\r\n                                        {\r\n                                            if (item.get_item(fieldToReference) != 1)\r\n                                            {\r\n                                                item.set_item(fieldToReference, 1);\r\n                                            }\r\n                                            else\r\n                                            {\r\n                                                item.set_item(fieldToReference, 0);\r\n                                            }\r\n                                            item.update();\r\n\r\n                                            SP.ClientContext.get_current().executeQueryAsync(OnServerCallCompleted, OnServerCallCompleted);\r\n                                        },\r\n                                        OnServerCallCompleted\r\n                                    );\r\n                                    checkbox.disabled = true;\r\n                                }\r\n                            },\r\n                            'sp.js'\r\n                        );\r\n                        EnsureScriptFunc('sp.js', null, null);\r\n                    }\r\n                    _spBodyOnLoadFunctionNames.push('mobileTaskCompleteUpdate');\r\n                ";
			SPPageContentManager.RegisterStartupScript(this.Page, base.GetType(), "mobileTaskCompleteUpdate", text);
		}

		// Token: 0x0601780A RID: 96266 RVA: 0x008F4688 File Offset: 0x008F2888
		private void AddParentLink(SPListItem task)
		{
			if (task != null)
			{
				string title = task.Title;
				string text = (string)task["ParentID"];
				string text2;
				if (!string.IsNullOrEmpty(text))
				{
					SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(text);
					SPListItem itemById = this.List.GetItemById(Convert.ToInt32(spfieldLookupValue.LookupValue, CultureInfo.InvariantCulture));
					text2 = SPMobileUtility.UpdateQueryVariable(SPAlternateUrl.ContextUri, "ParentId", itemById.ID.ToString(CultureInfo.InvariantCulture));
				}
				else
				{
					text2 = SPMobileUtility.UpdateQueryVariable(SPAlternateUrl.ContextUri, "ParentId", "");
				}
				HtmlGenericControl htmlGenericControl = new HtmlGenericControl("a");
				htmlGenericControl.InnerText = title;
				htmlGenericControl.Attributes.Add("href", text2);
				htmlGenericControl.Attributes.Add("class", "ms-rteThemeForeColor-5-0");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.Display, "block");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.FontSize, "20px");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginLeft, "5px");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginRight, "5px");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.MarginBottom, "20px");
				htmlGenericControl.Style.Add(HtmlTextWriterStyle.TextOverflow, "ellipsis");
				this.Controls.Add(htmlGenericControl);
			}
		}
	}
}
