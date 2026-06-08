using System;
using System.Globalization;
using System.Linq.Expressions;
using Microsoft.AnalysisServices.Common;

namespace Microsoft.AnalysisServices.BackEnd;

public sealed class Relationship : IDataModelingObject, IDataModelingCompatibilityObject
{
	private RelationshipDefinitionType definitionType;

	private SecurityFilteringBehavior securityFilteringBehavior;

	private CrossFilterDirection crossFilterDirection;

	internal string ID { get; set; }

	public DataModelingColumn FromColumn { get; internal set; }

	public DataModelingColumn ToColumn { get; internal set; }

	public bool Active { get; set; }

	public SecurityFilteringBehavior SecurityFilteringBehavior
	{
		get
		{
			return securityFilteringBehavior;
		}
		set
		{
			if (value == SecurityFilteringBehavior.BothDirections && CrossFilterDirection == CrossFilterDirection.Both)
			{
				securityFilteringBehavior = SecurityFilteringBehavior.BothDirections;
			}
			else
			{
				securityFilteringBehavior = SecurityFilteringBehavior.OneDirection;
			}
		}
	}

	public bool EnforceReferentialIntegrity { get; set; }

	public bool AllowReferentialIntegrity { get; set; }

	public RelationshipDefinitionType DefinitionType
	{
		get
		{
			return definitionType;
		}
		set
		{
			if (CanChangeRelationshipDefinitionType(value))
			{
				definitionType = value;
			}
		}
	}

	public CrossFilterDirection CrossFilterDirection
	{
		get
		{
			return crossFilterDirection;
		}
		set
		{
			crossFilterDirection = value;
			if (crossFilterDirection != CrossFilterDirection.Both)
			{
				SecurityFilteringBehavior = SecurityFilteringBehavior.OneDirection;
			}
		}
	}

	public RelationshipEndMultiplicity FromEndMultiplicity { get; set; }

	public RelationshipEndMultiplicity ToEndMultiplicity { get; set; }

	public string Name { get; set; }

	public string Description
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public int CompatibilityLevel
	{
		get
		{
			if (CrossFilterDirection != CrossFilterDirection.Single)
			{
				return 1200;
			}
			return 1103;
		}
	}

	public event EventHandler<PropertyValueChangedEventArgs> PropertyChanged;

	public Relationship(DataModelingColumn fromColumn, DataModelingColumn toColumn)
	{
		FromColumn = fromColumn;
		ToColumn = toColumn;
		Active = false;
		EnforceReferentialIntegrity = false;
		AllowReferentialIntegrity = false;
		CrossFilterDirection = CrossFilterDirection.Single;
		FromEndMultiplicity = RelationshipEndMultiplicity.Many;
		ToEndMultiplicity = RelationshipEndMultiplicity.One;
		SecurityFilteringBehavior = SecurityFilteringBehavior.OneDirection;
	}

	public Relationship(DataModelingColumn fromColumn, DataModelingColumn toColumn, ReferenceMeasureGroupDimension referenceMeasureGroupDimension)
		: this(fromColumn, toColumn)
	{
		Active = referenceMeasureGroupDimension != null;
	}

	public Relationship Clone()
	{
		Relationship relationship = new Relationship(FromColumn, ToColumn);
		relationship.Active = Active;
		relationship.AllowReferentialIntegrity = AllowReferentialIntegrity;
		relationship.EnforceReferentialIntegrity = EnforceReferentialIntegrity;
		relationship.DefinitionType = DefinitionType;
		relationship.CrossFilterDirection = CrossFilterDirection;
		relationship.FromEndMultiplicity = FromEndMultiplicity;
		relationship.ToEndMultiplicity = ToEndMultiplicity;
		relationship.SecurityFilteringBehavior = SecurityFilteringBehavior;
		return relationship;
	}

	public void CopyTo(Relationship target)
	{
		target.Active = Active;
		target.DefinitionType = DefinitionType;
		target.CrossFilterDirection = CrossFilterDirection;
		target.FromEndMultiplicity = FromEndMultiplicity;
		target.ToEndMultiplicity = ToEndMultiplicity;
		target.SecurityFilteringBehavior = SecurityFilteringBehavior;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentCulture, "{0} - {2} => {1} - {3} : {4}, {5} : {6}", FromColumn, ToColumn, FromEndMultiplicity.ToString(), ToEndMultiplicity.ToString(), CrossFilterDirection.ToString(), DefinitionType.ToString(), Active.ToString(CultureInfo.InvariantCulture));
	}

	public override bool Equals(object obj)
	{
		Relationship relationship = obj as Relationship;
		if (obj == null)
		{
			return false;
		}
		if (FromColumn == relationship.FromColumn)
		{
			return ToColumn == relationship.ToColumn;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return FromColumn.GetHashCode() ^ ToColumn.GetHashCode();
	}

	private void OnPropertyChanged(Expression<Func<object>> property, object oldValue)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		if (this.PropertyChanged != null)
		{
			this.PropertyChanged(this, new PropertyValueChangedEventArgs(NotifyHelper.Name<object>(property), oldValue));
		}
	}

	private bool CanChangeRelationshipDefinitionType(RelationshipDefinitionType relType)
	{
		return true;
	}

	internal Relationship AddToStorage()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		Relationship val = new Relationship();
		val.ID = Guid.NewGuid().ToString();
		string text = string.Format(CultureInfo.CurrentCulture, "{0} {1}", FromColumn.Table.Id, FromColumn.Id);
		string text2 = string.Format(CultureInfo.CurrentCulture, "{0} {1}", ToColumn.Table.Id, ToColumn.Id);
		string text3 = text;
		string text4 = text2;
		INameValidator nameValidator = FromColumn.Table.Sandbox.NameValidators.RelationshipRoleName(this);
		text3 = nameValidator.MakeValidName(text, considerBaseName: true);
		text4 = nameValidator.MakeValidName(text2, considerBaseName: true);
		if (!nameValidator.IsNameValid(text3, out var error))
		{
			text3 = Guid.NewGuid().ToString();
		}
		if (!nameValidator.IsNameValid(text4, out error))
		{
			text4 = Guid.NewGuid().ToString();
		}
		if (string.CompareOrdinal(text3, text4) == 0)
		{
			text4 = nameValidator.MakeValidName(text4, considerBaseName: false);
			if (!nameValidator.IsNameValid(text4, out error) || string.CompareOrdinal(text3, text4) == 0)
			{
				text4 = Guid.NewGuid().ToString();
			}
		}
		SetRelationshipEnd(val.FromRelationshipEnd, FromColumn, text3, (Multiplicity)0);
		SetRelationshipEnd(val.ToRelationshipEnd, ToColumn, text4, (Multiplicity)1);
		((DataModelingTableAmo)FromColumn.Table).Dimension.Relationships.Add(val);
		return val;
	}

	internal Relationship RetrieveRelationshipObject()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		foreach (Relationship item in (ModelComponentCollection)((DataModelingTableAmo)FromColumn.Table).Dimension.Relationships)
		{
			Relationship val = item;
			if (string.CompareOrdinal(val.FromRelationshipEnd.DimensionID, FromColumn.Table.Id) == 0 && ((ModelComponentCollection)val.FromRelationshipEnd.Attributes).Count == 1 && string.CompareOrdinal(val.FromRelationshipEnd.Attributes[0].AttributeID, FromColumn.Id) == 0 && string.CompareOrdinal(val.ToRelationshipEnd.DimensionID, ToColumn.Table.Id) == 0 && ((ModelComponentCollection)val.ToRelationshipEnd.Attributes).Count == 1 && string.CompareOrdinal(val.ToRelationshipEnd.Attributes[0].AttributeID, ToColumn.Id) == 0)
			{
				return val;
			}
		}
		return null;
	}

	private static void SetRelationshipEnd(RelationshipEnd relationshipEnd, DataModelingColumn column, string role, Multiplicity multiplicity)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		relationshipEnd.DimensionID = column.Table.Id;
		relationshipEnd.Attributes.Add(new RelationshipEndAttribute(column.Id));
		relationshipEnd.Role = role;
		relationshipEnd.Multiplicity = multiplicity;
	}
}
