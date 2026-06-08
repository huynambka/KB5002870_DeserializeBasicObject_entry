using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldBoolean : SPField
{
	public string JumpToYesField
	{
		get
		{
			return GetFieldAttributeValue("JumpToYes");
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				SetFieldAttributeValue("JumpToYes", value);
			}
			else
			{
				RemoveFieldAttributeValue("JumpToYes");
			}
		}
	}

	public string JumpToNoField
	{
		get
		{
			return GetFieldAttributeValue("JumpToNo");
		}
		set
		{
			if (!string.IsNullOrEmpty(value))
			{
				SetFieldAttributeValue("JumpToNo", value);
			}
			else
			{
				RemoveFieldAttributeValue("JumpToNo");
			}
		}
	}

	public override Type FieldValueType => typeof(bool);

	public override object PreviewValueTyped => true;

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override BaseFieldControl FieldRenderingControl
	{
		get
		{
			BaseFieldControl baseFieldControl = new BooleanField();
			baseFieldControl.FieldName = base.InternalName;
			return baseFieldControl;
		}
	}

	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileBooleanField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileBooleanField();

	public override object DefaultValueTyped
	{
		get
		{
			if ((string)base.DefaultValueTyped == "1")
			{
				return true;
			}
			return false;
		}
	}

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			if (GetType() == typeof(SPFieldBoolean))
			{
				return "clienttemplates.js";
			}
			return string.Empty;
		}
		set
		{
			base.JSLink = value;
		}
	}

	public SPFieldBoolean(SPFieldCollection fields, string fieldName)
		: base(fields, fieldName)
	{
	}

	public SPFieldBoolean(SPFieldCollection fields, string typeName, string displayName)
		: base(fields, typeName, displayName)
	{
	}

	internal SPFieldBoolean(SPFieldCollection fields, int index)
		: base(fields, index)
	{
	}

	internal SPFieldBoolean(SPFieldCollection fields, int index, string typeName)
		: base(fields, index, typeName)
	{
	}

	public override object GetFieldValue(string value)
	{
		return SPField.GetBoolValueFromString(value, base.Fields.Web.UICulture.LCID);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		bool flag = false;
		flag = ((!(value is bool)) ? ((bool)GetFieldValue(value as string)) : ((bool)value));
		return GetFieldValueAsText(flag);
	}

	public static string GetFieldValueAsText(bool data)
	{
		if (!data)
		{
			return SPResource.GetString(CultureInfo.CurrentUICulture, "YesNoFieldNo");
		}
		return SPResource.GetString(CultureInfo.CurrentUICulture, "YesNoFieldYes");
	}

	public static string GetFieldValueAsHtml(bool data)
	{
		return SPHttpUtility.HtmlEncode(GetFieldValueAsText(data));
	}

	public override object GetFieldValueForClientRender(SPItem item, SPControlMode mode)
	{
		if (item == null || mode == SPControlMode.Invalid)
		{
			return string.Empty;
		}
		object obj;
		switch (mode)
		{
		case SPControlMode.Display:
		{
			string fieldValueAsHtml = GetFieldValueAsHtml(item[base.InternalName]);
			if (!string.IsNullOrEmpty(fieldValueAsHtml))
			{
				return fieldValueAsHtml;
			}
			return string.Empty;
		}
		default:
			obj = item[base.InternalName];
			break;
		case SPControlMode.New:
			obj = DefaultValueTyped;
			break;
		}
		object obj2 = obj;
		if (obj2 is bool)
		{
			if (!(bool)obj2)
			{
				return "0";
			}
			return "1";
		}
		if (!(bool)GetFieldValue(obj2 as string))
		{
			return "0";
		}
		return "1";
	}

	internal override int Compare(string lhs, string rhs, params object[] argsRest)
	{
		int num = 0;
		if (string.IsNullOrEmpty(lhs) || string.IsNullOrEmpty(rhs))
		{
			if (!string.IsNullOrEmpty(lhs))
			{
				return 1;
			}
			if (!string.IsNullOrEmpty(rhs))
			{
				return -1;
			}
			return 0;
		}
		bool flag = (bool)GetFieldValue(lhs);
		bool value = (bool)GetFieldValue(rhs);
		return flag.CompareTo(value);
	}

	internal override bool IsOperationSupported(SPDataCompOp op)
	{
		if (op != SPDataCompOp.Eq && op != SPDataCompOp.Neq && op != SPDataCompOp.IsNull)
		{
			return op == SPDataCompOp.IsNotNull;
		}
		return true;
	}
}
