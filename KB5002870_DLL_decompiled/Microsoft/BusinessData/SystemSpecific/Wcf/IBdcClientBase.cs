using System.ServiceModel.Description;

namespace Microsoft.BusinessData.SystemSpecific.Wcf;

public interface IBdcClientBase
{
	IBdcClientBaseExtender ClientBaseExtender { get; set; }

	void ReplaceClientCredentials(ClientCredentials clientCredentials);
}
