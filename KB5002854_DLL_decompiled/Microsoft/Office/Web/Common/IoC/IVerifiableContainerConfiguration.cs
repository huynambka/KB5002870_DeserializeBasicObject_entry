using System;

namespace Microsoft.Office.Web.Common.IoC;

public interface IVerifiableContainerConfiguration : IContainerConfiguration
{
	Type[] RequiredTypes { get; }
}
