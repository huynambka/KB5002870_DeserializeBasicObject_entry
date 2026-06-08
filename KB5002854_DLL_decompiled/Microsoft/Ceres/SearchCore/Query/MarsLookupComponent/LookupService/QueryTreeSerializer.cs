using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.FastServerMessages;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

public class QueryTreeSerializer
{
	private class TransformationVisitor : QueryTreeNodeVisitor
	{
		private Stack<IQueryNode> parents = new Stack<IQueryNode>();

		public TransformationVisitor(IUnaryNode root)
		{
			parents.Push((IQueryNode)(object)root);
		}

		private void HandleNotSupportedNode(TreeNode node)
		{
			throw new UnSupportedQueryException("The Mars Lookup Service cannot handle query treenodes of type " + ((object)node).GetType());
		}

		private void AddToParent(IQueryNode newNode)
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			IQueryNode val = parents.Peek();
			IUnaryNode val2 = (IUnaryNode)(object)((val is IUnaryNode) ? val : null);
			if (val2 != null)
			{
				val2.Child = newNode;
			}
			else
			{
				((IOperatorNode)val).Children.Add(newNode);
			}
		}

		public override void Visit(GeneralTreeNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(GeneralGroupNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(GeneralOrderedGroupNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit(GeneralUnaryNode node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Visit<T>(GraphNode<T> node)
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Expected O, but got Unknown
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Expected O, but got Unknown
			Type typeFromHandle = typeof(T);
			IQueryNode newNode;
			if (typeFromHandle.Equals(typeof(int)))
			{
				GraphNode<int> val = node as GraphNode<int>;
				newNode = (IQueryNode)new GraphNode((long)val.Value, val.Weight);
			}
			else
			{
				if (!typeFromHandle.Equals(typeof(long)))
				{
					throw new ArgumentException($"The type {typeFromHandle} is not supported for Graph nodes");
				}
				GraphNode<long> val2 = node as GraphNode<long>;
				newNode = (IQueryNode)new GraphNode(val2.Value, val2.Weight);
			}
			AddToParent(newNode);
		}

		public override void Visit(AndNode node)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			AndNode val = new AndNode();
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(AndNode node)
		{
			parents.Pop();
		}

		public override void Visit(OrNode node)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			OrNode val = new OrNode();
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(OrNode node)
		{
			parents.Pop();
		}

		public override void Visit(RankNode node)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			RankNode val = new RankNode(false);
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(RankNode node)
		{
			parents.Pop();
		}

		public override void Visit(XRankNode node)
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Expected O, but got Unknown
			XrankNode val = new XrankNode(node.Cb, node.Rb, node.Pb, node.Avgb, node.Stdb, node.Nb, node.N);
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(XRankNode node)
		{
			parents.Pop();
		}

		public override void Visit(WordsNode node)
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected O, but got Unknown
			WordsNode val = new WordsNode(1f);
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(WordsNode node)
		{
			parents.Pop();
		}

		public override void Visit(AndNotNode node)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected O, but got Unknown
			AndNotNode val = new AndNotNode();
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(AndNotNode node)
		{
			parents.Pop();
		}

		public override void Visit(AlterationNode node)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Expected O, but got Unknown
			if (node.Original == null || node.Altered == null)
			{
				throw new ArgumentException("Malformed AlterationNode received. Original node or altered node missing");
			}
			AndNode item = new AndNode();
			parents.Push((IQueryNode)(object)item);
		}

		public override void Exit(AlterationNode node)
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			AndNode val = (AndNode)parents.Pop();
			IQueryNode newNode = ((OperatorNode)val).Children[1];
			AddToParent(newNode);
		}

		public override void Visit(ScopeNode node)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			ScopeNode val = new ScopeNode((IQueryNode)null, node.Scope);
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(ScopeNode node)
		{
			parents.Pop();
		}

		public override void Visit(FilterNode node)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			FilterNode val = new FilterNode((IQueryNode)null);
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(FilterNode node)
		{
			parents.Pop();
		}

		public override void Visit(NotNode node)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			NotNode val = new NotNode((IQueryNode)null);
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(NotNode node)
		{
			parents.Pop();
		}

		public override void Visit(TokenNode node)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			TermNode newNode = new TermNode(node.Token, node.Length, (double)node.Weight);
			AddToParent((IQueryNode)(object)newNode);
		}

		public override void Visit(WildcardNode node)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Expected O, but got Unknown
			WildcardNode newNode = new WildcardNode(node.Token);
			AddToParent((IQueryNode)(object)newNode);
		}

		public override void Visit(BoundaryNode node)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected I4, but got Unknown
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected O, but got Unknown
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Expected O, but got Unknown
			BoundaryOperatorMode boundaryMode = node.BoundaryMode;
			IQueryNode val = (IQueryNode)((int)boundaryMode switch
			{
				0 => (object)new StartsWithNode((IQueryNode)null), 
				1 => (object)new EndsWithNode((IQueryNode)null), 
				2 => (object)new EqualToNode((IQueryNode)null), 
				_ => throw new ArgumentOutOfRangeException(), 
			});
			AddToParent(val);
			parents.Push(val);
		}

		public override void Exit(BoundaryNode node)
		{
			parents.Pop();
		}

		public override void Visit(CountNode node)
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Expected O, but got Unknown
			CountNode val = new CountNode((long)(node.Min ?? 1), (long)(node.Max ?? int.MaxValue));
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(CountNode node)
		{
			parents.Pop();
		}

		public override void Visit(StringNode node)
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Expected O, but got Unknown
			if (((TreeNode)node).FirstChild == null)
			{
				TermNode newNode = new TermNode(node.Text, 1L, 1.0);
				AddToParent((IQueryNode)(object)newNode);
			}
		}

		public override void Visit(NearNode node)
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Expected O, but got Unknown
			NearNode val = new NearNode(node.ExtraTermsAllowed, 1.0);
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(NearNode node)
		{
			parents.Pop();
		}

		public override void Visit(OnearNode node)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Expected O, but got Unknown
			OnearNode val = new OnearNode(node.ExtraTermsAllowed, (double)node.Weight);
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(OnearNode node)
		{
			parents.Pop();
		}

		public override void Visit<T>(RangeNode<T> node)
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Expected O, but got Unknown
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Expected O, but got Unknown
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Expected O, but got Unknown
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Expected O, but got Unknown
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Expected O, but got Unknown
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Expected O, but got Unknown
			Type typeFromHandle = typeof(T);
			IQueryNode newNode;
			if (typeFromHandle.Equals(typeof(int)))
			{
				RangeNode<int> source = node as RangeNode<int>;
				IntegerRangeNode val = new IntegerRangeNode(0L, 0L);
				newNode = (IQueryNode)(object)val;
				ConfigureIntegerRangeNode<int>(source, val);
			}
			else if (typeFromHandle.Equals(typeof(long)))
			{
				RangeNode<long> source2 = node as RangeNode<long>;
				IntegerRangeNode val2 = new IntegerRangeNode(0L, 0L);
				newNode = (IQueryNode)(object)val2;
				ConfigureIntegerRangeNode<long>(source2, val2);
			}
			else if (typeFromHandle.Equals(typeof(float)))
			{
				RangeNode<float> source3 = node as RangeNode<float>;
				DoubleRangeNode val3 = new DoubleRangeNode(0.0, 0.0);
				newNode = (IQueryNode)(object)val3;
				ConfigureDoubleRangeNode<float>(source3, val3);
			}
			else if (typeFromHandle.Equals(typeof(double)))
			{
				RangeNode<double> source4 = node as RangeNode<double>;
				DoubleRangeNode val4 = new DoubleRangeNode(0.0, 0.0);
				newNode = (IQueryNode)(object)val4;
				ConfigureDoubleRangeNode<double>(source4, val4);
			}
			else if (typeFromHandle.Equals(typeof(DateTime)))
			{
				RangeNode<DateTime> source5 = node as RangeNode<DateTime>;
				DateTimeRangeNode val5 = new DateTimeRangeNode(string.Empty, string.Empty);
				newNode = (IQueryNode)(object)val5;
				ConfigureDateTimeRangeNode(source5, val5);
			}
			else
			{
				if (!typeFromHandle.Equals(typeof(decimal)))
				{
					throw new ArgumentException(string.Concat("The type ", typeFromHandle, " is not supported for Range nodes"));
				}
				RangeNode<decimal> source6 = node as RangeNode<decimal>;
				DecimalRangeNode val6 = new DecimalRangeNode(string.Empty, string.Empty);
				newNode = (IQueryNode)(object)val6;
				ConfigureDecimalRangeNode(source6, val6);
			}
			AddToParent(newNode);
		}

		private static void ConfigureIntegerRangeNode<T>(RangeNode<T> source, IntegerRangeNode target)
		{
			target.From = Convert.ToInt64(source.Start, CultureInfo.InvariantCulture);
			bool? startInclusive = source.StartInclusive;
			if (startInclusive.HasValue && startInclusive != true && target.From < long.MaxValue)
			{
				target.From += 1;
			}
			target.To = Convert.ToInt64(source.End, CultureInfo.InvariantCulture);
			bool? endInclusive = source.EndInclusive;
			if (endInclusive.HasValue && endInclusive != true && target.To > long.MinValue)
			{
				target.To -= 1;
			}
		}

		private static void ConfigureDoubleRangeNode<T>(RangeNode<T> source, DoubleRangeNode target)
		{
			target.From = Convert.ToDouble(source.Start, CultureInfo.InvariantCulture);
			bool? startInclusive = source.StartInclusive;
			if (startInclusive.HasValue && startInclusive != true && target.From < double.MaxValue)
			{
				target.From += double.Epsilon;
			}
			target.To = Convert.ToDouble(source.End, CultureInfo.InvariantCulture);
			bool? endInclusive = source.EndInclusive;
			if (endInclusive.HasValue && endInclusive != true && target.To > double.MinValue)
			{
				target.To -= double.Epsilon;
			}
		}

		private static void ConfigureDateTimeRangeNode(RangeNode<DateTime> source, DateTimeRangeNode target)
		{
			DateTime dateTime = source.Start;
			bool? startInclusive = source.StartInclusive;
			if (startInclusive.HasValue && startInclusive != true && dateTime < DateTime.MaxValue)
			{
				dateTime = dateTime.AddTicks(1L);
			}
			DateTime dateTime2 = source.End;
			bool? endInclusive = source.EndInclusive;
			if (endInclusive.HasValue && endInclusive != true && dateTime2 > DateTime.MinValue)
			{
				dateTime2 = dateTime2.AddTicks(-1L);
			}
			target.From = dateTime.ToString("o", CultureInfo.InvariantCulture);
			target.To = dateTime2.ToString("o", CultureInfo.InvariantCulture);
		}

		private static void ConfigureDecimalRangeNode(RangeNode<decimal> source, DecimalRangeNode target)
		{
			decimal start = source.Start;
			decimal end = source.End;
			target.From = ((start == decimal.MinValue) ? "min" : start.ToString(CultureInfo.InvariantCulture.NumberFormat));
			target.To = ((end == decimal.MaxValue) ? "max" : end.ToString(CultureInfo.InvariantCulture.NumberFormat));
			bool? startInclusive = source.StartInclusive;
			if (startInclusive.HasValue && startInclusive != true && start < decimal.MaxValue)
			{
				target.From = "<" + target.From;
			}
			bool? endInclusive = source.EndInclusive;
			if (endInclusive.HasValue && endInclusive != true && end > decimal.MinValue)
			{
				target.To = ">" + target.To;
			}
		}

		public override void Visit<T>(NumericNode<T> node)
		{
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Expected O, but got Unknown
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Expected O, but got Unknown
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Expected O, but got Unknown
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Expected O, but got Unknown
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Expected O, but got Unknown
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Expected O, but got Unknown
			Type typeFromHandle = typeof(T);
			IQueryNode newNode;
			if (typeFromHandle.Equals(typeof(int)))
			{
				NumericNode<int> val = node as NumericNode<int>;
				newNode = (IQueryNode)new IntegerNode((long)val.Value);
			}
			else if (typeFromHandle.Equals(typeof(long)))
			{
				NumericNode<long> val2 = node as NumericNode<long>;
				newNode = (IQueryNode)new IntegerNode(val2.Value);
			}
			else if (typeFromHandle.Equals(typeof(float)))
			{
				NumericNode<float> val3 = node as NumericNode<float>;
				newNode = (IQueryNode)new DoubleNode(Convert.ToDouble(val3.Value));
			}
			else if (typeFromHandle.Equals(typeof(double)))
			{
				NumericNode<double> val4 = node as NumericNode<double>;
				newNode = (IQueryNode)new DoubleNode(val4.Value);
			}
			else if (typeFromHandle.Equals(typeof(DateTime)))
			{
				NumericNode<DateTime> val5 = node as NumericNode<DateTime>;
				newNode = (IQueryNode)new DateTimeNode(val5.Value.ToString("o"));
			}
			else
			{
				if (!typeFromHandle.Equals(typeof(decimal)))
				{
					throw new ArgumentException($"The type {typeFromHandle} is not supported for Numeric nodes");
				}
				NumericNode<decimal> val6 = node as NumericNode<decimal>;
				newNode = (IQueryNode)new DecimalNode(val6.Value.ToString(CultureInfo.InvariantCulture.NumberFormat));
			}
			AddToParent(newNode);
		}
	}

	private static readonly IList<IModelTermFrequencies> emptyTermFrequency = new List<IModelTermFrequencies>();

	public static IQuery ToCheetah(TreeNode query, IList<byte[]> statisticBlobs, Guid corrId, Guid tenantId)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		IUnaryNode val = (IUnaryNode)new UnaryNode((IQueryNode)null);
		TransformationVisitor transformationVisitor = new TransformationVisitor(val);
		query.Accept((IQueryTreeNodeVisitor)(object)transformationVisitor);
		IList<IModelTermFrequencies> list = emptyTermFrequency;
		if (statisticBlobs != null && statisticBlobs.Count > 0)
		{
			list = new List<IModelTermFrequencies>(((IEnumerable<byte[]>)statisticBlobs).Select((Func<byte[], IModelTermFrequencies>)Packer.UnpackModelTermFrequencies));
		}
		return (IQuery)new Query(corrId, list, val.Child, false, tenantId, (IQueryContext)new QueryContext(), "", 0);
	}
}
