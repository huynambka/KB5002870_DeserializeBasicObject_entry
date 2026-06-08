using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPExpFeature
{
	public string Name { get; private set; }

	public string Configuration { get; private set; }

	internal static IEnumerable<SPExpFeature> ExpFeatures
	{
		get
		{
			foreach (SPExpFeatureInternal f in ExpFeaturesLoader.ExpFeatures)
			{
				yield return new SPExpFeature(f);
			}
		}
	}

	internal SPExpFeature(SPExpFeatureInternal expFeatureInternal)
	{
		Name = expFeatureInternal.Name;
		Configuration = expFeatureInternal.Configuration;
	}

	internal static SPExpFeature GetByName(string name)
	{
		SPExpFeatureInternal sPExpFeatureInternal = ExpFeaturesLoader.ExpFeatures.FirstOrDefault((SPExpFeatureInternal f) => f.Name == name);
		if (sPExpFeatureInternal == null)
		{
			return null;
		}
		return new SPExpFeature(sPExpFeatureInternal);
	}
}
