using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "CategorySpecificPropertySet", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class CategorySpecificPropertySet : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string CategoryNameField;

	[OptionalField]
	private Dictionary<string, object> PropertiesField;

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
	public string CategoryName
	{
		get
		{
			return CategoryNameField;
		}
		set
		{
			if (!object.ReferenceEquals(CategoryNameField, value))
			{
				CategoryNameField = value;
				RaisePropertyChanged("CategoryName");
			}
		}
	}

	[DataMember]
	public Dictionary<string, object> Properties
	{
		get
		{
			return PropertiesField;
		}
		set
		{
			if (!object.ReferenceEquals(PropertiesField, value))
			{
				PropertiesField = value;
				RaisePropertyChanged("Properties");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
