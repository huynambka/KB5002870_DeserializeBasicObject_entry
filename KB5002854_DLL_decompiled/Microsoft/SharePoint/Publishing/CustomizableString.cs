using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[ClientCallableType(ServerTypeId = "13EBB0D0-559A-4248-BA69-C57D5FABF4C4", ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
[DebuggerDisplay("{DebugText}")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class CustomizableString
{
	private readonly ICustomizableStringOwner owner;

	private readonly Enum property;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string Value
	{
		get
		{
			string customValue = owner.GetCustomValue(property);
			if (customValue == null)
			{
				return DefaultValue;
			}
			return customValue;
		}
		set
		{
			CommonUtilities.ConfirmNotNull(value, "value");
			owner.SetCustomValue(property, value);
		}
	}

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public string DefaultValue => owner.GetDefaultValue(property) ?? string.Empty;

	[ClientCallable(ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public bool UsesDefaultValue
	{
		get
		{
			string customValue = owner.GetCustomValue(property);
			return customValue == null;
		}
		set
		{
			if (value)
			{
				owner.SetCustomValue(property, null);
			}
			else
			{
				owner.SetCustomValue(property, DefaultValue);
			}
		}
	}

	internal string CustomValue
	{
		get
		{
			return owner.GetCustomValue(property);
		}
		set
		{
			owner.SetCustomValue(property, value);
		}
	}

	private string DebugText
	{
		get
		{
			string value = Value;
			string text = ((value == null) ? "(null)" : ("\"" + value + "\""));
			return text + (UsesDefaultValue ? " (default)" : " (customized)");
		}
	}

	internal CustomizableString(ICustomizableStringOwner owner, Enum property)
	{
		this.owner = owner;
		this.property = property;
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override bool Equals(object obj)
	{
		return Equals(obj as CustomizableString);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public bool Equals(CustomizableString cstring)
	{
		return Equals(this, cstring);
	}

	private static bool Equals(CustomizableString x, CustomizableString y)
	{
		if (object.ReferenceEquals(x, null) && object.ReferenceEquals(y, null))
		{
			return true;
		}
		if (object.ReferenceEquals(x, null) || object.ReferenceEquals(y, null))
		{
			return false;
		}
		throw new NotSupportedException();
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(CustomizableString x, CustomizableString y)
	{
		return Equals(x, y);
	}

	public static bool operator !=(CustomizableString x, CustomizableString y)
	{
		return !Equals(x, y);
	}

	[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
	public override string ToString()
	{
		return Value;
	}
}
