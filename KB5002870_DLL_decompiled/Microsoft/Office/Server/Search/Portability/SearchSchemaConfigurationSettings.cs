using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;

namespace Microsoft.Office.Server.Search.Portability;

[DataContract]
public sealed class SearchSchemaConfigurationSettings : ISearchConfiguration
{
	private sealed class OverrideInfoComparer : IEqualityComparer<OverrideInfo>
	{
		public bool Equals(OverrideInfo x, OverrideInfo y)
		{
			if (x.ManagedPid == y.ManagedPid && x.Name == y.Name && x.SchemaId == y.SchemaId && x.AliasesOverridden == y.AliasesOverridden && x.MappingsOverridden == y.MappingsOverridden && x.TokenNormalization == y.TokenNormalization)
			{
				return x.ExtraProperties == y.ExtraProperties;
			}
			return false;
		}

		public int GetHashCode(OverrideInfo obj)
		{
			return obj.ManagedPid.GetHashCode();
		}
	}

	private sealed class AliasInfoComparer : IEqualityComparer<AliasInfo>
	{
		public bool Equals(AliasInfo x, AliasInfo y)
		{
			if (x.ManagedPid == y.ManagedPid && x.Name == y.Name)
			{
				return x.SchemaId == y.SchemaId;
			}
			return false;
		}

		public int GetHashCode(AliasInfo obj)
		{
			return obj.ManagedPid.GetHashCode();
		}
	}

	[DataMember]
	public ManagedPropertyInfoCollection ManagedProperties { get; set; }

	[DataMember]
	[Obsolete("Use CategoriesAndCrawledProperties instead")]
	public CrawledPropertyInfoCollection CrawledProperties { get; set; }

	[DataMember]
	public Dictionary<Guid, CrawledPropertyInfoCollection> CategoriesAndCrawledProperties { get; set; }

	[DataMember]
	public MappingInfoCollection Mappings { get; set; }

	[DataMember]
	public OverrideInfoCollection Overrides { get; set; }

	[DataMember]
	public AliasInfoCollection Aliases { get; set; }

	void ISearchConfiguration.Import(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext, SearchObjectOwner configurationOwner)
	{
		bool flag = false;
		flag = searchConfigurationPortabilityContext.SchemaOperations is SearchServiceApplication;
		ULS.SendTraceTag(24937868u, ULSCat.msoulscat_SEARCH_Admin, ULSTraceLevel.Medium, "SearchSchemaConfigurationSettings::Import isTenantMove:{0}", flag);
		IEnumerable<string> enumerable = (flag ? (searchConfigurationPortabilityContext.ApplySpoRestrictions ? searchConfigurationPortabilityContext.SchemaOperations.ImportSchemaWithRestrictionsMigration(configurationOwner, this, flag) : searchConfigurationPortabilityContext.SchemaOperations.ImportSchemaMigration(configurationOwner, this, flag)) : (searchConfigurationPortabilityContext.ApplySpoRestrictions ? searchConfigurationPortabilityContext.SchemaOperations.ImportSchemaWithRestrictions(configurationOwner, this) : searchConfigurationPortabilityContext.SchemaOperations.ImportSchema(configurationOwner, this)));
		foreach (string item in enumerable)
		{
			searchConfigurationPortabilityContext.SearchConfigurationWarnings.AddWarning(item);
		}
	}

	bool ISearchConfiguration.IsEquivalentConfiguration(ISearchConfiguration other)
	{
		if (other is SearchSchemaConfigurationSettings searchSchemaConfigurationSettings && !ManagedProperties.Except(searchSchemaConfigurationSettings.ManagedProperties).Any() && !CategoriesAndCrawledProperties.Except(searchSchemaConfigurationSettings.CategoriesAndCrawledProperties).Any() && !Mappings.Except(searchSchemaConfigurationSettings.Mappings).Any() && !Overrides.Except(searchSchemaConfigurationSettings.Overrides, new OverrideInfoComparer()).Any())
		{
			return !Aliases.Except(searchSchemaConfigurationSettings.Aliases, new AliasInfoComparer()).Any();
		}
		return false;
	}

	public int GetConfigurationEqivalenceConsistentHash()
	{
		return ManagedProperties.Aggregate(0, (int i, ManagedPropertyInfo info) => i ^ info.GetHashCode());
	}
}
