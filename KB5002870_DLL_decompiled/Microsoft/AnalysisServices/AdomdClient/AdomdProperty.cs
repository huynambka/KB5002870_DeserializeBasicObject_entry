namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class AdomdProperty : IXmlaProperty, IXmlaPropertyKey
{
	private object parent;

	private string name;

	private object propertyValue;

	private string propertyNamespace;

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
				AdomdPropertyCollectionInternal internalCollection = ((AdomdPropertyCollection)Parent).InternalCollection;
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
			return propertyValue;
		}
		set
		{
			propertyValue = value;
		}
	}

	public string Namespace
	{
		get
		{
			return propertyNamespace;
		}
		set
		{
			if (propertyNamespace != value)
			{
				if (Parent == null)
				{
					propertyNamespace = value;
					return;
				}
				AdomdPropertyCollectionInternal internalCollection = ((AdomdPropertyCollection)Parent).InternalCollection;
				internalCollection.ChangeNamespace(this, value);
			}
		}
	}

	string IXmlaPropertyKey.Namespace
	{
		get
		{
			return propertyNamespace;
		}
		set
		{
			propertyNamespace = value;
		}
	}

	public AdomdProperty(string name, object propertyValue)
		: this(name, null, propertyValue)
	{
	}

	public AdomdProperty(string name, string propertyNamespace, object propertyValue)
	{
		this.name = name;
		this.propertyValue = propertyValue;
		this.propertyNamespace = propertyNamespace;
	}
}
