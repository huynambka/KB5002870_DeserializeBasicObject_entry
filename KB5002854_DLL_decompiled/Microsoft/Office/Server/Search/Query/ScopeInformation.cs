using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query;

[DataContract(Namespace = "http://www.microsoft.com/sharepoint/search/KnownTypes/2008/08")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class ScopeInformation
{
	private int id;

	private string name;

	private string description;

	private string alternateResultsPage;

	private ScopeCompilationState state;

	private string filter;

	[DataMember]
	public string Name
	{
		get
		{
			return name;
		}
		private set
		{
			name = value;
		}
	}

	[DataMember]
	public string Description
	{
		get
		{
			return description;
		}
		private set
		{
			description = value;
		}
	}

	public string AlternateResultsPage
	{
		get
		{
			return alternateResultsPage;
		}
		private set
		{
			alternateResultsPage = value;
		}
	}

	public bool IsReady
	{
		get
		{
			if (state == ScopeCompilationState.Empty || state == ScopeCompilationState.Invalid || state == ScopeCompilationState.NeedsCompile)
			{
				return !string.IsNullOrEmpty(Filter);
			}
			return true;
		}
	}

	[DataMember]
	internal ScopeCompilationState State
	{
		get
		{
			return state;
		}
		private set
		{
			state = value;
		}
	}

	[DataMember]
	internal int ID
	{
		get
		{
			return id;
		}
		private set
		{
			id = value;
		}
	}

	[DataMember]
	public string Filter
	{
		get
		{
			return filter;
		}
		private set
		{
			filter = value;
		}
	}

	internal ScopeInformation(int id, string name, string description, string alternateResultsPage, ScopeCompilationState state, string filter)
	{
		this.id = id;
		this.name = name;
		this.description = description;
		this.alternateResultsPage = alternateResultsPage;
		this.state = state;
		this.filter = filter;
	}
}
