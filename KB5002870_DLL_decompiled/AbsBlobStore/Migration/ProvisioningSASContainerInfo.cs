using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AbsBlobStore.Migration;

public class ProvisioningSASContainerInfo : IEquatable<ProvisioningSASContainerInfo>
{
	public Dictionary<ProvisionedPermissionType, Uri> Credentials { get; private set; }

	public Uri SASReadUri { get; private set; }

	public string ProvAccountName { get; private set; }

	public ProvisioningSASContainerInfo(Dictionary<ProvisionedPermissionType, Uri> credentials)
	{
		Credentials = credentials;
		Uri value = null;
		Credentials.TryGetValue(ProvisionedPermissionType.SASRead, out value);
		if (value == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not find credential for {0}", new object[1] { ProvisionedPermissionType.SASRead }));
		}
		SASReadUri = new Uri(value.GetLeftPart(UriPartial.Path));
		Uri value2 = null;
		Credentials.TryGetValue(ProvisionedPermissionType.ResourceCreation, out value2);
		if (value2 == null)
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not find credential for {0}", new object[1] { ProvisionedPermissionType.ResourceCreation }));
		}
		ProvAccountName = value2.GetAccountName();
	}

	public bool Equals(ProvisioningSASContainerInfo other)
	{
		if (other != null && SASReadUri == other.SASReadUri && ProvAccountName == other.ProvAccountName)
		{
			if (Credentials != null || other.Credentials != null)
			{
				return Credentials.SequenceEqual(other.Credentials);
			}
			return true;
		}
		return false;
	}
}
