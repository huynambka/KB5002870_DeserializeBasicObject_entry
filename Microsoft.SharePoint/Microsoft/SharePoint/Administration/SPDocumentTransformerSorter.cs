using System;
using System.Collections;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000873 RID: 2163
	internal class SPDocumentTransformerSorter : IComparer
	{
		// Token: 0x060058C2 RID: 22722 RVA: 0x002AC214 File Offset: 0x002AA414
		public int Compare(object o1, object o2)
		{
			SPDocumentConverter spdocumentConverter = o1 as SPDocumentConverter;
			SPDocumentConverter spdocumentConverter2 = o2 as SPDocumentConverter;
			return string.Compare(spdocumentConverter.Name, spdocumentConverter2.Name);
		}
	}
}
