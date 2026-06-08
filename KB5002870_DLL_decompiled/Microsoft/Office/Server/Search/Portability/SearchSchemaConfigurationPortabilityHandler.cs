using System;
using System.Collections.Generic;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;

namespace Microsoft.Office.Server.Search.Portability;

internal sealed class SearchSchemaConfigurationPortabilityHandler : ISearchConfigurationPortabilityHandler, ISearchConfigurationHandler
{
	private readonly ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext;

	public SearchSchemaConfigurationPortabilityHandler(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext)
	{
		this.searchConfigurationPortabilityContext = searchConfigurationPortabilityContext;
	}

	public void Export(SearchObjectOwner owningScope, SearchConfigurationSettings outPackage)
	{
		outPackage.SearchSchemaConfigurationSettings = searchConfigurationPortabilityContext.SchemaOperations.ExportSchema(owningScope);
	}

	public void Import(SearchObjectOwner owningScope, SearchConfigurationSettings package)
	{
		((ISearchConfiguration)package.SearchSchemaConfigurationSettings).Import(searchConfigurationPortabilityContext, owningScope);
	}

	public void Import(SearchObjectOwner owningScope, SearchConfigurationSettings package, Dictionary<string, string> tokens)
	{
		Import(owningScope, package);
	}

	public void Delete(SearchObjectOwner owningScope, SearchConfigurationSettings package)
	{
	}

	public ISearchConfiguration Export(SearchObjectOwner configurationOwner)
	{
		return searchConfigurationPortabilityContext.SchemaOperations.ExportSchema(configurationOwner);
	}

	public Type GetConfigurationType()
	{
		return typeof(SearchSchemaConfigurationSettings);
	}
}
