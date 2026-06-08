using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Taxonomy.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Taxonomy.OM.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class TaxonomyTreePicker : LayoutsPageBase
{
	protected HtmlGenericControl ServerTestPanel;

	protected TreeControl TermStoreTree;

	protected Literal dialogTitle;

	protected TaxonomyWebTaggingControl keywordControl;

	private readonly string scriptKey = "treepickerScript";

	protected override void OnLoad(EventArgs e)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(909473328u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.Verbose, "TaxonomyTreePicker.OnLoad");
		if (((Page)this).IsPostBack && !SPUtility.ValidateFormDigest())
		{
			throw new SPException(Resources.GetString("TSMTDataCorruption"));
		}
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "sp.js", false);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "ScriptResources.resx", false, true);
		ScriptLink.RegisterScriptAfterUI(((Control)(object)this).Page, "TreeControl.js", false);
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "TermStoreManager.js", false);
		((DialogMaster)((Page)this).Master).OkButton.Attributes.Add("onclick", "return Microsoft.SharePoint.Taxonomy.TaxonomyTreePicker.onOKButtonClicked();");
		if (!((Page)this).IsPostBack)
		{
			((DialogMaster)((Page)this).Master).OkButton.Enabled = false;
		}
		keywordControl.IsMulti = false;
		keywordControl.IsAddTerms = false;
		keywordControl.IsIgnoreFormatting = true;
		keywordControl.IsIncludeDeprecated = true;
		keywordControl.IsIncludeTermSetName = true;
		keywordControl.IsIncludeUnavailable = true;
		keywordControl.IsSpanTermSets = true;
		keywordControl.IsSpanTermStores = false;
		keywordControl.IsIncludePathData = true;
		keywordControl.ExcludeKeyword = true;
		keywordControl.TermSetList = Guid.Empty.ToString();
		keywordControl.WebServiceUrl = new Uri(SPContext.Current.Web.Url + "/_vti_bin/TaxonomyInternalService.json");
		if (!SPPageContentManager.IsClientScriptBlockRegistered(((Control)(object)this).Page, scriptKey))
		{
			SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((Control)(object)this).Page.GetType(), scriptKey, "function getKeywordControlId()\r\n                    {   return '" + keywordControl.ContainerId + "';}");
		}
		((LayoutsPageBase)this).OnLoad(e);
	}
}
