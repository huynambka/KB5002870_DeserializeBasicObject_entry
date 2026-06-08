using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.SharePoint.ApplicationPages.Calendar.Exchange;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("svcutil", "3.0.4506.648")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/exchange/services/2006/types")]
public class FractionalPageViewType : BasePagingType
{
	private int numeratorField;

	private int denominatorField;

	[XmlAttribute]
	public int Numerator
	{
		get
		{
			return numeratorField;
		}
		set
		{
			numeratorField = value;
		}
	}

	[XmlAttribute]
	public int Denominator
	{
		get
		{
			return denominatorField;
		}
		set
		{
			denominatorField = value;
		}
	}
}
