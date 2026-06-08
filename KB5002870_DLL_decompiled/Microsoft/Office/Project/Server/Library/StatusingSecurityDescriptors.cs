using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Library;

[CLSCompliant(false)]
[Serializable]
public sealed class StatusingSecurityDescriptors
{
	private Dictionary<Guid, Dictionary<object, Security.FieldAccessID>> map;

	private Dictionary<Guid, Dictionary<Guid, string>> names;

	public Dictionary<object, Security.FieldAccessID> this[Guid proj]
	{
		get
		{
			if (map.ContainsKey(proj))
			{
				return map[proj];
			}
			return null;
		}
	}

	public StatusingSecurityDescriptors(DataTable dtGroupedFieldAccessInfo, DataTable dtCustomFieldAccessInfo, DataTable dtLocalFieldNames)
	{
		if (dtCustomFieldAccessInfo == null || dtCustomFieldAccessInfo.Rows == null || dtGroupedFieldAccessInfo == null || dtGroupedFieldAccessInfo.Rows == null)
		{
			throw new ArgumentNullException("dtCustomFieldAccessInfo", "dtCustomFieldAccessInfo is null or the Rows collection is null");
		}
		if (dtGroupedFieldAccessInfo == null || dtGroupedFieldAccessInfo.Rows == null)
		{
			throw new ArgumentNullException("dtGroupedFieldAccessInfo", "dtGroupedFieldAccessInfo is null or the Rows collection is null");
		}
		map = new Dictionary<Guid, Dictionary<object, Security.FieldAccessID>>();
		foreach (DataRow row in dtGroupedFieldAccessInfo.Rows)
		{
			Guid key = (Guid)row["PROJ_UID"];
			if (!map.ContainsKey(key))
			{
				map.Add(key = (Guid)row["PROJ_UID"], new Dictionary<object, Security.FieldAccessID>());
			}
			map[key].Add(Convert.ToByte(row["WFIELD_GROUP"], CultureInfo.InvariantCulture), (Security.FieldAccessID)row["WFAC_FIELD_ACCESS"]);
		}
		foreach (DataRow row2 in dtCustomFieldAccessInfo.Rows)
		{
			Guid key2 = (Guid)row2["PROJ_UID"];
			if (!map.ContainsKey(key2))
			{
				map.Add(key2 = (Guid)row2["PROJ_UID"], new Dictionary<object, Security.FieldAccessID>());
			}
			map[key2].Add(row2["MD_PROP_UID"], (Security.FieldAccessID)row2["WFAC_FIELD_ACCESS"]);
		}
		if (dtLocalFieldNames == null || dtLocalFieldNames.Rows == null || dtLocalFieldNames.Rows.Count <= 0)
		{
			return;
		}
		names = new Dictionary<Guid, Dictionary<Guid, string>>();
		foreach (DataRow row3 in dtLocalFieldNames.Rows)
		{
			Guid key3 = (Guid)row3["PROJ_UID"];
			if (!names.ContainsKey(key3))
			{
				names.Add(key3 = (Guid)row3["PROJ_UID"], new Dictionary<Guid, string>());
			}
			names[key3].Add((Guid)row3["MD_PROP_UID"], row3["MD_PROP_NAME"].ToString());
		}
	}

	public Security.FieldAccessID Check(Guid projGuid, object field)
	{
		if (map.ContainsKey(projGuid) && map[projGuid].ContainsKey(field))
		{
			return map[projGuid][field];
		}
		return Security.FieldAccessID.NoAccess;
	}

	public Dictionary<Guid, string> GetLocalCustomFieldNames(Guid projGuid)
	{
		if (names != null && names.ContainsKey(projGuid))
		{
			return names[projGuid];
		}
		return null;
	}

	public string GetLocalCustomFieldName(Guid projGuid, Guid propGuid)
	{
		if (names != null && names.ContainsKey(projGuid) && names[projGuid].ContainsKey(propGuid))
		{
			return names[projGuid][propGuid];
		}
		return null;
	}

	public static Security.FieldGroupID IsGroupedField(uint pid)
	{
		switch (pid)
		{
		case 184549395u:
		case 184549396u:
		case 184549397u:
		case 184549398u:
		case 184549399u:
		case 184549400u:
		case 184549401u:
		case 184549402u:
		case 201326611u:
		case 201326612u:
		case 201326613u:
		case 201326614u:
		case 201326615u:
		case 201326616u:
		case 201326618u:
		case 201326619u:
		case 201326620u:
		case 201326621u:
		case 251658259u:
		case 251658260u:
		case 251658261u:
		case 251658262u:
		case 251658263u:
		case 251658264u:
		case 251658272u:
			return Security.FieldGroupID.CostField;
		default:
			return Security.FieldGroupID.NormalField;
		}
	}
}
