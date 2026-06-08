using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Project.PWA.CommonControls;
using Microsoft.Office.Project.PWA.GridStructs;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Project.PWA.ApplicationPages;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public class RulesPage : PJWebPage, IPostBackEventHandler
{
	protected XmlGrid _rulesGrid;

	protected HtmlInputHidden _Operation;

	protected HtmlInputHidden _RowUID;

	public override Guid PageUID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return PageGuid.Rules;
		}
	}

	public override void PJWebPage_OnLoad(EventArgs e)
	{
		DataSet ds = null;
		base.PjContext.TryPSITag(1836380u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			ds = psi.PWAWebService.RulesReadRulesSummaryForMgr();
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
		PageDescription = PJUtility.GetLocalizedString("PAGE_DESCRIPTION_RULES");
		InitRibbon();
		HandlePostBack();
		InitXmlGrid(ds);
		AddClientIDReferences();
		LogUserEngagement("Rules");
	}

	private void InitRibbon()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		InitRibbon(RibbonTab.Ribbon_Tabs_ManageRules_Home, new RibbonTab[1] { RibbonTab.Ribbon_Tabs_ManageRules_Home }, null);
		List<IRibbonCommand> list = new List<IRibbonCommand>();
		list.Add((IRibbonCommand)new SPRibbonPostBackCommand("RunAll", (IPostBackEventHandler)this));
		SPRibbonScriptManager val = new SPRibbonScriptManager();
		val.RegisterHandleCommandFunction((Control)(object)this, "handleCommand", (IEnumerable<IRibbonCommand>)list);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, PJUtility.PWALibraryPath("ps.projectmanagers.js"), false);
	}

	void IPostBackEventHandler.RaisePostBackEvent(string eventArgument)
	{
		SPRibbonPostBackEvent val = SPRibbonPostBackCommand.DeserializePostBackEvent(eventArgument);
		if (val.Id == "RunAll")
		{
			RunAllRulesClick();
		}
	}

	private void RunAllRulesClick()
	{
		base.PjContext.TryPSITag(1836381u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			psi.PWAWebService.RulesQueueProcessAllRules(PSUtility.NewSequentialUid());
			base.PjContext.RedirectPWAPage("Rules/Rules.aspx");
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
	}

	private void AddClientIDReferences()
	{
		AddClientIDReference(_Operation);
		AddClientIDReference(_RowUID);
	}

	private void HandlePostBack()
	{
		if (((Control)(object)this).Page.IsPostBack)
		{
			if (_Operation.Value == "delete")
			{
				DeleteRule(_RowUID.Value);
			}
			else if (_Operation.Value == "copy")
			{
				CopyRule(_RowUID.Value);
			}
			else if (_Operation.Value == "runRule")
			{
				RunRule(_RowUID.Value);
			}
			else if (_Operation.Value == "Print")
			{
				_rulesGrid.GridRendering = new PrintGrid(((Page)(object)this).Title, base.PjContext);
			}
			else if (_Operation.Value == "ExportExcel")
			{
				_rulesGrid.GridRendering = new ExportExcel(((Page)(object)this).Title);
			}
		}
	}

	private void InitXmlGrid(DataSet ds)
	{
		_rulesGrid.GridStructure = GetGridStruct();
		_rulesGrid.HeaderStyle.Height = new Unit(30);
		_rulesGrid.PagerStyle.Mode = PagerMode.NumericPages;
		_rulesGrid.DataSource = ds;
		_rulesGrid.AllowSorting = true;
		_rulesGrid.PageSize = 50;
		_rulesGrid.DataBind();
	}

	private XmlGridStructure GetGridStruct()
	{
		XmlGridStructure xmlGridStructure = new XmlGridStructure();
		xmlGridStructure.Height = "200px";
		XmlGridTextColumn value = new XmlGridTextColumn("Name", PJUtility.GetLocalizedString("RULES_COLUMN_HEAD_NAME"), "RULE_NAME", editable: false, base.PjContext);
		XmlGridTextColumn value2 = new XmlGridTextColumn("Description", PJUtility.GetLocalizedString("RULES_COLUMN_HEAD_DESCRIPTION"), "RULE_DESCRIPTION", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn = new XmlGridTextColumn("Automatic", PJUtility.GetLocalizedString("RULES_COLUMN_HEAD_APPLY_AUTOMATICALLY"), "RULE_IS_AUTOMATIC", editable: false, base.PjContext);
		XmlGridTextColumn xmlGridTextColumn2 = new XmlGridTextColumn("AutomaticPublish", PJUtility.GetLocalizedString("RULES_COLUMN_HEAD_AUTOMATICALLY_PUBLISH"), "RULE_AUTOMATIC_PUBLISH", editable: false, base.PjContext);
		xmlGridStructure.KeyColumn = "RULE_UID";
		xmlGridStructure.Columns.Add(value);
		xmlGridStructure.Columns.Add(value2);
		xmlGridStructure.Columns.Add(xmlGridTextColumn);
		xmlGridStructure.Columns.Add(xmlGridTextColumn2);
		xmlGridTextColumn.AddTranslation(true, PJUtility.GetLocalizedString("SHARED_TRUE_TEXT"));
		xmlGridTextColumn.AddTranslation(false, PJUtility.GetLocalizedString("SHARED_FALSE_TEXT"));
		xmlGridTextColumn2.AddTranslation(true, PJUtility.GetLocalizedString("SHARED_TRUE_TEXT"));
		xmlGridTextColumn2.AddTranslation(false, PJUtility.GetLocalizedString("SHARED_FALSE_TEXT"));
		xmlGridStructure.SelectionType = XmlGridSelection.RowOnly;
		xmlGridStructure.AddSortColumn("RULE_NAME", ListSortDirection.Ascending);
		return xmlGridStructure;
	}

	public void DeleteRule(string rowGuid)
	{
		base.PjContext.TryPSITag(1836382u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (rowGuid != null)
			{
				psi.PWAWebService.RulesDeleteRules(new Guid[1]
				{
					new Guid(rowGuid)
				});
				base.PjContext.RedirectPWAPage("Rules/Rules.aspx");
			}
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
	}

	public void CopyRule(string ruleUID)
	{
		base.PjContext.TryPSITag(1836383u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (ruleUID != null)
			{
				psi.PWAWebService.RulesCopyRule(new Guid(ruleUID));
				base.PjContext.RedirectPWAPage("Rules/Rules.aspx");
			}
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
	}

	public void RunRule(string ruleUID)
	{
		base.PjContext.TryPSITag(1836384u, new StackFrame(0, fNeedFileInfo: true), delegate(PSI psi)
		{
			if (ruleUID != null)
			{
				psi.PWAWebService.RulesQueueProcessRule(PSUtility.NewSequentialUid(), new Guid(ruleUID));
				base.PjContext.RedirectPWAPage("Rules/Rules.aspx");
			}
		}, delegate(PSI psi, PSClientError err)
		{
			AddPageError(err);
		}, () => false);
	}
}
