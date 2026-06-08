using System;
using System.Collections;
using System.Data;
using System.Globalization;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningAttributeCollection : ICollection, IEnumerable
{
	public struct Enumerator : IEnumerator
	{
		private int currentIndex;

		private MiningAttributeCollection attributes;

		public MiningAttribute Current
		{
			get
			{
				try
				{
					return attributes[currentIndex];
				}
				catch (ArgumentException)
				{
					throw new InvalidOperationException();
				}
			}
		}

		object IEnumerator.Current => attributes[currentIndex];

		internal Enumerator(MiningAttributeCollection miningModelAttributes)
		{
			currentIndex = -1;
			attributes = miningModelAttributes;
		}

		public bool MoveNext()
		{
			if (++currentIndex >= attributes.Count)
			{
				return false;
			}
			return true;
		}

		public void Reset()
		{
			currentIndex = -1;
		}
	}

	private ArrayList arAttributesInternal;

	internal Hashtable hashAttrIDs;

	internal static string attribQueryStmt = "CALL System.GetModelAttributes('{0}')";

	internal static int attIdIndex = 0;

	internal static int nameIndex = 1;

	internal static int shortNameIndex = 2;

	internal static int isInputIndex = 3;

	internal static int isPredictableIndex = 4;

	internal static int featureSelectionIndex = 5;

	internal static int keyColumnIndex = 6;

	internal static int valueColumnIndex = 7;

	public MiningAttribute this[int index] => (MiningAttribute)arAttributesInternal[index];

	public MiningAttribute this[string index] => Find(index);

	public bool IsSynchronized => false;

	public object SyncRoot => arAttributesInternal.SyncRoot;

	public int Count => arAttributesInternal.Count;

	internal MiningAttributeCollection(MiningModel parentModel)
	{
		arAttributesInternal = new ArrayList();
		PopulateCollection(parentModel);
	}

	internal MiningAttributeCollection(MiningModel parentModel, MiningFeatureSelection filter)
	{
		arAttributesInternal = new ArrayList();
		FilterCollection(parentModel.Attributes, filter);
	}

	private MiningModelColumn ModelColumnFromName(string colName, MiningModel parentModel)
	{
		MiningModelColumn result = null;
		if (colName == null || colName.Length == 0)
		{
			return result;
		}
		int num = colName.IndexOf(".", StringComparison.OrdinalIgnoreCase);
		string empty = string.Empty;
		string empty2 = string.Empty;
		if (num < 0)
		{
			empty = colName;
			if (empty.IndexOf("[", StringComparison.OrdinalIgnoreCase) == 0)
			{
				empty = empty.Substring(1, empty.Length - 2);
			}
			return parentModel.Columns[empty];
		}
		empty = colName.Substring(0, num);
		empty2 = colName.Substring(num + 1, colName.Length - num - 1);
		if (empty.IndexOf("[", StringComparison.OrdinalIgnoreCase) == 0)
		{
			empty = empty.Substring(1, empty.Length - 2);
		}
		MiningModelColumn miningModelColumn = parentModel.Columns[empty];
		if (empty2.IndexOf("[", StringComparison.OrdinalIgnoreCase) == 0)
		{
			empty2 = empty2.Substring(1, empty2.Length - 2);
		}
		return miningModelColumn.Columns[empty2];
	}

	private void PopulateCollection(MiningModel parentModel)
	{
		hashAttrIDs = new Hashtable();
		AdomdCommand adomdCommand = new AdomdCommand();
		adomdCommand.Connection = parentModel.ParentConnection;
		int num = 0;
		MiningModelColumnCollection.Enumerator enumerator = parentModel.Columns.GetEnumerator();
		while (enumerator.MoveNext())
		{
			MiningModelColumn current = enumerator.Current;
			if (current.IsTable)
			{
				MiningModelColumnCollection.Enumerator enumerator2 = current.Columns.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					_ = enumerator2.Current;
					num++;
				}
			}
		}
		adomdCommand.CommandText = string.Format(CultureInfo.InvariantCulture, attribQueryStmt, parentModel.Name);
		AdomdDataReader adomdDataReader = adomdCommand.ExecuteReader(CommandBehavior.SequentialAccess);
		while (adomdDataReader.Read())
		{
			int @int = adomdDataReader.GetInt32(attIdIndex);
			string name = adomdDataReader.GetString(nameIndex);
			string shortName = adomdDataReader.GetString(shortNameIndex);
			bool boolean = adomdDataReader.GetBoolean(isInputIndex);
			bool boolean2 = adomdDataReader.GetBoolean(isPredictableIndex);
			int int2 = adomdDataReader.GetInt32(featureSelectionIndex);
			string colName = adomdDataReader.GetString(keyColumnIndex);
			string colName2 = adomdDataReader.GetString(valueColumnIndex);
			MiningAttribute miningAttribute = new MiningAttribute(parentModel);
			miningAttribute.attributeID = @int;
			miningAttribute.name = name;
			miningAttribute.shortName = shortName;
			miningAttribute.isInput = boolean;
			miningAttribute.isPredictable = boolean2;
			miningAttribute.featureSelection = (MiningFeatureSelection)int2;
			miningAttribute.keyColumn = ModelColumnFromName(colName, parentModel);
			miningAttribute.valueColumn = ModelColumnFromName(colName2, parentModel);
			hashAttrIDs.Add(miningAttribute.name, miningAttribute.attributeID);
			arAttributesInternal.Add(miningAttribute);
		}
		adomdDataReader.Close();
		adomdCommand.Dispose();
	}

	private void FilterCollection(MiningAttributeCollection parentCollection, MiningFeatureSelection filter)
	{
		Enumerator enumerator = parentCollection.GetEnumerator();
		while (enumerator.MoveNext())
		{
			MiningAttribute current = enumerator.Current;
			bool flag = false;
			switch (filter)
			{
			case MiningFeatureSelection.All:
				flag = true;
				break;
			case MiningFeatureSelection.NotSelected:
				flag = current.FeatureSelection == MiningFeatureSelection.NotSelected;
				break;
			case MiningFeatureSelection.Selected:
				flag = current.FeatureSelection == MiningFeatureSelection.Input || current.FeatureSelection == MiningFeatureSelection.Output || current.FeatureSelection == MiningFeatureSelection.InputAndOutput;
				break;
			case MiningFeatureSelection.Input:
				flag = current.FeatureSelection == MiningFeatureSelection.Input;
				break;
			case MiningFeatureSelection.Output:
				flag = current.FeatureSelection == MiningFeatureSelection.Output;
				break;
			case MiningFeatureSelection.InputAndOutput:
				flag = current.FeatureSelection == MiningFeatureSelection.InputAndOutput;
				break;
			}
			if (flag)
			{
				arAttributesInternal.Add(current);
			}
		}
	}

	public MiningAttribute Find(string index)
	{
		return null;
	}

	public void CopyTo(MiningAttribute[] array, int index)
	{
		((ICollection)this).CopyTo((Array)array, index);
	}

	void ICollection.CopyTo(Array array, int index)
	{
		AdomdUtils.CheckCopyToParameters(array, index, Count);
		for (int i = 0; i < Count; i++)
		{
			array.SetValue(this[i], index + i);
		}
	}

	public Enumerator GetEnumerator()
	{
		return new Enumerator(this);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
