using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy;

[ClientCallableType(ServerTypeId = "C3DFAE10-F3BF-4894-9012-BB60665B6D91", CollectionChildItemType = typeof(TaxonomyFieldValue), ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TaxonomyFieldValueCollection : List<TaxonomyFieldValue>
{
	private SPField field;

	private TaxonomyFieldValueCollection()
	{
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TaxonomyFieldValueCollection(string fieldValue, SPField creatingField)
	{
		field = creatingField;
		InitializeWithFieldValue(fieldValue);
	}

	public TaxonomyFieldValueCollection(SPField creatingField)
	{
		field = creatingField;
	}

	public TaxonomyFieldValueCollection(string fieldValue)
	{
		InitializeWithFieldValue(fieldValue);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				TaxonomyFieldValue current = enumerator.Current;
				if (current != null)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(';');
					}
					stringBuilder.Append(current.ToString());
				}
			}
		}
		return stringBuilder.ToString();
	}

	internal bool ContainsGuid(string guid)
	{
		bool result = false;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				TaxonomyFieldValue current = enumerator.Current;
				if (string.Compare(guid, current.TermGuid, StringComparison.OrdinalIgnoreCase) == 0)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public void PopulateFromLabelGuidPairs(string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(';');
			string[] array2 = array;
			foreach (string text2 in array2)
			{
				TaxonomyFieldValue taxonomyFieldValue = new TaxonomyFieldValue(field, throwException: false);
				taxonomyFieldValue.PopulateFromLabelGuidPair(text2);
				Add(taxonomyFieldValue);
			}
		}
	}

	public override bool Equals(object obj)
	{
		if (!(obj is TaxonomyFieldValueCollection source))
		{
			return false;
		}
		return this.OrderBy((TaxonomyFieldValue x) => x.TermGuid).SequenceEqual(source.OrderBy((TaxonomyFieldValue x) => x.TermGuid));
	}

	public override int GetHashCode()
	{
		return ToString().GetHashCode();
	}

	private void InitializeWithFieldValue(string fieldValue)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(fieldValue))
		{
			string[] array = fieldValue.Split(new string[1] { SPFieldMultiColumnValue.Delimiter }, StringSplitOptions.None);
			if (array.Length % 2 != 0)
			{
				throw new SPFieldValidationException(Resources.GetString("ErrorValueNotFormatted"));
			}
			checked
			{
				for (int i = 0; i < array.Length; i += 2)
				{
					TaxonomyFieldValue item = ((field == null) ? new TaxonomyFieldValue(array[i] + SPFieldMultiColumnValue.Delimiter + array[i + 1]) : new TaxonomyFieldValue(array[i] + SPFieldMultiColumnValue.Delimiter + array[i + 1], field));
					Add(item);
				}
			}
		}
	}
}
