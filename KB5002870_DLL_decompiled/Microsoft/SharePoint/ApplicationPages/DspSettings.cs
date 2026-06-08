using System;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class DspSettings : OperationsPage
{
	private const string GLOBAL_ARRAY_NAME = "globalValueArray";

	private const string WEBAPP_ARRAY_NAME = "virtualServerValueArray";

	protected CheckBox ChkInherit;

	protected CheckBox ChkDspEnabled;

	protected CheckBox ChkUpdateSupport;

	protected CheckBox ChkDsrcEnabled;

	protected TextBox TxtMaxResponseSize;

	protected TextBox TxtTimeout;

	protected WebApplicationSelector Selector;

	protected bool InWebApplicationMode => (SPPersistedObject)(object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem != (SPPersistedObject)null;

	protected void OnContextChange(object sender, EventArgs e)
	{
		InitPropertyValues();
	}

	protected void InitPropertyValues()
	{
		if (InWebApplicationMode)
		{
			ChkInherit.Checked = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem.InheritDataRetrievalSettings;
			return;
		}
		SPWebApplication local = (SPWebApplication)(object)SPAdministrationWebApplication.Local;
		ChkDspEnabled.Checked = local.DataRetrievalProvider.Enabled;
		ChkUpdateSupport.Checked = local.DataRetrievalProvider.UpdateAllowed;
		ChkDsrcEnabled.Checked = local.DataRetrievalProvider.DataSourceControlEnabled;
		TxtMaxResponseSize.Text = SPHttpUtility.NoEncode((object)local.DataRetrievalProvider.MaximumResponseSize);
		TxtTimeout.Text = SPHttpUtility.NoEncode((object)local.DataRetrievalProvider.RequestTimeout);
	}

	protected void OnGlobalSettingsClick(object sender, EventArgs e)
	{
		InitPropertyValues();
	}

	protected void BtnSubmit_Click(object sender, EventArgs e)
	{
		if (Page.IsValid || (InWebApplicationMode && ChkInherit.Checked))
		{
			SPWebApplication val;
			if (InWebApplicationMode)
			{
				val = ((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem;
				val.InheritDataRetrievalSettings = ChkInherit.Checked;
			}
			else
			{
				val = (SPWebApplication)(object)SPAdministrationWebApplication.Local;
			}
			if (!InWebApplicationMode || !ChkInherit.Checked)
			{
				val.DataRetrievalProvider.Enabled = ChkDspEnabled.Checked;
				val.DataRetrievalProvider.UpdateAllowed = ChkUpdateSupport.Checked;
				val.DataRetrievalProvider.DataSourceControlEnabled = ChkDsrcEnabled.Checked;
				val.DataRetrievalProvider.MaximumResponseSize = int.Parse(TxtMaxResponseSize.Text);
				val.DataRetrievalProvider.RequestTimeout = int.Parse(TxtTimeout.Text);
			}
			((SPPersistedObject)val).Update();
			RedirectToOperationsPage();
		}
		else
		{
			string text = ((!InWebApplicationMode) ? "/_admin/dspsettings.aspx" : Selector.AppendWebApplicationIdToUrl("/_admin/dspsettings.aspx"));
			SPUtility.Redirect(text, (SPRedirectFlags)1, Context);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (InWebApplicationMode)
		{
			WriteInitialArrayValues(bGlobalSettings: true);
			WriteInitialArrayValues(bGlobalSettings: false);
		}
		if (!Page.IsPostBack)
		{
			InitPropertyValues();
		}
	}

	private void WriteInitialArrayValues(bool bGlobalSettings)
	{
		SPWebApplication val = (SPWebApplication)(bGlobalSettings ? ((object)SPAdministrationWebApplication.Local) : ((object)((ContextSelector<SPWebApplication>)(object)Selector).CurrentItem));
		string text = (bGlobalSettings ? "globalValueArray" : "virtualServerValueArray");
		SPPageContentManager.RegisterArrayDeclaration(Page, text, val.DataRetrievalProvider.Enabled ? "true" : "false");
		SPPageContentManager.RegisterArrayDeclaration(Page, text, val.DataRetrievalProvider.UpdateAllowed ? "true" : "false");
		SPPageContentManager.RegisterArrayDeclaration(Page, text, val.DataRetrievalProvider.DataSourceControlEnabled ? "true" : "false");
		SPPageContentManager.RegisterArrayDeclaration(Page, text, "\"" + val.DataRetrievalProvider.MaximumResponseSize + "\"");
		SPPageContentManager.RegisterArrayDeclaration(Page, text, "\"" + val.DataRetrievalProvider.RequestTimeout + "\"");
	}
}
