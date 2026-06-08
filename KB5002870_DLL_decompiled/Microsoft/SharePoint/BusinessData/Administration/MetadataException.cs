using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MetadataException : Exception
{
	private bool explicitMessage = true;

	private string metadataObjectTypeName;

	private string serverStackTrace;

	private string innerExceptionToStringed;

	internal virtual MetadataExceptionState State
	{
		get
		{
			MetadataExceptionState metadataExceptionState = new MetadataExceptionState();
			FillState(metadataExceptionState);
			return metadataExceptionState;
		}
	}

	public Type MetadataObjectType
	{
		get
		{
			return Type.GetType(metadataObjectTypeName, throwOnError: true);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			metadataObjectTypeName = value.AssemblyQualifiedName;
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

	public bool HasExplicitMessage => explicitMessage;

	public override string Message
	{
		get
		{
			if (!HasExplicitMessage)
			{
				return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_DefaultMessage"), new object[2]
				{
					base.Message,
					(metadataObjectTypeName != null) ? MetadataObjectType.Name : ""
				});
			}
			return base.Message;
		}
	}

	public MetadataException()
	{
		explicitMessage = false;
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	internal MetadataException(MetadataExceptionState state)
		: base(state.Message)
	{
		explicitMessage = state.ExplicitMessage;
		metadataObjectTypeName = state.MetadataObjectTypeName;
		serverStackTrace = state.ServerStackTrace;
		innerExceptionToStringed = state.InnerExceptionToStringed;
	}

	public MetadataException(Type metadataObjectType)
	{
		if (metadataObjectType == null)
		{
			throw new ArgumentNullException("metadataObjectType");
		}
		metadataObjectTypeName = metadataObjectType.AssemblyQualifiedName;
		explicitMessage = false;
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	public MetadataException(string message)
		: base(message)
	{
		if (string.IsNullOrEmpty(message))
		{
			explicitMessage = false;
		}
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	public MetadataException(string message, Type metadataObjectType)
		: base(message)
	{
		if (metadataObjectType == null)
		{
			throw new ArgumentNullException("metadataObjectType");
		}
		metadataObjectTypeName = metadataObjectType.AssemblyQualifiedName;
		if (string.IsNullOrEmpty(message))
		{
			explicitMessage = false;
		}
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	public MetadataException(string message, Exception inner)
		: base(message, inner)
	{
		if (string.IsNullOrEmpty(message))
		{
			explicitMessage = false;
		}
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	public MetadataException(string message, Exception inner, Type metadataObjectType)
		: base(message, inner)
	{
		if (metadataObjectType == null)
		{
			throw new ArgumentNullException("metadataObjectType");
		}
		metadataObjectTypeName = metadataObjectType.AssemblyQualifiedName;
		if (string.IsNullOrEmpty(message))
		{
			explicitMessage = false;
		}
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	protected MetadataException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		metadataObjectTypeName = info.GetString("metadataObjectTypeName");
		explicitMessage = info.GetBoolean("explicitMessage");
		serverStackTrace = info.GetString("serverStackTrace");
		serverStackTrace = ((serverStackTrace.Length == 0) ? null : serverStackTrace);
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		base.GetObjectData(info, context);
		info.AddValue("metadataObjectTypeName", metadataObjectTypeName);
		info.AddValue("explicitMessage", explicitMessage);
		info.AddValue("serverStackTrace", (serverStackTrace != null) ? serverStackTrace : string.Empty);
	}

	internal virtual void FillState(MetadataExceptionState state)
	{
		state.ExplicitMessage = explicitMessage;
		state.MetadataObjectTypeName = metadataObjectTypeName;
		state.Message = Message;
		state.ServerStackTrace = StackTrace;
		state.InnerExceptionToStringed = ((base.InnerException != null) ? base.InnerException.ToString() : null);
		state.InnerExceptionTypeFullName = ((base.InnerException != null) ? base.InnerException.GetType().FullName : null);
	}

	public override string ToString()
	{
		string text = ((innerExceptionToStringed != null) ? string.Format(CultureInfo.CurrentCulture, "Server side exception: {0}", new object[1] { innerExceptionToStringed }) : string.Empty);
		if (!HasExplicitMessage)
		{
			string text2 = Message + "\n(Exception thrown by MetadataObject of Type '" + MetadataObjectType.Name + "')";
			text2 = text2 + "\nStack Trace: " + StackTrace + "\n";
			if (base.InnerException != null)
			{
				text2 += "\n------------------------\n";
				text2 += "Inner Exception: \n";
				text2 = text2 + base.InnerException.ToString() + "\n";
			}
			text2 += "\n------------------------\n";
			return text2 + text;
		}
		return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_Concatenator"), new object[2]
		{
			base.ToString(),
			text
		});
	}

	protected void LogEvent()
	{
	}
}
