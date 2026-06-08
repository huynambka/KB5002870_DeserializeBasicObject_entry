using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.SharePoint.Linq.Provider;
using Microsoft.SharePoint.Linq.Rules;

namespace Microsoft.SharePoint.Linq;

internal static class OpUtil
{
	internal static readonly MethodInfo S_StringContains;

	internal static readonly MethodInfo S_StringStartsWith;

	internal static readonly MethodInfo SPI_MaterializeEntity;

	internal static readonly MethodInfo SPI_MaterializeDataServiceEntity;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo SPQ_SelectWithInfo;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo SPQ_SelectWithConnection;

	[QueryEfficiency(SourceType = Source.None, ParameterPattern = ParameterPattern.None, ClientRows = ClientRows.Unknown, ServerRows = ServerRows.Unknown, HasQuery = true, HasDataContext = true, HasList = true)]
	internal static readonly MethodInfo SPQ_GetSPDataListItems;

	internal static readonly MethodInfo SPQ_GetSPFieldValue;

	[QueryEfficiency(SourceType = Source.None, ParameterPattern = ParameterPattern.None, ClientRows = ClientRows.Single, ServerRows = ServerRows.Single, HasQuery = true, HasDataContext = true, HasList = true)]
	internal static readonly MethodInfo SPQ_CountSPDataListItems;

	[QueryEfficiency(SourceType = Source.None, ParameterPattern = ParameterPattern.None, ClientRows = ClientRows.Unknown, ServerRows = ServerRows.Unknown, HasQuery = true, HasDataContext = true, HasList = true)]
	internal static readonly MethodInfo SPQ_SkipSPDataListItems;

	[QueryEfficiency(SourceType = Source.None, ParameterPattern = ParameterPattern.None, ClientRows = ClientRows.Known, ServerRows = ServerRows.Unknown, HasQuery = true, HasDataContext = true, HasList = true)]
	internal static readonly MethodInfo SPQ_TakeSPDataListItems;

	[QueryEfficiency(SourceType = Source.None, ParameterPattern = ParameterPattern.None, ClientRows = ClientRows.Single, ServerRows = ServerRows.Unknown, HasQuery = true, HasDataContext = true, HasList = true)]
	internal static readonly MethodInfo SPQ_AnySPDataListItems;

	[QueryEfficiency(SourceType = Source.None, ParameterPattern = ParameterPattern.None, ClientRows = ClientRows.Single, ServerRows = ServerRows.Single, HasQuery = true, HasDataContext = true, HasList = true)]
	internal static readonly MethodInfo SPQ_ElementAtSPDataListItem;

	[QueryEfficiency(SourceType = Source.None, ParameterPattern = ParameterPattern.None, ClientRows = ClientRows.Single, ServerRows = ServerRows.Single, HasQuery = true, HasDataContext = true, HasList = true)]
	internal static readonly MethodInfo SPQ_LastSPDataListItem;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo SPQ_GetElementAsEnumerable;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_Aggregate;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceNoneFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AggregateA;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceNoneFuncFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AggregateAR;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_All;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_Any;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AnyP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_AsQueryable;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageNullableDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageNullableDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageNullableFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageNullableInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageNullableLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageNullableDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageNullableDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageNullableFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageNullableIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageNullableLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_AverageLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_Cast;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_Concat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_Contains;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_ContainsC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_Count;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_CountP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SingleIfEmpty)]
	internal static readonly MethodInfo Q_DefaultIfEmpty;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SingleIfEmpty)]
	internal static readonly MethodInfo Q_DefaultIfEmptyD;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_Distinct;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_DistinctC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_ElementAt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_ElementAtOrDefault;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_Except;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_ExceptC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_First;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_FirstP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_FirstOrDefault;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_FirstOrDefaultP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_GroupBy;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_GroupByC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_GroupByE;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_GroupByEC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_GroupByR;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_GroupByRC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_GroupByER;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_GroupByERC;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.GroupJoin, ClientRows = ClientRows.Join)]
	internal static readonly MethodInfo Q_GroupJoin;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.GroupJoin, ClientRows = ClientRows.Join)]
	internal static readonly MethodInfo Q_GroupJoinC;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.Intersect)]
	internal static readonly MethodInfo Q_Intersect;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.Intersect)]
	internal static readonly MethodInfo Q_IntersectC;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.Join, ClientRows = ClientRows.Join)]
	internal static readonly MethodInfo Q_Join;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.Join, ClientRows = ClientRows.Join)]
	internal static readonly MethodInfo Q_JoinC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_Last;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_LastP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_LastOrDefault;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_LastOrDefaultP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_LongCount;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_LongCountP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_Max;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_MaxS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_Min;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_MinS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_OfType;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_OrderBy;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_OrderByC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_OrderByDescending;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_OrderByDescendingC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_Reverse;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_Select;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_SelectI;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Unknown)]
	internal static readonly MethodInfo Q_SelectMany;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Unknown)]
	internal static readonly MethodInfo Q_SelectManyI;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.Unknown)]
	internal static readonly MethodInfo Q_SelectManyC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.Unknown)]
	internal static readonly MethodInfo Q_SelectManyCI;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SequenceEqual;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SequenceEqualC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_Single;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SingleP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SingleOrDefault;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SingleOrDefaultP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_Skip;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_SkipWhile;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_SkipWhileI;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumNullableDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumNullableDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumNullableFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumNullableInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumNullableLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumNullableDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumNullableDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumNullableFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumNullableIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumNullableLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo Q_SumLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Known)]
	internal static readonly MethodInfo Q_Take;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_TakeWhile;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_TakeWhileI;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_ThenBy;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_ThenByC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_ThenByDescending;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo Q_ThenByDescendingC;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_Union;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_UnionC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_Where;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo Q_WhereI;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_Aggregate;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceNoneFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AggregateA;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceNoneFuncFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AggregateAR;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_All;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_Any;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AnyP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_AsEnumerable;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageNullableDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageNullableDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageNullableFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageNullableInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageNullableLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageNullableDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageNullableDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageNullableFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageNullableIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageNullableLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_AverageLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_Cast;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_Concat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_Contains;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_ContainsC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_Count;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_CountP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SingleIfEmpty)]
	internal static readonly MethodInfo E_DefaultIfEmpty;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SingleIfEmpty)]
	internal static readonly MethodInfo E_DefaultIfEmptyD;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_Distinct;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_DistinctC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_ElementAt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_ElementAtOrDefault;

	[QueryEfficiency(SourceType = Source.None, ParameterPattern = ParameterPattern.None, ClientRows = ClientRows.None)]
	internal static readonly MethodInfo E_Empty;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_Except;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_ExceptC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_First;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_FirstP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_FirstOrDefault;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_FirstOrDefaultP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_GroupBy;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_GroupByC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_GroupByE;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_GroupByEC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_GroupByR;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_GroupByRC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_GroupByER;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFuncFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_GroupByERC;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.GroupJoin, ClientRows = ClientRows.Join)]
	internal static readonly MethodInfo E_GroupJoin;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.GroupJoin, ClientRows = ClientRows.Join)]
	internal static readonly MethodInfo E_GroupJoinC;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.Intersect)]
	internal static readonly MethodInfo E_Intersect;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.Intersect)]
	internal static readonly MethodInfo E_IntersectC;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.Join, ClientRows = ClientRows.Join)]
	internal static readonly MethodInfo E_Join;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.Join, ClientRows = ClientRows.Join)]
	internal static readonly MethodInfo E_JoinC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_Last;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_LastP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_LastOrDefault;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_LastOrDefaultP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_LongCount;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_LongCountP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxNullableDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxNullableDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxNullableFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxNullableInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxNullableLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_Max;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxNullableDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxNullableDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxNullableFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxNullableIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxNullableLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MaxS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinNullableDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinNullableDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinNullableFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinNullableInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinNullableLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_Min;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinNullableDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinNullableDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinNullableFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinNullableIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinNullableLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_MinS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_OfType;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_OrderBy;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_OrderByC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_OrderByDesc;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_OrderByDescC;

	[QueryEfficiency(SourceType = Source.None, ParameterPattern = ParameterPattern.None, ClientRows = ClientRows.Known)]
	internal static readonly MethodInfo E_Range;

	[QueryEfficiency(SourceType = Source.None, ParameterPattern = ParameterPattern.None, ClientRows = ClientRows.Known)]
	internal static readonly MethodInfo E_Repeat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_Reverse;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_Select;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_SelectI;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Unknown)]
	internal static readonly MethodInfo E_SelectMany;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Unknown)]
	internal static readonly MethodInfo E_SelectManyI;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.Unknown)]
	internal static readonly MethodInfo E_SelectManyC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFuncFunc, ClientRows = ClientRows.Unknown)]
	internal static readonly MethodInfo E_SelectManyCI;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SequenceEqual;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SequenceEqualC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_Single;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SingleP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SingleOrDefault;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SingleOrDefaultP;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_Skip;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_SkipWhile;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_SkipWhileI;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumNullableDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumNullableDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumNullableFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumNullableInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumNullableLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumNullableDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumNullableDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumNullableFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumNullableIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumNullableLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumDecimal;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumDouble;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumFloat;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumInt;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumLong;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumDecimalS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumDoubleS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumFloatS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumIntS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Single)]
	internal static readonly MethodInfo E_SumLongS;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.Source, ClientRows = ClientRows.Known)]
	internal static readonly MethodInfo E_Take;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_TakeWhile;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_TakeWhileI;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_ThenBy;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_ThenByC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_ThenByDesc;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.Source)]
	internal static readonly MethodInfo E_ThenByDescC;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_Union;

	[QueryEfficiency(SourceType = Source.Dual, ParameterPattern = ParameterPattern.SourceSource, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_UnionC;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_Where;

	[QueryEfficiency(SourceType = Source.Single, ParameterPattern = ParameterPattern.SourceFunc, ClientRows = ClientRows.SourceAtMost)]
	internal static readonly MethodInfo E_WhereI;

	private static readonly Dictionary<MethodInfo, FieldInfo> operatorFields;

	public static MethodInfo GetMethodOperator<T>(Expression<Func<T>> x)
	{
		MethodInfo methodInfo = ((MethodCallExpression)x.Body).Method;
		if (methodInfo.IsGenericMethod)
		{
			methodInfo = methodInfo.GetGenericMethodDefinition();
		}
		return methodInfo;
	}

	public static PropertyInfo GetPropertyOperator<T>(Expression<Func<T>> x)
	{
		return ((MemberExpression)x.Body).Member as PropertyInfo;
	}

	static OpUtil()
	{
		S_StringContains = GetMethodOperator(() => string.Empty.Contains(string.Empty));
		S_StringStartsWith = GetMethodOperator(() => string.Empty.StartsWith(string.Empty));
		SPI_MaterializeEntity = GetMethodOperator(() => SPItemMappingInfo.MaterializeEntity<int>(null, null, (SPListItem)(object)null, null, null));
		SPI_MaterializeDataServiceEntity = GetMethodOperator(() => SPItemMappingInfo.MaterializeDataServiceEntity(null, null, (SPListItem)(object)null, null, null));
		SPQ_SelectWithInfo = GetMethodOperator(() => ((IEnumerable<int>)null).SelectWithInfo((Func<int, int>)null, (SelectMappingInfo)null));
		SPQ_SelectWithConnection = GetMethodOperator(() => ((IEnumerable<int>)null).SelectWithConnection((Func<int, int>)null, (SPDataConnection)null, (IDictionary<string, SPDataList>)null));
		SPQ_GetSPDataListItems = GetMethodOperator(() => SPQueryable.GetSPDataListItems(null, null, null, null));
		SPQ_GetSPFieldValue = GetMethodOperator(() => SPQueryable.GetSPFieldValue<int>(null, null, (SPListItem)(object)null, null, null));
		SPQ_CountSPDataListItems = GetMethodOperator(() => SPQueryable.CountSPDataListItems(null, null, null, null));
		SPQ_SkipSPDataListItems = GetMethodOperator(() => SPQueryable.SkipSPDataListItems(null, null, null, 0, null));
		SPQ_TakeSPDataListItems = GetMethodOperator(() => SPQueryable.TakeSPDataListItems(null, null, null, 0, null));
		SPQ_AnySPDataListItems = GetMethodOperator(() => SPQueryable.AnySPDataListItems(null, null, null, null));
		SPQ_ElementAtSPDataListItem = GetMethodOperator(() => SPQueryable.ElementAtSPDataListItem(null, null, null, 0, throwExceptionOnDefault: false, null));
		SPQ_LastSPDataListItem = GetMethodOperator(() => SPQueryable.LastSPDataListItem(null, null, null, throwExceptionOnDefault: false, null));
		SPQ_GetElementAsEnumerable = GetMethodOperator(() => 0.GetElementAsEnumerable());
		Q_Aggregate = GetMethodOperator(() => ((IQueryable<int>)null).Aggregate((Expression<Func<int, int, int>>)null));
		Q_AggregateA = GetMethodOperator(() => ((IQueryable<int>)null).Aggregate(0, (Expression<Func<int, int, int>>)null));
		Q_AggregateAR = GetMethodOperator(() => ((IQueryable<int>)null).Aggregate(0, (Expression<Func<int, int, int>>)null, (Expression<Func<int, int>>)null));
		Q_All = GetMethodOperator(() => ((IQueryable<int>)null).All((Expression<Func<int, bool>>)null));
		Q_Any = GetMethodOperator(() => ((IQueryable<int>)null).Any());
		Q_AnyP = GetMethodOperator(() => ((IQueryable<int>)null).Any((Expression<Func<int, bool>>)null));
		Q_AsQueryable = GetMethodOperator(() => ((IEnumerable<int>)null).AsQueryable());
		Q_AverageNullableDecimal = GetMethodOperator(() => ((IQueryable<decimal?>)null).Average());
		Q_AverageNullableDouble = GetMethodOperator(() => ((IQueryable<double?>)null).Average());
		Q_AverageNullableFloat = GetMethodOperator(() => ((IQueryable<float?>)null).Average());
		Q_AverageNullableInt = GetMethodOperator(() => ((IQueryable<int?>)null).Average());
		Q_AverageNullableLong = GetMethodOperator(() => ((IQueryable<long?>)null).Average());
		Q_AverageNullableDecimalS = GetMethodOperator(() => ((IQueryable<int>)null).Average((Expression<Func<int, decimal?>>)null));
		Q_AverageNullableDoubleS = GetMethodOperator(() => ((IQueryable<int>)null).Average((Expression<Func<int, double?>>)null));
		Q_AverageNullableFloatS = GetMethodOperator(() => ((IQueryable<int>)null).Average((Expression<Func<int, float?>>)null));
		Q_AverageNullableIntS = GetMethodOperator(() => ((IQueryable<int>)null).Average((Expression<Func<int, int?>>)null));
		Q_AverageNullableLongS = GetMethodOperator(() => ((IQueryable<int>)null).Average((Expression<Func<int, long?>>)null));
		Q_AverageDecimal = GetMethodOperator(() => ((IQueryable<decimal>)null).Average());
		Q_AverageDouble = GetMethodOperator(() => ((IQueryable<double>)null).Average());
		Q_AverageFloat = GetMethodOperator(() => ((IQueryable<float>)null).Average());
		Q_AverageInt = GetMethodOperator(() => ((IQueryable<int>)null).Average());
		Q_AverageLong = GetMethodOperator(() => ((IQueryable<long>)null).Average());
		Q_AverageDecimalS = GetMethodOperator(() => ((IQueryable<int>)null).Average((Expression<Func<int, decimal>>)null));
		Q_AverageDoubleS = GetMethodOperator(() => ((IQueryable<int>)null).Average((Expression<Func<int, double>>)null));
		Q_AverageFloatS = GetMethodOperator(() => ((IQueryable<int>)null).Average((Expression<Func<int, float>>)null));
		Q_AverageIntS = GetMethodOperator(() => ((IQueryable<int>)null).Average((Expression<Func<int, int>>)null));
		Q_AverageLongS = GetMethodOperator(() => ((IQueryable<int>)null).Average((Expression<Func<int, long>>)null));
		Q_Cast = GetMethodOperator(() => ((IQueryable)null).Cast<int>());
		Q_Concat = GetMethodOperator(() => ((IQueryable<int>)null).Concat((IEnumerable<int>)null));
		Q_Contains = GetMethodOperator(() => ((IQueryable<int>)null).Contains(0));
		Q_ContainsC = GetMethodOperator(() => ((IQueryable<int>)null).Contains(0, null));
		Q_Count = GetMethodOperator(() => ((IQueryable<int>)null).Count());
		Q_CountP = GetMethodOperator(() => ((IQueryable<int>)null).Count((Expression<Func<int, bool>>)null));
		Q_DefaultIfEmpty = GetMethodOperator(() => ((IQueryable<int>)null).DefaultIfEmpty());
		Q_DefaultIfEmptyD = GetMethodOperator(() => ((IQueryable<int>)null).DefaultIfEmpty(0));
		Q_Distinct = GetMethodOperator(() => ((IQueryable<int>)null).Distinct());
		Q_DistinctC = GetMethodOperator(() => ((IQueryable<int>)null).Distinct((IEqualityComparer<int>)null));
		Q_ElementAt = GetMethodOperator(() => ((IQueryable<int>)null).ElementAt(0));
		Q_ElementAtOrDefault = GetMethodOperator(() => ((IQueryable<int>)null).ElementAtOrDefault(0));
		Q_Except = GetMethodOperator(() => ((IQueryable<int>)null).Except((IEnumerable<int>)null));
		Q_ExceptC = GetMethodOperator(() => ((IQueryable<int>)null).Except((IEnumerable<int>)null, (IEqualityComparer<int>)null));
		Q_First = GetMethodOperator(() => ((IQueryable<int>)null).First());
		Q_FirstP = GetMethodOperator(() => ((IQueryable<int>)null).First((Expression<Func<int, bool>>)null));
		Q_FirstOrDefault = GetMethodOperator(() => ((IQueryable<int>)null).FirstOrDefault());
		Q_FirstOrDefaultP = GetMethodOperator(() => ((IQueryable<int>)null).FirstOrDefault((Expression<Func<int, bool>>)null));
		Q_GroupBy = GetMethodOperator(() => ((IQueryable<int>)null).GroupBy((Expression<Func<int, int>>)null));
		Q_GroupByC = GetMethodOperator(() => ((IQueryable<int>)null).GroupBy((Expression<Func<int, int>>)null, (IEqualityComparer<int>)null));
		Q_GroupByE = GetMethodOperator(() => ((IQueryable<int>)null).GroupBy((Expression<Func<int, int>>)null, (Expression<Func<int, int>>)null));
		Q_GroupByEC = GetMethodOperator(() => ((IQueryable<int>)null).GroupBy((Expression<Func<int, int>>)null, (Expression<Func<int, int>>)null, (IEqualityComparer<int>)null));
		Q_GroupByR = GetMethodOperator(() => ((IQueryable<int>)null).GroupBy((Expression<Func<int, int>>)null, (Expression<Func<int, IEnumerable<int>, int>>)null));
		Q_GroupByRC = GetMethodOperator(() => ((IQueryable<int>)null).GroupBy((Expression<Func<int, int>>)null, (Expression<Func<int, IEnumerable<int>, int>>)null, (IEqualityComparer<int>)null));
		Q_GroupByER = GetMethodOperator(() => ((IQueryable<int>)null).GroupBy((Expression<Func<int, int>>)null, (Expression<Func<int, int>>)null, (Expression<Func<int, IEnumerable<int>, int>>)null));
		Q_GroupByERC = GetMethodOperator(() => ((IQueryable<int>)null).GroupBy((Expression<Func<int, int>>)null, (Expression<Func<int, int>>)null, (Expression<Func<int, IEnumerable<int>, int>>)null, (IEqualityComparer<int>)null));
		Q_GroupJoin = GetMethodOperator(() => ((IQueryable<int>)null).GroupJoin((IEnumerable<int>)null, (Expression<Func<int, int>>)null, (Expression<Func<int, int>>)null, (Expression<Func<int, IEnumerable<int>, int>>)null));
		Q_GroupJoinC = GetMethodOperator(() => ((IQueryable<int>)null).GroupJoin((IEnumerable<int>)null, (Expression<Func<int, int>>)null, (Expression<Func<int, int>>)null, (Expression<Func<int, IEnumerable<int>, int>>)null, (IEqualityComparer<int>)null));
		Q_Intersect = GetMethodOperator(() => ((IQueryable<int>)null).Intersect((IEnumerable<int>)null));
		Q_IntersectC = GetMethodOperator(() => ((IQueryable<int>)null).Intersect((IEnumerable<int>)null, (IEqualityComparer<int>)null));
		Q_Join = GetMethodOperator(() => ((IQueryable<int>)null).Join((IEnumerable<int>)null, (Expression<Func<int, int>>)null, (Expression<Func<int, int>>)null, (Expression<Func<int, int, int>>)null));
		Q_JoinC = GetMethodOperator(() => ((IQueryable<int>)null).Join((IEnumerable<int>)null, (Expression<Func<int, int>>)null, (Expression<Func<int, int>>)null, (Expression<Func<int, int, int>>)null, (IEqualityComparer<int>)null));
		Q_Last = GetMethodOperator(() => ((IQueryable<int>)null).Last());
		Q_LastP = GetMethodOperator(() => ((IQueryable<int>)null).Last((Expression<Func<int, bool>>)null));
		Q_LastOrDefault = GetMethodOperator(() => ((IQueryable<int>)null).LastOrDefault());
		Q_LastOrDefaultP = GetMethodOperator(() => ((IQueryable<int>)null).LastOrDefault((Expression<Func<int, bool>>)null));
		Q_LongCount = GetMethodOperator(() => ((IQueryable<int>)null).LongCount());
		Q_LongCountP = GetMethodOperator(() => ((IQueryable<int>)null).LongCount((Expression<Func<int, bool>>)null));
		Q_Max = GetMethodOperator(() => ((IQueryable<int>)null).Max());
		Q_MaxS = GetMethodOperator(() => ((IQueryable<int>)null).Max((Expression<Func<int, int>>)null));
		Q_Min = GetMethodOperator(() => ((IQueryable<int>)null).Min());
		Q_MinS = GetMethodOperator(() => ((IQueryable<int>)null).Min((Expression<Func<int, int>>)null));
		Q_OfType = GetMethodOperator(() => ((IQueryable)null).OfType<int>());
		Q_OrderBy = GetMethodOperator(() => ((IQueryable<int>)null).OrderBy((Expression<Func<int, int>>)null));
		Q_OrderByC = GetMethodOperator(() => ((IQueryable<int>)null).OrderBy((Expression<Func<int, int>>)null, (IComparer<int>)null));
		Q_OrderByDescending = GetMethodOperator(() => ((IQueryable<int>)null).OrderByDescending((Expression<Func<int, int>>)null));
		Q_OrderByDescendingC = GetMethodOperator(() => ((IQueryable<int>)null).OrderByDescending((Expression<Func<int, int>>)null, (IComparer<int>)null));
		Q_Reverse = GetMethodOperator(() => ((IQueryable<int>)null).Reverse());
		Q_Select = GetMethodOperator(() => ((IQueryable<int>)null).Select((Expression<Func<int, int>>)null));
		Q_SelectI = GetMethodOperator(() => ((IQueryable<int>)null).Select((Expression<Func<int, int, int>>)null));
		Q_SelectMany = GetMethodOperator(() => ((IQueryable<int>)null).SelectMany((Expression<Func<int, IEnumerable<int>>>)null));
		Q_SelectManyI = GetMethodOperator(() => ((IQueryable<int>)null).SelectMany((Expression<Func<int, int, IEnumerable<int>>>)null));
		Q_SelectManyC = GetMethodOperator(() => ((IQueryable<int>)null).SelectMany((Expression<Func<int, IEnumerable<int>>>)null, (Expression<Func<int, int, int>>)null));
		Q_SelectManyCI = GetMethodOperator(() => ((IQueryable<int>)null).SelectMany((Expression<Func<int, int, IEnumerable<int>>>)null, (Expression<Func<int, int, int>>)null));
		Q_SequenceEqual = GetMethodOperator(() => ((IQueryable<int>)null).SequenceEqual((IEnumerable<int>)null));
		Q_SequenceEqualC = GetMethodOperator(() => ((IQueryable<int>)null).SequenceEqual((IEnumerable<int>)null, (IEqualityComparer<int>)null));
		Q_Single = GetMethodOperator(() => ((IQueryable<int>)null).Single());
		Q_SingleP = GetMethodOperator(() => ((IQueryable<int>)null).Single((Expression<Func<int, bool>>)null));
		Q_SingleOrDefault = GetMethodOperator(() => ((IQueryable<int>)null).SingleOrDefault());
		Q_SingleOrDefaultP = GetMethodOperator(() => ((IQueryable<int>)null).SingleOrDefault((Expression<Func<int, bool>>)null));
		Q_Skip = GetMethodOperator(() => ((IQueryable<int>)null).Skip(0));
		Q_SkipWhile = GetMethodOperator(() => ((IQueryable<int>)null).SkipWhile((Expression<Func<int, bool>>)null));
		Q_SkipWhileI = GetMethodOperator(() => ((IQueryable<int>)null).SkipWhile((Expression<Func<int, int, bool>>)null));
		Q_SumNullableDecimal = GetMethodOperator(() => ((IQueryable<decimal?>)null).Sum());
		Q_SumNullableDouble = GetMethodOperator(() => ((IQueryable<double?>)null).Sum());
		Q_SumNullableFloat = GetMethodOperator(() => ((IQueryable<float?>)null).Sum());
		Q_SumNullableInt = GetMethodOperator(() => ((IQueryable<int?>)null).Sum());
		Q_SumNullableLong = GetMethodOperator(() => ((IQueryable<long?>)null).Sum());
		Q_SumNullableDecimalS = GetMethodOperator(() => ((IQueryable<int>)null).Sum((Expression<Func<int, decimal?>>)null));
		Q_SumNullableDoubleS = GetMethodOperator(() => ((IQueryable<int>)null).Sum((Expression<Func<int, double?>>)null));
		Q_SumNullableFloatS = GetMethodOperator(() => ((IQueryable<int>)null).Sum((Expression<Func<int, float?>>)null));
		Q_SumNullableIntS = GetMethodOperator(() => ((IQueryable<int>)null).Sum((Expression<Func<int, int?>>)null));
		Q_SumNullableLongS = GetMethodOperator(() => ((IQueryable<int>)null).Sum((Expression<Func<int, long?>>)null));
		Q_SumDecimal = GetMethodOperator(() => ((IQueryable<decimal>)null).Sum());
		Q_SumDouble = GetMethodOperator(() => ((IQueryable<double>)null).Sum());
		Q_SumFloat = GetMethodOperator(() => ((IQueryable<float>)null).Sum());
		Q_SumInt = GetMethodOperator(() => ((IQueryable<int>)null).Sum());
		Q_SumLong = GetMethodOperator(() => ((IQueryable<long>)null).Sum());
		Q_SumDecimalS = GetMethodOperator(() => ((IQueryable<int>)null).Sum((Expression<Func<int, decimal>>)null));
		Q_SumDoubleS = GetMethodOperator(() => ((IQueryable<int>)null).Sum((Expression<Func<int, double>>)null));
		Q_SumFloatS = GetMethodOperator(() => ((IQueryable<int>)null).Sum((Expression<Func<int, float>>)null));
		Q_SumIntS = GetMethodOperator(() => ((IQueryable<int>)null).Sum((Expression<Func<int, int>>)null));
		Q_SumLongS = GetMethodOperator(() => ((IQueryable<int>)null).Sum((Expression<Func<int, long>>)null));
		Q_Take = GetMethodOperator(() => ((IQueryable<int>)null).Take(0));
		Q_TakeWhile = GetMethodOperator(() => ((IQueryable<int>)null).TakeWhile((Expression<Func<int, bool>>)null));
		Q_TakeWhileI = GetMethodOperator(() => ((IQueryable<int>)null).TakeWhile((Expression<Func<int, int, bool>>)null));
		Q_ThenBy = GetMethodOperator(() => ((IOrderedQueryable<int>)null).ThenBy((Expression<Func<int, int>>)null));
		Q_ThenByC = GetMethodOperator(() => ((IOrderedQueryable<int>)null).ThenBy((Expression<Func<int, int>>)null, (IComparer<int>)null));
		Q_ThenByDescending = GetMethodOperator(() => ((IOrderedQueryable<int>)null).ThenByDescending((Expression<Func<int, int>>)null));
		Q_ThenByDescendingC = GetMethodOperator(() => ((IOrderedQueryable<int>)null).ThenByDescending((Expression<Func<int, int>>)null, (IComparer<int>)null));
		Q_Union = GetMethodOperator(() => ((IQueryable<int>)null).Union((IEnumerable<int>)null));
		Q_UnionC = GetMethodOperator(() => ((IQueryable<int>)null).Union((IEnumerable<int>)null, (IEqualityComparer<int>)null));
		Q_Where = GetMethodOperator(() => ((IQueryable<int>)null).Where((Expression<Func<int, bool>>)null));
		Q_WhereI = GetMethodOperator(() => ((IQueryable<int>)null).Where((Expression<Func<int, int, bool>>)null));
		E_Aggregate = GetMethodOperator(() => ((IEnumerable<int>)null).Aggregate((Func<int, int, int>)null));
		E_AggregateA = GetMethodOperator(() => ((IEnumerable<int>)null).Aggregate(0, (Func<int, int, int>)null));
		E_AggregateAR = GetMethodOperator(() => ((IEnumerable<int>)null).Aggregate(0, (Func<int, int, int>)null, (Func<int, int>)null));
		E_All = GetMethodOperator(() => ((IEnumerable<int>)null).All((Func<int, bool>)null));
		E_Any = GetMethodOperator(() => ((IEnumerable<int>)null).Any());
		E_AnyP = GetMethodOperator(() => ((IEnumerable<int>)null).Any((Func<int, bool>)null));
		E_AsEnumerable = GetMethodOperator(() => ((IEnumerable<int>)null).AsEnumerable());
		E_AverageNullableDecimal = GetMethodOperator(() => ((IEnumerable<decimal?>)null).Average());
		E_AverageNullableDouble = GetMethodOperator(() => ((IEnumerable<double?>)null).Average());
		E_AverageNullableFloat = GetMethodOperator(() => ((IEnumerable<float?>)null).Average());
		E_AverageNullableInt = GetMethodOperator(() => ((IEnumerable<int?>)null).Average());
		E_AverageNullableLong = GetMethodOperator(() => ((IEnumerable<long?>)null).Average());
		E_AverageNullableDecimalS = GetMethodOperator(() => ((IEnumerable<int>)null).Average((Func<int, decimal?>)null));
		E_AverageNullableDoubleS = GetMethodOperator(() => ((IEnumerable<int>)null).Average((Func<int, double?>)null));
		E_AverageNullableFloatS = GetMethodOperator(() => ((IEnumerable<int>)null).Average((Func<int, float?>)null));
		E_AverageNullableIntS = GetMethodOperator(() => ((IEnumerable<int>)null).Average((Func<int, int?>)null));
		E_AverageNullableLongS = GetMethodOperator(() => ((IEnumerable<int>)null).Average((Func<int, long?>)null));
		E_AverageDecimal = GetMethodOperator(() => ((IEnumerable<decimal>)null).Average());
		E_AverageDouble = GetMethodOperator(() => ((IEnumerable<double>)null).Average());
		E_AverageFloat = GetMethodOperator(() => ((IEnumerable<float>)null).Average());
		E_AverageInt = GetMethodOperator(() => ((IEnumerable<int>)null).Average());
		E_AverageLong = GetMethodOperator(() => ((IEnumerable<long>)null).Average());
		E_AverageDecimalS = GetMethodOperator(() => ((IEnumerable<int>)null).Average((Func<int, decimal>)null));
		E_AverageDoubleS = GetMethodOperator(() => ((IEnumerable<int>)null).Average((Func<int, double>)null));
		E_AverageFloatS = GetMethodOperator(() => ((IEnumerable<int>)null).Average((Func<int, float>)null));
		E_AverageIntS = GetMethodOperator(() => ((IEnumerable<int>)null).Average((Func<int, int>)null));
		E_AverageLongS = GetMethodOperator(() => ((IEnumerable<int>)null).Average((Func<int, long>)null));
		E_Cast = GetMethodOperator(() => ((IEnumerable)null).Cast<int>());
		E_Concat = GetMethodOperator(() => ((IEnumerable<int>)null).Concat((IEnumerable<int>)null));
		E_Contains = GetMethodOperator(() => ((IEnumerable<int>)null).Contains(0));
		E_ContainsC = GetMethodOperator(() => ((IEnumerable<int>)null).Contains(0, null));
		E_Count = GetMethodOperator(() => ((IEnumerable<int>)null).Count());
		E_CountP = GetMethodOperator(() => ((IEnumerable<int>)null).Count((Func<int, bool>)null));
		E_DefaultIfEmpty = GetMethodOperator(() => ((IEnumerable<int>)null).DefaultIfEmpty());
		E_DefaultIfEmptyD = GetMethodOperator(() => ((IEnumerable<int>)null).DefaultIfEmpty(0));
		E_Distinct = GetMethodOperator(() => ((IEnumerable<int>)null).Distinct());
		E_DistinctC = GetMethodOperator(() => ((IEnumerable<int>)null).Distinct((IEqualityComparer<int>)null));
		E_ElementAt = GetMethodOperator(() => ((IEnumerable<int>)null).ElementAt(0));
		E_ElementAtOrDefault = GetMethodOperator(() => ((IEnumerable<int>)null).ElementAtOrDefault(0));
		E_Empty = GetMethodOperator(() => Enumerable.Empty<int>());
		E_Except = GetMethodOperator(() => ((IEnumerable<int>)null).Except((IEnumerable<int>)null));
		E_ExceptC = GetMethodOperator(() => ((IEnumerable<int>)null).Except((IEnumerable<int>)null, (IEqualityComparer<int>)null));
		E_First = GetMethodOperator(() => ((IEnumerable<int>)null).First());
		E_FirstP = GetMethodOperator(() => ((IEnumerable<int>)null).First((Func<int, bool>)null));
		E_FirstOrDefault = GetMethodOperator(() => ((IEnumerable<int>)null).FirstOrDefault());
		E_FirstOrDefaultP = GetMethodOperator(() => ((IEnumerable<int>)null).FirstOrDefault((Func<int, bool>)null));
		E_GroupBy = GetMethodOperator(() => ((IEnumerable<int>)null).GroupBy((Func<int, int>)null));
		E_GroupByC = GetMethodOperator(() => ((IEnumerable<int>)null).GroupBy((Func<int, int>)null, (IEqualityComparer<int>)null));
		E_GroupByE = GetMethodOperator(() => ((IEnumerable<int>)null).GroupBy((Func<int, int>)null, (Func<int, int>)null));
		E_GroupByEC = GetMethodOperator(() => ((IEnumerable<int>)null).GroupBy((Func<int, int>)null, (Func<int, int>)null, (IEqualityComparer<int>)null));
		E_GroupByR = GetMethodOperator(() => ((IEnumerable<int>)null).GroupBy((Func<int, int>)null, (Func<int, IEnumerable<int>, int>)null));
		E_GroupByRC = GetMethodOperator(() => ((IEnumerable<int>)null).GroupBy((Func<int, int>)null, (Func<int, IEnumerable<int>, int>)null, (IEqualityComparer<int>)null));
		E_GroupByER = GetMethodOperator(() => ((IEnumerable<int>)null).GroupBy((Func<int, int>)null, (Func<int, int>)null, (Func<int, IEnumerable<int>, int>)null));
		E_GroupByERC = GetMethodOperator(() => ((IEnumerable<int>)null).GroupBy((Func<int, int>)null, (Func<int, int>)null, (Func<int, IEnumerable<int>, int>)null, (IEqualityComparer<int>)null));
		E_GroupJoin = GetMethodOperator(() => ((IEnumerable<int>)null).GroupJoin((IEnumerable<int>)null, (Func<int, int>)null, (Func<int, int>)null, (Func<int, IEnumerable<int>, int>)null));
		E_GroupJoinC = GetMethodOperator(() => ((IEnumerable<int>)null).GroupJoin((IEnumerable<int>)null, (Func<int, int>)null, (Func<int, int>)null, (Func<int, IEnumerable<int>, int>)null, (IEqualityComparer<int>)null));
		E_Intersect = GetMethodOperator(() => ((IEnumerable<int>)null).Intersect((IEnumerable<int>)null));
		E_IntersectC = GetMethodOperator(() => ((IEnumerable<int>)null).Intersect((IEnumerable<int>)null, (IEqualityComparer<int>)null));
		E_Join = GetMethodOperator(() => ((IEnumerable<int>)null).Join((IEnumerable<int>)null, (Func<int, int>)null, (Func<int, int>)null, (Func<int, int, int>)null));
		E_JoinC = GetMethodOperator(() => ((IEnumerable<int>)null).Join((IEnumerable<int>)null, (Func<int, int>)null, (Func<int, int>)null, (Func<int, int, int>)null, (IEqualityComparer<int>)null));
		E_Last = GetMethodOperator(() => ((IEnumerable<int>)null).Last());
		E_LastP = GetMethodOperator(() => ((IEnumerable<int>)null).Last((Func<int, bool>)null));
		E_LastOrDefault = GetMethodOperator(() => ((IEnumerable<int>)null).LastOrDefault());
		E_LastOrDefaultP = GetMethodOperator(() => ((IEnumerable<int>)null).LastOrDefault((Func<int, bool>)null));
		E_LongCount = GetMethodOperator(() => ((IEnumerable<int>)null).LongCount());
		E_LongCountP = GetMethodOperator(() => ((IEnumerable<int>)null).LongCount((Func<int, bool>)null));
		E_MaxNullableDecimal = GetMethodOperator(() => ((IEnumerable<decimal?>)null).Max());
		E_MaxNullableDouble = GetMethodOperator(() => ((IEnumerable<double?>)null).Max());
		E_MaxNullableFloat = GetMethodOperator(() => ((IEnumerable<float?>)null).Max());
		E_MaxNullableInt = GetMethodOperator(() => ((IEnumerable<int?>)null).Max());
		E_MaxNullableLong = GetMethodOperator(() => ((IEnumerable<long?>)null).Max());
		E_MaxDecimal = GetMethodOperator(() => ((IEnumerable<decimal>)null).Max());
		E_MaxDouble = GetMethodOperator(() => ((IEnumerable<double>)null).Max());
		E_MaxFloat = GetMethodOperator(() => ((IEnumerable<float>)null).Max());
		E_MaxInt = GetMethodOperator(() => ((IEnumerable<int>)null).Max());
		E_MaxLong = GetMethodOperator(() => ((IEnumerable<long>)null).Max());
		E_Max = GetMethodOperator(() => ((IEnumerable<int>)null).Max<int>());
		E_MaxNullableDecimalS = GetMethodOperator(() => ((IEnumerable<int>)null).Max((Func<int, decimal?>)null));
		E_MaxNullableDoubleS = GetMethodOperator(() => ((IEnumerable<int>)null).Max((Func<int, double?>)null));
		E_MaxNullableFloatS = GetMethodOperator(() => ((IEnumerable<int>)null).Max((Func<int, float?>)null));
		E_MaxNullableIntS = GetMethodOperator(() => ((IEnumerable<int>)null).Max((Func<int, int?>)null));
		E_MaxNullableLongS = GetMethodOperator(() => ((IEnumerable<int>)null).Max((Func<int, long?>)null));
		E_MaxDecimalS = GetMethodOperator(() => ((IEnumerable<int>)null).Max((Func<int, decimal>)null));
		E_MaxDoubleS = GetMethodOperator(() => ((IEnumerable<int>)null).Max((Func<int, double>)null));
		E_MaxFloatS = GetMethodOperator(() => ((IEnumerable<int>)null).Max((Func<int, float>)null));
		E_MaxIntS = GetMethodOperator(() => ((IEnumerable<int>)null).Max((Func<int, int>)null));
		E_MaxLongS = GetMethodOperator(() => ((IEnumerable<int>)null).Max((Func<int, long>)null));
		E_MaxS = GetMethodOperator(() => ((IEnumerable<int>)null).Max<int, int>((Func<int, int>)null));
		E_MinNullableDecimal = GetMethodOperator(() => ((IEnumerable<decimal?>)null).Min());
		E_MinNullableDouble = GetMethodOperator(() => ((IEnumerable<double?>)null).Min());
		E_MinNullableFloat = GetMethodOperator(() => ((IEnumerable<float?>)null).Min());
		E_MinNullableInt = GetMethodOperator(() => ((IEnumerable<int?>)null).Min());
		E_MinNullableLong = GetMethodOperator(() => ((IEnumerable<long?>)null).Min());
		E_MinDecimal = GetMethodOperator(() => ((IEnumerable<decimal>)null).Min());
		E_MinDouble = GetMethodOperator(() => ((IEnumerable<double>)null).Min());
		E_MinFloat = GetMethodOperator(() => ((IEnumerable<float>)null).Min());
		E_MinInt = GetMethodOperator(() => ((IEnumerable<int>)null).Min());
		E_MinLong = GetMethodOperator(() => ((IEnumerable<long>)null).Min());
		E_Min = GetMethodOperator(() => ((IEnumerable<int>)null).Min<int>());
		E_MinNullableDecimalS = GetMethodOperator(() => ((IEnumerable<int>)null).Min((Func<int, decimal?>)null));
		E_MinNullableDoubleS = GetMethodOperator(() => ((IEnumerable<int>)null).Min((Func<int, double?>)null));
		E_MinNullableFloatS = GetMethodOperator(() => ((IEnumerable<int>)null).Min((Func<int, float?>)null));
		E_MinNullableIntS = GetMethodOperator(() => ((IEnumerable<int>)null).Min((Func<int, int?>)null));
		E_MinNullableLongS = GetMethodOperator(() => ((IEnumerable<int>)null).Min((Func<int, long?>)null));
		E_MinDecimalS = GetMethodOperator(() => ((IEnumerable<int>)null).Min((Func<int, decimal>)null));
		E_MinDoubleS = GetMethodOperator(() => ((IEnumerable<int>)null).Min((Func<int, double>)null));
		E_MinFloatS = GetMethodOperator(() => ((IEnumerable<int>)null).Min((Func<int, float>)null));
		E_MinIntS = GetMethodOperator(() => ((IEnumerable<int>)null).Min((Func<int, int>)null));
		E_MinLongS = GetMethodOperator(() => ((IEnumerable<int>)null).Min((Func<int, long>)null));
		E_MinS = GetMethodOperator(() => ((IEnumerable<int>)null).Min<int, int>((Func<int, int>)null));
		E_OfType = GetMethodOperator(() => ((IEnumerable)null).OfType<int>());
		E_OrderBy = GetMethodOperator(() => ((IEnumerable<int>)null).OrderBy((Func<int, int>)null));
		E_OrderByC = GetMethodOperator(() => ((IEnumerable<int>)null).OrderBy((Func<int, int>)null, (IComparer<int>)null));
		E_OrderByDesc = GetMethodOperator(() => ((IEnumerable<int>)null).OrderByDescending((Func<int, int>)null));
		E_OrderByDescC = GetMethodOperator(() => ((IEnumerable<int>)null).OrderByDescending((Func<int, int>)null, (IComparer<int>)null));
		E_Range = GetMethodOperator(() => Enumerable.Range(0, 0));
		E_Repeat = GetMethodOperator(() => Enumerable.Repeat(0, 0));
		E_Reverse = GetMethodOperator(() => ((IEnumerable<int>)null).Reverse());
		E_Select = GetMethodOperator(() => ((IEnumerable<int>)null).Select((Func<int, int>)null));
		E_SelectI = GetMethodOperator(() => ((IEnumerable<int>)null).Select((Func<int, int, int>)null));
		E_SelectMany = GetMethodOperator(() => ((IEnumerable<int>)null).SelectMany((Func<int, IEnumerable<int>>)null));
		E_SelectManyI = GetMethodOperator(() => ((IEnumerable<int>)null).SelectMany((Func<int, int, IEnumerable<int>>)null));
		E_SelectManyC = GetMethodOperator(() => ((IEnumerable<int>)null).SelectMany((Func<int, IEnumerable<int>>)null, (Func<int, int, int>)null));
		E_SelectManyCI = GetMethodOperator(() => ((IEnumerable<int>)null).SelectMany((Func<int, int, IEnumerable<int>>)null, (Func<int, int, int>)null));
		E_SequenceEqual = GetMethodOperator(() => ((IEnumerable<int>)null).SequenceEqual((IEnumerable<int>)null));
		E_SequenceEqualC = GetMethodOperator(() => ((IEnumerable<int>)null).SequenceEqual((IEnumerable<int>)null, (IEqualityComparer<int>)null));
		E_Single = GetMethodOperator(() => ((IEnumerable<int>)null).Single());
		E_SingleP = GetMethodOperator(() => ((IEnumerable<int>)null).Single((Func<int, bool>)null));
		E_SingleOrDefault = GetMethodOperator(() => ((IEnumerable<int>)null).SingleOrDefault());
		E_SingleOrDefaultP = GetMethodOperator(() => ((IEnumerable<int>)null).SingleOrDefault((Func<int, bool>)null));
		E_Skip = GetMethodOperator(() => ((IEnumerable<int>)null).Skip(0));
		E_SkipWhile = GetMethodOperator(() => ((IEnumerable<int>)null).SkipWhile((Func<int, bool>)null));
		E_SkipWhileI = GetMethodOperator(() => ((IEnumerable<int>)null).SkipWhile((Func<int, int, bool>)null));
		E_SumNullableDecimal = GetMethodOperator(() => ((IEnumerable<decimal?>)null).Sum());
		E_SumNullableDouble = GetMethodOperator(() => ((IEnumerable<double?>)null).Sum());
		E_SumNullableFloat = GetMethodOperator(() => ((IEnumerable<float?>)null).Sum());
		E_SumNullableInt = GetMethodOperator(() => ((IEnumerable<int?>)null).Sum());
		E_SumNullableLong = GetMethodOperator(() => ((IEnumerable<long?>)null).Sum());
		E_SumNullableDecimalS = GetMethodOperator(() => ((IEnumerable<int>)null).Sum((Func<int, decimal?>)null));
		E_SumNullableDoubleS = GetMethodOperator(() => ((IEnumerable<int>)null).Sum((Func<int, double?>)null));
		E_SumNullableFloatS = GetMethodOperator(() => ((IEnumerable<int>)null).Sum((Func<int, float?>)null));
		E_SumNullableIntS = GetMethodOperator(() => ((IEnumerable<int>)null).Sum((Func<int, int?>)null));
		E_SumNullableLongS = GetMethodOperator(() => ((IEnumerable<int>)null).Sum((Func<int, long?>)null));
		E_SumDecimal = GetMethodOperator(() => ((IEnumerable<decimal>)null).Sum());
		E_SumDouble = GetMethodOperator(() => ((IEnumerable<double>)null).Sum());
		E_SumFloat = GetMethodOperator(() => ((IEnumerable<float>)null).Sum());
		E_SumInt = GetMethodOperator(() => ((IEnumerable<int>)null).Sum());
		E_SumLong = GetMethodOperator(() => ((IEnumerable<long>)null).Sum());
		E_SumDecimalS = GetMethodOperator(() => ((IEnumerable<int>)null).Sum((Func<int, decimal>)null));
		E_SumDoubleS = GetMethodOperator(() => ((IEnumerable<int>)null).Sum((Func<int, double>)null));
		E_SumFloatS = GetMethodOperator(() => ((IEnumerable<int>)null).Sum((Func<int, float>)null));
		E_SumIntS = GetMethodOperator(() => ((IEnumerable<int>)null).Sum((Func<int, int>)null));
		E_SumLongS = GetMethodOperator(() => ((IEnumerable<int>)null).Sum((Func<int, long>)null));
		E_Take = GetMethodOperator(() => ((IEnumerable<int>)null).Take(0));
		E_TakeWhile = GetMethodOperator(() => ((IEnumerable<int>)null).TakeWhile((Func<int, bool>)null));
		E_TakeWhileI = GetMethodOperator(() => ((IEnumerable<int>)null).TakeWhile((Func<int, int, bool>)null));
		E_ThenBy = GetMethodOperator(() => ((IOrderedEnumerable<int>)null).ThenBy((Func<int, int>)null));
		E_ThenByC = GetMethodOperator(() => ((IOrderedEnumerable<int>)null).ThenBy((Func<int, int>)null, (IComparer<int>)null));
		E_ThenByDesc = GetMethodOperator(() => ((IOrderedEnumerable<int>)null).ThenByDescending((Func<int, int>)null));
		E_ThenByDescC = GetMethodOperator(() => ((IOrderedEnumerable<int>)null).ThenByDescending((Func<int, int>)null, (IComparer<int>)null));
		E_Union = GetMethodOperator(() => ((IEnumerable<int>)null).Union((IEnumerable<int>)null));
		E_UnionC = GetMethodOperator(() => ((IEnumerable<int>)null).Union((IEnumerable<int>)null, (IEqualityComparer<int>)null));
		E_Where = GetMethodOperator(() => ((IEnumerable<int>)null).Where((Func<int, bool>)null));
		E_WhereI = GetMethodOperator(() => ((IEnumerable<int>)null).Where((Func<int, int, bool>)null));
		operatorFields = new Dictionary<MethodInfo, FieldInfo>();
		foreach (FieldInfo item in from f in typeof(OpUtil).GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
			where f.FieldType == typeof(MethodInfo)
			select f)
		{
			operatorFields.Add((MethodInfo)item.GetValue(null), item);
		}
	}

	public static MethodInfo GetOperator(MethodInfo x)
	{
		if (x.IsGenericMethod)
		{
			x = x.GetGenericMethodDefinition();
		}
		if (!operatorFields.ContainsKey(x))
		{
			x = null;
		}
		return x;
	}

	public static T GetOperatorAttribute<T>(MethodInfo mi) where T : Attribute
	{
		if (mi.IsGenericMethod)
		{
			mi = mi.GetGenericMethodDefinition();
		}
		if (!operatorFields.TryGetValue(mi, out var value))
		{
			return null;
		}
		T[] array = (T[])value.GetCustomAttributes(typeof(T), inherit: false);
		if (array == null || array.Length == 0)
		{
			return null;
		}
		return array[0];
	}

	public static bool IsOperator(MethodInfo x, MethodInfo op)
	{
		if (x.IsGenericMethod)
		{
			x = x.GetGenericMethodDefinition();
		}
		return x == op;
	}

	public static bool IsSelectExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, E_Select);
	}

	public static bool IsFirstExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, E_First);
	}

	public static bool IsFirstOrDefaultExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, E_FirstOrDefault);
	}

	public static bool IsElementAtExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, E_ElementAt);
	}

	public static bool IsElementAtOrDefaultExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, E_ElementAtOrDefault);
	}

	public static bool IsLastExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, E_Last);
	}

	public static bool IsLastOrDefaultExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, E_LastOrDefault);
	}

	public static bool IsStringContainsExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, S_StringContains);
	}

	public static bool IsStringStartsWithExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, S_StringStartsWith);
	}

	public static bool IsOrderByExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, E_OrderBy);
	}

	public static bool IsOrderByDescendingExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, E_OrderByDesc);
	}

	public static bool IsThenByExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, E_ThenBy);
	}

	public static bool IsThenByDescendingExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, E_ThenByDesc);
	}

	public static bool IsGetSPFieldValueExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, SPQ_GetSPFieldValue);
	}

	public static bool IsLateBoundGetValueExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, DataServiceUtil.LateBoundGetValue);
	}

	public static bool IsLateBoundGetSequenceValueExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, DataServiceUtil.LateBoundGetSequenceValue);
	}

	public static bool IsLateBoundTypeIsExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, DataServiceUtil.LateBoundTypeIs);
	}

	public static bool IsLateBoundConvertExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, DataServiceUtil.LateBoundConvert);
	}

	public static bool IsLateBoundMethodCallExpression(this MethodCallExpression mce)
	{
		if (!IsOperator(mce.Method, DataServiceUtil.LateBoundGetValue) && !IsOperator(mce.Method, DataServiceUtil.LateBoundGetSequenceValue) && !IsOperator(mce.Method, DataServiceUtil.LateBoundTypeIs))
		{
			return IsOperator(mce.Method, DataServiceUtil.LateBoundConvert);
		}
		return true;
	}

	public static bool IsDataServiceUtilGetValueExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, DataServiceUtil.DataServiceUtilGetValue);
	}

	public static bool IsSelectWithInfoExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, SPQ_SelectWithInfo);
	}

	public static bool IsSelectWithConnectionExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, SPQ_SelectWithConnection);
	}

	public static bool IsAsQueryableExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, Q_AsQueryable);
	}

	public static bool IsMaterializeEntityExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, SPI_MaterializeEntity);
	}

	public static bool IsMaterializeDataServiceEntityExpression(this MethodCallExpression mce)
	{
		return IsOperator(mce.Method, SPI_MaterializeDataServiceEntity);
	}
}
