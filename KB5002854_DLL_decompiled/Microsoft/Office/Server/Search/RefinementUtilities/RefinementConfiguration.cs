using System.Runtime.Serialization;

namespace Microsoft.Office.Server.Search.RefinementUtilities;

[DataContract]
internal class RefinementConfiguration
{
	[DataMember(Name = "refinerConfigurations")]
	public RefinerConfiguration[] refinerConfigurations;

	public RefinementConfiguration(RefinerConfiguration[] refinerConfigurations)
	{
		this.refinerConfigurations = refinerConfigurations;
	}

	public RefinementConfiguration()
		: this(new RefinerConfiguration[0])
	{
	}
}
