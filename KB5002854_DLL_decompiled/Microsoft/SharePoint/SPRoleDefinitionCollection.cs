using System;
using System.Collections;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RoleDefinitionCollection", ServerTypeId = "{964b9ab0-d026-4487-99d1-e06450963cc9}", CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Create", CollectionChildItemType = typeof(SPRoleDefinition), SampleUrl = "{apiroot}/web/roledefinitions")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPRoleDefinitionCollection : SPBaseCollection
{
	private const string RestrictedReader_RoleDefinition_NameInternal = "$Resources:core,RestrictedReaderRole;";

	private const string RestrictedReader_RoleDefinition_Description = "$Resources:core,RestrictedReaderRoleDesc;";

	private const int ROLE_RESTRICTEDREADER_ORDER = 144;

	private bool m_bInited;

	private uint m_dwCount;

	private SPWeb m_web;

	private ArrayList m_arrRoleDefinition;

	private Guid m_guidRoleDefinitionWebId;

	public override int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			if (!m_bInited)
			{
				Init();
			}
			return (int)m_dwCount;
		}
	}

	public SPRoleDefinition this[int index]
	{
		get
		{
			if (!m_bInited)
			{
				Init();
			}
			if (index >= 0 && index < m_dwCount && m_dwCount != 0)
			{
				return (SPRoleDefinition)m_arrRoleDefinition[index];
			}
			throw new ArgumentOutOfRangeException();
		}
	}

	public SPRoleDefinition this[[ClientCallableConstraint(Type = ClientCallableConstraintType.Custom, FixedId = "$0$NotEmpty", Value = "Trimmed name MUST NOT be empty.")][ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)][ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] string name]
	{
		[ClientCallableMethod(Name = "GetByName", CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
		get
		{
			SPGlobal.FilterBlankSize(name, 255, "name");
			for (int i = 0; i < Count; i++)
			{
				if (string.Compare(this[i].Name, name, ignoreCase: true, CultureInfo.CurrentUICulture) == 0)
				{
					return this[i];
				}
			}
			throw new SPException(SPResource.GetString("CannotFindRole"));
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

	internal Guid WebId
	{
		get
		{
			if (!m_bInited)
			{
				Init();
			}
			return m_guidRoleDefinitionWebId;
		}
	}

	internal override bool IsDirty => !m_bInited;

	internal void GetXml(XmlTextWriter w)
	{
		Undirty();
		w.WriteStartElement("Roles");
		for (int i = 0; i < m_dwCount; i++)
		{
			this[i].GetXml(w);
		}
		w.WriteEndElement();
	}

	private void Init()
	{
		if (!m_bInited)
		{
			object pvarDataSet = null;
			object[,] array = null;
			Guid pguidScopeId = Guid.Empty;
			m_web.Request.GetRoleDefsDataAsSafeArray(m_web.Url, 0u, ref pguidScopeId, out m_dwCount, out pvarDataSet);
			array = (object[,])pvarDataSet;
			m_arrRoleDefinition = new ArrayList((int)m_dwCount);
			for (int i = 0; i < m_dwCount; i++)
			{
				int iHigh = (int)array[7, (int)checked((nint)i)];
				int iLow = (int)array[8, (int)checked((nint)i)];
				ulong permissionMask = SPUtility.ConvertInt32PairToULong(iHigh, iLow);
				m_arrRoleDefinition.Add(new SPRoleDefinition(this, m_web, (int)array[0, (int)checked((nint)i)], (string)array[1, (int)checked((nint)i)], (string)array[2, (int)checked((nint)i)], (bool)array[3, (int)checked((nint)i)], (int)array[4, (int)checked((nint)i)], (SPRoleType)(byte)array[5, (int)checked((nint)i)], (SPBasePermissions)permissionMask, (int)array[9, (int)checked((nint)i)]));
			}
			if (m_dwCount != 0)
			{
				m_guidRoleDefinitionWebId = new Guid((byte[])array[6u, 0u]);
			}
			else
			{
				m_guidRoleDefinitionWebId = GetRoleDefWebIdFromDatabase();
			}
			m_bInited = true;
		}
	}

	private Guid GetRoleDefWebIdFromDatabase()
	{
		SPContentDatabase contentDatabase = m_web.Site.ContentDatabase;
		if (!contentDatabase.SupportsGetRoleDefWebId)
		{
			return Guid.Empty;
		}
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_SecGetRoleDefWebId(m_web.Site.ID, m_web.SecurableObjectImpl.ScopeId);
			using SqlDataReader sqlDataReader = contentDatabase.SqlSession.ExecuteReader(sPSqlCommand);
			if (sqlDataReader.Read() && !sqlDataReader.IsDBNull(0))
			{
				return sqlDataReader.GetGuid(0);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(21537953u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "GetRoleDefWebIdFromDatabase Failure on content database {0} Exception: {1}", contentDatabase.Name, ex);
		}
		return Guid.Empty;
	}

	internal void ClearAllVars()
	{
		m_bInited = false;
	}

	internal void Delete(SPRoleDefinition roleDefinition)
	{
		Delete(roleDefinition, deleteSystemRole: true);
	}

	internal void Delete(SPRoleDefinition roleDefinition, bool deleteSystemRole)
	{
		if (!m_web.HasUniqueRoleDefinitions)
		{
			throw new ArgumentException(SPResource.GetString("CannotCustomizeRoleDefinitionOnInheritedWeb"));
		}
		if (roleDefinition.Type == SPRoleType.Guest || roleDefinition.Type == SPRoleType.Administrator || (!deleteSystemRole && roleDefinition.Type == SPRoleType.System))
		{
			throw new SPException(SPResource.GetString("CannotRemoveSysRole"));
		}
		m_web.Request.RemoveRoleDef(m_web.Url, roleDefinition.Id);
		if (roleDefinition.Type == SPRoleType.None)
		{
			PermissionLevelAuditing(SharePointAuditOperation.PermissionLevelRemoved, roleDefinition.Name, roleDefinition.BasePermissions);
		}
		ClearAllVars();
	}

	internal SPRoleDefinitionCollection(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentException();
		}
		m_web = web;
	}

	internal override object ItemAtIndex(int iIndex)
	{
		return this[iIndex];
	}

	internal override void Undirty()
	{
		if (!m_bInited)
		{
			Init();
		}
	}

	internal SPRoleDefinition GetByIdNoThrow(int id)
	{
		for (int i = 0; i < Count; i++)
		{
			if (id == this[i].Id)
			{
				return this[i];
			}
		}
		return null;
	}

	public void Add(SPRoleDefinition role)
	{
		AddCore(role, allowType: false);
	}

	internal void AddInternal(SPRoleDefinition role)
	{
		AddCore(role, allowType: true);
	}

	internal void AddReviewerRole(SPRoleDefinition role)
	{
		AddCore(role, SPRoleType.Reviewer, hidden: false);
	}

	internal void EnsureRestrictedReaderRole()
	{
		if (GetByTypeNoThrow(SPRoleType.RestrictedReader) == null)
		{
			SPRoleDefinition sPRoleDefinition = new SPRoleDefinition();
			sPRoleDefinition.Name = "$Resources:core,RestrictedReaderRole;";
			sPRoleDefinition.Description = "$Resources:core,RestrictedReaderRoleDesc;";
			sPRoleDefinition.Order = 144;
			sPRoleDefinition.BasePermissions = SPBasePermissions.ViewListItems | SPBasePermissions.ViewFormPages | SPBasePermissions.Open | SPBasePermissions.ViewPages | SPBasePermissions.BrowseUserInfo | SPBasePermissions.UseClientIntegration | SPBasePermissions.UseRemoteAPIs | SPBasePermissions.ViewItemsRequiresOpen;
			SPRoleDefinition role = sPRoleDefinition;
			int roleId = 1073741832;
			AddCore(role, SPRoleType.RestrictedReader, hidden: false, roleId);
			ULS.SendTraceTag(36735195u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "Successfully added RestrictedReader role.");
		}
	}

	internal int AddSystemRole(SPRoleDefinition role)
	{
		return AddCore(role, SPRoleType.System, hidden: true);
	}

	private int AddCore(SPRoleDefinition role, bool allowType)
	{
		return AddCore(role, allowType ? role.Type : SPRoleType.None, hidden: false);
	}

	private int AddCore(SPRoleDefinition role, SPRoleType type, bool hidden, int roleId = 0)
	{
		if (!m_web.HasUniqueRoleDefinitions)
		{
			throw new ArgumentException(SPResource.GetString("CannotCustomizeRoleDefinitionOnInheritedWeb"));
		}
		int result = m_web.Request.AddRoleDef(m_web.Url, role.NameInternal, role.DescriptionInternal, hidden, role.Order, (ulong)role.BasePermissions, (byte)type, roleId);
		if (role.Type == SPRoleType.None)
		{
			PermissionLevelAuditing(SharePointAuditOperation.PermissionLevelAdded, role.Name, role.BasePermissions);
		}
		ClearAllVars();
		return result;
	}

	private void PermissionLevelAuditing(SharePointAuditOperation operation, string permissionLevelName, SPBasePermissions basePermissions)
	{
		if (m_web == null || !SPAuditLog.Enabled)
		{
			return;
		}
		try
		{
			SPAuditContext sPAuditContext = new SPAuditContext();
			sPAuditContext.EventData.Add("PermissionLevel", permissionLevelName);
			sPAuditContext.EventData.Add("BasePermissions", basePermissions.ToString());
			SharePointAuditRecord.WriteItem(operation, m_web, sPAuditContext);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22913734u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event PermissionLevelAdded/PermissionLevelRemoved. Web: '{0}'. Permission Level: '{1}'. Exception: '{2}'.", m_web.ID.ToString(), permissionLevelName, ex.ToString());
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "SPException$1", ErrorType = typeof(SPException), ErrorCode = -2130575259, Condition = "There are more than 1000 role definitions added to the same site")]
	[ClientCallableMethod(Name = "Add", ReturnObjectIdentity = true, AddReturnValueToCollection = true, ClientLibraryTargets = ClientLibraryTargets.NonRESTful, ClientMethodEndCodeSnippet = "ret.InitFromCreationInformation({0});")]
	internal SPRoleDefinition Add_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRoleDefinitionCreationInformation parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		SPRoleDefinition sPRoleDefinition = new SPRoleDefinition();
		sPRoleDefinition.Name = parameters.Name;
		sPRoleDefinition.Description = parameters.Description;
		sPRoleDefinition.Order = parameters.Order;
		sPRoleDefinition.BasePermissions = parameters.BasePermissions.BasePermissions;
		int id = AddCore(sPRoleDefinition, allowType: false);
		return GetById(id);
	}

	[ClientCallableExceptionConstraint(FixedId = "SPException$0", ErrorType = typeof(SPException), ErrorCode = -2130575293, Condition = "A role definition with the same characteristics already exists")]
	[ClientCallableExceptionConstraint(FixedId = "SPException$1", ErrorType = typeof(SPException), ErrorCode = -2130575259, Condition = "There are more than 1000 role definitions added to the same site")]
	[ClientCallableExceptionConstraint(FixedId = "System.ArgumentException$0", ErrorType = typeof(ArgumentException), ErrorCode = 0, Condition = "HasUniqueRoleDefinitions property is not set to true for the current site")]
	[ClientCallableMethod(Name = "Create", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal SPRoleDefinition Create_Client([ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)] SPRoleDefinitionEntityData parameters)
	{
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		SPRoleDefinition sPRoleDefinition = new SPRoleDefinition();
		sPRoleDefinition.Name = parameters.Name;
		sPRoleDefinition.Description = parameters.Description;
		sPRoleDefinition.BasePermissions = parameters.BasePermissions.BasePermissions;
		int id = AddCore(sPRoleDefinition, allowType: false);
		sPRoleDefinition = GetById(id);
		if (sPRoleDefinition != null && RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(sPRoleDefinition);
			sPRoleDefinition.Update();
		}
		return sPRoleDefinition;
	}

	[ClientCallable]
	public void RecreateMissingDefaultRoleDefinitions()
	{
		if (!m_web.HasUniqueRoleDefinitions)
		{
			throw new InvalidOperationException(SPResource.GetString("CannotCustomizeRoleDefinitionOnInheritedWeb"));
		}
		m_web.Request.RecreateMissingDefaultRoleDefinitions(m_web.Url);
		ClearAllVars();
	}

	public void Delete(int indexer)
	{
		Delete(this[indexer]);
	}

	public void Delete(string roleName)
	{
		Delete(this[roleName]);
	}

	public void DeleteById(int id)
	{
		Delete(GetById(id));
	}

	[ClientCallableMethod(CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
	public SPRoleDefinition GetById(int id)
	{
		SPRoleDefinition byIdNoThrow = GetByIdNoThrow(id);
		if (byIdNoThrow == null)
		{
			throw new ArgumentException();
		}
		return byIdNoThrow;
	}

	[ClientCallableMethod(CacheReturnValue = true, ReturnObjectIdentity = true, OperationType = OperationType.Read)]
	public SPRoleDefinition GetByType(SPRoleType roleType)
	{
		SPRoleDefinition byTypeNoThrow = GetByTypeNoThrow(roleType);
		if (byTypeNoThrow == null)
		{
			throw new ArgumentException();
		}
		return byTypeNoThrow;
	}

	internal SPRoleDefinition GetByTypeNoThrow(SPRoleType roleType)
	{
		if (roleType != SPRoleType.None)
		{
			for (int i = 0; i < Count; i++)
			{
				if (roleType == this[i].Type)
				{
					return this[i];
				}
			}
		}
		return null;
	}

	internal SPRoleDefinition GetByNameInternalNoThrow(string nameInternal)
	{
		if (!string.IsNullOrWhiteSpace(nameInternal))
		{
			for (int i = 0; i < Count; i++)
			{
				if (string.Compare(this[i].NameInternal, nameInternal, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return this[i];
				}
			}
		}
		return null;
	}

	public void BreakInheritance(bool CopyRoleDefinitions, bool KeepRoleAssignments)
	{
		if (m_web.IsRootWeb)
		{
			throw new SPException(SPResource.GetString("CannotChangeRootwebPerm", m_web.Url));
		}
		if (!m_web.HasUniqueRoleDefinitions)
		{
			if (!CopyRoleDefinitions && KeepRoleAssignments)
			{
				throw new ArgumentException(SPResource.GetString("CannotCopyRoleAssignmentsWithoutRoleDefinitions"));
			}
			m_web.BreakRoleDefinitionsInheritance(CopyRoleDefinitions, KeepRoleAssignments);
			m_guidRoleDefinitionWebId = m_web.ID;
			ClearAllVars();
		}
	}
}
