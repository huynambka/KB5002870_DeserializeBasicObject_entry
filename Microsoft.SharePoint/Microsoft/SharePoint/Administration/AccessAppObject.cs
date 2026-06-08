using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000079 RID: 121
	internal class AccessAppObject : SPSimpleUsageEvent
	{
		// Token: 0x06000412 RID: 1042 RVA: 0x0007B604 File Offset: 0x00079804
		public AccessAppObject(string pDatabaseName, int pID, string pType, int pTypeNumber, string pDefinition, string pDescendantCountSerialization, int pParentID, string pCreatedBy, string pModifiedBy, DateTime pLastModified)
		{
			this.DatabaseName = pDatabaseName;
			this.ID = pID;
			this.Type = pType;
			this.TypeNumber = pTypeNumber;
			this.Definition = pDefinition;
			this.DescendantCountSerialization = pDescendantCountSerialization;
			this.ParentID = pParentID;
			this.CreatedBy = pCreatedBy;
			this.ModifiedBy = pModifiedBy;
			this.LastModified = pLastModified;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0007B664 File Offset: 0x00079864
		internal AccessAppObject()
		{
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000414 RID: 1044 RVA: 0x0007B66C File Offset: 0x0007986C
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "DatabaseName", this.DatabaseName },
					{ "ID", this.ID },
					{ "Type", this.Type },
					{ "TypeNumber", this.TypeNumber },
					{ "Definition", this.Definition },
					{ "DescendantCountSerialization", this.DescendantCountSerialization },
					{ "ParentID", this.ParentID },
					{ "CreatedBy", this.CreatedBy },
					{ "ModifiedBy", this.ModifiedBy },
					{ "LastModified", this.LastModified }
				};
			}
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0007B73E File Offset: 0x0007993E
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("AccessAppObject", this.PropertyDictionary);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0007B750 File Offset: 0x00079950
		public static void WriteLog(string pDatabaseName, int pID, string pType, int pTypeNumber, string pDefinition, string pDescendantCountSerialization, int pParentID, string pCreatedBy, string pModifiedBy, DateTime pLastModified)
		{
			SPSimpleUsageEventLog.WriteLog("AccessAppObject", new Dictionary<string, object>
			{
				{ "DatabaseName", pDatabaseName },
				{ "ID", pID },
				{ "Type", pType },
				{ "TypeNumber", pTypeNumber },
				{ "Definition", pDefinition },
				{ "DescendantCountSerialization", pDescendantCountSerialization },
				{ "ParentID", pParentID },
				{ "CreatedBy", pCreatedBy },
				{ "ModifiedBy", pModifiedBy },
				{ "LastModified", pLastModified }
			});
		}

		// Token: 0x040002CE RID: 718
		internal string DatabaseName;

		// Token: 0x040002CF RID: 719
		internal int ID;

		// Token: 0x040002D0 RID: 720
		internal string Type;

		// Token: 0x040002D1 RID: 721
		internal int TypeNumber;

		// Token: 0x040002D2 RID: 722
		internal string Definition;

		// Token: 0x040002D3 RID: 723
		internal string DescendantCountSerialization;

		// Token: 0x040002D4 RID: 724
		internal int ParentID;

		// Token: 0x040002D5 RID: 725
		internal string CreatedBy;

		// Token: 0x040002D6 RID: 726
		internal string ModifiedBy;

		// Token: 0x040002D7 RID: 727
		internal DateTime LastModified;
	}
}
