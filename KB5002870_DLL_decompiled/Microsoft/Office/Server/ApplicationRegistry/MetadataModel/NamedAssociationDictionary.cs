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
public class NamedAssociationDictionary : Dictionary<string, Association>
{
	public new Association this[string associationName]
	{
		get
		{
			if (associationName == null)
			{
				throw new ArgumentNullException("associationName");
			}
			if (associationName.Length == 0 || associationName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("associationName", associationName);
			}
			if (ContainsKey(associationName))
			{
				return base[associationName];
			}
			throw new MetadataObjectNotFoundException(typeof(Association), "Name=" + associationName);
		}
		set
		{
			if (associationName == null)
			{
				throw new ArgumentNullException("associationName");
			}
			if (associationName.Length == 0 || associationName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("associationName", associationName);
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			base[associationName] = value;
		}
	}

	public NamedAssociationDictionary()
	{
	}

	public NamedAssociationDictionary(int size)
		: base(size)
	{
	}

	protected NamedAssociationDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
