using System;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningContentNode : IMetadataObject
{
	private DataRow miningContentNodeRow;

	private MiningModel parentMiningModel;

	private AdomdConnection connection;

	private PropertyCollection propertiesCollection;

	private MiningContentNodeCollection ancestors;

	private MiningContentNodeCollection children;

	private MiningContentNodeCollection siblings;

	private MiningContentNodeCollection descendants;

	private MiningContentNode parent;

	private MiningDistributionCollection distributions;

	private MiningAttribute attribute;

	private string catalog;

	private string sessionId;

	private int hashCode;

	private bool hashCodeCalculated;

	internal static string miningContentNodeNameColumn = "NODE_NAME";

	internal static string miningContentNodeUniqueNameColumn = "NODE_UNIQUE_NAME";

	internal static string miningContentNodeTypeColumn = "NODE_TYPE";

	internal static string miningContentNodeProbabilityColumn = "NODE_PROBABILITY";

	internal static string miningContentNodeMargProbabilityColumn = "MARGINAL_PROBABILITY";

	internal static string miningContentNodeScoreColumn = "MSOLAP_NODE_SCORE";

	internal static string miningContentNodeSupportColumn = "NODE_SUPPORT";

	internal static string miningContentNodeDescriptionColumn = "NODE_DESCRIPTION";

	internal static string miningContentNodeRuleColumn = "NODE_RULE";

	internal static string miningContentNodeMargRuleColumn = "MARGINAL_RULE";

	internal static string miningContentNodeParentUniqueNameColumn = "PARENT_UNIQUE_NAME";

	internal static string miningContentNodeCaptionColumn = "NODE_CAPTION";

	internal static string miningContentNodeShortCaptionColumn = "MSOLAP_NODE_SHORT_CAPTION";

	internal static string miningContentNodeDistributionColumn = "NODE_DISTRIBUTION";

	internal static string miningContentNodeAttributeColumn = "ATTRIBUTE_NAME";

	public string Name => AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeNameColumn).ToString();

	public string UniqueName => AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeUniqueNameColumn).ToString();

	public MiningModel ParentMiningModel => parentMiningModel;

	public MiningAttribute Attribute
	{
		get
		{
			if (attribute == null)
			{
				string attributeDisplayName = AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeAttributeColumn).ToString();
				attribute = new MiningAttribute(parentMiningModel, attributeDisplayName);
			}
			return attribute;
		}
	}

	public MiningNodeType Type => (MiningNodeType)Convert.ToInt32(AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeTypeColumn), CultureInfo.InvariantCulture);

	public double Probability
	{
		get
		{
			object property = AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeProbabilityColumn);
			return Convert.ToDouble(property, CultureInfo.InvariantCulture);
		}
	}

	public double MarginalProbability
	{
		get
		{
			object property = AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeMargProbabilityColumn);
			return Convert.ToDouble(property, CultureInfo.InvariantCulture);
		}
	}

	public double Support
	{
		get
		{
			object property = AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeSupportColumn);
			return Convert.ToDouble(property, CultureInfo.InvariantCulture);
		}
	}

	public double Score
	{
		get
		{
			object property = AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeScoreColumn);
			return Convert.ToDouble(property, CultureInfo.InvariantCulture);
		}
	}

	public string Description => AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeDescriptionColumn).ToString();

	public string NodeRule => AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeRuleColumn).ToString();

	public string MarginalRule => AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeMargRuleColumn).ToString();

	public MiningContentNode ParentNode
	{
		get
		{
			if (null == parent)
			{
				MiningContentNodeCollection miningContentNodeCollection = new MiningContentNodeCollection(connection, this, MiningNodeTreeOpType.TreeopParent);
				if (miningContentNodeCollection.Count > 0)
				{
					parent = miningContentNodeCollection[0];
				}
			}
			return parent;
		}
	}

	public string ParentUniqueName => AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeParentUniqueNameColumn).ToString();

	public string Caption => AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeCaptionColumn).ToString();

	public string ShortCaption => AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeShortCaptionColumn).ToString();

	public MiningContentNodeCollection Ancestors
	{
		get
		{
			if (ancestors == null)
			{
				ancestors = new MiningContentNodeCollection(connection, this, MiningNodeTreeOpType.TreeopAncestors);
			}
			else
			{
				ancestors.CollectionInternal.CheckCache();
			}
			return ancestors;
		}
	}

	public MiningContentNodeCollection Children
	{
		get
		{
			if (children == null)
			{
				children = new MiningContentNodeCollection(connection, this, MiningNodeTreeOpType.TreeopChildren);
			}
			else
			{
				children.CollectionInternal.CheckCache();
			}
			return children;
		}
	}

	public MiningContentNodeCollection Siblings
	{
		get
		{
			if (siblings == null)
			{
				siblings = new MiningContentNodeCollection(connection, this, MiningNodeTreeOpType.TreeopSiblings);
			}
			else
			{
				siblings.CollectionInternal.CheckCache();
			}
			return siblings;
		}
	}

	public MiningContentNodeCollection Descendants
	{
		get
		{
			if (descendants == null)
			{
				descendants = new MiningContentNodeCollection(connection, this, MiningNodeTreeOpType.TreeopDescendants);
			}
			else
			{
				descendants.CollectionInternal.CheckCache();
			}
			return siblings;
		}
	}

	public MiningDistributionCollection Distribution
	{
		get
		{
			if (distributions == null)
			{
				DataRow[] rows = (DataRow[])AdomdUtils.GetProperty(miningContentNodeRow, miningContentNodeDistributionColumn);
				distributions = new MiningDistributionCollection(connection, this, rows);
			}
			return distributions;
		}
	}

	public PropertyCollection Properties
	{
		get
		{
			if (propertiesCollection == null)
			{
				propertiesCollection = new PropertyCollection(miningContentNodeRow, this);
			}
			return propertiesCollection;
		}
	}

	AdomdConnection IMetadataObject.Connection => connection;

	string IMetadataObject.Catalog => catalog;

	string IMetadataObject.SessionId => sessionId;

	string IMetadataObject.CubeName => ParentMiningModel.Name;

	string IMetadataObject.UniqueName => Name;

	Type IMetadataObject.Type => typeof(MiningContentNode);

	internal MiningContentNode(AdomdConnection connection, DataRow miningContentNodeRow, MiningModel parentMiningModel, string catalog, string sessionId)
	{
		this.connection = connection;
		this.miningContentNodeRow = miningContentNodeRow;
		this.parentMiningModel = parentMiningModel;
		propertiesCollection = null;
		this.catalog = catalog;
		this.sessionId = sessionId;
	}

	public override string ToString()
	{
		return Name;
	}

	internal void SetParentNode(MiningContentNode node)
	{
		parent = node;
	}

	public override int GetHashCode()
	{
		if (!hashCodeCalculated)
		{
			hashCode = AdomdUtils.GetHashCode(this);
			hashCodeCalculated = true;
		}
		return hashCode;
	}

	public override bool Equals(object obj)
	{
		return AdomdUtils.Equals(this, obj as IMetadataObject);
	}

	public static bool operator ==(MiningContentNode o1, MiningContentNode o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(MiningContentNode o1, MiningContentNode o2)
	{
		return !(o1 == o2);
	}
}
