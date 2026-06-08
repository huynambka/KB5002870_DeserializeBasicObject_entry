using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.BusinessData.MetadataModel;

[Serializable]
public class InvalidMetadataObjectException : MetadataException
{
	private string invalidFieldName = "";

	private IMetadataObject invalidMetadataObject;

	public string InvalidFieldName
	{
		get
		{
			if (string.IsNullOrEmpty(invalidFieldName) && ExceptionHelper != null)
			{
				invalidFieldName = ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.UnknownLiteral);
			}
			return invalidFieldName;
		}
		set
		{
			invalidFieldName = value;
		}
	}

	public IMetadataObject InvalidMetadataObject
	{
		get
		{
			return invalidMetadataObject;
		}
		set
		{
			invalidMetadataObject = value;
		}
	}

	public override string Message
	{
		get
		{
			if (!base.HasExplicitMessage && ExceptionHelper != null)
			{
				string text = ((InvalidMetadataObject != null) ? InvalidMetadataObject.Id.ToString(CultureInfo.InvariantCulture) : ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.UnknownLiteral));
				string text2 = ((InvalidMetadataObject != null) ? InvalidMetadataObject.Name.ToString(CultureInfo.InvariantCulture) : ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.UnknownLiteral));
				string text3 = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.MetadataObjectLiteral));
				return string.Format(CultureInfo.CurrentCulture, ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.InvalidMetadataObjectException), text3, text2, text, InvalidFieldName);
			}
			return base.Message;
		}
	}

	public InvalidMetadataObjectException()
	{
		if (GetType().Equals(typeof(InvalidMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataObjectException(IMetadataObject metadataObject, string fieldName, IExceptionHelper exh)
		: base(null, exh)
	{
		Initialize(metadataObject, fieldName);
		if (GetType().Equals(typeof(InvalidMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataObjectException(string message)
		: base(message)
	{
		if (GetType().Equals(typeof(InvalidMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataObjectException(string message, IMetadataObject metadataObject, string fieldName, IExceptionHelper exh)
		: base(message, null, exh)
	{
		Initialize(metadataObject, fieldName);
		if (GetType().Equals(typeof(InvalidMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataObjectException(string message, Exception inner)
		: base(message, inner)
	{
		if (GetType().Equals(typeof(InvalidMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataObjectException(string message, Exception inner, IMetadataObject invalidMetadataObject, string invalidFieldName, IExceptionHelper exh)
		: base(message, inner, null, exh)
	{
		Initialize(invalidMetadataObject, invalidFieldName);
		if (GetType().Equals(typeof(InvalidMetadataObjectException)))
		{
			LogEvent();
		}
	}

	protected InvalidMetadataObjectException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			invalidFieldName = info.GetString("invalidMetadataInvalidFieldId");
		}
		if (GetType().Equals(typeof(InvalidMetadataObjectException)))
		{
			LogEvent();
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info?.AddValue("invalidMetadataInvalidFieldId", invalidFieldName);
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221254;
	}

	public override string ToString()
	{
		if (!base.HasExplicitMessage)
		{
			string text = ((InvalidMetadataObject != null) ? InvalidMetadataObject.Id.ToString(CultureInfo.InvariantCulture) : "<unknown>");
			string text2 = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
			string text3 = "The " + text2 + " with Id '" + text + "' has an invalid value in Field '" + InvalidFieldName + "'.";
			text3 = text3 + "\nStack Trace: " + StackTrace + "\n";
			if (base.InnerException != null)
			{
				text3 += "\n------------------------\n";
				text3 += "Inner Exception: \n";
				text3 = text3 + base.InnerException.ToString() + "\n";
			}
			return text3;
		}
		return base.ToString();
	}

	protected void Initialize(IMetadataObject metadataObject, string fieldName)
	{
		if (metadataObject != null)
		{
			base.MetadataObjectType = metadataObject.GetType();
			InvalidMetadataObject = metadataObject;
		}
		if (!string.IsNullOrEmpty(fieldName))
		{
			InvalidFieldName = fieldName;
		}
	}
}
