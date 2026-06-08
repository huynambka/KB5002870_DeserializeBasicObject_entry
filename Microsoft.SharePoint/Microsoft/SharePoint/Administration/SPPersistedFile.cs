using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000960 RID: 2400
	[Guid("8DB85FC9-F090-4762-93AA-022E2BA0CC55")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPPersistedFile : SPPersistedObject
	{
		// Token: 0x06006380 RID: 25472 RVA: 0x002EBA6F File Offset: 0x002E9C6F
		public SPPersistedFile()
		{
		}

		// Token: 0x06006381 RID: 25473 RVA: 0x002EBA7F File Offset: 0x002E9C7F
		public SPPersistedFile(string name, string filename, SPPersistedObject owner)
			: base(name, owner, Guid.NewGuid())
		{
			this.m_FileName = filename;
		}

		// Token: 0x06006382 RID: 25474 RVA: 0x002EBA9D File Offset: 0x002E9C9D
		public SPPersistedFile(string filename, SPPersistedObject owner)
			: this(Path.GetFileName(filename), filename, owner)
		{
		}

		// Token: 0x17001C30 RID: 7216
		// (get) Token: 0x06006383 RID: 25475 RVA: 0x002EBAAD File Offset: 0x002E9CAD
		internal long FileSize
		{
			get
			{
				return this.m_FileSize;
			}
		}

		// Token: 0x06006384 RID: 25476 RVA: 0x002EBAB8 File Offset: 0x002E9CB8
		public override void Update()
		{
			if (this.m_FileSize == -1L)
			{
				using (FileStream fileStream = new FileStream(this.m_FileName, FileMode.Open, FileAccess.Read))
				{
					this.m_FileSize = fileStream.Length;
					this.m_FileName = null;
					base.Update();
					this.PutFile(fileStream);
					return;
				}
			}
			base.Update();
		}

		// Token: 0x06006385 RID: 25477 RVA: 0x002EBB20 File Offset: 0x002E9D20
		public void SaveAs(string fileName)
		{
			int persistedFileChunkSize = base.Farm.PersistedFileChunkSize;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_getFile(new Guid?(base.Id)))
			{
				using (SqlDataReader sqlDataReader = base.ConfigurationDatabase.SqlSession.ExecuteReader(spsqlCommand, CommandBehavior.SequentialAccess | CommandBehavior.CloseConnection))
				{
					if (!sqlDataReader.Read())
					{
						throw new InvalidDataException(SPResource.GetString("UnableToReadPersistedFile", new object[] { fileName, base.Id }));
					}
					long num = 0L;
					using (FileStream fileStream = new FileStream(fileName, FileMode.Create, FileAccess.Write))
					{
						using (BinaryWriter binaryWriter = new BinaryWriter(fileStream))
						{
							long bytes;
							do
							{
								byte[] array = new byte[persistedFileChunkSize];
								int num2 = (int)this.GetNextChunkSize(num);
								bytes = sqlDataReader.GetBytes(0, num, array, 0, num2);
								binaryWriter.Write(array, 0, (int)bytes);
								binaryWriter.Flush();
								num += bytes;
							}
							while (bytes > 0L);
						}
					}
				}
			}
		}

		// Token: 0x06006386 RID: 25478 RVA: 0x002EBC60 File Offset: 0x002E9E60
		private long GetNextChunkSize(long offset)
		{
			int persistedFileChunkSize = base.Farm.PersistedFileChunkSize;
			long num = (long)persistedFileChunkSize;
			if ((long)persistedFileChunkSize > this.m_FileSize - offset)
			{
				num = this.m_FileSize - offset;
			}
			return num;
		}

		// Token: 0x06006387 RID: 25479 RVA: 0x002EBC94 File Offset: 0x002E9E94
		private void PutFile(FileStream fs)
		{
			int persistedFileChunkSize = base.Farm.PersistedFileChunkSize;
			using (SPSqlCommand spsqlCommand = SPStoredProceduresConfig.proc_putFileSegment(new Guid?(base.Id), null, new int?(0)))
			{
				spsqlCommand.Parameters["@Bytes"].Size = persistedFileChunkSize;
				using (BinaryReader binaryReader = new BinaryReader(fs))
				{
					byte[] array = binaryReader.ReadBytes(persistedFileChunkSize);
					int num = 0;
					while (array.Length > 0)
					{
						spsqlCommand.Parameters["@Bytes"].Value = array;
						base.ConfigurationDatabase.SqlSession.ExecuteNonQuery(spsqlCommand);
						num += array.Length;
						spsqlCommand.Parameters["@Offset"].Value = num;
						array = binaryReader.ReadBytes((int)this.GetNextChunkSize((long)num));
					}
				}
			}
		}

		// Token: 0x04003B74 RID: 15220
		private string m_FileName;

		// Token: 0x04003B75 RID: 15221
		[Persisted]
		private long m_FileSize = -1L;
	}
}
