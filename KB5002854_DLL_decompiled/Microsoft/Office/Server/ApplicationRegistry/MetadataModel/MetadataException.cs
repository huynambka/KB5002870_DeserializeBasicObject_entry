using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MetadataException : Exception
{
	private bool explicitMessage = true;

	private Type metadataObjectType;

	public Type MetadataObjectType
	{
		get
		{
			return metadataObjectType;
		}
		set
		{
			metadataObjectType = value;
		}
	}

	public bool HasExplicitMessage => explicitMessage;

	public override string Message
	{
		get
		{
			if (!HasExplicitMessage)
			{
				return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8718), new object[2]
				{
					base.Message,
					(metadataObjectType.Name != null) ? metadataObjectType.Name : ""
				});
			}
			return base.Message;
		}
	}

	public MetadataException()
	{
		metadataObjectType = null;
		explicitMessage = false;
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	public MetadataException(Type metadataObjectType)
	{
		this.metadataObjectType = metadataObjectType;
		explicitMessage = false;
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	public MetadataException(string message)
		: base(message)
	{
		metadataObjectType = null;
		if (message == null || message.Length == 0)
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
		this.metadataObjectType = metadataObjectType;
		if (message == null || message.Length == 0)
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
		metadataObjectType = null;
		if (message == null || message.Length == 0)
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
		this.metadataObjectType = metadataObjectType;
		if (message == null || message.Length == 0)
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
		if (info != null)
		{
			metadataObjectType = (Type)info.GetValue("metadataObjectTypeId", typeof(Type));
			explicitMessage = info.GetBoolean("metedataMessageId");
		}
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		if (info != null)
		{
			info.AddValue("metadataObjectTypeId", metadataObjectType);
			info.AddValue("metedataMessageId", explicitMessage);
		}
	}

	public override string ToString()
	{
		if (!HasExplicitMessage)
		{
			string text = Message + "\n(Exception thrown by MetadataObject of Type '" + metadataObjectType.Name + "')";
			text = text + "\nStack Trace: " + StackTrace + "\n";
			if (base.InnerException != null)
			{
				text += "\n------------------------\n";
				text += "Inner Exception: \n";
				text = text + base.InnerException.ToString() + "\n";
			}
			return text;
		}
		return base.ToString();
	}

	protected void LogEvent()
	{
		ULSEvent.eventSpsBdcMetadataException.Send(AppDomain.CurrentDomain.FriendlyName, Message);
	}
}
