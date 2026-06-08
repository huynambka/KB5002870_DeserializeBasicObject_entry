using System;
using System.Collections.Generic;

namespace Microsoft.Xslt
{
	// Token: 0x02002F4E RID: 12110
	internal class STransformResolver : IMethodCollectionResolver
	{
		// Token: 0x0601D5D1 RID: 120273 RVA: 0x00A10B7D File Offset: 0x00A0ED7D
		public void AddTransform(STransform transform)
		{
			if (transform.Guid == Guid.Empty)
			{
				throw new ArgumentException("Transform must be created using the STransform.CreateBaseTransform method.", "transform");
			}
			this.transforms.Add(transform);
		}

		// Token: 0x0601D5D2 RID: 120274 RVA: 0x00A10BB0 File Offset: 0x00A0EDB0
		public MethodCollection ResolveGuid(Guid guid)
		{
			foreach (STransform stransform in this.transforms)
			{
				if (stransform.Guid == guid)
				{
					return stransform;
				}
			}
			return null;
		}

		// Token: 0x040189F8 RID: 100856
		private List<STransform> transforms = new List<STransform>();
	}
}
