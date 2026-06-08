using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[Serializable]
public class ScorecardAjaxRenderResult
{
	private RepositoryLocation scorecardLocation;

	private string renderTargetId;

	private string scorecardControlId;

	private string html;

	private Dictionary<string, string> clientViewState;

	[XmlIgnore]
	public RepositoryLocation ScorecardLocation
	{
		get
		{
			return scorecardLocation;
		}
		set
		{
			scorecardLocation = value;
		}
	}

	public string RenderTargetId
	{
		get
		{
			return renderTargetId;
		}
		set
		{
			renderTargetId = value;
		}
	}

	public string ScorecardControlId
	{
		get
		{
			return scorecardControlId;
		}
		set
		{
			scorecardControlId = value;
		}
	}

	[XmlIgnore]
	public string Html
	{
		get
		{
			return html;
		}
		set
		{
			html = value;
		}
	}

	[XmlElement("Html", typeof(XmlCDataSection))]
	public XmlCDataSection InnerHtmlCData
	{
		get
		{
			return new XmlDocument().CreateCDataSection((html == null) ? "" : html.ToString());
		}
		set
		{
		}
	}

	[XmlIgnore]
	public Dictionary<string, string> ClientViewState
	{
		get
		{
			return clientViewState;
		}
		set
		{
			clientViewState = value;
		}
	}

	[XmlElement("ClientViewState", typeof(XmlCDataSection))]
	public XmlCDataSection ClientViewStateCData
	{
		get
		{
			string data = string.Empty;
			if (clientViewState != null)
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				data = javaScriptSerializer.Serialize(clientViewState);
			}
			return new XmlDocument().CreateCDataSection(data);
		}
		set
		{
		}
	}

	[XmlElement("ScorecardLocation", typeof(XmlCDataSection))]
	public XmlCDataSection ScorecardLocationCData
	{
		get
		{
			string data = string.Empty;
			if (clientViewState != null)
			{
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				data = javaScriptSerializer.Serialize(scorecardLocation);
			}
			return new XmlDocument().CreateCDataSection(data);
		}
		set
		{
		}
	}
}
