using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CategoriesEnumerator : IEnumerator<Category>, IDisposable, IEnumerator
{
	private CategoryCollection categories;

	private Dictionary<string, Category>.Enumerator enumerator;

	object IEnumerator.Current => Current;

	public Category Current => enumerator.Current.Value;

	public CategoriesEnumerator(CategoryCollection categories)
	{
		if (categories == null)
		{
			throw new ArgumentNullException("categories");
		}
		SearchObjectLevel level = ((categories.Schema.Owner == null) ? SearchObjectLevel.Ssa : categories.Schema.Owner.Level);
		SearchObjectAccessChecker.CheckParentFarmRights(categories.SearchApplication, level, SearchObjectRight.Read, throwException: true);
		this.categories = categories;
		enumerator = this.categories.GetEnumeratorInternal();
	}

	public bool MoveNext()
	{
		return enumerator.MoveNext();
	}

	public void Reset()
	{
		enumerator = categories.GetEnumeratorInternal();
	}

	public void Dispose()
	{
		enumerator.Dispose();
	}
}
