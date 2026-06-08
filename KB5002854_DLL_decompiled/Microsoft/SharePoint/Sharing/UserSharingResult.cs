using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(ServerTypeId = "{782142B7-1BB8-495F-8A60-9940982DE38E}", ValueObject = true)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class UserSharingResult
{
	private string m_User;

	private string m_DisplayName;

	private string m_Email;

	private bool m_IsUserKnown;

	private bool m_Status;

	private string m_Message;

	private Role m_CurrentRole;

	private Uri m_InvitationLink;

	internal List<Role> m_AllowedRoles;

	[ClientCallableProperty(SetProperty = false)]
	public bool IsUserKnown
	{
		get
		{
			return m_IsUserKnown;
		}
		internal set
		{
			m_IsUserKnown = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public bool Status
	{
		get
		{
			return m_Status;
		}
		internal set
		{
			m_Status = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public string Message
	{
		get
		{
			return m_Message;
		}
		internal set
		{
			m_Message = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public string User
	{
		get
		{
			return m_User;
		}
		internal set
		{
			m_User = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public string DisplayName
	{
		get
		{
			return m_DisplayName;
		}
		internal set
		{
			m_DisplayName = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public string Email
	{
		get
		{
			return m_Email;
		}
		internal set
		{
			m_Email = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public Role CurrentRole
	{
		get
		{
			return m_CurrentRole;
		}
		internal set
		{
			m_CurrentRole = value;
		}
	}

	[ClientCallableProperty(SetProperty = false)]
	public ReadOnlyCollection<Role> AllowedRoles => new ReadOnlyCollection<Role>(m_AllowedRoles);

	[ClientCallableProperty(SetProperty = false)]
	public Uri InvitationLink
	{
		get
		{
			return m_InvitationLink;
		}
		internal set
		{
			m_InvitationLink = value;
		}
	}

	[ClientCallable]
	public UserSharingResult()
	{
		m_IsUserKnown = false;
		m_Status = false;
		m_CurrentRole = Role.None;
		m_AllowedRoles = new List<Role>();
		m_AllowedRoles.Add(Role.None);
		m_InvitationLink = null;
	}
}
