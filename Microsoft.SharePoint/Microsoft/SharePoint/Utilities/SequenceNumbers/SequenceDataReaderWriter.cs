using System;
using System.IO;
using System.Text;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities.SequenceNumbers
{
	// Token: 0x020021B4 RID: 8628
	internal class SequenceDataReaderWriter : ISequenceDataReaderWriter
	{
		// Token: 0x06015345 RID: 86853 RVA: 0x0082866C File Offset: 0x0082686C
		public SequenceDataReaderWriter(string persistenceLocation)
		{
			if (string.IsNullOrWhiteSpace(persistenceLocation))
			{
				throw new ArgumentNullException("persistenceLocation", "Cannot initialize SequenceDataReaderWriter with null or empty persistence location.");
			}
			this.PersistenceLocation = persistenceLocation;
			this.SynchronousAccessMutexName = string.Format("Global\\{0}", this.PersistenceLocation.Substring(this.PersistenceLocation.LastIndexOf('\\') + 1));
		}

		// Token: 0x06015346 RID: 86854 RVA: 0x008286C8 File Offset: 0x008268C8
		public void Initialize()
		{
			int num;
			DateTime dateTime;
			if (!this.TryGetPersistedData(out num, out dateTime))
			{
				ULS.SendTraceTag(23961692U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "Attempting to create {0}", new object[] { this.PersistenceLocation });
				this.WriteData(0, DateTime.UtcNow);
			}
		}

		// Token: 0x06015347 RID: 86855 RVA: 0x00828714 File Offset: 0x00826914
		public bool TryGetPersistedData(out int sequenceNumber, out DateTime timestamp)
		{
			sequenceNumber = 0;
			timestamp = DateTime.MinValue;
			bool flag;
			try
			{
				using (BinaryReader binaryReader = new BinaryReader(File.Open(this.PersistenceLocation, FileMode.Open)))
				{
					sequenceNumber = binaryReader.ReadInt32();
					timestamp = DateTime.FromBinary(binaryReader.ReadInt64());
				}
				flag = true;
			}
			catch (IOException ex)
			{
				OpenHandleHelper.LogProcessesWithHandleToFile(this.PersistenceLocation, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High);
				ULS.SendTraceTag(23961693U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Unable to read {0} with IOexception: {1}", new object[]
				{
					this.PersistenceLocation,
					ex.ToString()
				});
				flag = false;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(23961694U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to read {0} with exception: {1}", new object[]
				{
					this.PersistenceLocation,
					ex2.ToString()
				});
				flag = false;
			}
			return flag;
		}

		// Token: 0x06015348 RID: 86856 RVA: 0x0082892C File Offset: 0x00826B2C
		public int IncrementPersistedData(DateTime timestamp)
		{
			int updatedSequenceNumber = -5;
			using (DiskAccessMutex diskAccessMutex = new DiskAccessMutex(this.SynchronousAccessMutexName, SequenceDataReaderWriter.PersistedStoreAccessTimeout))
			{
				if (!diskAccessMutex.IsAcquired)
				{
					ULS.SendTraceTag(23961695U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Failed to get mutex {0} for file {1}. A sequence number could not be retrieved.", new object[] { this.SynchronousAccessMutexName, this.PersistenceLocation });
					return -4;
				}
				try
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						bool flag = File.Exists(this.PersistenceLocation);
						using (FileStream fileStream = File.Open(this.PersistenceLocation, FileMode.OpenOrCreate))
						{
							if (flag)
							{
								using (BinaryReader binaryReader = new BinaryReader(fileStream, Encoding.Default, true))
								{
									int num = binaryReader.ReadInt32();
									DateTime dateTime = DateTime.FromBinary(binaryReader.ReadInt64());
									updatedSequenceNumber = ((timestamp.Date == dateTime.Date) ? (num + 1) : 1);
									fileStream.Seek(0L, SeekOrigin.Begin);
									goto IL_008B;
								}
							}
							updatedSequenceNumber = 1;
							IL_008B:
							using (BinaryWriter binaryWriter = new BinaryWriter(fileStream, Encoding.Default, false))
							{
								binaryWriter.Write(updatedSequenceNumber);
								binaryWriter.Write(timestamp.ToBinary());
							}
						}
					});
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(23961696U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Exception trying to increment stored sequence number. {0}", new object[] { ex.ToString() });
					return -5;
				}
			}
			return updatedSequenceNumber;
		}

		// Token: 0x06015349 RID: 86857 RVA: 0x00828A8C File Offset: 0x00826C8C
		public void WriteData(int sequenceNumber, DateTime timestamp)
		{
			try
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (BinaryWriter binaryWriter = new BinaryWriter(File.Open(this.PersistenceLocation, FileMode.OpenOrCreate)))
					{
						binaryWriter.Write(sequenceNumber);
						binaryWriter.Write(timestamp.ToBinary());
					}
				});
			}
			catch (IOException ex)
			{
				OpenHandleHelper.LogProcessesWithHandleToFile(this.PersistenceLocation, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High);
				ULS.SendTraceTag(23961698U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.High, "Unable to write counter value to {0} with IOexception: {1}", new object[]
				{
					this.PersistenceLocation,
					ex.ToString()
				});
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(23961699U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "Unable to write counter value to {0} with exception {1}", new object[]
				{
					this.PersistenceLocation,
					ex2.ToString()
				});
			}
		}

		// Token: 0x0400DC40 RID: 56384
		private static readonly TimeSpan PersistedStoreAccessTimeout = new TimeSpan(0, 0, 1);

		// Token: 0x0400DC41 RID: 56385
		private readonly string PersistenceLocation;

		// Token: 0x0400DC42 RID: 56386
		private readonly string SynchronousAccessMutexName;
	}
}
