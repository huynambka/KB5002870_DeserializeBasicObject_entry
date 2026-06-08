using System;
using System.Collections;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Navigation;

[ClientCallableType(Name = "NavigationNode", ServerTypeId = "{cd5d6053-7ffd-41ac-bf36-7b856320a122}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "Id", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/navigation/getnodebyid({navigationnodeid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPNavigationNode
{
	private string m_strTitle = "";

	private string m_strTitleResource;

	private SPUserResource m_TitleResource;

	private bool m_bIsExternal;

	private int m_iId;

	private int m_iParentId;

	private SPNavigation m_Navigation;

	private string m_Url = "";

	private SPNavigationNodeCollection m_Children;

	private int m_iNumChildren;

	private DateTime m_dtParented;

	private object m_PropertyArray;

	private Hashtable m_htProperties;

	private Guid m_gScopeId;

	private SPObjectType m_iTargetParentObjectType;

	internal static readonly Guid ListTemplateTypeNavColumnKillSwitchId = new Guid("0DD314CA-4D23-401D-A87F-95D6358E6900");

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 256)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public string Title
	{
		get
		{
			if (CultureInfo.CurrentUICulture.LCID == Navigation.Web.UICulture.LCID)
			{
				return m_strTitle;
			}
			return TitleResource.Value;
		}
		set
		{
			if (!SPUtility.StsCompareStrings(Title, value))
			{
				TitleResource.Value = value;
			}
			if (CultureInfo.CurrentUICulture.LCID == Navigation.Web.UICulture.LCID)
			{
				m_strTitle = value;
			}
		}
	}

	public SPUserResource TitleResource
	{
		get
		{
			if (m_TitleResource == null)
			{
				if (CultureInfo.CurrentUICulture.LCID != Navigation.Web.UICulture.LCID && (string.IsNullOrEmpty(m_strTitleResource) || !m_strTitleResource.StartsWith("$Resources", StringComparison.Ordinal)))
				{
					m_TitleResource = Navigation.Web.UserResources["_NavNode" + Id];
				}
				if (m_TitleResource == null)
				{
					m_TitleResource = new SPUserResource("_NavNode" + Id, m_strTitle, SPResourceType.SingleLine, Navigation.Web, m_strTitleResource, Navigation.Web.UICulture);
				}
				m_TitleResource.Class = SPResourceCategory.NavigationNodeTitle;
			}
			return m_TitleResource;
		}
	}

	[ClientCallable]
	public bool IsVisible
	{
		get
		{
			if (Properties.ContainsKey("vti_nonnavpage"))
			{
				if (Properties["vti_nonnavpage"].GetType().Equals(typeof(bool)))
				{
					return (bool)Properties["vti_nonnavpage"];
				}
				if (Properties["vti_nonnavpage"].GetType().Equals(typeof(string)) && bool.TryParse((string)Properties["vti_nonnavpage"], out var result))
				{
					return result;
				}
			}
			return true;
		}
		set
		{
			Properties["vti_nonnavpage"] = value;
		}
	}

	[ClientCallable]
	public bool IsDocLib
	{
		get
		{
			if (Properties.ContainsKey("vti_navisdoclib"))
			{
				if (Properties["vti_navisdoclib"].GetType().Equals(typeof(bool)))
				{
					return (bool)Properties["vti_navisdoclib"];
				}
				if (Properties["vti_navisdoclib"].GetType().Equals(typeof(string)) && bool.TryParse((string)Properties["vti_navisdoclib"], out var result))
				{
					return result;
				}
			}
			return true;
		}
	}

	[ClientCallable]
	public SPListTemplateType ListTemplateType
	{
		get
		{
			if (!SPKillSwitch.IsActivated(ListTemplateTypeNavColumnKillSwitchId, "1/19/2017", "OCW - revert listTemplateType change in nav"))
			{
				object obj = Properties["vti_navlisttemplatetype"];
				if (obj != null && obj.GetType().Equals(typeof(int)) && Enum.IsDefined(typeof(SPListTemplateType), (int)obj))
				{
					return (SPListTemplateType)obj;
				}
			}
			return SPListTemplateType.NoListTemplate;
		}
	}

	[ClientCallable]
	public bool IsExternal => m_bIsExternal;

	[ClientCallableProperty(SetProperty = false)]
	public int Id => m_iId;

	internal string CanonicalId => SPObjectFactory.GetNavigationNodeCanonicalId(this);

	public int ParentId => m_iParentId;

	public SPNavigationNode Parent => Navigation.GetNodeById(m_iParentId);

	public SPNavigation Navigation
	{
		get
		{
			return m_Navigation;
		}
		internal set
		{
			m_Navigation = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.RelativeOrAbsoluteUrl)]
	[ClientCallable]
	public string Url
	{
		get
		{
			return m_Url;
		}
		set
		{
			m_Url = DeltaPage.ConvertMDSURLtoRegularURL(value);
		}
	}

	public DateTime LastModified
	{
		get
		{
			return m_dtParented;
		}
		internal set
		{
			m_dtParented = value;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	[ClientCallable]
	public SPNavigationNodeCollection Children
	{
		get
		{
			if (m_Children == null)
			{
				m_Children = new SPNavigationNodeCollection(Id, NumberOfChildren, Navigation);
			}
			return m_Children;
		}
	}

	internal int NumberOfChildren => m_iNumChildren;

	public Hashtable Properties
	{
		get
		{
			if (m_htProperties == null)
			{
				m_PropertyArray = Navigation.Web.Request.GetNavigationNodeProperties(Navigation.Web.Url, Id);
				m_htProperties = SPUtility.HashtableFromArray(m_PropertyArray);
			}
			return m_htProperties;
		}
	}

	public Guid TargetSecurityScopeId => m_gScopeId;

	public SPObjectType TargetParentObjectType => m_iTargetParentObjectType;

	public SPNavigationNode(string title, string url)
	{
		m_strTitle = title;
		Url = url;
	}

	public SPNavigationNode(string title, string url, bool isExternal)
	{
		m_strTitle = title;
		Url = url;
		m_bIsExternal = isExternal;
	}

	public SPNavigationNode(string title, string resxTitleResource, string url)
	{
		m_strTitle = title;
		if (!string.IsNullOrEmpty(resxTitleResource) && resxTitleResource.StartsWith("$Resources", StringComparison.Ordinal))
		{
			m_strTitleResource = resxTitleResource;
		}
		Url = url;
	}

	internal SPNavigationNode(int id, SPNavigation navigation)
	{
		m_Navigation = navigation;
		Navigation.Web.Request.GetNavigationNode(Navigation.Web.Url, 1, ref id, ref m_Url, out m_strTitle, out m_strTitleResource, out m_iParentId, out var pbstrDateModified, out var _, out var pbIsExternal, out m_iNumChildren, out m_gScopeId, out var plParentObjectType);
		m_iId = id;
		m_bIsExternal = pbIsExternal != 0;
		if (plParentObjectType >= 0)
		{
			m_iTargetParentObjectType = (SPObjectType)plParentObjectType;
		}
		m_dtParented = SPUtility.CreateDateTimeFromSqlString(pbstrDateModified);
	}

	internal SPNavigationNode(string strUrl, SPNavigation navigation)
	{
		m_Navigation = navigation;
		Navigation.Web.Request.GetNavigationNode(Navigation.Web.Url, 0, ref m_iId, ref strUrl, out m_strTitle, out m_strTitleResource, out m_iParentId, out var pbstrDateModified, out var _, out var pbIsExternal, out m_iNumChildren, out m_gScopeId, out var plParentObjectType);
		m_Url = strUrl;
		m_bIsExternal = pbIsExternal != 0;
		if (plParentObjectType >= 0)
		{
			m_iTargetParentObjectType = (SPObjectType)plParentObjectType;
		}
		m_dtParented = SPUtility.CreateDateTimeFromSqlString(pbstrDateModified);
	}

	internal SPNavigationNode(int parentId, int index, SPNavigation navigation)
	{
		m_Navigation = navigation;
		Navigation.Web.Request.GetNavigationNodeChild(Navigation.Web.Url, parentId, index, out m_iId, out m_Url, out m_strTitle, out m_strTitleResource, out var pbstrDateModified, out var _, out var pbIsExternal, out m_iNumChildren, out m_gScopeId, out var plParentObjectType);
		m_iParentId = parentId;
		m_bIsExternal = pbIsExternal != 0;
		m_iTargetParentObjectType = (SPObjectType)plParentObjectType;
		m_dtParented = SPUtility.CreateDateTimeFromSqlString(pbstrDateModified);
	}

	public void Move(SPNavigationNodeCollection collection, SPNavigationNode previousSibling)
	{
		MoveInternal(collection, previousSibling.Id);
	}

	public void MoveToFirst(SPNavigationNodeCollection collection)
	{
		MoveInternal(collection, -1);
	}

	public void MoveToLast(SPNavigationNodeCollection collection)
	{
		MoveInternal(collection, -2);
	}

	private void MoveInternal(SPNavigationNodeCollection collection, int iPreviousNodeId)
	{
		if (collection.Navigation.UseShared && collection.ParentId == 1002)
		{
			throw new SPException(SPResource.GetString("CannotUpdateTopNav"));
		}
		Navigation.Web.Request.MoveNavigationNode(Navigation.Web.Url, Id, m_dtParented, collection.ParentId, iPreviousNodeId);
		if (collection.ParentId != m_iParentId)
		{
			m_iParentId = collection.ParentId;
		}
	}

	[ClientCallableMethod(ReturnThisObjectState = true)]
	public void Update()
	{
		if (m_htProperties != null)
		{
			SPUtility.UpdateArrayFromHashtable(ref m_PropertyArray, m_htProperties);
		}
		string storeUrl = Url;
		if (storeUrl != null && SPUtility.GetServerRelativeUrlFromUrlNoQueryDecode(Navigation.Web, ref storeUrl))
		{
			Url = storeUrl;
		}
		Navigation.Web.Request.UpdateNavigationNode(Navigation.Web.Url, Id, m_dtParented, m_strTitle, Url, ref m_PropertyArray, out var pbstrDateModified);
		m_dtParented = SPUtility.CreateDateTimeFromSqlString(pbstrDateModified);
		if (m_TitleResource != null)
		{
			m_TitleResource.UpdateInternal();
		}
	}

	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	public void Delete()
	{
		Navigation.Web.Request.DeleteNavigationNode(Navigation.Web.Url, Id, m_dtParented);
	}

	internal void AddInternal(int iPreviousNodeId, int iParentId, bool bAddToQuickLaunch, bool bAddToSearchNav)
	{
		SPWeb web = Navigation.Web;
		string storeUrl = Url;
		if (storeUrl != null)
		{
			if (SPUtility.IsAbsoluteUrl(storeUrl) && !storeUrl.StartsWith(web.Site.Url, StringComparison.OrdinalIgnoreCase))
			{
				m_bIsExternal = true;
			}
			if (!SPUtility.GetServerRelativeUrlFromUrlNoQueryDecode(Navigation.Web, ref storeUrl))
			{
				m_bIsExternal = true;
			}
		}
		string pbstrDateModified;
		int iId = web.Request.AddNavigationNode(web.Url, m_strTitle, m_strTitleResource, storeUrl, m_bIsExternal ? 1 : 0, iParentId, iPreviousNodeId, bAddToQuickLaunch, bAddToSearchNav, out pbstrDateModified);
		m_iId = iId;
		LastModified = SPUtility.CreateDateTimeFromSqlString(pbstrDateModified);
	}
}
