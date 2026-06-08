using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "RequestBase", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[KnownType(typeof(ImageryMetadataRequest))]
[KnownType(typeof(MapUriRequest))]
[Serializable]
public class RequestBase : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Credentials CredentialsField;

	[OptionalField]
	private string CultureField;

	[OptionalField]
	private ExecutionOptions ExecutionOptionsField;

	[OptionalField]
	private UserProfile UserProfileField;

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
	public Credentials Credentials
	{
		get
		{
			return CredentialsField;
		}
		set
		{
			if (!object.ReferenceEquals(CredentialsField, value))
			{
				CredentialsField = value;
				RaisePropertyChanged("Credentials");
			}
		}
	}

	[DataMember]
	public string Culture
	{
		get
		{
			return CultureField;
		}
		set
		{
			if (!object.ReferenceEquals(CultureField, value))
			{
				CultureField = value;
				RaisePropertyChanged("Culture");
			}
		}
	}

	[DataMember]
	public ExecutionOptions ExecutionOptions
	{
		get
		{
			return ExecutionOptionsField;
		}
		set
		{
			if (!object.ReferenceEquals(ExecutionOptionsField, value))
			{
				ExecutionOptionsField = value;
				RaisePropertyChanged("ExecutionOptions");
			}
		}
	}

	[DataMember]
	public UserProfile UserProfile
	{
		get
		{
			return UserProfileField;
		}
		set
		{
			if (!object.ReferenceEquals(UserProfileField, value))
			{
				UserProfileField = value;
				RaisePropertyChanged("UserProfile");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
