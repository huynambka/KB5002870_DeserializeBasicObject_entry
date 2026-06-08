using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Tabular;

namespace Microsoft.AnalysisServices.BackEnd;

internal static class TabularObjectTranslatorFactory
{
	private static readonly Dictionary<ObjectType, Type> TabularObjectTranslatorMapping = new Dictionary<ObjectType, Type>
	{
		{
			(ObjectType)5,
			typeof(TabularAttributeHierarchyImpactTranslator)
		},
		{
			(ObjectType)4,
			typeof(TabularColumnImpactTranslator)
		},
		{
			(ObjectType)9,
			typeof(TabularHierarchyImpactTranslator)
		},
		{
			(ObjectType)10,
			typeof(TabularHierarchyLevelImpactTranslator)
		},
		{
			(ObjectType)12,
			typeof(TabularKpiImpactTranslator)
		},
		{
			(ObjectType)8,
			typeof(TabularMeasureImpactTranslator)
		},
		{
			(ObjectType)6,
			typeof(TabularPartitionImpactTranslator)
		},
		{
			(ObjectType)29,
			typeof(TabularPerspectiveImpactTranslator)
		},
		{
			(ObjectType)30,
			typeof(TabularPerpectiveTableImpactTranslator)
		},
		{
			(ObjectType)31,
			typeof(TabularPerspectiveColumnImpactTranslator)
		},
		{
			(ObjectType)32,
			typeof(TabularPerspectiveHierarchyImpactTranslator)
		},
		{
			(ObjectType)33,
			typeof(TabularPerspectiveMeasureImpactTranslator)
		},
		{
			(ObjectType)7,
			typeof(TabularRelationshipImpactTranslator)
		},
		{
			(ObjectType)3,
			typeof(TabularTableImpactTranslator)
		}
	};

	private static readonly Dictionary<ObjectType, TabularObjectImpactTranslator> TabularObjectImpactTranslators = new Dictionary<ObjectType, TabularObjectImpactTranslator>();

	internal static TabularObjectImpactTranslator GetTranslator(ObjectType objectType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		TabularObjectImpactTranslator value = null;
		if (!TabularObjectImpactTranslators.TryGetValue(objectType, out value) && TabularObjectTranslatorMapping.TryGetValue(objectType, out var value2))
		{
			value = (TabularObjectImpactTranslator)Activator.CreateInstance(value2);
			TabularObjectImpactTranslators.Add(objectType, value);
		}
		return value;
	}
}
