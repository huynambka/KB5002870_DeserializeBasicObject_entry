using System;
using System.Globalization;
using System.Security.Permissions;
using System.Xml;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RoleDefinition", ServerTypeId = "{aa7ecb4a-9c7e-4ad9-bd20-58a2775e5ad7}", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", EntityKeyPropertyNames = "Id", PatchUpdateMethodClientName = "Update", PutUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", ObjectIdentityPropertyName = "CanonicalId", SampleUrl = "{apiroot}/web/roledefinitions({roledefinitionid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPRoleDefinition
{
	internal const int ROLE_BASE = 1073741824;

	private int m_iId = -1;

	private string m_strName;

	private string m_strDescription;

	private SPRoleType m_RoleType;

	private bool m_bHidden;

	private int m_iOrder = int.MaxValue;

	private SPBasePermissions m_PermissionMask;

	private SPWeb m_web;

	private int m_webgroupid = -1;

	private bool m_bPermMaskChanged;

	private SPRoleDefinitionCollection m_parentCollection;

	private string m_strNameOld;

	private SPBasePermissions m_permissionMaskOld;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = 1073741824)]
	[ClientCallable]
	public int Id => m_iId;

	internal string CanonicalId => SPObjectFactory.GetRoleDefinitionCanonicalId(this);

	[ClientCallableConstraint(FixedId = "InvalidChars", Type = ClientCallableConstraintType.Custom, Value = "MUST not contain any of the following characters: /\\[]:|<>+=;,?*'\"@", Sequence = 3)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 255, Sequence = 2)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty, Sequence = 1)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull, Sequence = 0)]
	[ClientCallable]
	public string Name
	{
		get
		{
			string text = m_strName;
			if (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal))
			{
				text = SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			return text;
		}
		[ClientCallableExceptionConstraint(FixedId = "System.InvalidOperationException$0", ErrorType = typeof(InvalidOperationException), Condition = "Role definition is inherited from a parent site")]
		set
		{
			ThrowIfNotUnique();
			m_strNameOld = m_strName;
			string text = value;
			if (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal))
			{
				text = SPUtility.GetLocalizedString(value, null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			SPGlobal.FilterBlankSize(text, 255, "Name");
			m_strName = value;
		}
	}

	internal string NameInternal => m_strName;

	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxLength, Value = 512)]
	[ClientCallable]
	public string Description
	{
		get
		{
			string text = m_strDescription;
			if (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal))
			{
				text = SPUtility.GetLocalizedString(text, null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			return text;
		}
		[ClientCallableExceptionConstraint(FixedId = "0", ErrorCode = 0, Condition = "You cannot customize permission levels in a web site with inherited permission levels.", ErrorType = typeof(InvalidOperationException))]
		set
		{
			ThrowIfNotUnique();
			string text = value;
			if (!string.IsNullOrEmpty(text) && text.StartsWith("$Resources", StringComparison.Ordinal))
			{
				text = SPUtility.GetLocalizedString(value, null, (uint)CultureInfo.CurrentUICulture.LCID);
			}
			SPGlobal.FilterSize(value, 512, "Description");
			m_strDescription = value;
		}
	}

	internal string DescriptionInternal => m_strDescription;

	[ClientCallable(Name = "RoleTypeKind")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MaxValue, Value = SPRoleType.Administrator)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.MinValue, Value = SPRoleType.None)]
	public SPRoleType Type => m_RoleType;

	[ClientCallable]
	public bool Hidden => m_bHidden;

	[ClientCallable]
	public int Order
	{
		get
		{
			return m_iOrder;
		}
		[ClientCallableExceptionConstraint(FixedId = "0", ErrorCode = 0, Condition = "You cannot customize permission levels in a web site with inherited permission levels.", ErrorType = typeof(InvalidOperationException))]
		set
		{
			ThrowIfNotUnique();
			m_iOrder = value;
		}
	}

	public SPBasePermissions BasePermissions
	{
		get
		{
			return m_PermissionMask;
		}
		set
		{
			ThrowIfNotUnique();
			m_permissionMaskOld = m_PermissionMask;
			m_PermissionMask = value;
			m_bPermMaskChanged = true;
		}
	}

	[ClientCallable(Name = "BasePermissions")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotNull)]
	internal SPBasePermissions_Client BasePermissions_Client
	{
		get
		{
			return new SPBasePermissions_Client(BasePermissions);
		}
		[ClientCallableExceptionConstraint(FixedId = "0", ErrorCode = 0, Condition = "You cannot customize permission levels in a web site with inherited permission levels.", ErrorType = typeof(InvalidOperationException))]
		set
		{
			BasePermissions = value.BasePermissions;
		}
	}

	public SPWeb ParentWeb => m_web;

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

	internal int LegacyWebGroupId => m_webgroupid;

	internal void GetXml(XmlTextWriter w)
	{
		w.WriteStartElement("Role");
		w.WriteAttributeString("ID", Id.ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString("Name", Name);
		w.WriteAttributeString("Description", Description);
		w.WriteAttributeString("Order", Order.ToString(CultureInfo.InvariantCulture));
		w.WriteAttributeString("Hidden", Hidden.ToString());
		w.WriteAttributeString("Type", Type.ToString());
		w.WriteAttributeString("BasePermissions", BasePermissions.ToString());
		w.WriteEndElement();
	}

	private void ThrowIfNotUnique()
	{
		if (m_web != null && !m_web.HasUniqueRoleDefinitions)
		{
			throw new InvalidOperationException(SPResource.GetString("CannotCustomizeRoleDefinitionOnInheritedWeb"));
		}
	}

	private void PermissionLevelAuditing()
	{
		if (m_web == null || !SPAuditLog.Enabled)
		{
			return;
		}
		try
		{
			SPAuditContext sPAuditContext = new SPAuditContext();
			if (m_strName != m_strNameOld)
			{
				sPAuditContext.ModifiedProperties.Add("Name", m_strNameOld, m_strName);
			}
			if (m_PermissionMask != m_permissionMaskOld)
			{
				sPAuditContext.ModifiedProperties.Add("BasePermissions", m_permissionMaskOld, m_PermissionMask);
			}
			sPAuditContext.EventData.Add("PermissionLevel", m_strName);
			if (sPAuditContext.ModifiedProperties.AuditData != null && sPAuditContext.ModifiedProperties.AuditData.Count > 0)
			{
				SharePointAuditRecord.WriteItem(SharePointAuditOperation.PermissionLevelModified, m_web, sPAuditContext);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22913733u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception encountered while auditing event PermissionLevelModified. Web: '{0}'. Permission Level: '{1}'. Exception: '{2}'.", m_web.ID.ToString(), m_strName, ex.ToString());
		}
	}

	internal SPRoleDefinition(SPRoleDefinitionCollection parentCollection, SPWeb web, int id, string name, string description, bool hidden, int order, SPRoleType roleType, SPBasePermissions permissionMask, int webgroupid)
	{
		m_parentCollection = parentCollection;
		m_iId = id;
		m_strName = name;
		m_strDescription = description;
		m_RoleType = roleType;
		m_bHidden = hidden;
		m_iOrder = order;
		m_PermissionMask = permissionMask;
		m_web = web;
		m_webgroupid = webgroupid;
	}

	public SPRoleDefinition()
	{
	}

	public SPRoleDefinition(SPRoleDefinition def)
	{
		m_strName = def.Name;
		m_strDescription = def.Description;
		m_bHidden = def.Hidden;
		m_PermissionMask = def.BasePermissions;
	}

	[ClientCallableExceptionConstraint(FixedId = "System.InvalidOperationException$0", ErrorType = typeof(InvalidOperationException), Condition = "Role definition is inherited from a parent site")]
	[ClientCallable]
	public void Update()
	{
		if (m_web == null || m_parentCollection == null)
		{
			throw new ArgumentException(SPResource.GetString("CannotUpdateNewRoleDefinition"));
		}
		ThrowIfNotUnique();
		m_web.Request.UpdateRoleDef(m_web.Url, Id, NameInternal, DescriptionInternal, Order, (byte)Type, (ulong)BasePermissions, m_bPermMaskChanged);
		m_bPermMaskChanged = false;
		PermissionLevelAuditing();
	}

	[ClientCallableExceptionConstraint(FixedId = "SPException$COR_E_APPLICATION", ErrorType = typeof(SPException), Condition = "Role definition type is either Guest or Administrator")]
	[ClientCallableMethod(Name = "DeleteObject", RemoveThisObjectFromParentCollection = true)]
	internal void Delete()
	{
		if (m_web == null || m_parentCollection == null)
		{
			throw new ArgumentException(SPResource.GetString("CannotUpdateNewRoleDefinition"));
		}
		m_parentCollection.Delete(this);
	}

	internal static byte DefaultTypeFromRoleId(int id, byte typeDefault)
	{
		byte b = typeDefault;
		switch (id)
		{
		case 1073741830:
			b = 6;
			break;
		case 1073741829:
			b = 5;
			break;
		case 1073741828:
			b = 4;
			break;
		case 1073741827:
			b = 3;
			break;
		case 1073741826:
			b = 2;
			break;
		case 1073741825:
			b = 1;
			break;
		case 1073741832:
			b = 8;
			break;
		}
		if (b != typeDefault)
		{
			ULS.SendTraceTag(17637895u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DefaultTypeFromRoleId - remapping role. RoleId={0}, typeDefault={1}, typeNew={2}", id, typeDefault, b);
		}
		return b;
	}
}
