using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x0200365C RID: 13916
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamespacedEntityDictionaryDictionary : ReadOnlyNamedDictionary<INamedEntityDictionary>, INamespacedEntityDictionaryDictionary, IReadOnlyNamedDictionary<INamedEntityDictionary>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, INamedEntityDictionary>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, INamedEntityDictionary>>, IEnumerable<KeyValuePair<string, INamedEntityDictionary>>, IEnumerable<IEntity>, IEnumerable
	{
		// Token: 0x06020496 RID: 132246 RVA: 0x00B2F0B4 File Offset: 0x00B2D2B4
		public NamespacedEntityDictionaryDictionary()
			: base(5)
		{
		}

		// Token: 0x06020497 RID: 132247 RVA: 0x00B2F0BD File Offset: 0x00B2D2BD
		public NamespacedEntityDictionaryDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A53E RID: 42302
		public override KeyValuePair<string, INamedEntityDictionary> this[int index]
		{
			get
			{
				return base[index];
			}
		}

		// Token: 0x06020499 RID: 132249 RVA: 0x00B2F0D0 File Offset: 0x00B2D2D0
		internal void AddEntity(IEntity e)
		{
			INamedEntityDictionary namedEntityDictionary;
			if (!base.TryGetValue(e.Namespace, out namedEntityDictionary))
			{
				namedEntityDictionary = new NamedEntityDictionary();
				this.Set(e.Namespace, namedEntityDictionary);
			}
			IEntity entity;
			if (!namedEntityDictionary.TryGetValue(e.Name, out entity))
			{
				((NamedEntityDictionary)namedEntityDictionary).Set(e.Name, e);
				return;
			}
			throw new DuplicateMetadataObjectException(entity, "Name", ExceptionHelper.Instance);
		}

		// Token: 0x0602049A RID: 132250 RVA: 0x00B2F134 File Offset: 0x00B2D334
		IEnumerator<IEntity> IEnumerable<IEntity>.GetEnumerator()
		{
			List<IEntity> list = new List<IEntity>(16);
			foreach (INamedEntityDictionary namedEntityDictionary in base.Values)
			{
				list.AddRange(namedEntityDictionary.Values);
			}
			return list.GetEnumerator();
		}

		// Token: 0x0602049B RID: 132251 RVA: 0x00B2F19C File Offset: 0x00B2D39C
		IEnumerator<IEntity> INamespacedEntityDictionaryDictionary.GetEnumerator()
		{
			return ((IEnumerable<IEntity>)this).GetEnumerator();
		}

		// Token: 0x1700A53F RID: 42303
		// (get) Token: 0x0602049C RID: 132252 RVA: 0x00B2F1A4 File Offset: 0x00B2D3A4
		public int EntityCount
		{
			get
			{
				int num = 0;
				foreach (INamedEntityDictionary namedEntityDictionary in base.Values)
				{
					NamedEntityDictionary namedEntityDictionary2 = (NamedEntityDictionary)namedEntityDictionary;
					num += namedEntityDictionary2.Count;
				}
				return num;
			}
		}
	}
}
