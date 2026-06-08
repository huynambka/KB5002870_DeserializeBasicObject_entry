using System;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal static class CustomFieldUtil
{
	internal static bool IsLookupTableType(IPlatformContext context, Func<Guid, CustomFieldDefinition> localCfRetriever, string propertyId, out bool isMultiValueCf)
	{
		EnterpriseCustomViewField customField = context.GetCustomField(propertyId);
		bool result = false;
		isMultiValueCf = false;
		Guid result2;
		if (customField != null && customField.LookupTableUid.HasValue)
		{
			result = true;
			isMultiValueCf = customField.IsMultiValue;
		}
		else if (localCfRetriever != null && Guid.TryParse(propertyId, out result2))
		{
			CustomFieldDefinition customFieldDefinition = localCfRetriever(result2);
			if (customFieldDefinition != null)
			{
				result = customFieldDefinition.LookupTableUid.HasValue;
				isMultiValueCf = customFieldDefinition.IsMultiValue;
			}
		}
		return result;
	}
}
