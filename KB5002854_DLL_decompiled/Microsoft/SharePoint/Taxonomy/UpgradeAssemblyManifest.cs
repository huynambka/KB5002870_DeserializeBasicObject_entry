using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Taxonomy.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy;

internal sealed class UpgradeAssemblyManifest : IAssemblyManifest
{
	internal static readonly Type[] RGTypes = new Type[7]
	{
		typeof(TaxonomyDatabaseSequence),
		typeof(TaxonomyDatabaseSprocsSequence),
		typeof(TaxonomyDatabaseExtensionSequence),
		typeof(TaxonomyDatabaseExtensionSprocsSequence),
		typeof(TaxonomyFarmSequence),
		typeof(TaxonomyServerSequence),
		typeof(MetadataWebServiceApplicationSequence)
	};

	public IList<Type> Delegates => RGTypes;
}
