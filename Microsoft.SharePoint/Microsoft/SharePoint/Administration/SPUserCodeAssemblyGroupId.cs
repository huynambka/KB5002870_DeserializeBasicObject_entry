using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.UserCode;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02001F99 RID: 8089
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPUserCodeAssemblyGroupId : ISerializable, IMonitorableAssemblyGroup
	{
		// Token: 0x17006045 RID: 24645
		// (get) Token: 0x06013F25 RID: 81701 RVA: 0x007B8B7E File Offset: 0x007B6D7E
		// (set) Token: 0x06013F26 RID: 81702 RVA: 0x007B8B86 File Offset: 0x007B6D86
		public string GroupId
		{
			get
			{
				return this.groupId;
			}
			set
			{
				Verify.ArgumentNotEmptyTag(1717909092U, ULSCat.msoulscat_WSS_UserCode, value, "value");
				this.groupId = value;
			}
		}

		// Token: 0x06013F27 RID: 81703 RVA: 0x007B8BA4 File Offset: 0x007B6DA4
		public SPUserCodeAssemblyGroupId()
		{
		}

		// Token: 0x06013F28 RID: 81704 RVA: 0x007B8BAC File Offset: 0x007B6DAC
		private SPUserCodeAssemblyGroupId(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			this.groupId = info.GetString("GroupId");
		}

		// Token: 0x06013F29 RID: 81705 RVA: 0x007B8BD3 File Offset: 0x007B6DD3
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			info.AddValue("GroupId", this.GroupId);
		}

		// Token: 0x06013F2A RID: 81706 RVA: 0x007B8BF4 File Offset: 0x007B6DF4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override bool Equals(object otherObject)
		{
			if (otherObject == null)
			{
				return false;
			}
			SPUserCodeAssemblyGroupId spuserCodeAssemblyGroupId = otherObject as SPUserCodeAssemblyGroupId;
			return spuserCodeAssemblyGroupId != null && spuserCodeAssemblyGroupId.ToString() == this.ToString();
		}

		// Token: 0x06013F2B RID: 81707 RVA: 0x007B8C28 File Offset: 0x007B6E28
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override int GetHashCode()
		{
			return this.ToString().GetHashCode();
		}

		// Token: 0x06013F2C RID: 81708 RVA: 0x007B8C38 File Offset: 0x007B6E38
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, ", GroupId = \"{0}\"", new object[] { this.GroupId });
		}

		// Token: 0x0400D136 RID: 53558
		private const string SerializedGroupIdKey = "GroupId";

		// Token: 0x0400D137 RID: 53559
		private string groupId;
	}
}
