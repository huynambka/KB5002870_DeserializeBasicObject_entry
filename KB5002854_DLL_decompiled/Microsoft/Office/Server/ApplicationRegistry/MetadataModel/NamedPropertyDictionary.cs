using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.MetadataModel;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[Serializable]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class NamedPropertyDictionary : Dictionary<string, object>
{
	public new object this[string propertyName]
	{
		get
		{
			if (propertyName == null)
			{
				throw new ArgumentNullException("propertyName");
			}
			if (propertyName.Length == 0 || propertyName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("propertyName", propertyName);
			}
			if (ContainsKey(propertyName))
			{
				return base[propertyName];
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8948), new object[1] { propertyName }));
		}
		set
		{
			if (propertyName == null)
			{
				throw new ArgumentNullException("propertyName");
			}
			if (propertyName.Length == 0 || propertyName.Length > 250)
			{
				throw new ArgumentOutOfRangeException("propertyName", propertyName);
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is long) && !(value is int) && !(value is short) && !(value is byte) && !(value is bool) && !(value is double) && !(value is DateTime) && !(value is decimal) && !(value is float) && !(value is string) && !(value is byte[]) && !(value is uint) && !(value is ulong) && !(value is ushort) && !value.GetType().IsSerializable)
			{
				throw new InvalidCastException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)8950), new object[1] { value.GetType().FullName }));
			}
			base[propertyName] = value;
		}
	}

	public NamedPropertyDictionary()
	{
	}

	public NamedPropertyDictionary(int size)
		: base(size)
	{
	}

	protected NamedPropertyDictionary(SerializationInfo info, StreamingContext context)
		: base(info, context)
	{
	}
}
