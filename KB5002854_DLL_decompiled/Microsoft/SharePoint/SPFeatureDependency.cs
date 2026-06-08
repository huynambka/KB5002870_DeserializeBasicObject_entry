using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPFeatureDependency
{
	internal const string m_attrMinimumVersion = "MinimumVersion";

	private Guid m_featidDependency;

	private Version m_minimumVersion;

	private SPFeatureDependencyCollection m_featdepcollParent;

	private Guid m_solutionId;

	private string m_solutionTitle;

	private string m_solutionName;

	private string m_solutionUrl;

	private string m_featureTitle;

	private string m_featureDescription;

	public Guid FeatureId => m_featidDependency;

	public Version MinimumVersion => m_minimumVersion;

	public SPFeatureDependencyCollection Parent => m_featdepcollParent;

	internal Guid SolutionId
	{
		get
		{
			return m_solutionId;
		}
		set
		{
			m_solutionId = value;
		}
	}

	internal string SolutionTitle
	{
		get
		{
			return m_solutionTitle;
		}
		set
		{
			m_solutionTitle = value;
		}
	}

	internal string SolutionName
	{
		get
		{
			return m_solutionName;
		}
		set
		{
			m_solutionName = value;
		}
	}

	internal string SolutionUrl
	{
		get
		{
			return m_solutionUrl;
		}
		set
		{
			m_solutionUrl = value;
		}
	}

	internal string FeatureTitle
	{
		get
		{
			return m_featureTitle;
		}
		set
		{
			m_featureTitle = value;
		}
	}

	internal string FeatureDescription
	{
		get
		{
			return m_featureDescription;
		}
		set
		{
			m_featureDescription = value;
		}
	}

	internal SPFeatureDependency(SPFeatureDependencyCollection featdepcoll, XmlNode xnDependency)
	{
		string text = SPUtility.XmlGetAttrVal(xnDependency, "FeatureId");
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException(SPResource.GetString("RequiredFeatureAttribute", "FeatureId", xnDependency.Name, featdepcoll.Parent.Id.ToString()));
		}
		m_featidDependency = new Guid(text);
		string text2 = SPUtility.XmlGetAttrVal(xnDependency, "MinimumVersion");
		m_minimumVersion = SPUtility.CanonicalizeVersion(string.IsNullOrEmpty(text2) ? null : text2);
		m_featdepcollParent = featdepcoll;
		SPUtility.TryParseGuid(SPUtility.XmlGetAttrVal(xnDependency, "SolutionId"), out m_solutionId);
		m_solutionTitle = SPUtility.XmlGetAttrVal(xnDependency, "SolutionTitle");
		m_solutionName = SPUtility.XmlGetAttrVal(xnDependency, "SolutionName");
		m_solutionUrl = SPUtility.XmlGetAttrVal(xnDependency, "SolutionUrl");
		m_featureTitle = SPUtility.XmlGetAttrVal(xnDependency, "FeatureTitle");
		m_featureDescription = SPUtility.XmlGetAttrVal(xnDependency, "FeatureDescription");
	}
}
