using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "QuerySuggestion", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class QuerySuggestion : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string QueryField;

	[OptionalField]
	private StructuredSearchQuery StructuredQueryField;

	[Browsable(false)]
	public ExtensionDataObject ExtensionData
	{
		get
		{
			return extensionDataField;
		}
		set
		{
			extensionDataField = value;
		}
	}

	[DataMember]
	public string Query
	{
		get
		{
			return QueryField;
		}
		set
		{
			if (!object.ReferenceEquals(QueryField, value))
			{
				QueryField = value;
				RaisePropertyChanged("Query");
			}
		}
	}

	[DataMember]
	public StructuredSearchQuery StructuredQuery
	{
		get
		{
			return StructuredQueryField;
		}
		set
		{
			if (!object.ReferenceEquals(StructuredQueryField, value))
			{
				StructuredQueryField = value;
				RaisePropertyChanged("StructuredQuery");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
