using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Navigation
{
	// Token: 0x02001D35 RID: 7477
	[SubsetCallableType]
	[ClientCallableType(Name = "NavigationNode", ServerTypeId = "{cd5d6053-7ffd-41ac-bf36-7b856320a122}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "Id", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/navigation/getnodebyid({navigationnodeid})")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPNavigationNode
	{
		// Token: 0x170059D8 RID: 23000
		// (get) Token: 0x06012802 RID: 75778 RVA: 0x00718AB7 File Offset: 0x00716CB7
		// (set) Token: 0x06012803 RID: 75779 RVA: 0x00718AEC File Offset: 0x00716CEC
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 256)]
		[ClientCallable]
		public string Title
		{
			get
			{
				if (CultureInfo.CurrentUICulture.LCID == this.Navigation.Web.UICulture.LCID)
				{
					return this.m_strTitle;
				}
				return this.TitleResource.Value;
			}
			set
			{
				if (!SPUtility.StsCompareStrings(this.Title, value))
				{
					this.TitleResource.Value = value;
				}
				if (CultureInfo.CurrentUICulture.LCID == this.Navigation.Web.UICulture.LCID)
				{
					this.m_strTitle = value;
				}
			}
		}

		// Token: 0x170059D9 RID: 23001
		// (get) Token: 0x06012804 RID: 75780 RVA: 0x00718B3C File Offset: 0x00716D3C
		public SPUserResource TitleResource
		{
			get
			{
				if (this.m_TitleResource == null)
				{
					if (CultureInfo.CurrentUICulture.LCID != this.Navigation.Web.UICulture.LCID && (string.IsNullOrEmpty(this.m_strTitleResource) || !this.m_strTitleResource.StartsWith("$Resources", StringComparison.Ordinal)))
					{
						this.m_TitleResource = this.Navigation.Web.UserResources["_NavNode" + this.Id.ToString()];
					}
					if (this.m_TitleResource == null)
					{
						this.m_TitleResource = new SPUserResource("_NavNode" + this.Id.ToString(), this.m_strTitle, SPResourceType.SingleLine, this.Navigation.Web, this.m_strTitleResource, this.Navigation.Web.UICulture, false);
					}
					this.m_TitleResource.Class = SPResourceCategory.NavigationNodeTitle;
				}
				return this.m_TitleResource;
			}
		}

		// Token: 0x170059DA RID: 23002
		// (get) Token: 0x06012805 RID: 75781 RVA: 0x00718C30 File Offset: 0x00716E30
		// (set) Token: 0x06012806 RID: 75782 RVA: 0x00718CD5 File Offset: 0x00716ED5
		[ClientCallable]
		public bool IsVisible
		{
			get
			{
				if (this.Properties.ContainsKey("vti_nonnavpage"))
				{
					if (this.Properties["vti_nonnavpage"].GetType().Equals(typeof(bool)))
					{
						return (bool)this.Properties["vti_nonnavpage"];
					}
					bool flag;
					if (this.Properties["vti_nonnavpage"].GetType().Equals(typeof(string)) && bool.TryParse((string)this.Properties["vti_nonnavpage"], out flag))
					{
						return flag;
					}
				}
				return true;
			}
			set
			{
				this.Properties["vti_nonnavpage"] = value;
			}
		}

		// Token: 0x170059DB RID: 23003
		// (get) Token: 0x06012807 RID: 75783 RVA: 0x00718CF0 File Offset: 0x00716EF0
		[ClientCallable]
		public bool IsDocLib
		{
			get
			{
				if (this.Properties.ContainsKey("vti_navisdoclib"))
				{
					if (this.Properties["vti_navisdoclib"].GetType().Equals(typeof(bool)))
					{
						return (bool)this.Properties["vti_navisdoclib"];
					}
					bool flag;
					if (this.Properties["vti_navisdoclib"].GetType().Equals(typeof(string)) && bool.TryParse((string)this.Properties["vti_navisdoclib"], out flag))
					{
						return flag;
					}
				}
				return true;
			}
		}

		// Token: 0x170059DC RID: 23004
		// (get) Token: 0x06012808 RID: 75784 RVA: 0x00718D98 File Offset: 0x00716F98
		[ClientCallable]
		public SPListTemplateType ListTemplateType
		{
			get
			{
				if (!SPKillSwitch.IsActivated(SPNavigationNode.ListTemplateTypeNavColumnKillSwitchId, "1/19/2017", "OCW - revert listTemplateType change in nav"))
				{
					object obj = this.Properties["vti_navlisttemplatetype"];
					if (obj != null && obj.GetType().Equals(typeof(int)) && Enum.IsDefined(typeof(SPListTemplateType), (int)obj))
					{
						return (SPListTemplateType)obj;
					}
				}
				return SPListTemplateType.NoListTemplate;
			}
		}

		// Token: 0x170059DD RID: 23005
		// (get) Token: 0x06012809 RID: 75785 RVA: 0x00718E0A File Offset: 0x0071700A
		[ClientCallable]
		public bool IsExternal
		{
			get
			{
				return this.m_bIsExternal;
			}
		}

		// Token: 0x170059DE RID: 23006
		// (get) Token: 0x0601280A RID: 75786 RVA: 0x00718E12 File Offset: 0x00717012
		[ClientCallableProperty(SetProperty = false)]
		public int Id
		{
			get
			{
				return this.m_iId;
			}
		}

		// Token: 0x170059DF RID: 23007
		// (get) Token: 0x0601280B RID: 75787 RVA: 0x00718E1A File Offset: 0x0071701A
		internal string CanonicalId
		{
			get
			{
				return SPObjectFactory.GetNavigationNodeCanonicalId(this);
			}
		}

		// Token: 0x170059E0 RID: 23008
		// (get) Token: 0x0601280C RID: 75788 RVA: 0x00718E22 File Offset: 0x00717022
		public int ParentId
		{
			get
			{
				return this.m_iParentId;
			}
		}

		// Token: 0x170059E1 RID: 23009
		// (get) Token: 0x0601280D RID: 75789 RVA: 0x00718E2A File Offset: 0x0071702A
		public SPNavigationNode Parent
		{
			get
			{
				return this.Navigation.GetNodeById(this.m_iParentId);
			}
		}

		// Token: 0x170059E2 RID: 23010
		// (get) Token: 0x0601280E RID: 75790 RVA: 0x00718E3D File Offset: 0x0071703D
		// (set) Token: 0x0601280F RID: 75791 RVA: 0x00718E45 File Offset: 0x00717045
		public SPNavigation Navigation
		{
			get
			{
				return this.m_Navigation;
			}
			internal set
			{
				this.m_Navigation = value;
			}
		}

		// Token: 0x170059E3 RID: 23011
		// (get) Token: 0x06012810 RID: 75792 RVA: 0x00718E4E File Offset: 0x0071704E
		// (set) Token: 0x06012811 RID: 75793 RVA: 0x00718E56 File Offset: 0x00717056
		[ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeOrAbsoluteUrl)]
		[ClientCallable]
		public string Url
		{
			get
			{
				return this.m_Url;
			}
			set
			{
				this.m_Url = DeltaPage.ConvertMDSURLtoRegularURL(value);
			}
		}

		// Token: 0x170059E4 RID: 23012
		// (get) Token: 0x06012812 RID: 75794 RVA: 0x00718E64 File Offset: 0x00717064
		// (set) Token: 0x06012813 RID: 75795 RVA: 0x00718E6C File Offset: 0x0071706C
		public DateTime LastModified
		{
			get
			{
				return this.m_dtParented;
			}
			internal set
			{
				this.m_dtParented = value;
			}
		}

		// Token: 0x170059E5 RID: 23013
		// (get) Token: 0x06012814 RID: 75796 RVA: 0x00718E75 File Offset: 0x00717075
		[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
		[ClientCallable]
		public SPNavigationNodeCollection Children
		{
			get
			{
				if (this.m_Children == null)
				{
					this.m_Children = new SPNavigationNodeCollection(this.Id, this.NumberOfChildren, this.Navigation);
				}
				return this.m_Children;
			}
		}

		// Token: 0x170059E6 RID: 23014
		// (get) Token: 0x06012815 RID: 75797 RVA: 0x00718EA2 File Offset: 0x007170A2
		internal int NumberOfChildren
		{
			get
			{
				return this.m_iNumChildren;
			}
		}

		// Token: 0x170059E7 RID: 23015
		// (get) Token: 0x06012816 RID: 75798 RVA: 0x00718EAC File Offset: 0x007170AC
		public Hashtable Properties
		{
			get
			{
				if (this.m_htProperties == null)
				{
					this.m_PropertyArray = this.Navigation.Web.Request.GetNavigationNodeProperties(this.Navigation.Web.Url, this.Id);
					this.m_htProperties = SPUtility.HashtableFromArray(this.m_PropertyArray);
				}
				return this.m_htProperties;
			}
		}

		// Token: 0x170059E8 RID: 23016
		// (get) Token: 0x06012817 RID: 75799 RVA: 0x00718F09 File Offset: 0x00717109
		public Guid TargetSecurityScopeId
		{
			get
			{
				return this.m_gScopeId;
			}
		}

		// Token: 0x170059E9 RID: 23017
		// (get) Token: 0x06012818 RID: 75800 RVA: 0x00718F11 File Offset: 0x00717111
		public SPObjectType TargetParentObjectType
		{
			get
			{
				return this.m_iTargetParentObjectType;
			}
		}

		// Token: 0x06012819 RID: 75801 RVA: 0x00718F19 File Offset: 0x00717119
		public SPNavigationNode(string title, string url)
		{
			this.m_strTitle = title;
			this.Url = url;
		}

		// Token: 0x0601281A RID: 75802 RVA: 0x00718F45 File Offset: 0x00717145
		public SPNavigationNode(string title, string url, bool isExternal)
		{
			this.m_strTitle = title;
			this.Url = url;
			this.m_bIsExternal = isExternal;
		}

		// Token: 0x0601281B RID: 75803 RVA: 0x00718F78 File Offset: 0x00717178
		public SPNavigationNode(string title, string resxTitleResource, string url)
		{
			this.m_strTitle = title;
			if (!string.IsNullOrEmpty(resxTitleResource) && resxTitleResource.StartsWith("$Resources", StringComparison.Ordinal))
			{
				this.m_strTitleResource = resxTitleResource;
			}
			this.Url = url;
		}

		// Token: 0x0601281C RID: 75804 RVA: 0x00718FCC File Offset: 0x007171CC
		internal SPNavigationNode(int id, SPNavigation navigation)
		{
			this.m_Navigation = navigation;
			string text;
			int num;
			int num2;
			int num3;
			this.Navigation.Web.Request.GetNavigationNode(this.Navigation.Web.Url, 1, ref id, ref this.m_Url, out this.m_strTitle, out this.m_strTitleResource, out this.m_iParentId, out text, out num, out num2, out this.m_iNumChildren, out this.m_gScopeId, out num3);
			this.m_iId = id;
			this.m_bIsExternal = num2 != 0;
			if (num3 >= 0)
			{
				this.m_iTargetParentObjectType = (SPObjectType)num3;
			}
			this.m_dtParented = SPUtility.CreateDateTimeFromSqlString(text);
		}

		// Token: 0x0601281D RID: 75805 RVA: 0x0071907C File Offset: 0x0071727C
		internal SPNavigationNode(string strUrl, SPNavigation navigation)
		{
			this.m_Navigation = navigation;
			string text;
			int num;
			int num2;
			int num3;
			this.Navigation.Web.Request.GetNavigationNode(this.Navigation.Web.Url, 0, ref this.m_iId, ref strUrl, out this.m_strTitle, out this.m_strTitleResource, out this.m_iParentId, out text, out num, out num2, out this.m_iNumChildren, out this.m_gScopeId, out num3);
			this.m_Url = strUrl;
			this.m_bIsExternal = num2 != 0;
			if (num3 >= 0)
			{
				this.m_iTargetParentObjectType = (SPObjectType)num3;
			}
			this.m_dtParented = SPUtility.CreateDateTimeFromSqlString(text);
		}

		// Token: 0x0601281E RID: 75806 RVA: 0x0071912C File Offset: 0x0071732C
		internal SPNavigationNode(int parentId, int index, SPNavigation navigation)
		{
			this.m_Navigation = navigation;
			string text;
			int num;
			int num2;
			int num3;
			this.Navigation.Web.Request.GetNavigationNodeChild(this.Navigation.Web.Url, parentId, index, out this.m_iId, out this.m_Url, out this.m_strTitle, out this.m_strTitleResource, out text, out num, out num2, out this.m_iNumChildren, out this.m_gScopeId, out num3);
			this.m_iParentId = parentId;
			this.m_bIsExternal = num2 != 0;
			this.m_iTargetParentObjectType = (SPObjectType)num3;
			this.m_dtParented = SPUtility.CreateDateTimeFromSqlString(text);
		}

		// Token: 0x0601281F RID: 75807 RVA: 0x007191D6 File Offset: 0x007173D6
		public void Move(SPNavigationNodeCollection collection, SPNavigationNode previousSibling)
		{
			this.MoveInternal(collection, previousSibling.Id);
		}

		// Token: 0x06012820 RID: 75808 RVA: 0x007191E5 File Offset: 0x007173E5
		public void MoveToFirst(SPNavigationNodeCollection collection)
		{
			this.MoveInternal(collection, -1);
		}

		// Token: 0x06012821 RID: 75809 RVA: 0x007191EF File Offset: 0x007173EF
		public void MoveToLast(SPNavigationNodeCollection collection)
		{
			this.MoveInternal(collection, -2);
		}

		// Token: 0x06012822 RID: 75810 RVA: 0x007191FC File Offset: 0x007173FC
		private void MoveInternal(SPNavigationNodeCollection collection, int iPreviousNodeId)
		{
			if (collection.Navigation.UseShared && collection.ParentId == 1002)
			{
				throw new SPException(SPResource.GetString("CannotUpdateTopNav", new object[0]));
			}
			this.Navigation.Web.Request.MoveNavigationNode(this.Navigation.Web.Url, this.Id, this.m_dtParented, collection.ParentId, iPreviousNodeId);
			if (collection.ParentId != this.m_iParentId)
			{
				this.m_iParentId = collection.ParentId;
			}
		}

		// Token: 0x06012823 RID: 75811 RVA: 0x0071928C File Offset: 0x0071748C
		[ClientCallableMethod(ReturnThisObjectState = true)]
		public void Update()
		{
			if (this.m_htProperties != null)
			{
				SPUtility.UpdateArrayFromHashtable(ref this.m_PropertyArray, this.m_htProperties);
			}
			string url = this.Url;
			if (url != null && SPUtility.GetServerRelativeUrlFromUrlNoQueryDecode(this.Navigation.Web, ref url))
			{
				this.Url = url;
			}
			string text;
			this.Navigation.Web.Request.UpdateNavigationNode(this.Navigation.Web.Url, this.Id, this.m_dtParented, this.m_strTitle, this.Url, ref this.m_PropertyArray, out text);
			this.m_dtParented = SPUtility.CreateDateTimeFromSqlString(text);
			if (this.m_TitleResource != null)
			{
				this.m_TitleResource.UpdateInternal();
			}
		}

		// Token: 0x06012824 RID: 75812 RVA: 0x0071933B File Offset: 0x0071753B
		[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
		public void Delete()
		{
			this.Navigation.Web.Request.DeleteNavigationNode(this.Navigation.Web.Url, this.Id, this.m_dtParented);
		}

		// Token: 0x06012825 RID: 75813 RVA: 0x00719370 File Offset: 0x00717570
		internal void AddInternal(int iPreviousNodeId, int iParentId, bool bAddToQuickLaunch, bool bAddToSearchNav)
		{
			SPWeb web = this.Navigation.Web;
			string url = this.Url;
			if (url != null)
			{
				if (SPUtility.IsAbsoluteUrl(url) && !url.StartsWith(web.Site.Url, StringComparison.OrdinalIgnoreCase))
				{
					this.m_bIsExternal = true;
				}
				if (!SPUtility.GetServerRelativeUrlFromUrlNoQueryDecode(this.Navigation.Web, ref url))
				{
					this.m_bIsExternal = true;
				}
			}
			string text;
			int num = web.Request.AddNavigationNode(web.Url, this.m_strTitle, this.m_strTitleResource, url, this.m_bIsExternal ? 1 : 0, iParentId, iPreviousNodeId, bAddToQuickLaunch, bAddToSearchNav, out text);
			this.m_iId = num;
			this.LastModified = SPUtility.CreateDateTimeFromSqlString(text);
		}

		// Token: 0x0400C337 RID: 49975
		private string m_strTitle = "";

		// Token: 0x0400C338 RID: 49976
		private string m_strTitleResource;

		// Token: 0x0400C339 RID: 49977
		private SPUserResource m_TitleResource;

		// Token: 0x0400C33A RID: 49978
		private bool m_bIsExternal;

		// Token: 0x0400C33B RID: 49979
		private int m_iId;

		// Token: 0x0400C33C RID: 49980
		private int m_iParentId;

		// Token: 0x0400C33D RID: 49981
		private SPNavigation m_Navigation;

		// Token: 0x0400C33E RID: 49982
		private string m_Url = "";

		// Token: 0x0400C33F RID: 49983
		private SPNavigationNodeCollection m_Children;

		// Token: 0x0400C340 RID: 49984
		private int m_iNumChildren;

		// Token: 0x0400C341 RID: 49985
		private DateTime m_dtParented;

		// Token: 0x0400C342 RID: 49986
		private object m_PropertyArray;

		// Token: 0x0400C343 RID: 49987
		private Hashtable m_htProperties;

		// Token: 0x0400C344 RID: 49988
		private Guid m_gScopeId;

		// Token: 0x0400C345 RID: 49989
		private SPObjectType m_iTargetParentObjectType;

		// Token: 0x0400C346 RID: 49990
		internal static readonly Guid ListTemplateTypeNavColumnKillSwitchId = new Guid("0DD314CA-4D23-401D-A87F-95D6358E6900");
	}
}
