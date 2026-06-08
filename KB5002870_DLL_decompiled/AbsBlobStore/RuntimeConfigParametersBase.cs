using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;

namespace AbsBlobStore;

public abstract class RuntimeConfigParametersBase
{
	public X509Certificate2 PrimaryCert { get; set; }

	public Guid PrimarySubscriptionId { get; set; }

	public string PrimaryContainerName { get; set; }

	public X509Certificate2 DrCert { get; set; }

	public Guid DrSubscriptionId { get; set; }

	public string DrContainerName { get; set; }

	public int SasValidDays { get; set; }

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "PrimarySubscriptionId={0},\r\n                PrimaryContainerName={1},\r\n                DrSubscriptionId={2},\r\n                DrContainerName={3},\r\n                SasValidDays={4}", PrimarySubscriptionId, PrimaryContainerName, DrSubscriptionId, DrContainerName, SasValidDays);
	}
}
