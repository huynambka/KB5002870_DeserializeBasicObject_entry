using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Administration;

[DataContract]
internal class SPDatabaseExtensionLookup
{
	[DataMember]
	public Dictionary<Guid, int> Data { get; set; }

	internal bool EqualsTo(SPDatabaseExtensionLookup obj2)
	{
		if (obj2 == null)
		{
			return false;
		}
		Dictionary<Guid, int> data = Data;
		Dictionary<Guid, int> data2 = obj2.Data;
		if (data2 == null)
		{
			return false;
		}
		if (data.Count != data2.Count)
		{
			return false;
		}
		foreach (KeyValuePair<Guid, int> item in data)
		{
			if (!data.TryGetValue(item.Key, out var value))
			{
				return false;
			}
			if (value != item.Value)
			{
				return false;
			}
		}
		return true;
	}
}
