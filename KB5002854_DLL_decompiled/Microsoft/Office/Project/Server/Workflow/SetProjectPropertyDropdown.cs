using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Office.Project.Server.Workflow;

internal sealed class SetProjectPropertyDropdown : StringConverter
{
	private List<string> m_list;

	public SetProjectPropertyDropdown()
	{
		m_list = new List<string>(4);
		m_list.Add("PROJ_NAME");
		m_list.Add("START_DATE");
		m_list.Add("FINISH_DATE");
		m_list.Add("ProjectOwnerID");
	}

	public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
	{
		return true;
	}

	public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
	{
		return new StandardValuesCollection(m_list);
	}
}
