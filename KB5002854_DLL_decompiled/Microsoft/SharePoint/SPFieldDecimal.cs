using System;
using System.Globalization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Mobile.WebControls;
using Microsoft.SharePoint.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldDecimal : SPFieldText
{
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.MobileControls.SPMobileBaseFieldControl FieldRenderingMobileControl => new Microsoft.SharePoint.MobileControls.SPMobileDecimalField();

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.UnsupportedSPType)]
	public override Microsoft.SharePoint.Mobile.WebControls.SPMobileBaseFieldControl FieldRenderingMobileWebControl => new Microsoft.SharePoint.Mobile.WebControls.SPMobileDecimalField();

	public override string JSLink
	{
		get
		{
			string jSLink = base.JSLink;
			if (!string.IsNullOrEmpty(jSLink))
			{
				return jSLink;
			}
			if (GetType() == typeof(SPFieldDecimal))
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

	internal SPFieldDecimal(SPFieldCollection fields, int index, string typeName)
		: base(fields, index, typeName)
	{
	}

	public override string GetValidatedString(object value)
	{
		if (value == null)
		{
			return string.Empty;
		}
		decimal num;
		if (value is string text)
		{
			if (text.Length == 0)
			{
				return string.Empty;
			}
			num = decimal.Parse(value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture);
		}
		else
		{
			num = (decimal)value;
		}
		return num.ToString(CultureInfo.InvariantCulture);
	}

	public override object GetFieldValue(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return null;
		}
		return decimal.Parse(value, CultureInfo.InvariantCulture);
	}

	public override string GetFieldValueAsText(object value)
	{
		if (value == null || string.IsNullOrEmpty(value.ToString()))
		{
			return string.Empty;
		}
		decimal num = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		return num.ToString(currentCulture);
	}

	internal override bool IsOperationSupported(SPDataCompOp op)
	{
		if (op != SPDataCompOp.Eq && op != SPDataCompOp.Neq && op != SPDataCompOp.Gt && op != SPDataCompOp.Lt && op != SPDataCompOp.Geq && op != SPDataCompOp.Leq && op != SPDataCompOp.IsNull)
		{
			return op == SPDataCompOp.IsNotNull;
		}
		return true;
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
		decimal num2 = (decimal)GetFieldValue(lhs);
		decimal value = (decimal)GetFieldValue(rhs);
		return num2.CompareTo(value);
	}
}
