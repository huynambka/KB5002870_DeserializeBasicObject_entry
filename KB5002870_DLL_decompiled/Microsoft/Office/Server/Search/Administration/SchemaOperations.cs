using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Portability;
using Microsoft.SharePoint.Internal;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class SchemaOperations : ISchemaOperations
{
	private sealed class ImportSchemaFilter
	{
		public Predicate<ManagedPropertyInfo> Predicate { get; set; }

		public string Message { get; set; }
	}

	private sealed class SchemaOperationsFeatureConfiguration : ISchemaFeatureConfiguration
	{
		public bool IsSPO()
		{
			return SearchAdminUtils.IsSpo();
		}
	}

	private static readonly HashSet<string> ExcludedFullTextIndexes = new HashSet<string> { "SpTermsIdx" };

	private static readonly Guid KillSwitchImportIdenticallyNamedMPForSiteCollection = new Guid("DF2C9C5A-C61E-4923-9C1F-42EE50B93460");

	private static readonly Guid KillSwitchEnsureExpectedOverrides = new Guid("6d6b5b5a-34ca-4d47-bbc9-ee2e5c85314d");

	private static readonly Guid KillSwitchEnsureCheckAliasSchemaId = new Guid("7734E338-C7E0-4CE2-B22E-C32C107660DB");

	private static readonly Guid KillSwitchFilterMappingBySchemaForImport = new Guid("A8F9200C-3AEB-4A9D-BC3C-A938E4AF24A3");

	private static readonly Guid KillSwitchAddMissingAliasForExport = new Guid("b2c382f7-b427-43c2-ada5-2e73cacf7bb4");

	private static readonly Guid KillSwitchScanChildSchemasForTenantSchema = new Guid("90982E74-F298-47C3-96B0-6B4C981DCFBC");

	private readonly Func<ISchemaDatabase> createSchemaDatabase;

	private readonly IInternalSearchServiceApplication ssa;

	private readonly IIndexedSchema indexedSchema;

	internal ISchemaFeatureConfiguration FeatureConfiguration;

	internal SchemaOperations(Func<ISchemaDatabase> createSchemaDatabase, IInternalSearchServiceApplication ssa)
	{
		this.createSchemaDatabase = createSchemaDatabase;
		this.ssa = ssa;
		indexedSchema = new IndexedSchema(ssa);
		FeatureConfiguration = new SchemaOperationsFeatureConfiguration();
	}

	internal SchemaOperations(Func<ISchemaDatabase> createSchemaDatabase, IInternalSearchServiceApplication ssa, IIndexedSchema indexedSchema)
		: this(createSchemaDatabase, ssa)
	{
		this.indexedSchema = indexedSchema;
	}

	public ManagedPropertyInfoCollection GetManagedProperties(SearchObjectOwner owner, bool refinableManagedProperties)
	{
		return GetManagedProperties(null, 0, owner, useFilterOnAliases: false, refinableManagedProperties);
	}

	public List<ManagedPropertyInfo> GetManagedProperties()
	{
		return new List<ManagedPropertyInfo>(GetManagedProperties(null, 0, null));
	}

	private static ManagedPropertyInfo RetrievePropertyWithMappings(ManagedProperty managedProperty, int includeMappedCrawledPropertiesNum)
	{
		ManagedPropertyInfo managedPropertyInfo = new ManagedPropertyInfo(managedProperty);
		if (includeMappedCrawledPropertiesNum > 0)
		{
			managedPropertyInfo.MappedCrawledProperties = (from crawledProperty in managedProperty.GetMappedCrawledProperties(includeMappedCrawledPropertiesNum)
				select new CrawledPropertyInfo(crawledProperty)).ToList();
		}
		return managedPropertyInfo;
	}

	public ManagedPropertyInfoCollection GetManagedProperties(string filterString, int includeMappedCrawledPropertiesNum, SearchObjectOwner owner)
	{
		return GetManagedProperties(filterString, includeMappedCrawledPropertiesNum, owner, useFilterOnAliases: false, refinableManagedProperties: false);
	}

	public ManagedPropertyInfoCollection GetManagedProperties(string filterString, int includeMappedCrawledPropertiesNum, SearchObjectOwner owner, bool useFilterOnAliases)
	{
		return GetManagedProperties(filterString, includeMappedCrawledPropertiesNum, owner, useFilterOnAliases, refinableManagedProperties: false);
	}

	public ManagedPropertyInfoCollection GetManagedProperties(string filterString, int includeMappedCrawledPropertiesNum, SearchObjectOwner owner, bool useFilterOnAliases, bool refinableManagedProperties)
	{
		Schema schema = ((owner != null) ? GetSchema(owner) : GetSchema(includeHiddenProperties: false));
		ManagedPropertyInfoCollection managedPropertyInfoCollection = new ManagedPropertyInfoCollection();
		foreach (ManagedProperty allManagedProperty in schema.AllManagedProperties)
		{
			string[] aliases = allManagedProperty.GetAliases();
			if (filterString != null && allManagedProperty.Name.IndexOf(filterString, StringComparison.OrdinalIgnoreCase) < 0)
			{
				bool flag = false;
				if (useFilterOnAliases)
				{
					string[] array = aliases;
					foreach (string text in array)
					{
						if (text.IndexOf(filterString, StringComparison.OrdinalIgnoreCase) >= 0)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					continue;
				}
			}
			ManagedPropertyInfo managedPropertyInfo = RetrievePropertyWithMappings(allManagedProperty, includeMappedCrawledPropertiesNum);
			managedPropertyInfo.Aliases = aliases.ToList();
			if (refinableManagedProperties)
			{
				if (managedPropertyInfo.Refinable && managedPropertyInfo.RefinerConfiguration.Type == RefinerType.Deep)
				{
					managedPropertyInfoCollection.Add(managedPropertyInfo);
				}
			}
			else
			{
				managedPropertyInfoCollection.Add(managedPropertyInfo);
			}
		}
		managedPropertyInfoCollection.TotalCount = managedPropertyInfoCollection.Count();
		ULS.SendTraceTag(36287072u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaWrapper::GetManagedProperties  Owner: {0}, filterString: {1}, includeMappedCrawledPropertiesNum: {2}, useFilterOnAliases: {3} refinableManagedProperties: {4} manage properties found: {5}", owner.ToString(), filterString, includeMappedCrawledPropertiesNum, useFilterOnAliases, refinableManagedProperties, managedPropertyInfoCollection.Count());
		return managedPropertyInfoCollection;
	}

	private static int ForwardCompare(ManagedPropertyInfo lhs, ManagedPropertyInfo rhs)
	{
		return string.Compare(lhs.Name, rhs.Name, StringComparison.OrdinalIgnoreCase);
	}

	private static int BackwardCompare(ManagedPropertyInfo lhs, ManagedPropertyInfo rhs)
	{
		return -ForwardCompare(lhs, rhs);
	}

	public ManagedPropertyInfoCollection QueryManagedProperties(string filterString, int count, string lastPropertyName, bool forward, int includeMappedCrawledPropertiesNum, bool useFilterOnAliases, SearchObjectOwner owner)
	{
		Schema schema = ((owner != null) ? GetSchema(owner, includeHiddenProperties: true) : GetSchema(includeHiddenProperties: true));
		SchemaWrapper schemaWrapper = GetSchemaWrapper(schema);
		int totalCount;
		ManagedPropertyInfoCollection managedPropertyInfoCollection = new ManagedPropertyInfoCollection(schemaWrapper.QueryManagedProperties(filterString, count, lastPropertyName, forward, includeMappedCrawledPropertiesNum, useFilterOnAliases, out totalCount));
		managedPropertyInfoCollection.TotalCount = totalCount;
		return managedPropertyInfoCollection;
	}

	public ManagedPropertyInfo CreateManagedProperty(string managedPropertyName, ManagedDataType type, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		ManagedProperty managedProperty = schema.AllManagedProperties.Create(managedPropertyName, type);
		return new ManagedPropertyInfo(managedProperty);
	}

	public ManagedPropertyInfo SetManagedPropertyMappings(ManagedPropertyInfo managedProperty, IEnumerable<MappingInfo> mappingCollection, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		ManagedProperty managedProperty2 = GetManagedProperty(managedProperty.Pid, schema);
		MappingCollection mappingCollection2 = new MappingCollection();
		foreach (Mapping item in mappingCollection.Select((MappingInfo mappingInfo) => mappingInfo.GetBackendMapping()))
		{
			mappingCollection2.Add(item);
		}
		MappingCollection mappings = managedProperty2.GetMappings();
		if (mappings.Count == mappingCollection2.Count)
		{
			bool flag = true;
			int num = 0;
			while (flag && num < mappings.Count)
			{
				Mapping mapping = mappings[num];
				Mapping mapping2 = mappingCollection2[num];
				flag &= mapping.CrawledPropset == mapping2.CrawledPropset && mapping.CrawledPropertyName == mapping2.CrawledPropertyName;
				num++;
			}
			if (flag)
			{
				return new ManagedPropertyInfo(managedProperty2);
			}
		}
		SchemaWrapper wrapper = GetSchemaWrapper(schema);
		foreach (CrawledPropertyInfo item2 in from mapping3 in mappingCollection2
			select wrapper.GetCrawledProperty(mapping3.CrawledPropset, mapping3.CrawledPropertyName, 0, includeManagedMappedProperties: false) into crawledProperty
			where crawledProperty.IsImplicit
			select crawledProperty)
		{
			PromoteImplicitCrawledProperty(item2, schema);
		}
		return new ManagedPropertyInfo(SetManagedPropertyMappings(schema, managedProperty2, mappingCollection2));
	}

	public List<MappingInfo> GetManagedPropertyMappings(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		ManagedProperty managedProperty2 = GetManagedProperty(managedProperty.Name, schema);
		MappingCollection mappings = managedProperty2.GetMappings();
		List<MappingInfo> list = new List<MappingInfo>();
		if (mappings != null)
		{
			foreach (Mapping item in mappings)
			{
				Mapping mapping = item;
				if (mapping != null)
				{
					list.Add(new MappingInfo(mapping));
				}
			}
		}
		return list;
	}

	public void SetManagedPropertyAliases(ManagedPropertyInfo managedProperty, string[] aliases, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		ManagedProperty managedProperty2 = GetManagedProperty(managedProperty.Pid, schema);
		string[] aliases2 = managedProperty2.GetAliases();
		bool flag = false;
		string[] array = aliases2;
		foreach (string text in array)
		{
			if (Array.IndexOf(aliases, text) == -1)
			{
				managedProperty2.DeleteAlias(text);
				flag = true;
			}
		}
		foreach (string text2 in aliases)
		{
			if (Array.IndexOf(aliases2, text2) == -1)
			{
				managedProperty2.AddAlias(text2);
				flag = true;
			}
		}
		if (flag && !schema.IsSchema(managedProperty2.schemaId))
		{
			managedProperty2.SetAliasesOverridden(aliasesOverridden: true, isTenantMove: false);
			managedProperty2.Update();
		}
	}

	public string[] GetManagedPropertyAliases(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		return GetManagedPropertyInfo(managedProperty.Name, includeAliases: true, includeMappedCrawledProperties: false, schema).Aliases.ToArray();
	}

	public ManagedPropertyInfo GetManagedProperty(string managedPropertyName, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		return GetManagedPropertyInfo(managedPropertyName, includeAliases: true, includeMappedCrawledProperties: true, schema);
	}

	public void DeleteManagedProperty(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		ManagedProperty managedProperty2;
		try
		{
			managedProperty2 = schema.AllManagedProperties[managedProperty.Pid];
		}
		catch (KeyNotFoundException)
		{
			return;
		}
		string[] aliases = managedProperty2.GetAliases();
		foreach (string aliasName in aliases)
		{
			managedProperty2.DeleteAlias(aliasName);
		}
		managedProperty2.DeleteAllMappings();
		managedProperty2.Delete();
	}

	public ManagedPropertyInfo UpdateManagedProperty(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		ManagedProperty property = GetManagedProperty(managedProperty.Pid, schema);
		if (schema.IsSchema(property.schemaId))
		{
			if (managedProperty.HasChangedOwned(property))
			{
				managedProperty.FillBackendManagedProperty(ref property);
				property.Update();
			}
		}
		else if (managedProperty.HasChangedOverridden(property))
		{
			managedProperty.FillOverriddenBackendManagedProperty(ref property);
			property.Update();
		}
		return new ManagedPropertyInfo(property);
	}

	public CategoryInfoCollection GetAllCategories(SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		return new CategoryInfoCollection(from Category category in schema.AllCategories
			select new CategoryInfo(category));
	}

	public List<CrawledPropertyInfo> QueryCrawledProperties(CategoryInfo category, string findString, int count, Guid lastPropset, string lastPropertyName, bool forward, bool includeManagedMappedProperties, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		Category category2 = null;
		if (category != null && !string.IsNullOrWhiteSpace(category.Name))
		{
			category2 = GetCategory(schema, category.Name);
			if (category2 == null)
			{
				return new List<CrawledPropertyInfo>();
			}
		}
		SchemaWrapper schemaWrapper = GetSchemaWrapper(schema);
		return new List<CrawledPropertyInfo>(schemaWrapper.QueryCrawledProperties(category2, findString, count, lastPropset, lastPropertyName, forward, includeManagedMappedProperties));
	}

	public List<CrawledPropertyInfo> GetAllCrawledProperties(string filterString, string categoryName, int numManagedPropertyMapping, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		IEnumerable enumerable = null;
		enumerable = (string.IsNullOrWhiteSpace(categoryName) ? schema.QueryCrawledProperties(filterString, 0, default(Guid), null, forwardDirection: true) : ((!string.IsNullOrWhiteSpace(filterString)) ? schema.Database.QueryCrawledProperties(schema, categoryName, filterString, 0, default(Guid), null, forward: true) : schema.Database.GetAllCrawledProperties(schema, categoryName)));
		if (numManagedPropertyMapping > -1)
		{
			List<CrawledPropertyInfo> list = new List<CrawledPropertyInfo>();
			{
				foreach (CrawledProperty item in enumerable)
				{
					CrawledPropertyInfo crawledPropertyInfo = new CrawledPropertyInfo(item);
					List<ManagedProperty> mappingsForCrawledProperty = schema.Database.GetMappingsForCrawledProperty(schema, item);
					int num = 0;
					foreach (ManagedProperty item2 in mappingsForCrawledProperty)
					{
						crawledPropertyInfo.MappedManagedProperties.Add(new ManagedPropertyInfo(item2));
						num++;
						if (numManagedPropertyMapping == 0)
						{
						}
					}
					list.Add(crawledPropertyInfo);
				}
				return list;
			}
		}
		return (from cProp in enumerable.OfType<CrawledProperty>()
			select new CrawledPropertyInfo(cProp)).ToList();
	}

	public CrawledPropertyInfo GetCrawledProperty(Guid propertySet, string name, int includeNumSamples, bool includeManagedMappedProperties, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		SchemaWrapper schemaWrapper = GetSchemaWrapper(schema);
		return schemaWrapper.GetCrawledProperty(propertySet, name, includeNumSamples, includeManagedMappedProperties);
	}

	public CrawledPropertyInfo PromoteImplicitCrawledProperty(CrawledPropertyInfo implicitCp, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		CrawledProperty explicitCp;
		try
		{
			explicitCp = GetCrawledProperty(implicitCp.Propset, schema, implicitCp.Name);
		}
		catch (ObjectNotFoundException)
		{
			explicitCp = PromoteImplicitCrawledProperty(implicitCp, schema);
		}
		foreach (ManagedPropertyInfo mappedManagedProperty in implicitCp.MappedManagedProperties)
		{
			ManagedProperty property;
			if (schema.AllManagedProperties.Contains(mappedManagedProperty.Name))
			{
				property = GetManagedProperty(mappedManagedProperty.Name, schema);
			}
			else
			{
				property = schema.AllManagedProperties.Create(mappedManagedProperty.Name, mappedManagedProperty.ManagedType);
				mappedManagedProperty.FillBackendManagedProperty(ref property);
				ApplyWorkaroundsFromPropertyReporter(property);
				property.Update();
			}
			MappingCollection mappings = property.GetMappings();
			if (!mappings.Any((Mapping mapping) => mapping.CrawledPropset == explicitCp.Propset && mapping.CrawledPropertyName == explicitCp.Name))
			{
				mappings.Add(new Mapping
				{
					CrawledPropertyName = explicitCp.Name,
					CrawledPropset = explicitCp.Propset,
					ManagedPid = property.PID
				});
				SetManagedPropertyMappings(schema, property, mappings);
			}
		}
		return GetCrawledProperty(explicitCp.Propset, explicitCp.Name, 0, includeManagedMappedProperties: true, owner);
	}

	private static CrawledProperty PromoteImplicitCrawledProperty(CrawledPropertyInfo implicitCp, Schema schema)
	{
		Category category = GetCategory(schema, implicitCp.Propset);
		CrawledProperty crawledProperty = category.CreateCrawledProperty(implicitCp.Name, implicitCp.IsNameEnum, implicitCp.Propset);
		crawledProperty.IsMappedToContents = implicitCp.IsMappedToContents;
		crawledProperty.Update();
		ULS.SendTraceTag(6563541u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations--Promoted implicit crawled property {0}: {1}.", crawledProperty.Propset, crawledProperty.crawledPropertyId);
		return crawledProperty;
	}

	private static void ApplyWorkaroundsFromPropertyReporter(ManagedProperty property)
	{
		string name = property.Name;
		if (name.EndsWith("OWSHTML", StringComparison.OrdinalIgnoreCase) || name.EndsWith("OWSMTXT", StringComparison.OrdinalIgnoreCase))
		{
			property.MaxCharactersInPropertyStoreForRetrieval = 2097152;
		}
		if (name.EndsWith("OWSUSER", StringComparison.OrdinalIgnoreCase))
		{
			property.HasMultipleValues = true;
		}
		if (!name.EndsWith("OWSUSER", StringComparison.OrdinalIgnoreCase))
		{
			property.SafeForAnonymous = true;
		}
	}

	public CrawledPropertyInfo UpdateCrawledProperty(CrawledPropertyInfo crawledProperty, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		CrawledProperty cProp = GetCrawledProperty(crawledProperty.Propset, schema, crawledProperty.Name);
		if (crawledProperty.HasChanged(cProp))
		{
			crawledProperty.FillBackendCrawledProperty(ref cProp);
			cProp.Update();
		}
		return new CrawledPropertyInfo(cProp);
	}

	public void DeleteCategory(CategoryInfo category, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		Category category2 = GetCategory(schema, category.Name);
		category2.Delete();
	}

	public CategoryInfo UpdateCategory(string categoryName, CategoryInfo category, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		Category cat = GetCategory(schema, categoryName);
		category.FillBackendCategory(ref cat);
		cat.Update();
		return new CategoryInfo(cat);
	}

	public void DeleteUnmappedProperties(CategoryInfo category, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		Category category2 = GetCategory(schema, category.Name);
		category2.DeleteUnmappedProperties();
	}

	public List<CrawledPropertyInfo> GetMappedCrawledProperties(ManagedPropertyInfo managedProperty, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		ManagedProperty managedProperty2 = GetManagedProperty(managedProperty.Pid, schema);
		List<CrawledProperty> mappedCrawledProperties = managedProperty2.GetMappedCrawledProperties(0);
		return new List<CrawledPropertyInfo>(mappedCrawledProperties.Select((CrawledProperty crawledProperty) => new CrawledPropertyInfo(crawledProperty)));
	}

	public ManagedPropertyInfoCollection GetMappedManagedProperties(CrawledPropertyInfo crawledProperty, SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		CrawledProperty crawledProperty2 = schema.GetCrawledProperty(crawledProperty.Propset, crawledProperty.Name);
		IEnumerable mappedManagedProperties = crawledProperty2.GetMappedManagedProperties();
		return new ManagedPropertyInfoCollection(from prop in mappedManagedProperties.OfType<ManagedProperty>()
			select new ManagedPropertyInfo(prop));
	}

	public SearchSchemaConfigurationSettings ExportSchema(SearchObjectOwner owner)
	{
		try
		{
			Schema schema = GetSchema(owner, includeHiddenProperties: true);
			SearchSchemaConfigurationSettings searchSchemaConfigurationSettings = new SearchSchemaConfigurationSettings();
			searchSchemaConfigurationSettings.ManagedProperties = new ManagedPropertyInfoCollection();
			searchSchemaConfigurationSettings.CategoriesAndCrawledProperties = new Dictionary<Guid, CrawledPropertyInfoCollection>();
			searchSchemaConfigurationSettings.Mappings = new MappingInfoCollection();
			searchSchemaConfigurationSettings.Overrides = new OverrideInfoCollection();
			searchSchemaConfigurationSettings.Aliases = new AliasInfoCollection();
			SearchSchemaConfigurationSettings searchSchemaConfigurationSettings2 = searchSchemaConfigurationSettings;
			if (schema.IsSchemaWithoutModifications || owner.SPWebId != Guid.Empty)
			{
				return searchSchemaConfigurationSettings2;
			}
			int schemaId = schema.GetSchemaIdForRead();
			searchSchemaConfigurationSettings2.ManagedProperties.AddRange(from x in schema.AllManagedProperties
				where x.schemaId == schemaId && !x.SystemDefined
				select new ManagedPropertyInfo(x));
			ExportOverrides(searchSchemaConfigurationSettings2, schema, schemaId);
			CategoryCollection allCategories = schema.AllCategories;
			foreach (Category item in allCategories)
			{
				foreach (CrawledProperty item2 in from x in item.GetAllCrawledProperties()
					where x.schemaId == schemaId
					select x)
				{
					if (!searchSchemaConfigurationSettings2.CategoriesAndCrawledProperties.TryGetValue(item2.propset, out var value))
					{
						value = new CrawledPropertyInfoCollection();
						searchSchemaConfigurationSettings2.CategoriesAndCrawledProperties[item2.propset] = value;
					}
					value.Add(new CrawledPropertyInfo(item2));
				}
			}
			ExportMappings(schema, searchSchemaConfigurationSettings2, schemaId);
			foreach (ManagedPropertyAlias alias in from x in schema.GetAllAliases()
				where x.SchemaId == schemaId
				select x)
			{
				AliasInfoCollection aliases = searchSchemaConfigurationSettings2.Aliases;
				Func<AliasInfo, bool> predicate = (AliasInfo x) => x.Name == alias.Name;
				AliasInfo aliasInfo = aliases.FirstOrDefault(predicate);
				if (aliasInfo != null)
				{
					ULS.SendTraceTag(19170974u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Monitorable, "SchemaOperations::Export--Warning: Duplicate alias detected in schema {0}. Alias for managed property {1} will be exported while duplicate alias for {2} will be skipped.", aliasInfo.SchemaId, aliasInfo.ManagedPid, alias.ManagedPropertyPID);
					continue;
				}
				searchSchemaConfigurationSettings2.Aliases.Add(new AliasInfo(alias));
				if (SPKillSwitch.IsActivated(KillSwitchEnsureExpectedOverrides, "02/01/2017", "Ensure expected overrides in exported schema."))
				{
					continue;
				}
				ULS.SendTraceTag(22819298u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::ExportAliases: expected overrides are not enforced.");
				int managedPropertyPID = alias.ManagedPropertyPID;
				if (IsOverrideNeeded(schema, searchSchemaConfigurationSettings2, managedPropertyPID))
				{
					OverrideInfo overrideInfo = CreateOverrideForPid(searchSchemaConfigurationSettings2, schema, managedPropertyPID);
					if (overrideInfo != null)
					{
						overrideInfo.AliasesOverridden = true;
					}
				}
			}
			ExportObsoleteOOTBProperties(searchSchemaConfigurationSettings2);
			return searchSchemaConfigurationSettings2;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2115803u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Export--Exception: {0}", ex.ToString());
			if (ex.GetType() == typeof(SchemaExportException))
			{
				throw;
			}
			throw new SchemaExportException(StringResourceManager.GetString(LocStringId.Export_UnknownError), ex);
		}
	}

	public IEnumerable<string> ImportSchema(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema)
	{
		return ImportSchemaInternal(owner, importSchema, isTenantMove: false);
	}

	private IEnumerable<string> ImportSchemaInternal(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove)
	{
		List<string> warnings = new List<string>();
		List<string> errors = new List<string>();
		try
		{
			Schema schema = GetSchema(owner, includeHiddenProperties: true);
			if (schema.IsCentralAdmin)
			{
				errors.Add(StringResourceManager.GetString(LocStringId.Import_CannotImportCentralAdminSchema));
				throw new SchemaImportException(errors);
			}
			Dictionary<int, int> newPids = new Dictionary<int, int>();
			if (importSchema.ManagedProperties != null)
			{
				foreach (ManagedPropertyInfo managedProperty in importSchema.ManagedProperties)
				{
					List<string> errors2 = errors;
					Action action = delegate
					{
						ImportManagedProperty(schema, managedProperty, newPids, warnings, (importSchema.Overrides != null) ? importSchema.Overrides.SingleOrDefault((OverrideInfo x) => x.ManagedPid == managedProperty.Pid) : null, isTenantMove);
					};
					WrapImportException(errors2, action);
				}
			}
			if (importSchema.Overrides != null)
			{
				foreach (OverrideInfo schemaOverride in importSchema.Overrides)
				{
					List<string> errors3 = errors;
					Action action2 = delegate
					{
						ImportOverride(schema, schemaOverride, newPids, warnings, errors, isTenantMove);
					};
					WrapImportException(errors3, action2);
				}
			}
			if (importSchema.CategoriesAndCrawledProperties != null)
			{
				foreach (KeyValuePair<Guid, CrawledPropertyInfoCollection> categoriesAndCrawledProperty in importSchema.CategoriesAndCrawledProperties)
				{
					foreach (CrawledPropertyInfo crawledProperty in categoriesAndCrawledProperty.Value)
					{
						List<string> errors4 = errors;
						Action action3 = delegate
						{
							ImportCrawledProperty(schema, crawledProperty, warnings);
						};
						WrapImportException(errors4, action3);
					}
				}
			}
			if (importSchema.CrawledProperties != null)
			{
				foreach (CrawledPropertyInfo crawledProperty2 in importSchema.CrawledProperties)
				{
					List<string> errors5 = errors;
					Action action4 = delegate
					{
						ImportCrawledProperty(schema, crawledProperty2, warnings);
					};
					WrapImportException(errors5, action4);
				}
			}
			if (importSchema.Mappings != null)
			{
				foreach (MappingInfo schemaMapping in importSchema.Mappings)
				{
					List<string> errors6 = errors;
					Action action5 = delegate
					{
						ImportMapping(schema, schemaMapping, newPids, warnings);
					};
					WrapImportException(errors6, action5);
				}
			}
			if (importSchema.Aliases != null)
			{
				foreach (AliasInfo schemaAlias in importSchema.Aliases)
				{
					List<string> errors7 = errors;
					Action action6 = delegate
					{
						ImportAlias(schema, schemaAlias, newPids, warnings, isTenantMove);
					};
					WrapImportException(errors7, action6);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2115804u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Import--Exception: {0}", ex.ToString());
			if (ex.GetType() == typeof(SchemaImportException))
			{
				throw;
			}
			errors.Add(StringResourceManager.GetString(LocStringId.Import_UnknownError));
			throw new SchemaImportException(errors, ex);
		}
		if (errors.Count != 0)
		{
			Exception ex2 = new SchemaImportException(errors);
			ULS.SendTraceTag(2115805u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Import--Exception: {0}", ex2.ToString());
			throw ex2;
		}
		return warnings;
	}

	public IEnumerable<string> ImportSchemaWithRestrictions(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema)
	{
		return ImportSchemaWithRestrictionsInternal(owner, importSchema, isTenantMove: false);
	}

	private IEnumerable<string> ImportSchemaWithRestrictionsInternal(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove)
	{
		List<string> list = new List<string>();
		List<ImportSchemaFilter> list2 = new List<ImportSchemaFilter>();
		list2.Add(new ImportSchemaFilter
		{
			Predicate = (ManagedPropertyInfo property) => property.ManagedType != ManagedDataType.YesNo && property.ManagedType != ManagedDataType.Text,
			Message = StringResourceManager.GetString(LocStringId.Import_InvalidManagedPropertyType)
		});
		list2.Add(new ImportSchemaFilter
		{
			Predicate = (ManagedPropertyInfo property) => property.Refinable || property.Sortable,
			Message = StringResourceManager.GetString(LocStringId.Import_SortableOrRefinableManagedProperty)
		});
		List<ImportSchemaFilter> filters = list2;
		SearchSchemaConfigurationSettings importSchema2 = FilterSchemaSettings(filters, importSchema, list);
		list.AddRange(ImportSchemaInternal(owner, importSchema2, isTenantMove));
		return list;
	}

	public IEnumerable<string> ImportSchemaMigration(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove)
	{
		return ImportSchemaInternal(owner, importSchema, isTenantMove);
	}

	public IEnumerable<string> ImportSchemaWithRestrictionsMigration(SearchObjectOwner owner, SearchSchemaConfigurationSettings importSchema, bool isTenantMove)
	{
		return ImportSchemaWithRestrictionsInternal(owner, importSchema, isTenantMove);
	}

	public AliasInfoCollection GetAllAliases(SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		IEnumerable<AliasInfo> enumerable = from alias in schema.GetAllAliases()
			select new AliasInfo(alias);
		return new AliasInfoCollection(enumerable);
	}

	public IEnumerable<string> GetAllFullTextIndexes(SearchObjectOwner owner)
	{
		Schema schema = GetSchema(owner);
		HashSet<string> hashSet = new HashSet<string>();
		foreach (ManagedProperty allManagedProperty in schema.AllManagedProperties)
		{
			if (allManagedProperty.Searchable)
			{
				string fullTextIndex = allManagedProperty.FullTextIndex;
				if (!string.IsNullOrWhiteSpace(fullTextIndex) && !ExcludedFullTextIndexes.Contains(fullTextIndex))
				{
					hashSet.Add(fullTextIndex);
				}
			}
		}
		return hashSet;
	}

	private static void ExportOverrides(SearchSchemaConfigurationSettings exportSchema, Schema schema, int schemaId)
	{
		bool flag = schema.IsTenant && !schema.IsSiteCollection;
		bool isSiteCollection = schema.IsSiteCollection;
		HashSet<int> childSchemaIds = schema.GetChildSchemaIds();
		IOrderedEnumerable<ManagedPropertyOverride> orderedEnumerable = from x in schema.GetOverrides()
			where x.SchemaId == schemaId || childSchemaIds.Contains(x.SchemaId)
			orderby x.SchemaId
			select x;
		List<ManagedPropertyAlias> list = null;
		List<Mapping> list2 = null;
		foreach (ManagedPropertyOverride propertyOverride in orderedEnumerable)
		{
			if (!schema.AllManagedProperties.Contains(propertyOverride.ManagedPropertyPid))
			{
				ULS.SendTraceTag(21848783u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Export--Warning: ExportOverrides tried to accesss a managed property {0} which cannot be found from current schema.", propertyOverride.ManagedPropertyPid);
				continue;
			}
			ManagedProperty managedProperty = schema.AllManagedProperties[propertyOverride.ManagedPropertyPid];
			if (ManagedProperty.IsSystemPid(propertyOverride.ManagedPropertyPid) && OOTBSchemaInformation.ContainsProperty(propertyOverride.ManagedPropertyPid))
			{
				if (propertyOverride.SchemaId == schemaId && !exportSchema.Overrides.TryAdd(new OverrideInfo(propertyOverride)))
				{
					ULS.SendTraceTag(22819299u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Export--Warning: It's an OOTB property. ExportOverrides tried to add an existing override (override.ManagedPropertyPid={0}, override.SchemaId={1}) to exported schema.", propertyOverride.ManagedPropertyPid, propertyOverride.SchemaId);
				}
				continue;
			}
			if (isSiteCollection && !exportSchema.Overrides.TryAdd(new OverrideInfo(propertyOverride)))
			{
				ULS.SendTraceTag(22819328u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Export--Warning: It's a site collection export. ExportOverrides tried to add an existing override (override.ManagedPropertyPid={0}, override.SchemaId={1}) to exported schema.", propertyOverride.ManagedPropertyPid, propertyOverride.SchemaId);
			}
			if (exportSchema.ManagedProperties.Contains(managedProperty.Name))
			{
				continue;
			}
			ManagedPropertyInfo managedPropertyInfo = new ManagedPropertyInfo(managedProperty);
			managedPropertyInfo.TokenNormalization = propertyOverride.TokenNormalization;
			ManagedPropertyInfo item = managedPropertyInfo;
			exportSchema.ManagedProperties.Add(item);
			if (!flag || managedProperty.schemaId != 0)
			{
				continue;
			}
			if (!propertyOverride.AliasesOverridden || propertyOverride.SchemaId > schemaId)
			{
				if (list == null)
				{
					list = schema.GetAllAliases();
				}
				exportSchema.Aliases.AddRange(from x in list
					where x.ManagedPropertyPID == propertyOverride.ManagedPropertyPid && x.SchemaId < schemaId
					select new AliasInfo(x));
			}
			if (!propertyOverride.MappingsOverridden || propertyOverride.SchemaId > schemaId)
			{
				if (list2 == null)
				{
					list2 = schema.GetPropertyMappings();
				}
				exportSchema.Mappings.AddRange(from x in list2
					where x.ManagedPid == propertyOverride.ManagedPropertyPid && x.SchemaId < schemaId
					select new MappingInfo(x));
			}
		}
	}

	private static void ExportMappings(Schema schema, SearchSchemaConfigurationSettings exportSchema, int schemaId)
	{
		List<Mapping> propertyMappings = schema.GetPropertyMappings();
		exportSchema.Mappings.AddRange(from x in propertyMappings
			where x.SchemaId == schemaId
			select new MappingInfo(x));
		if (!SPKillSwitch.IsActivated(KillSwitchScanChildSchemasForTenantSchema, "03/31/2017", "Scan child schema to detect any managed property need to be promoted to tenant schema."))
		{
			if (schema.IsTenant && !schema.IsSiteCollection)
			{
				ULS.SendTraceTag(22405138u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::ExportMappings: Current schema is a tenant schema (schemaId={0}). The programe will perform AddPromotedMappingsAndPropertiesToTenantSchema for current tenant schema.", schemaId);
				AddPromotedMappingsAndPropertiesToTenantSchema(schema, exportSchema);
				HashSet<Schema> childSchemas = schema.GetChildSchemas();
				foreach (Schema item in childSchemas)
				{
					ULS.SendTraceTag(25200519u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::ExportMappings: Tenant schema (TenantSchemaId={0}) is about to scan its child schema (ChildSchemaId={1}).", schemaId, item.GetSchemaIdForRead());
					AddPromotedMappingsAndPropertiesToTenantSchema(item, exportSchema);
				}
			}
		}
		else
		{
			ULS.SendTraceTag(22405139u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::ExportMappings: KillSwitchScanChildSchemasForTenantSchema is active and avoid scan child schemas in tenant schema.");
			Dictionary<Tuple<Guid, string>, List<Mapping>> dictionary = new Dictionary<Tuple<Guid, string>, List<Mapping>>();
			foreach (Mapping item2 in propertyMappings)
			{
				Tuple<Guid, string> key = Tuple.Create(item2.CrawledPropset, item2.CrawledPropertyName);
				if (!dictionary.TryGetValue(key, out var value))
				{
					value = (dictionary[key] = new List<Mapping>());
				}
				value.Add(item2);
			}
			foreach (List<Mapping> value3 in dictionary.Values)
			{
				if (!value3.Any((Mapping m) => m.SchemaId == schemaId))
				{
					continue;
				}
				foreach (Mapping item3 in value3.Where((Mapping m) => m.SchemaId == 0 && !ManagedProperty.IsSystemPid(m.ManagedPid)))
				{
					if (schema.AllManagedProperties.Contains(item3.ManagedPid))
					{
						ManagedProperty managedProperty = schema.AllManagedProperties[item3.ManagedPid];
						if (!exportSchema.ManagedProperties.Contains(managedProperty.Name))
						{
							exportSchema.Mappings.Add(new MappingInfo(item3));
							exportSchema.ManagedProperties.Add(new ManagedPropertyInfo(managedProperty));
						}
					}
				}
			}
		}
		MappingInfoCollection mappingInfoCollection = new MappingInfoCollection();
		foreach (MappingInfo mapping in exportSchema.Mappings)
		{
			Guid crawledPropset = mapping.CrawledPropset;
			string name = mapping.CrawledPropertyName;
			try
			{
				if (!exportSchema.CategoriesAndCrawledProperties.TryGetValue(crawledPropset, out var value2))
				{
					CrawledPropertyInfoCollection crawledPropertyInfoCollection = new CrawledPropertyInfoCollection();
					crawledPropertyInfoCollection.Add(new CrawledPropertyInfo(schema.GetCrawledProperty(crawledPropset, name)));
					value2 = crawledPropertyInfoCollection;
					exportSchema.CategoriesAndCrawledProperties[crawledPropset] = value2;
				}
				else if (!value2.Any((CrawledPropertyInfo x) => x.Name == name))
				{
					value2.Add(new CrawledPropertyInfo(schema.GetCrawledProperty(crawledPropset, name)));
				}
				mappingInfoCollection.Add(mapping);
			}
			catch (ObjectNotFoundException ex)
			{
				ULS.SendTraceTag(8209349u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Unexpected, "SchemaOperations::Export--Exception: {0}", ex.ToString());
			}
			if (SPKillSwitch.IsActivated(KillSwitchEnsureExpectedOverrides, "02/01/2017", "Ensure expected overrides in exported schema."))
			{
				continue;
			}
			ULS.SendTraceTag(22819329u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::ExportMappings: expected overrides are not enforced.");
			int managedPid = mapping.ManagedPid;
			if (IsOverrideNeeded(schema, exportSchema, managedPid))
			{
				OverrideInfo overrideInfo = CreateOverrideForPid(exportSchema, schema, managedPid);
				if (overrideInfo != null)
				{
					overrideInfo.MappingsOverridden = true;
				}
			}
		}
		exportSchema.Mappings = mappingInfoCollection;
	}

	private static void AddPromotedMappingsAndPropertiesToTenantSchema(Schema schema, SearchSchemaConfigurationSettings exportSchema)
	{
		int schemaId = schema.GetSchemaIdForRead();
		List<Mapping> propertyMappings = schema.GetPropertyMappings();
		Dictionary<Tuple<Guid, string>, List<Mapping>> dictionary = new Dictionary<Tuple<Guid, string>, List<Mapping>>();
		foreach (Mapping item in propertyMappings)
		{
			Tuple<Guid, string> key = Tuple.Create(item.CrawledPropset, item.CrawledPropertyName);
			if (!dictionary.TryGetValue(key, out var value))
			{
				value = (dictionary[key] = new List<Mapping>());
			}
			value.Add(item);
		}
		foreach (List<Mapping> value2 in dictionary.Values)
		{
			if (!value2.Any((Mapping m) => m.SchemaId == schemaId))
			{
				continue;
			}
			foreach (Mapping item2 in value2.Where((Mapping m) => m.SchemaId == 0 && !ManagedProperty.IsSystemPid(m.ManagedPid)))
			{
				ULS.SendTraceTag(22405141u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::ExportMappings: There is a global mapping that maps to an MP (pid={0}, schemaId={1}) to be promoted to tenant schema.", item2.ManagedPid, schemaId);
				if (schema.AllManagedProperties.Contains(item2.ManagedPid))
				{
					ManagedProperty managedProperty = schema.AllManagedProperties[item2.ManagedPid];
					if (!exportSchema.ManagedProperties.Contains(managedProperty.Name))
					{
						exportSchema.ManagedProperties.Add(new ManagedPropertyInfo(managedProperty));
					}
					exportSchema.Mappings.TryAdd(new MappingInfo(item2));
					ULS.SendTraceTag(22405142u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::ExportMappings: The MP (pid={0}, schemaId={1}) that needs to be promoted to tenant schema has been exported to tenant schema.", item2.ManagedPid, schemaId);
				}
				else
				{
					ULS.SendTraceTag(22405143u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::ExportMappings: The MP (pid={0}) that needs to be promoted to tenant schema is not retrievable from current schema (schemaId={1}).", item2.ManagedPid, schemaId);
				}
			}
		}
	}

	private static void ExportObsoleteOOTBProperties(SearchSchemaConfigurationSettings exportSchema)
	{
		ManagedPropertyInfo[] array = exportSchema.ManagedProperties.Where((ManagedPropertyInfo x) => !ManagedProperty.IsSystemPid(x.Pid)).ToArray();
		int num = ((array.Length > 0) ? array.Max((ManagedPropertyInfo x) => x.Pid) : 1000);
		Dictionary<int, int> pidMappings = new Dictionary<int, int>();
		foreach (ManagedPropertyInfo item in exportSchema.ManagedProperties.Where((ManagedPropertyInfo x) => ManagedProperty.IsSystemPid(x.Pid) && !OOTBSchemaInformation.ContainsProperty(x.Pid)))
		{
			int num2 = ++num;
			pidMappings.Add(item.Pid, num2);
			item.Pid = num2;
		}
		if (pidMappings.Count <= 0)
		{
			return;
		}
		foreach (OverrideInfo item2 in exportSchema.Overrides.Where((OverrideInfo o) => pidMappings.ContainsKey(o.ManagedPid)))
		{
			item2.ManagedPid = pidMappings[item2.ManagedPid];
		}
		foreach (AliasInfo item3 in exportSchema.Aliases.Where((AliasInfo o) => pidMappings.ContainsKey(o.ManagedPid)))
		{
			item3.ManagedPid = pidMappings[item3.ManagedPid];
		}
		foreach (MappingInfo item4 in exportSchema.Mappings.Where((MappingInfo o) => pidMappings.ContainsKey(o.ManagedPid)))
		{
			item4.ManagedPid = pidMappings[item4.ManagedPid];
		}
	}

	private static OverrideInfo CreateOverrideForPid(SearchSchemaConfigurationSettings exportSchema, Schema schema, int pid)
	{
		string name = Convert.ToString(pid);
		OverrideInfo overrideInfo = null;
		if (exportSchema.Overrides.Contains(name))
		{
			overrideInfo = exportSchema.Overrides[name];
		}
		else
		{
			bool tokenNormalization = true;
			string extraProperties = null;
			int entityExtractorBitMap = 0;
			int schemaIdForRead = schema.GetSchemaIdForRead();
			ManagedProperty managedPropertyByPid = GetManagedPropertyByPid(schema, pid);
			if (managedPropertyByPid != null)
			{
				tokenNormalization = managedPropertyByPid.tokenNormalization;
				extraProperties = managedPropertyByPid.extraProperties;
				entityExtractorBitMap = managedPropertyByPid.entityExtractorBitMap;
			}
			ManagedPropertyOverride managedPropertyOverride = new ManagedPropertyOverride();
			managedPropertyOverride.ManagedPropertyPid = pid;
			managedPropertyOverride.SchemaId = schemaIdForRead;
			managedPropertyOverride.ExtraProperties = extraProperties;
			managedPropertyOverride.TokenNormalization = tokenNormalization;
			managedPropertyOverride.EntityExtractorBitMap = entityExtractorBitMap;
			ManagedPropertyOverride managedPropertyOverride2 = managedPropertyOverride;
			overrideInfo = new OverrideInfo(managedPropertyOverride2);
			exportSchema.Overrides.Add(overrideInfo);
		}
		return overrideInfo;
	}

	private static bool IsOverrideNeeded(Schema schema, SearchSchemaConfigurationSettings exportSchema, int pid)
	{
		bool flag = false;
		if (ManagedProperty.IsSystemPid(pid) && OOTBSchemaInformation.ContainsProperty(pid))
		{
			ULS.SendTraceTag(22819330u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::IsOverrideNeeded: managed property pid={0} is an OOTB schema and enforceOverride is true", pid);
			flag = true;
		}
		else
		{
			ManagedProperty managedPropertyByPid = GetManagedPropertyByPid(schema, pid);
			if (managedPropertyByPid != null)
			{
				bool flag2 = schema.IsTenant && !schema.IsSiteCollection;
				int schemaIdForRead = schema.GetSchemaIdForRead();
				if (managedPropertyByPid.schemaId != schemaIdForRead && !flag2)
				{
					flag = true;
				}
				ULS.SendTraceTag(22819331u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::IsOverrideNeeded: managed property pid={0} is not an OOTB schema and enforceOverride is {1}, mp.schemaId={2}, schemaId={3}, isTenantLevelExport={4}", pid, flag, managedPropertyByPid.schemaId, schemaIdForRead, flag2);
				if (!exportSchema.ManagedProperties.Contains(managedPropertyByPid.Name))
				{
					ManagedPropertyInfo item = new ManagedPropertyInfo(managedPropertyByPid);
					exportSchema.ManagedProperties.Add(item);
				}
			}
		}
		return flag;
	}

	private static ManagedProperty GetManagedPropertyByPid(Schema schema, int pid)
	{
		ManagedProperty result = null;
		if (schema.AllManagedProperties.Contains(pid))
		{
			result = schema.AllManagedProperties[pid];
		}
		else
		{
			ULS.SendTraceTag(21538576u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Export--Warning: {0}", "Referenced managed property cannot be found from current schema.");
		}
		return result;
	}

	private static void WrapImportException(IList<string> errors, Action action)
	{
		Exception ex = null;
		try
		{
			action();
		}
		catch (SchemaException ex2)
		{
			ex = ex2;
		}
		catch (UnauthorizedAccessException ex3)
		{
			ex = ex3;
		}
		catch (DatabaseException ex4)
		{
			ex = ex4;
		}
		if (ex != null)
		{
			ULS.SendTraceTag(2115806u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Import--Error: {0}", ex.ToString());
			errors.Add(ex.ToString());
		}
	}

	private static SearchSchemaConfigurationSettings FilterSchemaSettings(List<ImportSchemaFilter> filters, SearchSchemaConfigurationSettings importSchema, List<string> warnings)
	{
		SearchSchemaConfigurationSettings searchSchemaConfigurationSettings = new SearchSchemaConfigurationSettings();
		List<string> collection = new List<string>();
		List<int> list = new List<int>();
		if (importSchema.ManagedProperties != null)
		{
			searchSchemaConfigurationSettings.ManagedProperties = new ManagedPropertyInfoCollection();
			foreach (ManagedPropertyInfo managedProperty in importSchema.ManagedProperties)
			{
				string text = null;
				foreach (ImportSchemaFilter filter in filters)
				{
					if (filter.Predicate(managedProperty))
					{
						text = filter.Message;
						break;
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					list.Add(managedProperty.Pid);
					string item = string.Format(StringResourceManager.GetString(LocStringId.Import_InvalidManagedProperty), managedProperty.Name, text);
					warnings.Add(item);
					ULS.SendTraceTag(6412383u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Invalid managed property {0}: {1}", managedProperty.Pid, text);
				}
				else
				{
					searchSchemaConfigurationSettings.ManagedProperties.Add(managedProperty);
				}
			}
		}
		if (list.Count == 0)
		{
			return importSchema;
		}
		if (importSchema.Mappings != null)
		{
			searchSchemaConfigurationSettings.Mappings = new MappingInfoCollection();
			foreach (MappingInfo mapping in importSchema.Mappings)
			{
				if (!list.Contains(mapping.ManagedPid))
				{
					searchSchemaConfigurationSettings.Mappings.Add(mapping);
				}
			}
		}
		if (importSchema.Aliases != null)
		{
			searchSchemaConfigurationSettings.Aliases = new AliasInfoCollection();
			foreach (AliasInfo alias in importSchema.Aliases)
			{
				if (!list.Contains(alias.ManagedPid))
				{
					searchSchemaConfigurationSettings.Aliases.Add(alias);
				}
			}
		}
		if (importSchema.Overrides != null)
		{
			searchSchemaConfigurationSettings.Overrides = new OverrideInfoCollection();
			foreach (OverrideInfo @override in importSchema.Overrides)
			{
				if (!list.Contains(@override.ManagedPid))
				{
					searchSchemaConfigurationSettings.Overrides.Add(@override);
				}
			}
		}
		searchSchemaConfigurationSettings.CategoriesAndCrawledProperties = importSchema.CategoriesAndCrawledProperties;
		searchSchemaConfigurationSettings.CrawledProperties = importSchema.CrawledProperties;
		warnings.AddRange(collection);
		return searchSchemaConfigurationSettings;
	}

	private static void ImportManagedProperty(Schema schema, ManagedPropertyInfo property, IDictionary<int, int> newPids, IList<string> warnings, OverrideInfo propertyOverride, bool isTenantMove)
	{
		ManagedPropertyInfo managedPropertyInfo = null;
		if (schema.AllManagedProperties.Contains(property.Name))
		{
			ManagedProperty managedProperty = schema.AllManagedProperties[property.Name];
			int schemaId = managedProperty.schemaId;
			managedPropertyInfo = new ManagedPropertyInfo(managedProperty);
			bool flag = false;
			if (!SPKillSwitch.IsActivated(KillSwitchEnsureCheckAliasSchemaId, "02/17/2017", "Check existance of alias against schemaId"))
			{
				flag = !managedPropertyInfo.Name.Equals(property.Name) && schema.IsSchema(schemaId);
			}
			else
			{
				flag = !managedPropertyInfo.Name.Equals(property.Name);
				ULS.SendTraceTag(21615200u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: KillSwitchEnsureCheckAliasSchemaId is active and not checking against schemaId for existance of alias.");
			}
			if (flag)
			{
				string item = string.Format(StringResourceManager.GetString(LocStringId.Import_AliasWithSameNameAsManagedPropertyExists), property.Name);
				ULS.SendTraceTag(17433728u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Alias with same name as managed property {0} already exists.", property.Pid);
				warnings.Add(item);
				newPids.Add(property.Pid, -1);
				return;
			}
			if (!SPKillSwitch.IsActivated(KillSwitchImportIdenticallyNamedMPForSiteCollection, "01/22/2017", "Import identically named managed properties for site collection level schema"))
			{
				int pid = managedPropertyInfo.Pid;
				managedPropertyInfo.Pid = property.Pid;
				if (managedPropertyInfo.EqualsWithOverride(property, propertyOverride))
				{
					if (propertyOverride != null)
					{
						string item2 = string.Format(StringResourceManager.GetString(LocStringId.Import_ManagedPropertyExists), property.Name);
						ULS.SendTraceTag(21319954u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Managed property {0} is a reference to an existing Managed Property {1} in the other schema.", property.Pid, pid);
						warnings.Add(item2);
						newPids.Add(property.Pid, pid);
						return;
					}
					ULS.SendTraceTag(21615201u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: propertyOverride for property {0} is null, continue to check with schemaId.", property.Pid);
					if (schema.IsSchema(schemaId))
					{
						string item3 = string.Format(StringResourceManager.GetString(LocStringId.Import_ManagedPropertyExists), property.Name);
						ULS.SendTraceTag(21319955u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Managed property {0} already exists.", property.Pid);
						warnings.Add(item3);
						newPids.Add(property.Pid, pid);
						return;
					}
					ULS.SendTraceTag(21615202u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: existingProperty {0} is on different schema, continue to create it on current schema", pid);
				}
				else
				{
					ULS.SendTraceTag(21615203u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: KillSwitchImportIdenticallyNamedMPForSiteCollection is inactive and existing property {0} is diff from property {1}.", pid, property.Pid);
				}
			}
			else
			{
				int pid2 = managedPropertyInfo.Pid;
				managedPropertyInfo.Pid = property.Pid;
				if (managedPropertyInfo.Equals(property) || managedPropertyInfo.EqualsWithOverride(property, propertyOverride))
				{
					string item4 = string.Format(StringResourceManager.GetString(LocStringId.Import_ManagedPropertyExists), property.Name);
					ULS.SendTraceTag(2115807u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Managed property {0} already exists.", property.Pid);
					warnings.Add(item4);
					newPids.Add(property.Pid, pid2);
					return;
				}
				ULS.SendTraceTag(21615232u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: KillSwitchImportIdenticallyNamedMPForSiteCollection is active and existing property {0} is diff from property {1}.", pid2, property.Pid);
			}
		}
		ManagedProperty property2 = schema.AllManagedProperties.CreateAllowDuplicateName(property.Name, property.ManagedType);
		property.FillBackendManagedProperty(ref property2);
		property2.Update(isTenantMove);
		newPids.Add(property.Pid, property2.PID);
		if (managedPropertyInfo != null)
		{
			ULS.SendTraceTag(19948036u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Import--Info: Property with same name but different settings (PID {0}) already existed. Creating new managed property {1}", managedPropertyInfo.Pid, property2.PID);
		}
	}

	private static void ImportCrawledProperty(Schema schema, CrawledPropertyInfo property, IList<string> warnings)
	{
		Guid propset = property.Propset;
		CategoryCollection allCategories = schema.AllCategories;
		if (!allCategories.Contains(propset))
		{
			string text = string.Format(StringResourceManager.GetString(LocStringId.Import_CannotCreateCategory), propset);
			ULS.SendTraceTag(2115809u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: {0}", text);
			warnings.Add(text);
			return;
		}
		Category category = allCategories[propset];
		try
		{
			category.GetCrawledProperty(propset, property.Name);
			string item = string.Format(StringResourceManager.GetString(LocStringId.Import_CrawledPropertyExists), property.Name, propset);
			ULS.SendTraceTag(2115810u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Crawled property already exists in propset {0}.", propset);
			warnings.Add(item);
			return;
		}
		catch (ObjectNotFoundException)
		{
		}
		try
		{
			CrawledProperty cProp = category.CreateCrawledProperty(property.Name, property.IsNameEnum, propset);
			property.FillBackendCrawledProperty(ref cProp);
			cProp.Update();
		}
		catch (InvalidNameException ex2)
		{
			ULS.SendTraceTag(18110213u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Crawled property has an invalid name");
			warnings.Add(ex2.Message);
		}
	}

	private static void ImportMapping(Schema schema, MappingInfo mapping, Dictionary<int, int> newPids, IList<string> warnings)
	{
		int newPid;
		if (ManagedProperty.IsSystemPid(mapping.ManagedPid))
		{
			newPid = mapping.ManagedPid;
		}
		else
		{
			if (!newPids.TryGetValue(mapping.ManagedPid, out newPid))
			{
				string text = string.Format(StringResourceManager.GetString(LocStringId.Import_CannotCreateMapping), mapping.ManagedPid);
				ULS.SendTraceTag(2115811u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Import--Warning: {0}", text);
				warnings.Add(text);
				return;
			}
			if (newPid < 0)
			{
				string text2 = string.Format(StringResourceManager.GetString(LocStringId.Import_CannotCreateMappingBecauseManagedPropertyWasSkipped), mapping.ManagedPid);
				ULS.SendTraceTag(17433729u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Import--Warning: {0}", text2);
				warnings.Add(text2);
				return;
			}
		}
		if (ManagedProperty.IsSystemPid(mapping.ManagedPid) && !schema.AllManagedProperties.Contains(newPid))
		{
			string text3 = string.Format(StringResourceManager.GetString(LocStringId.Import_CannotCreateMapping), mapping.ManagedPid);
			ULS.SendTraceTag(17622351u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Import--Warning: {0}", text3);
			warnings.Add(text3);
			return;
		}
		ManagedProperty managedProperty = schema.AllManagedProperties[newPid];
		MappingCollection mappings = managedProperty.GetMappings();
		if (mappings.Any((Mapping x) => x.CrawledPropset == mapping.CrawledPropset && x.CrawledPropertyName.Equals(mapping.CrawledPropertyName, StringComparison.OrdinalIgnoreCase) && x.ManagedPid == newPid))
		{
			string item = string.Format(StringResourceManager.GetString(LocStringId.Import_MappingExists), mapping.CrawledPropertyName, mapping.CrawledPropset, newPid);
			ULS.SendTraceTag(2117632u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Mapping of crawled property already exists for propset {0}.", mapping.CrawledPropset);
			warnings.Add(item);
			return;
		}
		if (!schema.AllCategories.Contains(mapping.CrawledPropset))
		{
			string item2 = string.Format(StringResourceManager.GetString(LocStringId.Import_CannotImportMappingBecauseCategoryWasSkipped), mapping.CrawledPropertyName, mapping.CrawledPropset);
			ULS.SendTraceTag(17892228u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Can't create mapping for crawled property in propset {0} because import of category was skipped.", mapping.CrawledPropset);
			warnings.Add(item2);
			return;
		}
		try
		{
			if (!schema.IsSchema(managedProperty.schemaId) && !managedProperty.MappingsOverridden)
			{
				managedProperty.MappingsOverridden = true;
				managedProperty.Update();
			}
			if (!SPKillSwitch.IsActivated(KillSwitchFilterMappingBySchemaForImport, "02/22/2017", "Filter out mappings that does not belong to current schema before importing"))
			{
				FilterMappingsBySchema(mappings, schema);
			}
			else
			{
				ULS.SendTraceTag(21783883u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: skip removing mappings not belonging to current schema.");
			}
			mappings.Add(new Mapping
			{
				CrawledPropset = mapping.CrawledPropset,
				CrawledPropertyName = mapping.CrawledPropertyName,
				ManagedPid = newPid,
				MappingOrder = mapping.MappingOrder
			});
			managedProperty.SetMappings(mappings);
		}
		catch (PropertyCannotHaveMappingsException)
		{
			string item3 = string.Format(StringResourceManager.GetString(LocStringId.Import_CannotCreateMapping), managedProperty.Name);
			ULS.SendTraceTag(2478292u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Cannot create mapping for {0}", managedProperty.PID);
			warnings.Add(item3);
		}
	}

	private static void FilterMappingsBySchema(MappingCollection allMappings, Schema schema)
	{
		foreach (Mapping item in allMappings.ToList())
		{
			if (!schema.IsSchema(item.SchemaId))
			{
				allMappings.Remove(item);
			}
		}
	}

	private static void ImportOverride(Schema schema, OverrideInfo @override, IDictionary<int, int> newPids, IList<string> warnings, IList<string> errors, bool isTenantMove)
	{
		int value;
		if (ManagedProperty.IsSystemPid(@override.ManagedPid))
		{
			value = @override.ManagedPid;
		}
		else
		{
			if (!newPids.TryGetValue(@override.ManagedPid, out value))
			{
				string text = string.Format(StringResourceManager.GetString(LocStringId.Import_CannotCreateOverride), @override.ManagedPid);
				ULS.SendTraceTag(2117633u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Import--Error: {0}", text);
				errors.Add(text);
				return;
			}
			if (value < 0)
			{
				string text2 = string.Format(StringResourceManager.GetString(LocStringId.Import_CannotCreateOverrideBecauseManagedPropertyWasSkipped), @override.ManagedPid);
				ULS.SendTraceTag(17433730u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Import--Warning: {0}", text2);
				warnings.Add(text2);
				return;
			}
		}
		ManagedProperty managedProperty = schema.AllManagedProperties[value];
		if (managedProperty.MappingsOverridden != @override.MappingsOverridden)
		{
			managedProperty.MappingsOverridden = @override.MappingsOverridden;
		}
		if (managedProperty.AliasesOverridden != @override.AliasesOverridden)
		{
			managedProperty.SetAliasesOverridden(@override.AliasesOverridden, isTenantMove);
		}
		if (managedProperty.TokenNormalization != @override.TokenNormalization)
		{
			managedProperty.TokenNormalization = @override.TokenNormalization;
		}
		if (managedProperty.ExtraProperties != null)
		{
			managedProperty.ExtraProperties = @override.ExtraProperties;
		}
		if (managedProperty.EntityExtractorBitMap != @override.EntityExtractorBitMap)
		{
			managedProperty.EntityExtractorBitMap = @override.EntityExtractorBitMap;
		}
		managedProperty.ForceCreateOverride();
		managedProperty.Update(isTenantMove);
	}

	private static void ImportAlias(Schema schema, AliasInfo alias, IDictionary<int, int> newPids, IList<string> warnings, bool isTenantMove)
	{
		int value;
		if (ManagedProperty.IsSystemPid(alias.ManagedPid))
		{
			value = alias.ManagedPid;
		}
		else
		{
			if (!newPids.TryGetValue(alias.ManagedPid, out value))
			{
				string text = string.Format(StringResourceManager.GetString(LocStringId.Import_CannotCreateAlias), alias.ManagedPid);
				ULS.SendTraceTag(2117634u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Import--Warning: {0}", text);
				warnings.Add(text);
				return;
			}
			if (value < 0)
			{
				string text2 = string.Format(StringResourceManager.GetString(LocStringId.Import_CannotCreateAliasBecauseManagedPropertyWasSkipped), alias.ManagedPid);
				ULS.SendTraceTag(17433731u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.High, "SchemaOperations::Import--Warning: {0}", text2);
				warnings.Add(text2);
				return;
			}
		}
		ManagedProperty managedProperty = schema.AllManagedProperties[value];
		if (managedProperty.ContainsAlias(alias.Name))
		{
			string item = string.Format(StringResourceManager.GetString(LocStringId.Import_AliasExists), alias.Name, value);
			ULS.SendTraceTag(2117635u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Alias already exists for pid {0}", value);
			warnings.Add(item);
			return;
		}
		try
		{
			if (!SPKillSwitch.IsActivated(KillSwitchAddMissingAliasForExport, "03/03/2017", "OM-3266780 Add missing alias for export.") && !schema.IsSchema(managedProperty.schemaId) && !managedProperty.AliasesOverridden)
			{
				managedProperty.SetAliasesOverridden(aliasesOverridden: true, isTenantMove);
				managedProperty.Update();
			}
			managedProperty.AddAlias(alias.Name);
		}
		catch (InvalidManagedPropertyValue invalidManagedPropertyValue)
		{
			ULS.SendTraceTag(18110214u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SchemaOperations::Import--Warning: Invalid alias for pid {0}", value);
			warnings.Add(invalidManagedPropertyValue.Message);
		}
	}

	private ManagedProperty SetManagedPropertyMappings(Schema schema, ManagedProperty property, MappingCollection mappings)
	{
		if (!schema.IsSchema(property.schemaId))
		{
			if (schema.IsSiteCollection)
			{
				schema.GetSchemaIdForWrite();
				schema = GetSchema(schema.Owner);
				property = GetManagedProperty(property.PID, schema);
			}
			property.MappingsOverridden = true;
		}
		property.SetMappings(mappings);
		property.Update();
		return property;
	}

	private static Category GetCategory(Schema schema, string name)
	{
		if (!schema.AllCategories.Contains(name))
		{
			ULS.SendTraceTag(2117636u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SchemaOperations::GetCategory--Category with name could not be found!");
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.Category_Name),
				name
			});
			throw new ObjectNotFoundException(message);
		}
		return schema.AllCategories[name];
	}

	private static Category GetCategory(Schema schema, Guid propset)
	{
		if (!schema.AllCategories.Contains(propset))
		{
			ULS.SendTraceTag(6113089u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SchemaOperations::GetCategory--Category with propset {0} could not be found!", propset);
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.Category_Name),
				propset
			});
			throw new ObjectNotFoundException(message);
		}
		return schema.AllCategories[propset];
	}

	private static CrawledProperty GetCrawledProperty(Guid propertySet, Schema schema, string name)
	{
		return schema.GetCrawledProperty(propertySet, name);
	}

	private static ManagedProperty GetManagedProperty(string managedPropertyName, Schema schema)
	{
		try
		{
			return schema.AllManagedProperties[managedPropertyName];
		}
		catch (KeyNotFoundException)
		{
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.ManagedProperty_Name),
				managedPropertyName
			});
			throw new ObjectNotFoundException(message);
		}
	}

	private static ManagedProperty GetManagedProperty(int pid, Schema schema)
	{
		try
		{
			return schema.AllManagedProperties[pid];
		}
		catch (KeyNotFoundException)
		{
			ULS.SendTraceTag(2117638u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Verbose, "SchemaOperations::GetManagedProperty--Managed Property with Pid {0} could not be found!", pid);
			string message = string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString(LocStringId.ObjectNotFoundException_FormatMessage), new object[2]
			{
				StringResourceManager.GetString(LocStringId.ManagedProperty_Name),
				pid
			});
			throw new ObjectNotFoundException(message);
		}
	}

	private ManagedPropertyInfo GetManagedPropertyInfo(string managedPropertyName, bool includeAliases, bool includeMappedCrawledProperties, Schema schema)
	{
		SchemaWrapper schemaWrapper = GetSchemaWrapper(schema);
		return schemaWrapper.GetManagedProperty(managedPropertyName, includeAliases, includeMappedCrawledProperties);
	}

	private Schema GetSchema(bool includeHiddenProperties)
	{
		return new Schema(createSchemaDatabase, ssa, includeHiddenProperties);
	}

	private Schema GetSchema(SearchObjectOwner owner, bool includeHiddenProperties = false)
	{
		return new Schema(createSchemaDatabase, ssa, includeHiddenProperties, owner, !FeatureConfiguration.IsSPO());
	}

	private SchemaWrapper GetSchemaWrapper(Schema schema)
	{
		return new SchemaWrapper(schema, indexedSchema);
	}
}
