using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.Office.Server.ApplicationRegistry.Infrastructure;
using Microsoft.Office.Server.ApplicationRegistry.MetadataModel;
using Microsoft.Office.Server.ApplicationRegistry.Runtime;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.ApplicationRegistry.Search;

[Obsolete("O12 Application Registry API is deprecated. Please use BusinessData.", false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ChunkingEntityInstanceEnumerator : IEntityInstanceEnumerator, IEnumerator<IEntityInstance>, IDisposable, IEnumerator
{
	private IdEnumeratorChunker chunker;

	private IEntityInstance current;

	private Entity entity;

	private string modificationTimestampField;

	private bool disposed;

	public SharedEntityState SharedEntityState => chunker.CurrentChunk.SharedEntityState;

	public IEntityInstance Current
	{
		get
		{
			try
			{
				return chunker.CurrentChunk.Current;
			}
			catch (Exception ex)
			{
				chunker.CurrentChunk.Close();
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987892u, ULSCat.msoulscat_SPS_BusinessData, "Closing chunk on Exception: " + ex.ToString());
				}
				throw;
			}
		}
	}

	object IEnumerator.Current
	{
		get
		{
			try
			{
				return Current;
			}
			catch (Exception ex)
			{
				chunker.CurrentChunk.Close();
				if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987893u, ULSCat.msoulscat_SPS_BusinessData, "Closing chunk on Exception: " + ex.ToString());
				}
				throw;
			}
		}
	}

	~ChunkingEntityInstanceEnumerator()
	{
		Dispose(disposing: false);
	}

	public ChunkingEntityInstanceEnumerator(MethodInstance idEnumerator, LobSystemInstance lobSystemInstance)
	{
		chunker = new IdEnumeratorChunker(idEnumerator, lobSystemInstance);
	}

	public bool MoveNext()
	{
		bool flag = false;
		try
		{
			flag = chunker.CurrentChunk.MoveNext();
			if (flag)
			{
				SetCurrent();
			}
			else if (chunker.IsChunkable)
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987702u, ULSCat.msoulscat_SPS_BusinessData, "Closing Chunk");
				}
				chunker.CurrentChunk.Close();
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987703u, ULSCat.msoulscat_SPS_BusinessData, "Fetching new Chunk");
				}
				chunker.FetchChunk(current);
				flag = chunker.CurrentChunk.MoveNext();
				if (flag)
				{
					SetCurrent();
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(925987704u, ULSCat.msoulscat_SPS_BusinessData, "Found new Chunk");
					}
				}
				else
				{
					current = null;
					if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
					{
						PortalLog.LogStringTag(925987705u, ULSCat.msoulscat_SPS_BusinessData, "No new Chunk available; terminating");
					}
				}
			}
			else
			{
				if (PortalLog.ShouldLog(PortalLogLevel.Information, ULSCat.msoulscat_SPS_BusinessData))
				{
					PortalLog.LogStringTag(925987706u, ULSCat.msoulscat_SPS_BusinessData, "Terminating non-chunkable IdEnumerator");
				}
				current = null;
				chunker.CurrentChunk.Close();
			}
		}
		catch (Exception ex)
		{
			chunker.CurrentChunk.Close();
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987888u, ULSCat.msoulscat_SPS_BusinessData, "Closing chunk on Exception: " + ex.ToString());
			}
			throw;
		}
		return flag;
	}

	public void Close()
	{
		current = null;
		chunker.CurrentChunk.Close();
	}

	public bool IsValid()
	{
		return current != null;
	}

	public string GetId()
	{
		try
		{
			if (current != null)
			{
				IList<object> identifierValues = current.GetIdentifierValues();
				object[] array = new object[identifierValues.Count];
				identifierValues.CopyTo(array, 0);
				return EntityInstanceIdEncoder.EncodeEntityInstanceId(array);
			}
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8848));
		}
		catch (Exception ex)
		{
			chunker.CurrentChunk.Close();
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987889u, ULSCat.msoulscat_SPS_BusinessData, "Closing chunk on Exception: " + ex.ToString());
			}
			throw;
		}
	}

	public long GetLastModifiedTimestamp()
	{
		try
		{
			if (current != null)
			{
				DateTime dateTime = DateTime.Now;
				if (modificationTimestampField != null)
				{
					object obj = current[modificationTimestampField];
					if (obj is DateTime)
					{
						dateTime = (DateTime)obj;
					}
				}
				return dateTime.ToFileTimeUtc();
			}
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)8848));
		}
		catch (Exception ex)
		{
			chunker.CurrentChunk.Close();
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987890u, ULSCat.msoulscat_SPS_BusinessData, "Closing chunk on Exception: " + ex.ToString());
			}
			throw;
		}
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (chunker != null && chunker.CurrentChunk != null)
			{
				chunker.CurrentChunk.Dispose();
			}
			disposed = true;
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	public void Reset()
	{
		try
		{
			chunker.CurrentChunk.Reset();
		}
		catch (Exception ex)
		{
			chunker.CurrentChunk.Close();
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987891u, ULSCat.msoulscat_SPS_BusinessData, "Closing chunk on Exception: " + ex.ToString());
			}
			throw;
		}
	}

	private void SetCurrent()
	{
		try
		{
			current = chunker.CurrentChunk.Current;
			if (entity == null)
			{
				entity = current.Entity;
				NamedPropertyDictionary properties = entity.GetProperties();
				if (properties.ContainsKey("__BdcLastModifiedTimestamp"))
				{
					modificationTimestampField = (string)properties["__BdcLastModifiedTimestamp"];
				}
			}
		}
		catch (Exception ex)
		{
			chunker.CurrentChunk.Close();
			if (PortalLog.ShouldLog(PortalLogLevel.Critical, ULSCat.msoulscat_SPS_BusinessData))
			{
				PortalLog.LogStringTag(925987894u, ULSCat.msoulscat_SPS_BusinessData, "Closing chunk on Exception: " + ex.ToString());
			}
			throw;
		}
	}
}
