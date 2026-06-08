using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[Serializable]
public sealed class AjaxRenderResultRecord
{
	private string _consumerInputs = string.Empty;

	private string _errorHtml = string.Empty;

	private string _html;

	private string _htmlDomElementId;

	private string _script;

	private string _viewStateJson = string.Empty;

	[XmlIgnore]
	public string ErrorHtml
	{
		get
		{
			return _errorHtml;
		}
		set
		{
			_errorHtml = value;
		}
	}

	[XmlIgnore]
	public string Html
	{
		get
		{
			return _html;
		}
		set
		{
			_html = value;
		}
	}

	public string HtmlDomElementId
	{
		get
		{
			return _htmlDomElementId;
		}
		set
		{
			_htmlDomElementId = value;
		}
	}

	[XmlIgnore]
	public string Script
	{
		get
		{
			return _script;
		}
		set
		{
			_script = value;
		}
	}

	[XmlIgnore]
	public string ConsumerInputs
	{
		get
		{
			return _consumerInputs;
		}
		set
		{
			_consumerInputs = value;
		}
	}

	[XmlIgnore]
	public string ViewStateJson
	{
		get
		{
			return _viewStateJson;
		}
		set
		{
			_viewStateJson = value;
		}
	}

	[XmlElement("ErrorHtml", typeof(XmlCDataSection))]
	public XmlCDataSection ErrorHtmlCData
	{
		get
		{
			return new XmlDocument().CreateCDataSection(_errorHtml);
		}
		set
		{
		}
	}

	[XmlElement("Html", typeof(XmlCDataSection))]
	public XmlCDataSection HtmlCData
	{
		get
		{
			return new XmlDocument().CreateCDataSection(_html);
		}
		set
		{
		}
	}

	[XmlElement("Script", typeof(XmlCDataSection))]
	public XmlCDataSection ScriptCData
	{
		get
		{
			return new XmlDocument().CreateCDataSection(_script);
		}
		set
		{
		}
	}

	[XmlElement("ConsumerInputs", typeof(XmlCDataSection))]
	public XmlCDataSection ConsumerInputsCData
	{
		get
		{
			return new XmlDocument().CreateCDataSection(_consumerInputs);
		}
		set
		{
		}
	}

	[XmlElement("ViewStateJson", typeof(XmlCDataSection))]
	public XmlCDataSection ClientViewStateCData
	{
		get
		{
			return new XmlDocument().CreateCDataSection(_viewStateJson);
		}
		set
		{
		}
	}

	public AjaxRenderResultRecord()
	{
	}

	public AjaxRenderResultRecord(string errorHtml)
	{
		ErrorHtml = errorHtml;
		_html = string.Empty;
		_script = string.Empty;
	}

	public AjaxRenderResultRecord(string html, string htmlDomElementId, string script, string consumerInputs, string viewStateJson)
	{
		_html = html;
		_htmlDomElementId = htmlDomElementId;
		_script = script;
		_consumerInputs = consumerInputs;
		_viewStateJson = viewStateJson;
	}
}
