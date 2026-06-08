using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "ImageryProvider", Namespace = "http://dev.virtualearth.net/webservices/v1/imagery")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class ImageryProvider : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private string AttributionField;

	[OptionalField]
	private CoverageArea[] CoverageAreasField;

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
	public string Attribution
	{
		get
		{
			return AttributionField;
		}
		set
		{
			if (!object.ReferenceEquals(AttributionField, value))
			{
				AttributionField = value;
				RaisePropertyChanged("Attribution");
			}
		}
	}

	[DataMember]
	public CoverageArea[] CoverageAreas
	{
		get
		{
			return CoverageAreasField;
		}
		set
		{
			if (!object.ReferenceEquals(CoverageAreasField, value))
			{
				CoverageAreasField = value;
				RaisePropertyChanged("CoverageAreas");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
