using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Services.WebService;

[DataContract]
public class DeleteApplicationParameters : ServiceParameters
{
	[DataMember]
	public string RelativeUrl { get; set; }

	public DeleteApplicationParameters()
	{
	}

	internal DeleteApplicationParameters(string relativeUrl)
	{
		RelativeUrl = relativeUrl;
	}
}
