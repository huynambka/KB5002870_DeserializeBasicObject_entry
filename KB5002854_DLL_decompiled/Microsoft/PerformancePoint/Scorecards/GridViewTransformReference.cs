using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class GridViewTransformReference : ICloneable, IDiffable
{
	private string id;

	private PropertyBag parameters;

	[XmlAttribute]
	public string Id
	{
		get
		{
			return id;
		}
		set
		{
			id = value;
		}
	}

	[XmlElement]
	public PropertyBag Parameters
	{
		get
		{
			return parameters;
		}
		set
		{
			parameters = value;
		}
	}

	public GridViewTransformReference()
	{
		parameters = new PropertyBag();
	}

	public GridViewTransformReference(string id)
	{
		this.id = id;
		parameters = new PropertyBag();
	}

	public GridViewTransformReference(string id, PropertyBag parameters)
	{
		this.id = id;
		this.parameters = new PropertyBag(parameters);
	}

	public GridViewTransformReference(GridViewTransformReference template)
	{
		if (template != null)
		{
			id = template.id;
			parameters = new PropertyBag(template.parameters);
		}
	}

	public object Clone()
	{
		return new GridViewTransformReference(this);
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is GridViewTransformReference gridViewTransformReference))
		{
			throw new ArgumentException(ClientResources.GetString("ExpectingObject_TypeGridViewTransformReference"), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewTransformReference_Id"), Id, gridViewTransformReference.Id);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("GridViewTransformReference_Parameters"), Parameters, gridViewTransformReference.Parameters);
		return diffCollection;
	}
}
