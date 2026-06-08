using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001265 RID: 4709
	internal sealed class SPApplyElementManifestsUpgradeAction : SPFeatureUpgradeAction
	{
		// Token: 0x170037BA RID: 14266
		// (get) Token: 0x0600BA98 RID: 47768 RVA: 0x004BC381 File Offset: 0x004BA581
		internal static string RootTag
		{
			get
			{
				return "ApplyElementManifests";
			}
		}

		// Token: 0x170037BB RID: 14267
		// (get) Token: 0x0600BA99 RID: 47769 RVA: 0x004BC388 File Offset: 0x004BA588
		internal IList<SPElementManifest> ElementManifests
		{
			get
			{
				if (this.m_elementManifests == null)
				{
					this.m_elementManifests = new List<SPElementManifest>();
					foreach (object obj in base.XmlDefinition)
					{
						XmlNode xmlNode = (XmlNode)obj;
						string text = SPUtility.XmlGetAttrVal(xmlNode, "Location");
						if (string.CompareOrdinal(xmlNode.LocalName, "ElementManifest") == 0)
						{
							if (string.IsNullOrEmpty(text))
							{
								throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", new object[]
								{
									"Location",
									xmlNode.Name,
									base.FeatureDefinition.Id.ToString()
								}));
							}
							if (!base.FeatureDefinition.SPFeatureDefinitionContext.IsPathSubsumed(base.FeatureDefinition, text))
							{
								throw new ArgumentException(SPResource.GetString("ElementManifestPathInvalidFeatureAttribute", new object[]
								{
									text,
									base.FeatureDefinition.DisplayName,
									base.FeatureDefinition.Id.ToString()
								}));
							}
							SPElementManifest spelementManifest = new SPElementManifest(base.FeatureDefinition, text, SPElementManifestOperation.Activate);
							this.m_elementManifests.Add(spelementManifest);
						}
					}
				}
				return this.m_elementManifests;
			}
		}

		// Token: 0x0600BA9A RID: 47770 RVA: 0x004BC500 File Offset: 0x004BA700
		internal override void Upgrading(SPFeatureReceiverProperties props, SPWebApplication webapp, SPSite site, SPWeb web, bool fForce)
		{
			string text = props.Feature.Version.ToString(4) + "_" + base.ActionId.ToString(CultureInfo.InvariantCulture);
			base.FeatureDefinition.ProvisionElements(props.Feature, base.FeatureDefinition.GetCultureInfo(web, site, base.FeatureDefinition.Scope), this.ElementManifests, webapp, site, web, SPFeatureActivateFlags.Activate, fForce, text);
		}

		// Token: 0x04006DF5 RID: 28149
		internal const string m_tagApplyElementManifests = "ApplyElementManifests";

		// Token: 0x04006DF6 RID: 28150
		private IList<SPElementManifest> m_elementManifests;
	}
}
