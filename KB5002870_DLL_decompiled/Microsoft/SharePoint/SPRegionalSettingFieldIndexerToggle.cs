using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal class SPRegionalSettingFieldIndexerToggle
{
	private SPWeb m_Web;

	private Dictionary<Guid, List<SPField>> m_DictionaryListFields;

	private List<Guid> m_FieldIdsWithUnique;

	private int m_FieldsChangedCount;

	private bool m_WebAllowUnsafeUpdatesInitialState;

	private static readonly int[] s_AllowedTemplateTypes = new int[4] { 550, 3500, 3501, 3502 };

	internal bool HasChangedIndexerStates => m_FieldsChangedCount > 0;

	internal SPRegionalSettingFieldIndexerToggle()
	{
		m_DictionaryListFields = new Dictionary<Guid, List<SPField>>();
		m_FieldIdsWithUnique = new List<Guid>();
		m_FieldsChangedCount = 0;
	}

	internal static bool IsCorrectBaseTemplate(SPList list)
	{
		return s_AllowedTemplateTypes.Contains((int)list.BaseTemplate);
	}

	internal void InitWeb(SPWeb web)
	{
		if (web != null)
		{
			m_Web = web;
			m_WebAllowUnsafeUpdatesInitialState = web.AllowUnsafeUpdates;
		}
	}

	internal void Add(SPList list, SPField field)
	{
		if (field.Indexed)
		{
			if (m_DictionaryListFields.ContainsKey(list.ID))
			{
				List<SPField> list2 = m_DictionaryListFields[list.ID];
				list2.Add(field);
			}
			else
			{
				List<SPField> list3 = new List<SPField>();
				list3.Add(field);
				m_DictionaryListFields.Add(list.ID, list3);
			}
		}
	}

	internal void TurnOffIndexers()
	{
		try
		{
			m_Web.AllowUnsafeUpdates = true;
			foreach (KeyValuePair<Guid, List<SPField>> dictionaryListField in m_DictionaryListFields)
			{
				List<SPField> value = dictionaryListField.Value;
				foreach (SPField item in value)
				{
					if (item.EnforceUniqueValues)
					{
						m_FieldIdsWithUnique.Add(item.Id);
						item.EnforceUniqueValues = false;
					}
					item.Indexed = false;
					item.Update();
					m_FieldsChangedCount++;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(35787478u, ULSCat.msoulscat_WSS_Fields, ex, "SPRegionalSettings error when turning off indexers.");
			RestoreIndexes();
			throw;
		}
		finally
		{
			m_Web.AllowUnsafeUpdates = m_WebAllowUnsafeUpdatesInitialState;
		}
	}

	private void TurnOnIndexers()
	{
		try
		{
			m_Web.AllowUnsafeUpdates = true;
			foreach (KeyValuePair<Guid, List<SPField>> dictionaryListField in m_DictionaryListFields)
			{
				List<SPField> value = dictionaryListField.Value;
				foreach (SPField item in value)
				{
					if (m_FieldIdsWithUnique.Contains(item.Id))
					{
						item.EnforceUniqueValues = true;
					}
					item.Indexed = true;
					item.Update();
					m_FieldsChangedCount--;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(35787479u, ULSCat.msoulscat_WSS_Fields, ex, "SPRegionalSettings error when turning on indexers.");
		}
		finally
		{
			m_Web.AllowUnsafeUpdates = m_WebAllowUnsafeUpdatesInitialState;
		}
	}

	internal void RestoreIndexes()
	{
		if (HasChangedIndexerStates)
		{
			TurnOnIndexers();
		}
	}
}
