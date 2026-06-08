using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "RelatedFieldExtendedDataCollection", ServerTypeId = "{32ed187c-003c-413f-9799-1a2822ade931}", CollectionChildItemType = typeof(SPRelatedFieldExtendedData), ClientLibraryTargets = ClientLibraryTargets.JavaScript)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPRelatedFieldExtendedDataCollection : IEnumerable<SPRelatedFieldExtendedData>, IEnumerable
{
	private IList<SPRelatedFieldExtendedData> m_spRelatedFieldDataList;

	public int Count => m_spRelatedFieldDataList.Count;

	internal SPRelatedFieldExtendedDataCollection(IList<SPRelatedFieldExtendedData> spRelatedFieldDataList)
	{
		m_spRelatedFieldDataList = spRelatedFieldDataList;
	}

	public IEnumerator<SPRelatedFieldExtendedData> GetEnumerator()
	{
		for (int i = 0; i < m_spRelatedFieldDataList.Count; i++)
		{
			yield return m_spRelatedFieldDataList[i];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
