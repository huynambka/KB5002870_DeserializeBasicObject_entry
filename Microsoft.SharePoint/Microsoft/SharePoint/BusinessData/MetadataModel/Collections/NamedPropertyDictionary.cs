using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.BusinessData;
using Microsoft.BusinessData.Infrastructure.Collections;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.BusinessData.Infrastructure.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.MetadataModel.Collections
{
	// Token: 0x0200365A RID: 13914
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	internal sealed class NamedPropertyDictionary : ReadOnlyNamedDictionary<object>, INamedPropertyDictionary, IReadOnlyNamedDictionary<object>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyDictionary<string, object>, Microsoft.BusinessData.Infrastructure.Collections.IReadOnlyCollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
	{
		// Token: 0x0602048D RID: 132237 RVA: 0x00B2EFB4 File Offset: 0x00B2D1B4
		public NamedPropertyDictionary()
		{
		}

		// Token: 0x0602048E RID: 132238 RVA: 0x00B2EFBC File Offset: 0x00B2D1BC
		public NamedPropertyDictionary(int size)
			: base(size)
		{
		}

		// Token: 0x1700A53B RID: 42299
		public override object this[string name]
		{
			get
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				object obj = null;
				base.TryGetValue(name, out obj);
				if (obj != null)
				{
					return obj;
				}
				throw new MetadataObjectNotFoundException(string.Format(CultureInfo.InvariantCulture, Resources.ResourceManager.GetString("ApplicationRegistry_Exception_NamedPropertyDictionary_cs0"), new object[] { name }));
			}
		}

		// Token: 0x1700A53C RID: 42300
		public override KeyValuePair<string, object> this[int index]
		{
			get
			{
				return base[index];
			}
		}
	}
}
