using System.Web.UI.Design;

namespace Microsoft.Web.Design;

internal sealed class TemplateItem
{
	private int _iTemplateGroup;

	private int _iTemplate;

	internal int TemplateGroupIndex => _iTemplateGroup;

	internal int TemplateIndex => _iTemplate;

	internal bool IsTemplateGroup => _iTemplate == -1;

	internal TemplateItem(int iTemplateGroup, int iTemplate)
	{
		_iTemplateGroup = iTemplateGroup;
		_iTemplate = iTemplate;
	}

	public static bool operator ==(TemplateItem lhs, TemplateItem rhs)
	{
		if ((object)lhs == null)
		{
			return (object)rhs == null;
		}
		if ((object)rhs == null)
		{
			return false;
		}
		if (lhs._iTemplateGroup == rhs._iTemplateGroup)
		{
			return lhs._iTemplate == rhs._iTemplate;
		}
		return false;
	}

	public static bool operator !=(TemplateItem lhs, TemplateItem rhs)
	{
		return !(lhs == rhs);
	}

	public override bool Equals(object o)
	{
		if (!(o is TemplateItem))
		{
			return false;
		}
		return this == (TemplateItem)o;
	}

	public override int GetHashCode()
	{
		return _iTemplateGroup * 100 + _iTemplate;
	}

	internal string GetDisplayName(TemplateEditingUI templateDesigner)
	{
		if (_iTemplateGroup == -1)
		{
			return string.Empty;
		}
		TemplateGroupCollection templateGroups = templateDesigner.Designer.TemplateGroups;
		if (IsTemplateGroup)
		{
			return templateGroups[_iTemplateGroup].GroupName.Replace("&", string.Empty);
		}
		TemplateGroup templateGroup = templateGroups[_iTemplateGroup];
		return templateGroup.Templates[_iTemplate].Name;
	}
}
