using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Taxonomy.ContentTypeSync;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

public class ProjectPolicies : LayoutsPageBase
{
	private const string DataColumnName = "Name";

	private const string DataColumnContentTypeId = "ContentTypeId";

	private const string DataColumnDescription = "Description";

	private const string ProjectPolicyConfigLink = "<a href=\"projectpolicyconfig.aspx?ctype={0}\">{1}</a>";

	protected Repeater rptrPoliciesWithPolicyPublish;

	protected Repeater rptrPoliciesWithoutPolicyPublish;

	private bool isCurrentSiteContentTypeHub;

	private bool isCurrentSiteContentTypeHubInit;

	private string currentSourceUrl;

	protected override bool RequireSiteAdministrator => true;

	protected bool IsCurrentSiteContentTypeHub
	{
		get
		{
			if (!isCurrentSiteContentTypeHubInit)
			{
				isCurrentSiteContentTypeHub = ContentTypePublisher.IsContentTypeSharingEnabled(((UnsecuredLayoutsPageBase)this).Site);
				isCurrentSiteContentTypeHubInit = true;
			}
			return isCurrentSiteContentTypeHub;
		}
	}

	protected string CurrentSourceUrl
	{
		get
		{
			if (string.IsNullOrEmpty(currentSourceUrl))
			{
				currentSourceUrl = SPUtility.OriginalServerRelativeRequestUrl;
			}
			return currentSourceUrl;
		}
	}

	public ProjectPolicies()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		DataTable dataTable = new DataTable();
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add(new DataColumn("Name", typeof(string)));
		dataTable.Columns.Add(new DataColumn("ContentTypeId", typeof(string)));
		dataTable.Columns.Add(new DataColumn("Description", typeof(string)));
		List<ProjectPolicy> projectPolicyCollection = ProjectPolicy.GetProjectPolicyCollection(((UnsecuredLayoutsPageBase)this).Site);
		foreach (ProjectPolicy item in projectPolicyCollection)
		{
			DataRow dataRow = dataTable.NewRow();
			string text = ((object)item.ContentTypeId/*cast due to .constrained prefix*/).ToString();
			if (item.IsSyndicatedPolicy)
			{
				dataRow["Name"] = SPHttpUtility.HtmlEncode(item.Name);
			}
			else
			{
				dataRow["Name"] = string.Format(CultureInfo.InvariantCulture, "<a href=\"projectpolicyconfig.aspx?ctype={0}\">{1}</a>", new object[2]
				{
					text,
					SPHttpUtility.HtmlEncode(item.Name)
				});
			}
			dataRow["ContentTypeId"] = text;
			dataRow["Description"] = item.Description;
			dataTable.Rows.Add(dataRow);
		}
		if (IsCurrentSiteContentTypeHub)
		{
			rptrPoliciesWithPolicyPublish.DataSource = dataTable;
			rptrPoliciesWithPolicyPublish.DataBind();
		}
		else
		{
			rptrPoliciesWithoutPolicyPublish.DataSource = dataTable;
			rptrPoliciesWithoutPolicyPublish.DataBind();
		}
	}
}
