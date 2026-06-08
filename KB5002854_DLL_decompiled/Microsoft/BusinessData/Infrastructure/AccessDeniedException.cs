using System;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Security.Principal;
using System.Threading;

namespace Microsoft.BusinessData.Infrastructure;

[Serializable]
public sealed class AccessDeniedException : BdcException
{
	private string currentIdentity;

	private string securableObjectTypeName;

	private string securableObjectName;

	public override BdcExceptionState State
	{
		get
		{
			AccessDeniedExceptionState accessDeniedExceptionState = new AccessDeniedExceptionState();
			FillState(accessDeniedExceptionState);
			return accessDeniedExceptionState;
		}
	}

	public override string Message
	{
		get
		{
			if (!base.HasExplicitMessage && ExceptionHelper != null)
			{
				return ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.AccessDeniedException);
			}
			return base.Message;
		}
	}

	public Type SecurableObjectType => Type.GetType(securableObjectTypeName, throwOnError: true);

	public AccessDeniedException()
	{
	}

	internal AccessDeniedException(AccessDeniedExceptionState state)
		: base(state)
	{
		currentIdentity = state.CurrentIdentity;
		securableObjectTypeName = state.SecurableObjectTypeName;
		securableObjectName = state.SecurableObjectName;
	}

	public AccessDeniedException(Type securableObjectType, string securableObjectName, IExceptionHelper exh)
		: base(exh)
	{
		Initialize(securableObjectType, securableObjectName);
	}

	public AccessDeniedException(string message)
		: base(message)
	{
	}

	public AccessDeniedException(string message, Type securableObjectType, string securableObjectName, IExceptionHelper exh)
		: base(message, exh)
	{
		Initialize(securableObjectType, securableObjectName);
	}

	public AccessDeniedException(string message, Exception inner)
		: base(message, inner)
	{
	}

	public AccessDeniedException(string message, Exception inner, Type securableObjectType, string securableObjectName, IExceptionHelper exh)
		: base(message, inner, exh)
	{
		Initialize(securableObjectType, securableObjectName);
	}

	private AccessDeniedException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			currentIdentity = info.GetString("currentIdentity");
			securableObjectTypeName = info.GetString("securableObjectTypeName");
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		if (info != null)
		{
			info.AddValue("currentIdentity", currentIdentity);
			info.AddValue("securableObjectTypeName", securableObjectTypeName);
		}
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221252;
	}

	protected override void FillState(BdcExceptionState state)
	{
		base.FillState(state);
		AccessDeniedExceptionState accessDeniedExceptionState = state as AccessDeniedExceptionState;
		accessDeniedExceptionState.CurrentIdentity = currentIdentity;
		accessDeniedExceptionState.SecurableObjectName = securableObjectName;
		accessDeniedExceptionState.SecurableObjectTypeName = securableObjectTypeName;
	}

	public override string ToString()
	{
		if (!base.HasExplicitMessage)
		{
			string text;
			try
			{
				text = WindowsIdentity.GetCurrent().Name;
			}
			catch (ObjectDisposedException)
			{
				text = "<unavailable>";
			}
			string text2 = "Access Denied for User '" + currentIdentity + "', which may be an impersonation by '" + text + "'.\n";
			string text3 = text2;
			text2 = text3 + "Securable " + ((SecurableObjectType != null) ? SecurableObjectType.Name : " object ") + ((securableObjectName != null) ? (" with Name '" + securableObjectName + "' ") : "") + "denied access.";
			text2 = text2 + "\nStack Trace: " + StackTrace + "\n";
			if (base.InnerException != null)
			{
				text2 += "\nInner Exception: \n";
				text2 = text2 + base.InnerException.ToString() + "\n";
			}
			return text2;
		}
		return base.ToString();
	}

	private void Initialize(Type objectType, string objectName)
	{
		currentIdentity = Thread.CurrentPrincipal.Identity.Name;
		securableObjectTypeName = objectType.AssemblyQualifiedName;
		securableObjectName = objectName;
	}

	public static string FormatError(IAccessControlList acl, MemberInfo securableObjectType, string securableObjectName)
	{
		string name = Thread.CurrentPrincipal.Identity.Name;
		string text;
		try
		{
			text = GetCurrentWindowsUser();
		}
		catch (ObjectDisposedException)
		{
			text = "<unavailable>";
		}
		string text2 = "Access Denied for User '" + name + "', which may be an impersonation by '" + text + "'.\n";
		string text3 = text2;
		text2 = text3 + "Securable " + ((securableObjectType != null) ? securableObjectType.Name : " object ") + ((securableObjectName != null) ? (" with Name '" + securableObjectName + "' ") : "") + "has ACL that contains: \n";
		foreach (IAccessControlEntry item in acl)
		{
			string text4 = ((item.DisplayName == null) ? "<null>" : item.DisplayName);
			string text5 = text2;
			text2 = text5 + "    User '" + item.IdentityName + "' with Display Name '" + text4 + "' with Rights '" + item.Rights.ToString() + "'\n";
		}
		return text2;
	}

	[SecurityPermission(SecurityAction.Assert, ControlPrincipal = true)]
	private static string GetCurrentWindowsUser()
	{
		return WindowsIdentity.GetCurrent().Name;
	}
}
