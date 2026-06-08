using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPTabularViewUpgradeInfo
{
	private Guid? m_featureID;

	private int? m_listTemplateID;

	private int m_baseViewID;

	internal bool HasValidParameters
	{
		get
		{
			if (ValidFeatureID || ValidListTemplateID)
			{
				return ValidBaseViewID;
			}
			return false;
		}
	}

	internal bool ValidFeatureID
	{
		get
		{
			if (m_featureID.HasValue)
			{
				return m_featureID.Value != Guid.Empty;
			}
			return false;
		}
	}

	internal bool ValidListTemplateID
	{
		get
		{
			if (m_listTemplateID.HasValue)
			{
				return m_listTemplateID.Value > 0;
			}
			return false;
		}
	}

	internal bool ValidBaseViewID => m_baseViewID >= 0;

	public SPTabularViewUpgradeInfo(Guid featureID, int baseViewID)
	{
		m_featureID = featureID;
		m_listTemplateID = null;
		m_baseViewID = baseViewID;
		if (!HasValidParameters)
		{
			throw new ArgumentException();
		}
	}

	public SPTabularViewUpgradeInfo(int listTemplateID, int baseViewID)
	{
		m_featureID = null;
		m_listTemplateID = listTemplateID;
		m_baseViewID = baseViewID;
		if (!HasValidParameters)
		{
			throw new ArgumentException();
		}
	}

	public SPTabularViewUpgradeInfo(Guid featureID, int listTemplateID, int baseViewID)
	{
		m_featureID = featureID;
		m_listTemplateID = listTemplateID;
		m_baseViewID = baseViewID;
		if (!HasValidParameters)
		{
			throw new ArgumentException();
		}
	}

	internal string BuildListClause()
	{
		StringBuilder stringBuilder = null;
		if (ValidListTemplateID)
		{
			stringBuilder = new StringBuilder("AllLists.tp_ServerTemplate=");
			stringBuilder.Append(m_listTemplateID.Value.ToString(NumberFormatInfo.InvariantInfo));
		}
		else if (ValidFeatureID)
		{
			stringBuilder = new StringBuilder("AllLists.tp_FeatureId='");
			stringBuilder.Append(m_featureID.Value.ToString("D"));
			stringBuilder.Append("'");
		}
		if (stringBuilder != null)
		{
			return stringBuilder.ToString();
		}
		return string.Empty;
	}

	internal string BuildViewClause()
	{
		StringBuilder stringBuilder = new StringBuilder("AllWebParts.tp_BaseViewID=");
		stringBuilder.Append(m_baseViewID.ToString(NumberFormatInfo.InvariantInfo));
		return stringBuilder.ToString();
	}
}
