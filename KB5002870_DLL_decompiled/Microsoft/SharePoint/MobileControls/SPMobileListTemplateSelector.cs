using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPMobileListTemplateSelector : SPMobileTemplateSelector
{
	private bool m_WithFolder;

	public virtual string ListType
	{
		get
		{
			if (List == null)
			{
				return string.Empty;
			}
			return List.BaseTemplate.ToString();
		}
	}

	public virtual string ListTypeId
	{
		get
		{
			if (List == null)
			{
				return string.Empty;
			}
			int baseTemplate = (int)List.BaseTemplate;
			return Convert.ToString(baseTemplate, CultureInfo.InvariantCulture);
		}
	}

	public virtual string BaseType
	{
		get
		{
			if (List == null)
			{
				return string.Empty;
			}
			return List.BaseType.ToString();
		}
	}

	public virtual string BaseTypeId
	{
		get
		{
			if (List == null)
			{
				return string.Empty;
			}
			int baseType = (int)List.BaseType;
			return Convert.ToString(baseType, CultureInfo.InvariantCulture);
		}
	}

	public bool WithFolder
	{
		get
		{
			return m_WithFolder;
		}
		set
		{
			m_WithFolder = value;
		}
	}

	public override string DefaultPrefix
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			string text = base.DefaultPrefix;
			if (WithFolder)
			{
				text += "Folder";
			}
			return text;
		}
	}

	public virtual string ListTypeTemplate
	{
		get
		{
			string oldValue = "Default";
			return DefaultTemplateName.Replace(oldValue, ListType);
		}
	}

	public virtual string ListTypeIdTemplate
	{
		get
		{
			string oldValue = "Default";
			return DefaultTemplateName.Replace(oldValue, ListTypeId);
		}
	}

	public virtual string BaseTypeTemplate
	{
		get
		{
			string oldValue = "Default";
			return DefaultTemplateName.Replace(oldValue, BaseType);
		}
	}

	public virtual string BaseTypeIdTemplate
	{
		get
		{
			string oldValue = "Default";
			return DefaultTemplateName.Replace(oldValue, BaseTypeId);
		}
	}

	public override string TemplateName
	{
		get
		{
			string result = DefaultTemplateName;
			if (SPMobileUtility.IsValidTemplateName(ListTypeTemplate))
			{
				result = ListTypeTemplate;
			}
			else if (SPMobileUtility.IsValidTemplateName(ListTypeIdTemplate))
			{
				result = ListTypeIdTemplate;
			}
			else if (SPMobileUtility.IsValidTemplateName(BaseTypeTemplate))
			{
				result = BaseTypeTemplate;
			}
			else if (SPMobileUtility.IsValidTemplateName(BaseTypeIdTemplate))
			{
				result = BaseTypeIdTemplate;
			}
			return result;
		}
	}
}
