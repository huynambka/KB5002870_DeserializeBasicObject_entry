using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class NamedLobSystemInstanceDictionary : Dictionary<string, LobSystemInstance>
{
	public new LobSystemInstance this[string lobSystemInstanceName]
	{
		get
		{
			if (lobSystemInstanceName == null)
			{
				throw new ArgumentNullException("lobSystemInstanceName");
			}
			if (lobSystemInstanceName.Length == 0 || lobSystemInstanceName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("lobSystemInstanceName", lobSystemInstanceName);
			}
			if (ContainsKey(lobSystemInstanceName))
			{
				return base[lobSystemInstanceName];
			}
			throw new MetadataObjectNotFoundException(typeof(LobSystemInstance), "Name=" + lobSystemInstanceName);
		}
		set
		{
			if (lobSystemInstanceName == null)
			{
				throw new ArgumentNullException("lobSystemInstanceName");
			}
			if (lobSystemInstanceName.Length == 0 || lobSystemInstanceName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("lobSystemInstanceName", lobSystemInstanceName);
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			base[lobSystemInstanceName] = value;
		}
	}

	public NamedLobSystemInstanceDictionary()
	{
	}

	public NamedLobSystemInstanceDictionary(int size)
		: base(size)
	{
	}

	protected NamedLobSystemInstanceDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
