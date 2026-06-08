using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Base;

namespace Cobalt;

public class FileLock : IDiagnosticDumpable
{
	public readonly Dictionary<ArrayGuid, DateTime> Clients = new Dictionary<ArrayGuid, DateTime>();

	public LockId LockId { get; private set; }

	public LockType Type { get; private set; }

	public DateTime Timeout { get; set; }

	public string UserName { get; set; }

	public int Refcount
	{
		get
		{
			if (Expired)
			{
				return 0;
			}
			if (Type == LockType.ExclusiveLock)
			{
				return 1;
			}
			return Clients.Values.Count((DateTime timeout) => DateTime.UtcNow < timeout);
		}
	}

	public bool Expired => DateTime.UtcNow > Timeout;

	public FormattedString DiagnosticDumpName => "FileLock";

	public FileLock(LockId lockId, LockType lockType, string userName, DateTime timeout)
	{
		LockId = lockId;
		Type = lockType;
		Timeout = timeout;
		UserName = userName;
	}

	public FileLock(FileLock fileLock, string userName = null, DateTime? timeout = null, ArrayGuid? clientId = null, DateTime? clientTimeout = null)
		: this(fileLock.LockId, fileLock.Type, userName ?? fileLock.UserName, timeout ?? fileLock.Timeout)
	{
		if (fileLock == null)
		{
			throw new ArgumentNullException("fileLock");
		}
		Clients = fileLock.Clients.ToDictionary((KeyValuePair<ArrayGuid, DateTime> kv) => kv.Key, (KeyValuePair<ArrayGuid, DateTime> kv) => kv.Value);
		if (clientId.HasValue)
		{
			if (clientTimeout.HasValue)
			{
				Clients[clientId.Value] = clientTimeout.Value;
			}
			else
			{
				Clients.Remove(clientId.Value);
			}
		}
	}

	public static FileLock TakeLock(FileLock currentLock, LockType lockType, LockId lockId, DateTime timeout, string userName, ArrayGuid? clientId, bool allowIfTheSame = true)
	{
		if (currentLock != null && (!allowIfTheSame || currentLock.Type != lockType || currentLock.LockId != lockId))
		{
			throw new ErrorExceptionTag(23660445u, GetFileAlreadyLockOnServerError(currentLock));
		}
		if (currentLock == null || currentLock.Type == LockType.ExclusiveLock)
		{
			if (lockType == LockType.SchemaLock && clientId.HasValue)
			{
				FileLock fileLock = new FileLock(lockId, lockType, userName, timeout);
				return new FileLock(fileLock, null, null, clientId, timeout);
			}
			return new FileLock(lockId, lockType, userName, timeout);
		}
		if (clientId.HasValue)
		{
			return AddClientToSchemaLock(currentLock, clientId.Value, lockId, timeout, userName);
		}
		Log.WriteTag(23660446u, ComponentId.CobaltRequests, Log.Level.Error, "Lock request failed unexpectedly");
		throw new ErrorExceptionTag(23660447u, ErrorValue.LockRequestFail);
	}

	public static FileLock AddClientToSchemaLock(FileLock currentLock, ArrayGuid clientId, LockId lockId, DateTime timeout, string username)
	{
		if (DateTime.UtcNow > currentLock.Timeout)
		{
			throw new ErrorExceptionTag(23660448u, ErrorValue.FileNotLockedOnServer);
		}
		if (currentLock.Type != LockType.SchemaLock || currentLock.LockId != lockId)
		{
			throw new ErrorExceptionTag(23660449u, GetFileAlreadyLockOnServerError(currentLock));
		}
		if (timeout > currentLock.Timeout)
		{
			currentLock = new FileLock(currentLock, username, timeout);
		}
		return new FileLock(currentLock, null, null, clientId, timeout);
	}

	public bool HasClient(ArrayGuid clientId)
	{
		return Clients.ContainsKey(clientId);
	}

	public static Error GetFileAlreadyLockOnServerError(FileLock currentLock)
	{
		Error chainedError = new Error(ErrorValue.FileAlreadyLockedOnServer, currentLock.ToString());
		Error error = new Error(ErrorValue.FileAlreadyLockedOnServer, currentLock.UserName);
		error.ChainedError = chainedError;
		return error;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("LockId", LockId);
		diagnosticDumpTable.AddRow("Type", Type);
		diagnosticDumpTable.AddRow("Timeout", Timeout);
		diagnosticDumpTable.AddRow("UserName", UserName);
		diagnosticDumpTable.AddRow("Clients", new DiagnosticDumpTable(Clients));
		return diagnosticDumpTable;
	}

	public override string ToString()
	{
		return $"LockId={LockId}, Type={Type}, Timeout={Timeout}, UserName={UserName}";
	}
}
