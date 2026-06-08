using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Project.Server.ExchangeSync.Notifications;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.42")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/messages")]
public class ExpandDLResponseMessageType : ResponseMessageType
{
	private ArrayOfDLExpansionType dLExpansionField;

	private int indexedPagingOffsetField;

	private bool indexedPagingOffsetFieldSpecified;

	private int numeratorOffsetField;

	private bool numeratorOffsetFieldSpecified;

	private int absoluteDenominatorField;

	private bool absoluteDenominatorFieldSpecified;

	private bool includesLastItemInRangeField;

	private bool includesLastItemInRangeFieldSpecified;

	private int totalItemsInViewField;

	private bool totalItemsInViewFieldSpecified;

	public ArrayOfDLExpansionType DLExpansion
	{
		get
		{
			return dLExpansionField;
		}
		set
		{
			dLExpansionField = value;
		}
	}

	[XmlAttribute(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public int IndexedPagingOffset
	{
		get
		{
			return indexedPagingOffsetField;
		}
		set
		{
			indexedPagingOffsetField = value;
		}
	}

	[XmlIgnore]
	public bool IndexedPagingOffsetSpecified
	{
		get
		{
			return indexedPagingOffsetFieldSpecified;
		}
		set
		{
			indexedPagingOffsetFieldSpecified = value;
		}
	}

	[XmlAttribute(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public int NumeratorOffset
	{
		get
		{
			return numeratorOffsetField;
		}
		set
		{
			numeratorOffsetField = value;
		}
	}

	[XmlIgnore]
	public bool NumeratorOffsetSpecified
	{
		get
		{
			return numeratorOffsetFieldSpecified;
		}
		set
		{
			numeratorOffsetFieldSpecified = value;
		}
	}

	[XmlAttribute(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public int AbsoluteDenominator
	{
		get
		{
			return absoluteDenominatorField;
		}
		set
		{
			absoluteDenominatorField = value;
		}
	}

	[XmlIgnore]
	public bool AbsoluteDenominatorSpecified
	{
		get
		{
			return absoluteDenominatorFieldSpecified;
		}
		set
		{
			absoluteDenominatorFieldSpecified = value;
		}
	}

	[XmlAttribute(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public bool IncludesLastItemInRange
	{
		get
		{
			return includesLastItemInRangeField;
		}
		set
		{
			includesLastItemInRangeField = value;
		}
	}

	[XmlIgnore]
	public bool IncludesLastItemInRangeSpecified
	{
		get
		{
			return includesLastItemInRangeFieldSpecified;
		}
		set
		{
			includesLastItemInRangeFieldSpecified = value;
		}
	}

	[XmlAttribute(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
	public int TotalItemsInView
	{
		get
		{
			return totalItemsInViewField;
		}
		set
		{
			totalItemsInViewField = value;
		}
	}

	[XmlIgnore]
	public bool TotalItemsInViewSpecified
	{
		get
		{
			return totalItemsInViewFieldSpecified;
		}
		set
		{
			totalItemsInViewFieldSpecified = value;
		}
	}
}
