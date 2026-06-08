using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002D15 RID: 11541
	[Serializable]
	internal class DeltaCompilationResult
	{
		// Token: 0x0601BEF0 RID: 114416 RVA: 0x0097CDBC File Offset: 0x0097AFBC
		public DeltaCompilationResult(byte[] customXslBinary, string hashKey)
		{
			this._customXslBinary = customXslBinary;
			this._hashKey = hashKey;
		}

		// Token: 0x04017595 RID: 95637
		public byte[] _customXslBinary;

		// Token: 0x04017596 RID: 95638
		public string _hashKey;
	}
}
