using System;
using Microsoft.Office.Access.Server.Macro;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server;

internal class CompilerManager
{
	private SPWeb m_web;

	private MSysAso m_msysAso;

	private UniqueList<Dependency> m_compiledItems;

	private UniqueList<Dependency> m_failedItems;

	private bool m_recompileCss;

	private bool m_systemQueryAdded;

	private bool m_entityOrQueryFailed;

	private bool m_forceCompilation;

	public MSysAso MSysAso => m_msysAso;

	public UniqueList<Dependency> CompiledItems => m_compiledItems;

	public UniqueList<Dependency> FailedItems => m_failedItems;

	public bool RecompileCss
	{
		get
		{
			return m_recompileCss;
		}
		set
		{
			m_recompileCss = value;
		}
	}

	public bool SystemQueryAdded
	{
		get
		{
			return m_systemQueryAdded;
		}
		set
		{
			m_systemQueryAdded = value;
		}
	}

	public bool EntityOrQueryFailed => m_entityOrQueryFailed;

	public CompilerManager(SPWeb web, MSysAso msysAso, bool forceCompilation)
	{
		m_web = web;
		m_msysAso = msysAso;
		m_forceCompilation = forceCompilation;
		m_compiledItems = new UniqueList<Dependency>();
		m_failedItems = new UniqueList<Dependency>();
	}

	public void Compile(MSysAsoItem item)
	{
		long ticks = DateTime.Now.Ticks;
		bool flag = false;
		ULS.SendTraceTag(1701275702u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilerManager.Compile: Entered. ID: {0}. Name: {1}. Type: {2}.", item.ID, item.Name, item.ObjectType);
		Dependency dependency = new Dependency(item.Name, item.ObjectType);
		try
		{
			if (!ReadyForCompilation(item))
			{
				ULS.SendTraceTag(1701275704u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilerManager.Compile: Item is not ready for compilation. Will try again later. ID: {0}. Name: {1}. Type: {2}.", item.ID, item.Name, item.ObjectType);
				return;
			}
			CompileItem(item);
			flag = item.UpdateStatusAndTimeStamp(AccessServerObjectStatus.Compiled);
		}
		catch (Exception e)
		{
			if (!m_failedItems.Contains(dependency))
			{
				m_failedItems.Add(dependency);
			}
			if (item.ObjectType == AccessServerObjectType.Entity || item.ObjectType == AccessServerObjectType.Query)
			{
				m_entityOrQueryFailed = true;
			}
			if (item.UpdateStatusAndTimeStamp(AccessServerObjectStatus.CompileFailed))
			{
				LogCompilationException(e, item);
			}
		}
		if (flag)
		{
			if (!m_compiledItems.Contains(dependency))
			{
				m_compiledItems.Add(dependency);
			}
			if (m_failedItems.Contains(dependency))
			{
				m_failedItems.Remove(dependency);
			}
			CompileDependingItems(item);
			ULS.SendTraceTag(1701275703u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Medium, "CompilerManager.Compile: Finished compilation for item and its depending objects. ID: {0}, Name: {1}, Type: {2}, Milliseconds: {3}.", item.ID, item.Name, item.ObjectType, TimeSpan.FromTicks(DateTime.Now.Ticks - ticks).Milliseconds);
		}
		else
		{
			ULS.SendTraceTag(1701275705u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilerManager.Compile: Item updated or deleted during compilation. ID: {0}. Name: {1}. Type: {2}.", item.ID, item.Name, item.ObjectType);
		}
	}

	private static bool IsUserGeneratedError(AccessServerMessageIdException ase)
	{
		switch (ase.ExceptionMessage.Id)
		{
		case AccessServerMessageId.InternalError:
		case AccessServerMessageId.QueryException_InvalidCompiledQueryVersion:
		case AccessServerMessageId.QueryException_InvalidCompiledQueryFormat:
		case AccessServerMessageId.QueryException_InvalidExecutionState:
		case AccessServerMessageId.QueryException_LicenseExpired:
			return false;
		default:
			return true;
		}
	}

	private static bool IsSoftDependency(MSysAsoItem item, AccessServerObjectType supportingObjectType)
	{
		if (item.ObjectType != AccessServerObjectType.Form || supportingObjectType != AccessServerObjectType.Macro)
		{
			if (item.ObjectType == AccessServerObjectType.Macro)
			{
				return supportingObjectType == AccessServerObjectType.Macro;
			}
			return false;
		}
		return true;
	}

	private static bool CanHaveSoftDependencies(AccessServerObjectType objectType)
	{
		if (objectType != AccessServerObjectType.Form)
		{
			return objectType == AccessServerObjectType.Macro;
		}
		return true;
	}

	private bool ReadyForCompilation(MSysAsoItem item)
	{
		if (item.ObjectType == AccessServerObjectType.Image && item.HasAttachments)
		{
			return true;
		}
		UniqueList<Dependency> supportingObjects = item.SupportingObjects;
		if (supportingObjects == null || supportingObjects.Count == 0 || item.ObjectType == AccessServerObjectType.Entity)
		{
			return true;
		}
		bool flag = true;
		foreach (Dependency item2 in supportingObjects)
		{
			if (!m_compiledItems.Contains(item2))
			{
				if (m_forceCompilation)
				{
					return false;
				}
				flag = false;
				break;
			}
			if (m_failedItems.Contains(item2))
			{
				return false;
			}
		}
		if (flag)
		{
			return true;
		}
		bool readyToCompile = true;
		int mandatoryObjectsChecked = 0;
		ContentIterator.ItemsProcessor itemsProcessor = delegate(SPListItemCollection supListItems)
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Expected O, but got Unknown
			foreach (SPListItem item3 in (SPBaseCollection)supListItems)
			{
				SPListItem listItem = item3;
				MSysAsoItem mSysAsoItem = new MSysAsoItem(m_msysAso, listItem);
				bool flag2 = !IsSoftDependency(item, mSysAsoItem.ObjectType);
				if (flag2)
				{
					mandatoryObjectsChecked++;
				}
				if ((flag2 && mSysAsoItem.ObjectStatus != AccessServerObjectStatus.Compiled) || (!flag2 && mSysAsoItem.ObjectStatus < AccessServerObjectStatus.Compiled))
				{
					AccessServerObjectType objectType = mSysAsoItem.ObjectType;
					if (objectType == AccessServerObjectType.Entity || objectType == AccessServerObjectType.Query)
					{
						Dependency key = new Dependency(mSysAsoItem.Name, AccessServerObjectType.Entity);
						Dependency key2 = new Dependency(mSysAsoItem.Name, AccessServerObjectType.Query);
						if (supportingObjects.Contains(key) || supportingObjects.Contains(key2))
						{
							readyToCompile = false;
						}
					}
					else
					{
						Dependency key3 = new Dependency(mSysAsoItem.Name, objectType);
						if (supportingObjects.Contains(key3))
						{
							readyToCompile = false;
						}
					}
				}
			}
		};
		m_msysAso.ProcessSupportingItems(supportingObjects, itemsProcessor, null);
		if (readyToCompile)
		{
			int num = supportingObjects.Count;
			if (CanHaveSoftDependencies(item.ObjectType))
			{
				foreach (Dependency item4 in supportingObjects)
				{
					if (IsSoftDependency(item, item4.ObjectType))
					{
						num--;
					}
				}
			}
			if (mandatoryObjectsChecked < num)
			{
				readyToCompile = false;
			}
		}
		return readyToCompile;
	}

	private void CompileDependingItems(MSysAsoItem item)
	{
		ContentIterator.ItemsProcessor itemsProcessor = delegate(SPListItemCollection depObjects)
		{
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Expected O, but got Unknown
			ULS.SendTraceTag(1701275952u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilerManager.CompileDependingItems: Found {0} depending item(s) for '{1}'.", ((SPBaseCollection)depObjects).Count, item.Name);
			foreach (SPListItem item2 in (SPBaseCollection)depObjects)
			{
				SPListItem listItem = item2;
				MSysAsoItem mSysAsoItem = new MSysAsoItem(m_msysAso, listItem);
				if (!m_compiledItems.Contains(new Dependency(mSysAsoItem.Name, mSysAsoItem.ObjectType)) && (item.ServerObjectLastUpdated > mSysAsoItem.ServerObjectLastCompiled || m_forceCompilation))
				{
					ULS.SendTraceTag(1701275953u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilerManager.CompileDependingItems for {0}, dependent: {1}, last compiled: {2}.", item.Name, mSysAsoItem.Name, mSysAsoItem.ServerObjectLastCompiled);
					mSysAsoItem.ServerObjectLastUpdated = item.ServerObjectLastUpdated;
					Compile(mSysAsoItem);
				}
			}
		};
		ContentIterator.ItemsProcessorErrorCallout errorCallout = delegate(SPListItemCollection items, Exception e)
		{
			if (CompilationJob.ShouldCancelCompilation(e))
			{
				throw e;
			}
			ULS.SendTraceTag(1701275954u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilerManager.CompileDependingItems failed: ID: {0}, Name: {1}, Type: {2}", item.ID, item.Name, item.ObjectType);
			return false;
		};
		m_msysAso.ProcessDependingItems(item.Name, item.ObjectType, itemsProcessor, errorCallout);
	}

	private void CompileItem(MSysAsoItem item)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		ULS.SendTraceTag(1701275955u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilerManager.CompileItem ID: {0}, Name: {1}, Type: {2}", item.ID, item.Name, item.ObjectType);
		long ticks = DateTime.Now.Ticks;
		ULS.PerfmonEvent(PCID.As14ObjCompilationsPerSecond);
		ULS.PerfmonEvent(PCID.As14ObjCompilationsTotal);
		try
		{
			SystemTableHandler handler = SystemTableHandler.GetHandler(m_web, item.ObjectType, this);
			GrantAdditionalPermissionsInScope val = new GrantAdditionalPermissionsInScope((SPBasePermissions)262144);
			try
			{
				handler.CompileItem(item);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch
		{
			ULS.PerfmonEvent(PCID.As14ObjCompilationsFailedPerSecond);
			ULS.PerfmonEvent(PCID.As14ObjCompilationsFailedTotal);
			throw;
		}
		PerfmonUtilities.SetDurationMilliseconds(PCID.As14ObjCompilationAverageDuration, PCID.As14ObjCompilationAverageDurationBase, ticks);
		ULS.SendTraceTag(1701275956u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilerManager.CompileItem completed ID: {0}, Name: {1}, Type: {2}, Milliseconds: {3}.", item.ID, item.Name, item.ObjectType, TimeSpan.FromTicks(DateTime.Now.Ticks - ticks).Milliseconds);
	}

	private void LogCompilationException(Exception e, MSysAsoItem item)
	{
		string souceObject = item.Name;
		AccessServerObjectType objectType = item.ObjectType;
		bool flag = false;
		string description;
		if (e is AccessServerMessageIdException ex)
		{
			description = ex.ExceptionMessage.Description;
			if (e is MacroCompilationException ex2)
			{
				souceObject = item.Name + '.' + ex2.MacroEventOrName;
				objectType = AccessServerObjectType.Macro;
				flag = true;
			}
			else
			{
				flag = IsUserGeneratedError(ex);
			}
		}
		else
		{
			description = StringManager.GetString(StringManager.StringId.ObjectCompilation_ObjectCompilationFailed, item.Name);
		}
		if (flag)
		{
			ULS.SendTraceTag(1701275957u, ULSCat.msoulscat_ACCSRV14_Publish, ULSTraceLevel.Verbose, "CompilerManager.LogCompilationException: Encountered user generated exception: '{0}'.", e);
		}
		else
		{
			ULS.SendExceptionTag(1701275958u, ULSCat.msoulscat_ACCSRV14_Publish, e, "CompilerManager.LogCompilationException: Exception occurred while compiling item. ID: {0}. Name: {1}. Type: {2}.", item.ID, item.Name, item.ObjectType);
		}
		LoggingTable.LogEvent(m_web, LoggingCategory.Compilation, objectType, souceObject, description);
	}
}
