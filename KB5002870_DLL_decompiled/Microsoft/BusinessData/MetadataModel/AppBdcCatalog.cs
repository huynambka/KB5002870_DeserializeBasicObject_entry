using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.BusinessData.MetadataModel;

[ScriptType("SP.BusinessData.AppBdcCatalog", ServerTypeId = "{8d36b2b8-5b9a-49a8-892b-5e9539faf4e8}")]
public sealed class AppBdcCatalog : ClientObject
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public AppBdcCatalog(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public Entity GetEntity(string @namespace, string name)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (@namespace == null)
			{
				throw ClientUtility.CreateArgumentNullException("namespace");
			}
			if (@namespace != null && @namespace.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("namespace");
			}
			if (name == null)
			{
				throw ClientUtility.CreateArgumentNullException("name");
			}
			if (name != null && name.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("name");
			}
		}
		return new Entity(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetEntity", new object[2] { @namespace, name }));
	}

	[Remote]
	public ClientResult<string> GetLobSystemProperty(string lobSystemName, string propertyName)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (lobSystemName == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemName");
			}
			if (lobSystemName != null && lobSystemName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("lobSystemName");
			}
			if (propertyName == null)
			{
				throw ClientUtility.CreateArgumentNullException("propertyName");
			}
			if (propertyName != null && propertyName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("propertyName");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetLobSystemProperty", new object[2] { lobSystemName, propertyName });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void SetLobSystemProperty(string lobSystemName, string propertyName, string propertyValue)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (lobSystemName == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemName");
			}
			if (lobSystemName != null && lobSystemName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("lobSystemName");
			}
			if (propertyName == null)
			{
				throw ClientUtility.CreateArgumentNullException("propertyName");
			}
			if (propertyName != null && propertyName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("propertyName");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetLobSystemProperty", new object[3] { lobSystemName, propertyName, propertyValue });
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<string> GetLobSystemInstanceProperty(string lobSystemName, string lobSystemInstanceName, string propertyName)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (lobSystemName == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemName");
			}
			if (lobSystemName != null && lobSystemName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("lobSystemName");
			}
			if (lobSystemInstanceName == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstanceName");
			}
			if (lobSystemInstanceName != null && lobSystemInstanceName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("lobSystemInstanceName");
			}
			if (propertyName == null)
			{
				throw ClientUtility.CreateArgumentNullException("propertyName");
			}
			if (propertyName != null && propertyName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("propertyName");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetLobSystemInstanceProperty", new object[3] { lobSystemName, lobSystemInstanceName, propertyName });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void SetLobSystemInstanceProperty(string lobSystemName, string lobSystemInstanceName, string propertyName, string propertyValue)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (lobSystemName == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemName");
			}
			if (lobSystemName != null && lobSystemName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("lobSystemName");
			}
			if (lobSystemInstanceName == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstanceName");
			}
			if (lobSystemInstanceName != null && lobSystemInstanceName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("lobSystemInstanceName");
			}
			if (propertyName == null)
			{
				throw ClientUtility.CreateArgumentNullException("propertyName");
			}
			if (propertyName != null && propertyName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("propertyName");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetLobSystemInstanceProperty", new object[4] { lobSystemName, lobSystemInstanceName, propertyName, propertyValue });
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<string> GetConnectionId(string lobSystemName, string lobSystemInstanceName)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (lobSystemName == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemName");
			}
			if (lobSystemName != null && lobSystemName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("lobSystemName");
			}
			if (lobSystemInstanceName == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstanceName");
			}
			if (lobSystemInstanceName != null && lobSystemInstanceName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("lobSystemInstanceName");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetConnectionId", new object[2] { lobSystemName, lobSystemInstanceName });
		context.AddQuery(val);
		ClientResult<string> val2 = new ClientResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public void SetConnectionId(string lobSystemName, string lobSystemInstanceName, string connectionId)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (lobSystemName == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemName");
			}
			if (lobSystemName != null && lobSystemName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("lobSystemName");
			}
			if (lobSystemInstanceName == null)
			{
				throw ClientUtility.CreateArgumentNullException("lobSystemInstanceName");
			}
			if (lobSystemInstanceName != null && lobSystemInstanceName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("lobSystemInstanceName");
			}
			if (connectionId == null)
			{
				throw ClientUtility.CreateArgumentNullException("connectionId");
			}
			if (connectionId != null && connectionId.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("connectionId");
			}
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetConnectionId", new object[3] { lobSystemName, lobSystemInstanceName, connectionId });
		context.AddQuery(val);
	}

	[Remote]
	public ClientArrayResult<string> GetPermissibleConnections()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "GetPermissibleConnections", (object[])null);
		context.AddQuery(val);
		ClientArrayResult<string> val2 = new ClientArrayResult<string>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}
}
