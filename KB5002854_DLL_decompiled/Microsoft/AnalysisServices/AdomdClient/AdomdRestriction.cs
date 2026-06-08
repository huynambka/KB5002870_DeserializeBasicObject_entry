namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AdomdRestriction : IXmlaProperty, IXmlaPropertyKey
{
	private object parent;

	private string name;

	private object restrictionValue;

	private string restrictionNamespace;

	public object Parent => parent;

	object IXmlaProperty.Parent
	{
		get
		{
			return parent;
		}
		set
		{
			parent = value;
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (name != value)
			{
				if (Parent == null)
				{
					name = value;
					return;
				}
				AdomdRestrictionCollectionInternal internalCollection = ((AdomdRestrictionCollection)Parent).InternalCollection;
				internalCollection.ChangeName(this, value);
			}
		}
	}

	string IXmlaPropertyKey.Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	public object Value
	{
		get
		{
			return restrictionValue;
		}
		set
		{
			restrictionValue = value;
		}
	}

	public string Namespace
	{
		get
		{
			return restrictionNamespace;
		}
		set
		{
			if (restrictionNamespace != value)
			{
				if (Parent == null)
				{
					restrictionNamespace = value;
					return;
				}
				AdomdRestrictionCollectionInternal internalCollection = ((AdomdRestrictionCollection)Parent).InternalCollection;
				internalCollection.ChangeNamespace(this, value);
			}
		}
	}

	string IXmlaPropertyKey.Namespace
	{
		get
		{
			return restrictionNamespace;
		}
		set
		{
			restrictionNamespace = value;
		}
	}

	public AdomdRestriction(string name, object restrictionValue)
		: this(name, null, restrictionValue)
	{
	}

	public AdomdRestriction(string name, string restrictionNamespace, object restrictionValue)
	{
		this.name = name;
		this.restrictionValue = restrictionValue;
		this.restrictionNamespace = restrictionNamespace;
	}
}
