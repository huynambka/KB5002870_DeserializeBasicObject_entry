using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[Serializable]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPFieldLookupValueCollection : List<SPFieldLookupValue>, ISerializable
{
	private const string delimiter = ";#";

	public SPFieldLookupValueCollection()
	{
	}

	public SPFieldLookupValueCollection(string fieldValue)
	{
		if (string.IsNullOrEmpty(fieldValue))
		{
			return;
		}
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		List<string> list = SPUtility.ParseMultiColumnValue(fieldValue);
		for (int i = 0; i < list.Count; i += 2)
		{
			string s = list[i];
			string lookupValue = ((i < list.Count - 1) ? list[i + 1] : string.Empty);
			int num = 0;
			try
			{
				num = int.Parse(s, CultureInfo.InvariantCulture);
			}
			catch (FormatException)
			{
				continue;
			}
			catch (OverflowException)
			{
				continue;
			}
			SPFieldLookupValue sPFieldLookupValue = new SPFieldLookupValue(num, lookupValue);
			if (!dictionary.TryGetValue(sPFieldLookupValue.LookupId, out var _))
			{
				dictionary.Add(sPFieldLookupValue.LookupId, value: true);
				Add(sPFieldLookupValue);
			}
		}
	}

	protected SPFieldLookupValueCollection(SerializationInfo info, StreamingContext context)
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
				SPFieldLookupValue current = enumerator.Current;
				list.Add(current.LookupId.ToString(CultureInfo.InvariantCulture));
				list.Add(current.LookupValue);
			}
		}
		return SPUtility.ConvertMultiColumnValueToString(list, bAddLeadingTailingDelimiter: false);
	}

	public bool ContainsId(int id)
	{
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPFieldLookupValue current = enumerator.Current;
				if (id == current.LookupId)
				{
					return true;
				}
			}
		}
		return false;
	}

	[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		SPFieldValueCollectionUtilities.SerializationGetObjectData(this, info);
	}
}
