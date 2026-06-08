using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Database;

internal class ModifiableColumnDefinition : IColumnDefinition
{
	private IEnumerable<IConstraint> _constraints;

	private IList<ModifiableConstraint> _modifiableConstraints;

	public string ColumnIdentifier { get; set; }

	public IDataType DataType { get; set; }

	public bool IsIdentity { get; set; }

	public bool IsComputed { get; set; }

	public IEnumerable<IConstraint> Constraints
	{
		get
		{
			if (_modifiableConstraints != null)
			{
				return _modifiableConstraints;
			}
			if (_constraints != null)
			{
				return _constraints;
			}
			return new ModifiableConstraint[0];
		}
	}

	public IList<ModifiableConstraint> ModifiableConstraints
	{
		get
		{
			if (_modifiableConstraints == null)
			{
				_modifiableConstraints = _constraints.ToConstraintsList();
			}
			return _modifiableConstraints;
		}
	}

	public ModifiableColumnDefinition(IColumnDefinition columnDefinition)
	{
		ColumnIdentifier = columnDefinition.ColumnIdentifier;
		_constraints = columnDefinition.Constraints;
		DataType = columnDefinition.DataType;
		IsIdentity = columnDefinition.IsIdentity;
		IsComputed = columnDefinition.IsComputed;
	}

	public ModifiableColumnDefinition(string columnIdentifier, IDataType dataType, bool isIdentity, bool isComputed)
	{
		ColumnIdentifier = columnIdentifier;
		DataType = dataType;
		IsIdentity = isIdentity;
		IsComputed = isComputed;
	}
}
