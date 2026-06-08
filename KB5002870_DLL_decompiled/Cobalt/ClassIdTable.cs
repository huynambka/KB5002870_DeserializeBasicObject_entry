using System;
using Cobalt.Base.Collections;

namespace Cobalt;

public class ClassIdTable : TupleLookupTable<Type, ulong>
{
	public void GetClassId(Type classType, out ulong classId)
	{
		LookupByItem1(classType, out classId);
	}

	public void GetClassType(ulong classId, out Type classType)
	{
		LookupByItem2(classId, out classType);
	}
}
