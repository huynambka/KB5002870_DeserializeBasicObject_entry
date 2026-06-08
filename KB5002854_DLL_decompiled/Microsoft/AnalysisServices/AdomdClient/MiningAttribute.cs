namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MiningAttribute
{
	internal MiningModel parentModel;

	internal string name;

	internal string shortName;

	internal MiningModelColumn valueColumn;

	internal MiningModelColumn keyColumn;

	internal MiningModelColumn parentColumn;

	internal int attributeID;

	internal MiningFeatureSelection featureSelection;

	internal bool isInput;

	internal bool isPredictable;

	public string Name => name;

	public string ShortName => shortName;

	public int AttributeID
	{
		get
		{
			if (attributeID == -1 && parentModel != null && parentModel.Attributes != null && parentModel.Attributes.hashAttrIDs != null && parentModel.Attributes.hashAttrIDs.ContainsKey(Name))
			{
				attributeID = (int)parentModel.Attributes.hashAttrIDs[Name];
			}
			return attributeID;
		}
	}

	public MiningModelColumn ValueColumn => valueColumn;

	public MiningModelColumn KeyColumn => keyColumn;

	public bool IsInput => isInput;

	public bool IsPredictable => isPredictable;

	public MiningFeatureSelection FeatureSelection => featureSelection;

	internal MiningAttribute(MiningModel parentModel, string attributeDisplayName)
	{
		attributeID = -1;
		this.parentModel = parentModel;
		name = attributeDisplayName;
		shortName = "";
		valueColumn = null;
		keyColumn = null;
		featureSelection = MiningFeatureSelection.NotSelected;
		isInput = false;
		isPredictable = false;
		ParseAttributeName();
		if (valueColumn != null)
		{
			isInput = valueColumn.IsInput;
			isPredictable = valueColumn.IsPredictable;
		}
		else if (parentColumn != null)
		{
			isInput = parentColumn.IsInput;
			isPredictable = parentColumn.IsPredictable;
		}
	}

	internal MiningAttribute(MiningModel parentModel)
	{
		attributeID = -1;
		this.parentModel = parentModel;
		name = "";
		shortName = "";
		valueColumn = null;
		keyColumn = null;
		featureSelection = MiningFeatureSelection.NotSelected;
	}

	private void ParseAttributeName()
	{
		if (name.Length == 0)
		{
			return;
		}
		int num = name.IndexOf('(');
		int num2 = name.IndexOf(')');
		int num3 = name.IndexOf('.');
		bool flag = false;
		if (num > 0 && num2 > num && (num3 < 0 || num3 == num2 + 1))
		{
			flag = true;
		}
		if (!flag)
		{
			valueColumn = parentModel.Columns[name];
			if (valueColumn != null)
			{
				shortName = name;
			}
			return;
		}
		bool flag2 = num3 < 0;
		string index = name.Substring(0, num);
		parentColumn = parentModel.Columns[index];
		if (parentColumn == null)
		{
			return;
		}
		if (flag2)
		{
			valueColumn = null;
			MiningModelColumnCollection.Enumerator enumerator = parentColumn.Columns.GetEnumerator();
			while (enumerator.MoveNext())
			{
				MiningModelColumn current = enumerator.Current;
				if (current.Content == "KEY")
				{
					keyColumn = current;
					shortName = name;
				}
			}
		}
		else
		{
			string index2 = name.Substring(num3 + 1);
			valueColumn = parentColumn.Columns[index2];
			shortName = index2;
		}
	}
}
