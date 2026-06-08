using System;
using System.Security.Permissions;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Publishing.Navigation;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal class XElementPropertyBagAccessor : PropertyBagAccessor
{
	private readonly XElement element;

	protected XElementPropertyBagAccessor(XElement element)
	{
		if (element == null)
		{
			throw new ArgumentNullException("element");
		}
		this.element = element;
	}

	public static XElementPropertyBagAccessor Create(XElement element)
	{
		if (element == null)
		{
			return null;
		}
		return new XElementPropertyBagAccessor(element);
	}

	protected override string GetLineInfo()
	{
		return NavigationHelpers.FormatLineInfo(element);
	}

	protected override string GetStringCore(string propertyNamec)
	{
		CommonUtilities.ConfirmNotNull(propertyNamec, "propertyName");
		return element.Attribute(propertyNamec)?.Value;
	}

	protected override bool SetStringCore(string propertyNamec, string value)
	{
		CommonUtilities.ConfirmNotNull(propertyNamec, "propertyName");
		string text = GetString(propertyNamec);
		if (text == value)
		{
			return false;
		}
		if (value == null)
		{
			element.Attributes(propertyNamec).Remove();
		}
		else
		{
			element.Add(new XAttribute(propertyNamec, value));
		}
		return true;
	}
}
