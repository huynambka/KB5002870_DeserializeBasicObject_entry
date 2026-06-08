using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.JsonUtilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.JSGrid
{
	// Token: 0x02001C1C RID: 7196
	[DebuggerDisplay("ChangeNumber = {ChangeNumber}, Number Of Updates = {Updates.Count}")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class Change : IComparable, IJsonSerializable
	{
		// Token: 0x06011D6C RID: 73068 RVA: 0x006E4DC4 File Offset: 0x006E2FC4
		public static IEnumerable<Update> GetUpdates(IEnumerable<Change> changes)
		{
			foreach (Change change in changes)
			{
				if (change.Updates != null)
				{
					foreach (Update upd in change.Updates)
					{
						yield return upd;
					}
				}
			}
			yield break;
		}

		// Token: 0x170056FA RID: 22266
		// (get) Token: 0x06011D6D RID: 73069 RVA: 0x006E4DE1 File Offset: 0x006E2FE1
		// (set) Token: 0x06011D6E RID: 73070 RVA: 0x006E4DE9 File Offset: 0x006E2FE9
		public int ChangeNumber
		{
			get
			{
				return this._changeNumber;
			}
			set
			{
				this._changeNumber = value;
			}
		}

		// Token: 0x170056FB RID: 22267
		// (get) Token: 0x06011D6F RID: 73071 RVA: 0x006E4DF2 File Offset: 0x006E2FF2
		// (set) Token: 0x06011D70 RID: 73072 RVA: 0x006E4E0D File Offset: 0x006E300D
		public IList<Update> Updates
		{
			get
			{
				if (this._updates == null)
				{
					this._updates = new List<Update>();
				}
				return this._updates;
			}
			set
			{
				if (value == null)
				{
					value = new List<Update>();
				}
				this._updates = value;
			}
		}

		// Token: 0x06011D71 RID: 73073 RVA: 0x006E4E20 File Offset: 0x006E3020
		public int CompareTo(object obj)
		{
			Change change = obj as Change;
			if (change != null)
			{
				return this.ChangeNumber - change.ChangeNumber;
			}
			return 1;
		}

		// Token: 0x06011D72 RID: 73074 RVA: 0x006E4E46 File Offset: 0x006E3046
		public string ToJson(Serializer s)
		{
			return JsonUtility.SerializeToJsonFromProperties(s, this);
		}

		// Token: 0x0400BAD7 RID: 47831
		private int _changeNumber;

		// Token: 0x0400BAD8 RID: 47832
		private IList<Update> _updates;
	}
}
