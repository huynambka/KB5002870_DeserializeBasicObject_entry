using System;
using System.Drawing;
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
public sealed class SPMobilePeopleSearchResultPane : Panel
{
	private Label m_searchResultLabel;

	private Label m_resultMessageLabel;

	private SPMobileSelectionList m_searchResultList;

	public override string ID
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "__Mobile_PeopleSearchOutput";
		}
	}

	internal Label SearchResultLabel
	{
		get
		{
			if (m_searchResultLabel == null)
			{
				m_searchResultLabel = new Label();
				m_searchResultLabel.Font.Bold = BooleanOption.True;
				m_searchResultLabel.Text = SPResource.GetString("MobileSearchResultLabelText");
			}
			return m_searchResultLabel;
		}
	}

	internal Label ResultMessageLabel
	{
		get
		{
			if (m_resultMessageLabel == null)
			{
				m_resultMessageLabel = new Label();
				m_resultMessageLabel.ForeColor = Color.Red;
			}
			return m_resultMessageLabel;
		}
	}

	internal SPMobileSelectionList SearchResultList
	{
		get
		{
			if (m_searchResultList == null)
			{
				m_searchResultList = new SPMobileSelectionList();
				m_searchResultList.SelectType = ListSelectType.Radio;
			}
			return m_searchResultList;
		}
	}

	private string[] SearchResultInHiddenVariable
	{
		get
		{
			string key = "PeopleSearchResult";
			string text = base.MobilePage.HiddenVariables[key] as string;
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			string text2 = ",#";
			StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
			return text.Split(new string[1] { text2 }, options);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		CreatePeopleSearchResultList();
		Controls.Add(SearchResultLabel);
		Controls.Add(ResultMessageLabel);
		Controls.Add(SearchResultList);
	}

	internal void CreatePeopleSearchResultList()
	{
		if (SearchResultInHiddenVariable == null || SearchResultInHiddenVariable.Length == 0)
		{
			return;
		}
		if (SearchResultList.Items.Count > 0)
		{
			SearchResultList.Items.Clear();
		}
		string[] searchResultInHiddenVariable = SearchResultInHiddenVariable;
		foreach (string text in searchResultInHiddenVariable)
		{
			string text2 = ";#";
			StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries;
			string[] array = text.Split(new string[1] { text2 }, options);
			if (array.Length == 2)
			{
				MobileListItem item = new MobileListItem(array[1], array[0]);
				SearchResultList.Items.Add(item);
			}
		}
		if (SearchResultList.Items.Count > 0 && SearchResultList.SelectedIndex == -1)
		{
			SearchResultList.SelectedIndex = 0;
		}
	}
}
