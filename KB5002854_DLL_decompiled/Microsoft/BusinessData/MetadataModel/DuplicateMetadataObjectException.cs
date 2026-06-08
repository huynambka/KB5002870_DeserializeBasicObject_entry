using System;
using System.Globalization;
using System.Runtime.Serialization;
using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.BusinessData.MetadataModel;

[DataContract]
[Serializable]
public class DuplicateMetadataObjectException : InvalidMetadataObjectException
{
	public override string Message
	{
		get
		{
			if (!base.HasExplicitMessage)
			{
				string text = ((base.InvalidMetadataObject != null) ? base.InvalidMetadataObject.Id.ToString(CultureInfo.InvariantCulture) : ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.UnknownLiteral));
				string text2 = ((base.InvalidMetadataObject != null) ? base.InvalidMetadataObject.Name.ToString(CultureInfo.InvariantCulture) : ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.UnknownLiteral));
				string text3 = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.MetadataObjectLiteral));
				return string.Format(CultureInfo.CurrentCulture, ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.DuplicateMetadataObjectException), text3, text2, text, base.InvalidFieldName);
			}
			return base.Message;
		}
	}

	public DuplicateMetadataObjectException()
	{
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public DuplicateMetadataObjectException(IMetadataObject duplicateMetadataObject, string duplicateFieldName, IExceptionHelper exh)
		: base(duplicateMetadataObject, duplicateFieldName, exh)
	{
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public DuplicateMetadataObjectException(string message)
		: base(message)
	{
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public DuplicateMetadataObjectException(string message, IMetadataObject duplicateMetadataObject, string duplicateFieldName, IExceptionHelper exh)
		: base(message, duplicateMetadataObject, duplicateFieldName, exh)
	{
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public DuplicateMetadataObjectException(string message, Exception inner)
		: base(message, inner)
	{
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public DuplicateMetadataObjectException(string message, Exception inner, IMetadataObject duplicateMetadataObject, string duplicateFieldName, IExceptionHelper exh)
		: base(message, inner, duplicateMetadataObject, duplicateFieldName, exh)
	{
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	protected DuplicateMetadataObjectException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221258;
	}

	public override string ToString()
	{
		if (!base.HasExplicitMessage)
		{
			string text = ((base.InvalidMetadataObject != null) ? base.InvalidMetadataObject.Id.ToString(CultureInfo.InvariantCulture) : "<unknown>");
			string text2 = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
			string text3 = "The " + text2 + " with Id '" + text + "' has a value in Field '" + base.InvalidFieldName + "' that is duplicated.";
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
}
