using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Web;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Infrastructure;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class AccessDeniedException : Exception
{
	private string[] aceIdentityNames;

	private BdcRights[] rights;

	private string currentIdentity;

	private Type securableObjectType;

	private string securableObjectName;

	public override string Message => StringResourceManager.GetString((LocStringId)8568);

	public AccessDeniedException()
	{
	}

	public AccessDeniedException(IAccessControlList acl, Type securableObjectType, string securableObjectName)
	{
		Initialize(acl, securableObjectType, securableObjectName);
	}

	public AccessDeniedException(string message)
		: base(message)
	{
	}

	public AccessDeniedException(string message, IAccessControlList acl, Type securableObjectType, string securableObjectName)
		: base(message)
	{
		Initialize(acl, securableObjectType, securableObjectName);
	}

	public AccessDeniedException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public AccessDeniedException(string message, Exception inner, IAccessControlList acl, Type securableObjectType, string securableObjectName)
		: base(message, inner)
	{
		Initialize(acl, securableObjectType, securableObjectName);
	}

	protected AccessDeniedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		aceIdentityNames = (string[])info.GetValue("aceIdentityNames", typeof(string[]));
		rights = (BdcRights[])info.GetValue("rights", typeof(BdcRights[]));
		currentIdentity = info.GetString("currentIdentity");
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("aceIdentityNames", aceIdentityNames);
		info.AddValue("rights", rights);
		info.AddValue("currentIdentity", currentIdentity);
	}

	public override string ToString()
	{
		if (aceIdentityNames != null)
		{
			string text = "Access Denied for User '" + currentIdentity + "'.\n";
			string text2 = text;
			text = text2 + "Securable " + ((securableObjectType != null) ? securableObjectType.Name : " object ") + ((securableObjectName != null) ? ("with Name '" + securableObjectName + "' ") : "") + "has ACL that contains: \n";
			for (int i = 0; i < rights.Length; i = checked(i + 1))
			{
				string text3 = text;
				text = text3 + "    User '" + aceIdentityNames[i] + "' with Rights '" + rights[i].ToString() + "'\n";
			}
			text = text + "\nStack Trace: " + StackTrace + "\n";
			if (base.InnerException != null)
			{
				text += "\nInner Exception: \n";
				text = text + base.InnerException.ToString() + "\n";
			}
			return text;
		}
		return base.ToString();
	}

	[SecurityPermission(SecurityAction.Assert, ControlPrincipal = true)]
	private void Initialize(IAccessControlList acl, Type securableObjectType, string securableObjectName)
	{
		IList<string> list = new List<string>();
		IList<BdcRights> list2 = new List<BdcRights>();
		foreach (IAccessControlEntry item in acl)
		{
			list.Add(item.IdentityName);
			list2.Add(item.Rights);
		}
		aceIdentityNames = new string[list.Count];
		rights = new BdcRights[list2.Count];
		list.CopyTo(aceIdentityNames, 0);
		list2.CopyTo(rights, 0);
		if (HttpContext.Current != null)
		{
			currentIdentity = HttpContext.Current.User.Identity.Name;
		}
		else
		{
			currentIdentity = WindowsIdentity.GetCurrent().Name;
		}
		this.securableObjectType = securableObjectType;
		this.securableObjectName = securableObjectName;
	}
}
