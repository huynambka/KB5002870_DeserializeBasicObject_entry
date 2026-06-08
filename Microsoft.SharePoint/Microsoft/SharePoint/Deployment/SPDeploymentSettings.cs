using System;
using System.Collections;
using System.IO;
using System.Security.Permissions;
using System.Xml.Serialization;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001800 RID: 6144
	[XmlType("DeploymentSettings")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPDeploymentSettings
	{
		// Token: 0x0600FDBE RID: 64958 RVA: 0x0063F994 File Offset: 0x0063DB94
		protected SPDeploymentSettings()
		{
		}

		// Token: 0x0600FDBF RID: 64959 RVA: 0x0063FA14 File Offset: 0x0063DC14
		protected SPDeploymentSettings(Uri siteUrl, string fileLocation, bool fileCompression, string baseFileName)
		{
			this.FileLocation = fileLocation;
			this.FileCompression = fileCompression;
			this.BaseFileName = baseFileName;
			this.m_siteUrl = siteUrl;
		}

		// Token: 0x17004DBD RID: 19901
		// (get) Token: 0x0600FDC0 RID: 64960 RVA: 0x0063FAAE File Offset: 0x0063DCAE
		internal ArrayList InternalDataFiles
		{
			get
			{
				if (this.m_dataFiles == null)
				{
					this.m_dataFiles = new ArrayList(1);
				}
				return this.m_dataFiles;
			}
		}

		// Token: 0x17004DBE RID: 19902
		// (get) Token: 0x0600FDC1 RID: 64961 RVA: 0x0063FACA File Offset: 0x0063DCCA
		internal DeploymentLogger Logger
		{
			get
			{
				if (this.m_Logger == null)
				{
					this.m_Logger = new DeploymentLogger();
				}
				return this.m_Logger;
			}
		}

		// Token: 0x17004DBF RID: 19903
		// (get) Token: 0x0600FDC2 RID: 64962 RVA: 0x0063FAE5 File Offset: 0x0063DCE5
		// (set) Token: 0x0600FDC3 RID: 64963 RVA: 0x0063FAED File Offset: 0x0063DCED
		[XmlIgnore]
		public bool CommandLineVerbose
		{
			get
			{
				return this.m_CommandLineVerbose;
			}
			set
			{
				this.m_CommandLineVerbose = value;
				this.Logger.WriteToConsole = this.CommandLineVerbose;
			}
		}

		// Token: 0x17004DC0 RID: 19904
		// (get) Token: 0x0600FDC4 RID: 64964 RVA: 0x0063FB07 File Offset: 0x0063DD07
		// (set) Token: 0x0600FDC5 RID: 64965 RVA: 0x0063FB0F File Offset: 0x0063DD0F
		[XmlIgnore]
		internal bool WarnOnUsingLastMajor
		{
			get
			{
				return this.m_WarnOnUsingLastMajor;
			}
			set
			{
				this.m_WarnOnUsingLastMajor = value;
			}
		}

		// Token: 0x17004DC1 RID: 19905
		// (get) Token: 0x0600FDC6 RID: 64966 RVA: 0x0063FB18 File Offset: 0x0063DD18
		// (set) Token: 0x0600FDC7 RID: 64967 RVA: 0x0063FB39 File Offset: 0x0063DD39
		[XmlAttribute(AttributeName = "SiteUrl", DataType = "string")]
		public string SiteUrl
		{
			get
			{
				if (!(this.m_siteUrl == null))
				{
					return this.m_siteUrl.ToString();
				}
				return string.Empty;
			}
			set
			{
				this.m_siteUrl = new Uri(value);
			}
		}

		// Token: 0x17004DC2 RID: 19906
		// (get) Token: 0x0600FDC8 RID: 64968 RVA: 0x0063FB47 File Offset: 0x0063DD47
		// (set) Token: 0x0600FDC9 RID: 64969 RVA: 0x0063FB4F File Offset: 0x0063DD4F
		[XmlIgnore]
		public Guid WebId
		{
			get
			{
				return this.m_webID;
			}
			set
			{
				if (value == Guid.Empty)
				{
					throw new ArgumentNullException("value");
				}
				this.m_webID = value;
			}
		}

		// Token: 0x17004DC3 RID: 19907
		// (get) Token: 0x0600FDCA RID: 64970 RVA: 0x0063FB70 File Offset: 0x0063DD70
		// (set) Token: 0x0600FDCB RID: 64971 RVA: 0x0063FB78 File Offset: 0x0063DD78
		internal byte[] Key
		{
			get
			{
				return this.m_key;
			}
			set
			{
				this.m_key = value;
			}
		}

		// Token: 0x17004DC4 RID: 19908
		// (get) Token: 0x0600FDCC RID: 64972 RVA: 0x0063FB81 File Offset: 0x0063DD81
		// (set) Token: 0x0600FDCD RID: 64973 RVA: 0x0063FB89 File Offset: 0x0063DD89
		internal SPMigrationJobEncryptionMethod EncryptionMethod
		{
			get
			{
				return this.m_encryptionMethod;
			}
			set
			{
				this.m_encryptionMethod = value;
			}
		}

		// Token: 0x17004DC5 RID: 19909
		// (get) Token: 0x0600FDCE RID: 64974 RVA: 0x0063FB92 File Offset: 0x0063DD92
		// (set) Token: 0x0600FDCF RID: 64975 RVA: 0x0063FB9A File Offset: 0x0063DD9A
		internal Guid SubscriptionId
		{
			get
			{
				return this.m_subscriptionId;
			}
			set
			{
				this.m_subscriptionId = value;
			}
		}

		// Token: 0x17004DC6 RID: 19910
		// (get) Token: 0x0600FDD0 RID: 64976 RVA: 0x0063FBA3 File Offset: 0x0063DDA3
		// (set) Token: 0x0600FDD1 RID: 64977 RVA: 0x0063FBAB File Offset: 0x0063DDAB
		internal Guid DbId
		{
			get
			{
				return this.m_dbId;
			}
			set
			{
				this.m_dbId = value;
			}
		}

		// Token: 0x17004DC7 RID: 19911
		// (get) Token: 0x0600FDD2 RID: 64978 RVA: 0x0063FBB4 File Offset: 0x0063DDB4
		internal bool IsMigrationJob
		{
			get
			{
				Guid jobId = this.JobId;
				return !this.JobId.Equals(Guid.Empty);
			}
		}

		// Token: 0x17004DC8 RID: 19912
		// (get) Token: 0x0600FDD3 RID: 64979 RVA: 0x0063FBDE File Offset: 0x0063DDDE
		// (set) Token: 0x0600FDD4 RID: 64980 RVA: 0x0063FBE6 File Offset: 0x0063DDE6
		[XmlIgnore]
		internal bool IsMove { get; set; }

		// Token: 0x17004DC9 RID: 19913
		// (get) Token: 0x0600FDD5 RID: 64981 RVA: 0x0063FBEF File Offset: 0x0063DDEF
		// (set) Token: 0x0600FDD6 RID: 64982 RVA: 0x0063FBF7 File Offset: 0x0063DDF7
		[XmlIgnore]
		internal bool IsCrossGeoMove { get; set; }

		// Token: 0x17004DCA RID: 19914
		// (get) Token: 0x0600FDD7 RID: 64983 RVA: 0x0063FC00 File Offset: 0x0063DE00
		// (set) Token: 0x0600FDD8 RID: 64984 RVA: 0x0063FC08 File Offset: 0x0063DE08
		[XmlIgnore]
		internal SPUserToken UserToken { get; set; }

		// Token: 0x17004DCB RID: 19915
		// (get) Token: 0x0600FDD9 RID: 64985 RVA: 0x0063FC11 File Offset: 0x0063DE11
		// (set) Token: 0x0600FDDA RID: 64986 RVA: 0x0063FC19 File Offset: 0x0063DE19
		[XmlAttribute(AttributeName = "FileLocation")]
		public string FileLocation
		{
			get
			{
				return this.m_fileLocation;
			}
			set
			{
				this.m_fileLocation = value;
			}
		}

		// Token: 0x17004DCC RID: 19916
		// (get) Token: 0x0600FDDB RID: 64987 RVA: 0x0063FC22 File Offset: 0x0063DE22
		// (set) Token: 0x0600FDDC RID: 64988 RVA: 0x0063FC2A File Offset: 0x0063DE2A
		[XmlAttribute(AttributeName = "AzureContainerSourceUri")]
		public string AzureContainerSourceUri
		{
			get
			{
				return this.m_azureContainerSourceUri;
			}
			set
			{
				this.m_azureContainerSourceUri = value;
			}
		}

		// Token: 0x0600FDDD RID: 64989 RVA: 0x0063FC33 File Offset: 0x0063DE33
		public bool ShouldSerializeAzureContainerSourceUri()
		{
			return !string.IsNullOrEmpty(this.AzureContainerSourceUri);
		}

		// Token: 0x17004DCD RID: 19917
		// (get) Token: 0x0600FDDE RID: 64990 RVA: 0x0063FC43 File Offset: 0x0063DE43
		// (set) Token: 0x0600FDDF RID: 64991 RVA: 0x0063FC4B File Offset: 0x0063DE4B
		[XmlAttribute(AttributeName = "AzureContainerManifestUri")]
		public string AzureContainerManifestUri
		{
			get
			{
				return this.m_azureContainerManifestUri;
			}
			set
			{
				this.m_azureContainerManifestUri = value;
			}
		}

		// Token: 0x0600FDE0 RID: 64992 RVA: 0x0063FC54 File Offset: 0x0063DE54
		public bool ShouldSerializeAzureContainerManifestUri()
		{
			return !string.IsNullOrEmpty(this.AzureContainerManifestUri);
		}

		// Token: 0x17004DCE RID: 19918
		// (get) Token: 0x0600FDE1 RID: 64993 RVA: 0x0063FC64 File Offset: 0x0063DE64
		// (set) Token: 0x0600FDE2 RID: 64994 RVA: 0x0063FC6C File Offset: 0x0063DE6C
		[XmlAttribute(AttributeName = "AzureQueueReportUri")]
		public string AzureQueueReportUri
		{
			get
			{
				return this.m_azureQueueReportUri;
			}
			set
			{
				this.m_azureQueueReportUri = value;
			}
		}

		// Token: 0x0600FDE3 RID: 64995 RVA: 0x0063FC75 File Offset: 0x0063DE75
		public bool ShouldSerializeAzureQueueReportUri()
		{
			return !string.IsNullOrEmpty(this.AzureQueueReportUri);
		}

		// Token: 0x17004DCF RID: 19919
		// (get) Token: 0x0600FDE4 RID: 64996 RVA: 0x0063FC85 File Offset: 0x0063DE85
		// (set) Token: 0x0600FDE5 RID: 64997 RVA: 0x0063FC8D File Offset: 0x0063DE8D
		[XmlIgnore]
		public IngestionTaskKey IngestionTaskKey
		{
			get
			{
				return this.m_ingestionTaskKey;
			}
			set
			{
				this.m_ingestionTaskKey = value;
			}
		}

		// Token: 0x17004DD0 RID: 19920
		// (get) Token: 0x0600FDE6 RID: 64998 RVA: 0x0063FC96 File Offset: 0x0063DE96
		// (set) Token: 0x0600FDE7 RID: 64999 RVA: 0x0063FC9E File Offset: 0x0063DE9E
		[Obsolete("Property for internal use only")]
		[XmlIgnore]
		public string AzureQueueDebugUri
		{
			get
			{
				return this.m_azureQueueDebugUri;
			}
			set
			{
				this.m_azureQueueDebugUri = value;
			}
		}

		// Token: 0x17004DD1 RID: 19921
		// (get) Token: 0x0600FDE8 RID: 65000 RVA: 0x0063FCA7 File Offset: 0x0063DEA7
		[XmlAttribute(AttributeName = "UseBlob")]
		public BlobType UseBlob
		{
			get
			{
				if (this.m_azureContainerManifestUri != string.Empty)
				{
					return BlobType.Blob;
				}
				return BlobType.None;
			}
		}

		// Token: 0x0600FDE9 RID: 65001 RVA: 0x0063FCBE File Offset: 0x0063DEBE
		public bool ShouldSerializeUseBlob()
		{
			return this.UseBlob != BlobType.None;
		}

		// Token: 0x17004DD2 RID: 19922
		// (get) Token: 0x0600FDEA RID: 65002 RVA: 0x0063FCCC File Offset: 0x0063DECC
		// (set) Token: 0x0600FDEB RID: 65003 RVA: 0x0063FCD4 File Offset: 0x0063DED4
		[XmlIgnore]
		internal AzureHelperObj AzureHelper
		{
			get
			{
				return this.m_azureHelper;
			}
			set
			{
				this.m_azureHelper = value;
			}
		}

		// Token: 0x17004DD3 RID: 19923
		// (get) Token: 0x0600FDEC RID: 65004 RVA: 0x0063FCDD File Offset: 0x0063DEDD
		// (set) Token: 0x0600FDED RID: 65005 RVA: 0x0063FCE5 File Offset: 0x0063DEE5
		[XmlIgnore]
		internal Guid JobId
		{
			get
			{
				return this.m_jobId;
			}
			set
			{
				this.m_jobId = value;
			}
		}

		// Token: 0x17004DD4 RID: 19924
		// (get) Token: 0x0600FDEE RID: 65006 RVA: 0x0063FCEE File Offset: 0x0063DEEE
		// (set) Token: 0x0600FDEF RID: 65007 RVA: 0x0063FCF6 File Offset: 0x0063DEF6
		[XmlIgnore]
		internal Guid SiteId { get; set; }

		// Token: 0x17004DD5 RID: 19925
		// (get) Token: 0x0600FDF0 RID: 65008 RVA: 0x0063FCFF File Offset: 0x0063DEFF
		// (set) Token: 0x0600FDF1 RID: 65009 RVA: 0x0063FD07 File Offset: 0x0063DF07
		[XmlIgnore]
		internal SPWorkItem MigrationJobWorkItem { get; set; }

		// Token: 0x17004DD6 RID: 19926
		// (get) Token: 0x0600FDF2 RID: 65010 RVA: 0x0063FD10 File Offset: 0x0063DF10
		// (set) Token: 0x0600FDF3 RID: 65011 RVA: 0x0063FD18 File Offset: 0x0063DF18
		[XmlIgnore]
		internal bool InRetryMode { get; set; }

		// Token: 0x17004DD7 RID: 19927
		// (get) Token: 0x0600FDF4 RID: 65012 RVA: 0x0063FD21 File Offset: 0x0063DF21
		// (set) Token: 0x0600FDF5 RID: 65013 RVA: 0x0063FD29 File Offset: 0x0063DF29
		[XmlIgnore]
		internal Guid LastObjectId { get; set; }

		// Token: 0x17004DD8 RID: 19928
		// (get) Token: 0x0600FDF6 RID: 65014 RVA: 0x0063FD32 File Offset: 0x0063DF32
		// (set) Token: 0x0600FDF7 RID: 65015 RVA: 0x0063FD3A File Offset: 0x0063DF3A
		[XmlIgnore]
		internal int LastObjectRetryCount { get; set; }

		// Token: 0x17004DD9 RID: 19929
		// (get) Token: 0x0600FDF8 RID: 65016 RVA: 0x0063FD43 File Offset: 0x0063DF43
		// (set) Token: 0x0600FDF9 RID: 65017 RVA: 0x0063FD4B File Offset: 0x0063DF4B
		[XmlIgnore]
		internal int TotalJobRetryCount { get; set; }

		// Token: 0x17004DDA RID: 19930
		// (get) Token: 0x0600FDFA RID: 65018 RVA: 0x0063FD54 File Offset: 0x0063DF54
		// (set) Token: 0x0600FDFB RID: 65019 RVA: 0x0063FD5C File Offset: 0x0063DF5C
		[XmlIgnore]
		internal string LastManifestContentMD5 { get; set; }

		// Token: 0x17004DDB RID: 19931
		// (get) Token: 0x0600FDFC RID: 65020 RVA: 0x0063FD65 File Offset: 0x0063DF65
		// (set) Token: 0x0600FDFD RID: 65021 RVA: 0x0063FD6D File Offset: 0x0063DF6D
		[XmlIgnore]
		internal string LastManifestFileName { get; set; }

		// Token: 0x17004DDC RID: 19932
		// (get) Token: 0x0600FDFE RID: 65022 RVA: 0x0063FD76 File Offset: 0x0063DF76
		// (set) Token: 0x0600FDFF RID: 65023 RVA: 0x0063FD7E File Offset: 0x0063DF7E
		[XmlIgnore]
		internal uint CheckpointUpdateIntervalInSec { get; set; }

		// Token: 0x17004DDD RID: 19933
		// (get) Token: 0x0600FE00 RID: 65024 RVA: 0x0063FD87 File Offset: 0x0063DF87
		// (set) Token: 0x0600FE01 RID: 65025 RVA: 0x0063FD8F File Offset: 0x0063DF8F
		[XmlIgnore]
		internal int CheckSqlHealthIntervalMilliseconds { get; set; }

		// Token: 0x17004DDE RID: 19934
		// (get) Token: 0x0600FE02 RID: 65026 RVA: 0x0063FD98 File Offset: 0x0063DF98
		// (set) Token: 0x0600FE03 RID: 65027 RVA: 0x0063FDA0 File Offset: 0x0063DFA0
		[XmlIgnore]
		internal int DelayUponBadSqlHealthMilliseconds { get; set; }

		// Token: 0x17004DDF RID: 19935
		// (get) Token: 0x0600FE04 RID: 65028 RVA: 0x0063FDA9 File Offset: 0x0063DFA9
		// (set) Token: 0x0600FE05 RID: 65029 RVA: 0x0063FDB1 File Offset: 0x0063DFB1
		[XmlIgnore]
		internal double MaxDbUtilizationThreshold { get; set; }

		// Token: 0x17004DE0 RID: 19936
		// (get) Token: 0x0600FE06 RID: 65030 RVA: 0x0063FDBA File Offset: 0x0063DFBA
		// (set) Token: 0x0600FE07 RID: 65031 RVA: 0x0063FDC2 File Offset: 0x0063DFC2
		[XmlIgnore]
		internal SPMigrationType MigrationType { get; set; }

		// Token: 0x17004DE1 RID: 19937
		// (get) Token: 0x0600FE08 RID: 65032 RVA: 0x0063FDCB File Offset: 0x0063DFCB
		// (set) Token: 0x0600FE09 RID: 65033 RVA: 0x0063FDD4 File Offset: 0x0063DFD4
		[XmlAttribute(AttributeName = "BaseFileName")]
		public string BaseFileName
		{
			get
			{
				return this.m_baseFileName;
			}
			set
			{
				if (!string.IsNullOrEmpty(value))
				{
					if (this is SPExportSettings && !value.EndsWith(".cmp") && !value.Contains("."))
					{
						value += ".cmp";
					}
					Path.GetFullPath(value);
					this.m_baseFileName = value;
					if (this.m_dataFiles == null)
					{
						this.m_dataFiles = new ArrayList(1);
					}
					else
					{
						this.m_dataFiles.Clear();
					}
					this.m_dataFiles.Add(this.m_baseFileName);
				}
			}
		}

		// Token: 0x17004DE2 RID: 19938
		// (get) Token: 0x0600FE0A RID: 65034 RVA: 0x0063FE59 File Offset: 0x0063E059
		// (set) Token: 0x0600FE0B RID: 65035 RVA: 0x0063FE61 File Offset: 0x0063E061
		[XmlAttribute(AttributeName = "IncludeSecurity")]
		public SPIncludeSecurity IncludeSecurity
		{
			get
			{
				return this.m_includeSecurity;
			}
			set
			{
				if (value < SPIncludeSecurity.None || value > SPIncludeSecurity.All)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_includeSecurity = value;
			}
		}

		// Token: 0x17004DE3 RID: 19939
		// (get) Token: 0x0600FE0C RID: 65036 RVA: 0x0063FE7D File Offset: 0x0063E07D
		// (set) Token: 0x0600FE0D RID: 65037 RVA: 0x0063FE8A File Offset: 0x0063E08A
		[XmlIgnore]
		public string LogFilePath
		{
			get
			{
				return this.Logger.LogFullPathAndFileName;
			}
			set
			{
				this.Logger.LogFullPathAndFileName = value;
				this.Logger.WriteToDisk = !string.IsNullOrEmpty(value);
			}
		}

		// Token: 0x17004DE4 RID: 19940
		// (get) Token: 0x0600FE0E RID: 65038 RVA: 0x0063FEAC File Offset: 0x0063E0AC
		// (set) Token: 0x0600FE0F RID: 65039 RVA: 0x0063FEB9 File Offset: 0x0063E0B9
		[XmlIgnore]
		public string ErrorLogFilePath
		{
			get
			{
				return this.Logger.ErrorLogFullPathAndFileName;
			}
			set
			{
				this.Logger.ErrorLogFullPathAndFileName = value;
			}
		}

		// Token: 0x17004DE5 RID: 19941
		// (get) Token: 0x0600FE10 RID: 65040 RVA: 0x0063FEC7 File Offset: 0x0063E0C7
		// (set) Token: 0x0600FE11 RID: 65041 RVA: 0x0063FED4 File Offset: 0x0063E0D4
		[XmlIgnore]
		public string WarningLogFilePath
		{
			get
			{
				return this.Logger.WarningLogFullPathAndFileName;
			}
			set
			{
				this.Logger.WarningLogFullPathAndFileName = value;
			}
		}

		// Token: 0x17004DE6 RID: 19942
		// (get) Token: 0x0600FE12 RID: 65042 RVA: 0x0063FEE2 File Offset: 0x0063E0E2
		// (set) Token: 0x0600FE13 RID: 65043 RVA: 0x0063FEEF File Offset: 0x0063E0EF
		[XmlIgnore]
		public string AppLogFilePath
		{
			get
			{
				return this.Logger.AppLogFullPathAndFileName;
			}
			set
			{
				if (value != null && !Path.IsPathRooted(value))
				{
					throw new SPException(SPResource.GetString("ValueMustBeAbsolutePath", new object[0]));
				}
				this.Logger.AppLogFullPathAndFileName = value;
			}
		}

		// Token: 0x17004DE7 RID: 19943
		// (get) Token: 0x0600FE14 RID: 65044 RVA: 0x0063FF1E File Offset: 0x0063E11E
		// (set) Token: 0x0600FE15 RID: 65045 RVA: 0x0063FF26 File Offset: 0x0063E126
		[XmlIgnore]
		public bool FileCompression
		{
			get
			{
				return this.m_fileCompression;
			}
			set
			{
				this.m_fileCompression = value;
			}
		}

		// Token: 0x17004DE8 RID: 19944
		// (get) Token: 0x0600FE16 RID: 65046 RVA: 0x0063FF2F File Offset: 0x0063E12F
		// (set) Token: 0x0600FE17 RID: 65047 RVA: 0x0063FF3C File Offset: 0x0063E13C
		[XmlIgnore]
		public bool HaltOnWarning
		{
			get
			{
				return this.Logger.HaltOnWarning;
			}
			set
			{
				this.Logger.HaltOnWarning = value;
			}
		}

		// Token: 0x17004DE9 RID: 19945
		// (get) Token: 0x0600FE18 RID: 65048 RVA: 0x0063FF4A File Offset: 0x0063E14A
		// (set) Token: 0x0600FE19 RID: 65049 RVA: 0x0063FF57 File Offset: 0x0063E157
		[XmlIgnore]
		public bool HaltOnNonfatalError
		{
			get
			{
				return this.Logger.HaltOnNonfatalError;
			}
			set
			{
				this.Logger.HaltOnNonfatalError = value;
			}
		}

		// Token: 0x17004DEA RID: 19946
		// (get) Token: 0x0600FE1A RID: 65050 RVA: 0x0063FF65 File Offset: 0x0063E165
		// (set) Token: 0x0600FE1B RID: 65051 RVA: 0x0063FF6D File Offset: 0x0063E16D
		internal bool AllowApps
		{
			get
			{
				return this.m_AllowApps;
			}
			set
			{
				this.m_AllowApps = value;
			}
		}

		// Token: 0x0600FE1C RID: 65052 RVA: 0x0063FF78 File Offset: 0x0063E178
		public virtual void Validate()
		{
			if (this.m_siteUrl == null)
			{
				throw new SPException(SPResource.GetString("InvalidDeploymentSetting", new object[] { "SiteUrl" }));
			}
			if (string.IsNullOrEmpty(this.m_baseFileName) && this.m_fileCompression)
			{
				throw new SPException(SPResource.GetString("InvalidDeploymentSetting", new object[] { "BaseFileName" }));
			}
			if (this.UseBlob != BlobType.None && this.FileCompression)
			{
				throw new SPException(SPResource.GetString("InvalidDeploymentSetting", new object[] { "FileCompression" }));
			}
		}

		// Token: 0x04009C73 RID: 40051
		public const string FileExtension = ".cmp";

		// Token: 0x04009C74 RID: 40052
		private ArrayList m_dataFiles;

		// Token: 0x04009C75 RID: 40053
		private Uri m_siteUrl;

		// Token: 0x04009C76 RID: 40054
		private string m_fileLocation = string.Empty;

		// Token: 0x04009C77 RID: 40055
		private string m_azureContainerSourceUri = string.Empty;

		// Token: 0x04009C78 RID: 40056
		private string m_azureContainerManifestUri = string.Empty;

		// Token: 0x04009C79 RID: 40057
		private string m_azureQueueReportUri = string.Empty;

		// Token: 0x04009C7A RID: 40058
		private IngestionTaskKey m_ingestionTaskKey;

		// Token: 0x04009C7B RID: 40059
		private string m_azureQueueDebugUri = string.Empty;

		// Token: 0x04009C7C RID: 40060
		private AzureHelperObj m_azureHelper;

		// Token: 0x04009C7D RID: 40061
		private Guid m_jobId;

		// Token: 0x04009C7E RID: 40062
		private byte[] m_key;

		// Token: 0x04009C7F RID: 40063
		private SPMigrationJobEncryptionMethod m_encryptionMethod;

		// Token: 0x04009C80 RID: 40064
		private Guid m_webID = Guid.Empty;

		// Token: 0x04009C81 RID: 40065
		private Guid m_subscriptionId = Guid.Empty;

		// Token: 0x04009C82 RID: 40066
		private Guid m_dbId = Guid.Empty;

		// Token: 0x04009C83 RID: 40067
		private string m_baseFileName = string.Empty;

		// Token: 0x04009C84 RID: 40068
		private SPIncludeSecurity m_includeSecurity;

		// Token: 0x04009C85 RID: 40069
		private bool m_CommandLineVerbose;

		// Token: 0x04009C86 RID: 40070
		private DeploymentLogger m_Logger;

		// Token: 0x04009C87 RID: 40071
		private bool m_fileCompression = true;

		// Token: 0x04009C88 RID: 40072
		private bool m_WarnOnUsingLastMajor;

		// Token: 0x04009C89 RID: 40073
		private bool m_AllowApps;
	}
}
