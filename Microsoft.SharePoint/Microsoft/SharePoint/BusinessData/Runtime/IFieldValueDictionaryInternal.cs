using System;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.Runtime;

namespace Microsoft.SharePoint.BusinessData.Runtime
{
	// Token: 0x020036E1 RID: 14049
	internal interface IFieldValueDictionaryInternal : IFieldValueDictionary
	{
		// Token: 0x060207C6 RID: 133062
		void SetBypassingReadOnly(string fieldDotNotation, object value);

		// Token: 0x060207C7 RID: 133063
		void SetIgnoringReadOnly(IField field, object value);

		// Token: 0x060207C8 RID: 133064
		void InstantiateAndSet(string fieldDotNotation, object value);
	}
}
