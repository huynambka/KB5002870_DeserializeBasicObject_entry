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
public class NamedMethodInstanceDictionary : Dictionary<string, MethodInstance>
{
	public new MethodInstance this[string methodInstanceName]
	{
		get
		{
			if (methodInstanceName == null)
			{
				throw new ArgumentNullException("methodInstanceName");
			}
			if (methodInstanceName.Length == 0 || methodInstanceName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("methodInstanceName", methodInstanceName);
			}
			if (ContainsKey(methodInstanceName))
			{
				return base[methodInstanceName];
			}
			throw new MetadataObjectNotFoundException(typeof(MethodInstance), "Name=" + methodInstanceName);
		}
		set
		{
			if (methodInstanceName == null)
			{
				throw new ArgumentNullException("methodInstanceName");
			}
			if (methodInstanceName.Length == 0 || methodInstanceName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("methodInstanceName", methodInstanceName);
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			base[methodInstanceName] = value;
		}
	}

	public NamedMethodInstanceDictionary()
	{
	}

	public NamedMethodInstanceDictionary(int size)
		: base(size)
	{
	}

	protected NamedMethodInstanceDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
