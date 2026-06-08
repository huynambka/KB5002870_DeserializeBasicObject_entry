using System;
using System.Security.Permissions;
using System.Xml;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "Form", FactoryType = typeof(SPObjectFactory), ObjectUrlPathPropertyName = "Microsoft.SharePoint.SPObjectUrlPath.GetUrlPath", ObjectIdentityPropertyName = "CanonicalId", ServerTypeId = "{50aaca3c-fa54-47d2-b946-a2839ee956a9}", SampleUrl = "{apiroot}/web/lists({listid})/forms({formid})")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPForm
{
	private SPFormCollection m_Forms;

	private XmlNode m_node;

	private static Guid s_gServerRelPath = new Guid("{e53dbe7d-1dc5-4eb0-9b36-e7d59d2a440e}");

	internal SPFormCollection Forms => m_Forms;

	public SPList ParentList => m_Forms.List;

	public string Url
	{
		get
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(m_node, "Url");
			if (SPUtility.StsStartsWith(namedStringItem, "_layouts/"))
			{
				return namedStringItem;
			}
			return SPUtility.ConvertToServiceRelUrl(SPGlobal.GetNamedStringItem(m_node, "Url"), ParentList.ParentWebUrl);
		}
	}

	[ClientCallable(Name = "ResourcePath", IsBeta = true)]
	public SPResourcePath Path => SPResourcePath.FromDecodedUrl(Url);

	public string MobileUrl
	{
		get
		{
			string text = SPGlobal.GetNamedStringItem(m_node, "MobileUrl");
			if (string.IsNullOrEmpty(text))
			{
				switch (Type)
				{
				case PAGETYPE.PAGE_NEWFORM:
					text = SPMobileUtility.GetAppRootDirName() + SPMobileUtility.GetNewFormFileNameForVersion(SPUtility.ContextCompatibilityLevel);
					break;
				case PAGETYPE.PAGE_EDITFORM:
					text = SPMobileUtility.GetAppRootDirName() + SPMobileUtility.GetEditFormFileNameForVersion(SPUtility.ContextCompatibilityLevel);
					break;
				case PAGETYPE.PAGE_DISPLAYFORM:
					text = SPMobileUtility.GetAppRootDirName() + SPMobileUtility.GetDispFormFileNameForVersion(SPUtility.ContextCompatibilityLevel);
					break;
				}
			}
			else if (!SPUtility.StsStartsWith(text, "_layouts/"))
			{
				return SPUtility.ConvertToServiceRelUrl(text, ParentList.ParentWebUrl);
			}
			return text;
		}
	}

	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.ServerRelativeUrl)]
	[ClientCallable]
	public string ServerRelativeUrl
	{
		get
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(m_node, "Url");
			if (SPUtility.StsStartsWith(namedStringItem, "_layouts/"))
			{
				return ParentList.Lists.Web.Url + "/" + namedStringItem;
			}
			return namedStringItem;
		}
	}

	internal SPResourcePath ServerRelativePath
	{
		get
		{
			if (SPKillSwitch.IsActivated(s_gServerRelPath, "09/08/2016", "SPForm.ServerRelativePath"))
			{
				return SPResourcePath.FromNonCanonicalUrl(ServerRelativeUrl);
			}
			return SPResourcePath.FromDecodedUrlUnsafe(ServerRelativeUrl);
		}
	}

	[ClientCallable(Name = "Id")]
	[ClientCallableConstraint(Type = ClientCallableConstraintType.NotEmpty)]
	public Guid ID => new Guid(SPGlobal.GetNamedStringItem(m_node, "Name"));

	internal string CanonicalId => SPObjectFactory.GetFormCanonicalId(this);

	[ClientCallable(Name = "FormType")]
	public PAGETYPE Type
	{
		get
		{
			string namedStringItem = SPGlobal.GetNamedStringItem(m_node, "Type");
			return SPFormCollection.FormString2Type(namedStringItem);
		}
	}

	internal bool UseLegacyForm => SPGlobal.GetNamedBoolItem(m_node, "UseLegacyForm");

	public string ToolbarTemplateName => SPGlobal.GetNamedStringItem(m_node, "ToolbarTemplate");

	public string TemplateName
	{
		get
		{
			string text = SPGlobal.GetNamedStringItem(m_node, "Template");
			if (string.IsNullOrEmpty(text))
			{
				text = Forms.List.BaseType switch
				{
					SPBaseType.DocumentLibrary => "DocumentLibraryForm", 
					SPBaseType.Survey => (Type != PAGETYPE.PAGE_DISPLAYFORM) ? "SurveyForm" : "ListForm", 
					_ => "ListForm", 
				};
			}
			return text;
		}
	}

	public string JSLink
	{
		get
		{
			return SPGlobal.GetNamedStringItem(m_node, "JSLink");
		}
		set
		{
			SPGlobal.SetNamedStringItem(m_node.OwnerDocument, m_node, "JSLink", value);
		}
	}

	public string SchemaXml
	{
		get
		{
			SPFormCollection sPFormCollection = new SPFormCollection(ParentList);
			return sPFormCollection[Type].m_node.OuterXml;
		}
	}

	internal SPForm(SPFormCollection forms, XmlNode node)
	{
		m_Forms = forms;
		m_node = node;
	}
}
