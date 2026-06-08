using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPDocumentConverterCollection : SPPersistedChildCollection<SPDocumentConverter>
{
	public ArrayList SortedList(bool fForUI)
	{
		ArrayList arrayList = new ArrayList(base.Count);
		using (IEnumerator<SPDocumentConverter> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPDocumentConverter current = enumerator.Current;
				if (!fForUI || current.DisplayInUI)
				{
					arrayList.Add(current);
				}
			}
		}
		arrayList.Sort(new SPDocumentTransformerSorter());
		return arrayList;
	}

	public ArrayList SortedList(string fileName, bool fForUI)
	{
		ArrayList arrayList = new ArrayList(base.Count);
		using (IEnumerator<SPDocumentConverter> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPDocumentConverter current = enumerator.Current;
				if (current.SupportsFile(fileName) && (!fForUI || current.DisplayInUI))
				{
					arrayList.Add(current);
				}
			}
		}
		arrayList.Sort(new SPDocumentTransformerSorter());
		return arrayList;
	}

	public SPDocumentConverter GetConverter(Guid ConverterId)
	{
		using (IEnumerator<SPDocumentConverter> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPDocumentConverter current = enumerator.Current;
				if (current.ConverterId == ConverterId)
				{
					return current;
				}
			}
		}
		return null;
	}

	public void RemoveConverter(Guid ConverterId)
	{
		using IEnumerator<SPDocumentConverter> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			SPDocumentConverter current = enumerator.Current;
			if (current.ConverterId == ConverterId)
			{
				Remove(current.Id);
				break;
			}
		}
	}

	public bool SystemSupportsFile(string fileName)
	{
		using (IEnumerator<SPDocumentConverter> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SPDocumentConverter current = enumerator.Current;
				if (current.SupportsFile(fileName))
				{
					return true;
				}
			}
		}
		return false;
	}

	internal SPDocumentConverterCollection(SPPersistedObject parent)
		: base(parent)
	{
	}
}
