using System;
using System.Diagnostics;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002DB3 RID: 11699
	[DebuggerDisplay("FieldDisplayName={FieldDisplayName}, IsFieldLookup={IsFieldLookup}")]
	internal class DataFormFieldInfo
	{
		// Token: 0x17009398 RID: 37784
		// (get) Token: 0x0601C5F4 RID: 116212 RVA: 0x009AC1BC File Offset: 0x009AA3BC
		internal string FieldDisplayName
		{
			get
			{
				return this._fieldDisplayName;
			}
		}

		// Token: 0x17009399 RID: 37785
		// (get) Token: 0x0601C5F5 RID: 116213 RVA: 0x009AC1C4 File Offset: 0x009AA3C4
		internal bool? IsFieldLookup
		{
			get
			{
				return this._isFieldLookup;
			}
		}

		// Token: 0x0601C5F6 RID: 116214 RVA: 0x009AC1CC File Offset: 0x009AA3CC
		internal DataFormFieldInfo(string fieldDisplayName, bool isFieldLookup)
		{
			this._fieldDisplayName = fieldDisplayName;
			this._isFieldLookup = new bool?(isFieldLookup);
		}

		// Token: 0x0601C5F7 RID: 116215 RVA: 0x009AC1E7 File Offset: 0x009AA3E7
		internal DataFormFieldInfo(string fieldDisplayName)
		{
			this._fieldDisplayName = fieldDisplayName;
			this._isFieldLookup = null;
		}

		// Token: 0x040179A1 RID: 96673
		private string _fieldDisplayName;

		// Token: 0x040179A2 RID: 96674
		private bool? _isFieldLookup;
	}
}
