using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.Evaluation.DataModel.Types;
using Microsoft.Ceres.NlpBase.AnnotationStore;
using Microsoft.Ceres.NlpBase.AnnotationStore.Annotations;
using Microsoft.Ceres.NlpBase.RichTypes;
using Microsoft.Ceres.NlpBase.RichTypes.QueryTree;

namespace Microsoft.Ceres.NlpBase.RichFields;

public sealed class TreeNodeField : UpdateableField, IUpdateableTreeNodeField, ITreeNodeField, IUpdateableField, IField, ISizeEstimable
{
	public const string QuerySegmentAnnotation = "querysegment";

	public const string TokenAnnotation = "token";

	public const string NormalizedFormAttribute = "normalizedForm";

	public const string WildcardAnnotation = "wildcard";

	public const string IsPhraseAttribute = "isPhrase";

	public const string ConstantTrue = "true";

	public const string ReplaceNew = "new";

	public const string ReplaceOld = "old";

	public const string WeightAttribute = "weight";

	public const string MatchExactAttribute = "matchExact";

	private static string componentName = typeof(TreeNodeField).FullName;

	private TreeNode treeNode;

	private IUpdateableTextualField textualView;

	private long highwaterMark = -1L;

	private static readonly string[] tokenSeparator = new string[1] { " " };

	public override object Value
	{
		get
		{
			return treeNode;
		}
		set
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			if (value == null)
			{
				treeNode = null;
				textualView = null;
				highwaterMark = -1L;
				return;
			}
			TreeNode val = (TreeNode)((value is TreeNode) ? value : null);
			if (val != null)
			{
				treeNode = val;
				textualView = null;
				highwaterMark = -1L;
				return;
			}
			throw new SchemaException("Invalid value for TreeNodeField: " + value.GetType().FullName);
		}
	}

	public override long SizeEstimate => 0L;

	public TreeNode TreeNode => treeNode;

	TreeNode IUpdateableTreeNodeField.TreeNode
	{
		get
		{
			return treeNode;
		}
		set
		{
			treeNode = value;
			textualView = null;
			highwaterMark = -1L;
		}
	}

	public ITextualField TextualView => (ITextualField)(object)(textualView ?? (textualView = CreateTextualView()));

	public override bool IsNull()
	{
		return treeNode == null;
	}

	public override int CompareField(IField fieldToCompare)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (fieldToCompare == null)
		{
			if (treeNode != null)
			{
				return 1;
			}
			return 0;
		}
		if (fieldToCompare is TreeNodeField treeNodeField)
		{
			return TreeNodeType.CompareFields((ITreeNodeField)(object)this, (ITreeNodeField)(object)treeNodeField);
		}
		throw new SchemaException("Cannot compare TreeNodeField to field of type " + ((object)fieldToCompare).GetType().FullName);
	}

	public override IUpdateableField Duplicate()
	{
		TreeNodeField treeNodeField = new TreeNodeField();
		treeNodeField.treeNode = treeNode;
		treeNodeField.textualView = textualView;
		treeNodeField.highwaterMark = highwaterMark;
		return (IUpdateableField)(object)treeNodeField;
	}

	public override void UpdateForOutput(IField other)
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		if (Fields.IsNull(other))
		{
			treeNode = null;
			textualView = null;
			highwaterMark = -1L;
			return;
		}
		if (other is TreeNodeField treeNodeField)
		{
			treeNode = ((treeNodeField.treeNode == null) ? null : treeNodeField.treeNode.DeepCopy());
			if (textualView != null)
			{
				((IUpdateableField)textualView).UpdateForOutput((IField)(object)treeNodeField.textualView);
				highwaterMark = treeNodeField.highwaterMark;
			}
			else if (treeNodeField.textualView == null)
			{
				textualView = null;
				highwaterMark = -1L;
			}
			else
			{
				textualView = (IUpdateableTextualField)((IField)treeNodeField.textualView).Duplicate();
				highwaterMark = treeNodeField.highwaterMark;
			}
			return;
		}
		throw new SchemaException("Cannot update tree node field with a field of type " + ((object)other).GetType().FullName);
	}

	public override void UpdateFrom(IField other)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (Fields.IsNull(other))
		{
			treeNode = null;
			textualView = null;
			highwaterMark = -1L;
			return;
		}
		if (other is TreeNodeField treeNodeField)
		{
			treeNode = treeNodeField.treeNode;
			textualView = treeNodeField.textualView;
			highwaterMark = treeNodeField.highwaterMark;
			return;
		}
		throw new SchemaException("Cannot update tree node field with a field of type " + ((object)other).GetType().FullName);
	}

	public override bool Equals(object obj)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		if (object.ReferenceEquals(this, obj))
		{
			return true;
		}
		if (obj == null || ((object)this).GetType() != obj.GetType())
		{
			return false;
		}
		return ((UpdateableField)this).CompareField((IField)obj) == 0;
	}

	public override int GetHashCode()
	{
		if (treeNode == null)
		{
			return 0;
		}
		return ((object)treeNode).ToString().GetHashCode();
	}

	public override string ToString()
	{
		if (((UpdateableField)this).Value != null)
		{
			return ((UpdateableField)this).Value.ToString();
		}
		return "<null Value>";
	}

	private IUpdateableTextualField CreateTextualView()
	{
		if (treeNode != null)
		{
			TextualField textualField = new TextualField();
			try
			{
				using (TextualViewVisitor textualViewVisitor = new TextualViewVisitor(textualField, treeNode))
				{
					treeNode.Accept((IQueryTreeNodeVisitor)(object)textualViewVisitor);
					highwaterMark = textualViewVisitor.Position;
				}
				textualField.Seal();
				return (IUpdateableTextualField)(object)textualField;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(2241554u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)15, string.Format(CultureInfo.InvariantCulture, "{0} : Caught exception while generating textual view of tree <name>{1}</name>, exception: {2}, StackTrace: {3}", componentName, treeNode, ex.GetType(), ex.StackTrace));
				throw;
			}
		}
		return null;
	}

	public void UpdateTreeNode(UpdateMode mode, string annotationName, params string[] annotationAttributes)
	{
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected I4, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)200))
		{
			ULS.SendTraceTag(2241555u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)200, componentName + " : UpdateTreeNode called for: <name>{0}</name>", new object[1] { ((UpdateableField)this).Value });
		}
		if (textualView == null)
		{
			return;
		}
		IAnnotationStoreReader val = ((IAnnotatableField)textualView).AnnotationStore.OpenReader();
		try
		{
			foreach (IAnnotation item in AnnotationStoreReaderConvenience.Query(val, (Func<IAnnotation, bool>)((IAnnotation annotation) => annotation.Name == annotationName), false))
			{
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2241556u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)200, componentName + " : annotation: <name>{0}</name>, updateMode={1}", new object[2] { item, mode });
				}
				switch ((int)mode)
				{
				case 0:
					Expand(item, annotationAttributes);
					break;
				case 3:
					Replace(item, annotationAttributes);
					break;
				case 2:
					ReplaceAndRecreate(item, annotationAttributes);
					break;
				case 1:
				{
					Range range = item.Range;
					long start = ((Range)(ref range)).Start;
					Range range2 = item.Range;
					Remove(start, ((Range)(ref range2)).End);
					break;
				}
				case 4:
					ScopedExpand(item, annotationAttributes);
					break;
				}
				if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)200))
				{
					ULS.SendTraceTag(2241557u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_CommonProcessing, (ULSTraceLevel)200, componentName + " : Tree node after update: <name>{0}</name>", new object[1] { ((UpdateableField)this).Value });
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public static TreeNode CommonAncestor(TreeNode root, long start, long end, out TreeNode treePredecessor, out StringNode stringNodeAncestor, out ScopeNode scopeNodeAncestor)
	{
		if (start > end)
		{
			throw new ArgumentException("start must be <= end");
		}
		treePredecessor = null;
		stringNodeAncestor = (StringNode)(object)((root is StringNode) ? root : null);
		scopeNodeAncestor = (ScopeNode)(object)((root is ScopeNode) ? root : null);
		if (root == null)
		{
			return null;
		}
		if (stringNodeAncestor != null && !stringNodeAncestor.Linguistics)
		{
			return null;
		}
		if (root.Start == -1 || root.End == -1)
		{
			for (TreeNode val = root.FirstChild; val != null; val = val.NextSibling)
			{
				TreeNode val2 = CommonAncestor(val, start, end, out treePredecessor, out stringNodeAncestor, out scopeNodeAncestor);
				if (val2 != null)
				{
					return val2;
				}
			}
		}
		if (root.Start == start && root.End == end)
		{
			if (root.FirstChild != null && root.FirstChild.NextSibling == null)
			{
				StringNode stringNodeAncestor2;
				ScopeNode scopeNodeAncestor2;
				TreeNode result = CommonAncestor(root.FirstChild, start, end, out treePredecessor, out stringNodeAncestor2, out scopeNodeAncestor2);
				if (stringNodeAncestor2 != null)
				{
					stringNodeAncestor = stringNodeAncestor2;
				}
				if (scopeNodeAncestor2 != null)
				{
					scopeNodeAncestor = scopeNodeAncestor2;
				}
				if (treePredecessor == null)
				{
					treePredecessor = root;
				}
				return result;
			}
			return root;
		}
		if (start <= root.End && end <= root.End && end >= root.Start && start >= root.Start)
		{
			TreeNode val3 = root;
			for (TreeNode val4 = root.FirstChild; val4 != null; val4 = val4.NextSibling)
			{
				StringNode stringNodeAncestor3;
				ScopeNode scopeNodeAncestor3;
				TreeNode val5 = CommonAncestor(val4, start, end, out treePredecessor, out stringNodeAncestor3, out scopeNodeAncestor3);
				if (val5 != null)
				{
					if (treePredecessor == null)
					{
						treePredecessor = val3;
					}
					if (stringNodeAncestor3 != null)
					{
						stringNodeAncestor = stringNodeAncestor3;
					}
					if (scopeNodeAncestor3 != null)
					{
						scopeNodeAncestor = scopeNodeAncestor3;
					}
					return val5;
				}
				val3 = val4;
			}
			return root;
		}
		return null;
	}

	private static TreeNode FindParent(TreeNode root, TreeNode node)
	{
		if (node == null)
		{
			throw new ArgumentNullException("node");
		}
		if (root == null)
		{
			return null;
		}
		for (TreeNode val = root.FirstChild; val != null; val = val.NextSibling)
		{
			if (val == node)
			{
				return root;
			}
			TreeNode val2 = FindParent(val, node);
			if (val2 != null)
			{
				return val2;
			}
		}
		return null;
	}

	internal void Expand(IAnnotation annotation, params string[] annotationAttributes)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Range range = annotation.Range;
		long start = ((Range)(ref range)).Start;
		Range range2 = annotation.Range;
		long end = ((Range)(ref range2)).End;
		TreeNode treePredecessor;
		StringNode stringNodeAncestor;
		ScopeNode scopeNodeAncestor;
		TreeNode commonAncestor = CommonAncestor(treeNode, start, end, out treePredecessor, out stringNodeAncestor, out scopeNodeAncestor);
		InternalExpand(annotation, start, end, commonAncestor, annotationAttributes, treePredecessor);
	}

	private void InternalExpand(IAnnotation annotation, long start, long end, TreeNode commonAncestor, string[] annotationAttributes, TreeNode predecessor)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		float weight = ExtractWeight(annotation);
		if (commonAncestor == null)
		{
			return;
		}
		FindAffectedChildren(commonAncestor, start, end, out var first, out var last);
		WordsNode val = (WordsNode)(object)((commonAncestor is WordsNode) ? commonAncestor : null);
		OnearNode val2 = (OnearNode)(object)((commonAncestor is OnearNode) ? commonAncestor : null);
		if (val != null)
		{
			PopulateFromAnnotation(annotation, weight, val, annotationAttributes);
		}
		else if (val2 != null)
		{
			if (predecessor == null)
			{
				SingleTermExpansion(annotation, weight, commonAncestor, predecessor, annotationAttributes);
				return;
			}
			TreeNode val3 = FindParent(treeNode, (TreeNode)(object)val2);
			WordsNode val4 = (WordsNode)(object)((val3 is WordsNode) ? val3 : null);
			if (val4 != null)
			{
				PopulateFromAnnotation(annotation, weight, val4, annotationAttributes);
				return;
			}
			WordsNode val5 = new WordsNode();
			((TreeNode)val5).Start = commonAncestor.Start;
			((TreeNode)val5).End = commonAncestor.End;
			WordsNode newWords = val5;
			PopulateFromAnnotation(annotation, weight, newWords, annotationAttributes);
			InsertBetween(val3, (TreeNode)(object)val2, newWords);
		}
		else if (first == last)
		{
			SingleTermExpansion(annotation, weight, commonAncestor, predecessor, annotationAttributes);
		}
		else
		{
			MultiTermExpansion(annotation, weight, commonAncestor, first, last, annotationAttributes);
		}
	}

	private static float ExtractWeight(IAnnotation annotation)
	{
		float result = Convert.ToSingle(((IAnnotationAttributes)annotation).GetNumericalAttribute("weight"));
		if (result == -1f)
		{
			string attribute = ((IAnnotationAttributes)annotation).GetAttribute("weight");
			if (!float.TryParse(attribute, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
			{
				result = 1f;
			}
		}
		return result;
	}

	private static bool ExtractMatchExact(IAnnotation annotation)
	{
		bool result = false;
		string attribute = ((IAnnotationAttributes)annotation).GetAttribute("matchExact");
		if (!string.IsNullOrEmpty(attribute))
		{
			bool.TryParse(attribute, out result);
		}
		return result;
	}

	private void InternalScopedExpand(IAnnotation annotation, long start, long end, TreeNode commonAncestor, string[] annotationAttributes, TreeNode predecessor, ScopeNode scopeNodePredecessor, bool matchExact)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		if (scopeNodePredecessor != null)
		{
			return;
		}
		float weight = ExtractWeight(annotation);
		OrNode val = (OrNode)(object)((commonAncestor is OrNode) ? commonAncestor : null);
		if (val == null)
		{
			OrNode val2 = new OrNode();
			((TreeNode)val2).Start = start;
			((TreeNode)val2).End = end;
			val = val2;
			if (commonAncestor == predecessor.FirstChild)
			{
				((TreeNode)val).FirstChild = predecessor.FirstChild;
				((TreeNode)val).NextSibling = predecessor.FirstChild.NextSibling;
				predecessor.FirstChild.NextSibling = null;
				predecessor.FirstChild = (TreeNode)(object)val;
			}
			else
			{
				((TreeNode)val).FirstChild = predecessor.NextSibling;
				((TreeNode)val).NextSibling = predecessor.NextSibling.NextSibling;
				predecessor.NextSibling.NextSibling = null;
				predecessor.NextSibling = (TreeNode)(object)val;
			}
		}
		KeyValuePair<string, string> keyValuePair = annotation.Attributes.First((KeyValuePair<string, string> x) => !x.Key.Equals("weight", StringComparison.InvariantCulture) && !x.Key.Equals("matchExact", StringComparison.OrdinalIgnoreCase));
		string value = keyValuePair.Value;
		string[] array = value.Split(tokenSeparator, StringSplitOptions.RemoveEmptyEntries);
		TreeNode val4;
		TreeNode node;
		if (array.Length > 1)
		{
			AndNode val3 = new AndNode();
			string[] array2 = array;
			foreach (string tokenString in array2)
			{
				((GroupNode)val3).AddNode(GetWeightedToken(annotation, tokenString, weight));
			}
			val4 = (TreeNode)(object)val3;
			if (matchExact)
			{
				OnearNode val5 = new OnearNode();
				IEnumerator enumerator = array.GetEnumerator();
				enumerator.MoveNext();
				((OrderedGroupNode)val5).PrimaryNode = GetWeightedToken(annotation, (string)enumerator.Current, weight);
				while (enumerator.MoveNext())
				{
					((OrderedGroupNode)val5).AddSecondaryNode(GetWeightedToken(annotation, (string)enumerator.Current, weight));
				}
				val5.Weight = weight;
				node = (TreeNode)(object)val5;
			}
			else
			{
				node = val4.DeepCopy();
			}
		}
		else
		{
			val4 = GetWeightedToken(annotation, value, weight);
			node = val4.DeepCopy();
		}
		if (matchExact)
		{
			BoundaryNode val6 = new BoundaryNode();
			val6.BoundaryMode = (BoundaryOperatorMode)2;
			((UnaryNode)val6).Node = node;
			BoundaryNode val7 = val6;
			node = (TreeNode)(object)val7;
		}
		ScopeNode val8 = new ScopeNode(keyValuePair.Key);
		((UnaryNode)val8).Node = node;
		ScopeNode val9 = val8;
		AndNode val10 = new AndNode();
		((GroupNode)val10).AddNode(val4);
		((GroupNode)val10).AddNode((TreeNode)(object)val9);
		((GroupNode)val).AddNode((TreeNode)(object)val10);
	}

	private static TreeNode GetWeightedToken(IAnnotation annotation, string tokenString, float weight)
	{
		TokenNode tokenNode = GetTokenNode(annotation, tokenString);
		tokenNode.Weight = weight;
		return (TreeNode)(object)tokenNode;
	}

	private void ScopedExpand(IAnnotation annotation, params string[] annotationAttributes)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		Range range = annotation.Range;
		long start = ((Range)(ref range)).Start;
		Range range2 = annotation.Range;
		long end = ((Range)(ref range2)).End;
		TreeNode treePredecessor;
		StringNode stringNodeAncestor;
		ScopeNode scopeNodeAncestor;
		TreeNode commonAncestor = CommonAncestor(treeNode, start, end, out treePredecessor, out stringNodeAncestor, out scopeNodeAncestor);
		bool flag = ExtractMatchExact(annotation);
		if (!flag && scopeNodeAncestor != null && scopeNodeAncestor.Scope.Equals(annotation.Name, StringComparison.InvariantCulture))
		{
			InternalExpand(annotation, start, end, commonAncestor, annotationAttributes, treePredecessor);
		}
		else
		{
			InternalScopedExpand(annotation, start, end, commonAncestor, annotationAttributes, treePredecessor, scopeNodeAncestor, flag);
		}
	}

	private static void InsertBetween(TreeNode parent, TreeNode child, WordsNode newWords)
	{
		if (parent.FirstChild == child)
		{
			parent.FirstChild = (TreeNode)(object)newWords;
			((TreeNode)newWords).NextSibling = child.NextSibling;
			child.NextSibling = null;
			SetPrimaryWordsTokenAndShift(newWords, child);
			return;
		}
		TreeNode val = parent.FirstChild;
		for (TreeNode nextSibling = parent.FirstChild.NextSibling; nextSibling != null; nextSibling = nextSibling.NextSibling)
		{
			if (nextSibling == child)
			{
				val.NextSibling = (TreeNode)(object)newWords;
				((TreeNode)newWords).NextSibling = child.NextSibling;
				child.NextSibling = null;
				SetPrimaryWordsTokenAndShift(newWords, child);
				break;
			}
			val = nextSibling;
		}
	}

	private void SingleTermExpansion(IAnnotation annotation, float weight, TreeNode commonAncestor, TreeNode predecessor, params string[] annotationAttributes)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		WordsNode val = new WordsNode();
		((TreeNode)val).Start = commonAncestor.Start;
		((TreeNode)val).End = commonAncestor.End;
		WordsNode val2 = val;
		PopulateFromAnnotation(annotation, weight, val2, annotationAttributes);
		if (predecessor != null)
		{
			if (((object)commonAncestor).Equals((object)predecessor.NextSibling))
			{
				TreeNode nextSibling = predecessor.NextSibling;
				predecessor.NextSibling = (TreeNode)(object)val2;
				((TreeNode)val2).NextSibling = nextSibling.NextSibling;
			}
			else
			{
				TreeNode firstChild = predecessor.FirstChild;
				predecessor.FirstChild = (TreeNode)(object)val2;
				((TreeNode)val2).NextSibling = firstChild.NextSibling;
			}
		}
		else
		{
			treeNode = (TreeNode)(object)val2;
		}
		SetPrimaryWordsTokenAndShift(val2, commonAncestor);
	}

	private static void MultiTermExpansion(IAnnotation annotation, float weight, TreeNode commonAncestor, TreeNode first, TreeNode last, params string[] annotationAttributes)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		TreeNode val = commonAncestor.FirstChild;
		TreeNode val4;
		if (val == first)
		{
			val = val.NextSibling;
			object obj = ((first is WordsNode) ? first : null);
			if (obj == null)
			{
				WordsNode val2 = new WordsNode();
				((TreeNode)val2).Start = first.Start;
				((TreeNode)val2).End = first.End;
				((OrderedGroupNode)val2).PrimaryNode = first;
				obj = val2;
			}
			WordsNode val3 = (WordsNode)obj;
			PopulateFromAnnotation(annotation, weight, val3, annotationAttributes);
			commonAncestor.FirstChild = (TreeNode)(object)val3;
			((TreeNode)val3).NextSibling = val;
			val4 = (TreeNode)(object)val3;
		}
		else
		{
			val4 = val;
			while (val != first)
			{
				val4 = val;
				val = val.NextSibling;
			}
		}
		while (true)
		{
			bool flag = val == last;
			TreeNode nextSibling = val.NextSibling;
			if (val is TokenNode || val is OnearNode)
			{
				WordsNode val5 = new WordsNode();
				((TreeNode)val5).Start = val.Start;
				((TreeNode)val5).End = val.End;
				((OrderedGroupNode)val5).PrimaryNode = val;
				WordsNode val6 = val5;
				PopulateFromAnnotation(annotation, weight, val6, annotationAttributes);
				val4.NextSibling = (TreeNode)(object)val6;
				((TreeNode)val6).NextSibling = nextSibling;
				val4 = (TreeNode)(object)val6;
			}
			else if (val is AndNode)
			{
				MultiTermExpansion(annotation, weight, val, val.FirstChild, LastChild(val), annotationAttributes);
				val4 = val;
			}
			else
			{
				if (!(val is WordsNode))
				{
					throw new ArgumentException("Cannot do expansion over a range containing nodes other the Token/Onear/And");
				}
				PopulateFromAnnotation(annotation, weight, (WordsNode)val, annotationAttributes);
				val4 = val;
			}
			if (flag)
			{
				break;
			}
			val = nextSibling;
		}
	}

	private static TreeNode LastChild(TreeNode node)
	{
		if (node.FirstChild == null)
		{
			return null;
		}
		TreeNode val = node.FirstChild;
		while (val.NextSibling != null)
		{
			val = val.NextSibling;
		}
		return val;
	}

	private static void SetPrimaryWordsTokenAndShift(WordsNode wordsNode, TreeNode commonAncestor)
	{
		if (((TreeNode)wordsNode).FirstChild == null)
		{
			((OrderedGroupNode)wordsNode).PrimaryNode = commonAncestor;
			return;
		}
		TreeNode firstChild = ((TreeNode)wordsNode).FirstChild;
		((TreeNode)wordsNode).FirstChild = commonAncestor;
		commonAncestor.NextSibling = firstChild;
	}

	private static void AddToOrderedNode(OrderedGroupNode orderedGroupNode, TreeNode newChild)
	{
		if (((TreeNode)orderedGroupNode).FirstChild == null)
		{
			orderedGroupNode.PrimaryNode = newChild;
		}
		else
		{
			orderedGroupNode.AddSecondaryNode(newChild);
		}
	}

	private static void PopulateFromAnnotation(IAnnotation annotation, float weight, WordsNode newWords, params string[] annotationAttributes)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		if (annotationAttributes != null && annotationAttributes.Length != 0)
		{
			foreach (string text in annotationAttributes)
			{
				string attribute = ((IAnnotationAttributes)annotation).GetAttribute(text);
				if (attribute == null || attribute.Equals("weight", StringComparison.InvariantCulture))
				{
					continue;
				}
				string[] array = attribute.Split(tokenSeparator, StringSplitOptions.RemoveEmptyEntries);
				if (array.Length > 1)
				{
					OnearNode val = new OnearNode();
					val.Weight = weight;
					OnearNode val2 = val;
					string[] array2 = array;
					foreach (string token in array2)
					{
						TokenNode tokenNode = GetTokenNode(annotation, token);
						AddToOrderedNode((OrderedGroupNode)(object)val2, (TreeNode)(object)tokenNode);
					}
					AddToOrderedNode((OrderedGroupNode)(object)newWords, (TreeNode)(object)val2);
				}
				else
				{
					TokenNode tokenNode2 = GetTokenNode(annotation, array[0]);
					tokenNode2.Weight = weight;
					AddToOrderedNode((OrderedGroupNode)(object)newWords, (TreeNode)(object)tokenNode2);
				}
			}
			return;
		}
		foreach (KeyValuePair<string, string> attribute2 in annotation.Attributes)
		{
			if (!attribute2.Key.Equals("weight", StringComparison.InvariantCulture))
			{
				TokenNode tokenNode3 = GetTokenNode(annotation, attribute2.Value);
				tokenNode3.Weight = weight;
				AddToOrderedNode((OrderedGroupNode)(object)newWords, (TreeNode)(object)tokenNode3);
			}
		}
	}

	private static TokenNode GetTokenNode(IAnnotation annotation, string token)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		TokenNode val = new TokenNode(token);
		Range range = annotation.Range;
		((TreeNode)val).Start = ((Range)(ref range)).Start;
		Range range2 = annotation.Range;
		((TreeNode)val).End = ((Range)(ref range2)).End;
		TokenNode val2 = val;
		((TreeNode)val2).Absolute = true;
		return val2;
	}

	internal void Replace(IAnnotation annotation, params string[] annotationAttributes)
	{
		ReplaceTree(annotation, updateText: false, annotationAttributes);
		CollapseTokenNodes(annotation);
	}

	private void ReplaceTree(IAnnotation annotation, bool updateText, params string[] annotationAttributes)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		Range range = annotation.Range;
		long start = ((Range)(ref range)).Start;
		Range range2 = annotation.Range;
		long end = ((Range)(ref range2)).End;
		float weight = ExtractWeight(annotation);
		string attribute = ((IAnnotationAttributes)annotation).GetAttribute("old");
		string attribute2 = ((IAnnotationAttributes)annotation).GetAttribute("new");
		TreeNode val2;
		if (annotationAttributes == null || annotationAttributes.Length == 0)
		{
			if (attribute != null && attribute2 != null)
			{
				updateText = updateText;
				long num = attribute2.Length - attribute.Length;
				TokenNode val = new TokenNode(attribute2);
				((TreeNode)val).Start = start;
				((TreeNode)val).End = end + num;
				val2 = (TreeNode)(object)val;
			}
			else if (((IAnnotationAttributes)annotation).Count == 1)
			{
				TokenNode val3 = new TokenNode(annotation.Attributes.First().Value);
				((TreeNode)val3).Start = start;
				((TreeNode)val3).End = end;
				val2 = (TreeNode)(object)val3;
			}
			else
			{
				WordsNode val4 = new WordsNode();
				((TreeNode)val4).Start = start;
				((TreeNode)val4).End = end;
				WordsNode val5 = val4;
				PopulateFromAnnotation(annotation, weight, val5, annotationAttributes);
				val2 = (TreeNode)(object)val5;
			}
		}
		else if (annotationAttributes.Length == 1)
		{
			TokenNode val6 = new TokenNode(((IAnnotationAttributes)annotation).GetAttribute(annotationAttributes[0]));
			((TreeNode)val6).Start = start;
			((TreeNode)val6).End = end;
			val2 = (TreeNode)(object)val6;
		}
		else
		{
			WordsNode val7 = new WordsNode();
			PopulateFromAnnotation(annotation, weight, val7, annotationAttributes);
			val2 = (TreeNode)(object)val7;
		}
		TreeNode treePredecessor;
		StringNode stringNodeAncestor;
		ScopeNode scopeNodeAncestor;
		TreeNode val8 = CommonAncestor(treeNode, start, end, out treePredecessor, out stringNodeAncestor, out scopeNodeAncestor);
		if (val8 != null)
		{
			if (FindAffectedChildren(val8, start, end, out var first, out var last))
			{
				ReplaceWith(val8, val2, first, last);
			}
			else if (treePredecessor != null)
			{
				if (((object)val8).Equals((object)treePredecessor.NextSibling))
				{
					TreeNode nextSibling = treePredecessor.NextSibling;
					treePredecessor.NextSibling = val2;
					val2.NextSibling = nextSibling.NextSibling;
				}
				else
				{
					TreeNode firstChild = treePredecessor.FirstChild;
					treePredecessor.FirstChild = val2;
					val2.NextSibling = firstChild.NextSibling;
				}
			}
			else
			{
				treeNode = val2;
			}
		}
		if (stringNodeAncestor != null && updateText)
		{
			stringNodeAncestor.Text = stringNodeAncestor.Text.Replace(attribute, attribute2);
		}
	}

	internal void Remove(long start, long end)
	{
		ModifyQuerySegmentAnnotations(start, end);
		TreeNode treePredecessor;
		StringNode stringNodeAncestor;
		ScopeNode scopeNodeAncestor;
		TreeNode val = CommonAncestor(treeNode, start, end, out treePredecessor, out stringNodeAncestor, out scopeNodeAncestor);
		if (val == null)
		{
			return;
		}
		if (FindAffectedChildren(val, start, end, out var first, out var last))
		{
			DeleteChildren(val, first, last);
		}
		else if (treePredecessor != null)
		{
			if (((object)val).Equals((object)treePredecessor.NextSibling))
			{
				treePredecessor.NextSibling = val.NextSibling;
				val.NextSibling = null;
			}
			else
			{
				treePredecessor.FirstChild = val.NextSibling;
			}
		}
		else
		{
			treeNode = null;
		}
	}

	private void ModifyQuerySegmentAnnotations(long start, long end)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		long num = -1L;
		IAnnotationStoreReadWriter val = ((IAnnotatableField)textualView).AnnotationStore.OpenReadWriter("TreeNodeField_RemoveAnnotations");
		try
		{
			IEnumerable<IAnnotation> enumerable = AnnotationStoreReaderConvenience.Query((IAnnotationStoreReader)(object)val, (Func<IAnnotation, bool>)delegate(IAnnotation annotation)
			{
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				if (annotation.Name == "querysegment")
				{
					Range range5 = annotation.Range;
					if (((Range)(ref range5)).End > start)
					{
						Range range6 = annotation.Range;
						return ((Range)(ref range6)).Start < end;
					}
				}
				return false;
			}, false);
			foreach (IAnnotation item in enumerable)
			{
				long num2 = start;
				Range range = item.Range;
				if (num2 <= ((Range)(ref range)).Start)
				{
					long num3 = end;
					Range range2 = item.Range;
					if (num3 < ((Range)(ref range2)).End)
					{
						PruneQuerySegmentStart(val, item, end);
					}
					else
					{
						DeleteAnnotation(val, item);
					}
					long val2 = num;
					Range range3 = item.Range;
					num = Math.Max(val2, ((Range)(ref range3)).End);
				}
				else
				{
					long num4 = end;
					Range range4 = item.Range;
					if (num4 >= ((Range)(ref range4)).End)
					{
						PruneQuerySegmentEnd(val, item, start);
					}
					else
					{
						SplitQuerySegment(val, item, start, end);
					}
					num = Math.Max(num, end);
				}
			}
			IEnumerable<IAnnotation> enumerable2 = AnnotationStoreReaderConvenience.Query((IAnnotationStoreReader)(object)val, (Func<IAnnotation, bool>)delegate(IAnnotation annotation)
			{
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				if (annotation.Name == "token" || annotation.Name == "wildcard")
				{
					Range range5 = annotation.Range;
					if (((Range)(ref range5)).End > start)
					{
						Range range6 = annotation.Range;
						return ((Range)(ref range6)).Start < end;
					}
				}
				return false;
			}, false);
			foreach (IAnnotation item2 in enumerable2)
			{
				DeleteAnnotation(val, item2);
			}
			if (num > -1)
			{
				highwaterMark = Math.Max(highwaterMark, num);
				val.Checkpoint(Range.Create(highwaterMark));
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void SplitQuerySegment(IAnnotationStoreReadWriter readWriter, IAnnotation oldSegment, long start, long end)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		IUpdatableAnnotation val = oldSegment.ForUpdate();
		Range range = oldSegment.Range;
		val.Range = Range.Create(((Range)(ref range)).Start, start);
		IUpdatableAnnotation val2 = oldSegment.ForUpdate();
		Range range2 = oldSegment.Range;
		val2.Range = Range.Create(end, ((Range)(ref range2)).End);
		readWriter.Add(val);
		readWriter.Add(val2);
		readWriter.Remove(oldSegment);
	}

	private static void PruneQuerySegmentEnd(IAnnotationStoreReadWriter readWriter, IAnnotation oldSegment, long newEnd)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		IUpdatableAnnotation val = oldSegment.ForUpdate();
		Range range = oldSegment.Range;
		val.Range = Range.Create(((Range)(ref range)).Start, newEnd);
		readWriter.Add(val);
		readWriter.Remove(oldSegment);
	}

	private static void DeleteAnnotation(IAnnotationStoreReadWriter readWriter, IAnnotation querySegment)
	{
		readWriter.Remove(querySegment);
	}

	private static void PruneQuerySegmentStart(IAnnotationStoreReadWriter readWriter, IAnnotation oldSegment, long newStart)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		IUpdatableAnnotation val = oldSegment.ForUpdate();
		Range range = oldSegment.Range;
		val.Range = Range.Create(newStart, ((Range)(ref range)).End);
		readWriter.Add(val);
		readWriter.Remove(oldSegment);
	}

	private static void DeleteChildren(TreeNode parent, TreeNode first, TreeNode last)
	{
		TreeNode firstChild = parent.FirstChild;
		if (firstChild == null)
		{
			return;
		}
		if (((object)firstChild).Equals((object)first))
		{
			parent.FirstChild = last.NextSibling;
			last.NextSibling = null;
			return;
		}
		TreeNode val = firstChild;
		for (firstChild = firstChild.NextSibling; firstChild != null; firstChild = firstChild.NextSibling)
		{
			if (((object)firstChild).Equals((object)first))
			{
				val.NextSibling = last.NextSibling;
				last.NextSibling = null;
			}
			val = firstChild;
		}
	}

	private static void ReplaceWith(TreeNode parent, TreeNode replacement, TreeNode first, TreeNode last)
	{
		TreeNode firstChild = parent.FirstChild;
		if (firstChild == null)
		{
			return;
		}
		if (((object)firstChild).Equals((object)first))
		{
			parent.FirstChild = replacement;
			replacement.NextSibling = last.NextSibling;
			last.NextSibling = null;
			return;
		}
		TreeNode val = firstChild;
		for (firstChild = firstChild.NextSibling; firstChild != null; firstChild = firstChild.NextSibling)
		{
			if (((object)firstChild).Equals((object)first))
			{
				val.NextSibling = replacement;
				replacement.NextSibling = last.NextSibling;
				last.NextSibling = null;
			}
			val = firstChild;
		}
	}

	private static bool FindAffectedChildren(TreeNode parent, long start, long end, out TreeNode first, out TreeNode last)
	{
		bool result = false;
		TreeNode val = parent.FirstChild;
		while (val != null && val.End < start)
		{
			result = true;
			val = val.NextSibling;
		}
		first = (last = val);
		while (val != null && val.Start <= end)
		{
			last = val;
			val = val.NextSibling;
		}
		if (val != null)
		{
			result = true;
		}
		return result;
	}

	internal void ReplaceAndRecreate(IAnnotation annotation, params string[] annotationAttributes)
	{
		ReplaceTree(annotation, updateText: true, annotationAttributes);
		ReplaceAndRecreateTextualField(annotation);
	}

	private void ReplaceAndRecreateTextualField(IAnnotation annotation)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		Range range = annotation.Range;
		long start = ((Range)(ref range)).Start;
		Range range2 = annotation.Range;
		long end = ((Range)(ref range2)).End;
		long num = ((IAnnotationAttributes)annotation).GetAttribute("new").Length - ((IAnnotationAttributes)annotation).GetAttribute("old").Length;
		IAnnotationStoreReader val = ((IAnnotatableField)textualView).AnnotationStore.OpenReader();
		IEnumerable<IAnnotation> enumerable;
		IEnumerable<IAnnotation> enumerable2;
		try
		{
			enumerable = AnnotationStoreReaderConvenience.Query(val, (Func<IAnnotation, bool>)delegate(IAnnotation a)
			{
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				if (a.Name != "token" && a.Name != "wildcard" && a.Name != "querysegment")
				{
					Range range5 = a.Range;
					return ((Range)(ref range5)).End <= start;
				}
				return false;
			}, false);
			enumerable2 = AnnotationStoreReaderConvenience.Query(val, (Func<IAnnotation, bool>)delegate(IAnnotation a)
			{
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				if (a.Name != "token" && a.Name != "wildcard" && a.Name != "querysegment")
				{
					Range range5 = a.Range;
					return ((Range)(ref range5)).Start >= end;
				}
				return false;
			}, false);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		textualView = CreateTextualView();
		IAnnotationStoreReadWriter val2 = ((IAnnotatableField)textualView).AnnotationStore.OpenReadWriter("ReplaceAndRecreate");
		try
		{
			foreach (IAnnotation item in enumerable)
			{
				val2.Add(item.ForUpdate());
			}
			foreach (IAnnotation item2 in enumerable2)
			{
				IUpdatableAnnotation val3 = item2.ForUpdate();
				if (num != 0)
				{
					Range range3 = item2.Range;
					long num2 = ((Range)(ref range3)).Start + num;
					Range range4 = item2.Range;
					val3.Range = Range.Create(num2, ((Range)(ref range4)).End + num);
				}
				val2.Add(val3);
			}
			val2.Checkpoint(Range.Create(((ITextualField)textualView).ContentSize, ((ITextualField)textualView).ContentSize));
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
		textualView.Seal();
	}

	private void CollapseTokenNodes(IAnnotation annotation)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		Range range = annotation.Range;
		long start = ((Range)(ref range)).Start;
		Range range2 = annotation.Range;
		long end = ((Range)(ref range2)).End;
		IAnnotationStoreReadWriter val = ((IAnnotatableField)textualView).AnnotationStore.OpenReadWriter("CollapseTokenNodes");
		try
		{
			IEnumerable<IAnnotation> enumerable = AnnotationStoreReaderConvenience.Query((IAnnotationStoreReader)(object)val, (Func<IAnnotation, bool>)delegate(IAnnotation a)
			{
				//IL_0013: Unknown result type (might be due to invalid IL or missing references)
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				if (a.Name == "token")
				{
					Range range3 = a.Range;
					if (((Range)(ref range3)).Start >= start)
					{
						Range range4 = a.Range;
						return ((Range)(ref range4)).End <= end;
					}
				}
				return false;
			}, false);
			foreach (IAnnotation item in enumerable)
			{
				val.Remove(item);
			}
			val.Add("token", annotation.Range);
			val.Checkpoint(Range.Create(((ITextualField)textualView).ContentSize, ((ITextualField)textualView).ContentSize));
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
