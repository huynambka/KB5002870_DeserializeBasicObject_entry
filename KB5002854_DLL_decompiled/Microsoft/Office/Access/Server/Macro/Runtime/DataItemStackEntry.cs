using System;
using System.Globalization;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Macro.Runtime;

[Serializable]
internal abstract class DataItemStackEntry : ItemStackEntryBase, IModifiableItemStackEntry
{
	internal const string OldAlias = "Old";

	private int m_currentItem;

	private bool m_unlockedForEdit;

	public bool UnlockedForEdit
	{
		get
		{
			return m_unlockedForEdit;
		}
		protected set
		{
			m_unlockedForEdit = value;
		}
	}

	internal int CurrentItem => m_currentItem;

	protected DataItemStackEntry(CultureInfo culture, string alias)
		: base(culture, alias)
	{
	}

	public abstract void SetFieldValue(string fieldName, object value);

	internal abstract void UndoItem();

	internal abstract void UpdateItem(SPWeb web, MacroExecutionContext executionContext);

	internal abstract void DeleteItem(SPWeb web, MacroExecutionContext executionContext);

	internal abstract void ResyncEntry(SPWeb web, MacroExecutionContext executionContext);

	internal virtual void MoveNext(SPWeb web, MacroExecutionContext executionContext)
	{
		m_currentItem++;
	}

	internal virtual void UnlockForEdit()
	{
		m_unlockedForEdit = true;
	}

	internal virtual void LockForEdit()
	{
		m_unlockedForEdit = false;
	}
}
