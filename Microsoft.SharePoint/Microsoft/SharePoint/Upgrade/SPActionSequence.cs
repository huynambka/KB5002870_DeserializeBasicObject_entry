using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003061 RID: 12385
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPActionSequence : SPSequence
	{
		// Token: 0x17009A38 RID: 39480
		// (get) Token: 0x0601DF6F RID: 122735 RVA: 0x00A57E21 File Offset: 0x00A56021
		private Type ActionBaseType
		{
			get
			{
				if (this.m_typeAction == null)
				{
					this.m_typeAction = (SPUtility.GetAttribute(base.Type, typeof(ActionBaseTypeAttribute), true) as ActionBaseTypeAttribute).ActionBaseType;
				}
				return this.m_typeAction;
			}
		}

		// Token: 0x17009A39 RID: 39481
		// (get) Token: 0x0601DF70 RID: 122736 RVA: 0x00A57E5D File Offset: 0x00A5605D
		internal SPAction RunningAction
		{
			get
			{
				return this.m_action;
			}
		}

		// Token: 0x17009A3A RID: 39482
		// (get) Token: 0x0601DF71 RID: 122737 RVA: 0x00A57E65 File Offset: 0x00A56065
		internal int TotalSteps
		{
			get
			{
				return this.RunnableActions.Count;
			}
		}

		// Token: 0x17009A3B RID: 39483
		// (get) Token: 0x0601DF72 RID: 122738 RVA: 0x00A57E72 File Offset: 0x00A56072
		protected IDictionary<Version, SPAction> Actions
		{
			get
			{
				if (this.m_dictActions == null)
				{
					this.m_dictActions = new SortedList<Version, SPAction>();
					this.LoadUpgradeActions();
				}
				return this.m_dictActions;
			}
		}

		// Token: 0x17009A3C RID: 39484
		// (get) Token: 0x0601DF73 RID: 122739 RVA: 0x00A57E94 File Offset: 0x00A56094
		internal IDictionary<Version, SPAction> RunnableActions
		{
			get
			{
				if (this.m_dictRunnableActions == null)
				{
					this.m_dictRunnableActions = new SortedList<Version, SPAction>();
					Version version = null;
					Version version2 = null;
					Version version3 = null;
					if (this.IBuildVersioned != null)
					{
						version = this.IBuildVersioned.BuildVersion;
					}
					if (this.ISchemaVersioned != null)
					{
						version2 = this.ISchemaVersioned.SchemaVersion;
						version3 = this.ISchemaVersioned.TargetSchemaVersion;
					}
					foreach (KeyValuePair<Version, SPAction> keyValuePair in this.Actions)
					{
						SPAction value = keyValuePair.Value;
						Version key = keyValuePair.Key;
						base.Log.VerboseTag(2458973U, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Checking action {0}, TargetSchemaVersion {1}", new object[]
						{
							value.Type,
							(key != null) ? key.ToString(4) : "{null}"
						}));
						bool flag = false;
						bool flag2 = false;
						bool flag3 = false;
						Version toBuildVersion = value.ToBuildVersion;
						Version fromBuildVersion = value.FromBuildVersion;
						if (this.IBuildVersioned == null)
						{
							if (fromBuildVersion != null)
							{
								value.Log.WarningTag(2458974U, string.Format(CultureInfo.InvariantCulture, "this sequence does not implement IBuildVersioned, and yet action {0} has attribute FromBuild = {1}. It will not take effect. The author of this upgrader needs to review it.", new object[] { this, fromBuildVersion }));
							}
							if (toBuildVersion != null)
							{
								value.Log.WarningTag(2458975U, string.Format(CultureInfo.InvariantCulture, "this sequence does not implement IBuildVersioned, and yet action {0} has attribute ToBuild = {1}. It will not take effect. The author of this upgrader needs to review it.", new object[] { this, toBuildVersion }));
							}
						}
						if (this.IBuildVersioned != null)
						{
							if (toBuildVersion != null && fromBuildVersion != null)
							{
								if (version < toBuildVersion && version >= fromBuildVersion)
								{
									base.Log.VerboseTag(2458976U, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Action {0}, runnable since Build is in range: verCurrentBuild = {1}, verFromBuild = {2}, verToBuild = {3}", new object[]
									{
										value.Type,
										version.ToString(4),
										(fromBuildVersion != null) ? fromBuildVersion.ToString(4) : "{null}",
										(toBuildVersion != null) ? toBuildVersion.ToString(4) : "{null}"
									}));
									flag = true;
								}
							}
							else if (toBuildVersion != null && fromBuildVersion != null)
							{
								value.Log.WarningTag(2458977U, string.Format(CultureInfo.InvariantCulture, "This action {0} implements IBuildVersioned, but only has either FromBuild [{1}] or ToBuild [{2}] set but not both.  As a result, it will be treated as a V2V action, which could result in it running when it is not expected.", new object[]
								{
									value.Type,
									(fromBuildVersion != null) ? fromBuildVersion.ToString(4) : "{null}",
									(toBuildVersion != null) ? toBuildVersion.ToString(4) : "{null}"
								}));
							}
						}
						if (this.ISchemaVersioned != null && key > version2 && version3 != null && version3 >= key)
						{
							base.Log.VerboseTag(2458978U, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Action {0}, runnable since Schema is in range: verCurrentSchema = {1}, verTargetSchema = {2}, verSequenceTargetSchema = {3}", new object[]
							{
								value.Type,
								version2.ToString(4),
								key.ToString(4),
								version3.ToString(4)
							}));
							flag2 = true;
						}
						if (this.IBuildVersioned != null && toBuildVersion != null && fromBuildVersion != null)
						{
							if (flag)
							{
								base.Log.VerboseTag(2458979U, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Action {0}, runnable since build in range, not checking schema", new object[] { value.Type }));
								flag3 = true;
							}
						}
						else if (flag2)
						{
							base.Log.VerboseTag(2459008U, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Action {0}, runnable since build not specified, schema in range", new object[] { value.Type }));
							flag3 = true;
						}
						base.Log.VerboseTag(2459009U, string.Format(CultureInfo.InvariantCulture, "RunnableActions: Action {0} was determined to be {1}: verCurrentBuild = {2}, verFromBuild = {3}, verToBuild = {4}, verCurrentSchema = {5}, verTargetSchema = {6}, verSequenceTargetSchema = {7}", new object[]
						{
							value.Type,
							flag3 ? "runnable" : "not runnable",
							(version != null) ? version.ToString(4) : "{null}",
							(fromBuildVersion != null) ? fromBuildVersion.ToString(4) : "{null}",
							(toBuildVersion != null) ? toBuildVersion.ToString(4) : "{null}",
							(version2 != null) ? version2.ToString(4) : "{null}",
							(key != null) ? key.ToString(4) : "{null}",
							(version3 != null) ? version3.ToString(4) : "{null}"
						}));
						if (flag3)
						{
							this.m_dictRunnableActions.Add(key, value);
						}
					}
				}
				return this.m_dictRunnableActions;
			}
		}

		// Token: 0x0601DF74 RID: 122740 RVA: 0x00A583A4 File Offset: 0x00A565A4
		public override void PreUpgrade()
		{
			base.Session.StopEvent += base.StopEventHandlerMethod;
			this.UpdatingProgress += base.Session.ProgressUpdateEventHandlerMethod;
		}

		// Token: 0x0601DF75 RID: 122741 RVA: 0x00A583D4 File Offset: 0x00A565D4
		public override void Upgrade()
		{
			uint num = 0U;
			uint count = (uint)this.RunnableActions.Count;
			Version version = null;
			string text = null;
			bool flag = false;
			TimeSpan actionTimeThresholdInCompatibleMode = SPManager.ActionTimeThresholdInCompatibleMode;
			bool flag2 = this.IsBackwardsCompatible == TriState.True && base.Session.MajorVersionUpgrade;
			if (this.ISchemaVersioned != null)
			{
				version = this.ISchemaVersioned.SchemaVersion;
			}
			try
			{
				base.Log.DebugTag(2941849U, "Entering Upgrade Action Sequence");
				foreach (KeyValuePair<Version, SPAction> keyValuePair in this.RunnableActions)
				{
					if (base.Stopped && this.ISchemaVersioned != null)
					{
						break;
					}
					this.m_action = keyValuePair.Value;
					Version key = keyValuePair.Key;
					text = key.ToString();
					using (SPMonitoredScope spmonitoredScope = new SPMonitoredScope(this.m_action.Description, (uint)actionTimeThresholdInCompatibleMode.TotalMilliseconds, new ISPScopedPerformanceMonitor[]
					{
						new SPSqlQueryCounter(),
						new SPRequestUsageCounter()
					}))
					{
						try
						{
							this.m_action.Log.DebugTag(2941850U, "Entering Upgrade Action");
							if (!base.Session.InActionExecution)
							{
								flag = true;
								base.Session.InActionExecution = true;
							}
							try
							{
								this.UpdatingProgress(this, new SPProgressUpdateEventArgs(base.Object.ToString(), count, num += 1U));
								this.m_action.Log.DebugTag(2459010U, "Begin Initialize()");
								this.m_action.Initialize(base.UpgradableObject, this);
								this.m_action.Log.DebugTag(2459011U, "End Initialize()");
								if (this.m_action.ShouldRun)
								{
									if (this.m_action.Description.Length > 0)
									{
										this.m_action.Log.InfoTag(2459012U, this.m_action.Description);
									}
									this.m_action.Log.DebugTag(2459013U, "Begin Upgrade()");
									this.m_action.Upgrade();
									this.m_action.Log.DebugTag(2459014U, "End Upgrade()");
									string localMachineRegistryValue = SPUtilityInternal.GetLocalMachineRegistryValue<string>(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstant.RegValueUpgradeStopTypeName, string.Empty);
									string localMachineRegistryValue2 = SPUtilityInternal.GetLocalMachineRegistryValue<string>(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", SPConstant.RegValueUpgradeStopSchemaVersion, string.Empty);
									if (localMachineRegistryValue.Equals(base.Type.FullName) && localMachineRegistryValue2.Equals(text))
									{
										throw new SPUpgradeException(string.Format(CultureInfo.InvariantCulture, "Manual upgrade stop at delegate type = [{0}] and action version number = [{1}].", new object[] { localMachineRegistryValue, localMachineRegistryValue2 }));
									}
									try
									{
										if (version != null && version < key)
										{
											this.ISchemaVersioned.SchemaVersion = key;
										}
										this.m_action.Log.DebugTag(2459015U, "Begin Commit()");
										this.m_action.Commit();
										this.m_action.Log.DebugTag(2459016U, "End Commit()");
									}
									catch (Exception ex)
									{
										string text2 = string.Format(CultureInfo.InvariantCulture, "Action {0} of {1} failed to commit.", new object[] { text, base.Type });
										base.Log.ErrorTag(2459017U, text2, ex);
										throw new SPUnrecoverableException(text2, ex);
									}
								}
							}
							catch (Exception ex2)
							{
								string text3 = string.Format(CultureInfo.InvariantCulture, "Action {0} of {1} failed.", new object[] { text, base.Type });
								base.Log.ErrorTag(2459018U, text3, ex2);
								try
								{
									this.m_action.Log.DebugTag(2459019U, "Begin Rollback()");
									this.m_action.Rollback();
									this.m_action.Log.DebugTag(2459020U, "End Rollback()");
								}
								catch (Exception ex3)
								{
									text3 = string.Format(CultureInfo.InvariantCulture, "Action {0} of {1} failed to rollback.", new object[] { text, base.Type });
									base.Log.ErrorTag(2459021U, text3, ex3);
									throw new SPUnrecoverableException(text3, ex3);
								}
								throw new SPUpgradeException(text3, ex2);
							}
						}
						finally
						{
							try
							{
								if (this.m_action != null)
								{
									this.m_action.Log.DebugTag(2459023U, "Begin Dispose()");
									this.m_action.Dispose();
									this.m_action.Log.DebugTag(2459024U, "End Dispose()");
									foreach (ISPPerformanceMonitor ispperformanceMonitor in spmonitoredScope.Monitors)
									{
										ISPScopedPerformanceMonitor ispscopedPerformanceMonitor = (ISPScopedPerformanceMonitor)ispperformanceMonitor;
										this.m_action.Log.DebugTag(2459025U, string.Format(CultureInfo.InvariantCulture, "{0}={1}", new object[]
										{
											ispscopedPerformanceMonitor.Name,
											ispscopedPerformanceMonitor.Value.ToString()
										}));
									}
									if (flag2 && spmonitoredScope.m_ExecutionTime.ValueIsExcessive)
									{
										if (this.LocalOnly)
										{
											this.m_action.Log.DebugTag(2459026U, string.Format(CultureInfo.InvariantCulture, "This action [{0}] took longer than the allowed threshold [{1}] when the sequence [{2}] is in backwards compatible range. But it is OK because this sequence only affects resources on the local machine", new object[] { this.m_action, actionTimeThresholdInCompatibleMode, this }));
										}
										else
										{
											this.m_action.Log.WarningTag(2459027U, string.Format(CultureInfo.InvariantCulture, "This action [{0}] took longer than the allowed threshold [{1}] when the sequence [{2}] is in backwards compatible range.", new object[] { this.m_action, actionTimeThresholdInCompatibleMode, this }));
										}
									}
									this.m_action.Log.DebugTag(2941851U, "Exiting Upgrade Action");
									this.m_action = null;
									if (flag && base.Session.InActionExecution)
									{
										base.Session.InActionExecution = false;
									}
								}
							}
							catch (SPUpgradeException ex4)
							{
								base.Log.ErrorTag(2459028U, "Failed to dispose upgrade action " + text + ".", ex4);
							}
						}
					}
				}
			}
			finally
			{
				base.Log.DebugTag(2941852U, "Exiting Upgrade Action Sequence");
			}
		}

		// Token: 0x0601DF76 RID: 122742 RVA: 0x00A58AF8 File Offset: 0x00A56CF8
		public override void PostUpgrade()
		{
			base.Session.StopEvent -= base.StopEventHandlerMethod;
		}

		// Token: 0x140000D8 RID: 216
		// (add) Token: 0x0601DF77 RID: 122743 RVA: 0x00A58B14 File Offset: 0x00A56D14
		// (remove) Token: 0x0601DF78 RID: 122744 RVA: 0x00A58B4C File Offset: 0x00A56D4C
		public event EventHandler<SPProgressUpdateEventArgs> UpdatingProgress;

		// Token: 0x0601DF79 RID: 122745 RVA: 0x00A58B84 File Offset: 0x00A56D84
		private void LoadUpgradeActions()
		{
			try
			{
				Assembly assembly = Assembly.GetAssembly(this.ActionBaseType);
				base.Log.DebugTag(2459029U, assembly.FullName);
				Type[] types = assembly.GetTypes();
				foreach (Type type in types)
				{
					if (type.IsSubclassOf(this.ActionBaseType) && !type.IsAbstract)
					{
						base.Log.VerboseTag(2459030U, "Adding upgrade action [" + type.FullName + "].");
						this.AddUpgradeActionInstance(type);
					}
				}
				if (this.m_dictActions.Count == 0 && !this.PlaceHolderSequence)
				{
					base.Log.InfoTag(2459031U, string.Format(CultureInfo.InvariantCulture, "No actions were found for Sequence [{0}], which has a action base type of [{1}] from assembly [{2}]. The Sequence class and the Action base type class must be from the same assembly. If this sequence is currently intended to be a placeholder, consider overriding PlaceHolderSequence to return true.", new object[] { this, this.ActionBaseType, assembly }));
				}
			}
			catch (ReflectionTypeLoadException ex)
			{
				Exception[] loaderExceptions = ex.LoaderExceptions;
				foreach (Exception ex2 in loaderExceptions)
				{
					base.Log.ErrorTag(2459032U, string.Format(CultureInfo.InvariantCulture, "Failed to call GetTypes()", new object[0]), ex2);
				}
				SPUpgradeException ex3 = new SPUpgradeException(SPResource.GetString("UpgradeGetTypesFailed", new object[0]));
				throw ex3;
			}
			catch (Exception ex4)
			{
				base.Log.ErrorTag(2459033U, string.Format(CultureInfo.InvariantCulture, "Failed to call GetTypes()", new object[0]), ex4);
				throw;
			}
		}

		// Token: 0x0601DF7A RID: 122746 RVA: 0x00A58D20 File Offset: 0x00A56F20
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
				base.Log.ErrorTag(2459034U, text);
				throw new SPDefaultConstructorException(text);
			}
			SPAction spaction = null;
			try
			{
				spaction = (SPAction)constructor.Invoke(SPConstant.EmptyObjectArray);
			}
			catch (Exception ex)
			{
				string text2 = "Default constructor of upgrade action type [" + type.FullName + "] threw an exception.";
				base.Log.ErrorTag(2459035U, text2, ex);
				throw new SPDefaultConstructorException(text2, ex);
			}
			if (this.IBuildVersioned != null && this.ISchemaVersioned == null && (spaction.FromBuildVersion == null || spaction.ToBuildVersion == null))
			{
				throw new SPMissingAttributeException("The TargetSchemaVersion Attribute for class [" + type.FullName + "] requires To and From build information.");
			}
			if (this.m_dictActions.ContainsKey(spaction.TargetSchemaVersion))
			{
				string text3 = string.Concat(new string[]
				{
					"Duplicate schema version found [",
					spaction.TargetSchemaVersion.ToString(),
					"] for class [",
					type.FullName,
					"]."
				});
				throw new SPDuplicateSchemaVersionException(text3);
			}
			this.m_dictActions[spaction.TargetSchemaVersion] = spaction;
		}

		// Token: 0x0601DF7B RID: 122747 RVA: 0x00A58EB4 File Offset: 0x00A570B4
		internal List<typeAction> GetActionsAs<typeAction>() where typeAction : SPAction
		{
			List<typeAction> list = new List<typeAction>();
			foreach (KeyValuePair<Version, SPAction> keyValuePair in this.Actions)
			{
				list.Add(keyValuePair.Value as typeAction);
			}
			return list;
		}

		// Token: 0x17009A3D RID: 39485
		// (get) Token: 0x0601DF7C RID: 122748 RVA: 0x00A58F18 File Offset: 0x00A57118
		internal List<SPAction> ActionsInternal
		{
			get
			{
				List<SPAction> list = new List<SPAction>();
				foreach (KeyValuePair<Version, SPAction> keyValuePair in this.Actions)
				{
					list.Add(keyValuePair.Value);
				}
				return list;
			}
		}

		// Token: 0x04019096 RID: 102550
		private Type m_typeAction;

		// Token: 0x04019097 RID: 102551
		private SPAction m_action;

		// Token: 0x04019098 RID: 102552
		private SortedList<Version, SPAction> m_dictActions;

		// Token: 0x04019099 RID: 102553
		private SortedList<Version, SPAction> m_dictRunnableActions;
	}
}
