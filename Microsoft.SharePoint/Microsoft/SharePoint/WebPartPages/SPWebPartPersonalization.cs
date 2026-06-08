using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F36 RID: 12086
	internal class SPWebPartPersonalization : WebPartPersonalization
	{
		// Token: 0x0601D4DE RID: 120030 RVA: 0x00A0C05C File Offset: 0x00A0A25C
		internal SPWebPartPersonalization(WebPartManager owner)
			: base(owner)
		{
			this.m_webPartManager = (SPWebPartManager)owner;
			this.m_web = this.m_webPartManager.Web;
		}

		// Token: 0x0601D4DF RID: 120031 RVA: 0x00A0C082 File Offset: 0x00A0A282
		protected override void ApplyPersonalizationState()
		{
		}

		// Token: 0x0601D4E0 RID: 120032 RVA: 0x00A0C084 File Offset: 0x00A0A284
		protected override void ApplyPersonalizationState(WebPart webPart)
		{
		}

		// Token: 0x0601D4E1 RID: 120033 RVA: 0x00A0C086 File Offset: 0x00A0A286
		protected override void ExtractPersonalizationState()
		{
		}

		// Token: 0x0601D4E2 RID: 120034 RVA: 0x00A0C088 File Offset: 0x00A0A288
		protected override void ExtractPersonalizationState(WebPart webPart)
		{
		}

		// Token: 0x0601D4E3 RID: 120035 RVA: 0x00A0C08A File Offset: 0x00A0A28A
		protected override string GetAuthorizationFilter(string webPartID)
		{
			return null;
		}

		// Token: 0x0601D4E4 RID: 120036 RVA: 0x00A0C08D File Offset: 0x00A0A28D
		internal void ChangeScopeInternal(PersonalizationScope scope)
		{
			base.ChangeScope(scope);
		}

		// Token: 0x17009749 RID: 38729
		// (get) Token: 0x0601D4E5 RID: 120037 RVA: 0x00A0C096 File Offset: 0x00A0A296
		// (set) Token: 0x0601D4E6 RID: 120038 RVA: 0x00A0C0CC File Offset: 0x00A0A2CC
		public override PersonalizationScope InitialScope
		{
			get
			{
				if (!this.m_initialScopeInitialized)
				{
					if (this.m_webPartManager == null)
					{
						throw new InvalidOperationException();
					}
					base.InitialScope = this.m_webPartManager.Scope;
					this.m_initialScopeInitialized = true;
				}
				return base.InitialScope;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0601D4E7 RID: 120039 RVA: 0x00A0C0D3 File Offset: 0x00A0A2D3
		internal void SetScope(PersonalizationScope scope)
		{
			if (base.Scope != scope)
			{
				this.ChangeScope(scope);
			}
		}

		// Token: 0x1700974A RID: 38730
		// (get) Token: 0x0601D4E8 RID: 120040 RVA: 0x00A0C0E8 File Offset: 0x00A0A2E8
		protected override IDictionary UserCapabilities
		{
			get
			{
				if (this.m_userCapabilities == null)
				{
					this.m_userCapabilities = new HybridDictionary(2);
					this.m_userCapabilities.Add(WebPartPersonalization.EnterSharedScopeUserCapability, WebPartPersonalization.EnterSharedScopeUserCapability);
					this.m_userCapabilities.Add(WebPartPersonalization.ModifyStateUserCapability, WebPartPersonalization.ModifyStateUserCapability);
				}
				return this.m_userCapabilities;
			}
		}

		// Token: 0x0601D4E9 RID: 120041 RVA: 0x00A0C139 File Offset: 0x00A0A339
		internal void SetWebPartDirty(WebPart webPart)
		{
			this.SetDirty(webPart);
		}

		// Token: 0x0601D4EA RID: 120042 RVA: 0x00A0C142 File Offset: 0x00A0A342
		protected override void SetDirty()
		{
		}

		// Token: 0x0601D4EB RID: 120043 RVA: 0x00A0C144 File Offset: 0x00A0A344
		protected override void SetDirty(WebPart webPart)
		{
			if (Utility.IsHttpGetRequest())
			{
				try
				{
					this.SetDirtyOnGet(webPart);
					return;
				}
				catch
				{
					return;
				}
			}
			this.SetDirtyCore(webPart);
		}

		// Token: 0x0601D4EC RID: 120044 RVA: 0x00A0C17C File Offset: 0x00A0A37C
		[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
		private void SetDirtyOnGet(WebPart webPart)
		{
			this.SetDirtyCore(webPart);
		}

		// Token: 0x0601D4ED RID: 120045 RVA: 0x00A0C185 File Offset: 0x00A0A385
		private void SetDirtyCore(WebPart webPart)
		{
			WSSProps.SetIsDirty(webPart, EffectedProperties.All, this.m_webPartManager.AttachedProperties);
			this.m_dirty = true;
		}

		// Token: 0x0601D4EE RID: 120046 RVA: 0x00A0C1A0 File Offset: 0x00A0A3A0
		protected override void Save()
		{
			bool flag = Utility.IsHttpGetRequest();
			if (!this.m_dirty && flag)
			{
				return;
			}
			SPAttachedProperties attachedProperties = this.m_webPartManager.AttachedProperties;
			foreach (object obj in this.m_webPartManager.SupersetWebParts)
			{
				WebPart webPart = (WebPart)obj;
				EffectedProperties isDirty = WSSProps.GetIsDirty(webPart, attachedProperties);
				IPersonalizable personalizable = webPart as IPersonalizable;
				if (isDirty != EffectedProperties.None || (personalizable != null && personalizable.IsDirty && (!flag || webPart.GetType().Assembly.GlobalAssemblyCache)))
				{
					SPLayoutProperties splayoutProperties = new SPLayoutProperties(this.m_webPartManager, webPart);
					this.m_webPartManager.SaveChanges(splayoutProperties, false, false);
				}
			}
			this.m_dirty = false;
		}

		// Token: 0x0601D4EF RID: 120047 RVA: 0x00A0C278 File Offset: 0x00A0A478
		protected override PersonalizationScope Load()
		{
			return this.InitialScope;
		}

		// Token: 0x0601D4F0 RID: 120048 RVA: 0x00A0C280 File Offset: 0x00A0A480
		protected override void CopyPersonalizationState(WebPart webPartA, WebPart webPartB)
		{
			if (webPartA == webPartB)
			{
				return;
			}
			base.CopyPersonalizationState(webPartA, webPartB);
		}

		// Token: 0x04018900 RID: 100608
		private bool m_initialScopeInitialized;

		// Token: 0x04018901 RID: 100609
		private SPWebPartManager m_webPartManager;

		// Token: 0x04018902 RID: 100610
		private SPWeb m_web;

		// Token: 0x04018903 RID: 100611
		private IDictionary m_userCapabilities;

		// Token: 0x04018904 RID: 100612
		private bool m_dirty;
	}
}
