using System;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EF7 RID: 12023
	internal abstract class SPEditorPartProperty
	{
		// Token: 0x140000CF RID: 207
		// (add) Token: 0x0601D196 RID: 119190 RVA: 0x009F75C0 File Offset: 0x009F57C0
		// (remove) Token: 0x0601D197 RID: 119191 RVA: 0x009F75F8 File Offset: 0x009F57F8
		public event SPEditorPartProperty.SyncChangesHandler SyncChanges;

		// Token: 0x140000D0 RID: 208
		// (add) Token: 0x0601D198 RID: 119192 RVA: 0x009F7630 File Offset: 0x009F5830
		// (remove) Token: 0x0601D199 RID: 119193 RVA: 0x009F7668 File Offset: 0x009F5868
		public event SPEditorPartProperty.ApplyChangesHandler ApplyChanges;

		// Token: 0x0601D19A RID: 119194 RVA: 0x009F769D File Offset: 0x009F589D
		internal SPEditorPartProperty(string name, string displayName, bool requiresDesignerPermission)
		{
			this.m_name = name;
			this.m_displayName = displayName;
			this.m_requiresDesignerPermission = requiresDesignerPermission;
		}

		// Token: 0x1700965C RID: 38492
		// (get) Token: 0x0601D19B RID: 119195 RVA: 0x009F76BA File Offset: 0x009F58BA
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x1700965D RID: 38493
		// (get) Token: 0x0601D19C RID: 119196 RVA: 0x009F76C2 File Offset: 0x009F58C2
		public string DisplayName
		{
			get
			{
				return this.m_displayName;
			}
		}

		// Token: 0x1700965E RID: 38494
		// (get) Token: 0x0601D19D RID: 119197 RVA: 0x009F76CA File Offset: 0x009F58CA
		// (set) Token: 0x0601D19E RID: 119198 RVA: 0x009F76D2 File Offset: 0x009F58D2
		public string Category
		{
			get
			{
				return this.m_categoryName;
			}
			set
			{
				this.m_categoryName = value;
			}
		}

		// Token: 0x1700965F RID: 38495
		// (get) Token: 0x0601D19F RID: 119199 RVA: 0x009F76DB File Offset: 0x009F58DB
		// (set) Token: 0x0601D1A0 RID: 119200 RVA: 0x009F76E3 File Offset: 0x009F58E3
		public string Description
		{
			get
			{
				return this.m_description;
			}
			set
			{
				this.m_description = value;
			}
		}

		// Token: 0x17009660 RID: 38496
		// (get) Token: 0x0601D1A1 RID: 119201 RVA: 0x009F76EC File Offset: 0x009F58EC
		// (set) Token: 0x0601D1A2 RID: 119202 RVA: 0x009F76F4 File Offset: 0x009F58F4
		public bool RequiresDesignerPermission
		{
			get
			{
				return this.m_requiresDesignerPermission;
			}
			set
			{
				this.m_requiresDesignerPermission = value;
			}
		}

		// Token: 0x0601D1A3 RID: 119203 RVA: 0x009F76FD File Offset: 0x009F58FD
		internal void OnSyncChanges(SPEditorPartPropertySyncChangesEventArgs syncData)
		{
			if (this.SyncChanges != null)
			{
				this.SyncChanges(this, syncData);
				return;
			}
			syncData.Enabled = false;
		}

		// Token: 0x0601D1A4 RID: 119204 RVA: 0x009F771C File Offset: 0x009F591C
		internal void OnApplyChanges(SPEditorPartPropertyApplyChangesEventArgs applyEventArgs)
		{
			if (this.ApplyChanges != null)
			{
				this.ApplyChanges(this, applyEventArgs);
			}
		}

		// Token: 0x0601D1A5 RID: 119205
		internal abstract SPEditorPartPropertySyncChangesEventArgs CreateSPEditorPartPropertySyncChangesEventArgs();

		// Token: 0x0401876C RID: 100204
		private string m_name;

		// Token: 0x0401876D RID: 100205
		private string m_displayName;

		// Token: 0x0401876E RID: 100206
		private string m_description;

		// Token: 0x0401876F RID: 100207
		private string m_categoryName;

		// Token: 0x04018770 RID: 100208
		private bool m_requiresDesignerPermission;

		// Token: 0x02002EF8 RID: 12024
		// (Invoke) Token: 0x0601D1A7 RID: 119207
		public delegate void SyncChangesHandler(SPEditorPartProperty property, SPEditorPartPropertySyncChangesEventArgs syncChangesEventArgs);

		// Token: 0x02002EF9 RID: 12025
		// (Invoke) Token: 0x0601D1AB RID: 119211
		public delegate bool ApplyChangesHandler(SPEditorPartProperty property, SPEditorPartPropertyApplyChangesEventArgs eventArgs);
	}
}
