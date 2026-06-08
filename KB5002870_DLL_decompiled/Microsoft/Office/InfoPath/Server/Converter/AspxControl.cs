using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal abstract class AspxControl : IBinarySerializable
{
	internal const string IdAspxAttributeName = "id";

	private Dictionary<string, string> _attributes;

	private string _name;

	private AspxControlType _type;

	private AspxControl _parentControl;

	private List<AspxControl> _childControls;

	private ConverterLogLocation _logLocation;

	private AspxControlCssClasses _cssClasses;

	internal AspxControl Parent
	{
		get
		{
			return _parentControl;
		}
		set
		{
			_parentControl = value;
		}
	}

	internal Dictionary<string, string> Attributes => _attributes;

	internal AspxControlCssClasses CssClasses
	{
		get
		{
			return _cssClasses;
		}
		set
		{
			_cssClasses = value;
		}
	}

	internal List<AspxControl> ChildControls => _childControls;

	internal string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	internal AspxControlType Type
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

	internal ConverterLogLocation LogLocation => _logLocation;

	internal AspxControl(AspxControl parentControl, AspxControlType type, string name, ConverterLogLocation logLocation)
	{
		_attributes = new Dictionary<string, string>(StringComparer.Ordinal);
		_cssClasses = new AspxControlCssClasses();
		_parentControl = parentControl;
		_name = name;
		_type = type;
		_childControls = new List<AspxControl>();
		_logLocation = logLocation;
	}

	internal void CopyControlStateTo(AspxControl control, AspxDocument ownerDocument, Browser browser)
	{
		control.Attributes.Clear();
		foreach (string key in Attributes.Keys)
		{
			control.Attributes.Add(key, Attributes[key]);
		}
		CssClasses.CopyControlStateTo(control.CssClasses);
		foreach (AspxControl childControl in ChildControls)
		{
			control.ChildControls.Add(childControl.Clone(control, ownerDocument, browser));
		}
		control.Name = Name;
		control.Type = Type;
	}

	internal abstract AspxControl Clone(AspxControl parentControl, AspxDocument ownerDocument, Browser browser);

	internal void RemoveAttribute(string name)
	{
		if (Attributes.ContainsKey(name))
		{
			Attributes.Remove(name);
		}
	}

	internal void RemoveFromRendering()
	{
		Attributes.Clear();
		ChildControls.Clear();
		_type = AspxControlType.DoNotRender;
		_name = string.Empty;
		_cssClasses.Clear();
	}

	internal bool DefinesStyleProperty(string property)
	{
		return CssStyleAccessor.GetStyleProperty(this, property, CssStyleSearchOptions.Default) != null;
	}

	internal bool InheritsStyleProperty(string property)
	{
		return CssStyleAccessor.GetStyleProperty(this, property, CssStyleSearchOptions.SearchAncestors) != null;
	}

	internal string GetStyleProperty(string property)
	{
		return (string)CssStyleAccessor.GetStyleProperty(this, property, CssStyleSearchOptions.Default);
	}

	internal object GetStyleProperty(string property, CssStyleSearchOptions options)
	{
		return CssStyleAccessor.GetStyleProperty(this, property, options);
	}

	internal void RemoveStyleProperty(string property)
	{
		CssStyleAccessor.RemoveStyleProperty(this, property);
	}

	internal void AddToStyleAttribute(string style, string value)
	{
		string text = style + ":" + value + ";";
		if (!Attributes.TryGetValue("style", out var value2))
		{
			Attributes.Add("style", text);
		}
		else
		{
			Attributes["style"] = text + value2;
		}
	}

	internal void AddStyleDeclaration(CssStyleSheet cssStyleSheet, ConverterLog log, string style, string value)
	{
		CssScanner scanner = new CssScanner(log, LogLocation, style + ":" + value);
		if (_cssClasses.OriginalStyleClassReference == null)
		{
			_cssClasses.OriginalStyleClassReference = new RuleSet();
			SimpleSelector simpleSelector = new SimpleSelector();
			simpleSelector.Classes.Add("InfoPath_Generated_Css_");
			simpleSelector.MatchAllElements = true;
			Selector selector = new Selector();
			selector.SimpleSelectors.Add(new Selector.SelectorOperatorPair(Selector.SelectorCombinator.Root, simpleSelector));
			_cssClasses.OriginalStyleClassReference.Selectors.Add(selector);
			_cssClasses.OriginalStyleClassReference.Style = new CssStyle();
			_cssClasses.OriginalStyleClassReference.Initialized = true;
			_cssClasses.OriginalStyleClassReference.Style.Parse(scanner);
			CssClasses.ClassReferences[CssClassType.Normal].Add(_cssClasses.OriginalStyleClassReference);
			cssStyleSheet.RuleSets[RuleSetType.StyleAttributeDefined].Add(_cssClasses.OriginalStyleClassReference);
		}
		else
		{
			_cssClasses.OriginalStyleClassReference.Style.Parse(scanner);
		}
	}

	internal bool HasAncestorElementWithName(string elementName)
	{
		for (AspxControl aspxControl = this; aspxControl != null; aspxControl = aspxControl.Parent)
		{
			if (string.Compare(aspxControl.Name, elementName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectList(ChildControls, delegate(EnhancedBinaryWriter innerWriter, AspxControl childControl)
		{
			innerWriter.Write((int)childControl._type);
			childControl.Serialize(innerWriter);
		});
	}

	internal virtual void Deserialize(EnhancedBinaryReader reader, Solution solution, View view)
	{
		reader.ReadObjectList(ChildControls, delegate(EnhancedBinaryReader innerReader, out AspxControl childControl)
		{
			AspxControlType type = (AspxControlType)innerReader.ReadInt32();
			childControl = CreateControlByType(type);
			childControl.Deserialize(innerReader, solution, view);
		});
	}

	private AspxControl CreateControlByType(AspxControlType type)
	{
		return type switch
		{
			AspxControlType.Document => new AspxDocument(null), 
			AspxControlType.Html => new AspxHtmlControl(this, "", null), 
			AspxControlType.Text => new AspxText(this, "", null), 
			AspxControlType.InfoPath => new AspxInfoPathControl(this, "", null), 
			_ => throw new InfoPathException(string.Format(CultureInfo.InvariantCulture, "unexpected type")), 
		};
	}
}
