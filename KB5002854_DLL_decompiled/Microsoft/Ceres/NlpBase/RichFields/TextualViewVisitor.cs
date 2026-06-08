using System;
using System.Collections.Generic;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.NlpBase.RichFields;

internal sealed class TextualViewVisitor : QueryTreeNodeVisitor, IDisposable
{
	private static readonly Guid OverlappingTokenKillswitch = new Guid("468721F7-5992-43C2-809B-77DC292F5C80");

	private readonly TextualField textualField;

	private readonly IAnnotationStoreReadWriter writer;

	private int position;

	private long openPosition = long.MaxValue;

	private bool first = true;

	private readonly Stack<bool> andParent = new Stack<bool>();

	private int stringNodeCounter;

	private long scanPosition;

	private long segmentOffset;

	private bool visitChildren = true;

	private readonly TreeNode treeNode;

	private int filterCount;

	private IList<IUpdatableAnnotation> wordsAnnotations;

	public long Position => position;

	public override bool VisitChildren => visitChildren;

	public TextualViewVisitor(TextualField textualField, TreeNode treeNode)
	{
		andParent.Push(item: false);
		this.textualField = textualField;
		this.treeNode = treeNode;
		writer = textualField.AnnotationStore.OpenReadWriter("TextualViewVisitor");
	}

	public override void Visit(GeneralTreeNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(GeneralTreeNode node)
	{
		andParent.Pop();
	}

	public override void Visit(GeneralGroupNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(GeneralGroupNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(GeneralOrderedGroupNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(GeneralOrderedGroupNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(GeneralUnaryNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(GeneralUnaryNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(AndNode node)
	{
		VisitSpanningNode();
	}

	private void VisitSpanningNode()
	{
		if (!andParent.Peek())
		{
			openPosition = long.MaxValue;
		}
		andParent.Push(item: true);
	}

	public override void Exit(AndNode node)
	{
		ExitSpanningNode((TreeNode)(object)node);
	}

	private void ExitSpanningNode(TreeNode node)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		SetStartEnd(node);
		if (!andParent.Peek() && position > openPosition && position > segmentOffset)
		{
			writer.Add("querysegment", Range.Create(openPosition, (long)position));
			segmentOffset = position;
		}
	}

	public override void Visit(OrNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(OrNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(WordsNode node)
	{
		if (stringNodeCounter == 0)
		{
			CheckNewQuerySegment();
		}
		else
		{
			andParent.Push(item: true);
		}
		long num = scanPosition;
		IList<IUpdatableAnnotation> list = wordsAnnotations;
		wordsAnnotations = new List<IUpdatableAnnotation>();
		IList<IUpdatableAnnotation> list2 = new List<IUpdatableAnnotation>();
		((TreeNode)node).Start = 2147483647L;
		for (TreeNode val = ((TreeNode)node).FirstChild; val != null; val = val.NextSibling)
		{
			wordsAnnotations.Clear();
			scanPosition = num;
			val.DoAccept((IQueryTreeNodeVisitor)(object)this);
			if (val.FirstChild != null)
			{
				val.FirstChild.Accept((IQueryTreeNodeVisitor)(object)this);
			}
			val.DoExit((IQueryTreeNodeVisitor)(object)this);
			if (val.Start < ((TreeNode)node).Start && val.Start >= 0)
			{
				((TreeNode)node).Start = val.Start;
				((TreeNode)node).End = val.End;
				IList<IUpdatableAnnotation> list3 = list2;
				list2 = wordsAnnotations;
				wordsAnnotations = list3;
			}
		}
		foreach (IUpdatableAnnotation item in list2)
		{
			writer.Add(item);
		}
		wordsAnnotations = list;
		scanPosition = ((TreeNode)node).End;
		visitChildren = false;
	}

	public override void Exit(WordsNode node)
	{
		if (!andParent.Pop())
		{
			openPosition = long.MaxValue;
		}
		((TreeNode)node).Absolute = true;
		visitChildren = true;
	}

	public override void Visit(RankNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(RankNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(XRankNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(XRankNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(ActorNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(ActorNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(AndNotNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(AndNotNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(AlterationNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(AlterationNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(ScopeNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(ScopeNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(FilterNode node)
	{
		CheckNewQuerySegment();
		filterCount++;
	}

	public override void Exit(FilterNode node)
	{
		filterCount--;
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(NotNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(NotNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	private void SetStartEnd(TreeNode node)
	{
		if (!andParent.Pop())
		{
			openPosition = long.MaxValue;
		}
		TreeNode val = node.FirstChild;
		if (val == null)
		{
			return;
		}
		long start = val.Start;
		long end = val.End;
		while (val != null)
		{
			if (val.Start == -1 || val.End == -1)
			{
				return;
			}
			end = val.End;
			val = val.NextSibling;
		}
		node.Start = start;
		node.End = end;
		node.Absolute = true;
	}

	private void CheckNewQuerySegment()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (andParent.Peek() && position > openPosition && position > segmentOffset)
		{
			if (openPosition != segmentOffset || stringNodeCounter == 0)
			{
				writer.Add("querysegment", Range.Create(openPosition, (long)position));
			}
			segmentOffset = position;
		}
		openPosition = long.MaxValue;
		andParent.Push(item: false);
	}

	public override void Visit(TokenNode node)
	{
		if (node.Linguistics)
		{
			VisitAnnotatingNode((TreeNode)(object)node, node.Token, "token");
		}
	}

	public override void Visit(WildcardNode node)
	{
		VisitAnnotatingNode((TreeNode)(object)node, node.Token, "wildcard");
	}

	private void VisitAnnotatingNode(TreeNode node, string token, string annotation)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (stringNodeCounter == 0)
		{
			if (filterCount > 0)
			{
				return;
			}
			int num = AppendText(token);
			if (position < openPosition)
			{
				openPosition = position;
			}
			writer.Add(annotation, Range.Create((long)position, (long)(position + num)));
			node.Start = position;
			position += num;
			node.End = position;
			node.Absolute = true;
		}
		else if (node.Start != node.End)
		{
			if (!node.Absolute)
			{
				node.Start += segmentOffset;
				node.End += segmentOffset;
				node.Absolute = true;
			}
			if (node.Start < openPosition || node.End > position)
			{
				AddByScan(token, annotation, node);
			}
			else
			{
				writer.Add(annotation, Range.Create(node.Start, node.End), (IEnumerable<KeyValuePair<string, string>>)new Dictionary<string, string> { { "normalizedForm", token } });
			}
		}
		else
		{
			AddByScan(token, annotation, node);
		}
		if (!andParent.Peek() && node.End > segmentOffset)
		{
			writer.Add("querysegment", Range.Create(node.Start, node.End));
			segmentOffset = node.End;
		}
	}

	private void AddByScan(string token, string annotation, TreeNode node)
	{
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		if (scanPosition > textualField.ToString().Length)
		{
			ULS.SendTraceTag(594891861u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)20, "The start scanposition {0} of {1} has exceeded original query keywords length", new object[2]
			{
				(int)scanPosition,
				token
			});
			return;
		}
		int num = textualField.ToString().IndexOf(token, (int)scanPosition);
		if (num == -1)
		{
			if (wordsAnnotations == null)
			{
				node.Start = scanPosition;
				node.End = scanPosition;
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50))
				{
					ULS.SendTraceTag(5009497u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_QueryProcessing, (ULSTraceLevel)50, string.Concat("Illegal tree format: <name>", treeNode, "</name>"));
				}
			}
			else if (!KillSwitch.IsActivated(OverlappingTokenKillswitch, "11/1/2017", "OverlappingTokenKillswitch"))
			{
				int num2 = textualField.ToString().LastIndexOf(token);
				if (num2 != -1)
				{
					wordsAnnotations.Add(AnnotationFactory.Create(annotation, Range.Create((long)num2, (long)(num2 + token.Length))));
					node.Start = num2;
					node.End = num2 + token.Length;
					node.Absolute = true;
				}
			}
		}
		else
		{
			if (wordsAnnotations != null)
			{
				wordsAnnotations.Add(AnnotationFactory.Create(annotation, Range.Create((long)num, (long)(num + token.Length))));
			}
			else
			{
				writer.Add(annotation, Range.Create((long)num, (long)(num + token.Length)));
			}
			scanPosition = num + token.Length;
			node.Start = num;
			node.End = scanPosition;
			node.Absolute = true;
		}
	}

	public override void Visit(BoundaryNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Visit(CountNode node)
	{
	}

	public override void Visit(StringNode node)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Invalid comparison between Unknown and I4
		if (!node.Linguistics)
		{
			CheckNewQuerySegment();
			visitChildren = false;
			return;
		}
		if (stringNodeCounter == 0)
		{
			int num = AppendText(node.Text);
			if (!andParent.Peek() || (int)node.Mode == 0)
			{
				if ((int)node.Mode == 0 && openPosition < position)
				{
					writer.Add("querysegment", Range.Create(openPosition, scanPosition));
				}
				IUpdatableAnnotation val = writer.Add("querysegment", Range.Create((long)position, (long)(position + num)));
				if ((int)node.Mode == 0)
				{
					((IUpdatableAnnotationAttributes)val).SetAttribute("isPhrase", "true");
				}
			}
			if (position < openPosition)
			{
				openPosition = position;
			}
			segmentOffset = position;
			((TreeNode)node).Start = position;
			position += num;
			((TreeNode)node).End = position;
			((TreeNode)node).Absolute = true;
			andParent.Push(((int)node.Mode == 0 || (int)node.Mode == 1) ? true : false);
		}
		else
		{
			if (((UnaryNode)node).Node != null)
			{
				throw new ArgumentException("Cannot have multiple nested string nodes with children: " + treeNode);
			}
			VisitAnnotatingNode((TreeNode)(object)node, node.Text, "token");
		}
		stringNodeCounter++;
	}

	public override void Exit(StringNode node)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!node.Linguistics)
		{
			if (!andParent.Pop())
			{
				openPosition = long.MaxValue;
			}
			visitChildren = true;
			return;
		}
		stringNodeCounter--;
		if (stringNodeCounter == 0)
		{
			scanPosition = position;
			andParent.Pop();
			if ((int)node.Mode == 0)
			{
				openPosition = long.MaxValue;
			}
		}
	}

	private int AppendText(string text)
	{
		if (!first)
		{
			textualField.Append(" ");
			position++;
		}
		first = false;
		textualField.Append(text);
		return text.Length;
	}

	public override void Visit(NearNode node)
	{
		CheckNewQuerySegment();
	}

	public override void Exit(NearNode node)
	{
		SetStartEnd((TreeNode)(object)node);
	}

	public override void Visit(OnearNode node)
	{
		if (node.ExtraTermsAllowed == 0)
		{
			VisitSpanningNode();
		}
		else
		{
			CheckNewQuerySegment();
		}
	}

	public override void Exit(OnearNode node)
	{
		if (node.ExtraTermsAllowed == 0)
		{
			ExitSpanningNode((TreeNode)(object)node);
		}
		else
		{
			SetStartEnd((TreeNode)(object)node);
		}
	}

	public override void Visit<T>(RangeNode<T> node)
	{
	}

	public override void Visit<T>(NumericNode<T> node)
	{
	}

	public void Dispose()
	{
		Dispose(userRequested: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool userRequested)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (position >= 1)
		{
			CheckNewQuerySegment();
			writer.Checkpoint(Range.Create((long)position, (long)position));
		}
		((IDisposable)writer).Dispose();
	}
}
