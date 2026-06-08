using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.BusinessData.Administration;
using Microsoft.SharePoint.BusinessData.MetadataModel.Constants;
using Microsoft.SharePoint.BusinessData.Parser;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.SharedService
{
	// Token: 0x02003748 RID: 14152
	[DataContract(Name = "LobSystemStruct", Namespace = "Microsoft.SharePoint.BusinessData")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class LobSystemStruct : MetadataObjectStruct, IParseContextLobSystem, IParseContextMetadataObject
	{
		// Token: 0x06020BE1 RID: 134113 RVA: 0x00B5B0BE File Offset: 0x00B592BE
		internal LobSystemStruct()
		{
			this.SystemType = SystemType.Database;
		}

		// Token: 0x06020BE2 RID: 134114 RVA: 0x00B5B0CD File Offset: 0x00B592CD
		public LobSystemStruct(Microsoft.SharePoint.BusinessData.Administration.LobSystem lobSystem)
			: base(lobSystem)
		{
			if (lobSystem == null)
			{
				throw new ArgumentNullException("lobSystem");
			}
			this.SystemType = lobSystem.SystemType;
		}

		// Token: 0x06020BE3 RID: 134115 RVA: 0x00B5B0F0 File Offset: 0x00B592F0
		public LobSystemStruct(uint id, string name, bool isCached, int version, SystemType systemType, Guid partitionId)
			: base(id, name, isCached, version, partitionId)
		{
			this.SystemType = systemType;
		}

		// Token: 0x1700A6DB RID: 42715
		// (get) Token: 0x06020BE4 RID: 134116 RVA: 0x00B5B107 File Offset: 0x00B59307
		// (set) Token: 0x06020BE5 RID: 134117 RVA: 0x00B5B10F File Offset: 0x00B5930F
		public SystemType SystemType
		{
			get
			{
				return this.systemType;
			}
			set
			{
				this.systemType = value;
			}
		}

		// Token: 0x1700A6DC RID: 42716
		// (get) Token: 0x06020BE6 RID: 134118 RVA: 0x00B5B118 File Offset: 0x00B59318
		internal override MetadataObjectAccessor Accessor
		{
			get
			{
				return LobSystemAccessor.Value;
			}
		}

		// Token: 0x06020BE7 RID: 134119 RVA: 0x00B5B11F File Offset: 0x00B5931F
		internal override bool TypeMatches(MetadataObjectConstants.MetadataObjectType type)
		{
			return type == MetadataObjectConstants.MetadataObjectType.LobSystem;
		}

		// Token: 0x06020BE8 RID: 134120 RVA: 0x00B5B126 File Offset: 0x00B59326
		internal override void ResolveParentInternal(DbSessionWrapper dbSessionWrapper)
		{
		}

		// Token: 0x0401AA93 RID: 109203
		[DataMember]
		private SystemType systemType;
	}
}
