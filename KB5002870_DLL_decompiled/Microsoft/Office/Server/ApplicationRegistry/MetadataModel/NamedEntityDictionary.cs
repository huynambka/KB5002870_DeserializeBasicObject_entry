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
public class NamedEntityDictionary : Dictionary<string, Entity>
{
	public new Entity this[string entityName]
	{
		get
		{
			if (entityName == null)
			{
				throw new ArgumentNullException("entityName");
			}
			if (entityName.Length == 0 || entityName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("entityName", entityName);
			}
			if (ContainsKey(entityName))
			{
				return base[entityName];
			}
			throw new MetadataObjectNotFoundException(typeof(Entity), "Name=" + entityName);
		}
		set
		{
			if (entityName == null)
			{
				throw new ArgumentNullException("entityName");
			}
			if (entityName.Length == 0 || entityName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("entityName", entityName);
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			base[entityName] = value;
		}
	}

	public NamedEntityDictionary()
	{
	}

	public NamedEntityDictionary(int size)
		: base(size)
	{
	}

	protected NamedEntityDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
