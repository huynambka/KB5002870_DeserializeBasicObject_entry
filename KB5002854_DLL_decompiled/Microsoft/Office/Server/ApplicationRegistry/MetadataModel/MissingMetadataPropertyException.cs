using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class MissingMetadataPropertyException : MetadataException
{
	public MissingMetadataPropertyException()
	{
		if (GetType().Equals(typeof(MissingMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public MissingMetadataPropertyException(Type metadataObjectType)
		: base(metadataObjectType)
	{
		if (GetType().Equals(typeof(MissingMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public MissingMetadataPropertyException(string message)
		: base(message)
	{
		if (GetType().Equals(typeof(MissingMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public MissingMetadataPropertyException(string message, Type metadataObjectType)
		: base(message, metadataObjectType)
	{
		if (GetType().Equals(typeof(MissingMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public MissingMetadataPropertyException(string message, Exception inner)
		: base(message, inner)
	{
		if (GetType().Equals(typeof(MissingMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public MissingMetadataPropertyException(string message, Exception inner, Type metadataObjectType)
		: base(message, inner, metadataObjectType)
	{
		if (GetType().Equals(typeof(MissingMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	protected MissingMetadataPropertyException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (GetType().Equals(typeof(MissingMetadataPropertyException)))
		{
			LogEvent();
		}
	}
}
