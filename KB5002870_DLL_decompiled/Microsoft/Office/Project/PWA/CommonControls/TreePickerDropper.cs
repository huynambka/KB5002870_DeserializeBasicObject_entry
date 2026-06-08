using System;
using System.Collections;
using System.Web.UI;
using Microsoft.Office.Project.Server.ClientOM;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.CommonControls;

public class TreePickerDropper : Control
{
	public string FieldName { get; set; }

	public string TargetDivID { get; set; }

	public TreePickerDataModel Model { get; set; }

	public ArrayList Preselected { get; set; }

	public SelectionModel SelectionMode { get; set; }

	public SelectionOptions SelectionOptions { get; set; }

	public SearchMode SearchOptions { get; set; }

	public string CallbackFunction { get; set; }

	public int Width { get; set; }

	public int Height { get; set; }

	public string TreePickerClientObj => $"treepicker_{TargetDivID}";

	public TreePickerDropper()
	{
		Width = 420;
		Height = 250;
		CallbackFunction = "TreePickerCallback";
		SelectionMode = SelectionModel.SingleSelect;
		SelectionOptions = SelectionOptions.AllNodes;
		SearchOptions = SearchMode.Enabled;
	}

	protected override void OnLoad(EventArgs e)
	{
		TreePickerUtility.RegisterTreePickerCssAndJavaScript(Page);
		base.OnLoad(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		base.Render(writer);
		string pwaSiteUrl = (KillSwitch.XSSSingleQuoteDoubleQuoteKillSwitch_IsActivated ? ("'" + PJUtility.GetPWASiteUrl(Context) + "'") : ("unescape(\"" + PJUtility.PJEscape(PJUtility.GetPWASiteUrl(Context)) + "\")"));
		string text = string.Format("\r\n                 var {0};\r\n                 var {1};\r\n                 _spBodyOnLoadFunctions.push(function() {{\r\n                    SP.SOD.executeFunc('inc/pwa/library/ProjectServerTreepicker.js', 'ProjectServer.TreePicker',\r\n                        function()\r\n                        {{\r\n                            {0} = {2}; \r\n                            {1} = {3}; \r\n                            PJ.TreePicker.WrapImplementationInApiAndMarkInitComplete({1});\r\n                            NotifyEventAndExecuteWaitingJobs('{1}_Ready');\r\n                        }}\r\n                    )}}); ", Model.ModelClientObj, TreePickerClientObj, Model.TreePickerModelConstructorScript, TreePickerUtility.GetTreePickerConstructor(FieldName, TargetDivID, pwaSiteUrl, Model.ModelClientObj, Preselected, SelectionMode, SelectionOptions, SearchOptions, CallbackFunction, Width, Height, PJContext.Current));
		SPPageContentManager.RegisterStartupScript(Page, typeof(Page), TreePickerClientObj + "_script", text);
		JsApiManager.RegisterApiOfType(ClientApi.TreePicker, Page);
	}
}
