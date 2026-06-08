using System;
using System.Collections;
using System.Collections.Specialized;
using System.Security.Permissions;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebPartPages;

internal class SPWebPartPersonalization : WebPartPersonalization
{
	private bool m_initialScopeInitialized;

	private SPWebPartManager m_webPartManager;

	private SPWeb m_web;

	private IDictionary m_userCapabilities;

	private bool m_dirty;

	public override PersonalizationScope InitialScope
	{
		get
		{
			if (!m_initialScopeInitialized)
			{
				if (m_webPartManager == null)
				{
					throw new InvalidOperationException();
				}
				base.InitialScope = m_webPartManager.Scope;
				m_initialScopeInitialized = true;
			}
			return base.InitialScope;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	protected override IDictionary UserCapabilities
	{
		get
		{
			if (m_userCapabilities == null)
			{
				m_userCapabilities = new HybridDictionary(2);
				m_userCapabilities.Add(WebPartPersonalization.EnterSharedScopeUserCapability, WebPartPersonalization.EnterSharedScopeUserCapability);
				m_userCapabilities.Add(WebPartPersonalization.ModifyStateUserCapability, WebPartPersonalization.ModifyStateUserCapability);
			}
			return m_userCapabilities;
		}
	}

	internal SPWebPartPersonalization(WebPartManager owner)
		: base(owner)
	{
		m_webPartManager = (SPWebPartManager)owner;
		m_web = m_webPartManager.Web;
	}

	protected override void ApplyPersonalizationState()
	{
	}

	protected override void ApplyPersonalizationState(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
	}

	protected override void ExtractPersonalizationState()
	{
	}

	protected override void ExtractPersonalizationState(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
	}

	protected override string GetAuthorizationFilter(string webPartID)
	{
		return null;
	}

	internal void ChangeScopeInternal(PersonalizationScope scope)
	{
		base.ChangeScope(scope);
	}

	internal void SetScope(PersonalizationScope scope)
	{
		if (base.Scope != scope)
		{
			ChangeScope(scope);
		}
	}

	internal void SetWebPartDirty(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		SetDirty(webPart);
	}

	protected override void SetDirty()
	{
	}

	protected override void SetDirty(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		if (Utility.IsHttpGetRequest())
		{
			try
			{
				SetDirtyOnGet(webPart);
				return;
			}
			catch
			{
				return;
			}
		}
		SetDirtyCore(webPart);
	}

	[SharePointPermission(SecurityAction.Demand, UnsafeSaveOnGet = true)]
	private void SetDirtyOnGet(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		SetDirtyCore(webPart);
	}

	private void SetDirtyCore(System.Web.UI.WebControls.WebParts.WebPart webPart)
	{
		WSSProps.SetIsDirty(webPart, EffectedProperties.All, m_webPartManager.AttachedProperties);
		m_dirty = true;
	}

	protected override void Save()
	{
		bool flag = Utility.IsHttpGetRequest();
		if (!m_dirty && flag)
		{
			return;
		}
		SPAttachedProperties attachedProperties = m_webPartManager.AttachedProperties;
		foreach (System.Web.UI.WebControls.WebParts.WebPart supersetWebPart in m_webPartManager.SupersetWebParts)
		{
			EffectedProperties isDirty = WSSProps.GetIsDirty(supersetWebPart, attachedProperties);
			IPersonalizable personalizable = supersetWebPart as IPersonalizable;
			if (isDirty != EffectedProperties.None || (personalizable != null && personalizable.IsDirty && (!flag || supersetWebPart.GetType().Assembly.GlobalAssemblyCache)))
			{
				SPLayoutProperties layoutProperties = new SPLayoutProperties(m_webPartManager, supersetWebPart);
				m_webPartManager.SaveChanges(layoutProperties, skipRightsCheck: false, skipSafeAgainstScriptCheck: false);
			}
		}
		m_dirty = false;
	}

	protected override PersonalizationScope Load()
	{
		return InitialScope;
	}

	protected override void CopyPersonalizationState(System.Web.UI.WebControls.WebParts.WebPart webPartA, System.Web.UI.WebControls.WebParts.WebPart webPartB)
	{
		if (webPartA != webPartB)
		{
			base.CopyPersonalizationState(webPartA, webPartB);
		}
	}
}
