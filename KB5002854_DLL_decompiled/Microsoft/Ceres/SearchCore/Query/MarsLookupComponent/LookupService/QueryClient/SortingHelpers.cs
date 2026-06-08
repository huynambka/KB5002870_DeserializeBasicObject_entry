using System;
using System.Collections.Generic;
using Microsoft.Ceres.SearchCore.FastServerMessages;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService.QueryClient;

internal static class SortingHelpers
{
	private enum SortType
	{
		None,
		AscDocId,
		DescDocId,
		AscRank,
		DescRank,
		Blob
	}

	private struct SortingCombination
	{
		private readonly SortType mostSignificant;

		private readonly SortType leastSignificant;

		public SortType MostSignificant => mostSignificant;

		public SortType LeastSignificant => leastSignificant;

		public SortingCombination(SortType mostSignificant, SortType leastSignificant)
		{
			this.mostSignificant = mostSignificant;
			this.leastSignificant = leastSignificant;
		}

		public override bool Equals(object obj)
		{
			if (object.ReferenceEquals(null, obj))
			{
				return false;
			}
			if (obj.GetType() != typeof(SortingCombination))
			{
				return false;
			}
			return Equals((SortingCombination)obj);
		}

		public bool Equals(SortingCombination other)
		{
			if (object.Equals(other.mostSignificant, mostSignificant))
			{
				return object.Equals(other.leastSignificant, leastSignificant);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (mostSignificant.GetHashCode() * 397) ^ leastSignificant.GetHashCode();
		}
	}

	private abstract class ComparerBase : IComparer<IResult>
	{
		private readonly int modifier;

		protected ComparerBase(bool reverse)
		{
			modifier = ((!reverse) ? 1 : (-1));
		}

		protected abstract int ResultCompare(IResult x, IResult y);

		public int Compare(IResult x, IResult y)
		{
			if (x == null)
			{
				if (y != null)
				{
					return 1;
				}
				return 0;
			}
			if (y == null)
			{
				return -1;
			}
			return ResultCompare(x, y) * modifier;
		}
	}

	private sealed class DocIdComparer : ComparerBase
	{
		public DocIdComparer(bool reverse)
			: base(reverse)
		{
		}

		protected override int ResultCompare(IResult x, IResult y)
		{
			return Math.Sign(y.MarsDocumentId - x.MarsDocumentId);
		}
	}

	private sealed class RankComparer : ComparerBase
	{
		public RankComparer(bool reverse)
			: base(reverse)
		{
		}

		protected override int ResultCompare(IResult x, IResult y)
		{
			return Math.Sign(y.Rank - x.Rank);
		}
	}

	private sealed class RankDocIdComparer : ComparerBase
	{
		private readonly int rankModifier;

		private readonly int docIdModifier;

		public RankDocIdComparer(bool rankReverse, bool docIdReverse)
			: base(reverse: false)
		{
			rankModifier = ((!rankReverse) ? 1 : (-1));
			docIdModifier = ((!docIdReverse) ? 1 : (-1));
		}

		protected override int ResultCompare(IResult x, IResult y)
		{
			int num = Math.Sign(y.Rank - x.Rank) * rankModifier;
			if (num == 0)
			{
				num = Math.Sign(y.MarsDocumentId - x.MarsDocumentId) * docIdModifier;
			}
			return num;
		}
	}

	private sealed class BlobComparer : ComparerBase
	{
		public BlobComparer()
			: base(reverse: false)
		{
		}

		protected override int ResultCompare(IResult x, IResult y)
		{
			return CompareArraysLexiographically(x.SortData, y.SortData);
		}

		private static int CompareArraysLexiographically(byte[] x, byte[] y)
		{
			if (x == null)
			{
				throw new ArgumentNullException("x", "Received from FastServer a SortData byte array which was null");
			}
			if (y == null)
			{
				throw new ArgumentNullException("y", "Received from FastServer a SortData byte array which was null");
			}
			int num = Math.Min(x.Length, y.Length);
			for (int i = 0; i < num; i++)
			{
				if (x[i] < y[i])
				{
					return -1;
				}
				if (x[i] > y[i])
				{
					return 1;
				}
			}
			return Math.Sign(x.Length - y.Length);
		}
	}

	internal const string DefaultSortSpec = "-[rank] +[docid]";

	private static readonly SortingCombination fallbackSortCombination = new SortingCombination(SortType.Blob, SortType.None);

	private static readonly SortingCombination defaultSortCombination = new SortingCombination(SortType.DescRank, SortType.AscDocId);

	private static readonly IDictionary<SortingCombination, IComparer<IResult>> comparers = new Dictionary<SortingCombination, IComparer<IResult>>
	{
		{
			new SortingCombination(SortType.DescDocId, SortType.None),
			new DocIdComparer(reverse: false)
		},
		{
			new SortingCombination(SortType.AscDocId, SortType.None),
			new DocIdComparer(reverse: true)
		},
		{
			new SortingCombination(SortType.DescRank, SortType.None),
			new RankComparer(reverse: false)
		},
		{
			new SortingCombination(SortType.AscRank, SortType.None),
			new RankComparer(reverse: true)
		},
		{
			defaultSortCombination,
			new RankDocIdComparer(rankReverse: false, docIdReverse: true)
		},
		{
			new SortingCombination(SortType.DescRank, SortType.DescDocId),
			new RankDocIdComparer(rankReverse: false, docIdReverse: false)
		},
		{
			new SortingCombination(SortType.AscRank, SortType.AscDocId),
			new RankDocIdComparer(rankReverse: true, docIdReverse: true)
		},
		{
			new SortingCombination(SortType.AscRank, SortType.DescDocId),
			new RankDocIdComparer(rankReverse: true, docIdReverse: false)
		},
		{
			new SortingCombination(SortType.AscDocId, SortType.AscRank),
			new DocIdComparer(reverse: true)
		},
		{
			new SortingCombination(SortType.AscDocId, SortType.DescRank),
			new DocIdComparer(reverse: true)
		},
		{
			new SortingCombination(SortType.DescDocId, SortType.AscRank),
			new DocIdComparer(reverse: false)
		},
		{
			new SortingCombination(SortType.DescDocId, SortType.DescRank),
			new DocIdComparer(reverse: false)
		},
		{
			fallbackSortCombination,
			new BlobComparer()
		}
	};

	private static readonly IDictionary<string, SortingCombination> sortSpecs = new Dictionary<string, SortingCombination>
	{
		{
			"-[rank]+[docid]".ToLowerInvariant(),
			new SortingCombination(SortType.DescRank, SortType.AscDocId)
		},
		{
			"+[docid]".ToLowerInvariant(),
			new SortingCombination(SortType.AscDocId, SortType.None)
		},
		{
			"-[docid]".ToLowerInvariant(),
			new SortingCombination(SortType.DescDocId, SortType.None)
		},
		{
			"-[rank]".ToLowerInvariant(),
			new SortingCombination(SortType.DescRank, SortType.AscDocId)
		}
	};

	internal static IComparer<IResult> SelectComparer(string sortSpecification)
	{
		if (sortSpecs.TryGetValue(sortSpecification.Replace(" ", string.Empty).ToLowerInvariant(), out var value))
		{
			return comparers[value];
		}
		return comparers[fallbackSortCombination];
	}
}
