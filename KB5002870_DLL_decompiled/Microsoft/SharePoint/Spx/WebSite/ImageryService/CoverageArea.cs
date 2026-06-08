using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "CoverageArea", Namespace = "http://dev.virtualearth.net/webservices/v1/imagery")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class CoverageArea : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private Rectangle BoundingRectangleField;

	[OptionalField]
	private RangeOfint ZoomRangeField;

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
	public Rectangle BoundingRectangle
	{
		get
		{
			return BoundingRectangleField;
		}
		set
		{
			if (!object.ReferenceEquals(BoundingRectangleField, value))
			{
				BoundingRectangleField = value;
				RaisePropertyChanged("BoundingRectangle");
			}
		}
	}

	[DataMember]
	public RangeOfint ZoomRange
	{
		get
		{
			return ZoomRangeField;
		}
		set
		{
			if (!object.ReferenceEquals(ZoomRangeField, value))
			{
				ZoomRangeField = value;
				RaisePropertyChanged("ZoomRange");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
