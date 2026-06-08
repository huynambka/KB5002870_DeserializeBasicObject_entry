using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x0200141B RID: 5147
	[SubsetCallableType]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class SPFieldTypeDefinitionCollection : SPBaseCollection
	{
		// Token: 0x0600CE9F RID: 52895 RVA: 0x00529026 File Offset: 0x00527226
		public SPFieldTypeDefinitionCollection(SPWeb web)
			: this(web, false)
		{
		}

		// Token: 0x0600CEA0 RID: 52896 RVA: 0x00529030 File Offset: 0x00527230
		internal SPFieldTypeDefinitionCollection(SPWeb web, bool internalCall)
		{
			object obj;
			object obj2;
			object obj3;
			object obj4;
			object obj5;
			object obj6;
			object obj7;
			object obj8;
			web.Request.GetFieldTypeInfo(web.Url, internalCall, out obj, out obj2, out obj3, out obj4, out obj5, out obj6, out obj7, out obj8);
			string[] array = (string[])obj;
			string[] array2 = (string[])obj2;
			string[] array3 = (string[])obj3;
			string[] array4 = (string[])obj4;
			string[] array5 = (string[])obj5;
			string[] array6 = (string[])obj6;
			string[] array7 = (string[])obj7;
			int[] array8 = (int[])obj8;
			this.m_count = array.Length;
			for (int i = 0; i < this.m_count; i++)
			{
				SPFieldTypeDefinition spfieldTypeDefinition = new SPFieldTypeDefinition(array[i], array2[i], array3[i], array4[i], array5[i], array6[i], array7[i], array8[i]);
				this.m_fieldTypeList.Add(spfieldTypeDefinition);
				this.m_fieldTypeHash[array[i]] = spfieldTypeDefinition;
			}
		}

		// Token: 0x17003E98 RID: 16024
		// (get) Token: 0x0600CEA1 RID: 52897 RVA: 0x00529127 File Offset: 0x00527327
		public override int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x17003E99 RID: 16025
		// (get) Token: 0x0600CEA2 RID: 52898 RVA: 0x0052912F File Offset: 0x0052732F
		internal override bool IsDirty
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600CEA3 RID: 52899 RVA: 0x00529132 File Offset: 0x00527332
		internal override void Undirty()
		{
		}

		// Token: 0x0600CEA4 RID: 52900 RVA: 0x00529134 File Offset: 0x00527334
		internal override object ItemAtIndex(int iIndex)
		{
			return this[iIndex];
		}

		// Token: 0x17003E9A RID: 16026
		public SPFieldTypeDefinition this[int iIndex]
		{
			get
			{
				if (iIndex < 0 || iIndex >= this.Count)
				{
					throw new ArgumentOutOfRangeException();
				}
				return (SPFieldTypeDefinition)this.m_fieldTypeList[iIndex];
			}
		}

		// Token: 0x17003E9B RID: 16027
		public SPFieldTypeDefinition this[string typeName]
		{
			get
			{
				return (SPFieldTypeDefinition)this.m_fieldTypeHash[typeName];
			}
		}

		// Token: 0x04008421 RID: 33825
		private int m_count;

		// Token: 0x04008422 RID: 33826
		private ArrayList m_fieldTypeList = new ArrayList();

		// Token: 0x04008423 RID: 33827
		private Hashtable m_fieldTypeHash = new Hashtable();
	}
}
