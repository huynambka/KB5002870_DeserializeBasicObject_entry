using System;
using System.Runtime.Serialization;
using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.BusinessData.MetadataModel;

[DataContract]
[Serializable]
public class MissingMetadataPropertyException : MetadataException
{
	public MissingMetadataPropertyException()
	{
		if (GetType().Equals(typeof(MissingMetadataPropertyException)))
		{
			LogEvent();
		}
	}

	public MissingMetadataPropertyException(Type metadataObjectType, IExceptionHelper exh)
		: base(metadataObjectType, exh)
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

	public MissingMetadataPropertyException(string message, Type metadataObjectType, IExceptionHelper exh)
		: base(message, metadataObjectType, exh)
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

	public MissingMetadataPropertyException(string message, Exception inner, Type metadataObjectType, IExceptionHelper exh)
		: base(message, inner, metadataObjectType, exh)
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

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221257;
	}
}
