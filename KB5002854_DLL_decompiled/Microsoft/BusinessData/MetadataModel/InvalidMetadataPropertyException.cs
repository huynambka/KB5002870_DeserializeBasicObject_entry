using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.BusinessData.MetadataModel;

[DataContract]
[Serializable]
public class InvalidMetadataPropertyException : MetadataException
{
	[DataMember]
	private string invalidPropertyName = "";

	[DataMember]
	private string metadataObjectName = "";

	public string InvalidPropertyName
	{
		get
		{
			if (string.IsNullOrEmpty(invalidPropertyName) && ExceptionHelper != null)
			{
				invalidPropertyName = ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.UnknownLiteral);
			}
			return invalidPropertyName;
		}
		set
		{
			invalidPropertyName = value;
		}
	}

	public string MetadataObjectName
	{
		get
		{
			if (string.IsNullOrEmpty(metadataObjectName) && ExceptionHelper != null)
			{
				metadataObjectName = ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.UnknownLiteral);
			}
			return metadataObjectName;
		}
		set
		{
			metadataObjectName = value;
		}
	}

	public override string Message
	{
		get
		{
			if (!base.HasExplicitMessage && ExceptionHelper != null)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.MetadataObjectLiteral));
				return string.Format(CultureInfo.CurrentCulture, ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.InvalidMetadataObjectPropertyException), new object[3] { MetadataObjectName, text, InvalidPropertyName });
			}
			return base.Message;
		}
	}

	public InvalidMetadataPropertyException()
	{
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataPropertyException(Type metadataObjectType, IExceptionHelper exh)
		: base(metadataObjectType, exh)
	{
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataPropertyException(string invalidPropertyName, string metadataObjectName, Type metadataObjectType, IExceptionHelper exh)
		: base(metadataObjectType, exh)
	{
		this.invalidPropertyName = ((invalidPropertyName != null) ? invalidPropertyName : "");
		this.metadataObjectName = ((metadataObjectName != null) ? metadataObjectName : "");
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataPropertyException(string message)
		: base(message)
	{
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataPropertyException(string message, string invalidPropertyName, string metadataObjectName, Type metadataObjectType, IExceptionHelper exh)
		: base(message, metadataObjectType, exh)
	{
		this.invalidPropertyName = ((invalidPropertyName != null) ? invalidPropertyName : "");
		this.metadataObjectName = ((metadataObjectName != null) ? metadataObjectName : "");
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataPropertyException(string message, Exception inner)
		: base(message, inner)
	{
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataPropertyException(string message, Exception inner, string invalidPropertyName, string metadataObjectName, Type metadataObjectType, IExceptionHelper exh)
		: base(message, inner, metadataObjectType, exh)
	{
		this.invalidPropertyName = ((invalidPropertyName != null) ? invalidPropertyName : "");
		this.metadataObjectName = ((metadataObjectName != null) ? metadataObjectName : "");
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	protected InvalidMetadataPropertyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			invalidPropertyName = info.GetString("invalidPropertyName");
			metadataObjectName = info.GetString("metadataObjectName");
		}
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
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
			info.AddValue("invalidPropertyName", invalidPropertyName);
			info.AddValue("metadataObjectName", metadataObjectName);
		}
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221255;
	}

	public override string ToString()
	{
		if (!base.HasExplicitMessage && ExceptionHelper != null)
		{
			string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.MetadataObjectLiteral));
			string text2 = string.Format(CultureInfo.CurrentCulture, ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.InvalidMetadataObjectPropertyException), new object[3] { MetadataObjectName, text, InvalidPropertyName });
			text2 = text2 + "\nStack Trace: " + StackTrace + "\n";
			if (base.InnerException != null)
			{
				text2 += "\n------------------------\n";
				text2 += "Inner Exception: \n";
				text2 = text2 + base.InnerException.ToString() + "\n";
			}
			return text2;
		}
		return base.ToString();
	}
}
