using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Binding;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class EffectiveXmlSchemaStructure : EffectiveXmlSchemaType
{
	internal enum CollectionSemantics
	{
		Sequence,
		Choice,
		All,
		Group
	}

	internal sealed class OccurrenceCount
	{
		private const string IndeterminateClientSideValue = "indeterminate";

		private const string UnboundedClientSideValue = "unbounded";

		private const int IndeterminateValue = -1;

		private const int UnboundedValue = -2;

		private static readonly OccurrenceCount IndeterminateCount = new OccurrenceCount(-1);

		private static readonly OccurrenceCount UnboundedCount = new OccurrenceCount(-2);

		private readonly int _value;

		internal bool IsIndeterminate => _value == -1;

		internal bool IsUnbounded => _value == -2;

		internal bool IsNumeric => _value >= 0;

		internal int Value
		{
			get
			{
				if (_value < 0)
				{
					ULS.ShipAssertTag(1831955506u, ULSCat.msoulscat_formservices_runtime, false, "The value of the count is not numeric.");
					throw new InvalidOperationException();
				}
				return _value;
			}
		}

		private OccurrenceCount(int value)
		{
			_value = value;
		}

		internal static OccurrenceCount CreateIndeterminateCount()
		{
			return IndeterminateCount;
		}

		internal static OccurrenceCount CreateUnboundedCount()
		{
			return UnboundedCount;
		}

		internal static OccurrenceCount CreateNumericCount(int value)
		{
			if (value < 0)
			{
				ULS.ShipAssertTag(1831955505u, ULSCat.msoulscat_formservices_runtime, false, "The value must be nonnegative.");
				throw new ArgumentException(string.Empty, "value");
			}
			return new OccurrenceCount(value);
		}

		internal bool Equals(OccurrenceCount other)
		{
			return _value == other._value;
		}

		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != typeof(OccurrenceCount))
			{
				return false;
			}
			return Equals((OccurrenceCount)obj);
		}

		public override int GetHashCode()
		{
			return _value.GetHashCode();
		}

		public override string ToString()
		{
			if (IsNumeric)
			{
				return Value.ToString(CultureInfo.InvariantCulture);
			}
			if (IsUnbounded)
			{
				return "Unbounded";
			}
			return "Indeterminate";
		}

		internal OccurrenceCount Multiply(OccurrenceCount other)
		{
			if (IsNumeric && other.IsNumeric)
			{
				return CreateNumericCount(Value * other.Value);
			}
			if (IsIndeterminate || other.IsIndeterminate)
			{
				return CreateIndeterminateCount();
			}
			return CreateUnboundedCount();
		}

		internal void WriteClientSideValue(ScriptWriter writer)
		{
			if (IsIndeterminate)
			{
				writer.WriteValue("indeterminate");
			}
			else if (IsUnbounded)
			{
				writer.WriteValue("unbounded");
			}
			else
			{
				writer.WriteValue(Value);
			}
		}
	}

	internal sealed class Cardinality
	{
		private OccurrenceCount _minOccurs;

		private OccurrenceCount _maxOccurs;

		internal OccurrenceCount MinOccurs => _minOccurs;

		internal OccurrenceCount MaxOccurs => _maxOccurs;

		internal Cardinality(OccurrenceCount minOccurs, OccurrenceCount maxOccurs)
		{
			_minOccurs = minOccurs;
			_maxOccurs = maxOccurs;
		}

		internal bool Equals(Cardinality other)
		{
			if (_minOccurs.Equals(other._minOccurs))
			{
				return _maxOccurs.Equals(other._maxOccurs);
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != typeof(Cardinality))
			{
				return false;
			}
			return Equals((Cardinality)obj);
		}

		public override int GetHashCode()
		{
			return _minOccurs.GetHashCode() ^ (_maxOccurs.GetHashCode() << 1);
		}

		public override string ToString()
		{
			return _minOccurs.ToString() + ", " + _maxOccurs.ToString();
		}
	}

	internal static readonly Cardinality CardinalityOfZeroOne = new Cardinality(OccurrenceCount.CreateNumericCount(0), OccurrenceCount.CreateNumericCount(1));

	internal static readonly Cardinality CardinalityOfOne = new Cardinality(OccurrenceCount.CreateNumericCount(1), OccurrenceCount.CreateNumericCount(1));

	internal static readonly Cardinality IndeterminateCardinality = new Cardinality(OccurrenceCount.CreateIndeterminateCount(), OccurrenceCount.CreateIndeterminateCount());

	private bool _constructionCompleted;

	private bool _tooComplicated;

	private XmlQualifiedName _qname;

	private CollectionSemantics _semantics;

	private Cardinality _collectionCardinality;

	private Dictionary<XmlQualifiedName, Cardinality> _children;

	private Collection<Tuple2<string, Cardinality>> _wildcardChildren;

	internal XmlQualifiedName QualifiedName
	{
		get
		{
			return _qname;
		}
		set
		{
			_qname = value;
		}
	}

	internal EffectiveXmlSchemaStructure(CollectionSemantics semantics, Cardinality collectionCardinality)
	{
		_semantics = semantics;
		_collectionCardinality = collectionCardinality;
		_children = new Dictionary<XmlQualifiedName, Cardinality>();
		_wildcardChildren = new Collection<Tuple2<string, Cardinality>>();
	}

	internal void AddElement(XmlQualifiedName qname, Cardinality cardinality)
	{
		VerifyConstructionNotCompleted();
		if (_children.ContainsKey(qname))
		{
			_children[qname] = IndeterminateCardinality;
		}
		else
		{
			_children.Add(qname, cardinality);
		}
	}

	internal void AddAny(string namespaceSet, Cardinality cardinality)
	{
		VerifyConstructionNotCompleted();
		_wildcardChildren.Add(new Tuple2<string, Cardinality>(namespaceSet, cardinality));
	}

	internal void AddSubstructure(EffectiveXmlSchemaStructure substructure)
	{
		VerifyConstructionNotCompleted();
		_tooComplicated = true;
		foreach (XmlQualifiedName key in substructure._children.Keys)
		{
			_children.Add(key, substructure._children[key]);
		}
		foreach (Tuple2<string, Cardinality> wildcardChild in substructure._wildcardChildren)
		{
			_wildcardChildren.Add(wildcardChild);
		}
	}

	internal void MarkAsConstructionCompleted()
	{
		VerifyConstructionNotCompleted();
		_constructionCompleted = true;
		if (!_tooComplicated && !_collectionCardinality.Equals(CardinalityOfOne) && (_semantics != CollectionSemantics.Sequence || _children.Count != 1 || _wildcardChildren.Count != 0) && (_semantics != CollectionSemantics.Choice || (!_collectionCardinality.Equals(CardinalityOfOne) && !_collectionCardinality.Equals(CardinalityOfZeroOne))))
		{
			_tooComplicated = true;
		}
	}

	internal Cardinality LookUpCardinality(XmlQualifiedName qname)
	{
		Cardinality value = null;
		VerifyConstructionCompleted();
		if (!_children.TryGetValue(qname, out value))
		{
			value = null;
		}
		if (value == null)
		{
			value = ConstructCardinalityUsingWildcards(qname);
		}
		if (value == null)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "This structure does not contain the specified element: {0}", new object[1] { qname }), "qname");
		}
		if (_tooComplicated)
		{
			value = IndeterminateCardinality;
		}
		return value;
	}

	private Cardinality ConstructCardinalityUsingWildcards(XmlQualifiedName qname)
	{
		Cardinality cardinality = null;
		VerifyConstructionCompleted();
		foreach (Tuple2<string, Cardinality> wildcardChild in _wildcardChildren)
		{
			if (XmlSchemaUtility.DoesMatchWildcard(XmlSchemaUtility.GetNamespaceList(wildcardChild.First), QualifiedName, qname))
			{
				if (cardinality != null)
				{
					cardinality = IndeterminateCardinality;
					break;
				}
				cardinality = wildcardChild.Second;
			}
		}
		return cardinality;
	}

	private void VerifyConstructionCompleted()
	{
		if (!_constructionCompleted)
		{
			ULS.ShipAssertTag(1831955507u, ULSCat.msoulscat_formservices_runtime, false, "The structure has not completed being constructed.");
			throw new InvalidOperationException();
		}
	}

	private void VerifyConstructionNotCompleted()
	{
		if (_constructionCompleted)
		{
			ULS.ShipAssertTag(1831955508u, ULSCat.msoulscat_formservices_runtime, false, "The structure has already been completely constructed.");
			throw new InvalidOperationException();
		}
	}

	internal static Cardinality CalculateCardinality(Solution solution, SnippetElement collectionSnippet, SnippetElement containerSnippet)
	{
		SchemaNavigator schemaType = containerSnippet.SchemaType;
		SchemaNavigator schemaNavigator = null;
		if (schemaType != null)
		{
			schemaNavigator = (SchemaNavigator)schemaType.Clone();
			schemaNavigator.MoveToParent();
		}
		Cardinality cardinality;
		if (schemaType == null)
		{
			cardinality = IndeterminateCardinality;
		}
		else if (schemaNavigator.NodeType == XPathNodeType.Root)
		{
			cardinality = CardinalityOfOne;
		}
		else if (collectionSnippet.XmlToEdit.Length == 0)
		{
			cardinality = IndeterminateCardinality;
		}
		else if (collectionSnippet.XmlToEdit.Length > 1 || collectionSnippet.XmlToEdit[0].Fragments.Count > 1)
		{
			cardinality = IndeterminateCardinality;
		}
		else if (collectionSnippet.XmlToEdit[0].Fragments.Count == 0)
		{
			cardinality = CardinalityOfOne;
		}
		else
		{
			SchemaNavigator schemaNavigator2 = (SchemaNavigator)((IXPathNavigable)solution.SchemaValidation).CreateNavigator();
			schemaNavigator2 = (SchemaNavigator)schemaNavigator2.SelectSingleNode(collectionSnippet.BindingXPath.ExpressionClone);
			schemaNavigator2 = (SchemaNavigator)schemaNavigator2.SelectSingleNode(collectionSnippet.XmlToEdit[0].Fragments[0].ParentXPath.ExpressionClone);
			if (schemaNavigator.IsSamePosition(schemaNavigator2))
			{
				EffectiveXmlSchemaStructure effectiveXmlSchemaStructure = schemaNavigator.ParseEffectiveStructure();
				cardinality = effectiveXmlSchemaStructure.LookUpCardinality(schemaType.QualifiedName);
			}
			else if (schemaNavigator2 != null)
			{
				cardinality = CardinalityOfOne;
				XmlQualifiedName qualifiedName = schemaType.QualifiedName;
				SchemaNavigator schemaNavigator3 = (SchemaNavigator)schemaNavigator.Clone();
				while (!schemaNavigator3.IsSamePosition(schemaNavigator2) && schemaNavigator3.NodeType != XPathNodeType.Root)
				{
					EffectiveXmlSchemaStructure effectiveXmlSchemaStructure = schemaNavigator3.ParseEffectiveStructure();
					Cardinality cardinality2 = effectiveXmlSchemaStructure.LookUpCardinality(qualifiedName);
					cardinality = new Cardinality(cardinality2.MinOccurs.Multiply(cardinality.MinOccurs), cardinality2.MaxOccurs.Multiply(cardinality.MaxOccurs));
					qualifiedName = schemaNavigator3.QualifiedName;
					if (!schemaNavigator3.MoveToParent())
					{
						throw new InvalidOperationException();
					}
				}
				if (schemaNavigator3.NodeType == XPathNodeType.Root)
				{
					cardinality = IndeterminateCardinality;
				}
			}
			else
			{
				cardinality = IndeterminateCardinality;
			}
		}
		return cardinality;
	}
}
