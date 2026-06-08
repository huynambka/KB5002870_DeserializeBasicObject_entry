using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Utilities;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class EventReceiverUtility
{
	public delegate void ItemEventReceiverCodeToRun(SPListItem item);

	public delegate void ItemEventReceiverCodeToRunProps(SPItemEventProperties properties);

	public delegate void ListEventReceiverCodeToRun(SPList list);

	public delegate void WebEventReceiverCodeToRun(SPWeb web);

	private class DisabledEventFiringScope : SPEventReceiverBase, IDisposable
	{
		private bool m_eventfiringenabled;

		private SPMonitoredScope m_scope;

		public DisabledEventFiringScope()
			: this(string.Empty)
		{
		}

		public DisabledEventFiringScope(string scopeName)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			if (!string.IsNullOrEmpty(scopeName))
			{
				m_scope = new SPMonitoredScope(scopeName);
			}
			m_eventfiringenabled = ((SPEventReceiverBase)this).EventFiringEnabled;
			if (m_eventfiringenabled)
			{
				((SPEventReceiverBase)this).EventFiringEnabled = false;
			}
		}

		public void Dispose()
		{
			if (m_eventfiringenabled)
			{
				((SPEventReceiverBase)this).EventFiringEnabled = true;
			}
			if (m_scope != null)
			{
				m_scope.Dispose();
				m_scope = null;
			}
		}
	}

	private class EnabledEventFiringScope : SPEventReceiverBase, IDisposable
	{
		private bool m_eventfiringenabled;

		private SPMonitoredScope m_scope;

		public EnabledEventFiringScope()
			: this(string.Empty)
		{
		}

		public EnabledEventFiringScope(string scopeName)
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			if (!string.IsNullOrEmpty(scopeName))
			{
				m_scope = new SPMonitoredScope(scopeName);
			}
			m_eventfiringenabled = ((SPEventReceiverBase)this).EventFiringEnabled;
			if (!m_eventfiringenabled)
			{
				((SPEventReceiverBase)this).EventFiringEnabled = true;
			}
		}

		public void Dispose()
		{
			if (!m_eventfiringenabled)
			{
				((SPEventReceiverBase)this).EventFiringEnabled = false;
			}
			if (m_scope != null)
			{
				m_scope.Dispose();
				m_scope = null;
			}
		}
	}

	internal static IDisposable GetDisabledEventFiringScope(string scopeName)
	{
		return new DisabledEventFiringScope(scopeName);
	}

	internal static IDisposable GetDisabledEventFiringScope()
	{
		return new DisabledEventFiringScope();
	}

	internal static IDisposable GetEnabledEventFiringScope(string scopeName)
	{
		return new EnabledEventFiringScope(scopeName);
	}

	internal static IDisposable GetEnabledEventFiringScope()
	{
		return new EnabledEventFiringScope();
	}

	public static bool RunAndHandleVersionConflicts(string eventReceiverName, SPItemEventProperties properties, ItemEventReceiverCodeToRun codeToRun)
	{
		return RunAndHandleVersionConflictsProps(eventReceiverName, properties, delegate(SPItemEventProperties props)
		{
			codeToRun(props.ListItem);
		});
	}

	public static bool RunAndHandleVersionConflictsProps(string eventReceiverName, SPItemEventProperties properties, ItemEventReceiverCodeToRunProps codeToRun)
	{
		return RunAndHandleVersionConflictsExProps(new MonitoredScopeWrapper(eventReceiverName), disableEventFiring: true, properties, codeToRun);
	}

	internal static bool RunAndHandleVersionConflictsEx(MonitoredScopeWrapper monitoredScopeWrapper, bool disableEventFiring, SPItemEventProperties properties, ItemEventReceiverCodeToRun codeToRun, bool shouldRetryTwice = false)
	{
		return RunAndHandleVersionConflictsExProps(monitoredScopeWrapper, disableEventFiring, properties, delegate(SPItemEventProperties props)
		{
			codeToRun(props.ListItem);
		}, shouldRetryTwice);
	}

	internal static bool RunAndHandleVersionConflictsExProps(MonitoredScopeWrapper monitoredScopeWrapper, bool disableEventFiring, SPItemEventProperties properties, ItemEventReceiverCodeToRunProps codeToRun, bool shouldRetryTwice = false)
	{
		return RunItemEventReceiverExProps(handleVersionConflicts: true, monitoredScopeWrapper, disableEventFiring, properties, codeToRun, shouldRetryTwice);
	}

	public static bool RunItemEventReceiver(string eventReceiverName, SPItemEventProperties properties, ItemEventReceiverCodeToRun codeToRun)
	{
		return RunItemEventReceiverProps(eventReceiverName, properties, delegate(SPItemEventProperties props)
		{
			codeToRun(props.ListItem);
		});
	}

	public static bool RunItemEventReceiverProps(string eventReceiverName, SPItemEventProperties properties, ItemEventReceiverCodeToRunProps codeToRun)
	{
		return RunItemEventReceiverExProps(new MonitoredScopeWrapper(eventReceiverName), disableEventFiring: false, properties, codeToRun);
	}

	internal static bool RunItemEventReceiverEx(MonitoredScopeWrapper monitoredScopeWrapper, bool disableEventFiring, SPItemEventProperties properties, ItemEventReceiverCodeToRun codeToRun)
	{
		return RunItemEventReceiverExProps(monitoredScopeWrapper, disableEventFiring, properties, delegate(SPItemEventProperties props)
		{
			codeToRun(props.ListItem);
		});
	}

	internal static bool RunItemEventReceiverExProps(MonitoredScopeWrapper monitoredScopeWrapper, bool disableEventFiring, SPItemEventProperties properties, ItemEventReceiverCodeToRunProps codeToRun)
	{
		return RunItemEventReceiverExProps(handleVersionConflicts: false, monitoredScopeWrapper, disableEventFiring, properties, codeToRun);
	}

	private static bool RunItemEventReceiverEx(bool handleVersionConflicts, MonitoredScopeWrapper monitoredScopeWrapper, bool disableEventFiring, SPItemEventProperties properties, ItemEventReceiverCodeToRun codeToRun)
	{
		return RunItemEventReceiverExProps(handleVersionConflicts, monitoredScopeWrapper, disableEventFiring, properties, delegate(SPItemEventProperties props)
		{
			codeToRun(props.ListItem);
		});
	}

	private static bool RunItemEventReceiverExProps(bool handleVersionConflicts, MonitoredScopeWrapper monitoredScopeWrapper, bool disableEventFiring, SPItemEventProperties properties, ItemEventReceiverCodeToRunProps codeToRun, bool shouldRetryTwice = false)
	{
		//IL_0109: Expected O, but got Unknown
		//IL_0208: Expected O, but got Unknown
		if (monitoredScopeWrapper == null)
		{
			monitoredScopeWrapper = new MonitoredScopeWrapper("item event receiver");
		}
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (codeToRun == null)
		{
			throw new ArgumentNullException("codeToRun");
		}
		string scopeName = monitoredScopeWrapper.ScopeName;
		if (properties.ListItemId <= 0 || properties.ListId == Guid.Empty)
		{
			ULS.SendTraceTag(1630696555u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Verbose, "Skipping {0} because properties.ListItem == null. This may happen for new items, e.g. items w/missing required properties or w/required c/o. Generally ignoreable assuming appropriate this scenarios is covered by other events.", scopeName);
			return false;
		}
		if (!SPKillSwitch.IsActivated(new Guid("{204594d0-b44a-4bf6-90fd-ad2b5f5c8928}"), "3/23/2018", "allow for two version conflict resolution retries"))
		{
			using (disableEventFiring ? GetDisabledEventFiringScope() : null)
			{
				int num = (handleVersionConflicts ? ((!shouldRetryTwice) ? 1 : 2) : 0);
				while (true)
				{
					try
					{
						monitoredScopeWrapper.RunWithMonitoredScope(delegate
						{
							codeToRun(properties);
						});
					}
					catch (SPException ex)
					{
						SPException ex2 = ex;
						if (IsVersionConflictException((Exception)(object)ex2))
						{
							ULS.SendTraceTag(880372791u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "Version conflict occurred while calling Update() on an SPSite/SPWeb/SPList/SPListItem in RunAndHandleVersionConflicts for {1}.  There may be an event receiver registered which is creating new SPSite/SPWeb/SPList/SPListItem instances and calling Update() on the object(s) used in this event receiver.  This will have a significant impact on server performance if it happens consistently.  Exception: {0}", ((object)ex2).ToString(), scopeName);
							if (num <= 0)
							{
								ULS.SendTraceTag(36966431u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Attempt to handle version conflict failed. handleVersionConflicts: {0}, shouldRetryTwice: {1}, Exception: {2}", handleVersionConflicts.ToString(), shouldRetryTwice.ToString(), ((object)ex2).ToString());
								throw;
							}
							num = checked(num - 1);
							properties.InvalidateWeb();
							continue;
						}
						ULS.SendTraceTag(1337311u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Non-version conflict error in RunItemEventReceiverExProps.  Exception: {0}", ((object)ex2).ToString());
						throw;
					}
					break;
				}
			}
		}
		else
		{
			using (disableEventFiring ? GetDisabledEventFiringScope() : null)
			{
				try
				{
					monitoredScopeWrapper.RunWithMonitoredScope(delegate
					{
						codeToRun(properties);
					});
				}
				catch (SPException ex3)
				{
					SPException ex4 = ex3;
					if (!handleVersionConflicts || !IsVersionConflictException((Exception)(object)ex4))
					{
						ULS.SendTraceTag(36966433u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Non-version conflict error in RunItemEventReceiverExProps.  Exception: {0}", ((object)ex4).ToString());
						throw;
					}
					ULS.SendTraceTag(36966432u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "Version conflict occurred while calling Update() on an SPSite/SPWeb/SPList/SPListItem in RunAndHandleVersionConflicts for {1}.  There may be an event receiver registered which is creating new SPSite/SPWeb/SPList/SPListItem instances and calling Update() on the object(s) used in this event receiver.  This will have a significant impact on server performance if it happens consistently.  Exception: {0}", ((object)ex4).ToString(), scopeName);
					properties.InvalidateWeb();
					monitoredScopeWrapper.RunWithMonitoredScope(delegate
					{
						codeToRun(properties);
					});
				}
			}
		}
		return true;
	}

	public static void RunAndHandleVersionConflicts(SPListEventProperties properties, ListEventReceiverCodeToRun codeToRun)
	{
		//IL_002b: Expected O, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (codeToRun == null)
		{
			throw new ArgumentNullException("codeToRun");
		}
		try
		{
			codeToRun(properties.List);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (IsVersionConflictException((Exception)(object)ex2))
			{
				ULS.SendTraceTag(880372792u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "Version conflict occurred while calling Update() on an SPSite/SPWeb/SPList/SPListItem in RunAndHandleVersionConflicts.  There may be an event receiver registered which is creating new SPSite/SPWeb/SPList/SPListItem instances and calling Update() on the object(s) used in this event receiver.  This will have a significant impact on server performance if it happens consistently.  Exception: {0}", ((object)ex2).ToString());
				properties.InvalidateWeb();
				codeToRun(properties.List);
				return;
			}
			ULS.SendTraceTag(1337312u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Non-version conflict error in RunAndHandleVersionConflicts.  Exception: {0}", ((object)ex2).ToString());
			throw;
		}
	}

	public static void RunAndHandleVersionConflicts(SPWebEventProperties properties, WebEventReceiverCodeToRun codeToRun)
	{
		//IL_002b: Expected O, but got Unknown
		if (properties == null)
		{
			throw new ArgumentNullException("properties");
		}
		if (codeToRun == null)
		{
			throw new ArgumentNullException("codeToRun");
		}
		try
		{
			codeToRun(properties.Web);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			if (IsVersionConflictException((Exception)(object)ex2))
			{
				ULS.SendTraceTag(880372793u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Monitorable, "Version conflict occurred while calling Update() on an SPSite/SPWeb/SPList/SPListItem in RunAndHandleVersionConflicts.  There may be an event receiver registered which is creating new SPSite/SPWeb/SPList/SPListItem instances and calling Update() on the object(s) used in this event receiver.  This will have a significant impact on server performance if it happens consistently.  Exception: {0}", ((object)ex2).ToString());
				properties.InvalidateWeb();
				codeToRun(properties.Web);
				return;
			}
			ULS.SendTraceTag(1337313u, ULSCat.msoulscat_OSRV_General, ULSTraceLevel.Unexpected, "Non-version conflict error in RunAndHandleVersionConflicts.  Exception: {0}", ((object)ex2).ToString());
			throw;
		}
	}

	public static bool IsVersionConflictException(Exception e)
	{
		return SPUtility.IsSaveConflictException(e);
	}
}
