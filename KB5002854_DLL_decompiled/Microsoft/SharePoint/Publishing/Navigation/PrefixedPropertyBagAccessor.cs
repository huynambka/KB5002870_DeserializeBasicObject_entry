using System.Security.Permissions;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class PrefixedPropertyBagAccessor : PropertyBagAccessor
{
	private readonly string propertyNamePrefix;

	private readonly PropertyBagAccessor accessor;

	protected PrefixedPropertyBagAccessor(PropertyBagAccessor accessor, string propertyNamePrefix)
	{
		CommonUtilities.ConfirmNotNull(accessor, "accessor");
		this.accessor = accessor;
		CommonUtilities.ConfirmNotNull(propertyNamePrefix, "propertyNamePrefix");
		this.propertyNamePrefix = propertyNamePrefix;
	}

	public static PrefixedPropertyBagAccessor Create(PropertyBagAccessor accessor, string propertyNamePrefix)
	{
		if (accessor == null)
		{
			return null;
		}
		return new PrefixedPropertyBagAccessor(accessor, propertyNamePrefix);
	}

	public string GetFullPropertyName(string propertyName)
	{
		return propertyNamePrefix + propertyName;
	}

	protected override string GetStringCore(string propertyName)
	{
		return accessor.GetString(GetFullPropertyName(propertyName));
	}

	protected override bool SetStringCore(string propertyName, string value)
	{
		return accessor.SetString(GetFullPropertyName(propertyName), value);
	}
}
