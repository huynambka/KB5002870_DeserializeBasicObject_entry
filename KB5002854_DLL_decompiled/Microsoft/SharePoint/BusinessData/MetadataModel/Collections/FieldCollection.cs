using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections;

[ClientCallableType(ServerTypeId = "53746712-30F8-4626-8BC5-B1A421452652", Name = "EntityFieldCollection", CollectionChildItemType = typeof(Field))]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class FieldCollection : ReadOnlyCollection<IField>, IFieldCollection, IReadOnlyCollection<IField>, IEnumerable<IField>, IEnumerable
{
	public FieldCollection()
		: base(5)
	{
	}

	public FieldCollection(int capacity)
		: base(capacity)
	{
	}

	internal FieldCollection SubsetComplement(FieldCollection otherFields, Filter candidateFields)
	{
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		FieldCollection fieldCollection = null;
		bool flag = true;
		IDictionary dictionary = new HybridDictionary(otherFields.Count);
		foreach (IField otherField in otherFields)
		{
			if (!dictionary.Contains(otherField.Name))
			{
				dictionary[otherField.Name] = otherField;
				continue;
			}
			throw new InvalidOperationException(otherField.Name);
		}
		using (IEnumerator<IField> enumerator2 = GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				IField current2 = enumerator2.Current;
				if (candidateFields(current2.TypeDescriptor))
				{
					if (!dictionary.Contains(current2.Name))
					{
						flag = false;
						break;
					}
					dictionary.Remove(current2.Name);
				}
			}
		}
		if (flag)
		{
			fieldCollection = new FieldCollection();
			foreach (DictionaryEntry item in dictionary)
			{
				fieldCollection.Add((IField)item.Value);
			}
		}
		return fieldCollection;
	}
}
