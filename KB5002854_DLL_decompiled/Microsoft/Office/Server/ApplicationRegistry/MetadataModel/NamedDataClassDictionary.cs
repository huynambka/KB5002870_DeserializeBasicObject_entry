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
public class NamedDataClassDictionary : Dictionary<string, DataClass>
{
	public new DataClass this[string dataClassName]
	{
		get
		{
			if (dataClassName == null)
			{
				throw new ArgumentNullException("dataClassName");
			}
			if (dataClassName.Length == 0 || dataClassName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("dataClassName", dataClassName);
			}
			if (ContainsKey(dataClassName))
			{
				return base[dataClassName];
			}
			throw new MetadataObjectNotFoundException(typeof(DataClass), "Name=" + dataClassName);
		}
		set
		{
			if (dataClassName == null)
			{
				throw new ArgumentNullException("dataClassName");
			}
			if (dataClassName.Length == 0 || dataClassName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("dataClassName", dataClassName);
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			base[dataClassName] = value;
		}
	}

	public NamedDataClassDictionary()
	{
	}

	public NamedDataClassDictionary(int size)
		: base(size)
	{
	}

	protected NamedDataClassDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
