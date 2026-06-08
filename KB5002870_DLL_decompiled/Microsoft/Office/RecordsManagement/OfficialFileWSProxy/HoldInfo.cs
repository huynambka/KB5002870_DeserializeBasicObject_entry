using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace Microsoft.Office.RecordsManagement.OfficialFileWSProxy;

[DebuggerStepThrough]
[DesignerCategory("code")]
[GeneratedCode("wsdl", "2.0.50727.1432")]
[Serializable]
[XmlType(Namespace = "http://schemas.microsoft.com/sharepoint/soap/recordsrepository/")]
public class HoldInfo
{
	private string urlField;

	private string titleField;

	private string descriptionField;

	private string managedByField;

	private string repositoryNameField;

	private string discoveryQueriesField;

	private int idField;

	private Guid listIdField;

	private Guid webIdField;

	public string Url
	{
		get
		{
			return urlField;
		}
		set
		{
			urlField = value;
		}
	}

	public string Title
	{
		get
		{
			return titleField;
		}
		set
		{
			titleField = value;
		}
	}

	public string Description
	{
		get
		{
			return descriptionField;
		}
		set
		{
			descriptionField = value;
		}
	}

	public string ManagedBy
	{
		get
		{
			return managedByField;
		}
		set
		{
			managedByField = value;
		}
	}

	public string RepositoryName
	{
		get
		{
			return repositoryNameField;
		}
		set
		{
			repositoryNameField = value;
		}
	}

	public string DiscoveryQueries
	{
		get
		{
			return discoveryQueriesField;
		}
		set
		{
			discoveryQueriesField = value;
		}
	}

	public int Id
	{
		get
		{
			return idField;
		}
		set
		{
			idField = value;
		}
	}

	public Guid ListId
	{
		get
		{
			return listIdField;
		}
		set
		{
			listIdField = value;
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
}
