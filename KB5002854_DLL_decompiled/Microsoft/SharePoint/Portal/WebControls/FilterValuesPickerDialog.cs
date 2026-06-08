using System;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.Server.Internal.Resources;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class FilterValuesPickerDialog : Page
{
	protected PlaceHolder FilterControlPlaceHolder;

	private FilterValuesPickerUIBase pickerUI;

	public bool IsIE55Plus
	{
		get
		{
			HttpBrowserCapabilities browser = Page.Request.Browser;
			if (browser.Type.IndexOf("IE", StringComparison.Ordinal) >= 0 && browser.Win32 && (browser.MajorVersion >= 6 || (browser.MajorVersion >= 5 && browser.MinorVersion >= 0.5)))
			{
				return true;
			}
			return false;
		}
	}

	public Button OkButton => ((DialogMaster)base.Master).OkButton;

	protected override void CreateChildControls()
	{
		base.CreateChildControls();
		SPPageContentManager.RegisterHiddenField((Page)this, "ContextHiddenField", SPRequestParameterUtility.GetValue<string>(base.Request, "ContextHiddenField", (SPRequestParameterSource)1));
		SPPageContentManager.RegisterHiddenField((Page)this, "PreSelectedValuesHiddenField", SPRequestParameterUtility.GetValue<string>(base.Request, "PreSelectedValuesHiddenField", (SPRequestParameterSource)1));
		if (!base.IsPostBack)
		{
			string text = "\r\nvar args = window.dialogArguments;\r\ndocument.getElementById('ContextHiddenField').value = args[0];\r\ndocument.getElementById('PreSelectedValuesHiddenField').value = args[1];\r\nsetTimeout('document.forms[0].submit()',0);\r\n";
			SPPageContentManager.RegisterStartupScript((Page)this, GetType(), "LoadPickerContext", text);
			FilterControlPlaceHolder.Controls.Add(new LiteralControl(SPHttpUtility.HtmlEncode(StringResourceManager.GetString(LocStringId.Filters_PickerDialogLoading))));
			return;
		}
		string value = SPRequestParameterUtility.GetValue<string>(base.Request, "PickerUIType");
		Type typeFromAssembly = GetTypeFromAssembly(value, throwOnError: true, ignoreCase: false);
		if (!typeFromAssembly.IsSubclassOf(typeof(FilterValuesPickerUIBase)))
		{
			throw new SecurityException();
		}
		pickerUI = (FilterValuesPickerUIBase)Activator.CreateInstance(typeFromAssembly);
		FilterControlPlaceHolder.Controls.Add(pickerUI);
	}

	protected override void OnLoad(EventArgs e)
	{
		EnsureChildControls();
		if (pickerUI != null)
		{
			string configXml = SPHttpUtility.UrlKeyValueDecode(SPRequestParameterUtility.GetValue<string>(base.Request, "contextHiddenField", (SPRequestParameterSource)1));
			pickerUI.DeserializeConfiguration(configXml);
			string str = SPHttpUtility.UrlKeyValueDecode(SPRequestParameterUtility.GetValue<string>(base.Request, "PreSelectedValuesHiddenField", (SPRequestParameterSource)1));
			FilterValuePair[] array = FilterValues.StringToPairs(str);
			if (array != null)
			{
				FilterValuePair[] array2 = array;
				foreach (FilterValuePair item in array2)
				{
					pickerUI.PreSelectedItems.Add(item);
				}
			}
			string onClientClick = "var ret =" + pickerUI.GetSelectionScriptReference() + ";\r\n                     setModalDialogReturnValue(parent.window, ret);\r\n                     parent.window.close();return false";
			OkButton.UseSubmitBehavior = false;
			OkButton.OnClientClick = onClientClick;
			OkButton.Enabled = true;
		}
		else
		{
			OkButton.Enabled = false;
		}
		base.OnLoad(e);
	}

	private static int CommaIndexInTypeName(string typeName)
	{
		int num = typeName.LastIndexOf(',');
		if (num < 0)
		{
			return -1;
		}
		int num2 = typeName.LastIndexOf(']');
		if (num2 > num)
		{
			return -1;
		}
		return typeName.IndexOf(',', checked(num2 + 1));
	}

	private static Type GetTypeFromAssembly(string typeName, bool throwOnError, bool ignoreCase)
	{
		if (!string.IsNullOrEmpty(typeName))
		{
			int num = CommaIndexInTypeName(typeName);
			if (-1 != num)
			{
				Type result = null;
				Assembly assembly = null;
				try
				{
					assembly = Assembly.Load(typeName.Substring(checked(num + 1)));
				}
				catch
				{
					if (throwOnError)
					{
						throw;
					}
				}
				if (null != assembly)
				{
					result = assembly.GetType(typeName.Substring(0, num), throwOnError, ignoreCase);
				}
				return result;
			}
			for (int i = 0; i < typeName.Length; i++)
			{
				switch (typeName[i])
				{
				case '<':
				case '>':
				case '[':
				case ']':
					if (throwOnError)
					{
						throw new ArgumentException(StringResourceManager.GetString(LocStringId.Filters_TypeLoadException));
					}
					return null;
				}
			}
		}
		return Type.GetType(typeName, throwOnError, ignoreCase);
	}
}
