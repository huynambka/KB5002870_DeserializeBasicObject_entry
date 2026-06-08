using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020015EA RID: 5610
	[ClientCallableType(Name = "RelatedFieldExtendedDataCollection", ServerTypeId = "{32ed187c-003c-413f-9799-1a2822ade931}", CollectionChildItemType = typeof(SPRelatedFieldExtendedData), ClientLibraryTargets = ClientLibraryTargets.JavaScript)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal class SPRelatedFieldExtendedDataCollection : IEnumerable<SPRelatedFieldExtendedData>, IEnumerable
	{
		// Token: 0x0600E4DE RID: 58590 RVA: 0x0059EFE3 File Offset: 0x0059D1E3
		internal SPRelatedFieldExtendedDataCollection(IList<SPRelatedFieldExtendedData> spRelatedFieldDataList)
		{
			this.m_spRelatedFieldDataList = spRelatedFieldDataList;
		}

		// Token: 0x170045EC RID: 17900
		// (get) Token: 0x0600E4DF RID: 58591 RVA: 0x0059EFF2 File Offset: 0x0059D1F2
		public int Count
		{
			get
			{
				return this.m_spRelatedFieldDataList.Count;
			}
		}

		// Token: 0x0600E4E0 RID: 58592 RVA: 0x0059F0B0 File Offset: 0x0059D2B0
		public IEnumerator<SPRelatedFieldExtendedData> GetEnumerator()
		{
			for (int i = 0; i < this.m_spRelatedFieldDataList.Count; i++)
			{
				yield return this.m_spRelatedFieldDataList[i];
			}
			yield break;
		}

		// Token: 0x0600E4E1 RID: 58593 RVA: 0x0059F0CC File Offset: 0x0059D2CC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04009002 RID: 36866
		private IList<SPRelatedFieldExtendedData> m_spRelatedFieldDataList;
	}
}
