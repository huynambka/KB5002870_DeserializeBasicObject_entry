using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure.Collections
{
	// Token: 0x020035F1 RID: 13809
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public class ReadOnlyNamedDictionary<TValue> : ReadOnlyDictionary<string, TValue>, IReadOnlyNamedDictionary<TValue>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, TValue>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, TValue>>, IEnumerable<KeyValuePair<string, TValue>>, IEnumerable
	{
		// Token: 0x060201E6 RID: 131558 RVA: 0x00B1EB0F File Offset: 0x00B1CD0F
		public ReadOnlyNamedDictionary()
		{
		}

		// Token: 0x060201E7 RID: 131559 RVA: 0x00B1EB17 File Offset: 0x00B1CD17
		public ReadOnlyNamedDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x060201E8 RID: 131560 RVA: 0x00B1EB20 File Offset: 0x00B1CD20
		internal override void Set(string key, TValue item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.Set(string.Intern(key), item);
		}

		// Token: 0x1700A4BF RID: 42175
		public override TValue this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				if (name.Length == 0 || name.Length > 255)
				{
					throw new ArgumentOutOfRangeException("name");
				}
				return base[name];
			}
		}
	}
}
