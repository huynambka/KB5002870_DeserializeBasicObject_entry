using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

[Serializable]
internal sealed class StatusingCustomFieldMetadata
{
	private Guid m_MD_PROP_UID;

	private Guid m_MD_PROP_UID_SECONDARY;

	private int m_MD_PROP_ID;

	private int m_MD_PROP_ID_SECONDARY;

	private Guid m_MD_PROP_DEFAULT_VALUE;

	private Guid m_MD_ENT_TYPE_UID;

	private Guid m_MD_LOOKUP_TABLE_UID;

	private int m_MD_PROP_MAX_VALUES;

	private bool m_MD_PROP_ROLLDOWN_TO_ASSN;

	private string m_MD_PROP_NAME;

	private Guid m_PROJ_UID;

	private bool m_isEnterpriseCustomField;

	private bool m_MD_PROP_IS_REQUIRED;

	private bool m_MD_PROP_IS_LEAF_NODE_ONLY;

	private bool m_MD_PROP_HAS_FORMULA;

	private bool m_MD_PROP_HAS_GRAPHICAL_INDICATOR;

	private byte m_MD_PROP_TYPE_ENUM;

	public Guid MD_PROP_UID => m_MD_PROP_UID;

	public Guid MD_PROP_UID_SECONDARY
	{
		get
		{
			return m_MD_PROP_UID_SECONDARY;
		}
		set
		{
			m_MD_PROP_UID_SECONDARY = value;
		}
	}

	public int MD_PROP_ID => m_MD_PROP_ID;

	public int MD_PROP_ID_SECONDARY
	{
		get
		{
			return m_MD_PROP_ID_SECONDARY;
		}
		set
		{
			m_MD_PROP_ID_SECONDARY = value;
		}
	}

	public Guid MD_PROP_DEFAULT_VALUE => m_MD_PROP_DEFAULT_VALUE;

	public Guid MD_ENT_TYPE_UID => m_MD_ENT_TYPE_UID;

	public Guid MD_LOOKUP_TABLE_UID => m_MD_LOOKUP_TABLE_UID;

	public int MD_PROP_MAX_VALUES => m_MD_PROP_MAX_VALUES;

	public bool MD_PROP_ROLLDOWN_TO_ASSN => m_MD_PROP_ROLLDOWN_TO_ASSN;

	public string MD_PROP_NAME => m_MD_PROP_NAME;

	public Guid PROJ_UID => m_PROJ_UID;

	public bool IsEnterpriseCustomField => m_isEnterpriseCustomField;

	public bool MD_PROP_IS_REQUIRED => m_MD_PROP_IS_REQUIRED;

	public bool MD_PROP_IS_LEAF_NODE_ONLY => m_MD_PROP_IS_LEAF_NODE_ONLY;

	public bool MD_PROP_HAS_FORMULA => m_MD_PROP_HAS_FORMULA;

	public bool MD_PROP_HAS_GRAPHICAL_INDICATOR => m_MD_PROP_HAS_GRAPHICAL_INDICATOR;

	public byte MD_PROP_TYPE_ENUM
	{
		get
		{
			return m_MD_PROP_TYPE_ENUM;
		}
		set
		{
			m_MD_PROP_TYPE_ENUM = value;
		}
	}

	public StatusingCustomFieldMetadata(StatusingDataSet.EnterpriseCustomFieldMetadataRow row)
	{
		m_MD_PROP_UID = row.MD_PROP_UID;
		m_MD_PROP_UID_SECONDARY = (row.IsMD_PROP_UID_SECONDARYNull() ? Guid.Empty : row.MD_PROP_UID_SECONDARY);
		m_MD_PROP_ID = row.MD_PROP_ID;
		m_MD_PROP_ID_SECONDARY = (row.IsMD_PROP_ID_SECONDARYNull() ? (-1) : row.MD_PROP_ID_SECONDARY);
		m_MD_PROP_DEFAULT_VALUE = (row.IsMD_PROP_DEFAULT_VALUENull() ? Guid.Empty : row.MD_PROP_DEFAULT_VALUE);
		m_MD_ENT_TYPE_UID = row.MD_ENT_TYPE_UID;
		m_MD_LOOKUP_TABLE_UID = (row.IsMD_LOOKUP_TABLE_UIDNull() ? Guid.Empty : row.MD_LOOKUP_TABLE_UID);
		m_MD_PROP_MAX_VALUES = (row.IsMD_PROP_MAX_VALUESNull() ? 1 : row.MD_PROP_MAX_VALUES);
		m_MD_PROP_ROLLDOWN_TO_ASSN = !row.IsMD_PROP_ROLLDOWN_TO_ASSNNull() && row.MD_PROP_ROLLDOWN_TO_ASSN;
		m_MD_PROP_NAME = row.MD_PROP_NAME;
		m_PROJ_UID = Guid.Empty;
		m_isEnterpriseCustomField = true;
		m_MD_PROP_IS_REQUIRED = row.MD_PROP_IS_REQUIRED;
		m_MD_PROP_IS_LEAF_NODE_ONLY = row.MD_PROP_IS_LEAF_NODE_ONLY;
		m_MD_PROP_HAS_FORMULA = row.MD_PROP_HAS_FORMULA;
		m_MD_PROP_HAS_GRAPHICAL_INDICATOR = row.MD_PROP_HAS_GRAPHICAL_INDICATOR;
		m_MD_PROP_TYPE_ENUM = row.MD_PROP_TYPE_ENUM;
	}

	public StatusingCustomFieldMetadata(StatusingDataSet.LocalCustomFieldMetadataRow row)
	{
		m_MD_PROP_UID = row.MD_PROP_UID;
		m_MD_PROP_UID_SECONDARY = (row.IsMD_PROP_UID_SECONDARYNull() ? Guid.Empty : row.MD_PROP_UID_SECONDARY);
		m_MD_PROP_ID = row.MD_PROP_ID;
		m_MD_PROP_ID_SECONDARY = (row.IsMD_PROP_ID_SECONDARYNull() ? (-1) : row.MD_PROP_ID_SECONDARY);
		m_MD_PROP_DEFAULT_VALUE = (row.IsMD_PROP_DEFAULT_VALUENull() ? Guid.Empty : row.MD_PROP_DEFAULT_VALUE);
		m_MD_ENT_TYPE_UID = row.MD_ENT_TYPE_UID;
		m_MD_LOOKUP_TABLE_UID = (row.IsMD_LOOKUP_TABLE_UIDNull() ? Guid.Empty : row.MD_LOOKUP_TABLE_UID);
		m_MD_PROP_MAX_VALUES = (row.IsMD_PROP_MAX_VALUESNull() ? 1 : row.MD_PROP_MAX_VALUES);
		m_MD_PROP_ROLLDOWN_TO_ASSN = !row.IsMD_PROP_ROLLDOWN_TO_ASSNNull() && row.MD_PROP_ROLLDOWN_TO_ASSN;
		m_MD_PROP_NAME = row.MD_PROP_NAME;
		m_PROJ_UID = row.PROJ_UID;
		m_MD_PROP_IS_REQUIRED = row.MD_PROP_IS_REQUIRED;
		m_MD_PROP_IS_LEAF_NODE_ONLY = row.MD_PROP_IS_LEAF_NODE_ONLY;
		m_MD_PROP_HAS_FORMULA = row.MD_PROP_HAS_FORMULA;
		m_MD_PROP_HAS_GRAPHICAL_INDICATOR = row.MD_PROP_HAS_GRAPHICAL_INDICATOR;
		m_MD_PROP_TYPE_ENUM = row.MD_PROP_TYPE_ENUM;
	}

	public StatusingCustomFieldMetadata(Guid PROJ_UID, Guid MD_PROP_UID, Guid MD_PROP_UID_SECONDARY, Guid MD_ENT_TYPE_UID, byte MD_PROP_TYPE_ENUM)
	{
		m_MD_PROP_UID = MD_PROP_UID;
		m_MD_PROP_UID_SECONDARY = MD_PROP_UID_SECONDARY;
		m_MD_PROP_ID = -1;
		m_MD_PROP_ID_SECONDARY = -1;
		m_MD_ENT_TYPE_UID = MD_ENT_TYPE_UID;
		m_MD_PROP_MAX_VALUES = 1;
		m_PROJ_UID = PROJ_UID;
		m_MD_PROP_TYPE_ENUM = MD_PROP_TYPE_ENUM;
	}
}
