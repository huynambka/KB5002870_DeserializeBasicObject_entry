using System;
using System.Data;
using System.Globalization;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Administration;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Publishing.Internal.CodeBehind;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class TenantAdminManageDeployment : LayoutsPageBase
{
	protected const string UrlColumnName = "Url";

	protected const string SelectedColumnName = "Selected";

	protected const string IdColumnName = "Id";

	private const string SitesTableName = "Sites";

	protected const string Separator = ";";

	protected SPGridView sitesGridView;

	protected HtmlInputHidden hiddenSiteSelections;

	protected CustomValidator validator;

	protected Button topOkButton;

	protected Button topCancelButton;

	protected Button bottomOkButton;

	protected Button bottomCancelButton;

	public TenantAdminManageDeployment()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)1;
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between I4 and Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		SPAdministrationSiteType administrationSiteType = SPContext.Current.Site.AdministrationSiteType;
		if (1 != (int)administrationSiteType)
		{
			throw new SPException(Resources.GetFormattedString("NonTenantAdministrationSite"));
		}
		SPFeature val = null;
		val = SPContext.Current.Web.Features[FeatureIds.TenantAdminDeploymentLinks];
		if (val == null)
		{
			throw new SPException(Resources.GetFormattedString("TATenantAdminFeatureNotActivated", Resources.GetString("TATenantAdminDeploymentLinksFeatureTitle")));
		}
		((Page)this).Response.Cache.SetCacheability(HttpCacheability.NoCache);
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (!ValidateSubscription())
			{
				DisableControls();
			}
			PopulateGridView();
		}
	}

	protected void OkButton_Click(object sender, EventArgs e)
	{
		if (!SPUtility.ValidateFormDigest() || !((Control)(object)this).Page.IsPostBack)
		{
			throw new SecurityException(Resources.GetString("ErrorSecurityValidationFailed"));
		}
		if (ValidateSubscription())
		{
			TenantAdminContentDeploymentUtils.SetSitesWithEnabledContentDeployment(SPContext.Current.SiteSubscription, hiddenSiteSelections.Value);
			SPUtility.Redirect(SPContext.Current.Web.Url, (SPRedirectFlags)0, ((Control)(object)this).Context);
		}
	}

	protected void CancelButton_Click(object sender, EventArgs e)
	{
		SPUtility.Redirect(SPContext.Current.Web.Url, (SPRedirectFlags)0, ((Control)(object)this).Context);
	}

	private bool ValidateSubscription()
	{
		if (validator.IsValid)
		{
			if (SPContext.Current.SiteSubscription == null)
			{
				validator.ErrorMessage = Resources.GetString("TASubscriptionNotAvailable");
				validator.IsValid = false;
			}
			else if (SPSiteSubscriptionSettingsManager.Local == null)
			{
				validator.ErrorMessage = Resources.GetString("TASubscriptionSettingsServiceNotAvailable");
				validator.IsValid = false;
			}
			else
			{
				validator.ErrorMessage = null;
				validator.IsValid = true;
			}
		}
		return validator.IsValid;
	}

	private void PopulateGridView()
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		DataTable dataTable = new DataTable("Sites");
		dataTable.Locale = CultureInfo.InvariantCulture;
		dataTable.Columns.Add("Selected", typeof(bool));
		dataTable.Columns.Add("Url", typeof(string));
		dataTable.Columns.Add("Id", typeof(string));
		bool flag = false;
		string empty = string.Empty;
		SPSiteSubscription siteSubscription = SPContext.Current.SiteSubscription;
		StringBuilder stringBuilder = new StringBuilder();
		if (siteSubscription != null)
		{
			string sitesWithEnabledContentDeployment = TenantAdminContentDeploymentUtils.GetSitesWithEnabledContentDeployment(SPServiceContext.Current);
			foreach (SPSite item in (SPBaseCollection)siteSubscription.Sites)
			{
				SPSite val = item;
				try
				{
					flag = TenantAdminContentDeploymentUtils.IsContentDeploymentEnabledForSite(val, sitesWithEnabledContentDeployment);
					empty = TenantAdminContentDeploymentUtils.GetSiteId(val);
					DataRow dataRow = dataTable.NewRow();
					dataRow["Selected"] = flag;
					dataRow["Url"] = val.Url;
					dataRow["Id"] = empty;
					dataTable.Rows.Add(dataRow);
					if (flag)
					{
						stringBuilder.AppendFormat("{0}{1}", empty, ";");
					}
				}
				finally
				{
					val.Dispose();
				}
			}
		}
		hiddenSiteSelections.Value = stringBuilder.ToString();
		((BaseDataBoundControl)(object)sitesGridView).DataSource = dataTable;
		((Control)(object)sitesGridView).DataBind();
	}

	private void DisableControls()
	{
		((WebControl)(object)sitesGridView).Enabled = false;
		topOkButton.Enabled = false;
		bottomOkButton.Enabled = false;
	}
}
