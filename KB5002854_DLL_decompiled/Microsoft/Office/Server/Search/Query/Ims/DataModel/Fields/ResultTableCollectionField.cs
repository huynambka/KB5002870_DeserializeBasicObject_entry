using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Office.Server.Search.Query.Ims.DataModel.Types;

namespace Microsoft.Office.Server.Search.Query.Ims.DataModel.Fields;

public class ResultTableCollectionField : UpdateableField, IUpdateableResultTableCollectionField, IResultTableCollectionField, IUpdateableField, IField, ISizeEstimable
{
	private ResultTableCollection resultTableCollection;

	public override object Value
	{
		get
		{
			return resultTableCollection;
		}
		set
		{
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			if (value == null)
			{
				resultTableCollection = null;
				return;
			}
			ResultTableCollection val = (ResultTableCollection)((value is ResultTableCollection) ? value : null);
			if (val != null)
			{
				resultTableCollection = val;
				return;
			}
			throw new SchemaException("Invalid value for ResultTableCollectionField: " + value.GetType().FullName);
		}
	}

	public override long SizeEstimate => 0L;

	ResultTableCollection IResultTableCollectionField.ResultTableCollectionValue => resultTableCollection;

	ResultTableCollection IUpdateableResultTableCollectionField.ResultTableCollectionValue
	{
		get
		{
			return resultTableCollection;
		}
		set
		{
			resultTableCollection = value;
		}
	}

	public override bool IsNull()
	{
		return resultTableCollection == null;
	}

	public override int CompareField(IField fieldToCompare)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (fieldToCompare == null)
		{
			if (resultTableCollection != null)
			{
				return 1;
			}
			return 0;
		}
		if (fieldToCompare is ResultTableCollectionField field)
		{
			return ResultTableCollectionType.CompareFields(this, field);
		}
		throw new SchemaException("Cannot compare ResultTableCollectionField to field of type " + ((object)fieldToCompare).GetType().FullName);
	}

	public override IUpdateableField Duplicate()
	{
		ResultTableCollectionField resultTableCollectionField = new ResultTableCollectionField();
		resultTableCollectionField.resultTableCollection = resultTableCollection;
		return (IUpdateableField)(object)resultTableCollectionField;
	}

	public override void UpdateFrom(IField other)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (Fields.IsNull(other))
		{
			resultTableCollection = null;
			return;
		}
		if (other is ResultTableCollectionField resultTableCollectionField)
		{
			resultTableCollection = resultTableCollectionField.resultTableCollection;
			return;
		}
		throw new SchemaException("Cannot update result table collection field with a field of type " + ((object)other).GetType().FullName);
	}

	public bool Equals(ResultTableCollectionField other)
	{
		if (object.ReferenceEquals(null, other))
		{
			return false;
		}
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		return ResultTableCollectionType.CompareFields(other, this) == 0;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(null, obj))
		{
			return false;
		}
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj.GetType() != typeof(ResultTableCollectionField))
		{
			return false;
		}
		return Equals((ResultTableCollectionField)obj);
	}

	public override int GetHashCode()
	{
		if (resultTableCollection == null)
		{
			return 0;
		}
		return GetHashCode(resultTableCollection.QueryTerms);
	}

	private static int GetHashCode(string[] strings)
	{
		if (strings == null || strings.Length == 0)
		{
			return 0;
		}
		int num = strings[0].GetHashCode();
		for (int i = 1; i < strings.Length; i++)
		{
			num = (num * 397) ^ strings[i].GetHashCode();
		}
		return num;
	}
}
