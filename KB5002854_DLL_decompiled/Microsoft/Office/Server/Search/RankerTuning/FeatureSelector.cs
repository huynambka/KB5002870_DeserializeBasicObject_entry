using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

internal abstract class FeatureSelector : CoffinLiteSplitManager
{
	protected bool mHigherIsBetter;

	internal bool HigherIsBetter => mHigherIsBetter;

	internal FeatureSelector(ISearchServiceApplication searchApp, SearchObjectOwner searchObjOwner, bool runningAsProxy, Guid ModelID, bool restrictToLinear, int QuerySetId)
		: base(searchApp, searchObjOwner, runningAsProxy, ModelID, restrictToLinear, QuerySetId, int.MaxValue, 0)
	{
	}

	internal abstract Dictionary<int, double> Calculate();

	internal virtual Dictionary<int, double> GetBestNFeatures(int N)
	{
		Dictionary<int, double> dictionary = Calculate();
		int[] array = dictionary.Keys.ToArray();
		double[] array2 = dictionary.Values.ToArray();
		int num = ((!mHigherIsBetter) ? 1 : (-1));
		int num2 = array2.Length;
		for (int i = 0; i < num2; i++)
		{
			array2[i] *= num;
		}
		Array.Sort(array2, array);
		Dictionary<int, double> dictionary2 = new Dictionary<int, double>();
		int num3 = Math.Min(N, num2);
		for (int j = 0; j < num3; j++)
		{
			dictionary2.Add(array[j], (double)num * array2[j]);
		}
		return dictionary2;
	}
}
