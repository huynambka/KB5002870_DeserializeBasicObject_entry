using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPDelegate : StopEventReceiver
{
	private object m_obj;

	private Type m_tpObj;

	private Type m_tpDelegate;

	internal static SPDelegate Current
	{
		get
		{
			return SPThreadContext.Items["CURRENT_UPGRADE_DELEGATE"] as SPDelegate;
		}
		set
		{
			SPThreadContext.Items["CURRENT_UPGRADE_DELEGATE"] = value;
		}
	}

	protected internal object Object => m_obj;

	internal Type ObjectType
	{
		get
		{
			if (m_tpObj == null)
			{
				m_tpObj = (SPUtility.GetAttribute(Type, typeof(TargetUpgradableObjectAttribute), bRequired: true) as TargetUpgradableObjectAttribute).TargetUpgradableObjectType;
			}
			return m_tpObj;
		}
	}

	protected internal Type Type
	{
		get
		{
			if (m_tpDelegate == null)
			{
				m_tpDelegate = GetType();
			}
			return m_tpDelegate;
		}
	}

	public SPLog Log => SPLog.GetInstance(Type);

	protected SPManager Manager => SPManager.Instance;

	protected SPUpgradeSession Session => Manager.Session;

	public virtual bool IsApplicable => true;

	public virtual void Initialize(object o)
	{
		if (o == null)
		{
			throw new ArgumentNullException();
		}
		if (o.GetType().GetCustomAttributes(typeof(UpgradableAttribute), inherit: true).Length == 0)
		{
			throw new ArgumentException(SPResource.GetString("MissingUpgradableAttribute"));
		}
		if (!o.GetType().Equals(ObjectType) && !o.GetType().IsSubclassOf(ObjectType))
		{
			throw new ArgumentException(SPResource.GetString("ArgumentDelegateTypeException"));
		}
		m_obj = o;
	}
}
