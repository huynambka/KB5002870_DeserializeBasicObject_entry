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
public class NamedLobSystemDictionary : Dictionary<string, LobSystem>
{
	public new LobSystem this[string lobSystemName]
	{
		get
		{
			if (lobSystemName == null)
			{
				throw new ArgumentNullException("lobSystemName");
			}
			if (lobSystemName.Length == 0 || lobSystemName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("lobSystemName", lobSystemName);
			}
			if (ContainsKey(lobSystemName))
			{
				return base[lobSystemName];
			}
			throw new MetadataObjectNotFoundException(typeof(LobSystem), "Name=" + lobSystemName);
		}
		set
		{
			if (lobSystemName == null)
			{
				throw new ArgumentNullException("lobSystemName");
			}
			if (lobSystemName.Length == 0 || lobSystemName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("lobSystemName", lobSystemName);
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			base[lobSystemName] = value;
		}
	}

	public NamedLobSystemDictionary()
	{
	}

	public NamedLobSystemDictionary(int size)
		: base(size)
	{
	}

	protected NamedLobSystemDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
