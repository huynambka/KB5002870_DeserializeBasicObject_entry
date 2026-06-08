using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "GroupCollection", ServerTypeId = "{0b9f0e6c-2c15-425e-b0b2-961f78bf1ecf}", CollectionChildItemType = typeof(SPGroup), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", SampleUrl = "{apiroot}/web/sitegroups")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPGroupCollection : SPMemberCollection
{
	internal enum GroupFields
	{
		ID = 0,
		Name = 1,
		Description = 2,
		SiteWebID = 3,
		OwnerID = 4,
		OwnerIsUser = 5,
		OwnerGlobal = 6,
		Type = 7,
		Global = 8,
		SiteID = 9,
		MaxGroupDescription = 10,
		UserID = 10,
		UserSID = 11,
		UserName = 12,
		UserLogin = 13,
		UserEmail = 14,
		UserNotes = 15,
		UserSiteAdmin = 16,
		UserDomainGroup = 17,
		UserFlags = 18,
		GroupID = 19,
		GroupName = 20,
		GroupDescription = 21,
		GroupSiteID = 22,
		GroupOwner = 23,
		GroupOwnerIsUser = 24,
		DistributionGroupAlias = 25,
		DistributionGroupErrorMessage = 26,
		DistributionGroupStatus = 27,
		DistributionGroupJobId = 28,
		DistributionGroupArchives = 29,
		RequestEmail = 30,
		Flags = 31,
		Max = 32
	}

	private SPUser m_user;

	private bool m_OwnedGroups;

	private uint m_dwCount;

	private object[,] m_arrGroupsData;

	private bool m_bGroupsDataInitialized;

	private bool m_readonly;

	private SPGroupCollectionType m_groupCollectionType;

	private static readonly Guid AuditAddingWebTemplateIdKillSwitch = new Guid("047DCF5B-2160-4994-ACD8-E216A7EB2304");

	internal override bool IsDirty => !m_bGroupsDataInitialized;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!m_bGroupsDataInitialized)
			{
				InitGroups();
			}
			return (int)m_dwCount;
		}
	}

	public SPGroup this[string name]
	{
		get
		{
			SPGlobal.FilterBlankSize(name, 255, "name");
			if (!m_bGroupsDataInitialized && m_groupCollectionType != SPGroupCollectionType.GRCT_SiteWeb)
			{
				InitGroups();
			}
			if (m_bGroupsDataInitialized)
			{
				uint index = FindGroup(GroupFields.Name, name);
				return new SPGroup(m_web, m_SecurableObject, m_user, name, m_arrGroupsData, index, 0, m_groupCollectionType);
			}
			return new SPGroup(m_web, m_SecurableObject, m_user, name, null, 0u, 0, m_groupCollectionType);
		}
	}

	public SPGroup this[int index]
	{
		get
		{
			if (!m_bGroupsDataInitialized)
			{
				InitGroups();
			}
			if (index >= 0 && index < m_dwCount && m_dwCount != 0)
			{
				return new SPGroup(m_web, m_SecurableObject, m_user, null, m_arrGroupsData, (uint)index, 0, m_groupCollectionType);
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	public string Xml
	{
		get
		{
			using SPChunkedStringBuffer sPChunkedStringBuffer = new SPChunkedStringBuffer();
			using (SPXmlTextWriter sPXmlTextWriter = new SPXmlTextWriter(sPChunkedStringBuffer))
			{
				GetXml(sPXmlTextWriter);
				sPXmlTextWriter.Flush();
			}
			return sPChunkedStringBuffer.ToString();
		}
	}

	internal SPUser User => m_user;

	internal object[,] GroupsData => m_arrGroupsData;

	internal bool GroupsDataInitialized => m_bGroupsDataInitialized;

	internal SPGroupCollectionType GroupRoleCollectionType => m_groupCollectionType;

	internal SPGroupCollection(SPWeb web, SPUser user, SPSecurableObject scope, SPRoleDefinition role, bool ownedGroups, SPGroupCollectionType groupCollectionType)
	{
		if (web == null)
		{
			throw new ArgumentException();
		}
		m_web = web;
		m_user = user;
		m_SecurableObject = scope;
		m_role = role;
		m_OwnedGroups = ownedGroups;
		m_groupCollectionType = groupCollectionType;
	}

	internal SPGroupCollection(SPWeb web, string[] strNames)
	{
		if (web == null)
		{
			throw new ArgumentException();
		}
		m_web = web;
		m_readonly = true;
		m_groupCollectionType = SPGroupCollectionType.GRCT_Collection;
		InitGroups(fCustomUsers: true, strNames, null);
	}

	internal SPGroupCollection(SPWeb web, int[] groupIds)
	{
		if (web == null)
		{
			throw new ArgumentException();
		}
		m_web = web;
		m_readonly = true;
		m_groupCollectionType = SPGroupCollectionType.GRCT_Collection;
		InitGroups(fCustomUsers: true, null, groupIds);
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		if (!m_bGroupsDataInitialized)
		{
			InitGroups();
		}
	}

	internal void GetXml(XmlTextWriter w)
	{
		Undirty();
		w.WriteStartElement("Groups");
		for (int i = 0; i < m_dwCount; i++)
		{
			this[i].GetXml(w);
		}
		w.WriteEndElement();
	}

	internal SPGroup GetByNameNoThrow(string name)
	{
		if (!m_bGroupsDataInitialized && m_groupCollectionType != SPGroupCollectionType.GRCT_SiteWeb)
		{
			InitGroups();
		}
		if (m_bGroupsDataInitialized)
		{
			if (FindGroupNoThrow(GroupFields.Name, name, out var pos))
			{
				return new SPGroup(m_web, m_SecurableObject, m_user, name, m_arrGroupsData, pos, 0, m_groupCollectionType);
			}
			return null;
		}
		SPGroup result = null;
		try
		{
			result = new SPGroup(m_web, m_SecurableObject, m_user, name, null, 0u, 0, m_groupCollectionType);
		}
		catch (SPException)
		{
		}
		return result;
	}

	internal SPGroup GetByIDNoThrow(int id)
	{
		if (!m_bGroupsDataInitialized && m_groupCollectionType != SPGroupCollectionType.GRCT_SiteWeb)
		{
			InitGroups();
		}
		if (m_bGroupsDataInitialized)
		{
			if (!FindGroupNoThrow(GroupFields.ID, id, out var pos))
			{
				return null;
			}
			return new SPGroup(m_web, m_SecurableObject, m_user, null, m_arrGroupsData, pos, 0, m_groupCollectionType);
		}
		SPGroup result = null;
		try
		{
			result = new SPGroup(m_web, m_SecurableObject, m_user, null, null, 0u, id, m_groupCollectionType);
		}
		catch (SPException)
		{
		}
		return result;
	}

	[ClientCallableMethod(Name = "GetByName", CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
	public SPGroup GetByName(string name)
	{
		SPGroup byNameNoThrow = GetByNameNoThrow(name);
		if (byNameNoThrow == null)
		{
			throw new SPException(SPResource.GetString("CannotFindGroup"));
		}
		return byNameNoThrow;
	}

	[ClientCallableMethod(Name = "GetById", CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
	public SPGroup GetByID(int id)
	{
		SPGroup byIDNoThrow = GetByIDNoThrow(id);
		if (byIDNoThrow == null)
		{
			throw new SPException(SPResource.GetString("CannotFindGroup"));
		}
		return byIDNoThrow;
	}

	[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
	internal SPGroup Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPGroupCreationInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		string title = parameters.Title;
		string description = parameters.Description;
		SPMember currentUser = m_web.CurrentUser;
		int id = AddInternal(title, currentUser, null, description);
		return GetByID(id);
	}

	[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal SPGroup Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPGroupEntityData parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		if (string.IsNullOrEmpty(parameters.Title) && string.IsNullOrEmpty(parameters.LoginName))
		{
			ULS.SendTraceTag(2216093u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "Both Title and LoginName are null.");
			throw SPUtility.GetStandardArgumentException("parameters");
		}
		if (!string.IsNullOrEmpty(parameters.Title) && !string.IsNullOrEmpty(parameters.LoginName) && parameters.Title != parameters.LoginName)
		{
			ULS.SendTraceTag(2216094u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "The LoginName and Title are not same. LoginName={0}, Title={1}", parameters.LoginName, parameters.Title);
			throw SPUtility.GetStandardArgumentException("parameters");
		}
		string text = parameters.LoginName;
		if (string.IsNullOrEmpty(text))
		{
			text = parameters.Title;
		}
		SPMember currentUser = m_web.CurrentUser;
		int id = AddInternal(text, currentUser, null, parameters.Description);
		SPGroup byID = GetByID(id);
		if (byID != null && RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(byID);
			byID.Update();
		}
		return byID;
	}

	public void Add(string name, SPMember owner, SPUser defaultUser, string description)
	{
		AddInternal(name, owner, defaultUser, description);
	}

	internal int AddInternal(string name, SPMember owner, SPUser defaultUser, string description, bool hidden = false)
	{
		if (m_readonly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		SPGlobal.FilterBlankSize(name, 255, "name");
		SPGlobal.FilterSize(description, 512, "description");
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		if (m_groupCollectionType == SPGroupCollectionType.GRCT_SiteWeb)
		{
			if (owner is SPRole)
			{
				throw new SPException(SPResource.GetString("GroupNoRoleOwner"));
			}
			SPUser sPUser = owner as SPUser;
			if (sPUser != null && sPUser.IsDomainGroup)
			{
				throw new SPException(SPResource.GetString("GroupNoDomainGroupOwner"));
			}
			if (defaultUser != null && defaultUser.IsDomainGroup)
			{
				throw new SPException(SPResource.GetString("GroupCannotAddDomainGroup"));
			}
			int lUserId = defaultUser?.ID ?? (-1);
			int result;
			try
			{
				result = m_web.Request.AddGroup(m_web.Url, name, description, owner.ID, sPUser != null, 0uL, lUserId, bUseExisting: false, bSelfOwner: false, hidden);
			}
			finally
			{
				ClearAllVars();
			}
			if (SPAuditLog.Enabled)
			{
				SharePointAuditRecord sharePointAuditRecord = new SharePointAuditRecord();
				sharePointAuditRecord.Operation = SharePointAuditOperation.GroupAdded.ToString();
				sharePointAuditRecord.ItemType = ItemType.Site.ToString();
				SPSite site = m_web.Site;
				sharePointAuditRecord.ObjectId = site.Url.ToString();
				sharePointAuditRecord.Site = site.SiteId;
				List<ModifiedProperty> list = new List<ModifiedProperty>();
				list.Add(new ModifiedProperty
				{
					Name = "Name",
					NewValue = name
				});
				sharePointAuditRecord.ModifiedProperties = list;
				Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
				if (!SPKillSwitch.IsActivated(AuditAddingWebTemplateIdKillSwitch, "2017/09/12", "AuditAddingWebTemplateIdKillSwitch"))
				{
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(key: false, m_web.WebTemplateId.ToString()));
				}
				if (site != null)
				{
					dictionary.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(key: false, site.ContentDatabaseId.ToString()));
				}
				SPAuditLog.WriteAudit(sharePointAuditRecord, dictionary);
			}
			ClearAllVars();
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			dictionary2.Add("Owner", owner.ToString());
			dictionary2.Add("Description", description);
			Dictionary<string, string> dictionary3 = dictionary2;
			if (base.Web != null)
			{
				dictionary3["WebUrl"] = base.Web.Url;
			}
			if (defaultUser != null)
			{
				dictionary3["DefaultUser"] = defaultUser.ToString();
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.Group.Add", name, dictionary3);
			return result;
		}
		throw new SPException(SPResource.GetString("CannotAddGroupToGroupInRole"));
	}

	internal void EnsureHiddenGroup(string name, string description)
	{
		int num = 1;
		for (int i = 0; i < num; i++)
		{
			try
			{
				SPGroup byNameNoThrow = GetByNameNoThrow(name);
				if (byNameNoThrow == null)
				{
					SPUser systemAccount = base.Web.Site.SystemAccount;
					AddInternal(name, systemAccount, null, description, hidden: true);
				}
				break;
			}
			catch (COMException)
			{
				if (i < num)
				{
					ULS.SendTraceTag(20714821u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "EnsureHiddenGroup : Ensure hidden group failed. Retrying.");
					ClearAllVars();
					base.Web.SiteGroups.Undirty();
					continue;
				}
				ULS.SendTraceTag(20714822u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "EnsureHiddenGroup : Ensure hidden group failed repeatedly, exiting.");
				throw;
			}
			catch (SPException ex2)
			{
				if (ex2.ErrorCode == -2146232060 || ex2.ErrorCode == -2130239158)
				{
					if (i < num)
					{
						ULS.SendTraceTag(19772181u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "EnsureHiddenGroup : Ensure hidden group failed. Retrying.");
						ClearAllVars();
						base.Web.SiteGroups.Undirty();
						continue;
					}
					ULS.SendTraceTag(19772182u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "EnsureHiddenGroup : Ensure hidden group failed repeatedly, exiting.");
					throw;
				}
				throw;
			}
		}
	}

	[ClientCallableMethod(Name = "RemoveByLoginName")]
	public void Remove([ClientCallableParameter(Name = "loginName")] string name)
	{
		if (m_readonly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		SPGlobal.FilterBlankSize(name, 255, "name");
		RemoveGroup(this[name]);
	}

	[ClientCallableMethod(Name = "RemoveById")]
	public void RemoveByID(int id)
	{
		if (m_readonly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		SPGroup byID = GetByID(id);
		RemoveGroup(byID);
	}

	public void Remove(int index)
	{
		if (m_readonly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		RemoveGroup(this[index]);
	}

	[ClientCallableExceptionConstraint(FixedId = "e", Condition = "Access denied on Inherited Permissions", ErrorType = typeof(InvalidOperationException))]
	[ClientCallableExceptionConstraint(FixedId = "f", Condition = "Access denied when updating Farm Administrators group", ErrorType = typeof(SecurityException))]
	[ClientCallableMethod(Name = "Remove", ClientLibraryTargets = ClientLibraryTargets.NonRESTful, RemoveParameterFromCollection = 0)]
	internal void Remove_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPGroup group)
	{
		RemoveGroup(group);
	}

	internal string GetStringNoThrow()
	{
		string result = string.Empty;
		if (Count <= 0)
		{
			return result;
		}
		try
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					SPGroup sPGroup = (SPGroup)enumerator.Current;
					if (sPGroup != null)
					{
						if (flag)
						{
							stringBuilder.Append(sPGroup.Name);
							flag = false;
						}
						else
						{
							stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ", {0}", new object[1] { sPGroup.Name });
						}
					}
				}
			}
			finally
			{
				IDisposable disposable = enumerator as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
			result = stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(18374802u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SPGroupCollection.GetStringNoThrow: Exception encountered: '{0}'.", ex.ToString());
		}
		return result;
	}

	private void RemoveGroup(SPGroup groupRemove)
	{
		if (groupRemove != null && groupRemove.Name == SPConstants.FarmAdministratorsGroupId)
		{
			throw new ArgumentException(SPResource.GetString("CannotDeleteSharePointAdministratorsSiteGroup"));
		}
		if (groupRemove != null)
		{
			if (m_groupCollectionType == SPGroupCollectionType.GRCT_SiteWeb)
			{
				SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded();
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (groupRemove.Owner != null)
			{
				dictionary["Owner"] = groupRemove.Owner.ToString();
			}
			if (groupRemove.ParentWeb != null)
			{
				dictionary["WebUrl"] = groupRemove.ParentWeb.Url;
			}
			SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.Group.Remove", groupRemove.Name, dictionary);
		}
		Exception ex = null;
		try
		{
			if (!string.IsNullOrEmpty(groupRemove.DistributionGroupAlias))
			{
				groupRemove.DeleteDistributionGroup();
			}
		}
		catch (Exception ex2)
		{
			ex = ex2;
		}
		int iD = groupRemove.ID;
		switch (m_groupCollectionType)
		{
		case SPGroupCollectionType.GRCT_SiteWeb:
			m_web.Request.RemoveGroup(m_web.Url, iD);
			SPDomainGroupCacheThrottle.ChargeQuota();
			if (SPAuditLog.Enabled)
			{
				SharePointAuditRecord sharePointAuditRecord = new SharePointAuditRecord();
				sharePointAuditRecord.Operation = SharePointAuditOperation.GroupRemoved.ToString();
				sharePointAuditRecord.ItemType = ItemType.Site.ToString();
				SPSite site = m_web.Site;
				sharePointAuditRecord.ObjectId = site.Url.ToString();
				sharePointAuditRecord.Site = site.SiteId;
				List<ModifiedProperty> list = new List<ModifiedProperty>();
				list.Add(new ModifiedProperty
				{
					Name = "Name",
					NewValue = groupRemove.Name
				});
				sharePointAuditRecord.ModifiedProperties = list;
				Dictionary<string, KeyValuePair<bool, string>> dictionary2 = new Dictionary<string, KeyValuePair<bool, string>>();
				dictionary2.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(key: false, m_web.WebTemplateId.ToString()));
				dictionary2.Add(SPAuditLog.FileOperationPropertyKeys[6], new KeyValuePair<bool, string>(key: false, site.ContentDatabaseId.ToString()));
				SPAuditLog.WriteAudit(sharePointAuditRecord);
			}
			break;
		case SPGroupCollectionType.GRCT_User:
			groupRemove.Users.RemoveByID(m_user.ID);
			break;
		case SPGroupCollectionType.GRCT_GroupRole:
		{
			int[] idsToRemove = new int[1] { groupRemove.ID };
			m_SecurableObject.RoleAssignments.RemoveMembers(idsToRemove, m_role.Id);
			break;
		}
		case SPGroupCollectionType.GRCT_AllGroupsInScope:
			m_SecurableObject.RoleAssignments.Remove(groupRemove);
			break;
		default:
			throw new InvalidOperationException();
		}
		ClearAllVars();
		if (ex != null)
		{
			throw ex;
		}
	}

	public SPGroupCollection GetCollection(string[] names)
	{
		if (names == null)
		{
			throw new ArgumentException();
		}
		if (m_groupCollectionType != SPGroupCollectionType.GRCT_SiteWeb)
		{
			throw new InvalidOperationException();
		}
		for (int i = 0; i < names.GetUpperBound(0) + 1; i++)
		{
			SPGlobal.FilterBlankSize(names[i], 255, "names");
		}
		return new SPGroupCollection(m_web, names);
	}

	public SPGroupCollection GetCollection(int[] groupIds)
	{
		if (m_groupCollectionType != SPGroupCollectionType.GRCT_SiteWeb)
		{
			throw new InvalidOperationException();
		}
		return new SPGroupCollection(m_web, groupIds);
	}

	private void InitGroups()
	{
		InitGroups(fCustomUsers: false, null, null);
	}

	private void InitGroups(bool fCustomUsers, string[] strNames, int[] groupIds)
	{
		uint pdwColCount = 0u;
		uint pdwRowCount = 0u;
		object pvarDataSet = null;
		SPRequest sPRequest = null;
		string url = m_web.Url;
		sPRequest = m_web.Request;
		switch (m_groupCollectionType)
		{
		case SPGroupCollectionType.GRCT_SiteWeb:
			sPRequest.GetGroupsDataAsSafeArray(url, 0u, "", 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
			break;
		case SPGroupCollectionType.GRCT_User:
			if (m_OwnedGroups)
			{
				sPRequest.GetGroupsDataAsSafeArray(url, 2u, m_user.ID.ToString(CultureInfo.InvariantCulture), 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
			}
			else
			{
				sPRequest.GetGroupsDataAsSafeArray(url, 1u, m_user.ID.ToString(CultureInfo.InvariantCulture), 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
			}
			break;
		case SPGroupCollectionType.GRCT_GroupRole:
			sPRequest.GetGroupsDataAsSafeArray(url, 5u, m_SecurableObject.RoleAssignments.Id.ToString(), (uint)m_role.Id, out pdwColCount, out pdwRowCount, out pvarDataSet);
			break;
		case SPGroupCollectionType.GRCT_AllGroupsInScope:
			sPRequest.GetGroupsDataAsSafeArray(url, 6u, m_SecurableObject.RoleAssignments.Id.ToString(), 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
			break;
		case SPGroupCollectionType.GRCT_Collection:
			if (fCustomUsers)
			{
				if (strNames != null)
				{
					object pvarArrayNames = strNames;
					sPRequest.QueryGroups(url, ref pvarArrayNames, out pdwColCount, out pdwRowCount, out pvarDataSet);
				}
				else if (groupIds.Length == 0)
				{
					pdwColCount = 32u;
					pdwRowCount = 0u;
					pvarDataSet = new object[pdwColCount, pdwRowCount];
				}
				else
				{
					object pvarGroupIds = groupIds;
					sPRequest.QueryGroupsByIds(url, ref pvarGroupIds, out pdwColCount, out pdwRowCount, out pvarDataSet);
				}
				break;
			}
			throw new ArgumentException();
		default:
			throw new ArgumentException();
		}
		m_arrGroupsData = (object[,])pvarDataSet;
		m_dwCount = pdwRowCount;
		m_bGroupsDataInitialized = true;
	}

	internal override void ClearAllVars()
	{
		base.ClearAllVars();
		m_dwCount = 0u;
		m_arrGroupsData = null;
		m_bGroupsDataInitialized = false;
	}

	private bool FindGroupNoThrow(GroupFields field, string strSearchText, out uint pos)
	{
		for (pos = 0u; pos < m_dwCount; pos++)
		{
			CultureInfo culture = ((m_web != null) ? m_web.Locale : CultureInfo.InvariantCulture);
			if (string.Compare((string)m_arrGroupsData[(uint)field, pos], strSearchText, ignoreCase: true, culture) == 0)
			{
				return true;
			}
		}
		return false;
	}

	private uint FindGroup(GroupFields field, string strSearchText)
	{
		if (FindGroupNoThrow(field, strSearchText, out var pos))
		{
			return pos;
		}
		SPException ex = new SPException(SPResource.GetString("CannotFindGroup"));
		ULS.SendTraceTag(947284325u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The following error was thrown while looking up the group, {0}: {1}", strSearchText, ex.ToString());
		throw ex;
	}

	private bool FindGroupNoThrow(GroupFields field, int iSearchValue, out uint pos)
	{
		pos = m_dwCount;
		for (uint num = 0u; num < m_dwCount; num++)
		{
			if ((int)m_arrGroupsData[(uint)field, num] == iSearchValue)
			{
				pos = num;
				return true;
			}
		}
		return false;
	}

	private uint FindGroup(GroupFields field, int iSearchValue)
	{
		if (!FindGroupNoThrow(field, iSearchValue, out var pos))
		{
			SPException ex = new SPException(SPResource.GetString("CannotFindGroup"));
			ULS.SendTraceTag(947284326u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The following error was thrown while looking up the group at index, {0}: {1}", iSearchValue.ToString(NumberFormatInfo.InvariantInfo), ex.ToString());
			throw ex;
		}
		return pos;
	}

	private uint FindGroup(GroupFields field, byte iSearchValue)
	{
		for (uint num = 0u; num < m_dwCount; num++)
		{
			if ((byte)m_arrGroupsData[(uint)field, num] == iSearchValue)
			{
				return num;
			}
		}
		SPException ex = new SPException(SPResource.GetString("CannotFindGroup"));
		ULS.SendTraceTag(947284327u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "The following error was thrown while looking up a group: {0}", ex.ToString());
		throw ex;
	}
}
