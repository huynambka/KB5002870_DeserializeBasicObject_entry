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
public class MetadataObjectNotFoundException : MetadataException
{
	private string searchCriteria = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");

	internal override MetadataExceptionState State
	{
		get
		{
			MetadataObjectNotFoundExceptionState metadataObjectNotFoundExceptionState = new MetadataObjectNotFoundExceptionState();
			FillState(metadataObjectNotFoundExceptionState);
			return metadataObjectNotFoundExceptionState;
		}
	}

	public string SearchCriteria
	{
		get
		{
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
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
				return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_MetadataObjectNotFoundException_DefaultMessage"), new object[2] { text, SearchCriteria });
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

	internal MetadataObjectNotFoundException(MetadataObjectNotFoundExceptionState state)
		: base(state)
	{
		searchCriteria = state.SearchCriteria;
	}

	public MetadataObjectNotFoundException(Type metadataObjectType, string searchCriteria)
		: base(metadataObjectType)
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

	public MetadataObjectNotFoundException(string message, Type metadataObjectType, string searchCriteria)
		: base(message, metadataObjectType)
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

	public MetadataObjectNotFoundException(string message, Exception inner, Type metadataObjectType, string searchCriteria)
		: base(message, inner, metadataObjectType)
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
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		searchCriteria = info.GetString("searchCriteria");
		if (GetType().Equals(typeof(MetadataObjectNotFoundException)))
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
		info.AddValue("searchCriteria", searchCriteria);
	}

	internal override void FillState(MetadataExceptionState state)
	{
		MetadataObjectNotFoundExceptionState metadataObjectNotFoundExceptionState = state as MetadataObjectNotFoundExceptionState;
		base.FillState(metadataObjectNotFoundExceptionState);
		metadataObjectNotFoundExceptionState.SearchCriteria = searchCriteria;
	}

	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	public override string ToString()
	{
		string text = ((base.ServerStackTrace != null) ? string.Format(CultureInfo.CurrentCulture, "Server stack trace: {0}", new object[1] { base.ServerStackTrace }) : string.Empty);
		if (!base.HasExplicitMessage)
		{
			string text2 = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
			string text3 = text2 + " could not be found by " + searchCriteria;
			text3 = text3 + "\nStack Trace: " + StackTrace + "\n";
			if (base.InnerException != null)
			{
				text3 += "\n------------------------\n";
				text3 += "Inner Exception: \n";
				text3 = text3 + base.InnerException.ToString() + "\n";
			}
			text3 += "\n------------------------\n";
			return text3 + text;
		}
		return base.ToString();
	}
}
