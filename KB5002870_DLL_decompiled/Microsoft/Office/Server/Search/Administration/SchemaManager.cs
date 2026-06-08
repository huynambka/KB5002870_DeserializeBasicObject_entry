using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Portability;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SchemaManager
{
	private readonly SearchObjectOwner owner;

	private readonly ISearchObjectAccessChecker accessChecker;

	private readonly ISearchServiceApplication schemaOperations;

	private readonly bool readonlyAccess;

	public SchemaManager(ISearchServiceApplication schemaOperations, ISearchObjectAccessChecker accessChecker, SearchObjectOwner owner)
	{
		if (schemaOperations == null)
		{
			throw new ArgumentNullException("schemaOperations");
		}
		if (accessChecker == null)
		{
			throw new ArgumentNullException("accessChecker");
		}
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		if (owner.Level == SearchObjectLevel.SPWeb)
		{
			readonlyAccess = true;
		}
		this.owner = owner;
		this.accessChecker = accessChecker;
		this.schemaOperations = schemaOperations;
	}

	public ManagedPropertyInfoCollection GetManagedProperties(string filterString = null, int includeMappedCrawledPropertiesNum = 0, bool useFilterOnAliases = false)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return GetManagedPropertiesInternal(filterString, includeMappedCrawledPropertiesNum, useFilterOnAliases);
	}

	internal ManagedPropertyInfoCollection GetManagedProperties(bool refinableManagedProperties)
	{
		return schemaOperations.GetManagedProperties(owner, refinableManagedProperties);
	}

	internal ManagedPropertyInfoCollection GetManagedPropertiesInternal(string filterString = null, int includeMappedCrawledPropertiesNum = 0, bool useFilterOnAliases = false)
	{
		return schemaOperations.GetManagedProperties(filterString, includeMappedCrawledPropertiesNum, owner, useFilterOnAliases);
	}

	public ManagedPropertyInfoCollection QueryManagedProperties(string filterString, int count, string lastPropertyName, bool forward, int includeMappedCrawledPropertiesNum, bool useFilterOnAliases)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.QueryManagedProperties(filterString, count, lastPropertyName, forward, includeMappedCrawledPropertiesNum, useFilterOnAliases, owner);
	}

	public ManagedPropertyInfo CreateManagedProperty(string managedPropertyName, ManagedDataType type)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		if (readonlyAccess)
		{
			throw new UnauthorizedAccessException();
		}
		return schemaOperations.CreateManagedProperty(managedPropertyName, type, owner);
	}

	public ManagedPropertyInfo SetManagedPropertyMappings(ManagedPropertyInfo managedPropertyName, IEnumerable<MappingInfo> mappingCollection)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		if (readonlyAccess)
		{
			throw new UnauthorizedAccessException();
		}
		return schemaOperations.SetManagedPropertyMappings(managedPropertyName, mappingCollection, owner);
	}

	public IList<MappingInfo> GetManagedPropertyMappings(ManagedPropertyInfo managedPropertyName)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.GetManagedPropertyMappings(managedPropertyName, owner);
	}

	public void SetManagedPropertyAliases(ManagedPropertyInfo managedPropertyName, string[] aliases)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		if (readonlyAccess)
		{
			throw new UnauthorizedAccessException();
		}
		schemaOperations.SetManagedPropertyAliases(managedPropertyName, aliases, owner);
	}

	public string[] GetManagedPropertyAliases(ManagedPropertyInfo managedProperty)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.GetManagedPropertyAliases(managedProperty, owner);
	}

	public ManagedPropertyInfo GetManagedProperty(string managedPropertyName)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.GetManagedProperty(managedPropertyName, owner);
	}

	public void DeleteManagedProperty(ManagedPropertyInfo managedProperty)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		if (readonlyAccess)
		{
			throw new UnauthorizedAccessException();
		}
		schemaOperations.DeleteManagedProperty(managedProperty, owner);
	}

	public ManagedPropertyInfo UpdateManagedProperty(ManagedPropertyInfo managedProperty)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		if (readonlyAccess)
		{
			throw new UnauthorizedAccessException();
		}
		return schemaOperations.UpdateManagedProperty(managedProperty, owner);
	}

	public CategoryInfoCollection GetAllCategories()
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.GetAllCategories(owner);
	}

	public List<CrawledPropertyInfo> QueryCrawledProperties(CategoryInfo category, string findString, int count, Guid lastPropset, string lastPropertyName, bool forward, bool includeManagedMappedProperties)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.QueryCrawledProperties(category, findString, count, lastPropset, lastPropertyName, forward, includeManagedMappedProperties, owner);
	}

	public void DeleteCategory(CategoryInfo catInfo)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		if (readonlyAccess)
		{
			throw new UnauthorizedAccessException();
		}
		schemaOperations.DeleteCategory(catInfo, owner);
	}

	public CategoryInfo UpdateCategory(string categoryName, CategoryInfo catInfo)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		if (readonlyAccess)
		{
			throw new UnauthorizedAccessException();
		}
		return schemaOperations.UpdateCategory(categoryName, catInfo, owner);
	}

	public void DeleteUnmappedProperties(CategoryInfo catInfo)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		if (readonlyAccess)
		{
			throw new UnauthorizedAccessException();
		}
		schemaOperations.DeleteUnmappedProperties(catInfo, owner);
	}

	public List<CrawledPropertyInfo> GetAllCrawledProperties(string filterString = null, string categoryName = null, int numManagedPropertyMapping = 0)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.GetAllCrawledProperties(filterString, categoryName, numManagedPropertyMapping, owner);
	}

	public CrawledPropertyInfo GetCrawledProperty(Guid propertySet, string name, int includeNumSamples = 0, bool includeManagedMappedProperties = false)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.GetCrawledProperty(propertySet, name, includeNumSamples, includeManagedMappedProperties, owner);
	}

	public CrawledPropertyInfo PromoteImplicitCrawledProperty(CrawledPropertyInfo implicitCrawledProperty)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return schemaOperations.PromoteImplicitCrawledProperty(implicitCrawledProperty, owner);
	}

	public CrawledPropertyInfo UpdateCrawledProperty(CrawledPropertyInfo crawledProperty)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		if (readonlyAccess)
		{
			throw new UnauthorizedAccessException();
		}
		return schemaOperations.UpdateCrawledProperty(crawledProperty, owner);
	}

	public IList<CrawledPropertyInfo> GetMappedCrawledProperties(ManagedPropertyInfo managedProperty)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.GetMappedCrawledProperties(managedProperty, owner);
	}

	public ManagedPropertyInfoCollection GetMappedManagedProperties(CrawledPropertyInfo crawledProperty)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.GetMappedManagedProperties(crawledProperty, owner);
	}

	public SearchSchemaConfigurationSettings ExportSchema()
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.ExportSchema(owner);
	}

	public IEnumerable<string> ImportSchema(SearchSchemaConfigurationSettings importObject)
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Manage, throwException: true);
		return schemaOperations.ImportSchemaWithRestrictions(owner, importObject);
	}

	public AliasInfoCollection GetAllAliases()
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.GetAllAliases(owner);
	}

	public IEnumerable<string> GetAllFullTextIndexes()
	{
		accessChecker.CheckChildFarmRights(owner, SearchObjectRight.Read, throwException: true);
		return schemaOperations.GetAllFullTextIndexes(owner);
	}
}
