using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Workflow;

internal sealed class CompareProjectPropertyDropDown : StringConverter
{
	private List<string> m_list;

	public CompareProjectPropertyDropDown()
	{
		m_list = new List<string>(11);
		m_list.Add(ProjectPropertyIntrinsicField.Name);
		m_list.Add(ProjectPropertyIntrinsicField.CreatedDate);
		m_list.Add(ProjectPropertyIntrinsicField.ProjectType);
		m_list.Add(ProjectPropertyIntrinsicField.LastPublishedDate);
		m_list.Add(ProjectPropertyIntrinsicField.StartDate);
		m_list.Add(ProjectPropertyIntrinsicField.FinishDate);
		m_list.Add(ProjectPropertyIntrinsicField.Owner);
		m_list.Add(ProjectPropertyIntrinsicField.PercentComplete);
		m_list.Add(ProjectPropertyIntrinsicField.OptimizerDecision);
		m_list.Add(ProjectPropertyIntrinsicField.PlannerDecision);
		m_list.Add(ProjectPropertyIntrinsicField.ApprovedStart);
		m_list.Add(ProjectPropertyIntrinsicField.ApprovedEnd);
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
