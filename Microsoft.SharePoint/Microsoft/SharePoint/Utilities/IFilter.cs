using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020038D8 RID: 14552
	internal interface IFilter<T>
	{
		// Token: 0x06021B5A RID: 138074
		void Add(T element);

		// Token: 0x06021B5B RID: 138075
		bool Query(T element);

		// Token: 0x06021B5C RID: 138076
		void Clear();
	}
}
