using System;
using System.Collections;
using System.Globalization;

namespace Microsoft.Web.Design.Utility;

internal class TagWithValueContext : XmlInterpretterContext
{
	private IDictionary _classTable;

	private TagWithValueContext _parentContext;

	private string _name;

	private string _fullName;

	private string _value;

	private string _innerValue;

	private Type _type;

	private string _id;

	private ArrayList _childValues;

	private bool _prependParentNames;

	private bool _valueAsInnerXml;

	private bool _isBound;

	internal IDictionary ClassTable => _classTable;

	internal string Name => _name;

	internal string FullName => _fullName;

	internal string Value
	{
		get
		{
			if (_valueAsInnerXml)
			{
				return _innerValue;
			}
			if (_value == null)
			{
				return _innerValue;
			}
			return _value;
		}
	}

	internal Type ValueType
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
		}
	}

	internal string ID => _id;

	internal ICollection ChildValues => _childValues;

	internal bool IsBound
	{
		get
		{
			return _isBound;
		}
		set
		{
			_isBound = value;
		}
	}

	internal TagWithValueContext(IDictionary classTable, string endElement, bool prependParentNames, bool valueAsInnerXml)
		: base(endElement)
	{
		_classTable = classTable;
		_childValues = new ArrayList();
		_prependParentNames = prependParentNames;
		_valueAsInnerXml = valueAsInnerXml;
	}

	internal TagWithValueContext(IDictionary classTable, string endElement, string endElement2, bool prependParentNames, bool valueAsInnerXml)
		: base(endElement, endElement2)
	{
		_classTable = classTable;
		_childValues = new ArrayList();
		_prependParentNames = prependParentNames;
		_valueAsInnerXml = valueAsInnerXml;
	}

	protected void AddChildContext(TagWithValueContext child)
	{
		child._parentContext = this;
		_childValues.Add(child);
	}

	protected void AppendToInnerValue(string append)
	{
		if (_innerValue == null)
		{
			_innerValue = append;
		}
		else
		{
			_innerValue += append;
		}
	}

	internal override bool HandleStartElement(string elementName)
	{
		if (_valueAsInnerXml)
		{
			AppendToInnerValue(SkipElementReturnOuterXml());
		}
		else if ((elementName == XmlInterpretterContext.PROP || elementName == XmlInterpretterContext.PROP2) && _innerValue == null)
		{
			TagWithValueContext tagWithValueContext = new TagWithValueContext(ClassTable, elementName, _prependParentNames, valueAsInnerXml: false);
			AddChildContext(tagWithValueContext);
			PushParseContext(tagWithValueContext);
		}
		else
		{
			UnexpectedTag(elementName);
		}
		return true;
	}

	internal override void HandleAttribute(string attributeName, string attributeValue)
	{
		if (attributeName == XmlInterpretterContext.NAME || attributeName == XmlInterpretterContext.NAME2)
		{
			_name = attributeValue;
			if (_prependParentNames && _parentContext != null)
			{
				_fullName = _parentContext.FullName + "." + attributeValue;
			}
			else
			{
				_fullName = attributeValue;
			}
		}
		else if (attributeName == "ID")
		{
			_id = attributeValue;
		}
		else if (attributeName == XmlInterpretterContext.TYPE || attributeName == XmlInterpretterContext.TYPE2)
		{
			if (ClassTable == null)
			{
				return;
			}
			_type = ClassTable[attributeValue] as Type;
			if (_type == null)
			{
				string text = ClassTable[attributeValue] as string;
				if (!string.IsNullOrEmpty(text))
				{
					_type = Type.GetType(text);
				}
			}
		}
		else if (attributeName == "Bound")
		{
			if (attributeValue == "True")
			{
				IsBound = true;
			}
		}
		else if (attributeName == "Serial" || attributeName == XmlInterpretterContext.TEXT || attributeName == XmlInterpretterContext.TEXT2 || attributeName == XmlInterpretterContext.REF || attributeName == XmlInterpretterContext.REF2 || attributeName == "AssemblyQualifiedName" || attributeName == XmlInterpretterContext.ENUM || attributeName == XmlInterpretterContext.ENUM2)
		{
			_value = attributeName[0] + ":" + attributeValue;
		}
	}

	internal override bool HandleText(string text)
	{
		if (_valueAsInnerXml || ChildValues.Count == 0)
		{
			AppendToInnerValue(text);
		}
		else
		{
			ThrowError(string.Format(CultureInfo.InvariantCulture, "Unexpected: {0}", new object[1] { text }));
		}
		return true;
	}
}
