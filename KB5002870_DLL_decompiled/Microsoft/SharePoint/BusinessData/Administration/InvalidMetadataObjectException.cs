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
public class InvalidMetadataObjectException : MetadataException
{
	private string invalidFieldName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");

	private uint invalidMetadataObjectId;

	private string invalidMetadataObjectName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");

	internal override MetadataExceptionState State
	{
		get
		{
			InvalidMetadataObjectExceptionState invalidMetadataObjectExceptionState = new InvalidMetadataObjectExceptionState();
			FillState(invalidMetadataObjectExceptionState);
			return invalidMetadataObjectExceptionState;
		}
	}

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

	public uint InvalidMetadataObjectId
	{
		get
		{
			return invalidMetadataObjectId;
		}
		set
		{
			invalidMetadataObjectId = value;
		}
	}

	public string InvalidMetadataObjectName
	{
		get
		{
			return invalidMetadataObjectName;
		}
		set
		{
			invalidMetadataObjectName = value;
		}
	}

	public override string Message
	{
		get
		{
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
				return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_InvalidMetadataObjectException_DefaultMessage"), text, InvalidMetadataObjectName, InvalidMetadataObjectId, InvalidFieldName);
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

	internal InvalidMetadataObjectException(InvalidMetadataObjectExceptionState state)
		: base(state)
	{
		invalidFieldName = state.InvalidFieldName;
		invalidMetadataObjectId = state.InvalidMetadataObjectId;
		invalidMetadataObjectName = state.InvalidMetadataObjectName;
	}

	public InvalidMetadataObjectException(uint invalidMetadataObjectId, string invalidMetadataObjectName, string invalidFieldName, Type metadataObjectType)
		: base(metadataObjectType)
	{
		Initialize(invalidMetadataObjectId, invalidMetadataObjectName, invalidFieldName, metadataObjectType);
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

	public InvalidMetadataObjectException(string message, uint invalidMetadataObjectId, string invalidMetadataObjectName, string invalidFieldName, Type metadataObjectType)
		: base(message, metadataObjectType)
	{
		Initialize(invalidMetadataObjectId, invalidMetadataObjectName, invalidFieldName, metadataObjectType);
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

	public InvalidMetadataObjectException(string message, Exception inner, uint invalidMetadataObjectId, string invalidMetadataObjectName, string invalidFieldName, Type metadataObjectType)
		: base(message, inner, metadataObjectType)
	{
		Initialize(invalidMetadataObjectId, invalidMetadataObjectName, invalidFieldName, metadataObjectType);
		if (GetType().Equals(typeof(InvalidMetadataObjectException)))
		{
			LogEvent();
		}
	}

	protected InvalidMetadataObjectException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		invalidMetadataObjectId = info.GetUInt32("invalidMetadataObjectId");
		invalidMetadataObjectName = info.GetString("invalidMetadataObjectName");
		invalidFieldName = info.GetString("invalidFieldName");
		if (GetType().Equals(typeof(InvalidMetadataObjectException)))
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
		info.AddValue("invalidMetadataObjectId", invalidMetadataObjectId);
		info.AddValue("invalidMetadataObjectName", invalidMetadataObjectName);
		info.AddValue("invalidFieldName", invalidFieldName);
	}

	internal override void FillState(MetadataExceptionState state)
	{
		InvalidMetadataObjectExceptionState invalidMetadataObjectExceptionState = state as InvalidMetadataObjectExceptionState;
		base.FillState(invalidMetadataObjectExceptionState);
		invalidMetadataObjectExceptionState.InvalidFieldName = invalidFieldName;
		invalidMetadataObjectExceptionState.InvalidMetadataObjectId = invalidMetadataObjectId;
		invalidMetadataObjectExceptionState.InvalidMetadataObjectName = invalidMetadataObjectName;
	}

	public override string ToString()
	{
		if (!base.HasExplicitMessage)
		{
			string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
			string text2 = "The " + text + " with Name '" + invalidMetadataObjectName + "' and Id '" + invalidMetadataObjectId + "' has an invalid value in Field '" + InvalidFieldName + "'.";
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

	protected void Initialize(uint invalidMetadataObjectIdParameter, string invalidMetadataObjectNameParameter, string invalidFieldNameParameter, Type metadataObjectType)
	{
		if (invalidMetadataObjectIdParameter != 0)
		{
			InvalidMetadataObjectId = invalidMetadataObjectIdParameter;
		}
		if (!string.IsNullOrEmpty(invalidFieldNameParameter))
		{
			InvalidFieldName = invalidFieldNameParameter;
		}
		if (!string.IsNullOrEmpty(invalidMetadataObjectNameParameter))
		{
			InvalidMetadataObjectName = invalidMetadataObjectNameParameter;
		}
		if (metadataObjectType != null)
		{
			base.MetadataObjectType = metadataObjectType;
		}
	}
}
