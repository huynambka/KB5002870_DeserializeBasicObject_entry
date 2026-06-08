using System;
using System.Collections.Generic;
using System.Globalization;
using System.ServiceModel;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class ExchangeBrowserDialog : LayoutsPageBase
{
	protected HiddenField hdnMailboxId;

	protected Image searchIcon;

	protected Panel emailDataPanel;

	protected HtmlInputText findInput;

	protected Button hiddenUpdate;

	protected Button OkButton;

	protected override void OnInit(EventArgs e)
	{
		((SPSecurableObject)SPContext.Current.Web).CheckPermissions((SPBasePermissions)4);
		((UnsecuredLayoutsPageBase)this).OnInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		searchIcon.Attributes["onclick"] = "javascript: $get('" + hiddenUpdate.ClientID + "').click(); return false;";
		findInput.Attributes["onkeypress"] = "if (event.keyCode === Sys.UI.Key.enter) { $get('" + hiddenUpdate.ClientID + "').click(); return false;}";
		searchIcon.Attributes["tabindex"] = "0";
		searchIcon.Attributes["onkeypress"] = "if (event.keyCode === Sys.UI.Key.enter) { $get('" + hiddenUpdate.ClientID + "').click(); return false;}";
		searchIcon.CssClass = "discovery-addsource-validatebutton";
		searchIcon.ToolTip = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryBrowseMailSearch;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		searchIcon.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/gosearch.gif";
		hiddenUpdate.Click += hiddenUpdate_Click;
		findInput.Focus();
		findInput.Attributes["onkeypress"] = "if (event.keyCode === Sys.UI.Key.enter) { $get('" + hiddenUpdate.ClientID + "').click(); return false;}";
		((LayoutsPageBase)this).OnLoad(e);
	}

	private void hiddenUpdate_Click(object sender, EventArgs e)
	{
		SearchServiceApplicationProxy searchApplicationProxy = CommonUtility.GetSearchApplicationProxy(SPContext.Current.Site);
		if ((SPPersistedObject)(object)searchApplicationProxy != (SPPersistedObject)null)
		{
			try
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				Source.SetExchangeSettings(dictionary);
				DiscoverySource[] array = searchApplicationProxy.ValidateSources(SPContext.Current.Site, "exchange", findInput.Value + "*", dictionary);
				if (array != null && array.Length > 0)
				{
					HtmlTable htmlTable = new HtmlTable();
					htmlTable.Attributes["tabindex"] = "0";
					htmlTable.Attributes["onkeydown"] = "javascript:return Discovery.ExchangeBrowser.handleTableKeyPress(event, this)";
					HtmlTableRow htmlTableRow = new HtmlTableRow();
					HtmlTableCell htmlTableCell = new HtmlTableCell();
					htmlTableCell.Attributes["class"] = "ms-vh2";
					htmlTableCell.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExchangeBrowserDisplayName;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
					htmlTableRow.Cells.Add(htmlTableCell);
					HtmlTableCell htmlTableCell2 = new HtmlTableCell();
					htmlTableCell2.InnerText = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryExchangeBrowserEmailAddress;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
					htmlTableCell2.Attributes["class"] = "ms-vh2";
					htmlTableRow.Cells.Add(htmlTableCell2);
					htmlTable.Rows.Add(htmlTableRow);
					DiscoverySource[] array2 = array;
					foreach (DiscoverySource val in array2)
					{
						HtmlTableRow htmlTableRow2 = new HtmlTableRow();
						htmlTableRow2.Attributes.Add("emailid", val.PropertyBag["PrimarySmtpAddress"].ToString());
						htmlTableRow2.Attributes.Add("onclick", "javascript:Discovery.ExchangeBrowser.selectElement(this);");
						htmlTableRow2.Attributes.Add("class", "discovery-selectable-row");
						HtmlTableCell htmlTableCell3 = new HtmlTableCell();
						htmlTableCell3.InnerText = val.DisplayName;
						htmlTableRow2.Cells.Add(htmlTableCell3);
						HtmlTableCell htmlTableCell4 = new HtmlTableCell();
						htmlTableCell4.InnerText = val.PropertyBag["PrimarySmtpAddress"].ToString();
						htmlTableRow2.Cells.Add(htmlTableCell4);
						htmlTable.Rows.Add(htmlTableRow2);
					}
					emailDataPanel.Controls.Add(htmlTable);
				}
				else
				{
					Literal literal = new Literal();
					literal.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryNoMailboxesFound;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
					emailDataPanel.Controls.Add(literal);
				}
				return;
			}
			catch (CommunicationException ex)
			{
				Literal literal2 = new Literal();
				literal2.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryFailedToConnectToSearch;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
				emailDataPanel.Controls.Add(literal2);
				ULS.SendTraceTag(854171u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Failed to connect to search service{0}", ex.ToString());
				return;
			}
		}
		Literal literal3 = new Literal();
		literal3.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryFailedToConnectToSearch;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID);
		emailDataPanel.Controls.Add(literal3);
		ULS.SendTraceTag(2156174u, ULSCat.msoulscat_DLC_Discovery, ULSTraceLevel.Unexpected, "Search Service Application proxy is null");
	}

	public void OkButton_Click(object sender, EventArgs e)
	{
		CloseForm();
	}

	private void CloseForm()
	{
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), "__closeCurrentDialog", "var closeCurrentDialog = function() \r\n                    { var results = {};\r\n                    results['result'] = \"" + hdnMailboxId.Value + "\";\r\n                    results['controlId'] = (SP.UI.ModalDialog.get_childDialog().get_args())['controlId'];\r\n                    results['validationMessage'] = '';\r\n                    SP.UI.ModalDialog.get_childDialog().set_returnValue(results);\r\n                    SP.UI.ModalDialog.get_childDialog().close(SP.UI.DialogResult.OK); }\r\n                    ExecuteOrDelayUntilScriptLoaded(closeCurrentDialog, 'sp.ui.dialog.js');");
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "EDiscovery.ExchangeBrowser.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.UI.Dialog.js", false);
		string text = "EnsureSP";
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text, GetJavascriptBlock());
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			string text2 = "InitializeControls";
			if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, ((object)this).GetType(), text2))
			{
				SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), text2, GetInitializeJavascript());
			}
		}
	}

	private static string GetInitializeJavascript()
	{
		return "function initializeDiscoveryControls() {\r\n                    Discovery.ExchangeBrowser.onLoad()\r\n                }\r\n                function ensureJS() {\r\n                    ExecuteOrDelayUntilScriptLoaded(initializeDiscoveryControls, 'EDiscovery.ExchangeBrowser.js');\r\n                }\r\n                ExecuteOrDelayUntilScriptLoaded(ensureJS, 'sp.ui.dialog.js');";
	}

	private string GetJavascriptBlock()
	{
		return "function getOkButtonId(){ return '" + OkButton.ClientID + "';}\r\n            function getMailboxId(){ return '" + hdnMailboxId.ClientID + "';}\r\n            function getFindControlId(){ return '" + findInput.ClientID + "';}\r\n            function getSearchButtonId(){ return '" + hiddenUpdate.ClientID + "';}\r\n            function ensureSP()\r\n            {\r\n                EnsureScript('EDiscovery.ExchangeBrowser.js', typeof(EDiscovery), null);\r\n                EnsureScript('SP.js', TypeofFullName('SP.BaseType'), null);\r\n            }\r\n            _spBodyOnLoadFunctionNames.push('ensureSP');";
	}
}
