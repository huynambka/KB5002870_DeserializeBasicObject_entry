using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001426 RID: 5158
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	public class SPFieldLookupValueCollection : List<SPFieldLookupValue>, ISerializable
	{
		// Token: 0x0600CF0E RID: 53006 RVA: 0x0052A5A6 File Offset: 0x005287A6
		public SPFieldLookupValueCollection()
		{
		}

		// Token: 0x0600CF0F RID: 53007 RVA: 0x0052A5B0 File Offset: 0x005287B0
		public SPFieldLookupValueCollection(string fieldValue)
		{
			if (string.IsNullOrEmpty(fieldValue))
			{
				return;
			}
			Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
			List<string> list = SPUtility.ParseMultiColumnValue(fieldValue);
			int i = 0;
			while (i < list.Count)
			{
				string text = list[i];
				string text2 = ((i < list.Count - 1) ? list[i + 1] : string.Empty);
				int num = 0;
				try
				{
					num = int.Parse(text, CultureInfo.InvariantCulture);
				}
				catch (FormatException)
				{
					goto IL_0091;
				}
				catch (OverflowException)
				{
					goto IL_0091;
				}
				goto IL_005F;
				IL_0091:
				i += 2;
				continue;
				IL_005F:
				SPFieldLookupValue spfieldLookupValue = new SPFieldLookupValue(num, text2);
				bool flag;
				if (!dictionary.TryGetValue(spfieldLookupValue.LookupId, out flag))
				{
					dictionary.Add(spfieldLookupValue.LookupId, true);
					base.Add(spfieldLookupValue);
					goto IL_0091;
				}
				goto IL_0091;
			}
		}

		// Token: 0x0600CF10 RID: 53008 RVA: 0x0052A678 File Offset: 0x00528878
		protected SPFieldLookupValueCollection(SerializationInfo info, StreamingContext context)
		{
			SPFieldValueCollectionUtilities.SerializationConstructor<SPFieldLookupValue>(this, info);
		}

		// Token: 0x0600CF11 RID: 53009 RVA: 0x0052A688 File Offset: 0x00528888
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public override string ToString()
		{
			List<string> list = new List<string>();
			foreach (SPFieldLookupValue spfieldLookupValue in this)
			{
				list.Add(spfieldLookupValue.LookupId.ToString(CultureInfo.InvariantCulture));
				list.Add(spfieldLookupValue.LookupValue);
			}
			return SPUtility.ConvertMultiColumnValueToString(list, false);
		}

		// Token: 0x0600CF12 RID: 53010 RVA: 0x0052A704 File Offset: 0x00528904
		public bool ContainsId(int id)
		{
			foreach (SPFieldLookupValue spfieldLookupValue in this)
			{
				if (id == spfieldLookupValue.LookupId)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600CF13 RID: 53011 RVA: 0x0052A75C File Offset: 0x0052895C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			SPFieldValueCollectionUtilities.SerializationGetObjectData<SPFieldLookupValue>(this, info);
		}

		// Token: 0x04008451 RID: 33873
		private const string delimiter = ";#";
	}
}
