using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

public sealed class DLPBindingTableViewerData : ITableViewerData
{
	internal const int ColumnCount = 2;

	private readonly List<TableViewerHeader> m_headers;

	private readonly List<TableViewerRow> m_rows;

	private SPPolicyStore m_PolicyStore;

	public Guid? PolicyDefinitionId { get; private set; }

	public IEnumerable<TableViewerHeader> Headers => m_headers;

	public IEnumerable<ITableViewerRow> Rows => m_rows;

	public int Columns => 2;

	public DLPBindingTableViewerData(SPPolicyStore policyStore, SPPolicyBinding policyBinding)
	{
		if (policyStore == null)
		{
			throw new ArgumentNullException("policyStore");
		}
		if (policyBinding == null)
		{
			throw new ArgumentNullException("policyBinding");
		}
		m_headers = new List<TableViewerHeader>();
		m_headers.Add(new TableViewerHeader(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyRuleNameHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
		m_headers.Add(new TableViewerHeader(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyRuleDescriptionHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
		m_headers.Add(new TableViewerHeader(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyRuleDefaultHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
		m_PolicyStore = policyStore;
		PolicyDefinitionId = null;
		m_rows = new List<TableViewerRow>();
		if (policyBinding.PolicyDefinitionConfigId != default(Guid))
		{
			PolicyDefinitionConfig policyDefinitionConfig = null;
			policyDefinitionConfig = m_PolicyStore.GetPolicyDefinition(policyBinding.PolicyDefinitionConfigId, throwIfNull: false);
			if (policyDefinitionConfig != null)
			{
				m_rows.Add(CreateRow(policyDefinitionConfig));
				PolicyDefinitionId = policyBinding.PolicyDefinitionConfigId;
			}
		}
	}

	private TableViewerRow CreateRow(PolicyDefinitionConfig policyDefinition)
	{
		return new TableViewerRow(policyDefinition.Identity.ToString(), new string[2] { policyDefinition.Name, policyDefinition.Description }, new string[2] { policyDefinition.Name, policyDefinition.Description });
	}

	public void AddRow(string id, List<string> rowData)
	{
		if (rowData == null)
		{
			throw new ArgumentNullException("rowData");
		}
		Guid policyDefinitionId = Guid.Parse(id);
		PolicyDefinitionConfig policyDefinition = m_PolicyStore.GetPolicyDefinition(policyDefinitionId);
		if (policyDefinition == null)
		{
			throw new ArgumentException(SPUtility.GetLocalizedString("$Resources:dlccore,DLPPolicyBindingPolicyDefinitionWithIdNotFound;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID) + id);
		}
		PolicyDefinitionId = policyDefinition.Identity;
		m_rows.Add(CreateRow(policyDefinition));
	}

	public void RemoveRow(string id)
	{
		Guid policyDefinitionId = Guid.Parse(id);
		m_PolicyStore.GetPolicyDefinition(policyDefinitionId);
		for (int i = 0; i < m_rows.Count; i++)
		{
			if (m_rows[i].Id == id)
			{
				m_rows.RemoveAt(i);
				PolicyDefinitionId = null;
				break;
			}
		}
	}

	public void UpdateRow(string id, List<string> rowData)
	{
	}
}
