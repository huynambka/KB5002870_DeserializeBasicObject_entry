using System;
using System.Collections;
using System.Collections.Specialized;
using System.Web.UI.Design;
using System.Web.UI.WebControls;

namespace Microsoft.Web.Design;

internal sealed class TemplateEditingFrame : ITemplateEditingFrame, IDisposable
{
	private string[] _templateNames;

	private string _name;

	private Style _controlStyle;

	private Style[] _templateStyles;

	private IDictionary _changeTable;

	private TemplateEditingVerb _verb;

	Style ITemplateEditingFrame.ControlStyle => _controlStyle;

	int ITemplateEditingFrame.InitialHeight
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	int ITemplateEditingFrame.InitialWidth
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	string ITemplateEditingFrame.Name => _name;

	string[] ITemplateEditingFrame.TemplateNames => _templateNames;

	Style[] ITemplateEditingFrame.TemplateStyles => _templateStyles;

	TemplateEditingVerb ITemplateEditingFrame.Verb
	{
		get
		{
			return _verb;
		}
		set
		{
			_verb = value;
		}
	}

	internal TemplateEditingFrame(string frameName, string[] templateNames, Style controlStyle, Style[] templateStyles)
	{
		_name = frameName;
		_templateNames = templateNames;
		_controlStyle = controlStyle;
		_templateStyles = templateStyles;
		_changeTable = new HybridDictionary(caseInsensitive: false);
	}

	void ITemplateEditingFrame.Close(bool saveChanges)
	{
	}

	void ITemplateEditingFrame.Open()
	{
	}

	void ITemplateEditingFrame.Save()
	{
	}

	void ITemplateEditingFrame.Resize(int width, int height)
	{
	}

	void ITemplateEditingFrame.UpdateControlName(string newName)
	{
	}

	void IDisposable.Dispose()
	{
		if (_verb != null)
		{
			_verb = null;
		}
		_changeTable = null;
	}
}
