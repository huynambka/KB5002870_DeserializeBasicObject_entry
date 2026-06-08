using System;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers;

internal class SequenceDataReaderWriter : ISequenceDataReaderWriter
{
	private static readonly TimeSpan PersistedStoreAccessTimeout = new TimeSpan(0, 0, 1);

	private readonly string PersistenceLocation;

	private readonly string SynchronousAccessMutexName;

	public SequenceDataReaderWriter(string persistenceLocation)
	{
		if (string.IsNullOrWhiteSpace(persistenceLocation))
		{
			throw new ArgumentNullException("persistenceLocation", "Cannot initialize SequenceDataReaderWriter with null or empty persistence location.");
		}
		PersistenceLocation = persistenceLocation;
		SynchronousAccessMutexName = $"Global\\{PersistenceLocation.Substring(PersistenceLocation.LastIndexOf('\\') + 1)}";
	}

	public void Initialize()
	{
		if (!TryGetPersistedData(out var _, out var _))
		{
			ULS.SendTraceTag(23961692u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "Attempting to create {0}", PersistenceLocation);
			WriteData(0, DateTime.UtcNow);
		}
	}

	public bool TryGetPersistedData(out int sequenceNumber, out DateTime timestamp)
	{
		sequenceNumber = 0;
		timestamp = DateTime.MinValue;
		try
		{
			using (BinaryReader binaryReader = new BinaryReader(File.Open(PersistenceLocation, FileMode.Open)))
			{
				sequenceNumber = binaryReader.ReadInt32();
				timestamp = DateTime.FromBinary(binaryReader.ReadInt64());
			}
			return true;
		}
		catch (IOException ex)
		{
			OpenHandleHelper.LogProcessesWithHandleToFile(PersistenceLocation, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High);
			ULS.SendTraceTag(23961693u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Unable to read {0} with IOexception: {1}", PersistenceLocation, ex.ToString());
			return false;
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(23961694u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to read {0} with exception: {1}", PersistenceLocation, ex2.ToString());
			return false;
		}
	}

	public int IncrementPersistedData(DateTime timestamp)
	{
		int updatedSequenceNumber = -5;
		using (DiskAccessMutex diskAccessMutex = new DiskAccessMutex(SynchronousAccessMutexName, PersistedStoreAccessTimeout))
		{
			if (!diskAccessMutex.IsAcquired)
			{
				ULS.SendTraceTag(23961695u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Failed to get mutex {0} for file {1}. A sequence number could not be retrieved.", SynchronousAccessMutexName, PersistenceLocation);
				return -4;
			}
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					bool flag = File.Exists(PersistenceLocation);
					using FileStream fileStream = File.Open(PersistenceLocation, FileMode.OpenOrCreate);
					if (flag)
					{
						using BinaryReader binaryReader = new BinaryReader(fileStream, Encoding.Default, leaveOpen: true);
						int num = binaryReader.ReadInt32();
						DateTime dateTime = DateTime.FromBinary(binaryReader.ReadInt64());
						updatedSequenceNumber = ((!(timestamp.Date == dateTime.Date)) ? 1 : (++num));
						fileStream.Seek(0L, SeekOrigin.Begin);
					}
					else
					{
						updatedSequenceNumber = 1;
					}
					using BinaryWriter binaryWriter = new BinaryWriter(fileStream, Encoding.Default, leaveOpen: false);
					binaryWriter.Write(updatedSequenceNumber);
					binaryWriter.Write(timestamp.ToBinary());
				});
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(23961696u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception trying to increment stored sequence number. {0}", ex.ToString());
				return -5;
			}
		}
		return updatedSequenceNumber;
	}

	public void WriteData(int sequenceNumber, DateTime timestamp)
	{
		try
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				using BinaryWriter binaryWriter = new BinaryWriter(File.Open(PersistenceLocation, FileMode.OpenOrCreate));
				binaryWriter.Write(sequenceNumber);
				binaryWriter.Write(timestamp.ToBinary());
			});
		}
		catch (IOException ex)
		{
			OpenHandleHelper.LogProcessesWithHandleToFile(PersistenceLocation, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High);
			ULS.SendTraceTag(23961698u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Unable to write counter value to {0} with IOexception: {1}", PersistenceLocation, ex.ToString());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(23961699u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to write counter value to {0} with exception {1}", PersistenceLocation, ex2.ToString());
		}
	}
}
