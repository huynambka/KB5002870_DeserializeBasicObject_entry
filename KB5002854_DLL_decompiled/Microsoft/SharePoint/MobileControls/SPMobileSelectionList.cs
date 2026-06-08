using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileSelectionList : SelectionList
{
	private bool m_formActivated;

	private bool m_formDeactivated;

	private bool IsFormReactivated
	{
		get
		{
			if (base.MobilePage.IsPostBack)
			{
				return m_formActivated;
			}
			return false;
		}
	}

	private bool IsPostBackOnDeactiveForm
	{
		get
		{
			if (!m_formDeactivated)
			{
				return base.Form != base.MobilePage.ActiveForm;
			}
			return false;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.Form.Activate += OnFormActivate;
		base.Form.Deactivate += OnFormDeactivate;
		base.OnInit(e);
	}

	private void OnFormActivate(object sender, EventArgs e)
	{
		m_formActivated = true;
	}

	private void OnFormDeactivate(object sender, EventArgs e)
	{
		m_formDeactivated = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void LoadPrivateViewState(object state)
	{
		if (!base.IsMultiSelect)
		{
			base.SelectedIndex = Convert.ToInt32(state, CultureInfo.InvariantCulture);
			return;
		}
		if (base.Items.Count == 1)
		{
			string empty = string.Empty;
			if (!IsPostBackOnDeactiveForm && !IsFormReactivated)
			{
				empty = SPRequestParameterUtility.GetValue<string>(base.MobilePage.Request, ClientID, SPRequestParameterSource.Form);
				if (string.IsNullOrEmpty(empty))
				{
					base.SelectedIndex = -1;
				}
			}
			else
			{
				base.SelectedIndex = Convert.ToInt32(state, CultureInfo.InvariantCulture);
			}
			return;
		}
		List<int> list = state as List<int>;
		foreach (int item in list)
		{
			if (item < base.Items.Count)
			{
				base.Items[item].Selected = true;
			}
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override object SavePrivateViewState()
	{
		if (!base.IsMultiSelect)
		{
			return base.SelectedIndex;
		}
		if (base.Items.Count == 1)
		{
			return base.SelectedIndex;
		}
		int num = 0;
		List<int> list = new List<int>();
		foreach (MobileListItem item in base.Items)
		{
			if (item.Selected)
			{
				list.Add(num);
			}
			num++;
		}
		return list;
	}
}
