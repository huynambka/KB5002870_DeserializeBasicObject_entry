using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.Server.Search.Connector.BDC.TopicPagesConnector;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "4.0.30319.1")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
public class FriendlyUrlBasedWeb
{
	private Guid siteIdField;

	private Guid webIdField;

	private string serverRelativeWebUrlField;

	private ChangeType typeOfChangeField;

	public Guid SiteId
	{
		get
		{
			return siteIdField;
		}
		set
		{
			siteIdField = value;
		}
	}

	public Guid WebId
	{
		get
		{
			return webIdField;
		}
		set
		{
			webIdField = value;
		}
	}

	public string ServerRelativeWebUrl
	{
		get
		{
			return serverRelativeWebUrlField;
		}
		set
		{
			serverRelativeWebUrlField = value;
		}
	}

	public ChangeType TypeOfChange
	{
		get
		{
			return typeOfChangeField;
		}
		set
		{
			typeOfChangeField = value;
		}
	}
}
