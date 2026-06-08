using System;
using Microsoft.Ceres.ContentEngine.Bundles;
using Microsoft.Ceres.ContentEngine.Services.ResourceService;
using Microsoft.Ceres.CoreServices.Services.Package;
using Microsoft.Ceres.DocParsing.Runtime.Client;

namespace Microsoft.Ceres.ContentEngine.Parsing.Component;

public class ParserResourceClient : AbstractResourceServiceClient, IConfigurationProvider
{
	private const string ClientName = "parser";

	public ParserResourceClient(IResourceService resourceService)
		: base(resourceService, "parser", (Predicate<IPackage>)((IPackage x) => false))
	{
	}

	public override bool ResourceDeployed(IPackage deployedBundle)
	{
		return true;
	}

	public IPackage GetPackage(string packageName)
	{
		return ((AbstractResourceServiceClient)this).SelectPackage(packageName);
	}
}
