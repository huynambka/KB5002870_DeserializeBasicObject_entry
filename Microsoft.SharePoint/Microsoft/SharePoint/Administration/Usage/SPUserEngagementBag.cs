using System;
using System.Collections.Generic;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.SharePoint.Administration.Usage
{
	// Token: 0x02000C48 RID: 3144
	public class SPUserEngagementBag : Dictionary<SPCustomPropertyName, object>
	{
		// Token: 0x04004C14 RID: 19476
		internal static readonly Dictionary<Type, JsonEncoder> JsonEncoders = new Dictionary<Type, JsonEncoder> { 
		{
			typeof(SPCustomPropertyName),
			SPCustomPropertyName.CustomJsonEncoder
		} };
	}
}
