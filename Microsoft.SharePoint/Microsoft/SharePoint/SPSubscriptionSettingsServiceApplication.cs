using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Principal;
using System.ServiceModel;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001F1A RID: 7962
	[Guid("8FA9848B-0D86-4346-B2B5-2E11521FAF61")]
	[IisWebServiceApplicationBackupBehavior]
	internal sealed class SPSubscriptionSettingsServiceApplication : SPIisWebServiceApplication, ISubscriptionSettingsServiceApplication
	{
		// Token: 0x06013BBB RID: 80827 RVA: 0x007A755A File Offset: 0x007A575A
		public SPSubscriptionSettingsServiceApplication()
		{
		}

		// Token: 0x06013BBC RID: 80828 RVA: 0x007A7562 File Offset: 0x007A5762
		private SPSubscriptionSettingsServiceApplication(string name, SPSubscriptionSettingsService service, SPSubscriptionSettingsDatabase database, SPIisWebServiceApplicationPool applicationPool)
			: base(name, service, applicationPool)
		{
			if (null == database)
			{
				throw new ArgumentNullException("database");
			}
			this.m_database = database;
			this.Status = SPObjectStatus.Offline;
		}

		// Token: 0x06013BBD RID: 80829 RVA: 0x007A7590 File Offset: 0x007A5790
		public override void Provision()
		{
			this.Status = SPObjectStatus.Provisioning;
			this.Update();
			this.m_database.Provision();
			this.m_database.GrantOwnerAccessToDatabaseAccount();
			base.Provision();
			this.Status = SPObjectStatus.Online;
			this.Update();
		}

		// Token: 0x06013BBE RID: 80830 RVA: 0x007A75C8 File Offset: 0x007A57C8
		public override void Unprovision(bool deleteData)
		{
			this.Status = SPObjectStatus.Unprovisioning;
			this.Update();
			base.Unprovision(deleteData);
			if (deleteData)
			{
				this.m_database.Unprovision();
			}
			this.Status = SPObjectStatus.Disabled;
			this.Update();
		}

		// Token: 0x06013BBF RID: 80831 RVA: 0x007A75F9 File Offset: 0x007A57F9
		public override void Delete()
		{
			base.Delete();
			this.m_database.Delete();
		}

		// Token: 0x06013BC0 RID: 80832 RVA: 0x007A760C File Offset: 0x007A580C
		protected override void OnProcessIdentityChanged(SecurityIdentifier processSecurityIdentifier)
		{
			this.m_database.EnsureApplicationPoolAccess(processSecurityIdentifier);
			base.OnProcessIdentityChanged(processSecurityIdentifier);
		}

		// Token: 0x06013BC1 RID: 80833 RVA: 0x007A7621 File Offset: 0x007A5821
		private static void ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType faultType)
		{
			SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(faultType, string.Empty);
		}

		// Token: 0x06013BC2 RID: 80834 RVA: 0x007A7630 File Offset: 0x007A5830
		internal static void ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType faultType, string message)
		{
			SPSubscriptionSettingsActionFault spsubscriptionSettingsActionFault = new SPSubscriptionSettingsActionFault(faultType, message);
			throw new FaultException<SPSubscriptionSettingsActionFault>(spsubscriptionSettingsActionFault);
		}

		// Token: 0x17005F4E RID: 24398
		// (get) Token: 0x06013BC3 RID: 80835 RVA: 0x007A764B File Offset: 0x007A584B
		public override string TypeName
		{
			get
			{
				return SPResource.GetString("SubscriptionSettingsServiceApplicationTypeName", new object[0]);
			}
		}

		// Token: 0x17005F4F RID: 24399
		// (get) Token: 0x06013BC4 RID: 80836 RVA: 0x007A765D File Offset: 0x007A585D
		public override Guid ApplicationClassId
		{
			get
			{
				return new Guid("34E1ED51-EE5B-4d0c-ADAC-7391B7D82C43");
			}
		}

		// Token: 0x17005F50 RID: 24400
		// (get) Token: 0x06013BC5 RID: 80837 RVA: 0x007A7669 File Offset: 0x007A5869
		public override Version ApplicationVersion
		{
			get
			{
				return new Version("1.0.0.0");
			}
		}

		// Token: 0x17005F51 RID: 24401
		// (get) Token: 0x06013BC6 RID: 80838 RVA: 0x007A7675 File Offset: 0x007A5875
		protected override string DefaultEndpointName
		{
			get
			{
				return "http";
			}
		}

		// Token: 0x17005F52 RID: 24402
		// (get) Token: 0x06013BC7 RID: 80839 RVA: 0x007A767C File Offset: 0x007A587C
		protected override string InstallPath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath("WebServices\\SubscriptionSettings");
			}
		}

		// Token: 0x17005F53 RID: 24403
		// (get) Token: 0x06013BC8 RID: 80840 RVA: 0x007A7688 File Offset: 0x007A5888
		protected override string VirtualPath
		{
			get
			{
				return "SubscriptionSettings.svc";
			}
		}

		// Token: 0x17005F54 RID: 24404
		// (get) Token: 0x06013BC9 RID: 80841 RVA: 0x007A768F File Offset: 0x007A588F
		// (set) Token: 0x06013BCA RID: 80842 RVA: 0x007A7697 File Offset: 0x007A5897
		internal SPSubscriptionSettingsDatabase Database
		{
			get
			{
				return this.m_database;
			}
			set
			{
				this.m_database = value;
			}
		}

		// Token: 0x06013BCB RID: 80843 RVA: 0x007A76A0 File Offset: 0x007A58A0
		public SPSubscriptionSettingsPropertySetResult GetPropertySet(Guid propertySetId, Guid typeId)
		{
			SPSubscriptionSettingsPropertySetResult spsubscriptionSettingsPropertySetResult = null;
			if (Guid.Empty == propertySetId)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "propertySetId");
			}
			if (Guid.Empty == typeId)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "typeId");
			}
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetPropertySet"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetPropertySet"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@PropertySetId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = propertySetId;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
					sqlParameter3.Value = typeId;
					SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
					sqlParameter4.Value = ULS.CorrelationGet();
					using (SqlDataReader sqlDataReader = this.m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							spsubscriptionSettingsPropertySetResult = new SPSubscriptionSettingsPropertySetResult(true, propertySetId, sqlDataReader.GetInt64(0), sqlDataReader.GetString(1));
						}
						else
						{
							spsubscriptionSettingsPropertySetResult = new SPSubscriptionSettingsPropertySetResult();
						}
					}
				}
			}
			return spsubscriptionSettingsPropertySetResult;
		}

		// Token: 0x06013BCC RID: 80844 RVA: 0x007A780C File Offset: 0x007A5A0C
		public SPSubscriptionSettingsPropertySetInfo SetPropertySet(SPSubscriptionSettingsPropertySet propertySet)
		{
			SPSubscriptionSettingsPropertySetInfo spsubscriptionSettingsPropertySetInfo = null;
			if (propertySet == null)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentNullException, "propertySet");
			}
			Guid guid = propertySet.PropertySetId;
			if (Guid.Empty == guid)
			{
				guid = Guid.NewGuid();
			}
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.SetPropertySet"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_PutPropertySet"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@PropertySetId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = guid;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
					sqlParameter3.Value = propertySet.TypeId;
					SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Version", SqlDbType.BigInt);
					if (0L == propertySet.Version)
					{
						sqlParameter4.Value = DBNull.Value;
					}
					else
					{
						sqlParameter4.Value = propertySet.Version;
					}
					SqlParameter sqlParameter5 = sqlCommand.Parameters.Add("@Xml", SqlDbType.Xml);
					sqlParameter5.Value = propertySet.Xml;
					SqlParameter sqlParameter6 = sqlCommand.Parameters.Add("@NewVersion", SqlDbType.BigInt);
					sqlParameter6.Direction = ParameterDirection.Output;
					SqlParameter sqlParameter7 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
					sqlParameter7.Value = ULS.CorrelationGet();
					this.m_database.SqlSession.ExecuteNonQuery(sqlCommand);
					switch ((int)sqlParameter.Value)
					{
					case 0:
						goto IL_01C5;
					case 1:
						SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDeletedConcurrencyException);
						goto IL_01C5;
					case 3:
						SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPUpdatedConcurrencyException);
						goto IL_01C5;
					}
					SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", new object[]
					{
						"proc_PutPropertySet",
						(int)sqlParameter.Value
					}));
					IL_01C5:
					spsubscriptionSettingsPropertySetInfo = new SPSubscriptionSettingsPropertySetInfo(guid, (long)sqlParameter6.Value);
				}
			}
			return spsubscriptionSettingsPropertySetInfo;
		}

		// Token: 0x06013BCD RID: 80845 RVA: 0x007A7A40 File Offset: 0x007A5C40
		public void DeletePropertySet(Guid propertySetId, Guid typeId, long version)
		{
			if (Guid.Empty == propertySetId)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "propertySetId");
			}
			if (Guid.Empty == typeId)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "typeId");
			}
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.DeletePropertySet"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_DropPropertySet"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@PropertySetId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = propertySetId;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
					sqlParameter3.Value = typeId;
					SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@Version", SqlDbType.BigInt);
					sqlParameter4.Value = version;
					SqlParameter sqlParameter5 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
					sqlParameter5.Value = ULS.CorrelationGet();
					this.m_database.SqlSession.ExecuteNonQuery(sqlCommand);
					switch ((int)sqlParameter.Value)
					{
					case 0:
						goto IL_0169;
					case 2:
						SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPUpdatedConcurrencyException);
						goto IL_0169;
					case 3:
						SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDeletedConcurrencyException);
						goto IL_0169;
					}
					SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", new object[]
					{
						"proc_DropPropertySet",
						(int)sqlParameter.Value
					}));
					IL_0169:;
				}
			}
		}

		// Token: 0x06013BCE RID: 80846 RVA: 0x007A7C04 File Offset: 0x007A5E04
		public List<Guid> GetPropertySetIds(Guid typeId)
		{
			if (Guid.Empty == typeId)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "typeId");
			}
			List<Guid> list = new List<Guid>();
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetPropertySetIds"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetPropertySetIdsByType"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = typeId;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
					sqlParameter3.Value = ULS.CorrelationGet();
					using (SqlDataReader sqlDataReader = this.m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							list.Add(sqlDataReader.GetGuid(0));
						}
					}
					int num = (int)sqlParameter.Value;
					if (num != 0)
					{
						SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", new object[]
						{
							"proc_GetPropertySetsByType",
							(int)sqlParameter.Value
						}));
					}
				}
			}
			return list;
		}

		// Token: 0x06013BCF RID: 80847 RVA: 0x007A7D98 File Offset: 0x007A5F98
		public Guid GetMapping(Guid subscriptionId, Guid typeId)
		{
			Guid guid = Guid.Empty;
			if (Guid.Empty == subscriptionId)
			{
				throw new ArgumentOutOfRangeException("subscriptionId");
			}
			if (Guid.Empty == typeId)
			{
				throw new ArgumentOutOfRangeException("typeId");
			}
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetMapping"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSubscriptionPropertySetId"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = subscriptionId;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
					sqlParameter3.Value = typeId;
					SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
					sqlParameter4.Value = ULS.CorrelationGet();
					using (SqlDataReader sqlDataReader = this.m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							guid = sqlDataReader.GetGuid(0);
						}
					}
				}
			}
			return guid;
		}

		// Token: 0x06013BD0 RID: 80848 RVA: 0x007A7EF0 File Offset: 0x007A60F0
		public void SetMapping(Guid subscriptionId, Guid typeId, Guid propertySetId)
		{
			if (Guid.Empty == subscriptionId)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "subscriptionId");
			}
			if (Guid.Empty == typeId)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "typeId");
			}
			if (Guid.Empty == propertySetId)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "propertySetId");
			}
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.SetMapping"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_SetSubscriptionMapping"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = subscriptionId;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
					sqlParameter3.Value = typeId;
					SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@PropertySetId", SqlDbType.UniqueIdentifier);
					sqlParameter4.Value = propertySetId;
					SqlParameter sqlParameter5 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
					sqlParameter5.Value = ULS.CorrelationGet();
					this.m_database.SqlSession.ExecuteNonQuery(sqlCommand);
					int num = (int)sqlParameter.Value;
					if (num != 0)
					{
						SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", new object[]
						{
							"proc_SetSubscriptionMapping",
							(int)sqlParameter.Value
						}));
					}
				}
			}
		}

		// Token: 0x06013BD1 RID: 80849 RVA: 0x007A80AC File Offset: 0x007A62AC
		public void DeleteMapping(Guid subscriptionId, Guid typeId)
		{
			if (Guid.Empty == subscriptionId)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "subscriptionId");
			}
			if (Guid.Empty == typeId)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "typeId");
			}
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.DeleteMapping"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_DropSubscriptionMapping"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = subscriptionId;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
					sqlParameter3.Value = typeId;
					SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
					sqlParameter4.Value = ULS.CorrelationGet();
					this.m_database.SqlSession.ExecuteNonQuery(sqlCommand);
					int num = (int)sqlParameter.Value;
					if (num != 0)
					{
						SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", new object[]
						{
							"proc_DropSubscriptionMapping",
							(int)sqlParameter.Value
						}));
					}
				}
			}
		}

		// Token: 0x06013BD2 RID: 80850 RVA: 0x007A8214 File Offset: 0x007A6414
		public List<Guid> GetStoredSiteSubscriptions()
		{
			List<Guid> list = new List<Guid>();
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetStoredSiteSubscriptions"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSiteSubscriptions"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = ULS.CorrelationGet();
					using (SqlDataReader sqlDataReader = this.m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						while (sqlDataReader.Read())
						{
							list.Add((Guid)sqlDataReader["SubscriptionId"]);
						}
					}
					int num = (int)sqlParameter.Value;
					if (num != 0)
					{
						SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", new object[]
						{
							"proc_GetSiteSubscriptions",
							(int)sqlParameter.Value
						}));
					}
				}
			}
			return list;
		}

		// Token: 0x06013BD3 RID: 80851 RVA: 0x007A8354 File Offset: 0x007A6554
		public SPSubscriptionSettingsPropertySetResult GetSubscriptionPropertySet(Guid subscriptionId, Guid typeId)
		{
			SPSubscriptionSettingsPropertySetResult spsubscriptionSettingsPropertySetResult = null;
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetSubscriptionPropertySet"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSubscriptionPropertySet"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = subscriptionId;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
					sqlParameter3.Value = typeId;
					SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
					sqlParameter4.Value = ULS.CorrelationGet();
					using (SqlDataReader sqlDataReader = this.m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							spsubscriptionSettingsPropertySetResult = new SPSubscriptionSettingsPropertySetResult(true, sqlDataReader.GetGuid(2), sqlDataReader.GetInt64(0), sqlDataReader.GetString(1));
						}
						else
						{
							spsubscriptionSettingsPropertySetResult = new SPSubscriptionSettingsPropertySetResult();
						}
					}
				}
			}
			return spsubscriptionSettingsPropertySetResult;
		}

		// Token: 0x06013BD4 RID: 80852 RVA: 0x007A8498 File Offset: 0x007A6698
		public SPSubscriptionSettingsPropertySetInfo SetSubscriptionPropertySet(Guid subscriptionId, SPSubscriptionSettingsPropertySet propertySet)
		{
			if (Guid.Empty == subscriptionId)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentOutOfRangeException, "subscriptionId");
			}
			if (propertySet == null)
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.ArgumentNullException, "propertySet");
			}
			SPSubscriptionSettingsPropertySetInfo spsubscriptionSettingsPropertySetInfo = null;
			Guid guid = Guid.NewGuid();
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.SetSubscriptionPropertySet"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_SetSubscriptionPropertySet"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = subscriptionId;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@TypeId", SqlDbType.UniqueIdentifier);
					sqlParameter3.Value = propertySet.TypeId;
					SqlParameter sqlParameter4 = sqlCommand.Parameters.Add("@PropertySetId", SqlDbType.UniqueIdentifier);
					sqlParameter4.Value = guid;
					SqlParameter sqlParameter5 = sqlCommand.Parameters.Add("@Xml", SqlDbType.Xml);
					sqlParameter5.Value = propertySet.Xml;
					SqlParameter sqlParameter6 = sqlCommand.Parameters.Add("@NewVersion", SqlDbType.BigInt);
					sqlParameter6.Direction = ParameterDirection.Output;
					SqlParameter sqlParameter7 = sqlCommand.Parameters.Add("@CorrelationId", SqlDbType.UniqueIdentifier);
					sqlParameter7.Value = ULS.CorrelationGet();
					this.m_database.SqlSession.ExecuteNonQuery(sqlCommand);
					int num = (int)sqlParameter.Value;
					if (num != 0)
					{
						SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", new object[]
						{
							"proc_SetSubscriptionPropertySet",
							(int)sqlParameter.Value
						}));
					}
					spsubscriptionSettingsPropertySetInfo = new SPSubscriptionSettingsPropertySetInfo(guid, (long)sqlParameter6.Value);
				}
			}
			return spsubscriptionSettingsPropertySetInfo;
		}

		// Token: 0x06013BD5 RID: 80853 RVA: 0x007A8690 File Offset: 0x007A6890
		public SPSubscriptionMetadata GetSubscriptionMetadata(Guid subscriptionId)
		{
			string text = null;
			SPSubscriptionMetadata spsubscriptionMetadata = null;
			bool flag = false;
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.GetSubscriptionMetadata"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_GetSubscriptionMetadata"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = subscriptionId;
					using (SqlDataReader sqlDataReader = this.m_database.SqlSession.ExecuteReader(sqlCommand, CommandBehavior.CloseConnection))
					{
						if (sqlDataReader.Read())
						{
							text = sqlDataReader.GetString(0);
						}
					}
					switch ((int)sqlParameter.Value)
					{
					case 0:
						flag = true;
						goto IL_00F8;
					case 2:
						flag = false;
						goto IL_00F8;
					}
					SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", new object[]
					{
						"proc_GetSubscriptionMetadata",
						(int)sqlParameter.Value
					}));
					IL_00F8:
					if (flag)
					{
						spsubscriptionMetadata = new SPSubscriptionMetadata(text, subscriptionId);
					}
				}
			}
			return spsubscriptionMetadata;
		}

		// Token: 0x06013BD6 RID: 80854 RVA: 0x007A87E4 File Offset: 0x007A69E4
		public void PutSubscriptionMetadata(SPSubscriptionMetadata metadata)
		{
			if (string.IsNullOrEmpty(metadata.Name))
			{
				SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPException, SPResource.GetString("SPSiteSubscriptionNameInvalid", new object[] { 48.ToString(CultureInfo.InvariantCulture) }));
			}
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.PutSubscriptionMetadata"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_PutSubscriptionMetadata"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = metadata.SubscriptionId;
					SqlParameter sqlParameter3 = sqlCommand.Parameters.Add("@Name", SqlDbType.NVarChar);
					sqlParameter3.Value = metadata.Name;
					this.m_database.SqlSession.ExecuteNonQuery(sqlCommand);
					int num = (int)sqlParameter.Value;
					if (num != 0)
					{
						if (num == 80)
						{
							SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPException, SPResource.GetString("SPSiteSubscriptionMetadataAlreadyExists", new object[]
							{
								metadata.SubscriptionId.ToString(),
								metadata.Name
							}));
						}
						else
						{
							SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", new object[]
							{
								"proc_PutSubscriptionMetadata",
								(int)sqlParameter.Value
							}));
						}
					}
				}
			}
		}

		// Token: 0x06013BD7 RID: 80855 RVA: 0x007A8994 File Offset: 0x007A6B94
		public string GetSubscriptionNextAppSiteDomainId(Guid subscriptionId, uint numberOfAppSiteDomainIds)
		{
			string text = null;
			int num = 0;
			RNGCryptoServiceProvider rngcryptoServiceProvider = new RNGCryptoServiceProvider();
			while ((long)num < (long)((ulong)numberOfAppSiteDomainIds))
			{
				byte[] array = new byte[3];
				rngcryptoServiceProvider.GetBytes(array);
				string text2 = BitConverter.ToString(array, 0, 3);
				text2 = text2.Replace("-", string.Empty);
				ULS.SendTraceTag(2487067U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "Generated next app site domain id {0} for site subscription id {1}.", new object[] { text2, subscriptionId });
				if (text == null)
				{
					text = text2;
				}
				else
				{
					if (-1 != text.IndexOf(text2, StringComparison.OrdinalIgnoreCase))
					{
						ULS.SendTraceTag(2487069U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "The generated next app site domain id {0} for site subscription id {1} has been duplicated so will try to generate another random one.", new object[] { text2, subscriptionId });
						continue;
					}
					text = text + "," + text2;
					ULS.SendTraceTag(2487068U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "Concatenated generated next app site domain id {0} for site subscription id {1}.", new object[] { text2, subscriptionId });
				}
				num++;
			}
			ULS.SendTraceTag(2487070U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "The generated next app site domain id(s) for site subscription Id {0} are {1}.", new object[] { subscriptionId, text });
			return text;
		}

		// Token: 0x06013BD8 RID: 80856 RVA: 0x007A8AD0 File Offset: 0x007A6CD0
		public void DeleteSubscriptionMetadata(Guid subscriptionId)
		{
			using (new SPMonitoredScope("SPSubscriptionSettingsServiceApplication.DeleteSubscriptionMetadata"))
			{
				using (SqlCommand sqlCommand = new SqlCommand("dbo.proc_DeleteSubscriptionMetadata"))
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
					sqlParameter.Direction = ParameterDirection.ReturnValue;
					SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@SubscriptionId", SqlDbType.UniqueIdentifier);
					sqlParameter2.Value = subscriptionId;
					this.m_database.SqlSession.ExecuteNonQuery(sqlCommand);
					switch ((int)sqlParameter.Value)
					{
					case 0:
						goto IL_00EC;
					case 2:
						ULS.SendTraceTag(1413964U, ULSCat.msoulscat_WSS_SiteSubscription, ULSTraceLevel.Medium, "Site subscription Id {0} could not be found and thus was not deleted. This will not be treated as an error.", new object[] { subscriptionId });
						goto IL_00EC;
					}
					SPSubscriptionSettingsServiceApplication.ThrowDeclaredFault(SPSubscriptionSettingsActionFaultType.SPDatabaseException, SPResource.GetString("InvalidStoredProcedureReturnValue", new object[]
					{
						"proc_DeleteSubscriptionMetadata",
						(int)sqlParameter.Value
					}));
					IL_00EC:;
				}
			}
		}

		// Token: 0x06013BD9 RID: 80857 RVA: 0x007A8C00 File Offset: 0x007A6E00
		internal static SPSubscriptionSettingsServiceApplication Create(string name, SPSubscriptionSettingsService service, SPSubscriptionSettingsDatabase database, SPIisWebServiceApplicationPool applicationPool)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (null == service)
			{
				throw new ArgumentNullException("service");
			}
			if (null == database)
			{
				throw new ArgumentNullException("database");
			}
			if (null == applicationPool)
			{
				throw new ArgumentNullException("applicationPool");
			}
			SPSubscriptionSettingsServiceApplication spsubscriptionSettingsServiceApplication = new SPSubscriptionSettingsServiceApplication(name, service, database, applicationPool);
			spsubscriptionSettingsServiceApplication.Update();
			spsubscriptionSettingsServiceApplication.AddServiceEndpoint("http", SPIisWebServiceBindingType.Http, "optimized");
			spsubscriptionSettingsServiceApplication.AddServiceEndpoint("https", SPIisWebServiceBindingType.Https, "secure");
			return spsubscriptionSettingsServiceApplication;
		}

		// Token: 0x0400CEE5 RID: 52965
		[Persisted]
		private SPSubscriptionSettingsDatabase m_database;
	}
}
