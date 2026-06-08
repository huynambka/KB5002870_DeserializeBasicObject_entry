using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.PerformancePoint.Scorecards.Extensions;

namespace Microsoft.PerformancePoint.Scorecards.GridViewTransforms;

public static class GridViewTransforms
{
	private class GridViewTransformRecord
	{
		private ConstructorInfo constructorInfo;

		private string transformId;

		private GridViewTransformType transformType;

		public ConstructorInfo ConstructorInfo => constructorInfo;

		public string TransformId => transformId;

		public GridViewTransformType TransformType => transformType;

		public GridViewTransformRecord(string transformId, GridViewTransformType transformType, ConstructorInfo constructorInfo)
		{
			this.transformId = transformId;
			this.transformType = transformType;
			this.constructorInfo = constructorInfo;
		}
	}

	private static Dictionary<string, GridViewTransformRecord> transformDictionary = new Dictionary<string, GridViewTransformRecord>();

	private static List<GridViewTransformRecord> transformList = new List<GridViewTransformRecord>();

	public static void RegisterTransform(Type transformClassType)
	{
		ConstructorInfo constructor = transformClassType.GetConstructor(Type.EmptyTypes);
		IGridViewTransform gridViewTransform = (IGridViewTransform)constructor.Invoke(null);
		GridViewTransformRecord gridViewTransformRecord = new GridViewTransformRecord(gridViewTransform.GetId(), gridViewTransform.GetTransformType(), constructor);
		transformDictionary[gridViewTransformRecord.TransformId] = gridViewTransformRecord;
		transformList.Add(gridViewTransformRecord);
	}

	public static List<string> GetTransformIds()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < transformList.Count; i++)
		{
			list.Add(transformList[i].TransformId);
		}
		return list;
	}

	public static List<string> GetTransformIds(GridViewTransformType type)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < transformList.Count; i++)
		{
			if (transformList[i].TransformType == type)
			{
				if (transformList[i].TransformId == "ExpandNamedSets" && list.Contains("MemberTransforms"))
				{
					list.Insert(list.IndexOf("MemberTransforms"), transformList[i].TransformId);
				}
				else
				{
					list.Add(transformList[i].TransformId);
				}
			}
		}
		return list;
	}

	public static void ExecuteTransforms(List<GridViewTransformReference> transformReferences, GridViewData viewData, IGlobalCache cache)
	{
		foreach (GridViewTransformReference transformReference in transformReferences)
		{
			ExecuteTransform(transformReference.Id, transformReference.Parameters, viewData, cache);
		}
	}

	public static void ExecuteTransform(string transformId, PropertyBag parameters, GridViewData viewData, IGlobalCache cache)
	{
		if (transformDictionary.TryGetValue(transformId, out var value))
		{
			IGridViewTransform gridViewTransform = (IGridViewTransform)value.ConstructorInfo.Invoke(null);
			gridViewTransform.Execute(viewData, parameters, cache);
		}
	}
}
