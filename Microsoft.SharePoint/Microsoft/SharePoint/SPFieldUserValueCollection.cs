using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001427 RID: 5159
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPFieldUserValueCollection : List<SPFieldUserValue>, ISerializable
	{
		// Token: 0x0600CF14 RID: 53012 RVA: 0x0052A765 File Offset: 0x00528965
		public SPFieldUserValueCollection()
		{
		}

		// Token: 0x0600CF15 RID: 53013 RVA: 0x0052A770 File Offset: 0x00528970
		public SPFieldUserValueCollection(SPWeb web, string fieldValue)
		{
			if (string.IsNullOrEmpty(fieldValue))
			{
				return;
			}
			List<string> list = SPUtility.ParseMultiColumnValue(fieldValue);
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			for (int i = 0; i < list.Count; i += 2)
			{
				if (i + 1 > list.Count - 1)
				{
					return;
				}
				int num = int.Parse(list[i], CultureInfo.InvariantCulture);
				if (num == -1 || !dictionary.ContainsKey(num))
				{
					base.Add(new SPFieldUserValue(web, num, list[i + 1]));
					if (!dictionary.ContainsKey(num))
					{
						dictionary.Add(num, true);
					}
				}
			}
		}

		// Token: 0x0600CF16 RID: 53014 RVA: 0x0052A800 File Offset: 0x00528A00
		internal SPFieldUserValueCollection(SPWeb web, List<PickerEntity> entities)
		{
			if (entities == null)
			{
				return;
			}
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			foreach (PickerEntity pickerEntity in entities)
			{
				int num = int.Parse(pickerEntity.EntityLookupId, CultureInfo.InvariantCulture);
				if (num == -1 || !dictionary.ContainsKey(num))
				{
					base.Add(new SPFieldUserValue(web, num, pickerEntity.EntityLookupValue));
					if (!dictionary.ContainsKey(num))
					{
						dictionary.Add(num, true);
					}
				}
			}
		}

		// Token: 0x0600CF17 RID: 53015 RVA: 0x0052A89C File Offset: 0x00528A9C
		protected SPFieldUserValueCollection(SerializationInfo info, StreamingContext context)
		{
			SPFieldValueCollectionUtilities.SerializationConstructor<SPFieldUserValue>(this, info);
		}

		// Token: 0x0600CF18 RID: 53016 RVA: 0x0052A8AC File Offset: 0x00528AAC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			List<string> list = new List<string>();
			foreach (SPFieldUserValue spfieldUserValue in this)
			{
				list.Add(spfieldUserValue.LookupId.ToString(CultureInfo.InvariantCulture));
				list.Add(spfieldUserValue.LookupValue);
			}
			return SPUtility.ConvertMultiColumnValueToString(list, false);
		}

		// Token: 0x0600CF19 RID: 53017 RVA: 0x0052A928 File Offset: 0x00528B28
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			SPFieldValueCollectionUtilities.SerializationGetObjectData<SPFieldUserValue>(this, info);
		}

		// Token: 0x04008452 RID: 33874
		private const string delimiter = ";#";
	}
}
