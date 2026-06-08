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
public class MetadataObjectNotFoundException : MetadataException
{
	private string searchCriteria = StringResourceManager.GetString((LocStringId)8719);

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
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : StringResourceManager.GetString((LocStringId)8720));
				return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8727), new object[2] { text, SearchCriteria });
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
