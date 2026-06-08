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
public class NamedActionDictionary : Dictionary<string, Action>
{
	public new Action this[string actionName]
	{
		get
		{
			if (actionName == null)
			{
				throw new ArgumentNullException("actionName");
			}
			if (actionName.Length == 0 || actionName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("actionName", actionName);
			}
			if (ContainsKey(actionName))
			{
				return base[actionName];
			}
			throw new MetadataObjectNotFoundException(typeof(Action), "Name=" + actionName);
		}
		set
		{
			if (actionName == null)
			{
				throw new ArgumentNullException("actionName");
			}
			if (actionName.Length == 0 || actionName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("actionName", actionName);
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			base[actionName] = value;
		}
	}

	public NamedActionDictionary()
	{
	}

	public NamedActionDictionary(int size)
		: base(size)
	{
	}

	protected NamedActionDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
