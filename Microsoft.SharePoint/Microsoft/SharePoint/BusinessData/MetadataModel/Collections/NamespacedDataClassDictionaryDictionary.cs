using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x0200365B RID: 13915
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamespacedDataClassDictionaryDictionary : ReadOnlyNamedDictionary<INamedDataClassDictionary>, INamespacedDataClassDictionaryDictionary, IReadOnlyNamedDictionary<INamedDataClassDictionary>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, INamedDataClassDictionary>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, INamedDataClassDictionary>>, IEnumerable<KeyValuePair<string, INamedDataClassDictionary>>, IEnumerable<IDataClass>, IEnumerable
	{
		// Token: 0x06020491 RID: 132241 RVA: 0x00B2F027 File Offset: 0x00B2D227
		public NamespacedDataClassDictionaryDictionary()
			: base(5)
		{
		}

		// Token: 0x06020492 RID: 132242 RVA: 0x00B2F030 File Offset: 0x00B2D230
		public NamespacedDataClassDictionaryDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A53D RID: 42301
		public override KeyValuePair<string, INamedDataClassDictionary> this[int index]
		{
			get
			{
				return base[index];
			}
		}

		// Token: 0x06020494 RID: 132244 RVA: 0x00B2F044 File Offset: 0x00B2D244
		IEnumerator<IDataClass> IEnumerable<IDataClass>.GetEnumerator()
		{
			List<IDataClass> list = new List<IDataClass>(16);
			foreach (INamedDataClassDictionary namedDataClassDictionary in base.Values)
			{
				list.AddRange(namedDataClassDictionary.Values);
			}
			return list.GetEnumerator();
		}

		// Token: 0x06020495 RID: 132245 RVA: 0x00B2F0AC File Offset: 0x00B2D2AC
		IEnumerator<IDataClass> INamespacedDataClassDictionaryDictionary.GetEnumerator()
		{
			return ((IEnumerable<IDataClass>)this).GetEnumerator();
		}
	}
}
