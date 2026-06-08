using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages;

internal sealed class WhatsNewTargetConfig
{
	private class ConfigItem
	{
		internal Guid guid;

		internal string fieldName;
	}

	private SPWeb web;

	private List<ConfigItem> configList = new List<ConfigItem>();

	internal int Count => configList.Count;

	internal WhatsNewTargetConfig(SPWeb web, string configData)
	{
		this.web = web;
		if (!string.IsNullOrEmpty(configData))
		{
			Initialize(configData);
		}
	}

	internal WhatsNewTargetConfig(SPWeb web)
	{
		this.web = web;
	}

	internal void Add(string guid, string field)
	{
		if (string.IsNullOrEmpty(guid) || !SPUtility.IsGuid(guid))
		{
			return;
		}
		Guid guid2 = new Guid(guid);
		SPList listById = web.Lists.GetListById(guid2, bThrowException: false);
		if (listById != null && listById.Fields.GetFieldByInternalName("Modified").Indexed)
		{
			if (string.IsNullOrEmpty(field))
			{
				field = null;
			}
			else if (listById.Fields.GetFieldByInternalName(field, bThrowException: false) == null)
			{
				return;
			}
			ConfigItem configItem = new ConfigItem();
			configItem.guid = guid2;
			configItem.fieldName = field;
			configList.Add(configItem);
		}
	}

	internal string GetConfig()
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < configList.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append("\n");
			}
			stringBuilder.Append(GetLine(i));
		}
		return stringBuilder.ToString();
	}

	internal string GetLine(int idx)
	{
		return string.Format(CultureInfo.InvariantCulture, "'{0}','{1}'", new object[2]
		{
			configList[idx].guid.ToString("D"),
			configList[idx].fieldName ?? ""
		});
	}

	private void Initialize(string configData)
	{
		web.Lists.Undirty();
		if (configData == "${GBWINIT}")
		{
			ConfigItem configItem = new ConfigItem();
			SPList circulationsList = GroupBoardUtility.GetCirculationsList();
			if (circulationsList != null)
			{
				configItem.guid = circulationsList.ID;
				configItem.fieldName = "V4SendTo";
				configList.Add(configItem);
			}
			circulationsList = GroupBoardUtility.GetCallTrackingList();
			if (circulationsList != null)
			{
				configItem = new ConfigItem();
				configItem.guid = circulationsList.ID;
				configItem.fieldName = "V4CallTo";
				configList.Add(configItem);
			}
			{
				foreach (SPList list in web.Lists)
				{
					if (list.BaseTemplate == SPListTemplateType.Events && list.EnablePeopleSelector && list.EnableResourceSelector && list.Fields.GetFieldByInternalName("Modified").Indexed)
					{
						configItem = new ConfigItem();
						configItem.guid = list.ID;
						configItem.fieldName = "ParticipantsPicker";
						configList.Add(configItem);
						break;
					}
				}
				return;
			}
		}
		string[] array = configData.Split('\n');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				string[] array2 = text.Split(',');
				if (array2.Length == 2)
				{
					array2[0] = array2[0].Trim('\'');
					array2[1] = array2[1].Trim('\'');
					Add(array2[0], array2[1]);
				}
			}
		}
	}

	internal Guid GetGuid(int i)
	{
		return configList[i].guid;
	}

	internal string GetField(int i)
	{
		return configList[i].fieldName;
	}
}
