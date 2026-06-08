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
public class DuplicateMetadataObjectException : MetadataException
{
	private string duplicateFieldName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");

	private string duplicateMetadataObjectName = Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_Unknown");

	internal override MetadataExceptionState State
	{
		get
		{
			DuplicateMetadataObjectExceptionState duplicateMetadataObjectExceptionState = new DuplicateMetadataObjectExceptionState();
			FillState(duplicateMetadataObjectExceptionState);
			return duplicateMetadataObjectExceptionState;
		}
	}

	public string DuplicateFieldName
	{
		get
		{
			return duplicateFieldName;
		}
		set
		{
			duplicateFieldName = value;
		}
	}

	public string DuplicateMetadataObjectName
	{
		get
		{
			return duplicateMetadataObjectName;
		}
		set
		{
			duplicateMetadataObjectName = value;
		}
	}

	public override string Message
	{
		get
		{
			if (!base.HasExplicitMessage)
			{
				string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : Resources.ResourceManager.GetString("ApplicationRegistry_MetadataException_MetadataObject"));
				return string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DuplicateMetadataObjectException_DefaultMessageAdmin"), new object[3] { text, DuplicateMetadataObjectName, DuplicateFieldName });
			}
			return base.Message;
		}
	}

	public DuplicateMetadataObjectException()
	{
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	internal DuplicateMetadataObjectException(DuplicateMetadataObjectExceptionState state)
		: base(state)
	{
		if (state == null)
		{
			throw new ArgumentNullException("state");
		}
		duplicateFieldName = state.DuplicateFieldName;
		duplicateMetadataObjectName = state.DuplicateMetadataObjectName;
	}

	public DuplicateMetadataObjectException(string DuplicateMetadataObjectName, string DuplicateFieldName, Type metadataObjectType)
		: base(metadataObjectType)
	{
		Initialize(DuplicateMetadataObjectName, DuplicateFieldName, metadataObjectType);
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public DuplicateMetadataObjectException(string message)
		: base(message)
	{
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public DuplicateMetadataObjectException(string message, string DuplicateMetadataObjectName, string DuplicateFieldName, Type metadataObjectType)
		: base(message, metadataObjectType)
	{
		Initialize(DuplicateMetadataObjectName, DuplicateFieldName, metadataObjectType);
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public DuplicateMetadataObjectException(string message, Exception inner)
		: base(message, inner)
	{
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	public DuplicateMetadataObjectException(string message, Exception inner, string DuplicateMetadataObjectName, string DuplicateFieldName, Type metadataObjectType)
		: base(message, inner, metadataObjectType)
	{
		Initialize(DuplicateMetadataObjectName, DuplicateFieldName, metadataObjectType);
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
		{
			LogEvent();
		}
	}

	protected DuplicateMetadataObjectException(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		DuplicateMetadataObjectName = info.GetString("DuplicateMetadataObjectName");
		DuplicateFieldName = info.GetString("DuplicateFieldName");
		if (GetType().Equals(typeof(DuplicateMetadataObjectException)))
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
		info.AddValue("DuplicateMetadataObjectName", DuplicateMetadataObjectName);
		info.AddValue("DuplicateFieldName", DuplicateFieldName);
	}

	internal override void FillState(MetadataExceptionState state)
	{
		DuplicateMetadataObjectExceptionState duplicateMetadataObjectExceptionState = state as DuplicateMetadataObjectExceptionState;
		base.FillState(duplicateMetadataObjectExceptionState);
		duplicateMetadataObjectExceptionState.DuplicateFieldName = duplicateFieldName;
		duplicateMetadataObjectExceptionState.DuplicateMetadataObjectName = duplicateMetadataObjectName;
	}

	[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
	public override string ToString()
	{
		if (!base.HasExplicitMessage)
		{
			string text = ((base.MetadataObjectType != null) ? base.MetadataObjectType.Name : "MetadataObject");
			string text2 = "The " + text + " with Name '" + DuplicateMetadataObjectName + "' has an Duplicate value in Field '" + DuplicateFieldName + "'.";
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

	protected void Initialize(string DuplicateMetadataObjectName, string DuplicateFieldName, Type metadataObjectType)
	{
		if (!string.IsNullOrEmpty(DuplicateFieldName))
		{
			this.DuplicateFieldName = DuplicateFieldName;
		}
		if (!string.IsNullOrEmpty(DuplicateMetadataObjectName))
		{
			this.DuplicateMetadataObjectName = DuplicateMetadataObjectName;
		}
		if (metadataObjectType != null)
		{
			base.MetadataObjectType = metadataObjectType;
		}
	}
}
