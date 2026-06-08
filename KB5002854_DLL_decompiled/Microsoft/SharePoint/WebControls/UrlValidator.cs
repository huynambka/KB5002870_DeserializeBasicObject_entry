using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class UrlValidator : InputFormCustomValidator
{
	private const string MESSAGE_PREFIX = "MessagePrefix";

	protected abstract string DefaultClientValidationFunction { get; }

	protected abstract string DefaultMessagePrefix { get; }

	public string MessagePrefix
	{
		get
		{
			return base.Attributes["MessagePrefix"];
		}
		set
		{
			base.Attributes["MessagePrefix"] = value;
		}
	}

	protected abstract int GetIndexOfIllegalChar(string text);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (string.IsNullOrEmpty(base.ClientValidationFunction))
		{
			base.ClientValidationFunction = DefaultClientValidationFunction;
		}
		if (string.IsNullOrEmpty(base.Attributes["MessagePrefix"]))
		{
			base.Attributes["MessagePrefix"] = DefaultMessagePrefix;
		}
		if (string.IsNullOrEmpty(base.ErrorMessage))
		{
			base.ErrorMessage = SPResource.GetString("UrlContainsIllegalSubstring", MessagePrefix);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override bool EvaluateIsValid()
	{
		string controlValidationValue = GetControlValidationValue(base.ControlToValidate);
		int indexOfIllegalChar = GetIndexOfIllegalChar(controlValidationValue);
		if (indexOfIllegalChar >= 0)
		{
			base.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("UrlContainsIllegalChar", MessagePrefix, controlValidationValue[indexOfIllegalChar]));
			return false;
		}
		if (UrlContainsIllegalSubstring(controlValidationValue))
		{
			base.ErrorMessage = SPHttpUtility.NoEncode(SPResource.GetString("UrlContainsIllegalSubstring", MessagePrefix));
			return false;
		}
		return true;
	}

	private static bool UrlContainsIllegalSubstring(string strWebName)
	{
		if (strWebName.IndexOf("//") < 0 && strWebName.IndexOf("/.") < 0 && strWebName.IndexOf("./") < 0 && !strWebName.StartsWith("."))
		{
			return strWebName.EndsWith(".");
		}
		return true;
	}
}
