using System;
using System.Collections.Generic;
using System.Security.Permissions;
using System.ServiceModel;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[ServiceContract]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISchemaOperations
{
	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract(Name = "GetManagedPropertiesWithParameters")]
	ManagedPropertyInfoCollection GetManagedProperties(string filterTerm, int includeMappedCrawledPropertiesNum, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract(Name = "GetManagedPropertiesWithParametersAll")]
	ManagedPropertyInfoCollection GetManagedProperties(string filterTerm, int includeMappedCrawledPropertiesNum, SearchObjectOwner owner, bool useFilterOnAliases);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract(Name = "GetManagedPropertiesWithParametersRefinable")]
	ManagedPropertyInfoCollection GetManagedProperties(SearchObjectOwner owner, bool refinableManagedProperties);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	ManagedPropertyInfoCollection QueryManagedProperties(string filterString, int count, string lastPropertyName, bool forward, int includeMappedCrawledPropertiesNum, bool useFilterOnAliases, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	ManagedPropertyInfo GetManagedProperty(string managedPropertyName, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	ManagedPropertyInfo CreateManagedProperty(string managedPropertyName, ManagedDataType type, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	ManagedPropertyInfo SetManagedPropertyMappings(ManagedPropertyInfo managedProperty, IEnumerable<MappingInfo> mappingCollection, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	string[] GetManagedPropertyAliases(ManagedPropertyInfo managedProperty, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void SetManagedPropertyAliases(ManagedPropertyInfo managedProperty, string[] aliases, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<MappingInfo> GetManagedPropertyMappings(ManagedPropertyInfo managedProperty, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void DeleteManagedProperty(ManagedPropertyInfo managedProperty, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	ManagedPropertyInfo UpdateManagedProperty(ManagedPropertyInfo managedProperty, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	CategoryInfoCollection GetAllCategories(SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<CrawledPropertyInfo> QueryCrawledProperties(CategoryInfo category, string findValue, int count, Guid lastPropset, string lastPropertyName, bool forward, bool includeManagedMappedProperties, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void DeleteCategory(CategoryInfo category, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	CategoryInfo UpdateCategory(string categoryName, CategoryInfo category, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	void DeleteUnmappedProperties(CategoryInfo category, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<CrawledPropertyInfo> GetAllCrawledProperties(string filterValue, string categoryName, int numManagedPropertyMapping, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	CrawledPropertyInfo UpdateCrawledProperty(CrawledPropertyInfo crawledProperty, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	List<CrawledPropertyInfo> GetMappedCrawledProperties(ManagedPropertyInfo managedProperty, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	CrawledPropertyInfo GetCrawledProperty(Guid propertySet, string name, int includeNumSamples, bool includeManagedMappedProperties, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	CrawledPropertyInfo PromoteImplicitCrawledProperty(CrawledPropertyInfo implicitCrawledProperty, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	ManagedPropertyInfoCollection GetMappedManagedProperties(CrawledPropertyInfo crawledProperty, SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	SearchSchemaConfigurationSettings ExportSchema(SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	IEnumerable<string> ImportSchema(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	IEnumerable<string> ImportSchemaWithRestrictions(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	IEnumerable<string> ImportSchemaMigration(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	IEnumerable<string> ImportSchemaWithRestrictionsMigration(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	AliasInfoCollection GetAllAliases(SearchObjectOwner owner);

	[FaultContract(typeof(SearchServiceApplicationFault))]
	[OperationContract]
	IEnumerable<string> GetAllFullTextIndexes(SearchObjectOwner owner);
}
