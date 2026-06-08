using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "Credentials", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class Credentials : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string ApplicationIdField;

	[OptionalField]
	private string TokenField;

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
	public string ApplicationId
	{
		get
		{
			return ApplicationIdField;
		}
		set
		{
			if (!object.ReferenceEquals(ApplicationIdField, value))
			{
				ApplicationIdField = value;
				RaisePropertyChanged("ApplicationId");
			}
		}
	}

	[DataMember]
	public string Token
	{
		get
		{
			return TokenField;
		}
		set
		{
			if (!object.ReferenceEquals(TokenField, value))
			{
				TokenField = value;
				RaisePropertyChanged("Token");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
