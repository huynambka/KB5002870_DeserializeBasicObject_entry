using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Search.Discovery.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.Server.Discovery.CodeBehind;

public class DiscoveryAdvancedSearchDialog : LayoutsPageBase
{
	protected Literal dialogTitle;

	protected Literal NoSourcesWarning;

	protected Literal SPLiteral;

	protected Literal EXLiteral;

	protected TextBox SPKeywordParam;

	protected TextBox EXKeywordParam;

	protected HiddenField SPRefinerParam;

	protected HiddenField EXRefinerParam;

	protected HiddenField SPPropertiesParam;

	protected HiddenField EXPropertiesParam;

	protected HiddenField SPSourcesParam;

	protected HiddenField EXSourcesParam;

	protected override void OnLoad(EventArgs e)
	{
		SetupLabels();
		if (!((Page)this).IsPostBack)
		{
			SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "QueryPanelRefresh", "shouldRefreshPanel = true;");
		}
		((LayoutsPageBase)this).OnLoad(e);
	}

	private void SetupLabels()
	{
		uint lCID = (uint)CultureInfo.CurrentUICulture.LCID;
		dialogTitle.Text = SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAdvancedQueryOptionsDialogName;", (string)null, lCID);
		NoSourcesWarning.Text = string.Format(CultureInfo.CurrentUICulture, SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryAdvancedQueryOptionsNoSourcesWarning;", (string)null, lCID), new object[1] { SPUtility.GetLocalizedString("$Resources:dlccore,EDiscoveryQueriesAddNewLink;", (string)null, lCID) });
	}

	protected void OnSPUpdatePanelRefresh(object sender, EventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (((Page)this).IsPostBack)
		{
			List<string> properties = new List<string>();
			List<string> refiners = new List<string>();
			DiscoveryHelper.AppendToPropertiesList(SPPropertiesParam.Value, ref properties);
			DiscoveryHelper.AppendToRefinersList(SPRefinerParam.Value, ref refiners, useDisplayValue: true);
			DiscoverySearchKQLQueryBuilder val = new DiscoverySearchKQLQueryBuilder(SPKeywordParam.Text, properties, refiners, SPSourcesParam.Value);
			SPLiteral.Text = SPHttpUtility.HtmlEncode(val.GetDiscoverySearchKQLQuery());
		}
	}

	protected void OnExUpdatePanelRefresh(object sender, EventArgs e)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (((Page)this).IsPostBack)
		{
			List<string> properties = new List<string>();
			List<string> refiners = new List<string>();
			DiscoveryHelper.AppendToPropertiesList(EXPropertiesParam.Value, ref properties);
			DiscoveryHelper.AppendToRefinersList(EXRefinerParam.Value, ref refiners);
			DiscoverySearchKQLQueryBuilder val = new DiscoverySearchKQLQueryBuilder(EXKeywordParam.Text, properties, refiners, EXSourcesParam.Value);
			EXLiteral.Text = SPHttpUtility.HtmlEncode(val.GetDiscoverySearchKQLQuery());
		}
	}
}
