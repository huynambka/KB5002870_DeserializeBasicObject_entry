using System;
using System.Globalization;

namespace Microsoft.SharePoint.WebPartPages;

internal class WebPartResultSet : WebPartDataSet
{
	internal enum Fields
	{
		StorageKey,
		ZoneID,
		WebPartTypeID,
		Assembly,
		Class,
		SolutionId,
		SolutionWebId,
		SolutionHash,
		SolutionValidatorsHash,
		SolutionValidationErrorUrl,
		SolutionValidationErrorMessage,
		IsIncluded,
		FrameState,
		AllUsersProperties,
		PerUserProperties,
		ID,
		PartOrder,
		Flags,
		AllUsers,
		Version,
		AllUsersCache,
		PerUserCache,
		ListInternalName,
		FormType,
		Source,
		BaseViewId,
		PropertyResources,
		ListDescription,
		ListTitle,
		ListDefaultViewUrl,
		Links
	}

	private object[,] m_resultSet;

	private int m_count;

	private int m_index;

	public override int Count => m_count;

	public override int Index
	{
		get
		{
			return m_index;
		}
		set
		{
			m_index = value;
		}
	}

	public int BaseViewId
	{
		get
		{
			if (IsFieldNull(Fields.BaseViewId))
			{
				return 0;
			}
			return Convert.ToInt32(m_resultSet[25, m_index], CultureInfo.InvariantCulture);
		}
	}

	public string PropertyResources => (string)m_resultSet[26, m_index];

	public override Guid StorageKey => new Guid((byte[])m_resultSet[0, m_index]);

	public string ListName => (string)m_resultSet[22, m_index];

	public string ListTitle => (string)m_resultSet[28, m_index];

	public string ListDescription => (string)m_resultSet[27, m_index];

	public string ListDefaultView => (string)m_resultSet[29, m_index];

	public override string ZoneId => (string)m_resultSet[1, m_index];

	public override int PartOrder => (int)m_resultSet[16, m_index];

	public bool IsIncluded => (bool)m_resultSet[11, m_index];

	public FrameState FrameState => (FrameState)m_resultSet[12, m_index];

	public int Flags => (int)m_resultSet[17, m_index];

	public byte FormType => (byte)m_resultSet[23, m_index];

	public Guid WebPartTypeID
	{
		get
		{
			byte[] array = (byte[])m_resultSet[2, m_index];
			Guid result = Guid.Empty;
			if (array != null)
			{
				result = new Guid(array);
			}
			return result;
		}
		set
		{
			m_resultSet[2, m_index] = value.ToByteArray();
		}
	}

	public override string ID => (string)m_resultSet[15, m_index];

	public string AssemblyFullName
	{
		get
		{
			return (string)m_resultSet[3, m_index];
		}
		set
		{
			m_resultSet[3, m_index] = value;
		}
	}

	public string TypeFullName
	{
		get
		{
			return (string)m_resultSet[4, m_index];
		}
		set
		{
			m_resultSet[4, m_index] = value;
		}
	}

	public Guid SolutionId
	{
		get
		{
			Guid? fieldAsGuid = GetFieldAsGuid(Fields.SolutionId);
			if (fieldAsGuid.HasValue)
			{
				return fieldAsGuid.Value;
			}
			return Guid.Empty;
		}
		set
		{
			if (!Guid.Empty.Equals(value))
			{
				SetField(Fields.SolutionId, value);
			}
			else
			{
				SetFieldDirectly(Fields.SolutionId, null);
			}
		}
	}

	public Guid? SolutionWebId
	{
		get
		{
			return GetFieldAsGuid(Fields.SolutionWebId);
		}
		set
		{
			SetField(Fields.SolutionWebId, value);
		}
	}

	public string SolutionHash => (string)m_resultSet[7, m_index];

	public string SolutionValidatorsHash => (string)m_resultSet[8, m_index];

	public string SolutionValidationErrorUrl
	{
		get
		{
			string text = (string)m_resultSet[9, m_index];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
	}

	public string SolutionValidationErrorMessage
	{
		get
		{
			string text = (string)m_resultSet[10, m_index];
			if (text != null)
			{
				return text;
			}
			return string.Empty;
		}
	}

	public override byte[] AllUsersProperties
	{
		get
		{
			return (byte[])m_resultSet[13, m_index];
		}
		set
		{
			m_resultSet[13, m_index] = value;
		}
	}

	public override byte[] PerUserProperties
	{
		get
		{
			return (byte[])m_resultSet[14, m_index];
		}
		set
		{
			m_resultSet[14, m_index] = value;
		}
	}

	public string[] Links
	{
		get
		{
			return (string[])m_resultSet[30, m_index];
		}
		set
		{
			m_resultSet[30, m_index] = value;
		}
	}

	public override WebPartType WebPartType
	{
		get
		{
			return (WebPartType)m_resultSet[18, m_index];
		}
		set
		{
			m_resultSet[18, m_index] = value;
		}
	}

	public int Version
	{
		get
		{
			if (m_resultSet[19, m_index] == null)
			{
				return 1;
			}
			return (int)m_resultSet[19, m_index];
		}
	}

	public byte[] AllUsersCache => (byte[])m_resultSet[20, m_index];

	public byte[] PerUserCache => (byte[])m_resultSet[21, m_index];

	public override string Source => (string)m_resultSet[24, m_index];

	public override WebPartDataOrigin DataOrigin => WebPartDataOrigin.FromDataBase;

	public bool IsFieldNull(Fields field)
	{
		return null == m_resultSet[(int)field, m_index];
	}

	public WebPartResultSet(object[,] resultSet, int count)
	{
		m_resultSet = resultSet;
		m_count = count;
	}

	private Guid? GetFieldAsGuid(Fields field)
	{
		byte[] array = (byte[])m_resultSet[(int)field, m_index];
		if (array != null)
		{
			return new Guid(array);
		}
		return null;
	}

	private void SetField(Fields field, Guid? value)
	{
		if (value.HasValue)
		{
			SetFieldDirectly(field, value.Value.ToByteArray());
		}
		else
		{
			SetFieldDirectly(field, null);
		}
	}

	private void SetFieldDirectly(Fields field, object value)
	{
		m_resultSet[(int)field, m_index] = value;
	}
}
