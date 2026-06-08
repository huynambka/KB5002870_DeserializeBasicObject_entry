using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal interface ISchemaDatabase
{
	IDbSession SqlConfig { get; }

	void EnablePropertyAccessControl();

	void ForceIndexConfigUpdate();

	IDictionary<string, ManagedProperty> GetManagedProperties(Schema schema);

	void AddManagedProperty(ManagedProperty managedProperty);

	void DropManagedProperty(ManagedProperty managedProperty);

	void UpdateManagedProperty(ManagedProperty managedProperty);

	void UpdateManagedPropertyOverride(ManagedProperty managedProperty);

	Dictionary<string, Category> GetCategories(Schema schema);

	Dictionary<Guid, Category> GetPropsets(Schema schema);

	void AddCategory(string name, Guid propset);

	void DropCategory(Category category);

	void UpdateCategory(Category category);

	int GetCrawledPropertyCount(List<Guid> propsets, Schema schema);

	IEnumerable QueryCrawledProperties(Schema schema, string categoryName, string filter, int cMaxProps, Guid lastPropset, string lastPropertyName, bool forward);

	IEnumerable<CrawledProperty> GetAllCrawledProperties(Schema schema, string categoryName);

	IEnumerable<CrawledProperty> GetLocallyReferencedGlobalCrawledProperties(Schema schema);

	IEnumerable GetUnmappedCrawledProperties(Schema schema, string categoryName);

	void DeleteUnmappedCrawledProperties(Category category);

	CrawledProperty GetCrawledProperty(Schema schema, Guid propset, string name);

	void AddCrawledProperty(CrawledProperty crawledProperty);

	void UpdateCrawledProperty(CrawledProperty crawledProperty);

	void SetHasMultipleValues(ManagedProperty managedProperty, bool hasMultipleValues);

	List<ManagedProperty> GetMappingsForCrawledProperty(Schema schema, CrawledProperty crawledProperty);

	List<CrawledProperty> GetMappedCrawledProperties(ManagedProperty managedProperty, int resultsCount);

	MappingCollection GetMappings(ManagedProperty managedProperty);

	List<Mapping> GetMappings(int schemaId);

	void SetMappingsPending(ManagedProperty managedProperty, MappingCollection mappings, int schemaId);

	void SetMappingsCommit(ManagedProperty managedProperty, int schemaId);

	void DeleteAllPendingMappingsForManagedProperty(ManagedProperty managedProperty, int schemaId);

	void DeleteAllMappingsForManagedProperty(ManagedProperty managedProperty, int schemaId);

	void AddAlias(int pid, string aliasName, int schemaId);

	void DeleteAlias(int pid, string aliasName, int schemaId);

	string[] GetAliases(int pid, int schemaId);

	List<ManagedPropertyAlias> GetAllAliases(int schemaId);

	List<ManagedPropertyOverride> GetOverrides();

	bool ContainsAlias(int pid, string aliasName, int schemaId);

	int AddSiteCollection(Guid siteCollectionId, Guid ownerTenantId);

	int GetSchemaIdBySiteCollectionId(Guid siteCollectionId, out int tenantSchemaId, out Guid tenantId);

	int AddTenant(Guid tenantId);

	int GetSchemaIdByTenantId(Guid tenantId);

	HashSet<int> GetChildSchemaIds(int schemaId);

	HashSet<Guid> GetChildSiteCollectionIds(int schemaId);

	SchemaDatabase.SchemaHighLevelInfo GetSchemaHighLevelInfo();

	void DeleteSchema(Schema schema);

	void SetManagedPropertyInternal(int pid, bool noDelete, bool noMap, bool hidden, bool isReadOnly);

	bool GrantAccessToCrawledPropertyForTenant(int schemaId, int crawledPropertyId);

	bool GrantAccessToManagedPropertyForTenant(int schemaId, int pid);
}
