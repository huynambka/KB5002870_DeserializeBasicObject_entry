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
public class ConcurrentModificationException : MetadataException
{
	private uint metadataObjectId;

	internal override MetadataExceptionState State
	{
		get
		{
			ConcurrentModificationExceptionState concurrentModificationExceptionState = new ConcurrentModificationExceptionState();
			FillState(concurrentModificationExceptionState);
			return concurrentModificationExceptionState;
		}
	}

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
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
				return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_ConcurrentMetadataObjectException_DefaultMessage"), new object[2] { text, MetadataObjectId });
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

	internal ConcurrentModificationException(ConcurrentModificationExceptionState state)
		: base(state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		metadataObjectId = state.MetadataObjectId;
	}

	public ConcurrentModificationException(uint metadataObjectId, Type metadataObjectType)
		: base(metadataObjectType)
	{
		this.metadataObjectId = metadataObjectId;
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
		this.metadataObjectId = metadataObjectId;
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
		this.metadataObjectId = metadataObjectId;
		if (GetType().Equals(typeof(ConcurrentModificationException)))
		{
			LogEvent();
		}
	}

	protected ConcurrentModificationException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		metadataObjectId = info.GetUInt32("metadataObjectId");
		if (GetType().Equals(typeof(ConcurrentModificationException)))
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
		info.AddValue("metadataObjectId", metadataObjectId);
	}

	internal override void FillState(MetadataExceptionState state)
	{
		ConcurrentModificationExceptionState concurrentModificationExceptionState = state as ConcurrentModificationExceptionState;
		base.FillState(concurrentModificationExceptionState);
		concurrentModificationExceptionState.MetadataObjectId = metadataObjectId;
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

	protected void Initialize(uint metadataObjectIdParameter, Type metadataObjectTypeParameter)
	{
		if (metadataObjectIdParameter != 0)
		{
			MetadataObjectId = metadataObjectIdParameter;
		}
		if (metadataObjectTypeParameter != null)
		{
			base.MetadataObjectType = metadataObjectTypeParameter;
		}
	}
}
