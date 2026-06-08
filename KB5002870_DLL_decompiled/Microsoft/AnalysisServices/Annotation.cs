using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("FEBF233D-E8CF-4eaf-8B2A-ED7E1C9E183D")]
[XmlRoot(Namespace = "http://schemas.microsoft.com/analysisservices/2003/engine")]
public sealed class Annotation : ICloneable
{
	internal AnnotationCollection owningCollection;

	private string name;

	private XmlNode theValue;

	private AnnotationVisibility visibility = AnnotationVisibility.None;

	[XmlIgnore]
	internal string TextValue
	{
		get
		{
			if (Value == null)
			{
				return null;
			}
			if (!(Value is XmlText xmlText))
			{
				throw new InvalidOperationException(SR.InvalidAnnotationValue);
			}
			return xmlText.Value;
		}
		set
		{
			XmlDocument xmlDocument = new XmlDocument();
			Value = xmlDocument.CreateTextNode(value);
		}
	}

	[XmlElement(IsNullable = false)]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (name != value)
			{
				if (owningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("Name", typeof(Annotation).Name));
				}
				name = Utils.Trim(value);
			}
		}
	}

	[DefaultValue(AnnotationVisibility.None)]
	public AnnotationVisibility Visibility
	{
		get
		{
			return visibility;
		}
		set
		{
			visibility = value;
		}
	}

	[XmlElement(IsNullable = false)]
	public XmlNode Value
	{
		get
		{
			return theValue;
		}
		set
		{
			theValue = value;
		}
	}

	object ICloneable.Clone()
	{
		return Clone();
	}

	public Annotation()
	{
	}

	public Annotation(string name)
	{
		Name = name;
	}

	public Annotation(string name, string value)
	{
		Name = name;
		TextValue = value;
	}

	public Annotation(string name, XmlNode value)
	{
		Name = name;
		Value = value;
	}

	public Annotation Clone()
	{
		Annotation annotation = new Annotation();
		annotation.Name = Name;
		annotation.Visibility = Visibility;
		if (theValue != null)
		{
			annotation.theValue = theValue.Clone();
		}
		return annotation;
	}
}
