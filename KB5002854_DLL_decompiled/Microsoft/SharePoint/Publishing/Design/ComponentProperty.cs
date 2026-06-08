using System;
using System.ComponentModel;
using System.Reflection;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Design;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class ComponentProperty
{
	internal const string NewValues = "1";

	internal const string ExistingValues = "2";

	private PropertyDescriptor propertyDescriptor;

	private string name;

	private PropertyGridRowType gridRowType;

	private Control control;

	private bool isCustomValue;

	private object overrideValue;

	internal PropertyGridRowType GridRowType => gridRowType;

	internal bool IsCustomValue
	{
		get
		{
			return isCustomValue;
		}
		set
		{
			isCustomValue = value;
		}
	}

	internal bool HasSnippetValue { get; set; }

	internal string Name
	{
		get
		{
			if (name != null)
			{
				return name;
			}
			return propertyDescriptor.DisplayName;
		}
	}

	internal string PropertyIdentifier => string.Concat(control.GetType(), ":", Name);

	internal PropertyDescriptor PropertyDescriptor => propertyDescriptor;

	internal object Value
	{
		get
		{
			if (overrideValue != null)
			{
				return overrideValue;
			}
			if (control != null && propertyDescriptor != null && TryGetValue(out var value))
			{
				return value;
			}
			return null;
		}
		set
		{
			overrideValue = value;
		}
	}

	internal Control Control => control;

	internal Type PropertyType
	{
		get
		{
			if (control != null && propertyDescriptor != null)
			{
				TryGetValue(out var value);
				if (value != null)
				{
					Type type = value.GetType();
					if (type.IsEnum)
					{
						try
						{
							type.GetEnumNames();
						}
						catch (ArgumentException)
						{
							return null;
						}
						return typeof(Enum);
					}
					return type;
				}
			}
			return null;
		}
	}

	internal ComponentProperty(Control control, PropertyDescriptor propDesc)
	{
		propertyDescriptor = propDesc;
		gridRowType = PropertyGridRowType.Element;
		this.control = control;
	}

	internal ComponentProperty(string groupName)
	{
		name = groupName;
		gridRowType = PropertyGridRowType.Header;
	}

	private bool TryGetValue(out object value)
	{
		value = null;
		try
		{
			value = propertyDescriptor.GetValue(control);
		}
		catch (NullReferenceException ex)
		{
			ULS.SendTraceTag(1451857u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ComponentProperty.Value: Null reference exception:'{0}'", ex.Message);
			return false;
		}
		catch (TargetInvocationException ex2)
		{
			ULS.SendTraceTag(1451858u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "ComponentProperty.Value: Target Invocation Exception:'{0}'", ex2.Message);
			return false;
		}
		return true;
	}
}
