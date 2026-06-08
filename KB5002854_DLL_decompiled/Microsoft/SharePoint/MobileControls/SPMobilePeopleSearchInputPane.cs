using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobilePeopleSearchInputPane : Panel
{
	private TextBox m_searchInputTextBox;

	public override string ID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "__Mobile_PeopleSearchInput";
		}
	}

	internal TextBox SearchInputTextBox
	{
		get
		{
			if (m_searchInputTextBox == null)
			{
				m_searchInputTextBox = new TextBox();
				m_searchInputTextBox.BreakAfter = false;
			}
			return m_searchInputTextBox;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		if (base.Form is SPMobilePeoplePickerForm)
		{
			base.OnInit(e);
			Controls.Add(SearchInputTextBox);
		}
	}
}
