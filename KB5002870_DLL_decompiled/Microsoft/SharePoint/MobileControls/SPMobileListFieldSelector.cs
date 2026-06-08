using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPMobileListFieldSelector : SPMobileListTemplateSelector
{
	public override string DefaultPrefix
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return "MobileCustomListField";
		}
	}

	public string FieldType
	{
		get
		{
			if (Field == null)
			{
				return string.Empty;
			}
			return Field.TypeAsString;
		}
	}

	public string FieldTypeId
	{
		get
		{
			if (Field == null)
			{
				return string.Empty;
			}
			int type = (int)Field.Type;
			return Convert.ToString(type, CultureInfo.InvariantCulture);
		}
	}

	public string InternalName
	{
		get
		{
			if (Field == null)
			{
				return string.Empty;
			}
			return Field.InternalName;
		}
	}

	public override string DefaultTemplateName => "MobileDefaultListField";

	public override string TemplateName
	{
		get
		{
			if (!string.IsNullOrEmpty(ListType) && !string.IsNullOrEmpty(FieldType) && !string.IsNullOrEmpty(InternalName))
			{
				string elementSeparator = ElementSeparator;
				string text = DefaultPrefix + elementSeparator + ListType;
				string text2 = DefaultPrefix + elementSeparator + ListTypeId;
				string text3 = text + elementSeparator + FieldType;
				string text4 = text + elementSeparator + FieldTypeId;
				string text5 = text2 + elementSeparator + FieldType;
				string text6 = text2 + elementSeparator + FieldTypeId;
				string text7 = text3 + elementSeparator + InternalName;
				string text8 = text4 + elementSeparator + InternalName;
				string text9 = text5 + elementSeparator + InternalName;
				string text10 = text6 + elementSeparator + InternalName;
				string[] array = new string[10] { text7, text8, text9, text10, text3, text4, text5, text6, text, text2 };
				string[] array2 = array;
				foreach (string text11 in array2)
				{
					if (SPControlTemplateManager.GetTemplateByName(text11) != null)
					{
						return text11;
					}
				}
				return DefaultTemplateName;
			}
			return base.TemplateName;
		}
	}
}
