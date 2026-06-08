using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal class ReadOnlyNamedMetadataObjectDictionary<TValue> : ReadOnlyNamedDictionary<TValue>, IReadOnlyNamedDictionary<TValue>, IReadOnlyDictionary<string, TValue>, IReadOnlyCollection<KeyValuePair<string, TValue>>, IEnumerable<KeyValuePair<string, TValue>>, IEnumerable where TValue : IMetadataObject
{
	public override TValue this[string name]
	{
		get
		{
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0 || name.Length > 255)
			{
				throw new ArgumentOutOfRangeException("name");
			}
			TValue value = default(TValue);
			TryGetValue(name, out value);
			if (value != null)
			{
				return value;
			}
			throw new MetadataObjectNotFoundException(MetadataObjectType, string.Format(CultureInfo.CurrentCulture, "{0}={1}", new object[2] { "Name", name }), ExceptionHelper.Instance);
		}
	}

	protected virtual Type MetadataObjectType => typeof(TValue);

	public ReadOnlyNamedMetadataObjectDictionary()
	{
	}

	public ReadOnlyNamedMetadataObjectDictionary(int size)
		: base(size)
	{
	}
}
