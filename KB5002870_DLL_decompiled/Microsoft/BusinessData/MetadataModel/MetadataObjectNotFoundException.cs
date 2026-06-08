using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure;

namespace Microsoft.BusinessData.MetadataModel;

[DataContract]
[Serializable]
public class MetadataObjectNotFoundException : MetadataException
{
	[DataMember]
	private string searchCriteria = "";

	public string SearchCriteria
	{
		get
		{
			if (string.IsNullOrEmpty(searchCriteria) && ExceptionHelper != null)
			{
				searchCriteria = ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.UnknownLiteral);
			}
			return searchCriteria;
		}
		set
		{
			searchCriteria = value;
		}
	}

	public override string Message
	{
		get
		{
			if (!base.HasExplicitMessage && ExceptionHelper != null)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.MetadataObjectLiteral));
				return string.Format(CultureInfo.CurrentCulture, ExceptionHelper.GetLocalizedMessage(StandardExceptionMessageTags.MetadataObjectNotFoundException), new object[2] { text, SearchCriteria });
			}
			return base.Message;
		}
	}

	public MetadataObjectNotFoundException()
	{
		if (GetType().Equals(typeof(MetadataObjectNotFoundException)))
		{
			LogEvent();
		}
	}

	public MetadataObjectNotFoundException(Type metadataObjectType, string searchCriteria, IExceptionHelper exh)
		: base(metadataObjectType, exh)
	{
		this.searchCriteria = searchCriteria;
		if (GetType().Equals(typeof(MetadataObjectNotFoundException)))
		{
			LogEvent();
		}
	}

	public MetadataObjectNotFoundException(string message)
		: base(message)
	{
		if (GetType().Equals(typeof(MetadataObjectNotFoundException)))
		{
			LogEvent();
		}
	}

	public MetadataObjectNotFoundException(string message, Type metadataObjectType, string searchCriteria, IExceptionHelper exh)
		: base(message, metadataObjectType, exh)
	{
		this.searchCriteria = searchCriteria;
		if (GetType().Equals(typeof(MetadataObjectNotFoundException)))
		{
			LogEvent();
		}
	}

	public MetadataObjectNotFoundException(string message, Exception inner)
		: base(message, inner)
	{
		if (GetType().Equals(typeof(MetadataObjectNotFoundException)))
		{
			LogEvent();
		}
	}

	public MetadataObjectNotFoundException(string message, Exception inner, Type metadataObjectType, string searchCriteria, IExceptionHelper exh)
		: base(message, inner, metadataObjectType, exh)
	{
		this.searchCriteria = searchCriteria;
		if (GetType().Equals(typeof(MetadataObjectNotFoundException)))
		{
			LogEvent();
		}
	}

	protected MetadataObjectNotFoundException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			searchCriteria = info.GetString("metadataObjectNotFoundSearchCriteriaId");
		}
		if (GetType().Equals(typeof(MetadataObjectNotFoundException)))
		{
			LogEvent();
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info?.AddValue("metadataObjectNotFoundSearchCriteriaId", searchCriteria);
	}

	internal override void SetHResultOfException()
	{
		base.HResult = -2147221256;
	}

	public override string ToString()
	{
		if (!base.HasExplicitMessage)
		{
			string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
			string text2 = text + " could not be found by " + searchCriteria;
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
