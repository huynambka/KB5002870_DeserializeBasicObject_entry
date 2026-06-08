using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Query;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class CategoryCollection : IEnumerable<Category>, IEnumerable
{
	private Dictionary<string, Category> categoriesDictionary;

	private Schema schema;

	public Category this[string name] => categoriesDictionary[name];

	public Category this[Guid propset]
	{
		get
		{
			using (IEnumerator<Category> enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					Category current = enumerator.Current;
					if (current != null && current.Contains(propset))
					{
						return current;
					}
				}
			}
			string text = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundExceptionMessage), new object[1] { propset });
			ULS.SendTraceTag(1684878187u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "{0}", text);
			throw new KeyNotFoundException(text);
		}
	}

	public int Count => categoriesDictionary.Count;

	internal ISchemaDatabase Database => schema.Database;

	internal Schema Schema => schema;

	internal IInternalSearchServiceApplication SearchApplication => schema.SearchApplication;

	public bool Contains(string name)
	{
		return categoriesDictionary.ContainsKey(name);
	}

	public bool Contains(Guid propset)
	{
		using (IEnumerator<Category> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				Category current = enumerator.Current;
				if (current != null && current.Contains(propset))
				{
					return true;
				}
			}
		}
		return false;
	}

	public IEnumerator<Category> GetEnumerator()
	{
		return new CategoriesEnumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	public Category Create(string name, Guid propset)
	{
		SecurityCheckForWriters();
		SecurityCheckForCentralAdmin();
		if (!DataVerification.IsValidString(name, StringRestrictions.MustNotBeNull | StringRestrictions.MustNotBeEmpty | StringRestrictions.MustNotBeTooLong, Schema.MaxCharactersInName, out var message))
		{
			message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectInvalidName_FormatMessage), new object[3]
			{
				StringResourceManager.GetString(LocStringId.Category_Name),
				name,
				message
			});
			ULS.SendTraceTag(2115800u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, message);
			throw new InvalidNameException(message);
		}
		if (Contains(propset))
		{
			message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.PropsetGuidAlreadyOwned), new object[2]
			{
				propset,
				this[propset].name
			});
			ULS.SendTraceTag(1684878188u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, message);
			throw new CouldNotModifySchemaException(message);
		}
		Category category = new Category(schema, name, propset);
		categoriesDictionary.Add(category.name, category);
		Database.AddCategory(name, propset);
		category.MarkAsBacked();
		return category;
	}

	internal Dictionary<string, Category>.Enumerator GetEnumeratorInternal()
	{
		return categoriesDictionary.GetEnumerator();
	}

	internal CategoryCollection(Schema schema)
	{
		this.schema = schema;
		SecurityCheckForReaders();
		categoriesDictionary = new Dictionary<string, Category>(StringComparer.CurrentCultureIgnoreCase);
		Populate();
	}

	internal void Remove(Category category)
	{
		categoriesDictionary.Remove(category.name);
	}

	private void SecurityCheckForReaders()
	{
		if (schema.Owner == null)
		{
			UserVerification.ThrowIfNotSearchAdmin(schema.SearchApplication);
		}
		else
		{
			SearchObjectAccessChecker.CheckParentFarmRights(schema.SearchApplication, schema.Owner.Level, SearchObjectRight.Read, throwException: true);
		}
	}

	private void SecurityCheckForWriters()
	{
		if (schema.Owner == null)
		{
			UserVerification.ThrowIfNotSearchAdmin(schema.SearchApplication);
		}
		else
		{
			SearchObjectAccessChecker.CheckParentFarmRights(schema.SearchApplication, schema.Owner.Level, SearchObjectRight.Manage, throwException: true);
		}
	}

	private void SecurityCheckForCentralAdmin()
	{
		if (!schema.IsCentralAdmin)
		{
			throw new UnauthorizedAccessException(StringResourceManager.GetString(LocStringId.SecurityCheckForCentralAdmin_Exception));
		}
	}

	private void Populate()
	{
		categoriesDictionary = Database.GetCategories(schema);
	}
}
