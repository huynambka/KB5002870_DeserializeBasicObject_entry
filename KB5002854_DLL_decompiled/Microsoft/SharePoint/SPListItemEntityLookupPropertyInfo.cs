using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPListItemEntityLookupPropertyInfo
{
	private List<SPListItemEntityScalarPropertyInfo> m_targetItemPropInfos = new List<SPListItemEntityScalarPropertyInfo>();

	public string FieldName { get; set; }

	public string TargetListItemEntityTypeFullName { get; set; }

	public string TargetListItemEntitySetFullName { get; set; }

	public List<SPListItemEntityScalarPropertyInfo> TargetItemPropInfos => m_targetItemPropInfos;
}
