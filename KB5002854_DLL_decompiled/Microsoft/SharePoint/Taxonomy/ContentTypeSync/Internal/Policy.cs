using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Taxonomy.Internal;

namespace Microsoft.SharePoint.Taxonomy.ContentTypeSync.Internal;

internal class Policy
{
	internal const string folderPolicyCatalog = "_PolicyCatalog";

	internal const string nsPolicyUri = "office.server.policy";

	internal const string nsPolicyPrefix = "p";

	internal const string xpRoot = "p:Policy";

	internal const string attrId = "id";

	internal const string attrLocal = "local";

	internal const string PolicyItemXPathFormat = "descendant::p:PolicyItems/descendant::p:PolicyItem[@featureId=\"{0}\"]";

	internal const string ExpirationFeatureId = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration";

	internal const string PolicyItemAttrStaticId = "staticId";

	private SPSite site;

	private SPContentType ct;

	private XmlDocument xmlPolicy;

	private XmlNamespaceManager nsManager;

	internal SPContentType ContentType => ct;

	internal string Id => xmlPolicy.SelectSingleNode("p:Policy", nsManager).Attributes["id"].Value;

	internal bool IsLocal
	{
		get
		{
			XmlAttribute xmlAttribute = xmlPolicy.SelectSingleNode("p:Policy", nsManager).Attributes["local"];
			if (xmlAttribute != null)
			{
				return bool.Parse(xmlAttribute.Value);
			}
			return true;
		}
		set
		{
			XmlAttribute xmlAttribute = xmlPolicy.SelectSingleNode("p:Policy", nsManager).Attributes["local"];
			xmlAttribute.Value = (value ? bool.TrueString : bool.FalseString).ToLower(CultureInfo.InvariantCulture);
		}
	}

	internal XmlNamespaceManager NamespaceManager => nsManager;

	internal SPSite Site => site;

	internal XmlDocument Xml
	{
		get
		{
			return xmlPolicy;
		}
		set
		{
			xmlPolicy = value;
		}
	}

	internal Policy(SPSite site, string policyXml, SPContentType ct)
	{
		this.site = site;
		this.ct = ct;
		xmlPolicy = CommonUtilities.LoadXml(policyXml);
		nsManager = new XmlNamespaceManager(xmlPolicy.NameTable);
		nsManager.AddNamespace("p", "office.server.policy");
	}
}
