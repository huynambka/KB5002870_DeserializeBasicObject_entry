using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Administration.CrossFarm
{
	// Token: 0x020006BB RID: 1723
	[Serializable]
	internal class SPCrossFarmMessagePayload
	{
		// Token: 0x1700129A RID: 4762
		// (get) Token: 0x06004386 RID: 17286 RVA: 0x00217988 File Offset: 0x00215B88
		// (set) Token: 0x06004387 RID: 17287 RVA: 0x00217990 File Offset: 0x00215B90
		public int RetryCount
		{
			get
			{
				return this.retryCount;
			}
			set
			{
				this.retryCount = value;
			}
		}

		// Token: 0x1700129B RID: 4763
		// (get) Token: 0x06004388 RID: 17288 RVA: 0x00217999 File Offset: 0x00215B99
		// (set) Token: 0x06004389 RID: 17289 RVA: 0x002179A1 File Offset: 0x00215BA1
		public string Id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x1700129C RID: 4764
		// (get) Token: 0x0600438A RID: 17290 RVA: 0x002179AA File Offset: 0x00215BAA
		// (set) Token: 0x0600438B RID: 17291 RVA: 0x002179B2 File Offset: 0x00215BB2
		public DateTime CreatedDateTime
		{
			get
			{
				return this.createdDateTime;
			}
			set
			{
				this.createdDateTime = value;
			}
		}

		// Token: 0x1700129D RID: 4765
		// (get) Token: 0x0600438C RID: 17292 RVA: 0x002179BB File Offset: 0x00215BBB
		// (set) Token: 0x0600438D RID: 17293 RVA: 0x002179C3 File Offset: 0x00215BC3
		public int MessageVersion { get; set; }

		// Token: 0x1700129E RID: 4766
		// (get) Token: 0x0600438E RID: 17294 RVA: 0x002179CC File Offset: 0x00215BCC
		// (set) Token: 0x0600438F RID: 17295 RVA: 0x002179D4 File Offset: 0x00215BD4
		public string UserObjectId { get; set; }

		// Token: 0x1700129F RID: 4767
		// (get) Token: 0x06004390 RID: 17296 RVA: 0x002179DD File Offset: 0x00215BDD
		// (set) Token: 0x06004391 RID: 17297 RVA: 0x002179E5 File Offset: 0x00215BE5
		public UserObjectTypeEnum UserObjectType
		{
			get
			{
				return this.userObjectType;
			}
			set
			{
				this.userObjectType = value;
			}
		}

		// Token: 0x170012A0 RID: 4768
		// (get) Token: 0x06004392 RID: 17298 RVA: 0x002179EE File Offset: 0x00215BEE
		// (set) Token: 0x06004393 RID: 17299 RVA: 0x002179F6 File Offset: 0x00215BF6
		public string MessageType { get; set; }

		// Token: 0x170012A1 RID: 4769
		// (get) Token: 0x06004394 RID: 17300 RVA: 0x002179FF File Offset: 0x00215BFF
		// (set) Token: 0x06004395 RID: 17301 RVA: 0x00217A07 File Offset: 0x00215C07
		public byte[] MessageContent { get; set; }

		// Token: 0x06004396 RID: 17302 RVA: 0x00217A10 File Offset: 0x00215C10
		public byte[] Serialize()
		{
			byte[] array = null;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				SPCrossFarmMessagePayload.serializer.WriteObject(memoryStream, this);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x06004397 RID: 17303 RVA: 0x00217A58 File Offset: 0x00215C58
		public Dictionary<string, object> CustomInfoToLog()
		{
			if (!SPKillSwitch.IsActivated(SPCrossFarmMessagePayload.WriteCustomPropertiesToGenevaKillSwitch, "2/12/2018", "WriteCustomPropertiesToGenevaKillSwitch"))
			{
				return new Dictionary<string, object>
				{
					{ "CrossFarmMessageId", this.Id },
					{ "CrossFarmMessageType", this.MessageType },
					{ "CrossFarmMessageRetryCount", this.RetryCount },
					{ "CrossFarmMessageUserObjectId", this.UserObjectId },
					{ "CrossFarmMessageUserObjectType", this.UserObjectType }
				};
			}
			return null;
		}

		// Token: 0x06004398 RID: 17304 RVA: 0x00217AE4 File Offset: 0x00215CE4
		public static SPCrossFarmMessagePayload Deserialize(byte[] messageData)
		{
			SPCrossFarmMessagePayload spcrossFarmMessagePayload = null;
			using (MemoryStream memoryStream = new MemoryStream(messageData))
			{
				spcrossFarmMessagePayload = SPCrossFarmMessagePayload.serializer.ReadObject(memoryStream) as SPCrossFarmMessagePayload;
				if (spcrossFarmMessagePayload != null)
				{
					if (spcrossFarmMessagePayload.MessageVersion == 0)
					{
						return spcrossFarmMessagePayload;
					}
					ULS.SendTraceTag(19539214U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCrossFarm message deserialization failed with Version mismatch");
					throw new SerializationException("SPCrossFarm message deserialization failed with Version mismatch");
				}
			}
			return spcrossFarmMessagePayload;
		}

		// Token: 0x04002B17 RID: 11031
		public const int AcceptedVersion = 0;

		// Token: 0x04002B18 RID: 11032
		private static DataContractJsonSerializer serializer = new DataContractJsonSerializer(typeof(SPCrossFarmMessagePayload));

		// Token: 0x04002B19 RID: 11033
		private static readonly Guid WriteCustomPropertiesToGenevaKillSwitch = new Guid("B88BB580-C45E-43E1-8666-6EB1D20EE98E");

		// Token: 0x04002B1A RID: 11034
		[OptionalField]
		private int retryCount;

		// Token: 0x04002B1B RID: 11035
		[OptionalField]
		private string idField;

		// Token: 0x04002B1C RID: 11036
		[OptionalField]
		private UserObjectTypeEnum userObjectType;

		// Token: 0x04002B1D RID: 11037
		[OptionalField]
		private DateTime createdDateTime;
	}
}
