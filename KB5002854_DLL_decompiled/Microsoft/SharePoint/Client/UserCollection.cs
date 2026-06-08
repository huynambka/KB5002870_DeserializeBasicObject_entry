using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.SharePoint.Client;

[ScriptType("SP.UserCollection", ServerTypeId = "{e090781e-8899-4672-9b3d-a78f49fad19d}")]
public class UserCollection : ClientObjectCollection<User>
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public UserCollection(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	[Remote]
	public User GetByLoginName(string loginName)
	{
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (loginName == null)
			{
				throw ClientUtility.CreateArgumentNullException("loginName");
			}
			if (loginName != null && loginName.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("loginName");
			}
			if (loginName != null && loginName.Length > 251)
			{
				throw ClientUtility.CreateArgumentException("loginName");
			}
		}
		Dictionary<string, User> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByLoginName", out var value))
		{
			dictionary = (Dictionary<string, User>)value;
		}
		else
		{
			dictionary = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByLoginName"] = dictionary;
		}
		User value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(loginName, out value2))
		{
			return value2;
		}
		value2 = new User(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByLoginName", new object[1] { loginName }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[loginName] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}

	[Remote]
	public User GetById(int id)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new User(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetById", new object[1] { id }));
	}

	[Remote]
	public User GetByEmail(string emailAddress)
	{
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (emailAddress == null)
			{
				throw ClientUtility.CreateArgumentNullException("emailAddress");
			}
			if (emailAddress != null && emailAddress.Length == 0)
			{
				throw ClientUtility.CreateArgumentException("emailAddress");
			}
			if (emailAddress != null && emailAddress.Length > 255)
			{
				throw ClientUtility.CreateArgumentException("emailAddress");
			}
		}
		Dictionary<string, User> dictionary;
		if (((ClientObject)this).ObjectData.MethodReturnObjects.TryGetValue("GetByEmail", out var value))
		{
			dictionary = (Dictionary<string, User>)value;
		}
		else
		{
			dictionary = new Dictionary<string, User>();
			((ClientObject)this).ObjectData.MethodReturnObjects["GetByEmail"] = dictionary;
		}
		User value2 = null;
		if (!context.DisableReturnValueCache && dictionary.TryGetValue(emailAddress, out value2))
		{
			return value2;
		}
		value2 = new User(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetByEmail", new object[1] { emailAddress }));
		if (!context.DisableReturnValueCache)
		{
			dictionary[emailAddress] = value2;
		}
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)value2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)value2);
		context.AddQuery((ClientAction)(object)val);
		return value2;
	}

	[Remote]
	public void RemoveByLoginName(string loginName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RemoveByLoginName", new object[1] { loginName });
		context.AddQuery(val);
	}

	[Remote]
	public void RemoveById(int id)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "RemoveById", new object[1] { id });
		context.AddQuery(val);
	}

	[Remote]
	public void Remove(User user)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient && user == null)
		{
			throw ClientUtility.CreateArgumentNullException("user");
		}
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "Remove", new object[1] { user });
		context.AddQuery(val);
		((ClientObjectCollection)this).RemoveChild((ClientObject)(object)user);
	}

	[Remote]
	public User Add(UserCreationInformation parameters)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		if (((ClientObject)this).Context.ValidateOnClient)
		{
			if (parameters == null)
			{
				throw ClientUtility.CreateArgumentNullException("parameters");
			}
			if (parameters != null)
			{
				if (parameters.LoginName == null)
				{
					throw ClientUtility.CreateArgumentNullException("parameters.LoginName");
				}
				if (parameters.LoginName != null && parameters.LoginName.Length == 0)
				{
					throw ClientUtility.CreateArgumentException("parameters.LoginName");
				}
				if (parameters.LoginName != null && parameters.LoginName.Length > 251)
				{
					throw ClientUtility.CreateArgumentException("parameters.LoginName");
				}
				if (parameters.Title != null && parameters.Title.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("parameters.Title");
				}
				if (parameters.Email != null && parameters.Email.Length > 255)
				{
					throw ClientUtility.CreateArgumentException("parameters.Email");
				}
			}
		}
		User user = new User(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "Add", new object[1] { parameters }));
		((ClientObject)user).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)user).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)user);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)user);
		user.InitFromCreationInformation(parameters);
		return user;
	}

	[Remote]
	public User AddUser(User user)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		User user2 = new User(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "AddUser", new object[1] { user }));
		((ClientObject)user2).Path.SetPendingReplace();
		ObjectIdentityQuery val = new ObjectIdentityQuery(((ClientObject)user2).Path);
		context.AddQueryIdAndResultObject(((ClientAction)val).Id, (object)user2);
		context.AddQuery((ClientAction)(object)val);
		((ClientObjectCollection)this).AddChild((ClientObject)(object)user2);
		return user2;
	}
}
