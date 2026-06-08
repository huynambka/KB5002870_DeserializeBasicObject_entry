using System;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

public class PolicyCtsUI : LayoutsPageBase
{
	protected Repeater rptrPolicies;

	protected SPList policyList;

	private ListPolicySettings lps;

	private string m_strchangesrc = string.Empty;

	private string m_strcurrentsrc = string.Empty;

	protected bool IsLibrary
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Invalid comparison between Unknown and I4
			if (policyList != null)
			{
				return (int)policyList.BaseType == 1;
			}
			return false;
		}
	}

	protected static bool ShowListPolicySettings => ListPolicySettings.IsListPolicyFeatureEnabled(SPContext.Current.Site);

	private ListPolicySettings ListRetentionPolicy
	{
		get
		{
			if (lps == null)
			{
				lps = new ListPolicySettings(policyList);
			}
			return lps;
		}
	}

	protected string CurrentExpirationPolicyAsString
	{
		get
		{
			if (string.IsNullOrEmpty(m_strcurrentsrc))
			{
				EvalSourceStrings();
			}
			return m_strcurrentsrc;
		}
	}

	protected string ChangeSourceString
	{
		get
		{
			if (string.IsNullOrEmpty(m_strchangesrc))
			{
				EvalSourceStrings();
			}
			return m_strchangesrc;
		}
	}

	protected string GetLibraryPolicyConfigPage
	{
		get
		{
			if (policyList != null)
			{
				return SPHttpUtility.UrlPathEncode(ListPolicySettings.GetRetentionPolicyConfigPage(policyList), true);
			}
			return string.Empty;
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected O, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
		SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
		string text = ((Page)this).Request.QueryString["List"];
		if (string.IsNullOrEmpty(text))
		{
			throw new SPException(Utility.GetSharePointResourceString("MissingRequiredQueryString", "List"));
		}
		policyList = contextWeb.Lists[new Guid(text)];
		if (policyList.HasExternalDataSource)
		{
			throw new SPException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "feature_not_applicable_to_virtual_list"));
		}
		((SPSecurableObject)policyList).CheckPermissions((SPBasePermissions)2048);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("PolicyLink", typeof(string)));
		dataTable.Columns.Add(new DataColumn("CTName", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Policy", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Description", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Schedule", typeof(string)));
		PolicyCatalog policyCatalog = new PolicyCatalog(contextSite);
		PolicyCollection policyCollection = policyCatalog.PolicyList;
		bool flag = policyCollection != null && policyCollection.Count > 0;
		foreach (SPContentType item in (SPBaseCollection)policyList.ContentTypes)
		{
			SPContentType val = item;
			DataRow dataRow = dataTable.NewRow();
			string value = ((Policy.InheritsPolicy(val) || flag) ? "policy.aspx" : "policyconfig.aspx");
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(value);
			stringBuilder.Append("?ctype=");
			stringBuilder.Append(((object)val.Id/*cast due to .constrained prefix*/).ToString());
			stringBuilder.Append("&list=");
			stringBuilder.Append(policyList.ID.ToString());
			stringBuilder.Append("&Source=");
			stringBuilder.Append(HttpUtility.UrlEncode(SPUrlUtility.CombineUrl(contextWeb.ServerRelativeUrl, SPUtility.GetLayoutsFolder(contextWeb)) + "/policycts.aspx?List="));
			stringBuilder.Append(policyList.ID.ToString());
			dataRow["PolicyLink"] = stringBuilder.ToString();
			dataRow["CTName"] = val.Name;
			dataRow["Schedule"] = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policycts_schedule_no");
			Policy policy = Policy.GetPolicy(val);
			if (policy == null)
			{
				dataRow["Policy"] = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policycts_policy_none");
				dataRow["Description"] = string.Empty;
			}
			else if (policy.IsLocal)
			{
				PolicyItem policyItem = policy.Items[Expiration.PolicyId];
				if (policyItem != null)
				{
					dataRow["Schedule"] = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policycts_schedule_yes");
				}
				dataRow["Policy"] = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policycts_policy_custom");
				dataRow["Description"] = policy.Description;
			}
			else if (flag)
			{
				Policy policy2 = policyCollection[policy.Id];
				if (policy2 != null)
				{
					PolicyItem policyItem2 = policy2.Items[Expiration.PolicyId];
					if (policyItem2 != null)
					{
						dataRow["Schedule"] = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policycts_schedule_yes");
					}
					dataRow["Policy"] = policy2.Name;
					dataRow["Description"] = policy2.Description;
				}
			}
			dataTable.Rows.Add(dataRow);
		}
		rptrPolicies.DataSource = dataTable;
		rptrPolicies.DataBind();
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(PolicyCtsUI), "blistpolicyFeatureEnabled", "var blistpolicyFeatureEnabled = " + (ShowListPolicySettings ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(PolicyCtsUI), "blistpolicyEnabled", "var blistpolicyEnabled = " + (ListRetentionPolicy.UseListPolicy ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(PolicyCtsUI), "startup", "StartupScript();\n");
	}

	private void EvalSourceStrings()
	{
		m_strcurrentsrc = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policycts_currentpolicy_source_ct");
		m_strchangesrc = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policycts_currentpolicy_changesource_title");
		if (ShowListPolicySettings && ListRetentionPolicy.UseListPolicy)
		{
			if (IsLibrary)
			{
				m_strcurrentsrc = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policycts_currentpolicy_source_lb");
				m_strchangesrc = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policycts_currentpolicy_changesourcelb_title");
			}
			else
			{
				m_strcurrentsrc = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policycts_currentpolicy_source_list");
				m_strchangesrc = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policycts_currentpolicy_changesource_list_title");
			}
		}
	}
}
