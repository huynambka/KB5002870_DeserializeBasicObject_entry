namespace Microsoft.Office.Web.Common.IoC;

internal interface IContainerRegistrationInternal
{
	bool IsSingleton { get; }

	object Instance { get; }

	object InternalCreate();
}
