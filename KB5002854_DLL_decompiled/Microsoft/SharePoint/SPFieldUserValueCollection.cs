using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPFieldUserValueCollection : List<SPFieldUserValue>, ISerializable
{
	private const string delimiter = ";#";

	public SPFieldUserValueCollection()
	{
	}

	public SPFieldUserValueCollection(SPWeb web, string fieldValue)
	{
		if (string.IsNullOrEmpty(fieldValue))
		{
			return;
		}
		List<string> list = SPUtility.ParseMultiColumnValue(fieldValue);
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		for (int i = 0; i < list.Count && i + 1 <= list.Count - 1; i += 2)
		{
			int num = int.Parse(list[i], CultureInfo.InvariantCulture);
			if (num == -1 || !dictionary.ContainsKey(num))
			{
				Add(new SPFieldUserValue(web, num, list[i + 1]));
				if (!dictionary.ContainsKey(num))
				{
					dictionary.Add(num, value: true);
				}
			}
		}
	}

	internal SPFieldUserValueCollection(SPWeb web, List<PickerEntity> entities)
	{
		if (entities == null)
		{
			return;
		}
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		foreach (PickerEntity entity in entities)
		{
			int num = int.Parse(entity.EntityLookupId, CultureInfo.InvariantCulture);
			if (num == -1 || !dictionary.ContainsKey(num))
			{
				Add(new SPFieldUserValue(web, num, entity.EntityLookupValue));
				if (!dictionary.ContainsKey(num))
				{
					dictionary.Add(num, value: true);
				}
			}
		}
	}

	protected SPFieldUserValueCollection(SerializationInfo info, StreamingContext context)
	{
		SPFieldValueCollectionUtilities.SerializationConstructor(this, info);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		List<string> list = new List<string>();
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPFieldUserValue current = enumerator.Current;
				list.Add(current.LookupId.ToString(CultureInfo.InvariantCulture));
				list.Add(current.LookupValue);
			}
		}
		return SPUtility.ConvertMultiColumnValueToString(list, bAddLeadingTailingDelimiter: false);
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		SPFieldValueCollectionUtilities.SerializationGetObjectData(this, info);
	}
}
