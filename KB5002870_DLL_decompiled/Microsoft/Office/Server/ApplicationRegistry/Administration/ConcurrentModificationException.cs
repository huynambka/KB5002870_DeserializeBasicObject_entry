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
public class ConcurrentModificationException : MetadataException
{
	private uint metadataObjectId;

	public uint MetadataObjectId
	{
		get
		{
			return metadataObjectId;
		}
		set
		{
			metadataObjectId = value;
		}
	}

	public override string Message
	{
		get
		{
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : StringResourceManager.GetString((LocStringId)8720));
				return string.Format(CultureInfo.CurrentCulture, StringResourceManager.GetString((LocStringId)8625), new object[2] { text, MetadataObjectId });
			}
			return base.Message;
		}
	}

	public ConcurrentModificationException()
	{
		if (GetType().Equals(typeof(ConcurrentModificationException)))
		{
			LogEvent();
		}
	}

	public ConcurrentModificationException(uint metadataObjectId, Type metadataObjectType)
		: base(metadataObjectType)
	{
		if (GetType().Equals(typeof(ConcurrentModificationException)))
		{
			LogEvent();
		}
	}

	public ConcurrentModificationException(string message)
		: base(message)
	{
		if (GetType().Equals(typeof(ConcurrentModificationException)))
		{
			LogEvent();
		}
	}

	public ConcurrentModificationException(string message, uint metadataObjectId, Type metadataObjectType)
		: base(message, metadataObjectType)
	{
		if (GetType().Equals(typeof(ConcurrentModificationException)))
		{
			LogEvent();
		}
	}

	public ConcurrentModificationException(string message, Exception inner)
		: base(message, inner)
	{
		if (GetType().Equals(typeof(ConcurrentModificationException)))
		{
			LogEvent();
		}
	}

	public ConcurrentModificationException(string message, Exception inner, uint metadataObjectId, Type metadataObjectType)
		: base(message, inner, metadataObjectType)
	{
		if (GetType().Equals(typeof(ConcurrentModificationException)))
		{
			LogEvent();
		}
	}

	protected ConcurrentModificationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		metadataObjectId = info.GetUInt32("metadataObjectId");
		if (GetType().Equals(typeof(ConcurrentModificationException)))
		{
			LogEvent();
		}
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	public override void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		base.GetObjectData(info, context);
		info.AddValue("metadataObjectId", metadataObjectId);
	}

	public override string ToString()
	{
		if (!base.HasExplicitMessage)
		{
			string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
			string text2 = "The " + text + " with Id '" + MetadataObjectId + "' was modified concurrently. Re-read the object from the database and retry the operation.";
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

	protected void Initialize(uint metadataObjectId, Type metadataObjectType)
	{
		if (metadataObjectId != 0)
		{
			MetadataObjectId = metadataObjectId;
		}
		if (metadataObjectType != null)
		{
			base.MetadataObjectType = metadataObjectType;
		}
	}
}
