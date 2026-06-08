using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Xml.Serialization;

namespace Microsoft.AnalysisServices;

[Guid("BEFEC6F2-9837-433d-AC2D-C13D05AAAC46")]
[StrongNameIdentityPermission(SecurityAction.InheritanceDemand, PublicKey = "0024000004800000940000000602000000240000525341310004000001000100272736AD6E5F9586BAC2D531EABC3ACC666C2F8EC879FA94F8F7B0327D2FF2ED523448F83C3D5C5DD2DFC7BC99C5286B2C125117BF5CBE242B9D41750732B2BDFFE649C6EFB8E5526D526FDD130095ECDB7BF210809C6CDAD8824FAA9AC0310AC3CBA2AA0523567B2DFA7FE250B30FACBD62D4EC99B94AC47C7D3B28F1F6E4C8")]
[XmlInclude(typeof(ScalarMiningStructureColumn))]
[XmlInclude(typeof(TableMiningStructureColumn))]
public abstract class MiningStructureColumn : NamedComponent
{
	[Browsable(false)]
	[XmlIgnore]
	public MiningStructure ParentMiningStructure
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent is MiningStructure)
			{
				return (MiningStructure)(object)parent;
			}
			if (parent is MiningStructureColumn)
			{
				return ((MiningStructureColumn)(object)parent).ParentMiningStructure;
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Database ParentDatabase
	{
		get
		{
			IModelComponent parent = ((ModelComponent)this).Parent;
			if (parent is MiningStructure)
			{
				return (Database)(object)parent.Parent;
			}
			if (parent is MiningStructureColumn)
			{
				return ((MiningStructureColumn)(object)parent).ParentDatabase;
			}
			return null;
		}
	}

	[Browsable(false)]
	[XmlIgnore]
	public Server ParentServer => ParentDatabase?.Parent;

	protected MiningStructureColumn()
	{
	}

	protected MiningStructureColumn(string name)
		: base(name)
	{
		((NamedComponent)this).ID = Utils.GetNewID(name, ((object)this).GetType());
	}

	protected MiningStructureColumn(string name, string id)
		: base(name, id)
	{
	}

	public virtual MiningModelColumn CreateDerivedColumn()
	{
		MiningModelColumn miningModelColumn = new MiningModelColumn();
		((NamedComponent)miningModelColumn).Name = ((NamedComponent)this).Name;
		miningModelColumn.Usage = "Input";
		miningModelColumn.SourceColumnID = ((NamedComponent)this).ID;
		return miningModelColumn;
	}

	protected MiningStructureColumn CopyTo(MiningStructureColumn obj)
	{
		((NamedComponent)this).CopyTo((NamedComponent)(object)obj);
		return obj;
	}

	public abstract MiningStructureColumn Clone();

	protected internal override void BeforeRemove(bool cleanUp)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		if (!cleanUp)
		{
			return;
		}
		MiningStructure parentMiningStructure = ParentMiningStructure;
		if (parentMiningStructure == null)
		{
			return;
		}
		string iD = ((NamedComponent)this).ID;
		MiningModelCollection miningModels = parentMiningStructure.MiningModels;
		foreach (MiningStructureColumn item in (ModelComponentCollection)parentMiningStructure.Columns)
		{
			if (this != item && item is ScalarMiningStructureColumn)
			{
				Utils.RemoveIdFromCollection(((ScalarMiningStructureColumn)item).ClassifiedColumns, iD);
			}
		}
		if (((ModelComponentCollection)miningModels).Count <= 0)
		{
			return;
		}
		StringCollection stringCollection = new StringCollection();
		stringCollection.Add(iD);
		NamedComponent val = (NamedComponent)((ModelComponent)this).Parent;
		while ((object)val != parentMiningStructure)
		{
			stringCollection.Add(val.ID);
			val = (NamedComponent)((ModelComponent)val).Parent;
		}
		foreach (MiningModel item2 in (ModelComponentCollection)parentMiningStructure.MiningModels)
		{
			RemoveDependentMiningModelColumns(item2.Columns, stringCollection, stringCollection.Count - 1);
		}
	}

	private void RemoveDependentMiningModelColumns(MiningModelColumnCollection columns, StringCollection path, int pathPosition)
	{
		string strB = path[pathPosition];
		if (pathPosition == 0)
		{
			for (int num = ((ModelComponentCollection)columns).Count - 1; num >= 0; num--)
			{
				if (string.Compare(columns[num].SourceColumnID, strB, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
				{
					((ModelComponentCollection)columns).RemoveAt(num);
				}
			}
			return;
		}
		pathPosition--;
		for (int num2 = ((ModelComponentCollection)columns).Count - 1; num2 >= 0; num2--)
		{
			MiningModelColumn miningModelColumn = columns[num2];
			if (string.Compare(miningModelColumn.SourceColumnID, strB, ignoreCase: true, CultureInfo.InvariantCulture) == 0)
			{
				RemoveDependentMiningModelColumns(miningModelColumn.Columns, path, pathPosition);
			}
		}
	}
}
