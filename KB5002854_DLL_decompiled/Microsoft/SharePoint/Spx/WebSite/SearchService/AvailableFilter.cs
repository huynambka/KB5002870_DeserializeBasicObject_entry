using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.SearchService;

[DataContract(Name = "AvailableFilter", Namespace = "http://dev.virtualearth.net/webservices/v1/search")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[KnownType(typeof(RangeFilter))]
[KnownType(typeof(ValueListFilter))]
[Serializable]
public class AvailableFilter : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private int PropertyIdField;

	[OptionalField]
	private string PropertyNameField;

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
	public int PropertyId
	{
		get
		{
			return PropertyIdField;
		}
		set
		{
			if (!PropertyIdField.Equals(value))
			{
				PropertyIdField = value;
				RaisePropertyChanged("PropertyId");
			}
		}
	}

	[DataMember]
	public string PropertyName
	{
		get
		{
			return PropertyNameField;
		}
		set
		{
			if (!object.ReferenceEquals(PropertyNameField, value))
			{
				PropertyNameField = value;
				RaisePropertyChanged("PropertyName");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
