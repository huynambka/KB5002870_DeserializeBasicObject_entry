using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Spx.WebSite.ImageryService;

[DataContract(Name = "ResponseSummary", Namespace = "http://dev.virtualearth.net/webservices/v1/common")]
[DebuggerStepThrough]
[GeneratedCode("System.Runtime.Serialization", "3.0.0.0")]
[Serializable]
public class ResponseSummary : IExtensibleDataObject, INotifyPropertyChanged
{
	[NonSerialized]
	private ExtensionDataObject extensionDataField;

	[OptionalField]
	private AuthenticationResultCode AuthenticationResultCodeField;

	[OptionalField]
	private string CopyrightField;

	[OptionalField]
	private string FaultReasonField;

	[OptionalField]
	private ResponseStatusCode StatusCodeField;

	[OptionalField]
	private string TraceIdField;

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
	public AuthenticationResultCode AuthenticationResultCode
	{
		get
		{
			return AuthenticationResultCodeField;
		}
		set
		{
			if (!AuthenticationResultCodeField.Equals(value))
			{
				AuthenticationResultCodeField = value;
				RaisePropertyChanged("AuthenticationResultCode");
			}
		}
	}

	[DataMember]
	public string Copyright
	{
		get
		{
			return CopyrightField;
		}
		set
		{
			if (!object.ReferenceEquals(CopyrightField, value))
			{
				CopyrightField = value;
				RaisePropertyChanged("Copyright");
			}
		}
	}

	[DataMember]
	public string FaultReason
	{
		get
		{
			return FaultReasonField;
		}
		set
		{
			if (!object.ReferenceEquals(FaultReasonField, value))
			{
				FaultReasonField = value;
				RaisePropertyChanged("FaultReason");
			}
		}
	}

	[DataMember]
	public ResponseStatusCode StatusCode
	{
		get
		{
			return StatusCodeField;
		}
		set
		{
			if (!StatusCodeField.Equals(value))
			{
				StatusCodeField = value;
				RaisePropertyChanged("StatusCode");
			}
		}
	}

	[DataMember]
	public string TraceId
	{
		get
		{
			return TraceIdField;
		}
		set
		{
			if (!object.ReferenceEquals(TraceIdField, value))
			{
				TraceIdField = value;
				RaisePropertyChanged("TraceId");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void RaisePropertyChanged(string propertyName)
	{
		this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
