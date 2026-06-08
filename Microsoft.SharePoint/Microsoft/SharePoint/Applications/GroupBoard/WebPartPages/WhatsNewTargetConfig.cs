using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Applications.GroupBoard.Utilities;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebPartPages
{
	// Token: 0x02002FD3 RID: 12243
	internal sealed class WhatsNewTargetConfig
	{
		// Token: 0x0601DA2D RID: 121389 RVA: 0x00A3705E File Offset: 0x00A3525E
		internal WhatsNewTargetConfig(SPWeb web, string configData)
		{
			this.web = web;
			if (!string.IsNullOrEmpty(configData))
			{
				this.Initialize(configData);
			}
		}

		// Token: 0x0601DA2E RID: 121390 RVA: 0x00A37087 File Offset: 0x00A35287
		internal WhatsNewTargetConfig(SPWeb web)
		{
			this.web = web;
		}

		// Token: 0x0601DA2F RID: 121391 RVA: 0x00A370A4 File Offset: 0x00A352A4
		internal void Add(string guid, string field)
		{
			if (string.IsNullOrEmpty(guid) || !SPUtility.IsGuid(guid))
			{
				return;
			}
			Guid guid2 = new Guid(guid);
			SPList listById = this.web.Lists.GetListById(guid2, false);
			if (listById == null || !listById.Fields.GetFieldByInternalName("Modified").Indexed)
			{
				return;
			}
			if (string.IsNullOrEmpty(field))
			{
				field = null;
			}
			else if (listById.Fields.GetFieldByInternalName(field, false) == null)
			{
				return;
			}
			WhatsNewTargetConfig.ConfigItem configItem = new WhatsNewTargetConfig.ConfigItem();
			configItem.guid = guid2;
			configItem.fieldName = field;
			this.configList.Add(configItem);
		}

		// Token: 0x17009863 RID: 39011
		// (get) Token: 0x0601DA30 RID: 121392 RVA: 0x00A37135 File Offset: 0x00A35335
		internal int Count
		{
			get
			{
				return this.configList.Count;
			}
		}

		// Token: 0x0601DA31 RID: 121393 RVA: 0x00A37144 File Offset: 0x00A35344
		internal string GetConfig()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.configList.Count; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append("\n");
				}
				stringBuilder.Append(this.GetLine(i));
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0601DA32 RID: 121394 RVA: 0x00A37194 File Offset: 0x00A35394
		internal string GetLine(int idx)
		{
			return string.Format(CultureInfo.InvariantCulture, "'{0}','{1}'", new object[]
			{
				this.configList[idx].guid.ToString("D"),
				this.configList[idx].fieldName ?? ""
			});
		}

		// Token: 0x0601DA33 RID: 121395 RVA: 0x00A371F4 File Offset: 0x00A353F4
		private void Initialize(string configData)
		{
			this.web.Lists.Undirty();
			if (configData == "${GBWINIT}")
			{
				WhatsNewTargetConfig.ConfigItem configItem = new WhatsNewTargetConfig.ConfigItem();
				SPList splist = GroupBoardUtility.GetCirculationsList();
				if (splist != null)
				{
					configItem.guid = splist.ID;
					configItem.fieldName = "V4SendTo";
					this.configList.Add(configItem);
				}
				splist = GroupBoardUtility.GetCallTrackingList();
				if (splist != null)
				{
					configItem = new WhatsNewTargetConfig.ConfigItem();
					configItem.guid = splist.ID;
					configItem.fieldName = "V4CallTo";
					this.configList.Add(configItem);
				}
				foreach (object obj in this.web.Lists)
				{
					SPList splist2 = (SPList)obj;
					if (splist2.BaseTemplate == SPListTemplateType.Events && splist2.EnablePeopleSelector && splist2.EnableResourceSelector && splist2.Fields.GetFieldByInternalName("Modified").Indexed)
					{
						configItem = new WhatsNewTargetConfig.ConfigItem();
						configItem.guid = splist2.ID;
						configItem.fieldName = "ParticipantsPicker";
						this.configList.Add(configItem);
						break;
					}
				}
				return;
			}
			foreach (string text in configData.Split(new char[] { '\n' }))
			{
				if (!string.IsNullOrEmpty(text))
				{
					string[] array2 = text.Split(new char[] { ',' });
					if (array2.Length == 2)
					{
						array2[0] = array2[0].Trim(new char[] { '\'' });
						array2[1] = array2[1].Trim(new char[] { '\'' });
						this.Add(array2[0], array2[1]);
					}
				}
			}
		}

		// Token: 0x0601DA34 RID: 121396 RVA: 0x00A373D8 File Offset: 0x00A355D8
		internal Guid GetGuid(int i)
		{
			return this.configList[i].guid;
		}

		// Token: 0x0601DA35 RID: 121397 RVA: 0x00A373EB File Offset: 0x00A355EB
		internal string GetField(int i)
		{
			return this.configList[i].fieldName;
		}

		// Token: 0x04018C96 RID: 101526
		private SPWeb web;

		// Token: 0x04018C97 RID: 101527
		private List<WhatsNewTargetConfig.ConfigItem> configList = new List<WhatsNewTargetConfig.ConfigItem>();

		// Token: 0x02002FD4 RID: 12244
		private class ConfigItem
		{
			// Token: 0x04018C98 RID: 101528
			internal Guid guid;

			// Token: 0x04018C99 RID: 101529
			internal string fieldName;
		}
	}
}
