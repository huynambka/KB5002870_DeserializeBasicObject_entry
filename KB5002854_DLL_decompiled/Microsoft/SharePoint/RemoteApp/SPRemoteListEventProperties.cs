using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.RemoteApp;

[DataContract(Name = "RemoteListEventProperties", Namespace = "http://schemas.microsoft.com/sharepoint/remoteapp/")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class SPRemoteListEventProperties
{
	private string webUrlField;

	private Guid listIdField;

	private string listTitleField;

	private string fieldNameField;

	private string fieldXmlField;

	private int templateIdField;

	private Guid featureIdField;

	[DataMember]
	public string WebUrl
	{
		get
		{
			return webUrlField;
		}
		internal set
		{
			webUrlField = value;
		}
	}

	[DataMember]
	public Guid ListId
	{
		get
		{
			return listIdField;
		}
		internal set
		{
			listIdField = value;
		}
	}

	[DataMember]
	public string ListTitle
	{
		get
		{
			return listTitleField;
		}
		internal set
		{
			listTitleField = value;
		}
	}

	[DataMember]
	public string FieldName
	{
		get
		{
			return fieldNameField;
		}
		internal set
		{
			fieldNameField = value;
		}
	}

	[DataMember]
	public string FieldXml
	{
		get
		{
			return fieldXmlField;
		}
		internal set
		{
			fieldXmlField = value;
		}
	}

	[DataMember]
	public int TemplateId
	{
		get
		{
			return templateIdField;
		}
		internal set
		{
			templateIdField = value;
		}
	}

	[DataMember]
	public Guid FeatureId
	{
		get
		{
			return featureIdField;
		}
		internal set
		{
			featureIdField = value;
		}
	}
}
