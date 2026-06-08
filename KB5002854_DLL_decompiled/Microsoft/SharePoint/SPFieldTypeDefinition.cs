using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPFieldTypeDefinition
{
	private string m_typeName;

	private string m_typeDisplayName;

	private string m_typeShortDescription;

	private string m_baseRenderingTypeName;

	private string m_fieldTypeClass;

	private string m_fieldEditorUserControl;

	private string m_propertySchema;

	private int m_typeInfoFlag;

	public string TypeName => m_typeName;

	public string TypeDisplayName => m_typeDisplayName;

	public string TypeShortDescription => m_typeShortDescription;

	public string BaseRenderingTypeName => m_baseRenderingTypeName;

	public string FieldTypeClass => m_fieldTypeClass;

	public string FieldEditorUserControl => m_fieldEditorUserControl;

	public string PropertySchema => m_propertySchema;

	public bool Sortable
	{
		get
		{
			if ((m_typeInfoFlag & 1) == 0)
			{
				return false;
			}
			return true;
		}
	}

	public bool Filterable
	{
		get
		{
			if ((m_typeInfoFlag & 2) == 0)
			{
				return false;
			}
			return true;
		}
	}

	public bool UserCreatable
	{
		get
		{
			if ((m_typeInfoFlag & 4) == 0)
			{
				return false;
			}
			return true;
		}
	}

	public bool ShowOnListCreate
	{
		get
		{
			if ((m_typeInfoFlag & 8) == 0)
			{
				return false;
			}
			return true;
		}
	}

	public bool ShowOnDocumentLibraryCreate
	{
		get
		{
			if ((m_typeInfoFlag & 0x10) == 0)
			{
				return false;
			}
			return true;
		}
	}

	public bool ShowOnSurveyCreate
	{
		get
		{
			if ((m_typeInfoFlag & 0x20) == 0)
			{
				return false;
			}
			return true;
		}
	}

	public bool ShowOnColumnTemplateCreate
	{
		get
		{
			if ((m_typeInfoFlag & 0x40) == 0)
			{
				return false;
			}
			return true;
		}
	}

	public bool AllowBaseTypeRendering
	{
		get
		{
			if ((m_typeInfoFlag & 0x80) == 0)
			{
				return false;
			}
			return true;
		}
	}

	internal SPFieldTypeDefinition(string typeName, string typeDisplayName, string typeShortDescription, string baseRenderingTypeName, string fieldTypeClass, string fieldEditorUserControl, string propertySchema, int typeInfoFlag)
	{
		m_typeName = typeName;
		m_typeDisplayName = typeDisplayName;
		m_typeShortDescription = typeShortDescription;
		m_baseRenderingTypeName = baseRenderingTypeName;
		m_fieldTypeClass = fieldTypeClass;
		m_fieldEditorUserControl = fieldEditorUserControl;
		m_propertySchema = propertySchema;
		m_typeInfoFlag = typeInfoFlag;
	}
}
