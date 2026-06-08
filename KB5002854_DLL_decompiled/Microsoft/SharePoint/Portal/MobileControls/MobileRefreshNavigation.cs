using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Portal.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class MobileRefreshNavigation : SPMobileButtonNavigation
{
	private string m_ControlForRefresh;

	private MobileListViewIterator m_ListViewIterator;

	public override string RedirectUrl
	{
		get
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			if (string.IsNullOrEmpty(((SPMobileButtonNavigation)this).RedirectUrl) && ListViewIterator != null)
			{
				SelectionList listViewSelectionListControl = ListViewIterator.ListViewSelectionListControl;
				string value = listViewSelectionListControl.Selection.Value;
				SPView view = ((SPMobileComponent)this).List.GetView(new Guid(value));
				string viewUrl = SPMobileUtility.GetViewUrl(((SPMobileComponent)this).List, view);
				((SPMobileButtonNavigation)this).RedirectUrl = MobileUtility.AppendViewModeQueryString(viewUrl, MobileUtility.GetViewMode());
			}
			return ((SPMobileButtonNavigation)this).RedirectUrl;
		}
		set
		{
			((SPMobileButtonNavigation)this).RedirectUrl = value;
		}
	}

	public string ControlForRefresh
	{
		get
		{
			return m_ControlForRefresh;
		}
		set
		{
			m_ControlForRefresh = value;
		}
	}

	internal MobileListViewIterator ListViewIterator
	{
		get
		{
			if (m_ListViewIterator == null)
			{
				m_ListViewIterator = FindListViewIterator(((MobileControl)this).MobilePage);
			}
			return m_ListViewIterator;
		}
	}

	protected override bool DisplayNavigation
	{
		get
		{
			if (ListViewIterator != null)
			{
				return ListViewIterator.ListViewSelectionListControl.Items.Count > 1;
			}
			return false;
		}
	}

	internal MobileListViewIterator FindListViewIterator(Control parent)
	{
		Control control = null;
		foreach (Control control2 in parent.Controls)
		{
			if (control2.ID == ControlForRefresh)
			{
				control = control2;
				break;
			}
			if (control2.Controls.Count > 0)
			{
				control = (Control)(object)FindListViewIterator(control2);
				if (control != null)
				{
					break;
				}
			}
		}
		return control as MobileListViewIterator;
	}
}
