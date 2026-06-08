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

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x02003648 RID: 13896
	[ClientCallableType(ServerTypeId = "53746712-30F8-4626-8BC5-B1A421452652", Name = "EntityFieldCollection", CollectionChildItemType = typeof(Field))]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class FieldCollection : ReadOnlyCollection<IField>, IFieldCollection, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IField>, IEnumerable<IField>, IEnumerable
	{
		// Token: 0x0602044C RID: 132172 RVA: 0x00B2E6B4 File Offset: 0x00B2C8B4
		public FieldCollection()
			: base(5)
		{
		}

		// Token: 0x0602044D RID: 132173 RVA: 0x00B2E6BD File Offset: 0x00B2C8BD
		public FieldCollection(int capacity)
			: base(capacity)
		{
		}

		// Token: 0x0602044E RID: 132174 RVA: 0x00B2E6C8 File Offset: 0x00B2C8C8
		internal FieldCollection SubsetComplement(FieldCollection otherFields, Filter candidateFields)
		{
			FieldCollection fieldCollection = null;
			bool flag = true;
			IDictionary dictionary = new HybridDictionary(otherFields.Count);
			foreach (IField field in otherFields)
			{
				if (dictionary.Contains(field.Name))
				{
					throw new InvalidOperationException(field.Name);
				}
				dictionary[field.Name] = field;
			}
			foreach (IField field2 in this)
			{
				if (candidateFields(field2.TypeDescriptor))
				{
					if (!dictionary.Contains(field2.Name))
					{
						flag = false;
						break;
					}
					dictionary.Remove(field2.Name);
				}
			}
			if (flag)
			{
				fieldCollection = new FieldCollection();
				foreach (object obj in dictionary)
				{
					fieldCollection.Add((IField)((DictionaryEntry)obj).Value);
				}
			}
			return fieldCollection;
		}
	}
}
