using System;

namespace Microsoft.BusinessData.Runtime;

public interface ISystemPropertyValidator
{
	void ValidateLobSystemProperty(string name, ref object value, string metadataObjectName, Type metadataObjectType);

	void ValidateLobSystemInstanceProperty(string name, ref object value, string metadataObjectName, Type metadataObjectType);
}
