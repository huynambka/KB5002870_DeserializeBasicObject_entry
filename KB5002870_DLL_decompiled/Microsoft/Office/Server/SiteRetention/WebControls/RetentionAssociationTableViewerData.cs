using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.SiteRetention.WebControls;

public class RetentionAssociationTableViewerData : ITableViewerData
{
	internal const int ColumnCount = 3;

	private const int DefaultColIndex = 2;

	private readonly List<TableViewerHeader> m_headers;

	private readonly List<TableViewerRow> m_rows;

	private SPPolicyStore m_PolicyStore;

	public List<Guid> PolicyDefinitionIds { get; private set; }

	public Guid? DefaultPolicyDefinitionId { get; private set; }

	public IEnumerable<TableViewerHeader> Headers => m_headers;

	public IEnumerable<ITableViewerRow> Rows => m_rows;

	public int Columns => 3;

	public RetentionAssociationTableViewerData(SPPolicyStore policyStore, SPPolicyAssociation policyAssociation)
	{
		if (policyStore == null)
		{
			throw new ArgumentNullException("policyStore");
		}
		if (policyAssociation == null)
		{
			throw new ArgumentNullException("policyAssociation");
		}
		m_headers = new List<TableViewerHeader>();
		m_headers.Add(new TableViewerHeader(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyRuleNameHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
		m_headers.Add(new TableViewerHeader(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyRuleDescriptionHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
		m_headers.Add(new TableViewerHeader(SPUtility.GetLocalizedString("$Resources:dlccore,RetentionPolicyRuleDefaultHeader;", (string)null, (uint)CultureInfo.CurrentUICulture.LCID)));
		PolicyDefinitionIds = new List<Guid>();
		DefaultPolicyDefinitionId = policyAssociation.DefaultPolicyDefinitionConfigId;
		m_PolicyStore = policyStore;
		m_rows = new List<TableViewerRow>();
		foreach (Guid item in policyAssociation.PolicyDefinitionConfigIds ?? ((IEnumerable<Guid>)new Guid[0]))
		{
			PolicyDefinitionConfig policyDefinitionConfig = null;
			policyDefinitionConfig = m_PolicyStore.GetPolicyDefinition(item, throwIfNull: false);
			if (policyDefinitionConfig != null)
			{
				m_rows.Add(CreateRow(policyDefinitionConfig));
				PolicyDefinitionIds.Add(item);
			}
		}
	}

	private TableViewerRow CreateRow(PolicyDefinitionConfig policyDefinition)
	{
		Guid identity = policyDefinition.Identity;
		Guid? defaultPolicyDefinitionId = DefaultPolicyDefinitionId;
		bool flag = identity == defaultPolicyDefinitionId;
		return new TableViewerRow(policyDefinition.Identity.ToString(), new string[3]
		{
			policyDefinition.Name,
			policyDefinition.Description,
			flag.ToString()
		}, new string[3]
		{
			policyDefinition.Name,
			policyDefinition.Description,
			flag ? RetentionTableViewerData.YesText : RetentionTableViewerData.NoText
		});
	}

	public void AddRow(string id, List<string> rowData)
	{
		if (rowData == null)
		{
			throw new ArgumentNullException("rowData");
		}
		if (!Guid.TryParse(id, out var result))
		{
			throw new ArgumentException("id is not valid guid");
		}
		if (!bool.TryParse(rowData[2], out var result2))
		{
			throw new ArgumentException("true or false is expected in column: " + 2);
		}
		PolicyDefinitionConfig policyDefinition = m_PolicyStore.GetPolicyDefinition(result);
		if (policyDefinition == null)
		{
			throw new ArgumentException("Policy definition with such id not found: " + id);
		}
		PolicyDefinitionIds.Add(policyDefinition.Identity);
		if (result2)
		{
			DefaultPolicyDefinitionId = result;
		}
		m_rows.Add(CreateRow(policyDefinition));
	}

	public void RemoveRow(string id)
	{
		if (!Guid.TryParse(id, out var result))
		{
			throw new ArgumentException("id is not valid guid");
		}
		PolicyDefinitionConfig policyDefinition = m_PolicyStore.GetPolicyDefinition(result);
		for (int i = 0; i < m_rows.Count; i++)
		{
			if (m_rows[i].Id == id)
			{
				m_rows.RemoveAt(i);
				break;
			}
		}
		PolicyDefinitionIds.Remove(policyDefinition.Identity);
	}

	public void UpdateRow(string id, List<string> rowData)
	{
		if (rowData == null)
		{
			throw new ArgumentNullException("rowData");
		}
		if (!Guid.TryParse(id, out var result))
		{
			throw new ArgumentException("id is not valid guid");
		}
		int num = m_rows.FindIndex((TableViewerRow r) => r.Id == id);
		if (num < 0)
		{
			throw new ArgumentException("cannot update row with such id, not found: " + id);
		}
		TableViewerRow tableViewerRow = m_rows[num];
		List<string> list = new List<string>(tableViewerRow.Data);
		if (list[2] != rowData[2])
		{
			List<string> list2 = new List<string>(tableViewerRow.DisplayValues);
			if (!bool.TryParse(rowData[2], out var result2))
			{
				throw new ArgumentException("true or false is expected in column: " + 2);
			}
			if (result2)
			{
				DefaultPolicyDefinitionId = result;
				list[2] = true.ToString();
				list2[2] = RetentionTableViewerData.YesText;
			}
			else
			{
				DefaultPolicyDefinitionId = null;
				list[2] = false.ToString();
				list2[2] = RetentionTableViewerData.NoText;
			}
			m_rows[num] = new TableViewerRow(tableViewerRow.Id, list, list2);
		}
	}
}
