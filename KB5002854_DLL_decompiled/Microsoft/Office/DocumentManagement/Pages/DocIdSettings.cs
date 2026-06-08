using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.DocumentManagement.Pages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class DocIdSettings : LayoutsPageBase
{
	private static class OobScopeIndexes
	{
		public const int People = 0;

		public const int AllContent = 1;

		public const int GlobalQueryExclusion = 2;

		public const int RankDemotedSites = 3;
	}

	private const string HardcodedSettingsUrl = "Settings.aspx";

	protected Button btnOk;

	protected Button buttonCancel;

	protected TextBox sitePrefixTextBox;

	protected CheckBox assignDocIds;

	protected CheckBox forceReassignDocIds;

	protected InputFormRegularExpressionValidator sitePrefixValidator;

	protected InputFormRequiredFieldValidator sitePrefixRequiredValidator;

	protected DropDownList searchScopesDropDown;

	protected Label searchDisabledWarning;

	protected Label provisioningInProgressWarning;

	protected Label labelCustomProvider;

	protected Label warningLabelDelimiter;

	private SPSite m_site;

	protected DocIdUiSettings m_currentSettings;

	protected DocIdUiSettings CurrentSettings
	{
		get
		{
			if (m_currentSettings == null)
			{
				m_currentSettings = new DocIdUiSettings(DocumentId.IsAssignmentEnabled(m_site), OobProvider.GetSitePrefix(m_site));
			}
			return m_currentSettings;
		}
	}

	protected bool AssignmentInProgress => !string.Equals(((StringDictionary)(object)m_site.RootWeb.Properties)["docid_diwi_ls"] ?? string.Empty, ((StringDictionary)(object)m_site.RootWeb.Properties)["docid_diwi_lf"] ?? string.Empty, StringComparison.OrdinalIgnoreCase);

	private void UpdateControlStates()
	{
		bool flag = DocumentId.IsOobProvider(m_site);
		InputFormRequiredFieldValidator obj = sitePrefixRequiredValidator;
		bool enabled = (sitePrefixTextBox.Enabled = assignDocIds.Checked && flag);
		((WebControl)(object)obj).Enabled = enabled;
		if (assignDocIds.Checked)
		{
			forceReassignDocIds.Enabled = true;
		}
		else
		{
			forceReassignDocIds.Enabled = false;
			forceReassignDocIds.Checked = false;
		}
		labelCustomProvider.Visible = !flag;
		warningLabelDelimiter.Visible = labelCustomProvider.Visible && provisioningInProgressWarning.Visible;
	}

	protected DocIdUiSettings LoadUiSettings()
	{
		DocIdUiSettings docIdUiSettings = DocIdUiSettings.Load(m_site);
		if (docIdUiSettings == null)
		{
			return CurrentSettings;
		}
		if (string.IsNullOrEmpty(docIdUiSettings.Prefix))
		{
			docIdUiSettings.Prefix = CurrentSettings.Prefix;
		}
		return docIdUiSettings;
	}

	private void PopulateSearchScopes()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		SearchServiceApplicationProxy searchApplicationProxy = CommonUtility.GetSearchApplicationProxy(m_site);
		if ((SPPersistedObject)(object)searchApplicationProxy == (SPPersistedObject)null)
		{
			searchDisabledWarning.Visible = true;
			searchScopesDropDown.Visible = false;
			return;
		}
		List<int> list = new List<int>(new int[3] { 0, 2, 3 });
		RemoteScopes val = new RemoteScopes(SPServiceContext.GetContext(m_site));
		foreach (Scope sharedScope in ((ScopesManager)val).GetSharedScopes())
		{
			Scope val2 = sharedScope;
			if (!list.Contains(val2.ID))
			{
				searchScopesDropDown.Items.Add(new ListItem(val2.Name));
			}
		}
		foreach (Scope item in ((ScopesManager)val).GetScopesForSite(new Uri(m_site.Url)))
		{
			Scope val3 = item;
			if (!list.Contains(val3.ID))
			{
				searchScopesDropDown.Items.Add(new ListItem(val3.Name));
			}
		}
		string text = DocIdLookup.GetSearchScope(m_site);
		if (string.IsNullOrEmpty(text))
		{
			try
			{
				Scope val4 = ((ScopesManager)val).AllScopes[1];
				text = val4.Name;
			}
			catch (KeyNotFoundException)
			{
				ULS.SendTraceTag(859334500u, ULSCat.msoulscat_DLC_DM, ULSTraceLevel.Verbose, "The All Sites scope does not exist.");
			}
		}
		if (!string.IsNullOrEmpty(text))
		{
			ListItem listItem = searchScopesDropDown.Items.FindByText(text);
			if (listItem != null)
			{
				listItem.Selected = true;
			}
		}
	}

	protected override void OnLoad(EventArgs e)
	{
		SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
		SPUser currentUser = SPContext.Current.Web.CurrentUser;
		if (currentUser == null || !currentUser.IsSiteAdmin)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		m_site = contextSite;
		((LayoutsPageBase)this).OnLoad(e);
		if (!((Page)this).IsPostBack)
		{
			PopulateSearchScopes();
			((RegularExpressionValidator)(object)sitePrefixValidator).ValidationExpression = "^[0-9\\p{L}]{4,12}$";
			((BaseValidator)(object)sitePrefixValidator).EnableClientScript = false;
			((BaseValidator)(object)sitePrefixRequiredValidator).EnableClientScript = false;
			DocIdUiSettings docIdUiSettings = LoadUiSettings();
			if (docIdUiSettings != CurrentSettings || AssignmentInProgress)
			{
				provisioningInProgressWarning.Visible = true;
			}
			sitePrefixTextBox.Text = docIdUiSettings.Prefix;
			assignDocIds.Checked = docIdUiSettings.AssignmentEnabled;
			UpdateControlStates();
		}
	}

	public void SaveSettingsHandler(object sender, EventArgs e)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		sitePrefixTextBox.Text = sitePrefixTextBox.Text.ToUpperInvariant();
		((BaseValidator)(object)sitePrefixValidator).Validate();
		((BaseValidator)(object)sitePrefixRequiredValidator).Validate();
		if (!((Control)(object)this).Page.IsValid)
		{
			return;
		}
		GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)(((SPSecurableObject)m_site.RootWeb).DoesUserHavePermissions((SPBasePermissions)1073741824) ? 262144 : 0));
		try
		{
			if (searchScopesDropDown.SelectedItem != null)
			{
				DocIdLookup.SetSearchScope(m_site, searchScopesDropDown.SelectedItem.Text);
			}
			else
			{
				DocIdLookup.SetSearchScope(m_site, null);
			}
			DocIdUiSettings docIdUiSettings = new DocIdUiSettings(assignDocIds.Checked, sitePrefixTextBox.Text);
			if (LoadUiSettings() != docIdUiSettings || forceReassignDocIds.Checked)
			{
				SPLongOperation val2 = new SPLongOperation((Page)(object)this);
				try
				{
					val2.Begin();
					DocumentId.EnableAssignment(m_site, docIdUiSettings.Prefix, docIdUiSettings.AssignmentEnabled, fScheduleAssignment: true, forceReassignDocIds.Checked, fDocsetCtUpdateOnly: false);
					val2.End("Settings.aspx", (SPRedirectFlags)5, HttpContext.Current, (string)null);
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		SPUtility.Redirect("Settings.aspx", (SPRedirectFlags)5, HttpContext.Current);
	}

	public void HandleCancelButtonClick(object sender, EventArgs e)
	{
		SPUtility.Redirect("Settings.aspx", (SPRedirectFlags)5, HttpContext.Current);
	}

	public void HandleCheckboxClick(object sender, EventArgs e)
	{
		UpdateControlStates();
	}
}
