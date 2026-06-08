using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;
using Microsoft.Ceres.SearchCore.GraphQueryModel;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

public class GraphQueryTreeSerializer
{
	private class TransformationVisitor : QueryTreeNodeVisitor
	{
		private long userId;

		private IDictionary<Guid?, long?> aadIdTable;

		private Stack<IQueryNode> parents = new Stack<IQueryNode>();

		public TransformationVisitor(IUnaryNode root, long userId, IDictionary<Guid?, long?> aadIdTable = null)
		{
			this.aadIdTable = aadIdTable ?? new Dictionary<Guid?, long?>();
			this.userId = userId;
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
			HandleNotSupportedNode((TreeNode)(object)node);
		}

		public override void Exit<T>(GraphNode<T> node)
		{
			HandleNotSupportedNode((TreeNode)(object)node);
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

		public override void Visit(ActorNode node)
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Expected O, but got Unknown
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Expected O, but got Unknown
			if (node == null)
			{
				return;
			}
			if (node.ActorId == long.MinValue)
			{
				if (userId == -1)
				{
					throw new InvalidMeQueryException("Received 'ME' query, but no user id found, cannot execute query.");
				}
				node.ActorId = userId;
			}
			else if (node.ActorId == -9223372036854775807L)
			{
				long? value = -1L;
				if (!aadIdTable.TryGetValue(node.ActorGuid, out value) || !value.HasValue)
				{
					string message = $"Query contains an actor described using a Guid, which could not be translated to actor id. ActorGuid:{node.ActorGuid}. Cannot execute query.";
					throw new ActorGuidTranslationException(message);
				}
				node.ActorId = value.Value;
			}
			ActorNode val = new ActorNode((IQueryNode)new QueryNode(), node.ActorId, node.Importance);
			AddToParent((IQueryNode)(object)val);
			parents.Push((IQueryNode)(object)val);
		}

		public override void Exit(ActorNode node)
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
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Expected O, but got Unknown
			if (node == null || node.Original == null || node.Altered == null)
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
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			if (node != null)
			{
				ScopeNode val = new ScopeNode((IQueryNode)null, node.Scope);
				AddToParent((IQueryNode)(object)val);
				parents.Push((IQueryNode)(object)val);
			}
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
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Expected O, but got Unknown
			if (node != null)
			{
				TermNode newNode = new TermNode(node.Token, node.Length, (double)node.Weight);
				AddToParent((IQueryNode)(object)newNode);
			}
		}

		public override void Visit(StringNode node)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Expected O, but got Unknown
			if (node != null && ((TreeNode)node).FirstChild == null)
			{
				TermNode newNode = new TermNode(node.Text, 1L, 1.0);
				AddToParent((IQueryNode)(object)newNode);
			}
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
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Expected O, but got Unknown
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Expected O, but got Unknown
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Expected O, but got Unknown
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Expected O, but got Unknown
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Expected O, but got Unknown
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Expected O, but got Unknown
			if (node == null)
			{
				return;
			}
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
				newNode = (IQueryNode)new DateTimeNode(val5.Value.ToString("o", CultureInfo.InvariantCulture));
			}
			else
			{
				if (!typeFromHandle.Equals(typeof(decimal)))
				{
					throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "The type {0} is not supported for Numeric nodes", new object[1] { typeFromHandle }));
				}
				NumericNode<decimal> val6 = node as NumericNode<decimal>;
				newNode = (IQueryNode)new DecimalNode(val6.Value.ToString(CultureInfo.InvariantCulture.NumberFormat));
			}
			AddToParent(newNode);
		}
	}

	public static IQuery ToCheetah(TreeNode query, Guid corrId, Guid tenantId, long userId, IDictionary<Guid?, long?> aadIdTable = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected O, but got Unknown
		if (query == null)
		{
			return null;
		}
		IUnaryNode val = (IUnaryNode)new UnaryNode((IQueryNode)null);
		TransformationVisitor transformationVisitor = new TransformationVisitor(val, userId, aadIdTable);
		query.Accept((IQueryTreeNodeVisitor)(object)transformationVisitor);
		return (IQuery)new Query(corrId, tenantId, val.Child, userId);
	}
}
