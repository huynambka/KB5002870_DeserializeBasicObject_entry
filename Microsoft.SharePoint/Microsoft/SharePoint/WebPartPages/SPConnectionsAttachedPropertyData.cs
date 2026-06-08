using System;
using System.Collections;
using System.Web.UI.WebControls.WebParts;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EF1 RID: 12017
	[Serializable]
	internal class SPConnectionsAttachedPropertyData : IList, ICollection, IEnumerable
	{
		// Token: 0x17009644 RID: 38468
		public object this[int index]
		{
			get
			{
				if (this.m_indexingMap == null)
				{
					this.CreateIndexMap();
				}
				return this.m_spDynamicConnectionState[this.m_indexingMap[index]];
			}
			set
			{
				if (this.m_indexingMap == null)
				{
					this.CreateIndexMap();
				}
				this.m_spDynamicConnectionState[this.m_indexingMap[index]] = value;
			}
		}

		// Token: 0x17009645 RID: 38469
		// (get) Token: 0x0601D145 RID: 119109 RVA: 0x009F68A4 File Offset: 0x009F4AA4
		public int Count
		{
			get
			{
				if (this._count == null)
				{
					if (this.m_indexingMap == null)
					{
						this.CreateIndexMap();
					}
					this._count = new int?((this.m_indexingMap == null) ? 0 : this.m_indexingMap.Length);
				}
				return this._count.Value;
			}
		}

		// Token: 0x0601D146 RID: 119110 RVA: 0x009F68F8 File Offset: 0x009F4AF8
		private void CreateIndexMap()
		{
			ArrayList arrayList = null;
			for (int i = 0; i < this.m_spDynamicConnectionState.Length; i += 12)
			{
				if (!string.IsNullOrEmpty(this.m_spDynamicConnectionState[i + 8] as string))
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList();
					}
					arrayList.Add(i + 8);
				}
				if (!string.IsNullOrEmpty(this.m_spDynamicConnectionState[i + 9] as string))
				{
					if (arrayList == null)
					{
						arrayList = new ArrayList();
					}
					arrayList.Add(i + 9);
				}
			}
			if (arrayList != null && arrayList.Count > 0)
			{
				this.m_indexingMap = new int[arrayList.Count];
				arrayList.CopyTo(this.m_indexingMap, 0);
			}
		}

		// Token: 0x0601D147 RID: 119111 RVA: 0x009F69A3 File Offset: 0x009F4BA3
		public int Add(object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601D148 RID: 119112 RVA: 0x009F69AA File Offset: 0x009F4BAA
		public bool Contains(object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601D149 RID: 119113 RVA: 0x009F69B1 File Offset: 0x009F4BB1
		public void Clear()
		{
			throw new NotImplementedException();
		}

		// Token: 0x17009646 RID: 38470
		// (get) Token: 0x0601D14A RID: 119114 RVA: 0x009F69B8 File Offset: 0x009F4BB8
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009647 RID: 38471
		// (get) Token: 0x0601D14B RID: 119115 RVA: 0x009F69BB File Offset: 0x009F4BBB
		public bool IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601D14C RID: 119116 RVA: 0x009F69BE File Offset: 0x009F4BBE
		public int IndexOf(object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601D14D RID: 119117 RVA: 0x009F69C5 File Offset: 0x009F4BC5
		public void Insert(int index, object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601D14E RID: 119118 RVA: 0x009F69CC File Offset: 0x009F4BCC
		public void Remove(object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601D14F RID: 119119 RVA: 0x009F69D3 File Offset: 0x009F4BD3
		public void RemoveAt(int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601D150 RID: 119120 RVA: 0x009F69DA File Offset: 0x009F4BDA
		public void CopyTo(Array array, int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17009648 RID: 38472
		// (get) Token: 0x0601D151 RID: 119121 RVA: 0x009F69E1 File Offset: 0x009F4BE1
		public object SyncRoot
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17009649 RID: 38473
		// (get) Token: 0x0601D152 RID: 119122 RVA: 0x009F69E8 File Offset: 0x009F4BE8
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601D153 RID: 119123 RVA: 0x009F69EB File Offset: 0x009F4BEB
		public IEnumerator GetEnumerator()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0601D154 RID: 119124 RVA: 0x009F69F4 File Offset: 0x009F4BF4
		public static SPConnectionsAttachedPropertyData Create(ArrayList spConnections, SPWebPartManager WebPartManager)
		{
			SPConnectionsAttachedPropertyData spconnectionsAttachedPropertyData = new SPConnectionsAttachedPropertyData();
			object[] array = new object[spConnections.Count * 12];
			for (int i = 0; i < spConnections.Count; i++)
			{
				SPWebPartConnection spwebPartConnection = (SPWebPartConnection)spConnections[i];
				WebPartTransformer transformer = spwebPartConnection.Transformer;
				array[12 * i] = spwebPartConnection.ID;
				array[12 * i + 1] = spwebPartConnection.ConsumerID;
				array[12 * i + 2] = spwebPartConnection.ConsumerConnectionPointID;
				array[12 * i + 3] = spwebPartConnection.ProviderID;
				array[12 * i + 4] = spwebPartConnection.ProviderConnectionPointID;
				if (transformer != null)
				{
					array[12 * i + 5] = transformer.GetType();
					array[12 * i + 6] = WebPartManager.SaveConfigurationState(transformer);
				}
				array[12 * i + 7] = spwebPartConnection.CrossPageConnectionID;
				array[12 * i + 8] = spwebPartConnection.SourcePageUrl;
				array[12 * i + 9] = spwebPartConnection.TargetPageUrl;
				array[12 * i + 10] = spwebPartConnection.CrossPageSchema;
			}
			spconnectionsAttachedPropertyData.m_spDynamicConnectionState = array;
			return spconnectionsAttachedPropertyData;
		}

		// Token: 0x04018758 RID: 100184
		internal object[] m_spDynamicConnectionState;

		// Token: 0x04018759 RID: 100185
		private int[] m_indexingMap;

		// Token: 0x0401875A RID: 100186
		private int? _count = null;
	}
}
