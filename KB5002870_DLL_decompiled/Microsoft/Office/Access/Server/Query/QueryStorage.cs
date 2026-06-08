using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using Microsoft.Office.Access.Server.Data;
using Microsoft.Office.Access.Server.Query.Compiler;
using Microsoft.Office.Access.Server.Query.Engine;
using Microsoft.Office.Access.Server.Query.Serialization;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Access.Server.Query;

internal sealed class QueryStorage
{
	private const int MaxCompiledQuerySize = 200000;

	private static QueryObjectCustomSerializationMapper s_serializationMapper = new QueryObjectCustomSerializationMapper();

	internal static ExecutionPlan GetExecutionPlan(IMSysAsoItem item, SPWeb web)
	{
		ULS.PerfmonEvent(PCID.As14QpStorageReadsPerSecond);
		long ticks = DateTime.Now.Ticks;
		AccessServerObjectStatus objectStatus = item.ObjectStatus;
		if (item.ObjectType != AccessServerObjectType.Query)
		{
			ULS.ShipAssertTag(1701919096u, ULSCat.msoulscat_ACCSRV14_Query, false, "Attempting to fetch execution plan from non-query object.");
			throw new QueryException(AccessServerMessageId.QueryException_InvalidExecutionState);
		}
		switch (objectStatus)
		{
		default:
			ULS.SendTraceTag(1680896378u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "Could not execute query '{0}' because it had an unexpected compilation status of '{1}'.", item.Name, objectStatus);
			throw new QueryException(AccessServerMessageId.QueryException_QueryCompilationFailure, item.Name);
		case AccessServerObjectStatus.CompileFailed:
			ULS.SendTraceTag(1680896560u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "Could not execute query '{0}' because it failed to compile.", item.Name);
			throw new QueryException(AccessServerMessageId.QueryException_QueryCompilationFailure, item.Name);
		case AccessServerObjectStatus.NeedsCompile:
		case AccessServerObjectStatus.Compiling:
			ULS.SendTraceTag(1680896561u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "Could not execute query '{0}' because it had not yet compiled.", item.Name);
			throw new QueryException(AccessServerMessageId.QueryException_QueryCompiling, item.Name);
		case AccessServerObjectStatus.Compiled:
		{
			if (string.IsNullOrEmpty(item.ServerObjectProperties))
			{
				ULS.SendTraceTag(1664562481u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "Could not execute query '{0}' because the compiled form could not be found.", item.Name);
				throw new QueryException(AccessServerMessageId.QueryException_QueryCompilationFailure, item.Name);
			}
			ExecutionPlan result = DeserializeExecutionPlan(item.ServerObjectProperties, item.Name, web);
			PerfmonUtilities.SetDurationMilliseconds(PCID.As14QpStorageReadDuration, PCID.As14QpStorageReadDurationBase, ticks);
			return result;
		}
		}
	}

	internal static ExecutionPlan GetExecutionPlan(IMSysAso msysAso, string queryName)
	{
		IMSysAsoItem iMSysAsoItem = msysAso.FindItem(queryName, AccessServerObjectType.Query);
		ExecutionPlan result = null;
		if (iMSysAsoItem != null)
		{
			result = GetExecutionPlan(iMSysAsoItem, msysAso.Web);
		}
		return result;
	}

	internal static ExecutionPlan CreateTransientExecutionPlan(ISchemaProvider schema, string markup, IMSysAso msysAso)
	{
		return CreateExecutionPlan(schema, markup, msysAso, null, updateStorage: false);
	}

	internal static ExecutionPlan CreateStoredExecutionPlan(ISchemaProvider schema, string markup, IMSysAso msysAso, IMSysAsoItem item, bool updateStorage)
	{
		return CreateExecutionPlan(schema, markup, msysAso, item, updateStorage);
	}

	private static ExecutionPlan CreateExecutionPlan(ISchemaProvider schema, string markup, IMSysAso msysAso, IMSysAsoItem item, bool updateStorage)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		CodeToRunElevated val = null;
		MetaDataCache metaDataCache = new MetaDataCache(schema);
		QueryObject queryObject = Microsoft.Office.Access.Server.Query.Compiler.Compiler.Compile(schema, metaDataCache, markup);
		ExecutionPlan executionPlan = ExecutionPlanAssembler.CreateExecutionPlan(msysAso, metaDataCache, queryObject);
		if (item != null)
		{
			long ticks = DateTime.Now.Ticks;
			if (string.IsNullOrEmpty(queryObject.Name))
			{
				queryObject.Name = item.Name;
			}
			string serverObjectProperties = SerializeExecutionPlan(executionPlan);
			item.ServerObjectProperties = serverObjectProperties;
			if (updateStorage)
			{
				ULS.PerfmonEvent(PCID.As14QpStorageWritesPerSecond);
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						//IL_000e: Expected O, but got Unknown
						try
						{
							item.Update();
						}
						catch (SPException ex)
						{
							SPException ex2 = ex;
							ULS.SendTraceTag(1903649397u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "QueryStorage.CreateQueryObject: Failed to update MSysASO with serialized Query Object. Stack trace: {0}", ex2);
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
				PerfmonUtilities.SetDurationMilliseconds(PCID.As14QpStorageWriteDuration, PCID.As14QpStorageWriteDurationBase, ticks);
			}
		}
		return executionPlan;
	}

	private static string SerializeExecutionPlan(ExecutionPlan executionPlan)
	{
		byte[] array = CustomBinaryFormatter.ToByteArray(executionPlan, s_serializationMapper);
		if (array == null)
		{
			ULS.SendTraceTag(1664562484u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "Unknown error during query serialization.");
			throw new QueryException(AccessServerMessageId.QueryException_QueryNotCompiled);
		}
		using NonClosingMemoryStream nonClosingMemoryStream = new NonClosingMemoryStream(array.Length);
		using (BinaryWriter binaryWriter = new BinaryWriter(nonClosingMemoryStream))
		{
			binaryWriter.Write(array.Length);
		}
		using (GZipStream gZipStream = new GZipStream(nonClosingMemoryStream, CompressionMode.Compress))
		{
			gZipStream.Write(array, 0, array.Length);
		}
		nonClosingMemoryStream.Flush();
		return Convert.ToBase64String(nonClosingMemoryStream.ToArray());
	}

	private static ExecutionPlan DeserializeExecutionPlan(string serializedPlan, string queryName, SPWeb web)
	{
		try
		{
			byte[] buffer;
			try
			{
				buffer = Convert.FromBase64String(serializedPlan);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1680896562u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "Exception thrown while retrieving and decoding compiled query '{0}': {1}", queryName, ex.ToString());
				throw;
			}
			byte[] buffer2;
			using (NonClosingMemoryStream nonClosingMemoryStream = new NonClosingMemoryStream(buffer, writable: false))
			{
				int num;
				using (BinaryReader binaryReader = new BinaryReader(nonClosingMemoryStream))
				{
					num = binaryReader.ReadInt32();
				}
				if (num < 0 || num > 200000)
				{
					throw new QueryException(AccessServerMessageId.QueryException_InvalidCompiledQueryFormat);
				}
				if (num > 200000)
				{
					ULS.SendTraceTag(1664562482u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Medium, "Rejecting unexpectedly large compiled query '{0}' of '{1}' bytes.", queryName, num);
					throw new QueryException(AccessServerMessageId.QueryException_InvalidCompiledQueryFormat);
				}
				buffer2 = new byte[num];
				try
				{
					using GZipStream gZipStream = new GZipStream(nonClosingMemoryStream, CompressionMode.Decompress);
					int num2 = gZipStream.Read(buffer2, 0, num);
					if (num2 != num)
					{
						throw new QueryException(AccessServerMessageId.QueryException_InvalidCompiledQueryFormat);
					}
					if (gZipStream.ReadByte() != -1)
					{
						throw new QueryException(AccessServerMessageId.QueryException_InvalidCompiledQueryFormat);
					}
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(1680896563u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "Exception thrown while decompressing compiled query '{0}': {1}", queryName, ex2.ToString());
					throw;
				}
			}
			try
			{
				return (ExecutionPlan)CustomBinaryFormatter.FromByteArray(buffer2, s_serializationMapper);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(1680896564u, ULSCat.msoulscat_ACCSRV14_Query, ULSTraceLevel.Unexpected, "Exception thrown while deserializing compiled query '{0}': {1}", queryName, ex3.ToString());
				throw;
			}
		}
		catch (Exception)
		{
			if (web != null && !VersioningUtilities.HasSupportedCompileVersion(web))
			{
				throw new QueryException(AccessServerMessageId.QueryException_ServerUpgraded);
			}
			throw;
		}
	}

	[Conditional("DEBUG")]
	private static void ValidateSerialization(ExecutionPlan executionPlan)
	{
		try
		{
			string serializedPlan = SerializeExecutionPlan(executionPlan);
			ExecutionPlan executionPlan2 = DeserializeExecutionPlan(serializedPlan, "(not available)", null);
			SerializeExecutionPlan(executionPlan2);
		}
		catch (Exception)
		{
		}
	}
}
