using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public sealed class SPFeatureProperty
{
	private SPFeaturePropertyCollection m_propsParent;

	private string m_sName;

	private string m_sValue;

	public string Name => m_sName;

	public string Value
	{
		get
		{
			return m_sValue;
		}
		set
		{
			m_sValue = value;
			if (m_propsParent != null)
			{
				m_propsParent.MarkDirty();
			}
		}
	}

	internal SPFeaturePropertyCollection ParentPropertyCollection
	{
		set
		{
			m_propsParent = value;
		}
	}

	public SPFeatureProperty(string propName, string propValue)
		: this(null, propName, propValue)
	{
	}

	internal SPFeatureProperty(SPFeaturePropertyCollection propCollection, string propName, string propValue)
	{
		m_propsParent = propCollection;
		m_sName = propName;
		m_sValue = propValue;
	}
}
