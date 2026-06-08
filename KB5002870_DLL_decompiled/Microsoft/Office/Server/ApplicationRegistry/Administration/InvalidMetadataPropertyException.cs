using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Administration;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InvalidMetadataPropertyException : MetadataException
{
	private string invalidPropertyName = StringResourceManager.GetString((LocStringId)8719);

	private string metadataObjectName = StringResourceManager.GetString((LocStringId)8719);

	public string InvalidPropertyName
	{
		get
		{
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
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : StringResourceManager.GetString((LocStringId)8720));
				return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8691), new object[3] { MetadataObjectName, text, InvalidPropertyName });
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

	public InvalidMetadataPropertyException(Type metadataObjectType)
		: base(metadataObjectType)
	{
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public InvalidMetadataPropertyException(string invalidPropertyName, string metadataObjectName, Type metadataObjectType)
		: base(metadataObjectType)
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

	public InvalidMetadataPropertyException(string message, string invalidPropertyName, string metadataObjectName, Type metadataObjectType)
		: base(message, metadataObjectType)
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

	public InvalidMetadataPropertyException(string message, Exception inner, string invalidPropertyName, string metadataObjectName, Type metadataObjectType)
		: base(message, inner, metadataObjectType)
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
		invalidPropertyName = info.GetString("invalidPropertyName");
		metadataObjectName = info.GetString("metadataObjectName");
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("invalidPropertyName", invalidPropertyName);
		info.AddValue("metadataObjectName", metadataObjectName);
	}

	public override string ToString()
	{
		if (!base.HasExplicitMessage)
		{
			string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : StringResourceManager.GetString((LocStringId)8720));
			string text2 = string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8691), new object[3] { MetadataObjectName, text, InvalidPropertyName });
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
