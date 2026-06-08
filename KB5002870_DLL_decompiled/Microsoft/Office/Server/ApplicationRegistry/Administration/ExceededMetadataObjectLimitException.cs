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
public class ExceededMetadataObjectLimitException : MetadataException
{
	private int limit;

	public int Limit
	{
		get
		{
			return limit;
		}
		set
		{
			limit = value;
		}
	}

	public override string Message
	{
		get
		{
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : StringResourceManager.GetString((LocStringId)8720));
				return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8674), new object[1] { text });
			}
			return base.Message;
		}
	}

	public ExceededMetadataObjectLimitException()
	{
		if (GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
		{
			LogEvent();
		}
	}

	public ExceededMetadataObjectLimitException(Type metadataObjectType, int limit)
		: base(metadataObjectType)
	{
		this.limit = limit;
		if (GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
		{
			LogEvent();
		}
	}

	public ExceededMetadataObjectLimitException(string message)
		: base(message)
	{
		if (GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
		{
			LogEvent();
		}
	}

	public ExceededMetadataObjectLimitException(string message, Type metadataObjectType, int limit)
		: base(message, metadataObjectType)
	{
		this.limit = limit;
		if (GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
		{
			LogEvent();
		}
	}

	public ExceededMetadataObjectLimitException(string message, Exception inner)
		: base(message, inner)
	{
		if (GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
		{
			LogEvent();
		}
	}

	public ExceededMetadataObjectLimitException(string message, Exception inner, Type metadataObjectType, int limit)
		: base(message, inner, metadataObjectType)
	{
		this.limit = limit;
		if (GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
		{
			LogEvent();
		}
	}

	protected ExceededMetadataObjectLimitException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info != null)
		{
			limit = info.GetInt32("exceededMetadataObjectLimitId");
		}
		if (GetType().Equals(typeof(ExceededMetadataObjectLimitException)))
		{
			LogEvent();
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info?.AddValue("exceededMetadataObjectLimitId", limit);
	}

	public override string ToString()
	{
		if (!base.HasExplicitMessage)
		{
			string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
			string text2 = "<unknown>";
			string text3 = text + " exceeded an internal limit of '" + text2 + "'";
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
