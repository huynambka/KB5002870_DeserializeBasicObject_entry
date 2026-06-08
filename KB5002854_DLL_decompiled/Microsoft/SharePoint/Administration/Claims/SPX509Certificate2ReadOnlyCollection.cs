using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPX509Certificate2ReadOnlyCollection : ReadOnlyCollection<X509Certificate2>
{
	internal SPX509Certificate2ReadOnlyCollection(IList<X509Certificate2> certificates)
		: base(certificates)
	{
	}

	internal SPX509Certificate2ReadOnlyCollection(params X509Certificate2[] certificates)
		: base((IList<X509Certificate2>)certificates)
	{
	}

	internal SPX509Certificate2ReadOnlyCollection(IList certificates)
		: base(CreateStronglyTypedCollection<X509Certificate2>(certificates))
	{
	}

	private static IList<T> CreateStronglyTypedCollection<T>(IList collection)
	{
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		List<T> list = new List<T>();
		foreach (T item in collection)
		{
			list.Add(item);
		}
		return list;
	}
}
