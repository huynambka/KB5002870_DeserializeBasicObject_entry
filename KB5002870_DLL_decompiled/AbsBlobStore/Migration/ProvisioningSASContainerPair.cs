using System;

namespace AbsBlobStore.Migration;

public class ProvisioningSASContainerPair : IEquatable<ProvisioningSASContainerPair>
{
	private object _logObject;

	public ProvisioningSASContainerInfo Primary { get; set; }

	public ProvisioningSASContainerInfo DR { get; set; }

	internal object LogObject => _logObject ?? (_logObject = new
	{
		Primary = Primary.SASReadUri.ForLog(),
		DR = DR.SASReadUri.ForLog()
	});

	public bool Equals(ProvisioningSASContainerPair other)
	{
		if (other != null && Primary.Equals(other.Primary))
		{
			return DR.Equals(other.DR);
		}
		return false;
	}
}
