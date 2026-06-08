using System;
using System.Collections.Generic;
using Microsoft.SharePoint.JsonUtilities;

namespace Microsoft.SharePoint.Administration.Usage;

public class SPUserEngagementBag : Dictionary<SPCustomPropertyName, object>
{
	internal static readonly Dictionary<Type, JsonEncoder> JsonEncoders = new Dictionary<Type, JsonEncoder> { 
	{
		typeof(SPCustomPropertyName),
		SPCustomPropertyName.CustomJsonEncoder
	} };
}
