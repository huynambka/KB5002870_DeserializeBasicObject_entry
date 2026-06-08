using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AccessControl;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "UserCollection", ServerTypeId = "{e090781e-8899-4672-9b3d-a78f49fad19d}", CollectionChildItemType = typeof(SPUser), CollectionIndexerMethodClientName = "GetByLoginName", CollectionCreateEntityMethodClientName = "Create", SampleUrl = "{apiroot}/web/sitegroups({groupid})/users")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPUserCollection : SPMemberCollection
{
	internal enum UserFields
	{
		ID,
		Sid,
		Name,
		LoginName,
		Email,
		Notes,
		IsSiteAdmin,
		IsDomainGroup,
		Flags,
		ExternalTokenLastUpdated,
		ExtToken,
		STSToken,
		DynamicClaims,
		DynamicClaimsLastUpdated,
		ClaimMapVersionAtLastUpdate,
		Max
	}

	private enum AdminGroupForEvent
	{
		FarmAdminAddedEvent,
		DelegatedAdminAddedEvent
	}

	private SPGroup m_group;

	private uint m_dwCount;

	private object[,] m_arrUsersData;

	private bool m_bUsersDataInitialized;

	private bool m_readonly;

	private SPUserCollectionType m_userCollectionType;

	private SPUserCollectionFlags m_ucf;

	private Dictionary<string, int> m_LoginToToIdMap;

	internal override bool IsDirty => !m_bUsersDataInitialized;

	internal SPUserCollectionType UserCollectionType => m_userCollectionType;

	internal SPGroup WithinGroup => m_group;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!m_bUsersDataInitialized)
			{
				InitUsers();
			}
			return (int)m_dwCount;
		}
	}

	public SPUser this[[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 251)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string loginName]
	{
		[ClientCallableMethod(Name = "GetByLoginName", OperationType = OperationType.Read, ReturnObjectIdentity = true, CacheReturnValue = true, CaseInsensitiveCache = true)]
		get
		{
			SPUser byLoginNoThrow = GetByLoginNoThrow(loginName);
			if (byLoginNoThrow == null)
			{
				throw new SPException(SPResource.GetString("CannotFindUser"));
			}
			return byLoginNoThrow;
		}
	}

	public SPUser this[int index]
	{
		get
		{
			if (!m_bUsersDataInitialized)
			{
				InitUsers();
			}
			if (index >= 0 && index < m_dwCount && m_dwCount != 0)
			{
				return new SPUser(m_web, m_SecurableObject, null, m_arrUsersData, (uint)index, 0, null, null, m_userCollectionType, m_ucf, isSiteAuditor: false);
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

	public string XmlEx
	{
		get
		{
			if (!m_bUsersDataInitialized)
			{
				InitUsers();
			}
			StringBuilder stringBuilder = new StringBuilder("<xml xmlns:s=\"uuid:BDC6E3F0-6DA3-11d1-A2A3-00AA00C14882\" xmlns:dt=\"uuid:C2F41010-65B3-11d1-A29F-00AA00C14882\" xmlns:rs=\"urn:schemas-microsoft-com:rowset\" xmlns:z=\"#RowsetSchema\" xmlns=\"\"><rs:data>");
			IEnumerator enumerator = GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					SPUser sPUser = (SPUser)enumerator.Current;
					stringBuilder.Append("<z:row ");
					stringBuilder.Append("ows_ID=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(sPUser.ID.ToString()));
					stringBuilder.Append("\" ");
					stringBuilder.Append("ows_Title=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(sPUser.Name));
					stringBuilder.Append("\" ");
					stringBuilder.Append("ows_Name=\"");
					stringBuilder.Append(sPUser.LoginName);
					stringBuilder.Append("\" ");
					stringBuilder.Append("ows_Email=\"");
					stringBuilder.Append(SPHttpUtility.HtmlEncode(sPUser.Email));
					stringBuilder.Append("\" ");
					stringBuilder.Append("/>");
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
			stringBuilder.Append("</rs:data></xml>");
			return stringBuilder.ToString();
		}
	}

	public string SchemaXmlEx
	{
		get
		{
			string text = "<List ID=\"{900BA96F-F422-4B35-85BB-0140A015D6F4}\" Title=\"UserInfo\" Name=\"{900BA96F-F422-4B35-85BB-0140A015D6F4}\" Description=\"\"><Fields><Field ColName=\"tp_ID\" DisplayName=\"ID\" Type=\"Counter\" Name=\"ID\" PrimaryKey=\"TRUE\" ReadOnly=\"TRUE\" /><Field ColName=\"tp_Title\" DisplayName=\"Full Name\" Type=\"Text\" Name=\"Title\" Required=\"FALSE\" /><Field ColName=\"tp_Identifier\" DisplayName=\"Login Name\" Type=\"Text\" Name=\"Name\" Required=\"TRUE\" /><Field ColName=\"tp_Email\" DisplayName=\"E-mail Address\" Type=\"Text\" Name=\"Email\" Required=\"FALSE\" /></Fields>";
			object obj = text;
			return string.Concat(obj, "<RegionalSettings><Locale>", m_web.Language, "</Locale></RegionalSettings></List>");
		}
	}

	public string ViewSchemaXmlEx => "<View Name=\"userInfo\" DefaultView=\"TRUE\" Type=\"HTML\" DisplayName=\"All Items\" Url=\"\" BaseViewID=\"1\"><Query></Query><ViewFields><FieldRef Name=\"ID\" /><FieldRef Name=\"Title\" /><FieldRef Name=\"Identifier\" /><FieldRef Name=\"Email\" /></ViewFields></View>";

	internal SPUserCollection(SPWeb web, SPGroup group, SPSecurableObject scope, SPRoleDefinition role, SPUserCollectionType userCollectionType)
	{
		if (web == null)
		{
			throw new ArgumentException();
		}
		m_web = web;
		m_group = group;
		m_SecurableObject = scope;
		m_role = role;
		m_userCollectionType = userCollectionType;
		if ((m_userCollectionType == SPUserCollectionType.UCT_GroupUsers && m_group == null) || (m_userCollectionType == SPUserCollectionType.UCT_RoleUsers && m_role == null))
		{
			throw new ArgumentException();
		}
	}

	internal SPUserCollection(SPWeb web, string[] strIdenfifiers, SPUserCollectionFlags ucf)
	{
		if (web == null)
		{
			throw new ArgumentException();
		}
		m_web = web;
		m_readonly = true;
		m_userCollectionType = SPUserCollectionType.UCT_Collection;
		m_ucf = ucf;
		InitUsersCore(fCustomUsers: true, strIdenfifiers, ucf);
	}

	internal int TryGetIdByLogin(string loginName)
	{
		if (m_LoginToToIdMap == null)
		{
			m_LoginToToIdMap = new Dictionary<string, int>();
			{
				IEnumerator enumerator = GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						SPUser sPUser = (SPUser)enumerator.Current;
						m_LoginToToIdMap.Add(sPUser.LoginName.ToLowerInvariant(), sPUser.ID);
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
			}
		}
		loginName = loginName.ToLowerInvariant();
		if (m_LoginToToIdMap.TryGetValue(loginName, out var value))
		{
			return value;
		}
		return -1;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		if (!m_bUsersDataInitialized)
		{
			InitUsers();
		}
	}

	internal void GetXml(XmlTextWriter w)
	{
		GetXml(w, writeUserKey: false);
	}

	internal void GetXml(XmlTextWriter w, bool writeUserKey)
	{
		Undirty();
		w.WriteStartElement("Users");
		for (int i = 0; i < m_dwCount; i++)
		{
			this[i].GetXml(w, writeUserKey);
		}
		w.WriteEndElement();
	}

	public SPUser GetByLoginNoThrow(string loginName)
	{
		return GetByLoginNoThrow(loginName, SPUserCollectionFlags.UCF_Nil);
	}

	internal SPUser GetByLoginNoThrow(string loginName, SPUserCollectionFlags ucf)
	{
		ULS.SendTraceTag(1881366u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Entering: GetByLoginNoThrow({0})", loginName);
		SPGlobal.FilterBlankSize(loginName, 251, "loginName");
		InitUsersIfNeeded();
		if (m_bUsersDataInitialized)
		{
			ULS.SendTraceTag(1881367u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "GetByLoginNoThrow(): m_bUsersDataInitialized=true");
			if (!FindUserNoThrow(UserFields.LoginName, loginName, out var pos))
			{
				return null;
			}
			SPUser sPUser = null;
			sPUser = new SPUser(m_web, m_SecurableObject, loginName, m_arrUsersData, pos, 0, null, null, m_userCollectionType, m_ucf, isSiteAuditor: false);
			ULS.SendTraceTag(1881368u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Exiting: GetByLoginNoThrow({0})", loginName);
			return sPUser;
		}
		SPUser result = null;
		try
		{
			result = new SPUser(m_web, m_SecurableObject, loginName, null, 0u, 0, null, null, m_userCollectionType, ucf, isSiteAuditor: false);
		}
		catch (SPException)
		{
		}
		ULS.SendTraceTag(1881369u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Exiting: GetByLoginNoThrow({0})", loginName);
		return result;
	}

	internal SPUser GetByIDNoThrow(int id)
	{
		InitUsersIfNeeded();
		if (m_bUsersDataInitialized)
		{
			if (!FindUserNoThrow(UserFields.ID, id, out var pos))
			{
				return null;
			}
			return new SPUser(m_web, m_SecurableObject, null, m_arrUsersData, pos, 0, null, null, m_userCollectionType, m_ucf, isSiteAuditor: false);
		}
		SPUser result = null;
		try
		{
			result = new SPUser(m_web, m_SecurableObject, null, null, 0u, id, null, null, m_userCollectionType, m_ucf, isSiteAuditor: false);
		}
		catch (SPException)
		{
		}
		return result;
	}

	[ClientCallableMethod(Name = "GetById", OperationType = OperationType.Read)]
	public SPUser GetByID(int id)
	{
		SPUser byIDNoThrow = GetByIDNoThrow(id);
		if (byIDNoThrow == null)
		{
			throw new SPException(SPResource.GetString("CannotFindUser"));
		}
		SetParentCollection(byIDNoThrow);
		return byIDNoThrow;
	}

	[ClientCallableMethod(Name = "GetByEmail", ReturnObjectIdentity = true, OperationType = OperationType.Read, CacheReturnValue = true)]
	public SPUser GetByEmail([ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string emailAddress)
	{
		return GetByEmailCore(emailAddress, bNoThrow: false);
	}

	internal SPUser GetByEmailCore(string emailAddress, bool bNoThrow)
	{
		SPUser sPUser = null;
		SPGlobal.FilterBlankSize(emailAddress, 255, "email");
		InitUsersIfNeeded();
		if (m_bUsersDataInitialized)
		{
			if (!FindUserNoThrow(UserFields.Email, emailAddress, out var pos))
			{
				if (bNoThrow)
				{
					return null;
				}
				throw new SPException(SPResource.GetString("CannotFindUser"));
			}
			sPUser = new SPUser(m_web, m_SecurableObject, null, m_arrUsersData, pos, 0, null, null, m_userCollectionType, m_ucf, isSiteAuditor: false);
		}
		else
		{
			sPUser = new SPUser(m_web, m_SecurableObject, null, null, 0u, 0, null, emailAddress, m_userCollectionType, m_ucf, isSiteAuditor: false);
		}
		SetParentCollection(sPUser);
		return sPUser;
	}

	private void SetParentCollection(SPUser user)
	{
		if (user != null)
		{
			user.ParentCollection = this;
		}
	}

	internal SPUser GetBySID(byte[] byteSid)
	{
		if (byteSid != null && byteSid.Length > 0)
		{
			return GetBySID(SPGlobal.ConvertSidToStringSid(byteSid));
		}
		throw new ArgumentException();
	}

	internal SPUser GetBySID(string strSid)
	{
		if (!m_bUsersDataInitialized)
		{
			InitUsers();
		}
		uint index = FindUserSID(strSid);
		return new SPUser(m_web, m_SecurableObject, null, m_arrUsersData, index, 0, null, null, m_userCollectionType, m_ucf, isSiteAuditor: false);
	}

	internal SPUser GetFirstUserByTitle(string title)
	{
		if (!m_bUsersDataInitialized)
		{
			InitUsers();
		}
		if (!FindUserNoThrow(UserFields.Name, title, out var pos))
		{
			return null;
		}
		SPUser sPUser = null;
		sPUser = new SPUser(m_web, m_SecurableObject, null, m_arrUsersData, pos, 0, null, null, m_userCollectionType, m_ucf, isSiteAuditor: false);
		ULS.SendTraceTag(9197076u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "Exiting: GetFirstUserByTitle({0})", title);
		return sPUser;
	}

	[ClientCallableMethod(Name = "RemoveByLoginName")]
	public void Remove(string loginName)
	{
		string[] removeUsersLoginNames = new string[1] { loginName };
		SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(loginName);
		RemoveCollection(removeUsersLoginNames);
		SPDomainGroupCacheThrottle.ChargeQuota(loginName);
	}

	[ClientCallableMethod(Name = "RemoveById")]
	public void RemoveByID(int id)
	{
		if (SPDomainGroupCacheThrottle.KillSwitchEnabled())
		{
			if (GetByIDNoThrow(id) == null)
			{
				throw new ArgumentException(SPResource.GetString("UserNotFound", id), new ResourceNotFoundException());
			}
			RemoveCollection(null, new int[1] { id });
			return;
		}
		SPUser byIDNoThrow = GetByIDNoThrow(id);
		if (byIDNoThrow == null)
		{
			throw new ArgumentException(SPResource.GetString("UserNotFound", id), new ResourceNotFoundException());
		}
		int[] removeUsersIds = new int[1] { id };
		SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(byIDNoThrow);
		RemoveCollection(null, removeUsersIds);
		SPDomainGroupCacheThrottle.ChargeQuota(byIDNoThrow);
	}

	[ClientCallableMethod(RemoveParameterFromCollection = 0, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	internal void Remove([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPUser user)
	{
		if (user == null)
		{
			throw new ArgumentNullException("user");
		}
		SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(user);
		RemoveByID(user.ID);
		SPDomainGroupCacheThrottle.ChargeQuota(user);
	}

	public void Remove(int index)
	{
		if (m_readonly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		if (!m_bUsersDataInitialized)
		{
			InitUsers();
		}
		if (index >= 0 && index < m_dwCount && m_dwCount != 0)
		{
			RemoveCollection(null, new int[1] { (int)m_arrUsersData[0u, (uint)index] });
			return;
		}
		throw new ArgumentOutOfRangeException();
	}

	public SPUserCollection GetCollection(string[] loginNames)
	{
		return GetCollectionCore(loginNames, SPUserCollectionFlags.UCF_Nil);
	}

	internal SPUserCollection GetCollectionCore(string[] loginNames, SPUserCollectionFlags ucf)
	{
		if (loginNames == null)
		{
			throw new ArgumentException();
		}
		for (int i = 0; i < loginNames.GetUpperBound(0) + 1; i++)
		{
			SPGlobal.FilterBlankSize(loginNames[i], 251, "loginName");
		}
		return new SPUserCollection(m_web, loginNames, ucf);
	}

	private void UpdateMembers(object objUpdateInfo, object objAddIds, object objRemoveLogins, object objRemoveIds, bool fSendEmail)
	{
		if (m_readonly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		if (m_SecurableObject != null && !m_SecurableObject.HasUniqueRoleAssignments)
		{
			throw new SPException(SPResource.GetString("InheritedWeb"));
		}
		int lGroupID = -1;
		int lGroupOwnerId = -1;
		if (m_userCollectionType == SPUserCollectionType.UCT_GroupUsers)
		{
			lGroupID = m_group.ID;
			lGroupOwnerId = m_group.CurrentGroupOwnerId;
		}
		else if (m_userCollectionType == SPUserCollectionType.UCT_RoleUsers)
		{
			lGroupID = m_role.Id;
		}
		Guid pguidScopeId = ((m_SecurableObject == null) ? Guid.Empty : m_SecurableObject.RoleAssignments.Id);
		SPObjectType dwObjectType = ((m_SecurableObject != null) ? m_SecurableObject.SecurableObjectImpl.ObjectType : SPObjectType.Web);
		string bstrObjId = ((m_SecurableObject == null) ? string.Empty : m_SecurableObject.SecurableObjectImpl.ObjectId);
		try
		{
			m_web.Request.UpdateMembers(m_web.Url, (uint)dwObjectType, bstrObjId, ref pguidScopeId, lGroupID, lGroupOwnerId, ref objUpdateInfo, ref objAddIds, ref objRemoveLogins, ref objRemoveIds, bRemoveFromCurrentScopeOnly: false, fSendEmail);
		}
		finally
		{
			ClearAllVars();
		}
		if (m_group != null && !string.IsNullOrEmpty(m_group.DistributionGroupAlias))
		{
			m_group.ResynchronizeDistributionGroup();
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "The collection is read-only")]
	[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(SecurityException), Condition = "The collection is the farm administrators group and the specified user is not a machine administrator")]
	[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
	internal SPUser Add([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPUserCreationInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(parameters.LoginName);
		Add(parameters.LoginName, parameters.Email, parameters.Title, null);
		SPDomainGroupCacheThrottle.ChargeQuota(parameters.LoginName);
		return GetByLoginNoThrow(parameters.LoginName);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "The collection is read-only")]
	[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(SecurityException), Condition = "The collection is the farm administrators group and the specified user is not a machine administrator")]
	[ClientCallableMethod(Name = "AddUser", ReturnObjectIdentity = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, AddReturnValueToCollection = true)]
	internal SPUser AddUser_Client(SPUser user)
	{
		SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(user);
		SPUserInfo[] addUsersInfo = new SPUserInfo[0];
		AddCollection(addUsersInfo, new SPUser[1] { user });
		SPDomainGroupCacheThrottle.ChargeQuota(user);
		return user;
	}

	[ClientCallableExceptionConstraint(FixedId = "Microsoft.SharePoint.SPException$-2130575276", ErrorType = typeof(SPException), Condition = "The user does not exist or is not unique.", ErrorCode = -2130575276)]
	[ClientCallableExceptionConstraint(FixedId = "a", ErrorType = typeof(SPException), Condition = "The collection is read-only")]
	[ClientCallableExceptionConstraint(FixedId = "b", ErrorType = typeof(SecurityException), Condition = "The collection is the farm administrators group and the specified user is not a machine administrator")]
	[ClientCallableMethod(Name = "Create", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal SPUser CreateUser_Client(SPUserEntityData userEntityData)
	{
		if (userEntityData == null)
		{
			throw new ArgumentNullException("userEntityData");
		}
		SPDomainGroupCacheThrottle.ThrowIfThrottleQuotaExceeded(userEntityData.LoginName);
		Add(userEntityData.LoginName, userEntityData.Email, userEntityData.Name, null);
		SPDomainGroupCacheThrottle.ChargeQuota(userEntityData.LoginName);
		SPUser byLoginNoThrow = GetByLoginNoThrow(userEntityData.LoginName);
		if (RESTfulCreateOperationContext.Current != null)
		{
			bool flag = m_userCollectionType == SPUserCollectionType.UCT_GroupUsers;
			using (flag ? new SPSecurity.SuppressAccessDeniedRedirectInScope() : null)
			{
				try
				{
					RESTfulCreateOperationContext.Current.Update(byLoginNoThrow);
					byLoginNoThrow.Update();
				}
				catch (UnauthorizedAccessException)
				{
					if (!flag)
					{
						throw;
					}
				}
			}
		}
		return byLoginNoThrow;
	}

	internal void AddUser(SPUser user)
	{
		SPUserInfo[] addUsersInfo = new SPUserInfo[0];
		AddCollection(addUsersInfo, new SPUser[1] { user });
	}

	public void Add(string loginName, string email, string name, string notes)
	{
		SPUserInfo[] array = new SPUserInfo[1];
		array[0].LoginName = loginName;
		array[0].Name = name;
		array[0].Email = email;
		array[0].Notes = notes;
		AddCollection(array);
	}

	internal void Add(string loginName, string email, string name, string notes, string otherMail)
	{
		SPUserInfo[] array = new SPUserInfo[1];
		array[0].LoginName = loginName;
		array[0].Name = name;
		array[0].Email = email;
		array[0].Notes = notes;
		array[0].OtherMails = otherMail;
		AddCollection(array);
	}

	internal void EnsureShareByLinkGuestUser(string loginName, string displayName, byte[] sidBytes = null)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected I4, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected I4, but got Unknown
		SPUser byLoginNoThrow = GetByLoginNoThrow(loginName);
		if (byLoginNoThrow != null)
		{
			ULS.SendTraceTag(23618200u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "EnsureShareByLinkGuestUser: User already exists");
			return;
		}
		if (sidBytes == null)
		{
			sidBytes = GenerateNewSid();
		}
		USERINFOFLAGS val = (USERINFOFLAGS)144;
		int plUserId = -1;
		try
		{
			m_web.Request.EnsureUserExists(m_web.Url, loginName, "", displayName, "", "", (int)val, bIsRole: false, bSendEmail: false, bForceAdd: false, ref sidBytes, bImportDeleted: false, out plUserId);
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode != -2146232060 && ex.ErrorCode != -2147024816)
			{
				ULS.SendExceptionTag(23618201u, ULSCat.msoulscat_WSS_DocumentSharing, ex, "EnsureShareByLinkGuestUser: Catastrophic failure, no rety possible : '{0}'", loginName);
				throw;
			}
			ULS.SendTraceTag(20013508u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "EnsureShareByLinkGuestUser: Begin Retry: '{0}'", loginName);
			try
			{
				ClearAllVars();
				Undirty();
				byLoginNoThrow = GetByLoginNoThrow(loginName);
				if (byLoginNoThrow != null)
				{
					ULS.SendTraceTag(20013509u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "EnsureShareByLinkGuestUser: Retry successfully found user after re-init");
					return;
				}
				m_web.Request.EnsureUserExists(m_web.Url, loginName, "", displayName, "", "", (int)val, bIsRole: false, bSendEmail: false, bForceAdd: false, ref sidBytes, bImportDeleted: false, out plUserId);
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(20013510u, ULSCat.msoulscat_WSS_DocumentSharing, ex2, "EnsureShareByLinkGuestUser: Retry catastrophic failure: '{0}'", loginName);
				throw;
			}
		}
		ClearAllVars();
	}

	internal void RemoveShareByLinkGuestUser(string loginName)
	{
		RemoveCollection(new string[1] { loginName }, null, bShareByLinkRemoveRequest: true);
	}

	private byte[] GenerateNewSid()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("S-1-9");
		byte[] array = Guid.NewGuid().ToByteArray();
		for (int i = 0; i < array.Length; i += 4)
		{
			uint num = BitConverter.ToUInt32(array, i);
			stringBuilder.AppendFormat("-{0}", num);
		}
		SecurityIdentifier securityIdentifier = new SecurityIdentifier(stringBuilder.ToString());
		ULS.SendTraceTag(1340255u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "GenerateNewSid: New Sid generated: {0}", securityIdentifier.Value);
		byte[] array2 = new byte[securityIdentifier.BinaryLength];
		securityIdentifier.GetBinaryForm(array2, 0);
		return array2;
	}

	private void GrantAdditionalAccess(bool fFarmAdmin, SPUserInfo[] addUsersInfo, IEnumerable<SPUser> addUsers)
	{
		bool flag = false;
		SPConfigurationDatabase configurationDatabase = base.Web.Site.WebApplication.ConfigurationDatabase;
		if (!configurationDatabase.Farm.CurrentUserIsAdministrator() && (fFarmAdmin || !m_group.ContainsCurrentUser))
		{
			throw new SecurityException();
		}
		List<string> list = new List<string>();
		for (int i = 0; i < addUsersInfo.Length; i++)
		{
			SPUserInfo sPUserInfo = addUsersInfo[i];
			list.Add(sPUserInfo.LoginName);
		}
		if (addUsers != null)
		{
			foreach (SPUser addUser in addUsers)
			{
				list.Add(addUser.LoginName);
			}
		}
		foreach (string item in list)
		{
			if (base.Web.Request.IsCurrentUserMachineAdmin() && !SPClaimEncodingManager.IsEncodedClaim(item))
			{
				SPServer.AddMemberToLocalAdministrationWorkerProcessGroup(item);
				flag = true;
			}
		}
		if (flag && configurationDatabase.Farm.TimerService != null && configurationDatabase.Farm.TimerService.Instances.Count > 1)
		{
			SPUpdateWorkerProcessGroup sPUpdateWorkerProcessGroup = new SPUpdateWorkerProcessGroup(configurationDatabase.Farm.TimerService, list.ToArray(), null);
			sPUpdateWorkerProcessGroup.Update();
		}
		if (fFarmAdmin)
		{
			SPFarm.ClearAdministratorsCache();
		}
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Struct)]
	public void AddCollection(SPUserInfo[] addUsersInfo)
	{
		AddCollection(addUsersInfo, null);
	}

	internal void AddCollection(SPUserInfo[] addUsersInfo, IEnumerable<SPUser> addUsers)
	{
		if (m_readonly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		string[,] array = FilterConvertSPUserInfoArray(addUsersInfo);
		object objUpdateInfo = array;
		bool fSendEmail = true;
		bool isAdministrationWebApplication = base.Web.Site.WebApplication.IsAdministrationWebApplication;
		bool flag = isAdministrationWebApplication && m_group != null && m_group.Name == SPConstants.FarmAdministratorsGroupId;
		bool flag2 = isAdministrationWebApplication && m_group != null && m_group.Name == SPCentralAdministrationAcl.DelegatedAdminsGroupName;
		if (flag && !SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			throw new SecurityException(SPResource.GetString("AccessDeniedWhenUpdatingFarmAdministratorsGroup"));
		}
		HttpContext current = HttpContext.Current;
		if (current != null && current.Items["ADSendEmail"] != null)
		{
			fSendEmail = current.Items["ADSendEmail"].ToString() == "y";
		}
		if (SPUserCollectionType.UCT_AllUsersInRoles == m_userCollectionType || SPUserCollectionType.UCT_Collection == m_userCollectionType)
		{
			throw new InvalidOperationException();
		}
		if (m_userCollectionType == SPUserCollectionType.UCT_RoleUsers && m_role.Type == SPRoleType.Guest)
		{
			throw new SPException(SPResource.GetString("CannotAddUserToGuests"));
		}
		if (flag)
		{
			ULS.SendTraceTag(926246516u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "{0}", "WSS_Administration group updated.  Granting group members additional access.");
			GrantAdditionalAccess(fFarmAdmin: true, addUsersInfo, addUsers);
			SendEventsForNewDelegatedAdmins(addUsersInfo, addUsers, AdminGroupForEvent.FarmAdminAddedEvent);
		}
		else if (flag2)
		{
			ULS.SendTraceTag(1970102888u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "{0}", "Delegated admin group updated.  Granting group members additional access.");
			GrantAdditionalAccess(fFarmAdmin: false, addUsersInfo, addUsers);
			SendEventsForNewDelegatedAdmins(addUsersInfo, addUsers, AdminGroupForEvent.DelegatedAdminAddedEvent);
		}
		int[] objAddIds = null;
		if (addUsers != null)
		{
			List<int> list = new List<int>();
			foreach (SPUser addUser in addUsers)
			{
				list.Add(addUser.ID);
			}
			objAddIds = list.ToArray();
		}
		if (addUsersInfo != null && addUsersInfo.Length != 0)
		{
			for (int i = 0; i < addUsersInfo.Length; i++)
			{
				SPUserInfo sPUserInfo = addUsersInfo[i];
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("WebUrl", base.Web.Url);
				dictionary.Add("Email", sPUserInfo.Email);
				dictionary.Add("UserCollectionType", Convert.ToString(m_userCollectionType));
				Dictionary<string, string> dictionary2 = dictionary;
				if (m_userCollectionType == SPUserCollectionType.UCT_GroupUsers && WithinGroup != null)
				{
					dictionary2.Add("Group", WithinGroup.Name);
				}
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Add", sPUserInfo.LoginName, dictionary2);
			}
		}
		if (addUsers != null)
		{
			foreach (SPUser addUser2 in addUsers)
			{
				Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
				dictionary3.Add("WebUrl", base.Web.Url);
				dictionary3.Add("Email", addUser2.Email);
				dictionary3.Add("UserCollectionType", Convert.ToString(m_userCollectionType));
				Dictionary<string, string> dictionary4 = dictionary3;
				if (m_userCollectionType == SPUserCollectionType.UCT_GroupUsers && WithinGroup != null)
				{
					dictionary4.Add("Group", WithinGroup.Name);
				}
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Add", addUser2.LoginName, dictionary4);
			}
		}
		UpdateMembers(objUpdateInfo, objAddIds, null, null, fSendEmail);
		HandleGroupMembersAddAudit(array, addUsers);
	}

	private void SendEventsForNewDelegatedAdmins(SPUserInfo[] addUsersInfo, IEnumerable<SPUser> addUsers, AdminGroupForEvent admingroup)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		if (addUsersInfo != null)
		{
			for (int i = 0; i < addUsersInfo.Length; i++)
			{
				SPUserInfo sPUserInfo = addUsersInfo[i];
				dictionary[sPUserInfo.LoginName] = 1;
			}
		}
		if (addUsers != null)
		{
			foreach (SPUser addUser in addUsers)
			{
				dictionary[addUser.LoginName] = 1;
			}
		}
		if (dictionary.Count == 0)
		{
			return;
		}
		string @string;
		using (WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent())
		{
			SecurityIdentifier user = windowsIdentity.User;
			@string = SPUserUtility.SidToAccountName(user);
		}
		string string2 = ((!(null == SPServer.Local)) ? SPServer.Local.DisplayName : Environment.MachineName);
		foreach (string key in dictionary.Keys)
		{
			SPUser byLoginNoThrow = GetByLoginNoThrow(key);
			if (byLoginNoThrow == null)
			{
				switch (admingroup)
				{
				case AdminGroupForEvent.FarmAdminAddedEvent:
					ULSEvent.eventWSSAddedFarmAdmin.Send(key, @string, string2);
					break;
				case AdminGroupForEvent.DelegatedAdminAddedEvent:
					ULSEvent.eventWSSAddedDelegatedAdmin.Send(key, @string, string2);
					break;
				}
			}
		}
	}

	public void RemoveCollection(string[] removeUsersLoginNames)
	{
		if (removeUsersLoginNames != null)
		{
			for (int i = 0; i < removeUsersLoginNames.GetUpperBound(0) + 1; i++)
			{
				SPGlobal.FilterBlankSize(removeUsersLoginNames[i], 251, "loginName");
			}
		}
		RemoveCollection(removeUsersLoginNames, null);
	}

	internal void RemoveCollection(int[] removeUsersIds)
	{
		RemoveCollection(null, removeUsersIds);
	}

	private void RemoveAdditionalAccess(bool fFarmAdmin, SPGroup keepTheseUsers, string[] removeUsersLoginNames, int[] removeUsersIds)
	{
		List<string> list = new List<string>();
		SPConfigurationDatabase configurationDatabase = base.Web.Site.WebApplication.ConfigurationDatabase;
		if (!configurationDatabase.Farm.CurrentUserIsAdministrator() && (fFarmAdmin || !m_group.ContainsCurrentUser))
		{
			throw new SecurityException();
		}
		string username = configurationDatabase.Farm.TimerService.ProcessIdentity.Username;
		if (removeUsersLoginNames != null)
		{
			foreach (string text in removeUsersLoginNames)
			{
				if ((!fFarmAdmin || !string.Equals(text, username, StringComparison.CurrentCultureIgnoreCase)) && (keepTheseUsers == null || keepTheseUsers.Users.GetByLoginNoThrow(text) == null))
				{
					list.Add(text);
					if (base.Web.Request.IsCurrentUserMachineAdmin())
					{
						SPServer.RemoveMemberFromLocalAdministrationWorkerProcessGroup(text);
					}
				}
			}
		}
		if (removeUsersIds != null)
		{
			foreach (int id in removeUsersIds)
			{
				SPUser byIDNoThrow = GetByIDNoThrow(id);
				if (byIDNoThrow != null && (!fFarmAdmin || !string.Equals(byIDNoThrow.LoginName, username, StringComparison.CurrentCultureIgnoreCase)) && (keepTheseUsers == null || keepTheseUsers.Users.GetByLoginNoThrow(byIDNoThrow.LoginName) == null))
				{
					list.Add(byIDNoThrow.LoginName);
					if (base.Web.Request.IsCurrentUserMachineAdmin())
					{
						SPServer.RemoveMemberFromLocalAdministrationWorkerProcessGroup(byIDNoThrow.LoginName);
					}
				}
			}
		}
		if (fFarmAdmin)
		{
			SPFarm.ClearAdministratorsCache();
		}
		if (list.Count > 0 && configurationDatabase.Farm.TimerService.Instances.Count > 1)
		{
			SPUpdateWorkerProcessGroup sPUpdateWorkerProcessGroup = new SPUpdateWorkerProcessGroup(configurationDatabase.Farm.TimerService, null, list.ToArray());
			sPUpdateWorkerProcessGroup.Update();
		}
	}

	private void RemoveCollection(string[] removeUsersLoginNames, int[] removeUsersIds, bool bShareByLinkRemoveRequest = false)
	{
		if (m_readonly)
		{
			throw new SPException(SPResource.GetString("CannotModifyCollection"));
		}
		if (m_userCollectionType == SPUserCollectionType.UCT_Collection)
		{
			throw new InvalidOperationException();
		}
		if (m_userCollectionType == SPUserCollectionType.UCT_SiteUsers && (m_web.CurrentUser == null || !m_web.CurrentUser.IsSiteAdmin) && !bShareByLinkRemoveRequest)
		{
			throw new UnauthorizedAccessException();
		}
		bool isAdministrationWebApplication = base.Web.Site.WebApplication.IsAdministrationWebApplication;
		bool flag = isAdministrationWebApplication && m_group != null && m_group.Name == SPConstants.FarmAdministratorsGroupId;
		bool flag2 = isAdministrationWebApplication && m_group != null && m_group.Name == SPCentralAdministrationAcl.DelegatedAdminsGroupName;
		if (flag && !SPAdministrationServiceUtilities.IsCurrentUserMachineAdmin())
		{
			throw new SecurityException(SPResource.GetString("AccessDeniedWhenUpdatingFarmAdministratorsGroup"));
		}
		if (flag)
		{
			int num = 0;
			if (removeUsersLoginNames != null)
			{
				num += removeUsersLoginNames.Length;
			}
			if (removeUsersIds != null)
			{
				num += removeUsersIds.Length;
			}
			if (num >= Count)
			{
				throw new ArgumentException(SPResource.GetString("CannotRemoveLastFarmAdmin"));
			}
			ULS.SendTraceTag(926246517u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "{0}", "WSS_Administration group updated.  Removing deleted group members additional access.");
			RemoveAdditionalAccess(fFarmAdmin: true, SPCentralAdministrationAcl.DelegatedAdmins, removeUsersLoginNames, removeUsersIds);
		}
		else if (flag2)
		{
			ULS.SendTraceTag(1970102889u, ULSCat.msoulscat_WSS_Security, ULSTraceLevel.Verbose, "{0}", "Delegated admin group updated.  Removing deleted group members additional access.");
			SPAdministrationWebApplication local = SPAdministrationWebApplication.Local;
			SPSiteCollection sites = local.Sites;
			SPWeb rootWeb = sites[""].RootWeb;
			SPGroupCollection siteGroups = rootWeb.SiteGroups;
			SPGroup keepTheseUsers = siteGroups[SPConstants.FarmAdministratorsGroupId];
			RemoveAdditionalAccess(fFarmAdmin: false, keepTheseUsers, removeUsersLoginNames, removeUsersIds);
		}
		if (removeUsersLoginNames != null)
		{
			foreach (string target in removeUsersLoginNames)
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				dictionary.Add("WebUrl", base.Web.Url);
				dictionary.Add("UserCollectionType", Convert.ToString(m_userCollectionType));
				Dictionary<string, string> dictionary2 = dictionary;
				if (m_userCollectionType == SPUserCollectionType.UCT_GroupUsers && WithinGroup != null)
				{
					dictionary2.Add("Group", WithinGroup.Name);
				}
				SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Remove", target, dictionary2);
			}
		}
		if (removeUsersIds != null)
		{
			foreach (int id in removeUsersIds)
			{
				SPUser byIDNoThrow = GetByIDNoThrow(id);
				if (byIDNoThrow != null)
				{
					Dictionary<string, string> dictionary3 = new Dictionary<string, string>();
					dictionary3.Add("WebUrl", base.Web.Url);
					dictionary3.Add("UserCollectionType", Convert.ToString(m_userCollectionType));
					Dictionary<string, string> dictionary4 = dictionary3;
					if (m_userCollectionType == SPUserCollectionType.UCT_GroupUsers && WithinGroup != null)
					{
						dictionary4.Add("Group", WithinGroup.Name);
					}
					SPAdministratorActionProvider.LogAdministratorAction("Administration.Security.User.Remove", byIDNoThrow.Name, dictionary4);
				}
			}
		}
		HandleGroupMembersRemoveAudit(removeUsersLoginNames, removeUsersIds);
		UpdateMembers(null, null, removeUsersLoginNames, removeUsersIds, fSendEmail: false);
	}

	private void InitUsersIfNeeded()
	{
		if (!m_bUsersDataInitialized && m_userCollectionType != SPUserCollectionType.UCT_SiteUsers && m_userCollectionType != SPUserCollectionType.UCT_WebUsers)
		{
			InitUsers();
		}
	}

	private void InitUsers()
	{
		InitUsersCore(fCustomUsers: false, null, SPUserCollectionFlags.UCF_Nil);
	}

	private void InitUsersCore(bool fCustomUsers, string[] strIdentifiers, SPUserCollectionFlags ucf)
	{
		uint pdwColCount = 0u;
		uint pdwRowCount = 0u;
		object pvarDataSet = null;
		SPRequest sPRequest = null;
		string url = m_web.Url;
		sPRequest = m_web.Request;
		switch (m_userCollectionType)
		{
		case SPUserCollectionType.UCT_SiteUsers:
			sPRequest.GetUsersDataAsSafeArray(url, 0u, (uint)ucf, "", 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
			break;
		case SPUserCollectionType.UCT_SiteAdmins:
			sPRequest.GetUsersDataAsSafeArray(url, 9u, (uint)ucf, "", 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
			break;
		case SPUserCollectionType.UCT_WebUsers:
			sPRequest.GetUsersDataAsSafeArray(url, 1u, (uint)ucf, "", 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
			break;
		case SPUserCollectionType.UCT_AllUsersInRoles:
			sPRequest.GetUsersDataAsSafeArray(url, 2u, (uint)ucf, m_SecurableObject.RoleAssignments.Id.ToString(), 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
			break;
		case SPUserCollectionType.UCT_AllUsersInScopeExpanded:
			sPRequest.GetUsersDataAsSafeArray(url, 10u, (uint)ucf, m_SecurableObject.RoleAssignments.Id.ToString(), 0u, out pdwColCount, out pdwRowCount, out pvarDataSet);
			break;
		case SPUserCollectionType.UCT_GroupUsers:
			sPRequest.GetUsersDataAsSafeArray(url, 3u, (uint)ucf, m_group.CurrentGroupOwnerId.ToString(CultureInfo.InvariantCulture), (uint)m_group.ID, out pdwColCount, out pdwRowCount, out pvarDataSet);
			break;
		case SPUserCollectionType.UCT_RoleUsers:
			sPRequest.GetUsersDataAsSafeArray(url, 4u, (uint)ucf, m_SecurableObject.RoleAssignments.Id.ToString(), (uint)m_role.Id, out pdwColCount, out pdwRowCount, out pvarDataSet);
			break;
		case SPUserCollectionType.UCT_Collection:
			if (fCustomUsers)
			{
				object pvarArrayNames = strIdentifiers;
				sPRequest.QueryUserInfo(url, ref pvarArrayNames, (uint)ucf, out pdwColCount, out pdwRowCount, out pvarDataSet);
				break;
			}
			throw new ArgumentException();
		default:
			throw new ArgumentException();
		}
		m_arrUsersData = (object[,])pvarDataSet;
		m_dwCount = pdwRowCount;
		m_bUsersDataInitialized = true;
	}

	internal override void ClearAllVars()
	{
		base.ClearAllVars();
		m_dwCount = 0u;
		m_arrUsersData = null;
		m_bUsersDataInitialized = false;
		m_LoginToToIdMap = null;
	}

	private bool FindUserNoThrow(UserFields field, string strSearchText, out uint pos)
	{
		pos = m_dwCount;
		CultureInfo culture = ((m_web != null) ? m_web.Locale : CultureInfo.InvariantCulture);
		for (uint num = 0u; num < m_dwCount; num++)
		{
			if (string.Compare((string)m_arrUsersData[(uint)field, num], strSearchText, ignoreCase: true, culture) == 0)
			{
				pos = num;
				return true;
			}
		}
		return false;
	}

	private bool FindUserNoThrow(UserFields field, int iSearchValue, out uint pos)
	{
		pos = m_dwCount;
		for (uint num = 0u; num < m_dwCount; num++)
		{
			if ((int)m_arrUsersData[(uint)field, num] == iSearchValue)
			{
				pos = num;
				return true;
			}
		}
		return false;
	}

	private uint FindUserSID(string strSearchText)
	{
		uint num = 0u;
		IEnumerator enumerator = GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				SPUser sPUser = (SPUser)enumerator.Current;
				if (string.Compare(sPUser.Sid, strSearchText, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					return num;
				}
				num++;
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
		throw new SPException(SPResource.GetString("CannotFindUser"));
	}

	private string[,] FilterConvertSPUserInfoArray(SPUserInfo[] userInfoArray)
	{
		if (userInfoArray == null)
		{
			return null;
		}
		bool isADAccountCreationMode = m_web.IsADAccountCreationMode;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		int num = 8;
		string[,] array = new string[userInfoArray.Length, num];
		for (int i = 0; i < userInfoArray.Length; i++)
		{
			SPGlobal.FilterSize(userInfoArray[i].Name, 255, "name");
			if (isADAccountCreationMode)
			{
				SPGlobal.FilterSize(userInfoArray[i].LoginName, 251, "loginName");
			}
			else
			{
				SPUtility.FilterValidLoginName(userInfoArray[i].LoginName, m_web.Site);
			}
			flag = SPUtility.IsAccountARole(userInfoArray[i].LoginName, m_web.Site);
			flag2 = SPClaimProviderOperations.IsDynamicClaim(new Uri(m_web.Url), userInfoArray[i].LoginName);
			flag3 = flag && SPGuestSharingHelper.IsAnonymousGuestSharingClaim(userInfoArray[i].LoginName);
			SPGlobal.FilterSize(userInfoArray[i].Email, 255, "email");
			SPGlobal.FilterSize(userInfoArray[i].Notes, 1023, "notes");
			array[i, 0] = userInfoArray[i].LoginName;
			array[i, 1] = userInfoArray[i].Email;
			array[i, 2] = userInfoArray[i].Name;
			array[i, 3] = userInfoArray[i].Notes;
			array[i, 4] = (flag ? "1" : "0");
			array[i, 5] = (flag2 ? "1" : "0");
			array[i, 6] = (flag3 ? "1" : "0");
			array[i, 7] = userInfoArray[i].OtherMails;
		}
		return array;
	}

	private void HandleGroupMembersAddAudit(string[,] addUsersInfo, IEnumerable<SPUser> addUsers)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		SPAuditContext sPAuditContext = new SPAuditContext();
		try
		{
			SharePointAuditOperation? sharePointAuditOperation;
			SPWeb target;
			bool flag;
			if (m_group != null)
			{
				sPAuditContext.EventData.Add("Group", m_group.Name);
				sharePointAuditOperation = SharePointAuditOperation.AddedToGroup;
				target = m_group.ParentWeb;
				flag = true;
			}
			else
			{
				if (m_web == null)
				{
					ULS.SendTraceTag(17326242u, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.High, "HandleGroupMembersAddAudit: Cannot log as both web and group objects are null.");
					return;
				}
				sharePointAuditOperation = null;
				target = m_web;
				flag = false;
			}
			if (!sharePointAuditOperation.HasValue || SPAuditLog.ShouldSuppressAuditOperation(sharePointAuditOperation.Value))
			{
				ULS.SendTraceTag(19792269u, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.Medium, "HandleGroupMembersAddAudit: Cannot log since no operation type to add user or the operation type is suppressed. Operation type: '{0}'.", sharePointAuditOperation.ToString());
				return;
			}
			IList<AffectedPrincipal> list = new List<AffectedPrincipal>();
			if (addUsersInfo != null && addUsersInfo.Length != 0)
			{
				int length = addUsersInfo.GetLength(0);
				for (int i = 0; i < length; i++)
				{
					string text = addUsersInfo[i, 0];
					if (!string.IsNullOrEmpty(text))
					{
						SPUser byLoginNoThrow = GetByLoginNoThrow(text);
						if (byLoginNoThrow != null)
						{
							list.Add(new AffectedPrincipal(byLoginNoThrow));
						}
						else
						{
							list.Add(new AffectedPrincipal(text));
						}
					}
				}
			}
			if (flag && addUsers != null && addUsers.Any())
			{
				foreach (SPUser addUser in addUsers)
				{
					if (addUser != null)
					{
						list.Add(new AffectedPrincipal(addUser));
					}
				}
			}
			if (list.Any())
			{
				SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation.Value, target, list, sPAuditContext);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17326243u, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.Unexpected, "HandleGroupMembersAddAudit: Exception encountered: '{0}'.", ex.ToString());
		}
	}

	private void HandleGroupMembersRemoveAudit(string[] removeUsersLoginNames, int[] removeUsersIds)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		SPAuditContext sPAuditContext = new SPAuditContext();
		try
		{
			SharePointAuditOperation? sharePointAuditOperation;
			SPWeb target;
			if (m_group != null)
			{
				sPAuditContext.EventData.Add("Group", m_group.Name);
				sharePointAuditOperation = SharePointAuditOperation.RemovedFromGroup;
				target = m_group.ParentWeb;
			}
			else
			{
				if (m_web == null)
				{
					ULS.SendTraceTag(19792270u, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.High, "HandleGroupMembersRemoveAudit: Cannot log as both web and group objects are null.");
					return;
				}
				sharePointAuditOperation = SharePointAuditOperation.RemovedFromSiteCollection;
				target = m_web;
			}
			if (!sharePointAuditOperation.HasValue || SPAuditLog.ShouldSuppressAuditOperation(sharePointAuditOperation.Value))
			{
				ULS.SendTraceTag(19792271u, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.Medium, "HandleGroupMembersAddAudit: Cannot log since the operation type to remove users is suppressed. Operation type: '{0}'.", sharePointAuditOperation.ToString());
				return;
			}
			IList<AffectedPrincipal> list = new List<AffectedPrincipal>();
			if (removeUsersLoginNames != null && removeUsersLoginNames.Any())
			{
				foreach (string text in removeUsersLoginNames)
				{
					if (!string.IsNullOrEmpty(text))
					{
						SPUser byLoginNoThrow = GetByLoginNoThrow(text);
						list.Add((byLoginNoThrow != null) ? new AffectedPrincipal(byLoginNoThrow) : new AffectedPrincipal(text));
					}
				}
			}
			if (removeUsersIds != null && removeUsersIds.Any())
			{
				foreach (int num in removeUsersIds)
				{
					SPUser byIDNoThrow = GetByIDNoThrow(num);
					list.Add((byIDNoThrow != null) ? new AffectedPrincipal(byIDNoThrow) : new AffectedPrincipal(num));
				}
			}
			if (list.Any())
			{
				SharePointSharingOperationAuditRecord.WriteItem(sharePointAuditOperation.Value, target, list, sPAuditContext);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(19792272u, ULSCat.msoulscat_WSS_Auditing, ULSTraceLevel.Unexpected, "HandleGroupMembersRemoveAudit: Exception encountered: '{0}'.", ex.ToString());
		}
	}
}
