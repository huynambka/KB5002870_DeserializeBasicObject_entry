using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPAction
{
	private SPLog m_log;

	private SPSequence m_sequence;

	private object m_oUpgradable;

	private TargetSchemaVersionAttribute m_verAttribute;

	private Version m_verSchema;

	private Version m_verFromBuild;

	private Version m_verToBuild;

	private Type m_type;

	internal TargetSchemaVersionAttribute VersionAttribute
	{
		get
		{
			if (m_verAttribute == null)
			{
				m_verAttribute = SPUtility.GetAttribute(Type, typeof(TargetSchemaVersionAttribute), bRequired: true) as TargetSchemaVersionAttribute;
			}
			return m_verAttribute;
		}
	}

	protected SPManager Manager => SPManager.Instance;

	protected SPSequence SPSequence => m_sequence;

	protected object UpgradableObject => m_oUpgradable;

	protected internal Version TargetSchemaVersion
	{
		get
		{
			if (m_verSchema == null)
			{
				m_verSchema = VersionAttribute.TargetSchemaVersion;
			}
			return m_verSchema;
		}
	}

	protected internal Version FromBuildVersion
	{
		get
		{
			if (m_verFromBuild == null)
			{
				m_verFromBuild = VersionAttribute.FromBuildVersion;
			}
			return m_verFromBuild;
		}
	}

	protected internal Version ToBuildVersion
	{
		get
		{
			if (m_verToBuild == null)
			{
				m_verToBuild = VersionAttribute.ToBuildVersion;
			}
			return m_verToBuild;
		}
	}

	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	protected internal bool HonorTargetSchemaVersion => false;

	public SPLog Log
	{
		get
		{
			if (m_log == null)
			{
				m_log = SPLog.GetInstance(string.Format(CultureInfo.InvariantCulture, "{0} ({1})", new object[2] { Type.Name, TargetSchemaVersion }));
			}
			return m_log;
		}
	}

	protected internal Type Type
	{
		get
		{
			if (m_type == null)
			{
				m_type = GetType();
			}
			return m_type;
		}
	}

	public virtual bool ShouldRun => true;

	public virtual string Description => string.Empty;

	public virtual void Initialize(object o, SPSequence sequence)
	{
		m_oUpgradable = o;
		m_sequence = sequence;
	}

	public abstract void Upgrade();

	public abstract void Commit();

	public abstract void Rollback();

	public virtual void Dispose()
	{
	}
}
