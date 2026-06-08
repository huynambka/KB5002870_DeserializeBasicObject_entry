using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x02003647 RID: 13895
	internal class EntityReferenceCollection : MarshalByRefObject, IEntityReferenceCollection, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IEntityReference>, IEnumerable<IEntityReference>, IEnumerable
	{
		// Token: 0x0602043E RID: 132158 RVA: 0x00B2E460 File Offset: 0x00B2C660
		public EntityReferenceCollection()
		{
			this.list = new List<IEntityReference>();
		}

		// Token: 0x0602043F RID: 132159 RVA: 0x00B2E473 File Offset: 0x00B2C673
		public EntityReferenceCollection(int size)
		{
			this.list = new List<IEntityReference>(size);
		}

		// Token: 0x06020440 RID: 132160 RVA: 0x00B2E488 File Offset: 0x00B2C688
		public EntityReferenceCollection(ICollection<IEntityReference> items)
		{
			this.list = new List<IEntityReference>(items.Count);
			foreach (IEntityReference entityReference in items)
			{
				this.Add(entityReference);
			}
		}

		// Token: 0x06020441 RID: 132161 RVA: 0x00B2E4E8 File Offset: 0x00B2C6E8
		public EntityReferenceCollection(Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<IEntityReference> items)
		{
			this.list = new List<IEntityReference>(items.Count);
			foreach (IEntityReference entityReference in items)
			{
				this.Add(entityReference);
			}
		}

		// Token: 0x1700A524 RID: 42276
		public IEntityReference this[string @namespace, string name]
		{
			get
			{
				IEntityReference entityReference = this.TryGetReference(@namespace, name);
				if (entityReference == null)
				{
					throw new ArgumentOutOfRangeException();
				}
				return entityReference;
			}
		}

		// Token: 0x06020443 RID: 132163 RVA: 0x00B2E568 File Offset: 0x00B2C768
		internal void Add(IEntityReference value)
		{
			if (this.Contains(value))
			{
				throw new DuplicateMetadataObjectException(string.Format(CultureInfo.CurrentCulture, Resources.ResourceManager.GetString("ApplicationRegistry_DuplicateEntityInReferences"), new object[] { value.Namespace, value.Name }));
			}
			this.list.Add(value);
		}

		// Token: 0x06020444 RID: 132164 RVA: 0x00B2E5C4 File Offset: 0x00B2C7C4
		private IEntityReference TryGetReference(string @namespace, string name)
		{
			if (@namespace == null)
			{
				throw new ArgumentNullException("@namespace");
			}
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			foreach (IEntityReference entityReference in this.list)
			{
				if (entityReference.Namespace == @namespace && entityReference.Name == name)
				{
					return entityReference;
				}
			}
			return null;
		}

		// Token: 0x1700A525 RID: 42277
		// (get) Token: 0x06020445 RID: 132165 RVA: 0x00B2E64C File Offset: 0x00B2C84C
		public int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x1700A526 RID: 42278
		public IEntityReference this[int index]
		{
			get
			{
				return this.list[index];
			}
			set
			{
				this.list[index] = value;
			}
		}

		// Token: 0x06020448 RID: 132168 RVA: 0x00B2E676 File Offset: 0x00B2C876
		public bool Contains(IEntityReference item)
		{
			return this.TryGetReference(item.Namespace, item.Name) != null;
		}

		// Token: 0x06020449 RID: 132169 RVA: 0x00B2E690 File Offset: 0x00B2C890
		public void CopyTo(IEntityReference[] array, int arrayIndex)
		{
			this.list.CopyTo(array, arrayIndex);
		}

		// Token: 0x0602044A RID: 132170 RVA: 0x00B2E69F File Offset: 0x00B2C89F
		public IEnumerator<IEntityReference> GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x0602044B RID: 132171 RVA: 0x00B2E6AC File Offset: 0x00B2C8AC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0401A589 RID: 107913
		private IList<IEntityReference> list;
	}
}
