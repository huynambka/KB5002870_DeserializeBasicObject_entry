using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "ResponseBase", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[KnownType(typeof(ImageryMetadataResponse))]
[KnownType(typeof(MapUriResponse))]
[Serializable]
public class ResponseBase : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Uri BrandLogoUriField;

	[OptionalField]
	private ResponseSummary ResponseSummaryField;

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
	public Uri BrandLogoUri
	{
		get
		{
			return BrandLogoUriField;
		}
		set
		{
			if (!object.ReferenceEquals(BrandLogoUriField, value))
			{
				BrandLogoUriField = value;
				RaisePropertyChanged("BrandLogoUri");
			}
		}
	}

	[DataMember]
	public ResponseSummary ResponseSummary
	{
		get
		{
			return ResponseSummaryField;
		}
		set
		{
			if (!object.ReferenceEquals(ResponseSummaryField, value))
			{
				ResponseSummaryField = value;
				RaisePropertyChanged("ResponseSummary");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
