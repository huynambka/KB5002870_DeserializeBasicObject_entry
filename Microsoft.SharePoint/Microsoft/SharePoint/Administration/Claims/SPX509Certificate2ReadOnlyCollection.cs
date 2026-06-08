using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001BA7 RID: 7079
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPX509Certificate2ReadOnlyCollection : ReadOnlyCollection<X509Certificate2>
	{
		// Token: 0x06011985 RID: 72069 RVA: 0x006D2DA8 File Offset: 0x006D0FA8
		internal SPX509Certificate2ReadOnlyCollection(IList<X509Certificate2> certificates)
			: base(certificates)
		{
		}

		// Token: 0x06011986 RID: 72070 RVA: 0x006D2DB1 File Offset: 0x006D0FB1
		internal SPX509Certificate2ReadOnlyCollection(params X509Certificate2[] certificates)
			: base(certificates)
		{
		}

		// Token: 0x06011987 RID: 72071 RVA: 0x006D2DBA File Offset: 0x006D0FBA
		internal SPX509Certificate2ReadOnlyCollection(IList certificates)
			: base(SPX509Certificate2ReadOnlyCollection.CreateStronglyTypedCollection<X509Certificate2>(certificates))
		{
		}

		// Token: 0x06011988 RID: 72072 RVA: 0x006D2DC8 File Offset: 0x006D0FC8
		private static IList<T> CreateStronglyTypedCollection<T>(IList collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			List<T> list = new List<T>();
			foreach (object obj in collection)
			{
				T t = (T)((object)obj);
				list.Add(t);
			}
			return list;
		}
	}
}
