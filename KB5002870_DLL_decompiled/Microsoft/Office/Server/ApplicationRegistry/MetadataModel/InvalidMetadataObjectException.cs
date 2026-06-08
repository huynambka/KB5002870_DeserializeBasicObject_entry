using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidMetadataObjectException : MetadataException
{
	private string invalidFieldName = StringResourceManager.GetString((LocStringId)8719);

	private MetadataObject invalidMetadataObject;

	public string InvalidFieldName
	{
		get
		{
			return invalidFieldName;
		}
		set
		{
			invalidFieldName = value;
		}
	}

	public MetadataObject InvalidMetadataObject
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
			if (!base.HasExplicitMessage)
			{
				string text = ((InvalidMetadataObject != null) ? InvalidMetadataObject.Id.ToString(CultureInfo.InvariantCulture) : StringResourceManager.GetString((LocStringId)8719));
				string text2 = ((InvalidMetadataObject != null) ? InvalidMetadataObject.Name.ToString(CultureInfo.InvariantCulture) : StringResourceManager.GetString((LocStringId)8719));
				string text3 = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : StringResourceManager.GetString((LocStringId)8720));
				return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8690), text3, text2, text, InvalidFieldName);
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

	public InvalidMetadataObjectException(MetadataObject invalidMetadataObject, string invalidFieldName)
		: base((Type)null)
	{
		Initialize(invalidMetadataObject, invalidFieldName);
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

	public InvalidMetadataObjectException(string message, MetadataObject invalidMetadataObject, string invalidFieldName)
		: base(message, (Type)null)
	{
		Initialize(invalidMetadataObject, invalidFieldName);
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

	public InvalidMetadataObjectException(string message, Exception inner, MetadataObject invalidMetadataObject, string invalidFieldName)
		: base(message, inner, null)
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

	protected void Initialize(MetadataObject invalidMetadataObject, string invalidFieldName)
	{
		if (invalidMetadataObject != null)
		{
			base.MetadataObjectType = invalidMetadataObject.GetType();
			InvalidMetadataObject = invalidMetadataObject;
		}
		if (invalidFieldName != null && invalidFieldName.Length != 0)
		{
			InvalidFieldName = invalidFieldName;
		}
	}
}
