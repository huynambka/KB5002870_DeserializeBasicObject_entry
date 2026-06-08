using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPUserCodeProperty
{
	private string m_name;

	private string m_value;

	private bool m_validated;

	private PersonalizableAttribute m_personalizableAttribute;

	private bool m_managedLinkFixup;

	private bool m_managedLinkConvertServerLinksToRelative;

	private bool? m_requiresDeisngerPermission;

	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			ClearValidationFlag();
			m_name = value;
		}
	}

	public string Value
	{
		get
		{
			return m_value;
		}
		set
		{
			m_value = value;
		}
	}

	internal bool Validated => m_validated;

	internal bool IsSensitive => m_personalizableAttribute.IsSensitive;

	internal PersonalizableAttribute PersonalizableAttribute => m_personalizableAttribute;

	internal bool ManagedLinkFixup => m_managedLinkFixup;

	internal bool ManagedLinkConvertServerLinksToRelative => m_managedLinkConvertServerLinksToRelative;

	internal bool? RequiresDesignerPermissionAttribute => m_requiresDeisngerPermission;

	public SPUserCodeProperty()
	{
	}

	internal SPUserCodeProperty(string name, string value, bool validated, PersonalizableAttribute personalizableAttribute, bool managedLinkFixup, bool managedLinkConvertServerLinksToRelative, bool? requiresDesignerPermission)
	{
		m_name = name;
		m_value = value;
		m_validated = validated;
		m_personalizableAttribute = personalizableAttribute;
		m_managedLinkFixup = managedLinkFixup;
		m_managedLinkConvertServerLinksToRelative = managedLinkConvertServerLinksToRelative;
		m_requiresDeisngerPermission = requiresDesignerPermission;
	}

	internal void SetPropertyMetaData(SPUserCodeProperty metaDataProperty)
	{
		m_validated = metaDataProperty.m_validated;
		m_personalizableAttribute = metaDataProperty.m_personalizableAttribute;
		m_managedLinkFixup = metaDataProperty.m_managedLinkFixup;
		m_managedLinkConvertServerLinksToRelative = metaDataProperty.m_managedLinkConvertServerLinksToRelative;
		m_requiresDeisngerPermission = metaDataProperty.m_requiresDeisngerPermission;
	}

	internal void ClearValidationFlag()
	{
		m_validated = false;
	}
}
