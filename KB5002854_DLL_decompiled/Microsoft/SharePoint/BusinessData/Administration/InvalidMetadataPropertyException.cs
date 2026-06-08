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
public class InvalidMetadataPropertyException : MetadataException
{
	private string storedInvalidPropertyName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");

	private string storedMetadataObjectName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");

	internal override MetadataExceptionState State
	{
		get
		{
			InvalidMetadataPropertyExceptionState invalidMetadataPropertyExceptionState = new InvalidMetadataPropertyExceptionState();
			FillState(invalidMetadataPropertyExceptionState);
			return invalidMetadataPropertyExceptionState;
		}
	}

	public string InvalidPropertyName
	{
		get
		{
			return storedInvalidPropertyName;
		}
		set
		{
			storedInvalidPropertyName = value;
		}
	}

	public string MetadataObjectName
	{
		get
		{
			return storedMetadataObjectName;
		}
		set
		{
			storedMetadataObjectName = value;
		}
	}

	public override string Message
	{
		get
		{
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
				return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InvalidMetadataPropertyException_DefaultMessage"), new object[3] { MetadataObjectName, text, InvalidPropertyName });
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

	internal InvalidMetadataPropertyException(InvalidMetadataPropertyExceptionState state)
		: base(state)
	{
		storedInvalidPropertyName = state.InvalidPropertyName;
		storedMetadataObjectName = state.MetadataObjectName;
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
		storedInvalidPropertyName = ((invalidPropertyName != null) ? invalidPropertyName : "");
		storedMetadataObjectName = ((metadataObjectName != null) ? metadataObjectName : "");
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
		storedInvalidPropertyName = ((invalidPropertyName != null) ? invalidPropertyName : "");
		storedMetadataObjectName = ((metadataObjectName != null) ? metadataObjectName : "");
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
		storedInvalidPropertyName = ((invalidPropertyName != null) ? invalidPropertyName : "");
		storedMetadataObjectName = ((metadataObjectName != null) ? metadataObjectName : "");
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	protected InvalidMetadataPropertyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		storedInvalidPropertyName = info.GetString("invalidPropertyName");
		storedMetadataObjectName = info.GetString("metadataObjectName");
		if (GetType().Equals(typeof(InvalidMetadataPropertyException)))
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
		info.AddValue("invalidPropertyName", storedInvalidPropertyName);
		info.AddValue("metadataObjectName", storedMetadataObjectName);
	}

	internal override void FillState(MetadataExceptionState state)
	{
		InvalidMetadataPropertyExceptionState invalidMetadataPropertyExceptionState = state as InvalidMetadataPropertyExceptionState;
		base.FillState(invalidMetadataPropertyExceptionState);
		invalidMetadataPropertyExceptionState.InvalidPropertyName = storedInvalidPropertyName;
		invalidMetadataPropertyExceptionState.MetadataObjectName = storedMetadataObjectName;
	}

	public override string ToString()
	{
		if (!base.HasExplicitMessage)
		{
			string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
			string text2 = string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InvalidMetadataPropertyException_DefaultMessage"), new object[3] { MetadataObjectName, text, InvalidPropertyName });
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
