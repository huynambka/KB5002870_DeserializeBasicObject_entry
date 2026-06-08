using System.Runtime.Serialization;
using Microsoft.SharePoint.BusinessData.Administration;

namespace Microsoft.SharePoint.BusinessData.Parser;

[DataContract(Name = "PackageFormatExceptionState", Namespace = "Microsoft.SharePoint.BusinessData")]
internal class PackageFormatExceptionState
{
	[DataMember]
	public string[] ParseErrors;

	[DataMember]
	public string ServerStackTrace;

	[DataMember]
	public string Message;

	[DataMember]
	public MetadataExceptionState SerializedInnerSystemException;

	public virtual PackageFormatException ReconstructException
	{
		get
		{
			if (SerializedInnerSystemException != null)
			{
				MetadataException reconstructException = SerializedInnerSystemException.ReconstructException;
				return new PackageFormatException(this, reconstructException);
			}
			return new PackageFormatException(this);
		}
	}
}
