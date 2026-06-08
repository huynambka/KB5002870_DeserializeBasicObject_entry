using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Help;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class HelpSettingsPage : WebAdminPageBase
{
	protected Label LabelErrorMessage;

	protected Button BtnUpdateHelpSettings;

	protected Image cbxSelectAll;

	protected CheckBoxList cbxlAvailableHelpCollections;

	private Dictionary<string, string> m_availableHelpCollections;

	private List<string> m_checkedHelpCollections;

	protected override void OnLoad(EventArgs e)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		CodeToRunElevated val = null;
		base.OnLoad(e);
		if (((UnsecuredLayoutsPageBase)this).Web.CurrentUser == null || !((UnsecuredLayoutsPageBase)this).Web.UserIsSiteAdmin)
		{
			SPUtility.HandleAccessDenied((Exception)new UnauthorizedAccessException());
		}
		if (!((UnsecuredLayoutsPageBase)this).Web.IsRootWeb)
		{
			SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
		}
		if (!WebAdminPageBase.IsLayoutFolderInTheWeb(((UnsecuredLayoutsPageBase)this).Web.ServerRelativeUrl))
		{
			throw new FileNotFoundException();
		}
		if (!((Control)(object)this).Page.IsPostBack)
		{
			BtnUpdateHelpSettings.Enabled = !base.IsReadOnly;
			HelpContextManager.SetHelpSessionWeb();
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					GetHelpCollections();
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			RenderHelpCollectionsList();
		}
		BtnUpdateHelpSettings.Click -= BtnUpdateHelpSettings_Click;
		BtnUpdateHelpSettings.Click += BtnUpdateHelpSettings_Click;
	}

	public void BtnUpdateHelpSettings_Click(object sender, EventArgs e)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!SPUtility.ValidateFormDigest())
		{
			throw new SPException(SPResource.GetString("PageSecurityValidationFailed", new object[0]));
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		foreach (ListItem item in cbxlAvailableHelpCollections.Items)
		{
			if (item.Selected)
			{
				list.Add(item.Value);
			}
			else
			{
				list2.Add(item.Value);
			}
		}
		HelpContextManager.SetSiteEnabledHelpCollections(SPContext.Current.Site, list.ToArray());
		HelpContextManager.SetSiteDisabledHelpCollections(SPContext.Current.Site, list2.ToArray());
		SPUtility.Redirect("settings.aspx", (SPRedirectFlags)5, ((Control)(object)this).Context);
	}

	private void GetHelpCollections()
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
		m_availableHelpCollections = new Dictionary<string, string>();
		string[] array = null;
		string[] array2 = null;
		SPSite helpSessionSite = HelpContextManager.GetHelpSessionSite();
		try
		{
			if (helpSessionSite != null)
			{
				array2 = HelpContextManager.GetSiteDisabledHelpCollections(helpSessionSite);
				array = HelpContextManager.GetSiteEnabledHelpCollections(helpSessionSite);
			}
		}
		finally
		{
			((IDisposable)helpSessionSite)?.Dispose();
		}
		string text = string.Empty;
		if (array2 != null)
		{
			text = string.Join(" ;# ", array2);
		}
		if (array != null)
		{
			m_checkedHelpCollections = new List<string>(array);
		}
		else
		{
			m_checkedHelpCollections = new List<string>();
		}
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		string[] array3 = new string[2] { "HelpCollectionProduct", "Title" };
		Uri uri = null;
		bool flag = false;
		if (!string.IsNullOrEmpty(HelpContextManager.ContextWebHelpUrl) && string.Compare(HelpContextManager.ContextWebHelpUrl, HelpContextManager.ProductHelpLibraryUrl, StringComparison.OrdinalIgnoreCase) != 0)
		{
			flag = true;
		}
		if (flag)
		{
			uri = new Uri(HelpContextManager.ContextWebHelpUrl);
			if (HelpContextManager.IsValidHelpLibraryUrl(uri))
			{
				SPQueryProvider val = new SPQueryProvider(new Uri(HelpContextManager.ContextWebHelpUrl), (uint)CultureInfo.CurrentUICulture.LCID);
				try
				{
					string[] array4 = default(string[]);
					DataTable helpCollectionsForAllProducts = val.GetHelpCollectionsForAllProducts(array3, ref array4);
					if (array4 != null)
					{
						list.AddRange(array4);
					}
					foreach (DataRow row in helpCollectionsForAllProducts.Rows)
					{
						string value = row["Title"].ToString();
						string text2 = row["HelpCollectionProduct"].ToString();
						list2.Add(text2);
						m_availableHelpCollections.Add(text2, value);
						if (list.Contains(text2) && !m_checkedHelpCollections.Contains(text2) && !text.Contains(text2))
						{
							m_checkedHelpCollections.Add(text2);
						}
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
		}
		if (string.IsNullOrEmpty(HelpContextManager.ProductHelpLibraryUrl))
		{
			return;
		}
		uri = new Uri(HelpContextManager.ProductHelpLibraryUrl);
		if (!HelpContextManager.IsValidHelpLibraryUrl(uri))
		{
			return;
		}
		SPQueryProvider val2 = new SPQueryProvider(new Uri(HelpContextManager.ProductHelpLibraryUrl), (uint)CultureInfo.CurrentUICulture.LCID);
		try
		{
			string[] array5 = default(string[]);
			DataTable helpCollectionsForAllProducts2 = val2.GetHelpCollectionsForAllProducts(array3, ref array5);
			list.Clear();
			if (array5 != null)
			{
				list.AddRange(array5);
			}
			foreach (DataRow row2 in helpCollectionsForAllProducts2.Rows)
			{
				string value2 = row2["Title"].ToString();
				string text3 = row2["HelpCollectionProduct"].ToString();
				if (!list2.Contains(text3))
				{
					m_availableHelpCollections.Add(text3, value2);
					if (list.Contains(text3) && !m_checkedHelpCollections.Contains(text3) && !text.Contains(text3))
					{
						m_checkedHelpCollections.Add(text3);
					}
				}
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private void RenderHelpCollectionsList()
	{
		if (m_availableHelpCollections == null || m_availableHelpCollections.Count == 0)
		{
			LabelErrorMessage.Text = SPHttpUtility.HtmlEncode(SPResource.GetString("HelpSettingNoHelpCollectionsFound", new object[0]));
			return;
		}
		foreach (KeyValuePair<string, string> availableHelpCollection in m_availableHelpCollections)
		{
			ListItem listItem = new ListItem(SPHttpUtility.HtmlEncode(availableHelpCollection.Value), availableHelpCollection.Key);
			if (m_checkedHelpCollections.Contains(availableHelpCollection.Key))
			{
				listItem.Selected = true;
			}
			cbxlAvailableHelpCollections.Items.Add(listItem);
		}
	}
}
