using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class CategoryPipeBind : SPCmdletPipeBind<Category>
{
	private Guid id;

	private string name;

	private Category pipedObject;

	public CategoryPipeBind(string stringValue)
	{
		try
		{
			id = new Guid(stringValue);
		}
		catch (ArgumentNullException)
		{
		}
		catch (FormatException)
		{
		}
		if (id == Guid.Empty)
		{
			name = stringValue;
		}
	}

	public CategoryPipeBind(Category inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(Category category)
	{
		id = Guid.Empty;
		name = category.Name;
		pipedObject = category;
	}

	public override Category Read()
	{
		return pipedObject;
	}

	public Category Read(SearchServiceApplicationPipeBind searchAppPipeBind)
	{
		return Read(searchAppPipeBind, Guid.Empty, Guid.Empty);
	}

	public Category Read(SearchServiceApplicationPipeBind searchAppPipeBind, Guid tenant, Guid siteCollection)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = null;
		if (searchAppPipeBind != null)
		{
			val = ((SPCmdletPipeBind<SearchServiceApplication>)searchAppPipeBind).Read();
		}
		if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		Schema val2 = new Schema(val, tenant, siteCollection);
		if (id != Guid.Empty)
		{
			try
			{
				return val2.AllCategories[id];
			}
			catch (KeyNotFoundException)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2711), new object[1] { id.ToString() }));
			}
		}
		try
		{
			return val2.AllCategories[name];
		}
		catch (KeyNotFoundException)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)2711), new object[1] { name }));
		}
	}
}
