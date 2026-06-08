using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.BusinessData.Infrastructure;

[Serializable]
public class BdcException : Exception
{
	private bool hasExplicitMessage = true;

	private bool isRetriable;

	private IExceptionHelper exceptionHelper = new NullExceptionHelper();

	private static object lockObj = new object();

	private static PermissionSet permissionSet;

	private string internalMessage;

	private string serverStackTrace;

	public virtual BdcExceptionState State
	{
		get
		{
			BdcExceptionState bdcExceptionState = new BdcExceptionState();
			FillState(bdcExceptionState);
			return bdcExceptionState;
		}
	}

	public bool HasExplicitMessage => hasExplicitMessage;

	public virtual IExceptionHelper ExceptionHelper
	{
		get
		{
			return exceptionHelper;
		}
		set
		{
			exceptionHelper = value;
		}
	}

	public string ServerStackTrace
	{
		get
		{
			return serverStackTrace;
		}
		set
		{
			serverStackTrace = value;
		}
	}

	public override string Message
	{
		get
		{
			if (!HasExplicitMessage && ExceptionHelper != null)
			{
				return string.Format(CultureInfo.CurrentCulture, ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.BdcException));
			}
			if (internalMessage != null)
			{
				return internalMessage;
			}
			return base.Message;
		}
	}

	public virtual bool IsRetriable
	{
		get
		{
			return isRetriable;
		}
		set
		{
			isRetriable = value;
		}
	}

	public BdcException()
	{
		SetHResultOfException();
	}

	internal BdcException(BdcExceptionState state)
		: base(state.Message)
	{
		hasExplicitMessage = !string.IsNullOrEmpty(state.Message);
		serverStackTrace = state.ServerStackTrace;
		SetHResultOfException();
	}

	public BdcException(IExceptionHelper exceptionHelper)
	{
		hasExplicitMessage = false;
		this.exceptionHelper = exceptionHelper;
		SetHResultOfException();
	}

	public BdcException(string message)
		: base(message)
	{
		if (message == null || message.Length == 0)
		{
			hasExplicitMessage = false;
		}
		SetHResultOfException();
	}

	public BdcException(string message, IExceptionHelper exceptionHelper)
		: base(message)
	{
		this.exceptionHelper = exceptionHelper;
		if (message == null || message.Length == 0)
		{
			hasExplicitMessage = false;
		}
		SetHResultOfException();
	}

	public BdcException(string message, Exception inner)
		: base(message, inner)
	{
		if (message == null || message.Length == 0)
		{
			hasExplicitMessage = false;
		}
		SetHResultOfException();
	}

	public BdcException(string message, Exception inner, IExceptionHelper exceptionHelper)
		: base(message, inner)
	{
		this.exceptionHelper = exceptionHelper;
		if (message == null || message.Length == 0)
		{
			hasExplicitMessage = false;
		}
		SetHResultOfException();
	}

	protected BdcException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			hasExplicitMessage = info.GetBoolean("metadataMessageId");
			isRetriable = info.GetBoolean("isRetriable");
			string text = info.GetString("exceptionHelper");
			if (!string.IsNullOrEmpty(text))
			{
				if (BdcException.permissionSet == null)
				{
					lock (lockObj)
					{
						if (BdcException.permissionSet == null)
						{
							ReflectionPermission perm = new ReflectionPermission(ReflectionPermissionFlag.TypeInformation | ReflectionPermissionFlag.MemberAccess | ReflectionPermissionFlag.RestrictedMemberAccess);
							SecurityPermission perm2 = new SecurityPermission(SecurityPermissionFlag.ControlEvidence | SecurityPermissionFlag.ControlPolicy);
							PermissionSet permissionSet = new PermissionSet(PermissionState.None);
							permissionSet.AddPermission(perm);
							permissionSet.AddPermission(perm2);
							BdcException.permissionSet = permissionSet;
						}
					}
				}
				BdcException.permissionSet.Assert();
				try
				{
					Type type = Type.GetType(text);
					if (type != null)
					{
						PropertyInfo property = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(IExceptionHelper), Type.EmptyTypes, null);
						if (property != null)
						{
							exceptionHelper = (IExceptionHelper)property.GetValue(null, null);
						}
						else
						{
							if (!typeof(IExceptionHelper).IsAssignableFrom(type))
							{
								throw new InvalidProgramException();
							}
							exceptionHelper = Activator.CreateInstance(type, nonPublic: true) as IExceptionHelper;
						}
					}
					else
					{
						exceptionHelper = new NullExceptionHelper();
					}
				}
				catch
				{
					throw;
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			internalMessage = (string)info.GetValue("_internalMessage", typeof(string));
			if (internalMessage.Length == 0)
			{
				internalMessage = null;
			}
		}
		SetHResultOfException();
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		if (info != null)
		{
			info.AddValue("metadataMessageId", hasExplicitMessage);
			info.AddValue("isRetriable", isRetriable);
			info.AddValue("exceptionHelper", (exceptionHelper == null) ? string.Empty : exceptionHelper.GetType().AssemblyQualifiedName);
			string message = Message;
			info.AddValue("_internalMessage", (message != null) ? message : string.Empty);
		}
	}

	internal virtual void SetHResultOfException()
	{
		base.HResult = -2147221251;
	}

	protected virtual void FillState(BdcExceptionState state)
	{
		state.Message = Message;
		state.ServerStackTrace = StackTrace;
		state.InnerExceptionToStringed = ((base.InnerException != null) ? base.InnerException.ToString() : null);
		state.InnerExceptionTypeFullName = ((base.InnerException != null) ? base.InnerException.GetType().FullName : null);
	}

	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	public override string ToString()
	{
		return base.ToString();
	}
}
