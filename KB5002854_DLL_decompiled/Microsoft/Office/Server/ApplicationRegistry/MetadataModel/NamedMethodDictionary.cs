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
public class NamedMethodDictionary : Dictionary<string, Method>
{
	public new Method this[string methodName]
	{
		get
		{
			if (methodName == null)
			{
				throw new ArgumentNullException("methodName");
			}
			if (methodName.Length == 0 || methodName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("methodName", methodName);
			}
			if (ContainsKey(methodName))
			{
				return base[methodName];
			}
			throw new MetadataObjectNotFoundException(typeof(Method), "Name=" + methodName);
		}
		set
		{
			if (methodName == null)
			{
				throw new ArgumentNullException("methodName");
			}
			if (methodName.Length == 0 || methodName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("methodName", methodName);
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			base[methodName] = value;
		}
	}

	public NamedMethodDictionary()
	{
	}

	public NamedMethodDictionary(int size)
		: base(size)
	{
	}

	protected NamedMethodDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
