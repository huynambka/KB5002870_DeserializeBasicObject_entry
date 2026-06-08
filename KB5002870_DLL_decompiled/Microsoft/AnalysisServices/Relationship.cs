using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300/300")]
public class Relationship : ModelComponent, ICloneable
{
	private string id;

	private bool visible = true;

	private ProcessingState processingState;

	private DefinitionType definitionType;

	private CrossFilterDirection cfDirection;

	private ActiveState activeState;

	private RelationshipEnd fromRelationshipEnd = new RelationshipEnd();

	private RelationshipEnd toRelationshipEnd = new RelationshipEnd();

	protected internal override string FriendlyName => id;

	protected internal override string KeyForCollection => ID;

	[XmlElement(IsNullable = false, Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	public string ID
	{
		get
		{
			return id;
		}
		set
		{
			if (value != id)
			{
				if (((ModelComponent)this).OwningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("ID", typeof(Relationship).Name));
				}
				id = Utils.Trim(value);
			}
		}
	}

	[DefaultValue(true)]
	[LocalizedDescription("PropertyDescription_Relationship_Visible")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
	public bool Visible
	{
		get
		{
			return visible;
		}
		set
		{
			visible = value;
		}
	}

	[LocalizedCategory("PropertyCategory_Advanced")]
	[LocalizedDescription("PropertyDescription_Relationship_ProcessingState")]
	[ReadOnly(true)]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2011/engine/300")]
	public ProcessingState ProcessingState
	{
		get
		{
			return processingState;
		}
		set
		{
			processingState = value;
		}
	}

	[DefaultValue(DefinitionType.Identity)]
	[LocalizedDescription("PropertyDescription_Relationship_DefinitionType")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	public DefinitionType DefinitionType
	{
		get
		{
			return definitionType;
		}
		set
		{
			definitionType = value;
		}
	}

	[DefaultValue(CrossFilterDirection.ToEndFiltersFromEnd)]
	[LocalizedDescription("PropertyDescription_Relationship_CFDirection")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	public CrossFilterDirection CrossFilterDirection
	{
		get
		{
			return cfDirection;
		}
		set
		{
			cfDirection = value;
		}
	}

	[DefaultValue(ActiveState.ActiveStateIgnore)]
	[LocalizedDescription("PropertyDescription_Relationship_ActiveState")]
	[XmlElement(Namespace = "http://schemas.microsoft.com/analysisservices/2013/engine/500")]
	public ActiveState ActiveState
	{
		get
		{
			return activeState;
		}
		set
		{
			activeState = value;
		}
	}

	[LocalizedDescription("PropertyDescription_Relationship_FromRelationshipEnd")]
	public RelationshipEnd FromRelationshipEnd => fromRelationshipEnd;

	[LocalizedDescription("PropertyDescription_Relationship_ToRelationshipEnd")]
	public RelationshipEnd ToRelationshipEnd => toRelationshipEnd;

	public Relationship()
	{
	}

	public Relationship(string id)
	{
		this.id = id;
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public Relationship Clone()
	{
		return CopyTo(new Relationship());
	}

	public Relationship CopyTo(Relationship obj)
	{
		((ModelComponent)this).CopyTo((ModelComponent)(object)obj);
		obj.ID = ID;
		obj.Visible = Visible;
		obj.ProcessingState = ProcessingState;
		obj.DefinitionType = DefinitionType;
		obj.cfDirection = cfDirection;
		obj.ActiveState = ActiveState;
		FromRelationshipEnd.CopyTo(obj.FromRelationshipEnd);
		ToRelationshipEnd.CopyTo(obj.ToRelationshipEnd);
		return obj;
	}
}
