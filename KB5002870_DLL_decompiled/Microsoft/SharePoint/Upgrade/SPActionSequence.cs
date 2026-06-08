using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPActionSequence : SPSequence
{
	private Type m_typeAction;

	private SPAction m_action;

	private SortedList<Version, SPAction> m_dictActions;

	private SortedList<Version, SPAction> m_dictRunnableActions;

	private Type ActionBaseType
	{
		get
		{
			if (m_typeAction == null)
			{
				m_typeAction = (SPUtility.GetAttribute(base.Type, typeof(ActionBaseTypeAttribute), bRequired: true) as ActionBaseTypeAttribute).ActionBaseType;
			}
			return m_typeAction;
		}
	}

	internal SPAction RunningAction => m_action;

	internal int TotalSteps => RunnableActions.Count;

	protected IDictionary<Version, SPAction> Actions
	{
		get
		{
			if (m_dictActions == null)
			{
				m_dictActions = new SortedList<Version, SPAction>();
				LoadUpgradeActions();
			}
			return m_dictActions;
		}
	}

	internal IDictionary<Version, SPAction> RunnableActions
	{
		get
		{
			if (m_dictRunnableActions == null)
			{
				m_dictRunnableActions = new SortedList<Version, SPAction>();
				Version version = null;
				Version version2 = null;
				Version version3 = null;
				if (IBuildVersioned != null)
				{
					version = IBuildVersioned.BuildVersion;
				}
				if (ISchemaVersioned != null)
				{
					version2 = ISchemaVersioned.SchemaVersion;
					version3 = ISchemaVersioned.TargetSchemaVersion;
				}
				SPAction sPAction = null;
				Version version4 = null;
				Version version5 = null;
				Version version6 = null;
				foreach (KeyValuePair<Version, SPAction> action in Actions)
				{
					sPAction = action.Value;
					version6 = action.Key;
					base.Log.VerboseTag(2458973u, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Checking action {0}, TargetSchemaVersion {1}", new object[2]
					{
						sPAction.Type,
						(version6 != null) ? version6.ToString(4) : "{null}"
					}));
					bool flag = false;
					bool flag2 = false;
					bool flag3 = false;
					version4 = sPAction.ToBuildVersion;
					version5 = sPAction.FromBuildVersion;
					if (IBuildVersioned == null)
					{
						if (version5 != null)
						{
							sPAction.Log.WarningTag(2458974u, string.Format(CultureInfo.InvariantCulture, "this sequence does not implement IBuildVersioned, and yet action {0} has attribute FromBuild = {1}. It will not take effect. The author of this upgrader needs to review it.", new object[2] { this, version5 }));
						}
						if (version4 != null)
						{
							sPAction.Log.WarningTag(2458975u, string.Format(CultureInfo.InvariantCulture, "this sequence does not implement IBuildVersioned, and yet action {0} has attribute ToBuild = {1}. It will not take effect. The author of this upgrader needs to review it.", new object[2] { this, version4 }));
						}
					}
					if (IBuildVersioned != null)
					{
						if (version4 != null && version5 != null)
						{
							if (version < version4 && version >= version5)
							{
								base.Log.VerboseTag(2458976u, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Action {0}, runnable since Build is in range: verCurrentBuild = {1}, verFromBuild = {2}, verToBuild = {3}", sPAction.Type, version.ToString(4), (version5 != null) ? version5.ToString(4) : "{null}", (version4 != null) ? version4.ToString(4) : "{null}"));
								flag = true;
							}
						}
						else if (version4 != null && version5 != null)
						{
							sPAction.Log.WarningTag(2458977u, string.Format(CultureInfo.InvariantCulture, "This action {0} implements IBuildVersioned, but only has either FromBuild [{1}] or ToBuild [{2}] set but not both.  As a result, it will be treated as a V2V action, which could result in it running when it is not expected.", new object[3]
							{
								sPAction.Type,
								(version5 != null) ? version5.ToString(4) : "{null}",
								(version4 != null) ? version4.ToString(4) : "{null}"
							}));
						}
					}
					if (ISchemaVersioned != null && version6 > version2 && version3 != null && version3 >= version6)
					{
						base.Log.VerboseTag(2458978u, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Action {0}, runnable since Schema is in range: verCurrentSchema = {1}, verTargetSchema = {2}, verSequenceTargetSchema = {3}", sPAction.Type, version2.ToString(4), version6.ToString(4), version3.ToString(4)));
						flag2 = true;
					}
					if (IBuildVersioned != null && version4 != null && version5 != null)
					{
						if (flag)
						{
							base.Log.VerboseTag(2458979u, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Action {0}, runnable since build in range, not checking schema", new object[1] { sPAction.Type }));
							flag3 = true;
						}
					}
					else if (flag2)
					{
						base.Log.VerboseTag(2459008u, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Action {0}, runnable since build not specified, schema in range", new object[1] { sPAction.Type }));
						flag3 = true;
					}
					base.Log.VerboseTag(2459009u, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Action {0} was determined to be {1}: verCurrentBuild = {2}, verFromBuild = {3}, verToBuild = {4}, verCurrentSchema = {5}, verTargetSchema = {6}, verSequenceTargetSchema = {7}", sPAction.Type, flag3 ? "runnable" : "not runnable", (version != null) ? version.ToString(4) : "{null}", (version5 != null) ? version5.ToString(4) : "{null}", (version4 != null) ? version4.ToString(4) : "{null}", (version2 != null) ? version2.ToString(4) : "{null}", (version6 != null) ? version6.ToString(4) : "{null}", (version3 != null) ? version3.ToString(4) : "{null}"));
					if (flag3)
					{
						m_dictRunnableActions.Add(version6, sPAction);
					}
				}
			}
			return m_dictRunnableActions;
		}
	}

	internal List<SPAction> ActionsInternal
	{
		get
		{
			List<SPAction> list = new List<SPAction>();
			foreach (KeyValuePair<Version, SPAction> action in Actions)
			{
				list.Add(action.Value);
			}
			return list;
		}
	}

	public event EventHandler<SPProgressUpdateEventArgs> UpdatingProgress;

	public override void PreUpgrade()
	{
		base.Session.StopEvent += base.StopEventHandlerMethod;
		UpdatingProgress += base.Session.ProgressUpdateEventHandlerMethod;
	}

	public override void Upgrade()
	{
		uint num = 0u;
		uint count = (uint)RunnableActions.Count;
		Version version = null;
		Version version2 = null;
		string text = null;
		bool flag = false;
		TimeSpan actionTimeThresholdInCompatibleMode = SPManager.ActionTimeThresholdInCompatibleMode;
		bool flag2 = IsBackwardsCompatible == TriState.True && base.Session.MajorVersionUpgrade;
		if (ISchemaVersioned != null)
		{
			version2 = ISchemaVersioned.SchemaVersion;
		}
		try
		{
			base.Log.DebugTag(2941849u, "Entering Upgrade Action Sequence");
			foreach (KeyValuePair<Version, SPAction> runnableAction in RunnableActions)
			{
				if (base.Stopped && ISchemaVersioned != null)
				{
					break;
				}
				m_action = runnableAction.Value;
				version = runnableAction.Key;
				text = version.ToString();
				using SPMonitoredScope sPMonitoredScope = new SPMonitoredScope(m_action.Description, (uint)actionTimeThresholdInCompatibleMode.TotalMilliseconds, new SPSqlQueryCounter(), new SPRequestUsageCounter());
				try
				{
					m_action.Log.DebugTag(2941850u, "Entering Upgrade Action");
					if (!base.Session.InActionExecution)
					{
						flag = true;
						base.Session.InActionExecution = true;
					}
					try
					{
						this.UpdatingProgress(this, new SPProgressUpdateEventArgs(base.Object.ToString(), count, ++num));
						m_action.Log.DebugTag(2459010u, "Begin Initialize()");
						m_action.Initialize(base.UpgradableObject, this);
						m_action.Log.DebugTag(2459011u, "End Initialize()");
						if (!m_action.ShouldRun)
						{
							continue;
						}
						if (m_action.Description.Length > 0)
						{
							m_action.Log.InfoTag(2459012u, m_action.Description);
						}
						m_action.Log.DebugTag(2459013u, "Begin Upgrade()");
						m_action.Upgrade();
						m_action.Log.DebugTag(2459014u, "End Upgrade()");
						string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstant.RegValueUpgradeStopTypeName, string.Empty);
						string localMachineRegistryValue2 = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstant.RegValueUpgradeStopSchemaVersion, string.Empty);
						if (localMachineRegistryValue.Equals(base.Type.FullName) && localMachineRegistryValue2.Equals(text))
						{
							throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Manual upgrade stop at delegate type = [{0}] and action version number = [{1}].", new object[2] { localMachineRegistryValue, localMachineRegistryValue2 }));
						}
						try
						{
							if (version2 != null && version2 < version)
							{
								ISchemaVersioned.SchemaVersion = version;
							}
							m_action.Log.DebugTag(2459015u, "Begin Commit()");
							m_action.Commit();
							m_action.Log.DebugTag(2459016u, "End Commit()");
						}
						catch (Exception ex)
						{
							string text2 = string.Format(CultureInfo.InvariantCulture, "Action {0} of {1} failed to commit.", new object[2] { text, base.Type });
							base.Log.ErrorTag(2459017u, text2, ex);
							throw new SPUnrecoverableException(text2, ex);
						}
					}
					catch (Exception ex2)
					{
						string text3 = string.Format(CultureInfo.InvariantCulture, "Action {0} of {1} failed.", new object[2] { text, base.Type });
						base.Log.ErrorTag(2459018u, text3, ex2);
						try
						{
							m_action.Log.DebugTag(2459019u, "Begin Rollback()");
							m_action.Rollback();
							m_action.Log.DebugTag(2459020u, "End Rollback()");
						}
						catch (Exception ex3)
						{
							text3 = string.Format(CultureInfo.InvariantCulture, "Action {0} of {1} failed to rollback.", new object[2] { text, base.Type });
							base.Log.ErrorTag(2459021u, text3, ex3);
							throw new SPUnrecoverableException(text3, ex3);
						}
						throw new SPUpgradeException(text3, ex2);
					}
				}
				finally
				{
					try
					{
						if (m_action != null)
						{
							m_action.Log.DebugTag(2459023u, "Begin Dispose()");
							m_action.Dispose();
							m_action.Log.DebugTag(2459024u, "End Dispose()");
							foreach (ISPScopedPerformanceMonitor monitor in sPMonitoredScope.Monitors)
							{
								m_action.Log.DebugTag(2459025u, string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[2]
								{
									monitor.Name,
									monitor.Value.ToString()
								}));
							}
							if (flag2 && sPMonitoredScope.m_ExecutionTime.ValueIsExcessive)
							{
								if (LocalOnly)
								{
									m_action.Log.DebugTag(2459026u, string.Format(CultureInfo.InvariantCulture, "This action [{0}] took longer than the allowed threshold [{1}] when the sequence [{2}] is in backwards compatible range. But it is OK because this sequence only affects resources on the local machine", new object[3] { m_action, actionTimeThresholdInCompatibleMode, this }));
								}
								else
								{
									m_action.Log.WarningTag(2459027u, string.Format(CultureInfo.InvariantCulture, "This action [{0}] took longer than the allowed threshold [{1}] when the sequence [{2}] is in backwards compatible range.", new object[3] { m_action, actionTimeThresholdInCompatibleMode, this }));
								}
							}
							m_action.Log.DebugTag(2941851u, "Exiting Upgrade Action");
							m_action = null;
							if (flag && base.Session.InActionExecution)
							{
								base.Session.InActionExecution = false;
							}
						}
					}
					catch (SPUpgradeException exception)
					{
						base.Log.ErrorTag(2459028u, "Failed to dispose upgrade action " + text + ".", exception);
					}
				}
			}
		}
		finally
		{
			base.Log.DebugTag(2941852u, "Exiting Upgrade Action Sequence");
		}
	}

	public override void PostUpgrade()
	{
		base.Session.StopEvent -= base.StopEventHandlerMethod;
	}

	private void LoadUpgradeActions()
	{
		try
		{
			Assembly assembly = Assembly.GetAssembly(ActionBaseType);
			base.Log.DebugTag(2459029u, assembly.FullName);
			Type[] types = assembly.GetTypes();
			Type[] array = types;
			foreach (Type type in array)
			{
				if (type.IsSubclassOf(ActionBaseType) && !type.IsAbstract)
				{
					base.Log.VerboseTag(2459030u, "Adding upgrade action [" + type.FullName + "].");
					AddUpgradeActionInstance(type);
				}
			}
			if (m_dictActions.Count == 0 && !PlaceHolderSequence)
			{
				base.Log.InfoTag(2459031u, string.Format(CultureInfo.InvariantCulture, "No actions were found for Sequence [{0}], which has a action base type of [{1}] from assembly [{2}]. The Sequence class and the Action base type class must be from the same assembly. If this sequence is currently intended to be a placeholder, consider overriding PlaceHolderSequence to return true.", new object[3] { this, ActionBaseType, assembly }));
			}
		}
		catch (ReflectionTypeLoadException ex)
		{
			Exception[] loaderExceptions = ex.LoaderExceptions;
			Exception[] array2 = loaderExceptions;
			foreach (Exception exception in array2)
			{
				base.Log.ErrorTag(2459032u, string.Format(CultureInfo.InvariantCulture, "Failed to call GetTypes()"), exception);
			}
			SPUpgradeException ex2 = new SPUpgradeException(SPResource.GetString("UpgradeGetTypesFailed"));
			throw ex2;
		}
		catch (Exception exception2)
		{
			base.Log.ErrorTag(2459033u, string.Format(CultureInfo.InvariantCulture, "Failed to call GetTypes()"), exception2);
			throw;
		}
	}

	private void AddUpgradeActionInstance(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (!type.IsSubclassOf(typeof(SPAction)))
		{
			throw new ArgumentException("Argument type must be a subclass of SPAction.");
		}
		ConstructorInfo constructor = type.GetConstructor(Type.EmptyTypes);
		if (constructor == null)
		{
			string text = "SPAction type [" + type.FullName + "] has no default constructor.";
			base.Log.ErrorTag(2459034u, text);
			throw new SPDefaultConstructorException(text);
		}
		SPAction sPAction = null;
		try
		{
			sPAction = (SPAction)constructor.Invoke(SPConstant.EmptyObjectArray);
		}
		catch (Exception ex)
		{
			string text2 = "Default constructor of upgrade action type [" + type.FullName + "] threw an exception.";
			base.Log.ErrorTag(2459035u, text2, ex);
			throw new SPDefaultConstructorException(text2, ex);
		}
		if (IBuildVersioned != null && ISchemaVersioned == null && (sPAction.FromBuildVersion == null || sPAction.ToBuildVersion == null))
		{
			throw new SPMissingAttributeException("The TargetSchemaVersion Attribute for class [" + type.FullName + "] requires To and From build information.");
		}
		if (m_dictActions.ContainsKey(sPAction.TargetSchemaVersion))
		{
			string msg = "Duplicate schema version found [" + sPAction.TargetSchemaVersion.ToString() + "] for class [" + type.FullName + "].";
			throw new SPDuplicateSchemaVersionException(msg);
		}
		m_dictActions[sPAction.TargetSchemaVersion] = sPAction;
	}

	internal List<typeAction> GetActionsAs<typeAction>() where typeAction : SPAction
	{
		List<typeAction> list = new List<typeAction>();
		foreach (KeyValuePair<Version, SPAction> action in Actions)
		{
			list.Add(action.Value as typeAction);
		}
		return list;
	}
}
