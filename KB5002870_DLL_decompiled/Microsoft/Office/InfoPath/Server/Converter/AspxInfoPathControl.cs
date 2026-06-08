using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class AspxInfoPathControl : AspxControl
{
	internal const string PaddingLeftAttributeName = "PaddingLeft";

	internal const string PaddingTopAttributeName = "PaddingTop";

	private BaseControl _control;

	private ParsedXPath _absoluteBinding;

	private ParsedXPath _absoluteItemBinding;

	private ParsedXPath _context;

	private AspxControlCssClasses _wrappedCssClasses;

	internal BaseControl Control
	{
		get
		{
			return _control;
		}
		set
		{
			_control = value;
		}
	}

	internal AspxControlCssClasses WrappedCssClasses
	{
		get
		{
			return _wrappedCssClasses;
		}
		set
		{
			_wrappedCssClasses = value;
		}
	}

	internal ParsedXPath AbsoluteBinding
	{
		get
		{
			return _absoluteBinding;
		}
		set
		{
			_absoluteBinding = value;
		}
	}

	internal ParsedXPath AbsoluteItemBinding
	{
		get
		{
			return _absoluteItemBinding;
		}
		set
		{
			_absoluteItemBinding = value;
		}
	}

	internal ParsedXPath Context
	{
		set
		{
			_context = value;
		}
	}

	internal AspxInfoPathControl(AspxControl parent, string name, ConverterLogLocation logLocation)
		: base(parent, AspxControlType.InfoPath, name, logLocation)
	{
	}

	internal void RegisterControl(Browser browser, BaseControl control)
	{
		_control = control;
		control.SetAspxControl(browser.Type, this);
	}

	internal bool ComputeBinding(ParsedXPath context)
	{
		if (_control == null || _control.SnippetElement.BindingXPath == null)
		{
			return false;
		}
		_absoluteBinding = ParsedXPath.Compact(ParsedXPath.Combine(context, Control.SnippetElement.BindingXPath));
		return true;
	}

	internal void ComputeAbsoluteBinding()
	{
		if (_context != null)
		{
			if (Control.SnippetElement.BindingXPath != null)
			{
				_absoluteBinding = ParsedXPath.Compact(ParsedXPath.Combine(_context, Control.SnippetElement.BindingXPath));
			}
			if (Control.SnippetElement.ItemBindingXPath != null)
			{
				_absoluteItemBinding = ParsedXPath.Compact(ParsedXPath.Combine(_context, Control.SnippetElement.ItemBindingXPath));
			}
		}
	}

	internal override AspxControl Clone(AspxControl parentControl, AspxDocument ownerDocument, Browser browser)
	{
		AspxInfoPathControl aspxInfoPathControl = new AspxInfoPathControl(parentControl, base.Name, base.LogLocation);
		if (_control != null)
		{
			aspxInfoPathControl.Control = Control;
			_control.SetAspxControl(browser.Type, aspxInfoPathControl);
		}
		if (AbsoluteBinding != null)
		{
			aspxInfoPathControl.AbsoluteBinding = AbsoluteBinding;
		}
		if (AbsoluteItemBinding != null)
		{
			aspxInfoPathControl.AbsoluteItemBinding = AbsoluteItemBinding;
		}
		CopyControlStateTo(aspxInfoPathControl, ownerDocument, browser);
		WrappedCssClasses.CopyControlStateTo(aspxInfoPathControl.WrappedCssClasses);
		return aspxInfoPathControl;
	}

	public override void Serialize(EnhancedBinaryWriter writer)
	{
		base.Serialize(writer);
		writer.Write(_control.SnippetElement.SerializedId);
	}

	internal override void Deserialize(EnhancedBinaryReader reader, Solution solution, Microsoft.Office.InfoPath.Server.SolutionLifetime.View view)
	{
		base.Deserialize(reader, solution, view);
		int serializedId = reader.ReadInt32();
		_control = view.Snippet.GetSnippetById(serializedId).BaseControl;
		_control.MobileInfoPathControl = this;
	}
}
