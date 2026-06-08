using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x02003654 RID: 13908
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamedDataClassDictionary : ReadOnlyNamedMetadataObjectDictionary<IDataClass>, INamedDataClassDictionary, IReadOnlyNamedDictionary<IDataClass>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, IDataClass>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, IDataClass>>, IEnumerable<KeyValuePair<string, IDataClass>>, IEnumerable
	{
		// Token: 0x0602047B RID: 132219 RVA: 0x00B2EF12 File Offset: 0x00B2D112
		public NamedDataClassDictionary()
			: base(5)
		{
		}

		// Token: 0x0602047C RID: 132220 RVA: 0x00B2EF1B File Offset: 0x00B2D11B
		public NamedDataClassDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A535 RID: 42293
		public override KeyValuePair<string, IDataClass> this[int index]
		{
			get
			{
				return base[index];
			}
		}
	}
}
