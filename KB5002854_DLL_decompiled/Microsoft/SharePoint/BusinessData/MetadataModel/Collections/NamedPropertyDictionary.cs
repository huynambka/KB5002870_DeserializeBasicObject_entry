using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class NamedPropertyDictionary : ReadOnlyNamedDictionary<object>, INamedPropertyDictionary, IReadOnlyNamedDictionary<object>, IReadOnlyDictionary<string, object>, IReadOnlyCollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
	public override object this[string name]
	{
		get
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			object value = null;
			TryGetValue(name, out value);
			if (value != null)
			{
				return value;
			}
			throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_NamedPropertyDictionary_cs0"), new object[1] { name }));
		}
	}

	public override KeyValuePair<string, object> this[int index] => base[index];

	public NamedPropertyDictionary()
	{
	}

	public NamedPropertyDictionary(int size)
		: base(size)
	{
	}
}
