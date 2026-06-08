using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Administration;

[DataContract(Name = "MetadataException", Namespace = "Microsoft.BusinessData.SharePoint")]
[KnownType(typeof(ConcurrentModificationExceptionState))]
[KnownType(typeof(DuplicateMetadataObjectExceptionState))]
[KnownType(typeof(ExceededMetadataObjectLimitExceptionState))]
[KnownType(typeof(InvalidMetadataObjectExceptionState))]
[KnownType(typeof(InvalidMetadataPropertyExceptionState))]
[KnownType(typeof(MetadataObjectNotFoundExceptionState))]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class MetadataExceptionState
{
	[DataMember]
	private bool explicitMessage;

	[DataMember]
	private string metadataObjectTypeName;

	[DataMember]
	private string serverStackTrace;

	[DataMember]
	private string innerExceptionTypeFullName;

	[DataMember]
	private string innerExceptionToStringed;

	[DataMember]
	private string message;

	public bool ExplicitMessage
	{
		get
		{
			return explicitMessage;
		}
		set
		{
			explicitMessage = value;
		}
	}

	public string MetadataObjectTypeName
	{
		get
		{
			return metadataObjectTypeName;
		}
		set
		{
			metadataObjectTypeName = value;
		}
	}

	public string ServerStackTrace
	{
		get
		{
			return serverStackTrace;
		}
		set
		{
			serverStackTrace = value;
		}
	}

	public string InnerExceptionTypeFullName
	{
		get
		{
			return innerExceptionTypeFullName;
		}
		set
		{
			innerExceptionTypeFullName = value;
		}
	}

	public string InnerExceptionToStringed
	{
		get
		{
			return innerExceptionToStringed;
		}
		set
		{
			innerExceptionToStringed = value;
		}
	}

	public string Message
	{
		get
		{
			return message;
		}
		set
		{
			message = value;
		}
	}

	public virtual MetadataException ReconstructException => new MetadataException(this);
}
