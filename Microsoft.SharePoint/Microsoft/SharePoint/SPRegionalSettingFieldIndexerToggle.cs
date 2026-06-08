using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x020015C3 RID: 5571
	internal class SPRegionalSettingFieldIndexerToggle
	{
		// Token: 0x17004589 RID: 17801
		// (get) Token: 0x0600E3A0 RID: 58272 RVA: 0x0059814B File Offset: 0x0059634B
		internal bool HasChangedIndexerStates
		{
			get
			{
				return this.m_FieldsChangedCount > 0;
			}
		}

		// Token: 0x0600E3A1 RID: 58273 RVA: 0x00598156 File Offset: 0x00596356
		internal SPRegionalSettingFieldIndexerToggle()
		{
			this.m_DictionaryListFields = new Dictionary<Guid, List<SPField>>();
			this.m_FieldIdsWithUnique = new List<Guid>();
			this.m_FieldsChangedCount = 0;
		}

		// Token: 0x0600E3A2 RID: 58274 RVA: 0x0059817B File Offset: 0x0059637B
		internal static bool IsCorrectBaseTemplate(SPList list)
		{
			return SPRegionalSettingFieldIndexerToggle.s_AllowedTemplateTypes.Contains((int)list.BaseTemplate);
		}

		// Token: 0x0600E3A3 RID: 58275 RVA: 0x0059818D File Offset: 0x0059638D
		internal void InitWeb(SPWeb web)
		{
			if (web == null)
			{
				return;
			}
			this.m_Web = web;
			this.m_WebAllowUnsafeUpdatesInitialState = web.AllowUnsafeUpdates;
		}

		// Token: 0x0600E3A4 RID: 58276 RVA: 0x005981A8 File Offset: 0x005963A8
		internal void Add(SPList list, SPField field)
		{
			if (field.Indexed)
			{
				if (this.m_DictionaryListFields.ContainsKey(list.ID))
				{
					List<SPField> list2 = this.m_DictionaryListFields[list.ID];
					list2.Add(field);
					return;
				}
				List<SPField> list3 = new List<SPField>();
				list3.Add(field);
				this.m_DictionaryListFields.Add(list.ID, list3);
			}
		}

		// Token: 0x0600E3A5 RID: 58277 RVA: 0x0059820C File Offset: 0x0059640C
		internal void TurnOffIndexers()
		{
			try
			{
				this.m_Web.AllowUnsafeUpdates = true;
				foreach (KeyValuePair<Guid, List<SPField>> keyValuePair in this.m_DictionaryListFields)
				{
					List<SPField> value = keyValuePair.Value;
					foreach (SPField spfield in value)
					{
						if (spfield.EnforceUniqueValues)
						{
							this.m_FieldIdsWithUnique.Add(spfield.Id);
							spfield.EnforceUniqueValues = false;
						}
						spfield.Indexed = false;
						spfield.Update();
						this.m_FieldsChangedCount++;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(35787478U, ULSCat.msoulscat_WSS_Fields, ex, "SPRegionalSettings error when turning off indexers.", new object[0]);
				this.RestoreIndexes();
				throw;
			}
			finally
			{
				this.m_Web.AllowUnsafeUpdates = this.m_WebAllowUnsafeUpdatesInitialState;
			}
		}

		// Token: 0x0600E3A6 RID: 58278 RVA: 0x00598334 File Offset: 0x00596534
		private void TurnOnIndexers()
		{
			try
			{
				this.m_Web.AllowUnsafeUpdates = true;
				foreach (KeyValuePair<Guid, List<SPField>> keyValuePair in this.m_DictionaryListFields)
				{
					List<SPField> value = keyValuePair.Value;
					foreach (SPField spfield in value)
					{
						if (this.m_FieldIdsWithUnique.Contains(spfield.Id))
						{
							spfield.EnforceUniqueValues = true;
						}
						spfield.Indexed = true;
						spfield.Update();
						this.m_FieldsChangedCount--;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(35787479U, ULSCat.msoulscat_WSS_Fields, ex, "SPRegionalSettings error when turning on indexers.", new object[0]);
			}
			finally
			{
				this.m_Web.AllowUnsafeUpdates = this.m_WebAllowUnsafeUpdatesInitialState;
			}
		}

		// Token: 0x0600E3A7 RID: 58279 RVA: 0x00598450 File Offset: 0x00596650
		internal void RestoreIndexes()
		{
			if (this.HasChangedIndexerStates)
			{
				this.TurnOnIndexers();
			}
		}

		// Token: 0x04008F3F RID: 36671
		private SPWeb m_Web;

		// Token: 0x04008F40 RID: 36672
		private Dictionary<Guid, List<SPField>> m_DictionaryListFields;

		// Token: 0x04008F41 RID: 36673
		private List<Guid> m_FieldIdsWithUnique;

		// Token: 0x04008F42 RID: 36674
		private int m_FieldsChangedCount;

		// Token: 0x04008F43 RID: 36675
		private bool m_WebAllowUnsafeUpdatesInitialState;

		// Token: 0x04008F44 RID: 36676
		private static readonly int[] s_AllowedTemplateTypes = new int[] { 550, 3500, 3501, 3502 };
	}
}
