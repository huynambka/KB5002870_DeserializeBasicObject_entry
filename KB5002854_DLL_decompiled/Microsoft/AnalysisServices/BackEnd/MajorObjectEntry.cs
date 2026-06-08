using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.AnalysisServices.BackEnd;

internal sealed class MajorObjectEntry
{
	private MajorObject majorObject;

	private static Dictionary<Type, HashSet<Type>> lookupTable;

	static MajorObjectEntry()
	{
		lookupTable = new Dictionary<Type, HashSet<Type>>();
		lookupTable.Add(typeof(DataSource), new HashSet<Type>());
		lookupTable.Add(typeof(RelationalDataSource), new HashSet<Type>());
		lookupTable.Add(typeof(DataSourceView), new HashSet<Type>());
		lookupTable.Add(typeof(DatabasePermission), new HashSet<Type>());
		lookupTable.Add(typeof(CubePermission), new HashSet<Type>());
		lookupTable.Add(typeof(Dimension), new HashSet<Type>());
		lookupTable.Add(typeof(Role), new HashSet<Type>());
		lookupTable.Add(typeof(MdxScript), new HashSet<Type>());
		lookupTable.Add(typeof(Partition), new HashSet<Type>());
		lookupTable.Add(typeof(MeasureGroup), new HashSet<Type>(new Type[1] { typeof(Partition) }));
		lookupTable.Add(typeof(Cube), new HashSet<Type>(new Type[4]
		{
			typeof(MdxScript),
			typeof(MeasureGroup),
			typeof(Partition),
			typeof(CubePermission)
		}));
		lookupTable.Add(typeof(Database), new HashSet<Type>(new Type[10]
		{
			typeof(MdxScript),
			typeof(DatabasePermission),
			typeof(CubePermission),
			typeof(DataSource),
			typeof(DataSourceView),
			typeof(Dimension),
			typeof(Role),
			typeof(MeasureGroup),
			typeof(Cube),
			typeof(Partition)
		}));
	}

	public MajorObjectEntry(MajorObject majorObject)
	{
		this.majorObject = majorObject;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is MajorObjectEntry majorObjectEntry))
		{
			return false;
		}
		return majorObject == majorObjectEntry.majorObject;
	}

	public override int GetHashCode()
	{
		return ((object)majorObject).GetHashCode();
	}

	internal bool Contains(MajorObjectEntry item)
	{
		Type type = ((object)majorObject).GetType();
		if (!lookupTable.Keys.Contains(type))
		{
			return false;
		}
		if (!lookupTable[type].Contains(((object)item.majorObject).GetType()))
		{
			return false;
		}
		MajorObject obj = majorObject;
		MeasureGroup val = (MeasureGroup)(object)((obj is MeasureGroup) ? obj : null);
		MajorObject obj2 = item.majorObject;
		Partition val2 = (Partition)(object)((obj2 is Partition) ? obj2 : null);
		if (val != null && val2 != null)
		{
			if (val.Partitions.Contains(val2))
			{
				return true;
			}
			return false;
		}
		return true;
	}

	internal void DoUpdate(UpdateOptions updateOptions)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		majorObject.Update(updateOptions);
	}

	internal void DoDelete()
	{
		majorObject.Drop();
	}

	internal Type GetMajorObjectType()
	{
		return ((object)majorObject).GetType();
	}
}
