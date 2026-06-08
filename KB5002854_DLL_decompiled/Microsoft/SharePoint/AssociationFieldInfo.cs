using System.Collections.Generic;
using Microsoft.BusinessData.MetadataModel;

namespace Microsoft.SharePoint;

internal class AssociationFieldInfo
{
	internal struct ForeignKeyFieldInfo
	{
		private IField m_ifld;

		private int m_iid;

		internal IField LocalEntityField => m_ifld;

		internal int ForeignEntityIdentifierIndex => m_iid;

		internal ForeignKeyFieldInfo(IField ifld, int iid)
		{
			m_ifld = ifld;
			m_iid = iid;
		}
	}

	private IAssociation m_assoc;

	private IEntity m_entForeignKey;

	private int m_iEntityCounter;

	private bool m_fFieldRequired;

	private List<ForeignKeyFieldInfo> m_lstfkfiForeignKeys;

	internal IAssociation Association
	{
		get
		{
			return m_assoc;
		}
		set
		{
			m_assoc = value;
		}
	}

	internal IEntity ForeignKeyEntity
	{
		get
		{
			return m_entForeignKey;
		}
		set
		{
			m_entForeignKey = value;
		}
	}

	internal int EntityCounter
	{
		get
		{
			return m_iEntityCounter;
		}
		set
		{
			m_iEntityCounter = value;
		}
	}

	internal bool FieldRequired
	{
		get
		{
			return m_fFieldRequired;
		}
		set
		{
			m_fFieldRequired = value;
		}
	}

	internal List<ForeignKeyFieldInfo> ForeignKeyFields
	{
		get
		{
			return m_lstfkfiForeignKeys;
		}
		set
		{
			m_lstfkfiForeignKeys = value;
		}
	}
}
