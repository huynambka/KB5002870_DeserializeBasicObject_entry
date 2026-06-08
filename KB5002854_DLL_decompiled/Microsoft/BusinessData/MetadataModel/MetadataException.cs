using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.BusinessData.MetadataModel;

[Serializable]
public class MetadataException : BdcException
{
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

	public override string Message
	{
		get
		{
			if (!base.HasExplicitMessage && ExceptionHelper != null)
			{
				return string.Format(CultureInfo.CurrentCulture, ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.GenericMetadataObjectException), new object[2]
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
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	public MetadataException(Type metadataObjectType, IExceptionHelper exh)
		: base(exh)
	{
		this.metadataObjectType = metadataObjectType;
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	public MetadataException(string message)
		: base(message)
	{
		metadataObjectType = null;
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	public MetadataException(string message, Type metadataObjectType, IExceptionHelper exh)
		: base(message, exh)
	{
		this.metadataObjectType = metadataObjectType;
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	public MetadataException(string message, Exception inner)
		: base(message, inner)
	{
		metadataObjectType = null;
		if (GetType().Equals(typeof(MetadataException)))
		{
			LogEvent();
		}
	}

	public MetadataException(string message, Exception inner, Type metadataObjectType, IExceptionHelper exh)
		: base(message, inner, exh)
	{
		this.metadataObjectType = metadataObjectType;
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
		info?.AddValue("metadataObjectTypeId", metadataObjectType);
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221253;
	}

	public override string ToString()
	{
		if (!base.HasExplicitMessage)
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

	internal void LogEvent()
	{
		if (ExceptionHelper != null)
		{
			ExceptionHelper.LogEvent(Message);
		}
	}
}
