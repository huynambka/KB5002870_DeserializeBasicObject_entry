namespace System.Web.Http.Controllers;

internal static class HttpActionDescriptorExtensions
{
	private const string AttributeRoutedPropertyKey = "MS_IsAttributeRouted";

	public static bool IsAttributeRouted(this HttpActionDescriptor actionDescriptor)
	{
		if (actionDescriptor == null)
		{
			throw new ArgumentNullException("actionDescriptor");
		}
		actionDescriptor.Properties.TryGetValue("MS_IsAttributeRouted", out var value);
		return (value as bool?) ?? false;
	}

	public static void SetIsAttributeRouted(this HttpActionDescriptor actionDescriptor, bool value)
	{
		if (actionDescriptor == null)
		{
			throw new ArgumentNullException("actionDescriptor");
		}
		actionDescriptor.Properties["MS_IsAttributeRouted"] = value;
	}
}
