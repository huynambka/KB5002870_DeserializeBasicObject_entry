using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Portal.ClaimProviders;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class ProfilesQueryControl : SimpleQueryControl
{
	private const int _maxSize = 200;

	private ProfileSearchFlags m_profileSearchFlags;

	private OrganizationClaimHierarchyProvider m_hiearchyProvider;

	public ProfileSearchFlags ProfileSearchFlags
	{
		get
		{
			return m_profileSearchFlags;
		}
		set
		{
			m_profileSearchFlags = value;
		}
	}

	public SPClaimHierarchyProvider HierarchyProvider
	{
		get
		{
			if (m_hiearchyProvider == null)
			{
				m_hiearchyProvider = new OrganizationClaimHierarchyProvider();
			}
			return (SPClaimHierarchyProvider)(object)m_hiearchyProvider;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		((Control)this).OnLoad(e);
		((SimpleQueryControl)this).SearchColumnNames.Clear();
		if ((ProfileSearchFlags & ProfileSearchFlags.User) != 0)
		{
			((SimpleQueryControl)this).SearchColumnNames.Add(ProfileType.User.ToString());
		}
		if ((ProfileSearchFlags & ProfileSearchFlags.Organization) != 0)
		{
			((SimpleQueryControl)this).SearchColumnNames.Add(ProfileType.Organization.ToString());
		}
		if ((ProfileSearchFlags & ProfileSearchFlags.MemberGroup) != 0)
		{
			((SimpleQueryControl)this).SearchColumnNames.Add(ProfileType.Group.ToString());
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void CreateChildControls()
	{
		((SimpleQueryControl)this).CreateChildControls();
		if (((PickerQueryControlBase)this).ColumnList != null && ((PickerQueryControlBase)this).PickerDialog != null && ((PickerQueryControlBase)this).PickerDialog.EditorControl != null && ((PickerQueryControlBase)this).PickerDialog.EditorControl is ProfilesEditor { DefaultProfileType: not (ProfileType)0 } profilesEditor)
		{
			int num = ((SimpleQueryControl)this).SearchColumnNames.IndexOf(profilesEditor.DefaultProfileType.ToString());
			if (num != -1)
			{
				((PickerQueryControlBase)this).ColumnList.SelectedIndex = num;
			}
		}
	}

	protected override int IssueQuery(string search, string groupName, int pageIndex, int pageSize)
	{
		return ((PickerQueryControlBase)this).IssueQuery(search, groupName, string.Empty, string.Empty, pageIndex, pageSize);
	}

	protected override int IssueQuery(string search, string groupName, string providerID, string hierarchynodeID, int pageIndex, int pageSize)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected O, but got Unknown
		ProfilesEditor profilesEditor = ((PickerQueryControlBase)this).PickerDialog.EditorControl as ProfilesEditor;
		string[] array = search.Split(' ');
		ProfileManagerBase profileManagerBase = null;
		OrganizationProfileManager organizationProfileManager = new OrganizationProfileManager(profilesEditor.CurrentUserProfileApplicationProxy, profilesEditor.CurrentPartitionID);
		ProfileSearchFlags sFlags = (ProfileSearchFlags)0;
		if (groupName.Equals(ProfileType.User.ToString()))
		{
			profileManagerBase = new UserProfileManager(profilesEditor.CurrentUserProfileApplicationProxy, profilesEditor.CurrentPartitionID);
			sFlags = ProfileSearchFlags.User;
		}
		else if (groupName.Equals(ProfileType.Organization.ToString()))
		{
			profileManagerBase = organizationProfileManager;
			sFlags = ProfileSearchFlags.Organization;
		}
		else if (groupName.Equals(ProfileType.Group.ToString()))
		{
			sFlags = ProfileSearchFlags.MemberGroup;
		}
		OrganizationProfile organizationProfile = null;
		if (!string.IsNullOrEmpty(hierarchynodeID))
		{
			try
			{
				organizationProfile = organizationProfileManager.GetOrganizationProfile(long.Parse(hierarchynodeID, CultureInfo.InvariantCulture));
			}
			catch (FormatException)
			{
				organizationProfile = null;
			}
			catch (OrganizationNotFoundException)
			{
				organizationProfile = null;
			}
		}
		ProfileBase[] array2 = null;
		array2 = ((profileManagerBase == null || organizationProfile == null) ? ProfileSearchManager.GetProfileSearchManager(profilesEditor.CurrentUserProfileApplicationProxy, profilesEditor.CurrentPartitionID).Search(array, sFlags) : profileManagerBase.Search(organizationProfile, array));
		if (array2 == null || array2.Length == 0)
		{
			return 0;
		}
		List<SPProviderHierarchyTree> list = new List<SPProviderHierarchyTree>();
		SPProviderHierarchyTree val = new SPProviderHierarchyTree(((SPClaimHierarchyProvider)m_hiearchyProvider).Name);
		((SPProviderHierarchyElement)val).Name = ((SPClaimHierarchyProvider)m_hiearchyProvider).Name;
		list.Add(val);
		val = new SPProviderHierarchyTree(((SPClaimHierarchyProvider)m_hiearchyProvider).Name);
		((SPProviderHierarchyElement)val).Name = ((SPClaimHierarchyProvider)m_hiearchyProvider).Name;
		ProfileBase[] array3 = array2;
		foreach (ProfileBase profile in array3)
		{
			PickerEntity val2 = new PickerEntity();
			ClaimProvider.FillPickerEntity(profile, val2);
			((SPProviderHierarchyElement)val).AddEntity(val2);
		}
		list.Add(val);
		if (array2.Length >= 200)
		{
			((PickerQueryControlBase)this).PickerDialog.ErrorMessage = StringResourceManager.GetString((LocStringId)8051);
			((PickerQueryControlBase)this).PickerDialog.SetResults(list.ToArray());
		}
		else
		{
			SPProviderHierarchyTree val3 = new SPProviderHierarchyTree(((SPClaimHierarchyProvider)m_hiearchyProvider).Name);
			((SPProviderHierarchyElement)val3).Name = ((SPClaimHierarchyProvider)m_hiearchyProvider).Name;
			OrganizationClaimHierarchyProvider.FillHierarchy(profilesEditor.CurrentUserProfileApplicationProxy, profilesEditor.CurrentPartitionID, list, val3);
			((PickerQueryControlBase)this).PickerDialog.SetResults((SPProviderHierarchyTree[])(object)new SPProviderHierarchyTree[1] { val3 });
		}
		return array2.Length;
	}
}
