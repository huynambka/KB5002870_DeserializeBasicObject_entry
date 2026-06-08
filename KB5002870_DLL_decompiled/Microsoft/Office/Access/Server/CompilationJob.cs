using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.Utilities.Win32;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal class CompilationJob
{
	private static TimeSpan ServerObjectLastUpdatedInterval = new TimeSpan(0, 0, 30);

	private Uri m_uri;

	private string m_userName;

	private SPUserToken m_userToken;

	private bool m_forceRecompile;

	private bool m_hasLock;

	private List<Guid> m_lockedLists = new List<Guid>();

	private DateTime m_lockTime;

	private Guid m_correlationId;

	private bool m_elevatePrivilege;

	public Uri Uri => m_uri;

	public string UserName => m_userName;

	public SPUserToken UserToken => m_userToken;

	public bool ForceRecompile
	{
		get
		{
			return m_forceRecompile;
		}
		set
		{
			m_forceRecompile = value;
		}
	}

	public CompilationJob(Uri uri, SPUser user, Guid correlationId)
		: this(uri, user, correlationId, elevatePrivilege: false)
	{
	}

	public CompilationJob(Uri uri, SPUser user, Guid correlationId, bool elevatePrivilege)
	{
		m_uri = uri;
		m_userName = ((SPPrincipal)user).Name;
		m_userToken = user.UserToken;
		m_correlationId = correlationId;
		m_elevatePrivilege = elevatePrivilege;
	}

	public void Start(object state)
	{
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Expected O, but got Unknown
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Expected O, but got Unknown
		DateTime now = DateTime.Now;
		MSysAsoItem compilationStatus = null;
		CompilerManager manager = null;
		bool jobSucceeded = true;
		string name = Thread.CurrentThread.CurrentUICulture.Name;
		string name2 = Thread.CurrentThread.CurrentCulture.Name;
		try
		{
			CodeToRunElevated val = null;
			ULS.CorrelationStart(m_correlationId);
			SPSite site = null;
			SPWeb web = null;
			try
			{
				ULS.SendTraceTag(1701275445u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.Start: *** Job Started ***. Site: '{0}'. User: '{1}'.", Uri.AbsoluteUri, UserName);
				if (!m_hasLock)
				{
					return;
				}
				if (m_elevatePrivilege)
				{
					ULS.SendTraceTag(1731355188u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.Start: RunWithElevatedPrivileges starts.");
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							//IL_0016: Unknown result type (might be due to invalid IL or missing references)
							//IL_0020: Expected O, but got Unknown
							site = new SPSite(Uri.AbsoluteUri);
							web = site.OpenWeb();
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
				else
				{
					site = new SPSite(Uri.AbsoluteUri, UserToken);
					web = site.OpenWeb();
				}
				GlobalizationUtilities.SetThreadCultures(web);
				MSysAso msysAso = new MSysAso(web);
				compilationStatus = (MSysAsoItem)msysAso.FindItem("CompilationStatus", AccessServerObjectType.CompilationStatus);
				PrepareForCompilation(msysAso);
				PrepareForUpgrade(web, msysAso, compilationStatus);
				manager = new CompilerManager(web, msysAso, m_forceRecompile);
				if (!(compilationStatus.ServerObjectLastUpdated <= m_lockTime))
				{
					return;
				}
				ContentIterator.ItemsProcessor itemsProcessor = delegate(SPListItemCollection spItems)
				{
					//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
					//IL_00bc: Expected O, but got Unknown
					ULS.SendTraceTag(1701275447u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.Start: Adding {0} item(s) in this job. Site: '{1}'. User: '{2}'.", ((SPBaseCollection)spItems).Count, Uri.AbsoluteUri, UserName);
					if (((SPBaseCollection)spItems).Count > 0)
					{
						MSysAsoItem mSysAsoItem = new MSysAsoItem(msysAso, spItems[0]);
						if (mSysAsoItem.ObjectType < AccessServerObjectType.Form)
						{
							AttachCompilationEventReceivers(msysAso, web);
						}
					}
					foreach (SPListItem item in (SPBaseCollection)spItems)
					{
						SPListItem listItem = item;
						MSysAsoItem mSysAsoItem2 = new MSysAsoItem(msysAso, listItem);
						Dependency key = new Dependency(mSysAsoItem2.Name, mSysAsoItem2.ObjectType);
						if (!manager.CompiledItems.Contains(key) && !manager.FailedItems.Contains(key))
						{
							manager.Compile(mSysAsoItem2);
						}
						if (DateTime.UtcNow - compilationStatus.ServerObjectLastUpdated.ToUniversalTime() > ServerObjectLastUpdatedInterval)
						{
							if (compilationStatus.UpdateStatusAndTimeStamp(AccessServerObjectStatus.Compiling))
							{
								ULS.SendTraceTag(1701275448u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.Start: Updated ServerObjectLastUpdated for compilation status. Site: '{0}'. User: '{1}'.", Uri.AbsoluteUri, UserName);
							}
							else
							{
								ULS.SendTraceTag(1718563637u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.Start: This job has lost the lock. Abort. Site: '{0}'. User: '{1}'.", Uri.AbsoluteUri, UserName);
								Thread.CurrentThread.Abort();
							}
						}
					}
					int count = manager.CompiledItems.Count;
					int count2 = manager.FailedItems.Count;
					ULS.SendTraceTag(1701275449u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.Start: Tried to compile {0} item(s) so far in this job. Compiled: {1}, Failed: {2}. Site: '{3}'. User: '{4}'.", count + count2, count, count2, Uri.AbsoluteUri, UserName);
				};
				ContentIterator.ItemsProcessorErrorCallout errorCallout = delegate(SPListItemCollection items, Exception e)
				{
					jobSucceeded = false;
					if (ShouldCancelCompilation(e))
					{
						throw e;
					}
					ULS.SendExceptionTag(1701275696u, ULSCat.msoulscat_ACCSRV14_Publish, e, "CompilationJob.Start: failed due to exception. Site: '{0}'. User: '{1}'.", Uri.AbsoluteUri, UserName);
					return false;
				};
				try
				{
					msysAso.ProcessItems(ForceRecompile, itemsProcessor, errorCallout);
					if (manager.SystemQueryAdded)
					{
						msysAso.ProcessItems(forceRecompile: false, itemsProcessor, errorCallout);
					}
					if (manager.RecompileCss)
					{
						RecompileCss(web, msysAso);
					}
					if (manager.FailedItems.Count > 0)
					{
						jobSucceeded = false;
					}
				}
				finally
				{
					VersioningUtilities.SetServerCompileVersion(web);
					ReleaseLock(web, compilationStatus, manager.EntityOrQueryFailed, jobSucceeded);
				}
				if (manager.CompiledItems.Count > 0)
				{
					web.AllProperties["LastCompiledTimeStamp"] = DateTime.UtcNow.Ticks.ToString(CultureInfo.InvariantCulture);
					GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
					try
					{
						web.Update();
						return;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				jobSucceeded = false;
				if (ShouldCancelCompilation(ex))
				{
					throw;
				}
				ULS.SendExceptionTag(1701275697u, ULSCat.msoulscat_ACCSRV14_Publish, ex, "CompilationJob.Start: failed due to exception. Site: '{0}'. User: '{1}'.", Uri.AbsoluteUri, UserName);
			}
			finally
			{
				GlobalizationUtilities.RestoreThreadCultures(name, name2);
				if (web != null)
				{
					web.Dispose();
				}
				if (site != null)
				{
					site.Dispose();
				}
				if (m_elevatePrivilege)
				{
					ULS.SendTraceTag(1731355189u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.Start: RunWithElevatedPrivileges ends.");
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(1718182198u, ULSCat.msoulscat_ACCSRV14_Publish, ShouldCancelCompilation(ex2) ? ULSTraceLevel.Verbose : ULSTraceLevel.Unexpected, "CompilationJob.Start: Job is abandoned because of exception. Site: '{0}'. User: '{1}'. Exception: '{2}'", Uri.AbsoluteUri, UserName, ex2);
		}
		finally
		{
			ULS.SendTraceTag(1701275698u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.Start: *** Job finished ***. Site: '{0}'. User: '{1}'. Duration: {2}. JobSucceeded: '{3}'.", Uri.AbsoluteUri, UserName, DateTime.Now - now, jobSucceeded);
			ULS.CorrelationEnd();
		}
	}

	internal static bool ShouldCancelCompilation(Exception e)
	{
		if (e is UnauthorizedAccessException || e is ThreadAbortException || e is MSysASOMissingException)
		{
			return true;
		}
		SPException ex = (SPException)(object)((e is SPException) ? e : null);
		if (ex != null)
		{
			int errorCode = ex.ErrorCode;
			if (errorCode == -2130575322 || errorCode == -2130575208)
			{
				return true;
			}
		}
		return false;
	}

	internal bool TryGetLock(SPWeb web)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (!m_hasLock)
		{
			try
			{
				ULS.CorrelationStart(m_correlationId);
				if (m_elevatePrivilege)
				{
					if (val == null)
					{
						val = (CodeToRunElevated)delegate
						{
							//IL_0021: Unknown result type (might be due to invalid IL or missing references)
							//IL_0027: Expected O, but got Unknown
							ULS.SendTraceTag(1731355190u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.TryGetLock: RunWithElevatedPrivileges starts.");
							SPSite val2 = new SPSite(web.Url);
							try
							{
								SPWeb val3 = val2.OpenWeb();
								try
								{
									bool allowUnsafeUpdates = val3.AllowUnsafeUpdates;
									try
									{
										val3.AllowUnsafeUpdates = true;
										TrySetLock(val3);
									}
									finally
									{
										val3.AllowUnsafeUpdates = allowUnsafeUpdates;
									}
								}
								finally
								{
									((IDisposable)val3)?.Dispose();
								}
							}
							finally
							{
								((IDisposable)val2)?.Dispose();
							}
							ULS.SendTraceTag(1731355191u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.TryGetLock: RunWithElevatedPrivileges ends.");
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val);
				}
				else
				{
					ULS.SendTraceTag(5275661u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.TryGetLock: Running without elevated privileges.");
					TrySetLock(web);
					ULS.SendTraceTag(5275662u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.TryGetLock: Finished running without elevated privileges.");
				}
			}
			finally
			{
				ULS.CorrelationEnd();
			}
		}
		return m_hasLock;
	}

	private static void PrepareForCompilation(MSysAso msysAso)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		foreach (SPEventReceiverDefinition item in (SPBaseCollection)msysAso.List.EventReceivers)
		{
			SPEventReceiverDefinition val = item;
			if (val.Class == typeof(MSysAsoEventReceiver).FullName)
			{
				return;
			}
		}
		ULS.SendTraceTag(1731355192u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.High, "CompilationJob.PrepareForCompilation: MSysASO event receiver is not attached.");
		EventReceiverUtilities.AttachReceiver(msysAso.List, (SPEventReceiverType)1, typeof(MSysAsoEventReceiver));
		EventReceiverUtilities.AttachReceiver(msysAso.List, (SPEventReceiverType)2, typeof(MSysAsoEventReceiver));
		EventReceiverUtilities.AttachReceiver(msysAso.List, (SPEventReceiverType)3, typeof(MSysAsoEventReceiver));
		EventReceiverUtilities.AttachReceiver(msysAso.List, (SPEventReceiverType)10007, typeof(MSysAsoEventReceiver));
		ULS.SendTraceTag(1731355193u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.PrepareForCompilation: MSysASO event receiver re-attached.");
	}

	private void TrySetLock(SPWeb web)
	{
		try
		{
			ULS.SendTraceTag(1718775605u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.TrySetLock: Attempting to lock site. Site: '{0}'. User: '{1}'.", Uri.AbsoluteUri, UserName);
			MSysAso mSysAso = new MSysAso(web);
			MSysAsoItem mSysAsoItem = (MSysAsoItem)mSysAso.FindItem("CompilationStatus", AccessServerObjectType.CompilationStatus);
			if (mSysAsoItem == null)
			{
				ULS.SendTraceTag(5275663u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.TrySetLock: Failed to retrieve CompilationStatus item from MSysAso.");
				ULS.SendTraceTag(5275664u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.TrySetLock: Adding CompilationStatus item in MSysAso.");
				mSysAso.AddItem("CompilationStatus", AccessServerObjectType.CompilationStatus, AccessServerObjectFlags.SystemObject, null);
				mSysAsoItem = (MSysAsoItem)mSysAso.FindItem("CompilationStatus", AccessServerObjectType.CompilationStatus);
				if (mSysAsoItem == null)
				{
					ULS.SendTraceTag(5275665u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Monitorable, "CompilationJob.TrySetLock: Addition of CompilationStatus item failed. No items found. Skipping lock acquisition.");
					ULSEvent.eventAccSrv14CompilationStatusMissingFromMSysAso.Send(ULS.CorrelationGetVisibleID().ToString());
					return;
				}
				ULS.SendTraceTag(5275666u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.TrySetLock: CompilationStatus item successfully added to MSysAso. Continuing with compilation.");
			}
			if ((mSysAsoItem.ObjectStatus != AccessServerObjectStatus.Compiling || DateTime.UtcNow - mSysAsoItem.ServerObjectLastUpdated.ToUniversalTime() > ObjectCompilationEngine.AllowedIdleTime) && mSysAsoItem.UpdateStatusAndTimeStamp(AccessServerObjectStatus.Compiling))
			{
				m_lockTime = mSysAsoItem.ServerObjectLastUpdated;
				ObjectCompilationEngine.UpdateCompilationProperty(web, AccessServerObjectStatus.Compiling);
				m_hasLock = true;
			}
		}
		catch (Exception ex)
		{
			if (ShouldCancelCompilation(ex))
			{
				throw;
			}
			ULS.SendExceptionTag(1718775607u, ULSCat.msoulscat_ACCSRV14_Publish, ex);
		}
		finally
		{
			ULS.SendTraceTag(1718775608u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.TryGetLockInternal: Finished attempt to get lock. Success: '{0}'. Site: '{1}'. User: '{2}'.", m_hasLock, Uri.AbsoluteUri, UserName);
		}
	}

	[Conditional("DEBUG")]
	[RegistryPermission(SecurityAction.Assert, Read = "HKEY_LOCAL_MACHINE\\Software\\Microsoft\\Office Server\\14.0\\Access Services")]
	private static void Sleep(string name)
	{
		using SafeRegistryKey safeRegistryKey = SafeRegistry.LocalMachine.OpenSubKey("Software\\Microsoft\\Office Server\\14.0\\Access Services", writable: false);
		int num;
		if (safeRegistryKey != null && 0 < (num = (int)safeRegistryKey.GetValue(name, 1)))
		{
			ULS.SendTraceTag(1718775609u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.Sleep: Sleeping on \"" + name + "\" for " + num + " milliseconds.");
			Thread.Sleep(num);
			ULS.SendTraceTag(1718775856u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.Sleep: Resuming...");
		}
	}

	private void ReleaseLock(SPWeb web, MSysAsoItem compilationStatus, bool entityOrQueryFailed, bool jobSucceeded)
	{
		ULS.SendTraceTag(1718775857u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.ReleaseLock: Releasing lock for compilation job. Site: '{0}'. User: '{1}'.", Uri.AbsoluteUri, UserName);
		if (!entityOrQueryFailed)
		{
			DetachCompilationEventReceivers(web);
		}
		ObjectCompilationEngine.UpdateCompilationProperty(web, entityOrQueryFailed ? AccessServerObjectStatus.CompileFailed : AccessServerObjectStatus.Compiled);
		compilationStatus.UpdateStatusAndTimeStamp(jobSucceeded ? AccessServerObjectStatus.Compiled : AccessServerObjectStatus.CompileFailed, updateUserInformation: true);
		m_hasLock = false;
		ULS.SendTraceTag(1718775858u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.ReleaseLock: Lock released. Entity or Query Failure: '{0}'. Job Succeeded: '{1}'.", entityOrQueryFailed, jobSucceeded);
	}

	private void AttachCompilationEventReceivers(MSysAso msysAso, SPWeb web)
	{
		ContentIterator.ItemsProcessor itemsProcessor = delegate(SPListItemCollection items)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val = item;
				MSysAsoItem mSysAsoItem = null;
				try
				{
					mSysAsoItem = new MSysAsoItem(msysAso, val);
					if (mSysAsoItem.IsUserDefinedEntity)
					{
						SPList val2 = null;
						Guid objectGuid = mSysAsoItem.ObjectGuid;
						val2 = ((!(Guid.Empty == objectGuid)) ? web.Lists[objectGuid] : web.Lists[mSysAsoItem.Name]);
						m_lockedLists.Add(val2.ID);
						EventReceiverUtilities.AttachReceiver(val2, (SPEventReceiverType)1, typeof(CompilationEventReceiver), 0);
						EventReceiverUtilities.AttachReceiver(val2, (SPEventReceiverType)3, typeof(CompilationEventReceiver), 0);
						EventReceiverUtilities.AttachReceiver(val2, (SPEventReceiverType)2, typeof(CompilationEventReceiver), 0);
						ULS.SendTraceTag(1718775859u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.AttachCompilationEventReceivers: Successfully attached compilation event receiver. List: '{0}'.", val.Name);
					}
				}
				catch (Exception ex)
				{
					ULS.SendExceptionTag(1718775860u, ULSCat.msoulscat_ACCSRV14_Publish, ex, "CompilationJob.AttachCompilationEventReceivers: Failed due to exception. List: '{0}'.", val.Name);
				}
			}
		};
		msysAso.ProcessListsWithDataMacros(itemsProcessor, null);
	}

	private void DetachCompilationEventReceivers(SPWeb web)
	{
		foreach (Guid lockedList in m_lockedLists)
		{
			try
			{
				EventReceiverUtilities.DetachAllReceivers(web.Lists[lockedList], typeof(CompilationEventReceiver));
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(1718775861u, ULSCat.msoulscat_ACCSRV14_Publish, ex, "CompilationJob.DetachCompilationEventReceivers: Failed to detach event receiver. List GUID: '{0}'.", lockedList);
			}
		}
		m_lockedLists.Clear();
	}

	private void RecompileCss(SPWeb web, MSysAso msysAso)
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		ULS.SendTraceTag(1701275699u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.RecompileCss: Generating css file. Site: '{0}'. User: '{1}'.", Uri.AbsoluteUri, UserName);
		StringBuilder cssText = new StringBuilder(8192);
		ContentIterator.ItemsProcessor itemsProcessor = delegate(SPListItemCollection forms)
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Expected O, but got Unknown
			foreach (SPListItem item in (SPBaseCollection)forms)
			{
				SPListItem listItem = item;
				MSysAsoItem mSysAsoItem = new MSysAsoItem(msysAso, listItem);
				if (mSysAsoItem.ObjectStatus == AccessServerObjectStatus.Compiled)
				{
					cssText.Append(mSysAsoItem.ServerObjectProperties);
					ULS.SendTraceTag(1701275700u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.RecompileCss: processing {0}.", mSysAsoItem.Name);
				}
				else
				{
					ULS.SendTraceTag(1701275701u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.RecompileCss: skipping {0}.", mSysAsoItem.Name);
				}
			}
		};
		msysAso.ProcessItemsOfType(AccessServerObjectType.Form, AccessServerObjectFlags.None, itemsProcessor, null);
		SPFolder val = web.Folders["AccessServices"].SubFolders["Forms"];
		if (cssText.Length <= 0)
		{
			return;
		}
		UTF8Encoding uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
		byte[] bytes = uTF8Encoding.GetBytes(uTF8Encoding.GetString(uTF8Encoding.GetPreamble()) + cssText.ToString());
		GrantAdditionalPermissionsInScope val2 = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
		try
		{
			if (val.TryGetFile("accsrv.css", out var file))
			{
				file.SaveBinary(bytes);
			}
			else
			{
				file = val.Files.Add("accsrv.css", bytes);
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private void PrepareForUpgrade(SPWeb web, MSysAso msysAso, MSysAsoItem compilationStatus)
	{
		if (!VersioningUtilities.HasSupportedCompileVersion(web) && compilationStatus.ServerObjectLastCompiled > AccessServerConstants.WssMinimumDateTime)
		{
			LoggingTable.LogEvent(web, LoggingCategory.Compilation, AccessServerObjectType.CompilationStatus, web.Name, StringManager.GetString(StringManager.StringId.UpgradeCompilationTriggered));
			ULS.SendTraceTag(1731355233u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilationJob.PrepareForUpgrade: Server upgrade detected. Starting a upgrade compilation.");
			ContentIterator.ItemsProcessor itemsProcessor = delegate(SPListItemCollection spItems)
			{
				string text = StringUtilities.BuildBatchDeleteCommand(msysAso.List, spItems, returnOnError: false);
				web.ProcessBatchData(text);
				ULS.SendTraceTag(1731355234u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilationJob.PrepareForUpgrade: Number of system queries deleted: {0}.", ((SPBaseCollection)spItems).Count);
			};
			msysAso.ProcessItemsOfType(AccessServerObjectType.Query, AccessServerObjectFlags.SystemObject, itemsProcessor, null);
			m_forceRecompile = true;
		}
	}
}
