using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020013A0 RID: 5024
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPFieldValueException : SPException
	{
		// Token: 0x0600C921 RID: 51489 RVA: 0x00506EF6 File Offset: 0x005050F6
		private void InitItemAndFieldInfo(SPListItem item, SPField field)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			if (field == null)
			{
				throw new ArgumentNullException("field");
			}
			this.m_itemId = item.ID;
			this.m_fieldInternalName = field.InternalName;
		}

		// Token: 0x0600C922 RID: 51490 RVA: 0x00506F2C File Offset: 0x0050512C
		private SPFieldValueException(SerializationInfo serializationInfo, StreamingContext context)
			: base(serializationInfo, context)
		{
			this.m_fieldInternalName = (string)serializationInfo.GetValue("m_fieldInternalName", typeof(string));
			this.m_itemId = (int)serializationInfo.GetValue("m_itemId", typeof(int));
		}

		// Token: 0x0600C923 RID: 51491 RVA: 0x00506F81 File Offset: 0x00505181
		public SPFieldValueException(SPListItem item, SPField field)
		{
			this.InitItemAndFieldInfo(item, field);
		}

		// Token: 0x0600C924 RID: 51492 RVA: 0x00506F91 File Offset: 0x00505191
		public SPFieldValueException(SPListItem item, SPField field, string message)
			: base(message)
		{
			this.InitItemAndFieldInfo(item, field);
		}

		// Token: 0x0600C925 RID: 51493 RVA: 0x00506FA2 File Offset: 0x005051A2
		public SPFieldValueException(SPListItem item, SPField field, string message, Exception innerException)
			: base(message, innerException)
		{
			this.InitItemAndFieldInfo(item, field);
		}

		// Token: 0x17003CDD RID: 15581
		// (get) Token: 0x0600C926 RID: 51494 RVA: 0x00506FB5 File Offset: 0x005051B5
		public string FieldInternalName
		{
			get
			{
				return this.m_fieldInternalName;
			}
		}

		// Token: 0x17003CDE RID: 15582
		// (get) Token: 0x0600C927 RID: 51495 RVA: 0x00506FBD File Offset: 0x005051BD
		public int ItemId
		{
			get
			{
				return this.m_itemId;
			}
		}

		// Token: 0x0600C928 RID: 51496 RVA: 0x00506FC8 File Offset: 0x005051C8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext context)
		{
			if (serializationInfo == null)
			{
				throw new ArgumentNullException("serializationInfo");
			}
			base.GetObjectData(serializationInfo, context);
			serializationInfo.AddValue("m_fieldInternalName", this.m_fieldInternalName, typeof(string));
			serializationInfo.AddValue("m_itemId", this.m_itemId, typeof(int));
		}

		// Token: 0x040081E3 RID: 33251
		private const string FieldInternalNameSerializationName = "m_fieldInternalName";

		// Token: 0x040081E4 RID: 33252
		private const string ItemIdSerializationName = "m_itemId";

		// Token: 0x040081E5 RID: 33253
		private string m_fieldInternalName;

		// Token: 0x040081E6 RID: 33254
		private int m_itemId;
	}
}
