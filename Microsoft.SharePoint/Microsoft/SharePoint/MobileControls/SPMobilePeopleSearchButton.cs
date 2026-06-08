using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200269F RID: 9887
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobilePeopleSearchButton : SPMobileButtonNavigation
	{
		// Token: 0x1700735B RID: 29531
		// (get) Token: 0x06017E14 RID: 97812 RVA: 0x0090A221 File Offset: 0x00908421
		protected override bool DisplayNavigation
		{
			get
			{
				return this.Web.DoesUserHavePermissions(SPBasePermissions.BrowseUserInfo);
			}
		}

		// Token: 0x1700735C RID: 29532
		// (get) Token: 0x06017E15 RID: 97813 RVA: 0x0090A234 File Offset: 0x00908434
		internal string InputPaneId
		{
			get
			{
				return "__Mobile_PeopleSearchInput";
			}
		}

		// Token: 0x1700735D RID: 29533
		// (get) Token: 0x06017E16 RID: 97814 RVA: 0x0090A23B File Offset: 0x0090843B
		internal string ResultPaneId
		{
			get
			{
				return "__Mobile_PeopleSearchOutput";
			}
		}

		// Token: 0x1700735E RID: 29534
		// (get) Token: 0x06017E17 RID: 97815 RVA: 0x0090A244 File Offset: 0x00908444
		internal SPMobilePeopleSearchInputPane SearchInputPane
		{
			get
			{
				if (this.m_searchInputPane == null)
				{
					Control control = SPMobileUtility.FindControl(this.InputPaneId, base.Form);
					if (control != null)
					{
						this.m_searchInputPane = control as SPMobilePeopleSearchInputPane;
					}
					else
					{
						ULS.SendTraceTag(926430055U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMobilePeopleSearchButton: {0} does not contain {1}.", new object[]
						{
							base.Form,
							typeof(SPMobilePeopleSearchInputPane)
						});
					}
				}
				return this.m_searchInputPane;
			}
		}

		// Token: 0x1700735F RID: 29535
		// (get) Token: 0x06017E18 RID: 97816 RVA: 0x0090A2B8 File Offset: 0x009084B8
		internal SPMobilePeopleSearchResultPane SearchResultPane
		{
			get
			{
				if (this.m_searchResultPane == null)
				{
					Control control = SPMobileUtility.FindControl(this.ResultPaneId, base.Form);
					if (control != null)
					{
						this.m_searchResultPane = control as SPMobilePeopleSearchResultPane;
					}
					else
					{
						ULS.SendTraceTag(926430056U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPMobilePeopleSearchButton: {0} does not contain {1}.", new object[]
						{
							base.Form,
							typeof(SPMobilePeopleSearchResultPane)
						});
					}
				}
				return this.m_searchResultPane;
			}
		}

		// Token: 0x06017E19 RID: 97817 RVA: 0x0090A32C File Offset: 0x0090852C
		protected override void OnClick(object sender, EventArgs e)
		{
			if (this.SearchInputPane == null || this.SearchResultPane == null)
			{
				ULS.SendTraceTag(926430057U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPMobilePeopleSearchButton: {0} has to contain both {1} and {2}.", new object[]
				{
					base.Form,
					typeof(SPMobilePeopleSearchInputPane),
					typeof(SPMobilePeopleSearchResultPane)
				});
				return;
			}
			bool flag = false;
			string text = this.SearchInputPane.SearchInputTextBox.Text;
			bool flag2 = false;
			IList<SPPrincipalInfo> list = this.SearchPeople(text, out flag2);
			if (list == null || list.Count == 0)
			{
				this.SearchResultPane.ResultMessageLabel.Text = SPResource.GetString("MobilePeopleNotFoundMessage", new object[0]);
			}
			else if (flag2)
			{
				this.SearchResultPane.ResultMessageLabel.Text = SPResource.GetString("MobilePeopleTooManyPeopleMessage", new object[0]);
			}
			else
			{
				this.SavePeopleSearchResultIntoHiddenField(list);
				this.SearchResultPane.CreatePeopleSearchResultList();
				flag = true;
			}
			this.SearchResultPane.ResultMessageLabel.Visible = !flag;
			this.SearchResultPane.SearchResultList.Visible = flag;
		}

		// Token: 0x06017E1A RID: 97818 RVA: 0x0090A43C File Offset: 0x0090863C
		private void SavePeopleSearchResultIntoHiddenField(IList<SPPrincipalInfo> people)
		{
			if (people == null)
			{
				throw new ArgumentNullException("people");
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (SPPrincipalInfo spprincipalInfo in people)
			{
				if (spprincipalInfo != null)
				{
					stringBuilder.Append(",#");
					stringBuilder.Append(spprincipalInfo.PrincipalId);
					stringBuilder.Append(";#");
					stringBuilder.Append(spprincipalInfo.DisplayName);
				}
			}
			string text = "PeopleSearchResult";
			base.MobilePage.HiddenVariables[text] = stringBuilder.ToString();
		}

		// Token: 0x17007360 RID: 29536
		// (get) Token: 0x06017E1B RID: 97819 RVA: 0x0090A4E4 File Offset: 0x009086E4
		private int SearchLimit
		{
			get
			{
				string text = "mobile_peoplesearchresultlimit";
				int mobileConfigValueAsInt = SPMobileUtility.GetMobileConfigValueAsInt(this.Web, text);
				if (mobileConfigValueAsInt == 0)
				{
					return this.m_defaultSearchLimit;
				}
				return mobileConfigValueAsInt;
			}
		}

		// Token: 0x17007361 RID: 29537
		// (get) Token: 0x06017E1C RID: 97820 RVA: 0x0090A510 File Offset: 0x00908710
		private SPPrincipalType PrincipalType
		{
			get
			{
				SPMobilePeoplePickerForm spmobilePeoplePickerForm = base.Form as SPMobilePeoplePickerForm;
				if (spmobilePeoplePickerForm == null)
				{
					return SPPrincipalType.None;
				}
				if (spmobilePeoplePickerForm.PeopleOnly)
				{
					return SPPrincipalType.User;
				}
				int selectionGroup = spmobilePeoplePickerForm.SelectionGroup;
				if (selectionGroup <= 0)
				{
					return SPPrincipalType.User | SPPrincipalType.SecurityGroup | SPPrincipalType.SharePointGroup;
				}
				return SPPrincipalType.User | SPPrincipalType.SecurityGroup;
			}
		}

		// Token: 0x17007362 RID: 29538
		// (get) Token: 0x06017E1D RID: 97821 RVA: 0x0090A547 File Offset: 0x00908747
		private SPPrincipalSource PrincipalSource
		{
			get
			{
				if (this.m_principalSource == SPPrincipalSource.None)
				{
					if (this.Web.IsADAccountCreationMode)
					{
						this.m_principalSource = SPPrincipalSource.UserInfoList;
					}
					else
					{
						this.m_principalSource = SPPrincipalSource.All;
					}
				}
				return this.m_principalSource;
			}
		}

		// Token: 0x17007363 RID: 29539
		// (get) Token: 0x06017E1E RID: 97822 RVA: 0x0090A578 File Offset: 0x00908778
		private SPUserCollection UsersContainer
		{
			get
			{
				SPMobilePeoplePickerForm spmobilePeoplePickerForm = base.Form as SPMobilePeoplePickerForm;
				if (spmobilePeoplePickerForm == null)
				{
					return null;
				}
				int selectionGroup = spmobilePeoplePickerForm.SelectionGroup;
				if (0 >= selectionGroup)
				{
					return null;
				}
				SPGroup byID = this.Web.SiteGroups.GetByID(selectionGroup);
				if (byID == null)
				{
					return null;
				}
				return byID.Users;
			}
		}

		// Token: 0x06017E1F RID: 97823 RVA: 0x0090A5C0 File Offset: 0x009087C0
		private IList<SPPrincipalInfo> SearchPeople(string search, out bool reachMaxCount)
		{
			if (string.IsNullOrEmpty(search))
			{
				reachMaxCount = false;
				return null;
			}
			return SPUtility.SearchPrincipals(this.Web, search, this.PrincipalType, this.PrincipalSource, this.UsersContainer, this.SearchLimit, out reachMaxCount);
		}

		// Token: 0x0400F33B RID: 62267
		private int m_defaultSearchLimit = 50;

		// Token: 0x0400F33C RID: 62268
		private SPMobilePeopleSearchInputPane m_searchInputPane;

		// Token: 0x0400F33D RID: 62269
		private SPMobilePeopleSearchResultPane m_searchResultPane;

		// Token: 0x0400F33E RID: 62270
		private SPPrincipalSource m_principalSource;
	}
}
