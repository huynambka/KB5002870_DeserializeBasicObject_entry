using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal static class Utils
{
	private sealed class StableComparer<T> : IComparer<KeyValuePair<int, T>>
	{
		private readonly Comparison<T> innerComparer;

		public StableComparer(Comparison<T> innerComparer)
		{
			this.innerComparer = innerComparer;
		}

		public int Compare(KeyValuePair<int, T> x, KeyValuePair<int, T> y)
		{
			int num = innerComparer(x.Value, y.Value);
			if (num == 0)
			{
				num = x.Key - y.Key;
			}
			return num;
		}
	}

	internal static bool TryDispose(object o)
	{
		if (o is IDisposable disposable)
		{
			disposable.Dispose();
			return true;
		}
		return false;
	}

	internal static Task FlushAsync(this Stream stream)
	{
		return Task.Factory.StartNew(stream.Flush);
	}

	[SuppressMessage("Microsoft.MSInternal", "CA908:AvoidTypesThatRequireJitCompilationInPrecompiledAssemblies", Justification = "Array.Sort is causing this, but it is needed in order to sort the KeyValuePairs using our own comparer.")]
	internal static KeyValuePair<int, T>[] StableSort<T>(this T[] array, Comparison<T> comparison)
	{
		ExceptionUtils.CheckArgumentNotNull(array, "array");
		ExceptionUtils.CheckArgumentNotNull(comparison, "comparison");
		KeyValuePair<int, T>[] array2 = new KeyValuePair<int, T>[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			ref KeyValuePair<int, T> reference = ref array2[i];
			reference = new KeyValuePair<int, T>(i, array[i]);
		}
		Array.Sort(array2, new StableComparer<T>(comparison));
		return array2;
	}
}
