namespace System.Web.Http.Controllers;

internal static class HttpControllerDescriptorExtensions
{
	private const string AttributeRoutedPropertyKey = "MS_IsAttributeRouted";

	public static bool IsAttributeRouted(this HttpControllerDescriptor controllerDescriptor)
	{
		if (controllerDescriptor == null)
		{
			throw new ArgumentNullException("controllerDescriptor");
		}
		controllerDescriptor.Properties.TryGetValue("MS_IsAttributeRouted", out var value);
		return (value as bool?) ?? false;
	}

	public static void SetIsAttributeRouted(this HttpControllerDescriptor controllerDescriptor, bool value)
	{
		if (controllerDescriptor == null)
		{
			throw new ArgumentNullException("controllerDescriptor");
		}
		controllerDescriptor.Properties["MS_IsAttributeRouted"] = value;
	}
}
