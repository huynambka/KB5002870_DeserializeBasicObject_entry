using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal sealed class SPApplyElementManifestsUpgradeAction : SPFeatureUpgradeAction
{
	internal const string m_tagApplyElementManifests = "ApplyElementManifests";

	private IList<SPElementManifest> m_elementManifests;

	internal static string RootTag => "ApplyElementManifests";

	internal IList<SPElementManifest> ElementManifests
	{
		get
		{
			if (m_elementManifests == null)
			{
				m_elementManifests = new List<SPElementManifest>();
				foreach (XmlNode item2 in base.XmlDefinition)
				{
					string text = SPUtility.XmlGetAttrVal(item2, "Location");
					if (string.CompareOrdinal(item2.LocalName, "ElementManifest") == 0)
					{
						if (string.IsNullOrEmpty(text))
						{
							throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", "Location", item2.Name, base.FeatureDefinition.Id.ToString()));
						}
						if (!base.FeatureDefinition.SPFeatureDefinitionContext.IsPathSubsumed(base.FeatureDefinition, text))
						{
							throw new ArgumentException(SPResource.GetString("ElementManifestPathInvalidFeatureAttribute", text, base.FeatureDefinition.DisplayName, base.FeatureDefinition.Id.ToString()));
						}
						SPElementManifest item = new SPElementManifest(base.FeatureDefinition, text, SPElementManifestOperation.Activate);
						m_elementManifests.Add(item);
					}
				}
			}
			return m_elementManifests;
		}
	}

	internal override void Upgrading(SPFeatureReceiverProperties props, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
	{
		string hashKeySuffix = props.Feature.Version.ToString(4) + "_" + base.ActionId.ToString(CultureInfo.InvariantCulture);
		base.FeatureDefinition.ProvisionElements(props.Feature, base.FeatureDefinition.GetCultureInfo(web, site, base.FeatureDefinition.Scope), ElementManifests, webapp, site, web, SPFeatureActivateFlags.Activate, fForce, hashKeySuffix);
	}
}
