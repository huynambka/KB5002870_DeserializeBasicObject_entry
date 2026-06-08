using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class InheritableProperty<TValueType>
{
	private PublishingWeb area;

	public TValueType Value => GetDirectValue(area.Web);

	public bool IsInheriting => area.GetBooleanProperty(InheritFlagPropertyName, defaultValue: false);

	protected abstract string InheritFlagPropertyName { get; }

	public LongRunningOperationJob SetValue(TValueType value)
	{
		return SetValue(value, forceAllSubWebInherit: false);
	}

	public LongRunningOperationJob SetValue(TValueType value, bool forceAllSubWebInherit)
	{
		return SetValue(value, forceAllSubWebInherit, null, null);
	}

	public LongRunningOperationJob SetValue(TValueType value, bool forceAllSubWebInherit, string successUrl, string failureUrl)
	{
		SetDirectValue(value, area.Web);
		area.SetBooleanProperty(InheritFlagPropertyName, newValue: false);
		area.NeedWebUpdate = true;
		area.Update();
		return PushPropertyDown(forceAllSubWebInherit, successUrl, failureUrl);
	}

	public LongRunningOperationJob SetInherit(bool inherit, bool forceAllSubWebInherit)
	{
		return SetInherit(inherit, forceAllSubWebInherit, null, null);
	}

	public LongRunningOperationJob SetInherit(bool inherit, bool forceAllSubWebInherit, string successUrl, string failureUrl)
	{
		if (IsInheriting != inherit)
		{
			if (inherit)
			{
				if (area.IsRoot)
				{
					throw new InvalidOperationException(Resources.GetString("ErrorRootCannotInherit"));
				}
				PublishingWeb parentPublishingWeb = area.ParentPublishingWeb;
				try
				{
					SetDirectValue(GetDirectValue(parentPublishingWeb.Web), area.Web);
				}
				finally
				{
					area.CloseParentWebIfNotFromParentPool();
				}
			}
			area.SetBooleanProperty(InheritFlagPropertyName, inherit);
			area.NeedWebUpdate = true;
			area.Update();
		}
		return PushPropertyDown(forceAllSubWebInherit, successUrl, failureUrl);
	}

	internal LongRunningOperationJob SetInherit(bool inherit, bool forceAllSubWebInherit, ref bool updateRequired)
	{
		return SetInherit(inherit, forceAllSubWebInherit, null, null, ref updateRequired);
	}

	internal LongRunningOperationJob SetInherit(bool inherit, bool forceAllSubWebInherit, string successUrl, string failureUrl, ref bool updateRequired)
	{
		bool flag = IsInheriting != inherit;
		bool flag2 = ((SPBaseCollection)area.Web.Webs).Count != 0;
		if (flag)
		{
			if (inherit)
			{
				if (area.IsRoot)
				{
					throw new InvalidOperationException(Resources.GetString("ErrorRootCannotInherit"));
				}
				PublishingWeb parentPublishingWeb = area.ParentPublishingWeb;
				try
				{
					SetDirectValue(GetDirectValue(parentPublishingWeb.Web), area.Web);
				}
				finally
				{
					area.CloseParentWebIfNotFromParentPool();
				}
			}
			area.SetBooleanProperty(InheritFlagPropertyName, inherit);
			updateRequired = true;
		}
		if (flag2)
		{
			if (updateRequired)
			{
				area.NeedWebUpdate = true;
				area.Update();
				updateRequired = false;
			}
			return PushPropertyDown(forceAllSubWebInherit, successUrl, failureUrl);
		}
		return null;
	}

	protected abstract TValueType GetDirectValue(SPWeb web);

	internal abstract void SetDirectValue(TValueType value, SPWeb web);

	internal InheritableProperty()
	{
	}

	internal InheritableProperty(PublishingWeb area)
	{
		this.area = area;
	}

	internal LongRunningOperationJob PushPropertyDown(bool forceAllSubWebInherit, string successUrl, string failureUrl)
	{
		InheritableWebPropertyOperation inheritableWebPropertyOperation = new InheritableWebPropertyOperation(InheritFlagPropertyName, delegate(SPWeb webToChange, SPWeb parentWeb)
		{
			SetDirectValue(GetDirectValue(parentWeb), webToChange);
		});
		LongRunningOperationJob job;
		if (forceAllSubWebInherit)
		{
			inheritableWebPropertyOperation.ResetPropertyValue(area, successUrl, failureUrl, out job);
		}
		else
		{
			inheritableWebPropertyOperation.PushPropertyDown(area, successUrl, failureUrl, out job);
		}
		return job;
	}
}
