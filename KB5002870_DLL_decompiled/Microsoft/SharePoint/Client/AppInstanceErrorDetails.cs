using System;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.AppInstanceErrorDetails", ServerTypeId = "{e1ee83cd-b0a5-4f57-a10c-5bcc11eb1c69}")]
public class AppInstanceErrorDetails : ClientObject
{
	[Remote]
	public Guid CorrelationId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CorrelationId");
			return (Guid)((ClientObject)this).ObjectData.Properties["CorrelationId"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["CorrelationId"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "CorrelationId", (object)value));
			}
		}
	}

	[Remote]
	public string ErrorDetail
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ErrorDetail");
			return (string)((ClientObject)this).ObjectData.Properties["ErrorDetail"];
		}
	}

	[Remote]
	public AppInstanceErrorType ErrorType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ErrorType");
			return (AppInstanceErrorType)((ClientObject)this).ObjectData.Properties["ErrorType"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["ErrorType"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "ErrorType", (object)value));
			}
		}
	}

	[Remote]
	public string ErrorTypeName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ErrorTypeName");
			return (string)((ClientObject)this).ObjectData.Properties["ErrorTypeName"];
		}
	}

	[Remote]
	public string ExceptionMessage
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ExceptionMessage");
			return (string)((ClientObject)this).ObjectData.Properties["ExceptionMessage"];
		}
	}

	[Remote]
	public AppInstanceErrorSource Source
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Source");
			return (AppInstanceErrorSource)((ClientObject)this).ObjectData.Properties["Source"];
		}
		set
		{
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected O, but got Unknown
			((ClientObject)this).ObjectData.Properties["Source"] = value;
			if (((ClientObject)this).Context != null)
			{
				((ClientObject)this).Context.AddQuery((ClientAction)new ClientActionSetProperty((ClientObject)(object)this, "Source", (object)value));
			}
		}
	}

	[Remote]
	public string SourceName
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SourceName");
			return (string)((ClientObject)this).ObjectData.Properties["SourceName"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AppInstanceErrorDetails(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "CorrelationId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CorrelationId"] = reader.ReadGuid();
			break;
		case "ErrorDetail":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ErrorDetail"] = reader.ReadString();
			break;
		case "ErrorType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ErrorType"] = reader.ReadEnum<AppInstanceErrorType>();
			break;
		case "ErrorTypeName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ErrorTypeName"] = reader.ReadString();
			break;
		case "ExceptionMessage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ExceptionMessage"] = reader.ReadString();
			break;
		case "Source":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Source"] = reader.ReadEnum<AppInstanceErrorSource>();
			break;
		case "SourceName":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SourceName"] = reader.ReadString();
			break;
		}
		return flag;
	}
}
