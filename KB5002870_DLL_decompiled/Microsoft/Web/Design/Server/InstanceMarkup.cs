using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Web.UI;

namespace Microsoft.Web.Design.Server;

internal sealed class InstanceMarkup : IServerElementMarkup
{
	private Control _control;

	private IDictionary _designerAttributes;

	private string _outerHtml;

	private ServerDocument _document;

	private IDesignerHost DesignerHost => _document.DesignerHost;

	private bool IncludeDesignerAttributes => ((IServerDocumentDesigner)_document).IncludeDesignerAttributes;

	private string PersistHtml
	{
		get
		{
			if (_outerHtml == null)
			{
				_outerHtml = _document.SafePersistControl(_control, DesignerHost);
			}
			return _outerHtml;
		}
		set
		{
			_document.CheckMarkupForSafeControls(value);
			_outerHtml = value;
		}
	}

	internal Control Control => _control;

	string IServerElementMarkup.InnerHtml
	{
		get
		{
			string outerHtml = ((IServerElementMarkup)this).OuterHtml;
			int num = outerHtml.IndexOf('>');
			int num2 = outerHtml.LastIndexOf('<');
			if (num < 0 || num2 < 0)
			{
				return string.Empty;
			}
			num++;
			if (num2 <= num)
			{
				return string.Empty;
			}
			return outerHtml.Substring(num, num2 - num);
		}
	}

	string IServerElementMarkup.OuterHtml
	{
		get
		{
			if (IncludeDesignerAttributes && _designerAttributes != null && _designerAttributes.Count > 0)
			{
				int num = PersistHtml.IndexOf('>');
				if (num >= 0)
				{
					string text = PersistHtml.Substring(0, num);
					foreach (string key in _designerAttributes.Keys)
					{
						string text3 = _designerAttributes[key] as string;
						text += " __designer:";
						text += key;
						text += "=\"";
						text += text3;
						text += "\"";
					}
					return text + PersistHtml.Substring(num);
				}
			}
			return PersistHtml;
		}
	}

	string IServerElementMarkup.TagName => "Um...";

	internal InstanceMarkup(Control control, ServerDocument document)
	{
		_control = control;
		_document = document;
	}

	string IServerElementMarkup.GetAttribute(string attributeName)
	{
		if (attributeName.Equals("ID", StringComparison.InvariantCultureIgnoreCase))
		{
			return _control.ID;
		}
		return string.Empty;
	}

	void IServerElementMarkup.AddAttribute(string attributeName, string attributeValue)
	{
		if (attributeName.StartsWith("__designer:", StringComparison.InvariantCultureIgnoreCase))
		{
			if (_designerAttributes == null)
			{
				_designerAttributes = new Hashtable();
			}
			_designerAttributes[attributeName.Substring(11)] = attributeValue;
			return;
		}
		int num = PersistHtml.IndexOf('>');
		if (num >= 0)
		{
			string text = PersistHtml.Substring(0, num);
			text += " ";
			text += attributeName;
			text += "=\"";
			text += attributeValue;
			text += "\"";
			text += PersistHtml.Substring(num);
			PersistHtml = text;
		}
	}
}
